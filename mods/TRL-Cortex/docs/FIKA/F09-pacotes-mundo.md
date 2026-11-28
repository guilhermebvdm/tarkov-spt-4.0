---
title: FIKA — F09 — Pacotes do mundo, genéricos, de comunicação e de backend
mod: Fika.Core 2.3.9 (fork em uso: modded-V4-teste-sync 2.10.6)
date: 2026-11-08
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-08)
executor: Claude (formato profundo)
---

# FIKA — F09 — Pacotes do mundo, genéricos, de comunicação e de backend

> Fonte: `mods/FIKA/original/Fika-Plugin/Fika.Core`. Lista: [`F09-lista-arquivos.txt`](F09-lista-arquivos.txt). Inventário: [`F09-inventario-membros.md`](F09-inventario-membros.md) (66 arquivos, 3861 linhas).
> Fork: `modded-V4-teste-sync` 2.10.6 (§8).
> O Cortex não copia código: aqui estudamos a lógica.
> A porta e a fechadura vão no pacote de personagem, já visto no F08 §5, com a cópia no F05a §5. Aqui fecha o que faltava.

## 1. Resumo em linguagem simples

- **Este bloco é o catálogo do resto da rede.** Mundo (lâmpada, janela, mina, arame, zona de atirador, BTR, avião de carga, transição de mapa), nascimento e lista de personagens, extração, missões, chat e carregamento.
- **Bot nasce no convidado com o perfil inteiro.** O pacote leva o inventário, a vida e o que está na mão. Se o convidado perde um bot, pede de novo e o host reenvia.
- **Cinto do bot no corpo: aparece certo.** Na morte, o convidado troca o inventário da cópia pelo equipamento que o host serializou naquela hora. O cinto mora no slot de braçadeira, então vai junto. Não testei em jogo.
- **Bot destranca porta sem chave também no convidado.** A cópia aplica "destrancar" direto, e o jogo não pede chave nesse caminho.
- **O corpo caído não é sincronizado.** A sincronização da queda está desligada no FIKA. Cada computador simula a própria queda com o mesmo empurrão inicial, e o corpo pode parar em lugar um pouco diferente.
- **Lâmpada e janela quebradas aparecem iguais para todos.** Bom para a escuridão das perguntas §23: lâmpada que um bot apaga a tiro fica apagada para todos.
- **Mina e arame:** a explosão da mina e o arame plantado ou desarmado chegam ao convidado. Quem calcula o dano fica para o F10.

## 2. Respostas às perguntas do bloco

1. **Lista completa do que é sincronizado no mundo.** §3 a §6.
2. **Como porta, alavanca e fechadura chegam ao convidado, com a animação?** ← ORBIT 90, perguntas §17. Pelo pacote de personagem (F08 §5), com animação de mão quando chega o início (F5-C6). Destrancar sem chave funciona no convidado (§5).
3. **O conteúdo do cinto de um bot aparece certo ao lootar o corpo?** ← T1-C8. Sim, pelo código (§4).

## 3. O envelope genérico

O `GenericPacket` leva um número, o tipo e um subpacote de pool (`Deserialize`, `GenericPacket.cs:21`). Vai "com garantia e em ordem" pelo canal 0 (F07 §5.3). Os 18 tipos estão no `EGenericSubPacketType`.

| Tipo | O que faz no destino |
|---|---|
| `SendCharacterPacket` | Cria um personagem: perfil, vida, mão, posição e se é bot (§4). |
| `CharacterSyncPacket` | Lista dos personagens a cada 15 s, para o convidado achar quem falta (F03). |
| `SpawnAI` | Leva a cópia do bot recém-criado direto ao ponto de nascimento (`Teleport`, `SpawnAI.cs:50`). Sai quando o host cria o bot (`SpawnAI`, `HostGameController.cs:281`). O nascimento não desliza. |
| `InventoryPacket`, `OperationCallbackPacket` | Operação de inventário e a resposta do host (F06 §5, F07). |
| `MineEvent` | A mina direcional explode no host, e o convidado acha a mesma mina pela posição e a explode (`Explosion`, `MineEvent.cs:40`). Envio pelo host (`MineEvent`, `FikaHostGameWorld.cs:106`). |
| `DisarmTripwire` | Arame desarmado: o convidado desativa o mesmo arame (`DeActivateTripwire`, `DisarmTripwire.cs:36`). Envio por quem desarma (`DisarmTripwire`, `FikaPlayer.cs:1470`). |
| `BorderZoneEvent` | Zona de atirador da borda do mapa: o convidado processa o mesmo alvo (`ProcessIncomingPacket`, `BorderZoneEvent.cs:53`). Envio pelo host (`BorderZoneEvent`, `FikaHostWorld.cs:150`). |
| `SyncableItemPacket` | Lâmpada ligada ou desligada (`Switch`, `SyncableItemPacket.cs:57`) e janela quebrada (`MakeHit`, `SyncableItemPacket.cs:69`). |
| `MuffledState` | Fone abafando a voz de quem usa (`SetMuffledState`, `MuffledState.cs:34`). |
| `ClientExtract`, `ExfilCountdown`, `SecretExfilFound` | Extração, contagem e saída secreta. |
| `ClientConnected`, `ClientDisconnected`, `UpdateBackendData` | Entrada e saída de jogadores e número de jogadores. |
| `BtrSpawn` | Nascimento do BTR. |
| `PingPacket` | Marcação de ping. |

