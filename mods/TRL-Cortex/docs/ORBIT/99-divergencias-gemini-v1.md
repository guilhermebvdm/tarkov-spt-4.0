---
title: ORBIT — Divergências com a análise Gemini v1
date: 2026-11-05
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-05)
executor: Claude
---

# ORBIT — Divergências com a análise Gemini v1

> Compara [`_gemini-v1/ORBIT/analise-mod-orbit.md`](../_gemini-v1/ORBIT/analise-mod-orbit.md) com a reanálise.

## Resumo

A estrutura geral está certa: os quatro blocos, a prioridade 19 e a ideia de usar a camada como interruptor. Mas o documento antigo tem 138 linhas para um mod de 18334, e fica na superfície. Ele descreve o que os nomes sugerem e não confere o efeito. Erra em pontos que mudariam decisões, como a convergência, e não viu nenhum dos defeitos graves.

## 1. Erros factuais

| # | Gemini v1 disse | O código mostra | Ref |
|---|---|---|---|
| E1 | A convergência é *player-blind*, sem mira direta | O campo aponta para a posição dos humanos vivos: `CalculateConvergence` (`Orbit/Systems/WaypointSystem.cs:253`). É ímã fraco, mas olha o jogador | O03 §4.3 |
| E2 | A reserva impede dois bots de correrem à mesma caixa | O sorteio não olha a reserva. `TryClaim` (`Orbit/Systems/WaypointSystem.cs:1442`) decide só na chegada | O03 §5.1 |
| E3 | Três falhas num ponto vão para a lista negra pessoal | A marca vai para o esquadrão inteiro: `TrackArrivalFailure` (`Orbit/Tasks/Actions/GotoObjectiveAction.cs:444`) | O05 §4 |
| E4 | Cada célula tem nível de congestionamento | `Congestion` (`Orbit/Systems/WaypointSystem.cs:21`) é escrito e nunca lido para decidir. O que age é a repulsão | O03 §4.2 |
| E5 | O bot fica em pé no collider esperando o tempo de guarda | `GuardAction` (`Orbit/Tasks/Actions/GuardAction.cs:19`) vai à cobertura, agacha, mede e alterna o olhar | O05 §5 |
| E6 | O ORBIT recua ao ver a camada de combate do SAIN | Só a camada solo: `SainCombatLayerName` (`Orbit/Brain/OrbitBrainLayer.cs:44`). A de grupo tem outro nome | O01 §5.1 |
| E7 | A dependência do SAIN é excessiva, pelo nome de camada | É maior: o mod nem carrega sem ele (`BepInDependency` no `Plugin`, `Orbit/Plugin.cs:36`) | O02 §6 |

## 2. Omissões que importam

| # | O que faltou | Ref |
|---|---|---|
| O1 | Bot removido por outro sistema fica na lista | O01 §5.1, O05 §7 |
| O2 | Patches que não veem o convidado do FIKA | O03 §7 |
| O3 | Teleporte de resgate atravessando parede e porta | O04 §5 |
| O4 | PMC abre porta trancada sem chave | O04 §4 |
| O5 | Destrancar fora do caminho sincronizado do FIKA | O04 §4 |
| O6 | Airdrop morto, e Reserve sem extração | O03 §7, §8 |
| O7 | Filtros copiados que divergiram | O03 §5.2 |
| O8 | Interrupção de combate descarta o ponto | O06 §5 |
| O9 | Transferir antes de trocar, e por que o rollback falha | O07 §6 |
| O10 | Saída forçada fora da zona, e bot levando o V-Ex | O05 §6 |
| O11 | Todo o sistema de saque e de troca de equipamento | O06, O07 |
| O12 | Personalidade, objetivos e limite de saque por membro | O02 |

## 3. Proposta que não vale mais

A seção 5 fala em Raid Director e Squad Coordinator que absorvem o ORBIT. A direção segue válida e combina com a decisão em formação do usuário ([perguntas §9](../perguntas-para-depois.md)). A promessa de "zero alocação" e os 30 a 60 Hz nunca foram medidos. As regras do Cortex vêm das conclusões dos blocos, não desse texto.

## 4. O que estava certo

| Afirmação | Conferido em |
|---|---|
| A camada só liga e desliga, com ação vazia | `IdleAction` (`Orbit/Brain/OrbitBrainLayer.cs:19`) |
| Espera de 15 s depois do combate | `timeSinceSainCombatEnded` (`Orbit/Brain/OrbitBrainLayer.cs:211`) |
| "Sim" global e "não" por esquadrão no alcance | `_squadUnreachable` (`Orbit/Systems/WaypointSystem.cs:91`) |
| Ponto de socorro só muda com 8 m | `CombatCallerWaypoint` (`Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:180`) |
| Espera de 10 minutos na região saqueada, no padrão | `PmcLootCellCooldownSeconds` (`Orbit/Plugin.cs:554`) |
