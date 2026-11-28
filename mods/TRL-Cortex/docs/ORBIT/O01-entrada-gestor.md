---
title: ORBIT — O01 — Entrada, configuração, gestor central e cérebro
mod: ORBIT 1.2.1 (original) + forks 1.2.2 e 1.2.3 como delta
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-04)
executor: Claude (formato profundo)
---

# ORBIT — O01 — Entrada, configuração, gestor central e cérebro

> Fonte: `mods/ORBIT/original` (caminhos relativos a essa pasta). Lista: [`O01-lista-arquivos.txt`](O01-lista-arquivos.txt). Inventário: [`O01-inventario-membros.md`](O01-inventario-membros.md) (19 arquivos, 2803 linhas, 49 tipos).
> O Cortex não copia código: aqui estudamos a lógica. As seções descrevem o comportamento; constantes, campos de configuração e tipos de dados estão só listados no apêndice.

## 1. Resumo em linguagem simples

- **A grande ideia: um gestor central.** O ORBIT não coloca a lógica dentro do cérebro de cada bot. A camada do bot é só uma chave de "ligado ou desligado". Todo o trabalho roda num único gestor, uma vez por frame, para todos os bots. **É a arquitetura que o Cortex quer.**
- **Decisão por pontuação.** Cada tarefa dá uma nota para cada bot, e vence a maior, com uma folga para a tarefa atual não ficar trocando à toa. Esquadrões decidem 2 vezes por segundo; bots, a cada frame.
- **Convive com o SAIN assim:** fica logo abaixo dele. Prioridade 19 contra 20 do combate do SAIN. O ORBIT cuida da paz (ir a objetivos, saquear, extrair), e o SAIN cuida do combate.
- **Depende do SAIN, BigBrain e Waypoints** para funcionar.
- **Defeitos e cuidados:**
  - O ORBIT só percebe que um bot saiu do jogo pela **morte** ou pela própria extração. Se outro sistema tirar o bot, ele continua na lista. Forte candidato ao caso do bot "desmontado" (O05).
  - A espera depois do combate só vale para o combate **solo** do SAIN. O combate em grupo tem outro nome de camada e não conta.
  - Sem a proteção do fork, um erro no gestor derruba a IA de **todos** os bots pelo resto da raid.
  - Os bots nunca "dormem": o ORBIT desliga o modo de espera do jogo para os bots dele.
  - A lista de humanos é montada uma vez, no início da raid. Quem invade depois fica de fora. O item 001 do backlog só tem spec, e nenhum fork corrige isso.
- **Muito bem feito:** cada patch liga isolado, sem derrubar os outros; o log de depuração não custa nada quando está desligado; e há uma API pública estável para outros mods.
- **Configuração:** 78 opções, boa parte repetida para 5 tipos de personalidade.

## 2. Respostas às perguntas do bloco

1. **Como entra e convive?** Uma camada de prioridade 19 em 12 cérebros. Ela só liga ou desliga; o trabalho é do gestor (§4 e §5).
2. **O que desliga ou intercepta?** Tira a camada de saque do jogo, bloqueia três camadas por bot e intercepta o resgate de bot preso (§6).
3. **Como limpa no fim da raid?** Solta os dois singletons, com proteção contra erro (§6.1).

## 3. O plugin — `Plugin`, `OrbitLogLevel`, `Log`, `DebugMessageHandler`, `InterpolatedStringHandlerAttribute`, `VersionLabelPatch` e `BsgBrain`

`Orbit/Plugin.cs:36`. Exige BigBrain, Waypoints e SAIN.

- `Awake` (`Orbit/Plugin.cs:206`) liga só o rótulo de versão e espera 5 s em `DelayedLoad` (`Orbit/Plugin.cs:218`), para os outros mods terminarem de carregar.
- `DelayedLoad` monta a configuração, inicia os preços e liga os patches com `EnableSafe` (`Orbit/Plugin.cs:383`). Um patch quebrado não derruba os outros. **Lógica a aproveitar.**
- Tira a camada `LootPatrol` só dos cérebros que controla (`Orbit/Plugin.cs:315`). Passa uma cópia da lista, porque o BigBrain guarda a referência: cuidado bom.
- Adiciona `OrbitBrainLayer` com prioridade 19 (`Orbit/Plugin.cs:323`).
- `ApplyFactionTakeoverToggle` (`Orbit/Plugin.cs:354`) detecta mods de facção (UNTAR, RUAF, Black Division, ISB, Combine) e decide se o ORBIT assume esses bots. Por padrão, só o ISB.
- `WaitForHandbook` (`Orbit/Plugin.cs:328`) carrega preços do servidor, o que resolve o caso headless que o LootingBots não trata.
- `SetupConfig` e `BindPerformanceConfig` criam as opções. `VersionLabelPatch` põe o nome no rótulo de versão.

