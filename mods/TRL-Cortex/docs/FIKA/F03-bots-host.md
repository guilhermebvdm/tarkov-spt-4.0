---
title: FIKA — F03 — Bots no host: FikaBot, inventário de bot, BotStateManager e CoopHandler
mod: Fika.Core 2.3.9 (fork em uso: modded-V4-teste-sync 2.10.6)
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (formato profundo)
---

# FIKA — F03 — Bots no host: FikaBot, inventário de bot, BotStateManager e CoopHandler

> Fonte: `mods/FIKA/original/Fika-Plugin/Fika.Core`. Lista: [`F03-lista-arquivos.txt`](F03-lista-arquivos.txt). Inventário: [`F03-inventario-membros.md`](F03-inventario-membros.md) (17 arquivos, 2604 linhas).
> Fork: `modded-V4-teste-sync` 2.10.6 (§9).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **O FIKA não desliga bot por distância.** O `BotStateManager` não liga nem desliga bot. Ele faz duas coisas: chama a atualização de todos os bots a cada frame e manda a posição deles pela rede.
- **O convidado copia o "ligado e desligado" do host.** Se algo no host desliga o objeto de um bot, o bot some na tela do convidado. Se religa, ele volta. Para o Cortex isso é decisivo: um LOD que desligue o objeto do bot faz o bot sumir para os amigos.
- **O "relógio" dos bots continua sendo o mesmo do jogo.** O jogo chama a atualização dos bots a cada frame. O FIKA só mudou quem faz a chamada.
- **Tudo que o bot faz no inventário vai para os convidados.** Pegar, guardar, largar e trocar item viram um pacote de operação. Mas o pacote sai **antes** de o host conferir se a operação vale. Se o host recusar, o convidado aplica uma operação que não aconteceu.
- **Fala de bot chega ao convidado**, com ou sem headless.
- **Tiro de convidado em bot, no host, só faz o bot reagir.** O dano vem por outro pacote, que é do F04. Explosão, mina e tiro de atirador de elite são calculados no host.
- **O FIKA trava o tiro do bot por 0,7 s depois de encher carregador**, para os números dos itens não se desencontrarem na rede.
- **Convidado vira inimigo dos bots** quando o host o inscreve no controlador. O jogo recusa essa inscrição em silêncio se o convidado ainda não estiver registrado como vivo. O fork corrige isso esperando até 5 s.
- **Quando o host apaga um bot**, o convidado recebe dois avisos, "desligou" e depois "apagou", e limpa o personagem.

## 2. Respostas às perguntas do bloco

1. **O que o `FikaBot` muda no bot do jogo?** §3.
2. **O `BotStateManager` liga e desliga bots por distância? Como conversa com o LOD do Cortex?** Não liga nem desliga. §4.
3. **Como o inventário do bot chega aos convidados?** ← N04a-C8. §5.
4. **O que o convidado vê quando um bot é apagado no host?** ← B01 e D01. §6. A troca de corpo por mochila fica no F10, que trata de corpos.

## 3. O bot do FIKA — `FikaBot`

`FikaBot` (`FikaBot.cs:29`) é o personagem de bot no host. Herda do `FikaPlayer`, o personagem de rede do FIKA, e não do personagem comum do jogo.

**Criação.** `CreateBot` (`FikaBot.cs:48`):

1. Monta o inventário próprio do FIKA (`BotInventoryController`, `FikaBot.cs:67`) e o emissor de pacotes (`BotPacketSender`, `FikaBot.cs:70`).
2. Monta a vida com envio de rede (`BotHealthController`, `FikaBot.cs:75`) e começa de mãos vazias (`EmptyHandsController`, `FikaBot.cs:80`).
3. Marca como IA (`PlayerAIDataClass`, `FikaBot.cs:83`) e cria o controle de ocultar o modelo fora da tela (`LocalPlayerCullingHandlerClass`, `FikaBot.cs:89`). No headless, esse controle fica desligado (`SetMode`, `FikaBot.cs:94`).
4. Avisa os inscritos que o bot nasceu (`OnPlayerSpawned`, `FikaBot.cs:103`).

