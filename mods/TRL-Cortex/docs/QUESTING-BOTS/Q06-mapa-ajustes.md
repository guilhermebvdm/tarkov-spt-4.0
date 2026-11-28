---
title: QuestingBots — Q06 — Mapa e ajustes de jogo
mod: QuestingBots 0.11.0
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (formato profundo)
---

# QuestingBots — Q06 — Mapa e ajustes de jogo

> Fonte: `mods/SPTQuestingBots/original` (caminhos relativos a essa pasta). Lista: [`Q06-lista-arquivos.txt`](Q06-lista-arquivos.txt). Inventário: [`Q06-inventario-membros.md`](Q06-inventario-membros.md) (13 arquivos, 2537 linhas, 15 tipos, 9 patches).
> Liga com: Q04 (quests), Q05 (portas e chave), perguntas §11, §14 e §15.
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **Um objeto guarda o que o mod sabe do mapa:** portas trancadas, alavancas, armadilhas, alarme e pontos de nascimento. Ele nasce e morre com a raid.
- **Armadilhas viram obstáculo na malha.** O bot desvia sem regra nova, e o obstáculo some quando a alavanca desliga a armadilha. Bom truque, mas o usuário decidiu outra regra para o Cortex: o bot só sabe do que viu.
- **O mod sabe quando uma porta está sem energia.** Assim, o bot não tenta destrancar antes de ligar a força.
- **Pontos de nascimento ruins são filtrados por mapa.** Isso interessa ao seu último recurso de bot preso.
- **Ferramenta de autoria:** uma tecla grava a posição do jogador num arquivo. Serve de modelo para um catálogo próprio de pontos (perguntas §14).
- **Lightkeeper:** quem está na ilha vira aliado temporário, e bot com quest lá passa pelas minas da ponte. É um caso cheio de exceções.
- **Defeito sério:** a vaga de uma quest só é liberada se o bot morre pela mão de alguém. Bot que extrai, desiste ou morre sem agressor segura a vaga até o fim da raid.
- **Chave no coop:** a porta deve funcionar, sem a animação da chave. A alavanca com chave não se aplica no convidado. Pela leitura, sem teste.
- **Caches sem a chave completa:** o mesmo erro do Q04 aparece mais duas vezes.

## 2. Respostas às perguntas do bloco

1. **Como guarda os dados do mapa, e quanto custa?** Em tabelas na memória, montadas no início da raid com varreduras da cena. O custo está na carga, não durante a partida. Nada foi medido (§3).
2. **O que muda no comportamento do jogo?** Seis ajustes, listados em §6.
3. **Como trata casos especiais, como a ilha do Lightkeeper?** Com alianças temporárias e exceções, em §5.

## 3. Dados do mapa — `LocationData`

`LocationData` (`Client/Components/LocationData.cs:23`) mora no `GameWorld`, então morre com a raid. É a forma certa de cumprir OO8. `Awake` (`Client/Components/LocationData.cs:52`) cria os outros componentes da raid.

`FindAllInteractiveObjects` (`Client/Components/LocationData.cs:180`) varre a cena uma vez: alarmes, armadilhas, alavancas e portas. Roda sem divisão entre quadros, e são várias varreduras completas da cena em sequência. Custo na carga, não medido.

**Malha com cache.** `FindNearestNavMeshPosition` (`Client/Components/LocationData.cs:804`) guarda a resposta por posição (`nearestNavMeshPoint`, `Client/Components/LocationData.cs:807`).

⚠️ **Chave incompleta, de novo.** O raio de busca não faz parte da chave do cache. Uma busca de 2 m pode devolver o resultado de uma de 0,5 m, e o resultado não muda se a malha mudar depois. `doorInteractionPositions` (`Client/Components/LocationData.cs:1079`) repete o erro: guarda o ponto de abrir por porta, sem olhar de que lado o bot está, e o segundo bot pode receber o ponto do lado errado. Com o tempo de plantio (Q4-C15), são três casos no mesmo mod. A lição é geral.

