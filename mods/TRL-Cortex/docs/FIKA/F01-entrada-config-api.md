---
title: FIKA — F01 — Entrada, configuração, API para outros mods e utilitários
mod: Fika.Core 2.3.9 (fork em uso: modded-V4-teste-sync 2.10.6)
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (formato profundo)
---

# FIKA — F01 — Entrada, configuração, API para outros mods e utilitários

> Fonte: `mods/FIKA/original/Fika-Plugin/Fika.Core`. Lista: [`F01-lista-arquivos.txt`](F01-lista-arquivos.txt). Inventário: [`F01-inventario-membros.md`](F01-inventario-membros.md) (22 arquivos, 2901 linhas).
> Fork: `mods/FIKA/modded-V4-teste-sync`, que é o instalado em `E:\Tarkov Red Line` (2.10.6, log de 2026-11-03). Ver §7.
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **Saber onde está é barato.** O FIKA guarda num lugar só se o computador é host, convidado ou headless. É uma leitura simples, sem custo.
- **A IA roda onde o FIKA não é convidado.** Fora da raid, o FIKA não marca nem host nem convidado. A regra segura é "rodar a IA se não for convidado".
- **Todo jogador humano está no mesmo grupo,** chamado `Fika`, com qualquer facção. Para a hostilidade do §19, o Cortex não pode tratar esse grupo como um esquadrão de verdade.
- **Os eventos do FIKA servem para avisar outros mods,** mas têm dois defeitos. Não dá para cancelar a inscrição, e o erro de um mod interrompe os outros. O Cortex deve se inscrever uma vez só, ao abrir o jogo, e nunca deixar um erro escapar.
- **A configuração tem duas partes.** Parte é do próprio jogador, e parte vem do servidor, como fogo amigo. A parte local só existe alguns segundos depois de abrir o jogo.
- **O FIKA confere os mods de todo mundo.** O servidor recebe a assinatura de cada DLL e pode recusar a entrada. O Cortex precisa estar igual em todos os computadores.
- **Defeito do nosso fork:** seis patches do fork são ligados duas vezes. O log confirma. Um deles envia pela rede a sincronização de bolsa largada no chão, e pode estar ligado à duplicação visual do item 033.

## 2. Respostas às perguntas do bloco

1. **Como o FIKA entra no jogo, e o que exige ou recusa?** §3.
2. **Que API ele oferece a outros mods, e quais eventos o Cortex pode escutar?** §6.
3. **Como um mod sabe se está no host, no convidado ou no headless?** §5.

## 3. Entrada — `FikaPlugin`, `InternalBundleLoader`, `TaskExtensions`, `AssemblyInfo` e `GlobalUsings`

**Exigências.** `FikaPlugin` (`FikaPlugin.cs:46`) só carrega no `EscapeFromTarkov.exe` e depende de quatro plugins do SPT: custom, singleplayer, core e debugging. A dependência existe para carregar depois deles e desligar alguns patches do SPT. A versão vem de `FikaVersion` (`FikaPlugin.cs:48`), e o `AssemblyInfo` usa a mesma constante.

**Ordem do `Awake`** (`FikaPlugin.cs:117`):

1. Cria o gerenciador de patches em modo automático (`_patchManager`, `FikaPlugin.cs:76`) e a configuração.
2. Busca no servidor a configuração do NAT punch (`GetNatPunchServerConfig`, `FikaPlugin.cs:250`).
3. Liga todos os patches (`EnableModulePatches`, `FikaPlugin.cs:177`) e desliga sete patches do SPT (`DisableSPTPatches`, `FikaPlugin.cs:352`), como o de reputação de scav e o de perfil no fim da raid.
4. Busca no servidor a configuração do cliente (`GetClientConfig`, `FikaPlugin.cs:245`).
5. Prepara os cérebros do jogo (`BotSettingsRepoClass.Init`, `FikaPlugin.cs:137`) e baixa **todas as dificuldades de bot** do servidor (`GetBotDifficulties`, `FikaPlugin.cs:139`). Quem usa isso é o `BotCacher_Patch`, no F10 (`BotDifficulties`, `BotCacher_Patch.cs:20`).
6. Registra os comandos de console (`RegisterCommandGroup`, `FikaPlugin.cs:140`).

