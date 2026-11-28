---
title: ORBIT — O03 — Pontos de interesse: como o mapa vira objetivos
mod: ORBIT 1.2.1 (original) + forks 1.2.2 e 1.2.3 como delta
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-05)
executor: Claude (formato profundo)
---

# ORBIT — O03 — Pontos de interesse: como o mapa vira objetivos

> Fonte: `mods/ORBIT/original` (caminhos relativos a essa pasta). Lista: [`O03-lista-arquivos.txt`](O03-lista-arquivos.txt). Inventário: [`O03-inventario-membros.md`](O03-inventario-membros.md) (10 arquivos, 3770 linhas).
> O Cortex não copia código: aqui estudamos a lógica. A leitura considera a decisão em formação de mod único ([perguntas §9](../perguntas-para-depois.md)).

## 1. Resumo em linguagem simples

- **O mapa vira uma grade de células.** Cada célula guarda pontos: container, item solto, corpo, ponto de missão, saída e ponto de patrulha gerado pelo mod.
- **O bot não recebe nota por ponto.** O ORBIT soma forças para achar uma direção, escolhe a célula vizinha que mais combina e sorteia um ponto válido dentro dela.
- **Para não juntar todo mundo,** cada esquadrão enviado a uma célula empurra os próximos para longe dela. Essa é a melhor ideia do bloco.
- **Existe uma força que puxa para os jogadores humanos.** Chama-se convergência e vem desligada de fábrica, **mas está ligada em `E:\Tarkov Red Line`**. Isso corrige o que o O02 dizia (§4.3).
- **Três defeitos no coop.** O ORBIT do host não vê o corpo de um convidado nem o que o convidado pega do chão, porque o FIKA não passa pelo ponto que ele escuta (§7).
- **Airdrop não funciona.** O aviso de pouso existe, mas nada o escuta, então bots nunca vão a um airdrop.
- **Reserve não tem extração de bot.** O mod bloqueia todas as saídas desse mapa.
- **Maior lição para o Cortex:** a lista de filtros de um ponto foi escrita três vezes e as cópias divergiram. Daí saíram bugs reais (§5.2).

## 2. Respostas às perguntas do bloco

1. **De onde vêm os pontos, e como são pontuados?** Vêm do mapa no início da raid, mais os corpos durante a raid (§3). Não há pontuação por ponto (§4).
2. **Como evita que todos vão ao mesmo lugar?** Repulsão por ocupação, sorteio, reserva na chegada e memória do esquadrão (§4.2 e §5.1). Os objetivos principais colidem de propósito.
3. **Qual o custo, e quando acontece?** O pesado fica no início da raid, e **não foi medido** (§9).

## 3. O que é um ponto — `Waypoint`, `WaypointCategory`, `WaypointGatherer`, `CoverPoint`, `CoverCategory`, `CoverData` e `Exfil`

Cada `Waypoint` (`Orbit/Navigation/Waypoint.cs:22`) guarda posição, raio de chegada, portas, coberturas e o objeto do jogo a que se refere. O campo `Category` (`Orbit/Navigation/Waypoint.cs:40`) diz o tipo.

`WaypointCategory` (`Orbit/Navigation/Waypoint.cs:8`) tem seis tipos: `ContainerLoot`, `LooseLoot`, `Corpse`, `Quest`, `Synthetic` e `Exfil`.

`CollectBuiltinWaypoints` (`Orbit/Navigation/WaypointGatherer.cs:24`) varre a cena no início da raid. Cada candidato precisa estar perto da malha de navegação. Itens de missão ficam de fora.

