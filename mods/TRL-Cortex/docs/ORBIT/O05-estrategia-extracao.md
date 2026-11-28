---
title: ORBIT — O05 — Estratégia do esquadrão, ida ao objetivo, vigia e extração
mod: ORBIT 1.2.1 (original) + forks 1.2.2 e 1.2.3 como delta
date: 2026-11-05
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-05)
executor: Claude (formato profundo)
---

# ORBIT — O05 — Estratégia do esquadrão, ida ao objetivo, vigia e extração

> Fonte: `mods/ORBIT/original` (caminhos relativos a essa pasta). Lista: [`O05-lista-arquivos.txt`](O05-lista-arquivos.txt). Inventário: [`O05-inventario-membros.md`](O05-inventario-membros.md) (4 arquivos, 2768 linhas).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **O esquadrão decide num laço.** A cada passada, confere o que é mais urgente: socorrer colega, sair do mapa, olhar um corpo ou seguir o plano.
- **Cada membro tem seu alvo.** O líder vai ao ponto do grupo, e os outros pegam pontos próximos. Isso espalha o esquadrão sem separá-lo.
- **Vigia é bem pensada.** O bot vai a uma cobertura, mede em volta e passa a olhar as linhas de visão mais longas.
- **O bot sai do mapa por quatro motivos:** cumpriu os objetivos, a raid está acabando, juntou loot suficiente, ou está ferido.
- **Sete vigias de tempo evitam bot parado.** Cada uma nasceu de um bug, e o código ficou cheio de remendos. O Cortex deve resolver isso com uma regra só.
- **Bot "vivo e desmontado": o mecanismo está confirmado.** Se outro sistema remover o bot, o ORBIT não fica sabendo e continua comandando o que sobrou. Não sei quem removeu o bot daquela raid.
- **Reserve:** sem saída válida, o esquadrão continua rondando até a raid acabar.
- **Bot também extrai "trapaceando":** se não consegue entrar na zona de saída, ele some de onde está.
- **O próprio autor já viu o problema da sala trancada.** O código registra que um teleporte antigo largava bots em salas trancadas, e foi removido. O resgate do O04 ainda permite o mesmo efeito.

## 2. Respostas às perguntas do bloco

1. **Como o esquadrão decide o próximo objetivo?** §3.
2. **Como funcionam vigia e extração?** §5 e §6.
3. **O que acontece se o bot sai ou é removido?** §7.

## 3. O laço do esquadrão — `GotoObjectiveStrategy`

`Update` (`Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:69`) passa por cada esquadrão, nesta ordem:

1. Resolve a personalidade, se ainda falta.
2. Vigia de corpo: desiste depois de 180 s sem avanço (`CorpseStuckTimeoutSeconds`, `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1419`).
3. Fecha o corte de malha de porta trancada que o esquadrão não precisa mais.
4. Refaz a memória de alcance quando o líder muda de célula (`RefreshUnreachabilityAroundLeader`, `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1249`).
5. Atualiza os objetivos principais (`TickMainObjectives`, `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1076`).
6. Socorro: quem entra em combate vira o chamador, e os outros vão até ele (`DetectAndUpdateCombatCaller`, `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1327`).
7. Confere o tempo da raid (`CheckTimeExtractTrigger`, `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1376`).
8. Se pediu extração, larga tudo e vai à saída.
9. Corpo visto no caminho interrompe o plano, e o esquadrão retoma depois.
10. Sem alvo, pede um (`AssignNewObjective`, `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1473`). Com alvo, atualiza os membros (`UpdateAgents`, `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:612`).

**Término de objetivo.** `CheckMainCompletion` (`Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1098`) fecha Kills pelo tempo, LootValue por tempo engajado ou célula limpa (`IsLootCellCleaned`, `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1222`) e Quest na chegada.

**Socorro barato.** O ponto de encontro só muda se o chamador andar mais de 8 m (`CombatCallerWaypoint`, `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:180`). Criar um ponto novo a cada passada refazia o caminho de todos durante a luta inteira.

**Scav parece scav.** Em ponto de patrulha, ele para de 10 a 120 s (`_scavSyntheticIdleDuration`, `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:36`), com vigia ativa. Sem isso, parecia hiperativo.

**Membros.** O líder vai ao ponto do grupo, e os outros pegam alvos próximos. Quem matou tem prioridade no corpo. Um membro só troca de alvo quando chega ou o alvo é descartado, para não largar saque no meio.

⚠️ O comentário de `TickMainObjectives` diz que esquadrão sem objetivos pede extração, mas o método sai logo no início nesse caso.

**Lógica a aproveitar:** uma ordem clara de urgência e o alvo por membro em volta do alvo do grupo.

