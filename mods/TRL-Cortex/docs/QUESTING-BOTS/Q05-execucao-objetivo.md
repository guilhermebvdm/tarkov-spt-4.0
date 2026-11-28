---
title: QuestingBots — Q05 — Execução do objetivo: ir, portas, alavanca, emboscada e caminho
mod: QuestingBots 0.11.0
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (formato profundo)
---

# QuestingBots — Q05 — Execução do objetivo: ir, portas, alavanca, emboscada e caminho

> Fonte: `mods/SPTQuestingBots/original` (caminhos relativos a essa pasta). Lista: [`Q05-lista-arquivos.txt`](Q05-lista-arquivos.txt). Inventário: [`Q05-inventario-membros.md`](Q05-inventario-membros.md) (23 arquivos, 3512 linhas, 24 tipos).
> Liga com: Q02 (ações e camadas), Q04 (passos), O04 (motor e portas do ORBIT), perguntas §10 e §11.
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **Cada tipo de passo é uma ação pequena.** Muitas reaproveitam uma ação pronta do jogo: emboscar usa "segurar posição", e plantar usa "deitar".
- **Alavanca da D-2: meio caminho.** Os bots acionam a alavanca e depois acampam a saída, mas nenhuma quest faz o bot sair por ali. A corrente de pré-requisitos existe, a extração no fim não.
- **Chave no container seguro.** Sem chave, o bot ganha uma por sorteio, e o PMC a recebe no container seguro. É a mesma ideia que você teve.
- **Caminho incompleto tem escada de decisão:** tentar mesmo assim, procurar porta trancada, aceitar "perto o bastante" ou desistir.
- **Bot preso resolve sozinho:** pula, escala, troca de objetivo. Depois de 8 vezes, larga as quests. Combina com a sua regra.
- **Teleporte existe em dois lugares, nenhum de resgate.** Um é rota de quest no Labyrinth. O outro devolve à malha um bot a até 2 m dela.
- **FIKA:** porta e alavanca usam o caminho sincronizado, de propósito. É o caminho que o ORBIT não usou ao destrancar.
- **Defeito mais visível:** o passo de abrir portas chama a ação de fechar. Afeta 3 quests do Labyrinth.

## 2. Respostas às perguntas do bloco

1. **Como executa cada tipo de passo?** §3.
2. **A alavanca da D-2 tem ligação com a extração?** Só em parte: ela libera quests de acampar a saída, mas o bot não extrai por ali (§4).
3. **Como trata porta, chave e bot preso?** §5, §6 e §7.
4. **O que faz a ação de teleporte?** Atravessa um trecho de rota em 2 quests do Labyrinth. Não é resgate (§8).

## 3. Passos — `BotObjectiveLayer`, `BotObjectiveManager`, `GoToObjectiveAction`, `AmbushAction`, `SnipeAction`, `HoldAtObjectiveAction` e `PlantItemAction`

`BotObjectiveLayer` (`Client/BotLogic/Objective/BotObjectiveLayer.cs:16`) traduz o passo em ação (`trySetNextAction`, `Client/BotLogic/Objective/BotObjectiveLayer.cs:80`). `BotObjectiveManager` (`Client/Components/BotObjectiveManager.cs:22`) guarda a tarefa atual do bot.

| Passo | Ação | Base do jogo | O bot faz |
|---|---|---|---|
| Andar | `GoToObjectiveAction` (`Client/BotLogic/Objective/GoToObjectiveAction.cs:17`) | Nenhuma | Vai ao ponto |
| Segurar | `HoldAtObjectiveAction` (`Client/BotLogic/Objective/HoldAtObjectiveAction.cs:13`) | `search` (`Client/BotLogic/Objective/HoldAtObjectiveAction.cs:20`) | Ronda perto do ponto |
| Emboscar | `AmbushAction` (`Client/BotLogic/Objective/AmbushAction.cs:11`) | `holdPosition` (`Client/BotLogic/Objective/AmbushAction.cs:18`) | Fica parado olhando |
| Tiro de longe | `SnipeAction` (`Client/BotLogic/Objective/SnipeAction.cs:10`) | Igual à emboscada | Igual, mas ainda ouve |
| Plantar | `PlantItemAction` (`Client/BotLogic/Objective/PlantItemAction.cs:10`) | `lay` (`Client/BotLogic/Objective/PlantItemAction.cs:14`) | Deita pelo tempo do plantio |

