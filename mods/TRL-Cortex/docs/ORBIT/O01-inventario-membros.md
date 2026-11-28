# Inventário — ORBIT 1.2.1 — O01

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/ORBIT/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **19** · Linhas: **2803**
- Tipos: **44**
- Ocorrências de patch (atributos + alvos): **16**
- Chamadas BigBrain: **2** · Entradas de configuração (`.Bind`): **70**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Orbit/Plugin.cs` | 733 | Plugi| O01 | O01 §doc |
| `Orbit/Log.cs` | 115 | OrbitLogLevel, Log, DebugMessageHandle| O01 | O01 §doc |
| `Orbit/Properties/AssemblyInfo.cs` | 17 | | O01 | O01 §doc |
| `Orbit/Config/ConfigBundle.cs` | 40 | ConfigBundle<T| O01 | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs` | 27 | ConfigurationManagerAttribute| O01 | O01 §doc |
| `Orbit/Config/Primitives.cs` | 36 | Rang| O01 | O01 §doc |
| `Orbit/Config/WaypointConfig.cs` | 193 | WaypointConfig, MapGeometry, MapZone, Convergence, BuiltinZone, CustomZone, Default| O01 | O01 §doc |
| `Orbit/Core/OrbitManager.cs` | 222 | OrbitManage| O01 | O01 §doc |
| `Orbit/Core/Registries.cs` | 246 | BotRoster, SquadRegistr| O01 | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs` | 189 | DefinitionRegistry<T>, BaseTaskManager<TEntity>, ActionManager, StrategyManage| O01 | O01 §doc |
| `Orbit/Interop/BsgBrain.cs` | 58 | BsgBrai| O01 | O01 §doc |
| `Orbit/Interop/InterpolatedStringHandlerAttribute.cs` | 8 | InterpolatedStringHandlerAttribut| O01 | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs` | 266 | OrbitTelemetry, OrbitBotObjective, OrbitFieldSnapshot, OrbitFieldCell, OrbitFieldZone, OrbitSquadMainObjectives, OrbitMainObjectiv| O01 | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs` | 276 | IdleAction, OrbitBrainLaye| O01 | O01 §doc |
| `Orbit/UI/VersionLabelPatch.cs` | 37 | VersionLabelPatc| O01 | O01 §doc |
| `Orbit/Patches/Lifecycle.cs` | 105 | OrbitInitPatch, OrbitTickPatch, OrbitDisposePatc| O01 | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs` | 67 | BypassGate, AssaultEnemyFarBypassPatch, ExfilLayerBypassPatch, PtrlBirdEyeBypassPatc| O01 | O01 §doc |
| `Orbit/Patches/RescueInterceptPatch.cs` | 94 | RescueInterceptPatc| O01 | O01 §doc |
| `Orbit/Tasks/Task.cs` | 74 | TaskAssignment, BaseTask, Task<T| O01 | O01 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Orbit/Plugin.cs:36` | class | `Plugin` | public | BaseUnityPlugin | O01 §doc |
| `Orbit/Log.cs:9` | enum | `OrbitLogLevel` | public |  | O01 §doc |
| `Orbit/Log.cs:23` | class | `Log` | public static |  | O01 §doc |
| `Orbit/Log.cs:89` | struct | `DebugMessageHandler` | public |  | O01 §doc |
| `Orbit/Config/ConfigBundle.cs:13` | class | `ConfigBundle<T>` | public |  | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:9` | class | `ConfigurationManagerAttributes` | internal sealed |  | O01 §doc |
| `Orbit/Config/Primitives.cs:12` | struct | `Range` | public |  | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:13` | class | `WaypointConfig` | public |  | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:29` | class | `MapGeometry` | public |  | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:36` | class | `MapZone` | public |  | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:51` | class | `Convergence` | public |  | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:71` | class | `BuiltinZone` | public |  | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:80` | class | `CustomZone` | public |  | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:88` | class | `Defaults` | private static |  | O01 §doc |
| `Orbit/Core/OrbitManager.cs:23` | class | `OrbitManager` | public |  | O01 §doc |
| `Orbit/Core/Registries.cs:23` | class | `BotRoster` | public |  | O01 §doc |
| `Orbit/Core/Registries.cs:79` | class | `SquadRegistry` | public |  | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:22` | class | `DefinitionRegistry<T>` | public |  | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:44` | class | `BaseTaskManager<TEntity>` | public |  | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:114` | class | `ActionManager` | public | BaseTaskManager<Agent>(tasks) | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:153` | class | `StrategyManager` | public | BaseTaskManager<Squad>(tasks) | O01 §doc |
| `Orbit/Interop/BsgBrain.cs:9` | enum | `BsgBrain` | public |  | O01 §doc |
| `Orbit/Interop/InterpolatedStringHandlerAttribute.cs:6` | class | `InterpolatedStringHandlerAttribute` | internal sealed | Attribute | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:14` | class | `OrbitTelemetry` | public static |  | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:202` | class | `OrbitBotObjective` | public |  | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:214` | class | `OrbitFieldSnapshot` | public |  | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:225` | class | `OrbitFieldCell` | public |  | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:233` | class | `OrbitFieldZone` | public |  | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:242` | class | `OrbitSquadMainObjectives` | public |  | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:249` | class | `OrbitMainObjective` | public |  | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:19` | class | `IdleAction` | internal | CustomLogic(botOwner) | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:33` | class | `OrbitBrainLayer` | public | CustomLayer | O01 §doc |
| `Orbit/UI/VersionLabelPatch.cs:20` | class | `VersionLabelPatch` | public | ModulePatch | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:15` | class | `OrbitInitPatch` | public | ModulePatch | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:43` | class | `OrbitTickPatch` | public | ModulePatch | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:72` | class | `OrbitDisposePatch` | public | ModulePatch | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:9` | class | `BypassGate` | internal static |  | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:19` | class | `AssaultEnemyFarBypassPatch` | public | ModulePatch | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:36` | class | `ExfilLayerBypassPatch` | public | ModulePatch | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:53` | class | `PtrlBirdEyeBypassPatch` | public | ModulePatch | O01 §doc |
| `Orbit/Patches/RescueInterceptPatch.cs:24` | class | `RescueInterceptPatch` | public | ModulePatch | O01 §doc |
| `Orbit/Tasks/Task.cs:11` | struct | `TaskAssignment` | public readonly |  | O01 §doc |
| `Orbit/Tasks/Task.cs:21` | class | `BaseTask` | public abstract |  | O01 §doc |
| `Orbit/Tasks/Task.cs:35` | class | `Task<T>` | public abstract | BaseTask(hysteresis) | O01 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Orbit/UI/VersionLabelPatch.cs:26` | `VersionLabelPatch` | alvo | `AccessTools.Method(typeof(PreloaderUI), nameof(PreloaderUI.method_6))` | O01 §doc |
| `Orbit/UI/VersionLabelPatch.cs:29` | `VersionLabelPatch` | atributo | `[PatchPrefix]` | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:19` | `OrbitInitPatch` | alvo | `typeof(BotsController).GetMethod(nameof(BotsController.Init))` | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:22` | `OrbitInitPatch` | atributo | `[PatchPostfix]` | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:47` | `OrbitTickPatch` | alvo | `typeof(AICoreControllerClass).GetMethod(nameof(AICoreControllerClass.Update))` | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:50` | `OrbitTickPatch` | atributo | `[PatchPostfix]` | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:76` | `OrbitDisposePatch` | alvo | `typeof(GameWorld).GetMethod(nameof(GameWorld.Dispose))` | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:79` | `OrbitDisposePatch` | atributo | `[PatchPostfix]` | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:23` | `AssaultEnemyFarBypassPatch` | alvo | `AccessTools.Method(typeof(GClass45), nameof(GClass45.ShallUseNow))` | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:26` | `AssaultEnemyFarBypassPatch` | atributo | `[PatchPrefix]` | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:40` | `ExfilLayerBypassPatch` | alvo | `AccessTools.Method(typeof(GClass75), nameof(GClass75.ShallUseNow))` | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:43` | `ExfilLayerBypassPatch` | atributo | `[PatchPrefix]` | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:57` | `PtrlBirdEyeBypassPatch` | alvo | `AccessTools.Method(typeof(GClass79), nameof(GClass79.ShallUseNow))` | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:60` | `PtrlBirdEyeBypassPatch` | atributo | `[PatchPrefix]` | O01 §doc |
| `Orbit/Patches/RescueInterceptPatch.cs:32` | `RescueInterceptPatch` | alvo | `typeof(BotMover).GetMethod(nameof(BotMover.method_10))` | O01 §doc |
| `Orbit/Patches/RescueInterceptPatch.cs:35` | `RescueInterceptPatch` | atributo | `[PatchPrefix]` | O01 §doc |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Orbit/Plugin.cs:315` | `Plugin` | `BrainManager.RemoveLayer("LootPatrol", new List<string>(brains));` | O01 §doc |
| `Orbit/Plugin.cs:323` | `Plugin` | `BrainManager.AddCustomLayer(typeof(OrbitBrainLayer), brains, 19);` | O01 §doc |

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Orbit/Plugin.cs:407` | `Plugin` | `SquadRally = Config.Bind(essentials, "Squad rally", true, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:410` | `Plugin` | `QuietLogging = Config.Bind(essentials, "Quiet logging", true, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:413` | `Plugin` | `LogLevels = Config.Bind(essentials, "Log levels", OrbitLogLevel.Info \| OrbitLogLevel.Warning \| OrbitLogLevel.Error, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:416` | `Plugin` | `PerfLogging = Config.Bind(essentials, "Performance logging", false, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:423` | `Plugin` | `VanillaScavs = Config.Bind(general, "Vanilla scavs (RESTART)", false, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:426` | `Plugin` | `VanillaGoons = Config.Bind(general, "Vanilla goons (RESTART)", false, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:429` | `Plugin` | `VanillaCultists = Config.Bind(general, "Vanilla cultists (RESTART)", false, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:432` | `Plugin` | `VanillaRaiders = Config.Bind(general, "Vanilla raiders (RESTART)", true, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:435` | `Plugin` | `RoamingScavs = Config.Bind(general, "Roaming Scavs", false, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:438` | `Plugin` | `RoamingGoons = Config.Bind(general, "Roaming Goons", true, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:441` | `Plugin` | `VanillaBloodhounds = Config.Bind(general, "Vanilla bloodhounds (RESTART)", false, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:444` | `Plugin` | `RoamingBloodhounds = Config.Bind(general, "Roaming Bloodhounds", true, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:449` | `Plugin` | `MainObjectivesEnabledForPlayerScav = Config.Bind(playerScav, "Enabled (goal system)", true, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:452` | `Plugin` | `MainObjectivesCountMinPlayerScav = Config.Bind(playerScav, "Main count min", 1, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:455` | `Plugin` | `MainObjectivesCountMaxPlayerScav = Config.Bind(playerScav, "Main count max", 5, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:458` | `Plugin` | `MainObjectivesPlayerScavQuestWeight = Config.Bind(playerScav, "Main mix — Quest %", 0.10f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:461` | `Plugin` | `MainObjectivesPlayerScavKillsWeight = Config.Bind(playerScav, "Main mix — Kills %", 0.30f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:464` | `Plugin` | `MainObjectivesPlayerScavLootValueWeight = Config.Bind(playerScav, "Main mix — LootValue %", 0.60f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:467` | `Plugin` | `TimeExtractWindowPlayerScav = Config.Bind(playerScav, "Time extract window (%)", new Vector2(10f, 30f), new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:476` | `Plugin` | `ObjectiveGuardDuration = Config.Bind(poiGuard, "Base guard duration (s, min..max)", new Vector2(60f, 180f), new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:479` | `Plugin` | `ObjectiveAdjustedGuardDuration = Config.Bind(poiGuard, "Synthetic POI guard duration (s, min..max)", new Vector2(3.5f, 6.5f), new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:482` | `Plugin` | `ObjectiveGuardDurationCut = Config.Bind(poiGuard, "Loot/Quest guard duration cut (×, min..max)", new Vector2(0.2f, 0.5f), new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:487` | `Plugin` | `AdvectionZoneRadiusScale = Config.Bind(zones, "Zone radius scale", 1f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:492` | `Plugin` | `AdvectionZoneForceScale = Config.Bind(zones, "Zone force scale", 1f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:497` | `Plugin` | `AdvectionZoneRadiusDecayScale = Config.Bind(zones, "Zone falloff scale", 1f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:502` | `Plugin` | `ConvergenceEnabled = Config.Bind(essentials, "Player convergence", false, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:507` | `Plugin` | `ConvergenceRadiusScale = Config.Bind(zones, "Convergence radius scale", 1f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:512` | `Plugin` | `ConvergenceForceScale = Config.Bind(zones, "Convergence force scale", 1f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:521` | `Plugin` | `MainObjectivesEnabled = Config.Bind(mainSetup, "Enabled", true, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:524` | `Plugin` | `MainObjectivesEnabledForPmc = Config.Bind(mainSetup, "Enabled for PMC", true, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:527` | `Plugin` | `MainObjectivesExtractOnAllCompleted = Config.Bind(mainTune, "Extract when all mains done", true, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:530` | `Plugin` | `MainObjectivesAttractionMagnitude = Config.Bind(mainTune, "Main pull strength", 4.0f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:533` | `Plugin` | `MainObjectivesKillsRoamForceMagnitude = Config.Bind(mainTune, "Kills roam pull strength", 3.0f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:536` | `Plugin` | `MainObjectivesLootValueTimeoutSeconds = Config.Bind(mainTune, "LootValue timeout (s)", 300f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:539` | `Plugin` | `MainObjectivesCombatCallerGraceSeconds = Config.Bind(mainTune, "Combat caller grace (s)", 5f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:542` | `Plugin` | `MainObjectivesRoamSplinterRadius = Config.Bind(mainTune, "Roam splinter radius (m)", 50f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:545` | `Plugin` | `SameFloorLootYTolerance = Config.Bind(mainTune, "Same-floor sweep tolerance (m)", 2.5f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:548` | `Plugin` | `CrossFloorSplinterChance = Config.Bind(mainTune, "Cross-floor splinter chance", 0.1f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:551` | `Plugin` | `TimeExtractWindowPmc = Config.Bind(mainTune, "Time extract window — PMC (%)", new Vector2(10f, 30f), new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:554` | `Plugin` | `PmcLootCellCooldownSeconds = Config.Bind(mainTune, "PMC loot cell cooldown (s)", 600f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:557` | `Plugin` | `SyntheticVisitCooldownSeconds = Config.Bind(mainTune, "Synthetic POI cooldown (s)", 180f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:560` | `Plugin` | `OpportunisticCorpseScanIntervalSeconds = Config.Bind(mainTune, "Opportunistic corpse scan (s)", 2.5f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:565` | `Plugin` | `HijackUntar = Config.Bind(takeover, "Take over UNTAR bots", false, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:568` | `Plugin` | `HijackRuaf = Config.Bind(takeover, "Take over RUAF bots", false, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:571` | `Plugin` | `HijackBlackDivision = Config.Bind(takeover, "Take over Black Division bots", false, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:574` | `Plugin` | `HijackIsb = Config.Bind(takeover, "Take over ISB bots", true, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:577` | `Plugin` | `HijackCombineSoldiers = Config.Bind(takeover, "Take over Combine Soldiers bots", false, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:589` | `Plugin` | `DegradedTickrateEnabled = Config.Bind("01. Essentials", "Degraded tickrate for off-screen squads", false, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:592` | `Plugin` | `DegradedTickrateNearDistance = Config.Bind(perf, "Full-rate distance (m)", 200f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:595` | `Plugin` | `DegradedTickrateFarIntervalSeconds = Config.Bind(perf, "Far decision interval (s)", 6f, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:609` | `Plugin` | `SainPersonalityEnabled = Config.Bind(gen, "Enable SAIN personality", true, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:612` | `Plugin` | `SainArchetypeTimmyBrains = Config.Bind(gen, "Brain names → Timmy (RESTART)", "Timmy", new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:615` | `Plugin` | `SainArchetypeCautiousBrains = Config.Bind(gen, "Brain names → Cautious (RESTART)", "Rat, Coward, SnappingTurtle", new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:618` | `Plugin` | `SainArchetypeAverageBrains = Config.Bind(gen, "Brain names → Average (RESTART)", "Normal", new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:621` | `Plugin` | `SainArchetypeAggressiveBrains = Config.Bind(gen, "Brain names → Aggressive (RESTART)", "Wreckless, Chad", new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:624` | `Plugin` | `SainArchetypeVeryAggressiveBrains = Config.Bind(gen, "Brain names → Very aggressive (RESTART)", "GigaChad", new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:627` | `Plugin` | `SainTimmyExtrasEnabled = Config.Bind(gen, "Timmy: erratic extras", true, new ConfigDescription(` | O01 §doc |
| `Orbit/Plugin.cs:708` | `Plugin` | `outQ(Config.Bind(section, "Main mix — Quest %",     mixQ, new ConfigDescription("Share of Quest mains for this archetype (auto-normalized against Kills + LootVa` | O01 §doc |
| `Orbit/Plugin.cs:709` | `Plugin` | `outK(Config.Bind(section, "Main mix — Kills %",     mixK, new ConfigDescription("Share of Kills mains for this archetype.", new AcceptableValueRange<float>(0f, ` | O01 §doc |
| `Orbit/Plugin.cs:710` | `Plugin` | `outL(Config.Bind(section, "Main mix — LootValue %", mixL, new ConfigDescription("Share of LootValue mains for this archetype.", new AcceptableValueRange<float>(` | O01 §doc |
| `Orbit/Plugin.cs:711` | `Plugin` | `outMainCount(Config.Bind(section, "Main count (min, max)", mainCount, new ConfigDescription("Number of mains rolled per squad, uniform in [min..max].", null, ne` | O01 §doc |
| `Orbit/Plugin.cs:712` | `Plugin` | `outExtract(Config.Bind(section, "Extract loot threshold (₽, min..max)", extract, new ConfigDescription("Rouble value that flips ExtractRequested. Rolled once pe` | O01 §doc |
| `Orbit/Plugin.cs:713` | `Plugin` | `outCoverage(Config.Bind(section, "Loot coverage % (min..max)", coverage, new ConfigDescription("Per-POI pick probability (LootValue cell + scavenge sweep). 1.0 ` | O01 §doc |
| `Orbit/Plugin.cs:714` | `Plugin` | `outSprint(Config.Bind(section, "Sprint propensity (0..1)", sprint, new ConfigDescription("0 = never sprint, 1 = always.", null, new ConfigurationManagerAttribut` | O01 §doc |
| `Orbit/Plugin.cs:715` | `Plugin` | `outLockedDoor(Config.Bind(section, "Locked door unlock %", lockedDoor, new ConfigDescription("Probability of force-unlocking a locked door for an intermediate P` | O01 §doc |
| `Orbit/Plugin.cs:716` | `Plugin` | `outMiniLoot(Config.Bind(section, "Mini-loot threshold (₽)", miniLoot, new ConfigDescription("Minimum item value the bot bothers picking up.", null, new Configur` | O01 §doc |
| `Orbit/Plugin.cs:717` | `Plugin` | `outSweep(Config.Bind(section, "Scavenge sweep radius (m)", sweep, new ConfigDescription("After a loot, chain to the nearest LooseLoot/Corpse within this radius.` | O01 §doc |
| `Orbit/Plugin.cs:718` | `Plugin` | `outSplinter(Config.Bind(section, "Follower splinter radius (m)", splinter, new ConfigDescription("Non-leader members spread to splinter POIs within this radius ` | O01 §doc |
| `Orbit/Plugin.cs:719` | `Plugin` | `outKillsRoam(Config.Bind(section, "Kills roam duration (s, min..max)", killsRoam, new ConfigDescription("Time the squad spends roaming the Kills anchor before c` | O01 §doc |
| `Orbit/Plugin.cs:720` | `Plugin` | `outTopLoot(Config.Bind(section, "Top loot cells max", topLoot, new ConfigDescription("LootValue rolls are restricted to the top-N richest cells. Smaller = more ` | O01 §doc |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `Orbit/Plugin.cs:31` | `[BepInPlugin(PluginGuid, PluginName, OrbitVersion)]` | O01 §doc |
| `Orbit/Plugin.cs:32` | `[BepInDependency("xyz.drakia.bigbrain")]` | O01 §doc |
| `Orbit/Plugin.cs:33` | `[BepInDependency("xyz.drakia.waypoints")]` | O01 §doc |
| `Orbit/Plugin.cs:34` | `[BepInDependency("me.sol.sain")]` | O01 §doc |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `Orbit/Plugin.cs:38` | `Plugin` | campo | `PluginGuid` | public const | O01 §doc |
| `Orbit/Plugin.cs:39` | `Plugin` | campo | `PluginName` | public const | O01 §doc |
| `Orbit/Plugin.cs:40` | `Plugin` | campo | `OrbitVersion` | public const | O01 §doc |
| `Orbit/Plugin.cs:42` | `Plugin` | campo | `LogSource` | public static | O01 §doc |
| `Orbit/Plugin.cs:49` | `Plugin` | campo | `RoamingScavs` | public static | O01 §doc |
| `Orbit/Plugin.cs:50` | `Plugin` | campo | `RoamingGoons` | public static | O01 §doc |
| `Orbit/Plugin.cs:51` | `Plugin` | campo | `VanillaScavs` | public static | O01 §doc |
| `Orbit/Plugin.cs:52` | `Plugin` | campo | `VanillaGoons` | public static | O01 §doc |
| `Orbit/Plugin.cs:53` | `Plugin` | campo | `VanillaCultists` | public static | O01 §doc |
| `Orbit/Plugin.cs:54` | `Plugin` | campo | `VanillaRaiders` | public static | O01 §doc |
| `Orbit/Plugin.cs:55` | `Plugin` | campo | `VanillaBloodhounds` | public static | O01 §doc |
| `Orbit/Plugin.cs:56` | `Plugin` | campo | `RoamingBloodhounds` | public static | O01 §doc |
| `Orbit/Plugin.cs:57` | `Plugin` | campo | `SquadRally` | public static | O01 §doc |
| `Orbit/Plugin.cs:58` | `Plugin` | campo | `QuietLogging` | public static | O01 §doc |
| `Orbit/Plugin.cs:59` | `Plugin` | campo | `LogLevels` | public static | O01 §doc |
| `Orbit/Plugin.cs:60` | `Plugin` | campo | `PerfLogging` | public static | O01 §doc |
| `Orbit/Plugin.cs:61` | `Plugin` | campo | `DegradedTickrateEnabled` | public static | O01 §doc |
| `Orbit/Plugin.cs:62` | `Plugin` | campo | `DegradedTickrateNearDistance` | public static | O01 §doc |
| `Orbit/Plugin.cs:63` | `Plugin` | campo | `DegradedTickrateFarIntervalSeconds` | public static | O01 §doc |
| `Orbit/Plugin.cs:66` | `Plugin` | campo | `ObjectiveGuardDuration` | public static | O01 §doc |
| `Orbit/Plugin.cs:67` | `Plugin` | campo | `ObjectiveAdjustedGuardDuration` | public static | O01 §doc |
| `Orbit/Plugin.cs:68` | `Plugin` | campo | `ObjectiveGuardDurationCut` | public static | O01 §doc |
| `Orbit/Plugin.cs:71` | `Plugin` | campo | `AdvectionZoneRadiusScale` | public static | O01 §doc |
| `Orbit/Plugin.cs:72` | `Plugin` | campo | `AdvectionZoneForceScale` | public static | O01 §doc |
| `Orbit/Plugin.cs:73` | `Plugin` | campo | `AdvectionZoneRadiusDecayScale` | public static | O01 §doc |
| `Orbit/Plugin.cs:74` | `Plugin` | campo | `ConvergenceEnabled` | public static | O01 §doc |
| `Orbit/Plugin.cs:75` | `Plugin` | campo | `ConvergenceRadiusScale` | public static | O01 §doc |
| `Orbit/Plugin.cs:76` | `Plugin` | campo | `ConvergenceForceScale` | public static | O01 §doc |
| `Orbit/Plugin.cs:79` | `Plugin` | campo | `MainObjectivesEnabledForPlayerScav` | public static | O01 §doc |
| `Orbit/Plugin.cs:80` | `Plugin` | campo | `MainObjectivesCountMinPlayerScav` | public static | O01 §doc |
| `Orbit/Plugin.cs:81` | `Plugin` | campo | `MainObjectivesCountMaxPlayerScav` | public static | O01 §doc |
| `Orbit/Plugin.cs:82` | `Plugin` | campo | `MainObjectivesPlayerScavQuestWeight` | public static | O01 §doc |
| `Orbit/Plugin.cs:83` | `Plugin` | campo | `MainObjectivesPlayerScavKillsWeight` | public static | O01 §doc |
| `Orbit/Plugin.cs:84` | `Plugin` | campo | `MainObjectivesPlayerScavLootValueWeight` | public static | O01 §doc |
| `Orbit/Plugin.cs:85` | `Plugin` | campo | `TimeExtractWindowPlayerScav` | public static | O01 §doc |
| `Orbit/Plugin.cs:89` | `Plugin` | campo | `MainObjectivesEnabled` | public static | O01 §doc |
| `Orbit/Plugin.cs:90` | `Plugin` | campo | `MainObjectivesEnabledForPmc` | public static | O01 §doc |
| `Orbit/Plugin.cs:91` | `Plugin` | campo | `MainObjectivesExtractOnAllCompleted` | public static | O01 §doc |
| `Orbit/Plugin.cs:92` | `Plugin` | campo | `MainObjectivesAttractionMagnitude` | public static | O01 §doc |
| `Orbit/Plugin.cs:93` | `Plugin` | campo | `MainObjectivesKillsRoamForceMagnitude` | public static | O01 §doc |
| `Orbit/Plugin.cs:94` | `Plugin` | campo | `MainObjectivesLootValueTimeoutSeconds` | public static | O01 §doc |
| `Orbit/Plugin.cs:95` | `Plugin` | campo | `MainObjectivesCombatCallerGraceSeconds` | public static | O01 §doc |
| `Orbit/Plugin.cs:96` | `Plugin` | campo | `MainObjectivesRoamSplinterRadius` | public static | O01 §doc |
| `Orbit/Plugin.cs:97` | `Plugin` | campo | `TimeExtractWindowPmc` | public static | O01 §doc |
| `Orbit/Plugin.cs:98` | `Plugin` | campo | `PmcLootCellCooldownSeconds` | public static | O01 §doc |
| `Orbit/Plugin.cs:99` | `Plugin` | campo | `SyntheticVisitCooldownSeconds` | public static | O01 §doc |
| `Orbit/Plugin.cs:100` | `Plugin` | campo | `OpportunisticCorpseScanIntervalSeconds` | public static | O01 §doc |
| `Orbit/Plugin.cs:101` | `Plugin` | campo | `SameFloorLootYTolerance` | public static | O01 §doc |
| `Orbit/Plugin.cs:102` | `Plugin` | campo | `CrossFloorSplinterChance` | public static | O01 §doc |
| `Orbit/Plugin.cs:105` | `Plugin` | campo | `HijackUntar` | public static | O01 §doc |
| `Orbit/Plugin.cs:106` | `Plugin` | campo | `HijackRuaf` | public static | O01 §doc |
| `Orbit/Plugin.cs:107` | `Plugin` | campo | `HijackBlackDivision` | public static | O01 §doc |
| `Orbit/Plugin.cs:108` | `Plugin` | campo | `HijackIsb` | public static | O01 §doc |
| `Orbit/Plugin.cs:109` | `Plugin` | campo | `HijackCombineSoldiers` | public static | O01 §doc |
| `Orbit/Plugin.cs:112` | `Plugin` | campo | `SainPersonalityEnabled` | public static | O01 §doc |
| `Orbit/Plugin.cs:113` | `Plugin` | campo | `SainArchetypeTimmyBrains` | public static | O01 §doc |
| `Orbit/Plugin.cs:114` | `Plugin` | campo | `SainArchetypeCautiousBrains` | public static | O01 §doc |
| `Orbit/Plugin.cs:115` | `Plugin` | campo | `SainArchetypeAverageBrains` | public static | O01 §doc |
| `Orbit/Plugin.cs:116` | `Plugin` | campo | `SainArchetypeAggressiveBrains` | public static | O01 §doc |
| `Orbit/Plugin.cs:117` | `Plugin` | campo | `SainArchetypeVeryAggressiveBrains` | public static | O01 §doc |
| `Orbit/Plugin.cs:118` | `Plugin` | campo | `SainTimmyExtrasEnabled` | public static | O01 §doc |
| `Orbit/Plugin.cs:121` | `Plugin` | campo | `SainTimmyMainMixQ` | public static | O01 §doc |
| `Orbit/Plugin.cs:122` | `Plugin` | campo | `SainTimmyMainMixK` | public static | O01 §doc |
| `Orbit/Plugin.cs:123` | `Plugin` | campo | `SainTimmyMainMixL` | public static | O01 §doc |
| `Orbit/Plugin.cs:124` | `Plugin` | campo | `SainTimmyMainCount` | public static | O01 §doc |
| `Orbit/Plugin.cs:125` | `Plugin` | campo | `SainTimmyExtractThreshold` | public static | O01 §doc |
| `Orbit/Plugin.cs:126` | `Plugin` | campo | `SainTimmyLootCoverage` | public static | O01 §doc |
| `Orbit/Plugin.cs:127` | `Plugin` | campo | `SainTimmySprintPropensity` | public static | O01 §doc |
| `Orbit/Plugin.cs:128` | `Plugin` | campo | `SainTimmyLockedDoorProba` | public static | O01 §doc |
| `Orbit/Plugin.cs:129` | `Plugin` | campo | `SainTimmyMiniLootThreshold` | public static | O01 §doc |
| `Orbit/Plugin.cs:130` | `Plugin` | campo | `SainTimmyScavengeSweepRadius` | public static | O01 §doc |
| `Orbit/Plugin.cs:131` | `Plugin` | campo | `SainTimmySplinterSearchRadius` | public static | O01 §doc |
| `Orbit/Plugin.cs:132` | `Plugin` | campo | `SainTimmyKillsRoamDuration` | public static | O01 §doc |
| `Orbit/Plugin.cs:133` | `Plugin` | campo | `SainTimmyTopLootCellsMax` | public static | O01 §doc |
| `Orbit/Plugin.cs:136` | `Plugin` | campo | `SainCautiousMainMixQ` | public static | O01 §doc |
| `Orbit/Plugin.cs:137` | `Plugin` | campo | `SainCautiousMainMixK` | public static | O01 §doc |
| `Orbit/Plugin.cs:138` | `Plugin` | campo | `SainCautiousMainMixL` | public static | O01 §doc |
| `Orbit/Plugin.cs:139` | `Plugin` | campo | `SainCautiousMainCount` | public static | O01 §doc |
| `Orbit/Plugin.cs:140` | `Plugin` | campo | `SainCautiousExtractThreshold` | public static | O01 §doc |
| `Orbit/Plugin.cs:141` | `Plugin` | campo | `SainCautiousLootCoverage` | public static | O01 §doc |
| `Orbit/Plugin.cs:142` | `Plugin` | campo | `SainCautiousSprintPropensity` | public static | O01 §doc |
| `Orbit/Plugin.cs:143` | `Plugin` | campo | `SainCautiousLockedDoorProba` | public static | O01 §doc |
| `Orbit/Plugin.cs:144` | `Plugin` | campo | `SainCautiousMiniLootThreshold` | public static | O01 §doc |
| `Orbit/Plugin.cs:145` | `Plugin` | campo | `SainCautiousScavengeSweepRadius` | public static | O01 §doc |
| `Orbit/Plugin.cs:146` | `Plugin` | campo | `SainCautiousSplinterSearchRadius` | public static | O01 §doc |
| `Orbit/Plugin.cs:147` | `Plugin` | campo | `SainCautiousKillsRoamDuration` | public static | O01 §doc |
| `Orbit/Plugin.cs:148` | `Plugin` | campo | `SainCautiousTopLootCellsMax` | public static | O01 §doc |
| `Orbit/Plugin.cs:151` | `Plugin` | campo | `SainAverageMainMixQ` | public static | O01 §doc |
| `Orbit/Plugin.cs:152` | `Plugin` | campo | `SainAverageMainMixK` | public static | O01 §doc |
| `Orbit/Plugin.cs:153` | `Plugin` | campo | `SainAverageMainMixL` | public static | O01 §doc |
| `Orbit/Plugin.cs:154` | `Plugin` | campo | `SainAverageMainCount` | public static | O01 §doc |
| `Orbit/Plugin.cs:155` | `Plugin` | campo | `SainAverageExtractThreshold` | public static | O01 §doc |
| `Orbit/Plugin.cs:156` | `Plugin` | campo | `SainAverageLootCoverage` | public static | O01 §doc |
| `Orbit/Plugin.cs:157` | `Plugin` | campo | `SainAverageSprintPropensity` | public static | O01 §doc |
| `Orbit/Plugin.cs:158` | `Plugin` | campo | `SainAverageLockedDoorProba` | public static | O01 §doc |
| `Orbit/Plugin.cs:159` | `Plugin` | campo | `SainAverageMiniLootThreshold` | public static | O01 §doc |
| `Orbit/Plugin.cs:160` | `Plugin` | campo | `SainAverageScavengeSweepRadius` | public static | O01 §doc |
| `Orbit/Plugin.cs:161` | `Plugin` | campo | `SainAverageSplinterSearchRadius` | public static | O01 §doc |
| `Orbit/Plugin.cs:162` | `Plugin` | campo | `SainAverageKillsRoamDuration` | public static | O01 §doc |
| `Orbit/Plugin.cs:163` | `Plugin` | campo | `SainAverageTopLootCellsMax` | public static | O01 §doc |
| `Orbit/Plugin.cs:166` | `Plugin` | campo | `SainAggressiveMainMixQ` | public static | O01 §doc |
| `Orbit/Plugin.cs:167` | `Plugin` | campo | `SainAggressiveMainMixK` | public static | O01 §doc |
| `Orbit/Plugin.cs:168` | `Plugin` | campo | `SainAggressiveMainMixL` | public static | O01 §doc |
| `Orbit/Plugin.cs:169` | `Plugin` | campo | `SainAggressiveMainCount` | public static | O01 §doc |
| `Orbit/Plugin.cs:170` | `Plugin` | campo | `SainAggressiveExtractThreshold` | public static | O01 §doc |
| `Orbit/Plugin.cs:171` | `Plugin` | campo | `SainAggressiveLootCoverage` | public static | O01 §doc |
| `Orbit/Plugin.cs:172` | `Plugin` | campo | `SainAggressiveSprintPropensity` | public static | O01 §doc |
| `Orbit/Plugin.cs:173` | `Plugin` | campo | `SainAggressiveLockedDoorProba` | public static | O01 §doc |
| `Orbit/Plugin.cs:174` | `Plugin` | campo | `SainAggressiveMiniLootThreshold` | public static | O01 §doc |
| `Orbit/Plugin.cs:175` | `Plugin` | campo | `SainAggressiveScavengeSweepRadius` | public static | O01 §doc |
| `Orbit/Plugin.cs:176` | `Plugin` | campo | `SainAggressiveSplinterSearchRadius` | public static | O01 §doc |
| `Orbit/Plugin.cs:177` | `Plugin` | campo | `SainAggressiveKillsRoamDuration` | public static | O01 §doc |
| `Orbit/Plugin.cs:178` | `Plugin` | campo | `SainAggressiveTopLootCellsMax` | public static | O01 §doc |
| `Orbit/Plugin.cs:181` | `Plugin` | campo | `SainVeryAggressiveMainMixQ` | public static | O01 §doc |
| `Orbit/Plugin.cs:182` | `Plugin` | campo | `SainVeryAggressiveMainMixK` | public static | O01 §doc |
| `Orbit/Plugin.cs:183` | `Plugin` | campo | `SainVeryAggressiveMainMixL` | public static | O01 §doc |
| `Orbit/Plugin.cs:184` | `Plugin` | campo | `SainVeryAggressiveMainCount` | public static | O01 §doc |
| `Orbit/Plugin.cs:185` | `Plugin` | campo | `SainVeryAggressiveExtractThreshold` | public static | O01 §doc |
| `Orbit/Plugin.cs:186` | `Plugin` | campo | `SainVeryAggressiveLootCoverage` | public static | O01 §doc |
| `Orbit/Plugin.cs:187` | `Plugin` | campo | `SainVeryAggressiveSprintPropensity` | public static | O01 §doc |
| `Orbit/Plugin.cs:188` | `Plugin` | campo | `SainVeryAggressiveLockedDoorProba` | public static | O01 §doc |
| `Orbit/Plugin.cs:189` | `Plugin` | campo | `SainVeryAggressiveMiniLootThreshold` | public static | O01 §doc |
| `Orbit/Plugin.cs:190` | `Plugin` | campo | `SainVeryAggressiveScavengeSweepRadius` | public static | O01 §doc |
| `Orbit/Plugin.cs:191` | `Plugin` | campo | `SainVeryAggressiveSplinterSearchRadius` | public static | O01 §doc |
| `Orbit/Plugin.cs:192` | `Plugin` | campo | `SainVeryAggressiveKillsRoamDuration` | public static | O01 §doc |
| `Orbit/Plugin.cs:193` | `Plugin` | campo | `SainVeryAggressiveTopLootCellsMax` | public static | O01 §doc |
| `Orbit/Plugin.cs:196` | `Plugin` | campo | `UntarPluginGuid` | private const | O01 §doc |
| `Orbit/Plugin.cs:197` | `Plugin` | campo | `RuafPluginGuid` | private const | O01 §doc |
| `Orbit/Plugin.cs:198` | `Plugin` | campo | `BlackDivPluginGuid` | private const | O01 §doc |
| `Orbit/Plugin.cs:203` | `Plugin` | campo | `IsbPluginGuid` | private const | O01 §doc |
| `Orbit/Plugin.cs:204` | `Plugin` | campo | `CombineSoldiersPluginGuid` | private const | O01 §doc |
| `Orbit/Plugin.cs:206` | `Plugin` | método | `Awake` | private | O01 §doc |
| `Orbit/Plugin.cs:218` | `Plugin` | método | `DelayedLoad` | private | O01 §doc |
| `Orbit/Plugin.cs:328` | `Plugin` | método | `WaitForHandbook` | private | O01 §doc |
| `Orbit/Plugin.cs:354` | `Plugin` | método | `ApplyFactionTakeoverToggle` | private static | O01 §doc |
| `Orbit/Plugin.cs:383` | `Plugin` | método | `EnableSafe` | private static | O01 §doc |
| `Orbit/Plugin.cs:395` | `Plugin` | método | `SetupConfig` | private | O01 §doc |
| `Orbit/Plugin.cs:397` | `Plugin` | campo | `essentials` | const | O01 §doc |
| `Orbit/Plugin.cs:398` | `Plugin` | campo | `general` | const | O01 §doc |
| `Orbit/Plugin.cs:399` | `Plugin` | campo | `takeover` | const | O01 §doc |
| `Orbit/Plugin.cs:400` | `Plugin` | campo | `playerScav` | const | O01 §doc |
| `Orbit/Plugin.cs:401` | `Plugin` | campo | `mainSetup` | const | O01 §doc |
| `Orbit/Plugin.cs:402` | `Plugin` | campo | `mainTune` | const | O01 §doc |
| `Orbit/Plugin.cs:403` | `Plugin` | campo | `zones` | const | O01 §doc |
| `Orbit/Plugin.cs:404` | `Plugin` | campo | `poiGuard` | const | O01 §doc |
| `Orbit/Plugin.cs:586` | `Plugin` | método | `BindPerformanceConfig` | private | O01 §doc |
| `Orbit/Plugin.cs:588` | `Plugin` | campo | `perf` | const | O01 §doc |
| `Orbit/Plugin.cs:600` | `Plugin` | método | `BindSainPersonalityConfigs` | private | O01 §doc |
| `Orbit/Plugin.cs:602` | `Plugin` | campo | `gen` | const | O01 §doc |
| `Orbit/Plugin.cs:603` | `Plugin` | campo | `timmy` | const | O01 §doc |
| `Orbit/Plugin.cs:604` | `Plugin` | campo | `cautio` | const | O01 §doc |
| `Orbit/Plugin.cs:605` | `Plugin` | campo | `averag` | const | O01 §doc |
| `Orbit/Plugin.cs:606` | `Plugin` | campo | `aggres` | const | O01 §doc |
| `Orbit/Plugin.cs:607` | `Plugin` | campo | `veryag` | const | O01 §doc |
| `Orbit/Plugin.cs:697` | `Plugin` | método | `BindArchetype` | private | O01 §doc |
| `Orbit/Plugin.cs:723` | `Plugin` | método | `AdvectionZoneParametersChanged` | private static | O01 §doc |
| `Orbit/Plugin.cs:729` | `Plugin` | método | `ConvergenceParametersChanged` | private static | O01 §doc |
| `Orbit/Log.cs:27` | `Log` | método | `Effective` | private static | O01 §doc |
| `Orbit/Log.cs:34` | `Log` | propriedade | `DebugEnabled` | public static | O01 §doc |
| `Orbit/Log.cs:36` | `Log` | método | `Debug` | public static | O01 §doc |
| `Orbit/Log.cs:48` | `Log` | método | `Debug` | public static | O01 §doc |
| `Orbit/Log.cs:55` | `Log` | método | `Info` | public static | O01 §doc |
| `Orbit/Log.cs:63` | `Log` | método | `Always` | public static | O01 §doc |
| `Orbit/Log.cs:69` | `Log` | método | `Warning` | public static | O01 §doc |
| `Orbit/Log.cs:76` | `Log` | método | `Error` | public static | O01 §doc |
| `Orbit/Log.cs:91` | `DebugMessageHandler` | campo | `_sb` | private readonly | O01 §doc |
| `Orbit/Log.cs:93` | `DebugMessageHandler` | construtor | `DebugMessageHandler` |  | O01 §doc |
| `Orbit/Log.cs:99` | `DebugMessageHandler` | propriedade | `Enabled` | internal | O01 §doc |
| `Orbit/Log.cs:100` | `DebugMessageHandler` | método | `GetText` | internal | O01 §doc |
| `Orbit/Log.cs:102` | `DebugMessageHandler` | método | `AppendLiteral` | public | O01 §doc |
| `Orbit/Log.cs:103` | `DebugMessageHandler` | método | `AppendFormatted` | public | O01 §doc |
| `Orbit/Log.cs:104` | `DebugMessageHandler` | método | `AppendFormatted` | public | O01 §doc |
| `Orbit/Log.cs:105` | `DebugMessageHandler` | método | `AppendFormatted` | public | O01 §doc |
| `Orbit/Log.cs:108` | `DebugMessageHandler` | método | `AppendFormatted` | public | O01 §doc |
| `Orbit/Config/ConfigBundle.cs:15` | `ConfigBundle` | campo | `_filePath` | private readonly | O01 §doc |
| `Orbit/Config/ConfigBundle.cs:17` | `ConfigBundle` | construtor | `ConfigBundle` |  | O01 §doc |
| `Orbit/Config/ConfigBundle.cs:34` | `ConfigBundle` | propriedade | `Value` | public | O01 §doc |
| `Orbit/Config/ConfigBundle.cs:36` | `ConfigBundle` | método | `Reload` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:11` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:12` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:13` | `ConfigurationManagerAttributes` | campo | `CustomHotkeyDrawer` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:14` | `ConfigurationManagerAttributes` | método | `CustomHotkeyDrawerFunc` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:15` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:16` | `ConfigurationManagerAttributes` | campo | `Category` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:17` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:18` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:19` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:20` | `ConfigurationManagerAttributes` | campo | `Description` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:21` | `ConfigurationManagerAttributes` | campo | `DispName` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:22` | `ConfigurationManagerAttributes` | campo | `Order` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:23` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:24` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:25` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | O01 §doc |
| `Orbit/Config/ConfigurationManagerAttributes.cs:26` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | O01 §doc |
| `Orbit/Config/Primitives.cs:14` | `Range` | propriedade | `Zero` | public static | O01 §doc |
| `Orbit/Config/Primitives.cs:15` | `Range` | propriedade | `ZeroOne` | public static | O01 §doc |
| `Orbit/Config/Primitives.cs:17` | `Range` | propriedade | `Min` | public | O01 §doc |
| `Orbit/Config/Primitives.cs:18` | `Range` | propriedade | `Max` | public | O01 §doc |
| `Orbit/Config/Primitives.cs:20` | `Range` | método | `SampleGaussian` | public | O01 §doc |
| `Orbit/Config/Primitives.cs:35` | `Range` | método | `SampleUniform` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:15` | `WaypointConfig` | campo | `MapGeometries` | public readonly | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:16` | `WaypointConfig` | campo | `MapZones` | public readonly | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:18` | `WaypointConfig` | construtor | `WaypointConfig` |  | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:31` | `MapGeometry` | propriedade | `Min` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:32` | `MapGeometry` | propriedade | `Max` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:33` | `MapGeometry` | propriedade | `CellSize` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:38` | `MapZone` | propriedade | `BuiltinZones` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:39` | `MapZone` | propriedade | `CustomZones` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:43` | `MapZone` | propriedade | `Convergence` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:53` | `Convergence` | propriedade | `Radius` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:54` | `Convergence` | propriedade | `Force` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:55` | `Convergence` | propriedade | `Enabled` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:57` | `Convergence` | construtor | `Convergence` |  | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:64` | `WaypointConfig` | método | `DefaultConvergenceFor` | public static | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:73` | `BuiltinZone` | propriedade | `Radius` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:74` | `BuiltinZone` | propriedade | `Force` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:75` | `BuiltinZone` | propriedade | `Decay` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:82` | `CustomZone` | propriedade | `Position` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:83` | `CustomZone` | propriedade | `Radius` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:84` | `CustomZone` | propriedade | `Force` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:85` | `CustomZone` | propriedade | `Decay` | public | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:90` | `Defaults` | campo | `MapGeometries` | public static readonly | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:107` | `Defaults` | campo | `MapZones` | public static readonly | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:119` | `Defaults` | método | `Vector2` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:120` | `Defaults` | método | `Vector2` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:122` | `Defaults` | método | `Range` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:136` | `Defaults` | método | `Range` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:149` | `Defaults` | método | `Vector2` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:150` | `Defaults` | método | `Vector2` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:152` | `Defaults` | método | `Range` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:170` | `Defaults` | método | `Vector2` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:171` | `Defaults` | método | `Vector2` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:172` | `Defaults` | método | `Vector2` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:173` | `Defaults` | método | `Vector2` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:175` | `Defaults` | método | `Range` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:183` | `Defaults` | método | `Vector2` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:184` | `Defaults` | método | `Vector2` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:185` | `Defaults` | método | `Vector2` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:186` | `Defaults` | método | `Vector2` | new | O01 §doc |
| `Orbit/Config/WaypointConfig.cs:188` | `Defaults` | método | `Range` | new | O01 §doc |
| `Orbit/Core/OrbitManager.cs:25` | `OrbitManager` | método | `RegisterComponentsDelegate` | public | O01 §doc |
| `Orbit/Core/OrbitManager.cs:26` | `OrbitManager` | método | `RegisterActionsDelegate` | public | O01 §doc |
| `Orbit/Core/OrbitManager.cs:27` | `OrbitManager` | método | `RegisterStrategiesDelegate` | public | O01 §doc |
| `Orbit/Core/OrbitManager.cs:29` | `OrbitManager` | campo | `OnRegisterAgentComponents` | public static | O01 §doc |
| `Orbit/Core/OrbitManager.cs:30` | `OrbitManager` | campo | `OnRegisterSquadComponents` | public static | O01 §doc |
| `Orbit/Core/OrbitManager.cs:32` | `OrbitManager` | campo | `OnRegisterActions` | public static | O01 §doc |
| `Orbit/Core/OrbitManager.cs:33` | `OrbitManager` | campo | `OnRegisterStrategies` | public static | O01 §doc |
| `Orbit/Core/OrbitManager.cs:35` | `OrbitManager` | campo | `MapId` | public readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:36` | `OrbitManager` | campo | `Waypoints` | public readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:38` | `OrbitManager` | campo | `AgentData` | public readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:39` | `OrbitManager` | campo | `SquadData` | public readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:41` | `OrbitManager` | campo | `NavJobExecutor` | public readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:43` | `OrbitManager` | campo | `MovementSystem` | public readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:44` | `OrbitManager` | campo | `LookSystem` | public readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:45` | `OrbitManager` | campo | `WaypointSystem` | public readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:46` | `OrbitManager` | campo | `DoorSystem` | public readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:48` | `OrbitManager` | campo | `ActionManager` | public readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:49` | `OrbitManager` | campo | `StrategyManager` | public readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:51` | `OrbitManager` | campo | `SquadRegistry` | public readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:53` | `OrbitManager` | campo | `_botRoster` | private readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:54` | `OrbitManager` | campo | `_liveAgents` | private readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:56` | `OrbitManager` | campo | `EmergencyExtractExfilProximitySqr` | private const | O01 §doc |
| `Orbit/Core/OrbitManager.cs:57` | `OrbitManager` | campo | `EmergencyExtractStuckMoveRadiusSqr` | private const | O01 §doc |
| `Orbit/Core/OrbitManager.cs:60` | `OrbitManager` | campo | `EmergencyExtractStuckSeconds` | private const | O01 §doc |
| `Orbit/Core/OrbitManager.cs:61` | `OrbitManager` | campo | `_emergencyExtractDespawn` | private readonly | O01 §doc |
| `Orbit/Core/OrbitManager.cs:63` | `OrbitManager` | construtor | `OrbitManager` |  | O01 §doc |
| `Orbit/Core/OrbitManager.cs:106` | `OrbitManager` | método | `AddAgent` | public | O01 §doc |
| `Orbit/Core/OrbitManager.cs:124` | `OrbitManager` | método | `RemoveAgent` | public | O01 §doc |
| `Orbit/Core/OrbitManager.cs:137` | `OrbitManager` | método | `Update` | public | O01 §doc |
| `Orbit/Core/OrbitManager.cs:151` | `OrbitManager` | método | `TickEmergencyExtractWatchdog` | private | O01 §doc |
| `Orbit/Core/OrbitManager.cs:184` | `OrbitManager` | método | `RegisterComponents` | private | O01 §doc |
| `Orbit/Core/OrbitManager.cs:198` | `OrbitManager` | método | `RegisterActions` | private | O01 §doc |
| `Orbit/Core/OrbitManager.cs:212` | `OrbitManager` | método | `RegisterStrategies` | private | O01 §doc |
| `Orbit/Core/Registries.cs:25` | `BotRoster` | campo | `_agents` | private readonly | O01 §doc |
| `Orbit/Core/Registries.cs:27` | `BotRoster` | método | `AddAgent` | public | O01 §doc |
| `Orbit/Core/Registries.cs:41` | `BotRoster` | método | `RemoveAgent` | public | O01 §doc |
| `Orbit/Core/Registries.cs:52` | `BotRoster` | método | `IsOrbitActive` | public | O01 §doc |
| `Orbit/Core/Registries.cs:65` | `BotRoster` | método | `GetAgent` | public | O01 §doc |
| `Orbit/Core/Registries.cs:81` | `SquadRegistry` | campo | `_squadIdMap` | private readonly | O01 §doc |
| `Orbit/Core/Registries.cs:83` | `SquadRegistry` | método | `AddAgent` | public | O01 §doc |
| `Orbit/Core/Registries.cs:117` | `SquadRegistry` | método | `RemoveAgent` | public | O01 §doc |
| `Orbit/Core/Registries.cs:151` | `SquadRegistry` | método | `AddNewSquad` | private | O01 §doc |
| `Orbit/Core/Registries.cs:200` | `SquadRegistry` | campo | `SainResolveTimeoutSeconds` | private const | O01 §doc |
| `Orbit/Core/Registries.cs:209` | `SquadRegistry` | método | `TryResolvePersonality` | public | O01 §doc |
| `Orbit/Core/Registries.cs:233` | `SquadRegistry` | método | `AnyMemberActive` | private static | O01 §doc |
| `Orbit/Core/Registries.cs:244` | `SquadRegistry` | método | `IsPmcRole` | private static | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:24` | `DefinitionRegistry` | campo | `_defs` | private readonly | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:26` | `DefinitionRegistry` | propriedade | `Values` | public | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:28` | `DefinitionRegistry` | método | `Add` | public | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:33` | `DefinitionRegistry` | método | `Remove` | public | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:46` | `BaseTaskManager` | campo | `Tasks` | public readonly | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:48` | `BaseTaskManager` | método | `RemoveEntity` | public | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:56` | `BaseTaskManager` | método | `UpdateScores` | protected | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:63` | `BaseTaskManager` | método | `UpdateTasks` | protected | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:70` | `BaseTaskManager` | método | `PickTask` | protected | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:110` | `BaseTaskManager` | método | `ToString` | public override | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:116` | `ActionManager` | método | `Update` | public | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:124` | `ActionManager` | método | `PickTasks` | private | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:155` | `StrategyManager` | campo | `_pacing` | private readonly | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:157` | `StrategyManager` | método | `Update` | public | O01 §doc |
| `Orbit/Core/TaskInfrastructure.cs:167` | `StrategyManager` | método | `PickTasks` | private | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:20` | `OrbitTelemetry` | propriedade | `IsAvailable` | public static | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:26` | `OrbitTelemetry` | campo | `MainObjectivesRevision` | public static | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:33` | `OrbitTelemetry` | método | `GetBotObjective` | public static | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:91` | `OrbitTelemetry` | método | `GetFieldSnapshot` | public static | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:149` | `OrbitTelemetry` | método | `GetMainObjectivesSnapshot` | public static | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:204` | `OrbitBotObjective` | campo | `Status` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:205` | `OrbitBotObjective` | campo | `Category` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:206` | `OrbitBotObjective` | campo | `IsLeader` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:207` | `OrbitBotObjective` | campo | `ObjectiveX` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:208` | `OrbitBotObjective` | campo | `ObjectiveY` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:209` | `OrbitBotObjective` | campo | `ObjectiveZ` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:211` | `OrbitBotObjective` | campo | `ExtractReason` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:216` | `OrbitFieldSnapshot` | campo | `GridCols` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:217` | `OrbitFieldSnapshot` | campo | `GridRows` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:218` | `OrbitFieldSnapshot` | campo | `WorldMinX` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:219` | `OrbitFieldSnapshot` | campo | `WorldMinZ` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:220` | `OrbitFieldSnapshot` | campo | `CellSize` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:221` | `OrbitFieldSnapshot` | campo | `Advection` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:222` | `OrbitFieldSnapshot` | campo | `Zones` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:227` | `OrbitFieldCell` | campo | `X` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:228` | `OrbitFieldCell` | campo | `Y` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:229` | `OrbitFieldCell` | campo | `Fx` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:230` | `OrbitFieldCell` | campo | `Fz` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:235` | `OrbitFieldZone` | campo | `X` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:236` | `OrbitFieldZone` | campo | `Y` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:237` | `OrbitFieldZone` | campo | `Radius` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:238` | `OrbitFieldZone` | campo | `Force` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:239` | `OrbitFieldZone` | campo | `Decay` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:244` | `OrbitSquadMainObjectives` | campo | `SquadId` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:245` | `OrbitSquadMainObjectives` | campo | `MemberProfileIds` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:246` | `OrbitSquadMainObjectives` | campo | `MainObjectives` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:252` | `OrbitMainObjective` | campo | `Type` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:253` | `OrbitMainObjective` | campo | `CellX` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:254` | `OrbitMainObjective` | campo | `CellY` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:255` | `OrbitMainObjective` | campo | `X` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:256` | `OrbitMainObjective` | campo | `Y` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:257` | `OrbitMainObjective` | campo | `Z` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:258` | `OrbitMainObjective` | campo | `Completed` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:259` | `OrbitMainObjective` | campo | `KillsRoamStartedAt` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:260` | `OrbitMainObjective` | campo | `KillsRoamTargetDuration` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:261` | `OrbitMainObjective` | campo | `LootValueEnteredAt` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:262` | `OrbitMainObjective` | campo | `LootValueTotal` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:263` | `OrbitMainObjective` | campo | `LootValueInterrupted` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:264` | `OrbitMainObjective` | campo | `QuestTriggerId` | public | O01 §doc |
| `Orbit/Api/OrbitTelemetry.cs:265` | `OrbitMainObjective` | campo | `QuestTitle` | public | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:21` | `IdleAction` | método | `Start` | public override | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:22` | `IdleAction` | método | `Stop` | public override | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:23` | `IdleAction` | método | `Update` | public override | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:35` | `OrbitBrainLayer` | campo | `LayerName` | private const | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:37` | `OrbitBrainLayer` | campo | `_orbit` | private readonly | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:38` | `OrbitBrainLayer` | campo | `_agent` | private readonly | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:39` | `OrbitBrainLayer` | campo | `_excluded` | private readonly | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:40` | `OrbitBrainLayer` | campo | `_botCollider` | private readonly | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:44` | `OrbitBrainLayer` | campo | `SainCombatLayerName` | private const | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:45` | `OrbitBrainLayer` | campo | `_sainCombatActive` | private | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:46` | `OrbitBrainLayer` | campo | `_sainCombatEndedAt` | private | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:49` | `OrbitBrainLayer` | campo | `_lastIsActive` | private | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:50` | `OrbitBrainLayer` | campo | `_lastIsActiveDiagAt` | private | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:54` | `OrbitBrainLayer` | campo | `_excludedRoleSubstrings` | private static readonly | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:58` | `OrbitBrainLayer` | campo | `_vanillaScavs` | private static | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:59` | `OrbitBrainLayer` | campo | `_vanillaGoons` | private static | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:60` | `OrbitBrainLayer` | campo | `_vanillaCultists` | private static | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:61` | `OrbitBrainLayer` | campo | `_vanillaRaiders` | private static | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:62` | `OrbitBrainLayer` | campo | `_vanillaBloodhounds` | private static | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:64` | `OrbitBrainLayer` | método | `AddExcludedRoleSubstring` | public static | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:69` | `OrbitBrainLayer` | método | `SetVanillaScavExclusion` | public static | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:70` | `OrbitBrainLayer` | método | `SetVanillaGoonExclusion` | public static | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:71` | `OrbitBrainLayer` | método | `SetVanillaCultistExclusion` | public static | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:72` | `OrbitBrainLayer` | método | `SetVanillaRaiderExclusion` | public static | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:73` | `OrbitBrainLayer` | método | `SetVanillaBloodhoundExclusion` | public static | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:75` | `OrbitBrainLayer` | método | `IsExcludedRole` | private static | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:129` | `OrbitBrainLayer` | construtor | `OrbitBrainLayer` |  | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:154` | `OrbitBrainLayer` | método | `OnDead` | private | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:169` | `OrbitBrainLayer` | método | `OnLayerChanged` | private | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:203` | `OrbitBrainLayer` | método | `GetName` | public override | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:205` | `OrbitBrainLayer` | método | `GetNextAction` | public override | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:207` | `OrbitBrainLayer` | método | `IsActive` | public override | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:230` | `OrbitBrainLayer` | método | `IsCurrentActionEnding` | public override | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:232` | `OrbitBrainLayer` | método | `BuildDebugText` | public override | O01 §doc |
| `Orbit/Brain/OrbitBrainLayer.cs:265` | `OrbitBrainLayer` | método | `GenerateUtilityReport` | private | O01 §doc |
| `Orbit/UI/VersionLabelPatch.cs:22` | `VersionLabelPatch` | campo | `ModName` | private const | O01 §doc |
| `Orbit/UI/VersionLabelPatch.cs:24` | `VersionLabelPatch` | método | `GetTargetMethod` | protected override | O01 §doc |
| `Orbit/UI/VersionLabelPatch.cs:30` | `VersionLabelPatch` | método | `Prefix` | public static | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:17` | `OrbitInitPatch` | método | `GetTargetMethod` | protected override | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:23` | `OrbitInitPatch` | método | `Postfix` | public static | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:45` | `OrbitTickPatch` | método | `GetTargetMethod` | protected override | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:51` | `OrbitTickPatch` | método | `Postfix` | public static | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:74` | `OrbitDisposePatch` | método | `GetTargetMethod` | protected override | O01 §doc |
| `Orbit/Patches/Lifecycle.cs:80` | `OrbitDisposePatch` | método | `Postfix` | public static | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:11` | `BypassGate` | método | `ShouldBypassForOrbitBot` | public static | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:21` | `AssaultEnemyFarBypassPatch` | método | `GetTargetMethod` | protected override | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:27` | `AssaultEnemyFarBypassPatch` | método | `Patch` | public static | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:38` | `ExfilLayerBypassPatch` | método | `GetTargetMethod` | protected override | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:44` | `ExfilLayerBypassPatch` | método | `Patch` | public static | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:55` | `PtrlBirdEyeBypassPatch` | método | `GetTargetMethod` | protected override | O01 §doc |
| `Orbit/Patches/BypassLayerPatches.cs:61` | `PtrlBirdEyeBypassPatch` | método | `Patch` | public static | O01 §doc |
| `Orbit/Patches/RescueInterceptPatch.cs:26` | `RescueInterceptPatch` | campo | `RescueDistanceThreshold` | private const | O01 §doc |
| `Orbit/Patches/RescueInterceptPatch.cs:27` | `RescueInterceptPatch` | campo | `RescueDistanceThresholdSqr` | private const | O01 §doc |
| `Orbit/Patches/RescueInterceptPatch.cs:28` | `RescueInterceptPatch` | campo | `PostRescueCooldownSeconds` | private const | O01 §doc |
| `Orbit/Patches/RescueInterceptPatch.cs:30` | `RescueInterceptPatch` | método | `GetTargetMethod` | protected override | O01 §doc |
| `Orbit/Patches/RescueInterceptPatch.cs:36` | `RescueInterceptPatch` | método | `Prefix` | public static | O01 §doc |
| `Orbit/Tasks/Task.cs:13` | `TaskAssignment` | campo | `Task` | public readonly | O01 §doc |
| `Orbit/Tasks/Task.cs:14` | `TaskAssignment` | campo | `Ordinal` | public readonly | O01 §doc |
| `Orbit/Tasks/Task.cs:23` | `BaseTask` | campo | `Hysteresis` | public readonly | O01 §doc |
| `Orbit/Tasks/Task.cs:25` | `BaseTask` | método | `Deactivate` | public abstract | O01 §doc |
| `Orbit/Tasks/Task.cs:27` | `BaseTask` | método | `ToString` | public override | O01 §doc |
| `Orbit/Tasks/Task.cs:37` | `Task` | campo | `ActiveEntities` | protected readonly | O01 §doc |
| `Orbit/Tasks/Task.cs:38` | `Task` | campo | `_entitySet` | private readonly | O01 §doc |
| `Orbit/Tasks/Task.cs:40` | `Task` | método | `UpdateScore` | public abstract | O01 §doc |
| `Orbit/Tasks/Task.cs:41` | `Task` | método | `Update` | public abstract | O01 §doc |
| `Orbit/Tasks/Task.cs:43` | `Task` | método | `Activate` | public virtual | O01 §doc |
| `Orbit/Tasks/Task.cs:53` | `Task` | método | `Deactivate` | public override | O01 §doc |
| `Orbit/Tasks/Task.cs:71` | `Task` | método | `Deactivate` | protected virtual | O01 §doc |
