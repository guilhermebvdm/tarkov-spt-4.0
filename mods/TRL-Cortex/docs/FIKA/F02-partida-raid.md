---
title: FIKA — F02 — Partida e raid: jogo coop, host, cliente, mundo e trânsito
mod: Fika.Core 2.3.9 (fork em uso: modded-V4-teste-sync 2.10.6)
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (formato profundo)
---

# FIKA — F02 — Partida e raid: jogo coop, host, cliente, mundo e trânsito

> Fonte: `mods/FIKA/original/Fika-Plugin/Fika.Core`. Lista: [`F02-lista-arquivos.txt`](F02-lista-arquivos.txt). Inventário: [`F02-inventario-membros.md`](F02-inventario-membros.md) (24 arquivos, 5307 linhas).
> Fork: `modded-V4-teste-sync` 2.10.6 (§9).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **Com o FIKA instalado, toda raid é do FIKA, até a solo.** O FIKA troca a criação da raid do jogo pela dele. Quem aperta "começar" no menu vira host.
- **A IA só existe no host.** Só o host cria o controlador de bots. O convidado não tem nenhum: quem procurar esse controlador no convidado acha vazio.
- **Bot só aparece quando todos os convidados carregaram o modelo dele.** Antes de criar o bot, o host manda o perfil e espera cada convidado avisar que carregou. A espera vai até 120 segundos. Com ninguém conectado, não espera.
- **Os bots do começo só nascem depois que todos os jogadores carregaram a raid.** Os perfis são preparados antes. As ondas só começam a rodar depois.
- **Quem dá o "relógio" dos bots não é o jogo.** O FIKA tira o ritmo normal do controlador de bots e passa esse papel ao `BotStateManager`, do F03. Para o Cortex, é ali que mora o custo da IA no host.
- **O "nível da raid" que o APBS guarda é o do último jogador a entrar.** Cada jogador avisa o servidor ao entrar, e o APBS sobrescreve o valor a cada aviso. ⚠️ Errata de 2026-11-08: esse valor só decide o nível do scav de jogador e alguns filtros de peças. O nível dos PMCs e o tier principal vêm de quem pede o bot: o host, ou, no headless, a média da sala (§6).
- **Quem extrai sobe 500 metros e fica imune.** O host apaga esse jogador da memória dos bots.
- **No fim da raid, o FIKA para os bots e devolve todos os personagens ao pool.** Se um mod der erro nessa hora, a saída da raid quebra.

## 2. Respostas às perguntas do bloco

1. **Onde a IA roda, e quem cria os bots?** §4 e §5.
2. **O host comum espera a geração dos bots antes de começar?** §5.
3. **De quem é o nível da raid que o APBS usa?** §6.
4. **Como a raid termina e limpa o estado?** §7.

## 3. A raid do FIKA — `TarkovApplication_LocalGamePreparer_Patch`, `TarkovApplication_LocalGameCreator_Patch`, `IFikaGame` e `CoopGame`

**Preparação.** `TarkovApplication_LocalGamePreparer_Patch` (`TarkovApplication_LocalGamePreparer_Patch.cs:15`) marca o pedido de mundo do FIKA (`RequestFikaWorld`, `TarkovApplication_LocalGamePreparer_Patch.cs:27`) e cria a rede (`CreateNetManager`, `TarkovApplication_LocalGamePreparer_Patch.cs:55`). Para o convidado, troca Ground Zero comum pelo de nível alto, ou o contrário, para ficar igual ao host (`IsSandboxHigh`, `TarkovApplication_LocalGamePreparer_Patch.cs:70`; `IsSandbox`, `TarkovApplication_LocalGamePreparer_Patch.cs:75`).

**Troca da raid.** `TarkovApplication_LocalGameCreator_Patch` (`TarkovApplication_LocalGameCreator_Patch.cs:28`) substitui inteira a criação da raid do jogo e roda `CreateFikaGame` (`TarkovApplication_LocalGameCreator_Patch.cs:54`). O papel vem do F01: quem criou a sala é host. Pelo código do menu, apertar "começar" chama `CreateMatch` (`MatchMakerUIScript.cs:287`), então **a raid solo também é do FIKA, com o jogador como host**.

**Passos do `CreateFikaGame`:**

1. Com `NoAI` (`TarkovApplication_LocalGameCreator_Patch.cs:63`), zera bots, ondas e chefes.
2. O host guarda a configuração da raid para o trânsito (`CachedRaidSettings`, `TarkovApplication_LocalGameCreator_Patch.cs:73`). No trânsito, reaplica ondas, bots, metabolismo e local de nascimento da raid anterior.
3. O convidado espera o host receber o mapa (`WaitForServerToReceiveLocation`, `TarkovApplication_LocalGameCreator_Patch.cs:230`), avisando a cada segundo.
4. **Todo jogador** avisa o servidor que a raid começou (`LocalRaidStarted`, `TarkovApplication_LocalGameCreator_Patch.cs:136`). Isso importa para o APBS (§6).
5. O convidado pede ao host a configuração da raid (`GetRaidSettings`, `TarkovApplication_LocalGameCreator_Patch.cs:161`): metabolismo, local de nascimento, hora e clima próprio.
6. Cria o jogo (`CoopGame.Create`, `TarkovApplication_LocalGameCreator_Patch.cs:192`), registra no jogo e dispara o evento do F01.
7. Prepara o jogador (`InitPlayer`, `TarkovApplication_LocalGameCreator_Patch.cs:216`), aplica `MaxBundleLock` (`MaxConcurrentOperations`, `TarkovApplication_LocalGameCreator_Patch.cs:219`) e começa o mundo (`OnGameStarted`, `TarkovApplication_LocalGameCreator_Patch.cs:220`).

