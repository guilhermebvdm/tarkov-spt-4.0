---
title: QuestingBots — Q02 — Cérebro, camadas e integração com outros mods
mod: QuestingBots 0.11.0
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (formato profundo)
---

# QuestingBots — Q02 — Cérebro, camadas e integração com outros mods

> Fonte: `mods/SPTQuestingBots/original` (caminhos relativos a essa pasta). Lista: [`Q02-lista-arquivos.txt`](Q02-lista-arquivos.txt). Inventário: [`Q02-inventario-membros.md`](Q02-inventario-membros.md) (41 arquivos, 4288 linhas).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **Desenho oposto ao do ORBIT.** O QuestingBots usa as camadas do cérebro de verdade, cada uma com sua ação, e move o bot com o motor do próprio jogo. O ORBIT usa a camada só como chave e troca o motor.
- **Quatro camadas:** sono, quest, seguir o chefe e reagrupar.
- **Conversa com outros mods por um padrão limpo.** Extrair, ouvir e saquear são funções com duas versões: uma usa o SAIN ou o LootingBots, a outra funciona sem eles. Isso permite conviver sem depender.
- **API para outros mods:** um arquivo que qualquer mod copia e usa para ler o estado do bot. Serve de modelo para a API do Cortex.
- **Sono apaga o bot inteiro.** Bot longe dos humanos tem o objeto desligado: some, sem custo de física ou animação. Vem desligado de fábrica.
- **Achado para o Cortex:** o `Dispose` do bot é um ponto único por onde passa toda saída. Resolve a obrigação OO1.
- **Defeitos:** um campo estático faz o intervalo de uma camada valer para todas, e um monitor fica fora da limpeza do pool, o mesmo tipo de erro do ORBIT.

## 2. Respostas às perguntas do bloco

1. **Quais camadas registra, e com que prioridade?** §3.
2. **Como conversa com SAIN e LootingBots?** §5.
3. **Como faz bot dormir, e quanto economiza?** §6. A economia não foi medida.

## 3. Camadas — `BotBrainHelpers`, `BotBrainType`, `BotActionType`, `CustomLayerDelayedUpdate`, `CustomLayerForQuesting` e `MonoBehaviourDelayedUpdate`

`AddQuestingBotsBrainLayers` (`Client/Helpers/BotBrainHelpers.cs:17`) registra as camadas no BigBrain:

| Camada | Com SAIN | Sem SAIN | Cérebros |
|---|---|---|---|
| Quest | 18 | 21 | Todos, menos atiradores |
| Seguir o chefe | 19 | 22 | Todos, menos atiradores |
| Reagrupar | 26 | 26 | Todos, menos atiradores |
| Sono | 250 | 250 | Todos |

Com o SAIN, a quest fica abaixo do combate dele. Reagrupar fica acima, e o sono acima de tudo: bot dormindo não pensa.

`BotBrainHelpers` (`Client/Helpers/BotBrainHelpers.cs:13`) guarda a lista de cérebros por tipo de bot, escrita à mão. `MAX_VANILLA_EFT_WILDSPAWNTYPE_VALUE` (`Client/Helpers/BotBrainHelpers.cs:15`) separa os tipos do jogo dos criados por outros mods.

`CustomLayerDelayedUpdate` (`Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:31`) é a base: guarda a próxima ação entre 14 possíveis (`BotActionType`, `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:12`). `canUpdate` (`Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:89`) limita a frequência, e `pauseLayer` (`Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:116`) tira a camada do ar por um tempo.

⚠️ **Intervalo único por engano.** `updateInterval` (`Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:33`) é estático. Quest e seguir pedem 25 ms, reagrupar e sono pedem 250 ms, mas cada camada criada sobrescreve o valor de todas (`Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:50`). Vale o último. O mesmo erro existe em `CustomLogicDelayedUpdate`. Sem efeito visível grave, mas a intenção do autor não acontece.

## 4. Ações e movimento — `CustomLogicDelayedUpdate` e `GoToPositionAbstractAction`