**Modo automático do SPT, conferido na DLL.** O `PatchManager` do `spt-reflection` liga **toda** classe de patch do assembly que não seja abstrata e não tenha `IgnoreAutoPatch`, cada uma num `try/catch` próprio. No original, só 5 arquivos têm essa marca, e eles são ligados à mão. O `PatchManager` não tem fonte no repositório: li a DLL instalada.

**Depois de abrir.** `Start` (`FikaPlugin.cs:157`) dispara duas tarefas fora da thread principal. `GetTarkovApp` (`FikaPlugin.cs:166`) espera o aplicativo existir. `RunChecks` (`FikaPlugin.cs:220`) espera 5 segundos e então:

- confere a versão do servidor (`VerifyServerVersion`, `FikaPlugin.cs:183`). O mínimo é `_requiredServerVersion` (`FikaPlugin.cs:74`), e a falha fecha o jogo (`ShowServerCheckFailMessage`, `FikaPlugin.cs:206`);
- confere os mods (§6);
- busca o IP público (`WanIP`, `FikaPlugin.cs:65`).

**Textos e configuração.** `WaitForLocales` (`FikaPlugin.cs:268`) espera os textos do jogo e só então monta a configuração local. No headless, não espera os textos. `GetLocalAddresses` (`FikaPlugin.cs:285`) lista os IPs da máquina para a tela de rede, e guarda em `LocalIPs` (`FikaPlugin.cs:64`).

**Membros simples.** `Instance` (`FikaPlugin.cs:52`), `EFTVersionMajor` (`FikaPlugin.cs:53`), `FikaLogger` (`FikaPlugin.cs:54`), `LocalesLoaded` (`FikaPlugin.cs:61`), `BotDifficulties` (`FikaPlugin.cs:62`), `ModHandler` (`FikaPlugin.cs:63`), `Settings` (`FikaPlugin.cs:66`), `GameUi` (`FikaPlugin.cs:67`), `Crc32` (`FikaPlugin.cs:69`, assinatura da própria DLL), `BundleLoaderPlugin` (`FikaPlugin.cs:70`), `NotificationManager` (`FikaPlugin.cs:71`), `_tarkovApp` (`FikaPlugin.cs:77`) e `HeadlessRequesterWebSocket` (`FikaPlugin.cs:79`). NAT punch: `FikaNATPunchMasterServer` (`FikaPlugin.cs:49`), `FikaNATPunchMasterPort` (`FikaPlugin.cs:50`), `NatPunchServerEnable` (`FikaPlugin.cs:111`), `NatPunchServerIP` (`FikaPlugin.cs:112`), `NatPunchServerPort` (`FikaPlugin.cs:113`) e `NatPunchServerNatIntroduceAmount` (`FikaPlugin.cs:114`). Créditos: `RespectedPlayersList` (`FikaPlugin.cs:81`) e `DevelopersList` (`FikaPlugin.cs:98`). Listas de opções: `EPingSound` (`FikaPlugin.cs:363`), `EQuestSharingTypes` (`FikaPlugin.cs:378`) e `ELoadPriority` (`FikaPlugin.cs:389`).

**Arte do FIKA.** `InternalBundleLoader` (`InternalBundleLoader.cs:17`) carrega da memória da DLL um pacote único de arte (`LoadBundles`, `InternalBundleLoader.cs:29`). `GetFikaAsset` (`InternalBundleLoader.cs:66`) entrega as telas, e `GetFikaSprites` (`InternalBundleLoader.cs:94`) os ícones de ping. Nada disso toca bot.

**Tarefa solta.** `Forget` (`TaskExtensions.cs:13`) espera uma tarefa e registra o erro, em vez de perdê-lo calado. O `GlobalUsings` só importa a biblioteca de rede e o Unity para o projeto inteiro.

**Lógica a aproveitar:** desligar, ao abrir, só o que conflita; conferir a versão do parceiro (aqui, o servidor); e não segurar o carregamento do jogo com pedidos de rede longos.

## 4. Configuração — `FikaConfig` e `ConfigurationManagerAttributes`

**Duas fontes.** `FikaConfig` (`FikaConfig.cs:21`) guarda as opções do jogador e as que vêm do servidor.