**Espectador.** `HandleJoinAsSpectator` (`TarkovApplication_LocalGameCreator_Patch.cs:269`) põe o jogador 75 metros abaixo do chão (`Teleport`, `TarkovApplication_LocalGameCreator_Patch.cs:275`) e o mata com dano na cabeça (`ApplyDamageInfo`, `TarkovApplication_LocalGameCreator_Patch.cs:287`). ⚠️ Fica um corpo de jogador debaixo do mapa. O Cortex deve ignorar jogador morto fora da malha de navegação.

**Auxiliares.** `StartHandler` (`TarkovApplication_LocalGameCreator_Patch.cs:248`) liga o fim da raid ao menu (`HandleStop`, `TarkovApplication_LocalGameCreator_Patch.cs:257`) e solta o registro do jogo (`ReleaseSingleton`, `TarkovApplication_LocalGameCreator_Patch.cs:262`). `GetRaidMinutes` (`TarkovApplication_LocalGameCreator_Patch.cs:243`) converte o tempo. `ScreenUpdater` (`TarkovApplication_LocalGameCreator_Patch.cs:291`) mostra o progresso na tela de carga (`UpdateStatus`, `TarkovApplication_LocalGameCreator_Patch.cs:303`; `Dispose`, `TarkovApplication_LocalGameCreator_Patch.cs:308`). `Prefix` (`TarkovApplication_LocalGameCreator_Patch.cs:37`) é o ponto de entrada do patch.

**O jogo.** `IFikaGame` (`IFikaGame.cs:9`) é o contrato do jogo do FIKA. `CoopGame` (`CoopGame.cs:42`) é a única implementação.

`Create` (`CoopGame.cs:84`) escolhe o controlador pelo papel (`HostGameController`, `CoopGame.cs:110`). No host, também liga o mundo (`World_0.method_0`, `CoopGame.cs:121`). Também tira do jogo os dois cenários de fim de raid, por saída e por tempo, porque o FIKA cuida disso.

`InitPlayer` (`CoopGame.cs:295`) é a ordem de entrada:

1. O convidado espera o host carregar (`WaitForHostToLoad`, `CoopGame.cs:302`).
2. Liga o `CoopHandler` (`SetupCoopHandler`, `CoopGame.cs:306`, que é do F03).
3. Prepara saídas, artilharia, Halloween, BTR, trânsito e evento de Natal (`InitAllExfiltrationPoints`, `CoopGame.cs:313`; `InitializeRunddans`, `CoopGame.cs:328`).
4. Cria o jogador local (`CreateLocalPlayer`, `CoopGame.cs:455`).
5. Espera o host começar (`WaitForHostToStart`, `CoopGame.cs:366`) e prepara o loot (`InitializeLoot`, `CoopGame.cs:369`).
6. Liga a sincronização (`ShouldSync`, `CoopGame.cs:372`).
7. Inicia bots e contagem (`vmethod_1`, `CoopGame.cs:593`, que chama o controlador).
8. No host, devolve o loot às patrulhas dos bots (`RestoreLoot`, `CoopGame.cs:390`) e prepara o avião de suprimentos.

**Jogador local.** `CreateLocalPlayer` monta o sistema de nascimento: o host escolhe o ponto, e o convidado pede ao host ou sorteia o próprio (§4). Gera um id novo para a dogtag (`GenerateNewDogTagId`, `CoopGame.cs:558`), porque o SPT repete o id. No headless, o scav ganha o prefixo `headless_` no nome. `vmethod_3` (`CoopGame.cs:203`) cria o `FikaPlayer` (`FikaPlayer.Create`, `CoopGame.cs:215`), põe na lista de humanos (`HumanPlayers`, `CoopGame.cs:236`) e dá o grupo `Fika` (`SetupMainPlayer`, `CoopGame.cs:237`). O convidado manda o próprio personagem ao host (`SendGenericPacket`, `CoopGame.cs:268`).

**Outros membros.** Estado do jogo: `ExitStatus` (`CoopGame.cs:45`), `ExitLocation` (`CoopGame.cs:46`), `ExtractedPlayers` (`CoopGame.cs:47`), `Season` (`CoopGame.cs:49`) e `SeasonsSettings` (`CoopGame.cs:61`). Campos: `_logger` (`CoopGame.cs:74`), `_func_1` (`CoopGame.cs:76`), `_localPlayer` (`CoopGame.cs:77`), `_hasSaved` (`CoopGame.cs:78`) e `_voipDistance` (`CoopGame.cs:79`). Dono do jogador: `SetupGamePlayerOwnerHandler` (`CoopGame.cs:171`, com `HandleSetup`, `CoopGame.cs:180`). Tela: `SetMatchmakerStatus` (`CoopGame.cs:190`) e `vmethod_2` (`CoopGame.cs:198`, contagem). Reconexão: `GetReconnectProfile` (`CoopGame.cs:403`) e `Reconnect` (`CoopGame.cs:425`). Estado no servidor: `SetStatus` (`CoopGame.cs:580`). Fim da carga: `vmethod_5` (`CoopGame.cs:598`). `Spawn` (`CoopGame.cs:604`) liga a vida e, só em build de depuração, deixa o jogador imortal (`SetDamageCoeff`, `CoopGame.cs:614`). `vmethod_6` (`CoopGame.cs:621`) liga saídas e eventos. `FixedUpdate` (`CoopGame.cs:627`) é vazio de propósito. `UpdateExfilPointFromServer` (`CoopGame.cs:637`) aplica uma saída vinda do host. `Extract` (`CoopGame.cs:677`) repassa ao controlador. `HealthController_DiedEvent` (`CoopGame.cs:686`) trata a morte do jogador local. Voz: `IsHeard` (`CoopGame.cs:1153`). `ReportAbuse` (`CoopGame.cs:1199`) não faz nada.

## 4. Host e convidado — `BaseGameController`, `HostGameController` e `ClientGameController`

`BaseGameController` (`BaseGameController.cs:39`) guarda o que é comum. O papel é lido uma vez, ao criar (`IsServer`, `BaseGameController.cs:66`).

