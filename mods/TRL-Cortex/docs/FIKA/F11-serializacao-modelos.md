---
title: FIKA — F11 — Serialização e modelos de requisição
mod: Fika.Core 2.3.9 (fork em uso: modded-V4-teste-sync 2.10.6)
date: 2026-11-09
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-18)
executor: Claude (formato enxuto, §8.1 do procedimento)
---

# FIKA — F11 — Serialização e modelos de requisição

> Fonte: `mods/FIKA/original/Fika-Plugin/Fika.Core`. Lista: [`F11-lista-arquivos.txt`](F11-lista-arquivos.txt). Inventário: [`F11-inventario-membros.md`](F11-inventario-membros.md) (45 arquivos, 7933 linhas).
> Formato enxuto: descrição por tipo; os membros ficam só no apêndice.
> Fork: `modded-V4-teste-sync` 2.10.6 (§5).

## 1. Resumo em linguagem simples

- **Quase nada aqui toca os bots.** São os conversores que transformam objetos do jogo em bytes, as mensagens trocadas com o servidor por HTTP e o canal de avisos (websocket).
- **Dois pontos importam para o Cortex:**
  - **Nascer um bot custa mais do que precisava no host.** Ao empacotar o perfil de um bot, o FIKA comprime o espaço inteiro reservado na memória, e não só a parte usada, junto com sobras de perfis anteriores. Isso gasta CPU no host e banda a cada bot que nasce.
  - **Operação de inventário de tipo desconhecido desalinha a rede.** Se um mod criar um tipo de operação que o FIKA não conhece, o conversor registra o erro no log mas não grava nada, e os bytes seguintes do pacote ficam fora do lugar.
- **O FIKA original tem o próprio "caído" (reviver),** configurado pelo servidor, inclusive se tiro na cabeça mata o caído. Liga com a decisão das perguntas §26.

## 2. Resposta à pergunta do bloco

**Algo aqui toca os bots, ou custa no host?** Sim, os dois pontos do §1. O resto é menu, partida e servidor.

## 3. Tipos

| Tipo | O que é | Para o Cortex |
|---|---|---|
| `EFTSerializationExtensions` | Conversores de 128 tipos do jogo (operações de inventário, itens, perfil, estatísticas). Escolhe o conversor pelo tipo, a partir da lista de tipos do jogo (`PutPolymorph`, `EFTSerializationExtensions.cs:303`). | Operação de inventário do bot só funciona na rede se o tipo estiver na lista (§4.2). |
| `FikaSerializationExtensions`, `EFloatCompression` | Conversores do FIKA: física, item, perfil, granada, corpo, números compactados (F08 §8). | Perfil do bot ao nascer (§4.1). |
| `FikaRequestHandler` | Chamadas HTTP ao servidor: dificuldades de bot (`GetBotDifficulties`, `FikaRequestHandler.cs:125`), configuração, partida, presença, morte, headless. | Dificuldade dos bots vem daqui ao abrir (F10-C5). |
| `ClientConfigModel`, `ClientReviveConfig` | Configuração que o servidor manda: fogo amigo, BTR, trânsito, espectar bots e o **reviver** do FIKA: ligado, tiro na cabeça mata, granada mata, saquear caído, máximo de revividas, tempo até morrer e tempo de reviver (`ReviveConfig`, `ClientConfigModel.cs:68`; `HeadshotKills`, `ClientConfigModel.cs:109`). | O caído do FIKA é configurável e pode morrer com tiro na cabeça. Entra na decisão das perguntas §26. |
| Modelos de partida (`CreateMatchRequest`, `MatchJoinRequest`, `GetHostRequest`, `GetHostResponse`, `SetHostRequest`, `RaidSettingsRequest`, `RaidSettingsResponse`, `AddPlayerRequest`, `PlayerLeftRequest`, `PlayerSpawnRequest`, `RegisterPlayerRequest`, `SetStatusModel`, `PingRequest`, `CheckVersionResponse`, `ModValidationResponse`, `DownloadProfileResponse`, `GetHostStunRequest`, `GetHostStunResponse`, `NatPunchServerConfigModel`, `RestartAfterRaidAmountModel`) | Mensagens de criar, entrar e sair de partida, achar o host, validar versão e mods. | Nada. |
| Modelos de administração (`CurrentSettingsResponse`, `SetSettingsRequest`, `SetSettingsResponse`) | Painel de administração do servidor. | Nada. |
| Modelos de headless (`AvailableHeadlessClientsRequest`, `StartHeadlessRequest`, `StartHeadlessResponse`) | Pedir e iniciar uma raid no headless. | Levar ao F13. |
| Presença (`FikaPlayerPresence`, `RaidInformation`, `FikaSetPresence`) | Quem está online e em que raid. | Nada. |
| Websocket (`FikaNotificationManager`, `HeadlessRequesterWebSocket`, `EFikaNotification`, `EFikaHeadlessWSMessageType`, `RequesterJoinRaid`, `StartRaid` e as notificações) | Canal de avisos do servidor: desligar cliente, abrir painel, iniciar raid, item recebido, headless conectado. Reconecta sozinho em outra thread. | Nada. |