**Opções do jogador.** `SetupConfig` (`FikaConfig.cs:154`) cria cada opção por `SetupSetting` (`FikaConfig.cs:138`). Se o nome traduzido der erro, ela tenta o nome em inglês e mostra um aviso na tela. `CleanConfigString` (`FikaConfig.cs:862`) tira caracteres proibidos do título da seção. `SetupConfigEventHandlers` (`FikaConfig.cs:852`) só reage a uma opção (`OfficialVersion_SettingChanged`, `FikaConfig.cs:857`). `ConfigurationManagerAttributes` (`ConfigurationManagerAttributes.cs:28`) é o modelo padrão do BepInEx para o painel F12.

⚠️ **As opções locais só existem depois dos textos.** `SetupConfig` roda dentro de `WaitForLocales`, segundos depois do `Awake`. Antes disso, qualquer `ConfigEntry` do FIKA é nulo. Um mod que leia, por exemplo, `NoAI` muito cedo recebe erro. O Cortex não deve ler opção do FIKA antes da raid.

**Opções que tocam os bots:**

| Opção | Padrão | O que faz | Onde é usada |
|---|---|---|---|
| `NoAI` (`FikaConfig.cs:200`) | desligado | Impede bots de nascer. | `NoAI` (`HostGameController.cs:585`) e `NoAI` (`TarkovApplication_LocalGameCreator_Patch.cs:63`) |
| `DisableBotMetabolism` (`FikaConfig.cs:821`) | desligado | Desliga fome e sede dos bots. | `DisableBotMetabolism` (`HostGameController.cs:270`) |
| `StrictInventorySync` (`FikaConfig.cs:831`) | ligado | Sincronização estrita de inventário. | F03 e F07 |
| `SendRate` (`FikaConfig.cs:801`) | médio | Envios por segundo: baixo 10, médio 20, alto 30 (`ToNumber`, `FikaGlobals.cs:426`). | F07 |
| `LoadPriority` (`FikaConfig.cs:218`) | baixo | Prioridade para carregar outros jogadores, e bots no convidado. | F03 |
| `MaxBundleLock` (`FikaConfig.cs:227`) | 5 | Quantos pacotes de arte carregam juntos. O texto diz que o jogo usa 1 e que isso deixa bot lento para aparecer no convidado. | F03 |

As outras opções são de tela, ping, chat, rede e câmera livre (F12a, F12b e F07).

⚠️ **Padrão errado.** `ShowBrokenLimbs` (`FikaConfig.cs:489`) usa como padrão a variável de erro `failed`. Na prática fica desligado, salvo se alguma opção anterior tiver falhado. É defeito pequeno, só de tela.

**Opções do servidor.** `GetClientConfig` (`FikaConfig.cs:883`) copia o que o servidor manda. As que importam para os bots são `FriendlyFire` (`FikaConfig.cs:888`), `DynamicVExfils` (`FikaConfig.cs:889`), `UseInertia` (`FikaConfig.cs:895`) e `AllowSpectateBots` (`FikaConfig.cs:903`). `InstantLoad` (`FikaConfig.cs:904`) e `FastLoad` (`FikaConfig.cs:905`) não podem ficar ligadas juntas, e a primeira vence. Com a reanimação ligada no servidor, liga mais dois patches (`ReviveConfig`, `FikaConfig.cs:906`).

## 5. Saber onde está — `FikaBackendUtils` e `EClientType`

**O papel do computador.** `ClientType` (`FikaBackendUtils.cs:51`) usa `EClientType` (`FikaBackendUtils.cs:18`): nenhum, convidado ou host.

| Propriedade | Verdadeiro quando | Quem liga |
|---|---|---|
| `IsServer` (`FikaBackendUtils.cs:126`) | o computador hospeda a raid | `CreateMatch` (`FikaBackendUtils.cs:216`), com `ClientType` (`FikaBackendUtils.cs:228`) |
| `IsClient` (`FikaBackendUtils.cs:136`) | o computador entrou na raid de outro | `ClientType` (`MainMenuUIScript.cs:336`) e `ClientType` (`MatchMakerUIScript.cs:450`) |
| `IsHeadless` (`FikaBackendUtils.cs:59`) | o computador é o headless, que é sempre host | `IsHeadless` (`FikaHeadlessPlugin.cs:129`) |
| `IsHeadlessGame` (`FikaBackendUtils.cs:67`) | o host da raid é um headless | `IsHeadlessGame` (`FikaPingingClient.cs:82`) |
| `IsSinglePlayer` (`FikaBackendUtils.cs:146`) | é host e ninguém está conectado | — |
| `IsInRaid` (`FikaGlobals.cs:107`) | existe um jogo do FIKA em andamento | — |