- Pontos de missão e saídas usam o centro do volume, baixado até o chão: a posição do objeto costuma estar no ar.
- `Exfil` (`Orbit/Navigation/WaypointGatherer.cs:343`) compara pela referência, porque o id da saída vem vazio no SPT 4.0.
- `CreateSyntheticWaypoint` (`Orbit/Navigation/WaypointGatherer.cs:140`) cria pontos de patrulha, com raio de chegada de 5 m. Isso obriga o bot a andar até lá de verdade.
- `CollectBuiltinCoverData` (`Orbit/Navigation/WaypointGatherer.cs:246`) junta portas e pontos de cobertura do jogo em volta de cada ponto. Com menos de 16, completa com um padrão em espiral.
- `CoverPoint` (`Orbit/Navigation/CoverPoint.cs:19`) reduz o tipo de cobertura a `CoverCategory`: dura, leve ou nenhuma.

⚠️ Item que alguém larga durante a raid não vira ponto: só os corpos entram depois do início (§7).

## 4. A escolha do destino — `WaypointSystem`, `Cell` e `Zone`

### 4.1 A soma de forças

`RequestNear` (`Orbit/Systems/WaypointSystem.cs:392`) responde "para onde este esquadrão vai agora". Antes de somar, tenta dois atalhos: corpo que o esquadrão matou e, se ele já está na célula de um objetivo, um ponto ali mesmo.

Depois, `prefDirection` (`Orbit/Systems/WaypointSystem.cs:476`) soma seis forças:

| Força | O que faz |
|---|---|
| Inércia | Continuar na direção em que vinha. |
| Advecção | Zonas do mapa que atraem ou repelem, mais a repulsão de ocupação. |
| Convergência | Puxa para os jogadores humanos (§4.3). |
| Acaso | Um pouco de sorteio. |
| Casa | Scav volta para perto de onde nasceu (`ComputeHomeAttraction`, `Orbit/Systems/WaypointSystem.cs:536`). |
| Objetivo | Puxa para os objetivos principais, mais forte para o mais próximo (`ComputeMainObjectiveAttraction`, `Orbit/Systems/WaypointSystem.cs:592`). |

As células vizinhas são ordenadas pelo ângulo com essa direção. Se a melhor não tem ponto válido, tenta a seguinte. Esgotada a vizinhança, `RequestFar` (`Orbit/Systems/WaypointSystem.cs:1665`) percorre o mapa em rodízio.

Scav fica preso à própria região (`ScavOrIslandedLocalOnly`, `Orbit/Systems/WaypointSystem.cs:625`). Depois de 3 falhas seguidas, scav trava na própria célula (`IsSquadIslanded`, `Orbit/Systems/WaypointSystem.cs:641`).

**Lógica a aproveitar:** direção por soma de forças é barata, fácil de ajustar e dá movimento natural sem nota por ponto.

### 4.2 Repulsão por ocupação

Ao receber um destino, `AssignWaypoint` (`Orbit/Systems/WaypointSystem.cs:1685`) chama `PropagateForce` (`Orbit/Systems/WaypointSystem.cs:2789`), que empurra para longe da célula até 3 células de distância. `Return` desfaz o empurrão quando o esquadrão larga o destino, inclusive ao ser removido. Conferi esse caminho, e não há vazamento.

O comentário de `AssignWaypoint` conta um bug antigo: o empurrão era aplicado antes de saber se havia ponto, e o campo crescia sem parar. A ordem correta é escolher primeiro e registrar depois.

⚠️ `Congestion` (`Orbit/Systems/WaypointSystem.cs:21`) só é escrito, nunca lido para decidir. O log que fala em "célula menos congestionada" (`Orbit/Systems/WaypointSystem.cs:484`) está errado: a busca distante é rodízio.

### 4.3 Convergência: a força que olha o jogador

`CalculateConvergence` (`Orbit/Systems/WaypointSystem.cs:253`) refaz a cada 30 s um campo que puxa para os humanos vivos. Precisa de duas chaves: a opção "Player convergence" e o mapa aceitar (`ConvergenceActive`, `Orbit/Systems/WaypointSystem.cs:251`).

