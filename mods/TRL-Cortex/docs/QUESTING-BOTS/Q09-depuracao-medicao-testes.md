---
title: QuestingBots — Q09 — Depuração, medição e testes
mod: QuestingBots 0.11.0
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (formato enxuto)
---

# QuestingBots — Q09 — Depuração, medição e testes

> Fonte: `mods/SPTQuestingBots/original` (caminhos relativos a essa pasta). Lista: [`Q09-lista-arquivos.txt`](Q09-lista-arquivos.txt). Inventário: [`Q09-inventario-membros.md`](Q09-inventario-membros.md) (29 arquivos, 2265 linhas, 33 tipos).
> Formato enxuto: li por inteiro o medidor, os testes e a etiqueta sobre o bot. Os outros marcadores de tela ficam só por nome no apêndice.
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **O medidor é simples e não pesa no jogo final.** Marca-se um método com uma etiqueta, e ele só existe na versão de desenvolvimento.
- **Mede o que é raro, não o que roda sempre.** Serve para "quanto custa escolher uma quest", e não para "quanto custa o bot andar".
- **A etiqueta sobre a cabeça do bot é a melhor ferramenta do bloco:** mostra tipo, cérebro, camada, quest, decisão e caminho, ao vivo.
- **Quase não há testes de lógica.** Os testes só conferem nome, versão e arquivo. Os defeitos dos blocos anteriores passaram por isso.
- **Defeito:** a depuração assina eventos a cada raid e nunca cancela.

## 2. Resposta à pergunta do bloco

**O medidor de desempenho do mod serve de modelo?** Em parte. A forma de marcar e o custo zero na versão final são bons. Para o Cortex, ele não basta: anota cada chamada numa lista e não soma nada, então não serve a código que roda muitas vezes por segundo (§3).

## 3. Medidor — `BenchmarkAttribute`, `BenchmarkingPatchGenerator`, `BenchmarkService`, `Benchmark`, `BenchmarkStatus` e `BenchmarkResult`

**Como funciona.** Uma etiqueta no método, `BenchmarkAttribute` (`Client/Utils/Benchmarking/BenchmarkAttribute.cs:8`), basta. `BenchmarkingPatchGenerator` (`Client/Utils/Benchmarking/BenchmarkingPatchGenerator.cs:10`) acha sozinho os métodos marcados (`TargetMethods`, `Client/Utils/Benchmarking/BenchmarkingPatchGenerator.cs:12`) e cronometra cada um. `BenchmarkService` (`Client/Utils/Benchmarking/BenchmarkService.cs:12`) grava um CSV no fim da raid (`LogAllBenchmarksAndReset`, `Client/Utils/Benchmarking/BenchmarkService.cs:86`). Só compila na versão de desenvolvimento (`PatchAll`, `Client/QuestingBotsPlugin.cs:122`).

São 13 métodos marcados, quase todos de uso raro, como registrar bot e escolher tarefa. `Benchmark` (`Client/Utils/Benchmarking/Benchmark.cs:19`) guarda o estado em `BenchmarkStatus` (`Client/Utils/Benchmarking/Benchmark.cs:11`).

**Limites:**

- Cada chamada vira uma linha em `_results` (`Client/Utils/Benchmarking/BenchmarkService.cs:18`) e um `BenchmarkResult` (`Client/Utils/Benchmarking/BenchmarkResult.cs:9`). Em método frequente, a lista cresce sem parar, sem soma nem pico.
- A memória vem de um número geral do processo (`GetCurrentlyAllocatedMemory`, `Client/Utils/Benchmarking/BenchmarkService.cs:21`), que inclui o que outros fizeram no intervalo. Pelo que sei da Unity, esse número não cobre a memória do C#, mas isso não conferi aqui.

**Para o Cortex:**

| Do medidor | Decisão |
|---|---|
| Marcar por etiqueta | Aproveitar a lógica |
| Sem custo na versão final | Aproveitar a lógica |
| Uma linha por chamada | Trocar: somar por bloco, com contagem, média e pico |
| Só operações raras | Trocar: precisa cobrir o que roda sempre |

Soma com O4-C10. Nós já sabemos o que falta, porque o TRL-BotMeter nasceu desse problema. A prioridade continua baixa até existir código do Cortex para medir.

