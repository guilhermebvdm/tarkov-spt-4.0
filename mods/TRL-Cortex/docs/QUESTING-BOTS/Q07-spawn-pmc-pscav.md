---
title: QuestingBots — Q07 — Spawn de PMC e scav de jogador
mod: QuestingBots 0.11.0
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (formato profundo)
---

# QuestingBots — Q07 — Spawn de PMC e scav de jogador

> Fonte: `mods/SPTQuestingBots/original` (caminhos relativos a essa pasta). Lista: [`Q07-lista-arquivos.txt`](Q07-lista-arquivos.txt). Inventário: [`Q07-inventario-membros.md`](Q07-inventario-membros.md) (29 arquivos, 2920 linhas, 30 tipos).
> Liga com: Q03 (grupo), Q06 (pontos de nascimento), bloco 6a (APBS, ABPS e TRL-DynamicSpawn), perguntas §9.
> O Cortex não copia código: aqui estudamos a lógica. **O Cortex não faz spawn** (perguntas §9). O bloco serve para saber o que a IA precisa de quem faz.

## 1. Resumo em linguagem simples

- **Bots prontos antes da raid.** O mod gera os perfis durante a carga e só ativa os bots depois. A partida espera a geração terminar, com a barra de progresso na tela.
- **PMC no começo, scav de jogador ao longo da raid.** Cada um tem um gerador, e os dois partem da mesma base. Outro mod pode registrar o próprio gerador.
- **Nasce longe de todos:** escolhe o ponto de nascimento mais distante dos jogadores. A checagem é só de distância, sem olhar quem vê.
- **Bots gerados contam como humanos para o spawn do jogo.** Assim, scav comum não nasce em cima de um PMC, e o PMC não ocupa o limite de bots.
- **Scavs limitados:** no máximo 15 vivos, nascimento mais lento depois dos 10 primeiros, e distância mínima de quem conta como humano.
- **Grupo protegido:** membros de um grupo nunca viram inimigos entre si. Isso esclarece a dúvida da aliança pela metade do Q03.
- **Ferramenta útil para nós:** o exemplo do mod cria, com uma tecla, um bot de teste parado na sua frente. É o que o passo 1 do motor próprio precisa.
- **Defeitos:** scav de jogador usa a distância da Factory em todos os mapas, a checagem final dele ignora humanos, e falta um `return` no limite de scavs.

## 2. Respostas às perguntas do bloco

1. **Como cria PMC e scav de jogador?** §3 e §4.
2. **O que o Cortex precisa saber antes de estudar o spawn no bloco 6a?** §8, com a lista de perguntas.

## 3. A base — `BotGenerator`, `ActivateBotMethodsWrapper` e `BotSpawnInfo`

`BotGenerator` (`Client/Components/Spawning/BotGenerator.cs:20`) é a base. Cada tipo diz quantos bots, como gera um grupo e onde nasce. `RegisterBotGenerator` (`Client/Components/Spawning/BotGenerator.cs:125`) é público, então outro mod pode somar um gerador.

**Duas etapas:**

1. **Gerar, na carga.** `RunBotGenerationTasks` (`Client/Components/Spawning/BotGenerator.cs:390`) roda os geradores em sequência. `GenerateBotGroup` (`Client/Components/Spawning/BotGenerator.cs:475`) pede os perfis e guarda o grupo pronto.
2. **Ativar, na raid.** A cada 50 ms, cada gerador vê se pode soltar um grupo. `spawnBotGroups` (`Client/Components/Spawning/BotGenerator.cs:584`) respeita o limite de vivos e a janela de tempo, e `SpawnBots` (`Client/Components/Spawning/BotGenerator.cs:688`) ativa o grupo (`ActivateBot`, `Client/Components/Spawning/BotGenerator.cs:706`).

Gerar antes tira da raid o trabalho pesado. É uma boa prática para quem spawna.