## 4. Os dois pontos

### 4.1 Perfil do bot comprimido inteiro

O perfil é escrito num buffer fixo (`PutProfile`, `FikaSerializationExtensions.cs:280`) e comprimido a partir de `Data` (`CompressAndPutByteArray`, `FikaSerializationExtensions.cs:283`). `Data` devolve o vetor inteiro do buffer, com toda a capacidade já alocada (`Data`, `NetDataWriter.cs:38`), e não só os bytes escritos (`AsReadOnlySpan`, `NetDataWriter.cs:62`). O `Reset` só volta a posição para o início e não apaga o conteúdo.

Consequências:

- O buffer cresce até o maior perfil já escrito e não encolhe. Cada perfil seguinte é comprimido com o tamanho do maior, levando junto sobras do perfil anterior.
- A compressão é LZ4 de alta compressão e aloca um vetor novo a cada chamada (`CompressBytes`, `NetworkUtils.cs:24`).
- O mesmo vale para o descritor de item (`CompressAndPutByteArray`, `FikaSerializationExtensions.cs:194`): corpo, caixa de avião de carga e item jogado.

Acontece no host a cada bot que nasce (F9-C1), e de novo quando um convidado pede um bot que faltou. O leitor do outro lado lê do começo e ignora o resto, então **o resultado está certo**. Só o custo é maior. Não medi quanto.

### 4.2 Tipo desconhecido desalinha o pacote

`PutPolymorph` escreve um byte de tipo e depois o conteúdo. Se o tipo não está na lista do jogo, registra o erro e **não escreve nada** (`LogError`, `EFTSerializationExtensions.cs:315`). Se o tipo está na lista mas o FIKA não tem conversor, escreve o byte e nenhum conteúdo. Do outro lado, tipo sem conversor devolve nulo sem consumir o conteúdo (`LogError`, `EFTSerializationExtensions.cs:345`).

Nos três casos, os bytes seguintes passam a ser lidos fora do lugar. Pode virar erro de leitura e derrubar o frame de rede (F07 §6). Acontece com tipos de operação criados por mods. As operações normais do jogo estão cobertas.

## 5. Fork em uso — `modded-V4-teste-sync` 2.10.6

Sete dos 45 arquivos mudam.

- **Buffer estático do perfil e do item** (item 019): o fork zera a posição antes e devolve no fim, mesmo com erro (`try/finally` em `FikaSerializationExtensions.cs` do fork). Continua comprimindo pelo `Data`, então o §4.1 vale também no fork.
- **Senha da partida** (item 010) nos modelos de entrar e de achar o host, e campos novos de presença e de headless.

Pela regra de 2026-11-07, o Cortex não conta com essas mudanças.

## 6. Defeitos