`BsgBrain` lista os nomes de cérebro como enumeração, para erro de digitação virar erro de compilação. **Lógica a aproveitar:** resolve parte do S1-C1.

`Log` escolhe o nível em tempo real com `Effective`. `DebugMessageHandler` (`Orbit/Log.cs:89`) evita montar o texto quando a depuração está desligada, com custo zero. `InterpolatedStringHandlerAttribute` é só o que falta na versão do .NET. **Lógica a aproveitar.**

### 3.1 Opções

| Grupo | Exemplos | Efeito |
|---|---|---|
| Essenciais | `SquadRally`, `QuietLogging`, `PerfLogging`, `ConvergenceEnabled` | Socorro no grupo, log e atração ao jogador |
| Facções | `VanillaScavs`, `VanillaRaiders` (ligado), `RoamingGoons`, `HijackUntar`, `HijackIsb` (ligado) | Quem o ORBIT comanda |
| Scav de jogador | `MainObjectivesCountMinPlayerScav`, `TimeExtractWindowPlayerScav` | Objetivos dele |
| Objetivos | `MainObjectivesEnabled`, `PmcLootCellCooldownSeconds`, `OpportunisticCorpseScanIntervalSeconds` | Regras gerais |
| Vigia | `ObjectiveGuardDuration` | Tempo de guarda |
| Zonas | `AdvectionZoneForceScale`, `ConvergenceForceScale` | Força do campo |
| Desempenho | `DegradedTickrateEnabled` (desligado), `DegradedTickrateNearDistance` (200 m) | Decidir menos longe |
| Personalidade | `SainPersonalityEnabled` e 13 opções para cada um dos 5 tipos (Timmy, Cautious, Average, Aggressive, VeryAggressive) | Mistura de objetivos, limite de extração, cobertura de loot, sprint |

⚠️ Muita opção repetida: 65 só nas personalidades. Vale a mesma lição do S15.

## 4. O gestor — `OrbitManager`, `DefinitionRegistry`, `BaseTaskManager`, `ActionManager`, `StrategyManager`, `TaskAssignment`, `BaseTask` e `Task`

### 4.1 `OrbitManager`

`Orbit/Core/OrbitManager.cs:23`. É criado no início da raid e dono de todos os sistemas.

O construtor `OrbitManager` (`Orbit/Core/OrbitManager.cs:63`) monta a lista de humanos, os dados, os sistemas, as tarefas e os registros.

`Update` (`Orbit/Core/OrbitManager.cs:137`) roda a cada frame, nesta ordem: estratégia, ações, vigia de extração, movimento, olhar, pontos de interesse e caminhos.

- `AddAgent` (`Orbit/Core/OrbitManager.cs:106`) evita duplicar agente quando o cérebro é recriado.
- `RemoveAgent` (`Orbit/Core/OrbitManager.cs:124`) só age se o agente ainda for o registrado, porque a limpeza não pode rodar duas vezes.
- `TickEmergencyExtractWatchdog` (`Orbit/Core/OrbitManager.cs:151`) remove o bot parado 14 s na saída, fora de combate.
- `RegisterComponents`, `RegisterActions` e `RegisterStrategies` registram as peças, e os eventos `OnRegisterActions` e parecidos deixam outros mods acrescentar tarefas.

### 4.2 Tarefas por pontuação

- `DefinitionRegistry` junta as definições por tipo.
- `BaseTaskManager`: `UpdateScores`, `PickTask` (`Orbit/Core/TaskInfrastructure.cs:70`) e `UpdateTasks`. Em `PickTask`, a tarefa atual ganha a `Hysteresis` de bônus, para não trocar por empate.
- `ActionManager` (`Orbit/Core/TaskInfrastructure.cs:114`) roda por agente a cada frame. Agente inativo perde a tarefa.
- `StrategyManager` (`Orbit/Core/TaskInfrastructure.cs:153`) roda por esquadrão, a cada 0,5 s (`_pacing`).
- `TaskAssignment` (`Orbit/Tasks/Task.cs:11`), `BaseTask` e `Task` são a base. Cada tarefa guarda a lista dos que a estão fazendo, então o laço só passa por quem importa.

**Lógica a aproveitar:** é um modelo de decisão por utilidade, simples de estender e de depurar (`GenerateUtilityReport` mostra as notas). Combina com "o grupo decide a manobra, o bot executa" (S9-C6).

## 5. O cérebro — `OrbitBrainLayer`, `IdleAction`, `BotRoster` e `SquadRegistry`

### 5.1 `OrbitBrainLayer`

`Orbit/Brain/OrbitBrainLayer.cs:33`. `IdleAction` não faz nada: só satisfaz o jogo. A camada guarda `_orbit`, `_agent`, `_excluded` e `_botCollider`.