**Grupo.** `ActivateBotMethodsWrapper` (`Client/Components/Spawning/BotGenerator.cs:715`) cria um `BotsGroup` próprio para o grupo. `BotSpawnInfo` (`Client/Models/BotSpawnInfo.cs:16`) espera todos ativarem e só então nomeia o chefe (`WaitForFollowersAndSetBoss`, `Client/Models/BotSpawnInfo.cs:94`). O primeiro perfil é o chefe. `SeparateBotOwner` (`Client/Models/BotSpawnInfo.cs:123`) sustenta a saída de um bot do grupo (Q03).

Usa métodos ofuscados por nome: `method_4` (`Client/Components/Spawning/BotGenerator.cs:748`) e `method_11` (`Client/Components/Spawning/BotGenerator.cs:768`). Mais casos de Q2-C11.

⚠️ **Laço sem limite.** `GenerateBotGroup` repete até vir o número certo de perfis, sem teto. Se o servidor nunca devolver esse número, a geração não termina, e a partida fica esperando. Pela leitura, sem caso visto.

## 4. PMC e scav de jogador — `PMCGenerator`, `PScavGenerator` e `PScavProfilePatch`

| | PMC | Scav de jogador |
|---|---|---|
| Classe | `PMCGenerator` (`Client/Components/Spawning/PMCGenerator.cs:15`) | `PScavGenerator` (`Client/Components/Spawning/PScavGenerator.cs:15`) |
| Quantos | Entre o mínimo e o máximo de jogadores do mapa (`getPMCCount`, `Client/Components/Spawning/PMCGenerator.cs:140`) | 1,5 vez o máximo de jogadores |
| Quando | Início, com grupos menores em raid encurtada | Agenda ao longo da raid (`createBotSpawnSchedule`, `Client/Components/Spawning/PScavGenerator.cs:160`) |
| Tamanho do grupo | 1: 40%, 2: 30%, 3: 22%, 4: 5%, 5: 3% | 1: 75%, 2: 16%, 3: 5%, 4: 3%, 5: 1% |
| Vivos ao mesmo tempo | 4 a 9, por mapa | Divide o mesmo limite, depois dos PMCs |
| Distância de jogadores | 25 m no início, 75 m na raid | Igual, com o defeito abaixo |

Lado do PMC: sorteado por grupo (`CurrentUSECChance`, `Client/Components/Spawning/PMCGenerator.cs:76`). Scav de jogador: pedido como scav comum, com um aviso ligado (`ForcePScavs`, `Client/Components/Spawning/PScavGenerator.cs:99`), e `PScavProfilePatch` (`Client/Patches/PScavProfilePatch.cs:13`) escolhe o perfil certo.

**Onde nasce.** `GetSpawnPositionsForBotGroup` (`Client/Components/Spawning/PMCGenerator.cs:90`) junta as posições a evitar, tira os pontos próximos, pega o mais distante de todos (Q06 §4) e reserva os pontos usados (`PendingSpawnPoints`, `Client/Components/Spawning/PMCGenerator.cs:135`). Grupos que nascem juntos não caem no mesmo lugar.

**Não olha quem vê.** A regra é só de distância. Nenhuma checagem de linha de visão.

⚠️ **Distância errada no scav de jogador.** `MinDistanceFromPlayersDuringRaidFactory` (`Client/Components/Spawning/PScavGenerator.cs:113`) é usado em todos os mapas, então a exclusão é de 40 m, e não de 80 m. A checagem final usa `AreAnyPositionsCloseToAnyGeneratedBots` (`Client/Components/Spawning/PScavGenerator.cs:147`), que só olha bots gerados. O PMC usa `AreAnyPositionsCloseToOtherPlayers` (`Client/Components/Spawning/PMCGenerator.cs:127`), que inclui humanos. Com poucos pontos livres, scav de jogador pode nascer mais perto de você do que a configuração diz.

**Pequeno:** o sorteio de horário nunca escolhe a última entrada (`possibleSpawnTimes`, `Client/Components/Spawning/PScavGenerator.cs:206`).