## 4. Depuração na tela — `DebugData`, `BotInfoGizmo`, `AbstractDebugGizmo`, `DebugOverlay`, `GizmoPositionRequestParams`, `PathRenderer` e `PathVisualizationData`

`BotInfoGizmo` (`Client/Models/DebugGizmos/BotInfoGizmo.cs:18`) desenha sobre a cabeça do bot (`updateOverlayText`, `Client/Models/DebugGizmos/BotInfoGizmo.cs:66`):

| Linha | Mostra |
|---|---|
| Tipo e nome | Quem é |
| Cérebro e camada | Quem manda agora |
| Motivo | O que a camada está fazendo |
| Chefe | A quem ele segue |
| Quest, objetivo, passo e estado | O plano |
| Decisão e caminho | Por que age assim, e se a rota está inteira |
| Distância | Até você |

**Para o Cortex, isso vale desde o primeiro dia.** Sem essa etiqueta, entender um bot exige ler log. Ela combina com a decisão com motivo (Q3-C2): "por que esse bot parou?" tem resposta na tela. Ajuda muito no passo 1 do motor próprio.

`AbstractDebugGizmo` (`Client/Models/DebugGizmos/AbstractDebugGizmo.cs:11`) atualiza o texto a cada 100 ms e só desenha por frame. `DebugOverlay` (`Client/Models/DebugGizmos/DebugOverlay.cs:11`) faz o desenho. `PathRenderer` (`Client/Components/PathRenderer.cs:13`) e `PathVisualizationData` (`Client/Models/Pathing/PathVisualizationData.cs:11`) traçam rotas no mundo. Dá para filtrar por bot.

⚠️ **Eventos sem cancelar.** `DebugData` (`Client/Components/DebugData.cs:17`) assina `SettingChanged` (`Client/Components/DebugData.cs:43`) em configurações que vivem o jogo inteiro, e não tem `OnDestroy`. Cada raid soma uma assinatura, presa a um objeto já destruído.

⚠️ **Custo sempre ligado.** `DebugData` existe mesmo com tudo desligado e percorre a lista de marcadores todo frame. Pequeno, mas evitável: depuração desligada deve custar zero (W2-C5).

## 5. Testes — `FileLocationTests`, `BuildPropertyTests`, `DI`, `MockConfigUtil`, `MockLogger` e `RunFromSptInstallDirectoryService`

`FileLocationTests` (`Tests/Common/FileLocationTests.cs:3`) confere se o jogo está no lugar esperado. `BuildPropertyTests` (`Tests/Server/BuildPropertyTests.cs:5`) confere nome e versão. `DI` (`Tests/Server/Internal/DI.cs:13`) sobe o servidor do SPT dentro do teste, sem abrir o jogo, com peças falsas como `MockLogger` e `MockConfigUtil`. `RunFromSptInstallDirectoryService` (`Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:9`) ajusta a pasta.

**Só isso.** Nenhum teste cobre nota de quest, distância ou regra de spawn.

**A lição mais barata do mod.** Veja o que passou:

| Defeito | Bloco | Um teste simples pegaria? |
|---|---|---|
| Ângulo com a posição subtraída duas vezes | Q04 | Sim |
| Abrir chama fechar | Q05 | Sim |
| Contador do seguidor que volta a zero | Q03 | Sim |
| Cache sem a zona | Q04 | Sim |
| `return` que faltou | Q07 | Sim |

Todos são lógica pura. **O Cortex deve separar a lógica do jogo:** regra que recebe números e devolve resposta, sem tocar em `Player` ou `BotOwner`. Aí ela é testável sem abrir o jogo. A base de teste com servidor falso é uma boa referência para a parte do servidor.

## 6. Patches de depuração — `HandleFinishedTaskPatch`, `HandleFinishedTaskPatch2`, `AbstractHandleFinishedTaskPatch` e `ProcessSourceOcclusionPatch`

`HandleFinishedTaskPatch` (`Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:13`) registra erro de tarefa, mas está desligado no código. `ProcessSourceOcclusionPatch` (`Client/Patches/DebugPatches/ProcessSourceOcclusionPatch.cs:16`) evita erro de som nulo. Só roda com depuração ligada.