## 4. Ida ao objetivo — `GotoObjectiveAction`

`GotoObjectiveAction` (`Orbit/Tasks/Actions/GotoObjectiveAction.cs:18`) leva o bot e decide a chegada. Para loot e missão, exige visão real do ponto (`HasArrivalLineOfSight`, `Orbit/Tasks/Actions/GotoObjectiveAction.cs:565`), senão o bot saquearia através da parede. Aceita chegada a até 4 m se o bot parou e enxerga o ponto, porque o caminho costuma terminar um pouco antes. Corpo aceita só 2,5 m, ou o saque pareceria telecinese.

Corrida: `ShouldSprintToObjective` (`Orbit/Tasks/Actions/GotoObjectiveAction.cs:386`) corre de longe e anda nos últimos 50 m, porque o bot enxerga melhor andando.

**Sete vigias contra bot parado:**

| Vigia | Tempo | O que faz |
|---|---|---|
| Parado a caminho (`StuckEnRouteThresholdSeconds`, `Orbit/Tasks/Actions/GotoObjectiveAction.cs:63`) | 30 s | Descarta o ponto |
| Sem visão na chegada (`LoSBlockedTimeoutSeconds`, `Orbit/Tasks/Actions/GotoObjectiveAction.cs:400`) | 10 s | Descarta o ponto |
| Vigiando em vez de saquear (`GuardOnLootPoiTimeoutSeconds`, `Orbit/Tasks/Actions/GuardAction.cs:64`) | 5 s | Descarta o ponto |
| Falhas do mesmo membro (`TrackArrivalFailure`, `Orbit/Tasks/Actions/GotoObjectiveAction.cs:444`) | 3 vezes | Descarta o ponto |
| Falhas de todos (`UnreachableBlacklistThreshold`, `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1414`) | 5 vezes | Descarta o ponto |
| Corpo sem avanço | 180 s | Descarta o corpo |
| Fora da zona de saída (`ExfilOutsideTriggerForceExtractSeconds`, `Orbit/Tasks/Actions/GotoObjectiveAction.cs:59`) | 15 s | Força a extração |

**Lição para o Cortex:** cada vigia corrige um caso. Melhor uma regra só, que olha progresso real, com uma lista de saídas.

**Registro do autor sobre sala trancada.** O código conta que um teleporte antigo largava bots dentro de salas trancadas (`TP`, `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:294`), e por isso foi removido. O resgate do O04 ficou e permite o mesmo efeito por outro caminho.

## 5. Vigia — `GuardAction` e `Comparer`

`GuardAction` (`Orbit/Tasks/Actions/GuardAction.cs:19`) leva o bot à cobertura, agacha e mede. `SubmitAreaSweepJob` (`Orbit/Tasks/Actions/GuardAction.cs:188`) testa até 25 direções: a parede, o objetivo, volta completa, o caminho de chegada, portas e coberturas. `CompleteAreaSweepJob` (`Orbit/Tasks/Actions/GuardAction.cs:296`) guarda as 5 linhas mais longas, ordenadas por `Comparer` (`Orbit/Tasks/Actions/GuardAction.cs:326`). O bot alterna entre elas a cada 2,5 a 10 s.

**Jobs do Unity.** A medição usa `RaycastCommand`, que roda fora da linha principal do jogo. É um exemplo real para a prova de conceito de Jobs do Cortex. `DrainAreaSweepJob` (`Orbit/Tasks/Actions/GuardAction.cs:285`) existe porque interromper a medição vazava memória nativa.

**Lógica a aproveitar:** olhar para onde um inimigo pode aparecer, medido no lugar, sem dado pronto no mapa.

## 6. Extração — `ExtractAction`, `VExState` e `GotoObjectiveAction`

**Quatro motivos para sair:** todos os objetivos cumpridos, raid acabando, limite de loot (O06) e bot ferido.

**Ferido.** `UpdateEmergencyExtract` (`Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:450`) dispara com queda real de vida, testada em duas janelas para ignorar um tiro isolado, ou com menos de 50% por 60 s. Vale só para PMC e scav de jogador (`CanSoloExtract`, `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:425`). Se a vida se recupera, ele volta ao grupo.

**Na saída.** `ExtractAction` (`Orbit/Tasks/Actions/ExtractAction.cs:25`) tem dois modos:

- A pé: ajoelha por 5 s e sai (`FootExtractStandTime`, `Orbit/Tasks/Actions/ExtractAction.cs:33`). Cada membro sai quando chega.
- Carro (V-Ex): espera o grupo por até 90 s (`VExWaitTimeout`, `Orbit/Tasks/Actions/ExtractAction.cs:43`), conta 60 s (`VExCountdownSeconds`, `Orbit/Tasks/Actions/ExtractAction.cs:38`) e todos saem juntos.

