---
title: ORBIT — O02 — Agentes, esquadrões, objetivos e personalidade
mod: ORBIT 1.2.1 (original) + forks 1.2.2 e 1.2.3 como delta
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-04)
executor: Claude (formato profundo)
---

# ORBIT — O02 — Agentes, esquadrões, objetivos e personalidade

> Fonte: `mods/ORBIT/original` (caminhos relativos a essa pasta). Lista: [`O02-lista-arquivos.txt`](O02-lista-arquivos.txt). Inventário: [`O02-inventario-membros.md`](O02-inventario-membros.md) (13 arquivos, 2073 linhas).
> O Cortex não copia código: aqui estudamos a lógica. As seções descrevem o comportamento; campos e constantes de dados estão só listados no apêndice.

> **Errata (2026-11-04):** a versão aprovada dizia que nenhum bot sabe onde o jogador está. Vale só para os objetivos principais: o O03 achou a convergência.

## 1. Resumo em linguagem simples

- **O modelo de dados é simples e bom.** Um **agente** é um bot. Um **esquadrão** é um grupo de agentes com objetivo comum. Eles ficam em listas compactas, com acesso direto por número, e remover custa pouco.
- **Cada esquadrão nasce com um plano de longo prazo:** de 1 a 5 **objetivos principais**, de três tipos: matar (rondar uma zona quente), saquear (limpar uma região valiosa) e missão (visitar um ponto de quest). Quando cumpre todos, o esquadrão vai embora.
- **O plano não olha o jogador.** Os objetivos vêm de dados fixos do mapa. A exceção é a convergência, uma força separada, desligada de fábrica, que puxa o despacho para os humanos ([O03 §4.3](O03-pontos-de-interesse.md)). Se dois esquadrões escolhem o mesmo lugar, o encontro acontece naturalmente. É uma das melhores ideias do mod.
- **Personalidade:** o ORBIT lê a personalidade que o SAIN deu ao líder e a reduz a 5 tipos, de Timmy a VeryAggressive. Ela define a mistura de objetivos, quanto saquear antes de sair, sprint e chance de abrir porta trancada.
- **Cada membro tem seu próprio limite de saque.** Um esquadrão de Rat e Chad soma os limites dos dois.
- **Quando um membro morre,** o líder é trocado, a extração é reavaliada e, se ele tinha loot bom, os outros vão buscar o corpo.
- **O bloco mostra como o ORBIT se protege de bot preso:** várias camadas de memória de falha, que eliminam alvos ruins por bot e por esquadrão.
- **Atenção para o Cortex:** o ORBIT **exige o SAIN** para carregar. Se o Cortex substituir o SAIN, o ORBIT deixa de funcionar. Ou seja, os dois não convivem sem trabalho.
- **Defeitos:** uma comparação que pode quebrar com esquadrão (só latente), leitura lenta da personalidade do SAIN, uma vaga de objetivo que pode se perder sem aviso, e quatro comentários que não batem com o código.

## 2. Respostas às perguntas do bloco

1. **O que é agente, esquadrão e objetivo?** §3 e §4.
2. **Como usa a personalidade do SAIN?** §6.
3. **O que acontece quando um membro morre ou sai?** Na morte, §5. Na saída sem morte, nada: é o defeito do [O01 §5.1](O01-entrada-gestor.md).

## 3. Armazenamento — `Entity`, `IComponentArray`, `ComponentArray`, `EntityArray`, `Dataset`, `AgentArray`, `SquadArray`, `AgentData` e `SquadData`

- `Entity` (`Orbit/Entities/Entity.cs:11`): base com `Id`, `TaskScores` e `TaskAssignment`. Igualdade pelo id.
- `EntityArray` (`Orbit/Entities/EntityStorage.cs:67`): lista compacta. `Remove` (`Orbit/Entities/EntityStorage.cs:103`) troca o removido pelo último, e `Reserve` (`Orbit/Entities/EntityStorage.cs:84`) reaproveita ids livres. Acesso e remoção em tempo constante.
- `ComponentArray` (`Orbit/Entities/EntityStorage.cs:25`): dados extras indexados pelo id. O `Remove` dela (`Orbit/Entities/EntityStorage.cs:52`) não compacta: só limpa a posição, ou corta a última.
- `Dataset` (`Orbit/Entities/EntityStorage.cs:172`) junta as duas coisas: `Entities` (`Orbit/Entities/EntityStorage.cs:174`) é a lista, e os componentes extras, inclusive de outros mods, entram por `IComponentArray`.
- `AgentArray` e `AgentData` criam agentes. `SquadArray` e `SquadData` criam esquadrões, com `ExtractValueRandomization` entre 0,75 e 1,25, para dois esquadrões não saírem no mesmo valor.