**Plantar é teatro.** Nenhum item é plantado: o bot deita, espera e conclui. Exatamente o que `simulacao-quests-e-objetivos-raid.md` chama de plantio falso.

**Olhar de onde veio.** Em emboscada e plantio, sem direção definida, o bot olha para a última quina do caminho (`TryLookToLastCorner`, `Client/BotLogic/Objective/PlantItemAction.cs:43`). Barato e humano: é de lá que a ameaça tende a vir.

**Tempo de emboscada não corre em combate** (`PauseActionElapsedTime`, `Client/BotLogic/Objective/AmbushAction.cs:41`). Igual à ideia de O2-C3.

**Emboscada ignora som.** Parado no ponto, o bot pede para não ouvir (`TrySetIgnoreHearing`, `Client/BotLogic/Objective/AmbushAction.cs:102`), senão o SAIN o tira de lá. O tiro de longe mantém a audição.

**Quando parar é proibido.** `IsAllowedToTakeABreak` (`Client/Components/BotObjectiveManager.cs:365`) barra saque e reagrupamento, e até a decisão de lutar, durante segurar, emboscar, atirar de longe, teleportar, acionar alavanca e mexer em portas. `IsAllowedToInvestigate` (`Client/Components/BotObjectiveManager.cs:384`) tem lista parecida. Com o SAIN, quem tira o bot é a camada de combate, que fica acima. Sem o SAIN, não conferi.

**Saque ao concluir.** `UpdateLootingBehavior` (`Client/Components/BotObjectiveManager.cs:433`) força ou impede o saque por um tempo.

`BotObjectiveManagerFactory` (`Client/Controllers/BotObjectiveManagerFactory.cs:10`) acha o gerente de cada bot.

## 4. Alavancas — `ToggleSwitchAction`

`ToggleSwitchAction` (`Client/BotLogic/Objective/ToggleSwitchAction.cs:13`) vai ao ponto, consegue chave se preciso e aciona (`TryExecuteInteraction`, `Client/BotLogic/Objective/ToggleSwitchAction.cs:113`). Se alguém já acionou, conclui sem fazer nada (`DesiredDoorState`, `Client/BotLogic/Objective/ToggleSwitchAction.cs:95`).

**A corrente da D-2, em `rezervbase.json`:**

| Quest | Exige | Faz | Nota |
|---|---|---|---|
| D2 Switch | Alavanca desligada | Liga a alavanca principal | 35 |
| D2 Extract Switch | Alavanca ligada e 7 min de raid | Aciona a segunda alavanca | 25 |
| D2 Extract Camping | Alavanca ligada e 5 min de raid | Emboscada em 3 pontos | 20 |
| D2 Entrance Camping | Alavanca ligada e 5 min de raid | Emboscada na entrada | 20 |

Existe também a corrente da porta hermética, e outras parecidas em Interchange e Labs.

**Resposta à sua pergunta.** A ligação existe nos dados, e só até certo ponto: o bot liga a alavanca, e isso abre quests que levam bots à saída para **acampar**. Nenhuma delas manda o bot **sair** por ali. O passo de extrair (`RequestExtract`) aparece uma única vez nas 751 quests: "Marked Room Rush", em Customs.

Nem a escolha de saída do mod olha alavanca (Q04 §5). Na prática, os bots abrem a D-2 para quem chegar depois e ficam de tocaia. É um comportamento bom para o jogador encontrar, mas não é o seu plano.

**Para o Cortex:** a forma é a certa. Pré-requisito em dados, com passos em sequência, e uma quest destravando a outra. O que falta é o último elo: "alavanca ligada, esperar, sair pela D-2". Isso entra no plano com pré-requisito (O5-C9 e perguntas §10).

