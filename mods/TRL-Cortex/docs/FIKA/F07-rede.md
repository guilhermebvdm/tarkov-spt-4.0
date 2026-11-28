---
title: FIKA — F07 — Rede: servidor, cliente, chamadas de volta, snapshots e pools
mod: Fika.Core 2.3.9 (fork em uso: modded-V4-teste-sync 2.10.6)
date: 2026-11-08
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-08)
executor: Claude (formato profundo)
---

# FIKA — F07 — Rede: servidor, cliente, chamadas de volta, snapshots e pools

> Fonte: `mods/FIKA/original/Fika-Plugin/Fika.Core`. Lista: [`F07-lista-arquivos.txt`](F07-lista-arquivos.txt). Inventário: [`F07-inventario-membros.md`](F07-inventario-membros.md) (25 arquivos, 5607 linhas).
> A biblioteca de rede (LiteNetLib) não faz parte do bloco. Ela entra só onde o FIKA depende de um comportamento dela (divisão, 00b).
> Fork: `modded-V4-teste-sync` 2.10.6 (§9).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **Posição de bot é barata na rede.** Cada bot ocupa 40 bytes por envio. No padrão de 20 envios por segundo, 20 bots dão cerca de 16 KB/s para cada convidado. Cabem até 28 bots num único pacote. O peso dos bots está na CPU, não na rede.
- **O convidado vê tudo um pouco no passado.** A cópia de cada personagem roda entre 50 e 250 ms atrás do que recebeu, mais o tempo de viagem do pacote. O host vê os convidados com o mesmo atraso. Por isso o bot no host atira onde o convidado estava há pouco.
- **O FPS do host manda no ritmo.** O host envia a posição dos bots no máximo uma vez por frame. Se o host trava, os convidados recebem menos posições, e o atraso de todos cresce rápido e só volta devagar. Uma travada causada pelo Cortex no host piora a imagem que todos os convidados têm dos bots por alguns segundos.
- **Um erro num pacote apaga o resto do frame.** No FIKA original, se um pacote dá erro, todos os outros eventos de rede daquele frame se perdem, de todos os jogadores e de todos os mods. O seu fork já protege a maior parte disso.
- **Tudo o que é confiável anda numa fila só.** Tiro, porta, inventário e vida de cada convidado vão pela mesma fila. Se um pacote se perde, os seguintes esperam o reenvio.
- **O host é o centro.** Convidado fala só com o host. O que um convidado manda para todos passa pelo host, que repassa antes mesmo de ler.

## 2. Respostas às perguntas do bloco

1. **Quanto custa a rede no host, por bot?** §5.1. Na posição, 40 bytes por bot, `SendRate` vezes por segundo, para cada convidado. As ações da mão (tiro, recarga) são pacotes à parte, medidos no F08.
2. **Como os snapshots de posição são enviados, e com que frequência?** §5. Em lote, de 10, 20 ou 30 vezes por segundo, limitado ao FPS do host. O convidado guarda os últimos 16 e mostra entre 50 e 250 ms atrás.
3. **O que derruba a fila de eventos do frame?** ← AP-11. §6. Qualquer erro dentro do tratamento de um pacote, inclusive pacote de tipo desconhecido.

## 3. O servidor, no host — `FikaServer`

**Criação.** O `CreateNetManager` (`NetManagerUtils.cs:33`) põe no objeto do FIKA um servidor no host ou um cliente no convidado, e registra os dois como o gerente de rede. O servidor liga a rede com:

- atualização interna da biblioteca a cada 50 ms (`UpdateTime`, `FikaServer.cs:154`);
- dois canais (`ChannelsCount`, `FikaServer.cs:160`), embora só um seja usado (§5.3);
- tamanho máximo de lote de 1163 bytes (`MaxMTU`, `FikaServer.cs:182`), que é o menor pacote seguro da biblioteca (`PossibleMtu`, `NetConstants.cs:89`) menos um byte de cabeçalho;
- o ritmo de envio lido da opção (`_sendRate`, `FikaServer.cs:200`): 10, 20 ou 30 por segundo (`ToNumber`, `FikaGlobals.cs:426`), padrão 20 (`SendRate`, `FikaConfig.cs:801`).

**O frame do host.** O `Update` do servidor faz, nesta ordem:

1. processa todos os eventos de rede que chegaram (`PollEvents`, `FikaServer.cs:548`);
2. atualiza a cópia de cada convidado (`ManualStateUpdate`, `FikaServer.cs:553`), que é o que os bots do host veem e em quem atiram (F5-C2);
3. a cada 2 s (`_sendThreshold`, `FikaServer.cs:170`) manda aos convidados o FPS do host (`SendStatisticsPacket`, `FikaServer.cs:572`).

A posição dos bots não sai daqui: sai do `BotStateManager` (§5.1).

**Enviar.** O host sempre envia para todos os convidados, com a opção de pular um (`SendData`, `FikaServer.cs:606`). O parâmetro "para todos" é ignorado, porque o servidor sempre manda a todos. Também há envio para um convidado só (`SendDataToPeer`, `FikaServer.cs:677`), estado de posição avulso (`SendPlayerState`, `FikaServer.cs:662`) e lote de posições (`BatchSendStates`, `FikaServer.cs:672`).

**Receber e repassar.** Cada pacote do convidado traz um primeiro byte que diz "repassar a todos". O host repassa os bytes crus aos outros convidados antes de ler o conteúdo (`SendToAll`, `FikaServer.cs:935`). Depois lê o tipo (`OnNetworkReceive`, `FikaServer.cs:929`):

- pacote comum: vai ao processador de pacotes, que chama o tratador registrado;
- posição do convidado: vai para o histórico da cópia dele no host;
- voz: vai para o servidor de voz.

**Os tratadores do host** (`FikaServer.Callbacks.cs`) fazem o papel de autoridade:

- inventário do convidado: o host cria a operação, responde "começou" ao convidado, repassa a operação aos outros (`SendGenericPacket`, `FikaServer.Callbacks.cs:862`) e executa (`OnInventoryPacketReceived`, `FikaServer.Callbacks.cs:830`);
- arma e ações do convidado: aplicadas na cópia dele no host (`OnWeaponPacketReceived`, `FikaServer.Callbacks.cs:883`; `OnCommonPlayerPacketReceived`, `FikaServer.Callbacks.cs:822`);
- golpe de faca em janela, lâmpada e BTR (`OnKnifeHitPacketReceived`, `FikaServer.Callbacks.cs:54`). Golpe em arame e em objeto de evento é ignorado (`Tripwire`, `FikaServer.Callbacks.cs:115`);
- reconexão: o host manda de novo fumaças, portas fora do estado inicial, lâmpadas, janelas quebradas, todos os personagens (bots incluídos) e as missões (`OnReconnectPacketReceived`, `FikaServer.Callbacks.cs:473`).

O host aceita o número de personagem que vem no pacote, sem conferir se aquele convidado manda nele. Só um cliente adulterado se aproveitaria disso. Para o Cortex não muda nada.

**Entrada na sala.** Com a raid começada, só entra quem traz a chave de reconexão (`OnConnectionRequest`, `FikaServer.cs:837`). Antes disso, qualquer um com a chave do FIKA (`AcceptIfKey`, `FikaServer.cs:853`). O fork libera a entrada no meio da raid (§9).

**Fim.** Ao ser destruído, o servidor para a rede, devolve os pools (`ReleaseAll`, `FikaServer.cs:590`) e avisa outros mods (`FikaNetworkManagerDestroyedEvent`, `FikaServer.cs:603`). O `DestroyNetManager` (`NetManagerUtils.cs:111`) faz isso a cada raid, **menos no trânsito entre mapas** (`IsTransit`, `NetManagerUtils.cs:115`), em que o mesmo servidor continua. Na criação sai o `FikaNetworkManagerCreatedEvent` (`NetManagerUtils.cs:198`). Ao destruir, o FIKA escreve no log o total da sessão: pacotes e bytes enviados e recebidos e a perda (`PrintStatistics`, `FikaServer.cs:1014`).

## 4. O cliente, no convidado — `FikaClient`

**O frame do convidado** (`Update`, `FikaClient.cs:312`):

1. processa os eventos de rede (`PollEvents`, `FikaClient.cs:314`);
2. atualiza a cópia de cada personagem, bots incluídos (`ManualStateUpdate`, `FikaClient.cs:319`);
3. executa a fila de operações de inventário que chegaram do host (`HandleInventoryOperations`, `FikaClient.cs:336`). A fila para inteira enquanto a primeira espera algo de fora (`WaitingForForeignEvents`, `FikaClient.cs:340`). Uma operação travada segura todas as de trás. É o mecanismo do item 007 do FIKA.