Ao destruir a rede, o papel volta a nenhum (`ClientType`, `NetManagerUtils.cs:141`). Fora da raid, `IsServer` e `IsClient` são falsos ao mesmo tempo.

**Regra para o Cortex:** rodar a IA quando `IsClient` for falso. Testar `IsServer` deixaria o Cortex desligado em qualquer caminho que crie a raid sem passar por `CreateMatch`. ⚠️ Ainda não conferi se a raid solo e o headless passam por ele: fica para o F02 e o F13.

**Comparação com o SAIN.** O SAIN lê `IsClient` por reflexão, e a cada frame ([S01 §12](../SAIN/S01-entrada-registro-interop.md)). O Cortex deve buscar a propriedade uma vez só, ao abrir o jogo, e guardar um delegado. Assim ele funciona sem o FIKA instalado e sem custo por frame.

**Outros estados.** `IsReconnect` (`FikaBackendUtils.cs:63`), `IsHeadlessRequester` (`FikaBackendUtils.cs:71`), `IsTransit` (`FikaBackendUtils.cs:75`), `IsSpectator` (`FikaBackendUtils.cs:79`), `IsHostNatPunch` (`FikaBackendUtils.cs:83`) e `IsScav` (`FikaBackendUtils.cs:50`). Sobre a partida: `GroupId` (`FikaBackendUtils.cs:154`), `RaidCode` (`FikaBackendUtils.cs:155`), `ServerGuid` (`FikaBackendUtils.cs:159`), `HostLocationId` (`FikaBackendUtils.cs:86`), `RemoteEndPoint` (`FikaBackendUtils.cs:84`) e `LocalPort` (`FikaBackendUtils.cs:85`). Configuração da raid: `CachedRaidSettings` (`FikaBackendUtils.cs:87`) e `CustomRaidSettings` (`FikaBackendUtils.cs:89`), do tipo `FikaCustomRaidSettings` (`FikaBackendUtils.cs:311`): clima próprio, sem sobrepeso e sem stamina de pernas ou braços.

**Perfil e grupo.** `Profile` (`FikaBackendUtils.cs:30`) guarda o perfil do jogador local em `_profile` (`FikaBackendUtils.cs:99`), e `PMCName` (`FikaBackendUtils.cs:46`) dá o apelido. `GroupPlayers` (`FikaBackendUtils.cs:88`) e `AddPartyMembers` (`FikaBackendUtils.cs:248`) montam o painel do grupo no menu.

**Trânsito e reconexão.** `TransitData` (`FikaBackendUtils.cs:160`), guardado em `_transitData` (`FikaBackendUtils.cs:178`) e zerado por `ResetTransitData` (`FikaBackendUtils.cs:180`). `RequestFikaWorld` (`FikaBackendUtils.cs:91`), `ReconnectPosition` (`FikaBackendUtils.cs:92`) e `ReconnectRotation` (`FikaBackendUtils.cs:93`) servem à reconexão.

**Telas.** `MatchMakerAcceptScreenInstance` (`FikaBackendUtils.cs:95`), `PlayersRaidReadyPanel` (`FikaBackendUtils.cs:96`) e `MatchMakerGroupPreview` (`FikaBackendUtils.cs:97`).

**Criar e entrar.** `CreateMatch` (`FikaBackendUtils.cs:216`) gera o código da sala (`GenerateRaidCode`, `FikaBackendUtils.cs:234`) e avisa o servidor. `JoinMatch` (`FikaBackendUtils.cs:185`) recusa a entrada se a versão do jogo ou a assinatura do FIKA forem diferentes das do host. `CleanUpVariables` (`FikaBackendUtils.cs:101`) zera o estado no fim, mas mantém algumas marcas durante um trânsito.

## 6. API para outros mods — `FikaEventDispatcher`, eventos, `FikaModHandler`, `FikaGlobals` e `ThrottledMono`

**Eventos.** `FikaEventDispatcher` (`FikaEventDispatcher.cs:9`) tem um evento único, `OnFikaEvent` (`FikaEventDispatcher.cs:21`), com o tipo `FikaEventHandler` (`FikaEventDispatcher.cs:15`). `DispatchEvent` (`FikaEventDispatcher.cs:28`) avisa todos os inscritos. `SubscribeEvent` (`FikaEventDispatcher.cs:38`) inscreve um filtro por tipo. Todos os eventos herdam de `FikaEvent` (`FikaEvent.cs:3`).

