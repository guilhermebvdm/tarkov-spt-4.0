---
title: QuestingBots — Q01 — Entrada, configuração e ciclo de vida
mod: QuestingBots 0.11.0
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (formato profundo)
---

# QuestingBots — Q01 — Entrada, configuração e ciclo de vida

> Fonte: `mods/SPTQuestingBots/original` (caminhos relativos a essa pasta). Lista: [`Q01-lista-arquivos.txt`](Q01-lista-arquivos.txt). Inventário: [`Q01-inventario-membros.md`](Q01-inventario-membros.md) (68 arquivos, 4116 linhas).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **O mod depende do servidor para existir.** O cliente pede a configuração ao mod de servidor ao abrir o jogo. Sem resposta, ele avisa o erro e não carrega.
- **Convive com o SAIN sem exigir o SAIN.** Ele detecta o SAIN e muda a prioridade das camadas. O ORBIT, ao contrário, nem abre sem ele.
- **Limite de tempo por frame.** Tarefa pesada é fatiada: passou de 5 ms, continua no frame seguinte. É a melhor ideia do bloco para o Cortex.
- **Cuida do pool do jogo.** Ao devolver o objeto do bot, ele remove os próprios componentes. O ORBIT não faz isso, e essa diferença rendeu uma errata importante no [O05 §7](../ORBIT/O05-estrategia-extracao.md).
- **Estado da raid mora no `GameWorld`,** e morre com ela. Bem mais seguro que estado estático.
- **A configuração conta o desenho do mod:** bot precisa estar saudável para fazer quest, tem chance de ter chave, e extrai depois de um número de quests.
- **Defeitos pequenos:** uma função de busca com lógica frouxa, um erro que pode quebrar a limpeza da raid e duas opções sem efeito.

## 2. Respostas às perguntas do bloco

1. **Como o mod entra no jogo, e o que exige ou recusa?** §3.
2. **O que a configuração revela sobre o desenho?** §5.
3. **Como limpa o estado no fim da raid?** §6.

## 3. Entrada — `QuestingBotsPlugin`, `TarkovInitPatch`, `MenuShowPatch`, `GameCompatibilityCheckHelper`, `SemanticVersionHelpers` e `SemanticVersionRange`

`QuestingBotsPlugin` (`Client/QuestingBotsPlugin.cs:24`) recusa carregar com ORBIT, Phobos, AI Limit e AI Disabler, e exige BigBrain e Waypoints. O SAIN não é exigido.

`Awake` (`Client/QuestingBotsPlugin.cs:26`) busca a configuração. Se falhar, registra um erro de dependência, que o SPT mostra ao jogador em vez de falhar calado. `EnableMod` (`Client/QuestingBotsPlugin.cs:47`) liga os patches em grupos: comuns, Lighthouse, Labirinto, spawn e depuração. Cada grupo depende de sua opção, e o spawn pode ser desligado inteiro (`EnableSpawningPatches`, `Client/QuestingBotsPlugin.cs:125`).

⚠️ Os patches são ligados um a um, sem proteção. Se um alvo sumir numa versão nova, o erro interrompe o `Awake`. O ORBIT isola cada patch (O1-C6).

`TarkovInitPatch` (`Client/Patches/TarkovInitPatch.cs:20`) roda ao iniciar o jogo: confere a versão do SPT (`checkSPTVersion`, `Client/Patches/TarkovInitPatch.cs:39`), detecta outros mods e registra as camadas (`addQuestingBotsBrainLayers`, `Client/Patches/TarkovInitPatch.cs:56`). A prioridade muda com o SAIN instalado: quest 18 com ele, 21 sem ele.

`MenuShowPatch` (`Client/Patches/MenuShowPatch.cs:15`) avisa que Nvidia Reflex alonga o carregamento (`IsNvidiaReflexEnabled`, `Client/Helpers/GameCompatibilityCheckHelper.cs:81`).

**Lógica a aproveitar:** erro visível para o jogador, conferência de versão e detecção do que está instalado.

## 4. Configuração e acesso ao jogo — `ConfigUtil`, `ModConfig`, `EftAccessToolsUtil`, `TarkovTypeHelpers`, `AccessToolsLazyLoadField`, `LoggingUtil` e `ServerRequestPatch`

**Fonte única.** `ConfigUtil` (`Client/Utils/ConfigUtil.cs:18`) busca o `config.json` no servidor. `GetJson` (`Client/Utils/ConfigUtil.cs:200`) tenta 5 vezes, porque "pedidos ao servidor às vezes falham". Cliente e servidor leem os mesmos dados, e não há duas cópias para divergir.

⚠️ Se o pedido devolver nulo sem exceção, `lastException` (`Client/Utils/ConfigUtil.cs:229`) também é nulo e o erro vira outro erro.