- **De fábrica:** desligada (`ConvergenceEnabled`, `Orbit/Plugin.cs:502`), inclusive nos forks.
- **Na instalação `E:\Tarkov Red Line`: ligada**, em `config` e `config-server`. Na `SERVER TEST`: desligada.
- **Mapas que aceitam:** Customs, Interchange, Lighthouse, Shoreline, Streets e Woods. Factory, Ground Zero, Labs, Labirinto e Reserve não aceitam.
- **Tamanho:** é só uma das seis forças e afeta a direção do próximo destino. Em Lighthouse, alcance de 250 a 1000 m e força de 0,25 a 0,75.

**Conferência de lógica invertida (2026-11-05).** O usuário lembrava de uma investigação em que `true` dava o efeito esperado de `false`. Conferi e o código não está invertido:

- `ConvergenceActive` (`Orbit/Systems/WaypointSystem.cs:251`) só liga com a opção em `true`.
- `playerVector` (`Orbit/Systems/WaypointSystem.cs:298`) aponta da célula para o jogador, e a força configurada é positiva.
- `prefDirection` (`Orbit/Systems/WaypointSystem.cs:476`) soma esse valor sem trocar o sinal.

Nenhum registro dessa investigação apareceu no repo, nas memórias, nas sessões do Claude ou no histórico do Gemini. O arquivo de config tem duas linhas com o mesmo nome: só a de `[01. Essentials]` vale, e a de `[03. Advection zones]` é sobra de versão antiga.

Ela usa `_humanPlayers` (`Orbit/Systems/WaypointSystem.cs:56`), a lista feita uma vez no início. É o mesmo problema do item 001: **invasor que entra depois não puxa ninguém**.

## 5. Filtros e reserva — `WaypointSystem`

### 5.1 O sorteio dentro da célula

`PickFromCell` (`Orbit/Systems/WaypointSystem.cs:1987`) tem três etapas: corpo que o esquadrão matou, ponto de objetivo principal e sorteio entre os válidos. Entre os filtros:

- Saída só vale se o esquadrão pediu extração, e ponto de missão só vale para o dono.
- O que o esquadrão já concluiu ou visitou há pouco fica de fora, e PMC não volta a uma região recém-saqueada. Uma morte nova na célula libera a região.
- Corpo pode exigir visão, exceto o que o próprio esquadrão matou.
- O saque tem limite de distância (`WithinLootDetourRange`, `Orbit/Systems/WaypointSystem.cs:2378`).

**Andares.** `ResolveSquadFloor` (`Orbit/Systems/WaypointSystem.cs:1886`) escolhe um andar por célula e limpa ele antes do próximo. `_exhaustedFloorsScratch` (`Orbit/Systems/WaypointSystem.cs:1985`) existe porque uma célula com dois andares esgotados já travou o jogo num vaivém infinito.

**Parecer humano.** `ApplyLootCoverageRollForCell` (`Orbit/Systems/WaypointSystem.cs:1263`) sorteia pontos que o esquadrão "não percebe". Timmy erra de célula em 20% das vezes (`TimmyWrongCellProba`, `Orbit/Systems/WaypointSystem.cs:1599`) e esquece o que já limpou em 5% (`TimmyForgetBlacklistProba`, `Orbit/Systems/WaypointSystem.cs:1600`).

**Reserva.** `TryClaim` (`Orbit/Systems/WaypointSystem.cs:1442`) garante um bot por vez num ponto. O sorteio não olha a reserva, então dois esquadrões podem andar até o mesmo container, e quem chega primeiro leva. `FindRoamSplinterForMember` (`Orbit/Systems/WaypointSystem.cs:931`) e `FindLootSplinterForFollower` (`Orbit/Systems/WaypointSystem.cs:1081`) espalham os membros em volta do alvo do grupo.

### 5.2 A mesma lista escrita três vezes

Os filtros estão copiados no sorteio, em `RerollFloorIfExhausted` (`Orbit/Systems/WaypointSystem.cs:1914`) e na repescagem final, `fallbackPick` (`Orbit/Systems/WaypointSystem.cs:2196`). O comentário da repescagem diz que só relaxa a distância (`Orbit/Systems/WaypointSystem.cs:2193`). Não é verdade: ela também perde estes filtros.