**Alarme.** `HandleBotEvent` (`Client/Components/LocationData.cs:107`) ouve o evento do jogo e guarda o estado (`AlarmState`, `Client/Components/LocationData.cs:115`). Quest pode depender dele.

## 4. Portas, armadilhas e pontos de nascimento

**Armadilha vira obstáculo.** `FindAllTraps` (`Client/Components/LocationData.cs:223`) acha as zonas de dano. `TryAddNavMeshObstacleToIntoxicationTrap` (`Client/Components/LocationData.cs:270`) e `AddNavMeshObstacleForSwitch` (`Client/Components/LocationData.cs:342`) colocam um obstáculo que recorta a malha. O bot não pisa ali, e nenhuma ação precisa saber disso. Quando a alavanca muda, `reportSwitchChange` (`Client/Components/LocationData.cs:448`) libera o caminho (`DisableAllNavMeshObstaclesForSwitch`, `Client/Components/LocationData.cs:462`).

`FindTrapsForSwitch` (`Client/Components/LocationData.cs:311`) descobre qual alavanca controla qual armadilha pelos ids do próprio jogo, sem tabela à mão, e recusa zona grande demais, que recortaria malha demais.

O airdrop usa o mesmo truque: a caixa vira obstáculo ao pousar (`carving`, `Client/Patches/AirdropLandPatch.cs:44`). `AirdropLandPatch` (`Client/Patches/AirdropLandPatch.cs:16`) só roda no host.

**Decisão do usuário (2026-11-06): não usar para perigo.** Recortar a malha dá o conhecimento a todos os bots e impede o acidente. No Cortex, o bot só sabe da armadilha que viu, e campo minado é conhecido, mas pode ser pisado por descuido (perguntas §16). O recorte fica para obstáculo físico, como a caixa do airdrop.

**Como o jogo faz hoje:** todo bot sabe das minas plantadas no seu voxel, mesmo sem ver, mas só reage às que estão à frente do olhar (`LookDirection`, `BotBewarePlantedMine.cs:116`). Ele contorna (`TryRelacePathAround`, `BotBewarePlantedMine.cs:138`) ou desarma. Isso depende do motor original, então o Cortex precisa da regra própria.

**Portas sem energia.** `FindAllLockedDoors` (`Client/Components/LocationData.cs:485`) lista as portas trancadas e, com `doorHasNoPowerTip` (`Client/Components/LocationData.cs:546`), liga cada uma ao aviso de "sem energia" do jogo. `FindFirstAccessibleDoor` (`Client/Components/LocationData.cs:1161`) pula a porta enquanto o aviso estiver ativo (`noPowerTipsForDoors`, `Client/Components/LocationData.cs:1186`). Decisão do usuário (2026-11-06): no Cortex, o bot pode tentar, entende que falta algo, e cumpre o requisito ou muda de rota (perguntas §16). O aviso do jogo serve para ele saber o que falta.

Regras à mão: a porta interna da KIBA só depois da externa (`Shopping_Mall_DesignStuff_00049`, `Client/Components/LocationData.cs:1172`).

`FindLockedDoorsNearPosition` (`Client/Components/LocationData.cs:626`) tolera porta destruída por outro mod. `ReportUnlockedDoor` (`Client/Components/LocationData.cs:670`) guarda o que o bot abriu.

**Pontos de nascimento ruins.** `GetAllValidSpawnPointParams` (`Client/Components/LocationData.cs:678`) filtra por mapa:

| Mapa | Filtro | Motivo do autor |
|---|---|---|
| Streets | Só com `z` abaixo de 440 | Dados de bot incompletos no jogo |
| Labyrinth | Só pontos de jogador | Cada um faz sua câmara |
| Factory | Sem a área perto da saída de transição e sem o silo quebrado (`isInsideBrokenSiloOnFactory`, `Client/Components/LocationData.cs:722`) | Pontos ruins |

