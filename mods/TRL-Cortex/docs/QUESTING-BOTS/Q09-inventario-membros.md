# Inventário — QuestingBots 0.11.0 — Q09

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **29** · Linhas: **2265**
- Tipos: **33**
- Ocorrências de patch (atributos + alvos): **7**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Client/Components/DebugData.cs` | 174 | DebugDat| Q09 | Q09 §doc |
| `Client/Components/PathRenderer.cs` | 143 | PathRendere| Q09 | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs` | 211 | DebugHelper| Q09 | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs` | 129 | AbstractBotPathMarkerGizm| Q09 | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs` | 46 | AbstractDebugGizm| Q09 | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs` | 162 | BotInfoGizm| Q09 | Q09 §doc |
| `Client/Models/DebugGizmos/BotObjectivePositionMarkerGizmo.cs` | 25 | BotObjectivePositionMarkerGizm| Q09 | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathCurrentCornerMarkerGizmo.cs` | 43 | BotPathCurrentCornerMarkerGizm| Q09 | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathTargetMarkerGizmo.cs` | 57 | BotPathTargetMarkerGizm| Q09 | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs` | 74 | BotPathVisualizationGizm| Q09 | Q09 §doc |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs` | 59 | DebugMarkerWithOverla| Q09 | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs` | 104 | DebugOverlay, GizmoPositionRequestParam| Q09 | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs` | 104 | JobAssignmentGizm| Q09 | Q09 §doc |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs` | 62 | PlayerCoordinatesGizm| Q09 | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs` | 115 | PathVisualizationDat| Q09 | Q09 §doc |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs` | 56 | HandleFinishedTaskPatch, HandleFinishedTaskPatch2, AbstractHandleFinishedTaskPatc| Q09 | Q09 §doc |
| `Client/Patches/DebugPatches/ProcessSourceOcclusionPatch.cs` | 41 | ProcessSourceOcclusionPatc| Q09 | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs` | 96 | BenchmarkStatus, Benchmar| Q09 | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkAttribute.cs` | 12 | BenchmarkAttribut| Q09 | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkResult.cs` | 42 | BenchmarkResul| Q09 | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs` | 128 | BenchmarkServic| Q09 | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkingPatchGenerator.cs` | 33 | BenchmarkingPatchGenerato| Q09 | Q09 §doc |
| `Server/Helpers/DebugHelpers.cs` | 18 | DebugHelper| Q09 | Q09 §doc |
| `Tests/Common/FileLocationTests.cs` | 22 | FileLocationTest| Q09 | Q09 §doc |
| `Tests/Server/BuildPropertyTests.cs` | 36 | BuildPropertyTest| Q09 | Q09 §doc |
| `Tests/Server/Internal/DI.cs` | 66 | D| Q09 | Q09 §doc |
| `Tests/Server/Internal/MockConfigUtil.cs` | 54 | MockConfigUti| Q09 | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs` | 84 | MockLogger<T| Q09 | Q09 §doc |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs` | 69 | RunFromSptInstallDirectoryServic| Q09 | Q09 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Client/Components/DebugData.cs:17` | class | `DebugData` | public | MonoBehaviour | Q09 §doc |
| `Client/Components/PathRenderer.cs:13` | class | `PathRenderer` | public | MonoBehaviour | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:16` | class | `DebugHelpers` | public static |  | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:15` | class | `AbstractBotPathMarkerGizmo` | public abstract | AbstractDebugGizmo | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:11` | class | `AbstractDebugGizmo` | public abstract | IDisposable | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:18` | class | `BotInfoGizmo` | public | AbstractDebugGizmo | Q09 §doc |
| `Client/Models/DebugGizmos/BotObjectivePositionMarkerGizmo.cs:13` | class | `BotObjectivePositionMarkerGizmo` | public | AbstractBotPathMarkerGizmo | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathCurrentCornerMarkerGizmo.cs:12` | class | `BotPathCurrentCornerMarkerGizmo` | public | AbstractBotPathMarkerGizmo | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathTargetMarkerGizmo.cs:12` | class | `BotPathTargetMarkerGizmo` | public | AbstractBotPathMarkerGizmo | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:14` | class | `BotPathVisualizationGizmo` | public | AbstractDebugGizmo | Q09 §doc |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:10` | class | `DebugMarkerWithOverlay` | public | IDisposable | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:11` | class | `DebugOverlay` | public | IDisposable | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:13` | struct | `GizmoPositionRequestParams` | public |  | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:15` | class | `JobAssignmentGizmo` | public | AbstractDebugGizmo | Q09 §doc |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:13` | class | `PlayerCoordinatesGizmo` | public | AbstractDebugGizmo | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:11` | class | `PathVisualizationData` | public |  | Q09 §doc |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:13` | class | `HandleFinishedTaskPatch` | public | AbstractHandleFinishedTaskPatch | Q09 §doc |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:29` | class | `HandleFinishedTaskPatch2` | public | AbstractHandleFinishedTaskPatch | Q09 §doc |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:45` | class | `AbstractHandleFinishedTaskPatch` | public abstract | ModulePatch | Q09 §doc |
| `Client/Patches/DebugPatches/ProcessSourceOcclusionPatch.cs:16` | class | `ProcessSourceOcclusionPatch` | public | ModulePatch | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:11` | enum | `BenchmarkStatus` | public |  | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:19` | class | `Benchmark` | public |  | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkAttribute.cs:8` | class | `BenchmarkAttribute` | internal | Attribute | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:9` | class | `BenchmarkResult` | public |  | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs:12` | class | `BenchmarkService` | internal static |  | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkingPatchGenerator.cs:10` | class | `BenchmarkingPatchGenerator` | internal |  | Q09 §doc |
| `Server/Helpers/DebugHelpers.cs:5` | class | `DebugHelpers` | public static |  | Q09 §doc |
| `Tests/Common/FileLocationTests.cs:3` | class | `FileLocationTests` | internal |  | Q09 §doc |
| `Tests/Server/BuildPropertyTests.cs:5` | class | `BuildPropertyTests` | public |  | Q09 §doc |
| `Tests/Server/Internal/DI.cs:13` | class | `DI` | public |  | Q09 §doc |
| `Tests/Server/Internal/MockConfigUtil.cs:11` | class | `MockConfigUtil` | internal | ConfigUtil | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs:12` | class | `MockLogger<T>` | public | ISptLogger<T> | Q09 §doc |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:9` | class | `RunFromSptInstallDirectoryService` | internal static |  | Q09 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:17` | `HandleFinishedTaskPatch` | alvo | `typeof(TasksExtensions).GetMethod(` | Q09 §doc |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:25` | `HandleFinishedTaskPatch` | atributo | `[PatchPrefix]` | Q09 §doc |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:33` | `HandleFinishedTaskPatch2` | alvo | `typeof(TasksExtensions).GetMethod(` | Q09 §doc |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:41` | `HandleFinishedTaskPatch2` | atributo | `[PatchPrefix]` | Q09 §doc |
| `Client/Patches/DebugPatches/ProcessSourceOcclusionPatch.cs:20` | `ProcessSourceOcclusionPatch` | alvo | `typeof(SpatialAudioSystem).GetMethod(` | Q09 §doc |
| `Client/Patches/DebugPatches/ProcessSourceOcclusionPatch.cs:28` | `ProcessSourceOcclusionPatch` | atributo | `[PatchPrefix]` | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkingPatchGenerator.cs:17` | `BenchmarkingPatchGenerator` | alvo | `AccessTools.GetDeclaredMethods(type)` | Q09 §doc |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `Client/Components/DebugData.cs:19` | `DebugData` | campo | `BotFilter` | public static | Q09 §doc |
| `Client/Components/DebugData.cs:20` | `DebugData` | campo | `markerRadius` | private readonly static | Q09 §doc |
| `Client/Components/DebugData.cs:22` | `DebugData` | campo | `gizmos` | private | Q09 §doc |
| `Client/Components/DebugData.cs:24` | `DebugData` | propriedade | `jobAssignmentGizmoCount` | private | Q09 §doc |
| `Client/Components/DebugData.cs:27` | `DebugData` | método | `RegisterBot` | public | Q09 §doc |
| `Client/Components/DebugData.cs:41` | `DebugData` | método | `Awake` | protected | Q09 §doc |
| `Client/Components/DebugData.cs:55` | `DebugData` | método | `updateGuiStyles` | private | Q09 §doc |
| `Client/Components/DebugData.cs:57` | `DebugData` | método | `Update` | protected | Q09 §doc |
| `Client/Components/DebugData.cs:77` | `DebugData` | método | `OnGUI` | protected | Q09 §doc |
| `Client/Components/DebugData.cs:90` | `DebugData` | método | `removeUnneededGizmos` | private | Q09 §doc |
| `Client/Components/DebugData.cs:100` | `DebugData` | método | `loadAllPossibleJobAssignments` | private | Q09 §doc |
| `Client/Components/DebugData.cs:135` | `DebugData` | método | `addGizmosForQuestStep` | private | Q09 §doc |
| `Client/Components/DebugData.cs:145` | `DebugData` | método | `addGizmosForQuestWaypoint` | private | Q09 §doc |
| `Client/Components/DebugData.cs:154` | `DebugData` | método | `ValidateBotFilter` | private static | Q09 §doc |
| `Client/Components/PathRenderer.cs:15` | `PathRenderer` | campo | `paths` | private | Q09 §doc |
| `Client/Components/PathRenderer.cs:16` | `PathRenderer` | campo | `pathDictLock` | private | Q09 §doc |
| `Client/Components/PathRenderer.cs:18` | `PathRenderer` | método | `LateUpdate` | protected | Q09 §doc |
| `Client/Components/PathRenderer.cs:35` | `PathRenderer` | método | `Clear` | public | Q09 §doc |
| `Client/Components/PathRenderer.cs:49` | `PathRenderer` | método | `FindPath` | public | Q09 §doc |
| `Client/Components/PathRenderer.cs:62` | `PathRenderer` | método | `FindPaths` | public | Q09 §doc |
| `Client/Components/PathRenderer.cs:76` | `PathRenderer` | método | `AddOrUpdatePath` | public | Q09 §doc |
| `Client/Components/PathRenderer.cs:108` | `PathRenderer` | método | `RemovePath` | public | Q09 §doc |
| `Client/Components/PathRenderer.cs:125` | `PathRenderer` | método | `RemovePath` | public | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:18` | `DebugHelpers` | método | `ApplyOffset` | public static | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:20` | `DebugHelpers` | método | `IncreaseVector3ToMinSize` | public static | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:25` | `DebugHelpers` | método | `GetSpherePoints` | public static | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:30` | `DebugHelpers` | método | `GetEllipsoidPoints` | public static | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:58` | `DebugHelpers` | método | `GetBoundingBoxPoints` | public static | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:86` | `DebugHelpers` | método | `DrawPositionOutline` | public static | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:91` | `DebugHelpers` | método | `DrawPositionOutline` | public static | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:100` | `DebugHelpers` | método | `CreateGuiStyleBotOverlays` | public static | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:111` | `DebugHelpers` | método | `CreateGuiStylePlayerCoordinates` | public static | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:122` | `DebugHelpers` | método | `CreateSphere` | public static | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:133` | `DebugHelpers` | método | `GetDebugColor` | public static | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:143` | `DebugHelpers` | método | `GetDebugColor` | public static | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:154` | `DebugHelpers` | método | `GetDebugColor` | public static | Q09 §doc |
| `Client/Helpers/DebugHelpers.cs:179` | `DebugHelpers` | método | `CanDisplayDebugData` | public static | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:17` | `AbstractBotPathMarkerGizmo` | propriedade | `MarkerAndOverlay` | public | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:18` | `AbstractBotPathMarkerGizmo` | propriedade | `MarkerName` | public | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:19` | `AbstractBotPathMarkerGizmo` | propriedade | `MarkerColor` | public | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:21` | `AbstractBotPathMarkerGizmo` | campo | `BotOwner` | protected | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:22` | `AbstractBotPathMarkerGizmo` | campo | `BotObjectiveManager` | protected | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:24` | `AbstractBotPathMarkerGizmo` | propriedade | `IsActive` | public | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:25` | `AbstractBotPathMarkerGizmo` | propriedade | `MarkerRadius` | public | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:27` | `AbstractBotPathMarkerGizmo` | construtor | `AbstractBotPathMarkerGizmo` |  | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:46` | `AbstractBotPathMarkerGizmo` | método | `IsEnabled` | protected abstract | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:47` | `AbstractBotPathMarkerGizmo` | método | `HasValidPath` | protected abstract | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:48` | `AbstractBotPathMarkerGizmo` | método | `GetPosition` | protected abstract | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:49` | `AbstractBotPathMarkerGizmo` | método | `GetPathStatus` | protected abstract | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:51` | `AbstractBotPathMarkerGizmo` | método | `ReadyToDispose` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:53` | `AbstractBotPathMarkerGizmo` | método | `UpdateGUIStyle` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:59` | `AbstractBotPathMarkerGizmo` | método | `OnDispose` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:64` | `AbstractBotPathMarkerGizmo` | método | `SetActive` | public | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:69` | `AbstractBotPathMarkerGizmo` | método | `Destroy` | public | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:74` | `AbstractBotPathMarkerGizmo` | método | `OnUpdate` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:95` | `AbstractBotPathMarkerGizmo` | método | `shouldShow` | private | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:105` | `AbstractBotPathMarkerGizmo` | método | `createOverlayText` | private | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:119` | `AbstractBotPathMarkerGizmo` | método | `Draw` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:13` | `AbstractDebugGizmo` | propriedade | `UpdateInterval` | public | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:15` | `AbstractDebugGizmo` | campo | `updateTimer` | private | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:17` | `AbstractDebugGizmo` | propriedade | `LastUpdateElapsedTime` | public | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:19` | `AbstractDebugGizmo` | construtor | `AbstractDebugGizmo` |  | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:20` | `AbstractDebugGizmo` | construtor | `AbstractDebugGizmo` |  | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:22` | `AbstractDebugGizmo` | método | `UpdateGUIStyle` | public abstract | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:23` | `AbstractDebugGizmo` | método | `ReadyToDispose` | public abstract | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:24` | `AbstractDebugGizmo` | método | `Draw` | public abstract | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:25` | `AbstractDebugGizmo` | método | `OnUpdate` | protected abstract | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:26` | `AbstractDebugGizmo` | método | `OnDispose` | protected abstract | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:28` | `AbstractDebugGizmo` | método | `Dispose` | public | Q09 §doc |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:33` | `AbstractDebugGizmo` | método | `Update` | public | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:20` | `BotInfoGizmo` | propriedade | `Overlay` | public | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:22` | `BotInfoGizmo` | campo | `bot` | private | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:23` | `BotInfoGizmo` | campo | `botObjectiveManager` | private | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:24` | `BotInfoGizmo` | campo | `botQuestingDecisionMonitor` | private | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:26` | `BotInfoGizmo` | construtor | `BotInfoGizmo` |  | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:32` | `BotInfoGizmo` | método | `ReadyToDispose` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:34` | `BotInfoGizmo` | método | `UpdateGUIStyle` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:40` | `BotInfoGizmo` | método | `OnDispose` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:45` | `BotInfoGizmo` | método | `OnUpdate` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:66` | `BotInfoGizmo` | método | `updateOverlayText` | private | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:120` | `BotInfoGizmo` | método | `shouldShowPathStatus` | private | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:134` | `BotInfoGizmo` | método | `Draw` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:151` | `BotInfoGizmo` | método | `addDistanceToStaticText` | private | Q09 §doc |
| `Client/Models/DebugGizmos/BotObjectivePositionMarkerGizmo.cs:15` | `BotObjectivePositionMarkerGizmo` | construtor | `BotObjectivePositionMarkerGizmo` |  | Q09 §doc |
| `Client/Models/DebugGizmos/BotObjectivePositionMarkerGizmo.cs:20` | `BotObjectivePositionMarkerGizmo` | método | `IsEnabled` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotObjectivePositionMarkerGizmo.cs:21` | `BotObjectivePositionMarkerGizmo` | método | `HasValidPath` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotObjectivePositionMarkerGizmo.cs:22` | `BotObjectivePositionMarkerGizmo` | método | `GetPosition` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotObjectivePositionMarkerGizmo.cs:23` | `BotObjectivePositionMarkerGizmo` | método | `GetPathStatus` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathCurrentCornerMarkerGizmo.cs:14` | `BotPathCurrentCornerMarkerGizmo` | construtor | `BotPathCurrentCornerMarkerGizmo` |  | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathCurrentCornerMarkerGizmo.cs:19` | `BotPathCurrentCornerMarkerGizmo` | método | `IsEnabled` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathCurrentCornerMarkerGizmo.cs:21` | `BotPathCurrentCornerMarkerGizmo` | método | `HasValidPath` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathCurrentCornerMarkerGizmo.cs:40` | `BotPathCurrentCornerMarkerGizmo` | método | `GetPosition` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathCurrentCornerMarkerGizmo.cs:41` | `BotPathCurrentCornerMarkerGizmo` | método | `GetPathStatus` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathTargetMarkerGizmo.cs:14` | `BotPathTargetMarkerGizmo` | construtor | `BotPathTargetMarkerGizmo` |  | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathTargetMarkerGizmo.cs:19` | `BotPathTargetMarkerGizmo` | método | `IsEnabled` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathTargetMarkerGizmo.cs:21` | `BotPathTargetMarkerGizmo` | método | `HasValidPath` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathTargetMarkerGizmo.cs:54` | `BotPathTargetMarkerGizmo` | método | `GetPosition` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathTargetMarkerGizmo.cs:55` | `BotPathTargetMarkerGizmo` | método | `GetPathStatus` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:16` | `BotPathVisualizationGizmo` | campo | `pathOffset` | private static readonly | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:18` | `BotPathVisualizationGizmo` | propriedade | `PathColor` | public | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:20` | `BotPathVisualizationGizmo` | campo | `BotOwner` | protected | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:22` | `BotPathVisualizationGizmo` | campo | `pathName` | private | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:23` | `BotPathVisualizationGizmo` | campo | `botPathRendering` | private | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:24` | `BotPathVisualizationGizmo` | campo | `pathRenderer` | private | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:26` | `BotPathVisualizationGizmo` | construtor | `BotPathVisualizationGizmo` |  | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:35` | `BotPathVisualizationGizmo` | método | `init` | private | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:44` | `BotPathVisualizationGizmo` | método | `Draw` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:46` | `BotPathVisualizationGizmo` | método | `ReadyToDispose` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:48` | `BotPathVisualizationGizmo` | método | `UpdateGUIStyle` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:50` | `BotPathVisualizationGizmo` | método | `OnDispose` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:52` | `BotPathVisualizationGizmo` | método | `OnUpdate` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:65` | `BotPathVisualizationGizmo` | método | `Disable` | public | Q09 §doc |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:70` | `BotPathVisualizationGizmo` | método | `getBotPath` | private | Q09 §doc |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:12` | `DebugMarkerWithOverlay` | propriedade | `Marker` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:13` | `DebugMarkerWithOverlay` | propriedade | `Overlay` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:14` | `DebugMarkerWithOverlay` | propriedade | `Position` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:15` | `DebugMarkerWithOverlay` | propriedade | `MarkerRadius` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:17` | `DebugMarkerWithOverlay` | propriedade | `HasMarker` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:18` | `DebugMarkerWithOverlay` | propriedade | `IsActive` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:20` | `DebugMarkerWithOverlay` | construtor | `DebugMarkerWithOverlay` |  | Q09 §doc |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:26` | `DebugMarkerWithOverlay` | construtor | `DebugMarkerWithOverlay` |  | Q09 §doc |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:32` | `DebugMarkerWithOverlay` | método | `Dispose` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:37` | `DebugMarkerWithOverlay` | método | `SetActive` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:45` | `DebugMarkerWithOverlay` | método | `Destroy` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:54` | `DebugMarkerWithOverlay` | método | `DrawOverlay` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:15` | `GizmoPositionRequestParams` | campo | `ScreenPosition` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:16` | `GizmoPositionRequestParams` | campo | `CorrectedScreenPosition` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:17` | `GizmoPositionRequestParams` | campo | `GuiSize` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:19` | `GizmoPositionRequestParams` | construtor | `GizmoPositionRequestParams` |  | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:27` | `DebugOverlay` | propriedade | `GuiContent` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:28` | `DebugOverlay` | propriedade | `GuiStyle` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:29` | `DebugOverlay` | propriedade | `StaticText` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:31` | `DebugOverlay` | campo | `_screenScale` | private static | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:32` | `DebugOverlay` | campo | `_nextCheckScreenTime` | private static | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:34` | `DebugOverlay` | campo | `getGuiStyle` | private | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:36` | `DebugOverlay` | construtor | `DebugOverlay` |  | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:42` | `DebugOverlay` | construtor | `DebugOverlay` |  | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:47` | `DebugOverlay` | método | `Dispose` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:49` | `DebugOverlay` | método | `Draw` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:54` | `DebugOverlay` | método | `Draw` | public | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:65` | `DebugOverlay` | método | `draw_Internal` | private | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:85` | `DebugOverlay` | método | `getScreenScale` | private static | Q09 §doc |
| `Client/Models/DebugGizmos/DebugOverlay.cs:96` | `DebugOverlay` | método | `getStandardGizmoPosition` | private | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:17` | `JobAssignmentGizmo` | campo | `overlayHeightOffset` | private static readonly | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:19` | `JobAssignmentGizmo` | propriedade | `MarkerAndOverlay` | public | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:20` | `JobAssignmentGizmo` | propriedade | `Distance` | public | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:21` | `JobAssignmentGizmo` | propriedade | `MarkerColor` | public | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:23` | `JobAssignmentGizmo` | campo | `jobAssignment` | private | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:25` | `JobAssignmentGizmo` | propriedade | `IsActive` | public | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:27` | `JobAssignmentGizmo` | construtor | `JobAssignmentGizmo` |  | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:42` | `JobAssignmentGizmo` | método | `ReadyToDispose` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:44` | `JobAssignmentGizmo` | método | `UpdateGUIStyle` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:50` | `JobAssignmentGizmo` | método | `OnDispose` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:55` | `JobAssignmentGizmo` | método | `SetActive` | public | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:60` | `JobAssignmentGizmo` | método | `Destroy` | public | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:65` | `JobAssignmentGizmo` | método | `OnUpdate` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:71` | `JobAssignmentGizmo` | método | `updateVisibility` | private | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:80` | `JobAssignmentGizmo` | método | `updateDistance` | private | Q09 §doc |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:93` | `JobAssignmentGizmo` | método | `Draw` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:15` | `PlayerCoordinatesGizmo` | propriedade | `Overlay` | public | Q09 §doc |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:17` | `PlayerCoordinatesGizmo` | construtor | `PlayerCoordinatesGizmo` |  | Q09 §doc |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:22` | `PlayerCoordinatesGizmo` | método | `ReadyToDispose` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:24` | `PlayerCoordinatesGizmo` | método | `OnDispose` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:29` | `PlayerCoordinatesGizmo` | método | `OnUpdate` | protected override | Q09 §doc |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:31` | `PlayerCoordinatesGizmo` | método | `UpdateGUIStyle` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:37` | `PlayerCoordinatesGizmo` | método | `Draw` | public override | Q09 §doc |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:54` | `PlayerCoordinatesGizmo` | método | `getGizmoPosition` | private | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:13` | `PathVisualizationData` | propriedade | `PathName` | public | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:14` | `PathVisualizationData` | propriedade | `LineColor` | public | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:15` | `PathVisualizationData` | propriedade | `LineThickness` | public | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:17` | `PathVisualizationData` | campo | `pathData` | private | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:18` | `PathVisualizationData` | campo | `lineRenderer` | private | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:19` | `PathVisualizationData` | campo | `lineRendererLockObj` | private static | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:36` | `PathVisualizationData` | construtor | `PathVisualizationData` |  | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:41` | `PathVisualizationData` | construtor | `PathVisualizationData` |  | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:46` | `PathVisualizationData` | construtor | `PathVisualizationData` |  | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:51` | `PathVisualizationData` | construtor | `PathVisualizationData` |  | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:56` | `PathVisualizationData` | método | `Update` | public | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:83` | `PathVisualizationData` | método | `Erase` | public | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:94` | `PathVisualizationData` | método | `Clear` | public | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:103` | `PathVisualizationData` | método | `Replace` | public | Q09 §doc |
| `Client/Models/Pathing/PathVisualizationData.cs:110` | `PathVisualizationData` | método | `ChangeName` | public | Q09 §doc |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:15` | `HandleFinishedTaskPatch` | método | `GetTargetMethod` | protected override | Q09 §doc |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:26` | `HandleFinishedTaskPatch` | método | `PatchPrefix` | protected static | Q09 §doc |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:31` | `HandleFinishedTaskPatch2` | método | `GetTargetMethod` | protected override | Q09 §doc |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:42` | `HandleFinishedTaskPatch2` | método | `PatchPrefix` | protected static | Q09 §doc |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:47` | `AbstractHandleFinishedTaskPatch` | método | `LogException` | protected static | Q09 §doc |
| `Client/Patches/DebugPatches/ProcessSourceOcclusionPatch.cs:18` | `ProcessSourceOcclusionPatch` | método | `GetTargetMethod` | protected override | Q09 §doc |
| `Client/Patches/DebugPatches/ProcessSourceOcclusionPatch.cs:29` | `ProcessSourceOcclusionPatch` | método | `PatchPrefix` | protected static | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:21` | `Benchmark` | propriedade | `Status` | public | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:22` | `Benchmark` | propriedade | `Method` | public | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:23` | `Benchmark` | propriedade | `StartingMemory` | public | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:24` | `Benchmark` | propriedade | `EndingMemory` | public | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:26` | `Benchmark` | campo | `_benchmarkStopwatch` | private | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:28` | `Benchmark` | propriedade | `IsRunning` | public | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:30` | `Benchmark` | construtor | `Benchmark` |  | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:35` | `Benchmark` | método | `Start` | public | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:48` | `Benchmark` | método | `Stop` | public | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:59` | `Benchmark` | método | `Stop_Internal` | private | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:65` | `Benchmark` | método | `Abort` | public | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:76` | `Benchmark` | método | `AbortIfRunning` | public | Q09 §doc |
| `Client/Utils/Benchmarking/Benchmark.cs:84` | `Benchmark` | método | `GetResult` | public | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:11` | `BenchmarkResult` | propriedade | `OverallTime` | public | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:12` | `BenchmarkResult` | propriedade | `Method` | public | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:13` | `BenchmarkResult` | propriedade | `StartingMemory` | public | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:14` | `BenchmarkResult` | propriedade | `EndingMemory` | public | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:16` | `BenchmarkResult` | campo | `_benchmarkTimer` | private | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:17` | `BenchmarkResult` | campo | `_elapsedMilliseconds` | private | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:19` | `BenchmarkResult` | propriedade | `MemoryAllocated` | public | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:21` | `BenchmarkResult` | construtor | `BenchmarkResult` |  | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:30` | `BenchmarkResult` | método | `GetElapsedMilliseconds` | public | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:40` | `BenchmarkResult` | método | `GetMethodName` | public | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs:14` | `BenchmarkService` | propriedade | `ShowDebugMessages` | public static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs:16` | `BenchmarkService` | campo | `_overallStopwatch` | private static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs:17` | `BenchmarkService` | campo | `_activeBenchmarks` | private static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs:18` | `BenchmarkService` | campo | `_results` | private static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs:20` | `BenchmarkService` | método | `GetOverallElapsedTime` | public static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs:21` | `BenchmarkService` | método | `GetCurrentlyAllocatedMemory` | public static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs:23` | `BenchmarkService` | método | `IsBenchmarkRunning` | public static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs:28` | `BenchmarkService` | método | `Start` | public static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs:44` | `BenchmarkService` | método | `Stop` | public static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs:63` | `BenchmarkService` | método | `AddNewBenchmark` | private static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs:78` | `BenchmarkService` | método | `AbortAllRunningBenchmarks` | private static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs:86` | `BenchmarkService` | método | `LogAllBenchmarksAndReset` | public static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkService.cs:111` | `BenchmarkService` | método | `CreateBenchmarkingLogText` | private static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkingPatchGenerator.cs:12` | `BenchmarkingPatchGenerator` | método | `TargetMethods` | protected static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkingPatchGenerator.cs:28` | `BenchmarkingPatchGenerator` | método | `Prefix` | protected static | Q09 §doc |
| `Client/Utils/Benchmarking/BenchmarkingPatchGenerator.cs:31` | `BenchmarkingPatchGenerator` | método | `Postfix` | protected static | Q09 §doc |
| `Server/Helpers/DebugHelpers.cs:7` | `DebugHelpers` | método | `IsReleaseBuild` | public static | Q09 §doc |
| `Server/Helpers/DebugHelpers.cs:9` | `DebugHelpers` | método | `IsDebugConfiguration` | public static | Q09 §doc |
| `Tests/Common/FileLocationTests.cs:5` | `FileLocationTests` | campo | `modMetadata` | private | Q09 §doc |
| `Tests/Common/FileLocationTests.cs:8` | `FileLocationTests` | método | `Setup` | public | Q09 §doc |
| `Tests/Common/FileLocationTests.cs:14` | `FileLocationTests` | método | `EnsureEftExecutableExists` | public | Q09 §doc |
| `Tests/Server/BuildPropertyTests.cs:7` | `BuildPropertyTests` | campo | `modMetadata` | private | Q09 §doc |
| `Tests/Server/BuildPropertyTests.cs:10` | `BuildPropertyTests` | método | `Setup` | public | Q09 §doc |
| `Tests/Server/BuildPropertyTests.cs:16` | `BuildPropertyTests` | método | `CheckModTitle` | public | Q09 §doc |
| `Tests/Server/BuildPropertyTests.cs:26` | `BuildPropertyTests` | método | `CheckAssemblyVersion` | public | Q09 §doc |
| `Tests/Server/Internal/DI.cs:15` | `DI` | campo | `_serviceProvider` | private static | Q09 §doc |
| `Tests/Server/Internal/DI.cs:17` | `DI` | campo | `_instance` | private static | Q09 §doc |
| `Tests/Server/Internal/DI.cs:19` | `DI` | construtor | `DI` |  | Q09 §doc |
| `Tests/Server/Internal/DI.cs:24` | `DI` | método | `GetInstance` | public static | Q09 §doc |
| `Tests/Server/Internal/DI.cs:29` | `DI` | método | `ConfigureServices` | private | Q09 §doc |
| `Tests/Server/Internal/DI.cs:61` | `DI` | método | `GetService` | public | Q09 §doc |
| `Tests/Server/Internal/MockConfigUtil.cs:13` | `MockConfigUtil` | campo | `_configFileDirectory` | private | Q09 §doc |
| `Tests/Server/Internal/MockConfigUtil.cs:27` | `MockConfigUtil` | construtor | `MockConfigUtil` |  | Q09 §doc |
| `Tests/Server/Internal/MockConfigUtil.cs:29` | `MockConfigUtil` | método | `GetConfigFileDirectory` | private | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs:14` | `MockLogger` | método | `LogWithColor` | public | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs:19` | `MockLogger` | método | `Success` | public | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs:24` | `MockLogger` | método | `Error` | public | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs:29` | `MockLogger` | método | `Warning` | public | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs:34` | `MockLogger` | método | `Info` | public | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs:39` | `MockLogger` | método | `Debug` | public | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs:44` | `MockLogger` | método | `Critical` | public | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs:49` | `MockLogger` | método | `Log` | public | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs:60` | `MockLogger` | método | `WriteToLogFile` | public | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs:65` | `MockLogger` | método | `IsLogEnabled` | public | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs:70` | `MockLogger` | método | `DumpAndStop` | public | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs:75` | `MockLogger` | método | `LogWithColor` | public | Q09 §doc |
| `Tests/Server/Internal/MockLogger.cs:80` | `MockLogger` | método | `WriteToLogFile` | public | Q09 §doc |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:12` | `RunFromSptInstallDirectoryService` | campo | `RELATIVE_PATH_TO_SPT_INSTALL_DIRECTORY` | private const | Q09 §doc |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:14` | `RunFromSptInstallDirectoryService` | campo | `_cd` | private static | Q09 §doc |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:28` | `RunFromSptInstallDirectoryService` | campo | `_pathToSptInstallDirectory` | private static | Q09 §doc |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:42` | `RunFromSptInstallDirectoryService` | método | `RunFromSptInstallDirectory` | public static | Q09 §doc |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:49` | `RunFromSptInstallDirectoryService` | método | `RunFromSptInstallDirectory` | public static | Q09 §doc |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:58` | `RunFromSptInstallDirectoryService` | método | `GetPathToSptInstallDirectory` | private static | Q09 §doc |