## 7. Diferenças dos forks

O `modded` é igual ao `original` nos 29 arquivos.

## 8. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| Q9-C1 | Marcar método por etiqueta, sem custo na versão final. | **Aproveitar a lógica**. |
| Q9-C2 | Medir somando por bloco, com contagem, média e pico. | Fazer diferente do mod (O4-C10). |
| Q9-C3 | Etiqueta sobre o bot com decisão e motivo. | **Aproveitar a lógica**, desde o primeiro dia. |
| Q9-C4 | Separar a lógica do jogo, para testar sem abrir o jogo. | **Regra do Cortex**: os defeitos do mod mostram o valor disso. |
| Q9-C5 | Eventos de configuração sem cancelar. | Evitar: cumprir OO8. |
| Q9-C6 | Depuração desligada ainda custa. | Evitar: desligada custa zero. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `class`

`DebugHelpers` · `AbstractBotPathMarkerGizmo` · `BotObjectivePositionMarkerGizmo` · `BotPathCurrentCornerMarkerGizmo` · `BotPathTargetMarkerGizmo` · `BotPathVisualizationGizmo` · `DebugMarkerWithOverlay` · `JobAssignmentGizmo` · `PlayerCoordinatesGizmo`

### `HandleFinishedTaskPatch`

`typeof(TasksExtensions).GetMethod(` · `GetTargetMethod` · `PatchPrefix`

### `HandleFinishedTaskPatch2`

`typeof(TasksExtensions).GetMethod(` · `GetTargetMethod` · `PatchPrefix`

### `ProcessSourceOcclusionPatch`

`typeof(SpatialAudioSystem).GetMethod(` · `GetTargetMethod` · `PatchPrefix`

### `DebugData`

`BotFilter` · `markerRadius` · `gizmos` · `jobAssignmentGizmoCount` · `RegisterBot` · `Awake` · `updateGuiStyles` · `Update` · `OnGUI` · `removeUnneededGizmos` · `loadAllPossibleJobAssignments` · `addGizmosForQuestStep` · `addGizmosForQuestWaypoint` · `ValidateBotFilter`

### `PathRenderer`

`paths` · `pathDictLock` · `LateUpdate` · `Clear` · `FindPath` · `FindPaths` · `AddOrUpdatePath` · `RemovePath`

### `DebugHelpers`

`ApplyOffset` · `IncreaseVector3ToMinSize` · `GetSpherePoints` · `GetEllipsoidPoints` · `GetBoundingBoxPoints` · `DrawPositionOutline` · `CreateGuiStyleBotOverlays` · `CreateGuiStylePlayerCoordinates` · `CreateSphere` · `GetDebugColor` · `CanDisplayDebugData` · `IsReleaseBuild` · `IsDebugConfiguration`

### `AbstractBotPathMarkerGizmo`

`MarkerAndOverlay` · `MarkerName` · `MarkerColor` · `BotObjectiveManager` · `IsActive` · `MarkerRadius` · `AbstractBotPathMarkerGizmo` · `IsEnabled` · `HasValidPath` · `GetPosition` · `GetPathStatus` · `ReadyToDispose` · `UpdateGUIStyle` · `OnDispose` · `SetActive` · `OnUpdate` · `shouldShow` · `createOverlayText` · `Draw`

### `AbstractDebugGizmo`

`UpdateInterval` · `updateTimer` · `LastUpdateElapsedTime` · `UpdateGUIStyle` · `ReadyToDispose` · `Draw` · `OnUpdate` · `OnDispose` · `Dispose` · `Update`

### `BotInfoGizmo`

`botObjectiveManager` · `botQuestingDecisionMonitor` · `ReadyToDispose` · `UpdateGUIStyle` · `OnDispose` · `OnUpdate` · `shouldShowPathStatus` · `Draw` · `addDistanceToStaticText`

### `BotObjectivePositionMarkerGizmo`

`BotObjectivePositionMarkerGizmo` · `IsEnabled` · `HasValidPath` · `GetPosition` · `GetPathStatus`

### `BotPathCurrentCornerMarkerGizmo`

`BotPathCurrentCornerMarkerGizmo` · `IsEnabled` · `HasValidPath` · `GetPosition` · `GetPathStatus`