**O motor é o do jogo.** `RecalculatePath` (`Client/BehaviorExtensions/GoToPositionAbstractAction.cs:79`) entrega o caminho ao motor original, e `UpdateBotMovement` (`Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:105`) usa as peças do jogo: detecta mina, corre e abre porta com a rotina original.

| | QuestingBots | ORBIT |
|---|---|---|
| Quem move | Motor do jogo | Motor próprio |
| Porta | Rotina do jogo | Receita própria (O04) |
| Risco | Herda os limites do jogo | Precisa cuidar de tudo |
| Movimento | Mais "de bot" | Mais humano |

**Regras de corrida.** `IsAllowedToSprint` (`Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:146`) proíbe correr perto de curva fechada (`IsNearPathCorner`, `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:178`) e indo contra porta fechada (`IsNearAndMovingTowardClosedDoor`, `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:220`), para o bot não deslizar.

**Só age se a camada for dele.** `isAQuestingBotsBrainLayerActive` (`Client/BehaviorExtensions/GoToPositionAbstractAction.cs:115`) impede refazer o caminho quando outra camada comanda.

**Bot preso.** `checkIfBotIsStuck` (`Client/BehaviorExtensions/GoToPositionAbstractAction.cs:172`) mede 2 m em 20 s, e `tryToGetUnstuck` (`Client/BehaviorExtensions/GoToPositionAbstractAction.cs:271`) tenta pular e escalar. Sem teleporte aqui. O que acontece depois fica no Q05.

**Zona do bot.** `updateBotZoneForGroup` (`Client/BehaviorExtensions/GoToPositionAbstractAction.cs:228`) troca a zona do grupo pela mais próxima ao parar. Sem isso, a patrulha do jogo puxaria o bot de volta para onde ele nasceu. Boa ideia, simples.

⚠️ `FindDangerPoint` (`Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:264`) e a função irmã estão marcadas como sem uso.

## 5. Outros mods — `ExternalModHandler`, `AbstractExternalModInfo`, `SAINModInfo`, `LootingBotsModInfo`, `FikaModInfo`, `HeadlessModInfo`, `AbstractBaseExternalFunction`, `AbstractBaseExternalFunctionWithMonitor`, `AbstractExtractFunction`, `InternalExtractFunction`, `SAINExtractFunction`, `AbstractHearingFunction`, `InternalHearingFunction`, `SAINHearingFunction`, `AbstractLootFunction`, `InternalLootFunction`, `LootingBotsLootFunction`, `SAINInterop`, `LootingBotsInterop`, `ExtractionInfo` e `LogicLayerMonitor`

**O padrão.** `ExternalModHandler` (`Client/BotLogic/ExternalMods/ExternalModHandler.cs:18`) detecta os mods em `CheckForExternalMods` (`Client/BotLogic/ExternalMods/ExternalModHandler.cs:40`). Cada capacidade tem uma base e duas versões:

| Capacidade | Com o mod | Sem o mod |
|---|---|---|
| Extrair | `SAINExtractFunction` (`Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:13`) | `InternalExtractFunction` (`Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs:13`), usa o jogo |
| Ignorar audição | `SAINHearingFunction` (`Client/BotLogic/ExternalMods/Functions/Hearing/SAINHearingFunction.cs:13`) | `InternalHearingFunction` (`Client/BotLogic/ExternalMods/Functions/Hearing/InternalHearingFunction.cs:10`), não faz nada |
| Saquear | `LootingBotsLootFunction` (`Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:13`) | `InternalLootFunction` (`Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:10`), não faz nada |

O resto do mod só vê a base, sem saber qual versão roda.

**O que ele usa do SAIN:** mandar extrair, escolher a saída e ignorar audição. Do LootingBots: impedir o saque e forçar a busca. Isso bate com S1-C3.

**Prioridade adaptada.** `findMinimumLayerPriority` (`Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:89`) lê a menor prioridade do SAIN por cérebro, e ajusta o tempo de busca depois do combate.

**FIKA e headless.** `FikaModInfo` (`Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:7`) e `HeadlessModInfo` (`Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:11`) conferem a versão só quando o spawn do mod está ligado. O headless usa reflexão para chamar a limpeza de memória, assunto do Q07.