| Evento | Quando dispara | Onde |
|---|---|---|
| `AbstractGameCreatedEvent` (`AbstractGameCreatedEvent.cs:5`) | o jogo coop foi criado | `AbstractGameCreatedEvent` (`TarkovApplication_LocalGameCreator_Patch.cs:204`) |
| `FikaGameCreatedEvent` (`FikaGameCreatedEvent.cs:5`) | idem, com o tipo do FIKA | `FikaGameCreatedEvent` (`CoopGame.cs:141`) |
| `FikaNetworkManagerCreatedEvent` (`FikaNetworkManagerCreatedEvent.cs:5`) | a rede foi criada | `FikaNetworkManagerCreatedEvent` (`NetManagerUtils.cs:198`) |
| `GameWorldStartedEvent` (`GameWorldStartedEvent.cs:5`) | o mundo começou | `GameWorldStartedEvent` (`CoopGame.cs:400`) |
| `FikaRaidStartedEvent` (`FikaRaidStartedEvent.cs:3`) | a raid começou, com `IsServer` | `FikaRaidStartedEvent` (`BaseGameController.cs:377`) |
| `PeerConnectedEvent` (`PeerConnectedEvent.cs:5`) | alguém conectou | `PeerConnectedEvent` (`FikaServer.cs:769`) |
| `PeerDisconnectedEvent` (`PeerDisconnectedEvent.cs:5`) | alguém saiu | `PeerDisconnectedEvent` (`FikaServer.cs:897`) |
| `FikaGameEndedEvent` (`FikaGameEndedEvent.cs:5`) | a raid acabou, com o motivo | `FikaGameEndedEvent` (`CoopGame.cs:720`) |
| `FikaNetworkManagerDestroyedEvent` (`FikaNetworkManagerDestroyedEvent.cs:5`) | a rede foi destruída | `FikaNetworkManagerDestroyedEvent` (`FikaServer.cs:603`) |

O convidado também dispara os de conexão e o de rede destruída, pelo `FikaClient`. Os detalhes de cada momento ficam no F02 e no F07.

⚠️ **Defeito: não dá para cancelar a inscrição.** `UnsubscribeEvent` (`FikaEventDispatcher.cs:54`) cria uma função nova e tenta removê-la. Essa função nunca foi inscrita, então nada sai. Quem se inscreve a cada raid acumula inscrições: a função roda duas, três, dez vezes, e o objeto preso na inscrição nunca é liberado.

⚠️ **Defeito: um erro interrompe os outros.** `DispatchEvent` chama os inscritos sem proteção. Se um mod lança erro, os inscritos seguintes não recebem o evento, e o erro sobe para o FIKA no meio do início ou do fim da raid.

**Regra para o Cortex:** se usar esses eventos, inscrever uma vez só, ao abrir o jogo; proteger o próprio código com `try/catch`; e não guardar objeto da raid dentro da função inscrita.

**Conferência de mods.** `FikaModHandler` (`FikaModHandler.cs:23`) roda `VerifyMods` (`FikaModHandler.cs:39`): calcula a assinatura de cada DLL carregada (`CRC32C.Compute`, `FikaModHandler.cs:50`) e manda a lista ao servidor (`PostJson`, `FikaModHandler.cs:64`). O servidor responde com mods proibidos, faltando ou diferentes. Com erro, `InformInstallationError` (`FikaModHandler.cs:119`) espera a tela e `ShowModErrorMessage` (`FikaModHandler.cs:129`) fecha o jogo em 15 segundos. `HandleModSpecificPatches` (`FikaModHandler.cs:107`) liga uma correção de tela quando o UI Fixes não está instalado. O log usa `_logger` (`FikaModHandler.cs:25`), e `SPTCoreVersion` (`FikaModHandler.cs:31`) guarda a versão do SPT.

**Detecção de SAIN e QuestingBots: sem uso.** `CheckSpecialMods` (`FikaModHandler.cs:150`) marca `QuestingBotsLoaded` (`FikaModHandler.cs:27`), `SAINLoaded` (`FikaModHandler.cs:28`) e `UIFixesLoaded` (`FikaModHandler.cs:29`). No plugin e no headless, só a marca do UI Fixes é lida. O FIKA não muda nada para SAIN ou QuestingBots.

