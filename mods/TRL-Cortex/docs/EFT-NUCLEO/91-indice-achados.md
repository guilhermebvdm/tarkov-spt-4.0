---
title: EFT núcleo — Índice de achados
date: 2026-10-29
authors: [Saraiva, Claude]
status: 🟢 Vivo (cobre N01–N17; cresce a cada bloco aprovado)
---

# EFT núcleo — Índice de achados

> Uma linha por conclusão ou achado dos blocos aprovados, para consultar sem reler os blocos (procedimento §5, etapa 5, passo 4).
> - **Código:** caminho relativo a `references/eft-decompiled/Assembly-CSharp/`, quando o achado cabe numa referência. A prova completa (todas as linhas) está no link do bloco.
> - **Bloco:** link direto para a conclusão (`C<n>`) ou o parágrafo que prova o achado.
> - **Temas:** `desempenho`, `memória`, `defeito`, `tática`, `realismo`, `portas`, `Fika`, `SAIN`, `mods` (BigBrain, Waypoints, ICM, ORBIT, UNTAR, MoreBots), `morto` (código sem efeito, candidato a corte).
> - Tudo aqui é **descoberta**: nenhum item vira backlog antes do fim da reanálise.
> - Busca rápida: `grep -n "memória" 91-indice-achados.md`.

## Como ler em 1 minuto (os 10 de maior peso)
1. **Bots mortos ficam presos na memória** por 5 caminhos diferentes: controlador global (I-01), eventos do inimigo (I-02), cérebro dos PMC (I-03), Rogue (I-04), cultistas (I-05). Correção só cancela assinaturas, sem tocar placar e quests (I-02).
2. **Pathfinding síncrono, sem orçamento**, com plano B que encadeia dezenas de cálculos no mesmo frame (D-05).
3. **Visão por partes do corpo** é o maior custo de percepção (D-07); **audição entrega todo som a todo bot** (D-08).
4. **Grude no NavMesh** custa 2 buscas + 1 raio por bot andando, por frame (D-04).
5. **Cópia de todos os pontos de cobertura por bot nascido**, nunca liberada (I-06).
6. **Armadilha P5 do BigBrain:** cast forçado do `Data` da decisão anterior pode travar o bot (X-01).
7. **Sorteio de corrida vanilla** sobrescreve a corrida definida por qualquer mod (T-01).
8. **Portas:** NavMesh trata porta fechada como livre; abridor só roda em 6 nós; teleporte pode jogar o bot para o outro lado (P-01 a P-04).
9. **PMC não investiga** som ou perigo sem inimigo (T-11) e **procura = andar até a última posição** (T-09).
10. **O vanilla cancela dano de bot em humano** em vários casos; o SAIN desliga (R-01).

---

## 1. Memória e vazamentos

