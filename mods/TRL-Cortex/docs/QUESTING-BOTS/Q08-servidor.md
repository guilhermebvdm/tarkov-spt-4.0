---
title: QuestingBots — Q08 — Servidor
mod: QuestingBots 0.11.0
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (formato profundo)
---

# QuestingBots — Q08 — Servidor

> Fonte: `mods/SPTQuestingBots/original` (caminhos relativos a essa pasta). Lista: [`Q08-lista-arquivos.txt`](Q08-lista-arquivos.txt). Inventário: [`Q08-inventario-membros.md`](Q08-inventario-membros.md) (40 arquivos, 2051 linhas, 40 tipos).
> Liga com: Q01 (entrada do cliente), Q07 (spawn), bloco 6a e o bloco do servidor SPT.
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **O servidor faz o que precisa acontecer antes da raid.** Ele confere se o mod está inteiro, muda regras do banco de dados e entrega dados ao jogo.
- **Confere a instalação ao carregar.** Se a parte do jogo faltar ou a configuração estiver errada, ele desliga o mod inteiro, com aviso.
- **Sai da frente de outros mods de spawn.** Se achar certos mods, desliga só o spawn dele.
- **Seis endereços entregam dados ao jogo:** configuração, quests e números do servidor.
- **PMCs são inimigos de todos,** por regra gravada no banco antes da raid.
- **PMC pode nascer com "cérebro" de outro tipo de bot.** O mod tira da lista os que atrapalham, como os de chefe. Isso importa ao Cortex.
- **Configuração tolerante:** campo que falta no arquivo recebe o valor padrão, sem erro.
- **Sobra de código:** várias peças sem uso, de outro projeto ou de versões antigas.

## 2. Respostas às perguntas do bloco

1. **O que o servidor faz que o cliente não faz?** Muda o banco de dados e as regras de geração antes da raid, e guarda a configuração oficial (§3 a §6).
2. **Quais rotas existem, e quem as usa?** Seis, todas chamadas pelo cliente (§4).

## 3. Entrada e conferência — `QuestingBots_Server`, `ModMetadata`, `ModIntegrityTestingUtil`, `IModIntegrityTest`, `ClientLibraryExistsTest`, `ArrayIsValidTest` e `AbstractService`

`QuestingBots_Server` (`Server/QuestingBots_Server.cs:10`) roda a conferência antes dos outros mods (`RunModIntegrityCheck`, `Server/QuestingBots_Server.cs:32`):

- `ClientLibraryExistsTest` (`Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:5`): a DLL do jogo está instalada?
- `ArrayIsValidTest` (`Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:5`): as tabelas da configuração são válidas?

Falhou, o mod se desliga inteiro (`DisableMod`, `Server/QuestingBots_Server.cs:51`). `ModIntegrityTestingUtil` (`Server/Utils/ModIntegrityTestingUtil.cs:8`) junta os testes de `IModIntegrityTest` (`Server/Utils/ModIntegrityTests/Internal/IModIntegrityTest.cs:3`) e mostra cada motivo.

**Vale para o Cortex.** Mod com duas partes quebra de jeito confuso quando falta uma. Falhar cedo, com mensagem clara, poupa suporte. Serve bem ao seu caso de distribuir para amigos.

`AbstractService` (`Server/Services/Internal/AbstractService.cs:7`) é a base dos serviços: com o mod desligado, nenhum roda.

**Ordem de carga.** A prioridade garante que a detecção de outros mods rode antes de mexer no spawn. Boa prática, sem depender de sorte.

`ModMetadata` (`Server/ModMetadata.cs:5`) declara a licença (`License`, `Server/ModMetadata.cs:17`): **CC BY-NC-SA 4.0**. Confirma a perguntas §14 para o mod inteiro.

## 4. Rotas e configuração — `RouteManager`, `AbstractStaticRouter`, `ConfigRouter`, `QuestTemplatesRouter`, `EFTQuestSettingsRouter`, `ZoneAndItemPositionsRouter`, `ScavRaidSettingsRouter`, `USECChanceRouter`, `ConfigUtil` e `ConfigHelpers`