| Assunto | Host (`HostGameController`, `HostGameController.cs:39`) | Convidado (`ClientGameController`, `ClientGameController.cs:29`) |
|---|---|---|
| Controlador de bots | cria e é o `IBotGame` | não tem |
| Ponto de nascimento | sorteia pelo sistema do jogo (`CreateSpawnSystem`, `HostGameController.cs:556`) | pede ao host com "mesmo lugar" (`ReceiveSpawnPoint`, `ClientGameController.cs:173`). Senão, sorteia o próprio, com o sistema sem bots (`SpawnSystemCreatorClass.CreateSpawnSystem`, `ClientGameController.cs:224`) |
| Clima | pede ao servidor (`GenerateWeathers`, `HostGameController.cs:530`) | recebe do host (`GetWeather`, `ClientGameController.cs:147`) |
| Loot | serializa o loot do mapa (`InitializeLoot`, `HostGameController.cs:917`) | recebe do host (`RetrieveLootFromServer`, `ClientGameController.cs:261`) |
| Começar | botão próprio (`CreateStartButton`, `BaseGameController.cs:161`) e espera `RaidStarted` (`HostGameController.cs:450`) | pede ao host para começar |

**Membros simples do `BaseGameController`.** `Logger` (`BaseGameController.cs:53`), `GameInstance` (`BaseGameController.cs:55`), `_fikaGame` (`BaseGameController.cs:63`), `_abstractGame` (`BaseGameController.cs:64`), `RaidStarted` (`BaseGameController.cs:67`), `TimeManager` (`BaseGameController.cs:68`), `Season` (`BaseGameController.cs:71`), `WeatherReady` (`BaseGameController.cs:84`), `WeatherClasses` (`BaseGameController.cs:85`), `SeasonsSettings` (`BaseGameController.cs:86`), `ExfilManager` (`BaseGameController.cs:87`), `ThrownGrenades` (`BaseGameController.cs:90`), `RaidSettings` (`BaseGameController.cs:91`), `LootItems` (`BaseGameController.cs:92`), `Location` (`BaseGameController.cs:93`), `CoopHandler` (`BaseGameController.cs:95`), `GameTime` (`BaseGameController.cs:102`), `SessionTime` (`BaseGameController.cs:103`), `LocalTriggerZones` (`BaseGameController.cs:104`), `ClientSpawnPosition` (`BaseGameController.cs:114`), `ClientSpawnRotation` (`BaseGameController.cs:115`), `SpawnSystem` (`BaseGameController.cs:116`), `InfiltrationPoint` (`BaseGameController.cs:117`) e `SpawnPoint` (`BaseGameController.cs:118`). `Bots` (`BaseGameController.cs:94`) é o dicionário de bots por perfil.

**Passos comuns.** `SetLocalPlayer` (`BaseGameController.cs:140`), `WaitForHostToStart` (`BaseGameController.cs:150`), `WaitForHostInit` (`BaseGameController.cs:199`), `GetSpawnPosition` (`BaseGameController.cs:201`), `GetSpawnRotation` (`BaseGameController.cs:206`), `CreateDebugComponent` (`BaseGameController.cs:211`), `SetupCoopHandler` (`BaseGameController.cs:219`), `CreateStashes` (`BaseGameController.cs:238`, caixas de envio do BTR e do trânsito), `WaitForOtherPlayersToLoad` (`BaseGameController.cs:301`), `FinishRaidSetup` (`BaseGameController.cs:306`, estação do ano, rádio e gatilhos), `CountdownScreen` (`BaseGameController.cs:352`), `FixVOIPAudioDevice` (`BaseGameController.cs:385`) e `SyncTransitControllers` (`BaseGameController.cs:425`). Sistemas do mapa: `InitShellingController` (`BaseGameController.cs:459`), `InitHalloweenEvent` (`BaseGameController.cs:471`), `InitBTRController` (`BaseGameController.cs:496`, com `OnBtrSpawn`, `BaseGameController.cs:530`), `InitializeTransitSystem` (`BaseGameController.cs:545`) e `InitializeRunddans` (`BaseGameController.cs:576`). Fim: `SetupRaidCode` (`BaseGameController.cs:603`), `ExtractRoutine` (`BaseGameController.cs:629`), `ToggleDebug` (`BaseGameController.cs:653`), `DestroyDebugComponent` (`BaseGameController.cs:661`), `CleanUp` (`BaseGameController.cs:671`) e `SetClientTime` (`BaseGameController.cs:688`).

**Membros abstratos.** `ReceiveSpawnPoint` (`BaseGameController.cs:455`), `CreateSpawnSystem` (`BaseGameController.cs:457`), `GenerateWeathers` (`BaseGameController.cs:350`), `InitializeLoot` (`BaseGameController.cs:601`), `SetupEventsAndExfils` (`BaseGameController.cs:620`), `Extract` (`BaseGameController.cs:622`) e `StartBotSystemsAndCountdown` (`BaseGameController.cs:686`).

**Campos.** `_localTriggerZones` (`BaseGameController.cs:111`), `_halloweenEventManager` (`BaseGameController.cs:126`), `_debugUi` (`BaseGameController.cs:127`), `_season` (`BaseGameController.cs:128`), `_spawnPoints` (`BaseGameController.cs:130`), `_spawnPoint` (`BaseGameController.cs:131`), `_btrSpawn` (`BaseGameController.cs:132`), `_coopHandler` (`BaseGameController.cs:133`), `_localPlayer` (`BaseGameController.cs:134`), `_updateQueue` (`BaseGameController.cs:135`), `_gameWorld` (`BaseGameController.cs:136`), `_backendSession` (`BaseGameController.cs:137`) e `_extractRoutine` (`BaseGameController.cs:138`).