**Enviar.** Tudo vai para o host, com o primeiro byte dizendo se é para repassar (`SendData`, `FikaClient.cs:365`). A posição do próprio convidado vai sempre marcada para repassar (`SendPlayerState`, `FikaClient.cs:379`).

**Receber.** O lote de posições do host é lido de uma vez, como uma lista de estados de 40 bytes (`MemoryMarshal`, `FikaClient.cs:505`). Cada estado vai para o histórico da cópia com aquele número. Número desconhecido é ignorado.

**Tratadores ligados aos bots** (`FikaClient.Callbacks.cs`):

- ligar, desligar e apagar bot (`OnBotStatePacketReceived`, `FikaClient.Callbacks.cs:357`), já visto no F03;
- operação de inventário: só é aplicada se o personagem já existe no convidado. Se ainda não existe, é descartada em silêncio (`OnInventoryPacketReceived`, `FikaClient.Callbacks.cs:885`). O fork guarda numa fila (§9);
- arma: idem, descartada se o personagem não existe (`OnWeaponPacketReceived`, `FikaClient.Callbacks.cs:893`);
- FPS do host, mostrado na tela (`OnStatisticsPacketReceived`, `FikaClient.Callbacks.cs:749`).

## 5. Posição: lote, ritmo e histórico

### 5.1 O lote do host

O `BotStateManager` (F03 §4) junta a posição de todos os bots num pacote. Os números:

- **Tamanho por bot:** 40 bytes (`PacketSize`, `PlayerStateData.cs:44`). Leva posição, giro, inclinação, velocidades, postura, sobreposição da arma, cabeça, direção, passo lateral, fogo cego, estado e velocidade.
- **Cabeçalho do lote:** 9 bytes (tipo e hora do host).
- **Bots por pacote:** até 28, porque (1163 − 9) ÷ 40 = 28. Passou disso, sai um segundo pacote.
- **Conta para 20 bots a 20 por segundo:** 809 bytes por envio, cerca de 16 KB/s (130 kbit/s) **para cada convidado**. Com 3 convidados, o host sobe cerca de 49 KB/s só de posição.

### 5.2 O ritmo depende do FPS do host

O lote sai quando o tempo acumulado passa de `1 / SendRate` (`_updatesPerTick`, `BotStateManager.cs:61`). O `Update` (`BotStateManager.cs:68`) envia no máximo **um lote por frame** e desconta um passo só (`_updateCount`, `BotStateManager.cs:77`). Duas consequências:

- **Host com FPS abaixo do `SendRate` envia menos.** Host a 15 FPS com ritmo 20 manda 15 lotes por segundo.
- **Depois de uma travada, vem uma rajada.** O atraso acumulado faz o host enviar um lote por frame até alcançar o relógio. Uma travada de 1 s a 20 por segundo gera 20 lotes seguidos.

A hora gravada em cada lote é a do frame em que saiu, então os intervalos irregulares do host viram oscilação para o convidado (§5.4).

### 5.3 Um canal só

O host declara dois canais, mas todo envio do FIKA usa o canal 0 (`SendInternal`, `LiteNetPeer.cs:633`). Na entrega confiável e em ordem, cada convidado tem uma fila: se um pacote se perde, os de trás esperam o reenvio. Tiro de bot, porta, inventário e vida dividem essa fila. A posição vai sem garantia e não espera.

### 5.4 O histórico no convidado — `PlayerSnapshotter`

Cada personagem observado tem um histórico circular de 16 estados (`_capacity`, `PlayerSnapshotter.cs:20`).

- **Chegada** (`AddSnapshot`, `PlayerSnapshotter.cs:42`): estado com hora igual ou anterior ao último é descartado (`newestTime`, `PlayerSnapshotter.cs:50`). Cada chegada atualiza a medida de oscilação e a diferença entre os relógios.
- **Diferença entre relógios:** média móvel com peso 0,1 (`_alpha`, `TimeSyncEMA.cs:15`). O relógio de cada lado é o tempo desde que o jogo abriu (`unscaledTimeAsDouble`, `NetworkTimeSync.cs:18`).
- **Atraso de exibição:** 50 ms de base (`_baseDelay`, `AdaptiveJitterBuffer.cs:16`) mais a oscilação medida, até 250 ms (`_maxDelay`, `AdaptiveJitterBuffer.cs:19`). Cresce rápido quando a oscilação sobe e encolhe devagar, com peso 0,2 para subir e 0,01 para descer (`alpha`, `AdaptiveJitterBuffer.cs:52`).
- **Leitura** (`GetInterpolationIndices`, `PlayerSnapshotter.cs:83`): calcula o instante a mostrar (`renderTime`, `PlayerSnapshotter.cs:95`) e acha os dois estados em volta.
  - Entre dois estados: interpola.
  - Além do último, até 100 ms (`timeSinceNewest`, `PlayerSnapshotter.cs:105`): projeta pela velocidade.
  - Mais que isso, ou sem dados: para (F05a §4, `ManualStateUpdate`, `ObservedPlayer.cs:872`).

