# Inventário — EFT núcleo — N01 Arquitetura do cérebro

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **19** · Linhas: **3312**
- Tipos: **19**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `AICoreActionEndStruct.cs` | 19 | AICoreActionEndStruct | N01 | N01 §doc |
| `AICoreActionResultStruct-2.cs` | 9 | AICoreActionResultStruct<T, U> | N01 | N01 §doc |
| `AICoreAgentClass-1.cs` | 152 | AICoreAgentClass<T> | N01 | N01 §doc |
| `AICoreControllerClass.cs` | 90 | AICoreControllerClass | N01 | N01 §doc |
| `AICoreLayerClass-1.cs` | 159 | AICoreLayerClass<T> | N01 | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs` | 245 | AICoreStrategyAbstractClass<T> | N01 | N01 §doc |
| `BaseBrain.cs` | 119 | BaseBrain | N01 | N01 §doc |
| `BaseLogicLayerAbstractClass.cs` | 762 | BaseLogicLayerAbstractClass | N01 | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs` | 675 | BaseLogicLayerSimpleAbstractClass | N01 | N01 §doc |
| `BotActionNodesClass.cs` | 289 | BotActionNodesClass | N01 | N01 §doc |
| `BotLogicDecision.cs` | 96 | BotLogicDecision | N01 | N01 §doc |
| `BotNodeAbstractClass.cs` | 13 | BotNodeAbstractClass | N01 | N01 §doc |
| `GClass176-1.cs` | 18 | GClass176<T> | N01 | N01 §doc |
| `GClass177-1.cs` | 14 | GClass177<T> | N01 | N01 §doc |
| `GClass200-1.cs` | 56 | GClass200<T> | N01 | N01 §doc |
| `GClass26.cs` | 7 | GClass26 | N01 | N01 §doc |
| `GClass32.cs` | 308 | GClass32 | N01 | N01 §doc |
| `GClass429.cs` | 14 | GClass429 | N01 | N01 §doc |
| `StandartBotBrain.cs` | 267 | StandartBotBrain | N01 | N01 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `AICoreActionEndStruct.cs:2` | struct | `AICoreActionEndStruct` | public |  | N01 §doc |
| `AICoreActionResultStruct-2.cs:2` | struct | `AICoreActionResultStruct<T, U>` | public |  | N01 §doc |
| `AICoreAgentClass-1.cs:6` | class | `AICoreAgentClass<T>` | public | GClass32 | N01 §doc |
| `AICoreControllerClass.cs:5` | class | `AICoreControllerClass` | public |  | N01 §doc |
| `AICoreLayerClass-1.cs:6` | class | `AICoreLayerClass<T>` | public abstract |  | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:8` | class | `AICoreStrategyAbstractClass<T>` | public abstract |  | N01 §doc |
| `BaseBrain.cs:5` | class | `BaseBrain` | public abstract | global::AICoreStrategyAbstractClass<BotLogicDecision> | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:6` | class | `BaseLogicLayerAbstractClass` | public abstract | global::AICoreLayerClass<BotLogicDecision> | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:7` | class | `BaseLogicLayerSimpleAbstractClass` | public abstract | BaseLogicLayerAbstractClass | N01 §doc |
| `BotActionNodesClass.cs:7` | class | `BotActionNodesClass` | public |  | N01 §doc |
| `BotLogicDecision.cs:1` | enum | `BotLogicDecision` | public |  | N01 §doc |
| `BotNodeAbstractClass.cs:2` | class | `BotNodeAbstractClass` | public abstract |  | N01 §doc |
| `GClass176-1.cs:2` | class | `GClass176<T>` | public abstract | BotNodeAbstractClass | N01 §doc |
| `GClass177-1.cs:5` | class | `GClass177<T>` | public abstract | GClass176<T> | N01 §doc |
| `GClass200-1.cs:5` | class | `GClass200<T>` | public abstract | GClass177<T> | N01 §doc |
| `GClass26.cs:2` | class | `GClass26` | public abstract |  | N01 §doc |
| `GClass32.cs:6` | class | `GClass32` | public abstract |  | N01 §doc |
| `GClass429.cs:5` | class | `GClass429` | public abstract |  | N01 §doc |
| `StandartBotBrain.cs:5` | class | `StandartBotBrain` | public | GClass429 | N01 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|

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
| `AICoreActionEndStruct.cs:4` | `AICoreActionEndStruct` | campo | `Value` | public | N01 §doc |
| `AICoreActionEndStruct.cs:6` | `AICoreActionEndStruct` | campo | `Reason` | public | N01 §doc |
| `AICoreActionEndStruct.cs:8` | `AICoreActionEndStruct` | construtor | `AICoreActionEndStruct` |  | N01 §doc |
| `AICoreActionEndStruct.cs:14` | `AICoreActionEndStruct` | construtor | `AICoreActionEndStruct` |  | N01 §doc |
| `AICoreActionResultStruct-2.cs:4` | `AICoreActionResultStruct` | campo | `Action` | public | N01 §doc |
| `AICoreActionResultStruct-2.cs:6` | `AICoreActionResultStruct` | campo | `Reason` | public | N01 §doc |
| `AICoreActionResultStruct-2.cs:8` | `AICoreActionResultStruct` | campo | `Data` | public | N01 §doc |
| `AICoreAgentClass-1.cs:9` | `AICoreAgentClass` | campo | `Dictionary_0` | public | N01 §doc |
| `AICoreAgentClass-1.cs:18` | `AICoreAgentClass` | campo | `String_6` | public | N01 §doc |
| `AICoreAgentClass-1.cs:21` | `AICoreAgentClass` | campo | `GameObject_0` | public | N01 §doc |
| `AICoreAgentClass-1.cs:24` | `AICoreAgentClass` | campo | `Bool_2` | public | N01 §doc |
| `AICoreAgentClass-1.cs:30` | `AICoreAgentClass` | campo | `AICoreControllerClass` | public | N01 §doc |
| `AICoreAgentClass-1.cs:33` | `AICoreAgentClass` | campo | `Func_0` | public | N01 §doc |
| `AICoreAgentClass-1.cs:35` | `AICoreAgentClass` | construtor | `AICoreAgentClass` |  | N01 §doc |
| `AICoreAgentClass-1.cs:49` | `AICoreAgentClass` | método | `method_5` | public | N01 §doc |
| `AICoreAgentClass-1.cs:54` | `AICoreAgentClass` | método | `GetCustomData` | public override | N01 §doc |
| `AICoreAgentClass-1.cs:64` | `AICoreAgentClass` | método | `Update` | public override | N01 §doc |
| `AICoreAgentClass-1.cs:89` | `AICoreAgentClass` | método | `OnDrawGizmos` | public override | N01 §doc |
| `AICoreAgentClass-1.cs:93` | `AICoreAgentClass` | método | `GetActiveNodeName` | public | N01 §doc |
| `AICoreAgentClass-1.cs:98` | `AICoreAgentClass` | método | `GetActiveNodeReason` | public | N01 §doc |
| `AICoreAgentClass-1.cs:103` | `AICoreAgentClass` | método | `method_6` | public | N01 §doc |
| `AICoreAgentClass-1.cs:114` | `AICoreAgentClass` | método | `method_7` | public | N01 §doc |
| `AICoreAgentClass-1.cs:120` | `AICoreAgentClass` | método | `method_8` | public | N01 §doc |
| `AICoreAgentClass-1.cs:126` | `AICoreAgentClass` | método | `method_9` | public | N01 §doc |
| `AICoreAgentClass-1.cs:131` | `AICoreAgentClass` | método | `method_10` | public | N01 §doc |
| `AICoreAgentClass-1.cs:136` | `AICoreAgentClass` | método | `Dispose` | public | N01 §doc |
| `AICoreControllerClass.cs:8` | `AICoreControllerClass` | campo | `Bool_0` | public | N01 §doc |
| `AICoreControllerClass.cs:11` | `AICoreControllerClass` | campo | `Int_0` | public | N01 §doc |
| `AICoreControllerClass.cs:14` | `AICoreControllerClass` | campo | `HashSet_0` | public | N01 §doc |
| `AICoreControllerClass.cs:17` | `AICoreControllerClass` | campo | `HashSet_1` | public | N01 §doc |
| `AICoreControllerClass.cs:20` | `AICoreControllerClass` | campo | `HashSet_2` | public | N01 §doc |
| `AICoreControllerClass.cs:22` | `AICoreControllerClass` | método | `AddNodeController` | public | N01 §doc |
| `AICoreControllerClass.cs:27` | `AICoreControllerClass` | método | `RemoveNodeController` | public | N01 §doc |
| `AICoreControllerClass.cs:32` | `AICoreControllerClass` | método | `ListAgents` | public | N01 §doc |
| `AICoreControllerClass.cs:37` | `AICoreControllerClass` | método | `Update` | public | N01 §doc |
| `AICoreControllerClass.cs:67` | `AICoreControllerClass` | método | `Stop` | public | N01 §doc |
| `AICoreControllerClass.cs:72` | `AICoreControllerClass` | método | `Activate` | public | N01 §doc |
| `AICoreControllerClass.cs:77` | `AICoreControllerClass` | método | `method_0` | public | N01 §doc |
| `AICoreControllerClass.cs:83` | `AICoreControllerClass` | método | `OnDrawGizmos` | public | N01 §doc |
| `AICoreLayerClass-1.cs:10` | `AICoreLayerClass` | campo | `Action_0` | public | N01 §doc |
| `AICoreLayerClass-1.cs:18` | `AICoreLayerClass` | campo | `Bool_0` | public | N01 §doc |
| `AICoreLayerClass-1.cs:20` | `AICoreLayerClass` | propriedade | `Priority` | public abstract | N01 §doc |
| `AICoreLayerClass-1.cs:98` | `AICoreLayerClass` | método | `ShallEndCurrentDecision` | public abstract | N01 §doc |
| `AICoreLayerClass-1.cs:100` | `AICoreLayerClass` | método | `ShallUseNow` | public abstract | N01 §doc |
| `AICoreLayerClass-1.cs:102` | `AICoreLayerClass` | método | `GetCustomData` | public virtual | N01 §doc |
| `AICoreLayerClass-1.cs:128` | `AICoreLayerClass` | método | `DecisionChanged` | public virtual | N01 §doc |
| `AICoreLayerClass-1.cs:132` | `AICoreLayerClass` | método | `Activate` | public | N01 §doc |
| `AICoreLayerClass-1.cs:138` | `AICoreLayerClass` | método | `OnActivate` | public virtual | N01 §doc |
| `AICoreLayerClass-1.cs:142` | `AICoreLayerClass` | método | `OnDrawGizmos` | public virtual | N01 §doc |
| `AICoreLayerClass-1.cs:146` | `AICoreLayerClass` | método | `Name` | public abstract | N01 §doc |
| `AICoreLayerClass-1.cs:148` | `AICoreLayerClass` | método | `ManualUpdate` | public virtual | N01 §doc |
| `AICoreLayerClass-1.cs:152` | `AICoreLayerClass` | método | `Dispose` | public virtual | N01 §doc |
| `AICoreLayerClass-1.cs:156` | `AICoreLayerClass` | construtor | `AICoreLayerClass` |  | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:17` | `AICoreStrategyAbstractClass` | campo | `Gclass32_0` | public | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:71` | `AICoreStrategyAbstractClass` | método | `Activate` | public | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:118` | `AICoreStrategyAbstractClass` | método | `OnDrawGizmos` | public | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:122` | `AICoreStrategyAbstractClass` | método | `GetActiveLayerDebug` | public | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:127` | `AICoreStrategyAbstractClass` | método | `ManualUpdate` | public virtual | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:131` | `AICoreStrategyAbstractClass` | método | `method_0` | public | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:146` | `AICoreStrategyAbstractClass` | método | `method_1` | public | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:154` | `AICoreStrategyAbstractClass` | método | `method_2` | public | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:159` | `AICoreStrategyAbstractClass` | método | `method_3` | public | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:172` | `AICoreStrategyAbstractClass` | método | `method_4` | public | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:194` | `AICoreStrategyAbstractClass` | método | `HaveLayer` | public | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:206` | `AICoreStrategyAbstractClass` | método | `HaveLayer` | public | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:220` | `AICoreStrategyAbstractClass` | método | `IsLayerActive` | public | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:233` | `AICoreStrategyAbstractClass` | método | `Dispose` | public virtual | N01 §doc |
| `AICoreStrategyAbstractClass-1.cs:242` | `AICoreStrategyAbstractClass` | construtor | `AICoreStrategyAbstractClass` |  | N01 §doc |
| `BaseBrain.cs:7` | `BaseBrain` | campo | `DEBUG_LOGIC` | public const | N01 §doc |
| `BaseBrain.cs:10` | `BaseBrain` | campo | `Owner` | public | N01 §doc |
| `BaseBrain.cs:13` | `BaseBrain` | campo | `Debug` | public | N01 §doc |
| `BaseBrain.cs:17` | `BaseBrain` | construtor | `BaseBrain` |  | N01 §doc |
| `BaseBrain.cs:30` | `BaseBrain` | método | `ActivateDebug` | public | N01 §doc |
| `BaseBrain.cs:42` | `BaseBrain` | método | `DeactivateDebug` | public | N01 §doc |
| `BaseBrain.cs:51` | `BaseBrain` | método | `FindPoint` | public | N01 §doc |
| `BaseBrain.cs:60` | `BaseBrain` | método | `ActivateLayers` | public | N01 §doc |
| `BaseBrain.cs:68` | `BaseBrain` | método | `CalcActionNextFrame` | public | N01 §doc |
| `BaseBrain.cs:73` | `BaseBrain` | método | `DebugHandler` | public | N01 §doc |
| `BaseBrain.cs:78` | `BaseBrain` | método | `ShortName` | public abstract | N01 §doc |
| `BaseBrain.cs:80` | `BaseBrain` | método | `EventsPriority` | public abstract | N01 §doc |
| `BaseBrain.cs:82` | `BaseBrain` | método | `method_5` | public | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:9` | `BaseLogicLayerAbstractClass` | campo | `BotOwner_0` | public | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:12` | `BaseLogicLayerAbstractClass` | campo | `Bool_1` | public | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:15` | `BaseLogicLayerAbstractClass` | campo | `AICoreActionEndStruct` | public | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:18` | `BaseLogicLayerAbstractClass` | campo | `AICoreActionEndStruct_1` | public | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:22` | `BaseLogicLayerAbstractClass` | campo | `Int_0` | public | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:33` | `BaseLogicLayerAbstractClass` | método | `HoldOrCover` | public static | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:42` | `BaseLogicLayerAbstractClass` | método | `HoldOrCoverRun` | public static | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:51` | `BaseLogicLayerAbstractClass` | construtor | `BaseLogicLayerAbstractClass` |  | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:57` | `BaseLogicLayerAbstractClass` | método | `DecisionChanged` | public override | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:67` | `BaseLogicLayerAbstractClass` | método | `ShallEndCurrentDecision` | public override | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:273` | `BaseLogicLayerAbstractClass` | método | `method_0` | public | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:278` | `BaseLogicLayerAbstractClass` | método | `method_1` | public | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:283` | `BaseLogicLayerAbstractClass` | método | `EndAttackMovingWithSuppress` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:288` | `BaseLogicLayerAbstractClass` | método | `EndGoToPoint` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:293` | `BaseLogicLayerAbstractClass` | método | `EndStandBy` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:298` | `BaseLogicLayerAbstractClass` | método | `EndGoToLootPointNode` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:303` | `BaseLogicLayerAbstractClass` | método | `EndGoToExfiltrationPointNode` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:308` | `BaseLogicLayerAbstractClass` | método | `EndKhorovodChristmasEvent` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:313` | `BaseLogicLayerAbstractClass` | método | `EndSummon` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:318` | `BaseLogicLayerAbstractClass` | método | `method_2` | public | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:328` | `BaseLogicLayerAbstractClass` | método | `EndDoGiftChristmasEvent` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:333` | `BaseLogicLayerAbstractClass` | método | `EndTurnAway` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:338` | `BaseLogicLayerAbstractClass` | método | `EndDogFight` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:343` | `BaseLogicLayerAbstractClass` | método | `EndRunToStationary` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:348` | `BaseLogicLayerAbstractClass` | método | `EndPanicSitting` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:353` | `BaseLogicLayerAbstractClass` | método | `EndRunToEnemyZigZag` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:358` | `BaseLogicLayerAbstractClass` | método | `EndRunToEnemy` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:363` | `BaseLogicLayerAbstractClass` | método | `EndSuppressFire` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:368` | `BaseLogicLayerAbstractClass` | método | `EndGoToCoverPoint` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:373` | `BaseLogicLayerAbstractClass` | método | `EndPlayerFollow` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:378` | `BaseLogicLayerAbstractClass` | método | `EndRepairMalfunction` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:387` | `BaseLogicLayerAbstractClass` | método | `EndPlantMine` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:396` | `BaseLogicLayerAbstractClass` | método | `EndMoveStealthy` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:401` | `BaseLogicLayerAbstractClass` | método | `EndAttackMovingFlank` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:406` | `BaseLogicLayerAbstractClass` | método | `EndCrawlNode` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:411` | `BaseLogicLayerAbstractClass` | método | `EndLayNode` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:416` | `BaseLogicLayerAbstractClass` | método | `EndSearch` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:421` | `BaseLogicLayerAbstractClass` | método | `EndShootFromCover` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:426` | `BaseLogicLayerAbstractClass` | método | `EndHeal` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:431` | `BaseLogicLayerAbstractClass` | método | `EndSimplePatrol` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:436` | `BaseLogicLayerAbstractClass` | método | `EndShootFromPlace` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:441` | `BaseLogicLayerAbstractClass` | método | `EndAttackMoving` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:446` | `BaseLogicLayerAbstractClass` | método | `EndRunToCover` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:451` | `BaseLogicLayerAbstractClass` | método | `EndSuppressGrenade` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:456` | `BaseLogicLayerAbstractClass` | método | `EndRunAndThrowGrenadeFromPlace` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:465` | `BaseLogicLayerAbstractClass` | método | `EndThrowGrenadeFromPlace` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:474` | `BaseLogicLayerAbstractClass` | método | `EndOneMeleeAttack` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:479` | `BaseLogicLayerAbstractClass` | método | `EndHealAnotherTarget` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:484` | `BaseLogicLayerAbstractClass` | método | `EndAxeTarget` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:489` | `BaseLogicLayerAbstractClass` | método | `EndStimulators` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:494` | `BaseLogicLayerAbstractClass` | método | `EndShootFromStationary` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:499` | `BaseLogicLayerAbstractClass` | método | `EndSuppressStationary` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:504` | `BaseLogicLayerAbstractClass` | método | `EndGrenadeSuicide` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:509` | `BaseLogicLayerAbstractClass` | método | `EndGoSomePointTactical` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:514` | `BaseLogicLayerAbstractClass` | método | `EndGoToCoverPointTactical` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:519` | `BaseLogicLayerAbstractClass` | método | `EndLeaveMap` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:524` | `BaseLogicLayerAbstractClass` | método | `EndDeadBody` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:529` | `BaseLogicLayerAbstractClass` | método | `EndFriendlyTilt` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:534` | `BaseLogicLayerAbstractClass` | método | `EndEatDrink` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:539` | `BaseLogicLayerAbstractClass` | método | `EndWatchSecondWeapon` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:544` | `BaseLogicLayerAbstractClass` | método | `EndRunToCoverZigZag` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:549` | `BaseLogicLayerAbstractClass` | método | `EndRunAwayGrenade` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:554` | `BaseLogicLayerAbstractClass` | método | `EndRunAwayBTR` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:559` | `BaseLogicLayerAbstractClass` | método | `EndDeactivateMine` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:564` | `BaseLogicLayerAbstractClass` | método | `EndFollowerPatrolItem` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:569` | `BaseLogicLayerAbstractClass` | método | `EndAlternativePatrol` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:574` | `BaseLogicLayerAbstractClass` | método | `EndTakeItem` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:579` | `BaseLogicLayerAbstractClass` | método | `EndDropItem` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:584` | `BaseLogicLayerAbstractClass` | método | `EndGestus` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:589` | `BaseLogicLayerAbstractClass` | método | `EndPeaceful` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:594` | `BaseLogicLayerAbstractClass` | método | `EndPeaceHardAim` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:599` | `BaseLogicLayerAbstractClass` | método | `EndPeaceLook` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:604` | `BaseLogicLayerAbstractClass` | método | `EndGoToEnemyZigZag` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:609` | `BaseLogicLayerAbstractClass` | método | `EndGoToEnemy` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:614` | `BaseLogicLayerAbstractClass` | método | `EndHoldPosition` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:619` | `BaseLogicLayerAbstractClass` | método | `EndFlashed` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:628` | `BaseLogicLayerAbstractClass` | método | `EndShootToSmoke` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:633` | `BaseLogicLayerAbstractClass` | método | `EndDoorOpenRequest` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:638` | `BaseLogicLayerAbstractClass` | método | `EndWarnPlayer` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:643` | `BaseLogicLayerAbstractClass` | método | `EndFollowMeRequest` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:648` | `BaseLogicLayerAbstractClass` | método | `EndDebugMove` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:653` | `BaseLogicLayerAbstractClass` | método | `EndDebugRun` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:658` | `BaseLogicLayerAbstractClass` | método | `EndDebugDrop` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:663` | `BaseLogicLayerAbstractClass` | método | `EndDebugTake` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:668` | `BaseLogicLayerAbstractClass` | método | `EndDebugGestus` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:673` | `BaseLogicLayerAbstractClass` | método | `EndDebugLay` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:678` | `BaseLogicLayerAbstractClass` | método | `EndDebugGrenade` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:683` | `BaseLogicLayerAbstractClass` | método | `EndDebugMelee` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:688` | `BaseLogicLayerAbstractClass` | método | `EndDebugTaticalShuttle` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:693` | `BaseLogicLayerAbstractClass` | método | `EndDebugShuttle` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:698` | `BaseLogicLayerAbstractClass` | método | `EndDebugMeleeChange` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:703` | `BaseLogicLayerAbstractClass` | método | `EndDebugRotateHead` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:708` | `BaseLogicLayerAbstractClass` | método | `EndDebugRotate` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:713` | `BaseLogicLayerAbstractClass` | método | `EndDebugRotateLay` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:718` | `BaseLogicLayerAbstractClass` | método | `EndDebugRunToPoint` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:723` | `BaseLogicLayerAbstractClass` | método | `EndDebugRunToCloseCover` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:728` | `BaseLogicLayerAbstractClass` | método | `EndDebugZigZagRunNode` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:733` | `BaseLogicLayerAbstractClass` | método | `EndMedsNode` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:738` | `BaseLogicLayerAbstractClass` | método | `EndDebugShoot` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:743` | `BaseLogicLayerAbstractClass` | método | `EndDebugStationary` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:748` | `BaseLogicLayerAbstractClass` | método | `EndDebugWeaponChange` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:753` | `BaseLogicLayerAbstractClass` | método | `EndDebugTacticalMove` | public virtual | N01 §doc |
| `BaseLogicLayerAbstractClass.cs:758` | `BaseLogicLayerAbstractClass` | método | `EndRunAwayArtillery` | public virtual | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:10` | `BaseLogicLayerSimpleAbstractClass` | campo | `Float_0` | public const | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:13` | `BaseLogicLayerSimpleAbstractClass` | campo | `Float_1` | public const | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:19` | `BaseLogicLayerSimpleAbstractClass` | campo | `Bool_2` | public | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:22` | `BaseLogicLayerSimpleAbstractClass` | campo | `Float_2` | public | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:25` | `BaseLogicLayerSimpleAbstractClass` | campo | `Nullable_0` | public | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:28` | `BaseLogicLayerSimpleAbstractClass` | campo | `Bool_3` | public | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:30` | `BaseLogicLayerSimpleAbstractClass` | método | `TryMoveToEnemy` | public static | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:54` | `BaseLogicLayerSimpleAbstractClass` | método | `CheckMedsToStop` | public static | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:72` | `BaseLogicLayerSimpleAbstractClass` | método | `IsPointInsideDangerZone` | public static | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:89` | `BaseLogicLayerSimpleAbstractClass` | construtor | `BaseLogicLayerSimpleAbstractClass` |  | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:94` | `BaseLogicLayerSimpleAbstractClass` | método | `method_3` | public | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:99` | `BaseLogicLayerSimpleAbstractClass` | método | `FindPoint` | public virtual | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:122` | `BaseLogicLayerSimpleAbstractClass` | método | `CalcActionNextFrame` | public | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:128` | `BaseLogicLayerSimpleAbstractClass` | método | `method_4` | public | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:137` | `BaseLogicLayerSimpleAbstractClass` | método | `method_5` | public | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:151` | `BaseLogicLayerSimpleAbstractClass` | método | `method_6` | public | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:177` | `BaseLogicLayerSimpleAbstractClass` | método | `method_7` | public | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:191` | `BaseLogicLayerSimpleAbstractClass` | método | `HoldFor` | public virtual | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:218` | `BaseLogicLayerSimpleAbstractClass` | método | `method_9` | public | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:223` | `BaseLogicLayerSimpleAbstractClass` | método | `method_10` | public | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:239` | `BaseLogicLayerSimpleAbstractClass` | método | `method_11` | public | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:248` | `BaseLogicLayerSimpleAbstractClass` | método | `EndRunAwayGrenade` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:253` | `BaseLogicLayerSimpleAbstractClass` | método | `EndSimplePatrol` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:258` | `BaseLogicLayerSimpleAbstractClass` | método | `EndGoToPoint` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:272` | `BaseLogicLayerSimpleAbstractClass` | método | `EndLayNode` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:294` | `BaseLogicLayerSimpleAbstractClass` | método | `EndAlternativePatrol` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:299` | `BaseLogicLayerSimpleAbstractClass` | método | `EndFollowerPatrolItem` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:304` | `BaseLogicLayerSimpleAbstractClass` | método | `EndTakeItem` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:309` | `BaseLogicLayerSimpleAbstractClass` | método | `EndDropItem` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:314` | `BaseLogicLayerSimpleAbstractClass` | método | `EndGestus` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:319` | `BaseLogicLayerSimpleAbstractClass` | método | `EndPeaceHardAim` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:324` | `BaseLogicLayerSimpleAbstractClass` | método | `EndPeaceLook` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:329` | `BaseLogicLayerSimpleAbstractClass` | método | `EndEatDrink` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:334` | `BaseLogicLayerSimpleAbstractClass` | método | `EndFriendlyTilt` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:339` | `BaseLogicLayerSimpleAbstractClass` | método | `EndDeadBody` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:344` | `BaseLogicLayerSimpleAbstractClass` | método | `EndLeaveMap` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:349` | `BaseLogicLayerSimpleAbstractClass` | método | `EndShootFromPlace` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:383` | `BaseLogicLayerSimpleAbstractClass` | método | `EndGrenadeSuicide` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:388` | `BaseLogicLayerSimpleAbstractClass` | método | `EndAxeTarget` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:393` | `BaseLogicLayerSimpleAbstractClass` | método | `EndHealAnotherTarget` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:398` | `BaseLogicLayerSimpleAbstractClass` | método | `EndStimulators` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:407` | `BaseLogicLayerSimpleAbstractClass` | método | `EndSuppressStationary` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:425` | `BaseLogicLayerSimpleAbstractClass` | método | `EndRunToStationary` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:438` | `BaseLogicLayerSimpleAbstractClass` | método | `EndPanicSitting` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:443` | `BaseLogicLayerSimpleAbstractClass` | método | `EndRunToEnemyZigZag` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:448` | `BaseLogicLayerSimpleAbstractClass` | método | `EndOneMeleeAttack` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:466` | `BaseLogicLayerSimpleAbstractClass` | método | `EndRunToEnemy` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:476` | `BaseLogicLayerSimpleAbstractClass` | método | `EndSuppressFire` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:486` | `BaseLogicLayerSimpleAbstractClass` | método | `EndStandBy` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:491` | `BaseLogicLayerSimpleAbstractClass` | método | `EndTurnAway` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:496` | `BaseLogicLayerSimpleAbstractClass` | método | `EndDogFight` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:506` | `BaseLogicLayerSimpleAbstractClass` | método | `EndShootFromCover` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:515` | `BaseLogicLayerSimpleAbstractClass` | método | `EndSearch` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:520` | `BaseLogicLayerSimpleAbstractClass` | método | `EndSuppressGrenade` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:537` | `BaseLogicLayerSimpleAbstractClass` | método | `EndGoToCoverPoint` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:551` | `BaseLogicLayerSimpleAbstractClass` | método | `CanSearchEnemy` | public virtual | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:573` | `BaseLogicLayerSimpleAbstractClass` | método | `method_12` | public | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:578` | `BaseLogicLayerSimpleAbstractClass` | método | `EndHeal` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:587` | `BaseLogicLayerSimpleAbstractClass` | método | `EndGoToEnemy` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:597` | `BaseLogicLayerSimpleAbstractClass` | método | `EndAttackMoving` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:618` | `BaseLogicLayerSimpleAbstractClass` | método | `EndHoldPosition` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:650` | `BaseLogicLayerSimpleAbstractClass` | método | `EndRunToCoverZigZag` | public override | N01 §doc |
| `BaseLogicLayerSimpleAbstractClass.cs:655` | `BaseLogicLayerSimpleAbstractClass` | método | `EndRunToCover` | public override | N01 §doc |
| `BotActionNodesClass.cs:10` | `BotActionNodesClass` | campo | `HashSet_0` | public static | N01 §doc |
| `BotActionNodesClass.cs:12` | `BotActionNodesClass` | método | `CreateNode` | public static | N01 §doc |
| `BotActionNodesClass.cs:212` | `BotActionNodesClass` | método | `ActionsList` | public static | N01 §doc |
| `BotActionNodesClass.cs:285` | `BotActionNodesClass` | método | `smethod_0` | public static | N01 §doc |
| `BotNodeAbstractClass.cs:4` | `BotNodeAbstractClass` | método | `UpdateNodeByMain` | public abstract | N01 §doc |
| `BotNodeAbstractClass.cs:6` | `BotNodeAbstractClass` | método | `Dispose` | public virtual | N01 §doc |
| `BotNodeAbstractClass.cs:10` | `BotNodeAbstractClass` | construtor | `BotNodeAbstractClass` |  | N01 §doc |
| `GClass176-1.cs:4` | `GClass176` | construtor | `GClass176` |  | N01 §doc |
| `GClass176-1.cs:8` | `GClass176` | método | `Awake` | public virtual | N01 §doc |
| `GClass176-1.cs:12` | `GClass176` | método | `UpdateNodeByBrain` | public abstract | N01 §doc |
| `GClass176-1.cs:14` | `GClass176` | método | `UpdateNodeByMain` | public override | N01 §doc |
| `GClass177-1.cs:8` | `GClass177` | campo | `BotOwner_0` | public | N01 §doc |
| `GClass177-1.cs:10` | `GClass177` | construtor | `GClass177` |  | N01 §doc |
| `GClass200-1.cs:7` | `GClass200` | campo | `WithDoor` | public | N01 §doc |
| `GClass200-1.cs:10` | `GClass200` | campo | `BotObserveDataClass` | public | N01 §doc |
| `GClass200-1.cs:12` | `GClass200` | construtor | `GClass200` |  | N01 §doc |
| `GClass200-1.cs:18` | `GClass200` | método | `method_0` | public | N01 §doc |
| `GClass200-1.cs:24` | `GClass200` | método | `method_1` | public | N01 §doc |
| `GClass200-1.cs:33` | `GClass200` | método | `method_2` | public | N01 §doc |
| `GClass200-1.cs:40` | `GClass200` | método | `method_3` | public | N01 §doc |
| `GClass200-1.cs:47` | `GClass200` | método | `method_4` | public | N01 §doc |
| `GClass26.cs:4` | `GClass26` | construtor | `GClass26` |  | N01 §doc |
| `GClass32.cs:9` | `GClass32` | campo | `List_0` | public | N01 §doc |
| `GClass32.cs:12` | `GClass32` | campo | `HashSet_0` | public | N01 §doc |
| `GClass32.cs:15` | `GClass32` | campo | `Bool_0` | public | N01 §doc |
| `GClass32.cs:18` | `GClass32` | campo | `Bool_1` | public | N01 §doc |
| `GClass32.cs:22` | `GClass32` | campo | `String_0` | public | N01 §doc |
| `GClass32.cs:26` | `GClass32` | campo | `Int_0` | public | N01 §doc |
| `GClass32.cs:30` | `GClass32` | campo | `Int_1` | public | N01 §doc |
| `GClass32.cs:34` | `GClass32` | campo | `Float_0` | public | N01 §doc |
| `GClass32.cs:38` | `GClass32` | campo | `String_1` | public | N01 §doc |
| `GClass32.cs:42` | `GClass32` | campo | `String_2` | public | N01 §doc |
| `GClass32.cs:46` | `GClass32` | campo | `String_3` | public | N01 §doc |
| `GClass32.cs:50` | `GClass32` | campo | `String_4` | public | N01 §doc |
| `GClass32.cs:54` | `GClass32` | campo | `String_5` | public | N01 §doc |
| `GClass32.cs:177` | `GClass32` | construtor | `GClass32` |  | N01 §doc |
| `GClass32.cs:182` | `GClass32` | método | `GetCustomData` | public abstract | N01 §doc |
| `GClass32.cs:184` | `GClass32` | método | `IsProblem` | public | N01 §doc |
| `GClass32.cs:193` | `GClass32` | método | `NodeRepeats` | public | N01 §doc |
| `GClass32.cs:202` | `GClass32` | método | `Update` | public abstract | N01 §doc |
| `GClass32.cs:204` | `GClass32` | método | `GetAllLAyersName` | public | N01 §doc |
| `GClass32.cs:209` | `GClass32` | método | `OnDrawGizmos` | public virtual | N01 §doc |
| `GClass32.cs:213` | `GClass32` | método | `AddLayer` | public | N01 §doc |
| `GClass32.cs:224` | `GClass32` | método | `ActivateLayer` | public | N01 §doc |
| `GClass32.cs:229` | `GClass32` | método | `IsLayerActive` | public | N01 §doc |
| `GClass32.cs:234` | `GClass32` | método | `Deactivate` | public | N01 §doc |
| `GClass32.cs:239` | `GClass32` | método | `method_0` | public | N01 §doc |
| `GClass32.cs:244` | `GClass32` | método | `method_1` | public | N01 §doc |
| `GClass32.cs:250` | `GClass32` | método | `method_2` | public | N01 §doc |
| `GClass32.cs:283` | `GClass32` | método | `method_3` | public | N01 §doc |
| `GClass32.cs:288` | `GClass32` | método | `method_4` | public | N01 §doc |
| `GClass429.cs:8` | `GClass429` | campo | `BotOwner_0` | public | N01 §doc |
| `GClass429.cs:10` | `GClass429` | construtor | `GClass429` |  | N01 §doc |
| `StandartBotBrain.cs:11` | `StandartBotBrain` | propriedade | `BaseBrain` | public | N01 §doc |
| `StandartBotBrain.cs:14` | `StandartBotBrain` | propriedade | `GetStateName` | public | N01 §doc |
| `StandartBotBrain.cs:28` | `StandartBotBrain` | campo | `OnSetStrategy` | public | N01 §doc |
| `StandartBotBrain.cs:30` | `StandartBotBrain` | construtor | `StandartBotBrain` |  | N01 §doc |
| `StandartBotBrain.cs:35` | `StandartBotBrain` | método | `GetCustomData` | public | N01 §doc |
| `StandartBotBrain.cs:40` | `StandartBotBrain` | método | `Activate` | public | N01 §doc |
| `StandartBotBrain.cs:211` | `StandartBotBrain` | método | `IsProblem` | public | N01 §doc |
| `StandartBotBrain.cs:216` | `StandartBotBrain` | método | `SetHandlerName` | public | N01 §doc |
| `StandartBotBrain.cs:221` | `StandartBotBrain` | método | `Deactivate` | public | N01 §doc |
| `StandartBotBrain.cs:226` | `StandartBotBrain` | método | `ActiveLayerName` | public | N01 §doc |
| `StandartBotBrain.cs:231` | `StandartBotBrain` | método | `GetLastNode` | public | N01 §doc |
| `StandartBotBrain.cs:236` | `StandartBotBrain` | método | `GetActiveNodeReason` | public | N01 §doc |
| `StandartBotBrain.cs:241` | `StandartBotBrain` | método | `FindPoint` | public | N01 §doc |
| `StandartBotBrain.cs:246` | `StandartBotBrain` | método | `DebugHandler` | public | N01 §doc |
| `StandartBotBrain.cs:251` | `StandartBotBrain` | método | `Dispose` | public | N01 §doc |
| `StandartBotBrain.cs:257` | `StandartBotBrain` | método | `NodeRepeats` | public | N01 §doc |
| `StandartBotBrain.cs:263` | `StandartBotBrain` | método | `method_0` | public | N01 §doc |