**Convidado, demais membros.** `InteractablesInitialized` (`ClientGameController.cs:34`), `WaitForHostInit` (`ClientGameController.cs:36`), `WaitForHostToStart` (`ClientGameController.cs:52`), `WaitForOtherPlayersToLoad` (`ClientGameController.cs:88`), `GenerateWeathers` (`ClientGameController.cs:132`), `CountdownScreen` (`ClientGameController.cs:167`), `CheckSpawnTogether` (`ClientGameController.cs:207`, labirinto pode forçar ponto sorteado), `CreateSpawnSystem` (`ClientGameController.cs:218`), `WaitForHostToLoad` (`ClientGameController.cs:231`), `InitializeLoot` (`ClientGameController.cs:247`), `InitExfils` (`ClientGameController.cs:286`), `InitInteractables` (`ClientGameController.cs:302`, pede ao host o estado de portas e objetos), `SetupEventsAndExfils` (`ClientGameController.cs:319`), `Extract` (`ClientGameController.cs:379`) e `StartBotSystemsAndCountdown` (`ClientGameController.cs:500`), que só faz clima, espera e câmera livre.

**Para o Cortex:** no convidado, `Singleton<IBotGame>` não existe. Qualquer código do Cortex que procure o controlador de bots precisa estar atrás da regra do F01 (F1-C1).

## 5. Bots no host — `HostGameController`

**Ordem de início** (`StartBotSystemsAndCountdown`, `HostGameController.cs:387`):

1. Clima, zonas proibidas e de fronteira.
2. `InitializeBotsSystem` (`HostGameController.cs:567`): carrega antes os perfis da raid (`TryLoadBotsProfilesOnStart`, `HostGameController.cs:578`), monta o criador de bots com o `CreateBot` do FIKA (`BotCreatorClass`, `HostGameController.cs:579`) e liga o controlador (`Init`, `HostGameController.cs:604`).
3. **Espera todos os jogadores carregarem** (`WaitForOtherPlayersToLoad`, `HostGameController.cs:476`). No headless, desconta o próprio headless da conta.
4. Só então roda os cenários de bots (`StartBotsSystem`, `HostGameController.cs:630`): ondas antigas, sistema novo e chefes.

**Limite de bots.** `numberOfBots` (`HostGameController.cs:592`) segue a opção do jogo: baixo 15, médio 20, alto 25, horda 35, e "como online" pelo servidor. `SetMaxBotsLimit` (`HostGameController.cs:625`) devolve 0 e existe, pelo comentário, para outros mods trocarem. O valor final vai para `SetSettings` (`HostGameController.cs:603`). Chefes bloqueados pelo servidor saem por `SetBlockedRoles` (`HostGameController.cs:610`).

**O relógio dos bots.** O FIKA tira o ritmo normal do controlador (`UpdateByUnity`, `HostGameController.cs:607`). Quem chama a atualização de todos os bots é o `BotStateManager` (`_botsController`, `BotStateManager.cs:71`), que recebe o controlador por `AssignBotsController` (`HostGameController.cs:612`). Isso fica para o F03.

**Jogador local como alvo.** O jogador do host entra na lista de jogadores ativos dos bots (`AddActivePLayer`, `HostGameController.cs:616`), menos no headless. O jogador do headless não é alvo.

**Criar um bot** (`CreateBot`, `HostGameController.cs:195`). Todo bot criado pelo jogo passa por aqui, inclusive os de mods de spawn que usam o criador do jogo:

1. Recusa perfil repetido (`Bots`, `HostGameController.cs:209`) e pega um id de rede (`PopNetId`, `HostGameController.cs:214`).
2. Marca "achado na raid": scav sempre, PMC conforme a opção do servidor (`SetSpawnedInSession`, `HostGameController.cs:216`). Na mochila do PMC, todo item é marcado. **A braçadeira e a faca não são** (`armband`, `HostGameController.cs:234`). Como o cinto mora no slot de braçadeira (C01), cinto de PMC nunca é "achado na raid".
3. Manda o perfil a todos (`SendCharacterPacket`, `HostGameController.cs:246`).
4. **Se houver convidado, espera todos carregarem o bot** (`WaitForPlayersToLoadBotProfile`, `HostGameController.cs:308`). A espera confere a cada 0,25 s, até `_botTimeout` (`HostGameController.cs:83`) de 120 s, e depois força o nascimento. `IncreaseLoadedPlayers` (`HostGameController.cs:291`) conta os avisos de cada convidado. Acima de 30 s, registra aviso no log.
5. Cria o `FikaBot` (`FikaBot.CreateBot`, `HostGameController.cs:261`), desliga metabolismo se pedido (`DisableMetabolism`, `HostGameController.cs:272`) e entrega ao `BotStateManager` (`AddBot`, `HostGameController.cs:278`). O atirador do BTR fica fora (`shooterBTR`, `HostGameController.cs:276`).
6. Avisa os convidados que o bot nasceu (`SpawnAI`, `HostGameController.cs:281`).

**Para o Cortex:**

- **Atraso de nascimento.** No coop, o pedido de bot e o bot pronto podem estar segundos separados. O Cortex não pode supor que o bot existe logo depois do pedido.
- **Fila.** ⚠️ HIPÓTESE: a espera é por bot. Com vários pedidos, quem decide se correm juntos é o criador do jogo. Não medi.
- **Remoção.** `DespawnBot` (`HostGameController.cs:342`) tira o bot do controlador, desfaz a inscrição na morte, devolve ao pool e apaga das listas. `BotDespawn` (`HostGameController.cs:150`) faz a parte do jogo. `RemoveBot` (`HostGameController.cs:1106`) tira do `BotStateManager`. O que o convidado vê fica no F03.

