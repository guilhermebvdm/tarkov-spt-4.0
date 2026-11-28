---
title: Bloco 6a — B01 — ABPS
mod: ABPS 2.0.19 (acidphantasm-botplacementsystem)
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (bloco curto)
---

# Bloco 6a — B01 — ABPS

> Fonte: `mods/botplacementsystem-csharp-2.0.19` (caminhos relativos a essa pasta). Lista: [`B01-lista-arquivos.txt`](B01-lista-arquivos.txt). Inventário: [`B01-inventario-membros.md`](B01-inventario-membros.md).
> Escopo: **só o que afeta os bots.** Ficaram de fora o painel web, a tela de configuração e as ferramentas de depuração.
> Liga com: [D01](D01-dynamicspawn.md), [Q07 §8](../QUESTING-BOTS/Q07-spawn-pmc-pscav.md) (as seis perguntas), perguntas §9, §11 e §18.
> Licença CC BY-NC-ND, que não permite obra derivada. Aqui só estudamos a lógica, e o Cortex escreve código próprio.

## 1. Resumo em linguagem simples

- **Plano feito antes da raid.** O servidor monta a lista de quem vai nascer e quando. O cliente só escolhe o lugar na hora.
- **PMC nasce como um chefe do jogo**, com escolta, e de preferência nos pontos de início dos jogadores.
- **Todo mundo conta para a distância.** O ponto precisa ficar longe de humanos e de bots, com distâncias diferentes para PMC e scav. É o contrário do DynamicSpawn, que só olha humanos.
- **Não olha a visão do jogador.** Só distância.
- **Grupo bem resolvido.** Cada líder abre um grupo só dele, e o mod guarda uma lista própria de quem é de quem. É como dar crachá a cada esquadrão antes de entrar no prédio.
- **PMC contra PMC é regra do mod:** quem não é do grupo é inimigo, mesmo sendo do mesmo lado.
- **Não teleporta. Apaga.** A opção vem desligada, mas, ligada, remove o bot distante sem olhar se alguém o vê.
- **Melhor lição para o Cortex:** a regra de grupo e a reserva de lugar. **Pior lição:** copiar métodos internos do jogo para mudar um detalhe.

## 2. Respostas às seis perguntas (Q07 §8)

| # | Pergunta | Resposta |
|---|---|---|
| 1 | Como formam grupo e nomeiam chefe? | Pela via de chefe do jogo. Cada líder abre grupo novo, e o seguidor acha o líder pelo perfil (§5). |
| 2 | Trata PMC como humano para o spawn? | **Só na distância:** PMC bot e PMC humano ficam na mesma lista. Para o jogo, ele continua sendo bot (§4). |
| 3 | Olha linha de visão ao nascer? | **Não.** Só distância e colisão do ponto (§4). |
| 4 | Hostilidade entre PMCs do mesmo lado? | **São inimigos**, a menos que sejam do mesmo grupo (§6). |
| 5 | Geram antes ou durante a raid? | O plano nasce antes, no servidor. Os bots nascem durante, com PMCs no começo (§3). |
| 6 | O que acontece com o limite de bots? | Limite por mapa, com folga para PMC: scav para antes do teto (§3). |

## 3. Plano e limite

**Servidor.** `ConfigureInitialData` (`Server/Controllers/MapSpawns.cs:55`) apaga as ondas do mapa e grava o plano do mod. `RebuildMap` (`Server/Controllers/MapSpawns.cs:174`) refaz o plano depois de cada raid, para variar.

**PMC.** `GenerateStartingPmcWaves` (`Server/Controllers/PmcSpawns.cs:117`) sorteia quantos PMCs começam a raid e em que grupos. `GeneratePmcWaves` (`Server/Controllers/PmcSpawns.cs:43`) cria ondas ao longo da raid, desligadas no padrão. Cada PMC entra na lista como um chefe, e os colegas entram como escolta.

**Scav.** `GetLateStartMapData` (`Server/Controllers/ScavSpawns.cs:44`) reduz os scavs iniciais quando a raid começa tarde, e `AdjustWaves_Patch` (`Server/Patches/AdjustWaves_Patch.cs:17`) aplica isso. No cliente, `NonWavesSpawnSystemPatch` (`Client/Patches/NonWavesSpawnSystemPatch.cs:14`) troca o gerador contínuo do jogo.