`RouteManager` (`Server/Routers/Internal/RouteManager.cs:6`) registra as rotas. `AbstractStaticRouter` (`Server/Routers/Internal/AbstractStaticRouter.cs:7`) é a base.

| Rota | Classe | Entrega |
|---|---|---|
| `GetConfig` | `ConfigRouter` (`Server/Routers/ConfigRouter.cs:10`) | Configuração do mod |
| `GetAllQuestTemplates` | `QuestTemplatesRouter` (`Server/Routers/QuestTemplatesRouter.cs:11`) | Todas as quests do jogo |
| `GetEFTQuestSettings` | `EFTQuestSettingsRouter` (`Server/Routers/EFTQuestSettingsRouter.cs:10`) | Ajustes de quests reais |
| `GetZoneAndItemQuestPositions` | `ZoneAndItemPositionsRouter` (`Server/Routers/ZoneAndItemPositionsRouter.cs:10`) | Posições ajustadas à mão |
| `GetScavRaidSettings` | `ScavRaidSettingsRouter` (`Server/Routers/ScavRaidSettingsRouter.cs:12`) | Tempos de raid de scav |
| `GetUSECChance` | `USECChanceRouter` (`Server/Routers/USECChanceRouter.cs:12`) | Chance de USEC |

Quem chama todas é o cliente. A configuração só existe no servidor, então o que ele mudar ao carregar vale para o jogo. É por isso que desligar o spawn no servidor basta.

`GetConfig` fica sempre ligada, mesmo com o mod desligado: é assim que o cliente descobre que deve parar.

**As 751 quests não passam pelo servidor.** O cliente lê os arquivos direto do disco (`GetCustomQuests`, `Client/Utils/ConfigUtil.cs:159`).

`DeserializeAndInitializeMissingFields` (`Server/Helpers/ConfigHelpers.cs:55`) preenche o que falta no arquivo com o valor padrão (`SetDefaultValuesForMissingFields`, `Server/Helpers/ConfigHelpers.cs:92`). Uma atualização do mod não quebra a configuração antiga do usuário.

## 5. Spawn e hostilidade — `AutoDisableSpawningSystemService`, `InitSpawningSystemService` e `BotHostilityAdjustmentService`

**Sair da frente.** `AutoDisableSpawningSystemService` (`Server/Services/AutoDisableSpawningSystemService.cs:11`) procura mods de spawn conhecidos (`SPAWNING_MOD_GUIDS`, `Server/Services/AutoDisableSpawningSystemService.cs:13`), entre eles o ABPS, e desliga só o spawn do QuestingBots. Quests e IA continuam. O TRL-DynamicSpawn não está nessa lista.

`InitSpawningSystemService` (`Server/Services/Spawning/InitSpawningSystemService.cs:17`) limpa o caminho para o gerador do mod:

- Tira as ondas de PMC do jogo (`RemovePvEPMCWaves`, `Server/Services/Spawning/InitSpawningSystemService.cs:96`).
- Tira as ondas personalizadas do SPT (`RemoveCustomBotWaves`, `Server/Services/Spawning/InitSpawningSystemService.cs:129`).
- Usa os limites de bots do jogo (`UseEFTBotCaps`, `Server/Services/Spawning/InitSpawningSystemService.cs:149`).
- Tira a demora de rogues em Lighthouse (`DisableRogueSpawningDelayOnLighthouse`, `Server/Services/Spawning/InitSpawningSystemService.cs:82`).

**Risco pequeno:** `MapSpecificAdjustments` (`Server/Services/Spawning/InitSpawningSystemService.cs:175`) é lido sem conferir a chave. Um mapa novo na lista do SPT, e fora da configuração, derruba a carga do serviço.

`BotHostilityAdjustmentService` (`Server/Services/Spawning/BotHostilityAdjustmentService.cs:15`) grava as regras: PMC é inimigo de PMC e de scav, em todos os mapas (`AdjustPMCBotHostilityChances`, `Server/Services/Spawning/BotHostilityAdjustmentService.cs:75`). Scav passa a ter PMC como inimigo (`AdjustScavEnemyBotType`, `Server/Services/Spawning/BotHostilityAdjustmentService.cs:188`). As outras chances caem a zero (`EnemyChance`, `Server/Services/Spawning/BotHostilityAdjustmentService.cs:114`), para o mod decidir no nascimento a relação com chefes.