**Olhar a camada alheia.** `LogicLayerMonitor` (`Client/BotLogic/LogicLayerMonitor.cs:19`) acha a camada de outro mod no cérebro do bot, com reflexão em `GetBrainLayersForBot` (`Client/BotLogic/LogicLayerMonitor.cs:159`), e pergunta se ela quer agir. Depende do nome da camada, a mesma fragilidade do ORBIT (O1-C10).

⚠️ **Mesma falha de pool.** O monitor é criado no objeto do jogador (`LogicLayerMonitor`, `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:21`), e `ReturnToPoolPatch` só remove outros dois componentes. Cada bot que reaproveita o objeto soma monitores. O autor cuidou do pool, mas não de tudo, e isso mostra que a regra precisa ser automática.

⚠️ **Unidade misturada.** `maxLayerSearchTime` (`Client/BotLogic/LogicLayerMonitor.cs:28`) vale 300, comparado com milissegundos. Uma versão de `Init` converte segundos, e a usada aqui não. A busca dura 0,3 s, e não 300 s.

**Lógica a aproveitar:** capacidade como interface, com versão interna. Para o Cortex vale ao contrário: outros mods trocam ou complementam uma capacidade dele.

## 6. Sono — `SleepingLayer` e `SleepingAction`

`SleepingLayer` (`Client/BotLogic/Sleep/SleepingLayer.cs:15`) confere a cada 250 ms: opção ligada, bot ativo, tipo permitido, mapa permitido, longe dos humanos e dos bots em quest, e mínimo de bots no mapa.

`SleepingAction` (`Client/BotLogic/Sleep/SleepingAction.cs:12`) apaga o objeto do bot (`SetActive`, `Client/BotLogic/Sleep/SleepingAction.cs:28`). O bot mora no objeto do jogador (`AddComponent`, `BotOwner.cs:470`), então corpo, física e animação param juntos. O cérebro segue rodando, porque quem chama é a lista do jogo (`UpdateManual`, `BotsClass.cs:278`), e é assim que o bot acorda.

- **De fábrica:** desligado. Distância efetiva de 200 m: `distanceFromHumans` (`Client/BotLogic/Sleep/SleepingLayer.cs:69`) usa o menor valor entre o global e o do mapa, e o do mapa vem com 1000.
- **Humanos:** lê a lista viva, e convidado que entrou depois conta. O ORBIT usa lista fixa.

⚠️ O teste usa LINQ a cada 250 ms por bot, percorrendo todos os bots. O próprio comentário reconhece o risco.

⚠️ **Coop:** apagar o objeto só vale no host. Não testei o que o convidado vê. Pela distância exigida, ele não deveria estar perto.

**Lógica a aproveitar:** dormir de verdade é bem mais forte que o LOD do SAIN. Encaixa no modo de espera do Cortex (O1-C5, S2-C3), com teste em coop.

## 7. Registro do bot e API pública — `BotOwnerBrainActivatePatch`, `QuestingBotsExternal`, `QuestingBotsInterop`, `QuestingBotsBotGeneratorStatus`, `QuestingBotsBotQuestInfo`, `QuestingBotsBotJobAssignmentHistoryEntry`, `BotDisposedPatch`, `BotInformationLoggingComponent`, `BotsControllerInitPatch`, `GameStartPatch`, `LoggingController` e `QuestingBotsInteropTestPlugin`

`BotOwnerBrainActivatePatch` (`Client/Patches/BotOwnerBrainActivatePatch.cs:18`) roda quando o cérebro do bot liga: registra, cria hostilidade com chefes e ajusta as contagens do jogo.

- `CanDoStandBy` (`Client/Patches/BotOwnerBrainActivatePatch.cs:35`) desliga o modo de espera do jogo, porque bots ficavam presos nele perto de PMCs inimigos.
- `registerBotAsHumanPlayer` (`Client/Patches/BotOwnerBrainActivatePatch.cs:87`) faz PMC gerado contar como humano para o jogo, e `ShouldPlayerBeTreatedAsHuman` (`Client/Helpers/BotBrainHelpers.cs:361`) responde isso ao resto do mod.

⚠️ O alvo é `method_10` (`Client/Patches/BotOwnerBrainActivatePatch.cs:22`), nome ofuscado escrito à mão, que pode mudar.