- ⚠️ **Saída verificada.** O sorteio aceita só a saída que já passou no teste de caminho (`NearestExfilCached`, `Orbit/Systems/WaypointSystem.cs:1931`). A repescagem aceita qualquer saída (`ExtractRequested`, `Orbit/Systems/WaypointSystem.cs:2200`). Pode mandar o esquadrão de novo a uma saída inalcançável, o laço que o comentário quer evitar.
- ⚠️ **Portas.** A repescagem não olha porta trancada nem porta que falhou. Scav pode receber ponto atrás de porta trancada.
- ⚠️ **Andar e recusa.** Perde o filtro de andar e o de ponto que todos recusaram por valor.

Isso vem da leitura do código. Não vi o efeito em raid.

**Lógica a aproveitar:** um único filtro, usado por todas as etapas, com uma lista do que relaxar.

## 6. Alcance, portas e malha — `WaypointSystem`, `NavJob`, `NavJobExecutor`, `DangerZoneCarver` e `DoorCarverShrinkPatch`

**Alcance.** `IsWaypointReachable` (`Orbit/Systems/WaypointSystem.cs:2258`) guarda o "dá para chegar" para todos (`_pathReachable`, `Orbit/Systems/WaypointSystem.cs:85`) e o "não dá" por esquadrão (`_squadUnreachable`, `Orbit/Systems/WaypointSystem.cs:91`). O comentário explica o motivo: um líder preso numa ilha da malha estragava o resultado de todos.

⚠️ `NavMeshPath` novo a cada consulta (`Orbit/Systems/WaypointSystem.cs:2274`), embora exista `_reachabilityScratchPath` (`Orbit/Systems/WaypointSystem.cs:2250`) justamente para evitar isso. O cálculo também roda na hora, dentro do sorteio, e não na fila.

**Porta trancada.** Sem caminho e com porta trancada a até 12 m (`LockedDoorDetectionRadius`, `Orbit/Systems/WaypointSystem.cs:2317`), o ponto vira candidato para PMC. É por proximidade: a porta pode nem estar no caminho. `RollForceUnlockForPick` (`Orbit/Systems/WaypointSystem.cs:1739`) sorteia a abertura, com 100% para objetivo principal. O truque é abrir só o corte da malha, e destrancar quando o bot chega.

⚠️ **Defeito pequeno.** Se o sorteio falha, o ponto entra na lista de concluídos, mas `AssignWaypoint` devolve o mesmo ponto (`RollForceUnlockForPick`, `Orbit/Systems/WaypointSystem.cs:1733`), e o esquadrão faz a viagem perdida.

**Fila de caminhos.** `NavJobExecutor` (`Orbit/Navigation/NavJobExecutor.cs:25`) resolve no máximo 5 `NavJob` por frame. Bom desenho. O comentário fala em tempo logarítmico (`Orbit/Navigation/NavJobExecutor.cs:45`), mas o teto fixo faz a fila andar de 5 em 5.

**Malha.** `DangerZoneCarver` (`Orbit/Navigation/DangerZoneCarver.cs:12`) corta a malha em campos minados e zonas de sniper, e bots deixam de morrer ali. `DoorCarverShrinkPatch` (`Orbit/Patches/NavMesh.cs:13`) reduz o corte das portas a 37,5%, porque porta aberta bloqueava o corredor. Vale para todos os bots, não só os do ORBIT.

## 7. Patches e o coop — `CorpseRegistrationPatch`, `InventoryChangePatch` e `AirdropLandedPatch`