- `IsExcludedRole` (`IsExcludedRole`, em `Orbit/Brain/OrbitBrainLayer.cs:75`) deixa fora quem não é do ORBIT. `exUsec`, `bossGluhar` e `followerGluharScout` sempre ficam fora: a camada entra nesses cérebros só para facções de mods.
- O construtor `OrbitBrainLayer` (`Orbit/Brain/OrbitBrainLayer.cs:129`) cria o agente e assina as mudanças de camada e `OnDead`.
- ⚠️ `CanDoStandBy` (`Orbit/Brain/OrbitBrainLayer.cs:138`) desliga o modo de espera do jogo: bots do ORBIT nunca dormem, nem longe. O preço disso está em desempenho, e o `DegradedTickrateEnabled` vem desligado.
- `OnLayerChanged` (`Orbit/Brain/OrbitBrainLayer.cs:169`): ao entrar na camada, para o motor do jogo e assume. Ao sair, ajusta os campos do motor para a posição atual, para o bot não voltar para trás. Cuidado que vale estudar.
- `IsActive` (`Orbit/Brain/OrbitBrainLayer.cs:207`) cede em combate, sob fogo, até 15 s depois do combate, e durante cura. `GetName`, `GetNextAction`, `IsCurrentActionEnding`, `BuildDebugText` e `GenerateUtilityReport` completam a camada.

⚠️ **Defeito, combate em grupo.** `SainCombatLayerName` (`Orbit/Brain/OrbitBrainLayer.cs:44`) é "SAIN : Combat Layer", a camada solo. A de grupo tem outro nome, então `_sainCombatActive` (`Orbit/Brain/OrbitBrainLayer.cs:195`) não vale para ela. Quem luta em grupo não tem a espera de 15 s, nem a janela de 60 s da cura. Na hora do combate o SAIN vence por prioridade, então o efeito é só depois dele.

⚠️ **Defeito, saída do bot.** `OnDead` (`Orbit/Brain/OrbitBrainLayer.cs:154`) só roda em `OnPlayerDead`. O código do ORBIT não escuta `LeaveData.OnLeave`. Se o bot sai por outro sistema, como a extração do SAIN, o agente fica na lista com o bot desmontado. Detalhe no O05.

### 5.2 `BotRoster` e `SquadRegistry`

- `BotRoster` (`Orbit/Core/Registries.cs:23`) liga o bot ao agente por um vetor indexado pelo id do bot, mais rápido que dicionário: `IsOrbitActive` e `GetAgent`.
- `SquadRegistry` (`Orbit/Core/Registries.cs:79`): cada Scav comum vira esquadrão de um; os outros seguem o grupo do jogo. Em `RemoveAgent`, escolhe novo líder, reavalia a extração e limpa o que é por id, porque ids são reaproveitados.
- `TryResolvePersonality` (`Orbit/Core/Registries.cs:209`) espera o SAIN responder a personalidade, até 30 s depois de um membro ficar ativo.

## 6. Patches — `OrbitInitPatch`, `OrbitTickPatch`, `OrbitDisposePatch`, `BypassGate`, `AssaultEnemyFarBypassPatch`, `ExfilLayerBypassPatch`, `PtrlBirdEyeBypassPatch` e `RescueInterceptPatch`

### 6.1 Ciclo de vida

- `OrbitInitPatch` (`Orbit/Patches/Lifecycle.cs:15`): em `BotsController.Init`, cria tudo. Só o host chama esse método no FIKA.
- `OrbitTickPatch` (`Orbit/Patches/Lifecycle.cs:43`): depois de `AICoreControllerClass.Update`, chama `Update` do gestor. É o coração do mod.
- `OrbitDisposePatch` (`Orbit/Patches/Lifecycle.cs:72`): solta os singletons, com `try/catch`, para não atrapalhar o fim da raid no FIKA.

### 6.2 Camadas do jogo bloqueadas

`BypassGate` testa se o bot é do ORBIT e está ativo. `AssaultEnemyFarBypassPatch` (`Orbit/Patches/BypassLayerPatches.cs:19`, `GClass45`, AssaultEnemyFar), `ExfilLayerBypassPatch` (`Orbit/Patches/BypassLayerPatches.cs:36`, `GClass75`, Exfiltration) e `PtrlBirdEyeBypassPatch` (`Orbit/Patches/BypassLayerPatches.cs:53`, `GClass79`, patrulha do Bird Eye) fazem a camada dizer "não uso agora". O teste "é meu bot?" vem antes do pulo, como manda o S13-C2. Usam nomes ofuscados.

### 6.3 Resgate — `RescueInterceptPatch`

`Orbit/Patches/RescueInterceptPatch.cs:24`. Quando o jogo teleporta um bot preso a mais de 10 m, o alvo dele provavelmente é inalcançável. O patch remove esse ponto de interesse e deixa o esquadrão parado 15 s. **Lógica a aproveitar:** aprender com a falha. O ORBIT usa o sintoma para limpar o mapa de objetivos.

