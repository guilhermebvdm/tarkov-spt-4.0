# Inventário — SAIN 4.4.3 — S03

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **33** · Linhas: **3662**
- Tipos: **31**
- Ocorrências de patch (atributos + alvos): **5**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **4**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Layers/BotAction.cs` | 87 | IBotAction, BotActio| S03 | S03 §doc |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs` | 119 | CombatSoloLaye| S03 | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs` | 112 | DoSurgeryActio| S03 | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs` | 242 | SeekCoverActio| S03 | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs` | 145 | ShiftCoverActio| S03 | S03 §doc |
| `SAIN/Layers/Combat/Solo/DogFightAction.cs` | 37 | DogFightActio| S03 | S03 §doc |
| `SAIN/Layers/Combat/Solo/FlankAction.cs` | 0 | *(vazio)| S03 | S03 §doc |
| `SAIN/Layers/Combat/Solo/FreezeAction.cs` | 20 | FreezeActio| S03 | S03 §doc |
| `SAIN/Layers/Combat/Solo/MeleeAttackAction.cs` | 45 | FightZombiesAction, MeleeAttackActio| S03 | S03 §doc |
| `SAIN/Layers/Combat/Solo/MoveToEngageAction.cs` | 120 | MoveToEngageActio| S03 | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs` | 180 | RushEnemyActio| S03 | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs` | 253 | SearchActio| S03 | S03 §doc |
| `SAIN/Layers/Combat/Solo/ShootAction.cs` | 0 | *(vazio)| S03 | S03 §doc |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs` | 85 | StandAndShootActio| S03 | S03 §doc |
| `SAIN/Layers/Combat/Solo/ThrowGrenadeAction.cs` | 29 | ThrowGrenadeActio| S03 | S03 §doc |
| `SAIN/Layers/Combat/Squad/AssaultAction.cs` | 0 | *(vazio)| S03 | S03 §doc |
| `SAIN/Layers/Combat/Squad/CombatSquadLayer.cs` | 90 | CombatSquadLaye| S03 | S03 §doc |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs` | 129 | FollowSearchPart| S03 | S03 §doc |
| `SAIN/Layers/Combat/Squad/HuntAction.cs` | 0 | *(vazio)| S03 | S03 §doc |
| `SAIN/Layers/Combat/Squad/RegroupAction.cs` | 55 | RegroupActio| S03 | S03 §doc |
| `SAIN/Layers/Combat/Squad/SuppressAction.cs` | 54 | SuppressActio| S03 | S03 §doc |
| `SAIN/Layers/Debug/CrawlAction.cs` | 55 | CrawlActio| S03 | S03 §doc |
| `SAIN/Layers/Debug/DebugLayer.cs` | 67 | DebugLaye| S03 | S03 §doc |
| `SAIN/Layers/Debug/RunningAction.cs` | 66 | RunningActio| S03 | S03 §doc |
| `SAIN/Layers/DebugOverlay.cs` | 466 | DebugOverla| S03 | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs` | 296 | ExtractActio| S03 | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs` | 196 | ExtractLaye| S03 | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs` | 159 | LootingBotsIntero| S03 | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs` | 90 | SAINLootingBotsIntegratio| S03 | S03 §doc |
| `SAIN/Layers/Flashbanged/PeacefulLayer.cs` | 40 | FlashBangedLaye| S03 | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs` | 196 | PeacefulLaye| S03 | S03 §doc |
| `SAIN/Layers/SAINAvoidThreatLayer.cs` | 82 | SAINAvoidThreatLaye| S03 | S03 §doc |
| `SAIN/Layers/SAINLayer.cs` | 147 | SAINLaye| S03 | S03 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Layers/BotAction.cs:11` | interface | `IBotAction` | public |  | S03 §doc |
| `SAIN/Layers/BotAction.cs:22` | class | `BotAction` | public abstract | CustomLogic(botOwner), IBotAction | S03 §doc |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:8` | class | `CombatSoloLayer` | internal | SAINLayer(bot, priority, Name, ESAINLayer.Combat) | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:9` | class | `DoSurgeryAction` | internal | BotAction(botOwner, "Surgery"), IBotAction | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:12` | class | `SeekCoverAction` | internal | BotAction(bot, nameof(SeekCoverAction)), IBotAction | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:11` | class | `ShiftCoverAction` | internal | BotAction(bot, nameof(ShiftCoverAction)), IBotAction | S03 §doc |
| `SAIN/Layers/Combat/Solo/DogFightAction.cs:8` | class | `DogFightAction` | internal | BotAction(bot, "Dog Fight"), IBotAction | S03 §doc |
| `SAIN/Layers/Combat/Solo/FreezeAction.cs:7` | class | `FreezeAction` | internal | BotAction(bot, nameof(FreezeAction)), IBotAction | S03 §doc |
| `SAIN/Layers/Combat/Solo/MeleeAttackAction.cs:7` | class | `FightZombiesAction` | internal | BotAction(bot, "Fight Zombies"), IBotAction | S03 §doc |
| `SAIN/Layers/Combat/Solo/MeleeAttackAction.cs:31` | class | `MeleeAttackAction` | internal | BotAction | S03 §doc |
| `SAIN/Layers/Combat/Solo/MoveToEngageAction.cs:8` | class | `MoveToEngageAction` | internal | BotAction(bot, nameof(MoveToEngageAction)), IBotAction | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:10` | class | `RushEnemyAction` | internal | BotAction(bot, nameof(RushEnemyAction)), IBotAction | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:12` | class | `SearchAction` | internal | BotAction(bot, "Search"), IBotAction | S03 §doc |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:11` | class | `StandAndShootAction` | public | BotAction(bot, nameof(StandAndShootAction)), IBotAction | S03 §doc |
| `SAIN/Layers/Combat/Solo/ThrowGrenadeAction.cs:7` | class | `ThrowGrenadeAction` | public | BotAction(bot, nameof(ThrowGrenadeAction)), IBotAction | S03 §doc |
| `SAIN/Layers/Combat/Squad/CombatSquadLayer.cs:10` | class | `CombatSquadLayer` | internal | SAINLayer(botOwner, priority, Name, ESAINLayer.Squad) | S03 §doc |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:9` | class | `FollowSearchParty` | internal | BotAction(bot, nameof(FollowSearchParty)), IBotAction | S03 §doc |
| `SAIN/Layers/Combat/Squad/RegroupAction.cs:8` | class | `RegroupAction` | internal | BotAction(bot, nameof(RegroupAction)), IBotAction | S03 §doc |
| `SAIN/Layers/Combat/Squad/SuppressAction.cs:7` | class | `SuppressAction` | internal | BotAction(bot, nameof(SuppressAction)), IBotAction | S03 §doc |
| `SAIN/Layers/Debug/CrawlAction.cs:9` | class | `CrawlAction` | internal | BotAction(bot, nameof(CrawlAction)), IBotAction | S03 §doc |
| `SAIN/Layers/Debug/DebugLayer.cs:7` | class | `DebugLayer` | internal | SAINLayer | S03 §doc |
| `SAIN/Layers/Debug/RunningAction.cs:9` | class | `RunningAction` | internal | BotAction(bot, nameof(RunningAction)), IBotAction | S03 §doc |
| `SAIN/Layers/DebugOverlay.cs:13` | class | `DebugOverlay` | public static |  | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:15` | class | `ExtractAction` | internal | BotAction(bot, "Extract"), IBotAction | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:11` | class | `ExtractLayer` | internal | SAINLayer | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:10` | class | `LootingBotsInterop` | internal static |  | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:8` | class | `SAINLootingBotsIntegration` | public |  | S03 §doc |
| `SAIN/Layers/Flashbanged/PeacefulLayer.cs:7` | class | `FlashBangedLayer` | internal | SAINLayer | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:11` | class | `PeacefulLayer` | internal | SAINLayer | S03 §doc |
| `SAIN/Layers/SAINAvoidThreatLayer.cs:10` | class | `SAINAvoidThreatLayer` | internal | SAINLayer(bot, priority, Name, ESAINLayer.AvoidThreat) | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:12` | class | `SAINLayer` | public abstract | CustomLayer | S03 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `SAIN/Layers/Extract/LootingBotsInterop.cs:60` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "ForceBotToScanLoot")` | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:61` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "PreventBotFromLooting")` | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:62` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "CheckIfInventoryFull")` | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:63` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "GetNetLootValue")` | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:64` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "GetItemPrice")` | S03 §doc |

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
| `SAIN/Layers/BotAction.cs:13` | `IBotAction` | propriedade | `Name` | public | S03 §doc |
| `SAIN/Layers/BotAction.cs:15` | `IBotAction` | método | `OnPathSteeringTicked` | public | S03 §doc |
| `SAIN/Layers/BotAction.cs:17` | `IBotAction` | método | `OnSteeringTicked` | public | S03 §doc |
| `SAIN/Layers/BotAction.cs:19` | `IBotAction` | método | `UpdateMovement` | public | S03 §doc |
| `SAIN/Layers/BotAction.cs:29` | `BotAction` | propriedade | `Name` | public | S03 §doc |
| `SAIN/Layers/BotAction.cs:31` | `BotAction` | método | `BuildDebugText` | public override | S03 §doc |
| `SAIN/Layers/BotAction.cs:56` | `BotAction` | propriedade | `KnownEnemies` | protected | S03 §doc |
| `SAIN/Layers/BotAction.cs:58` | `BotAction` | método | `UpdateMovement` | public virtual | S03 §doc |
| `SAIN/Layers/BotAction.cs:60` | `BotAction` | método | `OnPathSteeringTicked` | public virtual | S03 §doc |
| `SAIN/Layers/BotAction.cs:65` | `BotAction` | método | `OnSteeringTicked` | public virtual | S03 §doc |
| `SAIN/Layers/BotAction.cs:72` | `BotAction` | método | `TryShootAnyTarget` | protected | S03 §doc |
| `SAIN/Layers/BotAction.cs:78` | `BotAction` | método | `Start` | public override | S03 §doc |
| `SAIN/Layers/BotAction.cs:84` | `BotAction` | método | `Stop` | public override | S03 §doc |
| `SAIN/Layers/BotAction.cs:86` | `BotAction` | campo | `_bot` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:10` | `CombatSoloLayer` | campo | `Name` | public static readonly | S03 §doc |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:12` | `CombatSoloLayer` | método | `GetNextAction` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:72` | `CombatSoloLayer` | método | `IsActive` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:85` | `CombatSoloLayer` | método | `IsCurrentActionEnding` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:106` | `CombatSoloLayer` | campo | `_doSurgeryAction` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:108` | `CombatSoloLayer` | campo | `_lastDecision` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:109` | `CombatSoloLayer` | campo | `_lastSelfDecision` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:11` | `DoSurgeryAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:16` | `DoSurgeryAction` | método | `checkDoSurgery` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:48` | `DoSurgeryAction` | método | `OnSteeringTicked` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:54` | `DoSurgeryAction` | método | `onSurgeryDone` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:72` | `DoSurgeryAction` | método | `Start` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:80` | `DoSurgeryAction` | campo | `_startSurgeryTime` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:81` | `DoSurgeryAction` | campo | `_actionStartedTime` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:83` | `DoSurgeryAction` | método | `Stop` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:94` | `DoSurgeryAction` | campo | `SurgeryParts` | private static readonly | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:103` | `DoSurgeryAction` | método | `BuildDebugText` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:14` | `SeekCoverAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:49` | `SeekCoverAction` | método | `OnSteeringTicked` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:64` | `SeekCoverAction` | método | `checkSetLean` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:91` | `SeekCoverAction` | método | `setLean` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:120` | `SeekCoverAction` | campo | `RAYCAST_LEAN_HITOBJECT_DIST` | private const | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:122` | `SeekCoverAction` | método | `checkLeanIntoObject` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:137` | `SeekCoverAction` | método | `ShallHoldLean` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:159` | `SeekCoverAction` | campo | `CurrentLean` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:160` | `SeekCoverAction` | campo | `ChangeLeanTimer` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:162` | `SeekCoverAction` | método | `Start` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:169` | `SeekCoverAction` | método | `Stop` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:177` | `SeekCoverAction` | método | `BuildDebugText` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:13` | `ShiftCoverAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:36` | `ShiftCoverAction` | método | `OnSteeringTicked` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:43` | `ShiftCoverAction` | método | `GetSpeed` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:49` | `ShiftCoverAction` | método | `GetPose` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:55` | `ShiftCoverAction` | método | `FindPointToGo` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:102` | `ShiftCoverAction` | método | `Start` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:108` | `ShiftCoverAction` | campo | `UsedPoints` | private readonly | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:109` | `ShiftCoverAction` | campo | `NewPoint` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:111` | `ShiftCoverAction` | método | `Stop` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:118` | `ShiftCoverAction` | método | `BuildDebugText` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/DogFightAction.cs:10` | `DogFightAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/DogFightAction.cs:17` | `DogFightAction` | método | `OnSteeringTicked` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/DogFightAction.cs:27` | `DogFightAction` | método | `Stop` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/DogFightAction.cs:33` | `DogFightAction` | método | `BuildDebugText` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/FreezeAction.cs:9` | `FreezeAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/FreezeAction.cs:15` | `FreezeAction` | método | `Start` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/MeleeAttackAction.cs:9` | `FightZombiesAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/MeleeAttackAction.cs:33` | `MeleeAttackAction` | construtor | `MeleeAttackAction` |  | S03 §doc |
| `SAIN/Layers/Combat/Solo/MeleeAttackAction.cs:36` | `MeleeAttackAction` | método | `OnSteeringTicked` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/MeleeAttackAction.cs:41` | `MeleeAttackAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/MoveToEngageAction.cs:10` | `MoveToEngageAction` | campo | `RecalcPathTimer` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/MoveToEngageAction.cs:12` | `MoveToEngageAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/MoveToEngageAction.cs:93` | `MoveToEngageAction` | método | `OnSteeringTicked` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/MoveToEngageAction.cs:101` | `MoveToEngageAction` | método | `CheckShoot` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:12` | `RushEnemyAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:19` | `RushEnemyAction` | método | `updateRushBehavior` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:37` | `RushEnemyAction` | método | `enemyInSight` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:48` | `RushEnemyAction` | método | `OnSteeringTicked` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:60` | `RushEnemyAction` | método | `checkJump` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:78` | `RushEnemyAction` | método | `checkJumpEnemyInSight` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:102` | `RushEnemyAction` | método | `checkUpdateMove` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:115` | `RushEnemyAction` | campo | `_lastMovePos` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:117` | `RushEnemyAction` | campo | `CHANGE_MOVE_THRESHOLD` | private const | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:119` | `RushEnemyAction` | campo | `TryJumpTimer` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:121` | `RushEnemyAction` | método | `updateMove` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:158` | `RushEnemyAction` | campo | `_shallBunnyHop` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:159` | `RushEnemyAction` | campo | `_updateMoveTime` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:161` | `RushEnemyAction` | método | `Start` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:172` | `RushEnemyAction` | campo | `_enemy` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:173` | `RushEnemyAction` | campo | `_shallTryJump` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:175` | `RushEnemyAction` | método | `Stop` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:19` | `SearchAction` | campo | `_subscribed` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:20` | `SearchAction` | campo | `_nextCheckWeaponTime` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:21` | `SearchAction` | campo | `_haveTalked` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:22` | `SearchAction` | campo | `_sprintEnabled` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:23` | `SearchAction` | campo | `_sprintTimer` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:29` | `SearchAction` | método | `Start` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:36` | `SearchAction` | método | `Stop` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:43` | `SearchAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:67` | `SearchAction` | método | `OnSteeringTicked` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:94` | `SearchAction` | método | `checkClearEnemy` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:106` | `SearchAction` | método | `enemyChanged` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:119` | `SearchAction` | método | `clearSearchTarget` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:124` | `SearchAction` | método | `setTargetEnemy` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:143` | `SearchAction` | método | `setSearchTarget` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:148` | `SearchAction` | método | `talk` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:167` | `SearchAction` | método | `checkWeapon` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:186` | `SearchAction` | método | `checkShouldSprint` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:238` | `SearchAction` | método | `subscribeToBotEvents` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:248` | `SearchAction` | método | `BuildDebugText` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:13` | `StandAndShootAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:22` | `StandAndShootAction` | campo | `shallMoveShoot` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:24` | `StandAndShootAction` | método | `Start` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:26` | `StandAndShootAction` | campo | `STAND_AND_SHOOT_HOLDLEAN_DURATION` | const | S03 §doc |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:36` | `StandAndShootAction` | método | `moveShoot` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:49` | `StandAndShootAction` | método | `FindSwingMovePosition` | private static | S03 §doc |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:81` | `StandAndShootAction` | método | `Stop` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/ThrowGrenadeAction.cs:9` | `ThrowGrenadeAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Solo/ThrowGrenadeAction.cs:17` | `ThrowGrenadeAction` | campo | `StartTime` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/ThrowGrenadeAction.cs:18` | `ThrowGrenadeAction` | campo | `Stopped` | private | S03 §doc |
| `SAIN/Layers/Combat/Solo/ThrowGrenadeAction.cs:20` | `ThrowGrenadeAction` | método | `Start` | public override | S03 §doc |
| `SAIN/Layers/Combat/Squad/CombatSquadLayer.cs:12` | `CombatSquadLayer` | campo | `Name` | public static readonly | S03 §doc |
| `SAIN/Layers/Combat/Squad/CombatSquadLayer.cs:14` | `CombatSquadLayer` | método | `GetNextAction` | public override | S03 §doc |
| `SAIN/Layers/Combat/Squad/CombatSquadLayer.cs:46` | `CombatSquadLayer` | método | `IsActive` | public override | S03 §doc |
| `SAIN/Layers/Combat/Squad/CombatSquadLayer.cs:75` | `CombatSquadLayer` | método | `IsCurrentActionEnding` | public override | S03 §doc |
| `SAIN/Layers/Combat/Squad/CombatSquadLayer.cs:89` | `CombatSquadLayer` | campo | `LastActionDecision` | private | S03 §doc |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:11` | `FollowSearchParty` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:34` | `FollowSearchParty` | método | `OnSteeringTicked` | public override | S03 §doc |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:46` | `FollowSearchParty` | método | `MoveToLead` | private | S03 §doc |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:91` | `FollowSearchParty` | método | `GetPosNearLead` | private | S03 §doc |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:111` | `FollowSearchParty` | campo | `_nextUpdatePosTime` | private | S03 §doc |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:112` | `FollowSearchParty` | campo | `_LastLeadPos` | private | S03 §doc |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:114` | `FollowSearchParty` | método | `Start` | public override | S03 §doc |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:121` | `FollowSearchParty` | campo | `_enemy` | private | S03 §doc |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:123` | `FollowSearchParty` | método | `Stop` | public override | S03 §doc |
| `SAIN/Layers/Combat/Squad/RegroupAction.cs:10` | `RegroupAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Squad/RegroupAction.cs:41` | `RegroupAction` | método | `OnSteeringTicked` | public override | S03 §doc |
| `SAIN/Layers/Combat/Squad/RegroupAction.cs:54` | `RegroupAction` | campo | `_nextChangeSprintTime` | private | S03 §doc |
| `SAIN/Layers/Combat/Squad/SuppressAction.cs:9` | `SuppressAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Combat/Squad/SuppressAction.cs:22` | `SuppressAction` | método | `OnSteeringTicked` | public override | S03 §doc |
| `SAIN/Layers/Combat/Squad/SuppressAction.cs:44` | `SuppressAction` | método | `Start` | public override | S03 §doc |
| `SAIN/Layers/Combat/Squad/SuppressAction.cs:49` | `SuppressAction` | método | `Stop` | public override | S03 §doc |
| `SAIN/Layers/Debug/CrawlAction.cs:11` | `CrawlAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Debug/CrawlAction.cs:27` | `CrawlAction` | método | `OnSteeringTicked` | public override | S03 §doc |
| `SAIN/Layers/Debug/CrawlAction.cs:32` | `CrawlAction` | campo | `_runDestination` | private | S03 §doc |
| `SAIN/Layers/Debug/CrawlAction.cs:33` | `CrawlAction` | campo | `nextRandomRunTime` | private | S03 §doc |
| `SAIN/Layers/Debug/CrawlAction.cs:35` | `CrawlAction` | método | `FindRandomPlace` | private | S03 §doc |
| `SAIN/Layers/Debug/CrawlAction.cs:54` | `CrawlAction` | método | `BuildDebugText` | public override | S03 §doc |
| `SAIN/Layers/Debug/DebugLayer.cs:9` | `DebugLayer` | construtor | `DebugLayer` |  | S03 §doc |
| `SAIN/Layers/Debug/DebugLayer.cs:12` | `DebugLayer` | campo | `Name` | public static readonly | S03 §doc |
| `SAIN/Layers/Debug/DebugLayer.cs:14` | `DebugLayer` | método | `GetNextAction` | public override | S03 §doc |
| `SAIN/Layers/Debug/DebugLayer.cs:34` | `DebugLayer` | método | `IsActive` | public override | S03 §doc |
| `SAIN/Layers/Debug/DebugLayer.cs:48` | `DebugLayer` | método | `IsCurrentActionEnding` | public override | S03 §doc |
| `SAIN/Layers/Debug/RunningAction.cs:11` | `RunningAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Debug/RunningAction.cs:39` | `RunningAction` | campo | `_runDestination` | private | S03 §doc |
| `SAIN/Layers/Debug/RunningAction.cs:40` | `RunningAction` | campo | `nextRandomRunTime` | private | S03 §doc |
| `SAIN/Layers/Debug/RunningAction.cs:42` | `RunningAction` | método | `findRandomPlace` | private | S03 §doc |
| `SAIN/Layers/Debug/RunningAction.cs:61` | `RunningAction` | método | `BuildDebugText` | public override | S03 §doc |
| `SAIN/Layers/DebugOverlay.cs:15` | `DebugOverlay` | método | `AddBaseInfo` | public static | S03 §doc |
| `SAIN/Layers/DebugOverlay.cs:216` | `DebugOverlay` | método | `AddMoveData` | public static | S03 §doc |
| `SAIN/Layers/DebugOverlay.cs:241` | `DebugOverlay` | método | `getEnemy2Show` | private static | S03 §doc |
| `SAIN/Layers/DebugOverlay.cs:284` | `DebugOverlay` | método | `decisionInfo` | private static | S03 §doc |
| `SAIN/Layers/DebugOverlay.cs:317` | `DebugOverlay` | método | `CreateEnemyInfo` | private static | S03 §doc |
| `SAIN/Layers/DebugOverlay.cs:436` | `DebugOverlay` | método | `addPlaceInfo` | private static | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:17` | `ExtractAction` | propriedade | `MinDistanceToStartExtract` | public static | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:24` | `ExtractAction` | método | `Start` | public override | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:30` | `ExtractAction` | método | `Stop` | public override | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:37` | `ExtractAction` | método | `Update` | public override | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:100` | `ExtractAction` | método | `SetStatus` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:105` | `ExtractAction` | campo | `_sayExitLocatedTime` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:107` | `ExtractAction` | método | `IsFightingEnemy` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:112` | `ExtractAction` | campo | `shallSprint` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:114` | `ExtractAction` | método | `MoveToExtract` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:171` | `ExtractAction` | método | `shouldStartExtract` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:190` | `ExtractAction` | método | `canMoveToExtract` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:220` | `ExtractAction` | método | `StartExtract` | public | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:260` | `ExtractAction` | método | `ActivateExfil` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:293` | `ExtractAction` | campo | `ExtractStarted` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:294` | `ExtractAction` | campo | `ReCalcPathTimer` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractAction.cs:295` | `ExtractAction` | campo | `ExtractTimer` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:13` | `ExtractLayer` | campo | `Name` | public static readonly | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:15` | `ExtractLayer` | construtor | `ExtractLayer` |  | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:18` | `ExtractLayer` | método | `GetNextAction` | public override | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:23` | `ExtractLayer` | método | `IsActive` | public override | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:36` | `ExtractLayer` | método | `IsCurrentActionEnding` | public override | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:45` | `ExtractLayer` | método | `allowedToExtract` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:52` | `ExtractLayer` | método | `hasExtractReason` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:57` | `ExtractLayer` | método | `hasExtractLocation` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:76` | `ExtractLayer` | método | `IsInExtractArea` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:82` | `ExtractLayer` | método | `ExtractFromTime` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:105` | `ExtractLayer` | método | `ExtractFromInjury` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:133` | `ExtractLayer` | campo | `_nextSayImLeavingTime` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:134` | `ExtractLayer` | campo | `_nextSayNeedMedsTime` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:137` | `ExtractLayer` | método | `ExtractFromLoot` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:165` | `ExtractLayer` | campo | `_loggedExtractLoot` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:167` | `ExtractLayer` | propriedade | `FullOnLoot` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:169` | `ExtractLayer` | campo | `SAINLootingBotsIntegration` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:171` | `ExtractLayer` | método | `HasActiveThreat` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:180` | `ExtractLayer` | método | `ExtractFromExternal` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:194` | `ExtractLayer` | campo | `_loggedExtractExternal` | private | S03 §doc |
| `SAIN/Layers/Extract/ExtractLayer.cs:195` | `ExtractLayer` | campo | `Logged` | private | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:12` | `LootingBotsInterop` | campo | `_LootingBotsLoadedChecked` | private static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:13` | `LootingBotsInterop` | campo | `_LootingBotsInteropInited` | private static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:15` | `LootingBotsInterop` | campo | `_IsLootingBotsLoaded` | private static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:16` | `LootingBotsInterop` | campo | `_LootingBotsExternalType` | private static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:17` | `LootingBotsInterop` | campo | `_ForceBotToScanLootMethod` | private static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:18` | `LootingBotsInterop` | campo | `_PreventBotFromLootingMethod` | private static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:19` | `LootingBotsInterop` | campo | `_CheckIfInventoryFullMethod` | private static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:20` | `LootingBotsInterop` | campo | `_GetNetLootValueMethod` | private static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:21` | `LootingBotsInterop` | campo | `_GetItemPriceMethod` | private static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:27` | `LootingBotsInterop` | método | `IsLootingBotsLoaded` | public static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:43` | `LootingBotsInterop` | método | `Init` | public static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:75` | `LootingBotsInterop` | método | `TryForceBotToScanLoot` | public static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:94` | `LootingBotsInterop` | método | `TryPreventBotFromLooting` | public static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:111` | `LootingBotsInterop` | método | `CheckIfInventoryFull` | public static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:128` | `LootingBotsInterop` | método | `GetNetLootValue` | public static | S03 §doc |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:146` | `LootingBotsInterop` | método | `GetItemPrice` | public static | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:10` | `SAINLootingBotsIntegration` | construtor | `SAINLootingBotsIntegration` |  | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:17` | `SAINLootingBotsIntegration` | método | `Update` | public | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:23` | `SAINLootingBotsIntegration` | campo | `BotOwner` | private readonly | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:24` | `SAINLootingBotsIntegration` | campo | `SAIN` | private readonly | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:26` | `SAINLootingBotsIntegration` | método | `CheckStatus` | private | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:37` | `SAINLootingBotsIntegration` | método | `CanExtractFromLootValue` | private | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:46` | `SAINLootingBotsIntegration` | método | `GetMinNetLootValue` | private | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:59` | `SAINLootingBotsIntegration` | método | `UpdateLootingBotsInfo` | private | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:73` | `SAINLootingBotsIntegration` | método | `GetItemPrice` | private | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:79` | `SAINLootingBotsIntegration` | propriedade | `FullOnLoot` | public | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:80` | `SAINLootingBotsIntegration` | propriedade | `NetLootValue` | public | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:81` | `SAINLootingBotsIntegration` | propriedade | `FullInventory` | public | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:83` | `SAINLootingBotsIntegration` | campo | `UpdateInfoTimer` | private | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:85` | `SAINLootingBotsIntegration` | campo | `randomizationFactor` | private | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:86` | `SAINLootingBotsIntegration` | propriedade | `MinLootValPMC` | private | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:87` | `SAINLootingBotsIntegration` | propriedade | `MinLootValSCAV` | private | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:88` | `SAINLootingBotsIntegration` | propriedade | `MinLootValOther` | private | S03 §doc |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:89` | `SAINLootingBotsIntegration` | propriedade | `MinLootValException` | private | S03 §doc |
| `SAIN/Layers/Flashbanged/PeacefulLayer.cs:9` | `FlashBangedLayer` | campo | `Name` | public static readonly | S03 §doc |
| `SAIN/Layers/Flashbanged/PeacefulLayer.cs:11` | `FlashBangedLayer` | construtor | `FlashBangedLayer` |  | S03 §doc |
| `SAIN/Layers/Flashbanged/PeacefulLayer.cs:14` | `FlashBangedLayer` | método | `GetNextAction` | public override | S03 §doc |
| `SAIN/Layers/Flashbanged/PeacefulLayer.cs:19` | `FlashBangedLayer` | método | `IsActive` | public override | S03 §doc |
| `SAIN/Layers/Flashbanged/PeacefulLayer.cs:32` | `FlashBangedLayer` | método | `IsCurrentActionEnding` | public override | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:13` | `PeacefulLayer` | campo | `Name` | public static readonly | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:15` | `PeacefulLayer` | construtor | `PeacefulLayer` |  | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:18` | `PeacefulLayer` | método | `GetNextAction` | public override | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:23` | `PeacefulLayer` | método | `IsActive` | public override | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:36` | `PeacefulLayer` | método | `allowedToExtract` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:43` | `PeacefulLayer` | método | `hasExtractReason` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:48` | `PeacefulLayer` | método | `hasExtractLocation` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:67` | `PeacefulLayer` | método | `IsInExtractArea` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:73` | `PeacefulLayer` | método | `ExtractFromTime` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:96` | `PeacefulLayer` | método | `ExtractFromInjury` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:124` | `PeacefulLayer` | campo | `_nextSayImLeavingTime` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:125` | `PeacefulLayer` | campo | `_nextSayNeedMedsTime` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:128` | `PeacefulLayer` | método | `ExtractFromLoot` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:156` | `PeacefulLayer` | campo | `_loggedExtractLoot` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:158` | `PeacefulLayer` | propriedade | `FullOnLoot` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:160` | `PeacefulLayer` | campo | `SAINLootingBotsIntegration` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:162` | `PeacefulLayer` | método | `HasActiveThreat` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:171` | `PeacefulLayer` | método | `ExtractFromExternal` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:185` | `PeacefulLayer` | campo | `_loggedExtractExternal` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:186` | `PeacefulLayer` | campo | `Logged` | private | S03 §doc |
| `SAIN/Layers/Peace/PeacefulLayer.cs:188` | `PeacefulLayer` | método | `IsCurrentActionEnding` | public override | S03 §doc |
| `SAIN/Layers/SAINAvoidThreatLayer.cs:12` | `SAINAvoidThreatLayer` | campo | `Name` | public static readonly | S03 §doc |
| `SAIN/Layers/SAINAvoidThreatLayer.cs:14` | `SAINAvoidThreatLayer` | método | `GetNextAction` | public override | S03 §doc |
| `SAIN/Layers/SAINAvoidThreatLayer.cs:45` | `SAINAvoidThreatLayer` | método | `IsActive` | public override | S03 §doc |
| `SAIN/Layers/SAINAvoidThreatLayer.cs:58` | `SAINAvoidThreatLayer` | método | `CheckDecisionsForBot` | private static | S03 §doc |
| `SAIN/Layers/SAINAvoidThreatLayer.cs:68` | `SAINAvoidThreatLayer` | método | `IsCurrentActionEnding` | public override | S03 §doc |
| `SAIN/Layers/SAINAvoidThreatLayer.cs:77` | `SAINAvoidThreatLayer` | campo | `_lastActionDecision` | private | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:14` | `SAINLayer` | método | `BuildLayerName` | public static | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:19` | `SAINLayer` | método | `GetBotComponent` | protected virtual | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:32` | `SAINLayer` | método | `IsCurrentActionEnding` | public override | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:42` | `SAINLayer` | método | `CheckActiveChanged` | protected | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:56` | `SAINLayer` | campo | `_wasActive` | private | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:58` | `SAINLayer` | método | `BotDecisionMade` | private | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:72` | `SAINLayer` | campo | `_actionReset` | private | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:74` | `SAINLayer` | campo | `LayerName` | private readonly | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:75` | `SAINLayer` | campo | `ELayer` | private readonly | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:77` | `SAINLayer` | campo | `_currentLayerName` | private | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:79` | `SAINLayer` | construtor | `SAINLayer` |  | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:87` | `SAINLayer` | método | `OnLayerChanged` | private | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:113` | `SAINLayer` | método | `SetLayer` | private | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:128` | `SAINLayer` | método | `GetName` | public override | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:138` | `SAINLayer` | propriedade | `Bot` | public | S03 §doc |
| `SAIN/Layers/SAINLayer.cs:140` | `SAINLayer` | método | `BuildDebugText` | public override | S03 §doc |