**Junta com o Q07:** a regra geral é "PMC ataca PMC", e o cliente abre a exceção para o próprio grupo. Sem a exceção, um bot separado pode virar alvo dos ex-colegas.

## 6. Cérebro do PMC e scav de jogador — `UpdatePMCAndPScavBrainTypesService`, `GenerateBotWavePatch` e `ServiceRepository`

**PMC com cérebro sorteado.** No SPT, o PMC pode nascer com o cérebro de outros tipos de bot. `UpdatePMCAndPScavBrainTypesService` (`Server/Services/UpdatePMCAndPScavBrainTypesService.cs:11`) tira da lista os que atrapalham (`RemoveBlacklistedPMCBrains`, `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:59`):

`bossKilla`, `bossTagilla`, `exUsec`, `followerGluharAssault`, `followerGluharProtect`, `crazyAssaultEvent` e `bossKnight`.

**Para o Cortex:** quem usa cérebro como sinal de "que tipo de bot é" erra. A identidade do bot precisa vir do papel dele, e o registro de camadas precisa cobrir todo cérebro que um PMC pode receber (S1-C1). Se o Cortex não for usar o cérebro do jogo, o problema diminui. Vale conferir na arquitetura.

**Scav de jogador.** O cliente marca o pedido (`GeneratePScav`, `Client/Patches/ServerRequestPatch.cs:59`), e `GenerateBotWavePatch` (`Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:15`) transforma o scav gerado: dá nome de jogador e uma versão de jogo sorteada (`ConvertToPScav`, `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:118`). A forma é boa: um pedido com uma marca, sem rota nova.

`ServiceRepository` (`Server/Patches/Internal/ServiceRepository.cs:5`) guarda serviços para os patches, que não recebem injeção.

## 7. Sem uso

`ProfileUtil` (`Server/Utils/ProfileUtil.cs:12`), `TranslationService` (`Server/Services/TranslationService.cs:11`), `ObjectCache` (`Server/Utils/Internal/ObjectCache.cs:3`), `CloningHelpers` (`Server/Helpers/CloningHelpers.cs:5`), `AbstractDynamicRouter` (`Server/Routers/Internal/AbstractDynamicRouter.cs:7`) e vários métodos de `DatabaseHelpers` (`Server/Helpers/DatabaseHelpers.cs:9`) não são usados. Parecem sobra de outro projeto do autor, mas isso é palpite.

## 8. O Cortex precisa de parte no servidor?

Pelo que vimos até aqui, pouco, e por motivos diferentes dos do QuestingBots:

| Necessidade | Precisa de servidor? |
|---|---|
| Hostilidade, ondas e limites de bots | Não: é de quem spawna (DynamicSpawn) |
| Conferir instalação e conflitos de mods | Sim, e é o melhor lugar |
| Configuração única em coop | Provável: host e convidado leem o mesmo |
| Preço em headless (OO9) | A conferir: o ORBIT já resolveu pelo servidor |

Decidir depois do bloco do servidor SPT.

## 9. FIKA

Servidor é único, então não há diferença entre host e convidado. Todo cliente pede a mesma configuração.

## 10. Diferenças dos forks

O `modded` é igual ao `original` nos 40 arquivos.

## 11. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| Q8-C1 | Conferir a instalação ao carregar e desligar com aviso. | **Aproveitar a lógica**. |
| Q8-C2 | Detectar mods em conflito e recuar só na parte afetada. | **Aproveitar a lógica**: SAIN, ORBIT, LootingBots e QuestingBots. |
| Q8-C3 | Configuração no servidor, lida pelo cliente. | **Aproveitar a lógica**, se o Cortex tiver parte no servidor. |
| Q8-C4 | Campo que falta recebe o padrão. | **Aproveitar a lógica**. |
| Q8-C5 | Ordem de carga por prioridade. | **Aproveitar a lógica**. |
| Q8-C6 | Marca no pedido, sem rota nova. | Levar ao bloco 6a. |
| Q8-C7 | Hostilidade gravada no banco, com exceção no cliente. | Levar ao bloco 6a: de quem spawna. |
| Q8-C8 | PMC com cérebro de outro tipo, e lista de exclusão. | Identidade do bot vem do papel, não do cérebro (S1-C1). |
| Q8-C9 | Chave de configuração lida sem conferir. | Evitar. |
| Q8-C10 | Peças sem uso no mod. | Evitar: nada de código morto. |
| Q8-C11 | Cortex precisa de pouca coisa no servidor. | Decidir depois do bloco do servidor SPT. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `class`