**O que muda em relação ao bot do jogo:**

- **Visível sempre no headless.** `IsVisible` (`FikaBot.cs:32`) responde verdadeiro no headless ou com o bot na tela (`OnScreen`, `FikaBot.cs:36`). No headless, todo bot conta como visível. ⚠️ Para o Cortex: no headless, a visibilidade do modelo não serve como teste de LOD.
- **Sem som no headless.** `InitAudioController` (`FikaBot.cs:133`) e `CreateSpeechSource` (`FikaBot.cs:141`) não rodam no headless.
- **Fala vai para a rede.** No headless, `OnPhraseTold` (`FikaBot.cs:157`) só manda a fala (`PhrasePacket`, `FikaBot.cs:164`). No host comum, chama a versão do `FikaPlayer` (`base`, `FikaBot.cs:170`), que toca a fala e também a envia (`OnPhraseTold`, `FikaPlayer.cs:1284`; `PhrasePacket`, `FikaPlayer.cs:1291`).
- **Tiro.** `ApplyShot` (`FikaBot.cs:211`) passa o dano pela armadura e guarda a arma que acertou (`_lastWeaponId`, `FikaBot.cs:241`).
- **Explosão na armadura.** `ApplyExplosionDamageToArmor` (`FikaBot.cs:256`) reparte o dano entre as peças.
- **Troca de arma.** `Proceed` (`FikaBot.cs:277`) cria o controlador de arma do bot e, se der certo, avisa a rede (`ProceedPacket`, `FikaBot.cs:410`).
- **Fogo cego cancelado.** Quando a interação de mãos muda, `SendHandsInteractionStateChanged` (`FikaBot.cs:387`) zera o fogo cego (`SetBlindFire`, `FikaBot.cs:391`).
- **Morte.** `OnDead` (`FikaBot.cs:293`) mostra o aviso de chefe morto e tira o bot da lista de bots do jogo coop (`Bots`, `FikaBot.cs:315`).
- **Morte por companheiro.** `OnBeenKilledByAggressor` (`FikaBot.cs:174`) dá experiência compartilhada (`HandleSharedExperience`, `FikaBot.cs:195`). Com quests compartilhadas, conta a morte para o jogador local (`HandleTeammateKill`, `FikaBot.cs:204`).

**Ligar, desligar e destruir.** São os três avisos de estado que vão para os convidados:

- `OnEnable` (`FikaBot.cs:325`) manda `EnableBot` (`FikaBot.cs:333`).
- `OnDisable` (`FikaBot.cs:342`) manda `DisableBot` (`FikaBot.cs:350`).
- `OnDestroy` (`FikaBot.cs:359`) manda `DisposeBot` (`FikaBot.cs:373`) e tira o bot do `CoopHandler` (`Players`, `FikaBot.cs:382`).

Os três só saem com o jogo no estado `Started`, que é o da raid em andamento (`Status`, `HostGameController.cs:752`).

**Peças pequenas do bot:**

- `BotFirearmController` (`BotFirearmController.cs:7`) aponta a arma para onde o bot olha (`WeaponDirection`, `BotFirearmController.cs:9`).
- `BotPlayerBridge` (`BotPlayerBridge.cs:8`) liga as partes do corpo ao bot. Seu `ApplyShot` (`BotPlayerBridge.cs:41`) aplica dano só nestes casos:
  - explosão, mina ou atirador de elite (`Landmine`, `BotPlayerBridge.cs:43`);
  - tiro do jogador local ou de outra IA (`IsYourPlayer`, `BotPlayerBridge.cs:48`).

  Tiro de convidado só gera a reação (`ShotReactions`, `BotPlayerBridge.cs:53`). O dano real vem do pacote de dano do convidado (F04).
- `BotHealthController` (`BotHealthController.cs:11`) sempre envia a vida (`_sendNetworkSyncPackets`, `BotHealthController.cs:15`). `ShouldSend` (`BotHealthController.cs:23`) escolhe o que vai: efeitos, vida de cada parte, parte destruída e força dos efeitos. A morte vai pelo pacote de corpo (`SetupCorpseSyncPacket`, `BotHealthController.cs:46`). O resto vai como `HealthSyncPacket` (`BotHealthController.cs:53`).