**Para o Cortex:** ⚠️ HIPÓTESE, a conferir no bloco do SPT server: a lista de mods exigidos é configurada no servidor. Se o Cortex estiver lá, todos precisam da mesma DLL, e um amigo com versão antiga não entra.

**Utilitários de grupo e perfil.** `FikaGlobals` (`FikaGlobals.cs:24`) reúne funções soltas.

- `IsGroupMember` (`FikaGlobals.cs:317`) testa se o grupo é `FikaGroupId` (`FikaGlobals.cs:29`), o texto `Fika`. Todo humano recebe esse grupo e esse time ao entrar na raid: o local em `SetupMainPlayer` (`FikaPlayer.cs:1687`), e os outros no `ObservedPlayer` (F05a). O FIKA usa isso para saber se quem matou foi um jogador (`FikaGroupId`, `FikaBot.cs:178`; `FikaGroupId`, `FikaPlayer.cs:1124`).
- `IsPlayerProfile` (`FikaGlobals.cs:218`) adivinha se um perfil é de jogador: tem mascote, data de cadastro ou apelido principal. É usado para desligar a ocultação de modelo de jogadores (`IsPlayerProfile`, `ObservedPlayer.cs:259`).
- `BlockedInteractions` (`FikaGlobals.cs:46`) lista animações que **não** são enviadas: largar mochila, ligar e desligar visão noturna e protetor facial, e bipé (`BlockedInteractions`, `FikaPlayer.cs:1382`). O motivo e o efeito no convidado ficam para o F04 e o F08.
- `WeaponSlots` (`FikaGlobals.cs:53`) lista os três slots de arma.

**Outros utilitários.** Perfil e sessão: `GetSession` (`FikaGlobals.cs:227`), `GetProfile` (`FikaGlobals.cs:243`), `GetLiteProfile` (`FikaGlobals.cs:265`, perfil sem enciclopédia, seguro e contadores) e `SetProfileNickname` (`FikaGlobals.cs:208`). Itens: `SpawnItemInWorld` (`FikaGlobals.cs:171`) e `SpawnItemRoutine` (`FikaGlobals.cs:176`), usados por comando de console, e `GetLootItemPositionItem` (`FikaGlobals.cs:152`). Acesso a campos privados sem reflexão repetida: `CreateGetter` (`FikaGlobals.cs:511`) e `CreateSetter` (`FikaGlobals.cs:538`), que compilam o acesso uma vez. `ClearDelegates` (`FikaGlobals.cs:326`) tira todos os inscritos de um evento.

Os demais membros estão no apêndice.

**Tarefa em ritmo fixo.** `ThrottledMono` (`ThrottledMono.cs:7`) chama `Tick` (`ThrottledMono.cs:49`) um número fixo de vezes por segundo (`UpdateRate`, `ThrottledMono.cs:13`), com o tempo real do frame. Só o `BTRViewSynchronizer` (`BTRViewSynchronizer.cs:11`) usa.

## 7. Fork em uso — `modded-V4-teste-sync` 2.10.6

**Correção da divisão aprovada.** A divisão previa o `modded-V4` (2.8.2) como delta. A DLL instalada em `E:\Tarkov Red Line` é a **2.10.6**, de 2026-11-02, que vem do `modded-V4-teste-sync`. No SERVER TEST está uma 2.3.21 antiga, de setembro. O `teste-sync` é o V4 com 16 arquivos a mais. A partir deste bloco, o delta é contra o `teste-sync`.

**Patches ligados duas vezes (defeito confirmado).** O fork chama `EnablePatch` à mão para seis patches de inventário em `EnableModulePatches` (`FikaPlugin.cs`), logo depois do modo automático. O comentário do fork supõe que classes aninhadas não são achadas no modo automático, mas são. Nenhuma das seis tem `IgnoreAutoPatch`. O Harmony não recusa repetição: a lista de patches só cresce. O log de 2026-11-03 mostra cada uma das seis ligada duas vezes (linhas 254 a 309 do `LogOutput.log`).