## 7. Configuração por mapa e API — `ConfigBundle`, `Range`, `WaypointConfig`, `MapGeometry`, `MapZone`, `Convergence`, `BuiltinZone`, `CustomZone`, `Defaults`, `OrbitTelemetry`, `OrbitBotObjective`, `OrbitFieldSnapshot`, `OrbitFieldCell`, `OrbitFieldZone`, `OrbitSquadMainObjectives`, `OrbitMainObjective` e `ConfigurationManagerAttributes`

- `ConfigBundle`: lê ou cria um JSON em `Config/`. Roda no início de cada raid, no fio principal.
- `Range`: faixa com sorteio uniforme ou gaussiano.
- `WaypointConfig` (`Orbit/Config/WaypointConfig.cs:13`): por mapa, a grade (`MapGeometry`) e as zonas que atraem ou repelem (`MapZone`, `BuiltinZone`, `CustomZone`, `Convergence`), com padrões em `Defaults`. Editável sem recompilar.
- `OrbitTelemetry` (`Orbit/Api/OrbitTelemetry.cs:14`): API pública só de leitura, usada pelo Raid Review. **Lógica a aproveitar:** tipos próprios de resposta, separados do interno, para o contrato não quebrar.

## 8. Diferenças dos forks

| Mudança | Onde | Veredito |
|---|---|---|
| `try/catch` no `Update` do gestor, com log limitado | `modded` e `modded-V2`, `OrbitTickPatch` | ✅ Essencial: antes, um erro parava a IA de todos os bots (39.720 repetições num log real) |
| `IsUnityNull`, usado nas checagens de objeto destruído | `modded` e `modded-V2`, `MiscHelpers` (item 002) | ✅ Correto; detalhe no O06 |
| Versão | 1.2.2 e 1.2.3 | ➖ Só número |

## 9. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| O1-C1 | Gestor central, com a camada do bot só como chave. | **Aproveitar a lógica** com código próprio: é o desenho do Cortex. |
| O1-C2 | Decisão por pontuação com folga, esquadrão mais lento que o bot. | **Aproveitar a lógica**, ligada ao agendador (S2-C2). |
| O1-C3 | Só percebe saída do bot pela morte. | Escutar toda forma de saída do bot, e testar isso. |
| O1-C4 | Um erro no gestor parava todos os bots. | Isolar o erro por bot e por sistema (S6-C4). |
| O1-C5 | Bots sem modo de espera. | LOD próprio, ligado por padrão (S2-C3). |
| O1-C6 | Patches ligados um a um, com falha isolada. | **Aproveitar a lógica** (S1-C4). |
| O1-C7 | Nomes de cérebro por enumeração. | **Aproveitar a lógica** (S1-C1). |
| O1-C8 | Log de depuração sem custo quando desligado. | **Aproveitar a lógica**. |
| O1-C9 | Aprender com o resgate do jogo que um alvo é inalcançável. | **Aproveitar a lógica**. |
| O1-C10 | Dependência de nome de camada de outro mod. | Evitar: perguntar o estado por uma API, não pelo nome. |
| O1-C11 | API pública com tipos próprios. | **Aproveitar a lógica** (SO7). |
| O1-C12 | 65 opções repetidas por personalidade. | Evitar, conforme perguntas §7. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `OrbitInitPatch`

`typeof(BotsController).GetMethod(nameof(BotsController.Init))` · `GetTargetMethod` · `Postfix`

### `OrbitTickPatch`

`typeof(AICoreControllerClass).GetMethod(nameof(AICoreControllerClass.Update))` · `GetTargetMethod` · `Postfix`

### `OrbitDisposePatch`

`typeof(GameWorld).GetMethod(nameof(GameWorld.Dispose))` · `GetTargetMethod` · `Postfix`

### `RescueInterceptPatch`

`typeof(BotMover).GetMethod(nameof(BotMover.method_10))` · `RescueDistanceThreshold` · `RescueDistanceThresholdSqr` · `PostRescueCooldownSeconds` · `GetTargetMethod` · `Prefix`

### `Plugin`