**Útil para o seu último recurso (perguntas §11).** `IsPositionCloseToOtherPlayers` (`Client/Components/LocationData.cs:837`) e `TryGetFurthestSpawnPointFromPositions` (`Client/Components/LocationData.cs:892`) são a lógica de "ponto de nascimento longe de todo mundo": escolher o ponto cuja menor distância até os jogadores seja a maior (`GetFurthestSpawnPointFromPositions`, `Client/Components/LocationData.cs:938`). Os filtros acima são uma lista de pontos a evitar. O detalhe de nascimento fica para o Q07.

**Pequeno:** `TryGetFurthestSpawnPointFromAllPlayers` (`Client/Components/LocationData.cs:871`) recebe a lista de excluídos e a ignora. Ninguém chama essa versão.

**Ferramenta de autoria.** `handleCustomQuestKeypress` (`Client/Components/LocationData.cs:1250`) grava a posição do jogador com um nome, ao apertar uma tecla, usando `StoredQuestLocation`. Para o caminho de "catálogo próprio" da perguntas §14, é o jeito mais simples de coletar pontos jogando.

`GetMaxDistanceBetweenExfils` (`Client/Components/LocationData.cs:1208`) dá a escala do mapa para a troca de rumo do Q04.

**Headless.** `GetMainPlayerPosition` (`Client/Components/LocationData.cs:777`) sabe que o headless não tem jogador principal e usa o ponto de nascimento dele (`TryGetHeadlessSpawnPoint`, `Client/Components/LocationData.cs:787`). Fecha metade da dúvida do Q04: o Spawn Rush funciona no headless. A outra metade, as quests ativas do perfil, segue sem conferir.

## 5. Ilha do Lightkeeper — `LightkeeperIslandMonitor`, `LighthouseTraderZoneAwakePatch`, `LighthouseTraderZonePlayerAttackPatch` e `MineDirectionalShouldExplodePatch`

`LightkeeperIslandMonitor` (`Client/Components/LightkeeperIslandMonitor.cs:17`) só existe em Lighthouse. A cada 100 ms, confere quem está na ilha (`IsPointOnLightkeeperIsland`, `Client/Components/LightkeeperIslandMonitor.cs:106`).

- **Alianças temporárias.** Quem entra guarda aliados e inimigos, e todos na ilha viram aliados (`setTemporaryAlliances`, `Client/Components/LightkeeperIslandMonitor.cs:206`). Quem sai volta ao normal (`revertAlliances`, `Client/Components/LightkeeperIslandMonitor.cs:246`). Humano nunca vira aliado à força de Zryachiy (`canSetAlliance`, `Client/Components/LightkeeperIslandMonitor.cs:229`).
- **Bot com quest na ilha:** o grupo inteiro vira aliado de Zryachiy (`IsBotObjectiveOnLightkeeperIsland`, `Client/Components/LightkeeperIslandMonitor.cs:143`).
- **Minas da ponte:** `MineDirectionalShouldExplodePatch` (`Client/Patches/Lighthouse/MineDirectionalShouldExplodePatch.cs:17`) faz a mina ignorar esse bot (`BotsWithQuestsOnLightkeeperIsland`, `Client/Patches/Lighthouse/MineDirectionalShouldExplodePatch.cs:54`). O nome engana: no jogo, verdadeiro nesse método quer dizer "não explode".
- **Dispositivo do jogador:** quem perde a permissão vira inimigo de Zryachiy (`playerAllowStatusChanged`, `Client/Components/LightkeeperIslandMonitor.cs:68`). Atacar alguém na ilha também reduz o nível do dispositivo (`LighthouseTraderZonePlayerAttackPatch`, `Client/Patches/Lighthouse/LighthouseTraderZonePlayerAttackPatch.cs:16`).