## 4. O relógio e a posição dos bots — `BotStateManager`

**O jogo original.** O controlador de bots se inscreve sozinho no laço da partida (`BotsController.Init`, conferido no il-index). A cada frame, roda `method_0` (`BotsController.cs:304`): artilharia, núcleo da IA (`AICoreController`, `BotsController.cs:307`), fumaça, tarefas e a atualização de cada bot (`UpdateByUnity`, `BotsController.cs:310`).

**O FIKA.** Tira essa inscrição (`UpdateByUnity`, `HostGameController.cs:607`) e entrega o controlador ao `BotStateManager` (`AssignBotsController`, `HostGameController.cs:612`). O `Update` dele (`BotStateManager.cs:68`) roda o laço do host (`_controller`, `BotStateManager.cs:70`) e o mesmo `method_0` (`BotStateManager.cs:71`). Continua sendo a cada frame. Para o Cortex, nada muda no ritmo. Só muda quem chama.

**Posição pela rede.** No mesmo `Update`, a cada `1 / SendRate` segundo (`_updatesPerTick`, `BotStateManager.cs:61`), `SendBatchStates` (`BotStateManager.cs:81`) junta o estado de todos os bots num pacote:

- cada bot escreve o seu (`WriteState`, `BotStateManager.cs:94`);
- quando passa do tamanho máximo de um pacote, envia e começa outro (`MaxMTU`, `BotStateManager.cs:88`);
- o envio sai por `BatchSendStates` (`BotStateManager.cs:118`).

Bot desligado não escreve nada: o emissor fica mudo entre `OnDisable` (`BotPacketSender.cs:48`) e `OnEnable` (`BotPacketSender.cs:43`) (`_sendPackets`, `BotPacketSender.cs:66`). O estado inclui se o bot está andando, lido do animador (`IsMoving`, `BotPacketSender.cs:20`).

**A lista.** `AddBot` (`BotStateManager.cs:41`) e `RemoveBot` (`BotStateManager.cs:51`) mantêm a lista. O próprio gerente se inscreve na morte e na destruição de bot para tirar da lista (`OnPlayerDeath`, `BotStateManager.cs:29`), e cancela as inscrições ao ser destruído (`OnDestroy`, `BotStateManager.cs:125`).

**Liga e desliga por distância?** Não. Nenhum código do FIKA desliga objeto de bot. O único `SetActive(false)` aplicado a bot é o do convidado copiando o host (`SetActive`, `FikaClient.Callbacks.cs:411`). Se outro mod desligar o objeto de um bot no host, `OnDisable` avisa a rede e o bot some no convidado.

**Encaixe com o LOD do Cortex:**

- Desligar o objeto do bot é proibido. O bot some para os amigos e para de mandar posição.
- O LOD tem que reduzir o trabalho do cérebro e manter o objeto ligado.
- Medir o custo por bot vale igual com e sem FIKA, porque o laço é o mesmo `method_0`.

## 5. Inventário do bot pela rede — `BotInventoryController` e `HostInventoryController`

**Bot.** `BotInventoryController` (`BotInventoryController.cs:19`) herda o inventário base do FIKA. Toda operação passa por `vmethod_1` (`BotInventoryController.cs:65`):

1. Envia a operação para todos (`InventoryPacket`, `BotInventoryController.cs:71`).
2. Espera um frame se o bot estiver vivo (`Task.Yield`, `BotInventoryController.cs:94`).
3. Só então confere se ela pode rodar (`vmethod_0`, `BotInventoryController.cs:105`). Se não puder, ela falha só no host.

⚠️ **Defeito:** a operação é enviada **antes** da conferência. Se o host recusar, o convidado aplica uma operação que no host não aconteceu, e o inventário do bot fica diferente nas duas máquinas. Hipótese não medida: pode explicar item que aparece em dois lugares.