- `MoveOperationOrphanSyncPatch` (`MoveOperationOrphanSyncPatch.cs:26`) e `SplitOperationOrphanSyncPatch` (`SplitOperationOrphanSyncPatch.cs:22`) enviam pela rede a sincronização de bolsa largada no chão. Rodando duas vezes, cada movimento envia **dois** avisos.
- ⚠️ HIPÓTESE: isso pode ter relação com o item visto na mochila e no chão (itens 032 e 033 do FIKA). Não medi.
- O host roda esse patch também quando um **bot** mexe numa bolsa largada no chão. O saque do Cortex passaria por aí.

**Travas de item entre jogadores.** O fork acrescenta `RemoteItemLockRegistry` (`RemoteItemLockRegistry.cs:17`), `LocalLockAttemptTracker` (`LocalLockAttemptTracker.cs:19`), `NativeItemLockBridge` (`NativeItemLockBridge.cs:32`) e `RemotelyLockedError` (`RemotelyLockedError.cs:15`), do item 023. Elas impedem dois jogadores de carregar o mesmo carregador ao mesmo tempo. A trava nativa vale para qualquer ação naquele item, no computador que a acendeu. ⚠️ HIPÓTESE: um bot no host tentando pegar um carregador que um convidado está carregando recebe erro. O saque do Cortex precisa tratar a recusa sem travar.

**Outras mudanças do F01:** senha opcional ao criar e entrar na sala, nos métodos `CreateMatch` e `JoinMatch` (`FikaBackendUtils.cs` do fork, item 010); a marca `IsInvasion` (item 025); e a opção `LogInventoryLockLifecycle` (`FikaConfig.cs` do fork). Nenhuma toca a IA.

## 8. O que o Cortex precisa saber

- **Onde rodar:** IA só quando `IsClient` for falso. A propriedade é lida por delegado guardado uma vez.
- **Sem dependência do FIKA:** tudo por reflexão no início, e o Cortex funciona igual sem ele.
- **Grupo dos humanos:** todos os jogadores humanos têm grupo e time `Fika`. Na hostilidade do §19, "mesmo grupo" de humano precisa vir de outra fonte, não do `GroupId`.
- **Eventos:** inscrição única, com proteção contra erro.
- **Opções do FIKA:** não ler antes da raid.
- **Mesma DLL em todos:** o FIKA pode exigir isso pelo servidor.

## 9. Defeitos

Nada foi alterado.

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 1 | `UnsubscribeEvent` não remove nada. | original | Inscrições se acumulam e prendem objetos. |
| 2 | `DispatchEvent` sem proteção. | original | Erro de um mod tira o evento dos outros e sobe para o FIKA. |
| 3 | `ShowBrokenLimbs` usa `failed` como padrão. | original | Só de tela. |
| 4 | Detecção de SAIN e QuestingBots sem uso. | original | Código morto. |
| 5 | **Seis patches ligados duas vezes.** | fork | Dois avisos de rede por movimento em bolsa no chão. Confirmado no log. |

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F1-C1 | O FIKA diz o papel do computador numa propriedade estática. | **Regra do Cortex:** IA só quando `IsClient` for falso, lido por delegado guardado no início. |
| F1-C2 | Todo humano está no grupo `Fika`. | **Regra do Cortex:** o grupo de humano para a hostilidade não vem do `GroupId` (§19). |
| F1-C3 | Eventos do FIKA sem cancelamento e sem proteção. | **Regra do Cortex:** inscrição única no início, com `try/catch`. |
| F1-C4 | Opções locais do FIKA só existem segundos depois de abrir. | **Regra do Cortex:** não ler opção do FIKA antes da raid. |
| F1-C5 | O FIKA baixa as dificuldades de bot do servidor ao abrir. | Levar ao F10 (`BotCacher_Patch`) e ao bloco do SPT server. |
| F1-C6 | O servidor pode exigir a mesma DLL em todos. | Levar ao bloco do SPT server. |
| F1-C7 | Raid solo e headless podem criar a raid sem `CreateMatch`. | Levar ao F02 e ao F13. |
| F1-C8 | Patch de bolsa no chão ligado duas vezes no fork. | Anotado no item 034 do FIKA, fora do Cortex. |
| F1-C9 | Trava de item do fork pode recusar o saque de bot. | Levar ao F03 e à construção do saque do Cortex. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `enum`

`EFikaSprite` · `EFikaAsset`

### `FikaConfig`