## 4. Nascimento, corpo e cinto

**Nascimento.** O `SendCharacterPacket` põe na fila de criação o perfil, a vida, o identificador do inventário, o número da próxima operação, a mão e a posição (`QueueProfile`, `SendCharacterPacket.cs:39`). O perfil leva o inventário inteiro, então o bot nasce no convidado com tudo o que tinha no host. Se o convidado avisa que falta alguém, o host manda de novo com o estado atual (`SendCharacterPacket`, `RequestSubPackets.cs:401`).

**Corpo.** Na morte, o host serializa o equipamento inteiro (`SerializeItem`, `FikaPlayer.cs:1511`) e manda junto com a morte (`HealthSyncPacket`, `FikaPlayer.cs:1513`). No convidado, a cópia troca o próprio inventário por esse (`SetInventory`, `ObservedPlayer.cs:1100`; `ReplaceInventory`, `ObservedPlayer.cs:1385`).

**Cinto (T1-C8).** O cinto do Pack n Strap mora no slot de braçadeira (C01). Ele faz parte do equipamento serializado. O que o convidado saqueia é o que o host tinha na hora da morte, cinto incluído. Pré-condição: todos com os mesmos mods, porque o modelo do cinto vem do servidor. Provado no código, sem teste em jogo.

**Queda do corpo.** A sincronização da queda existe, mas está desligada:

- o envio está comentado (`RagdollPackets`, `CorpsePositionSyncer.cs:52`);
- a criação do sincronizador também, no host e na cópia (`CorpsePositionSyncer`, `FikaPlayer.cs:1302`; `CorpsePositionSyncer`, `ObservedPlayer.cs:1113`);
- o tratamento no convidado está comentado (`RagdollPackets`, `FikaClient.Callbacks.cs:269`).

Cada computador aplica o mesmo empurrão da morte (`ApplyImpulse`, `ObservedPlayer.cs:727`) e simula a queda sozinho. A física não é igual nas duas máquinas: o corpo pode parar em lugar um pouco diferente, principalmente em escada e desnível.

## 5. Porta e fechadura sem chave

O pacote de porta (F08 §5) chega à cópia. Destrancar com início procura a chave na cópia. Destrancar só na execução, que é o caminho do bot do jogo (F4-C4), monta uma interação simples (F08 §5) e chega ao objeto. O objeto destranca sem pedir chave (`Unlock`, `WorldInteractiveObject.cs:1230`).

**Resultado:** porta que o bot destranca no host fica destrancada também no convidado. Fecha a pergunta do F5-C6 e do F8-C6.

## 6. Mundo e comunicação

- **Lote do mundo** (`WorldPacket`): granadas, artilharia, objetos sincronizados e itens soltos com física (`HasData`, `WorldPacket.cs:12`). Sai do host em lote (F2-C7).
- **Arame plantado:** o host cria o objeto no convidado com a granada e as duas pontas (`SetupGrenade`, `SpawnSyncObjectSubPackets.cs:63`). Envio pelo host (`SpawnTripwire`, `FikaHostGameWorld.cs:166`). Completa o F6-C5: a animação vai pela mão, e o objeto vai por aqui.
- **Avião de carga e caixa:** o host cria a caixa no convidado com o conteúdo (`SpawnAirdrop`).
- **BTR, farol (zona do Lightkeeper), transição de mapa, eventos de Halloween e do Runddans, armadilhas:** um pacote cada, só estado do mundo.
- **Missões:** condição, item de missão, item largado e estado da missão do convidado.
- **Carregamento e backend:** configurações da rede, perfis da sala, progresso da tela de carregamento, estatísticas, loot inicial do mapa e reconexão (F07 §3).
- **Estado do bot:** carregou, ligou, desligou e apagou (`BotStatePacket`, F03).