Nada foi alterado. Vão ao item 034 do FIKA (§13 de lá).

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 6a | Perfil e item comprimidos a partir do buffer inteiro, não dos bytes escritos. | `CompressAndPutByteArray` em `FikaSerializationExtensions.cs:283` e `FikaSerializationExtensions.cs:194` | Original e fork. Mais CPU no host e mais banda a cada bot que nasce, corpo e item. Resultado correto. Sem medida de custo. |
| 6b | Tipo desconhecido na serialização polimórfica não grava nada, ou grava sem conteúdo, e a leitura não consome o conteúdo. | `LogError` em `EFTSerializationExtensions.cs:315` e `EFTSerializationExtensions.cs:345` | Original e fork. Pacote desalinhado; pode derrubar o frame de rede. Só com operações criadas por mods. |

## 7. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F11-C1 | Cada bot que nasce custa uma compressão maior do que precisava no host. | Levar ao orçamento do Cortex: nascimento em rajada pesa no host (F7-C2). Defeito no item 034. |
| F11-C2 | Operação de inventário de tipo desconhecido desalinha a rede. | **Regra do Cortex:** só operações de inventário do jogo, nunca um tipo novo. |
| F11-C3 | O FIKA original tem o próprio caído, configurável, inclusive se tiro na cabeça mata. | Entra na decisão das perguntas §26: o Cortex atira, e o tiro na cabeça pode matar o caído se o servidor permitir. |
| F11-C4 | Dificuldade dos bots e configuração vêm do servidor por HTTP ao abrir. | Confirma o F10-C5. Levar ao bloco do SPT server. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `struct`

`MatchJoinResponse`

### `class`

`HeadlessConnectedNotification` · `OpenAdminMenuNotification` · `PushNotification` · `ReceivedSentItemNotification` · `ShutdownClientNotification` · `StartRaidNotification`

### `EFTSerializationExtensions`