**O que isso dá em tempo.** Com rede estável, a cópia mostra 50 ms atrás da hora do último estado recebido. Somando a viagem do pacote, o convidado vê o bot cerca de 50 ms + meia ida e volta atrás. Com host instável, até 250 ms + meia ida e volta. O mesmo vale para a cópia do convidado no host, que é quem os bots veem (F5-C2).

## 6. O que derruba a fila do frame (AP-11)

O caminho de um pacote, do começo ao fim, sem nenhum `try/catch` no original:

1. **A biblioteca solta a fila inteira** antes de processar (`_pendingEventHead`, `LiteNetManager.cs:1432`), dentro do `PollEvents` (`LiteNetManager.cs:1406`).
2. **Processa um por um** (`ProcessEvent`, `LiteNetManager.cs:1439`). Cada recebimento chama o `OnNetworkReceive` do FIKA (`OnNetworkReceive`, `LiteNetManager.cs:444`).
3. **O FIKA lê todos os pacotes do datagrama** (`ReadAllPackets`, `NetPacketProcessor.cs:149`). Tipo desconhecido lança erro (`ParseException`, `NetPacketProcessor.cs:88`).
4. **O tratador roda** dentro da mesma pilha.

Um erro em qualquer ponto sobe até o `Update` do gerente de rede. Os eventos que ainda estavam na fila daquele frame já foram soltos e não voltam: se perdem para todos os jogadores e todos os mods. O resto do `Update` do host também não roda naquele frame, e as cópias dos convidados no host ficam paradas. É a "patinação" descrita no AP-11.

**O que dispara isso:**

- pacote de um tipo que a máquina não registrou, como um mod instalado só no host que manda pacote próprio;
- pacote que muda de formato sem mudar de nome, entre versões diferentes;
- leitura que passa do fim do pacote;
- qualquer erro dentro de um tratador, inclusive de um patch de outro mod que o tratador chame.

O fork protege a leitura dos pacotes comuns nos dois lados e a posição e o BTR no convidado (§9). Fica sem proteção a posição recebida pelo host.

## 7. Pools e utilitários

- **Pools de subpacotes.** Arma, ações comuns e pacotes genéricos têm um pool por tipo, criado com uma instância (`CreatePool`, `BasePacketPoolManager.cs:32`). Pool vazio cria outra (`Get`, `PacketPool.cs:48`). Os pools nascem no registro dos pacotes (`CreateAll`, `PoolUtils.cs:11`) e somem com o gerente de rede.
  - A fala de bot vai como subpacote comum (`PhrasePacket`, `CommonSubPacketPoolManager.cs:20`). Confirma o F3-C7.
  - A marcação de ping é subpacote genérico (`PingPacket`, `GenericSubPacketPoolManager.cs:34`). Os tratadores antigos de ping nos dois lados não estão mais registrados (`OnPingPacketReceived`, `FikaServer.Callbacks.cs:386`; `OnPingPacketReceived`, `FikaClient.Callbacks.cs:349`).
- **Pools de tratadores de inventário.** Guardam os objetos que esperam o resultado de uma operação (host, convidado e bot).
- **`WriterPoolManager`** está marcado como obsoleto e não é usado.
- **`ArraySegmentPooling`** aluga buffers do pool compartilhado do .NET.
- **`NetworkUtils`**: compressão LZ4, validação de IP e os quatro tipos de pacote cru (`EPacketType`, `NetworkUtils.cs:164`): comum, posição, BTR e voz.
- **`FikaPingingClient`**: antes da raid, procura o host nos IPs anunciados, prefere o da rede local e tenta por até cerca de 12 s (`AttemptToPingHost`, `FikaPingingClient.cs:146`). Não toca em bots.