Quando alguém morre, `CorpseRegistrationPatch` (`Orbit/Patches/CorpseRegistrationPatch.cs:21`) cria o ponto do corpo. Ele lê `LastAggressor` (`Orbit/Patches/CorpseRegistrationPatch.cs:91`) só para saber quem matou, sem alterar nada. Se foi um agente, o esquadrão ganha crédito (`TagCorpseKillerSquad`) e o matador volta ao corpo. `ClearSquadCorpseCredits` (`Orbit/Systems/WaypointSystem.cs:695`) limpa o crédito porque ids de esquadrão são reaproveitados: um esquadrão novo já herdou corpo alheio e correu até ele através de paredes.

`InventoryChangePatch` (`Orbit/Patches/InventoryChangePatch.cs:19`) tira do mapa o item solto que alguém pegou.

⚠️ **Defeito no coop.** Os dois patches ficam na classe `Player`, em métodos virtuais (`CreateCorpse`, `Player.cs:30694`, e `OnItemAddedOrRemoved`, `Player.cs:29212`). O FIKA sobrescreve os dois:

| Quem | Corpo | Item pego |
|---|---|---|
| Host e bots (`FikaPlayer`) | Funciona: chama a base (`CreateCorpse`, `FikaPlayer.cs:1296`) | Funciona |
| Convidado (`ObservedPlayer`) | **Não registra**: cria o corpo sem chamar a base (`CreateCorpse`, `ObservedPlayer.cs:1096`) | **Não vê**: o método está vazio (`OnItemAddedOrRemoved`, `ObservedPlayer.cs:642`) |

Os cinco forks do FIKA no repo têm o mesmo código. Consequências, pela leitura:

- Bots não são enviados ao corpo de um convidado, e quem o matou não volta para saquear. Em servidor headless, isso valeria para **todos** os humanos.
- Item que o convidado pega continua no mapa do ORBIT.

**Pista em raid, sem prova.** No log de 02/11, `Elma Maria` tentou pegar um Trimadol sem item 162 vezes, em frames seguidos. Combina com o segundo caso, mas o log não diz quem pegou. Examino isso no O06.

⚠️ **Airdrop morto.** `OnAirdropLanded` (`Orbit/Patches/AirdropLandedPatch.cs:14`) é chamado, mas nenhum código assina, nem nos forks. `AddRuntimeWaypoint` (`Orbit/Systems/WaypointSystem.cs:655`) só recebe corpos.

**Regra para o Cortex:** escutar morte e item num ponto que cubra todo tipo de jogador. `CreateCorpse<T>` é por onde todos os caminhos passam, e a escolha final fica para a spec.

## 8. Saída do mapa — `WaypointSystem`

`FindNearestEligibleExfil` (`Orbit/Systems/WaypointSystem.cs:1142`) procura a saída válida mais próxima com caminho completo, e guarda a resposta por 2 s (`NearestExfilCacheTtlSeconds`, `Orbit/Systems/WaypointSystem.cs:1140`). Se nada serve, tenta de novo sem exigir o lado do nascimento. `SquadCanUseWaypoint` (`Orbit/Systems/WaypointSystem.cs:2408`) confere facção, estado e requisitos.

⚠️ **Reserve bloqueado.** Toda saída do mapa `RezervBase` é recusada (`Orbit/Systems/WaypointSystem.cs:2449`), nas duas tentativas. Esquadrão lá nunca extrai. Sigo isso no O05.

⚠️ `HasBotUnreachableRequirement` (`Orbit/Systems/WaypointSystem.cs:2491`) diz no comentário que tolera requisitos de mochila, mas o código recusa.

⚠️ `_pendingRemoval` (`Orbit/Systems/WaypointSystem.cs:100`) nunca recebe nada: é sobra de um código antigo. `GetTopLootCells` (`Orbit/Systems/WaypointSystem.cs:2663`) pega as 10 melhores células, embora outros comentários digam "quartil superior".

## 9. Custo

**Início da raid, o pesado.** A grade vai de 25 células (Labirinto) a 221 (Streets). Cada célula testa até 25 pontos de patrulha (`PopulateCell`, `Orbit/Systems/WaypointSystem.cs:2814`), e cada ponto calcula caminho para cada cobertura próxima (`IsReachable`, `Orbit/Navigation/WaypointGatherer.cs:328`). O teste inicial de célula usa raio de meio mapa (`searchRadius`, `Orbit/Systems/WaypointSystem.cs:151`).