## 5. Portas e chaves — `UnlockDoorAction`, `AbstractWorldInteractiveObjectInteractionAction`, `AbstractInteractWithNearbyDoorsAction`, `CloseNearbyDoorsAction`, `OpenNearbyDoorsAction` e `InteractiveObjectHelpers`

**Quando destranca.** Só se o caminho ficou incompleto a até 25 m do fim (`tryFindLockedDoorToOpen`, `Client/BotLogic/Objective/GoToObjectiveAction.cs:251`), ou se o objetivo pede uma porta específica. De fábrica, só PMC (`isAllowedToUnlockDoors`, `Client/BotLogic/Objective/GoToObjectiveAction.cs:218`).

**Chave por sorteio.** `AbstractWorldInteractiveObjectInteractionAction` (`Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:15`) faz:

1. Se a porta não tem chave e pode ser arrombada, arromba (`DoesWorldInteractiveObjectNeedToBeBreached`, `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:110`).
2. Se o bot tem a chave, usa.
3. Sem chave, sorteia (`ChanceOfHavingKey`, `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:151`): 25% de fábrica, 50% em quest real. Quest pode forçar (`ForceUnlock`, `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:138`).
4. Se o sorteio passa, **cria uma chave de verdade** (`TryGiveKeyToBot`, `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:172`). Para PMC, ela vai primeiro para o container seguro (`SecuredContainer`, `Client/Helpers/ItemHelpers.cs:174`).
5. Se falha, o objetivo falha e sai da lista do bot.

**É a sua regra da perguntas §11, já feita.** A chave no container seguro explica o bot abrir a porta, e o jogador não saqueia uma chave de graça, porque o jogo esconde esse container dos outros (`HiddenFromOthers`, `EFT.InventoryLogic/InventoryController.cs:144`). Só vale para PMC: nos outros tipos, a chave vai para a mochila ou o colete. Diferença: lá o motivo é a quest, e na sua regra é o saque.

**Detalhes que importam.** Sem carregar o modelo da chave, a animação falha (`MustWaitForKeyBundleToLoad`, `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:197`). Depois de abrir, a quest pausa 5 s, para a malha atualizar (`PauseRequest`, `Client/BotLogic/Objective/UnlockDoorAction.cs:148`). `UnlockDoorAction` (`Client/BotLogic/Objective/UnlockDoorAction.cs:14`) ainda marca a porta como aberta mesmo sem certeza (`ReportUnlockedDoor`, `Client/BotLogic/Objective/UnlockDoorAction.cs:151`), senão o bot tenta arrombar para sempre. O uso gasta a chave (`NumberOfUsages`, `Client/Helpers/InteractiveObjectHelpers.cs:138`).

**Ponto para abrir.** `GetDoorInteractionPosition` (`Client/Helpers/InteractiveObjectHelpers.cs:76`) recua do centro da porta em direção ao bot, para ele ficar do lado certo.

**Caminho sincronizado.** `InteractiveObjectHelpers` (`Client/Helpers/InteractiveObjectHelpers.cs:15`) leva toda interação por `ExecuteInteractionResult` (`Client/Helpers/InteractiveObjectHelpers.cs:197`), e o comentário do autor diz que isso é obrigatório para o FIKA (`vmethod_1`, `Client/Helpers/InteractiveObjectHelpers.cs:218`). O FIKA sobrescreve esse método para enviar a interação. É o modelo para a obrigação OO3, e o que o ORBIT não fez ao destrancar (O4-C4).

⚠️ **Exceção:** se uma alavanca volta sozinha ao estado original, o mod força o estado (`SetDoorState`, `Client/Helpers/InteractiveObjectHelpers.cs:245`). Escrever direto foge do caminho sincronizado. O comentário cita o Labyrinth. Não testei em coop.

**Portas em volta.** `AbstractInteractWithNearbyDoorsAction` (`Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:16`) percorre as portas do raio e usa a rotina do jogo (`Interact`, `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:120`).