`BrainManager.RemoveLayer("LootPatrol", new List` · `BrainManager.AddCustomLayer(typeof(OrbitBrainLayer), brains, 19);` · `SquadRally = Config.Bind(essentials, "Squad rally", true, new ConfigDescription(` · `QuietLogging = Config.Bind(essentials, "Quiet logging", true, new ConfigDescription(` · `LogLevels = Config.Bind(essentials, "Log levels", OrbitLogLevel.Info \| OrbitLogLevel.Warning \| OrbitLogLevel.Error, new ConfigDescription(` · `PerfLogging = Config.Bind(essentials, "Performance logging", false, new ConfigDescription(` · `VanillaScavs = Config.Bind(general, "Vanilla scavs (RESTART)", false, new ConfigDescription(` · `VanillaGoons = Config.Bind(general, "Vanilla goons (RESTART)", false, new ConfigDescription(` · `VanillaCultists = Config.Bind(general, "Vanilla cultists (RESTART)", false, new ConfigDescription(` · `VanillaRaiders = Config.Bind(general, "Vanilla raiders (RESTART)", true, new ConfigDescription(` · `RoamingScavs = Config.Bind(general, "Roaming Scavs", false, new ConfigDescription(` · `RoamingGoons = Config.Bind(general, "Roaming Goons", true, new ConfigDescription(` · `VanillaBloodhounds = Config.Bind(general, "Vanilla bloodhounds (RESTART)", false, new ConfigDescription(` · `RoamingBloodhounds = Config.Bind(general, "Roaming Bloodhounds", true, new ConfigDescription(` · `MainObjectivesEnabledForPlayerScav = Config.Bind(playerScav, "Enabled (goal system)", true, new ConfigDescription(` · `MainObjectivesCountMinPlayerScav = Config.Bind(playerScav, "Main count min", 1, new ConfigDescription(` · `MainObjectivesCountMaxPlayerScav = Config.Bind(playerScav, "Main count max", 5, new ConfigDescription(` · `MainObjectivesPlayerScavQuestWeight = Config.Bind(playerScav, "Main mix — Quest %", 0.10f, new ConfigDescription(` · `MainObjectivesPlayerScavKillsWeight = Config.Bind(playerScav, "Main mix — Kills %", 0.30f, new ConfigDescription(` · `MainObjectivesPlayerScavLootValueWeight = Config.Bind(playerScav, "Main mix — LootValue %", 0.60f, new ConfigDescription(` · `TimeExtractWindowPlayerScav = Config.Bind(playerScav, "Time extract window (%)", new Vector2(10f, 30f), new ConfigDescription(` · `ObjectiveGuardDuration = Config.Bind(poiGuard, "Base guard duration (s, min..max)", new Vector2(60f, 180f), new ConfigDescription(` · `ObjectiveAdjustedGuardDuration = Config.Bind(poiGuard, "Synthetic POI guard duration (s, min..max)", new Vector2(3.5f, 6.5f), new ConfigDescription(` · `ObjectiveGuardDurationCut = Config.Bind(poiGuard, "Loot/Quest guard duration cut (×, min..max)", new Vector2(0.2f, 0.5f), new ConfigDescription(` · `AdvectionZoneRadiusScale = Config.Bind(zones, "Zone radius scale", 1f, new ConfigDescription(` · `AdvectionZoneForceScale = Config.Bind(zones, "Zone force scale", 1f, new ConfigDescription(` · `AdvectionZoneRadiusDecayScale = Config.Bind(zones, "Zone falloff scale", 1f, new ConfigDescription(` · `ConvergenceEnabled = Config.Bind(essentials, "Player convergence", false, new ConfigDescription(` · `ConvergenceRadiusScale = Config.Bind(zones, "Convergence radius scale", 1f, new ConfigDescription(` · `ConvergenceForceScale = Config.Bind(zones, "Convergence force scale", 1f, new ConfigDescription(` · `MainObjectivesEnabled = Config.Bind(mainSetup, "Enabled", true, new ConfigDescription(` · `MainObjectivesEnabledForPmc = Config.Bind(mainSetup, "Enabled for PMC", true, new ConfigDescription(` · `MainObjectivesExtractOnAllCompleted = Config.Bind(mainTune, "Extract when all mains done", true, new ConfigDescription(` · `MainObjectivesAttractionMagnitude = Config.Bind(mainTune, "Main pull strength", 4.0f, new ConfigDescription(` · `MainObjectivesKillsRoamForceMagnitude = Config.Bind(mainTune, "Kills roam pull strength", 3.0f, new ConfigDescription(` · `MainObjectivesLootValueTimeoutSeconds = Config.Bind(mainTune, "LootValue timeout (s)", 300f, new ConfigDescription(` · `MainObjectivesCombatCallerGraceSeconds = Config.Bind(mainTune, "Combat caller grace (s)", 5f, new ConfigDescription(` · `MainObjectivesRoamSplinterRadius = Config.Bind(mainTune, "Roam splinter radius (m)", 50f, new ConfigDescription(` · `SameFloorLootYTolerance = Config.Bind(mainTune, "Same-floor sweep tolerance (m)", 2.5f, new ConfigDescription(` · `CrossFloorSplinterChance = Config.Bind(mainTune, "Cross-floor splinter chance", 0.1f, new ConfigDescription(` · `TimeExtractWindowPmc = Config.Bind(mainTune, "Time extract window — PMC (%)", new Vector2(10f, 30f), new ConfigDescription(` · `PmcLootCellCooldownSeconds = Config.Bind(mainTune, "PMC loot cell cooldown (s)", 600f, new ConfigDescription(` · `SyntheticVisitCooldownSeconds = Config.Bind(mainTune, "Synthetic POI cooldown (s)", 180f, new ConfigDescription(` · `OpportunisticCorpseScanIntervalSeconds = Config.Bind(mainTune, "Opportunistic corpse scan (s)", 2.5f, new ConfigDescription(` · `HijackUntar = Config.Bind(takeover, "Take over UNTAR bots", false, new ConfigDescription(` · `HijackRuaf = Config.Bind(takeover, "Take over RUAF bots", false, new ConfigDescription(` · `HijackBlackDivision = Config.Bind(takeover, "Take over Black Division bots", false, new ConfigDescription(` · `HijackIsb = Config.Bind(takeover, "Take over ISB bots", true, new ConfigDescription(` · `HijackCombineSoldiers = Config.Bind(takeover, "Take over Combine Soldiers bots", false, new ConfigDescription(` · `DegradedTickrateEnabled = Config.Bind("01. Essentials", "Degraded tickrate for off-screen squads", false, new ConfigDescription(` · `DegradedTickrateNearDistance = Config.Bind(perf, "Full-rate distance (m)", 200f, new ConfigDescription(` · `DegradedTickrateFarIntervalSeconds = Config.Bind(perf, "Far decision interval (s)", 6f, new ConfigDescription(` · `SainPersonalityEnabled = Config.Bind(gen, "Enable SAIN personality", true, new ConfigDescription(` · `SainArchetypeTimmyBrains = Config.Bind(gen, "Brain names → Timmy (RESTART)", "Timmy", new ConfigDescription(` · `SainArchetypeCautiousBrains = Config.Bind(gen, "Brain names → Cautious (RESTART)", "Rat, Coward, SnappingTurtle", new ConfigDescription(` · `SainArchetypeAverageBrains = Config.Bind(gen, "Brain names → Average (RESTART)", "Normal", new ConfigDescription(` · `SainArchetypeAggressiveBrains = Config.Bind(gen, "Brain names → Aggressive (RESTART)", "Wreckless, Chad", new ConfigDescription(` · `SainArchetypeVeryAggressiveBrains = Config.Bind(gen, "Brain names → Very aggressive (RESTART)", "GigaChad", new ConfigDescription(` · `SainTimmyExtrasEnabled = Config.Bind(gen, "Timmy: erratic extras", true, new ConfigDescription(` · `outQ(Config.Bind(section, "Main mix — Quest %",     mixQ, new ConfigDescription("Share of Quest mains for this archetype (auto-normalized against Kills + LootVa` · `outK(Config.Bind(section, "Main mix — Kills %",     mixK, new ConfigDescription("Share of Kills mains for this archetype.", new AcceptableValueRange` · `outL(Config.Bind(section, "Main mix — LootValue %", mixL, new ConfigDescription("Share of LootValue mains for this archetype.", new AcceptableValueRange` · `outMainCount(Config.Bind(section, "Main count (min, max)", mainCount, new ConfigDescription("Number of mains rolled per squad, uniform in [min..max].", null, ne` · `outExtract(Config.Bind(section, "Extract loot threshold (₽, min..max)", extract, new ConfigDescription("Rouble value that flips ExtractRequested. Rolled once pe` · `outCoverage(Config.Bind(section, "Loot coverage % (min..max)", coverage, new ConfigDescription("Per-POI pick probability (LootValue cell + scavenge sweep). 1.0 ` · `outSprint(Config.Bind(section, "Sprint propensity (0..1)", sprint, new ConfigDescription("0 = never sprint, 1 = always.", null, new ConfigurationManagerAttribut` · `outLockedDoor(Config.Bind(section, "Locked door unlock %", lockedDoor, new ConfigDescription("Probability of force-unlocking a locked door for an intermediate P` · `outMiniLoot(Config.Bind(section, "Mini-loot threshold (₽)", miniLoot, new ConfigDescription("Minimum item value the bot bothers picking up.", null, new Configur` · `outSweep(Config.Bind(section, "Scavenge sweep radius (m)", sweep, new ConfigDescription("After a loot, chain to the nearest LooseLoot/Corpse within this radius.` · `outSplinter(Config.Bind(section, "Follower splinter radius (m)", splinter, new ConfigDescription("Non-leader members spread to splinter POIs within this radius ` · `outKillsRoam(Config.Bind(section, "Kills roam duration (s, min..max)", killsRoam, new ConfigDescription("Time the squad spends roaming the Kills anchor before c` · `outTopLoot(Config.Bind(section, "Top loot cells max", topLoot, new ConfigDescription("LootValue rolls are restricted to the top-N richest cells. Smaller = more ` · `PluginGuid` · `PluginName` · `OrbitVersion` · `LogSource` · `RoamingScavs` · `VanillaGoons` · `VanillaCultists` · `VanillaBloodhounds` · `RoamingBloodhounds` · `LogLevels` · `DegradedTickrateFarIntervalSeconds` · `ObjectiveAdjustedGuardDuration` · `ObjectiveGuardDurationCut` · `AdvectionZoneRadiusScale` · `AdvectionZoneRadiusDecayScale` · `ConvergenceRadiusScale` · `MainObjectivesEnabledForPlayerScav` · `MainObjectivesCountMaxPlayerScav` · `MainObjectivesPlayerScavQuestWeight` · `MainObjectivesPlayerScavKillsWeight` · `MainObjectivesPlayerScavLootValueWeight` · `MainObjectivesEnabledForPmc` · `MainObjectivesExtractOnAllCompleted` · `MainObjectivesAttractionMagnitude` · `MainObjectivesKillsRoamForceMagnitude` · `MainObjectivesLootValueTimeoutSeconds` · `MainObjectivesCombatCallerGraceSeconds` · `MainObjectivesRoamSplinterRadius` · `TimeExtractWindowPmc` · `SyntheticVisitCooldownSeconds` · `SameFloorLootYTolerance` · `CrossFloorSplinterChance` · `HijackRuaf` · `HijackBlackDivision` · `HijackCombineSoldiers` · `SainArchetypeTimmyBrains` · `SainArchetypeCautiousBrains` · `SainArchetypeAverageBrains` · `SainArchetypeAggressiveBrains` · `SainArchetypeVeryAggressiveBrains` · `SainTimmyExtrasEnabled` · `SainTimmyMainMixQ` · `SainTimmyMainMixK` · `SainTimmyMainMixL` · `SainTimmyMainCount` · `SainTimmyExtractThreshold` · `SainTimmyLootCoverage` · `SainTimmySprintPropensity` · `SainTimmyLockedDoorProba` · `SainTimmyMiniLootThreshold` · `SainTimmyScavengeSweepRadius` · `SainTimmySplinterSearchRadius` · `SainTimmyKillsRoamDuration` · `SainTimmyTopLootCellsMax` · `SainCautiousMainMixQ` · `SainCautiousMainMixK` · `SainCautiousMainMixL` · `SainCautiousMainCount` · `SainCautiousExtractThreshold` · `SainCautiousLootCoverage` · `SainCautiousSprintPropensity` · `SainCautiousLockedDoorProba` · `SainCautiousMiniLootThreshold` · `SainCautiousScavengeSweepRadius` · `SainCautiousSplinterSearchRadius` · `SainCautiousKillsRoamDuration` · `SainCautiousTopLootCellsMax` · `SainAverageMainMixQ` · `SainAverageMainMixK` · `SainAverageMainMixL` · `SainAverageMainCount` · `SainAverageExtractThreshold` · `SainAverageLootCoverage` · `SainAverageSprintPropensity` · `SainAverageLockedDoorProba` · `SainAverageMiniLootThreshold` · `SainAverageScavengeSweepRadius` · `SainAverageSplinterSearchRadius` · `SainAverageKillsRoamDuration` · `SainAverageTopLootCellsMax` · `SainAggressiveMainMixQ` · `SainAggressiveMainMixK` · `SainAggressiveMainMixL` · `SainAggressiveMainCount` · `SainAggressiveExtractThreshold` · `SainAggressiveLootCoverage` · `SainAggressiveSprintPropensity` · `SainAggressiveLockedDoorProba` · `SainAggressiveMiniLootThreshold` · `SainAggressiveScavengeSweepRadius` · `SainAggressiveSplinterSearchRadius` · `SainAggressiveKillsRoamDuration` · `SainAggressiveTopLootCellsMax` · `SainVeryAggressiveMainMixQ` · `SainVeryAggressiveMainMixK` · `SainVeryAggressiveMainMixL` · `SainVeryAggressiveMainCount` · `SainVeryAggressiveExtractThreshold` · `SainVeryAggressiveLootCoverage` · `SainVeryAggressiveSprintPropensity` · `SainVeryAggressiveLockedDoorProba` · `SainVeryAggressiveMiniLootThreshold` · `SainVeryAggressiveScavengeSweepRadius` · `SainVeryAggressiveSplinterSearchRadius` · `SainVeryAggressiveKillsRoamDuration` · `SainVeryAggressiveTopLootCellsMax` · `UntarPluginGuid` · `RuafPluginGuid` · `BlackDivPluginGuid` · `IsbPluginGuid` · `CombineSoldiersPluginGuid` · `essentials` · `general` · `takeover` · `playerScav` · `mainSetup` · `mainTune` · `zones` · `poiGuard` · `perf` · `BindSainPersonalityConfigs` · `timmy` · `cautio` · `averag` · `aggres` · `veryag` · `BindArchetype` · `AdvectionZoneParametersChanged` · `ConvergenceParametersChanged`