**Responde à N04a-C8** (NVG guardada, itens jogados): sim, tudo que o bot faz no inventário vai para os convidados como operação, inclusive guardar e jogar item.

**Exceções no bot:**

- **Arame plantado** não vai como operação: `PlantTripwire` (`BotInventoryController.cs:78`) roda só no host (`SimulatePlantTripwire`, `BotInventoryController.cs:80`). Como o arame chega ao convidado fica para o F10.
- **Busca em container** do bot é local (`vmethod_2`, `BotInventoryController.cs:119`), com o controle de busca de bot, que conhece tudo (`BotSearchControllerClass`, `BotInventoryController.cs:36`).
- O bot não tem limite de descarte (`HasDiscardLimits`, `BotInventoryController.cs:21`).

**Jogador do host, para comparar.** `HostInventoryController` (`HostInventoryController.cs:21`) faz o contrário: confere primeiro (`vmethod_0`, `HostInventoryController.cs:165`) e só depois envia (`InventoryPacket`, `HostInventoryController.cs:169`). Ficam fora do envio (`RunHostOperation`, `HostInventoryController.cs:106`):

- item de quest pego ou guardado (`QuestItem`, `HostInventoryController.cs:112`);
- busca em container (`SearchContentOperationResultClass`, `HostInventoryController.cs:145`);
- serviço de comerciante (`GClass3493`, `HostInventoryController.cs:155`).

**Resposta do host ao convidado.** Quando o host roda uma operação pedida por um convidado, `HandleResult` (`InventoryOperationHandler.cs:44`) devolve "deu certo" ou "falhou" (`OperationCallbackPacket`, `InventoryOperationHandler.cs:52`). Na falha, manda também um pedido de ressincronia dos números de item (`ResyncInventoryIdPacket`, `InventoryOperationHandler.cs:55`).

**Pools.** Os ajudantes de operação vêm de pools (`BotInventoryOperationHandlerPool`, `Create`, `BotInventoryOperationHandlerPool.cs:14`) e voltam limpos (`ReturnHandler`, `BotInventoryOperationHandlerPool.cs:28`). Falha de operação de bot só gera aviso no log (`HandleResult`, `BotInventoryOperationHandlerBase.cs:34`).

**Carga e descarga rápidas não são para bot.** As opções de carga instantânea e rápida ficam no inventário base (`_instantLoad`, `BaseInventoryController.cs:28`; `LoadMagazine`, `BaseInventoryController.cs:38`; `UnloadMagazine`, `BaseInventoryController.cs:100`). O bot herda esse inventário, mas não passa por elas. Pelo il-index, só a tela de inventário chama a carga e a descarga de carregador. O bot enche carregador pelo próprio cérebro: `method_1` (`BotReload.cs:618`) procura carregadores ao alcance (`GetReachableItemsOfTypeNonAlloc`, `BotReload.cs:635`) e enche um por um (`method_2`, `BotReload.cs:646`).

## 6. Bot apagado no host — o que o convidado vê

**Caminhos de apagar.** `DespawnBot` (`HostGameController.cs:342`) é usado pelo comando de console (`DespawnBot`, `FikaCommands.cs:268`). Ele chama `BotDespawn` (`HostGameController.cs:150`), que devolve o objeto ao pool (`ReturnToPool`, `HostGameController.cs:155`). Mods de despawn costumam fazer o mesmo pelo pool.

**O que o pool faz com o bot.** `ReturnToPool` (`AssetPoolObject.cs:120`) leva ao `ReturnToPool` do objeto (`ReturnToPool`, `AssetPoolObject.cs:244`). Esse método destrói os componentes registrados para limpeza (`RegisteredComponentsToClean`, `AssetPoolObject.cs:257`; `DestroyImmediate`, `AssetPoolObject.cs:265`) e desliga o objeto (`SetActive`, `AssetPoolObject.cs:282`). O personagem é um desses componentes: o jogo o registra ao criar (`RegisteredComponentsToClean`, `Player.cs:28480`). Assim, devolver o bot ao pool destrói o `FikaBot`. A Unity chama `OnDisable` e depois `OnDestroy`, que mandam `DisableBot` e `DisposeBot`.