**API pública.** `QuestingBotsExternal` (`Client/QuestingBotsExternal.cs:17`) expõe decisão, ação, quest, local e histórico. `QuestingBotsInterop` (`Client/QuestingBotsInterop.cs:87`) é um arquivo que o outro mod copia: acha o mod por reflexão uma vez, guarda os métodos e entrega tipos próprios, como em `GetBotQuestInfo` (`Client/QuestingBotsInterop.cs:177`). Se o mod não estiver instalado, tudo devolve vazio, sem erro. O mod de exemplo em `Interop/` serve de teste.

**Saída do bot: ponto único.** `BotDisposedPatch` (`Interop/Client-InteropTest/BotDisposedPatch.cs:14`), do exemplo, escuta `BotOwner.Dispose`. Conferi no índice de chamadas: todo caminho passa por lá, seja morte, extração, despawn ou fim da raid. **É o ponto que o ORBIT não tinha**, e resolve a obrigação OO1.

## 8. Diferenças dos forks

O `modded` é igual ao `original`.

## 9. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| Q2-C1 | Capacidade como interface, com versão interna e versão de outro mod. | **Aproveitar a lógica** na API do Cortex (perguntas §9). |
| Q2-C2 | Arquivo de interop que outro mod copia, seguro sem o mod instalado. | **Aproveitar a lógica** como forma da API. |
| Q2-C3 | Escutar `BotOwner.Dispose` cobre toda saída de bot. | **Aproveitar a lógica**: cumpre OO1. |
| Q2-C4 | Sono com o objeto inteiro desligado. | **Aproveitar a lógica** no modo de espera, depois de testar em coop e medir. |
| Q2-C5 | Trocar a zona do grupo ao parar. | **Aproveitar a lógica**. |
| Q2-C6 | Campo estático com valor por camada. | Evitar: intervalo é da instância. |
| Q2-C7 | Monitor fora da limpeza do pool. | Limpeza automática de tudo que o Cortex cria (OO10). |
| Q2-C8 | Motor do jogo ou motor próprio. | Decidir na arquitetura: comparar O04 e Q05 lado a lado. |
| Q2-C9 | Regras de corrida: curva e porta fechada. | **Aproveitar a lógica**, junto com as do ORBIT (O4-C8). |
| Q2-C10 | Desligar o modo de espera do jogo. | **Aproveitar a lógica** se o problema se confirmar no Cortex. |
| Q2-C11 | Depender de nome de camada e de método ofuscado por nome. | Evitar (O1-C10, Q1-C5). |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `BotOwnerBrainActivatePatch`

`typeof(BotOwner).GetMethod("method_10", BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPostfix` · `registerBotComponents` · `adjustEftBotCounts` · `updateBotHostilities` · `deletePlayer` · `shouldMakeBotGroupHostileTowardAllBosses` · `reduceBotCounts`

### `BotDisposedPatch`

`typeof(BotOwner).GetMethod(nameof(BotOwner.Dispose), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPostfix`

### `BotsControllerInitPatch`

`typeof(BotsController).GetMethod(nameof(BotsController.Init), BindingFlags.Public \| BindingFlags.Instance)` · `UPDATE_DELAY` · `GetTargetMethod` · `PatchPostfix`

### `GameStartPatch`

`typeof(BaseLocalGame` · `GetTargetMethod` · `PatchPostfix` · `checkBotGenerators`

### `BotBrainHelpers`

