# Inventário — QuestingBots 0.11.0 — Q03

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **25** · Linhas: **3077**
- Tipos: **28**
- Ocorrências de patch (atributos + alvos): **2**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Client/BotLogic/BotMonitor/BotMonitorController.cs` | 97 | BotMonitorControlle| Q03 | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs` | 41 | AbstractBotMonito| Q03 | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs` | 93 | BotCombatMonito| Q03 | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs` | 142 | BotExtractMonito| Q03 | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs` | 226 | BotHealthMonito| Q03 | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs` | 249 | BotHearingMonito| Q03 | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs` | 149 | BotLootingMonito| Q03 | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs` | 39 | BotMountedGunMonito| Q03 | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs` | 294 | BotQuestingDecision, BotQuestingDecisionMonito| Q03 | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs` | 143 | BotQuestingMonito| Q03 | Q03 §doc |
| `Client/BotLogic/Follow/BossRegroupAction.cs` | 86 | BossRegroupActio| Q03 | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerLayer.cs` | 55 | BotFollowerLaye| Q03 | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerRegroupLayer.cs` | 51 | BotFollowerRegroupLaye| Q03 | Q03 §doc |
| `Client/BotLogic/Follow/FollowBossAction.cs` | 73 | FollowBossActio| Q03 | Q03 §doc |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs` | 101 | FollowerRegroupActio| Q03 | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs` | 163 | BotHiveMindAbstractSenso| Q03 | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindCanQuestSensor.cs` | 36 | BotHiveMindCanQuestSenso| Q03 | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindCanSprintToObjectiveSensor.cs` | 36 | BotHiveMindCanSprintToObjectiveSenso| Q03 | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindIsInCombatSensor.cs` | 16 | BotHiveMindIsInCombatSenso| Q03 | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindIsSuspiciousSensor.cs` | 16 | BotHiveMindIsSuspiciousSenso| Q03 | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs` | 474 | BotHiveMindSensorType, BotHiveMindMonito| Q03 | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs` | 49 | BotHiveMindWantsToLootSenso| Q03 | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs` | 261 | BotType, BotRegistrationManage| Q03 | Q03 §doc |
| `Client/Helpers/BotGroupHelpers.cs` | 116 | BotGroupHelper| Q03 | Q03 §doc |
| `Client/Patches/IsFollowerSuitableForBossPatch.cs` | 71 | IsFollowerSuitableForBossPatc| Q03 | Q03 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:14` | class | `BotMonitorController` | public | MonoBehaviourDelayedUpdate | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:12` | class | `AbstractBotMonitor` | public abstract |  | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:18` | class | `BotCombatMonitor` | public | AbstractBotMonitor | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:19` | class | `BotExtractMonitor` | public | AbstractBotMonitor | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:17` | class | `BotHealthMonitor` | public | AbstractBotMonitor | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:18` | class | `BotHearingMonitor` | public | AbstractBotMonitor | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:17` | class | `BotLootingMonitor` | public | AbstractBotMonitor | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:10` | class | `BotMountedGunMonitor` | public | AbstractBotMonitor | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:16` | enum | `BotQuestingDecision` | public |  | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:37` | class | `BotQuestingDecisionMonitor` | public | AbstractBotMonitor | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:20` | class | `BotQuestingMonitor` | public | AbstractBotMonitor | Q03 §doc |
| `Client/BotLogic/Follow/BossRegroupAction.cs:15` | class | `BossRegroupAction` | internal | BehaviorExtensions.GoToPositionAbstractAction | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerLayer.cs:14` | class | `BotFollowerLayer` | internal | CustomLayerForQuesting | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerRegroupLayer.cs:12` | class | `BotFollowerRegroupLayer` | internal | CustomLayerForQuesting | Q03 §doc |
| `Client/BotLogic/Follow/FollowBossAction.cs:13` | class | `FollowBossAction` | internal | BehaviorExtensions.GoToPositionAbstractAction | Q03 §doc |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs:15` | class | `FollowerRegroupAction` | internal | BehaviorExtensions.GoToPositionAbstractAction | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:10` | class | `BotHiveMindAbstractSensor` | public abstract |  | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindCanQuestSensor.cs:11` | class | `BotHiveMindCanQuestSensor` | public | BotHiveMindAbstractSensor | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindCanSprintToObjectiveSensor.cs:11` | class | `BotHiveMindCanSprintToObjectiveSensor` | public | BotHiveMindAbstractSensor | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindIsInCombatSensor.cs:9` | class | `BotHiveMindIsInCombatSensor` | public | BotHiveMindAbstractSensor | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindIsSuspiciousSensor.cs:9` | class | `BotHiveMindIsSuspiciousSensor` | public | BotHiveMindAbstractSensor | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:22` | enum | `BotHiveMindSensorType` | public |  | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:32` | class | `BotHiveMindMonitor` | public | MonoBehaviourDelayedUpdate | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:10` | class | `BotHiveMindWantsToLootSensor` | public | BotHiveMindAbstractSensor | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:16` | enum | `BotType` | public |  | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:25` | class | `BotRegistrationManager` | public static |  | Q03 §doc |
| `Client/Helpers/BotGroupHelpers.cs:14` | class | `BotGroupHelpers` | public static |  | Q03 §doc |
| `Client/Patches/IsFollowerSuitableForBossPatch.cs:15` | class | `IsFollowerSuitableForBossPatch` | public | ModulePatch | Q03 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Client/Patches/IsFollowerSuitableForBossPatch.cs:21` | `IsFollowerSuitableForBossPatch` | alvo | `typeof(BotBoss).GetMethod(nameof(BotBoss.OfferSelf), BindingFlags.Public \| BindingFlags.Instance)` | Q03 §doc |
| `Client/Patches/IsFollowerSuitableForBossPatch.cs:24` | `IsFollowerSuitableForBossPatch` | atributo | `[PatchPrefix]` | Q03 §doc |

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
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:16` | `BotMonitorController` | campo | `botOwner` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:17` | `BotMonitorController` | campo | `objectiveManager` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:18` | `BotMonitorController` | campo | `monitors` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:19` | `BotMonitorController` | campo | `questingDecisionMonitor` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:21` | `BotMonitorController` | propriedade | `CurrentDecision` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:22` | `BotMonitorController` | propriedade | `HasAQuestingBoss` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:24` | `BotMonitorController` | método | `Init` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:32` | `BotMonitorController` | método | `addSensors` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:46` | `BotMonitorController` | método | `Start` | protected | Q03 §doc |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:51` | `BotMonitorController` | método | `Update` | protected | Q03 §doc |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:79` | `BotMonitorController` | método | `OnDestroy` | protected | Q03 §doc |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:84` | `BotMonitorController` | método | `GetMonitor` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:14` | `AbstractBotMonitor` | propriedade | `BotOwner` | protected | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:15` | `AbstractBotMonitor` | propriedade | `ObjectiveManager` | protected | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:16` | `AbstractBotMonitor` | propriedade | `BotMonitor` | protected | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:18` | `AbstractBotMonitor` | construtor | `AbstractBotMonitor` |  | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:34` | `AbstractBotMonitor` | método | `Start` | public virtual | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:36` | `AbstractBotMonitor` | método | `UpdateAlways` | public virtual | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:37` | `AbstractBotMonitor` | método | `UpdateIfQuesting` | public virtual | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:39` | `AbstractBotMonitor` | método | `OnDestroy` | public virtual | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:20` | `BotCombatMonitor` | propriedade | `IsInCombat` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:22` | `BotCombatMonitor` | campo | `minMaxSearchTimeAfterCombat` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:23` | `BotCombatMonitor` | campo | `searchTimeAfterCombat` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:24` | `BotCombatMonitor` | campo | `random` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:26` | `BotCombatMonitor` | construtor | `BotCombatMonitor` |  | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:28` | `BotCombatMonitor` | método | `Start` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:34` | `BotCombatMonitor` | método | `UpdateIfQuesting` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:39` | `BotCombatMonitor` | método | `IsSAINLayerActive` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:41` | `BotCombatMonitor` | método | `isInCombat` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:57` | `BotCombatMonitor` | método | `shouldSearchForEnemy` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:69` | `BotCombatMonitor` | método | `updateSearchTimeAfterCombat` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:77` | `BotCombatMonitor` | método | `updateCombatState` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:21` | `BotExtractMonitor` | propriedade | `IsTryingToExtract` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:23` | `BotExtractMonitor` | campo | `_isBotReadyToExtract` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:38` | `BotExtractMonitor` | campo | `extractFunction` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:40` | `BotExtractMonitor` | campo | `minTotalQuestsForExtract` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:41` | `BotExtractMonitor` | campo | `minEFTQuestsForExtract` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:42` | `BotExtractMonitor` | campo | `random` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:44` | `BotExtractMonitor` | construtor | `BotExtractMonitor` |  | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:46` | `BotExtractMonitor` | método | `Start` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:58` | `BotExtractMonitor` | método | `UpdateAlways` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:63` | `BotExtractMonitor` | método | `TryInstructBotToExtract` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:65` | `BotExtractMonitor` | método | `isBotReadyToExtract` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:100` | `BotExtractMonitor` | método | `hasCompletedEnoughTotalQuests` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:121` | `BotExtractMonitor` | método | `hasCompletedEnoughEFTQuests` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:19` | `BotHealthMonitor` | propriedade | `IsMonitoringPaused` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:20` | `BotHealthMonitor` | propriedade | `NeedsToHeal` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:21` | `BotHealthMonitor` | propriedade | `NeedsToEatOrDrink` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:22` | `BotHealthMonitor` | propriedade | `HasLowHealth` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:23` | `BotHealthMonitor` | propriedade | `IsOverweight` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:24` | `BotHealthMonitor` | propriedade | `IsAbleBodied` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:26` | `BotHealthMonitor` | campo | `notAbleBodiedTimer` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:27` | `BotHealthMonitor` | campo | `mustHealTimer` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:29` | `BotHealthMonitor` | propriedade | `NotAbleBodiedTime` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:30` | `BotHealthMonitor` | propriedade | `NeedsToHealTime` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:32` | `BotHealthMonitor` | construtor | `BotHealthMonitor` |  | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:34` | `BotHealthMonitor` | método | `UpdateIfQuesting` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:53` | `BotHealthMonitor` | método | `checkIfBotShouldSeparateFromGroup` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:88` | `BotHealthMonitor` | método | `PauseHealthMonitoring` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:95` | `BotHealthMonitor` | método | `ResumeHealthMonitoring` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:100` | `BotHealthMonitor` | método | `isAbleBodied` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:122` | `BotHealthMonitor` | método | `needsToHeal` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:145` | `BotHealthMonitor` | método | `needsToEatOrDrink` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:174` | `BotHealthMonitor` | método | `hasLowHealth` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:207` | `BotHealthMonitor` | método | `isOverweight` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:20` | `BotHearingMonitor` | propriedade | `IsSuspicious` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:22` | `BotHearingMonitor` | campo | `soundPlayedEventAdded` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:23` | `BotHearingMonitor` | campo | `lastEnemySoundHeardTime` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:24` | `BotHearingMonitor` | campo | `hearingFunction` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:25` | `BotHearingMonitor` | campo | `suspiciousTime` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:26` | `BotHearingMonitor` | campo | `maxSuspiciousTime` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:27` | `BotHearingMonitor` | campo | `nextTimeSuspicionAllowed` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:28` | `BotHearingMonitor` | campo | `totalSuspiciousTimer` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:29` | `BotHearingMonitor` | campo | `notSuspiciousTimer` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:31` | `BotHearingMonitor` | propriedade | `SuspicionAllowedByTime` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:33` | `BotHearingMonitor` | construtor | `BotHearingMonitor` |  | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:35` | `BotHearingMonitor` | método | `Start` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:52` | `BotHearingMonitor` | método | `UpdateIfQuesting` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:57` | `BotHearingMonitor` | método | `OnDestroy` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:62` | `BotHearingMonitor` | método | `removeSoundPlayedEvent` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:73` | `BotHearingMonitor` | método | `TrySetIgnoreHearing` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:88` | `BotHearingMonitor` | método | `isSuspicious` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:137` | `BotHearingMonitor` | método | `shouldBeSuspicious` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:143` | `BotHearingMonitor` | método | `updateSuspiciousTime` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:152` | `BotHearingMonitor` | método | `updateMaxSuspiciousTime` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:170` | `BotHearingMonitor` | método | `enemySoundHeard` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:217` | `BotHearingMonitor` | método | `shouldIgnoreSound` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:19` | `BotLootingMonitor` | propriedade | `IsLooting` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:20` | `BotLootingMonitor` | propriedade | `IsSearchingForLoot` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:21` | `BotLootingMonitor` | propriedade | `NextLootCheckDelay` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:23` | `BotLootingMonitor` | campo | `lootFunction` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:24` | `BotLootingMonitor` | campo | `lootSearchTimer` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:25` | `BotLootingMonitor` | campo | `forcedLootSearchTimer` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:26` | `BotLootingMonitor` | campo | `wasLooting` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:27` | `BotLootingMonitor` | campo | `hasFoundLoot` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:29` | `BotLootingMonitor` | propriedade | `TimeSinceBossLastLooted` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:30` | `BotLootingMonitor` | propriedade | `BossWillAllowLootingByTime` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:31` | `BotLootingMonitor` | propriedade | `BossWillAllowLootingByDistance` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:32` | `BotLootingMonitor` | propriedade | `BossWillAllowLooting` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:33` | `BotLootingMonitor` | propriedade | `IsForcedToSearchForLoot` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:35` | `BotLootingMonitor` | construtor | `BotLootingMonitor` |  | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:37` | `BotLootingMonitor` | método | `Start` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:42` | `BotLootingMonitor` | método | `UpdateIfQuesting` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:48` | `BotLootingMonitor` | método | `TryPreventBotFromLooting` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:50` | `BotLootingMonitor` | método | `TryForceBotToScanLoot` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:57` | `BotLootingMonitor` | método | `ShouldCheckForLoot` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:58` | `BotLootingMonitor` | método | `ShouldCheckForLoot` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:118` | `BotLootingMonitor` | método | `allowedToCheckForLoot` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:12` | `BotMountedGunMonitor` | propriedade | `WantsToUseStationaryWeapon` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:14` | `BotMountedGunMonitor` | campo | `stationaryWSLayerMonitor` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:16` | `BotMountedGunMonitor` | construtor | `BotMountedGunMonitor` |  | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:18` | `BotMountedGunMonitor` | método | `Start` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:24` | `BotMountedGunMonitor` | método | `UpdateIfQuesting` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:29` | `BotMountedGunMonitor` | método | `wantsToUseStationaryWeapon` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:39` | `BotQuestingDecisionMonitor` | propriedade | `CurrentDecision` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:40` | `BotQuestingDecisionMonitor` | propriedade | `HasAQuestingBoss` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:42` | `BotQuestingDecisionMonitor` | campo | `botQuestBuilder` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:44` | `BotQuestingDecisionMonitor` | propriedade | `MustQuestBeforeFollowing` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:46` | `BotQuestingDecisionMonitor` | método | `allowedToTakeABreak` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:47` | `BotQuestingDecisionMonitor` | método | `allowedToInvestigate` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:49` | `BotQuestingDecisionMonitor` | construtor | `BotQuestingDecisionMonitor` |  | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:51` | `BotQuestingDecisionMonitor` | método | `IsAllowedToQuest` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:66` | `BotQuestingDecisionMonitor` | método | `Start` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:71` | `BotQuestingDecisionMonitor` | método | `ForceDecision` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:76` | `BotQuestingDecisionMonitor` | método | `UpdateIfQuesting` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:82` | `BotQuestingDecisionMonitor` | método | `getDecision` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:102` | `BotQuestingDecisionMonitor` | método | `getFollowerDecision` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:168` | `BotQuestingDecisionMonitor` | método | `getSoloDecision` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:266` | `BotQuestingDecisionMonitor` | método | `setLootingHiveMindState` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:268` | `BotQuestingDecisionMonitor` | método | `isFollowerTooFarFromBossForQuesting` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:269` | `BotQuestingDecisionMonitor` | método | `getFollowerTargetDistanceQuesting` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:281` | `BotQuestingDecisionMonitor` | método | `isFollowerTooFarFromBossForCombat` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:282` | `BotQuestingDecisionMonitor` | método | `getFollowerTargetDistanceCombat` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:22` | `BotQuestingMonitor` | propriedade | `HasABoss` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:23` | `BotQuestingMonitor` | propriedade | `HasAQuestingBoss` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:24` | `BotQuestingMonitor` | propriedade | `DoesBossNeedHelp` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:26` | `BotQuestingMonitor` | propriedade | `IsQuesting` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:27` | `BotQuestingMonitor` | propriedade | `IsFollowing` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:28` | `BotQuestingMonitor` | propriedade | `IsRegrouping` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:29` | `BotQuestingMonitor` | propriedade | `ShouldWaitForFollowers` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:30` | `BotQuestingMonitor` | propriedade | `FollowersNeedToTeleport` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:32` | `BotQuestingMonitor` | campo | `followersTooFarTimer` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:34` | `BotQuestingMonitor` | propriedade | `DistanceToBoss` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:35` | `BotQuestingMonitor` | propriedade | `NeedToRegroupWithFollowers` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:36` | `BotQuestingMonitor` | propriedade | `StuckTooManyTimes` | public | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:38` | `BotQuestingMonitor` | construtor | `BotQuestingMonitor` |  | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:40` | `BotQuestingMonitor` | método | `UpdateIfQuesting` | public override | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:70` | `BotQuestingMonitor` | método | `isQuesting` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:71` | `BotQuestingMonitor` | método | `isFollowing` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:72` | `BotQuestingMonitor` | método | `isRegrouping` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:74` | `BotQuestingMonitor` | método | `shouldWaitForFollowers` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:102` | `BotQuestingMonitor` | método | `doesBossNeedHelp` | private | Q03 §doc |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:122` | `BotQuestingMonitor` | método | `followersNeedToTeleport` | private | Q03 §doc |
| `Client/BotLogic/Follow/BossRegroupAction.cs:17` | `BossRegroupAction` | campo | `wasStuck` | private | Q03 §doc |
| `Client/BotLogic/Follow/BossRegroupAction.cs:19` | `BossRegroupAction` | construtor | `BossRegroupAction` |  | Q03 §doc |
| `Client/BotLogic/Follow/BossRegroupAction.cs:24` | `BossRegroupAction` | método | `Start` | public override | Q03 §doc |
| `Client/BotLogic/Follow/BossRegroupAction.cs:29` | `BossRegroupAction` | método | `Stop` | public override | Q03 §doc |
| `Client/BotLogic/Follow/BossRegroupAction.cs:34` | `BossRegroupAction` | método | `Update` | public override | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerLayer.cs:16` | `BotFollowerLayer` | campo | `maxDistanceFromBoss` | private | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerLayer.cs:18` | `BotFollowerLayer` | construtor | `BotFollowerLayer` |  | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerLayer.cs:23` | `BotFollowerLayer` | método | `GetName` | public override | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerLayer.cs:28` | `BotFollowerLayer` | método | `GetNextAction` | public override | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerLayer.cs:33` | `BotFollowerLayer` | método | `IsCurrentActionEnding` | public override | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerLayer.cs:38` | `BotFollowerLayer` | método | `IsActive` | public override | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerRegroupLayer.cs:14` | `BotFollowerRegroupLayer` | construtor | `BotFollowerRegroupLayer` |  | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerRegroupLayer.cs:19` | `BotFollowerRegroupLayer` | método | `GetName` | public override | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerRegroupLayer.cs:24` | `BotFollowerRegroupLayer` | método | `GetNextAction` | public override | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerRegroupLayer.cs:29` | `BotFollowerRegroupLayer` | método | `IsCurrentActionEnding` | public override | Q03 §doc |
| `Client/BotLogic/Follow/BotFollowerRegroupLayer.cs:34` | `BotFollowerRegroupLayer` | método | `IsActive` | public override | Q03 §doc |
| `Client/BotLogic/Follow/FollowBossAction.cs:15` | `FollowBossAction` | campo | `wasStuck` | private | Q03 §doc |
| `Client/BotLogic/Follow/FollowBossAction.cs:17` | `FollowBossAction` | construtor | `FollowBossAction` |  | Q03 §doc |
| `Client/BotLogic/Follow/FollowBossAction.cs:22` | `FollowBossAction` | método | `Start` | public override | Q03 §doc |
| `Client/BotLogic/Follow/FollowBossAction.cs:27` | `FollowBossAction` | método | `Stop` | public override | Q03 §doc |
| `Client/BotLogic/Follow/FollowBossAction.cs:32` | `FollowBossAction` | método | `Update` | public override | Q03 §doc |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs:17` | `FollowerRegroupAction` | campo | `wasStuck` | private | Q03 §doc |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs:19` | `FollowerRegroupAction` | construtor | `FollowerRegroupAction` |  | Q03 §doc |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs:24` | `FollowerRegroupAction` | método | `Start` | public override | Q03 §doc |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs:29` | `FollowerRegroupAction` | método | `Stop` | public override | Q03 §doc |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs:34` | `FollowerRegroupAction` | método | `Update` | public override | Q03 §doc |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs:90` | `FollowerRegroupAction` | método | `getTargetPosition` | private | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:12` | `BotHiveMindAbstractSensor` | campo | `botState` | protected | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:13` | `BotHiveMindAbstractSensor` | campo | `defaultValue` | protected | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:15` | `BotHiveMindAbstractSensor` | construtor | `BotHiveMindAbstractSensor` |  | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:20` | `BotHiveMindAbstractSensor` | construtor | `BotHiveMindAbstractSensor` |  | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:25` | `BotHiveMindAbstractSensor` | método | `RegisterBot` | public virtual | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:38` | `BotHiveMindAbstractSensor` | método | `IsBotRegistered` | public | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:48` | `BotHiveMindAbstractSensor` | método | `Update` | public virtual | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:70` | `BotHiveMindAbstractSensor` | método | `UpdateForBot` | public virtual | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:75` | `BotHiveMindAbstractSensor` | método | `CheckForBot` | public virtual | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:80` | `BotHiveMindAbstractSensor` | método | `CheckForBossOfBot` | public virtual | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:85` | `BotHiveMindAbstractSensor` | método | `CheckForFollowers` | public virtual | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:90` | `BotHiveMindAbstractSensor` | método | `CheckForGroup` | public virtual | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:96` | `BotHiveMindAbstractSensor` | método | `updateDictionaryValue` | private | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:113` | `BotHiveMindAbstractSensor` | método | `checkBotState` | private | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:123` | `BotHiveMindAbstractSensor` | método | `checkStateForAnyFollowers` | private | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:146` | `BotHiveMindAbstractSensor` | método | `checkStateForAnyGroupMembers` | private | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindCanQuestSensor.cs:13` | `BotHiveMindCanQuestSensor` | construtor | `BotHiveMindCanQuestSensor` |  | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindCanQuestSensor.cs:18` | `BotHiveMindCanQuestSensor` | método | `Update` | public override | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindCanSprintToObjectiveSensor.cs:13` | `BotHiveMindCanSprintToObjectiveSensor` | construtor | `BotHiveMindCanSprintToObjectiveSensor` |  | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindCanSprintToObjectiveSensor.cs:18` | `BotHiveMindCanSprintToObjectiveSensor` | método | `Update` | public override | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindIsInCombatSensor.cs:11` | `BotHiveMindIsInCombatSensor` | construtor | `BotHiveMindIsInCombatSensor` |  | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindIsSuspiciousSensor.cs:11` | `BotHiveMindIsSuspiciousSensor` | construtor | `BotHiveMindIsSuspiciousSensor` |  | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:34` | `BotHiveMindMonitor` | campo | `deadBots` | internal static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:35` | `BotHiveMindMonitor` | campo | `botBosses` | internal static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:36` | `BotHiveMindMonitor` | campo | `botFollowers` | internal static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:38` | `BotHiveMindMonitor` | campo | `sensors` | private static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:40` | `BotHiveMindMonitor` | construtor | `BotHiveMindMonitor` |  | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:51` | `BotHiveMindMonitor` | método | `Clear` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:60` | `BotHiveMindMonitor` | método | `Update` | protected | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:82` | `BotHiveMindMonitor` | método | `UpdateValueForBot` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:88` | `BotHiveMindMonitor` | método | `GetValueForBot` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:94` | `BotHiveMindMonitor` | método | `GetValueForBossOfBot` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:100` | `BotHiveMindMonitor` | método | `GetValueForFollowers` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:106` | `BotHiveMindMonitor` | método | `GetValueForGroup` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:112` | `BotHiveMindMonitor` | método | `GetLastLootingTimeForBoss` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:121` | `BotHiveMindMonitor` | método | `RegisterBot` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:144` | `BotHiveMindMonitor` | método | `IsRegistered` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:154` | `BotHiveMindMonitor` | método | `HasBoss` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:159` | `BotHiveMindMonitor` | método | `HasFollowers` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:164` | `BotHiveMindMonitor` | método | `GetBoss` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:169` | `BotHiveMindMonitor` | método | `GetFollowers` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:174` | `BotHiveMindMonitor` | método | `GetAllGroupMembers` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:186` | `BotHiveMindMonitor` | método | `GetActiveBrainLayerOfBoss` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:196` | `BotHiveMindMonitor` | método | `GetDistanceToBoss` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:206` | `BotHiveMindMonitor` | método | `GetLocationOfBoss` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:216` | `BotHiveMindMonitor` | método | `GetLocationOfNearestGroupMember` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:244` | `BotHiveMindMonitor` | método | `SeparateBotFromGroup` | public static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:348` | `BotHiveMindMonitor` | método | `throwIfSensorNotRegistred` | private static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:356` | `BotHiveMindMonitor` | método | `updateBosses` | private | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:398` | `BotHiveMindMonitor` | método | `addBossFollower` | private | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:425` | `BotHiveMindMonitor` | método | `updateBossFollowers` | private | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:12` | `BotHiveMindWantsToLootSensor` | campo | `botLastLootingTime` | private static | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:14` | `BotHiveMindWantsToLootSensor` | construtor | `BotHiveMindWantsToLootSensor` |  | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:19` | `BotHiveMindWantsToLootSensor` | método | `RegisterBot` | public override | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:29` | `BotHiveMindWantsToLootSensor` | método | `UpdateForBot` | public override | Q03 §doc |
| `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:39` | `BotHiveMindWantsToLootSensor` | método | `GetLastLootingTimeForBoss` | public | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:27` | `BotRegistrationManager` | propriedade | `SpawnedBotCount` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:28` | `BotRegistrationManager` | propriedade | `SpawnedBossCount` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:29` | `BotRegistrationManager` | propriedade | `SpawnedRogueCount` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:30` | `BotRegistrationManager` | propriedade | `SpawnedBossWaves` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:31` | `BotRegistrationManager` | propriedade | `ZeroWaveCount` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:32` | `BotRegistrationManager` | propriedade | `ZeroWaveTotalBotCount` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:33` | `BotRegistrationManager` | propriedade | `ZeroWaveTotalRogueCount` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:35` | `BotRegistrationManager` | campo | `registeredPMCs` | private static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:36` | `BotRegistrationManager` | campo | `registeredBosses` | private static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:37` | `BotRegistrationManager` | campo | `hostileGroups` | private static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:38` | `BotRegistrationManager` | campo | `sleepingBotIds` | private static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:40` | `BotRegistrationManager` | campo | `neverForceHostilityRoles` | private static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:48` | `BotRegistrationManager` | propriedade | `PMCs` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:49` | `BotRegistrationManager` | propriedade | `Bosses` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:50` | `BotRegistrationManager` | método | `IsARegisteredPMC` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:51` | `BotRegistrationManager` | método | `IsARegisteredBoss` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:53` | `BotRegistrationManager` | método | `Clear` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:69` | `BotRegistrationManager` | método | `GetBotType` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:97` | `BotRegistrationManager` | método | `GetValue` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:111` | `BotRegistrationManager` | método | `WriteMessageForNewBotSpawn` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:132` | `BotRegistrationManager` | método | `RegisterPMC` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:140` | `BotRegistrationManager` | método | `IsBotAPMC` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:145` | `BotRegistrationManager` | método | `RegisterBoss` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:155` | `BotRegistrationManager` | método | `IsBotABoss` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:160` | `BotRegistrationManager` | método | `RegisterSleepingBot` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:174` | `BotRegistrationManager` | método | `UnregisterSleepingBot` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:188` | `BotRegistrationManager` | método | `IsBotSleeping` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:193` | `BotRegistrationManager` | método | `MakeBotGroupHostileTowardAllBosses` | public static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:204` | `BotRegistrationManager` | método | `updateAllHostileGroupEnemies` | private static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:212` | `BotRegistrationManager` | método | `updateHostileGroupEnemies` | private static | Q03 §doc |
| `Client/Controllers/BotRegistrationManager.cs:243` | `BotRegistrationManager` | método | `getAliveGroupMembers` | private static | Q03 §doc |
| `Client/Helpers/BotGroupHelpers.cs:16` | `BotGroupHelpers` | método | `CreateGroup` | public static | Q03 §doc |
| `Client/Helpers/BotGroupHelpers.cs:39` | `BotGroupHelpers` | método | `FindZryachiyAndFollowers` | public static | Q03 §doc |
| `Client/Helpers/BotGroupHelpers.cs:51` | `BotGroupHelpers` | método | `GetPlayer` | public static | Q03 §doc |
| `Client/Helpers/BotGroupHelpers.cs:64` | `BotGroupHelpers` | método | `GetBotOwner` | public static | Q03 §doc |
| `Client/Helpers/BotGroupHelpers.cs:77` | `BotGroupHelpers` | método | `FormAlliance` | public static | Q03 §doc |
| `Client/Helpers/BotGroupHelpers.cs:87` | `BotGroupHelpers` | método | `FormAlliance` | public static | Q03 §doc |
| `Client/Patches/IsFollowerSuitableForBossPatch.cs:17` | `IsFollowerSuitableForBossPatch` | campo | `emptyProfileCollection` | private static readonly | Q03 §doc |
| `Client/Patches/IsFollowerSuitableForBossPatch.cs:19` | `IsFollowerSuitableForBossPatch` | método | `GetTargetMethod` | protected override | Q03 §doc |
| `Client/Patches/IsFollowerSuitableForBossPatch.cs:25` | `IsFollowerSuitableForBossPatch` | método | `PatchPrefix` | protected static | Q03 §doc |