## 5. Início da raid — `GameStartPatch`, `HeadlessGameStartPatch`, `TimeHasComeScreenClassChangeStatusPatch`, `TryLoadBotsProfilesOnStartPatch`, `ActivateBossesByWavePatch` e `InitBossSpawnLocationPatch`

`GameStartPatch` (`Client/Patches/Spawning/GameStartPatch.cs:18`) acrescenta uma espera no início da partida (`WaitForBotGenerators`, `Client/Patches/Spawning/GameStartPatch.cs:92`). `TimeHasComeScreenClassChangeStatusPatch` (`Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:11`) mostra o progresso na tela de carga. `HeadlessGameStartPatch` (`Client/Patches/Spawning/HeadlessGameStartPatch.cs:20`) faz o mesmo no headless, antes de liberar os jogadores.

`TryLoadBotsProfilesOnStartPatch` (`Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:15`) espera os pedidos de perfil do próprio jogo terminarem. Boa regra: não disputar com o jogo durante a carga. A lista dele nunca é limpa (`GenerateBotsTasks`, `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:50`), e cresce a cada raid, mais um estático fora da limpeza.

**Chefes.** `ActivateBossesByWavePatch` (`Client/Patches/Spawning/ActivateBossesByWavePatch.cs:15`) segura as ondas de chefe durante a espera e as solta depois. `shouldSuppressBossWave` (`Client/Patches/Spawning/ActivateBossesByWavePatch.cs:50`) limita a 14 chefes e 10 rogues iniciais, para sobrar lugar para outros bots. `InitBossSpawnLocationPatch` (`Client/Patches/Spawning/InitBossSpawnLocationPatch.cs:14`) conta os chefes iniciais, mas só se a opção de chefes primeiro estiver ligada, e ela vem desligada.

## 6. Bots que contam como humanos — `BotDiedPatch`, `ExceptAIPatch`, `GetListByZonePatch`, `TryToSpawnInZoneAndDelayPatch`, `TrySpawnFreeAndDelayPatch`, `ScavSpawnBlockReason`, `NonWavesSpawnScenarioCreatePatch`, `SpawnPointIsValidPatch` e `BotsControllerStopPatch`

**A ideia central.** `ShouldPlayerBeTreatedAsHuman` (`Client/Helpers/BotBrainHelpers.cs:361`) diz que bot gerado pelo mod conta como humano. Três patches aplicam isso ao spawn do jogo:

- `ExceptAIPatch` (`Client/Patches/Spawning/Advanced/ExceptAIPatch.cs:15`): o sistema de spawn enxerga esses bots como jogadores (`ExceptAI`, `SpawnSystemClass.cs:889`). Scav comum evita nascer perto deles.
- `BotDiedPatch` (`Client/Patches/Spawning/Advanced/BotDiedPatch.cs:13`): a morte deles não mexe nos contadores de bots do jogo.
- `GetListByZonePatch` (`Client/Patches/Spawning/Advanced/GetListByZonePatch.cs:13`): eles saem da lista de bots por zona.

Com isso, o PMC se comporta como jogador para o resto do jogo, e o limite de scavs não é consumido. Custo: cada consulta monta de novo a lista de todos os perfis gerados. Não medido.

`TryToSpawnInZoneAndDelayPatch` (`Client/Patches/Spawning/Advanced/TryToSpawnInZoneAndDelayPatch.cs:15`) só registra no log.

**Limites de scav.** `TrySpawnFreeAndDelayPatch` (`Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:16`) bloqueia pelos motivos de `ScavSpawnBlockReason` (`Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:20`):

| Regra | Padrão |
|---|---|
| Vivos ao mesmo tempo | 15 |
| Limite de ritmo começa depois de | 10 scavs |
| Ritmo permitido | 2,5 por minuto |
| Espera ao bloquear | 180 s |

`NonWavesSpawnScenarioCreatePatch` (`Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:15`) guarda o histórico, limpo pelo `BotsControllerStopPatch` da pasta `ScavLimits`, que tem o mesmo nome do patch citado no Q01. `SpawnPointIsValidPatch` (`Client/Patches/Spawning/ScavLimits/SpawnPointIsValidPatch.cs:17`) recusa ponto a menos de 10% do tamanho do mapa de quem conta como humano. A proporção se adapta ao mapa, em vez de um número fixo. Boa ideia.