## 8. O que o Cortex precisa saber

- **Rede de posição não limita o número de bots.** CPU limita.
- **Travada do Cortex no host vira atraso para todos os convidados**, e o atraso demora a voltar. O orçamento do Cortex precisa evitar picos, não só manter a média baixa.
- **O bot vê o convidado atrasado.** Ele mira na cópia, que está 50 a 250 ms atrás, mais a viagem. O Cortex não deve somar mais atraso de propósito em cima disso sem medir.
- **Rajadas longas de muitos bots enchem a fila confiável** de cada convidado, que também leva portas e inventário.
- **O Cortex não deve criar pacote próprio.** Tudo o que o bot faz já viaja pelas mãos do jogo (F6-C1). Pacote próprio com mod só no host derrubaria o frame dos convidados.
- **Código do Cortex que rode dentro de um tratador de pacote não pode lançar erro**, em nenhuma máquina.
- **O gerente de rede é trocado a cada raid**, menos no trânsito.

## 9. Fork em uso — `modded-V4-teste-sync` 2.10.6

Oito dos 25 arquivos mudam no fork.

- **Proteção contra pacote com erro** (AUD-01-02, AP-11): os dois lados leem os pacotes comuns dentro de `try/catch`, com aviso no log a cada 50 erros (`TryReadAllPackets` em `FikaServer.cs` e `FikaClient.cs` do fork). O convidado também protege a posição e o BTR (`TryHandlePlayerState` e `TryHandleBTR` em `FikaClient.cs` do fork). A posição recebida pelo host continua sem proteção.
- **Fila de inventário para personagem que ainda não existe** (item 016): em vez de descartar, os dois lados guardam até 64 operações por número e aplicam quando o personagem nasce. Vale para bots também, porque o nascimento passa pelo mesmo `SpawnObservedPlayer`.
- **Entrada no meio da raid** (item 010): o host responde "olá" sempre e aceita a chave normal com a raid começada.
- **Espera do headless** (item 027): só encerra na hora se todos extraíram de verdade.
- **Barreira de registro** (item 029) e **sincronia de container órfão** (item 018): pacotes novos.
- **Histórico de posição:** zera se a hora do remetente voltar mais de 5 s, como num reinício (`PlayerSnapshotter.cs` do fork). No original, a cópia ficaria parada até a reconexão mandar limpar.
- **Pools:** o descarte agora descarta também os objetos guardados (`PacketPool.cs` do fork). Entrou o subpacote de aviso de trava de item.

Pela regra de 2026-11-07, o Cortex não conta com essas correções.

## 10. Defeitos

Nada foi alterado. Os itens 10a a 10d entram no item 034 do FIKA (§8 de lá).

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 10a | Erro num pacote perde os outros eventos do frame e o resto do `Update` do gerente. | `ProcessEvent` em `LiteNetManager.cs:1439`; `ParseException` em `NetPacketProcessor.cs:88` | Original. O fork protege quase tudo; falta a posição recebida pelo host, que também é repassada aos convidados antes de ser lida. |
| 10b | Operação de inventário para personagem que o convidado ainda não criou é descartada em silêncio. | `OnInventoryPacketReceived` em `FikaClient.Callbacks.cs:885` | Original. Inventário diferente nas duas máquinas, para sempre. O fork guarda numa fila (item 016). O F02 mostra que o bot só nasce depois de todos carregarem o modelo (F2-C2), então a janela é curta. Sem medida. |
| 10c | Todo envio usa o canal 0, embora dois canais sejam declarados. | `SendInternal` em `LiteNetPeer.cs:633`; `ChannelsCount` em `FikaServer.cs:160` | Original e fork. Pacote confiável perdido segura todos os de trás para aquele convidado. Escolha de projeto: só para saber. |
| 10d | Queda por tempo esgotado usa o próprio jogador sem conferir nulo. | `MyPlayer` em `FikaClient.cs:559` | Original e fork. Se a conexão cai antes de o jogador existir, o erro sai dentro do processamento da rede. Fora do Cortex. |