**Limite.** `SetMaxBotCountPatch` (`Client/Patches/SetMaxBotCountPatch.cs:9`) grava o teto do mapa. `SoftCap` (`Client/Patches/NonWavesSpawnSystemPatch.cs:71`) para os scavs 3 vagas antes do teto, para sobrar lugar para PMC. Há também um limite de 2 scavs por zona, em `GetValidBotZone` (`Client/Patches/NonWavesSpawnSystemPatch.cs:188`).

**Zonas quentes.** `MapHotSpots` (`Client/Utils/Utility.cs:37`) lista zonas disputadas por mapa, onde scavs podem nascer mais perto e em maior número. Vem desligado.

**Scav de jogador.** `IsPlayers` (`Client/Patches/NonWavesSpawnSystemPatch.cs:106`) é marcado por sorteio, mas nenhum código do jogo lê esse campo (`IsPlayers`, `BotWaveDataClass.cs:16`). O plugin do SPT não está em `references/`, então não dá para afirmar que a opção não faz nada. Fica para o bloco do SPT.

**Chefes.** `BossSpawnScenarioSpawnProgressPatch` (`Client/Patches/BossSpawnScenarioSpawnProgressPatch.cs:10`) muda a chance de cada chefe conforme ele apareceu ou não na raid anterior. Não afeta a IA.

## 4. Onde nasce

**PMC.** `PmcSpawnHookPatch` (`Client/Patches/PmcSpawnHookPatch.cs:15`) toma a escolha do lugar no lugar do jogo. A ordem é:

1. `GetPlayerSpawnPoints` (`Client/Patches/PmcSpawnHookPatch.cs:137`): tenta os pontos de início dos jogadores. Acha o primeiro ponto válido e junta os vizinhos a até 20 m.
2. `fallbackSpawnPoints` (`Client/Patches/PmcSpawnHookPatch.cs:129`): sem pontos suficientes, tenta pontos de bot com 75% da distância.
3. `neededSpawnPointCount` (`Client/Patches/PmcSpawnHookPatch.cs:54`): se faltar ponto para a escolta, repete o primeiro.
4. Sem nenhum ponto, a onda é perdida (`__result`, `Client/Patches/PmcSpawnHookPatch.cs:111`). Bot que não tem lugar seguro não nasce.

**Regra do ponto.** `IsValid` (`Client/Patches/PmcSpawnHookPatch.cs:224`) recusa ponto perto de PMCs, com 100 m em Customs, e de scavs e chefes, com 50 m. A primeira lista junta PMC humano e PMC bot (`CachedPmcs`, `Client/Spawning/PMCSpawning.cs:58`).

**Três jeitos de tratar o PMC bot:**

| Mod | PMC bot é tratado como | Efeito |
|---|---|---|
| DynamicSpawn | Bot comum | Só humanos contam para distância, bolha e visão (D01 §4). |
| ABPS | PMC, seja humano ou bot | Divide a lista de distância com o humano e usa os pontos de início. Para o resto do jogo, é bot. |
| QuestingBots | Jogador, para o spawn do jogo | O sistema de spawn o enxerga como jogador, e ele não ocupa o limite de bots (Q07 §6). |

**Reserva de lugar.** `ReservedSpawnPositions` (`Client/Patches/PmcSpawnHookPatch.cs:66`) marca o ponto escolhido antes de o bot existir. Assim, dois grupos que decidem juntos não caem no mesmo lugar. A marca sai quando o bot nasce (`ReservedSpawnPositions`, `Client/Spawning/PMCSpawning.cs:399`).

**Ponto de referência.** Ponto de jogador não serve direito para bot, e `CorePointInGame` (`Client/Spawning/PMCSpawning.cs:218`) troca pelo ponto de cobertura mais próximo. Isso importa porque o motor do jogo usa esse dado para achar caminho (`ConnectionGroupId`, `BotPathFinderClass.cs:557`). O dado só é gravado na criação do bot (`StartCorePoint`, `EFT/BotOwner.cs:473`).

**Scav.** `TryToSpawnInZonePatch` (`Client/Patches/TryToSpawnInZonePatch.cs:14`) usa a mesma ideia, com 10 a 40 m de outros scavs (`scavDistance`, `Client/Patches/TryToSpawnInZonePatch.cs:36`).