⚠️ **Falta um `return`.** No caso de limite zero na Factory, o código chama `allowSpawn` (`Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:84`) e segue em frente. O scav é contado duas vezes, e o limite de ritmo roda do mesmo jeito.

**Risco:** `HumanAndSimulatedPlayers` (`Client/Patches/Spawning/ScavLimits/SpawnPointIsValidPatch.cs:51`) dá erro se ninguém contar como humano. Caso raro.

## 7. Hostilidade e chefe — `AddEnemyPatch`, `BotsGroupIsPlayerEnemyPatch`, `GetAllBossPlayersPatch` e `SetNewBossPatch`

`BotsGroupIsPlayerEnemyPatch` (`Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:18`) garante que membros do grupo não sejam inimigos (`ContainsProfile`, `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:76`), e troca a regra de semelhança do jogo: só vale entre dois scavs. Por isso PMCs do mesmo lado podem se enfrentar.

`AddEnemyPatch` (`Client/Patches/Spawning/AddEnemyPatch.cs:16`) impede que matar um PMC gerado torne você inimigo do grupo por essa causa (`pmcBossKill`, `Client/Patches/Spawning/AddEnemyPatch.cs:46`).

`GetAllBossPlayersPatch` (`Client/Patches/Spawning/GetAllBossPlayersPatch.cs:12`) limita a lista de jogadores-chefe aos humanos.

**Morte do chefe.** No jogo, a troca sorteia um seguidor de mesmo papel (`method_0`, `BossGroup.cs:18`). `SetNewBossPatch` (`Client/Patches/Spawning/SetNewBossPatch.cs:15`) limpa o chefe antigo dos seguidores e acerta quem assumiu.

**Esclarece a aliança pela metade (Q03 §7).** Ao separar, o novo grupo classifica os jogadores por essa regra. O cache do bot ainda aponta para o grupo antigo (`botSpawnInfoCache`, `Client/Components/Spawning/BotGenerator.cs:46`), então os ex-colegas seguem protegidos desse lado. O risco fica no outro: o grupo antigo já não tem o perfil do bot que saiu e pode tratá-lo como inimigo. Funciona meio por acaso. Sem teste em jogo.

## 8. O que o Cortex precisa saber

O Cortex não spawna, mas a IA depende de como o bot nasce.

**O que o Cortex deve exigir de quem spawna, pela API:**

| Precisa | Por quê |
|---|---|
| Saber quem é chefe e quem é seguidor | Espelhar o grupo do jogo (Q3-C7) funciona com qualquer gerador |
| Grupo fechado | Sem isso, bot de fora entra no grupo (Q3-C6) |
| Membro do grupo nunca inimigo | Mesmo depois de sair, sem depender de cache |
| Saber o tipo do bot | PMC, scav de jogador, scav ou chefe |
| Nada de bot ativo sem perfil pronto | O Cortex nasce com o bot |

**Perguntas para levar ao bloco 6a (APBS, ABPS e TRL-DynamicSpawn):**

1. Como eles formam grupo e nomeiam chefe?
2. Algum deles trata PMC como humano para o spawn?
3. Alguém olha linha de visão ao nascer?
4. Como fica a hostilidade entre PMCs do mesmo lado?
5. Geram antes ou durante a raid?
6. O que acontece com o limite de bots?

**Último recurso de bot preso (perguntas §11).** Usa a mesma lógica de "ponto mais distante", com a proporção do mapa como raio de segurança e os filtros do Q06. Essa parte é do Cortex, porque move um bot que já existe.

## 9. Exemplo de gerador — `TestBotGenerator`, `ParalyzeLayer`, `ParalyzeAction`, `QuestingBotsCustomBotGenExamplePlugin` e `LoggingController`