### `Log`

`DebugEnabled` · `Info` · `Always` · `Warning` · `Error`

### `DebugMessageHandler`

`_sb` · `GetText` · `AppendLiteral` · `AppendFormatted`

### `ConfigBundle`

`_filePath` · `Value` · `Reload`

### `ConfigurationManagerAttributes`

`ShowRangeAsPercent` · `CustomDrawer` · `CustomHotkeyDrawer` · `CustomHotkeyDrawerFunc` · `Browsable` · `Category` · `DefaultValue` · `HideDefaultButton` · `HideSettingName` · `Description` · `DispName` · `Order` · `ReadOnly` · `IsAdvanced` · `ObjToStr` · `StrToObj`

### `Range`

`Zero` · `ZeroOne` · `Min` · `Max` · `SampleGaussian` · `SampleUniform`

### `WaypointConfig`

`MapGeometries` · `MapZones` · `DefaultConvergenceFor`

### `MapGeometry`

`Min` · `Max` · `CellSize`

### `MapZone`

`BuiltinZones` · `CustomZones`

### `Convergence`

`Radius` · `Force` · `Enabled`

### `BuiltinZone`

`Radius` · `Force` · `Decay`

### `CustomZone`

`Position` · `Radius` · `Force` · `Decay`

### `Defaults`