**Zona trocada pela metade.** O mod troca para outra zona quando a primeira está cheia (`botZone`, `Client/Patches/TryToSpawnInZonePatch.cs:59`). Só que essa variável é uma cópia, e o jogo segue com a zona antiga. O bot nasce num lugar e pertence a outro. Quem confiar na zona do bot vai errar.

## 5. Grupo e chefe

**Início.** `StartSpawnPmcGroup` (`Client/Spawning/PMCSpawning.cs:72`) usa `ShallBeGroupParams` (`Client/Spawning/PMCSpawning.cs:83`) para o tamanho, e registra o líder em `AllPmcGroups` (`Client/Spawning/PMCSpawning.cs:21`). `RegisterFollowers` (`Client/Spawning/PMCSpawning.cs:185`) registra cada seguidor antes de ele nascer.

**Escolha do grupo.** O mod troca `GetGroupAndSetEnemies` (`Client/Spawning/PMCSpawning.cs:383`) só para PMC. Líder sempre abre `BotsGroup` (`Client/Spawning/PMCSpawning.cs:410`) novo. Seguidor procura o grupo cujo primeiro bot é o seu líder. Dois esquadrões nunca se misturam, e PMC solo também não entra em grupo alheio. O grupo não é trancado com a trava do jogo, mas funciona como fechado.

**Comparação com o DynamicSpawn:** lá o grupo é o do jogo, por zona e papel, e pode misturar (D01 §5). Aqui o vínculo é por perfil, e vem antes do nascimento.

**Duas falhas na espera.** Se o seguidor não acha o líder, `Sleep` (`Client/Spawning/PMCSpawning.cs:439`) trava a thread por 50 ms, até 10 vezes. Essa função roda na thread do jogo, porque mexe em objetos do Unity (`PreActivate`, `BotCreatorClass.cs:203`). Logo, o jogo para por até meio segundo, e o líder também não pode aparecer durante a espera. No fim, o mod devolve grupo nulo ao jogo.

**Código do jogo copiado.** Para trocar um detalhe, o mod reescreve métodos internos, como `TryToSpawnInZoneInner` (`Client/Spawning/PMCSpawning.cs:253`). A cópia já tem um erro: em `OnSpawnedWave` (`Client/Spawning/PMCSpawning.cs:293`), o jogo avisa quem escuta, e o mod soma um ouvinte novo a cada chamada. Qualquer mudança no jogo quebra isso em silêncio.

## 6. Hostilidade

**No cliente.** `IsPlayerEnemyPatch` (`Client/Patches/IsPlayerEnemyPatch.cs:9`) decide para todo PMC bot:

1. Está na lista do líder? Não é inimigo (`followers`, `Client/Patches/IsPlayerEnemyPatch.cs:27`). A lista existe antes de o jogo registrar o grupo, então funciona mesmo no primeiro instante.
2. Está no grupo? Não é inimigo (`InitialBot`, `Client/Patches/IsPlayerEnemyPatch.cs:34`).
3. Senão, é inimigo (`__result`, `Client/Patches/IsPlayerEnemyPatch.cs:40`). Vale para qualquer grupo que olhe esse PMC, inclusive scav e chefe.

**No servidor.** `FixPMCHostility` (`Server/Controllers/VanillaAdjustments.cs:143`) deixa PMC 100% inimigo de PMC e scav (`SavageEnemyChance`, `Server/Controllers/VanillaAdjustments.cs:204`) e soma PMCs aos inimigos dos scavs (`EnemyBotTypes`, `Server/Controllers/VanillaAdjustments.cs:185`). `ReplaceBotHostility_Patch` (`Server/Patches/ReplaceBotHostility_Patch.cs:8`) impede eventos sazonais de trocar essa regra.

**Parte sem efeito.** O ajuste por mapa trabalha numa cópia (`hostility`, `Server/Controllers/VanillaAdjustments.cs:145`) e nunca devolve o resultado ao mapa. As outras duas partes funcionam.

**Só QuestingBots e ABPS trocam essa regra.** Procurei nos mods do repositório: o SAIN só lê. Sem um deles, vale o jogo, e dois USEC bots não se atacam (D01 §5). Isso vira uma decisão para o Cortex (§8).

## 7. Remoção de bots distantes

`DespawnFurthestBots` (`Client/Patches/NonWavesSpawnSystemPatch.cs:127`) vem desligado, com 250 m de distância e PMCs de fora. Ligado, roda depois de cada spawn de scav.