`TestBotGenerator` (`Interop/Client-CustomBotGenExample/TestBotGenerator.cs:12`) cria um bot 5 m à sua frente quando você aperta F5. `ParalyzeLayer` (`Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:13`) o deixa parado, com camada de prioridade 999, usando `ParalyzeAction` (`Interop/Client-CustomBotGenExample/ParalyzeAction.cs:11`). `QuestingBotsCustomBotGenExamplePlugin` (`Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:17`) registra tudo.

**Serve de modelo.** O passo 1 do motor próprio precisa de 1 bot sob controle, perto de você, sem o resto da IA. Uma ferramenta de teste do Cortex, feita do zero, teria essa forma: tecla, bot à frente, e uma camada que só deixa o motor rodar.

## 10. FIKA

- **Só no host.** O gerador nasce junto com o controlador de bots, que o FIKA só inicia no host (Q04 §8).
- **Headless tratado:** o mod segura os jogadores até a geração acabar.
- **Host comum em coop:** não conferi se a espera do `GameStartPatch` vale para o jogo do FIKA.

## 11. Diferenças dos forks

O `modded` é igual ao `original` nos 29 arquivos.

## 12. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| Q7-C1 | Gerar perfis na carga e ativar na raid. | Levar ao bloco 6a: é trabalho de quem spawna. |
| Q7-C2 | Gerador como base pública e extensível. | Levar ao bloco 6a. |
| Q7-C3 | Bots simulados contam como humanos para o spawn do jogo. | Levar ao bloco 6a: decidir onde isso mora. |
| Q7-C4 | Raio de segurança como fração do mapa. | **Aproveitar a lógica** no último recurso (perguntas §11). |
| Q7-C5 | Ritmo e teto de scavs. | Levar ao bloco 6a. |
| Q7-C6 | Espera na carga, com progresso e caminho para o headless. | **Aproveitar a lógica** se o Cortex precisar preparar algo antes da raid. |
| Q7-C7 | Membro do grupo nunca é inimigo. | **Aproveitar a lógica**, por regra explícita, sem depender de cache. |
| Q7-C8 | Contrato com quem spawna (§8). | Definir na API do Cortex (perguntas §9). |
| Q7-C9 | Bot de teste com tecla e camada que o segura. | **Aproveitar a lógica** na ferramenta de teste do motor (perguntas §15). |
| Q7-C10 | Distância da Factory em todo mapa, e checagem final sem humanos. | Levar ao bloco 6a: conferir o erro no DynamicSpawn. |
| Q7-C11 | Laço de geração sem limite. | Evitar: toda espera tem saída (OO7). |
| Q7-C12 | Lista estática que cresce a cada raid. | Evitar: cumprir OO8. |
| Q7-C13 | Falta de `return` que conta duas vezes. | Evitar: teste das regras de limite. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `PScavProfilePatch`

`.GetMethod("GetNewProfile", new Type[] { typeof(BotCreationDataClass), typeof(bool) })` · `targetType` · `profileListField` · `GetTargetMethod` · `PatchPrefix`

### `ActivateBossesByWavePatch`

`typeof(BotsController).GetMethod(` · `GetTargetMethod` · `PatchPrefix`

### `AddEnemyPatch`

`typeof(BotsGroup).GetMethod(nameof(BotsGroup.AddEnemy), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPrefix`

### `BotDiedPatch`

`typeof(BotSpawner).GetMethod(nameof(BotSpawner.BotDied), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPrefix`

### `ExceptAIPatch`

`.GetMethod(methodName, BindingFlags.Public \| BindingFlags.Static)` · `GetTargetMethod` · `PatchPrefix`

### `GetListByZonePatch`

`typeof(BotsClass).GetMethod(nameof(BotsClass.GetListByZone), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPostfix`

### `TryToSpawnInZoneAndDelayPatch`

`typeof(BotSpawner).GetMethod(nameof(BotSpawner.TryToSpawnInZoneAndDelay), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPostfix`

### `BotsGroupIsPlayerEnemyPatch`