`MapGeometries` · `MapZones` · `Vector2`

### `OrbitManager`

`RegisterComponentsDelegate` · `RegisterActionsDelegate` · `RegisterStrategiesDelegate` · `OnRegisterAgentComponents` · `OnRegisterSquadComponents` · `OnRegisterStrategies` · `MapId` · `Waypoints` · `AgentData` · `SquadData` · `NavJobExecutor` · `MovementSystem` · `LookSystem` · `WaypointSystem` · `DoorSystem` · `SquadRegistry` · `_botRoster` · `_liveAgents` · `EmergencyExtractExfilProximitySqr` · `EmergencyExtractStuckMoveRadiusSqr` · `EmergencyExtractStuckSeconds` · `_emergencyExtractDespawn`

### `BotRoster`

`_agents` · `AddAgent`

### `SquadRegistry`

`_squadIdMap` · `AddAgent` · `AddNewSquad` · `SainResolveTimeoutSeconds` · `AnyMemberActive` · `IsPmcRole`

### `DefinitionRegistry`

`_defs` · `Values`

### `BaseTaskManager`

`RemoveEntity` · `ToString`

### `ActionManager`

`PickTasks`

### `StrategyManager`

`PickTasks`

### `OrbitTelemetry`

`IsAvailable` · `MainObjectivesRevision` · `GetBotObjective` · `GetFieldSnapshot` · `GetMainObjectivesSnapshot`

