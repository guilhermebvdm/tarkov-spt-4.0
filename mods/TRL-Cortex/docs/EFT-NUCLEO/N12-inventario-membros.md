# Inventário — EFT núcleo — N12 Subsistemas de paz, itens e grupo (catálogo)

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **26** · Linhas: **4205**
- Tipos: **35**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `BotDeadBodyWork.cs` | 572 | BotDeadBodyWork, ELookState, Class18| N12 | N12 §doc |
| `BotEatDrinkData.cs` | 195 | BotEatDrinkData, Class26| N12 | N12 §doc |
| `BotExfiltrationData.cs` | 62 | BotExfiltrationDat| N12 | N12 §doc |
| `BotExternalItemsController.cs` | 48 | BotExternalItemsControlle| N12 | N12 §doc |
| `BotFollower.cs` | 262 | BotFollowe| N12 | N12 §doc |
| `BotGameEventsData.cs` | 18 | BotGameEventsDat| N12 | N12 §doc |
| `BotGesture.cs` | 152 | BotGesture, Class26| N12 | N12 §doc |
| `BotGiftData.cs` | 169 | BotGiftDat| N12 | N12 §doc |
| `BotGoToPointData.cs` | 103 | BotGoToPointDat| N12 | N12 §doc |
| `BotHealAnotherTarget.cs` | 84 | BotHealAnotherTarge| N12 | N12 §doc |
| `BotHealingBySomebody.cs` | 36 | BotHealingBySomebod| N12 | N12 §doc |
| `BotItemDropper.cs` | 111 | BotItemDroppe| N12 | N12 §doc |
| `BotItemTaker.cs` | 463 | BotItemTaker, Class264, Class26| N12 | N12 §doc |
| `BotLeaveData.cs` | 176 | BotLeaveDat| N12 | N12 §doc |
| `BotLootOpener.cs` | 53 | BotLootOpene| N12 | N12 §doc |
| `BotLoyaltyData.cs` | 49 | BotLoyaltyDat| N12 | N12 §doc |
| `BotMagazineChecker.cs` | 23 | BotMagazineChecke| N12 | N12 §doc |
| `BotPeaceHardAim.cs` | 133 | BotPeaceHardAi| N12 | N12 §doc |
| `BotPeaceLook.cs` | 104 | BotPeaceLoo| N12 | N12 §doc |
| `BotPeacefulActions.cs` | 236 | BotPeacefulActions, Class26| N12 | N12 §doc |
| `BotPersonalStats.cs` | 394 | BotPersonalStat| N12 | N12 §doc |
| `BotPlanDropItem.cs` | 139 | BotPlanDropItem, Class26| N12 | N12 §doc |
| `BotPlayerFollowData.cs` | 235 | BotPlayerFollowDat| N12 | N12 §doc |
| `BotPriorityAxeTarget.cs` | 212 | BotPriorityAxeTarget, Class25| N12 | N12 §doc |
| `BotRandomPlanItemDropper.cs` | 100 | BotRandomPlanItemDroppe| N12 | N12 §doc |
| `DeadBodyData.cs` | 76 | DeadBodyDat| N12 | N12 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `BotDeadBodyWork.cs:11` | class | `BotDeadBodyWork` | public | GClass429 | N12 §doc |
| `BotDeadBodyWork.cs:13` | enum | `ELookState` | public |  | N12 §doc |
| `BotDeadBodyWork.cs:27` | class | `Class183` | public |  | N12 §doc |
| `BotEatDrinkData.cs:9` | class | `BotEatDrinkData` | public | GClass429 | N12 §doc |
| `BotEatDrinkData.cs:12` | class | `Class260` | public |  | N12 §doc |
| `BotExfiltrationData.cs:5` | class | `BotExfiltrationData` | public | GClass429 | N12 §doc |
| `BotExternalItemsController.cs:6` | class | `BotExternalItemsController` | public | GClass429(owner) | N12 §doc |
| `BotFollower.cs:7` | class | `BotFollower` | public | GClass429 | N12 §doc |
| `BotGameEventsData.cs:4` | class | `BotGameEventsData` | public | GClass429 | N12 §doc |
| `BotGesture.cs:8` | class | `BotGesture` | public | GClass429(owner) | N12 §doc |
| `BotGesture.cs:11` | class | `Class262` | public |  | N12 §doc |
| `BotGiftData.cs:8` | class | `BotGiftData` | public | GClass429 | N12 §doc |
| `BotGoToPointData.cs:6` | class | `BotGoToPointData` | public | GClass429 | N12 §doc |
| `BotHealAnotherTarget.cs:6` | class | `BotHealAnotherTarget` | public | GClass429 | N12 §doc |
| `BotHealingBySomebody.cs:5` | class | `BotHealingBySomebody` | public | GClass429 | N12 §doc |
| `BotItemDropper.cs:9` | class | `BotItemDropper` | public | GClass429 | N12 §doc |
| `BotItemTaker.cs:12` | class | `BotItemTaker` | public | GClass429 | N12 §doc |
| `BotItemTaker.cs:15` | class | `Class264` | public |  | N12 §doc |
| `BotItemTaker.cs:70` | class | `Class265` | public |  | N12 §doc |
| `BotLeaveData.cs:7` | class | `BotLeaveData` | public | GClass429 | N12 §doc |
| `BotLootOpener.cs:6` | class | `BotLootOpener` | public | GClass429 | N12 §doc |
| `BotLoyaltyData.cs:5` | class | `BotLoyaltyData` | public | GClass429(owner) | N12 §doc |
| `BotMagazineChecker.cs:5` | class | `BotMagazineChecker` | public | GClass429 | N12 §doc |
| `BotPeaceHardAim.cs:5` | class | `BotPeaceHardAim` | public | GClass429 | N12 §doc |
| `BotPeaceLook.cs:5` | class | `BotPeaceLook` | public | GClass429 | N12 §doc |
| `BotPeacefulActions.cs:7` | class | `BotPeacefulActions` | public | GClass429 | N12 §doc |
| `BotPeacefulActions.cs:10` | class | `Class263` | public |  | N12 §doc |
| `BotPersonalStats.cs:8` | class | `BotPersonalStats` | public |  | N12 §doc |
| `BotPlanDropItem.cs:8` | class | `BotPlanDropItem` | public | GClass429 | N12 §doc |
| `BotPlanDropItem.cs:12` | class | `Class266` | public |  | N12 §doc |
| `BotPlayerFollowData.cs:7` | class | `BotPlayerFollowData` | public | GClass429 | N12 §doc |
| `BotPriorityAxeTarget.cs:7` | class | `BotPriorityAxeTarget` | public | GClass429 | N12 §doc |
| `BotPriorityAxeTarget.cs:10` | class | `Class250` | public |  | N12 §doc |
| `BotRandomPlanItemDropper.cs:7` | class | `BotRandomPlanItemDropper` | public | GClass429(owner) | N12 §doc |
| `DeadBodyData.cs:6` | class | `DeadBodyData` | public | GClass429 | N12 §doc |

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
| `BotDeadBodyWork.cs:29` | `Class183` | campo | `class183_0` | public static readonly | N12 §doc |
| `BotDeadBodyWork.cs:33` | `Class183` | método | `method_0` | public | N12 §doc |
| `BotDeadBodyWork.cs:40` | `BotDeadBodyWork` | campo | `MOVEITEM_TRANSACTION_DELAY` | public const | |
| `BotDeadBodyWork.cs:43` | `BotDeadBodyWork` | campo | `Bodies` | public | N12 §doc |
| `BotDeadBodyWork.cs:46` | `BotDeadBodyWork` | campo | `NextCheckClose` | public | N12 §doc |
| `BotDeadBodyWork.cs:49` | `BotDeadBodyWork` | campo | `NextPosibleGo` | public | N12 §doc |
| `BotDeadBodyWork.cs:52` | `BotDeadBodyWork` | campo | `NextCheckBody` | public | N12 §doc |
| `BotDeadBodyWork.cs:55` | `BotDeadBodyWork` | campo | `NextShallStopCheck` | public | N12 §doc |
| `BotDeadBodyWork.cs:58` | `BotDeadBodyWork` | campo | `LastBodyDistCheck` | public | N12 §doc |
| `BotDeadBodyWork.cs:61` | `BotDeadBodyWork` | campo | `LeaveBodyTime` | public | N12 §doc |
| `BotDeadBodyWork.cs:64` | `BotDeadBodyWork` | campo | `LookInProgress` | public | N12 §doc |
| `BotDeadBodyWork.cs:67` | `BotDeadBodyWork` | campo | `LastDesicion` | public | N12 §doc |
| `BotDeadBodyWork.cs:70` | `BotDeadBodyWork` | campo | `ActiveBody` | public | N12 §doc |
| `BotDeadBodyWork.cs:73` | `BotDeadBodyWork` | campo | `IsStay` | public | N12 §doc |
| `BotDeadBodyWork.cs:76` | `BotDeadBodyWork` | campo | `CurLookState` | public | N12 §doc |
| `BotDeadBodyWork.cs:79` | `BotDeadBodyWork` | campo | `UnpauseTime` | public | N12 §doc |
| `BotDeadBodyWork.cs:82` | `BotDeadBodyWork` | campo | `ItemsCache` | public | N12 §doc |
| `BotDeadBodyWork.cs:85` | `BotDeadBodyWork` | campo | `ContainersCache` | public | N12 §doc |
| `BotDeadBodyWork.cs:91` | `BotDeadBodyWork` | campo | `TakeItemsLeft` | public | N12 §doc |
| `BotDeadBodyWork.cs:94` | `BotDeadBodyWork` | campo | `CurItemIndex` | public | N12 §doc |
| `BotDeadBodyWork.cs:97` | `BotDeadBodyWork` | campo | `MoveItemTask` | public | N12 §doc |
| `BotDeadBodyWork.cs:100` | `BotDeadBodyWork` | campo | `CachedOffset` | public | N12 §doc |
| `BotDeadBodyWork.cs:102` | `BotDeadBodyWork` | campo | `LOOK_TO_CLOSE_SAFE_SDIST` | public const | |
| `BotDeadBodyWork.cs:104` | `BotDeadBodyWork` | propriedade | `Single_0` | public | N12 §doc |
| `BotDeadBodyWork.cs:107` | `BotDeadBodyWork` | propriedade | `ShallUse` | public | N12 §doc |
| `BotDeadBodyWork.cs:121` | `BotDeadBodyWork` | campo | `OnStartLookToBody` | public | N12 §doc |
| `BotDeadBodyWork.cs:123` | `BotDeadBodyWork` | construtor | `BotDeadBodyWork` |  | N12 §doc |
| `BotDeadBodyWork.cs:132` | `BotDeadBodyWork` | método | `LookToLoot` | public static | N12 §doc |
| `BotDeadBodyWork.cs:147` | `BotDeadBodyWork` | método | `method_0` | public | N12 §doc |
| `BotDeadBodyWork.cs:191` | `BotDeadBodyWork` | método | `method_1` | public | N12 §doc |
| `BotDeadBodyWork.cs:196` | `BotDeadBodyWork` | método | `method_2` | public | N12 §doc |
| `BotDeadBodyWork.cs:404` | `BotDeadBodyWork` | método | `Activate` | public | N12 §doc |
| `BotDeadBodyWork.cs:408` | `BotDeadBodyWork` | método | `UpdateCheck` | public | N12 §doc |
| `BotDeadBodyWork.cs:423` | `BotDeadBodyWork` | método | `ManualUpdate` | public | N12 §doc |
| `BotDeadBodyWork.cs:447` | `BotDeadBodyWork` | método | `IsClose` | public | N12 §doc |
| `BotDeadBodyWork.cs:464` | `BotDeadBodyWork` | método | `method_3` | public | N12 §doc |
| `BotDeadBodyWork.cs:482` | `BotDeadBodyWork` | método | `method_4` | public | N12 §doc |
| `BotDeadBodyWork.cs:503` | `BotDeadBodyWork` | método | `method_5` | public | N12 §doc |
| `BotDeadBodyWork.cs:515` | `BotDeadBodyWork` | método | `method_6` | public | N12 §doc |
| `BotDeadBodyWork.cs:519` | `BotDeadBodyWork` | método | `method_7` | public | N12 §doc |
| `BotDeadBodyWork.cs:528` | `BotDeadBodyWork` | método | `method_8` | public | N12 §doc |
| `BotDeadBodyWork.cs:544` | `BotDeadBodyWork` | método | `method_9` | public | N12 §doc |
| `BotDeadBodyWork.cs:564` | `BotDeadBodyWork` | método | `method_10` | public | N12 §doc |
| `BotEatDrinkData.cs:14` | `Class260` | campo | `callback` | public | N12 §doc |
| `BotEatDrinkData.cs:16` | `Class260` | campo | `botEatDrinkData_0` | public | N12 §doc |
| `BotEatDrinkData.cs:18` | `Class260` | campo | `callback_0` | public | N12 §doc |
| `BotEatDrinkData.cs:20` | `Class260` | método | `method_0` | public | N12 §doc |
| `BotEatDrinkData.cs:36` | `Class260` | método | `method_1` | public | N12 §doc |
| `BotEatDrinkData.cs:48` | `BotEatDrinkData` | campo | `START_TIME_OFFSET` | public const | |
| `BotEatDrinkData.cs:51` | `BotEatDrinkData` | campo | `Callback` | public | N12 §doc |
| `BotEatDrinkData.cs:54` | `BotEatDrinkData` | campo | `ItemsToUse` | public | N12 §doc |
| `BotEatDrinkData.cs:57` | `BotEatDrinkData` | campo | `NextPossibleUseTime` | public | N12 §doc |
| `BotEatDrinkData.cs:60` | `BotEatDrinkData` | campo | `Using_1` | public | N12 §doc |
| `BotEatDrinkData.cs:63` | `BotEatDrinkData` | campo | `HaveItems` | public | N12 §doc |
| `BotEatDrinkData.cs:66` | `BotEatDrinkData` | campo | `FoodToUse` | public | N12 §doc |
| `BotEatDrinkData.cs:69` | `BotEatDrinkData` | campo | `LookTo` | public | N12 §doc |
| `BotEatDrinkData.cs:72` | `BotEatDrinkData` | campo | `ShallStart` | public | N12 §doc |
| `BotEatDrinkData.cs:87` | `BotEatDrinkData` | construtor | `BotEatDrinkData` |  | N12 §doc |
| `BotEatDrinkData.cs:92` | `BotEatDrinkData` | método | `StartDo` | public | N12 §doc |
| `BotEatDrinkData.cs:98` | `BotEatDrinkData` | método | `Activate` | public | N12 §doc |
| `BotEatDrinkData.cs:104` | `BotEatDrinkData` | método | `ManualUpdate` | public | N12 §doc |
| `BotEatDrinkData.cs:127` | `BotEatDrinkData` | método | `HaveEat` | public | N12 §doc |
| `BotEatDrinkData.cs:132` | `BotEatDrinkData` | método | `Apply` | public | N12 §doc |
| `BotEatDrinkData.cs:157` | `BotEatDrinkData` | método | `HaveActions` | public | N12 §doc |
| `BotEatDrinkData.cs:162` | `BotEatDrinkData` | método | `method_0` | public | N12 §doc |
| `BotEatDrinkData.cs:167` | `BotEatDrinkData` | método | `method_1` | public | N12 §doc |
| `BotEatDrinkData.cs:192` | `BotEatDrinkData` | método | `Dispose` | public | N12 §doc |
| `BotExfiltrationData.cs:8` | `BotExfiltrationData` | campo | `MIN_SEC_TO_EXFILTRATION` | public | N12 §doc |
| `BotExfiltrationData.cs:11` | `BotExfiltrationData` | campo | `MAX_SEC_TO_EXFILTRATION` | public | N12 §doc |
| `BotExfiltrationData.cs:14` | `BotExfiltrationData` | campo | `TimeToExfiltration` | public | N12 §doc |
| `BotExfiltrationData.cs:17` | `BotExfiltrationData` | campo | `LeaveTime_1` | public | N12 §doc |
| `BotExfiltrationData.cs:19` | `BotExfiltrationData` | propriedade | `LeaveTime` | public | N12 §doc |
| `BotExfiltrationData.cs:21` | `BotExfiltrationData` | construtor | `BotExfiltrationData` |  | N12 §doc |
| `BotExfiltrationData.cs:34` | `BotExfiltrationData` | método | `BotInExfiltrationArea` | public | N12 §doc |
| `BotExfiltrationData.cs:43` | `BotExfiltrationData` | método | `SetLeaveTime` | public | N12 §doc |
| `BotExfiltrationData.cs:48` | `BotExfiltrationData` | método | `ResetLeaveTime` | public | N12 §doc |
| `BotExfiltrationData.cs:53` | `BotExfiltrationData` | método | `WannaLeave` | public | N12 §doc |
| `BotExternalItemsController.cs:9` | `BotExternalItemsController` | campo | `PickUpedItems` | public | N12 §doc |
| `BotExternalItemsController.cs:11` | `BotExternalItemsController` | método | `Activate` | public | N12 §doc |
| `BotExternalItemsController.cs:17` | `BotExternalItemsController` | método | `HaveItemsToDrop` | public | N12 §doc |
| `BotExternalItemsController.cs:22` | `BotExternalItemsController` | método | `GetRandomItemToDrop` | public | N12 §doc |
| `BotExternalItemsController.cs:27` | `BotExternalItemsController` | método | `method_0` | public | N12 §doc |
| `BotExternalItemsController.cs:32` | `BotExternalItemsController` | método | `method_1` | public | N12 §doc |
| `BotExternalItemsController.cs:37` | `BotExternalItemsController` | método | `Dispose` | public | N12 §doc |
| `BotFollower.cs:10` | `BotFollower` | campo | `PatrolDataFollower_1` | public | N12 §doc |
| `BotFollower.cs:13` | `BotFollower` | campo | `BotFollowerFight_1` | public | N12 §doc |
| `BotFollower.cs:16` | `BotFollower` | propriedade | `BossToFollow` | public | N12 §doc |
| `BotFollower.cs:50` | `BotFollower` | propriedade | `HaveBoss` | public | N12 §doc |
| `BotFollower.cs:53` | `BotFollower` | propriedade | `Index` | public | N12 §doc |
| `BotFollower.cs:67` | `BotFollower` | propriedade | `FollowersTargetCount` | public | N12 §doc |
| `BotFollower.cs:69` | `BotFollower` | campo | `OnBossFinded` | public | N12 §doc |
| `BotFollower.cs:71` | `BotFollower` | campo | `OnBossDead` | public | N12 §doc |
| `BotFollower.cs:73` | `BotFollower` | método | `Create` | public static | N12 §doc |
| `BotFollower.cs:83` | `BotFollower` | construtor | `BotFollower` |  | N12 §doc |
| `BotFollower.cs:88` | `BotFollower` | método | `method_0` | public | N12 §doc |
| `BotFollower.cs:93` | `BotFollower` | método | `Activate` | public virtual | N12 §doc |
| `BotFollower.cs:99` | `BotFollower` | método | `TryFindBoss` | public | N12 §doc |
| `BotFollower.cs:108` | `BotFollower` | método | `SetToFollow` | public virtual | N12 §doc |
| `BotFollower.cs:141` | `BotFollower` | método | `DrawGizmos` | public | N12 §doc |
| `BotFollower.cs:156` | `BotFollower` | método | `DrawGizmosSelected` | public | N12 §doc |
| `BotFollower.cs:164` | `BotFollower` | método | `Update` | public virtual | N12 §doc |
| `BotFollower.cs:168` | `BotFollower` | método | `BossFindAction` | public | N12 §doc |
| `BotFollower.cs:174` | `BotFollower` | método | `method_1` | public | N12 §doc |
| `BotFollower.cs:203` | `BotFollower` | método | `method_2` | public | N12 §doc |
| `BotFollower.cs:232` | `BotFollower` | método | `method_3` | public | N12 §doc |
| `BotFollower.cs:237` | `BotFollower` | método | `method_4` | public | N12 §doc |
| `BotFollower.cs:246` | `BotFollower` | método | `Dispose` | public virtual | N12 §doc |
| `BotGameEventsData.cs:7` | `BotGameEventsData` | propriedade | `KhorovodGameEvent` | public | N12 §doc |
| `BotGameEventsData.cs:10` | `BotGameEventsData` | propriedade | `HalloweenGameEvent` | public | N12 §doc |
| `BotGameEventsData.cs:12` | `BotGameEventsData` | construtor | `BotGameEventsData` |  | N12 §doc |
| `BotGesture.cs:13` | `Class262` | campo | `request` | public | N12 §doc |
| `BotGesture.cs:15` | `Class262` | método | `method_0` | public | N12 §doc |
| `BotGesture.cs:21` | `BotGesture` | campo | `CurRequest` | public | N12 §doc |
| `BotGesture.cs:24` | `BotGesture` | campo | `NextPosibleGestus` | public | N12 §doc |
| `BotGesture.cs:27` | `BotGesture` | campo | `ExecutedTypes` | public | N12 §doc |
| `BotGesture.cs:30` | `BotGesture` | campo | `History` | public | N12 §doc |
| `BotGesture.cs:32` | `BotGesture` | método | `StartExecuteCur` | public | N12 §doc |
| `BotGesture.cs:37` | `BotGesture` | método | `StartSecondPart` | public | N12 §doc |
| `BotGesture.cs:61` | `BotGesture` | método | `TryGestus` | public | N12 §doc |
| `BotGesture.cs:74` | `BotGesture` | método | `HaveRequest` | public | N12 §doc |
| `BotGesture.cs:88` | `BotGesture` | método | `CurRequestExecuting` | public | N12 §doc |
| `BotGesture.cs:97` | `BotGesture` | método | `TryAddRequest` | public | N12 §doc |
| `BotGesture.cs:127` | `BotGesture` | método | `method_0` | public | N12 §doc |
| `BotGiftData.cs:10` | `BotGiftData` | campo | `DROP_GIFT_CLOSE` | public const | |
| `BotGiftData.cs:12` | `BotGiftData` | campo | `DROP_GIFT_DISTANCE` | public const | |
| `BotGiftData.cs:15` | `BotGiftData` | campo | `GIFT_PLAYER_DISTANCE` | public const | |
| `BotGiftData.cs:18` | `BotGiftData` | campo | `GIFT_PLAYER_LOSE_TARGET_DISTANCE` | public const | |
| `BotGiftData.cs:21` | `BotGiftData` | campo | `REPEAT_TRY_GIFT_PLAYER_TIME` | public const | |
| `BotGiftData.cs:24` | `BotGiftData` | campo | `PointToDrop` | public | N12 §doc |
| `BotGiftData.cs:27` | `BotGiftData` | campo | `NextCheckTime` | public | N12 §doc |
| `BotGiftData.cs:30` | `BotGiftData` | campo | `GifterPlayers` | public | N12 §doc |
| `BotGiftData.cs:33` | `BotGiftData` | campo | `BetterGiftsIdPlayer` | public | N12 §doc |
| `BotGiftData.cs:36` | `BotGiftData` | campo | `Slots` | public | N12 §doc |
| `BotGiftData.cs:39` | `BotGiftData` | campo | `AdditionalGiftsLimit` | public | N12 §doc |
| `BotGiftData.cs:42` | `BotGiftData` | campo | `TakenItems` | public | N12 §doc |
| `BotGiftData.cs:45` | `BotGiftData` | propriedade | `GiftTarget` | public | N12 §doc |
| `BotGiftData.cs:47` | `BotGiftData` | construtor | `BotGiftData` |  | N12 §doc |
| `BotGiftData.cs:54` | `BotGiftData` | método | `method_0` | public | N12 §doc |
| `BotGiftData.cs:59` | `BotGiftData` | método | `AddPlayerForBetterGift` | public | N12 §doc |
| `BotGiftData.cs:64` | `BotGiftData` | método | `IsItemTaken` | public | N12 §doc |
| `BotGiftData.cs:69` | `BotGiftData` | método | `HaveUngiftedPlayerNear` | public | N12 §doc |
| `BotGiftData.cs:78` | `BotGiftData` | método | `UpdateGiftTarget` | public | N12 §doc |
| `BotGiftData.cs:111` | `BotGiftData` | método | `SetGiftTarget` | public | N12 §doc |
| `BotGiftData.cs:117` | `BotGiftData` | método | `GetGiftTarget` | public | N12 §doc |
| `BotGiftData.cs:128` | `BotGiftData` | método | `IsPlayerOnDistance` | public | N12 §doc |
| `BotGiftData.cs:142` | `BotGiftData` | método | `Dispose` | public | N12 §doc |
| `BotGiftData.cs:150` | `BotGiftData` | método | `CalcGiftsOnStart` | public | N12 §doc |
| `BotGiftData.cs:165` | `BotGiftData` | método | `IsGood` | public | N12 §doc |
| `BotGoToPointData.cs:9` | `BotGoToPointData` | campo | `PointhRefreshed` | public | N12 §doc |
| `BotGoToPointData.cs:12` | `BotGoToPointData` | campo | `DistToPoint` | public | N12 §doc |
| `BotGoToPointData.cs:15` | `BotGoToPointData` | campo | `LastPosibleRecalc` | public | N12 §doc |
| `BotGoToPointData.cs:18` | `BotGoToPointData` | campo | `LastRecalc` | public | N12 §doc |
| `BotGoToPointData.cs:21` | `BotGoToPointData` | campo | `SDIST_TO_RECALC` | public const | |
| `BotGoToPointData.cs:24` | `BotGoToPointData` | campo | `Path` | public | N12 §doc |
| `BotGoToPointData.cs:27` | `BotGoToPointData` | propriedade | `Point` | public | N12 §doc |
| `BotGoToPointData.cs:29` | `BotGoToPointData` | construtor | `BotGoToPointData` |  | N12 §doc |
| `BotGoToPointData.cs:34` | `BotGoToPointData` | método | `SetPoint` | public | N12 §doc |
| `BotGoToPointData.cs:53` | `BotGoToPointData` | método | `HaveTarget` | public | N12 §doc |
| `BotGoToPointData.cs:58` | `BotGoToPointData` | método | `UpdateToGo` | public | N12 §doc |
| `BotGoToPointData.cs:92` | `BotGoToPointData` | método | `IsCome` | public | N12 §doc |
| `BotHealAnotherTarget.cs:9` | `BotHealAnotherTarget` | campo | `MAX_SDIST_TO_START_HEAL` | public const | |
| `BotHealAnotherTarget.cs:11` | `BotHealAnotherTarget` | campo | `Target` | public | N12 §doc |
| `BotHealAnotherTarget.cs:14` | `BotHealAnotherTarget` | campo | `NextPosible` | public | N12 §doc |
| `BotHealAnotherTarget.cs:17` | `BotHealAnotherTarget` | campo | `AskTime` | public | N12 §doc |
| `BotHealAnotherTarget.cs:20` | `BotHealAnotherTarget` | propriedade | `IsInProcess` | public | N12 §doc |
| `BotHealAnotherTarget.cs:22` | `BotHealAnotherTarget` | campo | `OnHealAsked` | public | N12 §doc |
| `BotHealAnotherTarget.cs:24` | `BotHealAnotherTarget` | construtor | `BotHealAnotherTarget` |  | N12 §doc |
| `BotHealAnotherTarget.cs:29` | `BotHealAnotherTarget` | método | `HealAsk` | public | N12 §doc |
| `BotHealAnotherTarget.cs:39` | `BotHealAnotherTarget` | método | `ShallDoHeal` | public | N12 §doc |
| `BotHealAnotherTarget.cs:52` | `BotHealAnotherTarget` | método | `ManualUpdate` | public | N12 §doc |
| `BotHealAnotherTarget.cs:77` | `BotHealAnotherTarget` | método | `method_0` | public | N12 §doc |
| `BotHealingBySomebody.cs:8` | `BotHealingBySomebody` | campo | `HealInProcess` | public | N12 §doc |
| `BotHealingBySomebody.cs:11` | `BotHealingBySomebody` | propriedade | `StartWaitHeal` | public | N12 §doc |
| `BotHealingBySomebody.cs:13` | `BotHealingBySomebody` | construtor | `BotHealingBySomebody` |  | N12 §doc |
| `BotHealingBySomebody.cs:18` | `BotHealingBySomebody` | método | `StartDoHeal` | public | N12 §doc |
| `BotHealingBySomebody.cs:23` | `BotHealingBySomebody` | método | `StartWait` | public | N12 §doc |
| `BotHealingBySomebody.cs:28` | `BotHealingBySomebody` | método | `ManualUpdate` | public | N12 §doc |
| `BotHealingBySomebody.cs:32` | `BotHealingBySomebody` | método | `method_0` | public | N12 §doc |
| `BotItemDropper.cs:12` | `BotItemDropper` | campo | `POSSIBLE_DROP_ITEM_PERIOD_SEC` | public const | |
| `BotItemDropper.cs:15` | `BotItemDropper` | campo | `ItemsListCache` | public | N12 §doc |
| `BotItemDropper.cs:18` | `BotItemDropper` | campo | `ItemToDropNext` | public | N12 §doc |
| `BotItemDropper.cs:21` | `BotItemDropper` | campo | `NextTimeDrop` | public | N12 §doc |
| `BotItemDropper.cs:24` | `BotItemDropper` | campo | `PossibleItemsTIdsToDrop` | public | N12 §doc |
| `BotItemDropper.cs:27` | `BotItemDropper` | campo | `ItemsToDropCache` | public | N12 §doc |
| `BotItemDropper.cs:29` | `BotItemDropper` | campo | `OnItemDrop` | public | N12 §doc |
| `BotItemDropper.cs:31` | `BotItemDropper` | construtor | `BotItemDropper` |  | N12 §doc |
| `BotItemDropper.cs:36` | `BotItemDropper` | método | `Activate` | public | N12 §doc |
| `BotItemDropper.cs:49` | `BotItemDropper` | método | `RefreshItemToDrop` | public | N12 §doc |
| `BotItemDropper.cs:78` | `BotItemDropper` | método | `SetItemToDropNext` | public | N12 §doc |
| `BotItemDropper.cs:83` | `BotItemDropper` | método | `SetItemToDropNext` | public | N12 §doc |
| `BotItemDropper.cs:91` | `BotItemDropper` | método | `TryDoDrop` | public | N12 §doc |
| `BotItemDropper.cs:107` | `BotItemDropper` | método | `method_0` | public | N12 §doc |
| `BotItemTaker.cs:17` | `Class264` | campo | `possibleAction` | public | N12 §doc |
| `BotItemTaker.cs:19` | `Class264` | campo | `lootItemLastOwner` | public | N12 §doc |
| `BotItemTaker.cs:21` | `Class264` | campo | `owner` | public | N12 §doc |
| `BotItemTaker.cs:23` | `Class264` | campo | `rootItem` | public | N12 §doc |
| `BotItemTaker.cs:25` | `Class264` | campo | `botItemTaker_0` | public | N12 §doc |
| `BotItemTaker.cs:27` | `Class264` | campo | `callback_0` | public | N12 §doc |
| `BotItemTaker.cs:29` | `Class264` | método | `method_0` | public | N12 §doc |
| `BotItemTaker.cs:58` | `Class264` | método | `method_1` | public | N12 §doc |
| `BotItemTaker.cs:72` | `Class265` | campo | `botItemTaker_0` | public | N12 §doc |
| `BotItemTaker.cs:74` | `Class265` | campo | `item` | public | N12 §doc |
| `BotItemTaker.cs:76` | `Class265` | método | `method_0` | public | N12 §doc |
| `BotItemTaker.cs:90` | `BotItemTaker` | campo | `DIST_TO_TAKE` | public const | |
| `BotItemTaker.cs:93` | `BotItemTaker` | campo | `LOOK_PERIOD` | public const | |
| `BotItemTaker.cs:96` | `BotItemTaker` | campo | `PERIOD_REFRESH_IF_NO_PLACE` | public const | |
| `BotItemTaker.cs:99` | `BotItemTaker` | campo | `SDIST_TO_TAKE` | public const | |
| `BotItemTaker.cs:102` | `BotItemTaker` | campo | `ThrownItems` | public | N12 §doc |
| `BotItemTaker.cs:105` | `BotItemTaker` | campo | `PreThrownItems` | public | N12 §doc |
| `BotItemTaker.cs:108` | `BotItemTaker` | campo | `ItemToTake` | public | N12 §doc |
| `BotItemTaker.cs:111` | `BotItemTaker` | campo | `IsCome` | public | N12 §doc |
| `BotItemTaker.cs:114` | `BotItemTaker` | campo | `TimeToTake` | public | N12 §doc |
| `BotItemTaker.cs:117` | `BotItemTaker` | campo | `NextTimeToTake` | public | N12 §doc |
| `BotItemTaker.cs:120` | `BotItemTaker` | campo | `NextRefreshTime` | public | N12 §doc |
| `BotItemTaker.cs:123` | `BotItemTaker` | campo | `CanPickUpMeds` | public | N12 §doc |
| `BotItemTaker.cs:126` | `BotItemTaker` | campo | `CanPickUpWeapons` | public | N12 §doc |
| `BotItemTaker.cs:129` | `BotItemTaker` | campo | `Dir` | public | N12 §doc |
| `BotItemTaker.cs:132` | `BotItemTaker` | campo | `PrevDirUpdateTime` | public | N12 §doc |
| `BotItemTaker.cs:135` | `BotItemTaker` | campo | `DIR_UPDATE_PERIOD` | public const | |
| `BotItemTaker.cs:137` | `BotItemTaker` | propriedade | `BotGlobalsMindSettings_0` | public | N12 §doc |
| `BotItemTaker.cs:139` | `BotItemTaker` | campo | `OnItemTaken` | public | N12 §doc |
| `BotItemTaker.cs:141` | `BotItemTaker` | construtor | `BotItemTaker` |  | N12 §doc |
| `BotItemTaker.cs:146` | `BotItemTaker` | método | `Activate` | public | N12 §doc |
| `BotItemTaker.cs:161` | `BotItemTaker` | método | `HaveItemToTake` | public | N12 §doc |
| `BotItemTaker.cs:174` | `BotItemTaker` | método | `ManualUpdate` | public | N12 §doc |
| `BotItemTaker.cs:192` | `BotItemTaker` | método | `RefreshClosestItems` | public | N12 §doc |
| `BotItemTaker.cs:222` | `BotItemTaker` | método | `method_0` | public | N12 §doc |
| `BotItemTaker.cs:233` | `BotItemTaker` | método | `method_1` | public | N12 §doc |
| `BotItemTaker.cs:264` | `BotItemTaker` | método | `method_2` | public | N12 §doc |
| `BotItemTaker.cs:284` | `BotItemTaker` | método | `method_3` | public | N12 §doc |
| `BotItemTaker.cs:291` | `BotItemTaker` | método | `method_4` | public | N12 §doc |
| `BotItemTaker.cs:311` | `BotItemTaker` | método | `method_5` | public | N12 §doc |
| `BotItemTaker.cs:320` | `BotItemTaker` | método | `method_6` | public | N12 §doc |
| `BotItemTaker.cs:350` | `BotItemTaker` | método | `method_7` | public | N12 §doc |
| `BotItemTaker.cs:356` | `BotItemTaker` | método | `method_8` | public | N12 §doc |
| `BotItemTaker.cs:366` | `BotItemTaker` | método | `method_9` | public | N12 §doc |
| `BotItemTaker.cs:397` | `BotItemTaker` | método | `method_10` | public | N12 §doc |
| `BotItemTaker.cs:421` | `BotItemTaker` | método | `method_11` | public | N12 §doc |
| `BotItemTaker.cs:427` | `BotItemTaker` | método | `method_12` | public | N12 §doc |
| `BotItemTaker.cs:453` | `BotItemTaker` | método | `Dispose` | public | N12 §doc |
| `BotLeaveData.cs:10` | `BotLeaveData` | campo | `PointToLeave` | public | N12 §doc |
| `BotLeaveData.cs:13` | `BotLeaveData` | campo | `GotoPeriod` | public | N12 §doc |
| `BotLeaveData.cs:16` | `BotLeaveData` | campo | `CheckPeriod` | public | N12 §doc |
| `BotLeaveData.cs:19` | `BotLeaveData` | campo | `CanLeave` | public | N12 §doc |
| `BotLeaveData.cs:22` | `BotLeaveData` | campo | `CanLeaveByMyself` | public | N12 §doc |
| `BotLeaveData.cs:25` | `BotLeaveData` | campo | `DistToCanLeave` | public | N12 §doc |
| `BotLeaveData.cs:28` | `BotLeaveData` | campo | `MinLeaveTime` | public | N12 §doc |
| `BotLeaveData.cs:31` | `BotLeaveData` | propriedade | `WannaLeave` | public | N12 §doc |
| `BotLeaveData.cs:34` | `BotLeaveData` | propriedade | `LeaveComplete` | public | N12 §doc |
| `BotLeaveData.cs:36` | `BotLeaveData` | campo | `OnLeave` | public | N12 §doc |
| `BotLeaveData.cs:38` | `BotLeaveData` | construtor | `BotLeaveData` |  | N12 §doc |
| `BotLeaveData.cs:43` | `BotLeaveData` | método | `Activate` | public | N12 §doc |
| `BotLeaveData.cs:58` | `BotLeaveData` | método | `DoLeaveExternal` | public | N12 §doc |
| `BotLeaveData.cs:63` | `BotLeaveData` | método | `CheckCanLeave` | public | N12 §doc |
| `BotLeaveData.cs:103` | `BotLeaveData` | método | `UpdateByNode` | public | N12 §doc |
| `BotLeaveData.cs:111` | `BotLeaveData` | método | `UpdateFromLayer` | public | N12 §doc |
| `BotLeaveData.cs:116` | `BotLeaveData` | método | `BlockLeave` | public | N12 §doc |
| `BotLeaveData.cs:121` | `BotLeaveData` | método | `RemoveFromMap` | public | N12 §doc |
| `BotLeaveData.cs:131` | `BotLeaveData` | método | `method_0` | public | N12 §doc |
| `BotLeaveData.cs:142` | `BotLeaveData` | método | `method_1` | public | N12 §doc |
| `BotLeaveData.cs:165` | `BotLeaveData` | método | `Dispose` | public | N12 §doc |
| `BotLeaveData.cs:172` | `BotLeaveData` | método | `method_2` | public | N12 §doc |
| `BotLootOpener.cs:8` | `BotLootOpener` | campo | `DIR_SIDE_MAX_SQRT` | public const | |
| `BotLootOpener.cs:11` | `BotLootOpener` | campo | `CHECK_RUN_DIST` | public const | |
| `BotLootOpener.cs:14` | `BotLootOpener` | campo | `MAX_DIST` | public const | |
| `BotLootOpener.cs:17` | `BotLootOpener` | campo | `OPEN_DIST` | public const | |
| `BotLootOpener.cs:20` | `BotLootOpener` | campo | `CurLoot` | public | N12 §doc |
| `BotLootOpener.cs:23` | `BotLootOpener` | campo | `NextPosibleDoorOpenTime` | public | N12 §doc |
| `BotLootOpener.cs:26` | `BotLootOpener` | campo | `TraversingEnd` | public | N12 §doc |
| `BotLootOpener.cs:29` | `BotLootOpener` | campo | `DeltaTime` | public | N12 §doc |
| `BotLootOpener.cs:32` | `BotLootOpener` | campo | `SearchCloseDoorTime` | public | N12 §doc |
| `BotLootOpener.cs:35` | `BotLootOpener` | campo | `TraversingLink` | public | N12 §doc |
| `BotLootOpener.cs:37` | `BotLootOpener` | construtor | `BotLootOpener` |  | N12 §doc |
| `BotLootOpener.cs:43` | `BotLootOpener` | método | `Interact` | public | N12 §doc |
| `BotLoyaltyData.cs:8` | `BotLoyaltyData` | campo | `ShallApplyFollowRequestByLoyalty` | public | N12 §doc |
| `BotLoyaltyData.cs:10` | `BotLoyaltyData` | método | `Activate` | public | N12 §doc |
| `BotLoyaltyData.cs:19` | `BotLoyaltyData` | método | `CanApply` | public | N12 §doc |
| `BotLoyaltyData.cs:32` | `BotLoyaltyData` | método | `method_0` | public | N12 §doc |
| `BotLoyaltyData.cs:45` | `BotLoyaltyData` | método | `Dispose` | public | N12 §doc |
| `BotMagazineChecker.cs:8` | `BotMagazineChecker` | campo | `NextPosibleCheckMagazine` | public | N12 §doc |
| `BotMagazineChecker.cs:10` | `BotMagazineChecker` | construtor | `BotMagazineChecker` |  | N12 §doc |
| `BotMagazineChecker.cs:15` | `BotMagazineChecker` | método | `ManualUpdate` | public | N12 §doc |
| `BotPeaceHardAim.cs:8` | `BotPeaceHardAim` | campo | `AIM_SDIST_REPLY` | public const | |
| `BotPeaceHardAim.cs:11` | `BotPeaceHardAim` | campo | `STANDARD_AIM_PERIOD` | public const | |
| `BotPeaceHardAim.cs:14` | `BotPeaceHardAim` | campo | `STANDARD_AIM_REQUEST_CHANCE_100` | public const | |
| `BotPeaceHardAim.cs:17` | `BotPeaceHardAim` | campo | `Doing` | public | N12 §doc |
| `BotPeaceHardAim.cs:20` | `BotPeaceHardAim` | campo | `LookTo` | public | N12 §doc |
| `BotPeaceHardAim.cs:23` | `BotPeaceHardAim` | campo | `AimEndTime` | public | N12 §doc |
| `BotPeaceHardAim.cs:25` | `BotPeaceHardAim` | construtor | `BotPeaceHardAim` |  | N12 §doc |
| `BotPeaceHardAim.cs:30` | `BotPeaceHardAim` | método | `StartAim` | public | N12 §doc |
| `BotPeaceHardAim.cs:35` | `BotPeaceHardAim` | método | `StartAim` | public | N12 §doc |
| `BotPeaceHardAim.cs:53` | `BotPeaceHardAim` | método | `HaveActions` | public | N12 §doc |
| `BotPeaceHardAim.cs:58` | `BotPeaceHardAim` | método | `EndAim` | public | N12 §doc |
| `BotPeaceHardAim.cs:72` | `BotPeaceHardAim` | método | `method_0` | public | N12 §doc |
| `BotPeaceHardAim.cs:77` | `BotPeaceHardAim` | método | `Activate` | public | N12 §doc |
| `BotPeaceHardAim.cs:82` | `BotPeaceHardAim` | método | `ManualUpdate` | public | N12 §doc |
| `BotPeaceHardAim.cs:106` | `BotPeaceHardAim` | método | `TryAddRequest` | public | N12 §doc |
| `BotPeaceHardAim.cs:114` | `BotPeaceHardAim` | método | `method_1` | public | N12 §doc |
| `BotPeaceHardAim.cs:122` | `BotPeaceHardAim` | método | `Dispose` | public | N12 §doc |
| `BotPeaceLook.cs:8` | `BotPeaceLook` | campo | `AIM_SDIST_REPLY` | public const | |
| `BotPeaceLook.cs:11` | `BotPeaceLook` | campo | `STANDARD_LOOK_PERIOD` | public const | |
| `BotPeaceLook.cs:14` | `BotPeaceLook` | campo | `STANDARD_AIM_REQUEST_CHANCE_100` | public const | |
| `BotPeaceLook.cs:17` | `BotPeaceLook` | campo | `Doing` | public | N12 §doc |
| `BotPeaceLook.cs:20` | `BotPeaceLook` | campo | `LookTo` | public | N12 §doc |
| `BotPeaceLook.cs:23` | `BotPeaceLook` | campo | `AimEndTime` | public | N12 §doc |
| `BotPeaceLook.cs:25` | `BotPeaceLook` | construtor | `BotPeaceLook` |  | N12 §doc |
| `BotPeaceLook.cs:30` | `BotPeaceLook` | método | `StartLook` | public | N12 §doc |
| `BotPeaceLook.cs:35` | `BotPeaceLook` | método | `StartLook` | public | N12 §doc |
| `BotPeaceLook.cs:45` | `BotPeaceLook` | método | `HaveActions` | public | N12 §doc |
| `BotPeaceLook.cs:50` | `BotPeaceLook` | método | `EndAim` | public | N12 §doc |
| `BotPeaceLook.cs:56` | `BotPeaceLook` | método | `Activate` | public | N12 §doc |
| `BotPeaceLook.cs:61` | `BotPeaceLook` | método | `ManualUpdate` | public | N12 §doc |
| `BotPeaceLook.cs:84` | `BotPeaceLook` | método | `TryAddRequest` | public | N12 §doc |
| `BotPeaceLook.cs:92` | `BotPeaceLook` | método | `method_0` | public | N12 §doc |
| `BotPeaceLook.cs:100` | `BotPeaceLook` | método | `Dispose` | public | N12 §doc |
| `BotPeacefulActions.cs:12` | `Class263` | campo | `botPeacefulActions_0` | public | N12 §doc |
| `BotPeacefulActions.cs:14` | `Class263` | campo | `gestus` | public | N12 §doc |
| `BotPeacefulActions.cs:16` | `Class263` | campo | `pairData` | public | N12 §doc |
| `BotPeacefulActions.cs:18` | `Class263` | método | `method_0` | public | N12 §doc |
| `BotPeacefulActions.cs:27` | `BotPeacefulActions` | campo | `STANDART_DELAY` | public const | |
| `BotPeacefulActions.cs:30` | `BotPeacefulActions` | campo | `List` | public | N12 §doc |
| `BotPeacefulActions.cs:41` | `BotPeacefulActions` | campo | `NextGusture` | public | N12 §doc |
| `BotPeacefulActions.cs:44` | `BotPeacefulActions` | campo | `ActiveData` | public | N12 §doc |
| `BotPeacefulActions.cs:47` | `BotPeacefulActions` | campo | `LastGesture` | public | N12 §doc |
| `BotPeacefulActions.cs:50` | `BotPeacefulActions` | campo | `ErrorInited` | public | N12 §doc |
| `BotPeacefulActions.cs:52` | `BotPeacefulActions` | propriedade | `BotGlobalPatrolSettings_0` | public | N12 §doc |
| `BotPeacefulActions.cs:54` | `BotPeacefulActions` | campo | `OnStartPeacefulMove` | public | N12 §doc |
| `BotPeacefulActions.cs:56` | `BotPeacefulActions` | construtor | `BotPeacefulActions` |  | N12 §doc |
| `BotPeacefulActions.cs:61` | `BotPeacefulActions` | método | `StartDo` | public | N12 §doc |
| `BotPeacefulActions.cs:142` | `BotPeacefulActions` | método | `SetActiveAction` | public | N12 §doc |
| `BotPeacefulActions.cs:163` | `BotPeacefulActions` | método | `HaveActions` | public | N12 §doc |
| `BotPeacefulActions.cs:172` | `BotPeacefulActions` | método | `UpdateAction` | public | N12 §doc |
| `BotPeacefulActions.cs:198` | `BotPeacefulActions` | método | `RemovePlayer` | public | N12 §doc |
| `BotPeacefulActions.cs:210` | `BotPeacefulActions` | método | `method_0` | public | N12 §doc |
| `BotPeacefulActions.cs:223` | `BotPeacefulActions` | método | `method_1` | public | N12 §doc |
| `BotPeacefulActions.cs:232` | `BotPeacefulActions` | método | `Dispose` | public | N12 §doc |
| `BotPersonalStats.cs:10` | `BotPersonalStats` | campo | `DIST1` | public const | |
| `BotPersonalStats.cs:12` | `BotPersonalStats` | campo | `DIST2` | public const | |
| `BotPersonalStats.cs:14` | `BotPersonalStats` | campo | `DIST3` | public const | |
| `BotPersonalStats.cs:16` | `BotPersonalStats` | campo | `DIST4` | public const | |
| `BotPersonalStats.cs:18` | `BotPersonalStats` | campo | `DIST5` | public const | |
| `BotPersonalStats.cs:20` | `BotPersonalStats` | campo | `DIST6` | public const | |
| `BotPersonalStats.cs:22` | `BotPersonalStats` | campo | `DIST7` | public const | |
| `BotPersonalStats.cs:25` | `BotPersonalStats` | campo | `NULL_ID` | public const | |
| `BotPersonalStats.cs:27` | `BotPersonalStats` | campo | `DISTANCES` | public static | N12 §doc |
| `BotPersonalStats.cs:29` | `BotPersonalStats` | campo | `STAT_INDEX` | public static | N12 §doc |
| `BotPersonalStats.cs:31` | `BotPersonalStats` | campo | `LifeTime` | public | N12 §doc |
| `BotPersonalStats.cs:33` | `BotPersonalStats` | campo | `CoverPointsTaken` | public | N12 §doc |
| `BotPersonalStats.cs:35` | `BotPersonalStats` | campo | `IsDead` | public | N12 §doc |
| `BotPersonalStats.cs:37` | `BotPersonalStats` | campo | `TotaTimeInCover` | public | N12 §doc |
| `BotPersonalStats.cs:39` | `BotPersonalStats` | campo | `middleGrendaThrowDist` | public | N12 §doc |
| `BotPersonalStats.cs:41` | `BotPersonalStats` | campo | `MiddleTimeInCover` | public | N12 §doc |
| `BotPersonalStats.cs:43` | `BotPersonalStats` | campo | `WeaponType` | public | N12 §doc |
| `BotPersonalStats.cs:45` | `BotPersonalStats` | campo | `Zone` | public | N12 §doc |
| `BotPersonalStats.cs:47` | `BotPersonalStats` | campo | `MySide` | public | N12 §doc |
| `BotPersonalStats.cs:49` | `BotPersonalStats` | campo | `ProfileId` | public | N12 §doc |
| `BotPersonalStats.cs:51` | `BotPersonalStats` | campo | `Difficulty` | public | N12 §doc |
| `BotPersonalStats.cs:53` | `BotPersonalStats` | campo | `TotalDamage` | public | N12 §doc |
| `BotPersonalStats.cs:55` | `BotPersonalStats` | campo | `BornTime` | public | N12 §doc |
| `BotPersonalStats.cs:57` | `BotPersonalStats` | campo | `HaveGrenadesStart` | public | N12 §doc |
| `BotPersonalStats.cs:59` | `BotPersonalStats` | campo | `GrenadeTrowed` | public | N12 §doc |
| `BotPersonalStats.cs:61` | `BotPersonalStats` | campo | `KilledByGrenade` | public | N12 §doc |
| `BotPersonalStats.cs:63` | `BotPersonalStats` | campo | `targetStats` | public | N12 §doc |
| `BotPersonalStats.cs:65` | `BotPersonalStats` | campo | `HitsGain` | public | N12 §doc |
| `BotPersonalStats.cs:67` | `BotPersonalStats` | campo | `Frags` | public | N12 §doc |
| `BotPersonalStats.cs:69` | `BotPersonalStats` | campo | `StandByTimes` | public | N12 §doc |
| `BotPersonalStats.cs:71` | `BotPersonalStats` | campo | `gainSightStats` | public | N12 §doc |
| `BotPersonalStats.cs:73` | `BotPersonalStats` | campo | `AimingStats` | public | N12 §doc |
| `BotPersonalStats.cs:76` | `BotPersonalStats` | campo | `TimeComeToCover` | public | N12 §doc |
| `BotPersonalStats.cs:79` | `BotPersonalStats` | campo | `Owner` | public | N12 §doc |
| `BotPersonalStats.cs:82` | `BotPersonalStats` | campo | `IsWritten` | public | N12 §doc |
| `BotPersonalStats.cs:85` | `BotPersonalStats` | campo | `CurStandByTime` | public | N12 §doc |
| `BotPersonalStats.cs:87` | `BotPersonalStats` | campo | `WildType` | public | N12 §doc |
| `BotPersonalStats.cs:90` | `BotPersonalStats` | campo | `IsEnable_1` | public | N12 §doc |
| `BotPersonalStats.cs:92` | `BotPersonalStats` | propriedade | `IsEnable` | public | N12 §doc |
| `BotPersonalStats.cs:94` | `BotPersonalStats` | campo | `OnKillTarget` | public | N12 §doc |
| `BotPersonalStats.cs:96` | `BotPersonalStats` | campo | `OnHitTarget` | public | N12 §doc |
| `BotPersonalStats.cs:98` | `BotPersonalStats` | método | `GetIndex` | public static | N12 §doc |
| `BotPersonalStats.cs:117` | `BotPersonalStats` | método | `Init` | public | N12 §doc |
| `BotPersonalStats.cs:165` | `BotPersonalStats` | método | `Enable` | public | N12 §doc |
| `BotPersonalStats.cs:179` | `BotPersonalStats` | método | `SetWeapon` | public | N12 §doc |
| `BotPersonalStats.cs:187` | `BotPersonalStats` | método | `GetShootByTarget` | public | N12 §doc |
| `BotPersonalStats.cs:196` | `BotPersonalStats` | método | `ShootToTarget` | public | N12 §doc |
| `BotPersonalStats.cs:228` | `BotPersonalStats` | método | `KillTarget` | public | N12 §doc |
| `BotPersonalStats.cs:237` | `BotPersonalStats` | método | `HitTarget` | public | N12 §doc |
| `BotPersonalStats.cs:259` | `BotPersonalStats` | método | `GrendateThrow` | public | N12 §doc |
| `BotPersonalStats.cs:272` | `BotPersonalStats` | método | `Death` | public | N12 §doc |
| `BotPersonalStats.cs:286` | `BotPersonalStats` | método | `CoverTaken` | public | N12 §doc |
| `BotPersonalStats.cs:295` | `BotPersonalStats` | método | `LeaveCover` | public | N12 §doc |
| `BotPersonalStats.cs:305` | `BotPersonalStats` | método | `GetHit` | public | N12 §doc |
| `BotPersonalStats.cs:330` | `BotPersonalStats` | método | `AddGetVision` | public | N12 §doc |
| `BotPersonalStats.cs:338` | `BotPersonalStats` | método | `Aim` | public | N12 §doc |
| `BotPersonalStats.cs:347` | `BotPersonalStats` | método | `SetStandByState` | public | N12 §doc |
| `BotPersonalStats.cs:357` | `BotPersonalStats` | método | `method_0` | public | N12 §doc |
| `BotPersonalStats.cs:369` | `BotPersonalStats` | método | `Dispose` | public | N12 §doc |
| `BotPlanDropItem.cs:14` | `Class266` | campo | `class266_0` | public static readonly | N12 §doc |
| `BotPlanDropItem.cs:16` | `Class266` | campo | `func_0` | public static | N12 §doc |
| `BotPlanDropItem.cs:18` | `Class266` | método | `method_0` | public | N12 §doc |
| `BotPlanDropItem.cs:25` | `BotPlanDropItem` | campo | `DROP_ITEM_PERIOD` | public const | |
| `BotPlanDropItem.cs:28` | `BotPlanDropItem` | campo | `FIND_ITEM_PERIOD` | public const | |
| `BotPlanDropItem.cs:31` | `BotPlanDropItem` | campo | `Period` | public | N12 §doc |
| `BotPlanDropItem.cs:34` | `BotPlanDropItem` | campo | `PeriodGo` | public | N12 §doc |
| `BotPlanDropItem.cs:37` | `BotPlanDropItem` | campo | `PointToDrop` | public | N12 §doc |
| `BotPlanDropItem.cs:41` | `BotPlanDropItem` | campo | `ItemToDrop` | public | N12 §doc |
| `BotPlanDropItem.cs:44` | `BotPlanDropItem` | campo | `NextPossibleDropTime` | public | N12 §doc |
| `BotPlanDropItem.cs:47` | `BotPlanDropItem` | campo | `HavePlace` | public | N12 §doc |
| `BotPlanDropItem.cs:50` | `BotPlanDropItem` | campo | `ComeTime` | public | N12 §doc |
| `BotPlanDropItem.cs:52` | `BotPlanDropItem` | construtor | `BotPlanDropItem` |  | N12 §doc |
| `BotPlanDropItem.cs:57` | `BotPlanDropItem` | método | `Activate` | public | N12 §doc |
| `BotPlanDropItem.cs:73` | `BotPlanDropItem` | método | `WantDropItem` | public | N12 §doc |
| `BotPlanDropItem.cs:90` | `BotPlanDropItem` | método | `ManualUpdate` | public | N12 §doc |
| `BotPlanDropItem.cs:123` | `BotPlanDropItem` | método | `method_0` | public | N12 §doc |
| `BotPlanDropItem.cs:132` | `BotPlanDropItem` | método | `method_1` | public | N12 §doc |
| `BotPlayerFollowData.cs:10` | `BotPlayerFollowData` | campo | `Offset` | public | N12 §doc |
| `BotPlayerFollowData.cs:13` | `BotPlayerFollowData` | campo | `LastPlayerConnectionPlace` | public | N12 §doc |
| `BotPlayerFollowData.cs:16` | `BotPlayerFollowData` | campo | `LastPlayerConnectionTime` | public | N12 §doc |
| `BotPlayerFollowData.cs:19` | `BotPlayerFollowData` | campo | `SetSprintTime` | public | N12 §doc |
| `BotPlayerFollowData.cs:22` | `BotPlayerFollowData` | campo | `NextRefreshGoTo` | public | N12 §doc |
| `BotPlayerFollowData.cs:25` | `BotPlayerFollowData` | campo | `ToFollow` | public | N12 §doc |
| `BotPlayerFollowData.cs:28` | `BotPlayerFollowData` | campo | `SprintNow` | public | N12 §doc |
| `BotPlayerFollowData.cs:31` | `BotPlayerFollowData` | campo | `SDIST_NOT_TO_FOLLOW` | public | N12 §doc |
| `BotPlayerFollowData.cs:34` | `BotPlayerFollowData` | campo | `SDIST_CHECK` | public | N12 §doc |
| `BotPlayerFollowData.cs:37` | `BotPlayerFollowData` | campo | `SDIST_SPRINT` | public | N12 §doc |
| `BotPlayerFollowData.cs:40` | `BotPlayerFollowData` | campo | `PERIOD_CHECK` | public | N12 §doc |
| `BotPlayerFollowData.cs:43` | `BotPlayerFollowData` | propriedade | `HaveFound` | public | N12 §doc |
| `BotPlayerFollowData.cs:45` | `BotPlayerFollowData` | propriedade | `HaveToFollow` | public | N12 §doc |
| `BotPlayerFollowData.cs:47` | `BotPlayerFollowData` | propriedade | `FollowGroupId` | public | N12 §doc |
| `BotPlayerFollowData.cs:49` | `BotPlayerFollowData` | construtor | `BotPlayerFollowData` |  | N12 §doc |
| `BotPlayerFollowData.cs:54` | `BotPlayerFollowData` | método | `UpdateFromNode` | public | N12 §doc |
| `BotPlayerFollowData.cs:109` | `BotPlayerFollowData` | método | `SetToFollow` | public | N12 §doc |
| `BotPlayerFollowData.cs:136` | `BotPlayerFollowData` | método | `IsEnoughtDist` | public | N12 §doc |
| `BotPlayerFollowData.cs:141` | `BotPlayerFollowData` | método | `IsFollower` | public | N12 §doc |
| `BotPlayerFollowData.cs:150` | `BotPlayerFollowData` | método | `method_0` | public | N12 §doc |
| `BotPlayerFollowData.cs:158` | `BotPlayerFollowData` | método | `method_1` | public | N12 §doc |
| `BotPlayerFollowData.cs:168` | `BotPlayerFollowData` | método | `method_2` | public | N12 §doc |
| `BotPlayerFollowData.cs:178` | `BotPlayerFollowData` | método | `method_3` | public | N12 §doc |
| `BotPlayerFollowData.cs:190` | `BotPlayerFollowData` | método | `method_4` | public | N12 §doc |
| `BotPlayerFollowData.cs:216` | `BotPlayerFollowData` | método | `method_5` | public | N12 §doc |
| `BotPlayerFollowData.cs:221` | `BotPlayerFollowData` | método | `method_6` | public | N12 §doc |
| `BotPlayerFollowData.cs:231` | `BotPlayerFollowData` | método | `Dispose` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:12` | `Class250` | campo | `closestPerson` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:14` | `Class250` | método | `method_0` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:28` | `BotPriorityAxeTarget` | campo | `CHECK_PERIOD` | public const | |
| `BotPriorityAxeTarget.cs:31` | `BotPriorityAxeTarget` | campo | `Y_DELTA` | public const | |
| `BotPriorityAxeTarget.cs:34` | `BotPriorityAxeTarget` | campo | `NextCheckPeriod` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:37` | `BotPriorityAxeTarget` | campo | `NextGo` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:40` | `BotPriorityAxeTarget` | campo | `RunDist` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:43` | `BotPriorityAxeTarget` | campo | `RunSDist` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:46` | `BotPriorityAxeTarget` | campo | `ClosestPoint` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:49` | `BotPriorityAxeTarget` | campo | `ClosestPerson` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:52` | `BotPriorityAxeTarget` | campo | `AllPursuit_1` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:55` | `BotPriorityAxeTarget` | campo | `PrevDistPursuit` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:58` | `BotPriorityAxeTarget` | campo | `PossibleRadiusLostTime` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:60` | `BotPriorityAxeTarget` | propriedade | `HavePointToGo` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:87` | `BotPriorityAxeTarget` | construtor | `BotPriorityAxeTarget` |  | N12 §doc |
| `BotPriorityAxeTarget.cs:94` | `BotPriorityAxeTarget` | método | `FindTarget` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:156` | `BotPriorityAxeTarget` | método | `IsPointInsideDangerZone` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:165` | `BotPriorityAxeTarget` | método | `ManualUpdate` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:170` | `BotPriorityAxeTarget` | método | `IsInPossibleRadius` | public | N12 §doc |
| `BotPriorityAxeTarget.cs:188` | `BotPriorityAxeTarget` | método | `method_0` | public | N12 §doc |
| `BotRandomPlanItemDropper.cs:10` | `BotRandomPlanItemDropper` | campo | `ActivateTime` | public | N12 §doc |
| `BotRandomPlanItemDropper.cs:13` | `BotRandomPlanItemDropper` | campo | `NextTimePossible` | public | N12 §doc |
| `BotRandomPlanItemDropper.cs:16` | `BotRandomPlanItemDropper` | campo | `NO_DROP_SEC_FROM_START` | public const | |
| `BotRandomPlanItemDropper.cs:19` | `BotRandomPlanItemDropper` | campo | `CHANCE_TO_DROP` | public const | |
| `BotRandomPlanItemDropper.cs:22` | `BotRandomPlanItemDropper` | campo | `CacheItemsList` | public | N12 §doc |
| `BotRandomPlanItemDropper.cs:24` | `BotRandomPlanItemDropper` | método | `Create` | public static | N12 §doc |
| `BotRandomPlanItemDropper.cs:33` | `BotRandomPlanItemDropper` | método | `Activate` | public | N12 §doc |
| `BotRandomPlanItemDropper.cs:41` | `BotRandomPlanItemDropper` | método | `Dispose` | public | N12 §doc |
| `BotRandomPlanItemDropper.cs:49` | `BotRandomPlanItemDropper` | método | `method_0` | public | N12 §doc |
| `BotRandomPlanItemDropper.cs:67` | `BotRandomPlanItemDropper` | método | `FindItemToDropToBot` | public virtual | N12 §doc |
| `DeadBodyData.cs:8` | `DeadBodyData` | campo | `TargetDeadBody` | public | N12 §doc |
| `DeadBodyData.cs:10` | `DeadBodyData` | campo | `IsNear` | public | N12 §doc |
| `DeadBodyData.cs:12` | `DeadBodyData` | campo | `WillDoControlShoot` | public | N12 §doc |
| `DeadBodyData.cs:15` | `DeadBodyData` | campo | `CachePos` | public | N12 §doc |
| `DeadBodyData.cs:17` | `DeadBodyData` | construtor | `DeadBodyData` |  | N12 §doc |
| `DeadBodyData.cs:23` | `DeadBodyData` | método | `EndInspection` | public | N12 §doc |
| `DeadBodyData.cs:29` | `DeadBodyData` | método | `Come` | public | N12 §doc |
| `DeadBodyData.cs:36` | `DeadBodyData` | método | `SetBody` | public | N12 §doc |
| `DeadBodyData.cs:50` | `DeadBodyData` | método | `GetPointToShoot` | public | N12 §doc |
| `DeadBodyData.cs:55` | `DeadBodyData` | método | `HaveBodyToCheck` | public | N12 §doc |
| `DeadBodyData.cs:60` | `DeadBodyData` | método | `method_0` | public | N12 §doc |
| `DeadBodyData.cs:69` | `DeadBodyData` | método | `method_1` | public | N12 §doc |