Conferi a remoção com reuso de id em vários casos, e a conta fecha.

**Lógica a aproveitar:** dados compactos e ids reaproveitados são a base certa para rodar muitos bots num laço só.

⚠️ **Defeito latente.** `Equals(object)` faz `(Agent)obj` (`Orbit/Entities/Entity.cs:29`). Com um `Squad`, isso lança exceção. Hoje as coleções usam a versão com `Entity`, então não aparece.

## 4. Agente e esquadrão — `Agent`, `Squad`, `Guard`, `AreaSweepJob`, `GuardStatus`, `Look`, `LookType`, `Movement`, `MovementStatus`, `MovementUrgency`, `Stuck`, `SoftStuck`, `SoftStuckStatus`, `HardStuck`, `HardStuckStatus`, `Objective`, `ObjectiveStatus`, `SquadObjective` e `SquadObjectiveState`

### 4.1 `Agent`

`Orbit/Entities/Agent.cs:16`. Guarda `Bot`, `Player` (`Orbit/Entities/Agent.cs:23`), um transform em cache (`_bodyTransform`, `Orbit/Entities/Agent.cs:155`) e uma instância de cada bloco de estado.

⚠️ Esses campos não mudam depois de criados. Se o bot for destruído sem o ORBIT saber, ler `Position` quebra. Liga com o defeito do O01.

**Memória de falha, por bot.** `LastFailedPoiId` e `ConsecutiveSamePoiFailures` contam chegadas falhas no mesmo alvo. `LoSBlockedPoiId` e `LoSBlockedSinceTime` pegam alvo atrás de parede. `GuardOnLootPoiSinceTime` pega bot parado num alvo sem saquear. `RecentPoiBlacklistTimes` nota troca rápida entre alvos. `ValueSkippedPoiIds` guarda o que ele recusou por valor.

**Portas.** `RecentOpenedDoors` (`Orbit/Entities/Agent.cs:89`) guarda as últimas portas abertas: quando o bot trava, ele fecha as portas atrás de si, porque porta aberta pode prender.

**Saque e saída.** `OwnKillCorpseLocId` (`Orbit/Entities/Agent.cs:48`) volta para o corpo que matou. `OwnExtractLootThreshold` (`Orbit/Entities/Agent.cs:109`) é o limite pessoal. `SoloExtractRequested` (`Orbit/Entities/Agent.cs:115`) e os campos `Emergency...` fazem o bot ferido sair sozinho, olhando a tendência de vida, e não só um valor. Essa saída por ferimento (`SoloExtractIsEmergency`, `Orbit/Entities/Agent.cs:125`) pode ser cancelada: se a vida se recupera, ele volta ao grupo.

### 4.2 Blocos de estado

- `Movement`: caminho, velocidade, postura, urgência (`MovementUrgency`) e `DoorInteractHoldUntil`.
- `Look`: alvo de olhar.
- `Guard`: vigia, com `GuardStatus` e `AreaSweepJob`.
- `Stuck`: `SoftStuck` (escalar, pular) e `HardStuck` (tentar de novo, teleportar).
- `IdleRescueAnchor` (`Orbit/Entities/AgentComponents.cs:181`) e `SpawnIslandPos` (`Orbit/Entities/AgentComponents.cs:188`) detectam **ilha de malha**: bot num pedaço de malha desconectado do mapa, que nunca teria caminho. Ideia que ninguém mais tinha até aqui.

### 4.3 `Squad`

`Orbit/Entities/Squad.cs:14`. Muito estado, todo por motivo:

- **Memória do grupo:** `CompletedPoiIds` (`Orbit/Entities/Squad.cs:29`) é o que o esquadrão terminou. `LootCellCooldowns` (`Orbit/Entities/Squad.cs:37`) não deixa PMC voltar a uma região já saqueada por 10 minutos no padrão (`PmcLootCellCooldownSeconds`, `Orbit/Plugin.cs:554`).
- **Andar por andar:** `CellFloorAssignments` limpa um andar antes de ir ao próximo.
- **Combate:** `CombatCallerMemberIdx`, `CombatCallerPosition` e `CombatCallerWaypoint` chamam o socorro.
- **Portas trancadas:** `ForceUnlockDoorIds` (`Orbit/Entities/Squad.cs:275`), `OpenCarverDoors` e `FailedDoorUnlockIds`: o esquadrão sorteia se abre a porta, sem chave.
- **Extração:** `ExtractRequested` (`Orbit/Entities/Squad.cs:80`), `TimeExtractThresholdSeconds` e `NearestExfilCached`.
- **Falhas:** `ConsecutiveDispatchFailures` e `ConsecutiveFailedDispatches`.