`BrainManager.AddCustomLayer(typeof(BotLogic.Sleep.SleepingLayer), allBrains.ToStringList(), brainLayerPriorities.Sleeping);` · `BrainManager.AddCustomLayer(typeof(BotLogic.Objective.BotObjectiveLayer), allNonSniperBrains.ToStringList(), brainLayerPriorities.Questing);` · `BrainManager.AddCustomLayer(typeof(BotLogic.Follow.BotFollowerLayer), allNonSniperBrains.ToStringList(), brainLayerPriorities.Following);` · `BrainManager.AddCustomLayer(typeof(BotLogic.Follow.BotFollowerRegroupLayer), allNonSniperBrains.ToStringList(), brainLayerPriorities.Regrouping);` · `AddTestBrains` · `AddBTRBrain` · `AddNormalScavBrains` · `AddSniperScavBrain` · `AddBloodhoundBrains` · `AddCrazyScavBrain` · `AddSantaBrain` · `AddRogueBrain` · `AddRaiderBrain` · `AddPMCBrains` · `AddKnightBrain` · `AddGoonFollowerBrains` · `AddPartisanBrain` · `AddCultistBrain` · `AddCultistBossBrains` · `AddZryachiyBrains` · `AddZryachiyFollowerBrain` · `AddTagillaBrains` · `AddKillaBrains` · `AddNormalBossBrains` · `AddNormalBossFollowerBrains` · `AddInfectedBrains` · `AddAllNormalBossBrains` · `AddAllNormalBossFollowerBrains` · `AddAllNormalBossAndFollowerBrains` · `AddAllCultistBrains` · `AddZryachiyAndFollowerBrains` · `AddAllSniperBrains` · `GetAllNonSniperBrains` · `GetAllBrains` · `ToStringArray` · `ToStringList` · `PMCSpawnTypes` · `WillBeAPMC` · `WillBeABoss` · `WillBeAPlayerScav` · `GetPlayerSide` · `GetAllHumanAndSimulatedPlayers` · `HumanAndSimulatedPlayers` · `ShouldPlayerBeTreatedAsHuman` · `IsZryachiyOrFollower` · `IsAlive` · `GetActiveLayerName` · `GetActiveLogicName` · `GetActiveLayerTypeName` · `GetActiveLogicTypeName` · `IsLayerActive` · `IsLogicActive`

### `CustomLayerDelayedUpdate`

`previousState` · `nextAction` · `previousAction` · `actionReason` · `updateTimer` · `pauseLayerTimer` · `pauseLayerTime` · `IsCurrentActionEnding` · `GetNextAction` · `setNextAction` · `updatePreviousState`

### `CustomLayerForQuesting`

`objectiveManager` · `GetNextAction` · `IsCurrentActionEnding` · `getPauseRequestTime`

### `CustomLogicDelayedUpdate`

`ObjectiveManager` · `baseAction` · `updateInterval` · `updateTimer` · `actionElapsedTime` · `sprintDelayTimer` · `sprintDelayTime` · `baseSteeringLogic` · `ActionElpasedTime` · `ActionElapsedTimeRemaining` · `IsSprintDelayed` · `Start` · `Stop` · `StartActionElapsedTime` · `PauseActionElapsedTime` · `RestartActionElapsedTime` · `SetBaseAction` · `UpdateBaseAction` · `CheckMinElapsedActionTime` · `UpdateBotSteering` · `UpdateBotMiscActions` · `DelaySprint` · `FindNearbyDoors` · `TryLookToLastCorner` · `FindNearestDangerPoint` · `canUpdate`

### `GoToPositionAbstractAction`

`BRAIN_LAYER_ERROR_MESSAGE_INTERVAL` · `CanSprint` · `botZoneField` · `botIsStuckTimer` · `timeSinceLastJumpTimer` · `timeSinceLastVaultTimer` · `timeSinceLastBrainLayerMessageTimer` · `lastBotPosition` · `loggedBrainLayerError` · `StuckTime` · `TimeSinceLastJump` · `TimeSinceLastVault` · `TimeSinceLastBrainLayerMessage` · `Start` · `Stop` · `tryJump` · `restartStuckTimer` · `pauseStuckTimer` · `resumeStuckTimer` · `drawBotPath` · `outlineTargetPosition` · `updateBotStuckDetection` · `canUseStuckRemedies`

### `MonoBehaviourDelayedUpdate`

`UpdateInterval` · `updateTimer`

### `ExternalModHandler`

`externalMods` · `CreateExtractFunction` · `CreateHearingFunction` · `CreateLootFunction` · `GetMinimumCombatLayerPriority` · `GetSearchTimeAfterCombat`

### `AbstractBaseExternalFunction`

`BotOwner`

### `AbstractBaseExternalFunctionWithMonitor`