`_indexToType` · `_typeToByte` · `_serializers` · `_deserializers` · `RegisterSerializer` · `RegisterDeserializer` · `GetPolymorph` · `PutAggressorStats` · `GetAggressorStats` · `PutEFTAddNoteOperationDescriptor` · `GetEFTAddNoteOperationDescriptor` · `PutEFTNotesNote` · `GetEFTNotesNote` · `PutEFTApplyKeyOperationDescriptor` · `GetEFTApplyKeyOperationDescriptor` · `PutEFTBindItemOperationDescriptor` · `GetEFTBindItemOperationDescriptor` · `PutEFTBodyPartDamageHistoryDescriptor` · `GetEFTBodyPartDamageHistoryDescriptor` · `PutEFTDamageStatsDescriptor` · `GetEFTDamageStatsDescriptor` · `PutEFTBonusDescriptor` · `GetEFTBonusDescriptor` · `PutEFTCheckMagazineOperationDescriptor` · `GetEFTCheckMagazineOperationDescriptor` · `PutEFTContainerDescriptor` · `GetEFTContainerDescriptor` · `PutEFTCounterCollectionDescriptor` · `GetEFTCounterCollectionDescriptor` · `PutEFTCounterCollectionItemDescriptor` · `GetEFTCounterCollectionItemDescriptor` · `PutEFTCreateMapMarkerOperationDescriptor` · `GetEFTCreateMapMarkerOperationDescriptor` · `PutEFTInventoryLogicMapMarker` · `GetEFTInventoryLogicMapMarker` · `PutEFTCultistAmuletComponentDescriptor` · `GetEFTCultistAmuletComponentDescriptor` · `PutEFTDamageHistoryDescriptor` · `GetEFTDamageHistoryDescriptor` · `PutEFTDeathCause` · `GetEFTDeathCause` · `PutEFTDeleteMapMarkerOperationDescriptor` · `GetEFTDeleteMapMarkerOperationDescriptor` · `PutEFTDeleteNoteOperationDescriptor` · `GetEFTDeleteNoteOperationDescriptor` · `PutEFTDestroyedItem` · `GetEFTDestroyedItem` · `PutEFTDogTagComponentDescriptor` · `GetEFTDogTagComponentDescriptor` · `PutEFTDroppedItem` · `GetEFTDroppedItem` · `PutEFTEditMapMarkerOperationDescriptor` · `GetEFTEditMapMarkerOperationDescriptor` · `PutEFTEditNoteOperationDescriptor` · `GetEFTEditNoteOperationDescriptor` · `PutEFTExamineMalfTypeOperationDescriptor` · `GetEFTExamineMalfTypeOperationDescriptor` · `PutEFTExamineMalfunctionOperationDescriptor` · `GetEFTExamineMalfunctionOperationDescriptor` · `PutEFTExamineOperationDescriptor` · `GetEFTExamineOperationDescriptor` · `PutEFTFaceShieldComponentDescriptor` · `GetEFTFaceShieldComponentDescriptor` · `PutEFTFaceshieldMarkOperationDescriptor` · `GetEFTFaceshieldMarkOperationDescriptor` · `PutEFTFireModeComponentDescriptor` · `GetEFTFireModeComponentDescriptor` · `PutEFTFoldableComponentDescriptor` · `GetEFTFoldableComponentDescriptor` · `PutEFTFoldOperationDescriptor` · `GetEFTFoldOperationDescriptor` · `PutEFTFoodDrinkComponentDescriptor` · `GetEFTFoodDrinkComponentDescriptor` · `PutEFTFoundInRaidItem` · `GetEFTFoundInRaidItem` · `PutEFTGridDescriptor` · `GetEFTGridDescriptor` · `PutEFTGridItemAddressDescriptor` · `GetEFTGridItemAddressDescriptor` · `PutEFTInventoryDescriptor` · `GetEFTInventoryDescriptor` · `PutEFTInventoryEquipmentDescriptor` · `GetEFTInventoryEquipmentDescriptor` · `PutEFTInventoryLogicOperationsAddToWishlistOperationDescriptor` · `GetEFTInventoryLogicOperationsAddToWishlistOperationDescriptor` · `PutEFTInventoryLogicOperationsChangeItemsOperationDescriptor` · `GetEFTInventoryLogicOperationsChangeItemsOperationDescriptor` · `PutEFTInventoryLogicOperationsChangeWishlistItemCategoryOperationDescriptor` · `GetEFTInventoryLogicOperationsChangeWishlistItemCategoryOperationDescriptor` · `PutEFTInventoryLogicOperationsPurchaseTraderServiceOperationDescriptor` · `GetEFTInventoryLogicOperationsPurchaseTraderServiceOperationDescriptor` · `PutEFTInventoryLogicOperationsRemoveFromWishlistOperationDescriptor` · `GetEFTInventoryLogicOperationsRemoveFromWishlistOperationDescriptor` · `PutEFTInventoryLogicOperationsSearchContentOperationDescriptor` · `GetEFTInventoryLogicOperationsSearchContentOperationDescriptor` · `PutEFTInventoryLogicOperationsSearchSuboperationDescriptor` · `GetEFTInventoryLogicOperationsSearchSuboperationDescriptor` · `PutEFTInventoryLogicOperationsSplitToNowhereDescriptor` · `GetEFTInventoryLogicOperationsSplitToNowhereDescriptor` · `PutEFTInventoryLogicOperationsTransferFromNowhereDescriptor` · `GetEFTInventoryLogicOperationsTransferFromNowhereDescriptor` · `PutEFTItemDescriptor` · `GetEFTItemDescriptor` · `PutEFTItemInfoDescriptor` · `GetEFTItemInfoDescriptor` · `PutEFTItemInGridDescriptor` · `GetEFTItemInGridDescriptor` · `PutEFTJsonCorpseDescriptor` · `GetEFTJsonCorpseDescriptor` · `PutEFTJsonLootItemDescriptor` · `GetEFTJsonLootItemDescriptor` · `PutEFTKeyComponentDescriptor` · `GetEFTKeyComponentDescriptor` · `PutEFTLightComponentDescriptor` · `GetEFTLightComponentDescriptor` · `PutEFTLoadMagOperationDescriptor` · `GetEFTLoadMagOperationDescriptor` · `PutEFTLockableComponentDescriptor` · `GetEFTLockableComponentDescriptor` · `PutEFTLootDataDescriptor` · `GetEFTLootDataDescriptor` · `PutEFTMalfunctionDescriptor` · `GetEFTMalfunctionDescriptor` · `PutEFTMapComponentDescriptor` · `GetEFTMapComponentDescriptor` · `PutEFTMedKitComponentDescriptor` · `GetEFTMedKitComponentDescriptor` · `PutEFTMergeOperationDescriptor` · `GetEFTMergeOperationDescriptor` · `PutEFTMoveOperationDescriptor` · `GetEFTMoveOperationDescriptor` · `PutEFTNestedItemDescriptor` · `GetEFTNestedItemDescriptor` · `PutEFTNotesNotesManagerNotesDescriptor` · `GetEFTNotesNotesManagerNotesDescriptor` · `PutEFTOperateStationaryWeaponOperationDescriptor` · `GetEFTOperateStationaryWeaponOperationDescriptor` · `PutEFTOwnerItselfDescriptor` · `GetEFTOwnerItselfDescriptor` · `PutEFTPlantTripwireOperationDescriptor` · `GetEFTPlantTripwireOperationDescriptor` · `PutEFTPlayerVisualRepresentationDescriptor` · `GetEFTPlayerVisualRepresentationDescriptor` · `PutEFTPoisonComponentDescriptor` · `GetEFTPoisonComponentDescriptor` · `PutEFTPrestigePrestigeStatusData` · `GetEFTPrestigePrestigeStatusData` · `PutEFTProfileHealthInfo` · `GetEFTProfileHealthInfo` · `PutEFTProfileHealthInfoBodyPartInfo` · `GetEFTProfileHealthInfoBodyPartInfo` · `PutEFTProfileHealthInfoEffectInfo` · `GetEFTProfileHealthInfoEffectInfo` · `PutEFTProfileHealthInfoValueInfo` · `GetEFTProfileHealthInfoValueInfo` · `PutEFTProfileMoneyTransferLimitData` · `GetEFTProfileMoneyTransferLimitData` · `PutEFTProfileUnlockedInfo` · `GetEFTProfileUnlockedInfo` · `PutEFTProfileBanDescriptor` · `GetEFTProfileBanDescriptor` · `PutEFTProfileDescriptor` · `GetEFTProfileDescriptor` · `PutEFTProfileInfoDescriptor` · `GetEFTProfileInfoDescriptor` · `PutEFTProfileSettings` · `GetEFTProfileSettings` · `PutEFTProfileStatsDescriptor` · `GetEFTProfileStatsDescriptor` · `PutEFTProfileStatsSeparatorDescriptor` · `GetEFTProfileStatsSeparatorDescriptor` · `PutEFTQuestAcceptDescriptor` · `GetEFTQuestAcceptDescriptor` · `PutEFTQuestFinishDescriptor` · `GetEFTQuestFinishDescriptor` · `PutEFTQuestHandoverDescriptor` · `GetEFTQuestHandoverDescriptor` · `PutEFTQuestsQuestStatusData` · `GetEFTQuestsQuestStatusData` · `PutEFTRecodableComponentDescriptor` · `GetEFTRecodableComponentDescriptor` · `PutEFTRemoveOperationDescriptor` · `GetEFTRemoveOperationDescriptor` · `PutEFTRepairableComponentDescriptor` · `GetEFTRepairableComponentDescriptor` · `PutEFTRepairEnhancementComponentDescriptor` · `GetEFTRepairEnhancementComponentDescriptor` · `PutEFTRepairKitComponentDescriptor` · `GetEFTRepairKitComponentDescriptor` · `PutEFTResourceItemComponentDescriptor` · `GetEFTResourceItemComponentDescriptor` · `PutEFTSceneResourceKey` · `GetEFTSceneResourceKey` · `PutEFTResourceKey` · `GetEFTResourceKey` · `PutEFTSetDialogProgressOperationDescriptor` · `GetEFTSetDialogProgressOperationDescriptor` · `PutEFTSetupItemOperationDescriptor` · `GetEFTSetupItemOperationDescriptor` · `PutEFTSetVariableOperationDescriptor` · `GetEFTSetVariableOperationDescriptor` · `PutEFTShellTemplateDescriptor` · `GetEFTShellTemplateDescriptor` · `PutEFTSightComponentDescriptor` · `GetEFTSightComponentDescriptor` · `PutEFTSkillsDescriptor` · `GetEFTSkillsDescriptor` · `PutEFTSkillsDescriptorMasteringInfoDescriptor` · `GetEFTSkillsDescriptorMasteringInfoDescriptor` · `PutEFTSkillsDescriptorSkillInfoDescriptor` · `GetEFTSkillsDescriptorSkillInfoDescriptor` · `PutEFTSlotDescriptor` · `GetEFTSlotDescriptor` · `PutEFTSlotItemAddressDescriptor` · `GetEFTSlotItemAddressDescriptor` · `PutEFTSplitOperationDescriptor` · `GetEFTSplitOperationDescriptor` · `PutEFTStackSlotDescriptor` · `GetEFTStackSlotDescriptor` · `PutEFTStackSlotItemAddressDescriptor` · `GetEFTStackSlotItemAddressDescriptor` · `PutEFTSwapOperationDescriptor` · `GetEFTSwapOperationDescriptor` · `PutEFTTagComponentDescriptor` · `GetEFTTagComponentDescriptor` · `PutEFTTagOperationDescriptor` · `GetEFTTagOperationDescriptor` · `PutEFTTaskConditionCounterDescriptor` · `GetEFTTaskConditionCounterDescriptor` · `PutEFTThrowOperationDescriptor` · `GetEFTThrowOperationDescriptor` · `PutEFTTogglableComponentDescriptor` · `GetEFTTogglableComponentDescriptor` · `PutEFTToggleOperationDescriptor` · `GetEFTToggleOperationDescriptor` · `PutEFTTraderInfoDescriptor` · `GetEFTTraderInfoDescriptor` · `PutEFTTraderServiceAvailabilityData` · `GetEFTTraderServiceAvailabilityData` · `PutEFTTransferOperationDescriptor` · `GetEFTTransferOperationDescriptor` · `PutEFTUnbindItemOperationDescriptor` · `GetEFTUnbindItemOperationDescriptor` · `PutEFTUnloadMagOperationDescriptor` · `GetEFTUnloadMagOperationDescriptor` · `PutEFTVictimStats` · `GetEFTVictimStats` · `PutEFTWeaponRechamberOperationDescriptor` · `GetEFTWeaponRechamberOperationDescriptor` · `PutJsonTypeInsuredProfileItems` · `GetJsonTypeInsuredProfileItems` · `PutJsonTypePlayerInfo` · `GetJsonTypePlayerInfo` · `PutWeightedLootPointSpawnPosition` · `GetWeightedLootPointSpawnPosition` · `PutClassQuaternion` · `GetClassQuaternion` · `PutClassTransformSync` · `GetClassTransformSync` · `PutClassVector3` · `GetClassVector3`