⚠️ Dois comentários estão velhos: `ExtractRequested` diz "fica verdadeiro até o fim" (`Orbit/Entities/Squad.cs:78`), mas a morte pode cancelar, e `SainResolveDeadline` diz 5 s (`Orbit/Entities/Squad.cs:227`), quando o tempo real é 30 s (`SainResolveTimeoutSeconds`, `Orbit/Core/Registries.cs:200`).

`Objective` (`Orbit/Entities/ObjectiveComponents.cs:19`) é o objetivo do agente, e `SquadObjective` (`Orbit/Entities/ObjectiveComponents.cs:64`), o do esquadrão. `SplinterParent` deixa um membro ir a um alvo próximo sem sair do plano do grupo.

## 5. Objetivos principais — `MainObjectiveType`, `MainObjective` e `MainObjectiveBuilder`

`MainObjective` (`Orbit/Entities/MainObjective.cs:31`), com `MainObjectiveType` (`Orbit/Entities/MainObjective.cs:9`):

- **Kills:** ronda uma zona quente. A duração depende da personalidade: 30–150 s para Timmy e Cautious, 60–300 s para Average (`killsRoam`, `Orbit/Plugin.cs:659`), até 150–750 s para VeryAggressive (`killsRoam`, `Orbit/Plugin.cs:683`).
- **LootValue:** limpa uma região valiosa. O tempo só conta enquanto o grupo está de fato ali e sem combate (`LootValueElapsedEngaged`, `Orbit/Entities/MainObjective.cs:65`): um tiroteio não gasta o orçamento.
- **Quest:** visita um ponto de missão. Só o esquadrão dono do objetivo enxerga esse ponto como alvo (`QuestTriggerId`, `Orbit/Entities/MainObjective.cs:83`).

`Generate` (`Orbit/Sain/MainObjectiveBuilder.cs:25`) sorteia os objetivos. Só PMC e Scav de jogador recebem; Scav bot, chefes e o resto, não.

- `RollKills` (`Orbit/Sain/MainObjectiveBuilder.cs:179`), `RollLootValue` (`Orbit/Sain/MainObjectiveBuilder.cs:197`) e `RollQuest` (`Orbit/Sain/MainObjectiveBuilder.cs:217`) sorteiam, sem repetir região no mesmo esquadrão. `BuildQuestPool` monta a lista de missões.
- Missão só entra se o ponto for alcançável do nascimento do esquadrão.
- Se Quest ou Kills não acham ponto, a vaga cai em LootValue. Sem nenhum ponto no mapa, o esquadrão fica sem objetivos e segue no despacho básico.
- **O sorteio dos objetivos não lê a posição do jogador.** Repetir objetivo entre esquadrões é de propósito. A convergência (O03 §4.3) age depois, na escolha do próximo destino.

⚠️ **Defeito pequeno, vaga perdida.** O comentário sobre `usedCells` (`Orbit/Sain/MainObjectiveBuilder.cs:108`) diz que, se todas as tentativas colidirem, o duplicado é aceito. O código faz o contrário: depois de `MaxRetriesOnDuplicate` (`Orbit/Sain/MainObjectiveBuilder.cs:109`) tentativas, a vaga é descartada. O esquadrão pode ficar com menos objetivos que o sorteado. Não quebra nada.

⚠️ O comentário de `KillsRoamTargetDuration` (`Orbit/Entities/MainObjective.cs:51`) diz "60-300s gaussian", mas o sorteio é uniforme e a faixa depende da personalidade.

**Lógica a aproveitar:** plano de longo prazo por grupo, com o conflito surgindo dos objetivos. Liga direto com a simulação de quests e objetivos do Cortex.

**Membro morto.** `RemoveAgent` (O01 §5.2) reavalia a extração, e `PendingDeadMemberRecoveryProfileId` (`Orbit/Entities/Squad.cs:261`) manda os sobreviventes buscarem o corpo com loot.

## 6. Personalidade — `SainPersonality`, `PersonalityArchetype`, `PersonalityProfile`, `ArchetypeTable` e `PersonalityFallback`