**Outros membros do host.** Construtor (`HostGameController`, `HostGameController.cs:41`), com os cenários `_nonWavesSpawnScenario` (`HostGameController.cs:55`), `_wavesSpawnScenario` (`HostGameController.cs:60`) e `_bossSpawnScenario` (`HostGameController.cs:64`). Também `_botsController` (`HostGameController.cs:73`), `_server` (`HostGameController.cs:77`) e `_gameDateTime` (`HostGameController.cs:78`). Dados: `LootData` (`HostGameController.cs:69`), `_botQueue` (`HostGameController.cs:76`), `_botTimeoutDelay` (`HostGameController.cs:87`), `_writer` (`HostGameController.cs:89`), `Status` (`HostGameController.cs:91`), `GameDateTime` (`HostGameController.cs:99`), `BotsController` (`HostGameController.cs:111`), `WeatherCurve` (`HostGameController.cs:119`), `BossSpawnScenario` (`HostGameController.cs:127`) e `Update` (`HostGameController.cs:137`). Passos: `ReceiveSpawnPoint` (`HostGameController.cs:145`, proibido no host), `WaitForHostInit` (`HostGameController.cs:158`), `SetupCustomWeather` (`HostGameController.cs:364`), `WaitForHostToStart` (`HostGameController.cs:433`), `CountdownScreen` (`HostGameController.cs:547`), `SetupEventsAndExfils` (`HostGameController.cs:658`) e `CleanUp` (`HostGameController.cs:891`). Loot para convidado: `GetHostLootItems` (`HostGameController.cs:933`), `SerializeLootItem` (`HostGameController.cs:990`) e `LootCompare` (`HostGameController.cs:1029`). Armadilhas: `SyncTraps` (`HostGameController.cs:1069`), `IsBarbedWireTrap` (`HostGameController.cs:1096`) e `IsTrapDoorTrap` (`HostGameController.cs:1101`). As duas últimas não são chamadas no bloco.

Ao começar, `SetupEventsAndExfils` pede aos bots que confiram a ativação (`CheckActivation`, `HostGameController.cs:753`).

## 6. Nível da raid no APBS

`LocalRaidStarted` chama a rota `/client/match/local/start` (`LocalRaidStarted`, `Class308.cs:1670`). O APBS escuta essa rota e grava o nível do perfil de quem chamou (`CurrentRaidLevel`, `StaticRouterHooks.cs:94`). O FIKA chama essa rota em **todo** jogador, host e convidados (§3, passo 4). O servidor do FIKA troca o serviço por trás da rota, mas não a rota, então a escuta do APBS continua valendo.

**Consequência.** O valor guardado é o do **último** jogador que entrou.

- Host comum: o host chama primeiro e cada convidado sobrescreve.
- Headless: o headless chama primeiro como host, e o convidado que pediu a raid sobrescreve. **O nível do headless não decide**, salvo se ninguém entrar.
- Invasão no meio da raid: o invasor sobrescreve, e os bots criados depois usam o valor dele nesses filtros.

**Errata (2026-11-08).** Esse valor não é o nível dos PMCs. O APBS escolhe o nível do PMC em volta do nível de quem pediu o bot (`GetRelativePmcBotLevelRange`), e o tier principal sai do nível do próprio bot (P01 §3). Com FIKA, quem pede é o host. No headless, o servidor do FIKA grava no perfil do headless a média do nível dos jogadores da sala ao começar a raid. O "nível da raid" guardado pelo `StaticRouterHooks` só decide o scav de jogador e alguns filtros de peças.

Os perfis do começo são preparados no host depois que os jogadores entraram (§5), então usam o nível do último a entrar. Não medi em jogo.

## 7. Fim da raid — `CoopGame.Stop`, `StopFromCancel`, `CleanUp` e `StopBotsSystem`

`Stop` (`CoopGame.cs:718`) segue esta ordem:

1. Dispara o evento de fim (F01).
2. Ajusta o trânsito e tira a dogtag do jogador local.
3. Corrige o resultado: morto, ou MIA se o tempo acabou.
4. No host, para os bots (`StopBotsSystem`, `CoopGame.cs:776`).
5. **Devolve todo personagem ao pool, bots incluídos.**
6. Destrói o `CoopHandler` e fecha a tela.

`StopBotsSystem` (`HostGameController.cs:1034`) solta e destrói o `BotStateManager` (`UnassignBotsController`, `HostGameController.cs:1040`), para a coleta de informação dos bots (`StopGettingInfo`, `HostGameController.cs:1050`) e para os três cenários.

⚠️ **Erro de um mod quebra a saída.** No laço que devolve os personagens, um erro é registrado e **relançado** (`throw`, `CoopGame.cs:797`). O resto do `Stop` não roda: o `CoopHandler` não é destruído e a tela não fecha. Se o Cortex reagir à destruição de um bot e der erro ali, a raid fica presa.

**Cancelamento.** `StopFromCancel` (`CoopGame.cs:943`) cobre a saída antes de a raid começar. Desta vez, para os bots **depois** de devolver os personagens (`StopBotsSystem`, `CoopGame.cs:994`). A versão com jogador (`StopFromCancel`, `CoopGame.cs:284`) avisa o servidor. `CleanUp` (`CoopGame.cs:1066`) devolve o resto e zera o estado. `ExitManager` (`CoopGame.cs:1089`, com `ExitOverride`, `CoopGame.cs:1093`) e `CancelExitManager` (`CoopGame.cs:1131`) fazem a transição de tela. `vmethod_7` (`CoopGame.cs:1045`) avisa o servidor da saída. `Dispose` (`CoopGame.cs:648`) libera o resto.

**Salvar.** `SavePlayer` (`CoopGame.cs:841`) salva o perfil local, uma vez só, e é usado ao morrer, se o servidor mandar. `GetOwnSentItems` (`CoopGame.cs:890`) devolve só os itens enviados pelo próprio jogador, e o `BaseLocalGame_method_14_Patch` (`BaseLocalGame_method_14_Patch.cs:12`, `Prefix`, `BaseLocalGame_method_14_Patch.cs:21`) usa isso para cada um receber só o que é seu.

