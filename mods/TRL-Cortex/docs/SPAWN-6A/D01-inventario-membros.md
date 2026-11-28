# Inventário — TRL-DynamicSpawn 3.7.31 — D01

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/TRL-DynamicSpawn/modded`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **17** · Linhas: **5794**
- Tipos: **34**
- Ocorrências de patch (atributos + alvos): **47**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Client/Components/DynamicSpawnManager.cs` | 2506 | DynamicSpawnManager, DummyToken, SpawnGroupDat| D01 | D01 §doc |
| `Client/Components/BotDespawnManager.cs` | 874 | BotDespawnManage| D01 | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs` | 534 | TrackedCorpse, CorpseCleanupManage| D01 | D01 §doc |
| `Client/Patches/Patches.cs` | 890 | NoTeleportPatch, RefreshLocation, MarkerDumper, SniperPatch, SetMaxBotCountPatch, DisableVanillaWavesPatch, DisableVanillaBossWavesPatch, TryToSpawnInZoneAndDelayPatch, ChooseProfilePatc| D01 | D01 §doc |
| `Client/Patches/SpawnGatePatches.cs` | 60 | ActivateBotsWithoutWavePatc| D01 | D01 §doc |
| `Client/Patches/ZryachiyAggressivenessPatch.cs` | 95 | ZryachiyAggressivenessPatch, ZryachiyActivatePatc| D01 | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs` | 63 | PeerConnectedPausePatch, PeerDisconnectedPausePatc| D01 | D01 §doc |
| `Client/Patches/DynamicSpawnManagerPatch.cs` | 88 | DynamicSpawnManagerPatc| D01 | D01 §doc |
| `Client/Patches/CorpseDeathPatch.cs` | 31 | CorpseDeathPatc| D01 | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs` | 94 | RaidStartPatch, GameWorldOnDestroyPatch, LocalGameStopPatch, CoopGameStopPatc| D01 | D01 §doc |
| `Client/Helpers/LoSCache.cs` | 139 | LoSCache, CacheEntr| D01 | D01 §doc |
| `Client/Helpers/EliteFollowerMap.cs` | 49 | EliteFollowerMa| D01 | D01 §doc |
| `Client/Helpers/SpawnPointHelper.cs` | 82 | SpawnPointHelpe| D01 | D01 §doc |
| `Client/Helpers/ZoneCache.cs` | 89 | ZoneCach| D01 | D01 §doc |
| `Client/Helpers/FikaHelper.cs` | 71 | FikaHelpe| D01 | D01 §doc |
| `Client/Helpers/RaidLifecycle.cs` | 65 | RaidLifecycl| D01 | D01 §doc |
| `Client/Helpers/Methods.cs` | 64 | Method| D01 | D01 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Client/Components/DynamicSpawnManager.cs:19` | class | `DynamicSpawnManager` | public | MonoBehaviour | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:783` | class | `DummyToken` | private | GInterface22 | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:1364` | class | `SpawnGroupData` | public |  | D01 §doc |
| `Client/Components/BotDespawnManager.cs:17` | class | `BotDespawnManager` | public | MonoBehaviour | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:15` | class | `TrackedCorpse` | public |  | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:28` | class | `CorpseCleanupManager` | public | MonoBehaviour | D01 §doc |
| `Client/Patches/Patches.cs:18` | class | `NoTeleportPatch` | internal | ModulePatch | D01 §doc |
| `Client/Patches/Patches.cs:45` | class | `RefreshLocation` | public | ModulePatch | D01 §doc |
| `Client/Patches/Patches.cs:63` | class | `MarkerDumper` | public | ModulePatch | D01 §doc |
| `Client/Patches/Patches.cs:85` | class | `SniperPatch` | public | ModulePatch | D01 §doc |
| `Client/Patches/Patches.cs:316` | class | `SetMaxBotCountPatch` | public | ModulePatch | D01 §doc |
| `Client/Patches/Patches.cs:350` | class | `DisableVanillaWavesPatch` | public | ModulePatch | D01 §doc |
| `Client/Patches/Patches.cs:435` | class | `DisableVanillaBossWavesPatch` | public | ModulePatch | D01 §doc |
| `Client/Patches/Patches.cs:562` | class | `TryToSpawnInZoneAndDelayPatch` | public | ModulePatch | D01 §doc |
| `Client/Patches/Patches.cs:808` | class | `ChooseProfilePatch` | public | ModulePatch | D01 §doc |
| `Client/Patches/SpawnGatePatches.cs:21` | class | `ActivateBotsWithoutWavePatch` | public | ModulePatch | D01 §doc |
| `Client/Patches/ZryachiyAggressivenessPatch.cs:14` | class | `ZryachiyAggressivenessPatch` | internal | ModulePatch | D01 §doc |
| `Client/Patches/ZryachiyAggressivenessPatch.cs:54` | class | `ZryachiyActivatePatch` | internal | ModulePatch | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs:17` | class | `PeerConnectedPausePatch` | public | ModulePatch | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs:42` | class | `PeerDisconnectedPausePatch` | public | ModulePatch | D01 §doc |
| `Client/Patches/DynamicSpawnManagerPatch.cs:12` | class | `DynamicSpawnManagerPatch` | public | ModulePatch | D01 §doc |
| `Client/Patches/CorpseDeathPatch.cs:10` | class | `CorpseDeathPatch` | public | ModulePatch | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:16` | class | `RaidStartPatch` | public | ModulePatch | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:35` | class | `GameWorldOnDestroyPatch` | public | ModulePatch | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:59` | class | `LocalGameStopPatch` | public | ModulePatch | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:80` | class | `CoopGameStopPatch` | public | ModulePatch | D01 §doc |
| `Client/Helpers/LoSCache.cs:7` | class | `LoSCache` | public static |  | D01 §doc |
| `Client/Helpers/LoSCache.cs:9` | struct | `CacheEntry` | private |  | D01 §doc |
| `Client/Helpers/EliteFollowerMap.cs:16` | class | `EliteFollowerMap` | public static |  | D01 §doc |
| `Client/Helpers/SpawnPointHelper.cs:7` | class | `SpawnPointHelper` | public static |  | D01 §doc |
| `Client/Helpers/ZoneCache.cs:13` | class | `ZoneCache` | public static |  | D01 §doc |
| `Client/Helpers/FikaHelper.cs:7` | class | `FikaHelper` | public static |  | D01 §doc |
| `Client/Helpers/RaidLifecycle.cs:11` | class | `RaidLifecycle` | public static |  | D01 §doc |
| `Client/Helpers/Methods.cs:9` | class | `Methods` | public |  | D01 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Client/Components/DynamicSpawnManager.cs:255` | `DynamicSpawnManager` | alvo | `AccessTools.Field(typeof(BotZone), "_maxPersons")` | D01 §doc |
| `Client/Components/BotDespawnManager.cs:378` | `BotDespawnManager` | alvo | `.GetMethod("ComeToPatrol", BindingFlags.Instance \| BindingFlags.Public \| BindingFlags.NonPublic)` | D01 §doc |
| `Client/Components/BotDespawnManager.cs:418` | `BotDespawnManager` | alvo | `.GetMethod("ClearEnemy", BindingFlags.Public \| BindingFlags.Instance)` | D01 §doc |
| `Client/Patches/Patches.cs:22` | `NoTeleportPatch` | alvo | `AccessTools.Method(` | D01 §doc |
| `Client/Patches/Patches.cs:37` | `NoTeleportPatch` | atributo | `[PatchPrefix]` | D01 §doc |
| `Client/Patches/Patches.cs:49` | `RefreshLocation` | alvo | `AccessTools.Method(` | D01 §doc |
| `Client/Patches/Patches.cs:55` | `RefreshLocation` | atributo | `[PatchPrefix]` | D01 §doc |
| `Client/Patches/Patches.cs:67` | `MarkerDumper` | alvo | `AccessTools.Method(typeof(LocationScene), nameof(LocationScene.Awake))` | D01 §doc |
| `Client/Patches/Patches.cs:70` | `MarkerDumper` | atributo | `[PatchPostfix]` | D01 §doc |
| `Client/Patches/Patches.cs:187` | `SniperPatch` | alvo | `AccessTools.Method(` | D01 §doc |
| `Client/Patches/Patches.cs:193` | `SniperPatch` | alvo | `AccessTools.Field(typeof(BotZone), "_maxPersons")` | D01 §doc |
| `Client/Patches/Patches.cs:195` | `SniperPatch` | atributo | `[PatchPostfix]` | D01 §doc |
| `Client/Patches/Patches.cs:320` | `SetMaxBotCountPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.SetSettings))` | D01 §doc |
| `Client/Patches/Patches.cs:323` | `SetMaxBotCountPatch` | atributo | `[PatchPostfix]` | D01 §doc |
| `Client/Patches/Patches.cs:354` | `DisableVanillaWavesPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.ActivateBotsByWave), new[] { typeof(BotWaveDataClass) })` | D01 §doc |
| `Client/Patches/Patches.cs:357` | `DisableVanillaWavesPatch` | atributo | `[PatchPrefix]` | D01 §doc |
| `Client/Patches/Patches.cs:439` | `DisableVanillaBossWavesPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.ActivateBotsByWave), new[] { typeof(BossLocationSpawn) })` | D01 §doc |
| `Client/Patches/Patches.cs:442` | `DisableVanillaBossWavesPatch` | atributo | `[PatchPrefix]` | D01 §doc |
| `Client/Patches/Patches.cs:566` | `TryToSpawnInZoneAndDelayPatch` | alvo | `AccessTools.Method(` | D01 §doc |
| `Client/Patches/Patches.cs:572` | `TryToSpawnInZoneAndDelayPatch` | atributo | `[PatchPrefix]` | D01 §doc |
| `Client/Patches/Patches.cs:812` | `ChooseProfilePatch` | alvo | `AccessTools.Method(typeof(BotProfileDataClass), nameof(BotProfileDataClass.ChooseProfile))` | D01 §doc |
| `Client/Patches/Patches.cs:823` | `ChooseProfilePatch` | atributo | `[PatchPrefix]` | D01 §doc |
| `Client/Patches/SpawnGatePatches.cs:24` | `ActivateBotsWithoutWavePatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.ActivateBotsWithoutWave), new[] { typeof(int), typeof(IGetProfileData) })` | D01 §doc |
| `Client/Patches/SpawnGatePatches.cs:26` | `ActivateBotsWithoutWavePatch` | atributo | `[PatchPrefix]` | D01 §doc |
| `Client/Patches/ZryachiyAggressivenessPatch.cs:18` | `ZryachiyAggressivenessPatch` | alvo | `AccessTools.Method(typeof(ZyriachyBossLogicClass), nameof(ZyriachyBossLogicClass.IsEnemyNow))` | D01 §doc |
| `Client/Patches/ZryachiyAggressivenessPatch.cs:21` | `ZryachiyAggressivenessPatch` | atributo | `[PatchPrefix]` | D01 §doc |
| `Client/Patches/ZryachiyAggressivenessPatch.cs:58` | `ZryachiyActivatePatch` | alvo | `AccessTools.Method(typeof(ZyriachyBossLogicClass), nameof(ZyriachyBossLogicClass.Activate))` | D01 §doc |
| `Client/Patches/ZryachiyAggressivenessPatch.cs:61` | `ZryachiyActivatePatch` | atributo | `[PatchPostfix]` | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs:19` | `PeerConnectedPausePatch` | alvo | `AccessTools.TypeByName("Fika.Core.Networking.FikaServer")` | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs:22` | `PeerConnectedPausePatch` | alvo | `AccessTools.Method(TargetType, "OnPeerConnected")` | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs:24` | `PeerConnectedPausePatch` | atributo | `[PatchPostfix]` | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs:44` | `PeerDisconnectedPausePatch` | alvo | `AccessTools.TypeByName("Fika.Core.Networking.FikaServer")` | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs:47` | `PeerDisconnectedPausePatch` | alvo | `AccessTools.Method(TargetType, "OnPeerDisconnected")` | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs:49` | `PeerDisconnectedPausePatch` | atributo | `[PatchPostfix]` | D01 §doc |
| `Client/Patches/DynamicSpawnManagerPatch.cs:16` | `DynamicSpawnManagerPatch` | alvo | `AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnGameStarted))` | D01 §doc |
| `Client/Patches/DynamicSpawnManagerPatch.cs:19` | `DynamicSpawnManagerPatch` | atributo | `[PatchPostfix]` | D01 §doc |
| `Client/Patches/CorpseDeathPatch.cs:14` | `CorpseDeathPatch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.OnDead))` | D01 §doc |
| `Client/Patches/CorpseDeathPatch.cs:17` | `CorpseDeathPatch` | atributo | `[PatchPostfix]` | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:19` | `RaidStartPatch` | alvo | `AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnGameStarted))` | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:21` | `RaidStartPatch` | atributo | `[PatchPostfix]` | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:38` | `GameWorldOnDestroyPatch` | alvo | `AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnDestroy))` | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:40` | `GameWorldOnDestroyPatch` | atributo | `[PatchPrefix]` | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:62` | `LocalGameStopPatch` | alvo | `AccessTools.Method(typeof(LocalGame), nameof(LocalGame.Stop))` | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:64` | `LocalGameStopPatch` | atributo | `[PatchPrefix]` | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:82` | `CoopGameStopPatch` | alvo | `AccessTools.TypeByName("Fika.Core.Main.GameMode.CoopGame")` | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:85` | `CoopGameStopPatch` | alvo | `AccessTools.Method(TargetType, "Stop", new[] { typeof(string), typeof(ExitStatus), typeof(string), typeof(float) })` | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:87` | `CoopGameStopPatch` | atributo | `[PatchPrefix]` | D01 §doc |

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
| `Client/Components/DynamicSpawnManager.cs:21` | `DynamicSpawnManager` | propriedade | `Instance` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:22` | `DynamicSpawnManager` | campo | `IsGeneratingDynamicWave` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:23` | `DynamicSpawnManager` | campo | `IsWarmupActive` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:24` | `DynamicSpawnManager` | campo | `RaidInitialElitesSpawned` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:29` | `DynamicSpawnManager` | campo | `_materializingWindows` | private static readonly | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:33` | `DynamicSpawnManager` | campo | `MaterializationSafetyTimeoutSeconds` | private const | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:35` | `DynamicSpawnManager` | propriedade | `MaterializingBotCount` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:38` | `DynamicSpawnManager` | método | `OpenMaterializationWindow` | private static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:47` | `DynamicSpawnManager` | método | `CloseMaterializationWindow` | private static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:60` | `DynamicSpawnManager` | propriedade | `IsJoinPauseActive` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:62` | `DynamicSpawnManager` | campo | `_pendingPeerJoins` | private static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:63` | `DynamicSpawnManager` | campo | `_joinPauseDeadline` | private static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:64` | `DynamicSpawnManager` | campo | `_deferredWaveCount` | private static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:65` | `DynamicSpawnManager` | campo | `_joinPauseWatcherRunning` | private static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:70` | `DynamicSpawnManager` | campo | `JoinPauseSafetyTimeoutSeconds` | private const | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:72` | `DynamicSpawnManager` | método | `OnPeerJoinStarted` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:82` | `DynamicSpawnManager` | método | `OnPeerJoinEnded` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:95` | `DynamicSpawnManager` | método | `TryStartJoinPauseWatcherIfNeeded` | private static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:104` | `DynamicSpawnManager` | método | `JoinPauseWatcherCoroutine` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:136` | `DynamicSpawnManager` | campo | `_delayBeforeFirstWave` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:137` | `DynamicSpawnManager` | campo | `_secondsBetweenWaves` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:138` | `DynamicSpawnManager` | campo | `_nextWaveTime` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:140` | `DynamicSpawnManager` | propriedade | `NextWaveTime` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:142` | `DynamicSpawnManager` | campo | `_factionDistribution` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:143` | `DynamicSpawnManager` | campo | `_activePerformancePreset` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:144` | `DynamicSpawnManager` | campo | `_serverConfig` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:145` | `DynamicSpawnManager` | propriedade | `ServerConfig` | public | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:148` | `DynamicSpawnManager` | campo | `_gameWorld` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:149` | `DynamicSpawnManager` | campo | `_botCreator` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:150` | `DynamicSpawnManager` | campo | `_botsController` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:151` | `DynamicSpawnManager` | campo | `_activeWaveCoroutine` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:152` | `DynamicSpawnManager` | campo | `_cultistDawnCoroutine` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:153` | `DynamicSpawnManager` | campo | `_sptQueueClearedThisRaid` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:154` | `DynamicSpawnManager` | campo | `_cachedFikaStatus` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:155` | `DynamicSpawnManager` | campo | `_lastSelectedZone` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:157` | `DynamicSpawnManager` | método | `Init` | public | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:183` | `DynamicSpawnManager` | método | `OnDestroy` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:199` | `DynamicSpawnManager` | método | `Update` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:235` | `DynamicSpawnManager` | campo | `PmcSpawns` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:236` | `DynamicSpawnManager` | campo | `ScavSpawns` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:237` | `DynamicSpawnManager` | campo | `SniperSpawns` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:239` | `DynamicSpawnManager` | campo | `AllowedSniperZones` | public static readonly | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:240` | `DynamicSpawnManager` | campo | `BlockedSniperZones` | public static readonly | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:242` | `DynamicSpawnManager` | método | `IsSniperZoneBlocked` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:248` | `DynamicSpawnManager` | método | `IsSniperZoneAllowed` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:255` | `DynamicSpawnManager` | campo | `_maxPersonsField` | private static readonly | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:257` | `DynamicSpawnManager` | método | `ClearStaticState` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:275` | `DynamicSpawnManager` | método | `FetchServerConfigAndStart` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:413` | `DynamicSpawnManager` | método | `ClearSptQueue` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:422` | `DynamicSpawnManager` | método | `GetSecondsBetweenWavesForMap` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:447` | `DynamicSpawnManager` | método | `GetDelayBeforeFirstWaveForMap` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:453` | `DynamicSpawnManager` | método | `GetRealAliveBotsCount` | public | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:476` | `DynamicSpawnManager` | método | `GetAliveHumanCount` | public | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:495` | `DynamicSpawnManager` | método | `StopSpawnLoops` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:514` | `DynamicSpawnManager` | campo | `_normalBotRoles` | private static readonly | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:526` | `DynamicSpawnManager` | método | `GetSpecialBotsCount` | public | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:540` | `DynamicSpawnManager` | campo | `_cachedIsSainInstalled` | private static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:541` | `DynamicSpawnManager` | método | `IsSainInstalled` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:568` | `DynamicSpawnManager` | método | `GetRandomDifficulty` | public | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:593` | `DynamicSpawnManager` | método | `GetDynamicCap` | public | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:604` | `DynamicSpawnManager` | método | `ApplyDynamicMaxBot` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:612` | `DynamicSpawnManager` | método | `SpawnHordeLoop` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:785` | `DummyToken` | campo | `_cts` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:786` | `DummyToken` | método | `GetCancelToken` | public | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:793` | `DynamicSpawnManager` | método | `GetCurrentMapName` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:802` | `DynamicSpawnManager` | método | `ProcessWave` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:1366` | `SpawnGroupData` | campo | `Role` | public | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:1367` | `SpawnGroupData` | campo | `Difficulty` | public | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:1368` | `SpawnGroupData` | campo | `GroupSize` | public | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:1369` | `SpawnGroupData` | campo | `Info` | public | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:1372` | `DynamicSpawnManager` | método | `SpawnGroupBotsCoroutine` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:1673` | `DynamicSpawnManager` | método | `IsValidSpawnZone` | public | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:1781` | `DynamicSpawnManager` | método | `GetHotzone` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:1814` | `DynamicSpawnManager` | método | `GetChanceForMap` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:1834` | `DynamicSpawnManager` | método | `GetZonesForMap` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:1854` | `DynamicSpawnManager` | método | `InitializeSniperZonesForRaid` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:1899` | `DynamicSpawnManager` | método | `AdjustVanillaBossWaves` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:1997` | `DynamicSpawnManager` | método | `HasNativeVanillaWave` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:2017` | `DynamicSpawnManager` | método | `IsNightTimeForCultists` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:2036` | `DynamicSpawnManager` | método | `CultistDawnEvacuationWatcher` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:2094` | `DynamicSpawnManager` | método | `GetZoneFromConfig` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:2152` | `DynamicSpawnManager` | método | `OnBotCreatedSafetySnap` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:2206` | `DynamicSpawnManager` | método | `GetBossChanceForMap` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:2225` | `DynamicSpawnManager` | método | `GetBossGroupSizeForMap` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:2236` | `DynamicSpawnManager` | método | `GetBossZoneForMap` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:2255` | `DynamicSpawnManager` | método | `OnGUI` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:2391` | `DynamicSpawnManager` | método | `IsFikaClient` | private | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:2423` | `DynamicSpawnManager` | campo | `_fikaReflectionEvaluated` | private static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:2424` | `DynamicSpawnManager` | campo | `_fikaIsHeadlessProperty` | private static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:2426` | `DynamicSpawnManager` | método | `SanitizeMongoId` | public static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:2438` | `DynamicSpawnManager` | método | `IsValidHex24` | private static | D01 §doc |
| `Client/Components/DynamicSpawnManager.cs:2454` | `DynamicSpawnManager` | método | `IsHeadlessPlayer` | public static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:19` | `BotDespawnManager` | campo | `_instance` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:20` | `BotDespawnManager` | campo | `_despawnRoutine` | private | D01 §doc |
| `Client/Components/BotDespawnManager.cs:21` | `BotDespawnManager` | campo | `_serverConfig` | private | D01 §doc |
| `Client/Components/BotDespawnManager.cs:23` | `BotDespawnManager` | campo | `_currentLocation` | private | D01 §doc |
| `Client/Components/BotDespawnManager.cs:24` | `BotDespawnManager` | campo | `_teleportCooldowns` | private static readonly | D01 §doc |
| `Client/Components/BotDespawnManager.cs:27` | `BotDespawnManager` | campo | `_lastTeleportPositions` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:28` | `BotDespawnManager` | campo | `_maxHistoryTeleportPoint` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:29` | `BotDespawnManager` | campo | `_lastTeleportZone` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:32` | `BotDespawnManager` | campo | `_botsGroupMembersProp` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:33` | `BotDespawnManager` | campo | `_botsGroupMembersField` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:34` | `BotDespawnManager` | campo | `_botsGroupMembersReflectionDone` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:36` | `BotDespawnManager` | método | `Enable` | public static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:44` | `BotDespawnManager` | método | `Start` | private | D01 §doc |
| `Client/Components/BotDespawnManager.cs:51` | `BotDespawnManager` | método | `StartLoop` | public static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:62` | `BotDespawnManager` | método | `ClearStaticState` | public static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:70` | `BotDespawnManager` | método | `StopLoop` | public static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:77` | `BotDespawnManager` | método | `DespawnLoop` | private | D01 §doc |
| `Client/Components/BotDespawnManager.cs:287` | `BotDespawnManager` | método | `IsBotVisibleToPlayer` | private | D01 §doc |
| `Client/Components/BotDespawnManager.cs:314` | `BotDespawnManager` | método | `IsHostOrSolo` | private | D01 §doc |
| `Client/Components/BotDespawnManager.cs:336` | `BotDespawnManager` | método | `IsSpecialBot` | private | D01 §doc |
| `Client/Components/BotDespawnManager.cs:348` | `BotDespawnManager` | método | `WipeMemoryResidue` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:363` | `BotDespawnManager` | campo | `_comeToPatrolMethod` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:364` | `BotDespawnManager` | campo | `_comeToPatrolResolved` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:365` | `BotDespawnManager` | campo | `_comeToPatrolParamCount` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:367` | `BotDespawnManager` | método | `ForceBackToPatrol` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:395` | `BotDespawnManager` | campo | `_enemyControllerProp` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:396` | `BotDespawnManager` | campo | `_clearEnemyMethod` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:397` | `BotDespawnManager` | campo | `_sainPropResolved` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:399` | `BotDespawnManager` | método | `ResetExternalAI` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:427` | `BotDespawnManager` | método | `GetValidTeleportPoint` | private | D01 §doc |
| `Client/Components/BotDespawnManager.cs:657` | `BotDespawnManager` | método | `SafeResetBotForTeleport` | private static | D01 §doc |
| `Client/Components/BotDespawnManager.cs:689` | `BotDespawnManager` | método | `GetGroupMembers` | private | D01 §doc |
| `Client/Components/BotDespawnManager.cs:766` | `BotDespawnManager` | método | `AttemptToTeleportGroup` | private | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:17` | `TrackedCorpse` | propriedade | `Player` | public | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:18` | `TrackedCorpse` | propriedade | `DeathTime` | public | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:19` | `TrackedCorpse` | propriedade | `LifetimeSeconds` | public | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:20` | `TrackedCorpse` | propriedade | `Role` | public | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:21` | `TrackedCorpse` | propriedade | `ProfileId` | public | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:22` | `TrackedCorpse` | propriedade | `IsConverted` | public | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:23` | `TrackedCorpse` | propriedade | `IsDespawned` | public | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:24` | `TrackedCorpse` | propriedade | `LastRetryTime` | public | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:25` | `TrackedCorpse` | propriedade | `SpawnedBackpackVisual` | public | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:30` | `CorpseCleanupManager` | campo | `MBSS_BACKPACK_TEMPLATE` | private const | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:32` | `CorpseCleanupManager` | campo | `_instance` | private static | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:33` | `CorpseCleanupManager` | campo | `_corpseRoutine` | private | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:34` | `CorpseCleanupManager` | campo | `_trackedCorpses` | private static readonly | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:35` | `CorpseCleanupManager` | campo | `_tempRenderers` | private static readonly | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:36` | `CorpseCleanupManager` | campo | `_aliveHumansBuffer` | private static readonly | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:37` | `CorpseCleanupManager` | campo | `_cachedMbssPrefab` | private static | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:39` | `CorpseCleanupManager` | método | `Enable` | public static | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:47` | `CorpseCleanupManager` | método | `StartLoop` | public static | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:60` | `CorpseCleanupManager` | método | `StopLoop` | public static | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:68` | `CorpseCleanupManager` | método | `ClearStaticState` | public static | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:86` | `CorpseCleanupManager` | método | `RegisterDeadBot` | public static | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:121` | `CorpseCleanupManager` | método | `CorpseLoop` | private | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:229` | `CorpseCleanupManager` | método | `IsCorpseSafeToProcess` | private | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:278` | `CorpseCleanupManager` | método | `PreloadMbssBackpackBundle` | public static async | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:328` | `CorpseCleanupManager` | método | `ConvertToBackpack` | private | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:468` | `CorpseCleanupManager` | método | `GetMbssBackpackPrefab` | private | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:499` | `CorpseCleanupManager` | método | `DestroyCorpse` | private | D01 §doc |
| `Client/Components/CorpseCleanupManager.cs:522` | `CorpseCleanupManager` | método | `IsBossOrSpecial` | private static | D01 §doc |
| `Client/Patches/Patches.cs:20` | `NoTeleportPatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/Patches.cs:38` | `NoTeleportPatch` | método | `PatchPrefix` | public static | D01 §doc |
| `Client/Patches/Patches.cs:47` | `RefreshLocation` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/Patches.cs:56` | `RefreshLocation` | método | `Prefix` | public static | D01 §doc |
| `Client/Patches/Patches.cs:65` | `MarkerDumper` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/Patches.cs:71` | `MarkerDumper` | método | `Postfix` | public static | D01 §doc |
| `Client/Patches/Patches.cs:87` | `SniperPatch` | método | `FindFarthestZone` | public static | D01 §doc |
| `Client/Patches/Patches.cs:116` | `SniperPatch` | método | `GetNearestZone` | static | D01 §doc |
| `Client/Patches/Patches.cs:133` | `SniperPatch` | método | `GetRandomPatrol` | static | D01 §doc |
| `Client/Patches/Patches.cs:145` | `SniperPatch` | método | `IsNameInBotzones` | static | D01 §doc |
| `Client/Patches/Patches.cs:162` | `SniperPatch` | método | `GetBotZoneNameById` | public static | D01 §doc |
| `Client/Patches/Patches.cs:174` | `SniperPatch` | método | `SetBotZoneName` | public static | D01 §doc |
| `Client/Patches/Patches.cs:185` | `SniperPatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/Patches.cs:193` | `SniperPatch` | campo | `_botZoneMaxPersonsField` | private static readonly | D01 §doc |
| `Client/Patches/Patches.cs:196` | `SniperPatch` | método | `Postfix` | static | D01 §doc |
| `Client/Patches/Patches.cs:318` | `SetMaxBotCountPatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/Patches.cs:324` | `SetMaxBotCountPatch` | método | `PatchPostfix` | private static | D01 §doc |
| `Client/Patches/Patches.cs:352` | `DisableVanillaWavesPatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/Patches.cs:358` | `DisableVanillaWavesPatch` | método | `PatchPrefix` | private static | D01 §doc |
| `Client/Patches/Patches.cs:437` | `DisableVanillaBossWavesPatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/Patches.cs:443` | `DisableVanillaBossWavesPatch` | método | `PatchPrefix` | private static | D01 §doc |
| `Client/Patches/Patches.cs:564` | `TryToSpawnInZoneAndDelayPatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/Patches.cs:573` | `TryToSpawnInZoneAndDelayPatch` | método | `PatchPrefix` | private static | D01 §doc |
| `Client/Patches/Patches.cs:810` | `ChooseProfilePatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/Patches.cs:824` | `ChooseProfilePatch` | método | `PatchPrefix` | private static | D01 §doc |
| `Client/Patches/Patches.cs:881` | `ChooseProfilePatch` | método | `PmcMatches` | private static | D01 §doc |
| `Client/Patches/SpawnGatePatches.cs:23` | `ActivateBotsWithoutWavePatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/SpawnGatePatches.cs:27` | `ActivateBotsWithoutWavePatch` | método | `Prefix` | private static | D01 §doc |
| `Client/Patches/ZryachiyAggressivenessPatch.cs:16` | `ZryachiyAggressivenessPatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/ZryachiyAggressivenessPatch.cs:22` | `ZryachiyAggressivenessPatch` | método | `PatchPrefix` | private static | D01 §doc |
| `Client/Patches/ZryachiyAggressivenessPatch.cs:56` | `ZryachiyActivatePatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/ZryachiyAggressivenessPatch.cs:62` | `ZryachiyActivatePatch` | método | `PatchPostfix` | private static | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs:19` | `PeerConnectedPausePatch` | campo | `TargetType` | public static readonly | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs:21` | `PeerConnectedPausePatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs:25` | `PeerConnectedPausePatch` | método | `Postfix` | private static | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs:44` | `PeerDisconnectedPausePatch` | campo | `TargetType` | public static readonly | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs:46` | `PeerDisconnectedPausePatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/PeerJoinPausePatches.cs:50` | `PeerDisconnectedPausePatch` | método | `Postfix` | private static | D01 §doc |
| `Client/Patches/DynamicSpawnManagerPatch.cs:14` | `DynamicSpawnManagerPatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/DynamicSpawnManagerPatch.cs:20` | `DynamicSpawnManagerPatch` | método | `PatchPostfix` | private static | D01 §doc |
| `Client/Patches/DynamicSpawnManagerPatch.cs:47` | `DynamicSpawnManagerPatch` | método | `TryInjectImmediate` | private static | D01 §doc |
| `Client/Patches/DynamicSpawnManagerPatch.cs:67` | `DynamicSpawnManagerPatch` | método | `WaitForBotGameAndInjectCoroutine` | private static | D01 §doc |
| `Client/Patches/CorpseDeathPatch.cs:12` | `CorpseDeathPatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/CorpseDeathPatch.cs:18` | `CorpseDeathPatch` | método | `Postfix` | private static | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:18` | `RaidStartPatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:22` | `RaidStartPatch` | método | `Postfix` | private static | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:37` | `GameWorldOnDestroyPatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:41` | `GameWorldOnDestroyPatch` | método | `Prefix` | private static | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:61` | `LocalGameStopPatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:65` | `LocalGameStopPatch` | método | `Prefix` | private static | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:82` | `CoopGameStopPatch` | campo | `TargetType` | public static readonly | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:84` | `CoopGameStopPatch` | método | `GetTargetMethod` | protected override | D01 §doc |
| `Client/Patches/RaidLifecyclePatches.cs:88` | `CoopGameStopPatch` | método | `Prefix` | private static | D01 §doc |
| `Client/Helpers/LoSCache.cs:11` | `CacheEntry` | campo | `Timestamp` | public | D01 §doc |
| `Client/Helpers/LoSCache.cs:12` | `CacheEntry` | campo | `HasLoS` | public | D01 §doc |
| `Client/Helpers/LoSCache.cs:15` | `LoSCache` | campo | `_cache` | private static readonly | D01 §doc |
| `Client/Helpers/LoSCache.cs:16` | `LoSCache` | campo | `CACHE_EXPIRATION_SECONDS` | private const | D01 §doc |
| `Client/Helpers/LoSCache.cs:17` | `LoSCache` | campo | `MAX_LOS_DISTANCE` | public const | D01 §doc |
| `Client/Helpers/LoSCache.cs:18` | `LoSCache` | campo | `MAX_LOS_DISTANCE_SQ` | private const | D01 §doc |
| `Client/Helpers/LoSCache.cs:19` | `LoSCache` | campo | `MAX_CACHE_ENTRIES` | private const | D01 §doc |
| `Client/Helpers/LoSCache.cs:20` | `LoSCache` | campo | `_lastPurgeTime` | private static | D01 §doc |
| `Client/Helpers/LoSCache.cs:22` | `LoSCache` | método | `Clear` | public static | D01 §doc |
| `Client/Helpers/LoSCache.cs:28` | `LoSCache` | método | `TryPurgeStaleEntries` | private static | D01 §doc |
| `Client/Helpers/LoSCache.cs:59` | `LoSCache` | método | `CheckLoSToPlayers` | public static | D01 §doc |
| `Client/Helpers/EliteFollowerMap.cs:18` | `EliteFollowerMap` | campo | `Empty` | private static readonly | D01 §doc |
| `Client/Helpers/EliteFollowerMap.cs:20` | `EliteFollowerMap` | campo | `Map` | private static readonly | D01 §doc |
| `Client/Helpers/EliteFollowerMap.cs:44` | `EliteFollowerMap` | método | `GetFollowers` | public static | D01 §doc |
| `Client/Helpers/SpawnPointHelper.cs:9` | `SpawnPointHelper` | método | `IsSniperRole` | public static | D01 §doc |
| `Client/Helpers/SpawnPointHelper.cs:16` | `SpawnPointHelper` | método | `IsCultistRole` | public static | D01 §doc |
| `Client/Helpers/SpawnPointHelper.cs:25` | `SpawnPointHelper` | método | `IsSniperZone` | public static | D01 §doc |
| `Client/Helpers/SpawnPointHelper.cs:33` | `SpawnPointHelper` | método | `IsSniperSpawnPoint` | public static | D01 §doc |
| `Client/Helpers/SpawnPointHelper.cs:66` | `SpawnPointHelper` | método | `IsCommonPmcRole` | public static | D01 §doc |
| `Client/Helpers/SpawnPointHelper.cs:74` | `SpawnPointHelper` | método | `IsRaiderExclusiveZone` | public static | D01 §doc |
| `Client/Helpers/ZoneCache.cs:15` | `ZoneCache` | campo | `_allZones` | private static readonly | D01 §doc |
| `Client/Helpers/ZoneCache.cs:16` | `ZoneCache` | campo | `_regularZones` | private static readonly | D01 §doc |
| `Client/Helpers/ZoneCache.cs:17` | `ZoneCache` | campo | `_sniperZones` | private static readonly | D01 §doc |
| `Client/Helpers/ZoneCache.cs:18` | `ZoneCache` | campo | `_isInitialized` | private static | D01 §doc |
| `Client/Helpers/ZoneCache.cs:20` | `ZoneCache` | propriedade | `IsInitialized` | public static | D01 §doc |
| `Client/Helpers/ZoneCache.cs:25` | `ZoneCache` | método | `Initialize` | public static | D01 §doc |
| `Client/Helpers/ZoneCache.cs:60` | `ZoneCache` | método | `GetAllZones` | public static | D01 §doc |
| `Client/Helpers/ZoneCache.cs:66` | `ZoneCache` | método | `GetRegularZones` | public static | D01 §doc |
| `Client/Helpers/ZoneCache.cs:72` | `ZoneCache` | método | `GetSniperZones` | public static | D01 §doc |
| `Client/Helpers/ZoneCache.cs:81` | `ZoneCache` | método | `Clear` | public static | D01 §doc |
| `Client/Helpers/FikaHelper.cs:9` | `FikaHelper` | campo | `_reflectionEvaluated` | private static | D01 §doc |
| `Client/Helpers/FikaHelper.cs:10` | `FikaHelper` | campo | `_isClientProp` | private static | D01 §doc |
| `Client/Helpers/FikaHelper.cs:12` | `FikaHelper` | método | `EnsureReflection` | private static | D01 §doc |
| `Client/Helpers/FikaHelper.cs:41` | `FikaHelper` | método | `IsClient` | public static | D01 §doc |
| `Client/Helpers/FikaHelper.cs:66` | `FikaHelper` | método | `IsHostOrSolo` | public static | D01 §doc |
| `Client/Helpers/RaidLifecycle.cs:13` | `RaidLifecycle` | campo | `_raidActive` | private static | D01 §doc |
| `Client/Helpers/RaidLifecycle.cs:16` | `RaidLifecycle` | método | `OnRaidStart` | public static | D01 §doc |
| `Client/Helpers/RaidLifecycle.cs:42` | `RaidLifecycle` | método | `OnRaidEnd` | public static | D01 §doc |
| `Client/Helpers/RaidLifecycle.cs:59` | `RaidLifecycle` | método | `OnWorldDestroyed` | public static | D01 §doc |
| `Client/Helpers/Methods.cs:11` | `Methods` | método | `DisplayMessage` | public static | D01 §doc |
| `Client/Helpers/Methods.cs:20` | `Methods` | método | `RefreshLocationInfo` | public static async | D01 §doc |
| `Client/Helpers/Methods.cs:27` | `Methods` | método | `GetPlayersCoordinatesAndLevel` | public static | D01 §doc |
| `Client/Helpers/Methods.cs:44` | `Methods` | método | `GetRandomZone` | public static | D01 §doc |