- `SainPersonality`: lê a personalidade por reflexão, sem depender do SAIN para compilar. `GetBrainName` (`Orbit/Sain/SainPersonality.cs:118`) percorre `Bots` e compara. `ResolveBotManager` (`Orbit/Sain/SainPersonality.cs:61`) liga o cache à raid atual (`Orbit/Sain/SainPersonality.cs:73`), um cuidado bom com estado estático.
- ⚠️ `GetProperty("Player")` (`Orbit/Sain/SainPersonality.cs:147`) roda a cada bot, sem guardar a propriedade. É lento, mas só na espera inicial e na resolução por agente.
- `MapBrainToArchetype` (`Orbit/Sain/SainPersonality.cs:173`) traduz: Timmy → Timmy; Rat, Coward e SnappingTurtle → Cautious; Normal → Average; Wreckless e Chad → Aggressive; GigaChad → VeryAggressive.
- `PersonalityProfile`: `Roll` (`Orbit/Sain/PersonalityProfile.cs:90`) sorteia os valores uma vez por esquadrão. `RollExtractThresholdFor` (`Orbit/Sain/PersonalityProfile.cs:71`) sorteia o limite de cada membro. `ResolveTable` (`Orbit/Sain/PersonalityProfile.cs:113`) lê as opções com `ArchetypeTable`.
- A personalidade só vale para PMC. Scav de jogador usa as opções globais.
- `PersonalityFallback`: valores fixos para quem não tem personalidade. PMC sem personalidade: 70% missão, 15% matar, 15% saque (`Orbit/Sain/PersonalityFallback.cs:16`).

**Lógica a aproveitar:** resolver a personalidade em poucos tipos e sortear uma vez, para a leitura depois ser barata.

⚠️ **Dependência.** O plugin exige o SAIN, e esta integração só sabe ler o SAIN. Com o Cortex no lugar dele, o ORBIT não carrega.

## 7. Tipos de bot — `BotType`, `LootingFaction`, `ExtractFaction` e `BotTypeUtils`

`BotTypeUtils`: mesmo desenho do LootingBots, com grupo próprio de Goons. `IsBotEnabled` (`Orbit/Helpers/BotTypeUtils.cs:88`) traduz a função. `IsBoss` (`Orbit/Helpers/BotTypeUtils.cs:176`) usa `switch`, **sem a lista nova a cada chamada** do LootingBots. `WillBeAPlayerScav` (`Orbit/Helpers/BotTypeUtils.cs:203`) é igual.

## 8. Diferenças dos forks

Nenhum arquivo deste bloco muda nos forks.

## 9. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| O2-C1 | Dados compactos de agente e esquadrão, com id reaproveitado. | **Aproveitar a lógica** com código próprio. |
| O2-C2 | Plano de longo prazo por esquadrão, sem olhar o jogador (a convergência do O03 é à parte). | **Aproveitar a lógica**: base das quests do Cortex (`simulacao-quests-e-objetivos-raid.md`). |
| O2-C3 | Tempo de saque que não conta durante combate. | **Aproveitar a lógica**. |
| O2-C4 | Memória de falha por bot e por esquadrão. | **Aproveitar a lógica**: alvo ruim sai sozinho do plano. |
| O2-C5 | Detecção de ilha de malha. | **Aproveitar a lógica** no destravamento (S8-C2). |
| O2-C6 | Saída sozinha do ferido, olhando a tendência de vida. | **Aproveitar a lógica**. |
| O2-C7 | Limite de saque por membro, somado no esquadrão. | **Aproveitar a lógica**. |
| O2-C8 | Personalidade em poucos tipos, sorteada uma vez. | **Aproveitar a lógica**, com um eixo só (S14a-C2). |
| O2-C9 | O ORBIT exige o SAIN para carregar. | Decidir: com o Cortex, o ORBIT sai, ou precisa de uma adaptação. |
| O2-C10 | Esquadrão de muitos campos soltos. | Agrupar por assunto no Cortex. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `Agent`

`IsActive` · `IsLeader` · `SoloExtractReason` · `SoloExtractTarget` · `SoloLootThresholdRolled` · `EmergencyHpLow` · `EmergencyHpLowTime` · `EmergencyLowSince` · `EmergencyHpHist` · `EmergencyHpHistTime` · `EmergencyHpHistCount` · `EmergencyExtractStillSince` · `EmergencyExtractLastPos` · `OwnMiniLootValueThreshold` · `ToString`

### `AreaSweepJob`

`Handle` · `Commands` · `Hits`

### `Guard`

`CoverPoint` · `WatchTimeout` · `WatchDirections` · `ToString`

### `Look`

`Target`

### `Movement`

`Infinity` · `Target` · `Path` · `CurrentCorner` · `Retry` · `Speed` · `Pose` · `Sprint` · `Prone` · `VoxelUpdatePacing` · `ToString`

### `HardStuck`