⚠️ **Bot leva o carro.** `DespawnSquadAtVEx` (`Orbit/Tasks/Actions/ExtractAction.cs:174`) marca a saída como indisponível, e o jogador perde o V-Ex. O autor fez de propósito.

⚠️ **Saída trapaceada.** Após 3 falhas (`TrackArrivalFailure`) ou 15 s fora da zona, o bot extrai de onde está. `ActivateExfilForBot` (`Orbit/Tasks/Actions/GotoObjectiveAction.cs:522`) força a saída, e `ForceDespawn` (`Orbit/Tasks/Actions/ExtractAction.cs:236`) cobre o ferido parado. O jogador pode ver bot sumir perto de uma saída.

⚠️ **Sem alavanca.** Saída `Manual` (`Orbit/Tasks/Actions/GotoObjectiveAction.cs:540`) falha com o aviso "no switch logic yet": o ORBIT não sabe acionar nada.

**Reserve.** Sem saída válida, o esquadrão registra o aviso e volta ao despacho normal (`AssignNewObjective`). Ele ronda até o fim da raid.

**Lighthouse.** O log de 02/11 tem esse mesmo aviso em Lighthouse, nos esquadrões 0, 3, 6 e 11. Não sei o motivo. Uma pista: o config da instalação usa "Extract allowed for = All", e o padrão é só PMC e scav de jogador, então scav comum também pede extração.

⚠️ `_vexSquadStates` (`Orbit/Tasks/Actions/ExtractAction.cs:56`) não é limpo quando um esquadrão some. Com id reaproveitado, um esquadrão novo pode herdar o tempo do antigo. Latente.

**Lógica a aproveitar:** os quatro motivos e o teste de vida em duas janelas. A saída forçada não entra no Cortex: mesma regra da §11 das perguntas.

## 7. Bot removido — a pista do "vivo e desmontado"

`RemoveFromMap` (`BotLeaveData.cs:121`) avisa quem escuta `OnLeave`, depois desativa e desmonta o bot. Quem chama: o próprio jogo, o SAIN e o ORBIT.

O ORBIT só limpa o agente na morte ou na extração dele (`DespawnAgent`, `Orbit/Tasks/Actions/ExtractAction.cs:204`), e não escuta `OnLeave` (O01 §5.1). Portanto, se outro sistema remove o bot, o agente fica na lista, e o ORBIT segue mandando ordens a um bot sem peças. É exatamente o sintoma de `Рауль Морган` no log de 02/11: vivo, sem `Mover`, com ordens de saque falhando.

**Confirmado:** o mecanismo. **Não confirmado:** quem removeu aquele bot. O log não tem `RemoveFromMap failed` nem `LeaveData already gone`, então não foi a extração do ORBIT. O SAIN já tinha sido descartado, porque marca o bot como morto.

**Errata (2026-11-06): causa mais provável do `Рауль Морган`.** O estudo do QuestingBots mostrou um mecanismo que eu não tinha visto, e ele vem da extração do próprio ORBIT:

1. Extrair chama `RemoveFromMap` (`Orbit/Tasks/Actions/ExtractAction.cs:220`), que desmonta o bot. No FIKA, o objeto volta ao pool (`ReturnToPool`, `HostGameController.cs:155`).
2. O pool só limpa os componentes registrados (`RegisteredComponentsToClean`, `AssetPoolObject.cs:257`). O `OrbitLootHandler` não é registrado e fica no objeto.
3. Um bot novo nasce nesse objeto (`PopOrCreate`, `AssetPoolAbstractClass-1.cs:440`).
4. `BotLootState` acha o handler antigo (`GetComponent`, `Orbit/Tasks/Actions/LootContainerAction.cs:687`) e só chama `Init` quando ele não existe. O handler segue com o bot extraído.

O bot novo manda ordens a um bot que saiu do mapa: vivo, porque nunca morreu, sem peças e com o nome antigo. O log combina: `Рауль Морган` falha duas linhas depois do nascimento de `Kagaro Nokano`. O QuestingBots trata esse risco de propósito (`ReturnToPoolPatch`, Q01), e o ORBIT não tem nada parecido.

**Limite:** é leitura de código mais um indício de log. O log não prova que o `Рауль` extraiu, porque essa linha é escondida por "Quiet logging". O `DespawnBot` do FIKA faz algo parecido, mas só por comando de console. O furo acima segue valendo para bots removidos por outro sistema.

**Outros efeitos desse furo:** o esquadrão conta um membro fantasma, e a espera do V-Ex só termina pelo tempo limite.