⚠️ **Abrir chama fechar.** No passo de abrir, a camada pede a ação de fechar (`setNextAction`, `Client/BotLogic/Objective/BotObjectiveLayer.cs:160`). `OpenNearbyDoorsAction` (`Client/BotLogic/Objective/OpenNearbyDoorsAction.cs:8`) existe e está mapeada (`OpenNearbyDoorsAction`, `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:77`), mas nunca é chamada. Quem roda é `CloseNearbyDoorsAction` (`Client/BotLogic/Objective/CloseNearbyDoorsAction.cs:8`). O passo aparece em 3 quests do Labyrinth: o bot fecha as portas abertas em vez de abrir as fechadas, ou conclui sem fazer nada.

## 6. Caminho — `BotPathData`, `BotPathUpdateNeededReason`, `StaticPathData`, `QuestPathFinder`, `BotPathingHelpers` e `NavMeshHelpers`

**O mod calcula, o jogo anda.** `BotPathData` (`Client/Models/Pathing/BotPathData.cs:25`) pede a rota à malha (`CreatePathSegment`, `Client/Helpers/BotPathingHelpers.cs:30`) e entrega as quinas ao motor do jogo (`GoToByWay`, `Client/Helpers/BotPathingHelpers.cs:60`).

**Recalcula só quando precisa.** `CheckIfUpdateIsNeeded` (`Client/Models/Pathing/BotPathData.cs:46`) devolve um motivo (`BotPathUpdateNeededReason`, `Client/Models/Pathing/BotPathData.cs:15`): alvo mudou, caminho parcial após 5 s, ou outro mod trocou a rota. Boa prática de custo.

**Escada do caminho incompleto.** Em `tryMoveToObjective` (`Client/BotLogic/Objective/GoToObjectiveAction.cs:113`):

| Ordem | Situação | Decisão |
|---|---|---|
| 1 | Longe do fim do caminho, mais de 10 m (`MaxNavMeshPathError`, `Client/BotLogic/Objective/GoToObjectiveAction.cs:166`) | Vai mesmo assim |
| 2 | Falta até 25 m e pode destrancar | Procura a porta |
| 3 | A menos de 2 m do objetivo (`ObjectiveReachedNavMeshPathError`, `Client/BotLogic/Objective/GoToObjectiveAction.cs:200`) | Conta como feito |
| 4 | Nada disso | Falha (`FailObjective`, `Client/BotLogic/Objective/GoToObjectiveAction.cs:212`) |

Essa escada é melhor que "caminho incompleto, desiste". Comentário do autor: "às vezes eu também me perco, quem sou eu para julgar".

**Rotas costuradas.** Onde a malha está partida, `StaticPathData` (`Client/Models/Pathing/StaticPathData.cs:13`) guarda trechos conhecidos entre pontos de passagem escritos à mão. `QuestPathFinder` (`Client/Components/QuestPathFinder.cs:15`) os calcula ao iniciar (`findStaticPaths`, `Client/Components/QuestPathFinder.cs:69`) e emenda trechos (`addCombinedPaths`, `Client/Components/QuestPathFinder.cs:158`). Com caminho parcial, `updateCorners` (`Client/Models/Pathing/BotPathData.cs:153`) tenta chegar ao início de um desses trechos. Quests com esses pontos: 12 em Lighthouse, 8 em Reserve e 5 em Ground Zero. É outra forma de atacar a ilha de malha (O2-C5).

⚠️ **Teste que nunca dispara.** Se outro mod trocou a rota, o código deveria recalcular quando o bot andou, mas usa `requiresUpdate` (`Client/Models/Pathing/BotPathData.cs:130`) com um "e" sobre um valor que já é falso. Nunca recalcula. Só reaplica a rota antiga.

⚠️ **Três vezes o mesmo eixo.** `minExtent` (`Client/Helpers/NavMeshHelpers.cs:27`) deveria comparar largura, comprimento e altura, mas compara `x` três vezes. `NavMeshHelpers` (`Client/Helpers/NavMeshHelpers.cs:14`) serve à grade de pontos do Q04. Efeito pequeno.

`BotPathingHelpers` (`Client/Helpers/BotPathingHelpers.cs:14`) ainda lê campos ofuscados por nome.

## 7. Bot preso

Regra central em `GoToPositionAbstractAction`:

| Tempo sem andar 2 m | Reação |
|---|---|
| 6 s | Pula (`MinTimeBeforeJumping`, `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:281`) |
| 8 s | Tenta escalar (`TryVaulting`, `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:315`) |
| 20 s | Conta 1 e troca de objetivo (`TryChangeObjective`, `Client/Components/BotObjectiveManager.cs:293`) |
| 8 vezes | Larga as quests e deixa o grupo (Q03 §4.7) |

Concluir um objetivo zera a conta (`StuckCount`, `Client/Components/BotObjectiveManager.cs:285`). O bot que desiste continua no mapa, com a IA do jogo.

**Combina com a sua decisão (perguntas §11):** bot resolve sozinho, sem teleporte de resgate. É mais simples que as sete vigias do ORBIT (O5-C4). Falta o seu último recurso validado, de ir a outro ponto de spawn. O defeito do seguidor preso está em Q03 §5.

## 8. Teleporte — `TeleportAction`

`TeleportAction` (`Client/BotLogic/Objective/TeleportAction.cs:13`) anda até o ponto e move o bot (`Teleport`, `Client/BotLogic/Objective/TeleportAction.cs:109`). Só existe em 2 quests do Labyrinth, como trecho da rota da câmara. Não é resgate.

**Existe um segundo teleporte, menor.** Com caminho inválido e bot a até 2 m da malha, `BotPathData` o devolve para a malha (`Teleport`, `Client/Models/Pathing/BotPathData.cs:88`). Ele não olha se alguém vê. Decisão do usuário: por enquanto conta como teleporte, e o Cortex não usa (perguntas §11).

## 9. Corrida — `BotSprintingController` e `BotOwnerSprintPatch`

`BotOwnerSprintPatch` (`Client/Patches/BotOwnerSprintPatch.cs:13`) desvia o pedido de corrida de todo bot com gerente do mod para o `BotSprintingController` (`Client/Models/BotSprintingController.cs:13`). Ele para com 10% de fôlego e só volta com 50% (`ManualUpdate`, `Client/Models/BotSprintingController.cs:40`), com 3 s entre mudanças. É a folga do Q3-C4 aplicada ao fôlego.

`CanSprintToObjective` (`Client/Components/BotObjectiveManager.cs:330`) corta a corrida perto do objetivo.

## 10. Motor: o jogo ou próprio (Q2-C8)

| | QuestingBots | ORBIT (O04) |
|---|---|---|
| Quem calcula a rota | O mod | O mod |
| Quem anda | Motor do jogo | Motor próprio, no caminho de controle humano |
| Porta | Rotina do jogo, chave pelo caminho sincronizado | Receita própria, destrancar fora do caminho sincronizado |
| Bot preso | Pula, escala, troca de objetivo | Escada longa, com teleporte |
| Movimento | Mais "de bot" | Mais humano |
| Risco | Limites do jogo | Conviver com o motor original, portas e colisão por conta própria |
| Código | Pouco | Muito |

**Recomendação revista em 2026-11-06: um motor próprio do Cortex, para paz e combate.** A versão anterior deste trecho sugeria começar pelo motor do jogo, dizendo que o combate precisava dele. Isso estava errado: o SAIN desliga esse motor em combate (S08 §1 e §11). Dos três mods, só o QuestingBots fica no motor do jogo.

Motivos, todos de blocos já aprovados:

- **Custo fixo:** por bot andando, por frame, o motor do jogo faz ao menos 2 buscas na malha e 1 raio físico (N05a, C5).
- **Teleporte:** ao perder a malha, o motor do jogo teleporta o bot, com busca de até 100 m, e o buscador de caminho também teleporta (N05a §2.4 e N06c). Isso bate de frente com a regra de "sem teleporte".
- **Costura:** um motor para a paz e outro para o combate é o tipo de emenda que o Cortex quer eliminar.

**Decidido pelo usuário em 2026-11-06:** motor próprio. Detalhes em [perguntas §15](../perguntas-para-depois.md).

## 11. FIKA