**Tipos ofuscados por busca.** `findTargetType_Internal` (`Client/Helpers/TarkovTypeHelpers.cs:101`) acha o tipo pelo nome do método ou campo, e exige exatamente um resultado. Isso sobrevive à renumeração do jogo. `AccessToolsLazyLoadField` (`Client/Models/AccessToolsLazyLoadField.cs:9`) guarda o acesso ao campo depois da primeira leitura, com valor padrão.

⚠️ **Lógica frouxa.** `HasAllParameterTypes` (`Client/Helpers/TarkovTypeHelpers.cs:66`) deveria exigir todos os tipos, mas basta um parâmetro estar na lista. Ela usa `argumentTypes` (`Client/Helpers/TarkovTypeHelpers.cs:72`) onde deveria usar o item do laço. Vários patches usam essa função para achar alvos: funciona enquanto não houver outro método parecido.

**Pedido de bots.** `ServerRequestPatch` (`Client/Patches/ServerRequestPatch.cs:17`) intercepta o pedido de geração (`botGenerationEndpoint`, `Client/Patches/ServerRequestPatch.cs:19`) e acrescenta um campo: "gerar scav de jogador". Detalhes no Q07.

`LoggingUtil` (`Client/Utils/LoggingUtil.cs:9`) escreve no log e no console do servidor, e grava arquivos próprios.

**Lógica a aproveitar:** busca de tipo por membro, com exigência de resultado único. Serve para a migração 4.1.

## 5. O que a configuração revela — `QuestingBotsPluginConfig`, `ModConfig` e as classes de `Shared/Configuration`

O `config.json` tem 416 linhas, e o F12 só 42 opções (`BuildConfigOptions`, `Client/QuestingBotsPluginConfig.cs:118`). Valores de fábrica que mostram o desenho:

| Assunto | Valor | O que significa |
|---|---|---|
| Quem faz quest | PMC e scav de jogador | Scav comum e chefe ficam de fora |
| Estado do bot | Vida acima de 50, fome e sede acima de 20 | Bot ferido não sai em missão |
| Depois do combate | 5 a 20 s com SAIN | Tempo de busca antes de voltar à quest |
| Audição | Passo a 20 m, tiro a 50 m | Bot desconfiado para de seguir a quest |
| Chave | 25% padrão, 50% em quest real | **Chance de ter a chave** |
| Porta | Só PMC destranca | Igual ao ORBIT neste ponto |
| Preso | 2 m em 20 s, com pulo e escalada | Até aqui, sem teleporte |
| Extração | 3 a 8 quests, ou faltando 300 s | Usa o SAIN para extrair |
| Quest escolhida | Distância, desejo e sorte | Pesa também a direção da saída, por mapa |
| Quests geradas | Correr do spawn, vagar, caçar chefe, airdrop | Objetivos que não são quests reais |

**A chance de ter chave** é a sua ideia do container seguro, já pronta. Vejo como funciona no Q05.

**Limitador de IA.** `SleepingEnabled` (`Client/QuestingBotsPluginConfig.cs:151`) vem desligado de fábrica: bot longe de humanos "dorme" para poupar CPU. Vejo no Q02.

⚠️ **Opções sem efeito.** `MaxTimeToStartLooting` (`Shared/Configuration/BreakForLootingConfig.cs:26`) e `BotPathingUpdateInterval` (`Shared/Configuration/QuestingConfig.cs:17`) não têm leitor no código, por busca de nome. Das 222 opções, são só essas duas: disciplina boa.

⚠️ O `debug.enabled` vem ligado no `config.json`, o que grava arquivos de log a cada raid. Vejo isso no Q04.

## 6. Ciclo de vida e tempo por frame — `BotsControllerInitPatch`, `BotsControllerStopPatch`, `ReturnToPoolPatch`, `MethodWithTimeLimit`, `EnumeratorWithTimeLimit` e `EnumeratorCollection`

**Início.** `BotsControllerInitPatch` (`Client/Patches/BotsControllerInitPatch.cs:14`) cria `LocationData` (`Client/Patches/BotsControllerInitPatch.cs:30`) no `GameWorld`. Tudo que é da raid fica nesse objeto e morre com ele.

**Fim.** `BotsControllerStopPatch` (`Client/Patches/BotsControllerStopPatch.cs:15`) desliga depuração e geradores, grava logs e limpa as listas.

⚠️ **Limpeza frágil.** `HaveQuestsBeenBuilt` (`Client/Patches/BotsControllerStopPatch.cs:43`) é lido no componente de quests, que só existe com quest ligada. Com quest desligada, dá erro antes das limpezas seguintes, e não há `try` em volta.