### `OrbitBotObjective`

`Status` · `Category` · `IsLeader` · `ObjectiveX` · `ObjectiveY` · `ObjectiveZ` · `ExtractReason`

### `OrbitFieldSnapshot`

`GridCols` · `GridRows` · `WorldMinX` · `WorldMinZ` · `CellSize` · `Advection` · `Zones`

### `OrbitFieldCell`

`X` · `Y` · `Fx` · `Fz`

### `OrbitFieldZone`

`X` · `Y` · `Radius` · `Force` · `Decay`

### `OrbitSquadMainObjectives`

`SquadId` · `MemberProfileIds`

### `OrbitMainObjective`

`Type` · `CellX` · `CellY` · `X` · `Y` · `Completed` · `KillsRoamStartedAt` · `KillsRoamTargetDuration` · `LootValueEnteredAt` · `LootValueTotal` · `LootValueInterrupted` · `QuestTriggerId` · `QuestTitle`

### `IdleAction`

`Start` · `Stop` · `Update`

### `OrbitBrainLayer`

`_sainCombatEndedAt` · `_lastIsActive` · `_lastIsActiveDiagAt` · `_excludedRoleSubstrings` · `_vanillaScavs` · `_vanillaGoons` · `_vanillaCultists` · `_vanillaRaiders` · `_vanillaBloodhounds` · `AddExcludedRoleSubstring` · `SetVanillaScavExclusion` · `SetVanillaGoonExclusion` · `SetVanillaCultistExclusion` · `SetVanillaRaiderExclusion` · `SetVanillaBloodhoundExclusion`

### `VersionLabelPatch`

`ModName` · `GetTargetMethod` · `Prefix`

### `BypassGate`

`ShouldBypassForOrbitBot`

### `AssaultEnemyFarBypassPatch`

`GetTargetMethod`

### `ExfilLayerBypassPatch`

`GetTargetMethod`

### `PtrlBirdEyeBypassPatch`

`GetTargetMethod`

### `TaskAssignment`

`Ordinal`

### `BaseTask`

`Deactivate` · `ToString`

### `Task`

`ActiveEntities` · `_entitySet` · `Activate` · `Deactivate`