**No convidado.** `OnBotStatePacketReceived` (`FikaClient.Callbacks.cs:357`) trata os três avisos:

- `DisableBot` (`FikaClient.Callbacks.cs:404`) esconde o bot.
- `EnableBot` (`FikaClient.Callbacks.cs:389`) mostra de novo.
- `DisposeBot` (`FikaClient.Callbacks.cs:368`) religa, descarta e devolve ao pool (`ReturnToPool`, `FikaClient.Callbacks.cs:378`).

Resultado: o bot some na hora para o convidado. O host ignora esses avisos se receber de volta (`DisposeBot`, `FikaServer.Callbacks.cs:407`).

**Para o Cortex:**

- Apagar bot pelo pool funciona no coop.
- Apagar só o cérebro (`BotOwner`) sem devolver o objeto deixa o personagem parado no convidado.
- Apagar fora da raid em andamento (estado diferente de `Started`) não avisa ninguém.

## 7. Jogadores e personagens da sala — `CoopHandler`

`CoopHandler` (`CoopHandler.cs:24`) guarda todos os personagens da sala por número de rede (`Players`, `CoopHandler.cs:46`), os humanos (`HumanPlayers`, `CoopHandler.cs:50`) e quem extraiu (`ExtractedPlayers`, `CoopHandler.cs:64`).

**Fila de criação.** `QueueProfile` (`CoopHandler.cs:373`) põe um perfil na fila, e o `Update` (`CoopHandler.cs:186`) cria um por frame (`SpawnPlayer`, `CoopHandler.cs:197`). `SpawnPlayer` (`CoopHandler.cs:298`):

1. Ignora perfil que já existiu na raid (`AllPlayersEverExisted`, `CoopHandler.cs:307`).
2. Carrega os modelos (`GetAllPrefabPaths`, `CoopHandler.cs:315`).
3. Cria o personagem observado (`SpawnObservedPlayer`, `CoopHandler.cs:338`).

`SpawnObservedPlayer` (`CoopHandler.cs:416`) monta o personagem com `CreateObservedPlayer` (`CoopHandler.cs:468`), põe na lista e desliga a colisão entre personagens observados (`IgnoreCollision`, `CoopHandler.cs:511`). Dois detalhes:

- No convidado, bot nasce 5000 m abaixo do mapa até todos carregarem (`position`, `CoopHandler.cs:437`).
- Itens da mochila de PMC são marcados como achados na raid conforme a opção do host (`PMCFoundInRaid`, `CoopHandler.cs:440`).

**Convidado como inimigo dos bots.** No host, cada personagem humano criado entra na rotina `AddClientToBotEnemies` (`CoopHandler.cs:357`; definição `CoopHandler.cs:534`). Ela espera o controlador de bots ficar pronto (`IsEnable`, `CoopHandler.cs:538`) e chama `AddActivePLayer` (`CoopHandler.cs:551`). É isso que faz os bots enxergarem o convidado como alvo.

**Conferência periódica.** O host manda a lista de personagens a cada 15 s na raid, ou 5 s antes dela (`waitTime`, `CoopHandler.cs:203`; `CharacterSyncPacket`, `CoopHandler.cs:223`). O convidado aponta quem falta (`CheckIds`, `CoopHandler.cs:575`).

**Outros:**

- `ProcessQuitting` (`CoopHandler.cs:240`) trata a tecla de sair. O host não pode sair com convidados conectados (`HOST_CANNOT_EXTRACT`, `CoopHandler.cs:282`).
- `AreAllHumanPlayersDead` (`CoopHandler.cs:152`) conta humanos mortos ou caídos.
- `CleanUpForTransit` (`CoopHandler.cs:132`) esvazia tudo na troca de mapa.

## 8. Dificuldade e patches de IA