`AttemptToDespawnBot` (`Client/Patches/NonWavesSpawnSystemPatch.cs:168`) apaga o bot na hora e chama `BotDied` (`Client/Patches/NonWavesSpawnSystemPatch.cs:182`). Não há morte de verdade, nem corpo, nem saque.

**Problemas:**

- **Sem conferir visão ou combate.** O bot some mesmo à vista.
- **Mede do centro dos jogadores.** `GetPlayerCountAndCenter` (`Client/Patches/NonWavesSpawnSystemPatch.cs:149`) tira a média das posições. Com dois jogadores longe um do outro, o centro é um lugar vazio, e um bot ao lado de um jogador pode ser apagado.
- **A lista tem humanos.** `CachedPmcs` (`Client/Patches/NonWavesSpawnSystemPatch.cs:133`) inclui jogadores, que não têm dono de bot. Com a opção de PMC ligada, um humano longe do centro deve gerar erro no meio do laço. Sem prova em jogo.

## 8. O que o Cortex precisa saber

**Contrato com quem spawna (Q07 §8), aplicado ao ABPS:**

| O Cortex precisa | O ABPS entrega? |
|---|---|
| Saber quem é chefe e quem é seguidor | **Sim**, pelo jogo e pela lista própria. |
| Grupo fechado | **Sim** para PMC, por construção. |
| Membro do grupo nunca inimigo | **Sim**, por regra explícita. |
| Saber o tipo do bot | Sim, pelo papel. Scav de jogador fica em aberto (§3). |
| Nada de bot ativo sem perfil pronto | Sim, pelo fluxo do jogo. |

**DynamicSpawn e ABPS lado a lado:**

| Tema | DynamicSpawn | ABPS |
|---|---|---|
| Quando decide | Durante a raid, conforme as vagas | Plano antes da raid |
| Onde nasce | Perto dos humanos, em bolha | Longe de todos |
| Distância de bots | Não olha | Olha |
| Visão do jogador | Olha | Não olha |
| Grupo | Do jogo, aberto | Próprio, fechado |
| PMC do mesmo lado | Não se atacam | Se atacam |
| Bot distante | Teleporta | Apaga, se ligado |

**Os dois juntos brigam.** Ambos trocam o mesmo spawn. O DynamicSpawn barra ondas de chefe com nome de PMC (`DisableVanillaBossWavesPatch`, `Client/Patches/Patches.cs:435`), que é justamente como o ABPS cria os seus. Nada no repositório integra os dois. O QuestingBots conhece o ABPS (`SPAWNING_MOD_GUIDS`, `Server/Services/AutoDisableSpawningSystemService.cs:13`), mas não o DynamicSpawn.

**Coisas que o Cortex deve assumir:**

| O mod faz | O Cortex deve |
|---|---|
| Bot some sem morrer | Tratar como saída do bot, e o esquadrão refaz o plano. |
| Bot pertence a outra zona | Usar a posição real, nunca a zona. |
| Humano que entra depois fica fora da lista (`CachedConnectedPlayers`, `Client/Spawning/PMCSpawning.cs:53`) | Manter a lista de humanos por evento, porque há entrada no meio da raid. |

**Para o último recurso de bot preso (perguntas §11):**

- **Levar a lógica:** distância de bots inimigos, além dos humanos, e reserva do destino.
- **Conferir na spec:** se o bot movido precisa de novo ponto de referência. O dado só nasce na criação, e o motor do jogo depende dele. No motor próprio, decidir se usamos esse dado.

**Hostilidade (decisão do usuário, 2026-11-06, perguntas §19).** Com o Cortex no lugar do QuestingBots e sem o ABPS, nada trocaria a regra do jogo, e dois USEC bots seriam amigos. O Cortex assume a regra, só para BEAR e USEC: por padrão, eles se atacam, e só membros do mesmo grupo não se atacam. Os demais tipos seguem a relação do jogo. O grupo pode misturar facções. Uma configuração liga "facção não ataca a mesma facção".

## 9. FIKA

Spawn e remoção só acontecem onde existe o controlador de bots, que é o host. O mod não tem checagem própria de convidado, e não precisa para o spawn.

**Para o bloco do FIKA:** o que o convidado vê quando `AttemptToDespawnBot` apaga um bot no host.

## 10. Defeitos do ABPS

O mod é de terceiro e não temos fork, então não abri item de backlog.