### `FikaSerializationExtensions`

`_bufferWriter` · `_bufferReader` · `PutPhysical` · `GetPhysical` · `GetByteArray` · `DecompressAndGetByteArray` · `PutItem` · `GetItem` · `GetInventoryFromEquipment` · `PutItemDescriptor` · `GetItemDescriptor` · `GetAirdropItem` · `PutThrowableData` · `GetThrowableData` · `GetProfile` · `PutInteractivesStates` · `GetInteractivesStates` · `PutLampStates` · `GetLampStates` · `PutWindowBreakerStates` · `GetWindowBreakerStates` · `PutMongoID` · `GetMongoID` · `PutNullableMongoID` · `GetNullableMongoID` · `TryGetNullableMongoId` · `PutTraderService` · `GetTraderService` · `SerializeHealthInfo` · `standard` · `effectAmount` · `end` · `WriteValueInfo` · `PutArtilleryStruct` · `GetArtilleryStruct` · `PutGrenadeStruct` · `GetGrenadeStruct` · `PutAirplaneDataPacketStruct` · `GetAirplaneDataPacketStruct` · `PutPlayerInfoPacket` · `GetPlayerInfoPacket` · `PutWeatherClass` · `GetWeatherClass` · `PutCorpseSyncPacket` · `GetCorpseSyncPacket` · `PutRagdollStruct` · `GetRagdollStruct` · `PutLootSyncStruct` · `GetLootSyncStruct` · `PutPackedFloat` · `GetPackedFloat` · `PutPackedInt` · `minTarget` · `maxTarget` · `rangeTarget` · `GetPackedInt` · `minValue` · `maxValue` · `rangeInput` · `PutHeadRotation` · `GetHeadRotation` · `PutMovementDirection` · `GetMovementDirection` · `PutRotation` · `PutGameDateTime` · `GetGameDateTime` · `GetRotation` · `PutTimeSpan` · `GetTimeSpan` · `PutFirearmSubPacket` · `GetRequestSubPacket`