**Extração.** `Extract` (`HostGameController.cs:765`) desliga a gravidade e sobe o jogador 500 metros (`Teleport`, `HostGameController.cs:778`). Depois:

- avisa todos e tira o jogador da memória dos bots (`ClearHostAI`, `HostGameController.cs:883`);
- põe o jogador na lista de extraídos (`ExtractedPlayers`, `HostGameController.cs:851`) e o tira da lista de jogadores;
- deixa o jogador imune, e `ExtractRoutine` reforça a imunidade a cada frame.

O convidado faz o mesmo, mas não limpa a IA, porque não tem IA (`Extract`, `ClientGameController.cs:379`). Com `AutoExtract` (`ClientGameController.cs:489`), ou num trânsito, sai da raid na hora.

**Para o Cortex:** jogador extraído continua existindo, 500 m acima do mapa. O host o apaga da memória dos bots, mas o Cortex precisa da própria regra: ignorar quem está na lista de extraídos.

## 8. Mundo do host — `FikaHostGameWorld`, `FikaHostWorld`, granadas, trânsito, evento de Natal e patches

**Mundo.** `GameWorld_Create_Patch` (`GameWorld_Create_Patch.cs:11`, `Prefix`, `GameWorld_Create_Patch.cs:21`) cria o mundo do host ou do convidado quando a raid é do FIKA. Fora disso, cria o mundo do esconderijo (`CreateHideoutWorld`, `GameWorld_Create_Patch.cs:42`).

`FikaHostGameWorld` (`FikaHostGameWorld.cs:22`) é o mundo do host, criado por `Create` (`FikaHostGameWorld.cs:35`). Pontos que tocam os bots:

- **Atualização por personagem protegida.** `PlayerTick` (`FikaHostGameWorld.cs:52`) chama a atualização de cada personagem vivo dentro de um `try/catch` próprio (`UpdateTick`, `FikaHostGameWorld.cs:59`). Erro num bot não para os outros, mas vira uma linha de log por frame.
- **Minas.** O host escuta a explosão de mina (`OnExplosion`, `FikaHostGameWorld.cs:91`) e avisa os convidados (`OnMineExplode`, `FikaHostGameWorld.cs:98`). A lógica da mina roda no host, para todos. Se atinge bot, fica para o F10.
- **Arame com granada.** `PlantTripwire` (`FikaHostGameWorld.cs:142`) cria o arame, avisa os bots do jogo (`PlantTripwire`, `FikaHostGameWorld.cs:161`) e manda aos convidados. `TriggerTripwire` (`FikaHostGameWorld.cs:182`) e `DeActivateTripwire` (`FikaHostGameWorld.cs:205`) enviam a mudança de estado.
- Lâmpadas: `ChangeLampState` (`FikaHostGameWorld.cs:70`).

Os outros membros são `Server` (`FikaHostGameWorld.cs:24`), `FikaHostWorld` (`FikaHostGameWorld.cs:32`), `TurnablesDict` (`FikaHostGameWorld.cs:33`), `AfterPlayerTick` (`FikaHostGameWorld.cs:77`, vazio), `CreateGrenadeFactory` (`FikaHostGameWorld.cs:82`), `InitLevel` (`FikaHostGameWorld.cs:87`), `Dispose` (`FikaHostGameWorld.cs:109`), `InitAirdrop` (`FikaHostGameWorld.cs:117`) e `SyncObjectProcessorFactory` (`FikaHostGameWorld.cs:133`).

**Pacote do mundo.** `FikaHostWorld` (`FikaHostWorld.cs:15`), criado por `Create` (`FikaHostWorld.cs:25`), junta num pacote o que muda no mundo. A cada passo de física (`FixedUpdate`, `FikaHostWorld.cs:82`), ele junta granadas e artilharia e manda a todos. Usa entrega confiável só quando há dado crítico (`SetCritical`, `FikaHostWorld.cs:77`). Loot em movimento vai em lotes de 8 (`AddLootSyncStruct`, `FikaHostWorld.cs:61`). Também avisa vidro quebrado (`WindowBreaker_OnWindowHitAction`, `FikaHostWorld.cs:50`) e tiro de zona de fronteira, o atirador invisível do mapa (`SubscribeToBorderZones`, `FikaHostWorld.cs:132`; `OnBorderZoneShot`, `FikaHostWorld.cs:147`). Os demais membros são `LootSyncPackets` (`FikaHostWorld.cs:17`), `WorldPacket` (`FikaHostWorld.cs:18`), `OnDestroy` (`FikaHostWorld.cs:44`), `Update` (`FikaHostWorld.cs:56`) e `UpdateLootItems` (`FikaHostWorld.cs:116`).

**Granadas.** `HostGrenadeFactory` (`HostGrenadeFactory.cs:5`) cria as versões do host (`AddGrenade`, `HostGrenadeFactory.cs:7`; `AddSmokeGrenade`, `HostGrenadeFactory.cs:12`; `AddStunGrenade`, `HostGrenadeFactory.cs:17`). `FikaHostGrenade` (`FikaHostGrenade.cs:5`), `FikaHostSmokeGrenade` (`FikaHostSmokeGrenade.cs:3`) e `FikaHostStunGrenade` (`FikaHostStunGrenade.cs:3`) só dizem que têm dado de rede. `GameWorld_method_2_Patch` (`GameWorld_method_2_Patch.cs:9`, `Prefix`, `GameWorld_method_2_Patch.cs:18`) põe o estado da granada no pacote do mundo. **A granada de bot sai do host e é sincronizada como a de jogador.**

**Item jogado.** `GameWorld_ThrowItem_Patch` (`GameWorld_ThrowItem_Patch.cs:11`, `Postfix`, `GameWorld_ThrowItem_Patch.cs:23`) dá ao item jogado por bot ou pelo próprio jogador um sincronizador de posição (`ItemPositionSyncer.Create`, `GameWorld_ThrowItem_Patch.cs:29`). **Item que o bot larga no host aparece para o convidado.** O sincronizador fica para o F10.