`RouterHelpers` · `TypeHelpers` · `AbstractTypedDynamicRouter` · `AbstractTypedStaticRouter` · `HTTPResponseRepository` · `RouteInfo` · `TypedRouteInfo` · `LoggingUtil`

### `interface`

`IRouteHandler` · `IRouteInfo`

### `struct`

`RequestData`

### `GenerateBotWavePatch`

`typeof(BotGenerator).GetMethod(methodName, BindingFlags.Instance \| BindingFlags.NonPublic)` · `typeof(BotController).GetMethod("GenerateBotWave", BindingFlags.Instance \| BindingFlags.NonPublic)!` · `_setRandomisedGameVersionAndCategoryMethod` · `GetSetRandomisedGameVersionAndCategoryMethod` · `GetTargetMethod` · `PatchPostfix` · `ConvertAllToPScav` · `CanConvertToPScav` · `SetRandomisedGameVersionAndCategory`

### `CloningHelpers`

`Clone`

### `ConfigHelpers`

`IsDataContractType` · `_serializerSettings` · `Serialize` · `BuildMapOfPresentJsonFields` · `GetDefaultValue`

### `DatabaseHelpers`

`PMCRoles` · `PMCRoleNames` · `NormalScavRoles` · `NormalScavRoleNames` · `GetAndVerifyLocation` · `EnumerateLocations` · `EnumerateLocationIDs` · `IsFence` · `NotIncludingFence` · `HasOffers` · `WithOffers` · `Contains`

### `RouterHelpers`

`SerializeToValueTask`

### `TypeHelpers`

`CanArgumentsCanBeUsedToCreateType` · `CanArgumentsCanBeUsedToCreate` · `CanArgumentTypesCanBeUsed`

### `ModMetadata`

`ModGuid` · `Name` · `Author` · `Contributors` · `Version` · `SptVersion` · `Incompatibilities` · `ModDependencies` · `Url` · `IsBundleMod` · `RelativePathToSptInstall`

### `ServiceRepository`

`serviceRepository` · `serviceRepositoryLock` · `GetService`

### `QuestingBots_Server`

`LOAD_ORDER_OFFSET` · `_loggingUtil` · `_configUtil` · `_modIntegrityTestingUtil` · `OnLoad`

### `ConfigRouter`

`_routeNames` · `ShouldCreateRoutes` · `HandleRoute`

### `EFTQuestSettingsRouter`

`_routeNames` · `HandleRoute`

### `AbstractTypedDynamicRouter`

`Logger` · `JsonUtil` · `AbstractTypedDynamicRouter` · `ShouldCreateRoutes` · `ShouldHandleRoutes` · `HandleRoute`

### `AbstractTypedStaticRouter`

`Logger` · `JsonUtil` · `AbstractTypedStaticRouter` · `ShouldCreateRoutes` · `ShouldHandleRoutes` · `HandleRoute`

### `HTTPResponseRepository`

`NullResponseText` · `_httpResponseUtil` · `NullResponse` · `HTTPResponseRepository` · `CreateReponses`

### `IRouteHandler`

`ShouldCreateRoutes` · `ShouldHandleRoutes` · `HandleRoute`

### `IRouteInfo`

`Name` · `Handler` · `Path` · `Action`

### `RequestData`

`RequestData` · `Url` · `Info` · `SessionId` · `Output`

### `RouteInfo`

`RouteInfo`

### `RouteManager`

`_allRegisteredRoutes` · `RegisterRoutes` · `RegisterRoute` · `GetRoutes` · `GetRoute`