## 11. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F7-C1 | Posição de bot: 40 bytes, `SendRate` vezes por segundo, para cada convidado. Até 28 bots por pacote. | Responde ao F3-C3. Rede de posição não limita o número de bots. |
| F7-C2 | O host envia no máximo um lote por frame, e travada vira rajada e mais atraso para todos. | **Regra do Cortex:** o orçamento de CPU no host evita picos, não só a média. |
| F7-C3 | O convidado vê os bots 50 a 250 ms atrás, mais meia viagem. O host vê os convidados igual. | Completa o F5-C2. Medir antes de somar atraso de reação ao bot contra humano. |
| F7-C4 | Tudo o que é confiável divide uma fila por convidado. | Rajadas longas de muitos bots custam fila. Responde ao F6-C3 em parte; o tamanho do tiro fica no F08. |
| F7-C5 | Erro num pacote perde o frame de rede inteiro no original. | **Regra do Cortex:** nada de pacote próprio. Se um dia for preciso, só com confirmação de que o outro lado tem o Cortex, proteção e nome novo a cada mudança (AP-11). |
| F7-C6 | Código chamado de dentro de um tratador de pacote derruba o frame se lançar erro. | **Regra do Cortex:** todo patch que possa rodar dentro de um tratador tem `try/catch` e sai cedo fora do host (F1-C1). |
| F7-C7 | O gerente de rede é trocado a cada raid, menos no trânsito. | **Regra do Cortex:** o que o Cortex prender nele é refeito a cada raid e conferido pela instância. |
| F7-C8 | Operação de inventário de personagem ainda não criado no convidado se perde no original. | **Regra do Cortex:** não mexer no inventário do bot no mesmo instante em que ele nasce. |
| F7-C9 | O FIKA registra no log o total de pacotes, bytes e perda da sessão, e mostra o FPS do host aos convidados. | Usar esses números no teste A/B do Cortex (protocolo de teste). |
| F7-C10 | Canal de rede separado não funciona pela API do FIKA: ela não tem parâmetro de canal, e o host repassa tudo pelo canal 0. O TRL-SpeakFromTarkov chegou à mesma conclusão em 2026-09-09. | **Decisão do usuário (2026-11-08):** nada de pacote próprio. Se um dia precisar, canal 0 pela API do FIKA, no padrão do TRL-SpeakFromTarkov: envelope de tamanho, leitura com `TryGet`, proteção no tratador, registro conferido pela instância, envio na thread principal, nome novo a cada mudança de formato, e envio só a quem já mostrou ter o Cortex. Sem garantia para dado frequente; com garantia só para evento raro. Perguntas §24. |
| F7-C11 | O FIKA só aceita envio pela thread principal, e toda ação do bot vira pacote. | **Decisão do usuário (2026-11-08):** cérebro e ação do bot na thread principal. Jobs da Unity para raios e contas em lote. Thread de fundo só com cópia dos dados, prazo e retorno por fila, e só se a medição pedir. O ganho principal vem do agendador, do LOD e do lote (S2-C2 a S2-C5). Perguntas §24. |
| F7-C12 | O TRL-SpeakFromTarkov, no host, transforma a voz do jogador em som para os bots e força uma resposta de todo bot no raio: alerta e fala de combate, PMC incluído. | A audição do Cortex precisa ouvir esse som. A resposta forçada contraria o PMC silencioso (perguntas §21). Decidir como os dois mods conversam (perguntas §25). |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `interface`

`IFikaNetworkManager` · `ISnapshot`

### `enum`

`ESendRate` · `EBufferState`

### `class`

`ClientInventoryOperationHandlerPool` · `FirearmSubPacketPoolManager` · `HostInventoryOperationHandlerPool` · `InventoryOperationHandlerPool`

### `FikaClient`