- **Tudo roda no host,** junto com os bots.
- **Porta e alavanca:** pelo caminho que o FIKA envia (§5). Falta testar em coop.
- **Chave criada no host:** risco a testar. O FIKA manda o id da chave junto com a interação (`FikaPlayer`, linha 1368), e essa chave nasceu só no host. Não conferi o que o convidado faz ao receber um id que não conhece. Fica para o Q06, que tem `ItemHelpers`, e para o bloco do FIKA.

## 12. Diferenças dos forks

O `modded` é igual ao `original` nos 23 arquivos.

## 13. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| Q5-C1 | Ações pequenas sobre ações prontas do jogo. | **Aproveitar a lógica**. |
| Q5-C2 | Plantar como teatro: deitar pelo tempo certo. | **Aproveitar a lógica**. |
| Q5-C3 | Olhar para a última quina. | **Aproveitar a lógica**. |
| Q5-C4 | Corrente de pré-requisitos com alavanca. | **Aproveitar a lógica**, com o elo de sair pela D-2 (O5-C9, perguntas §10). |
| Q5-C5 | Chave por sorteio no container seguro. | **Aproveitar a lógica**: é a regra da perguntas §11, com motivo de saque. |
| Q5-C6 | Pausa após destrancar, até a malha atualizar. | **Aproveitar a lógica**. |
| Q5-C7 | Carregar o modelo da chave antes da animação. | **Aproveitar a lógica**. |
| Q5-C8 | Interação pelo caminho sincronizado. | **Aproveitar a lógica**: cumpre OO3. |
| Q5-C9 | Escada do caminho incompleto. | **Aproveitar a lógica**. |
| Q5-C10 | Recalcular só com motivo. | **Aproveitar a lógica**. |
| Q5-C11 | Rotas costuradas onde a malha está partida. | Avaliar com O2-C5: pontos à mão têm a licença da perguntas §14. |
| Q5-C12 | Bot preso: pular, escalar, trocar, desistir. | **Aproveitar a lógica** na regra de progresso (O5-C4). |
| Q5-C13 | Fôlego com folga. | **Aproveitar a lógica**. |
| Q5-C14 | Abrir chama fechar. | Evitar: teste por tipo de passo. |
| Q5-C15 | Estado de alavanca escrito direto. | Evitar: cumprir OO3. |
| Q5-C16 | Teste de rota que nunca dispara e eixo repetido. | Evitar: teste das regras de caminho. |
| Q5-C17 | Devolver bot à malha, até 2 m. | Por enquanto, não usar: conta como teleporte (usuário, 2026-11-06). Rediscutir se der problema. |
| Q5-C18 | Motor do jogo ou próprio. | **Decidido:** motor próprio, único para paz e combate (perguntas §15). |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `BotOwnerSprintPatch`

`typeof(BotOwner).GetMethod(nameof(BotOwner.Sprint), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPrefix`

### `AbstractInteractWithNearbyDoorsAction`

`desiredInteractionType` · `interactIfLocked` · `nearbyDoors` · `targetDoor` · `interactionPosition` · `wasStuck` · `Start` · `Stop` · `tryGoToPosition` · `tryUpdateTargetDoor` · `tryFindNextOpenDoor`

### `AbstractWorldInteractiveObjectInteractionAction`

`FAKE_STASH_NAME` · `DesiredInteractionType` · `DesiredWorldInteractiveObject` · `interactIfLocked` · `random` · `keyComponent` · `bundleLoader` · `wasStuck` · `Start` · `Stop` · `WorldInteractiveObjectExistsForQuestStep` · `DoesWorldInteractiveObjectNeedToBeUnlocked` · `IsWorldInteractiveObjectAllowedToBeUnlocked` · `DoesBotHaveCorrectKey` · `TryGoToWorldInteractiveObject` · `TryExecuteInteraction`

### `AmbushAction`

`allowedToIgnoreHearing` · `isIgnoringHearing` · `Start` · `Stop`

### `BotObjectiveLayer`

`GetName` · `GetNextAction` · `IsCurrentActionEnding` · `IsActive`

### `GoToObjectiveAction`

`wasStuck` · `unlockDebounceTimer` · `unlockDebounceTime` · `Start` · `Stop` · `tryMoveToObjective` · `isAllowedToUnlockDoors` · `tryFindLockedDoorToOpen` · `ensureRequiredDoorIsOpen`