## 7. O que o Cortex precisa saber

- **Equipamento do bot antes do nascimento vai no perfil.** Depois, só por operação de inventário.
- **Saquear o cinto de um corpo funciona no convidado.**
- **Destrancar porta sem chave aparece para todos.** Vale a regra do perguntas §11: só abrir com motivo.
- **Posição exata do corpo varia entre as máquinas.** Não usar corpo como cobertura nem como marca precisa de posição.
- **Lâmpada apagada a tiro fica apagada para todos.** A escuridão que o Cortex medir no host é a mesma que o convidado vê.
- **Abrir porta só pelo caminho de interação do personagem.** Abrir chamando o objeto direto não manda pacote (F04).

## 8. Fork em uso — `modded-V4-teste-sync` 2.10.6

Dois dos 66 arquivos mudam, e o fork acrescenta três pacotes.

- `ClearSnapshotterPacket` ganhou posição e giro sem mudar de nome. Já está no item 034 (§6b).
- O tipo genérico ganhou o valor 18, aviso de trava de item (`ItemLockNotifyPacket`), mais dois pacotes novos: barreira de registro (`PlayerRegistrationPacket`) e sincronia de container órfão (`OrphanedContainerSyncPacket`).

Com todos no mesmo fork, nada muda. Com um amigo no FIKA original, cada um desses pacotes vira tipo desconhecido para ele. Como o original não tem a proteção do fork (F07 §6), cada um derruba o frame de rede dele. O fork exige que todos usem a mesma versão.

Pela regra de 2026-11-07, o Cortex não conta com essas mudanças.

## 9. Defeitos

Nada foi alterado. Os itens vão ao item 034 do FIKA (§11 de lá).

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 9a | A sincronização da queda do corpo está desligada (código comentado). | `RagdollPackets` em `CorpsePositionSyncer.cs:52` | Original e fork. Corpo pode parar em lugar um pouco diferente no host e no convidado. Escolha do FIKA: só para saber. |
| 9b | Só no fork: valor novo no tipo genérico e dois pacotes novos. | `EGenericSubPacketType.cs` do fork | Exige todos no mesmo fork. Com par no original, cada pacote desses derruba o frame de rede dele (AP-11). |

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F9-C1 | Bot nasce no convidado com o perfil inteiro, e o host reenvia quem faltar. | Equipamento mexido antes do nascimento chega sozinho. Depois, só por operação (F3-C4). |
| F9-C2 | Na morte, o convidado recebe o equipamento inteiro do host, cinto incluído. | Responde ao T1-C8. Sem teste em jogo. |
| F9-C3 | Destrancar só na execução é aplicado no convidado sem chave. | Responde ao F5-C6 e ao F8-C6. **Regra do Cortex:** porta só pelo caminho de interação do personagem; abertura com motivo (perguntas §11). |
| F9-C4 | A queda do corpo não é sincronizada. | **Regra do Cortex:** não depender da posição exata de corpo, nem como cobertura. |
| F9-C5 | Mina explodida, arame plantado e arame desarmado chegam ao convidado. | Completa o F3-C6 e o F6-C5. Quem calcula o dano fica para o F10. |
| F9-C6 | Lâmpada e janela têm o mesmo estado para todos. | A escuridão medida no host vale para o convidado (perguntas §23). |
| F9-C7 | O bot recém-criado vai direto ao ponto de nascimento no convidado, sem deslizar. | Completa o F5-C5: só teleporte depois do nascimento desliza. |
| F9-C8 | O fork acrescenta pacotes que exigem todos na mesma versão. | Reforça a regra do Cortex de testar nas duas montagens (§9 do procedimento). |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `struct`