**Pool.** `ReturnToPoolPatch` (`Client/Patches/ReturnToPoolPatch.cs:9`) destrói os componentes do mod quando o objeto do bot volta ao pool. O jogo só limpa o que ele mesmo registrou (`RegisteredComponentsToClean`, `AssetPoolObject.cs:257`), e o objeto é reaproveitado no bot seguinte. Sem esse cuidado, o bot novo herda dados do antigo, e é isso que acontece no ORBIT.

**Tempo por frame.** `MethodWithTimeLimit` (`Client/CoroutineExtensions/MethodWithTimeLimit.cs:13`) e `EnumeratorWithTimeLimit` (`Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:12`) percorrem listas em corrotina. Depois de cada item, `maxTimePerIteration` (`Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:142`) decide se passa ao frame seguinte. O limite é `MaxCalcTimePerFrame` (`Shared/Configuration/ModConfig.cs:20`), 5 ms. Um erro num item não para os outros, e o tempo gasto fica registrado no log.

**Lógica a aproveitar:** orçamento em milissegundos, medido, e não "N itens por frame". Combina com o agendador do Cortex.

## 7. Diferenças dos forks

O `modded` é igual ao `original`.

## 8. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| Q1-C1 | Fatiar trabalho por milissegundos por frame. | **Aproveitar a lógica** no agendador (S2-C2). |
| Q1-C2 | Conviver com outro mod detectando, sem exigir. | **Aproveitar a lógica** para os mods que ficarem ao lado do Cortex. |
| Q1-C3 | Estado da raid preso ao `GameWorld`. | **Aproveitar a lógica**: reforça OO8. |
| Q1-C4 | Remover componentes ao voltar ao pool. | **Aproveitar a lógica**: obrigatório para o Cortex (OO10). |
| Q1-C5 | Tipo ofuscado achado por membro, com resultado único. | **Aproveitar a lógica** (migração 4.1). |
| Q1-C6 | Erro de carga visível ao jogador, com conferência de versão. | **Aproveitar a lógica**. |
| Q1-C7 | Configuração única, vinda do servidor. | Decidir se o Cortex precisa de servidor. |
| Q1-C8 | Limpeza da raid sem proteção contra erro. | Cada passo da limpeza roda mesmo se o anterior falhar. |
| Q1-C9 | Patches ligados sem isolar falha. | Isolar, como o ORBIT (O1-C6). |
| Q1-C10 | Bot precisa estar apto para sair em missão. | **Aproveitar a lógica**: vida, fome, sede e peso entram na decisão. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `class`

`ConfigurationManagerAttributes` · `LoggingHelpers` · `RecodableComponentHelpers` · `UnityHelpers` · `JSONObject` · `WaveInfoWithPScavFlag` · `AdjustPScavChanceConfig` · `BotCapAdjustmentsConfig` · `BotPathingConfig` · `BotQuestingRequirementsConfig` · `BotQuestsConfig` · `BotSearchDistanceConfig` · `BotSpawnTypeConfig` · `BotSpawnsConfig` · `BotTypeConfig` · `BotTypeValueConfig` · `BrainLayerPrioritiesConfig` · `BrainLayerPrioritiesOptionsConfig` · `DebugConfig` · `DistanceAngleConfig` · `EftNewSpawnSystemAdjustmentsConfig` · `ExtractionRequirementsConfig` · `HearingSensorConfig` · `LabyrinthQuestsConfig` · `LightkeeperIslandQuestsConfig` · `LimitInitialBossSpawnsConfig` · `MaxFollowerDistanceConfig` · `MinMaxConfig` · `PMCHostilityAdjustmentsConfig` · `PlayerScavBrainConversionChancesOverridesConfig` · `QuestGenerationConfig` · `QuestSettingsConfig` · `ScavRaidSettingsConfig` · `SearchTimeAfterCombatConfig` · `ServerErrorResponse` · `ServerResponse` · `TypedServerResponse` · `SprintingLimitationsConfig` · `StuckBotDetectionConfig` · `StuckBotRemediesConfig` · `UnlockingDoorsConfig` · `ZoneAndItemPositionInfoConfig` · `SharedConfigHelpers` · `SharedMathHelpers` · `SharedRouterHelpers` · `SerializableVector3`

### `enum`

`TarkovMaps` · `BotTypeException` · `QuestingBotType` · `BotPathOverlayType`

### `BotsControllerInitPatch`

`typeof(BotsController).GetMethod(nameof(BotsController.Init), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPostfix`

### `BotsControllerStopPatch`

`typeof(BotsController).GetMethod(nameof(BotsController.StopGettingInfo), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPostfix`

### `MenuShowPatch`