### `FikaRequestHandler`

`_httpClient` · `GetPublicIP` · `EncodeBody` · `DecodeBody` · `GetJsonAsync` · `GetJson` · `PostJsonAsync` · `PostJson` · `PutJsonAsync` · `PutJson` · `GetClientConfig` · `GetNatPunchServerConfig` · `GetHeadlessRestartAfterRaidAmount` · `UpdatePing` · `UpdateSetStatus` · `UpdatePlayerSpawn` · `UpdateSetHost` · `RaidLeave` · `RaidJoin` · `UpdateAddPlayer` · `RaidCreate` · `LocationRaids` · `AvailableReceivers` · `GetRaidSettings` · `GetProfile` · `GetAvailableHeadlesses` · `PlayerDied` · `CheckServerVersion` · `GetPlayerPresences` · `SetAndGetPresence` · `GetServerSettings` · `SaveServerSettings`

### `AddPlayerRequest`

`ServerId` · `ProfileId` · `IsSpectator`

### `CurrentSettingsResponse`

`FriendlyFire` · `FreeCam` · `SpectateFreeCam` · `SharedQuestProgression` · `AverageLevel`

### `SetSettingsRequest`

`FriendlyFire` · `FreeCam` · `SpectateFreeCam` · `SharedQuestProgression` · `AverageLevel`