`MonitoredLayerName` · `layerMonitor` · `CanMonitoredLayerBeUsed` · `CanUseMonitoredLayer` · `ResetMonitoredLayerCanUseTimer` · `IsMonitoredLayerActive`

### `AbstractExtractFunction`

`IsTryingToExtract` · `TryInstructBotToExtract`

### `InternalExtractFunction`

`MonitoredLayerName` · `IsTryingToExtract` · `TryInstructBotToExtract` · `tryExtractSingleBot`

### `SAINExtractFunction`

`MonitoredLayerName` · `IsTryingToExtract` · `tryExtractSingleBot` · `trySetExfilForBot` · `TryInstructBotToExtract`

### `AbstractHearingFunction`

`TryIgnoreHearing`

### `InternalHearingFunction`

`TryIgnoreHearing`

### `SAINHearingFunction`

`TryIgnoreHearing`

### `AbstractLootFunction`

`IsSearchingForLoot` · `IsLooting` · `TryPreventBotFromLooting` · `TryForceBotToScanLoot`

### `InternalLootFunction`

`MonitoredLayerName` · `IsSearchingForLoot` · `IsLooting` · `TryPreventBotFromLooting` · `TryForceBotToScanLoot`

### `LootingBotsLootFunction`

`MonitoredLayerName` · `_lootingLogicName` · `IsSearchingForLoot` · `IsLooting` · `TryPreventBotFromLooting` · `TryForceBotToScanLoot`

### `LootingBotsInterop`

`_LootingBotsLoadedChecked` · `_LootingBotsInteropInited` · `_IsLootingBotsLoaded` · `_LootingBotsExternalType` · `_ForceBotToScanLootMethod` · `_PreventBotFromLootingMethod` · `IsLootingBotsLoaded` · `TryForceBotToScanLoot` · `TryPreventBotFromLooting`

### `SAINInterop`

`_SAINLoadedChecked` · `_SAINInteropInited` · `_IsSAINLoaded` · `_SAINExternalType` · `_ExtractBotMethod` · `_SetExfilForBotMethod` · `_IsPathTowardEnemyMethod` · `_TimeSinceSenseEnemyMethod` · `_CanBotQuestMethod` · `_GetExtractedBotsMethod` · `_GetExtractionInfosMethod` · `_IgnoreHearingMethod` · `_GetPersonalityMethod` · `IsSAINLoaded` · `IgnoreHearing` · `GetPersonality` · `GetExtractedBots` · `TryExtractBot` · `TrySetExfilForBot` · `IsPathTowardEnemy` · `CanBotQuest` · `TimeSinceSenseEnemy`

### `ExtractionInfo`

`BotNickname` · `ProfileID` · `Reason` · `ExtractionPoint` · `TimeExtracted`

### `AbstractExternalModInfo`

`GUID` · `MinCompatibleVersion` · `MaxCompatibleVersion` · `IsInstalled` · `PluginInfo` · `IncompatibilityMessage` · `IsCompatible` · `CanUseInterop` · `CheckInteropAvailability` · `checkedIfInstalled` · `CreateExtractFunction` · `CreateHearingFunction` · `CreateLootFunction` · `CheckIfInstalled` · `IsVersionCompatible` · `GetVersion` · `GetName`

### `FikaModInfo`

`GUID` · `MinCompatibleVersion` · `MaxCompatibleVersion` · `IncompatibilityMessage` · `IsCompatible` · `CheckInteropAvailability`

### `HeadlessModInfo`

`GUID` · `MinCompatibleVersion` · `MaxCompatibleVersion` · `IncompatibilityMessage` · `RunMemoryCleanupMethod` · `IsCompatible` · `CheckInteropAvailability` · `TryGetHeadlessSpawnPoint`

### `LootingBotsModInfo`

`GUID` · `CheckInteropAvailability` · `CreateLootFunction`

### `SAINModInfo`

`GUID` · `minimumBrainLayerPrioritiesForBrains` · `searchTimeAfterCombatForBrains` · `IsSAINLayer` · `CheckInteropAvailability` · `CreateExtractFunction` · `CreateHearingFunction` · `GetSearchTimeAfterCombat` · `GetMinimumLayerPriority`