`typeof(MenuScreen).GetMethods().First(m => m.Name == nameof(MenuScreen.Show))` · `_displayedReflexWarning` · `GetTargetMethod` · `PatchPostfix` · `shouldShowNvidiaReflexWarning` · `showNvidiaReflexWarning`

### `ReturnToPoolPatch`

`typeof(AssetPoolObject).GetMethod(nameof(AssetPoolObject.ReturnToPool), new Type[] { typeof(GameObject), typeof(bool) })` · `GetTargetMethod` · `PatchPrefix`

### `ServerRequestPatch`

`.GetMethod(methodName, BindingFlags.Public \| BindingFlags.Static)` · `GetTargetMethod` · `PatchPrefix` · `AddPScavFlagsToWaves`

### `TarkovInitPatch`

`typeof(TarkovApplication).GetMethod(nameof(TarkovApplication.Init), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPostfix`

### `QuestingBotsPluginConfig`

`QuestingEnabled = Config.Bind("Main", "Enable Questing",` · `ShowSpawnDebugMessages = Config.Bind("Main", "Show Debug Messages for Spawning",` · `ShowHostilityDebugMessages = Config.Bind("Main", "Show Debug Messages for Bot Hostilities",` · `SprintingEnabled = Config.Bind("Main", "Allow Bots to Sprint while Questing",` · `MinSprintingDistance = Config.Bind("Main", "Sprinting Distance Limit from Objectives (m)",` · `ScavLimitsEnabled = Config.Bind("Scav Spawn Restrictions", "Enable Scav Spawn Restrictions",` · `ScavSpawningExclusionRadiusMapFraction = Config.Bind("Scav Spawn Restrictions", "Map Fraction for Scav Spawning Exclusion Radius",` · `ScavSpawnRateLimit = Config.Bind("Scav Spawn Restrictions", "Permitted Scav Spawn Rate",` · `ScavSpawnLimitThreshold = Config.Bind("Scav Spawn Restrictions", "Threshold for Scav Spawn Rate Limit",` · `ScavMaxAliveLimit = Config.Bind("Scav Spawn Restrictions", "Max Alive Scavs",` · `SleepingEnabled = Config.Bind("AI Limiter", "Enable AI Limiting",` · `SleepingEnabledForQuestingBots = Config.Bind("AI Limiter", "Enable AI Limiting for Bots That Are Questing",` · `MapsToAllowSleepingForQuestingBots = Config.Bind("AI Limiter", "Maps to Allow AI Limiting for Bots That Are Questing",` · `SleeplessBotTypes = Config.Bind("AI Limiter", "Bot Types that Cannot be Disabled",` · `MinBotsToEnableSleeping = Config.Bind("AI Limiter", "Min Bots to Enable AI Limiting",` · `SleepingMinDistanceToQuestingBots = Config.Bind("AI Limiter", "Distance from Bots That Are Questing (m)",` · `SleepingMinDistanceToHumansGlobal = Config.Bind("AI Limiter", "Distance from Human Players (m)",` · `SleepingMinDistanceToHumansCustoms = Config.Bind("AI Limiter", "Distance from Human Players on Customs (m)",` · `SleepingMinDistanceToHumansFactory = Config.Bind("AI Limiter", "Distance from Human Players on Factory (m)",` · `SleepingMinDistanceToHumansInterchange = Config.Bind("AI Limiter", "Distance from Human Players on Interchange (m)",` · `SleepingMinDistanceToHumansLabs = Config.Bind("AI Limiter", "Distance from Human Players on Labs (m)",` · `SleepingMinDistanceToHumansLighthouse = Config.Bind("AI Limiter", "Distance from Human Players on Lighthouse (m)",` · `SleepingMinDistanceToHumansReserve = Config.Bind("AI Limiter", "Distance from Human Players on Reserve (m)",` · `SleepingMinDistanceToHumansShoreline = Config.Bind("AI Limiter", "Distance from Human Players on Shoreline (m)",` · `SleepingMinDistanceToHumansStreets = Config.Bind("AI Limiter", "Distance from Human Players on Streets (m)",` · `SleepingMinDistanceToHumansWoods = Config.Bind("AI Limiter", "Distance from Human Players on Woods (m)",` · `SleepingMinDistanceToHumansGroundZero = Config.Bind("AI Limiter", "Distance from Human Players on GroundZero (m)",` · `SleepingMinDistanceToHumansLabyrinth = Config.Bind("AI Limiter", "Distance from Human Players on Labyrinth (m)",` · `ShowBotInfoOverlays = Config.Bind("Debug", "Show Bot Info Overlays",` · `ShowBotPathOverlays = Config.Bind("Debug", "Show Bot Path Overlays",` · `ShowBotPathVisualizations = Config.Bind("Debug", "Show Bot Path Visualizations",` · `BotPathOverlayTypes = Config.Bind("Debug", "Bot Path Overlay Types",` · `ShowQuestInfoOverlays = Config.Bind("Debug", "Show Quest Info Overlays",` · `ShowQuestInfoForSpawnSearchQuests = Config.Bind("Debug", "Show Quest Info for Spawn-Search Quests",` · `QuestOverlayMaxDistance = Config.Bind("Debug", "Max Distance (m) to Show Quest Info",` · `QuestOverlayFontSize = Config.Bind("Debug", "Font Size for Quest Info",` · `BotFilter = Config.Bind("Debug", "Bot Filter",` · `EnableBenchmarking = Config.Bind("Debug", "Enable Performance Benchmarking",` · `CreateQuestLocations = Config.Bind("Custom Quest Locations", "Enable Quest Location Saving",` · `ShowCurrentLocation = Config.Bind("Custom Quest Locations", "Display Current Location",` · `QuestLocationName = Config.Bind("Custom Quest Locations", "Quest Location Name",` · `StoreQuestLocationKey = Config.Bind("Custom Quest Locations", "Store New Quest Location",` · `TarkovMapIDToEnum` · `ExceptionFlagForWildSpawnType` · `QuestingEnabled` · `ShowSpawnDebugMessages` · `ShowHostilityDebugMessages` · `SprintingEnabled` · `MinSprintingDistance` · `ScavLimitsEnabled` · `ScavSpawningExclusionRadiusMapFraction` · `ScavSpawnRateLimit` · `ScavSpawnLimitThreshold` · `ScavMaxAliveLimit` · `SleepingEnabledForQuestingBots` · `SleepingMinDistanceToHumansGlobal` · `SleepingMinDistanceToHumansCustoms` · `SleepingMinDistanceToHumansFactory` · `SleepingMinDistanceToHumansInterchange` · `SleepingMinDistanceToHumansLabs` · `SleepingMinDistanceToHumansLighthouse` · `SleepingMinDistanceToHumansReserve` · `SleepingMinDistanceToHumansShoreline` · `SleepingMinDistanceToHumansStreets` · `SleepingMinDistanceToHumansWoods` · `SleepingMinDistanceToHumansGroundZero` · `SleepingMinDistanceToHumansLabyrinth` · `SleepingMinDistanceToQuestingBots` · `MapsToAllowSleepingForQuestingBots` · `SleeplessBotTypes` · `MinBotsToEnableSleeping` · `ShowBotInfoOverlays` · `ShowBotPathOverlays` · `ShowBotPathVisualizations` · `BotPathOverlayTypes` · `ShowQuestInfoOverlays` · `ShowQuestInfoForSpawnSearchQuests` · `QuestOverlayFontSize` · `QuestOverlayMaxDistance` · `BotFilter` · `EnableBenchmarking` · `CreateQuestLocations` · `ShowCurrentLocation` · `QuestLocationName` · `StoreQuestLocationKey` · `indexMapIDs` · `indexWildSpawnTypeExceptions` · `addBrainsToExceptions`