### `SetSettingsResponse`

`Success`

### `ClientConfigModel`

`UseBTR` · `FriendlyFire` · `DynamicVExfils` · `AllowFreeCam` · `AllowSpectateFreeCam` · `AllowItemSending` · `BlacklistedItems` · `ForceSaveOnDeath` · `UseInertia` · `SharedQuestProgression` · `CanEditRaidSettings` · `EnableTransits` · `AnyoneCanStartRaid` · `AllowNamePlates` · `RandomLabyrinthSpawns` · `PMCFoundInRaid` · `AllowSpectateBots` · `InstantLoad` · `FastLoad` · `LogValues`

### `ClientReviveConfig`

`Enabled` · `GrenadesKills` · `AllowLooting` · `MaxRevives` · `BleedoutTime` · `ReviveTime` · `LogValues`

### `None`

`RaidCode` · `ServerId` · `ServerGuid` · `HostUsername` · `Timestamp` · `GameVersion` · `Crc32` · `Side` · `Time` · `IsSpectator` · `CustomRaidSettings` · `Received` · `MetabolismDisabled` · `PlayersSpawnPlace` · `HourOfDay` · `TimeFlowType`

### `DownloadProfileResponse`

`ModData` · `ErrorMessage`

### `GetHostRequest`

`ServerId`