- `BotDifficulties` (`BotDifficulties.cs:9`) guarda as dificuldades dos bots que vêm do servidor. O construtor (`BotDifficulties.cs:23`) baixa as configurações centrais (`GetJson`, `BotDifficulties.cs:25`) e força os coeficientes de onda para 0,5 e 1,5 (`WAVE_COEF_LOW`, `BotDifficulties.cs:29`). `GetComponent` (`BotDifficulties.cs:33`) devolve a dificuldade por papel e nível. Quem usa isso no cache de bots fica para o F10.
- `BotReload_method_1_Patch` (`BotReload_method_1_Patch.cs:11`) trava o tiro do bot por 0,7 s depois de encher carregador (`BlockFor`, `BotReload_method_1_Patch.cs:22`). O motivo declarado é evitar desencontro dos números de item na rede.
- `AIPlaceLogicPartisan_Dispose_Patch` (`AIPlaceLogicPartisan_Dispose_Patch.cs:10`) evita erro do jogo ao descartar o Partisan sem ponto de IA (`Prefix`, `AIPlaceLogicPartisan_Dispose_Patch.cs:19`).

## 9. Fork em uso — `modded-V4-teste-sync` 2.10.6

Cinco dos 17 arquivos mudam no fork.

- **Inscrição do convidado como inimigo** (item 014): antes de `AddActivePLayer`, o fork espera até 5 s o mundo reconhecer o convidado como vivo (`CoopHandler.cs` do fork). Sem isso, o jogo recusa a inscrição em silêncio. Isso pega quem invade raid em andamento. ⚠️ Para o Cortex: qualquer inscrição de humano como inimigo tem a mesma armadilha.
- **Mortos da raid** (item 028): o fork guarda quem morreu de verdade, sem contar caído, para recusar reconexão de quem já morreu (`CoopHandler.cs` do fork).
- **Fila de operações de inventário** (item 016): operações que chegam antes de o personagem existir ficam guardadas e são aplicadas quando ele nasce (`CoopHandler.cs` do fork).
- **Avisos no log** quando um perfil repetido é recusado (`CoopHandler.cs` do fork).
- **Mais proteção contra nulo** ao destruir bot e gerente (`FikaBot.cs`, `BotStateManager.cs` e `BotInventoryOperationHandlerPool.cs` do fork).
- **Trava de item** (item 023) no carregar e descarregar (`BaseInventoryController.cs` do fork). Não afeta bot, que não passa por esse caminho (§5).

Os defeitos do §11 continuam no fork.

## 10. O que o Cortex precisa saber

- **Nunca desligar o objeto do bot.** O convidado perde o bot. LOD só no cérebro.
- **O ritmo é o do jogo**, a cada frame, pelo mesmo `method_0`.
- **Operação de inventário do bot vai para a rede antes de ser conferida.** O Cortex deve simular a operação antes de pedir, e não pedir em rajada.
- **Encher carregador trava o tiro por 0,7 s.** Se o Cortex encher carregador por conta própria, precisa da mesma pausa ou usar o caminho do jogo.
- **Inscrever humano como inimigo pode falhar em silêncio.** Repetir até o mundo reconhecer o jogador vivo.
- **Apagar bot pelo pool**, e só com a raid em andamento, para o convidado limpar.
- **No headless todo bot conta como visível** e não há som.

## 11. Defeitos

Nada foi alterado. Os que são do FIKA vão para o item 034.

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 1 | Operação de inventário do bot é enviada antes de o host conferir se vale. | `InventoryPacket` em `BotInventoryController.cs:71` | Convidado aplica operação recusada no host. Inventário do bot diferente nas duas máquinas. |
| 2 | Se a criação do personagem falha, `SpawnPlayer` segue com nulo (`otherPlayer`, `CoopHandler.cs:475`). | `CoopHandler.cs:342` e `CoopHandler.cs:357` | Erro de nulo. O número de rede fica preso na fila (`_queuedPlayers`, `CoopHandler.cs:370`), e a conferência periódica nunca o aponta como faltando. |
| 3 | Saída antecipada por falta de modelo não tira o número da fila. | `allPrefabPaths` em `CoopHandler.cs:316` | Mesmo efeito do 2: o personagem nunca é recriado. |
| 4 | A espera de `AddClientToBotEnemies` usa "e" onde parece pedir "ou". | `IsEnable` em `CoopHandler.cs:538` | Pode seguir antes de o controlador estar ligado. A espera seguinte segura parte do caso. Sem prova de efeito. |
| 5 | `CoreSettings` registra no log a cada leitura. | `LogInfo` em `BotDifficulties.cs:15` | Só polui o log. |
| 6 | Variável `areAllDead` calculada e não usada. | `CoopHandler.cs:169` | Código morto. |