`LighthouseTraderZoneAwakePatch` (`Client/Patches/Lighthouse/LighthouseTraderZoneAwakePatch.cs:14`) guarda a zona num campo estático (`LightkeeperTraderZoneColliderHandler`, `Client/Components/LightkeeperIslandMonitor.cs:19`) que nunca é limpo, mas é trocado na raid seguinte de Lighthouse.

**Defeitos pequenos:**

- `botsWithQuestsOnIsland` (`Client/Components/LightkeeperIslandMonitor.cs:162`) recebe o mesmo bot de novo a cada objetivo, e a lista cresce.
- `RemoveAlly` (`Client/Components/LightkeeperIslandMonitor.cs:268`) é a rotina do jogo para membro perdido, e muda a agressividade do grupo como se um amigo tivesse caído.
- Sem chamador: `ShouldPlayerBeFriendlyWithZryachiyAndFollowers` (`Client/Components/LightkeeperIslandMonitor.cs:95`) e `ShouldGroupBeFriendlyWithZryachiyAndFollowers` (`Client/Components/LightkeeperIslandMonitor.cs:101`).

**Para o Cortex:** o caso mostra o preço de mandar bot a um lugar com regras próprias. A saída mais barata é não mandar. O mod já permite desligar essas quests. **Decisão do usuário (2026-11-06):** o Cortex começa sem quests na ilha, e o assunto volta depois (perguntas §16).

## 6. Ajustes no jogo — `CanDeactivateMinePatch`, `LastUpdateInfo`, `CheckLookEnemyPatch`, `DisableLocalAvoidancePatch`, `OnBeenKilledByAggressorPatch`, `TriggerZoneBotPoliticPatch` e `AirdropLandPatch`

| Patch | O que muda | Por quê |
|---|---|---|
| `CanDeactivateMinePatch` (`Client/Patches/CanDeactivateMinePatch.cs:15`) | Bot só desarma mina se há caminho completo até ela | Vem com os ajustes do Labyrinth. O motivo é dedução minha: evitar ir ao que não alcança |
| `CheckLookEnemyPatch` (`Client/Patches/CheckLookEnemyPatch.cs:13`) | Bot dormindo fica invisível para os outros (`SetVisible`, `Client/Patches/CheckLookEnemyPatch.cs:41`) | Complemento do sono (Q02) |
| `DisableLocalAvoidancePatch` (`Client/Patches/DisableLocalAvoidancePatch.cs:15`) | Desliga o desvio entre bots para quem faz quest | Ligado de fábrica (`DisableEFTLocalAvoidance`, `Client/Patches/DisableLocalAvoidancePatch.cs:26`) |
| `TriggerZoneBotPoliticPatch` (`Client/Patches/TriggerZoneBotPoliticPatch.cs:19`) | PMC e scav de jogador disparam alarme do Labyrinth (`ShouldIgnorePlayer`, `Client/Patches/TriggerZoneBotPoliticPatch.cs:55`) | Os outros bots seguem ignorados |
| `OnBeenKilledByAggressorPatch` (`Client/Patches/OnBeenKilledByAggressorPatch.cs:15`) | Registra a morte e falha as tarefas | Ver abaixo |
| `AirdropLandPatch` | Obstáculo e quest no airdrop | §4 e Q04 |

**Desvio entre bots.** No Q05, eu disse que esse desvio teria que ser refeito no motor próprio. O QuestingBots mostra que dá para viver sem ele: o mod o desliga de fábrica. Com o SAIN em combate, ele também fica desligado. Fica como item a avaliar, não como obrigação.

`CanDeactivateMinePatch` limita o custo a uma conta a cada 0,2 s por bot (`UPDATE_DELAY`, `Client/Patches/CanDeactivateMinePatch.cs:29`), guardando em `LastUpdateInfo` (`Client/Patches/CanDeactivateMinePatch.cs:17`).

⚠️ **Mais um estático fora da limpeza.** `lastUpdateInfoForBotOwners` (`Client/Patches/CanDeactivateMinePatch.cs:31`) nunca é limpo. Mesmo erro de Q3-C13.