**Trânsito.** `FikaHostTransitController` (`FikaHostTransitController.cs:16`) troca as reações do jogo por próprias (`PostConstruct`, `FikaHostTransitController.cs:32`; `OnHostPlayerEnter`, `FikaHostTransitController.cs:55`; `OnHostPlayerExit`, `FikaHostTransitController.cs:109`). Só deixa transitar quando todos os humanos vivos estão no ponto (`CheckForPlayers`, `FikaHostTransitController.cs:260`). O headless não conta. Os outros membros são `Sizes` (`FikaHostTransitController.cs:143`), `Timers` (`FikaHostTransitController.cs:173`), `InactivePointNotification` (`FikaHostTransitController.cs:205`), `InteractWithTransit` (`FikaHostTransitController.cs:228`), `Transit` (`FikaHostTransitController.cs:315`), `Dispose` (`FikaHostTransitController.cs:369`), `Init` (`FikaHostTransitController.cs:376`), `AliveTransitPlayers` (`FikaHostTransitController.cs:47`), `IsEvent` (`FikaHostTransitController.cs:45`), `_playersInTransitZone` (`FikaHostTransitController.cs:42`) e `_transittedPlayers` (`FikaHostTransitController.cs:43`). Bots não usam trânsito.

**Evento de Natal.** `HostRunddansController` (`HostRunddansController.cs:9`) trata a interação com o objeto do evento no host (`InteractWithEventObject`, `HostRunddansController.cs:12`), também quando vem de convidado ou do headless (`ObservedInteractWithEventObject`, `HostRunddansController.cs:61`; `ObservedHeadlessInteractWithEventObject`, `HostRunddansController.cs:125`). Ao mudar o estado, avisa todos (`OnTriggerStateChanged`, `HostRunddansController.cs:182`). Os avisos ao jogador são `NoRequiredItemNotification` (`HostRunddansController.cs:205`) e `NotInteractableNotification` (`HostRunddansController.cs:225`). Não toca bot.

**Outros patches.**

- `AbstractGame_InRaid_Patch` (`AbstractGame_InRaid_Patch.cs:11`, `Prefix`, `AbstractGame_InRaid_Patch.cs:19`) faz o "está em raid" do jogo responder sim para a raid do FIKA. O Cortex pode usar esse teste.
- `NonWaveSpawnScenario_Patch` (`NonWaveSpawnScenario_Patch.cs:8`, `PatchPrefix`, `NonWaveSpawnScenario_Patch.cs:13`) e `WaveSpawnScenario_Patch` (`WaveSpawnScenario_Patch.cs:8`, `PatchPrefix`, `WaveSpawnScenario_Patch.cs:13`) só deixam os cenários de spawn rodarem no host.
- `TransitControllerAbstractClass_Exist_Patch` (`TransitControllerAbstractClass_Exist_Patch.cs:9`, `Prefix`, `TransitControllerAbstractClass_Exist_Patch.cs:19`) faz o jogo achar o trânsito do FIKA.
- `AnticheatMipMapChecker_Start_Patch` (`AnticheatMipMapChecker_Start_Patch.cs:7`, `Prefix`, `AnticheatMipMapChecker_Start_Patch.cs:16`) destrói o verificador anticheat de texturas.

## 9. Fork em uso — `modded-V4-teste-sync` 2.10.6

Nenhuma mudança do fork no F02 toca o sistema de bots.

- **Barreira de registro do invasor** (item 029): o convidado só sai da tela de carga depois que o host confirma que o registrou (`ClientGameController.cs` do fork). Não tem tempo limite, só avisos.
- **Proteção ao nascer** (item 026): o jogador local ganha um `SpawnProtectionController` ao ser criado (`CoopGame.cs` do fork), ativado depois do início do mundo. Os detalhes ficam para o F10. ⚠️ Para o Cortex: um jogador recém-nascido pode estar imune por alguns segundos, e bot atirando nele gasta munição sem efeito.
- **Invasor nasce em lugar diferente** (item 025), mesmo com o host em "mesmo lugar" (`TarkovApplication_LocalGameCreator_Patch.cs` do fork).
- **Reconexão** manda posição e rotação do jogador (`CoopGame.cs` do fork).
- `FikaHostWorld` limpa as próprias listas e a referência no servidor ao ser destruído (`FikaHostWorld.cs` do fork).

## 10. O que o Cortex precisa saber

- **Toda raid com FIKA é coop**, e a IA roda só no host.
- **Bot nasce com atraso** quando há convidado. O pedido de bot e o bot pronto não são o mesmo instante.
- **O ritmo dos bots é do `BotStateManager`.** O Cortex precisa entender esse relógio antes de medir ou dividir o custo (F03).
- **No fim da raid, nada do Cortex pode lançar erro** ao reagir à destruição de bot. Senão a saída da raid trava.
- **Ignorar extraídos e espectadores.** Eles ficam no mundo: 500 m acima, ou mortos 75 m abaixo do chão.
- **Nível do APBS:** o dos PMCs vem de quem pede o bot (host, ou média da sala no headless); o "nível da raid", do último a entrar, só pesa no scav de jogador e em filtros de peças (§6, errata). Para o Cortex isso é só informação: o equipamento continua sendo do APBS.

## 11. Defeitos

Nada foi alterado.

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 1 | O laço de devolução de personagens relança o erro. | `CoopGame.cs:797` | Erro de qualquer mod ao destruir um personagem impede o resto do fim da raid. |
| 2 | O "nível da raid" do APBS fica com o último jogador a entrar. | APBS + FIKA | Scav de jogador e filtros de peças seguem quem entrou por último. É do APBS, que só guarda um valor. Errata de 2026-11-08: o nível dos PMCs não depende disso (§6). |
| 3 | `IsBarbedWireTrap` e `IsTrapDoorTrap` sem uso. | `HostGameController.cs:1096` | Código morto. |