## 12. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F3-C1 | O FIKA não desliga bot por distância. O convidado copia o ligado e desligado do host. | **Regra do Cortex:** o LOD nunca desliga o objeto do bot, só reduz o trabalho do cérebro. |
| F3-C2 | O laço dos bots é o `method_0` do jogo, a cada frame, chamado pelo `BotStateManager`. | **Regra do Cortex:** medir e limitar por bot, sem depender de quem chama o laço. |
| F3-C3 | Posição de todos os bots vai em lote, a `SendRate` por segundo. Bot desligado não envia. | Custo de rede por bot é fixo. Levar ao F07 para medir. |
| F3-C4 | Operação de inventário do bot vai à rede antes da conferência. | **Regra do Cortex:** simular antes de pedir, sem rajada. Defeito no item 034. |
| F3-C5 | O FIKA trava o tiro por 0,7 s depois de encher carregador. | **Regra do Cortex:** recarga própria respeita pausa igual, ou usa o caminho do jogo. |
| F3-C6 | Arame plantado por bot não vai como operação. | Levar ao F10. |
| F3-C7 | Fala de bot chega ao convidado. | Responde em parte à pergunta §6. O gesto fica no F08. |
| F3-C8 | Tiro de convidado em bot só faz o bot reagir no host. O dano vem de pacote. | Levar ao F04: de onde vem o agressor e o dano. |
| F3-C9 | Inscrever convidado como inimigo falha em silêncio se o mundo ainda não o reconhece vivo. | **Regra do Cortex:** inscrição de humano com repetição até dar certo. |
| F3-C10 | Bot devolvido ao pool manda "desligou" e "apagou", e o convidado limpa. Só na raid em andamento. | **Regra do Cortex:** despawn pelo pool, nunca só do cérebro. |
| F3-C11 | No headless todo bot conta como visível e não há som. | Levar ao F13. |
| F3-C12 | Vida e efeitos do bot vão para o convidado. A morte vai pelo pacote de corpo. | Levar ao F10 (corpos). |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `class`

`CustomAmmoLoader` · `CustomAmmoUnloader` · `SpawnObject` · `RoleData` · `HostInventoryOperationHandler` · `BotFirearmControllerHandler`

### `enum`

`EQuitState`

### `AIPlaceLogicPartisan_Dispose_Patch`

`.GetMethod(nameof(AIPlaceLogicPartisan.Dispose))` · `GetTargetMethod`

### `BotReload_method_1_Patch`

`.GetMethod(nameof(BotReload.method_1))` · `GetTargetMethod` · `Postfix`

### `BaseInventoryController`

`StrictSync` · `_fastLoad` · `QuickLoadMagazine` · `QuickUnloadMagazine` · `GetLoadPerTick` · `PlayerSearchController`

### `CustomAmmoLoader`

`_inventoryController` · `_magazine` · `_sourceAmmo` · `_totalLoadCount` · `_isElite` · `_baseLoadSpeed` · `_loadPerTick` · `_magazineOwner` · `_ammoOwner` · `_cts` · `_currentLoadSpeed` · `IsCancelled` · `CustomAmmoLoader` · `ResetToken` · `TryProceedForItem` · `RaiseEvents` · `DoLoadLoopAsync` · `RefreshIcons` · `PlayLoadSound`

### `CustomAmmoUnloader`

`_inventoryController` · `_magazine` · `_unloadPerTick` · `_baseUnloadSpeed` · `_isElite` · `_totalAmmoCount` · `_currentUnloadSpeed` · `_remainingAmmoCount` · `_cts` · `_currentAmmoItem` · `_targetItem` · `CustomAmmoUnloader` · `Cancel` · `TryProceedForItem` · `PlayUnloadSound` · `DoUnloadLoopAsync` · `RaiseUnloadEvent` · `GetDelayTask`