**Não medi esse custo.** O log disponível foi gravado com "Quiet logging" ligado e não tem hora, só frames.

**Durante a raid, leve por desenho.** A escolha só roda quando um objetivo termina. O campo de convergência roda a cada 30 s. O risco é o cálculo de caminho dentro do sorteio, em célula cheia de pontos ainda não testados.

## 10. Diferenças dos forks

Nenhum dos 10 arquivos muda nos forks 1.2.2 e 1.2.3.

## 11. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| O3-C1 | Grade de células e direção por soma de forças. | **Aproveitar a lógica** como base do movimento de longo alcance. |
| O3-C2 | Repulsão por ocupação, aplicada só depois de escolher. | **Aproveitar a lógica**. |
| O3-C3 | Filtros copiados em três lugares divergiram. | Um filtro único, com lista explícita do que relaxar. |
| O3-C4 | Alcance guardado: "sim" para todos, "não" por esquadrão. | **Aproveitar a lógica**, com cálculo na fila, fora do sorteio. |
| O3-C5 | Patches em método virtual não veem o convidado do FIKA. | Regra: escutar morte e item num ponto comum a todos. |
| O3-C6 | Airdrop nunca virou ponto. | Implementar no Cortex. |
| O3-C7 | Reserve sem extração de bot. | Definir como bot sai do Reserve, e dar vida às rotas de extração ([perguntas §10](../perguntas-para-depois.md)). |
| O3-C8 | Convergência puxa para humanos, com lista fixa. | Fica fora do núcleo do Cortex: quem precisa disso (DynamicSpawn) usa a API ([perguntas §9](../perguntas-para-depois.md)). |
| O3-C9 | Parecer humano: não notar loot, errar de célula, andar por andar. | **Aproveitar a lógica**. |
| O3-C10 | Porta trancada: abrir o corte da malha e destrancar na chegada. | **Aproveitar a lógica**, conferindo o efeito no FIKA. Bot abre sem chave por chance, só com motivo de saque ([perguntas §11](../perguntas-para-depois.md)). |
| O3-C11 | Corte da malha em minas, zonas de sniper e portas. | **Aproveitar a lógica**. |
| O3-C12 | Trabalho pesado concentrado no início da raid. | Medir antes de escolher, e distribuir ou guardar por mapa. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `DoorCarverShrinkPatch`

`typeof(GameWorld).GetMethod(nameof(GameWorld.OnGameStarted))` · `GetTargetMethod`

### `CorpseRegistrationPatch`

`typeof(Player).GetMethod(nameof(Player.CreateCorpse), Type.EmptyTypes)` · `GetTargetMethod` · `Postfix`

### `InventoryChangePatch`

`typeof(Player).GetMethod(nameof(Player.OnItemAddedOrRemoved), BindingFlags.Instance \| BindingFlags.Public)` · `GetTargetMethod` · `Postfix`

### `AirdropLandedPatch`

`typeof(AirdropLogicClass).GetMethod(nameof(AirdropLogicClass.method_0))` · `GetTargetMethod` · `Postfix`

### `Cell`

`Waypoints` · `CorpseCount`

### `WaypointSystem`

