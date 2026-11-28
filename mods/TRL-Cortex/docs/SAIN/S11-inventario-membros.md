# Inventário — SAIN 4.4.3 — S11

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **13** · Linhas: **4482**
- Tipos: **25**
- Ocorrências de patch (atributos + alvos): **8**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs` | 356 | SAINSearchClas| S11 | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs` | 285 | SearchDeciderClas| S11 | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs` | 147 | EPathCalcFailReason, SearchPathFinde| S11 | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs` | 63 | SearchReasonsStruct, ENotSearchReason, WantSearchReasonsStruct, ENotWantToSearchReason, EWantToSearchReason, ECantStartReaso| S11 | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs` | 636 | EnemyTal| S11 | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs` | 1179 | GroupTal| S11 | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs` | 504 | SAINBotTalkClass, BotTalkPackage, PhraseInf| S11 | S11 §doc |
| `SAIN/Classes/BotManager/BotSquads.cs` | 158 | BotSquad| S11 | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs` | 83 | MemberInf| S11 | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs` | 792 | Squad, ESearchPointTyp| S11 | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs` | 142 | SquadPersonalityManage| S11 | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalitySettings.cs` | 8 | SquadPersonalitySetting| S11 | S11 §doc |
| `SAIN/Patches/TalkPatches.cs` | 129 | PlayerHurtPatch, PlayerTalkPatch, BotTalkPatch, BotTalkManualUpdatePatc| S11 | S11 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:12` | class | `SAINSearchClass` | public | BotComponentClassBase | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:7` | class | `SearchDeciderClass` | public | BotSubClass<SAINSearchClass> | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:8` | enum | `EPathCalcFailReason` | public |  | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:21` | class | `SearchPathFinder` | public | BotSubClass<SAINSearchClass> | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:3` | struct | `SearchReasonsStruct` | public |  | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:9` | enum | `ENotSearchReason` | public |  | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:17` | struct | `WantSearchReasonsStruct` | public |  | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:24` | enum | `ENotWantToSearchReason` | public |  | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:36` | enum | `EWantToSearchReason` | public |  | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:56` | enum | `ECantStartReason` | public |  | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:16` | class | `EnemyTalk` | public | BotBase | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:12` | class | `GroupTalk` | public | BotBase | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:8` | class | `SAINBotTalkClass` | public | BotComponentClassBase | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:477` | struct | `BotTalkPackage` | public |  | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:489` | struct | `PhraseInfo` | public |  | S11 §doc |
| `SAIN/Classes/BotManager/BotSquads.cs:9` | class | `BotSquads` | public | BotManagerBase(botController) | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:7` | class | `MemberInfo` | public |  | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:17` | class | `Squad` | public |  | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:157` | enum | `ESearchPointType` | public |  | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:9` | class | `SquadPersonalityManager` | public |  | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalitySettings.cs:3` | class | `SquadPersonalitySettings` | public |  | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:9` | class | `PlayerHurtPatch` | public | ModulePatch | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:30` | class | `PlayerTalkPatch` | public | ModulePatch | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:68` | class | `BotTalkPatch` | public | ModulePatch | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:115` | class | `BotTalkManualUpdatePatch` | public | ModulePatch | S11 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `SAIN/Patches/TalkPatches.cs:13` | `PlayerHurtPatch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.ApplyHitDebuff))` | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:16` | `PlayerHurtPatch` | atributo | `[PatchPrefix]` | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:34` | `PlayerTalkPatch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.Say))` | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:37` | `PlayerTalkPatch` | atributo | `[PatchPrefix]` | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:72` | `BotTalkPatch` | alvo | `AccessTools.Method(typeof(BotTalk), nameof(BotTalk.Say))` | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:75` | `BotTalkPatch` | atributo | `[PatchPrefix]` | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:119` | `BotTalkManualUpdatePatch` | alvo | `AccessTools.Method(typeof(BotTalk), nameof(BotTalk.ManualUpdate))` | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:122` | `BotTalkManualUpdatePatch` | atributo | `[PatchPrefix]` | S11 §doc |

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
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:14` | `SAINSearchClass` | propriedade | `SearchActive` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:15` | `SAINSearchClass` | propriedade | `SearchTarget` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:17` | `SAINSearchClass` | propriedade | `NextState` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:18` | `SAINSearchClass` | propriedade | `CurrentState` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:19` | `SAINSearchClass` | propriedade | `LastState` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:21` | `SAINSearchClass` | propriedade | `SearchDecider` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:22` | `SAINSearchClass` | propriedade | `PathFinder` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:24` | `SAINSearchClass` | construtor | `SAINSearchClass` |  | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:32` | `SAINSearchClass` | método | `ToggleSearch` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:64` | `SAINSearchClass` | método | `Search` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:70` | `SAINSearchClass` | método | `WaitAtPoint` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:89` | `SAINSearchClass` | método | `MoveToEnemy` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:109` | `SAINSearchClass` | campo | `_timeLastMoved` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:111` | `SAINSearchClass` | método | `HandleLight` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:128` | `SAINSearchClass` | método | `SwitchSearchModes` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:230` | `SAINSearchClass` | método | `CheckEndPeek` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:249` | `SAINSearchClass` | método | `GetSpeedandPose` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:278` | `SAINSearchClass` | método | `GetIndoorsSpeedPose` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:300` | `SAINSearchClass` | método | `CheckShallWaitandReload` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:311` | `SAINSearchClass` | método | `ShallStartPeek` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:316` | `SAINSearchClass` | método | `SetSpeedPose` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:322` | `SAINSearchClass` | método | `Reset` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:328` | `SAINSearchClass` | método | `ResetStates` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:335` | `SAINSearchClass` | método | `BotIsAtPoint` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:340` | `SAINSearchClass` | método | `DistanceToDestination` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:350` | `SAINSearchClass` | campo | `_waitAtPointTimer` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:351` | `SAINSearchClass` | campo | `_advanceTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:9` | `SearchDeciderClass` | construtor | `SearchDeciderClass` |  | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:15` | `SearchDeciderClass` | método | `ShallStartSearch` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:45` | `SearchDeciderClass` | método | `calcSearchTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:54` | `SearchDeciderClass` | método | `WantToSearch` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:92` | `SearchDeciderClass` | método | `shallSearch` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:120` | `SearchDeciderClass` | método | `ShallBeStealthyDuringSearch` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:143` | `SearchDeciderClass` | método | `shallBeginSearchCauseLooting` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:157` | `SearchDeciderClass` | método | `shallBeginSearch` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:201` | `SearchDeciderClass` | método | `canStartSearch` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:224` | `SearchDeciderClass` | método | `shallContinueSearch` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:281` | `SearchDeciderClass` | campo | `_nextRecalcSearchTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:282` | `SearchDeciderClass` | campo | `_nextCheckLootTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:283` | `SearchDeciderClass` | campo | `_checkLootFreq` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:284` | `SearchDeciderClass` | campo | `_searchLootChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:23` | `SearchPathFinder` | propriedade | `TargetPlace` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:29` | `SearchPathFinder` | propriedade | `FinishedPeeking` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:31` | `SearchPathFinder` | construtor | `SearchPathFinder` |  | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:37` | `SearchPathFinder` | método | `HasPathToSearchTarget` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:42` | `SearchPathFinder` | método | `UpdateSearchDestination` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:59` | `SearchPathFinder` | método | `checkFinishedSearch` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:98` | `SearchPathFinder` | método | `Reset` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:104` | `SearchPathFinder` | método | `CheckEnemyPath` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:146` | `SearchPathFinder` | campo | `_nextCheckPosTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:5` | `SearchReasonsStruct` | campo | `WantSearchReasons` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:6` | `SearchReasonsStruct` | campo | `NotSearchReason` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:7` | `SearchReasonsStruct` | campo | `PathCalcFailReason` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:19` | `WantSearchReasonsStruct` | campo | `NotWantToSearchReason` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:20` | `WantSearchReasonsStruct` | campo | `WantToSearchReason` | public | S11 §doc |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:21` | `WantSearchReasonsStruct` | campo | `CantStartReason` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:18` | `EnemyTalk` | construtor | `EnemyTalk` |  | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:24` | `EnemyTalk` | método | `Init` | public override | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:35` | `EnemyTalk` | método | `enemyKilled` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:56` | `EnemyTalk` | método | `ManualUpdate` | public override | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:92` | `EnemyTalk` | campo | `_nextCheckTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:93` | `EnemyTalk` | campo | `_randomizationFactor` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:95` | `EnemyTalk` | método | `Dispose` | public override | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:119` | `EnemyTalk` | campo | `FakeDeathChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:121` | `EnemyTalk` | método | `UpdatePresetSettings` | protected override | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:148` | `EnemyTalk` | campo | `CanTaunt` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:149` | `EnemyTalk` | campo | `CanFakeDeath` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:150` | `EnemyTalk` | campo | `CanBegForLife` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:151` | `EnemyTalk` | campo | `_canRespondToEnemy` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:152` | `EnemyTalk` | campo | `TauntDist` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:153` | `EnemyTalk` | campo | `TauntFreq` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:155` | `EnemyTalk` | método | `ShallFakeDeath` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:174` | `EnemyTalk` | método | `tryFakeDeathGrenade` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:198` | `EnemyTalk` | método | `ShallBegForLife` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:253` | `EnemyTalk` | método | `TauntEnemy` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:307` | `EnemyTalk` | método | `canTauntEnemy` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:343` | `EnemyTalk` | método | `RespondToFriendly` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:380` | `EnemyTalk` | método | `RespondToEnemy` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:403` | `EnemyTalk` | método | `tauntTrigger` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:423` | `EnemyTalk` | método | `SetEnemyTalk` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:441` | `EnemyTalk` | método | `playerTalked` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:530` | `EnemyTalk` | método | `randomizePos` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:538` | `EnemyTalk` | campo | `_nextGestureTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:540` | `EnemyTalk` | método | `ShallBeChatty` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:566` | `EnemyTalk` | método | `SetFriendlyTalked` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:619` | `EnemyTalk` | campo | `_friendlyResponseFrequencyLimit` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:620` | `EnemyTalk` | campo | `_friendlyResponseMinRandom` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:621` | `EnemyTalk` | campo | `_friendlyResponseMaxRandom` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:622` | `EnemyTalk` | campo | `_saySilenceTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:623` | `EnemyTalk` | campo | `_beggingTimer` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:624` | `EnemyTalk` | campo | `_isBegging` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:625` | `EnemyTalk` | campo | `_fakeDeathTimer` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:626` | `EnemyTalk` | campo | `_begTimer` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:628` | `EnemyTalk` | campo | `BegPhrases` | private static readonly | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:630` | `EnemyTalk` | campo | `_friendlyResponseDistance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:631` | `EnemyTalk` | campo | `_friendlyResponseDistanceAI` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:632` | `EnemyTalk` | campo | `_friendlyResponseChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:633` | `EnemyTalk` | campo | `_friendlyResponseChanceAI` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:634` | `EnemyTalk` | campo | `_nextResponseTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:635` | `EnemyTalk` | campo | `_tauntTimer` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:14` | `GroupTalk` | campo | `RANDOM_TALK_INTERVAL_MIN` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:15` | `GroupTalk` | campo | `RANDOM_TALK_INTERVAL_MAX` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:16` | `GroupTalk` | campo | `FRIEND_DISTANCE_INTERVAL` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:18` | `GroupTalk` | construtor | `GroupTalk` |  | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:43` | `GroupTalk` | método | `ManualUpdate` | public override | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:77` | `GroupTalk` | método | `CheckGroupTalk` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:110` | `GroupTalk` | método | `randomTalk` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:120` | `GroupTalk` | campo | `_nextRandomTalkTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:122` | `GroupTalk` | método | `OnDecisionMade` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:147` | `GroupTalk` | método | `OnMemberMadeDecision` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:240` | `GroupTalk` | método | `TalkSelfDecision` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:267` | `GroupTalk` | método | `TalkSoloDecision` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:295` | `GroupTalk` | método | `LeaderMadeDecision` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:359` | `GroupTalk` | método | `ShallReportLostVisual` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:380` | `GroupTalk` | método | `EnemyConversation` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:406` | `GroupTalk` | método | `TalkEnemySniper` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:414` | `GroupTalk` | método | `Dispose` | public override | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:420` | `GroupTalk` | método | `unsub` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:452` | `GroupTalk` | método | `sub` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:472` | `GroupTalk` | método | `onEnemyHealthChanged` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:505` | `GroupTalk` | método | `CheckEnemyContact` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:531` | `GroupTalk` | método | `OnEnemyDown` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:568` | `GroupTalk` | método | `PersonIsClose` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:573` | `GroupTalk` | método | `PersonIsClose` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:578` | `GroupTalk` | método | `updateFriendClose` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:600` | `GroupTalk` | método | `friendlyDown` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:623` | `GroupTalk` | método | `OnLootBody` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:642` | `GroupTalk` | método | `allMembersSay` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:738` | `GroupTalk` | método | `UpdateLeaderCommand` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:770` | `GroupTalk` | método | `myHealthChanged` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:840` | `GroupTalk` | método | `ShallReportNeedHelp` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:859` | `GroupTalk` | método | `enemyHeard` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:899` | `GroupTalk` | método | `CheckIfLeaderShouldCommand` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:928` | `GroupTalk` | campo | `_nextsayNeedSniperTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:929` | `GroupTalk` | campo | `_needSniperFreq` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:930` | `GroupTalk` | campo | `_needSniperChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:932` | `GroupTalk` | método | `checkLeaderTalk` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:956` | `GroupTalk` | método | `TalkEnemyLocation` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:987` | `GroupTalk` | método | `EnemyDirectionCheck` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1026` | `GroupTalk` | método | `AngleToRadians` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1031` | `GroupTalk` | método | `AngleToDot` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1036` | `GroupTalk` | método | `CheckFriendlyLocation` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1047` | `GroupTalk` | método | `IsEnemyInDirection` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1059` | `GroupTalk` | método | `updateConfigSettings` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1116` | `GroupTalk` | campo | `_groupTalkFreq` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1117` | `GroupTalk` | campo | `LootPhrases` | private readonly | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1124` | `GroupTalk` | campo | `reloadPhrases` | private readonly | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1130` | `GroupTalk` | campo | `_nextReportReloadTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1131` | `GroupTalk` | campo | `_nextCheckEnemyHPTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1132` | `GroupTalk` | campo | `_friendIsClose` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1133` | `GroupTalk` | campo | `_nextCheckFriendsTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1134` | `GroupTalk` | campo | `CheckFriendliesTimer` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1135` | `GroupTalk` | campo | `EnemyPosTimer` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1136` | `GroupTalk` | campo | `_nextCheckTalkRetreatTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1137` | `GroupTalk` | campo | `_underFireNeedHelpTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1138` | `GroupTalk` | campo | `_hearNoiseTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1139` | `GroupTalk` | campo | `_leaderCommandTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1140` | `GroupTalk` | campo | `_leadTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1141` | `GroupTalk` | campo | `TalkTimer` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1142` | `GroupTalk` | campo | `HurtTalkTimer` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1143` | `GroupTalk` | campo | `Subscribed` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1145` | `GroupTalk` | campo | `_reportReloadingChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1146` | `GroupTalk` | campo | `_reportReloadingFreq` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1147` | `GroupTalk` | campo | `_reportLostVisualChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1148` | `GroupTalk` | campo | `_reportRatChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1149` | `GroupTalk` | campo | `_reportRatTimeSinceSeen` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1150` | `GroupTalk` | campo | `_reportEnemyConversationChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1151` | `GroupTalk` | campo | `_reportEnemyMaxDist` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1152` | `GroupTalk` | campo | `_reportEnemyHealthChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1153` | `GroupTalk` | campo | `_reportEnemyHealthFreq` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1154` | `GroupTalk` | campo | `_reportEnemyKilledChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1155` | `GroupTalk` | campo | `_reportEnemyKilledSquadLeadChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1156` | `GroupTalk` | campo | `_reportEnemyKilledToxicSquadLeader` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1157` | `GroupTalk` | campo | `_friendCloseDist` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1158` | `GroupTalk` | campo | `_reportFriendKilledChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1159` | `GroupTalk` | campo | `_talkRetreatChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1160` | `GroupTalk` | campo | `_talkRetreatFreq` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1161` | `GroupTalk` | campo | `_talkRetreatTrigger` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1162` | `GroupTalk` | campo | `_talkRetreatMask` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1163` | `GroupTalk` | campo | `_talkRetreatGroupDelay` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1164` | `GroupTalk` | campo | `_underFireNeedHelpChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1165` | `GroupTalk` | campo | `_underFireNeedHelpTrigger` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1166` | `GroupTalk` | campo | `_underFireNeedHelpMask` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1167` | `GroupTalk` | campo | `_underFireNeedHelpGroupDelay` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1168` | `GroupTalk` | campo | `_underFireNeedHelpFreq` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1169` | `GroupTalk` | campo | `_hearNoiseChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1170` | `GroupTalk` | campo | `_hearNoiseMaxDist` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1171` | `GroupTalk` | campo | `_hearNoiseFreq` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1172` | `GroupTalk` | campo | `_enemyLocationTalkChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1173` | `GroupTalk` | campo | `_enemyLocationTalkTimeSinceSeen` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1174` | `GroupTalk` | campo | `_enemyNeedHelpChance` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1175` | `GroupTalk` | campo | `_enemyLocationTalkFreq` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1176` | `GroupTalk` | campo | `_enemyLocationBehindAngle` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1177` | `GroupTalk` | campo | `_enemyLocationSideAngle` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1178` | `GroupTalk` | campo | `_enemyLocationFrontAngle` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:20` | `SAINBotTalkClass` | propriedade | `EnemyTalk` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:21` | `SAINBotTalkClass` | propriedade | `GroupTalk` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:23` | `SAINBotTalkClass` | construtor | `SAINBotTalkClass` |  | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:33` | `SAINBotTalkClass` | método | `Init` | public override | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:41` | `SAINBotTalkClass` | método | `GetHit` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:57` | `SAINBotTalkClass` | método | `ManualUpdate` | public override | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:82` | `SAINBotTalkClass` | método | `checkTalk` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:126` | `SAINBotTalkClass` | método | `Dispose` | public override | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:138` | `SAINBotTalkClass` | método | `CanSay` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:176` | `SAINBotTalkClass` | método | `Say` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:212` | `SAINBotTalkClass` | método | `GroupSay` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:223` | `SAINBotTalkClass` | método | `TalkAfterDelay` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:243` | `SAINBotTalkClass` | método | `tellSpeakerToSay` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:248` | `SAINBotTalkClass` | método | `tellSpeakerToSay` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:266` | `SAINBotTalkClass` | método | `SetETagMask` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:325` | `SAINBotTalkClass` | método | `checkDictionaryDelay` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:343` | `SAINBotTalkClass` | método | `CheckPriority` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:362` | `SAINBotTalkClass` | método | `CheckPriority` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:383` | `SAINBotTalkClass` | método | `PhraseObjectsAdd` | private static | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:457` | `SAINBotTalkClass` | método | `AddPhrase` | private static | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:465` | `SAINBotTalkClass` | campo | `_botTalkPackage` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:466` | `SAINBotTalkClass` | campo | `_talkDelayPackage` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:467` | `SAINBotTalkClass` | campo | `_talkCacheActive` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:468` | `SAINBotTalkClass` | campo | `_talkCacheTimer` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:469` | `SAINBotTalkClass` | campo | `_allTalkDelay` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:470` | `SAINBotTalkClass` | campo | `_nextGetHitTime` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:471` | `SAINBotTalkClass` | campo | `_timeCanTalk` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:472` | `SAINBotTalkClass` | campo | `_talkDelayTimer` | private | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:474` | `SAINBotTalkClass` | campo | `_phraseDictionary` | private readonly | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:479` | `BotTalkPackage` | construtor | `BotTalkPackage` |  | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:485` | `BotTalkPackage` | campo | `phraseInfo` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:486` | `BotTalkPackage` | campo | `Mask` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:491` | `PhraseInfo` | construtor | `PhraseInfo` |  | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:499` | `PhraseInfo` | propriedade | `Phrase` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:500` | `PhraseInfo` | propriedade | `Priority` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:501` | `PhraseInfo` | propriedade | `TimeDelay` | public | S11 §doc |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:503` | `PhraseInfo` | campo | `TimeLastSaid` | public | S11 §doc |
| `SAIN/Classes/BotManager/BotSquads.cs:11` | `BotSquads` | propriedade | `Squads` | public | S11 §doc |
| `SAIN/Classes/BotManager/BotSquads.cs:12` | `BotSquads` | propriedade | `SquadArray` | public | S11 §doc |
| `SAIN/Classes/BotManager/BotSquads.cs:14` | `BotSquads` | método | `Update` | public | S11 §doc |
| `SAIN/Classes/BotManager/BotSquads.cs:31` | `BotSquads` | método | `ClearEmptySquads` | private | S11 §doc |
| `SAIN/Classes/BotManager/BotSquads.cs:44` | `BotSquads` | método | `LogDebug` | private | S11 §doc |
| `SAIN/Classes/BotManager/BotSquads.cs:58` | `BotSquads` | método | `LogDebug` | private | S11 §doc |
| `SAIN/Classes/BotManager/BotSquads.cs:79` | `BotSquads` | método | `GetSquad` | public | S11 §doc |
| `SAIN/Classes/BotManager/BotSquads.cs:146` | `BotSquads` | método | `RemoveSquad` | private | S11 §doc |
| `SAIN/Classes/BotManager/BotSquads.cs:156` | `BotSquads` | campo | `_squadsToRemove` | private readonly | S11 §doc |
| `SAIN/Classes/BotManager/BotSquads.cs:157` | `BotSquads` | campo | `DebugTimer` | private | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:9` | `MemberInfo` | campo | `_squad` | private readonly | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:11` | `MemberInfo` | construtor | `MemberInfo` |  | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:28` | `MemberInfo` | método | `removeMe` | private | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:33` | `MemberInfo` | método | `UpdateDecisions` | private | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:43` | `MemberInfo` | método | `UpdatePowerLevel` | public | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:52` | `MemberInfo` | método | `UpdateHealth` | private | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:57` | `MemberInfo` | campo | `Bot` | public readonly | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:58` | `MemberInfo` | campo | `Player` | public readonly | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:59` | `MemberInfo` | campo | `ProfileId` | public readonly | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:60` | `MemberInfo` | campo | `Nickname` | public readonly | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:67` | `MemberInfo` | campo | `HealthStatus` | public | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:69` | `MemberInfo` | propriedade | `SoloDecision` | public | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:70` | `MemberInfo` | propriedade | `SquadDecision` | public | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:71` | `MemberInfo` | propriedade | `SelfDecision` | public | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:72` | `MemberInfo` | propriedade | `PowerLevel` | public | S11 §doc |
| `SAIN/Classes/BotManager/MemberInfo.cs:74` | `MemberInfo` | método | `Dispose` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:19` | `Squad` | campo | `OnMemberDecisionMade` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:21` | `Squad` | campo | `OnMemberHeardEnemy` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:23` | `Squad` | campo | `OnSquadEmpty` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:25` | `Squad` | campo | `LeaderKilled` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:27` | `Squad` | campo | `OnMemberKilled` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:29` | `Squad` | campo | `NewLeaderFound` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:31` | `Squad` | propriedade | `Members` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:32` | `Squad` | propriedade | `MemberInfos` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:33` | `Squad` | propriedade | `Id` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:34` | `Squad` | propriedade | `GUID` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:35` | `Squad` | propriedade | `SquadReady` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:36` | `Squad` | propriedade | `SquadPersonality` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:37` | `Squad` | propriedade | `SquadPersonalitySettings` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:38` | `Squad` | propriedade | `LeaderComponent` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:39` | `Squad` | propriedade | `LeaderId` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:40` | `Squad` | propriedade | `LeaderPowerLevel` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:46` | `Squad` | propriedade | `TimeThatLeaderDied` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:52` | `Squad` | propriedade | `Roles` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:53` | `Squad` | propriedade | `PlayerPlaceChecks` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:76` | `Squad` | construtor | `Squad` |  | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:83` | `Squad` | método | `updateSettings` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:88` | `Squad` | método | `ReportEnemyPosition` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:130` | `Squad` | método | `GetId` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:142` | `Squad` | método | `SquadIsSuppressEnemy` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:163` | `Squad` | método | `AddPointToSearch` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:168` | `Squad` | método | `CheckSoundIsDanger` | private static | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:185` | `Squad` | campo | `SOUND_DIST_ALWAYS_DANGER` | private const | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:186` | `Squad` | campo | `SOUND_DIST_GUNSHOT_ALWAYS_DANGER` | private const | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:188` | `Squad` | método | `AddPlaceForCheck` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:223` | `Squad` | método | `AddPointToSearch` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:243` | `Squad` | método | `addNewPlaceForCheck` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:245` | `Squad` | campo | `navSampleDist` | const | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:246` | `Squad` | campo | `dontLerpDist` | const | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:285` | `Squad` | método | `findNavMesh` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:296` | `Squad` | método | `canPathToPoint` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:303` | `Squad` | método | `calcGoalForBot` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:318` | `Squad` | método | `AddOrUpdatePlaceForPlayer` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:332` | `Squad` | método | `clearPlayerPlace` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:364` | `Squad` | método | `MemberHasDecision` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:383` | `Squad` | método | `MemberHasDecision` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:402` | `Squad` | método | `MemberHasDecision` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:421` | `Squad` | método | `getSquadPersonality` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:427` | `Squad` | método | `Update` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:476` | `Squad` | método | `Dispose` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:496` | `Squad` | método | `isInCommunicationRange` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:512` | `Squad` | método | `UpdateSharedEnemyStatus` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:559` | `Squad` | método | `memberWasKilled` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:598` | `Squad` | método | `MemberExtracted` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:610` | `Squad` | método | `findSquadLeader` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:644` | `Squad` | método | `assignSquadLeader` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:673` | `Squad` | método | `AddMember` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:715` | `Squad` | método | `memberMadeDecision` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:720` | `Squad` | método | `RemoveMember` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:725` | `Squad` | método | `RemoveMember` | public | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:772` | `Squad` | método | `removeMember` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:786` | `Squad` | campo | `_botsGroup` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:788` | `Squad` | campo | `_recheckSquadTime` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:789` | `Squad` | campo | `_checkSquadTime` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:790` | `Squad` | campo | `_maxReportActionRangeSqr` | private | S11 §doc |
| `SAIN/Classes/BotManager/Squad.cs:791` | `Squad` | campo | `LEADER_KILL_COOLDOWN` | public const | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:11` | `SquadPersonalityManager` | método | `GetSquadPersonality` | public static | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:20` | `SquadPersonalityManager` | método | `GetMemberPersonalities` | private static | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:51` | `SquadPersonalityManager` | método | `GetMostFrequentPersonality` | private static | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:68` | `SquadPersonalityManager` | método | `PickSquadPersonality` | private static | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:98` | `SquadPersonalityManager` | método | `GetSquadSettings` | private static | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:119` | `SquadPersonalityManager` | método | `CreateSettings` | private static | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:139` | `SquadPersonalityManager` | campo | `MemberPersonalities` | private static readonly | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:140` | `SquadPersonalityManager` | campo | `PersonalityCounts` | private static readonly | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:141` | `SquadPersonalityManager` | campo | `SquadSettings` | private static readonly | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalitySettings.cs:5` | `SquadPersonalitySettings` | campo | `VocalizationLevel` | public | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalitySettings.cs:6` | `SquadPersonalitySettings` | campo | `CoordinationLevel` | public | S11 §doc |
| `SAIN/Classes/BotManager/SquadPersonalitySettings.cs:7` | `SquadPersonalitySettings` | campo | `AggressionLevel` | public | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:11` | `PlayerHurtPatch` | método | `GetTargetMethod` | protected override | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:17` | `PlayerHurtPatch` | método | `PatchPrefix` | public static | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:32` | `PlayerTalkPatch` | método | `GetTargetMethod` | protected override | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:38` | `PlayerTalkPatch` | método | `PatchPrefix` | public static | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:70` | `BotTalkPatch` | método | `GetTargetMethod` | protected override | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:76` | `BotTalkPatch` | método | `PatchPrefix` | public static | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:117` | `BotTalkManualUpdatePatch` | método | `GetTargetMethod` | protected override | S11 §doc |
| `SAIN/Patches/TalkPatches.cs:123` | `BotTalkManualUpdatePatch` | método | `PatchPrefix` | public static | S11 §doc |