`InformationPacket` · `InRaidQuestPacket` · `LoadingScreenPacket` · `LoadingScreenPlayersPacket` · `NetworkSettingsPacket` · `StashesPacket` · `StatisticsPacket` · `EventControllerEventPacket` · `EventControllerInteractPacket` · `FlareSuccessPacket` · `MessagePacket` · `QuestConditionPacket` · `QuestDropItemPacket` · `QuestItemPacket` · `QuestSyncPacket` · `ResyncInventoryIdPacket` · `SyncEventPacket` · `TextMessagePacket` · `TransitInteractPacket` · `PlayerInfoPacket` · `AirdropUpdatePacket` · `BTRInteractionPacket` · `BufferZonePacket` · `CorpsePositionPacket` · `HalloweenEventPacket` · `InteractableInitPacket` · `KnifeHitPacket` · `LootSyncPacket` · `SyncTransitControllersPacket` · `SyncTrapsPacket`

### `enum`

`InraidQuestType` · `EStateType` · `EEventType` · `EQuestSyncType` · `ETransitEventType` · `ERequestSubPacketType` · `ESyncType` · `EHalloweenPacketType` · `EReconnectDataType`

### `class`

`LoadingProfilePacket` · `TransitEventPacket` · `ReconnectPacket` · `RequestPacket` · `SpawnPointRequest` · `WeatherRequest` · `ExfiltrationRequest` · `TraderServicesRequest` · `RequestCharactersPacket` · `SpawnSyncObjectPacket` · `SpawnAirplane` · `WorldLootPacket`

### `interface`

`INetReusable` · `IPoolSubPacket` · `IRequestPacket` · `IReusable` · `ISubPacket`

### `InformationPacket`

`RaidStarted` · `RequestStart` · `ReadyPlayers` · `AmountOfPeers` · `HostReady` · `HostLoaded` · `HostReceivedLocation` · `GameTime` · `SessionTime` · `GameDateTime` · `RemoteNetId`

### `InRaidQuestPacket`

`NetId` · `Items` · `ItemIdsToRemove`

### `LoadingProfilePacket`

`Profiles`

### `LoadingScreenPacket`

`NetId` · `Progress`

### `LoadingScreenPlayersPacket`

`NetIds` · `Nicknames`

### `NetworkSettingsPacket`

`ProfileId` · `SendRate` · `NetId` · `AllowVOIP` · `StrictSync`

### `StashesPacket`

`HasBTR` · `BTRStashes` · `HasTransit` · `TransitStashes`

### `StatisticsPacket`

`ServerFPS`

### `BotStatePacket`

`NetId`

### `ClearSnapshotterPacket`

`NetId`

### `EventControllerEventPacket`

`NetId`

### `EventControllerInteractPacket`

`NetId`

### `FlareSuccessPacket`

`ProfileId` · `Success`

### `MessagePacket`

`Message` · `NotificationDurationType` · `NotificationIconType` · `Color`

### `QuestConditionPacket`

`Nickname` · `Id` · `SourceId`

### `QuestDropItemPacket`

`Nickname` · `ItemId` · `ZoneId`

### `QuestItemPacket`

`Nickname` · `ItemId`

### `QuestSyncPacket`

`NetId` · `QuestId` · `ConditionId` · `Value` · `ItemId` · `ZoneId`

### `ResyncInventoryIdPacket`

`NetId` · `MongoId`

### `TextMessagePacket`

`Nickname` · `Message`

### `TransitEventPacket`

`EventType` · `TransitEvent` · `TransitId` · `PlayerId`

### `TransitInteractPacket`

`NetId`

### `GenericPacket`

`NetId` · `Execute` · `Flush`

### `BorderZoneEvent`

`ProfileId` · `ZoneId` · `CreateInstance` · `FromValue` · `Execute` · `Dispose`

### `BtrSpawn`

`Rotation` · `PlayerProfileId` · `CreateInstance` · `FromValue` · `Execute` · `Dispose`

### `CharacterSyncPacket`

`CreateInstance` · `FromValue` · `PlayerIds` · `Execute` · `Dispose`

### `ClientConnected`

`Name` · `CreateInstance` · `FromValue` · `Execute` · `Dispose`

### `ClientDisconnected`

`Name` · `CreateInstance` · `FromValue` · `Execute` · `Dispose`

### `ClientExtract`

`NetId` · `CreateInstance` · `FromValue` · `Execute` · `Dispose`

### `DisarmTripwire`

`CreateInstance` · `FromValue` · `Execute` · `Dispose`

### `ExfilCountdown`

`ExfilName` · `ExfilStartTime` · `CreateInstance` · `FromValue` · `Execute` · `Dispose`