`_cells` · `_cellSize` · `_cellSubSize` · `_gridSize` · `_worldMin` · `_validCellQueue` · `_assignments` · `_botsController` · `_zoneConfig` · `_zones` · `_advectionField` · `_mapId` · `_convergenceField` · `_convergencePlayerCoords` · `_convergenceUpdatePacing` · `_convergence` · `_convergenceRadius` · `_convergenceForce` · `_tempCoordsBuffer` · `_waypointGatherer` · `_waypointCells` · `_claims` · `_lootItemIdToWaypointId` · `_rawLockedDoors` · `GridSize` · `WorldMin` · `CellSize` · `AdvectionField` · `ConvergenceField` · `Zones` · `ReloadConfig` · `Update` · `CalculateAdvectionZones` · `IslandedFailureThreshold` · `HomeAttractionMaxMagnitude` · `HomeAttractionDistanceForFullStrength` · `IsCurrentCellAnchorOfPendingMain` · `AddRuntimeWaypoint` · `_runtimeIdCounter` · `NewRuntimeWaypointId` · `_corpseKillerSquadId` · `TagCorpseKillerSquad` · `WasCorpseKilledBySquad` · `ClearSquadCorpseCredits` · `_corpseKillerCreditScratch` · `OwnKillCorpseMaxCellDistance` · `_lastLoggedOwnKillCorpse` · `TryPickOwnKillCorpse` · `TryGetOwnKillCorpseForAgent` · `HasLineOfSightToCorpse` · `SquadOwnsQuest` · `CorpseRequiresSightOrSquadKillForSquad` · `TryFindOpportunisticCorpse` · `MinSyntheticHopMeters` · `selfExclusionDistSqr` · `NearestHumanDistanceSqr` · `CreateVirtualWaypoint` · `ScanNearestReachableExfil` · `LogEligibleExfilsForSquad` · `ClearSquadUnreachabilityForCell` · `FindNearbySweepTarget` · `RemoveWaypoint` · `RemoveLooseLootByItemId` · `ReleaseClaim` · `IsClaimed` · `RegisterWaypointInCell` · `IsSquadPmc` · `IsLootCategory` · `RuntimeWaypointIdStart` · `IsRuntimeWaypoint` · `CellHasRuntimeLootPoi` · `HasActiveKillsRoamMain` · `IsLootCooldownActive` · `WorldToCell` · `_adjacentOffsets` · `PickRandomAdjacentValidCell` · `CellToWorld` · `XzDistanceSqr` · `IsValidCell` · `HasFailedDoorOnPath` · `MainAnchorTolerance` · `MainAnchorToleranceSqr` · `IsWaypointMainAnchorOfSquad` · `_floorScratch` · `AllAliveMembersValueSkipped` · `RequiresReachabilityCheck` · `IsReachableFromPosition` · `IsSquadKnownUnreachable` · `CategoryAllowsLockedDoorBypass` · `CollectNearbyLockedDoors` · `SquadCanUseWaypointIgnoringEntry` · `MatchesBotSpawnEntry` · `ResolveDerivedEntryPoint` · `GetPositiveForceZoneAnchors` · `_topLootCellsCache` · `SumCellLootValue` · `SumWaypointRoubleValue` · `EstimateWaypointValue` · `baseForce` · `PopulateCell` · `resolution` · `poiExclusionRadius` · `IsTooCloseToBuiltinPoi`

### `Zone`

`Coords` · `Radius` · `Decay` · `ToString`

### `CoverPoint`

`Position` · `Direction` · `Level` · `Equals` · `GetHashCode` · `ToString`

### `DangerZoneCarver`

`AddNavmeshCutter` · `AddCutter`

### `NavJob`

`Origin` · `Target` · `Status` · `IsReady`

### `NavJobExecutor`

`_jobQueue` · `Submit` · `Update`

### `Waypoint`

`_id` · `Id` · `Name` · `Position` · `RadiusSqr` · `Doors` · `CoverPoints` · `Target` · `LockedDoorsOnPath` · `Equals` · `GetHashCode` · `operator` · `ToString`

### `WaypointGatherer`

`_idCounter` · `arrivalRadius` · `category` · `CreateBuiltinWaypoint` · `ValidateAndAddWaypoint` · `Shuffle` · `HasScavCoopRequirement` · `voxelSize` · `CollectSyntheticCoverData` · `IsReachable`

### `CoverData`

`Doors` · `CoverPoints`

### `Exfil`

`Equals` · `GetHashCode`
