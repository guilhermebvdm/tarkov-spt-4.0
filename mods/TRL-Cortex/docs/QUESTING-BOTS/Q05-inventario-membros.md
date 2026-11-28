# Inventário — QuestingBots 0.11.0 — Q05

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **23** · Linhas: **3512**
- Tipos: **24**
- Ocorrências de patch (atributos + alvos): **4**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs` | 207 | AbstractInteractWithNearbyDoorsActio| Q05 | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs` | 315 | AbstractWorldInteractiveObjectInteractionActio| Q05 | Q05 §doc |
| `Client/BotLogic/Objective/AmbushAction.cs` | 109 | AmbushActio| Q05 | Q05 §doc |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs` | 176 | BotObjectiveLaye| Q05 | Q05 §doc |
| `Client/BotLogic/Objective/CloseNearbyDoorsAction.cs` | 15 | CloseNearbyDoorsActio| Q05 | Q05 §doc |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs` | 292 | GoToObjectiveActio| Q05 | Q05 §doc |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs` | 94 | HoldAtObjectiveActio| Q05 | Q05 §doc |
| `Client/BotLogic/Objective/OpenNearbyDoorsAction.cs` | 15 | OpenNearbyDoorsActio| Q05 | Q05 §doc |
| `Client/BotLogic/Objective/PlantItemAction.cs` | 74 | PlantItemActio| Q05 | Q05 §doc |
| `Client/BotLogic/Objective/SnipeAction.cs` | 17 | SnipeActio| Q05 | Q05 §doc |
| `Client/BotLogic/Objective/TeleportAction.cs` | 140 | TeleportActio| Q05 | Q05 §doc |
| `Client/BotLogic/Objective/ToggleSwitchAction.cs` | 122 | ToggleSwitchActio| Q05 | Q05 §doc |
| `Client/BotLogic/Objective/UnlockDoorAction.cs` | 171 | UnlockDoorActio| Q05 | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs` | 507 | BotObjectiveManage| Q05 | Q05 §doc |
| `Client/Components/QuestPathFinder.cs` | 212 | QuestPathFinde| Q05 | Q05 §doc |
| `Client/Controllers/BotObjectiveManagerFactory.cs` | 45 | BotObjectiveManagerFactor| Q05 | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs` | 168 | BotPathingHelper| Q05 | Q05 §doc |
| `Client/Helpers/InteractiveObjectHelpers.cs` | 251 | InteractiveObjectHelper| Q05 | Q05 §doc |
| `Client/Helpers/NavMeshHelpers.cs` | 94 | NavMeshHelper| Q05 | Q05 §doc |
| `Client/Models/BotSprintingController.cs` | 82 | BotSprintingControlle| Q05 | Q05 §doc |
| `Client/Models/Pathing/BotPathData.cs` | 197 | BotPathUpdateNeededReason, BotPathDat| Q05 | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs` | 176 | StaticPathDat| Q05 | Q05 §doc |
| `Client/Patches/BotOwnerSprintPatch.cs` | 33 | BotOwnerSprintPatc| Q05 | Q05 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:16` | class | `AbstractInteractWithNearbyDoorsAction` | public abstract | BehaviorExtensions.GoToPositionAbstractAction | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:15` | class | `AbstractWorldInteractiveObjectInteractionAction` | public abstract | BehaviorExtensions.GoToPositionAbstractAction | Q05 §doc |
| `Client/BotLogic/Objective/AmbushAction.cs:11` | class | `AmbushAction` | public | BehaviorExtensions.GoToPositionAbstractAction | Q05 §doc |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs:16` | class | `BotObjectiveLayer` | internal | CustomLayerForQuesting | Q05 §doc |
| `Client/BotLogic/Objective/CloseNearbyDoorsAction.cs:8` | class | `CloseNearbyDoorsAction` | internal | AbstractInteractWithNearbyDoorsAction | Q05 §doc |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:17` | class | `GoToObjectiveAction` | internal | BehaviorExtensions.GoToPositionAbstractAction | Q05 §doc |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs:13` | class | `HoldAtObjectiveAction` | public | BehaviorExtensions.GoToPositionAbstractAction | Q05 §doc |
| `Client/BotLogic/Objective/OpenNearbyDoorsAction.cs:8` | class | `OpenNearbyDoorsAction` | public | AbstractInteractWithNearbyDoorsAction | Q05 §doc |
| `Client/BotLogic/Objective/PlantItemAction.cs:10` | class | `PlantItemAction` | public | BehaviorExtensions.GoToPositionAbstractAction | Q05 §doc |
| `Client/BotLogic/Objective/SnipeAction.cs:10` | class | `SnipeAction` | public | AmbushAction | Q05 §doc |
| `Client/BotLogic/Objective/TeleportAction.cs:13` | class | `TeleportAction` | public | BehaviorExtensions.GoToPositionAbstractAction | Q05 §doc |
| `Client/BotLogic/Objective/ToggleSwitchAction.cs:13` | class | `ToggleSwitchAction` | public | AbstractWorldInteractiveObjectInteractionAction | Q05 §doc |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:14` | class | `UnlockDoorAction` | public | AbstractWorldInteractiveObjectInteractionAction | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:22` | class | `BotObjectiveManager` | public | BehaviorExtensions.MonoBehaviourDelayedUpdate | Q05 §doc |
| `Client/Components/QuestPathFinder.cs:15` | class | `QuestPathFinder` | public |  | Q05 §doc |
| `Client/Controllers/BotObjectiveManagerFactory.cs:10` | class | `BotObjectiveManagerFactory` | public static |  | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:14` | class | `BotPathingHelpers` | public static |  | Q05 §doc |
| `Client/Helpers/InteractiveObjectHelpers.cs:15` | class | `InteractiveObjectHelpers` | public static |  | Q05 §doc |
| `Client/Helpers/NavMeshHelpers.cs:14` | class | `NavMeshHelpers` | public static |  | Q05 §doc |
| `Client/Models/BotSprintingController.cs:13` | class | `BotSprintingController` | public |  | Q05 §doc |
| `Client/Models/Pathing/BotPathData.cs:15` | enum | `BotPathUpdateNeededReason` | public |  | Q05 §doc |
| `Client/Models/Pathing/BotPathData.cs:25` | class | `BotPathData` | public | StaticPathData | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:13` | class | `StaticPathData` | public | ICloneable | Q05 §doc |
| `Client/Patches/BotOwnerSprintPatch.cs:13` | class | `BotOwnerSprintPatch` | public | ModulePatch | Q05 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Client/Helpers/BotPathingHelpers.cs:16` | `BotPathingHelpers` | alvo | `AccessTools.Field(typeof(BotCurrentPathAbstractClass), "Vector3_0")` | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:17` | `BotPathingHelpers` | alvo | `AccessTools.Field(typeof(BotCurrentPathAbstractClass), "Int_0")` | Q05 §doc |
| `Client/Patches/BotOwnerSprintPatch.cs:17` | `BotOwnerSprintPatch` | alvo | `typeof(BotOwner).GetMethod(nameof(BotOwner.Sprint), BindingFlags.Public \| BindingFlags.Instance)` | Q05 §doc |
| `Client/Patches/BotOwnerSprintPatch.cs:20` | `BotOwnerSprintPatch` | atributo | `[PatchPrefix]` | Q05 §doc |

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
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:18` | `AbstractInteractWithNearbyDoorsAction` | campo | `desiredInteractionType` | private | Q05 §doc |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:19` | `AbstractInteractWithNearbyDoorsAction` | campo | `interactIfLocked` | private | Q05 §doc |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:21` | `AbstractInteractWithNearbyDoorsAction` | campo | `nearbyDoors` | private | Q05 §doc |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:22` | `AbstractInteractWithNearbyDoorsAction` | campo | `targetDoor` | private | Q05 §doc |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:23` | `AbstractInteractWithNearbyDoorsAction` | campo | `interactionPosition` | private | Q05 §doc |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:24` | `AbstractInteractWithNearbyDoorsAction` | campo | `wasStuck` | private | Q05 §doc |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:26` | `AbstractInteractWithNearbyDoorsAction` | construtor | `AbstractInteractWithNearbyDoorsAction` |  | Q05 §doc |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:32` | `AbstractInteractWithNearbyDoorsAction` | método | `Start` | public override | Q05 §doc |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:43` | `AbstractInteractWithNearbyDoorsAction` | método | `Stop` | public override | Q05 §doc |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:50` | `AbstractInteractWithNearbyDoorsAction` | método | `Update` | public override | Q05 §doc |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:132` | `AbstractInteractWithNearbyDoorsAction` | método | `tryGoToPosition` | private | Q05 §doc |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:159` | `AbstractInteractWithNearbyDoorsAction` | método | `tryUpdateTargetDoor` | private | Q05 §doc |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:181` | `AbstractInteractWithNearbyDoorsAction` | método | `tryFindNextOpenDoor` | private | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:17` | `AbstractWorldInteractiveObjectInteractionAction` | campo | `FAKE_STASH_NAME` | private const | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:19` | `AbstractWorldInteractiveObjectInteractionAction` | propriedade | `DesiredInteractionType` | protected | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:20` | `AbstractWorldInteractiveObjectInteractionAction` | propriedade | `DesiredWorldInteractiveObject` | protected | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:22` | `AbstractWorldInteractiveObjectInteractionAction` | campo | `interactIfLocked` | private | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:23` | `AbstractWorldInteractiveObjectInteractionAction` | campo | `random` | private | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:24` | `AbstractWorldInteractiveObjectInteractionAction` | campo | `keyComponent` | private | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:25` | `AbstractWorldInteractiveObjectInteractionAction` | campo | `bundleLoader` | private | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:26` | `AbstractWorldInteractiveObjectInteractionAction` | campo | `wasStuck` | private | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:39` | `AbstractWorldInteractiveObjectInteractionAction` | construtor | `AbstractWorldInteractiveObjectInteractionAction` |  | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:45` | `AbstractWorldInteractiveObjectInteractionAction` | método | `Start` | public override | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:52` | `AbstractWorldInteractiveObjectInteractionAction` | método | `Stop` | public override | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:59` | `AbstractWorldInteractiveObjectInteractionAction` | método | `WorldInteractiveObjectExistsForQuestStep` | protected | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:71` | `AbstractWorldInteractiveObjectInteractionAction` | método | `DoesWorldInteractiveObjectNeedToBeUnlocked` | protected | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:110` | `AbstractWorldInteractiveObjectInteractionAction` | método | `DoesWorldInteractiveObjectNeedToBeBreached` | protected | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:131` | `AbstractWorldInteractiveObjectInteractionAction` | método | `IsWorldInteractiveObjectAllowedToBeUnlocked` | protected | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:160` | `AbstractWorldInteractiveObjectInteractionAction` | método | `DoesBotHaveCorrectKey` | protected | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:172` | `AbstractWorldInteractiveObjectInteractionAction` | método | `TryGiveKeyToBot` | protected | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:197` | `AbstractWorldInteractiveObjectInteractionAction` | método | `MustWaitForKeyBundleToLoad` | protected | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:242` | `AbstractWorldInteractiveObjectInteractionAction` | método | `TryGoToWorldInteractiveObject` | protected | Q05 §doc |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:284` | `AbstractWorldInteractiveObjectInteractionAction` | método | `TryExecuteInteraction` | protected | Q05 §doc |
| `Client/BotLogic/Objective/AmbushAction.cs:13` | `AmbushAction` | campo | `allowedToIgnoreHearing` | private | Q05 §doc |
| `Client/BotLogic/Objective/AmbushAction.cs:14` | `AmbushAction` | campo | `isIgnoringHearing` | private | Q05 §doc |
| `Client/BotLogic/Objective/AmbushAction.cs:16` | `AmbushAction` | construtor | `AmbushAction` |  | Q05 §doc |
| `Client/BotLogic/Objective/AmbushAction.cs:21` | `AmbushAction` | construtor | `AmbushAction` |  | Q05 §doc |
| `Client/BotLogic/Objective/AmbushAction.cs:26` | `AmbushAction` | método | `Start` | public override | Q05 §doc |
| `Client/BotLogic/Objective/AmbushAction.cs:35` | `AmbushAction` | método | `Stop` | public override | Q05 §doc |
| `Client/BotLogic/Objective/AmbushAction.cs:51` | `AmbushAction` | método | `Update` | public override | Q05 §doc |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs:18` | `BotObjectiveLayer` | construtor | `BotObjectiveLayer` |  | Q05 §doc |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs:23` | `BotObjectiveLayer` | método | `GetName` | public override | Q05 §doc |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs:28` | `BotObjectiveLayer` | método | `GetNextAction` | public override | Q05 §doc |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs:33` | `BotObjectiveLayer` | método | `IsCurrentActionEnding` | public override | Q05 §doc |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs:38` | `BotObjectiveLayer` | método | `IsActive` | public override | Q05 §doc |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs:80` | `BotObjectiveLayer` | método | `trySetNextAction` | private | Q05 §doc |
| `Client/BotLogic/Objective/CloseNearbyDoorsAction.cs:10` | `CloseNearbyDoorsAction` | construtor | `CloseNearbyDoorsAction` |  | Q05 §doc |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:19` | `GoToObjectiveAction` | campo | `wasStuck` | private | Q05 §doc |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:20` | `GoToObjectiveAction` | campo | `unlockDebounceTimer` | private | Q05 §doc |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:22` | `GoToObjectiveAction` | propriedade | `unlockDebounceTime` | private | Q05 §doc |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:24` | `GoToObjectiveAction` | construtor | `GoToObjectiveAction` |  | Q05 §doc |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:29` | `GoToObjectiveAction` | método | `Start` | public override | Q05 §doc |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:34` | `GoToObjectiveAction` | método | `Stop` | public override | Q05 §doc |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:39` | `GoToObjectiveAction` | método | `Update` | public override | Q05 §doc |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:113` | `GoToObjectiveAction` | método | `tryMoveToObjective` | private | Q05 §doc |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:218` | `GoToObjectiveAction` | método | `isAllowedToUnlockDoors` | private | Q05 §doc |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:251` | `GoToObjectiveAction` | método | `tryFindLockedDoorToOpen` | private | Q05 §doc |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:274` | `GoToObjectiveAction` | método | `ensureRequiredDoorIsOpen` | private | Q05 §doc |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs:15` | `HoldAtObjectiveAction` | campo | `maxWanderDistance` | private | Q05 §doc |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs:16` | `HoldAtObjectiveAction` | campo | `wasStuck` | private | Q05 §doc |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs:18` | `HoldAtObjectiveAction` | construtor | `HoldAtObjectiveAction` |  | Q05 §doc |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs:23` | `HoldAtObjectiveAction` | método | `Start` | public override | Q05 §doc |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs:35` | `HoldAtObjectiveAction` | método | `Stop` | public override | Q05 §doc |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs:44` | `HoldAtObjectiveAction` | método | `Update` | public override | Q05 §doc |
| `Client/BotLogic/Objective/OpenNearbyDoorsAction.cs:10` | `OpenNearbyDoorsAction` | construtor | `OpenNearbyDoorsAction` |  | Q05 §doc |
| `Client/BotLogic/Objective/PlantItemAction.cs:12` | `PlantItemAction` | construtor | `PlantItemAction` |  | Q05 §doc |
| `Client/BotLogic/Objective/PlantItemAction.cs:17` | `PlantItemAction` | método | `Start` | public override | Q05 §doc |
| `Client/BotLogic/Objective/PlantItemAction.cs:24` | `PlantItemAction` | método | `Stop` | public override | Q05 §doc |
| `Client/BotLogic/Objective/PlantItemAction.cs:31` | `PlantItemAction` | método | `Update` | public override | Q05 §doc |
| `Client/BotLogic/Objective/SnipeAction.cs:12` | `SnipeAction` | construtor | `SnipeAction` |  | Q05 §doc |
| `Client/BotLogic/Objective/TeleportAction.cs:15` | `TeleportAction` | campo | `teleportTargetPosition` | private | Q05 §doc |
| `Client/BotLogic/Objective/TeleportAction.cs:16` | `TeleportAction` | campo | `wasStuck` | private | Q05 §doc |
| `Client/BotLogic/Objective/TeleportAction.cs:18` | `TeleportAction` | construtor | `TeleportAction` |  | Q05 §doc |
| `Client/BotLogic/Objective/TeleportAction.cs:23` | `TeleportAction` | método | `Start` | public override | Q05 §doc |
| `Client/BotLogic/Objective/TeleportAction.cs:45` | `TeleportAction` | método | `Stop` | public override | Q05 §doc |
| `Client/BotLogic/Objective/TeleportAction.cs:52` | `TeleportAction` | método | `Update` | public override | Q05 §doc |
| `Client/BotLogic/Objective/TeleportAction.cs:113` | `TeleportAction` | método | `tryGoToPosition` | private | Q05 §doc |
| `Client/BotLogic/Objective/ToggleSwitchAction.cs:15` | `ToggleSwitchAction` | construtor | `ToggleSwitchAction` |  | Q05 §doc |
| `Client/BotLogic/Objective/ToggleSwitchAction.cs:20` | `ToggleSwitchAction` | método | `Start` | public override | Q05 §doc |
| `Client/BotLogic/Objective/ToggleSwitchAction.cs:54` | `ToggleSwitchAction` | método | `Stop` | public override | Q05 §doc |
| `Client/BotLogic/Objective/ToggleSwitchAction.cs:59` | `ToggleSwitchAction` | método | `Update` | public override | Q05 §doc |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:16` | `UnlockDoorAction` | campo | `interactionPosition` | private | Q05 §doc |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:18` | `UnlockDoorAction` | construtor | `UnlockDoorAction` |  | Q05 §doc |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:23` | `UnlockDoorAction` | método | `Start` | public override | Q05 §doc |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:65` | `UnlockDoorAction` | método | `Stop` | public override | Q05 §doc |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:70` | `UnlockDoorAction` | método | `Update` | public override | Q05 §doc |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:138` | `UnlockDoorAction` | método | `InteractionComplete` | private | Q05 §doc |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:154` | `UnlockDoorAction` | método | `GetDoorInteractionPosition` | private | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:24` | `BotObjectiveManager` | propriedade | `IsInitialized` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:25` | `BotObjectiveManager` | propriedade | `IsQuestingAllowed` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:26` | `BotObjectiveManager` | propriedade | `StuckCount` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:27` | `BotObjectiveManager` | propriedade | `PauseRequest` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:28` | `BotObjectiveManager` | propriedade | `BotSprintingController` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:29` | `BotObjectiveManager` | propriedade | `BotMonitor` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:30` | `BotObjectiveManager` | propriedade | `BotPath` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:31` | `BotObjectiveManager` | propriedade | `DoorToOpen` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:32` | `BotObjectiveManager` | propriedade | `LastCorner` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:34` | `BotObjectiveManager` | campo | `botOwner` | private | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:35` | `BotObjectiveManager` | campo | `assignment` | private | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:36` | `BotObjectiveManager` | campo | `lastAssignment` | private | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:37` | `BotObjectiveManager` | campo | `exfiltrationPoint` | private | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:38` | `BotObjectiveManager` | campo | `timeSpentAtObjectiveTimer` | private | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:39` | `BotObjectiveManager` | campo | `botQuestBuilder` | private | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:41` | `BotObjectiveManager` | propriedade | `Position` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:42` | `BotObjectiveManager` | propriedade | `LookToPosition` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:43` | `BotObjectiveManager` | propriedade | `TargetPosition` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:44` | `BotObjectiveManager` | propriedade | `IsJobAssignmentActive` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:45` | `BotObjectiveManager` | propriedade | `HasTeleportingAssignment` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:46` | `BotObjectiveManager` | propriedade | `HasCompletePath` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:47` | `BotObjectiveManager` | propriedade | `DoorIDToUnlockForObjective` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:48` | `BotObjectiveManager` | propriedade | `InteractionPositionForDoorToUnlockForObjective` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:49` | `BotObjectiveManager` | propriedade | `MustUnlockDoor` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:50` | `BotObjectiveManager` | propriedade | `CurrentQuestAction` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:51` | `BotObjectiveManager` | propriedade | `MinElapsedActionTime` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:52` | `BotObjectiveManager` | propriedade | `ChanceOfHavingKey` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:53` | `BotObjectiveManager` | propriedade | `MaxDistanceForCurrentStep` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:54` | `BotObjectiveManager` | propriedade | `IgnoreHearing` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:55` | `BotObjectiveManager` | propriedade | `ForceUnlock` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:56` | `BotObjectiveManager` | propriedade | `PrioritizeQuestingOverFollowing` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:57` | `BotObjectiveManager` | propriedade | `WaitTimeAfterCompleting` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:59` | `BotObjectiveManager` | propriedade | `TimeSpentAtObjective` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:60` | `BotObjectiveManager` | propriedade | `DistanceToObjective` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:61` | `BotObjectiveManager` | propriedade | `DistanceFromLastObjective` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:63` | `BotObjectiveManager` | método | `IsCloseToObjective` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:64` | `BotObjectiveManager` | método | `IsCloseToObjective` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:66` | `BotObjectiveManager` | método | `StartJobAssigment` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:67` | `BotObjectiveManager` | método | `ReportIncompletePath` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:68` | `BotObjectiveManager` | método | `RetryPath` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:70` | `BotObjectiveManager` | método | `TimeSinceJobAssigmentStarted` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:72` | `BotObjectiveManager` | método | `ToString` | public override | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:83` | `BotObjectiveManager` | método | `Init` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:118` | `BotObjectiveManager` | método | `updateBotType` | private | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:152` | `BotObjectiveManager` | método | `Update` | protected | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:233` | `BotObjectiveManager` | método | `CloneCurrentJobAssignment` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:241` | `BotObjectiveManager` | método | `SetObjective` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:264` | `BotObjectiveManager` | método | `CompleteObjective` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:288` | `BotObjectiveManager` | método | `FailObjective` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:293` | `BotObjectiveManager` | método | `TryChangeObjective` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:314` | `BotObjectiveManager` | método | `UnlockDoor` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:319` | `BotObjectiveManager` | método | `DoorIsUnlocked` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:324` | `BotObjectiveManager` | método | `StopQuesting` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:330` | `BotObjectiveManager` | método | `CanSprintToObjective` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:365` | `BotObjectiveManager` | método | `IsAllowedToTakeABreak` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:384` | `BotObjectiveManager` | método | `IsAllowedToInvestigate` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:401` | `BotObjectiveManager` | método | `GetCurrentQuestInteractiveObject` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:411` | `BotObjectiveManager` | método | `DoesBotWantToExtract` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:433` | `BotObjectiveManager` | método | `UpdateLootingBehavior` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:446` | `BotObjectiveManager` | método | `SetExfiliationPointForQuesting` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:463` | `BotObjectiveManager` | método | `DistanceToExfiltrationPointForQuesting` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:473` | `BotObjectiveManager` | método | `VectorToExfiltrationPointForQuesting` | public | Q05 §doc |
| `Client/Components/BotObjectiveManager.cs:484` | `BotObjectiveManager` | método | `setInitialObjective` | private | Q05 §doc |
| `Client/Components/QuestPathFinder.cs:19` | `QuestPathFinder` | construtor | `QuestPathFinder` |  | Q05 §doc |
| `Client/Components/QuestPathFinder.cs:24` | `QuestPathFinder` | método | `Clear` | public | Q05 §doc |
| `Client/Components/QuestPathFinder.cs:29` | `QuestPathFinder` | método | `GetStaticPaths` | public | Q05 §doc |
| `Client/Components/QuestPathFinder.cs:60` | `QuestPathFinder` | método | `FindStaticPathsForAllQuests` | public | Q05 §doc |
| `Client/Components/QuestPathFinder.cs:69` | `QuestPathFinder` | método | `findStaticPaths` | private | Q05 §doc |
| `Client/Components/QuestPathFinder.cs:158` | `QuestPathFinder` | método | `addCombinedPaths` | private static | Q05 §doc |
| `Client/Controllers/BotObjectiveManagerFactory.cs:12` | `BotObjectiveManagerFactory` | campo | `botObjectiveManagers` | private static | Q05 §doc |
| `Client/Controllers/BotObjectiveManagerFactory.cs:14` | `BotObjectiveManagerFactory` | método | `Clear` | public static | Q05 §doc |
| `Client/Controllers/BotObjectiveManagerFactory.cs:19` | `BotObjectiveManagerFactory` | método | `GetObjectiveManager` | public static | Q05 §doc |
| `Client/Controllers/BotObjectiveManagerFactory.cs:29` | `BotObjectiveManagerFactory` | método | `GetOrAddObjectiveManager` | public static | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:16` | `BotPathingHelpers` | campo | `pathPointsField` | private static | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:17` | `BotPathingHelpers` | campo | `pathIndexField` | private static | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:19` | `BotPathingHelpers` | método | `GetOrAddNavMeshObstacle` | public static | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:30` | `BotPathingHelpers` | método | `CreatePathSegment` | public static | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:39` | `BotPathingHelpers` | método | `FollowPath` | public static | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:63` | `BotPathingHelpers` | método | `GetCurrentPath` | public static | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:75` | `BotPathingHelpers` | método | `HasSamePathTargetPosition` | public static | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:85` | `BotPathingHelpers` | método | `TrySetSlowAtTheEnd` | public static | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:96` | `BotPathingHelpers` | método | `GetCurrentPathCornerPosition` | public static | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:106` | `BotPathingHelpers` | método | `GetCurrentPathCornerIndex` | public static | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:118` | `BotPathingHelpers` | método | `GetCurrentPathLastPoint` | public static | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:130` | `BotPathingHelpers` | método | `GetCurrentPathTargetPoint` | public static | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:140` | `BotPathingHelpers` | método | `IsPathComplete` | public static | Q05 §doc |
| `Client/Helpers/BotPathingHelpers.cs:156` | `BotPathingHelpers` | método | `IsSamePath` | public static | Q05 §doc |
| `Client/Helpers/InteractiveObjectHelpers.cs:17` | `InteractiveObjectHelpers` | método | `DesiredDoorState` | public static | Q05 §doc |
| `Client/Helpers/InteractiveObjectHelpers.cs:32` | `InteractiveObjectHelpers` | método | `OppositeDoorState` | public static | Q05 §doc |
| `Client/Helpers/InteractiveObjectHelpers.cs:48` | `InteractiveObjectHelpers` | método | `OppositeDoorState` | public static | Q05 §doc |
| `Client/Helpers/InteractiveObjectHelpers.cs:63` | `InteractiveObjectHelpers` | método | `GenerateKey` | public static | Q05 §doc |
| `Client/Helpers/InteractiveObjectHelpers.cs:76` | `InteractiveObjectHelpers` | método | `GetDoorInteractionPosition` | public static | Q05 §doc |
| `Client/Helpers/InteractiveObjectHelpers.cs:115` | `InteractiveObjectHelpers` | método | `GetInteractionResult` | public static | Q05 §doc |
| `Client/Helpers/InteractiveObjectHelpers.cs:152` | `InteractiveObjectHelpers` | método | `InteractWithWorldInteractiveObject` | public static | Q05 §doc |
| `Client/Helpers/InteractiveObjectHelpers.cs:197` | `InteractiveObjectHelpers` | método | `ExecuteInteractionResult` | public static | Q05 §doc |
| `Client/Helpers/InteractiveObjectHelpers.cs:221` | `InteractiveObjectHelpers` | método | `RaiseUnlockEvent` | private static | Q05 §doc |
| `Client/Helpers/InteractiveObjectHelpers.cs:232` | `InteractiveObjectHelpers` | método | `EnsureDoorStateChanged` | private static | Q05 §doc |
| `Client/Helpers/NavMeshHelpers.cs:16` | `NavMeshHelpers` | método | `GetNavMeshTestPoints` | public static | Q05 §doc |
| `Client/Helpers/NavMeshHelpers.cs:25` | `NavMeshHelpers` | método | `GetNavMeshTestPoints` | public static | Q05 §doc |
| `Client/Helpers/NavMeshHelpers.cs:62` | `NavMeshHelpers` | método | `FindPointsOnNavMesh` | public static | Q05 §doc |
| `Client/Models/BotSprintingController.cs:15` | `BotSprintingController` | propriedade | `IsSprinting` | public | Q05 §doc |
| `Client/Models/BotSprintingController.cs:17` | `BotSprintingController` | propriedade | `BotOwner` | protected | Q05 §doc |
| `Client/Models/BotSprintingController.cs:19` | `BotSprintingController` | campo | `staminaLimits` | private static | Q05 §doc |
| `Client/Models/BotSprintingController.cs:20` | `BotSprintingController` | campo | `debounceTime` | private static | Q05 §doc |
| `Client/Models/BotSprintingController.cs:22` | `BotSprintingController` | campo | `nextAllowedSprintTime` | private | Q05 §doc |
| `Client/Models/BotSprintingController.cs:24` | `BotSprintingController` | construtor | `BotSprintingController` |  | Q05 §doc |
| `Client/Models/BotSprintingController.cs:32` | `BotSprintingController` | método | `ExternalUpdate` | public | Q05 §doc |
| `Client/Models/BotSprintingController.cs:40` | `BotSprintingController` | método | `ManualUpdate` | public | Q05 §doc |
| `Client/Models/BotSprintingController.cs:52` | `BotSprintingController` | método | `trySprint` | private | Q05 §doc |
| `Client/Models/BotSprintingController.cs:70` | `BotSprintingController` | método | `sprint` | private | Q05 §doc |
| `Client/Models/Pathing/BotPathData.cs:27` | `BotPathData` | propriedade | `DistanceToTarget` | public | Q05 §doc |
| `Client/Models/Pathing/BotPathData.cs:29` | `BotPathData` | campo | `bot` | private | Q05 §doc |
| `Client/Models/Pathing/BotPathData.cs:31` | `BotPathData` | construtor | `BotPathData` |  | Q05 §doc |
| `Client/Models/Pathing/BotPathData.cs:36` | `BotPathData` | método | `ClearPath` | public | Q05 §doc |
| `Client/Models/Pathing/BotPathData.cs:41` | `BotPathData` | método | `ForcePathRecalculation` | public | Q05 §doc |
| `Client/Models/Pathing/BotPathData.cs:46` | `BotPathData` | método | `CheckIfUpdateIsNeeded` | public | Q05 §doc |
| `Client/Models/Pathing/BotPathData.cs:143` | `BotPathData` | método | `GetDistanceToFinalPoint` | public | Q05 §doc |
| `Client/Models/Pathing/BotPathData.cs:153` | `BotPathData` | método | `updateCorners` | private | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:15` | `StaticPathData` | propriedade | `StartPosition` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:16` | `StaticPathData` | propriedade | `TargetPosition` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:17` | `StaticPathData` | propriedade | `Status` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:18` | `StaticPathData` | propriedade | `ReachDistance` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:19` | `StaticPathData` | propriedade | `Corners` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:20` | `StaticPathData` | propriedade | `PathLength` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:21` | `StaticPathData` | propriedade | `LastSetTime` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:23` | `StaticPathData` | propriedade | `IsInitialized` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:24` | `StaticPathData` | propriedade | `HasPath` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:25` | `StaticPathData` | propriedade | `TimeSinceLastSet` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:27` | `StaticPathData` | construtor | `StaticPathData` |  | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:32` | `StaticPathData` | construtor | `StaticPathData` |  | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:41` | `StaticPathData` | método | `RecalculatePath` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:47` | `StaticPathData` | método | `Clone` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:61` | `StaticPathData` | método | `GetReverse` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:75` | `StaticPathData` | método | `Append` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:100` | `StaticPathData` | método | `Prepend` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:125` | `StaticPathData` | método | `IsComplete` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:140` | `StaticPathData` | método | `GetMissingDistanceToTarget` | public | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:150` | `StaticPathData` | método | `CombineWithPath` | protected | Q05 §doc |
| `Client/Models/Pathing/StaticPathData.cs:169` | `StaticPathData` | método | `SetCorners` | protected | Q05 §doc |
| `Client/Patches/BotOwnerSprintPatch.cs:15` | `BotOwnerSprintPatch` | método | `GetTargetMethod` | protected override | Q05 §doc |
| `Client/Patches/BotOwnerSprintPatch.cs:21` | `BotOwnerSprintPatch` | método | `PatchPrefix` | protected static | Q05 §doc |