⚠️ **Vaga presa (o defeito mais sério do bloco).** `FailAllJobAssignmentsForBot` (`Client/Patches/OnBeenKilledByAggressorPatch.cs:43`) é o único lugar que encerra as tarefas de um bot que sai de cena, e ele só roda com agressor conhecido (`OnBeenKilledByAggressor`, `EFT/Player.cs:30544`). `NumberOfActiveBots` (`Client/Controllers/BotJobAssignmentFactory.cs:199`) conta tarefas ativas sem olhar se o bot ainda existe. Então a vaga fica ocupada até o fim da raid quando o bot:

- extrai;
- larga as quests (`StopQuesting`, `Client/Components/BotObjectiveManager.cs:324`);
- morre sem agressor conhecido;
- é removido por outro sistema.

Com 2 a 3 vagas por quest, os lugares mais disputados vão sumindo ao longo da raid. É a falha de O5-C8 por outro caminho: escutar a morte em vez de toda saída. A solução já está em Q2-C3: `BotOwner.Dispose`. Conclusão da leitura, sem teste em jogo.

## 7. Ajudantes — `ItemHelpers`, `WeaponClass` e `RaidHelpers`

`ItemHelpers` (`Client/Helpers/ItemHelpers.cs:31`) lida com arma, chave e inventário. `RaidHelpers` (`Client/Helpers/RaidHelpers.cs:11`) lê o tempo da raid e sabe se a máquina é o host (`IsHostRaid`, `Client/Helpers/RaidHelpers.cs:20`).

⚠️ **Reflexão sem guardar.** `GetInventoryController` (`Client/Helpers/ItemHelpers.cs:33`) procura o campo de novo a cada chamada (`GetField`, `Client/Helpers/ItemHelpers.cs:37`). Ela roda em `HearingMultiplier` (`Client/Helpers/ItemHelpers.cs:103`), em sons que passam do filtro de inimigo, o ponto caro do Q03. Também roda em `HasAnyAllowedWeapon` (`Client/Helpers/ItemHelpers.cs:59`), a cada quest do filtro do Q04, e essa ainda converte texto em `WeaponClass` (`Client/Helpers/ItemHelpers.cs:16`) com `Parse` (`Client/Helpers/ItemHelpers.cs:43`). Um tipo de arma novo faria essa conversão dar erro.

## 8. A chave no coop

Prometi conferir no Q05. Pela leitura, sem teste:

1. O host cria a chave num depósito falso, que só existe nele (`CreateFakeStash`, `Client/Helpers/ItemHelpers.cs:134`).
2. Move para o bot com transação de rede (`TryRunNetworkTransaction`, `Client/Helpers/ItemHelpers.cs:209`). O FIKA envia ao convidado.
3. O convidado não conhece a chave. O tratamento do FIKA tem proteção: registra erro e segue, sem derrubar nada.
4. **Porta:** o aviso de início pede a chave e falha no convidado, sem animação. O aviso de execução não usa a chave, então a porta deve abrir nele.
5. **Alavanca com chave:** no convidado, a execução passa pela busca da chave e **desiste**. A alavanca fica diferente do host. Atinge as alavancas destrancadas à força no Labyrinth.

**Requisito do usuário (2026-11-06):** o bot roda a animação de abrir e de destrancar no host e no convidado. Portanto, a chave precisa existir no convidado, com o modelo dela carregado, antes do aviso de início. O caminho do QuestingBots não serve. Detalhes em perguntas §16.

## 9. Diferenças dos forks