### `TypedRouteInfo`

`Name` · `Handler` · `TypedRouteInfo` · `_path` · `_action` · `CreateRouteAction` · `HandleRoute`

### `QuestTemplatesRouter`

`_routeNames` · `_jsonUtil` · `_questHelper` · `HandleRoute`

### `ScavRaidSettingsRouter`

`_routeNames` · `_locationConfig` · `HandleRoute`

### `USECChanceRouter`

`_routeNames` · `_pmcConfig` · `HandleRoute`

### `ZoneAndItemPositionsRouter`

`_routeNames` · `HandleRoute`

### `AutoDisableSpawningSystemService`

`_logger` · `_config` · `_loadedMods` · `OnLoadIfModIsEnabled` · `DisableSpawningSystemIfAnotherSpawningModIsLoaded`

### `AbstractService`

`Logger` · `Config` · `_modDisabledMessageLogged` · `OnLoad` · `OnLoadIfModIsEnabled` · `LogModDisabledMessage`

### `BotHostilityAdjustmentService`

`_logger` · `_config` · `_databaseService` · `_pmcConfig` · `OnLoadIfModIsEnabled` · `AdjustAllBotHostilityChances` · `AdjustAllBotHostilityChancesForLocation` · `AddMissingPMCRolesToChancedEnemies` · `AdjustSptPmcHostilityChances` · `AdjustScavEnemyBotTypes`

### `InitSpawningSystemService`

`_logger` · `_config` · `_pmcConfig` · `_botConfig` · `_locationConfig` · `_databaseService` · `OnLoadIfModIsEnabled` · `EnablePlayerScavGeneration` · `ShouldDisablePlayerScavConversionChance` · `RemovePvEPMCWavesFromLocation`

### `TranslationService`

`_serverLocalisationService` · `_cachedTranslations` · `OnLoadIfModIsEnabled` · `GetLocalisedValue` · `GetLocalisedTraderName` · `GetLocalisedItemName`

### `UpdatePMCAndPScavBrainTypesService`

`_pmcConfig` · `_botConfig` · `OnLoadIfModIsEnabled` · `UpdatePlayerScavBrainConversionChances` · `RemoveBlacklistedPlayerScavBrains`

### `ConfigUtil`

`FILENAME_CONFIG` · `FILENAME_EFT_QUEST_SETTINGS` · `FILENAME_ZONE_AND_ITEM_QUEST_POSITIONS` · `ConfigFileDirectory` · `_modHelper` · `_serverModDirectory` · `_currentConfig` · `_eftQuestSettings` · `_zoneAndItemQuestPositions` · `GetServerModDirectory` · `GetObject`

### `ObjectCache`

`cachedValue` · `CacheValue` · `CacheValueAndThrowIfNull`

`GetValue` · `GetValueAndThrowIfNull` · `Clone`

### `LoggingUtil`

`Debug` · `Info` · `Warning` · `Error` · `GetLogPrefix`

### `ModIntegrityTestingUtil`

`tests` · `_loggingUtil` · `AllTestsPassed` · `AnyTestFailed` · `AddTest` · `CreateTestInstance` · `RunAllTests` · `RunAllTestsAndVerifyAllPassed` · `LogAllFailureMessages` · `GetAllFailureMessages`

### `ArrayIsValidTest`

`Result` · `FailureMessage` · `_array` · `_leftColumnMustBeInts`

### `ClientLibraryExistsTest`

`RELATIVE_PATH_TO_CLIENT_MOD` · `Result` · `FailureMessage` · `_configUtil` · `CheckIfClientModFileExists`

### `IModIntegrityTest`

`Result` · `FailureMessage`

### `ProfileUtil`

`_databaseService` · `_profileHelper` · `_timeUtil` · `_fenceService` · `GetPmcProfile` · `GetScavProfile` · `GetBaseScavCooldownTime` · `GetMaxScavCooldownTime` · `GetTotalScavCooldownTimeModifier` · `GetScavCooldownTimeRemaining`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `AbstractTypedDynamicRouter`

`Config`

### `AbstractTypedStaticRouter`

`Config`