### `InventoryPacket`

`CreateInstance` · `FromValue` · `NetId` · `CallbackId` · `Descriptor` · `Execute` · `Dispose`

### `MineEvent`

`MinePosition` · `CreateInstance` · `FromValue` · `Execute` · `Dispose`

### `MuffledState`

`NetId` · `CreateInstance` · `FromValue` · `Execute` · `Dispose`

### `OperationCallbackPacket`

`CreateInstance` · `FromValue` · `NetId` · `CallbackId` · `Status` · `Error` · `Execute` · `Dispose`

### `PingPacket`

`CreateInstance` · `FromValue` · `PingLocation` · `PingType` · `PingColor` · `Nickname` · `LocaleId` · `Execute` · `Dispose`

### `SecretExfilFound`

`GroupId` · `ExitName` · `CreateInstance` · `FromValue` · `Execute` · `Dispose`

### `SendCharacterPacket`

`CreateInstance` · `FromValue` · `PlayerInfoPacket` · `IsAlive` · `IsAI` · `NetId` · `Execute` · `Dispose`

### `PlayerInfoPacket`

`ControllerId` · `ItemId` · `HealthByteArray` · `FirstOperationId` · `ControllerType` · `IsStationary` · `IsZombie`

### `SpawnAI`

`NetId` · `Location` · `CreateInstance` · `FromValue` · `Execute` · `Dispose`

### `SyncableItemPacket`

`CreateInstance` · `FromValue` · `NetId` · `SyncType` · `LampStates` · `HitPoint` · `Execute` · `Dispose`

### `UpdateBackendData`

`PlayerAmount` · `CreateInstance` · `FromValue` · `Execute` · `Dispose`

### `INetReusable`

`Flush`

### `IPoolSubPacket`

`Execute`

### `IRequestPacket`

`HandleRequest` · `HandleResponse`

### `IReusable`

`Flush`

### `ISubPacket`

`Execute`

### `BTRInteractionPacket`

`NetId` · `IsResponse` · `Status`

### `BufferZonePacket`

`Status` · `Available` · `ProfileId`

### `HalloweenEventPacket`

`SyncEvent`

### `InteractableInitPacket`

`IsRequest` · `RawData` · `Interactables`

### `KnifeHitPacket`

`NetId` · `HitType` · `HitId` · `HitPoint`

### `ReconnectPacket`

`IsRequest` · `InitialRequest` · `ProfileId` · `ProfileHealthClass` · `PlayerPosition` · `PlayerRotation` · `ThrowableData` · `InteractivesData` · `LampStates` · `WindowBreakerStates` · `QuestSyncPackets`

### `RequestPacket`

`_hasSubPacket` · `GenerateDefaultSubPacket`

### `SpawnPointRequest`

`Infiltration` · `Rotation` · `SpawnPointRequest` · `HandleRequest` · `HandleResponse`

### `WeatherRequest`

`Season` · `SpringSnowFactor` · `WeatherClasses` · `WeatherRequest` · `HandleRequest` · `HandleResponse`

### `ExfiltrationRequest`

`ExfiltrationRequest` · `HandleRequest` · `HandleResponse`

### `TraderServicesRequest`

`NetId` · `TraderId` · `Services` · `TraderServicesRequest` · `HandleRequest` · `HandleResponse`

### `RequestCharactersPacket`

`MissingIds` · `RequestCharactersPacket` · `HandleRequest` · `HandleResponse`

### `SpawnSyncObjectPacket`

`ObjectType` · `GetSpawnSyncObjectSubPacket`

### `SpawnTripwire`

`ObjectId` · `IsStatic` · `GrenadeTemplate` · `GrenadeId` · `ProfileId` · `ToPosition` · `Rotation` · `Execute`

### `SpawnAirplane`

`ObjectId` · `Rotation` · `SpawnAirplane` · `Execute`

### `SpawnAirdrop`

`ObjectId` · `IsStatic` · `Rotation` · `AirdropType` · `AirdropItem` · `ContainerId` · `NetId` · `Execute`

### `SyncTransitControllersPacket`

`ProfileId` · `RaidId` · `Maps` · `Events`

### `WorldPacket`

`ArtilleryPackets` · `GrenadePackets` · `SyncObjectPackets` · `LootSyncStructs` · `Flush`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `InformationPacket`

`Deserialize` · `Serialize`

### `InRaidQuestPacket`