### `ConfigurationManagerAttributes`

`ShowRangeAsPercent` · `CustomDrawer` · `CustomHotkeyDrawer` · `CustomHotkeyDrawerFunc` · `Browsable` · `Category` · `DefaultValue` · `HideDefaultButton` · `HideSettingName` · `Description` · `DispName` · `Order` · `ReadOnly` · `IsAdvanced` · `ObjToStr` · `StrToObj`

### `EnumeratorWithTimeLimit`

`Reset` · `Run` · `Repeat` · `WaitForCondition` · `Run_Internal` · `Repeat_Internal` · `Run_Internal_Init` · `Run_Internal_End` · `Abort`

### `MethodWithTimeLimit`

`MethodName` · `IsRunning` · `IsCompleted` · `cycleTimes` · `cycleTimer` · `jobTimer` · `stopRequested` · `hadToWait` · `SetMethodName` · `WaitForNextFrame` · `FinishedWaitingForFrames` · `AbortWaitingForFrames` · `messageTextPrefix` · `messageTextSuffix`

### `GameCompatibilityCheckHelper`

`sptCommonAssemblyName` · `GetSPTVersionString` · `IsSPTWithinVersionRange` · `IsCompatible`

### `LoggingHelpers`

`GetText` · `GetFullName` · `Abbreviate`

### `RecodableComponentHelpers`

`lightkeeperTraderId` · `HasAGreenOrYellowDSP` · `TryReduceLightkeeperStanding`

### `SemanticVersionHelpers`

`ParseRange` · `TokenizeRange` · `NextRevision` · `NextBuild` · `NextMinor` · `NextMajor` · `Min` · `Max`