### `BotHealthController`

`_fikaBot` · `SendNetworkSyncPacket`

### `BotInventoryController`

`_fikaBot` · `_botInventoryOperationHandlerPool` · `PlayerSearchController` · `CallMalfunctionRepaired` · `GetHandler` · `HandleOperation` · `RunBotOperation`

### `BotInventoryOperationHandler`

`_inventoryController` · `HandleResultDelegate` · `CreateInstance`

### `BotPlayerBridge`

`_bot` · `ApplyDamageInfo` · `CheckArmorHitByDirection` · `IsShotDeflectedByHeavyArmor` · `SetShotStatus` · `TryGetArmorResistData`

### `BotStateManager`

`_bots` · `_botsController` · `_server` · `_writer` · `_updateCount` · `_writtenPackets` · `_headerWritten` · `_stateSize` · `Start` · `Create` · `CheckAndWriteHeader` · `SendAndReset` · `UnassignBotsController`

### `CoopHandler`

`LocalGameInstance` · `ServerId` · `MyPlayer` · `ShouldSync` · `_logger` · `_queuedPlayers` · `_spawnQueue` · `_isClient` · `_charSyncCounter` · `_requestQuitGame` · `TryGetCoopHandler` · `GetServerId` · `Awake` · `SyncPlayersWithClients` · `OnDestroy` · `ReInitInteractables`

### `SpawnObject`

`Position` · `IsAlive` · `IsAI` · `NetId` · `CurrentId` · `FirstOperationId` · `ControllerType` · `ItemId` · `IsStationary` · `HealthBytes` · `IsZombie`

### `BotDifficulties`

`_coreSettings`

### `HostInventoryController`

`FikaPlayer` · `_player` · `_hostInventoryOperationHandlerPool` · `PlayerSearchController` · `GetTraderServicesDataFromServer` · `CallMalfunctionRepaired` · `HandleOperation` · `GetHandler` · `HasCultistAmulet` · `ClearPool`

### `HostInventoryOperationHandler`

`HandleResultDelegate` · `CreateInstance` · `HostInventoryOperationHandler`

### `BotPacketSender`

`NetworkManager` · `_player` · `_animHash` · `SendPlayerState` · `DestroyThis`

### `FikaBot`

`_isHeadless` · `InitVoip` · `OnVaulting` · `OnSkillLevelChanged` · `OnWeaponMastered` · `ConnectSkillManager` · `UpdateMuffledState` · `ApplyDamageInfo` · `ShowHelloNotification`

### `BotFirearmControllerHandler`

`_fikaBot` · `ConfirmCallback` · `ReturnController` · `SendPacket`

### `InventoryOperationHandler`

`CreateInstance` · `HandleResultDelegate` · `_operationId` · `_netId` · `_peer` · `_server`

### `BotInventoryOperationHandlerPool`

`Instance` · `Clear`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `BaseInventoryController`

`_instantLoad` · `vmethod_2`

### `CustomAmmoLoader`

`Start`

### `CustomAmmoUnloader`

`Start`

### `BotHealthController`

`ShouldSend`

### `BotInventoryOperationHandler`

`Callback` · `Set` · `Dispose`

### `BotPlayerBridge`

`ApplyShot`

### `SpawnObject`

`Profile`

### `BotDifficulties`

`GetComponent`

### `HostInventoryOperationHandler`

`InventoryController` · `Callback` · `Set` · `Dispose`

### `BotPacketSender`

`SendState` · `_sendPackets` · `Create` · `Init` · `OnEnable` · `OnDisable` · `WriteState`

### `AIPlaceLogicPartisan_Dispose_Patch`

`Prefix`

### `BotFirearmControllerHandler`

`Weapon` · `Process` · `HandleResult`

### `InventoryOperationHandler`

`Set` · `OperationResult` · `Dispose`

### `BotInventoryOperationHandlerPool`

`Create` · `ReturnHandler`