`typeof(BotsGroup).GetMethod(nameof(BotsGroup.IsPlayerEnemy), BindingFlags.Public \| BindingFlags.Instance)` · `typeof(BotsGroup).GetMethod(nameof(BotsGroup.IsSuitable), BindingFlags.Public \| BindingFlags.Instance)` · `typeof(BotsGroupIsPlayerEnemyPatch).GetMethod(nameof(ShouldAlwaysBeAllies), BindingFlags.NonPublic \| BindingFlags.Static)` · `GetTargetMethod` · `PatchTranspiler` · `ShouldAlwaysBeAllies` · `PatchPrefix` · `PatchPostfix`

### `GameStartPatch`

`typeof(BaseLocalGame` · `IsDelayingGameStart` · `missedBossWaves` · `wavesSpawnScenarioField` · `GetTargetMethod` · `PatchPostfix` · `ClearMissedWaves` · `AddMissedBossWave` · `addDebugMessageAfterEnumerator` · `spawnMissedWavesCoroutine` · `SpawnMissedWaves` · `waitIterationDuration` · `WriteSpawnMessages`

### `GetAllBossPlayersPatch`

`typeof(BotSpawner).GetMethod(nameof(BotSpawner.GetAllBossPLayers), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPrefix`

### `BotsControllerStopPatch`

`typeof(BotsController).GetMethod(nameof(BotsController.StopGettingInfo), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPrefix`

### `SpawnPointIsValidPatch`

`.GetMethod(` · `GetTargetMethod` · `PatchPostfix`

### `TrySpawnFreeAndDelayPatch`

`typeof(BotSpawner).GetMethod(nameof(BotSpawner.TrySpawnFreeAndDelay), BindingFlags.Public \| BindingFlags.Instance)` · `nextRetryTimeDelayField` · `scavRoles` · `GetTargetMethod` · `PatchPrefix` · `isNormalScavProfile` · `blockSpawn` · `logScavSpawnRate`

### `TimeHasComeScreenClassChangeStatusPatch`

`.GetMethod(nameof(MatchmakerPlayerControllerClass.UpdateMatchingStatus), BindingFlags.Public \| BindingFlags.Instance)` · `instance` · `previousText` · `previousProgress` · `isOverridingText` · `GetTargetMethod` · `PatchPostfix` · `RestorePreviousStatus` · `checkForInstances` · `changeStatus`

### `QuestingBotsCustomBotGenExamplePlugin`

`BrainManager.AddCustomLayer(typeof(ParalyzeLayer), allBrains.ToStringList(), 999);` · `Enabled = Config.Bind("Main", "Enabled", true, "Allow test bots to spawn");` · `SpawnBotKey = Config.Bind("Main", "Key for Spawning Test Bots", new KeyboardShortcut(KeyCode.F5),` · `MaxAliveBots = Config.Bind("Main", "Max Alive Test Bots", 1,` · `Enabled` · `SpawnBotKey` · `MaxAliveBots` · `Awake` · `addConfigOptions` · `enableParalysis`

### `BotGenerator`