| # | Defeito | Efeito | Prova |
|---|---|---|---|
| 1 | Zona trocada só na cópia. | Bot nasce numa zona e pertence a outra. | §4 |
| 2 | Espera travando a thread do jogo. | Até 0,5 s parado, sem chance de sucesso. | §5 |
| 3 | Ouvinte somado a cada onda. | Aviso não sai, e os ouvintes acumulam. | §5 |
| 4 | Ajuste de hostilidade por mapa perdido. | Essa parte não tem efeito. | §6 |
| 5 | Remoção sem visão, pelo centro dos jogadores. | Bot some na frente do jogador. | §7 |
| 6 | Humanos na lista de remoção. | Erro provável no laço. Sem prova em jogo. | §7 |
| 7 | Reserva presa quando o spawn para antes do bot nascer. | Lugar bloqueado até o fim da raid. | `SpawnStopped` (`Client/Patches/PmcSpawnHookPatch.cs:85`) |

## 11. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| B1-C1 | Lista própria de membros, válida antes de o jogo registrar o grupo. | **Aproveitar a lógica** na regra "membro nunca inimigo" (Q7-C7). |
| B1-C2 | Vínculo por perfil, não por zona. | **Aproveitar a lógica** no espelho do esquadrão. |
| B1-C3 | Reserva de lugar antes da ação, com saída garantida. | **Aproveitar a lógica** no último recurso e em objetivos disputados. |
| B1-C4 | Distância de todos, não só dos humanos. | **Aproveitar a lógica** no último recurso (perguntas §11). |
| B1-C5 | Ponto de referência do motor do jogo gravado só na criação. | Avaliar na spec do último recurso e do motor próprio. |
| B1-C6 | Listas de vivos por tipo, mantidas por nascimento e morte. | **Aproveitar a lógica**, com remoção pelo ponto único de saída (Q02). |
| B1-C7 | Bot que some sem morrer. | **Regra do Cortex:** toda saída passa pelo mesmo caminho, e o esquadrão refaz o plano. |
| B1-C8 | Zona do bot pode mentir. | **Regra do Cortex:** decidir pela posição real. |
| B1-C9 | Humano entra depois do início. | **Regra do Cortex:** lista de humanos por evento. |
| B1-C10 | Quem cuida da hostilidade sem QuestingBots e ABPS. | **Decidido:** o Cortex, com BEAR e USEC inimigos por padrão e grupo acima da facção (perguntas §19). |
| B1-C11 | Esperar travando a thread. | Refazer: toda espera é sem bloqueio (OQ6). |
| B1-C12 | Reescrever método interno do jogo para mudar um detalhe. | Refazer: patch pequeno e no ponto certo. |
| B1-C13 | Medir pelo centro dos jogadores. | Refazer: medir por jogador. |
| B1-C14 | Plano de ondas e scav de jogador. | Levar ao bloco do SPT. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `class`

`PmcGroupSpawner` · `BossSpawnTracking` · `CustomizedObject` · `AssaultGroupPatch` · `BotOwnerCreationPatch` · `PlayerOnDeadPatch` · `BotsControllerInitPatch` · `BossSpawnScenarioStopPatch` · `BossProgressiveRegressivePatch` · `MenuLoadPatch` · `AdjustPmcSpawns_Patch`

### `struct`

`RequestData`

### `MenuLoadPatch`

`.GetMethod("RequestBuilds") != null)` · `GetTargetMethod` · `Postfix`

### `PmcGroupSpawner`

`_bossSpawnerClass` · `_botSpawner` · `_iBotCreator` · `FollowerToLeader` · `WavePmcGroupClassData` · `Initialized` · `InitializePmcSpawner` · `SpawnLeader` · `SpawnFollowers` · `GenerateFollowerData` · `SpawnBotsInZoneOnPositions` · `AddSpawnPointDataAndSpawn` · `TryToSpawnInZoneAndDelay` · `SpawnBot`

### `BossSpawnTracking`

`BossInfoOutOfRaid` · `BossInfoForProfile` · `TrackedBosses` · `UpdateBossSpawnChance` · `EndRaidMergeData` · `SaveRaidEndInServer` · `LoadFromServer`

### `CustomizedObject`

`SpawnedLastRaid`

### `RequestData`

`ProfileId`

### `Utility`