| # | Achado | Código | Bloco | Temas |
|---|---|---|---|---|
| I-01 | `AICoreControllerClass.HashSet_1` (agentes removidos) nunca é esvaziado: agente, estratégia, camadas e `BotOwner` de cada bot morto ficam até o fim da raid, e o `Update` percorre a lista **todo frame**. | `AICoreControllerClass.cs:27-30`, `:37-65` | [N01 §5](N01-arquitetura-do-cerebro.md#L122) | memória, desempenho, defeito |
| I-02 | Bot assina `BeingHitAction` do inimigo-alvo e `DiedEvent` de **cada inimigo** (closure `Class1095`) e não cancela ao morrer. **Correção só cancela as assinaturas, depois de `OnDead`**: placar, dogtag e quests dependem de `LastAggressor`/`EftStats`. | `BotMemoryClass.cs:966-972`, `:768-798` | [N05b C1](N05b-memoria-tatica-subsistemas.md#L230), [§1.3](N05b-memoria-tatica-subsistemas.md#L62) | memória, defeito, Fika |
| I-03 | Cérebros de PMC BEAR/USEC assinam `BotEventHandler.OnBeingHit += method_6` no construtor e não têm `Dispose`: todo PMC já criado (vivo ou morto) roda a cada acerto na raid. Mesmo padrão (a inscrição só é cancelada dentro do próprio callback) com `OnKill` em `GClass310`/`348`/`349`/`350`, só quando o bot é chefe. | `GClass348.cs:83`, `GClass350.cs:83`; `GClass310.cs:63`/`:86`; `GClass349.cs:76`/`:99` | [N09 achado 2](N09-cerebros.md#L17), [Revisão 02 §6](N09-cerebros.review-02.md#L54) | memória, desempenho, defeito |
| I-04 | `Dispose` do Rogue (`ExUsecBrainClass`) faz `+=` em vez de `-=` nas zonas do mapa: o Rogue morto se inscreve de novo e continua reagindo. | `ExUsecBrainClass.cs:439-460` (o `+=` está em `:455-456`; só `OnEnemyRemove` sai com `-=`, `:459`) | [N09 achado 3](N09-cerebros.md#L17) | memória, defeito |
| I-05 | `CultistEventsClass.method_2` assina `OnBeingHit` a cada 5 s, sem cancelar a anterior, enquanto um humano carrega o amuleto; `GClass360.Dispose` não chama `CultistEventsClass.Dispose`. | `GClass360.cs:129`, `:200`; `CultistEventsClass.cs:46-51`, `:81-84` | [N09 achado 8](N09-cerebros.md#L17) | memória, defeito |
| I-06 | Cada bot nascido cria **cópia de todos os pontos de cobertura** do mapa (`GroupPoint.Childs`), nunca liberada; cache só para ids 0–29. Desenho "mural + caderninho" discutido. | `GroupPoint` (`:183-191`) | [N06b C1](N06b-cobertura.md#L170), [§1.1](N06b-cobertura.md#L44) | memória, desempenho |
| I-07 | Grupos (`BotsGroup`) continuam no `StaticManager.StaticUpdate` até o fim da raid, mesmo vazios; `method_10` aloca a cada ciclo. Cresce com spawn dinâmico. | `BotsGroup.cs:345`, `:1242`; `EFT/StaticManager.cs:103-106` | [N03 C2](N03-ciclo-de-vida.md#L403), [§4.2](N03-ciclo-de-vida.md#L302) | memória, desempenho |
| I-08 | `Dispose` do bot retorna cedo se ele está `PreActive` e não desinscreve eventos globais. ⚠️ HIPÓTESE: impacto pequeno. | `EFT/BotOwner.cs:721-847` | [N03 C5](N03-ciclo-de-vida.md#L406) | memória, defeito |
| I-09 | `GClass474.Dispose` faz `+=` em vez de `-=` (mesmo erro do Rogue); impacto baixo, o mover morre junto. | `GClass474.cs:59-65` | [N05a C10](N05a-movimento-giro-portas.md#L292), [N06a C10](N06a-percepcao-do-inimigo.md#L241) | memória, defeito |
| I-10 | `ShootData` assina `OnStateChanged` duas vezes e cancela uma. | `ShootData.cs:68-81`, `:328-331` | [N04b C7](N04b-mira-e-tiro.md#L510), [§11](N04b-mira-e-tiro.md#L366) | memória, defeito |
| I-11 | `BotEnemiesController.SortedInfos` sem limite (100). | `BotEnemiesController` (`:197-227`) | [N06a C10](N06a-percepcao-do-inimigo.md#L241), [§4](N06a-percepcao-do-inimigo.md#L139) | memória |
| I-12 | Dois executores táticos (`GClass236`) por bot ficam inscritos em `Mover.onPathCornerChanged` pela vida inteira do bot. | `GClass236.cs:146-154` | [N02 §5.1](N02-classes-mae.md#L75) | memória, desempenho |
| I-13 | ~~Suspeita de acúmulo em `GClass287`~~ **Não é vazamento:** a inscrição em `OnGrenadeThrowComplete` acontece uma vez por bot (`Bool_1` nunca zerado); o pedido de granada renova os dados e cancela a própria inscrição. | `GClass287.cs:50-55`; `GClass601.cs:103`; `GClass598.cs:124` | [N10 achado 5](N10-nos.md#L17), [Revisão 02 §2.7](N10-nos.review-02.md) | memória |
| I-14 | `GClass191.Dispose` (evento de Natal) declarado com `new`, não `override`: o agente chama o `Dispose` da base e o `-=` nunca roda. Eventos são do próprio bot; impacto baixo. | `GClass191.cs:38-40`, `:66`; `AICoreAgentClass-1.cs:149` | [N10 achado 4](N10-nos.md#L17) | memória, defeito |
| I-15 | Bot chamado para ajudar segura o `BotOwner` do chamador morto e fica inscrito em `OnEnemyAdd`/`OnMemberAdd` do grupo dele até o próprio `Dispose` (causa: B-15). Um bot por pedido; vida do ajudante. | `BotCalledData.cs:140`, `:143`, `:190-196` | [N11 §1](N11-subsistemas-combate.md#L24), [§4.2](N11-subsistemas-combate.md#L911) | memória |
| I-16 | ~~Suspeita de vazamento do `BotReceiver` em bot pré-ativo~~ **Não é vazamento:** os 4 eventos globais são inscritos só em `BotOwner.method_10`, que termina em `Active`/`ActiveFail`; o `return` de `PreActive` no `Dispose` nunca pula um receptor inscrito. | `BotReceiver.cs:64-67`; `BotOwner.cs:961`, `:980`, `:996`, `:725-728` | [N11 §4.2](N11-subsistemas-combate.md#L911), [Revisão 01 §2.3](N11-subsistemas-combate.review.md) | memória |
| I-17 | **Cada bot ativado entra na lista estática `GClass628.List_0`, que nunca é esvaziada, e a lista guarda o `BotOwner`** (`BotPersonalStats.Init` → `AddBot`; `Owner` nunca é zerado). Retenção por bot até o fim do processo, entre raids. Peso por bot não medido (ideia: contar a lista no headless após várias raids). Candidato ao OOM do headless. | `BotPersonalStats.cs:125-126`; `GClass628.cs:9`, `:48`; `BotOwner.cs:967` | [N12 §6.4](N12-subsistemas-paz-itens-grupo.md#L1087), [§1](N12-subsistemas-paz-itens-grupo.md#L14) | memória
| I-18 | `BotFollower.BossFindAction` assina `OnPlayerDead` no jogador do chefe e nunca remove (il-index: inscrito e nunca removido): o chefe segura cada seguidor até sumir. O `OnBossDead` que o handler dispara não tem inscritos. | `BotFollower.cs:171`, `:234` | [N12 §6.2](N12-subsistemas-paz-itens-grupo.md#L1052) | memória
| I-19 | `BotPlayerFollowData.SetToFollow` deixa `Bots.OnPlayerRemove += method_0` sem remoção (remove os outros 3 eventos). Só no seguimento por sinalizador `AIFollowEvent`: raro. | `BotPlayerFollowData.cs:132`; `GClass72.cs:30-32` | [N12 §6.2](N12-subsistemas-paz-itens-grupo.md#L1052) | memória
| I-20 | ~~Suspeita de vazamento em `DeadBodyData` e `BotItemTaker`~~ **Não vazam:** o primeiro assina o `ShootData` do próprio bot (mesma vida); o segundo remove `GameWorld.OnThrowItem`/`OnTakeItem` no `Dispose` (`Delegate.Remove` compara alvo e método). | `DeadBodyData.cs:20`; `BotItemTaker.cs:155-156`, `:459-460` | [N12 §6.2](N12-subsistemas-paz-itens-grupo.md#L1052) | memória

## 2. Desempenho (custo por frame ou por evento)

| # | Achado | Código | Bloco | Temas |
|---|---|---|---|---|
| D-01 | `GetDecision` é chamado **todo frame** na maioria das decisões (as que sempre terminam); toda (re)decisão aloca a string do `ToString` do enum. ⚠️ ESTIMATIVA: ~1.800 strings/s com 30 bots a 60 FPS. | `AICoreAgentClass-1.cs:72-86` | [N01 C1–C2](N01-arquitetura-do-cerebro.md#L86), [§2.1](N01-arquitetura-do-cerebro.md#L74) | desempenho |
| D-02 | A estatística de decisão (`NodeSame`/`ReasonSame`) é código de depuração morto: patch seguro para cortar a string por decisão. | `GClass32.cs:184-200`, `:250-281` | [N03 C9](N03-ciclo-de-vida.md#L410) | desempenho, morto |
| D-03 | Helpers da camada-base: `TryMoveToEnemy` cria 2 `NavMeshPath` e calcula síncrono; `method_5` faz `Linecast`; `method_10` aloca por chamada. | `BaseLogicLayerSimpleAbstractClass.cs:30-52`, `:137-149`, `:223-237` | [N01 C5](N01-arquitetura-do-cerebro.md#L90) | desempenho |
| D-04 | Grude no NavMesh: ≥2 buscas + 1 raio **por bot andando, por frame**; perder o NavMesh vira teleporte (busca até 100 m). Maior custo fixo do movimento. | `BotMover.cs:631-665` | [N05a C5](N05a-movimento-giro-portas.md#L287), [§2.4](N05a-movimento-giro-portas.md#L85) | desempenho |
| D-05 | Pathfinding síncrono na thread principal, um `NavMeshPath` novo por pedido; plano B encadeia até dezenas de `CalculatePath` no mesmo frame. | `BotPathFinderClass.cs:501-535`, `:380-438` | [N06c C1](N06c-caminhos.md#L83), [§1](N06c-caminhos.md#L38) | desempenho |
| D-06 | Agendador de visão `AITaskManager` (0,1–0,6 s adaptado ao número de bots) **sem LOD**: bots dormindo ou longe olham no mesmo ritmo. | `AITaskManager.cs:175-186` | [N04a C1–C2](N04a-visao-e-sentidos.md#L150) | desempenho |
| D-07 | Visão por parte: até 5 partes × 3 testes (visão, fumaça, tiro) para os 6 inimigos mais próximos. Alvo de raios em lote (PoC Jobs). | `EnemyInfo` | [N06a C3](N06a-percepcao-do-inimigo.md#L234) | desempenho |
| D-08 | Audição: todo som vai para todo bot, só distância, sem paredes; Scav sem alvo aloca closure por som antes do teste de distância. | `BotHearingSensor` (`:50-76`) | [N06a C6](N06a-percepcao-do-inimigo.md#L237), [§8](N06a-percepcao-do-inimigo.md#L180) | desempenho, realismo |
| D-09 | `BotDogFight` faz `NavMesh.CalculatePath` por frame em combate a ≤3 m (via `End*`), alocando `corners`. | `BotDogFight.cs:86-136` | [N04b C9](N04b-mira-e-tiro.md#L512) | desempenho |
| D-10 | Busca de cobertura aloca muito por chamada (`CoverSearchData`, `HashSet`, `Stopwatch`, `StringBuilder`, um dado por ponto), fila O(n), recursão; camadas de combate buscam a cada 1 s. | `CoverPointMaster`, `GClass379`–`GClass394` | [N06b C7](N06b-cobertura.md#L176), [N07a C6](N07a-camadas-de-combate.md#L125) | desempenho |
| D-11 | Ir até o inimigo: escada de 6 tentativas, até 6 pedidos de caminho num chamado. | `BotMoveToEnemyData` | [N06d C2](N06d-perigo-procura-corrida-deitar.md#L110) | desempenho, tática |
| D-12 | Alocações recorrentes na percepção: `BotReportsDataClass` por inimigo visível, listas em `method_16`/`FindDangerEnemy`, `GClass582` por tiro de neutro, temporizador por perda de visão. | `BotEnemiesController`, `EnemyInfo` | [N06a C11](N06a-percepcao-do-inimigo.md#L242) | desempenho |
| D-13 | Alocações por pedido de caminho: `NavMeshPath`, arrays de esquinas, `LinkWays`, listas, strings descartadas. `CalcPath` do mover aloca um `NavMeshPath` por chamada. | `BotPathFinderClass`; `BotMover.cs:417-425` | [N06c C7](N06c-caminhos.md#L89), [N05a C11](N05a-movimento-giro-portas.md#L293) | desempenho |
| D-14 | 10 cérebros sobrescrevem `ManualUpdate` (por frame): Rogue com 4 checagens, Infected lendo o slot `Scabbard`, BTR apontando a torre para a cabeça do alvo, Predvestnik com rotina inerte (o flag que a liga nunca é escrito no arquivo). | `ExUsecBrainClass.cs:189`, `GClass324.cs:102`, `GClass354.cs:59`, `GClass361.cs:72`/`:110` | [N09 achado 1](N09-cerebros.md#L17) | desempenho |
| D-15 | Spawn: cada bot cria 67 nós + ~50 camadas de uma vez; pesa em ondas de spawn. | `BotActionNodesClass.cs:212-283` | [N01 §3](N01-arquitetura-do-cerebro.md#L95) | desempenho |
| D-16 | `Debug.Log` na patrulha da cabeça; `BotDifficultySettingsClass.UpdateManual`, `NearDoorData.Update` e `BotUnityEditorRunChecker` vazios por frame. | — | [N04a C7](N04a-visao-e-sentidos.md#L156), [N05a C7](N05a-movimento-giro-portas.md#L289), [N05b C9](N05b-memoria-tatica-subsistemas.md#L238) | desempenho, morto |
| D-17 | Exemplos de espalhamento de carga já usados: medicina 20 s, paz 2 s, pedidos 10 s (por `Id`); `ShallUseNow` de paz é barato. | — | [N05b C8](N05b-memoria-tatica-subsistemas.md#L237), [N08 C6](N08-paz-patrulha-loot-extracao.md#L107) | desempenho |
| D-18 | Ajuda (`GClass87`) monta `List_0` (laço por inimigos) a cada decisão e não usa; `Name` da `FightRequest` aloca a cada chamada. | `GClass87` (`:107-184`) | [N07b C6](N07b-reacoes-e-grupo.md#L111) | desempenho, defeito |
| D-19 | Nós são baratos por conta própria: 27 dos 85 com `UpdateNodeByBrain` próprio só chamam um subsistema; física/navegação direta só em `GClass201` e `GClass281` (`Linecast`), nos de depuração `GClass256`/`257` (`SamplePosition`) e nas classes-mãe `GClass208` (flanco) e `GClass236` (movimento tático), que calculam caminho (`NavMesh.CalculatePath`). O custo está nos subsistemas, não nos nós; `GoToPoint` ignora pedido de caminho repetido (ver [N06c §1](N06c-caminhos.md#L39)). | `GClass201.cs:34`; `GClass281.cs:215`; `GClass256.cs:44`; `GClass257.cs:56`; `GClass208.cs:183`; `GClass236.cs:204`, `:376` | [N10 achados 1 e 2](N10-nos.md#L17) | desempenho |
| D-20 | Checagem de minas em **todo frame de movimento** (46 chamadores do `GClass200<T>.method_0`). Barata longe de minas; com mina no voxel e caminho em andamento, sai sem temporizador em 2 pontos e aloca `new List<Vector3>()` a cada frame. | `GClass200-1.cs:20`, `:28`; `BotBewarePlantedMine.cs:94-97`, `:104-107`, `:112`, `:132-135` | [N11 §1](N11-subsistemas-combate.md#L26) | desempenho |
| D-21 | `TryPointGetting` (busca de ponto de ataque) ignora a trava de 1 s quando o bot está sem cobertura; chamado por nó, pode virar `GetCoverPointMain` por frame (a medir). | `BotAttackManager.cs:44`, `:61`; `GClass205.cs:106` | [N11 §1](N11-subsistemas-combate.md#L28) | desempenho |
| D-22 | `CallForSavages` percorre todos os bots da raid (no máximo a cada 5 s) e `WantCallForSavages` calcula o comprimento do caminho até o inimigo a cada 0,35 s. | `BotCallForHelp.cs:90`, `:95`, `:114-117` | [N11 §2](N11-subsistemas-combate.md#L36) | desempenho |
| D-23 | Loot vanilla: `BotDeadBodyWork.method_4` escolhe o corpo mais próximo a cada 3 s com cálculo de caminho (`FindPath`); `BotItemTaker.RefreshClosestItems` percorre só `ThrownItems` a cada 2 s (60 s se o item não cabe); `BotPriorityAxeTarget.FindTarget` faz laço duplo sobre `EnemyInfos` a cada 2 s. Sem medição. | `BotDeadBodyWork.cs:488-494`; `BotItemTaker.cs:192-218`; `BotPriorityAxeTarget.cs:100-114` | [N12 §6.5](N12-subsistemas-paz-itens-grupo.md#L1101) | desempenho

## 3. Defeitos vanilla (comportamento errado)

| # | Achado | Código | Bloco | Temas |
|---|---|---|---|---|
| B-01 | Na primeira troca para automático, a dispersão piora 50% para sempre. | `BotWeaponManager.cs:402-405` | [N04b C6](N04b-mira-e-tiro.md#L509), [§15](N04b-mira-e-tiro.md#L445) | defeito, realismo |
| B-02 | Supressão em lista presa no primeiro ponto. | `BotSuppressShoot` | [N04b C8](N04b-mira-e-tiro.md#L511) | defeito |
| B-03 | `PushAndSuppress`: supressão morta (`Bool_5` nunca escrito). | `GClass41` (`:27-103`) | [N07a C3](N07a-camadas-de-combate.md#L122) | defeito, tática |
| B-04 | Provável inversão em `EndSuppressStationary`; distância à granada medida do bot em `AvoidDanger.FindPoint`; `Debug.DrawRay` esquecido. | `GClass81` (`:100-130`) | [N07b C6](N07b-reacoes-e-grupo.md#L111) | defeito |
| B-05 | `GClass379.method_0` parece invertido; possível `NullReferenceException` em `CoverPointMaster.method_0`; penalidade por colega perto desligada. | `GClass379` (`:12-37`); `CoverPointMaster` (`:208-255`) | [N06b C8](N06b-cobertura.md#L177), [C4](N06b-cobertura.md#L173) | defeito |
| B-06 | Desvio de perigo não funciona quando só um lado tem caminho (condições impossíveis). | `BotPathFinderClass` | [N06c C5](N06c-caminhos.md#L87) | defeito |
| B-07 | Aviso de troca de esquina zerado no setter: quase nunca dispara. | `PathControllerClass.cs:192-223` | [N06c C6](N06c-caminhos.md#L88), [N02 §5.1](N02-classes-mae.md#L75) | defeito |
| B-08 | Granada: `RUN_AWAY_SQR` comparado com metros; `GoToPoint(null)` possível na fuga; `BotDangerArea.Dispose` não desbloqueia; bloqueio liga/desliga compartilhado pode prender. | `BotBewareGrenade` (`:96-146`); `BotDangerArea` (`:35-54`) | [N06d C4–C5](N06d-perigo-procura-corrida-deitar.md#L112), [C8](N06d-perigo-procura-corrida-deitar.md#L116) | defeito |
| B-09 | Patrulha escreve na configuração do bot (`CAN_CHOOSE_RESERV`); `GetLeader` com laço inalcançável; `method_17` perde clusters de valor igual. | `GClass133` (`:19-50`); `GClass117` | [N08 C7](N08-paz-patrulha-loot-extracao.md#L108) | defeito |
| B-10 | `GClass224.NotMovingCheck`: comparação sempre zero. | `GClass224.cs:22-44` | [N02 C5](N02-classes-mae.md#L115) | defeito, morto |
| B-11 | `TrySay` sem fila não fala (só BTR). | `BotTalk.cs:86-89` | [N05b C10](N05b-memoria-tatica-subsistemas.md#L239) | defeito |
| B-12 | ~~Tabela `00a` omitiu 2 camadas: ID 3 de `GClass315` e ID 10 de `GClass360`.~~ **Corrigido em 2026-11-01:** o script `tabela_cerebros_eft.py` aceitava só `owner` minúsculo (o `GClass360` usa `Owner`) e procurava o `method_0` só 8 linhas depois do `new` (o `GClass315` tem 13); a tabela agora tem 411 ocorrências (eram 409). | `GClass315.cs:56-67`; `GClass360.cs:109-110` | [N09](N09-cerebros.md) (tabela `00a` corrigida; ver `GClass315.cs:56-67` e `GClass360.cs:109-110`) | defeito |
| B-13 | Erros engolidos sem log: `try/catch` em `UpdateManual`, `Dispose` e na ativação (`ActiveFail`); controlador guarda até 10 exceções sem log. | `EFT/BotOwner.cs:1021-1078`; `AICoreControllerClass.cs:37-65` | [N03 C4](N03-ciclo-de-vida.md#L405) | defeito |
| B-14 | `GClass228` (`runToCover`) com ponto de cobertura dado corre **só enquanto abre a porta** e anda no resto (`Sprint(!flag)`, inverso dos outros nós). Afeta `GClass41` (PushAndSuppress) e `GClass159`. | `GClass228.cs:17`, `:41`; comparar `GClass226.cs:13-14` | [N10 achado 3](N10-nos.md#L17) | defeito, portas |
| B-15 | `OnBotStateChange` **nunca entrega `Disposed`**: `BotOwner.Dispose` zera o evento antes de mudar o estado. Quem se limpa por esse estado nunca roda: `BotCalledData.method_1` (ajudante preso ao chamador morto, recusa novos pedidos, `PanicType` não volta) e `GClass431.method_3` (`BossBoarSniper`). | `BotOwner.cs:723`, `:729`; `BotCalledData.cs:124-127`, `:190-196`; `GClass431.cs:60-66` | [N11 §1](N11-subsistemas-combate.md#L24), [Revisão 01 §3](N11-subsistemas-combate.review.md) | defeito, memória |
| B-16 | Supressão com metralhadora fixa **sempre para em 3 s** com `"noHit"`: `BotSuppressStationary.method_2` (único que escreve `LastHitTargetTime`) nunca é inscrito, só há o `-=`. | `BotSuppressStationary.cs:77`, `:86-92`; `GClass81.cs:117` | [N11 §1](N11-subsistemas-combate.md#L25) | defeito, tática |
| B-17 | Camada de emboscada do Tagilla (`GClass160`) devolve o `Peek()` da `DecisionQueue` e ninguém chama `Dequeue`: depois do 1º `EndOneMeleeAttack` de longe, fica em `attackMoving` (a confirmar em jogo). | `GClass459.cs:257-258`; `GClass160.cs:105-107` | [N11 §1](N11-subsistemas-combate.md#L27), [Revisão 02 §3](N11-subsistemas-combate.review-02.md) | defeito, tática |
| B-18 | 🔶 Sprint do bot que segue um jogador oscila: em sprint mantém ligado com o jogador perto e desliga com ele longe (4 s de sprint, 4 s de caminhada). Só no seguimento por sinalizador; não testado em jogo. | `BotPlayerFollowData.cs:94`, `:192`, `:204-212` | [N12 §6.6](N12-subsistemas-paz-itens-grupo.md#L1108) | defeito

## 4. Portas (relato do usuário, 2026-10-28)

| # | Achado | Código | Bloco | Temas |
|---|---|---|---|---|
| P-01 | O NavMesh trata porta fechada como passagem livre (`Carver_Closed` só ligado no editor). | `NavMeshDoorLink.cs` | [N06c §8.1](N06c-caminhos.md#L99) | portas, defeito |
| P-02 | O abridor só roda se o nó ativo chamar `UpdateDoorInteractionStatus` (6 nós vanilla + 2 ações do MoreBots); só detecta porta a <2 m cruzando o segmento até a esquina atual. Sem ele, `superFail` teleporta um passo à frente, possivelmente do outro lado. | `BotDoorOpener.cs:791-865`; `BotMover.cs:631-665` | [N06c §8.2](N06c-caminhos.md#L99) | portas, mods |
| P-03 | O vanilla nunca desliga a colisão com a porta; SAIN (1–1,25 s) e ORBIT desligam, e o bot atravessa a folha. Vanilla espera tempo fixo (`WAIT_DOOR_OPEN_SEC` = 2,5 s), sem olhar o ângulo. | `DoorInteractionStateClass.cs:100`; `BreachDoorStateClass.cs:32` | [N06c §8.3](N06c-caminhos.md#L99) | portas, SAIN, mods |
| P-04 | Ponto de interação ignora o lado de abertura (bot dentro do arco da folha em porta de puxar); folha só é recortada no NavMesh sem bot a <2 m; não existe "passo para trás". | `WorldInteractiveObject.cs:808-821`; `NavMeshDoorLink.cs:351-370` | [N06c §8.4](N06c-caminhos.md#L99) | portas, defeito |
| P-05 | Arrombar: sorteio por porta (PMC 55%) + teste da porta; 15 s sem mexer na porta aberta; meia velocidade perto de porta; entrada em cômodo curta (3 s, 0,75 m, olha os lados). | `BotDoorOpener.cs:455-483`, `:626-735` | [N05a C3–C4](N05a-movimento-giro-portas.md#L285) | portas, tática |
| P-06 | Só 5 nós da lista chamam `UpdateDoorInteractionStatus` direto (+ as filhas de `GClass200`); 7 nós de corrida consultam `CanRun` (`GClass226`, `227`, `234`, `242`, `253`, `254`, `256`) antes de correr; `dogFight` para perto de porta; ver também B-14. | `GClass191.cs:28`, `GClass281.cs:112`, `GClass286.cs:49`, `GClass287.cs:78`, `GClass304.cs:40`; `GClass203.cs:36` | [N10 achado 3 e tabela](N10-nos.md#L17) | portas |

## 5. Tática e comportamento

| # | Achado | Código | Bloco | Temas |
|---|---|---|---|---|
| T-01 | Dois `GClass236` por bot sorteiam correr/parar **a cada caminho novo**, por qualquer código: a corrida definida por um mod pode ser sobrescrita. | `GClass236.cs:156-175` | [N02 C1](N02-classes-mae.md#L111), [§5.1](N02-classes-mae.md#L75) | tática, mods |
| T-02 | `BotsGroup` já compartilha inimigos, pontos de busca, limite de quem procura e tática de grupo: reaproveitar como fonte de dados. | `BotsGroup.cs` | [N03 C1](N03-ciclo-de-vida.md#L402) | tática |
| T-03 | Cada checagem de visão pode trocar a tática do bot (ataque/emboscada), passando por cima do grupo; sob fogo → emboscada com volta automática. | `LookSensor`; `BotTacticData` | [N04a C3](N04a-visao-e-sentidos.md#L152), [N05b C4](N05b-memoria-tatica-subsistemas.md#L233) | tática |
| T-04 | Ao ganhar alvo, o bot avisa todos os bots a 100 m, de qualquer grupo (comunicação "telepática"). | `BotMemoryClass.cs:614-627` | [N05b C2](N05b-memoria-tatica-subsistemas.md#L231) | tática, realismo |
| T-05 | Granada no cômodo do inimigo já existe (portais, 10 m do inimigo, 50 m do bot). | `BotGrenadeToPortal.cs:52-59` | [N05b C5](N05b-memoria-tatica-subsistemas.md#L234) | tática |
| T-06 | Pedidos de grupo existem e estão subutilizados (supressão e porta sem chamador). | `BotRequestController` | [N05b C6](N05b-memoria-tatica-subsistemas.md#L235), [N07b C3](N07b-reacoes-e-grupo.md#L108) | tática |
| T-07 | Sono (`StandBy`) é o único LOD: binário, a cada 10 s, teleporta para a cobertura sem caminho; não corta o cérebro nem a visão. | `BotStandBy.cs:136-163`, `:189-198` | [N05b C7](N05b-memoria-tatica-subsistemas.md#L236), [N03 C3](N03-ciclo-de-vida.md#L404) | tática, desempenho |
| T-08 | Bots não colidem entre si; desvio só no mesmo voxel. Cortex precisa de reserva de espaço em portas e corredores. | `EFT/BotOwner.cs:619-626`; `BotMover.cs:233-241` | [N03 C6](N03-ciclo-de-vida.md#L407), [N05a C6](N05a-movimento-giro-portas.md#L288) | tática |
| T-09 | Procura = andar até a última posição conhecida, sem fatiar canto; "o mais perto vai, o outro para". | `BotSearchData` (`:74-122`) | [N06d C1](N06d-perigo-procura-corrida-deitar.md#L109) | tática |
| T-10 | PMC solo usa a camada do Scav; PMC em grupo usa guarda-costas centrado no chefe; coordenação quase nula. | `GClass39`; `GClass141` | [N07a C1](N07a-camadas-de-combate.md#L120), [C7](N07a-camadas-de-combate.md#L126) | tática |
| T-11 | PMC não investiga som nem perigo sem inimigo (`withSearch: false`); Scav investiga. | `GClass348.cs:69`, `GClass350.cs:69`, `GClass349.cs:66` | [N08 C1](N08-paz-patrulha-loot-extracao.md#L102) | tática |
| T-12 | "Atirar já" depende de `AddTime < 5 s` e o inimigo entra na lista no spawn: quase nunca dispara. | `GClass39` | [N07a C2](N07a-camadas-de-combate.md#L121) | tática, defeito |
| T-13 | Scav não ataca inimigo longe sem ser atacado há 120 s; "flanco" = trocar de posição depois de 5 s atirando. | — | [N07a C4–C5](N07a-camadas-de-combate.md#L123) | tática |
| T-14 | `AvoidDanger` (80) fica acima de todo o combate: a hospedeira do Cortex deve ficar abaixo dela. | — | [N07b C1](N07b-reacoes-e-grupo.md#L106) | tática, mods |
| T-15 | Ajuda e ataque em grupo usam regras do Killa (8 m / 22 m / 40 s), zigue-zague e separação de 2 m. | `GClass87` (`:107-184`) | [N07b C2](N07b-reacoes-e-grupo.md#L107) | tática |
| T-16 | Loot em grupo só tem líder com `BossGroup`; extração com anti-travamento (25–60 s); Scav só sai sem testemunha a 50 m. | `GClass117`; `Class103` (`:56-80`) | [N08 C2](N08-paz-patrulha-loot-extracao.md#L103), [C4–C5](N08-paz-patrulha-loot-extracao.md#L105) | tática |
| T-17 | Pânico só em paz (agachar domina); deitar com regras boas; zigue-zague para a cobertura. | `BotLay` (`:234-274`); `BotRun` | [N06d C3](N06d-perigo-procura-corrida-deitar.md#L111), [C6–C7](N06d-perigo-procura-corrida-deitar.md#L114) | tática |
| T-18 | Pontos de cobertura trazem parede, altura, espiar, inclinar, cômodo e grafo de vizinhos; busca "primeiro que passa ganha"; sai da cobertura com 1 tiro levado. | `GroupPoint`; `GClass394` (`:53-69`) | [N06b C2–C5](N06b-cobertura.md#L171) | tática |
| T-19 | Rede de núcleos atravessada em profundidade: primeiro caminho achado, não o mais curto; teleporte sem caminho ou após 5 falhas. | `BotPathFinderClass` (`:537-627`) | [N06c C2–C3](N06c-caminhos.md#L84) | tática, desempenho |
| T-20 | Escolha do alvo = o mais perto que dá para acertar, sem noção de ameaça; supressão é por grupo. | `BotEnemyChooser`; `GroupInfo` | [N06a C5](N06a-percepcao-do-inimigo.md#L236), [C9](N06a-percepcao-do-inimigo.md#L240) | tática |
| T-21 | Nós pré-criados guardam temporizadores entre usos (sem reset ao voltar à decisão): `GClass201` (5 s), `GClass276` (1,5, 2 e 3 s), `GClass291` (2 s), `GClass298` (5 e 10 s) e `GClass287` (`Float_0`). Tabela decisão → nó completa (93 decisões, 67 no spawn) no N10 §3. | `GClass201.cs:80`; `GClass276.cs:144`; `BotActionNodesClass.cs:12-283` | [N10 achado 6 e tabela](N10-nos.md#L17) | tática |

## 6. Realismo (mira, percepção, movimento)

| # | Achado | Código | Bloco | Temas |
|---|---|---|---|---|
| R-01 | O vanilla **cancela dano** de bot em humano (cabeça além de 3 m, andando, transição, pós-corrida, 2 primeiros tiros além de 95 m). O SAIN desliga. | — | [N06a C1](N06a-percepcao-do-inimigo.md#L232) | realismo, SAIN |
| R-02 | `EnemyPart` é por jogador alvo, compartilhada entre bots; `CanShoot` e ponto de mira sobrescritos por cada bot. | `EnemyPart` | [N06a C2](N06a-percepcao-do-inimigo.md#L233) | realismo, defeito |
| R-03 | Medidor de visibilidade (enche com o tempo, folhagem atrasa) e reações de primeiro contato são bom modelo; manter. | `EnemyInfo` | [N06a C4](N06a-percepcao-do-inimigo.md#L235), [C8](N06a-percepcao-do-inimigo.md#L239) | realismo |
| R-04 | Mira atual: reação por ângulo e distância, giro suave, assentar com o tempo, susto, erros de propósito; recálculo a cada 2–3 puxadas dá o ritmo de rajadas. | `BotAimingClass` (`:470-478`) | [N04b C2](N04b-mira-e-tiro.md#L505), [C5](N04b-mira-e-tiro.md#L508) | realismo |
| R-05 | Modelo antigo de mira (`GClass530`): círculo de precisão, disciplina de tiro, recuo real; incompleto e desligado pelos dados do servidor. | `GClass530` | [N04b C3](N04b-mira-e-tiro.md#L506), [§9](N04b-mira-e-tiro.md#L281) | realismo |
| R-06 | Pânico da mira morto (`Panic` sem chamador). | `BotAimingClass.cs:441-444` | [N04b C4](N04b-mira-e-tiro.md#L507) | realismo, morto |
| R-07 | Andando, o bot pode olhar para qualquer lado; correndo, não. `Sprint(true)` perde o alvo da mira. | `EFT/BotOwner.cs:648-656` | [N05a C1](N05a-movimento-giro-portas.md#L283), [N03 C7](N03-ciclo-de-vida.md#L408) | realismo, tática |
| R-08 | Giro horizontal limitado (270°/s), vertical instantâneo. | `BotSteering` | [N05a C2](N05a-movimento-giro-portas.md#L284) | realismo |
| R-09 | `BotTilt` desfaz qualquer lean após 1,5 s (±5° fixos). | `BotTilt.cs:44-52` | [N04a C6](N04a-visao-e-sentidos.md#L155) | realismo |
| R-10 | Levar tiro ou ouvir som gera ponto de busca com erro proporcional à distância (a 40 m, ±10 m). | `BotMemoryClass` | [N05b C3](N05b-memoria-tatica-subsistemas.md#L232), [N06a C7](N06a-percepcao-do-inimigo.md#L238) | realismo |
| R-11 | A chance de ignorar tripwire (`CHANCE_TO_IGNORE_TRIPWIRE`) é sorteada de novo a cada frame enquanto há mina no voxel: na prática o bot quase nunca a ignora por muito tempo. | `BotBewarePlantedMine.cs:104-107` | [N11 §1](N11-subsistemas-combate.md#L26) | realismo |
| R-12 | Os **primeiros tiros num alvo errados de propósito** dependem do contador `BotPersonalStats.targetStats`: `ShootToTarget` roda a cada tiro **sem** `IsEnable`, e `GetShootByTarget` alimenta `BAD_SHOOTS_OFFSET` na mira. Quem descartar o `BotPersonalStats` (a telemetria nunca liga) precisa substituir esse contador. | `BotPersonalStats.cs:196-204`; `BotAimingClass.cs:646`, `:696-699`; `GClass605.cs:630` | [N12 §6.3](N12-subsistemas-paz-itens-grupo.md#L1077), [N04b](N04b-mira-e-tiro.md#L127) | realismo, Cortex

## 7. Integração com mods (BigBrain, SAIN, Waypoints, ICM, Fika)

| # | Achado | Código | Bloco | Temas |
|---|---|---|---|---|
| X-01 | **P5 do BigBrain confirmado no código:** o agente passa o `Data` da decisão anterior ao nó; o `CustomLogicWrapper` faz cast forçado e lança `InvalidCastException` depois de `suppressFire`/`runToCover`/`holdPosition`/`attackMovingFlank` vanilla. Efeito em jogo a confirmar. | `references/spt-bigbrain/Internal/CustomLogicWrapper.cs:20`; `AICoreAgentClass-1.cs:72-86` | [N01 §4](N01-arquitetura-do-cerebro.md#L108), [N02 C4](N02-classes-mae.md#L114) | mods, defeito |
| X-02 | `FindPoint` (busca de cobertura) é roteado pela camada ativa; com a hospedeira do Cortex ativa, granada, artilharia, BTR e caminho caem no fallback. | `BaseBrain.cs:51-58` | [N01 C6](N01-arquitetura-do-cerebro.md#L91), [N06b C6](N06b-cobertura.md#L175) | mods |
| X-03 | `CalcActionNextFrame` só força o fim da decisão se a camada ativa for BSG; `DecisionChanged` solta a arma estacionária. | `BaseBrain.cs:68-71` | [N01 C3–C4](N01-arquitetura-do-cerebro.md#L88) | mods |
| X-04 | Pontos de interceptação usados por mods: `PreActivate` (SAIN), `method_10` (SAIN, UNTAR, Waypoints), `method_11` (SAIN), `UpdateManual` (ICM). | `EFT/BotOwner.cs:589-609`, `:938-998` | [N03 C8](N03-ciclo-de-vida.md#L409) | mods, SAIN |
| X-05 | O SAIN não substitui a mira vanilla (usa `BotAimingClass` como esqueleto, troca 7 pontos + `Shoot`); com ele, o recuo vanilla é calculado e descartado, e o `Shoot` pula 4 efeitos; `GClass605` é cópia da mira. | `BotAimingClass`; `GClass605` | [N04b C1](N04b-mira-e-tiro.md#L504), [C11–C12](N04b-mira-e-tiro.md#L514) | SAIN, desempenho |
| X-06 | Nenhum mod intercepta a visão vanilla; o SAIN faz visão própria e ainda chama `CheckLookEnemy`: hipótese de custo dobrado. | `LookSensor`; `EnemyInfo` | [N04a C4](N04a-visao-e-sentidos.md#L153), [N06a C12](N06a-percepcao-do-inimigo.md#L243) | SAIN, desempenho |
| X-07 | SAIN e ORBIT pulam o mover vanilla. | `BotMover` | [N05a C8](N05a-movimento-giro-portas.md#L290) | SAIN, mods |
| X-08 | O Waypoints aceita caminho parcial no `FindPath`: conferir se reduz teleportes e o plano B. | — | [N06c C4](N06c-caminhos.md#L86) | mods |
| X-09 | Transações de inventário de bot (NVG, itens jogados) passam pela rede; sincronização de abates. | — | [N04a C8](N04a-visao-e-sentidos.md#L157), [N05b C1](N05b-memoria-tatica-subsistemas.md#L230) | Fika |

## 8. Código morto (inventário de corte)
Listas completas nos blocos: [N04b C10](N04b-mira-e-tiro.md#L513) (mira antiga, `ShootDone` desenha a cada bala), [N05a C7](N05a-movimento-giro-portas.md#L289) (largada suave), [N05b C9](N05b-memoria-tatica-subsistemas.md#L238) (`SetSilence`, `BodyFound`…), [N06a C10](N06a-percepcao-do-inimigo.md#L241), [N06b C9](N06b-cobertura.md#L178), [N06c C8](N06c-caminhos.md#L90), [N06d C8](N06d-perigo-procura-corrida-deitar.md#L116), [N07a C8](N07a-camadas-de-combate.md#L127), [N08 C7](N08-paz-patrulha-loot-extracao.md#L108), [N01 §5b](N01-arquitetura-do-cerebro.md#L133) (`GetAllLAyersName`, `AICoreControllerClass.method_0` sem chamadores), [N11 §1](N11-subsistemas-combate.md#L29) (`BotNeutralsCheskData.ManualUpdate`, `BotFlashGrenade.ShallShoot` — tiro às cegas sob flash nunca usado —, `BotSuppressGrenade.Init(Vector3, …)`), [N12 §6](N12-subsistemas-paz-itens-grupo.md#L1026) (`BotHealingBySomebody.ManualUpdate`, `BotFollower.Update` e `OnBossDead`, a telemetria do `BotPersonalStats` com `KillTarget` e `method_0`).

## 9. Bosses, seguidores, eventos e zumbis (N13–N17, catálogo enxuto)
| # | Achado | Código | Bloco | Temas |
|---|---|---|---|---|
| Z-01 | Todas as 91 camadas de boss/evento/zumbi usam as mesmas decisões do PMC/Scav (`BotLogicDecision`) e os mesmos nós; nenhuma é alvo de patch de mod conhecido. O Cortex as deixa no vanilla. | — | [N13](N13-bosses-goons-tagilla-killa.md), [N14](N14-bosses-seguidores-partisan.md), [N15](N15-bosses-zryachiy-kolontay.md), [N16](N16-seitas-eventos-zumbis.md) | mods |
| Z-02 | O Partisan classifica o inimigo (`EBossPartisanEnemyType`: `BadSavage`, `ZeroSavage`) e escolhe a camada por tipo e por quantidade (`EnemiesAtClosestsZone() > 1`); 9 camadas, prioridades de 50 a 110. Padrão de **tática por tipo de inimigo**. | `GClass121.cs:111-131`, `GClass128.cs:175-194`, `GClass131.cs:157-` | [N14](N14-bosses-seguidores-partisan.md) | tática |
| Z-03 | Movimento furtivo (`moveStealthy`) e minas (`plantMine`) são decisões do jogo que só o Partisan usa; a mina adia 30 s sob fogo e limpa o cache se o inimigo andou mais de 80 m. | `GClass123.cs:214-219`, `GClass130.cs:267-274` | [N14](N14-bosses-seguidores-partisan.md) | tática, realismo |
| Z-04 | O Killa conta inimigos a menos de 45 m e com diferença de altura menor que 5 m (`KILLA_DITANCE_TO_BE_ENEMY_BOSS`, `KILLA_Y_DELTA_TO_BE_ENEMY_BOSS`) para mudar de comportamento; lista reaproveitada, sem alocar. | `GClass62.cs:108-126`; `BotGlobalsBossSettings.cs:115-121` | [N13](N13-bosses-goons-tagilla-killa.md) | tática |
| Z-05 | O BigPipe avisa os outros bots de artilharia (`BotEventHandler.ArtilleryStart`) antes de suprimir, a cada 60 s. | `GClass63.cs:55-65` | [N13](N13-bosses-goons-tagilla-killa.md) | tática |
| Z-06 | O Kolontay reage com camada de prioridade 77 quando o inimigo está na `AreaId` do chefe (tática por zona). | `GClass114.cs:92-` | [N15](N15-bosses-zryachiy-kolontay.md) | tática |
| Z-07 | O Zryachiy deita, rasteja e **se teletransporta entre coberturas** (`lay`, `crawl`, `teleportToCover`); decisões do jogo pouco usadas. | `GClass170.cs`, `GClass172.cs` | [N15](N15-bosses-zryachiy-kolontay.md) | realismo |
| Z-08 | `Class102` (`InfectedWaitLayer`, prioridade 90) devolve sempre `false` em `ShallUseNow`: camada registrada e nunca ativa. | `Class102.cs:51` | [N16](N16-seitas-eventos-zumbis.md) | morto |
| Z-09 | Há camadas de teste (`GClass164`, `GClass165`, cérebro `BossTest`) e a camada de debug de ID 1000 (`GClass71`, decisões `debug*`) no jogo final. | `GClass164.cs`, `GClass165.cs`, `GClass71.cs` | [N16](N16-seitas-eventos-zumbis.md) | morto |
| Z-10 | O Knight inscreve `OnLayerChangedTo` e não remove, mas o publicador é o cérebro do próprio bot: sem vazamento. O Tagilla Ambush percorre todos os `BotOwners` a cada 4 s por boss (irrelevante). | `GClass80.cs:317`; `GClass160.cs:48-61` | [N13](N13-bosses-goons-tagilla-killa.md) | memória, desempenho |
| Z-11 | Os zumbis (Halloween) usam o cérebro `GClass324` (`ShortName` calculado em runtime: `InfectedSlow`/`Fast`/`Shooting`; o `00a` mostra `None`) e um raio de busca do evento (`TargetPointSearchRadiusLimit`); modos `Slow`, `Fast`, `Shooting`. O Cortex não pode capturar os cérebros de evento ao filtrar por `ShortName`. | `GClass98.cs`, `Class101.cs:82-` | [N16](N16-seitas-eventos-zumbis.md) | mods, tática |
| Z-12 | Flag de depuração `DEBUG_ALWAYS_NOASK_HEAL = true` ligado no jogo final: o Sanitar nunca pede cura a outro (`healByAnother` forçado a `false`). | `GClass146.cs:111`, `:852` | [N17](N17-classes-mae-bosses.md) | defeito, morto |
| Z-13 | Formação de seguidores por ângulo: o seguidor `i` de `n` fica a `i/n × 360°` em torno do chefe, a distância aleatória. Padrão barato de formação. | `GClass51.cs:85-105` | [N17](N17-classes-mae-bosses.md) | tática |
| Z-14 | O golpe corpo a corpo do Kolontay aplica `AddMisfireEffect(5f)` na arma do inimigo a menos de 10 m (no máximo a cada 4 s); o Zryachiy aplica dano de bala direto no colisor da cabeça do alvo, sem projétil. | `GClass109.cs:54-66`; `GClass168.cs:95-129` | [N17](N17-classes-mae-bosses.md) | tática, realismo |
| Z-15 | A contagem de inimigos do Killa (45 m, 5 m de altura, 3 s de cache) é repetida na base do Tagilla; nas 16 classes-mãe toda inscrição de evento é desfeita no `Dispose`. | `GClass157.cs:33-59`; `GClass102.cs:78`/`:114`; `GClass146.cs:223-225`/`:1013-1015`; `GClass168.cs:65`/`:210` | [N17](N17-classes-mae-bosses.md) | memória, tática |

## 10. Verificação independente das afirmações de maior peso (2026-11-01)
Cada item foi relido no código, sem usar o texto dos blocos. Resultado: nenhuma afirmação foi desmentida; três ganharam uma nuance (I-06, D-04, T-01).

| # | Resultado | Prova |
|---|---|---|
| I-01 | ✅ Confirmado: `RemoveNodeController` só faz `Add` em `HashSet_1`; o `Update` remove cada item dele de `HashSet_0` **todo frame** e nunca esvazia `HashSet_1`. | `AICoreControllerClass.cs:27-49` |
| I-06 | ✅ com nuance: existe um `CustomNavigationPoint` por (ponto de grupo × bot) (`Childs.Add(botOwnerId, ...)`), mas o dicionário é **recriado em `InitForGame`** (`GroupPoint.cs:190`). Logo a cópia dura **até o fim da raid**, não "para sempre"; cresce com cada bot que nasce e não encolhe quando ele morre. | `GroupPoint.cs:179`, `:190` |
| I-17 | ✅ Confirmado também **em jogo** (BotMeter): `retained` cresceu de 11 para 37 numa raid sem SAIN e sem ORBIT. | protocolo de teste §13 |
| D-04 | ✅ com nuance: a cascata de até 4 `NavMesh.SamplePosition` (100 m) é o caminho de **falha/teleporte** (`method_4`, chamado em `:583` após `superFail`); o caminho normal usa `method_8`/`method_10` (1 `SamplePosition` de 0,2–0,4 m + 1 `Raycast` de 0,2 m). **Custo medido pelo BotMeter: `mover` = 0,016 a 0,067 ms/frame para 10 a 11 bots acordados em média**: o item é estrutural, não o maior custo. | `BotMover.cs:555-583`, `:631-665`, `:750-770` |
| D-06 | ✅ Confirmado: `RegularTasks` do `LookSensor` com `Class284(0.1f, 10, 0.6f)`. | `AITaskManager.cs:175-186` |
| T-01 | ✅ com nuance: o sorteio de correr/parar roda a **cada troca de esquina** do caminho (`onPathCornerChanged`), não só a cada caminho novo. | `GClass236.cs:150-172` |
| T-04 | ✅ Confirmado: com alvo visto há menos de 5 s, percorre **todos** os bots da raid e avisa os que estão a menos de `SDIST_TO_DELIVER_INFO_WHEN_ENEMY`, de qualquer grupo. | `BotMemoryClass.cs:614-628` |
| T-07 | ✅ Confirmado: o `StandBy` leva o bot à cobertura mais próxima a cada 15 s e **teleporta** se o caminho não completa. | `BotStandBy.cs:136-165` |
| B-01 | ✅ Confirmado: na primeira troca para automático, `ScatteringPerMeter *= AUTOMATIC_FIRE_SCATTERING_COEF` (uma vez, guardado em `IsScatteringFixed`, e permanece). O valor do coeficiente não foi lido. | `BotWeaponManager.cs:399-407` |
| X-01 | ✅ Confirmado: `CustomLogicWrapper.UpdateNodeByBrain` faz o cast forçado `(CustomLayer.ActionData)data`; se a decisão anterior deixou outro tipo de `GClass26` (ex.: `GClass31`, usada por `runToCover`), lança `InvalidCastException`. Efeito em jogo ainda a confirmar. | `references/spt-bigbrain/Internal/CustomLogicWrapper.cs:18-21`; `GClass159.cs:179`, `GClass41.cs:72` |
| D-01 | ❔ Não verificável pelas linhas citadas: `:72-86` mostra só o despacho por dicionário; a alocação da string do `ToString` fica fora dessa faixa. |  |
| B-12 | ✅ Era um erro real do nosso script; corrigido (ver a linha B-12). |  |

**Cruzamento com as medições do BotMeter** (host, 10 a 11 bots acordados em média, 0,45 a 0,52 ms de IA por frame no total): `brain` 0,23 a 0,26 ms (o maior), `vision` 0,12 a 0,14 ms, `mover` 0,02 a 0,07, `path` 0,01 a 0,06, `hearing` 0,015 a 0,02. As chamadas mais caras isoladas foram `brain` 245 a 280 ms, `hearing` 119 a 208 ms e `path` 6 ms. Leitura: o custo médio está no tick de decisão (`brain`) e na visão; o pior caso de audição (D-08) e do tick de decisão são os que geram picos.

## Manutenção
- Ao aprovar um bloco, acrescentar as conclusões dele aqui, com o próximo número do tema.
- Linhas de doc (`#L…`) valem para a versão aprovada; se um bloco for editado, conferir os links.
- Revisão de fato: não apagar a linha; marcar ~~riscado~~ com link para a correção.