### `GetHostResponse`

`IPs` · `ServerGuid` · `Port` · `UseFikaNatPunchServer` · `IsHeadless` · `ToString`

### `GetHostStunRequest`

`RequestType` · `SessionId` · `ServerId` · `StunIp` · `StunPort`

### `GetHostStunResponse`

`RequestType` · `SessionId` · `StunIp` · `StunPort`

### `AvailableHeadlessClientsRequest`

`HeadlessSessionID` · `Alias`

### `StartHeadlessRequest`

`HeadlessSessionID` · `Time` · `LocationId` · `SpawnPlace` · `MetabolismDisabled` · `TimeAndWeatherSettings` · `BotSettings` · `WavesSettings` · `Side` · `CustomRaidSettings` · `UseEvent`

### `StartHeadlessResponse`

`MatchId`

### `MatchJoinRequest`

`ServerId` · `ProfileId`

### `MatchJoinResponse`

`GameVersion` · `Crc32` · `MatchJoinResponse`

### `ModValidationResponse`

`Forbidden` · `MissingRequired` · `HashMismatch`

### `NatPunchServerConfigModel`

`Enable` · `Port` · `LogValues`

### `PingRequest`

`ServerId`

### `PlayerLeftRequest`

`ServerId` · `ProfileId`

### `PlayerSpawnRequest`

`ServerId` · `ProfileId` · `GroupId`

### `FikaPlayerPresence`

`Nickname` · `Level` · `Activity` · `ActivityStartedTimestamp`

### `RaidInformation`

`Location` · `Side` · `Time` · `Started` · `MatchId`

### `RaidSettingsRequest`

`ServerId`

### `RegisterPlayerRequest`

`Crc` · `LocationId` · `VariantId`

### `SetHostRequest`

`ServerId` · `Ips` · `Port` · `UseFikaNatPunchServer` · `IsHeadless`

### `SetStatusModel`

`ServerId`

### `FikaNotificationManager`

`_logger` · `Instance` · `Url` · `SessionId` · `reconnecting` · `_webSocket` · `WebSocket_OnError` · `Connect` · `Close` · `WebSocket_OnMessage` · `HandleShutdown` · `HandleAdminMenu` · `HandleNotification` · `ReconnectWebSocket` · `TestNotification`

### `RequesterJoinRaid`

`MatchId`

### `HeadlessRequesterWebSocket`

`_logger` · `Url` · `SessionId` · `_webSocket` · `WebSocket_OnError` · `Connect` · `Close` · `WebSocket_OnOpen` · `WebSocket_OnMessage` · `HandleRequesterJoinRaidAsync`

### `HeadlessConnectedNotification`

`Name`

### `OpenAdminMenuNotification`

`Success`

### `PushNotification`

`NotificationIcon`

### `ReceivedSentItemNotification`

`Nickname` · `TargetId` · `ItemName` · `StackCount` · `Multiple`

### `StartRaidNotification`

`Nickname` · `Location` · `RaidTime`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `EFTSerializationExtensions`

`PutPolymorph`

### `FikaSerializationExtensions`

`PutByteArray` · `CompressAndPutByteArray` · `PutProfile`

### `FikaRequestHandler`

`GetBotDifficulties` · `GetHost` · `StartHeadless` · `RegisterPlayer` · `SetPresence`

### `ClientConfigModel`

`ReviveConfig`

### `ClientReviveConfig`

`HeadshotKills`

### `None`

`CreateMatch` · `RaidSettingsResponse`

### `StartHeadlessResponse`

`Error`

### `FikaPlayerPresence`

`RaidInformation`

### `FikaNotificationManager`

`Host`

### `RequesterJoinRaid`

`Type`

### `HeadlessRequesterWebSocket`

`Host`