### `TarkovTypeHelpers`

`FindTargetTypeByMethod` · `FindTargetTypeByField` · `IsUnmapped` · `HasAllParameterTypesInOrder` · `getTypeObjects`

### `UnityHelpers`

`ToUnityVector3` · `ToSerializableVector3`

### `AccessToolsLazyLoadField`

`_fieldName` · `_defaultValue` · `_fieldInfo` · `GetFieldInfo` · `GetValue`

### `EnumeratorCollection`

`modifiedEnumerator` · `originalEnumerator` · `prefixEnumerator` · `suffixEnumerator` · `MoveNext` · `combineEnumerators` · `Dispose` · `Reset`

### `JSONObject`

`DefaultPropertySearchBindingFlags` · `UpdateJSONProperties` · `UpdateJSONProperty`

### `SemanticVersionRange`

`MinVersion` · `MaxVersion` · `Parse` · `ToString`

### `WaveInfoWithPScavFlag`

`GeneratePScav` · `WaveInfoWithPScavFlag`

### `QuestingBotsPlugin`

`EnableCommonPatches` · `EnableLighthousePatches` · `EnableLabyrinthPatches` · `EnableDebugPatches` · `AddBenchmarkingPatches` · `RegisterBotGenerators` · `EnablePlayerScavGenerationPatches` · `ShouldEnablePlayerScavGenerationPatches`

### `ConfigUtil`

`_currentConfig` · `_currentUsecChance` · `_scavRaidSettings` · `_serializerSettings` · `findSerializerSettings` · `GetConfig` · `GetUSECChance` · `GetScavRaidSettings` · `GetAllQuestTemplates` · `GetEFTQuestSettings` · `GetZoneAndItemPositions` · `GetCustomQuests` · `TryDeserializeObject`

### `EftAccessToolsUtil`

`triggerZoneTriggerId` · `handlerTriggerStateTriggerId` · `handlerEffectTriggerId` · `handlerPlaySoundAdvancedPlayTrigger` · `handlerTriggerStateControlledTriggerId` · `handlerEffectEffects` · `botsEventId` · `GetTriggerId` · `GetPlayTriggerId` · `GetControlledTriggerId` · `GetEffects` · `GetBotsEventId`

### `LoggingUtil`

`MOD_RELATIVE_PATH` · `_logger` · `_loggingPath` · `GetLoggingPath` · `LogDebug` · `LogInfo` · `LogWarning` · `LogError` · `LogDebugToServerConsole` · `LogInfoToServerConsole` · `LogWarningToServerConsole` · `LogErrorToServerConsole` · `CreateLogFile` · `AppendQuestLocationToCurrentLogFile`

### `AdjustPScavChanceConfig`

`ChanceVsTimeRemainingFraction` · `AdjustPScavChanceConfig`

### `BotCapAdjustmentsConfig`

`UseEFTBotCaps` · `OnlyDecreaseBotCaps` · `MapSpecificAdjustments` · `BotCapAdjustmentsConfig`

### `BotPathingConfig`

`MaxStartPositionDiscrepancy` · `IncompletePathRetryInterval` · `DisableEFTLocalAvoidance` · `BotPathingConfig`

### `BotQuestingRequirementsConfig`

`ExcludeBotsByLevel` · `RepeatQuestDelay` · `MaxTimePerQuest` · `MinHydration` · `MinEnergy` · `MinHealthHead` · `MinHealthChest` · `MinHealthStomach` · `MinHealthLegs` · `MaxOverweightPercentage` · `SearchTimeAfterCombat` · `HearingSensor` · `MaxFollowerDistance` · `BotQuestingRequirementsConfig`

### `BotQuestsConfig`

`DistanceRandomness` · `DesirabilityRandomness` · `DistanceWeighting` · `DesirabilityWeighting` · `DesirabilityCampingMultiplier` · `DesirabilitySnipingMultiplier` · `DesirabilityActiveQuestMultiplier` · `ExfilDirectionWeighting` · `ExfilDirectionMaxAngle` · `ExfilReachedMinFraction` · `BlacklistedBossHunterBosses` · `AirdropBotInterestTime` · `EliminationQuestSearchTime` · `EFTQuests` · `LightkeeperIslandQuests` · `LabyrinthQuests` · `SpawnRush` · `SpawnPointWander` · `BossHunter` · `AirdropChaser` · `BotQuestsConfig`

### `BotSearchDistanceConfig`

`OjectiveReachedIdeal` · `ObjectiveReachedNavMeshPathError` · `MaxNavMeshPathError` · `BotSearchDistanceConfig`

### `BotSpawnTypeConfig`