`return _config.Bind(section, key, defValue, configDescription);` · `return _config.Bind(section, fallback, defValue, configDescription);` · `LastVersion = _config.Bind("Hidden", "Last Version", "0",` · `_config` · `LastVersion` · `DevMode` · `NoLoot` · `UseHeadlessIfAvailable` · `ShowNotifications` · `AutoExtract` · `ShowExtractMessage` · `ExtractKey` · `ShowPlayerList` · `EnableChat` · `ChatKey` · `EnableOnlinePlayers` · `OnlinePlayersScale` · `UseNamePlates` · `HideHealthBar` · `UseHealthNumber` · `UsePlateFactionSide` · `HideNamePlateInOptic` · `NamePlateUseOpticZoom` · `DecreaseOpacityNotLookingAt` · `NamePlateScale` · `OpacityInADS` · `MaxDistanceToShow` · `MinimumOpacity` · `ShowEffects` · `UseOcclusion` · `FullHealthColor` · `LowHealthColor` · `NamePlateTextColor` · `QuestTypesToShareAndReceive` · `QuestSharingNotifications` · `EasyKillConditions` · `SharedKillExperience` · `SharedBossExperience` · `UsePingSystem` · `PingButton` · `PingColor` · `PingSize` · `PingTime` · `PlayPingAnimation` · `ShowPingDuringOptics` · `PingUseOpticZoom` · `PingScaleWithDistance` · `PingMinimumOpacity` · `ShowPingRange` · `PingSound` · `GiveUpKey` · `FreeCamButton` · `AZERTYMode` · `DroneMode` · `KeybindOverlay` · `ForceIP` · `ForceBindIP` · `UDPPort` · `UseUPnP` · `UseNATPunching` · `ConnectionTimeout` · `UseFikaNATPunchServer` · `AllowVOIP` · `UseBTR` · `AllowFreeCam` · `AllowSpectateFreeCam` · `AllowItemSending` · `BlacklistedItems` · `ForceSaveOnDeath` · `SharedQuestProgression` · `CanEditRaidSettings` · `EnableTransits` · `AnyoneCanStartRaid` · `AllowNamePlates` · `RandomLabyrinthSpawns` · `PMCFoundInRaid` · `advancedDefaultHeader` · `coopDefaultHeader` · `coopDefaultNamePlatesHeader` · `coopDefaultQuestSharingHeader` · `coopDefaultPingingHeader` · `coopDefaultRevivalHeader` · `coopDefaultDebugHeader` · `networkDefaultHeader`

### `InternalBundleLoader`

`_masterBundle`

### `ConfigurationManagerAttributes`

`ShowRangeAsPercent` · `CustomDrawer` · `CustomHotkeyDrawer` · `CustomHotkeyDrawerFunc` · `Browsable` · `Category` · `DefaultValue` · `HideDefaultButton` · `HideSettingName` · `Description` · `DispName` · `Order` · `ReadOnly` · `IsAdvanced` · `ObjToStr` · `StrToObj`

### `ThrottledMono`

`_secondsPerTick` · `_tickTimer` · `Awake`

### `FikaCustomRaidSettings`

`UseCustomWeather` · `DisableOverload` · `DisableLegStamina` · `DisableArmStamina` · `ToString`

### `FikaGlobals`

`TransitTraderId` · `TransitTraderName` · `DefaultTransitId` · `PingMask` · `EmptyCallbackDelegate` · `EmptyActionDelegate` · `PingRange` · `_inputTree` · `_voipHandler` · `GetOtherPlayerSensitivity` · `GetLocalPlayerSensitivity` · `GetLocalPlayerAimingSensitivity` · `GetApplicationTime` · `LampControllerNetIdNot0` · `LampControllerGetNetId` · `WindowBreakerAvailableToSync` · `GetBodyPartFromCollider` · `FormatFileSize` · `unit` · `GetFirearmLightStates` · `GetContainedItem` · `GetFirearmLightStatesFromComponent` · `LogInfo` · `LogWarning` · `LogError` · `LogFatal` · `ToNumber` · `EmptyAction` · `EmptyCallback` · `ToLoadPriorty` · `MigrateLabels` · `AreModifiersPressed` · `IsMisfire`

### `FikaModHandler`

`message`

### `FikaGameEndedEvent`

`ExitStatus` · `ExitName`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `FikaCustomRaidSettings`

`Reset`

### `FikaGameEndedEvent`

`IsServer`