## 12. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F2-C1 | Com FIKA, toda raid é coop e o host tem o único controlador de bots. | **Regra do Cortex:** nada de IA no convidado, nem busca do controlador de bots lá. |
| F2-C2 | Bot só nasce depois que todos os convidados carregam o modelo, até 120 s. | **Regra do Cortex:** tratar o bot pelo evento de nascimento, não pelo pedido. |
| F2-C3 | A atualização dos bots passa pelo `BotStateManager`. | Levar ao F03: medir e encaixar o LOD do Cortex nesse relógio. |
| F2-C4 | Erro ao destruir personagem trava o fim da raid. | **Regra do Cortex:** limpeza de fim de raid nunca lança erro. |
| F2-C5 | Jogador extraído fica 500 m acima, e espectador morto 75 m abaixo. | **Regra do Cortex:** ignorar extraídos e quem está fora da malha. |
| F2-C6 | "Nível da raid" do APBS é do último a entrar; o nível dos PMCs vem de quem pede o bot (errata de 2026-11-08, §6). | Fora do Cortex. Levar ao bloco do SPT server, se quiser corrigir no APBS. |
| F2-C7 | Item jogado e granada de bot são sincronizados pelo host. | Levar ao F09 e ao F10 para confirmar o que o convidado vê. |
| F2-C8 | Minas e arames rodam no host. | Levar ao F10: se atingem bot. |
| F2-C9 | Jogador recém-nascido pode estar imune no fork. | Levar ao F10 (`SpawnProtectionController`). |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `AbstractGame_InRaid_Patch`

`typeof(AbstractGame).GetProperty(nameof(AbstractGame.InRaid)).GetGetMethod()` · `GetTargetMethod`

### `GameWorld_Create_Patch`

`.GetMethod(nameof(GameWorld.Create), BindingFlags.Static \| BindingFlags.Public)` · `GetTargetMethod`

### `GameWorld_ThrowItem_Patch`

`typeof(GameWorld).GetMethods()` · `_networkPhysics` · `GetTargetMethod`

### `GameWorld_method_2_Patch`

`.GetMethod(nameof(GameWorld.method_2))` · `GetTargetMethod`

### `BaseLocalGame_method_14_Patch`

`.GetMethod(nameof(BaseLocalGame` · `GetTargetMethod`

### `NonWaveSpawnScenario_Patch`

`GetTargetMethod` · `typeof(NonWavesSpawnScenario).GetProperty(nameof(NonWavesSpawnScenario.Enabled)).SetValue(__instance, result)`

### `TarkovApplication_LocalGameCreator_Patch`

`.GetMethod(nameof(TarkovApplication.method_49))` · `GetTargetMethod` · `_tarkovApplication` · `_pmcProfile` · `_scavProfile` · `_location`

### `TarkovApplication_LocalGamePreparer_Patch`

`typeof(TarkovApplication).GetMethod(nameof(TarkovApplication.method_41))` · `GetTargetMethod`

### `WaveSpawnScenario_Patch`

`GetTargetMethod` · `typeof(WavesSpawnScenario).GetProperty(nameof(WavesSpawnScenario.Enabled)).SetValue(__instance, result)`

### `TransitControllerAbstractClass_Exist_Patch`

`.GetMethod(nameof(TransitControllerAbstractClass.Exist))` · `GetTargetMethod`

### `ClientGameController`

`ExfiltrationReceived` · `HasReceivedLoot`

### `SetupGamePlayerOwnerHandler`

`_inputTree` · `_insurance` · `_backEndSession` · `_gameUI` · `_location`

### `CoopGame`

`StopFromCancel` · `SavePlayer` · `GetOwnSentItems` · `exitName` · `delay` · `ToggleDebug` · `vmethod_7` · `CleanUp`

### `ExitManager`

`baseLocalGame_0`

### `HostGameController`

`_botStateManager` · `nextOperationId` · `ClearHostAI` · `StopBotsSystem`

### `FikaHostTransitController`

`_localRaidSettings`

### `FikaHostWorld`

`_server` · `_gameWorld` · `_grenadeData` · `_hasCriticalData`

### `AnticheatMipMapChecker_Start_Patch`

`GetTargetMethod`

### `ScreenUpdater`

`_matchmakerPlayerControllerClass` · `_coopGame`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `NonWaveSpawnScenario_Patch`

`typeof(NonWavesSpawnScenario).GetMethod(nameof(NonWavesSpawnScenario.Run))` · `PatchPrefix`

### `WaveSpawnScenario_Patch`

`typeof(WavesSpawnScenario).GetMethod(nameof(WavesSpawnScenario.Run))` · `PatchPrefix`

### `SetupGamePlayerOwnerHandler`

`HandleSetup`

### `ExitManager`

`ExitOverride`

### `FikaHostTransitController`

`PostConstruct` · `_server` · `_playersInTransitZone` · `_transittedPlayers` · `IsEvent` · `OnHostPlayerEnter` · `OnHostPlayerExit` · `Sizes` · `Timers` · `InactivePointNotification` · `InteractWithTransit` · `CheckForPlayers` · `Dispose` · `Init`

### `AbstractGame_InRaid_Patch`

`Prefix`

### `AnticheatMipMapChecker_Start_Patch`

`Prefix`

### `GameWorld_Create_Patch`

`Prefix` · `CreateHideoutWorld`

### `GameWorld_ThrowItem_Patch`

`Postfix`

### `GameWorld_method_2_Patch`

`Prefix`

### `BaseLocalGame_method_14_Patch`

`Prefix`

### `ScreenUpdater`

`UpdateStatus` · `Dispose`

### `TransitControllerAbstractClass_Exist_Patch`

`Prefix`