`OnProceedResponsePacketReceived` · `OnClearSnapshotterPacketReceived` · `OnSyncEventPacketReceived` · `OnLoadingScreenPlayersPacketReceived` · `OnLoadingScreenPacketReceived` · `OnStashesPacketReceived` · `OnSyncTrapsPacketReceived` · `OnEventControllerInteractPacketReceived` · `OnEventControllerEventPacketReceived` · `OnInraidQuestPacketReceived` · `OnCharacterSyncPacketReceived` · `OnRequestPacketReceived` · `OnWorldPacketReceived` · `OnSideEffectPacketReceived` · `OnLoadingProfilePacketReceived` · `OnPingPacketReceived` · `OnTransitEventPacketReceived` · `OnSyncTransitControllersPacketReceived` · `OnSpawnItemPacketReceived` · `OnNetworkSettingsPacketReceived` · `OnResyncInventoryIdPacketReceived` · `OnBufferZonePacketReceived` · `OnFlareSuccessPacketReceived` · `OnBTRInteractionPacketReceived` · `OnSpawnSyncObjectPacketReceived` · `OnReconnectPacketReceived` · `OnWorldLootPacketReceived` · `OnInteractableInitPacketReceived` · `OnQuestDropItemPacketReceived` · `OnQuestItemPacketReceived` · `OnQuestConditionPacketReceived` · `OnTextMessagePacketReceived` · `OnOperationCallbackPacketReceived` · `OnGenericPacketReceived` · `OnInformationPacketReceived` · `OnCommonPlayerPacketReceived` · `OnHalloweenEventPacketReceived` · `OnMessagePacketReceived` · `MyPlayer` · `Ping` · `ServerFPS` · `ReadyClients` · `HostReady` · `HostLoaded` · `HostReceivedLocation` · `ReconnectDone` · `ServerConnection` · `StrictInventorySync` · `VOIPClient` · `NetId` · `FikaClientWorld` · `RaidSide` · `AllowVOIP` · `ObservedPlayers` · `PlayerAmount` · `_packetProcessor` · `_sendRate` · `_netClient` · `_coopHandler` · `_logger` · `_dataWriter` · `_fikaChat` · `_myProfileId` · `_inventoryOperations` · `_missingIds` · `_genericPacket` · `_startTime` · `_handleInventoryOperationCallback` · `Init` · `InitializeVOIP` · `RegisterPacketsAndTypes` · `AddDebugPackets` · `SetupGameVariables` · `CreateFikaChat` · `OnDestroy` · `SendGenericPacket` · `SendNetReusable` · `SendDataToPeer` · `SendVOIPData` · `SendReusable` · `OnPeerConnected` · `OnNetworkError` · `OnNetworkReceive` · `OnNetworkReceiveUnconnected` · `OnNetworkLatencyUpdate` · `OnConnectionRequest` · `OnPeerDisconnected` · `RegisterPacket` · `RegisterReusable` · `RegisterNetReusable` · `RegisterCustomType` · `UnregisterPacket` · `UnregisterNetReusable` · `PrintStatistics` · `GetPeerById` · `HandleInventoryPacket` · `HandleResult`

### `FikaPingingClient`

`NetClient` · `Rejected` · `InProgress` · `_logger` · `_endPoints` · `_writer` · `_candidates` · `_firstResponseTime` · `_hasResponse` · `_cts` · `_receivedNatPunchIntroduction` · `_responseWaitSeconds` · `Init` · `NatIntroduceTask` · `RemoveEndpointIfExists` · `PingEndPoint` · `CommitEndpoint` · `SelectBestCandidate` · `OnNetworkError` · `OnNetworkLatencyUpdate` · `OnNetworkReceiveUnconnected` · `IsPrivate` · `OnPeerConnected` · `OnPeerDisconnected` · `OnNatIntroductionRequest` · `OnNatIntroductionSuccess` · `Dispose`

### `FikaServer`