`Type` · `Deserialize` · `Serialize`

### `LoadingProfilePacket`

`Deserialize` · `Serialize`

### `LoadingScreenPacket`

`Serialize` · `Deserialize`

### `LoadingScreenPlayersPacket`

`Serialize` · `Deserialize`

### `NetworkSettingsPacket`

`Deserialize` · `Serialize`

### `StashesPacket`

`Deserialize` · `Serialize`

### `StatisticsPacket`

`Deserialize` · `Serialize`

### `BotStatePacket`

`Type` · `Deserialize` · `Serialize`

### `ClearSnapshotterPacket`

`Serialize` · `Deserialize`

### `EventControllerEventPacket`

`Type` · `Deserialize` · `Serialize`

### `EventControllerInteractPacket`

`Data` · `Deserialize` · `Serialize`

### `FlareSuccessPacket`

`Deserialize` · `Serialize`

### `MessagePacket`

`Deserialize` · `Serialize`

### `QuestConditionPacket`

`Deserialize` · `Serialize`

### `QuestDropItemPacket`

`Deserialize` · `Serialize`

### `QuestItemPacket`

`Deserialize` · `Serialize`

### `QuestSyncPacket`

`Type` · `Serialize` · `Deserialize`

### `ResyncInventoryIdPacket`

`Deserialize` · `Serialize`

### `TextMessagePacket`

`Deserialize` · `Serialize`

### `TransitEventPacket`

`Deserialize` · `Serialize`

### `TransitInteractPacket`

`Data` · `Deserialize` · `Serialize`

### `GenericPacket`

`Type` · `SubPacket` · `Deserialize` · `Serialize` · `Clear`

### `BorderZoneEvent`

`Serialize` · `Deserialize`

### `BtrSpawn`

`Position` · `Serialize` · `Deserialize`

### `CharacterSyncPacket`

`Deserialize` · `Serialize`

### `ClientConnected`

`Serialize` · `Deserialize`

### `ClientDisconnected`

`Serialize` · `Deserialize`

### `ClientExtract`

`Serialize` · `Deserialize`

### `DisarmTripwire`

`Data` · `Serialize` · `Deserialize`

### `ExfilCountdown`

`Serialize` · `Deserialize`

### `InventoryPacket`

`Serialize` · `Deserialize`

### `MineEvent`

`Serialize` · `Deserialize`

### `MuffledState`

`Serialize` · `Deserialize`

### `OperationCallbackPacket`

`Deserialize` · `Serialize`

### `PingPacket`

`Deserialize` · `Serialize`

### `SecretExfilFound`

`Serialize` · `Deserialize`

### `SendCharacterPacket`

`Position` · `Deserialize` · `Serialize`

### `PlayerInfoPacket`

`Profile`

### `SpawnAI`

`Serialize` · `Deserialize`

### `SyncableItemPacket`

`Deserialize` · `Serialize`

### `UpdateBackendData`

`Serialize` · `Deserialize`

### `INetReusable`

`Clear` · `Serialize` · `Deserialize`

### `IPoolSubPacket`

`Serialize` · `Deserialize`

### `IRequestPacket`

`Serialize`

### `IReusable`

`HasData`

### `ISubPacket`

`Serialize`

### `BTRInteractionPacket`

`Data` · `Deserialize` · `Serialize`

### `BufferZonePacket`

`Deserialize` · `Serialize`

### `HalloweenEventPacket`

`PacketType` · `Deserialize` · `Serialize`

### `InteractableInitPacket`

`Deserialize` · `Serialize`

### `KnifeHitPacket`

`Serialize` · `Deserialize`

### `ReconnectPacket`

`Type` · `Deserialize` · `Serialize`

### `RequestPacket`

`Type` · `RequestSubPacket` · `Deserialize` · `Serialize`

### `SpawnPointRequest`

`Position` · `Serialize`

### `WeatherRequest`

`Serialize`

### `ExfiltrationRequest`

`Data` · `Serialize`

### `TraderServicesRequest`

`Serialize`

### `RequestCharactersPacket`

`Serialize`

### `SpawnSyncObjectPacket`

`Deserialize` · `Serialize`

### `SpawnTripwire`

`Serialize`

### `SpawnAirplane`

`Position` · `Serialize`

### `SpawnAirdrop`

`Position` · `Serialize`

### `SyncTransitControllersPacket`

`Count` · `Deserialize` · `Serialize`