`DisabledMaps` · `MinRaidTimeRemaining` · `MinDistanceFromPlayersInitial` · `MinDistanceFromPlayersInitialLabyrinth` · `MinDistanceFromPlayersDuringRaid` · `MinDistanceFromPlayersDuringRaidFactory` · `MinDistanceFromPlayersDuringRaidLabyrinth` · `FractionOfMaxPlayers` · `TimeRandomness` · `FractionOfMaxPlayersVsRaidET` · `BotsPerGroupDistribution` · `BotDifficultyAsOnline` · `BotSpawnTypeConfig`

### `BotSpawnsConfig`

`BlacklistedPMCBotBrains` · `PlayerScavBrainConversionChancesOverrides` · `SpawnRetryTime` · `DelayGameStartUntilBotGenFinishes` · `SpawnInitialBossesFirst` · `EftNewSpawnSystemAdjustments` · `BotCapAdjustments` · `LimitInitialBossSpawns` · `MaxAliveBots` · `PMCHostilityAdjustments` · `PMCs` · `PScavs` · `BotSpawnsConfig`

### `BotTypeConfig`

`PScav` · `Boss` · `BotTypeConfig`

### `BotTypeValueConfig`

`PScav` · `Boss` · `BotTypeValueConfig`

### `BrainLayerPrioritiesConfig`

`Following` · `Regrouping` · `BrainLayerPrioritiesConfig`

### `BrainLayerPrioritiesOptionsConfig`

`WithSAIN` · `WithoutSAIN` · `BrainLayerPrioritiesOptionsConfig`

### `BreakForLootingConfig`

`MinTimeBetweenLootingChecks` · `MinTimeBetweenFollowerLootingChecks` · `MinTimeBetweenLootingEvents` · `MaxLootScanTime` · `MaxDistanceFromBoss`

### `DebugConfig`

`AlwaysSpawnPMCs` · `AlwaysSpawnPScavs` · `ShowZoneOutlines` · `ShowFailedPaths` · `ShowDoorInteractionTestPoints` · `AllowZeroDistanceSleeping` · `DebugConfig`

### `DistanceAngleConfig`

`Distance` · `Angle` · `DistanceAngleConfig`

### `EftNewSpawnSystemAdjustmentsConfig`

`NonWaveRetryDelayAfterBlocked` · `ScavSpawnRateTimeWindow` · `EftNewSpawnSystemAdjustmentsConfig`

### `ExtractionRequirementsConfig`

`UseSAINForExtracting` · `MinAliveTime` · `MustExtractTimeRemaining` · `TotalQuests` · `EFTQuests` · `ExtractionRequirementsConfig`

### `HearingSensorConfig`

`MinCorrectedSoundPower` · `MaxDistanceFootsteps` · `MaxDistanceGunfire` · `MaxDistanceGunfireSuppressed` · `LoudnessMultiplierFootsteps` · `LoudnessMultiplierHeadset` · `LoudnessMultiplierHelmetLowDeaf` · `LoudnessMultiplierHelmetHighDeaf` · `SuspiciousTime` · `MaxSuspiciousTime` · `SuspicionCooldownTime` · `HearingSensorConfig`

### `LabyrinthQuestsConfig`

`MaxColliderMagnitudeToBlockNavmesh` · `PMCBotsTriggerAlarms` · `BlockNavmeshForStartingChamberTraps` · `BlockNavmeshForIntoxicationTraps` · `LabyrinthQuestsConfig`

### `LightkeeperIslandQuestsConfig`

`LightkeeperIslandQuestsConfig`

### `LimitInitialBossSpawnsConfig`

`DisableRogueDelay` · `MaxInitialBosses` · `MaxInitialRogues` · `LimitInitialBossSpawnsConfig`

### `MaxFollowerDistanceConfig`

`MaxWaitTime` · `MinRegroupTime` · `RegroupPauseTime` · `TargetPositionVariationAllowed` · `TargetRangeQuesting` · `TargetRangeCombat` · `Nearest` · `Furthest` · `MaxFollowerDistanceConfig`

### `MinMaxConfig`

`Min` · `MinMaxConfig`

### `ModConfig`

`Debug` · `MaxCalcTimePerFrame` · `ChanceOfBeingHostileTowardBosses` · `BotSpawns` · `AdjustPScavChance`

### `PMCHostilityAdjustmentsConfig`

`PMCsAlwaysHostileAgainstPMCs` · `PMCsAlwaysHostileAgainstScavs` · `GlobalScavEnemyChance` · `PMCEnemyRoles` · `PMCHostilityAdjustmentsConfig`

### `PlayerScavBrainConversionChancesOverridesConfig`

`Chances` · `PlayerScavBrainConversionChancesOverridesConfig`

### `QuestGenerationConfig`