**Regra para o Cortex:** escutar toda saída do bot, por qualquer caminho, e limpar tudo no mesmo ponto.

## 8. Diferenças dos forks

Nenhum dos 4 arquivos muda nos forks 1.2.2 e 1.2.3.

## 9. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| O5-C1 | Laço do esquadrão com ordem clara de urgência. | **Aproveitar a lógica**. |
| O5-C2 | Alvo por membro em volta do alvo do grupo. | **Aproveitar a lógica**. |
| O5-C3 | Socorro: colegas vão até quem entrou em combate. | **Aproveitar a lógica**, com combate e deslocamento no mesmo mod. |
| O5-C4 | Sete vigias contra bot parado. | Uma regra de progresso real, com lista de saídas. |
| O5-C5 | Vigia pelas linhas de visão mais longas. | **Aproveitar a lógica**. Serve de exemplo para a prova de Jobs. |
| O5-C6 | Quatro motivos para extrair, com vida testada em duas janelas. | **Aproveitar a lógica**. |
| O5-C7 | Saída forçada fora da zona. | Não usar. Bot sai pela zona, ou continua jogando. |
| O5-C8 | Bot removido por outro sistema fica na lista. | Escutar toda saída do bot e limpar num ponto só. |
| O5-C12 | Componente de mod fica no objeto do jogador quando ele volta ao pool. | Todo componente do Cortex é removido ao voltar ao pool (Q1-C4). |
| O5-C9 | Nenhuma lógica de alavanca para saída. | Plano com pré-requisito (perguntas §10). |
| O5-C10 | Bot leva o V-Ex e o jogador perde a saída. | Manter, com as regras do jogador: pagar e esperar 60 s no raio de ação ([perguntas §12](../perguntas-para-depois.md)). |
| O5-C11 | Reserve: rondar até o fim da raid. | Definir saída real por mapa (O3-C7). |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `GotoObjectiveStrategy`

`_moveTimeout` · `_guardDuration` · `_guardDurationCut` · `_adjustedGuardDuration` · `UpdateScore` · `Activate` · `Deactivate` · `_splinterScratch` · `_agentSkipScratch` · `UnionWithAgentSkips` · `_emergencyHpParts` · `EmergencyDropWindowSeconds` · `EmergencyMinDropFraction` · `EmergencyRecoverFraction` · `EmergencyFallSubWindowSeconds` · `EmergencyFallEps` · `EmergencyMaxSampleGapSeconds` · `EmergencyStagnantLowFraction` · `EmergencyStagnantLowSeconds` · `EmergencyBleedStoppedSeconds` · `CanSoloExtract` · `ClearEmergencyExtract` · `UpdateEmergencyExtract` · `CorpseValueSkippedByAnyMember` · `SquadAnyMemberInCombat` · `HpFromAtLeastAgo` · `HpFraction` · `ShouldDeferDecisionTick` · `UnreachabilityRefreshCooldownSeconds` · `ShouldUseIndependentDispatch` · `ActiveIndependentMain` · `RollExtractThreshold` · `UnreachableBlacklistThreshold` · `AnyMemberDesignatedForCorpse` · `SquadAnyMemberPursuingCorpse` · `GetInProgressMainAnchor` · `ShufflePickCoverPoints` · `ResetDuration` · `AdjustDuration`

### `GotoObjectiveAction`

`UtilityBase` · `UtilityBoost` · `UtilityBoostMaxDistSqr` · `WalkApproachDistanceSqr` · `NavSnapArrivalRadius` · `NavSnapArrivalRadiusSqr` · `CorpseNavSnapArrivalRadius` · `CorpseNavSnapArrivalRadiusSqr` · `DispatchGraceSeconds` · `StuckEnRouteMoveDistSqr` · `UpdateScore` · `Deactivate` · `TrackLoSBlocked` · `ClearLoSBlockedTracking` · `IsAgentInsideExfilTrigger` · `RequiresArrivalLoSCheck` · `IsLootableForAgent`

### `GuardAction`

`UtilityBoost` · `UtilityBase` · `InnerRadiusRatio` · `SweepAngle` · `MaxWatchCandidateCount` · `_candidateBuffer` · `_sortBuffer` · `UpdateScore` · `GuardOnLootPoiTimeoutSeconds` · `Update` · `Deactivate` · `angleStep`

### `Comparer`

`Instance`

### `ExtractAction`

`UtilityScore` · `_footExtractStartTime` · `UpdateScore` · `UpdateAgent` · `UpdateFootExtract` · `UpdateVExExtract` · `IsAllSquadAtVEx` · `DespawnAgent` · `Deactivate`

### `VExState`

`FirstArrivalTime` · `CountdownStartTime`