### `BotPathTargetMarkerGizmo`

`BotPathTargetMarkerGizmo` · `IsEnabled` · `HasValidPath` · `GetPosition` · `GetPathStatus`

### `BotPathVisualizationGizmo`

`pathOffset` · `PathColor` · `pathName` · `botPathRendering` · `pathRenderer` · `BotPathVisualizationGizmo` · `init` · `Draw` · `ReadyToDispose` · `UpdateGUIStyle` · `OnDispose` · `OnUpdate` · `Disable` · `getBotPath`

### `DebugMarkerWithOverlay`

`Marker` · `MarkerRadius` · `HasMarker` · `IsActive` · `DebugMarkerWithOverlay` · `Dispose` · `SetActive` · `DrawOverlay`

### `GizmoPositionRequestParams`

`ScreenPosition` · `CorrectedScreenPosition` · `GuiSize`

### `DebugOverlay`

`GuiContent` · `GuiStyle` · `StaticText` · `_screenScale` · `_nextCheckScreenTime` · `getGuiStyle` · `Dispose` · `Draw` · `draw_Internal` · `getScreenScale` · `getStandardGizmoPosition`

### `JobAssignmentGizmo`

`overlayHeightOffset` · `MarkerAndOverlay` · `Distance` · `MarkerColor` · `jobAssignment` · `IsActive` · `JobAssignmentGizmo` · `ReadyToDispose` · `UpdateGUIStyle` · `OnDispose` · `SetActive` · `OnUpdate` · `updateVisibility` · `updateDistance` · `Draw`

### `PlayerCoordinatesGizmo`

`PlayerCoordinatesGizmo` · `ReadyToDispose` · `OnDispose` · `OnUpdate` · `UpdateGUIStyle` · `Draw` · `getGizmoPosition`

### `PathVisualizationData`

`PathName` · `LineColor` · `LineThickness` · `pathData` · `lineRenderer` · `lineRendererLockObj` · `Update` · `Erase` · `Clear` · `Replace` · `ChangeName`

### `AbstractHandleFinishedTaskPatch`

`LogException`

### `Benchmark`

`StartingMemory` · `EndingMemory` · `_benchmarkStopwatch` · `IsRunning` · `Start` · `Stop` · `Stop_Internal` · `Abort` · `AbortIfRunning` · `GetResult`

### `BenchmarkResult`

`OverallTime` · `StartingMemory` · `EndingMemory` · `_benchmarkTimer` · `_elapsedMilliseconds` · `MemoryAllocated` · `GetElapsedMilliseconds` · `GetMethodName`

### `BenchmarkService`

`ShowDebugMessages` · `_overallStopwatch` · `_activeBenchmarks` · `GetOverallElapsedTime` · `IsBenchmarkRunning` · `Start` · `Stop` · `AddNewBenchmark` · `AbortAllRunningBenchmarks` · `CreateBenchmarkingLogText`

### `BenchmarkingPatchGenerator`

`Prefix` · `Postfix`

### `FileLocationTests`

`modMetadata` · `Setup` · `EnsureEftExecutableExists`

### `BuildPropertyTests`

`modMetadata` · `Setup` · `CheckModTitle` · `CheckAssemblyVersion`

### `DI`

`_serviceProvider` · `_instance` · `GetInstance` · `ConfigureServices` · `GetService`

### `MockConfigUtil`

`_configFileDirectory` · `GetConfigFileDirectory`

### `MockLogger`

`LogWithColor` · `Success` · `Error` · `Warning` · `Info` · `Debug` · `Critical` · `WriteToLogFile` · `IsLogEnabled` · `DumpAndStop`

### `RunFromSptInstallDirectoryService`

`RELATIVE_PATH_TO_SPT_INSTALL_DIRECTORY` · `_cd` · `_pathToSptInstallDirectory` · `GetPathToSptInstallDirectory`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `AbstractBotPathMarkerGizmo`

`BotOwner` · `Destroy`

### `BotPathVisualizationGizmo`

`BotOwner`

### `DebugMarkerWithOverlay`

`Position` · `Destroy`

### `JobAssignmentGizmo`

`Destroy`

### `PlayerCoordinatesGizmo`

`Overlay`