`NavMeshSearchDistanceItem` · `NavMeshSearchDistanceZone` · `NavMeshSearchDistanceSpawn` · `NavMeshSearchDistanceDoors` · `QuestGenerationConfig`

### `QuestSettingsConfig`

`Desirability` · `PMCsOnly` · `MaxBotsPerQuest` · `MinDistance` · `MaxDistance` · `MaxRaidET` · `ChanceOfHavingKeys` · `MatchLootingBehaviorDistance` · `MinLevel` · `MaxLevel` · `LevelRange` · `QuestSettingsConfig`

### `QuestingConfig`

`BrainLayerPriorities` · `QuestSelectionTimeout` · `BTRRunDistance` · `AllowedBotTypesForQuesting` · `StuckBotDetection` · `UnlockingDoors` · `MinTimeBetweenSwitchingObjectives` · `DefaultWaitTimeAfterObjectiveCompletion` · `UpdateBotZoneAfterStopping` · `WaitTimeBeforePlanting` · `QuestGeneration` · `BotSearchDistances` · `BotQuestingRequirements` · `ExtractionRequirements` · `SprintingLimitations` · `BotQuests`

### `ScavRaidSettingsConfig`

`ReduceLootByPercent` · `MinDynamicLootPercent` · `MinStaticLootPercent` · `ReducedChancePercent` · `ReductionPercentWeights` · `AdjustWaves` · `ScavRaidSettingsConfig`

### `SearchTimeAfterCombatConfig`

`PrioritizedSAIN` · `PrioritizedQuesting` · `SearchTimeAfterCombatConfig`

### `ServerErrorResponse`

`ServerErrorResponse`

### `ServerResponse`

`StatusCode` · `ErrorMessage` · `ServerResponse`

### `TypedServerResponse`

`type` · `TypedServerResponse` · `GetData`

### `SprintingLimitationsConfig`

`EnableDebounceTime` · `Stamina` · `SharpPathCorners` · `ApproachingClosedDoors` · `SprintingLimitationsConfig`

### `StuckBotDetectionConfig`

`Distance` · `MaxCount` · `FollowerBreakTime` · `MaxNotAbleBodiedTime` · `StuckBotRemedies` · `StuckBotDetectionConfig`

### `StuckBotRemediesConfig`

`MinTimeBeforeJumping` · `JumpDebounceTime` · `MinTimeBeforeVaulting` · `VaultDebounceTime` · `StuckBotRemediesConfig`

### `UnlockingDoorsConfig`

`SearchRadius` · `MaxDistanceToUnlock` · `DoorApproachPositionSearchRadius` · `DoorApproachPositionSearchOffset` · `PauseTimeAfterUnlocking` · `DebounceTime` · `DefaultChanceOfBotsHavingKeys` · `UnlockingDoorsConfig`

### `ZoneAndItemPositionInfoConfig`

`Position` · `MustUnlockNearbyDoor` · `NearbyDoorSearchRadius` · `NearbyDoorInteractionPosition` · `ZoneAndItemPositionInfoConfig`

### `SharedConfigHelpers`

`IsModEnabled` · `IsDebugEnabled` · `DisableMod` · `InterpolateForFirstCol` · `GetValueFromTotalChanceFraction` · `ValidateArray`

### `SharedMathHelpers`

`IsAnInteger`

### `SharedRouterHelpers`

`GetRoutePath`

### `SerializableVector3`

`X` · `Y` · `Z` · `SerializableVector3` · `Any`

## Apêndice — complemento
Nomes repetidos em várias classes de configuração.

### `AdjustPScavChanceConfig`

`Enabled`

### `BotQuestingRequirementsConfig`

`BreakForLooting`

### `BotSpawnTypeConfig`

`Enabled`

### `BotSpawnsConfig`

`Enabled`

### `BotTypeConfig`

`PMC`

### `BotTypeValueConfig`

`PMC`

### `BrainLayerPrioritiesConfig`

`Questing` · `Sleeping`

### `BreakForLootingConfig`

`Enabled` · `MaxTimeToStartLooting`

### `DebugConfig`

`Enabled`

### `HearingSensorConfig`

`Enabled`

### `LightkeeperIslandQuestsConfig`

`Enabled`

### `LimitInitialBossSpawnsConfig`

`Enabled`

### `PMCHostilityAdjustmentsConfig`

`Enabled`

### `PlayerScavBrainConversionChancesOverridesConfig`

`Enabled`

### `QuestingConfig`

`Enabled` · `BotPathingUpdateInterval` · `BotPathing`

### `ServerResponse`

`Data`

### `StuckBotRemediesConfig`

`Enabled`

### `UnlockingDoorsConfig`

`Enabled`