`IsSpawningBots` · `BotTypeName` · `HasGeneratedBots` · `MaxGeneratedBots` · `GeneratedBotCount` · `WaitForInitialBossesToSpawn` · `MaxAliveBots` · `RetryTimeSeconds` · `PendingSpawnPoints` · `retrySpawnTimer` · `updateTimer` · `random` · `RemainingBotGenerators` · `CurrentBotGeneratorProgress` · `CurrentBotGeneratorType` · `botGenerationTask` · `botGeneratorList` · `registeredBotGenerators` · `botSpawnInfoCache` · `SpawnedGroupCount` · `RemainingGroupsToSpawnCount` · `HasRemainingSpawns` · `GetBotGroups` · `MaxBotsToGenerate` · `GeneratorProgress` · `GetMaxGeneratedBots` · `GetNumberOfBotsAllowedToSpawn` · `CanSpawnBots` · `GenerateBotGroupTask` · `GetSpawnPositionsForBotGroup` · `Init` · `Awake` · `awake_Internal` · `Refresh` · `Update` · `update_Internal` · `Clear` · `PlayerWantsBotsInRaid` · `IsPositionCloseToAnyGeneratedBots` · `AreAnyPositionsCloseToAnyGeneratedBots` · `GetAllGeneratedBotProfileIDs` · `GetAllGeneratedBotProfiles` · `AreAnyPositionsCloseToGeneratedBots` · `IsPositionCloseToGeneratedBots` · `GetGeneratedBotProfileIDs` · `GetGeneratedBotProfiles` · `TryGetBotGroup` · `AddNewBotGroup` · `TryGetBotGroupFromAnyGenerator` · `GetSpawnGroupMembers` · `AllowedToSpawnBots` · `HaveInitialBossWavesSpawned` · `AliveBots` · `CanSpawnAdditionalBots` · `BotsAllowedToSpawnForGeneratorType` · `RemainingBotsToSpawn` · `runBotGenerationTasks` · `waitForEFTBotPresetGenerator` · `generateAllBotsTask` · `GetBotDifficulty` · `BotsAllowedToSpawnInCurrentLocation` · `SetMaxAliveBots` · `GetMinSpawnDistanceFromOtherPlayers` · `GetClosestCorePoint`

### `ActivateBotMethodsWrapper`

`group` · `botSpawnInfo` · `setBossAction` · `stopWatch` · `GetGroupAndSetEnemies` · `CreateBotCallback`

### `PMCGenerator`

`random` · `Init` · `Refresh` · `CanSpawnBots` · `GetNumberOfBotsAllowedToSpawn` · `GetMaxGeneratedBots` · `GenerateBotGroupTask`

### `PScavGenerator`

`random` · `botSpawnSchedule` · `Init` · `Refresh` · `GetMaxGeneratedBots` · `CanSpawnBots` · `GetNumberOfBotsAllowedToSpawn` · `GenerateBotGroupTask`

### `BotSpawnInfo`

`Data` · `HasSpawnStarted` · `IsInitialSpawn` · `RaidETRangeToSpawn` · `GeneratedBotCount` · `RemainingBotsToSpawn` · `HaveAllBotsSpawned` · `AreAllAliveBotsActive` · `SpawnedBots` · `StartSpawn` · `GetGeneratedProfiles` · `ContainsProfile` · `ShouldBotBeBoss` · `AddBotOwner` · `SetNewBoss`

### `HeadlessGameStartPatch`

`GetTargetMethod` · `PatchPostfix`

### `InitBossSpawnLocationPatch`

`GetTargetMethod` · `PatchPostfix`

### `NonWavesSpawnScenarioCreatePatch`

`MostRecentNonWavesSpawnScenario` · `spawnedScavTimes` · `TotalSpawnedScavs` · `GetTargetMethod` · `PatchPostfix` · `Clear` · `AddSpawnedScavs` · `GetSpawnedScavCount`

### `SetNewBossPatch`

`GetTargetMethod` · `PatchPrefix` · `PatchPostfix`

### `TryLoadBotsProfilesOnStartPatch`

`RemainingBotGenerationTasks` · `GetTargetMethod` · `PatchPrefix` · `PatchPostfix`

### `LoggingController`

`Logger` · `LogInfo` · `LogWarning` · `LogError`

### `ParalyzeAction`

`baseAction` · `Start` · `Stop` · `Update`

### `ParalyzeLayer`

`isEnabled` · `WasBotSpawnedByGenerator` · `GetName` · `GetNextAction` · `IsCurrentActionEnding` · `IsActive`

### `TestBotGenerator`

`DistanceToSpawnFromMainPlayer` · `BotsToCache` · `locationData` · `botSpawnKeyPressed` · `Init` · `setMaxAliveBots` · `Refresh` · `GetMaxGeneratedBots` · `GetNumberOfBotsAllowedToSpawn` · `CanSpawnBots` · `didUserRequestABotSpawn` · `GenerateBotGroupTask` · `GetSpawnPositionsForBotGroup`