`PositionHistory` · `AverageSpeed` · `LastUpdate` · `Timer` · `TeleportCount` · `LastTeleportPos` · `ToString`

### `SoftStuck`

`LastPosition` · `LastSpeed` · `LastUpdate` · `Timer` · `Reset` · `ToString`

### `Stuck`

`Pacing` · `IdleRescueSince` · `IdleRescued` · `SpawnIslandSeenAt` · `SpawnIslandRescued` · `SpawnIslandAttempts` · `SpawnIslandNextProbeAt` · `ToString`

### `Entity`

`GetHashCode` · `operator`

### `ComponentArray`

`_data` · `Add` · `ToString`

### `EntityArray`

`Values` · `_idSlots` · `_freeIds`

### `AgentArray`

`Add`

### `SquadArray`

`Add`

### `Dataset`

`_components` · `_componentsTypeMap` · `AddEntityComponents` · `RemoveEntity` · `RegisterComponent` · `GetComponentArray` · `ToString`

### `AgentData`

`AddEntity`

### `SquadData`

`AddEntity`

### `MainObjective`

`CellCoords` · `Position` · `Completed` · `KillsRoamStartedAt` · `LootValueStartedAt` · `LootValueEnteredAt` · `LootValueLastEngagedAt` · `LootValueInterrupted` · `LootValueTotal` · `QuestTitle`

### `Objective`

`Location` · `ArrivalPath` · `DispatchTime` · `ExfilOutsideTriggerSince` · `ToString`

### `SquadObjective`

`Location` · `LocationPrevious` · `CoverPoints` · `StartTime` · `Duration` · `DurationAdjusted` · `ToString`

### `Squad`

`Members` · `TargetMembersCount` · `LastLootCell` · `LastKnownCell` · `RecentlyRefreshedCells` · `SpawnCell` · `ExtractRequestedReason` · `ExtractValueRandomization` · `RecentlyVisitedPoiCooldowns` · `MainObjectives` · `CombatCallerLastSeenAt` · `PreInterruptObjectiveLocation` · `LastOpportunisticCorpseScanTime` · `CorpseWatchdogLocId` · `CorpseWatchdogSince` · `LastDecisionTickTime` · `DecisionThrottled` · `SpawnPosition` · `DerivedEntryPoint` · `ExfilEligibilityLogged` · `NearestExfilCachedAt` · `Archetype` · `Personality` · `SainResolutionPending` · `PendingOwnKillKillerAgentId` · `PendingOwnKillCorpseLocId` · `PendingDeadMemberRecoveryProfileId` · `PendingDeadMemberRecoveryValue` · `Leader` · `AddAgent` · `RemoveAgent` · `ToString`

### `MainObjectiveBuilder`

`SquadAlreadyHasQuest`

### `PersonalityFallback`

`PmcMainCountMin` · `PmcMainCountMax` · `PmcMixQuest` · `PmcMixKills` · `PmcMixLootValue` · `KillsRoamDuration` · `LootCoverage` · `ScavengeSweepRadius` · `SplinterSearchRadius` · `TopLootCellsMax` · `LockedDoorUnlockProba`

### `PersonalityProfile`

`MainMixQuestWeight` · `MainMixKillsWeight` · `MainMixLootValueWeight` · `MainCount` · `KillsRoamDuration` · `TopLootCellsMax` · `ExtractLootThreshold` · `LootCoverage` · `ScavengeSweepRadius` · `SplinterSearchRadius` · `MiniLootValueThreshold` · `LockedDoorUnlockProba` · `SprintPropensity` · `GetMiniLootThresholdFor`

### `ArchetypeTable`

`MainMixQuest` · `MainMixKills` · `MainMixLootValue` · `MainCount` · `KillsRoamDuration` · `TopLootCellsMax` · `ExtractLootThreshold` · `LootCoverage` · `ScavengeSweepRadius` · `SplinterSearchRadius` · `MiniLootValueThreshold` · `LockedDoorUnlockProba` · `SprintPropensity`

### `SainPersonality`

`_initAttempted` · `_typesResolved` · `_botManagerComponentType` · `_ePersonalityType` · `_botsProperty` · `_instanceProperty` · `_cachedBotManager` · `_cachedBotManagerWorld` · `IsSainAvailable` · `InitIfNeeded` · `ContainsToken`

### `BotTypeUtils`

`HasScav` · `HasPmc` · `HasPlayerScav` · `HasRaider` · `HasCultist` · `HasBoss` · `HasFollower` · `HasBloodhound` · `HasGoon` · `IsPMC` · `IsScav` · `IsGoon` · `IsCultist` · `IsRaider` · `IsBloodhound`