`OnQuestSyncPacketReceived` · `OnProceedRequestPacketReceived` · `TryFindItemForProceedPacket` · `OnClearSnapshotterPacketReceived` · `OnLoadingScreenPlayersPacketReceived` · `OnLoadingScreenPacketReceived` · `OnCommandPacketReceived` · `OnSpawnItemPacketReceived` · `OnEventControllerInteractPacketReceived` · `OnInraidQuestPacketReceived` · `OnNetworkSettingsPacketReceived` · `OnWorldPacketReceived` · `OnRequestPacketReceived` · `OnSideEffectPacketReceived` · `OnLoadingProfilePacketReceived` · `OnPingPacketReceived` · `OnBotStatePacketReceived` · `OnTransitInteractPacketReceived` · `OnSyncTransitControllersPacketReceived` · `OnBTRInteractionPacketReceived` · `OnResyncInventoryIdPacketReceived` · `OnWorldLootPacketReceived` · `OnInteractableInitPacketReceived` · `OnQuestDropItemPacketReceived` · `OnQuestItemPacketReceived` · `OnQuestConditionPacketReceived` · `OnTextMessagePacketReceived` · `OnGenericPacketReceived` · `OnInformationPacketReceived` · `ReadyClients` · `TimeSinceLastPeerDisconnected` · `HasHadPeer` · `RaidInitialized` · `HostReady` · `LocationReceived` · `FikaHostWorld` · `StrictInventorySync` · `NetId` · `RaidSide` · `AllowVOIP` · `ObservedPlayers` · `PlayerAmount` · `_packetProcessor` · `_hostPlayer` · `_externalIp` · `_netServer` · `_gameStartTime` · `_dataWriter` · `_port` · `_coopHandler` · `_logger` · `_currentNetId` · `_fikaChat` · `_raidAdminUIScript` · `_cts` · `_statisticsCounter` · `_visualProfiles` · `_cachedConnections` · `_genericPacket` · `_startTime` · `_inventoryOperationHandlerPool` · `VOIPServer` · `VOIPClient` · `Init` · `InitializeVOIP` · `RegisterPacketsAndTypes` · `AddDebugPackets` · `SendAirdropContainerData` · `SendFlareSuccessEvent` · `PopNetId` · `SetupGameVariables` · `CreateFikaChat` · `OnDestroy` · `SendGenericPacketToPeer` · `SendNetReusable` · `SendNetReusableToPeer` · `SendReusableToAll` · `SendVOIPData` · `SendBTRPacket` · `SendStashes` · `OnPeerConnected` · `OnNetworkError` · `OnNetworkReceiveUnconnected` · `OnNetworkLatencyUpdate` · `OnPeerDisconnected` · `WaitBeforeStopping` · `DisconnectHeadless` · `RegisterPacket` · `RegisterReusable` · `RegisterNetReusable` · `RegisterCustomType` · `UnregisterPacket` · `UnregisterNetReusable` · `ToggleAdminUI` · `OnNatIntroductionRequest` · `OnNatIntroductionSuccess` · `GetPeerById` · `StopNatIntroduceRoutine` · `NatIntroduceTask` · `GetHandler` · `ReturnHandler`

### `IFikaNetworkManager`

`GetPeerById`

### `NetManagerUtils`

`FikaGameObject` · `_logger` · `_pingTokenSource` · `CreateFikaGameObject` · `CreateLoadingScreenUI` · `DisableLoadingScreenUI` · `DestroyLoadingScreenUI` · `CreatePingingClient` · `InitNetManager` · `SetupGameVariables` · `StartPinger` · `StopPinger` · `PingBackend` · `CreateCoopHandler`

### `NetworkUtils`

`EventDataReader` · `EventDataWriter` · `ResetReaderAndWriter` · `CompressBytes` · `DecompressBytes` · `FormatMongoId` · `ValidateIP` · `ResolveRemoteAddress`

### `ArraySegmentPooling`

`Return`

### `BasePacketPoolManager`

`_subPacketFactories` · `_poolExists` · `_pool` · `ClearPool` · `GetPacket` · `ReturnPacket` · `WithdrawPacket` · `ToInt`

### `ClientInventoryOperationHandlerPool`

`ReturnHandler`

### `CommonSubPacketPoolManager`

`Instance`

### `FirearmSubPacketPoolManager`

`Instance` · `FirearmSubPacketPoolManager`

### `GenericSubPacketPoolManager`

`Instance`

### `HostInventoryOperationHandlerPool`

`ReturnHandler`

### `InventoryOperationHandlerPool`

`ReturnHandler`

### `PacketPool`

`_pool` · `_constructor` · `Return` · `Dispose`

### `WriterPoolManager`

`_writers` · `ReturnWriter` · `GetWriter`

### `AdaptiveJitterBuffer`

`_currentJitter`

### `PlayerSnapshotter`

`_mask` · `_buffer` · `_timeSync` · `_adaptiveJitterBuffer` · `_totalAdded` · `_lastLocalTime` · `_lastRemoteTime` · `GetSnapshot` · `Clear`

### `TimeSyncEMA`

`_emaOffset` · `_initialized`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `FikaPingingClient`

`Received` · `AttemptToPingHost` · `OnConnectionRequest`

### `IFikaNetworkManager`

`PrintStatistics`

### `NetManagerUtils`

`CreateNetManager` · `DestroyNetManager`

### `ArraySegmentPooling`

`Get`

### `BasePacketPoolManager`

`CreatePool`

### `CommonSubPacketPoolManager`

`Release`

### `FirearmSubPacketPoolManager`

`Release`

### `GenericSubPacketPoolManager`

`Release`

### `PacketPool`

`Get`

### `AdaptiveJitterBuffer`

`_baseDelay` · `_maxDelay` · `Update`

### `TimeSyncEMA`

`_alpha` · `Update`