### `LogicLayerMonitor`

`LayerName` · `botOwner` · `layer` · `maxLayerSearchTimer` · `canUseTimer` · `lastRequestedTimer` · `CanLayerBeUsed` · `TimeSinceLastRequested` · `_QuestingBotsBrainLayers` · `_QuestingBotsBrainLayerNames` · `Update` · `IsLayerRequested` · `CanUseLayer` · `RestartCanUseTimer` · `GetActiveLogicReason` · `GetBrainLayerNamesForBot` · `GetBrainLayerForBot` · `IsBrainLayerActiveForBot` · `bigBrainCustomLayerWrapperTypeName` · `GetExternalCustomLayer`

### `SleepingAction`

`Start` · `Stop`

### `SleepingLayer`

`objectiveManager` · `GetName` · `GetNextAction` · `IsCurrentActionEnding` · `IsActive` · `isQuestingOrExtracting` · `isSleeplessBot` · `getMapSpecificHumanDistance`

### `BotBrainType`

`SpawnType` · `Name` · `ToString`

### `QuestingBotsExternal`

`GetRemainingBotGenerators` · `GetCurrentBotGeneratorProgress` · `GetCurrentBotGeneratorType` · `GetJobAssignmentHistoryCsvData` · `GetCurrentDecision` · `GetCurrentQuestActionType` · `GetCurrentQuestName` · `IsCurrentJobAssignmentAnEftQuest` · `GetCurrentQuestLocation` · `HasActiveJobAssignment` · `HasAQuestingBoss` · `GetBotObjectiveManagerForActiveBot` · `GetCurrentJobAssignmentForActiveBot` · `IsActive`

### `QuestingBotsBotGeneratorStatus`

`IsValid` · `RemainingBotGenerators` · `CurrentBotGeneratorProgress` · `CurrentBotGeneratorType`

### `QuestingBotsBotQuestInfo`

`IsValid` · `CurrentDecision` · `CurrentActionType` · `QuestName` · `QuestLocation` · `IsEftQuest` · `HasAQuest`

### `QuestingBotsBotJobAssignmentHistoryEntry`

`IsValid` · `StartTimestampText` · `EndTimestampText` · `QuestName` · `QuestObjectiveName` · `QuestStep` · `StartTimestamp` · `EndTimestamp`

### `QuestingBotsInterop`

`_QuestingBotsLoadedChecked` · `_QuestingBotsInteropInited` · `_IsQuestingBotsLoaded` · `_QuestingBotsExternalType` · `_GetRemainingBotGeneratorsMethod` · `_GetCurrentBotGeneratorProgressMethod` · `_GetCurrentBotGeneratorTypeMethod` · `_GetCurrentDecisionMethod` · `_GetCurrentQuestActionTypeMethod` · `_GetCurrentQuestNameMethod` · `_GetCurrentQuestLocationMethod` · `_IsCurrentJobAssignmentAnEftQuestMethod` · `_IsCurrentJobAssignmentActiveMethod` · `_HasAQuestingBossMethod` · `_GetJobAssignmentHistoryCsvDataMethod` · `IsQuestingBotsLoaded` · `GetBotGeneratorStatus` · `GetCurrentDecision` · `GetCurrentQuestActionType` · `GetCurrentQuestName` · `GetCurrentQuestLocation` · `IsCurrentJobAssignmentAnEftQuest` · `HasAnActiveJobAssignment` · `HasAQuestingBoss` · `GetJobAssignmentHistory`

### `BotInformationLoggingComponent`

`UPDATE_DELAY` · `NO_DECISION_TEXT` · `NO_ACTION_TEXT` · `updateTimer` · `Update` · `logBotDecision` · `logBotQuestingActionType` · `logBotQuestName` · `logBotQuestLocation` · `logBotQuestIsEftQuest` · `logBotHasActiveJobAssignment` · `logBotHasAQuestingBoss` · `logBotQuestInfo`

### `LoggingController`

`Logger` · `LogInfo` · `LogWarning` · `LogError`

### `QuestingBotsInteropTestPlugin`

`Awake`