O `modded` é igual ao `original` nos 13 arquivos.

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| Q6-C1 | Dados do mapa num objeto que nasce e morre com a raid. | **Aproveitar a lógica**: cumpre OO8. |
| Q6-C2 | Perigo fixo vira obstáculo na malha, ligado à alavanca. | Não usar para perigo: o bot só sabe do que viu (perguntas §16). Vale para obstáculo físico. |
| Q6-C3 | Ligar alavanca e armadilha pelos ids do jogo. | **Aproveitar a lógica**: serve para o bot saber o que a alavanca faz. |
| Q6-C4 | Detectar porta sem energia. | **Aproveitar a lógica**: o bot tenta, entende o que falta, e cumpre o requisito ou muda de rota (perguntas §16). |
| Q6-C5 | Filtro de pontos de nascimento ruins por mapa. | **Aproveitar a lógica** no último recurso (perguntas §11). |
| Q6-C6 | Ponto mais distante de todos os jogadores. | **Aproveitar a lógica** no último recurso. |
| Q6-C7 | Tecla que grava posição. | **Aproveitar a lógica** se a decisão da perguntas §14 for catálogo próprio. |
| Q6-C8 | Bot dormindo invisível aos outros. | **Aproveitar a lógica** junto com o sono (Q2-C4). |
| Q6-C9 | Só desarmar o que dá para alcançar. | **Aproveitar a lógica**. |
| Q6-C10 | Headless sem jogador principal. | **Aproveitar a lógica**: cumpre OO9. |
| Q6-C11 | Vaga presa por só escutar a morte. | Evitar: liberar pelo ponto único de saída (OO1, Q2-C3). |
| Q6-C12 | Caches sem a chave completa, em três lugares. | Evitar: a chave inclui tudo que muda a resposta (Q4-C15). |
| Q6-C13 | Reflexão repetida em caminho quente. | Evitar: resolver uma vez e guardar. |
| Q6-C14 | Estático sem limpeza em patch. | Evitar: cumprir OO8. |
| Q6-C15 | Chave criada só no host. | Requisito: animação de abrir e destrancar no host e no convidado (perguntas §16). |
| Q6-C16 | Desvio entre bots desligado de fábrica. | Avaliar no motor próprio, sem obrigação de refazer (perguntas §15). |
| Q6-C17 | Ilha do Lightkeeper, cheia de exceções. | **Decidido:** começar sem quests na ilha e voltar depois (perguntas §16). |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `AirdropLandPatch`

`typeof(AirdropLogicClass).GetMethod("method_15", BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPostfix` · `AddNavMeshObstacle`

### `CanDeactivateMinePatch`

`typeof(BotBewarePlantedMine).GetMethod(nameof(BotBewarePlantedMine.CanDeactivate), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPostfix` · `CanUpdate` · `GetLastValue` · `HasCompletePath` · `UpdateLastValue`

### `CheckLookEnemyPatch`

`typeof(EnemyInfo).GetMethod(nameof(EnemyInfo.CheckLookEnemy), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPrefix`

### `DisableLocalAvoidancePatch`

`.GetMethod("ManualUpdate", BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPrefix`

### `LighthouseTraderZoneAwakePatch`

`typeof(LighthouseTraderZone).GetMethod(nameof(LighthouseTraderZone.Awake), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPostfix`

### `OnBeenKilledByAggressorPatch`

`typeof(Player).GetMethod(nameof(Player.OnBeenKilledByAggressor), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchPostfix`

### `TriggerZoneBotPoliticPatch`