### `HoldAtObjectiveAction`

`maxWanderDistance` · `wasStuck` · `Start` · `Stop`

### `PlantItemAction`

`Start` · `Stop`

### `TeleportAction`

`teleportTargetPosition` · `wasStuck` · `Start` · `Stop` · `Update` · `tryGoToPosition`

### `ToggleSwitchAction`

`Start` · `Stop` · `Update`

### `UnlockDoorAction`

`interactionPosition` · `Start` · `Stop` · `InteractionComplete`

### `BotObjectiveManager`

`IsInitialized` · `IsQuestingAllowed` · `StuckCount` · `PauseRequest` · `BotSprintingController` · `BotMonitor` · `BotPath` · `DoorToOpen` · `botOwner` · `assignment` · `lastAssignment` · `exfiltrationPoint` · `timeSpentAtObjectiveTimer` · `botQuestBuilder` · `LookToPosition` · `TargetPosition` · `IsJobAssignmentActive` · `HasTeleportingAssignment` · `HasCompletePath` · `DoorIDToUnlockForObjective` · `InteractionPositionForDoorToUnlockForObjective` · `MustUnlockDoor` · `CurrentQuestAction` · `MinElapsedActionTime` · `ChanceOfHavingKey` · `MaxDistanceForCurrentStep` · `ForceUnlock` · `PrioritizeQuestingOverFollowing` · `WaitTimeAfterCompleting` · `TimeSpentAtObjective` · `DistanceToObjective` · `DistanceFromLastObjective` · `IsCloseToObjective` · `StartJobAssigment` · `ReportIncompletePath` · `RetryPath` · `TimeSinceJobAssigmentStarted` · `ToString` · `Init` · `updateBotType` · `CloneCurrentJobAssignment` · `SetObjective` · `CompleteObjective` · `FailObjective` · `TryChangeObjective` · `UnlockDoor` · `DoorIsUnlocked` · `StopQuesting` · `CanSprintToObjective` · `GetCurrentQuestInteractiveObject` · `DoesBotWantToExtract` · `SetExfiliationPointForQuesting` · `DistanceToExfiltrationPointForQuesting` · `VectorToExfiltrationPointForQuesting` · `setInitialObjective`

### `QuestPathFinder`

`Clear` · `GetStaticPaths` · `FindStaticPathsForAllQuests`

### `BotObjectiveManagerFactory`

`botObjectiveManagers` · `Clear` · `GetObjectiveManager` · `GetOrAddObjectiveManager`

### `BotPathingHelpers`

`pathPointsField` · `pathIndexField` · `GetOrAddNavMeshObstacle` · `FollowPath` · `GetCurrentPath` · `HasSamePathTargetPosition` · `TrySetSlowAtTheEnd` · `GetCurrentPathCornerPosition` · `GetCurrentPathCornerIndex` · `GetCurrentPathLastPoint` · `GetCurrentPathTargetPoint` · `IsPathComplete` · `IsSamePath`

### `InteractiveObjectHelpers`

`DesiredDoorState` · `OppositeDoorState` · `GenerateKey` · `GetInteractionResult` · `InteractWithWorldInteractiveObject` · `RaiseUnlockEvent` · `EnsureDoorStateChanged`

### `NavMeshHelpers`

`GetNavMeshTestPoints` · `FindPointsOnNavMesh`

### `BotSprintingController`

`IsSprinting` · `staminaLimits` · `debounceTime` · `nextAllowedSprintTime` · `ExternalUpdate` · `trySprint` · `sprint`

### `BotPathData`

`DistanceToTarget` · `ClearPath` · `ForcePathRecalculation` · `GetDistanceToFinalPoint`

### `StaticPathData`

`StartPosition` · `TargetPosition` · `Status` · `ReachDistance` · `PathLength` · `LastSetTime` · `IsInitialized` · `HasPath` · `TimeSinceLastSet` · `RecalculatePath` · `Clone` · `GetReverse` · `Append` · `Prepend` · `IsComplete` · `GetMissingDistanceToTarget` · `CombineWithPath` · `SetCorners`