`Initialized` · `_allSpawnPoints` · `BackupPlayerSpawnPoints` · `CombinedSpawnPoints` · `_cachedZoneSpawnPoints` · `CurrentMapZones` · `CachedNonSnipeZones` · `SpawnPointLock` · `CachedAssaultBots` · `CachedBosses` · `BotsSpawnedPerPlayer` · `GetPlayerProfile` · `InitializeSpawnPoints` · `GetZoneSpawnPoints` · `GetNewValidBotZone` · `IsPlayerHeadless` · `WaitForHumanPlayer`

### `PmcSpawnHookPatch`

`GetTargetMethod` · `PatchPrefix` · `GetValidSpawnPoints` · `GetAnySpawnPoints` · `GetDistanceForMap`

### `NonWavesSpawnSystemPatch`

`_nextDespawnCheckTime` · `GetTargetMethod` · `PatchPrefix`

### `TryToSpawnInZonePatch`

`GetTargetMethod` · `PatchPrefix` · `GetValidSpawnPoints` · `GetDistanceForMap` · `DoesMapHaveHotzones` · `IsZoneHotzone` · `GetNewSpawnPoints`

### `IsPlayerEnemyPatch`

`GetTargetMethod` · `PatchPrefix`

### `SetMaxBotCountPatch`

`GetTargetMethod` · `PatchPostfix`

### `AssaultGroupPatch`

`GetTargetMethod` · `PatchPrefix`

### `BotOwnerCreationPatch`

`GetTargetMethod` · `PatchPostfix`

### `PlayerOnDeadPatch`

`GetTargetMethod` · `PatchPrefix`

### `BotsControllerInitPatch`

`GetTargetMethod` · `PatchPostfix`

### `BossSpawnScenarioStopPatch`

`GetTargetMethod` · `PatchPostfix`

### `BossSpawnScenarioSpawnProgressPatch`

`GetTargetMethod` · `PatchPrefix`

### `BossProgressiveRegressivePatch`

`GetTargetMethod` · `PatchPostfix`

### `None`

`GetCustomMapData` · `GetConfigValueForLocation` · `FormatRemainingTime` · `GetDefaultValuesForBoss` · `GenerateScavRaidRemainingPmcs` · `GenerateStartingScavs` · `GetMarksmanSpawnZones` · `GetNonMarksmanSpawnZones` · `BossSpawns` · `_botConfig` · `IsWeeklyBoss` · `GenerateBossWaves` · `_validMaps` · `_botMapCache` · `_scavMapCache` · `_locationData` · `OnLoad` · `BuildInitialCache` · `BuildBossWaves` · `BuildPmcWaves` · `BuildStartingScavs` · `ReplaceOriginalLocations` · `BuildBossWavesForMap` · `BuildPmcWavesForMap` · `BuildStartingScavsForMap` · `ReplaceOriginalLocationForMap` · `_locationConfig` · `_pmcConfig` · `DisableVanillaSettings` · `DisableNewSpawnSystem` · `DisableOldSpawnSystem` · `EnableAllSpawnSystems` · `DisableAllSpawnSystems` · `AdjustNewWaveSettings` · `RemoveExistingWaves` · `CheckAndAddScavBrainTypes` · `RemoveCustomPMCWaves`

### `AdjustWaves_Patch`

`GetTargetMethod` · `Prefix`

### `AdjustPmcSpawns_Patch`

`GetTargetMethod` · `Prefix`

### `ReplaceBotHostility_Patch`

`GetTargetMethod` · `Prefix`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `PmcGroupSpawner`

`AllPmcGroups` · `StartSpawnPmcGroup` · `RegisterFollowers` · `TryToSpawnInZoneInner` · `GetGroupAndSetEnemies`

### `CustomizedObject`

`Chance`

### `Utility`

`ReservedSpawnPositions` · `CachedPmcs` · `CachedConnectedPlayers` · `MapHotSpots`

### `PmcSpawnHookPatch`

`GetPlayerSpawnPoints` · `IsValid`

### `NonWavesSpawnSystemPatch`

`DespawnFurthestBots` · `GetPlayerCountAndCenter` · `AttemptToDespawnBot` · `GetValidBotZone`

### `TryToSpawnInZonePatch`

`IsValid`

### `None`

`PmcSpawns` · `GeneratePmcWaves` · `GenerateStartingPmcWaves` · `ScavSpawns` · `GetLateStartMapData` · `MapSpawns` · `ConfigureInitialData` · `RebuildMap` · `VanillaAdjustments` · `FixPMCHostility`