`typeof(TriggerZone).GetMethod(nameof(TriggerZone.method_1), BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `PatchTranspiler`

### `LightkeeperIslandMonitor`

`locationData` · `playersOnIsland` · `originalAllies` · `originalEnemies` · `PlayersOnLightkeeperIsland` · `OnDestroy` · `Update` · `IsPlayerOnLightkeeperIsland` · `formAlliancesWithZryachiyAndFollowers` · `toggleHostility` · `setOriginalAllies` · `setOriginalEnemies`

### `LocationData`

`BOT_EVENT_ID_ALARM_ON` · `BOT_EVENT_ID_ALARM_OFF` · `MaxTotalBots` · `MaxDistanceBetweenSpawnPoints` · `CurrentLocation` · `CurrentRaidSettings` · `awakeTime` · `lightkeeperIslandMonitor` · `alarmTriggerZones` · `triggerZonesForGameObjects` · `handlerTriggerStatesForGameObjects` · `navMeshObstaclesControlledBySwitches` · `IdsForSwitches` · `IDsForWorldInteractiveObjects` · `areLockedDoorsUnlocked` · `noPowerTipsForDoors` · `maxExfilPointDistance` · `IsTriggerZoneForAlarm` · `CreateNavMeshObstacleOutlinePathName` · `OnDestroy` · `Update` · `OutlinePartisanZones` · `UpdateMaxTotalBots` · `IsPointOnLightkeeperIsland` · `FindAllAlarms` · `FindAllHandlerTriggerStates` · `FindAllTraps` · `AddLinkedTriggerZone` · `GetAllLinkedTriggerZones` · `TryAddNavMeshObstacleToIntoxicationTrap` · `FindAllSwitches` · `FindTrapsForSwitch` · `AddNavMeshObstacleForSwitch` · `ToggleNavMeshObstacle` · `GetTriggerIdsForSwitch` · `GetControlledTriggerIdsForSwitch` · `reportSwitchChange` · `DisableAllNavMeshObstaclesForSwitch` · `FindSwitch` · `FindAllLockedDoors` · `doorHasNoPowerTip` · `FindWorldInteractiveObjectsByID` · `FindAllWorldInteractiveObjectsNearPosition` · `FindAllDoorsNearPosition` · `FindLockedDoorsNearPosition` · `ReportUnlockedDoor` · `GetAllValidSpawnPointParams` · `isOutsideNearTransitOnFactory` · `isInsideBrokenSiloOnFactory` · `TryGetObjectNearPosition` · `GetMainPlayerPosition` · `GetMainPlayerSpawnPoint` · `AreAnyPositionsCloseToOtherPlayers` · `IsPositionCloseToOtherPlayers` · `TryGetFurthestSpawnPointFromAllPlayers` · `TryGetFurthestSpawnPointFromPlayers` · `TryGetFurthestSpawnPointFromPositions` · `GetFurthestSpawnPointFromPositions` · `GetFurthestSpawnPointFromReferenceSpawnPoints` · `GetNearestSpawnPoints` · `GetNearbySpawnPoints` · `GetNearestSpawnPoint` · `GetDoorInteractionPosition` · `FindFirstAccessibleDoor` · `GetMaxDistanceBetweenExfils` · `calculateMaxDistanceBetweenSpawnPoints` · `handleCustomQuestKeypress`

### `ItemHelpers`

`ToWeaponClasses` · `HasAnyRequiredWeapon` · `GetEquippedWeaponClasses` · `GetEquippedWeaponClassNames` · `GetMaxWeaponSightingRange` · `GetEquippedWeapons` · `CreateFakeStash` · `TryAddToFakeStash` · `TryTransferItem` · `FindLocationForItem` · `IsBundleLoaded` · `LoadBundle` · `FindKeyComponent`

### `RaidHelpers`

`ForcePScavs` · `IsScavRun` · `OriginalEscapeTimeSeconds` · `InitialRaidTimeFraction` · `MinimumSurvivalTime` · `HasRaidStarted` · `GetRemainingRaidTimeSeconds` · `GetRaidTimeRemainingFraction` · `GetRaidElapsedSeconds` · `GetSecondsSinceSpawning` · `IsBeginningOfRaid` · `MinimumSurvivalTimeExceeded` · `HumanPlayersRecentlySpawned` · `ShouldSpawnPScavByChance`

### `LastUpdateInfo`

`Time` · `State`

### `LighthouseTraderZonePlayerAttackPatch`

`GetTargetMethod` · `PatchPostfix`

### `MineDirectionalShouldExplodePatch`

`lighthouseMinesGameObjectName` · `GetTargetMethod` · `PatchPrefix`
