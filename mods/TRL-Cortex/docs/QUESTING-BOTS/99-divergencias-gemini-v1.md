---
title: QuestingBots — Divergências com a análise Gemini v1
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude
---

# QuestingBots — Divergências com a análise Gemini v1

> Compara [`_gemini-v1/QUESTING-BOTS/analise-mod-questing-bots.md`](../_gemini-v1/QUESTING-BOTS/analise-mod-questing-bots.md) com a reanálise.

## Resumo

A visão geral está certa: as camadas, a lista de ações e o fato de o mod usar o motor do jogo. Mas são 179 linhas para um mod de 28217. O documento lê os nomes e não confere o efeito, e por isso erra a prioridade do sono, o papel da camada de reagrupar e o conflito com o ORBIT. E não vê o que mais importa: a decisão central, a API, o ponto de saída do bot e os defeitos.

## 1. Erros factuais

| # | Gemini v1 disse | O código mostra | Ref |
|---|---|---|---|
| E1 | O sono tem prioridade 99 | É 250, no arquivo de configuração | Q02 §3 |
| E2 | O sono suspende a patrulha e congela a árvore de decisão | Apaga o objeto inteiro do bot: `SetActive` (`Client/BotLogic/Sleep/SleepingAction.cs:28`) | Q02 §6 |
| E3 | A camada de reagrupar age quando o seguidor passa do limite e força corrida | Só age com o chefe em perigo: `CurrentDecision` (`Client/BotLogic/Follow/BotFollowerRegroupLayer.cs:42`). A corrida depende das regras normais: `CanSprint` (`Client/BotLogic/Follow/FollowerRegroupAction.cs:46`) | Q03 §5 |
| E4 | ORBIT atropela o QuestingBots pela prioridade 19 contra 18 | Isso não acontece: os dois nem carregam juntos, por incompatibilidade declarada em `QuestingBotsPlugin` (`Client/QuestingBotsPlugin.cs:24`) | Q01 |
| E5 | Só usa quests dos traders e posições em JSON | São 751 quests à mão, mais spawn, chefes e airdrop: `LoadAllQuests` (`Client/Components/BotQuestBuilder.cs:88`) | Q04 §4 |
| E6 | Escolhe por listas de pontos e distância simples | Usa nota com ruído, desejo e rumo: `GetRandomQuest` (`Client/Controllers/BotJobAssignmentFactory.cs:652`) | Q04 §5 |
| E7 | Gera PMCs e scavs | Gera PMC e scav de jogador. Scav comum ele só limita: `TrySpawnFreeAndDelayPatch` (`Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:16`) | Q07 §6 |
| E8 | O bot destranca com sua chave | A chave pode ser criada na hora, por sorteio: `TryGiveKeyToBot` (`Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:172`) | Q05 §5 |
| E9 | O arquivo de prioridades fica em `Client/Helpers` | Fica em `Shared/Configuration` | Q02 §3 |

## 2. Omissões que importam

| # | O que faltou | Ref |
|---|---|---|
| O1 | Decisão central com 17 valores, e só 4 agem | Q03 §3 |
| O2 | API pública e capacidades com duas versões | Q02 §5, §7 |
| O3 | Ponto único de saída do bot | Q02 §7 |
| O4 | Hive mind, seguidores, separação de grupo | Q03 §5 a §7 |
| O5 | Rumo pela saída mais distante, e o cálculo quebrado | Q04 §5 |
| O6 | Seguidor preso que nunca desiste | Q03 §5 |
| O7 | Vaga de quest presa até o fim da raid | Q06 §6 |
| O8 | Abrir chama fechar | Q05 §5 |
| O9 | Corrente de alavancas, sem extração no fim | Q05 §4 |
| O10 | Chave no container seguro, e o que acontece no coop | Q05 §5, Q06 §8 |
| O11 | Bots gerados contam como humanos para o spawn | Q07 §6 |
| O12 | Cérebro sorteado para PMC | Q08 §6 |
| O13 | Licença CC BY-NC-SA | Q04 §6, Q08 §3 |
| O14 | Falta de testes de lógica | Q09 §5 |

## 3. Proposta que não vale mais

A seção 7 une a navegação do ORBIT às ações do QuestingBots. A direção segue boa, mas três pontos caíram:

- **Convergência:** saiu do núcleo do Cortex (perguntas §9).
- **Supressão de audição para emboscada:** era um truque contra o SAIN. Com combate e paz no mesmo mod, não precisa.
- **"Zero alocação" e `NativeArray`:** são metas sem medição. Não servem de decisão.

O motor próprio foi decidido em 2026-11-06, mas por outros motivos: custo fixo e teleporte do motor do jogo (perguntas §15).

## 4. Correções no documento de design

[`simulacao-quests-e-objetivos-raid.md`](../simulacao-quests-e-objetivos-raid.md) repetia pontos desta análise. Corrigi em 2026-11-06:

- "Busca a cada 250 ms": 250 ms é o limite do laço, não o ritmo.
- "Pré-requisitos de traders": o mod lê só nível e quest anterior.
- Tabela comparativa: o QuestingBots tem emboscada e micro-comportamento.

## 5. O que estava certo

| Afirmação | Conferido em |
|---|---|
| Deita para plantar | `lay` (`Client/BotLogic/Objective/PlantItemAction.cs:14`) |
| Olha para trás ao plantar | `TryLookToLastCorner` (`Client/BotLogic/Objective/PlantItemAction.cs:43`) |
| Sono com filtro a cada 250 ms por bot | `Where` (`Client/BotLogic/Sleep/SleepingLayer.cs:81`) |
| Emboscada desliga a audição, por causa do SAIN | `TrySetIgnoreHearing` (`Client/BotLogic/Objective/AmbushAction.cs:102`) |
| Incompatível com o ORBIT | `QuestingBotsPlugin` (`Client/QuestingBotsPlugin.cs:24`) |
| Usa o motor do jogo | `GoToByWay` (`Client/Helpers/BotPathingHelpers.cs:60`) |
| Laço síncrono com cronômetro na escolha | `QuestSelectionTimeout` (`Client/Controllers/BotJobAssignmentFactory.cs:589`) |
