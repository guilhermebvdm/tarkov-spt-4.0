---
title: QuestingBots — Q04 — Quests: modelo, construção, atribuição e dados
mod: QuestingBots 0.11.0
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (formato profundo)
---

# QuestingBots — Q04 — Quests: modelo, construção, atribuição e dados

> Fonte: `mods/SPTQuestingBots/original` (caminhos relativos a essa pasta). Lista: [`Q04-lista-arquivos.txt`](Q04-lista-arquivos.txt). Inventário: [`Q04-inventario-membros.md`](Q04-inventario-membros.md) (15 arquivos, 3451 linhas, 18 tipos).
> Liga com: Q03 (decisão e extração), Q05 (execução dos passos), O02 e O03 (plano e pontos do ORBIT), [`simulacao-quests-e-objetivos-raid.md`](../simulacao-quests-e-objetivos-raid.md).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **Três níveis:** quest, objetivo e passo. A quest diz quem pode e quando. O objetivo diz onde. O passo diz o que fazer.
- **Duas fontes de quests.** As reais do jogo, lidas do servidor, e 751 quests escritas à mão para 13 mapas, com posições exatas.
- **Truque bom:** o mod não precisa saber em que mapa cada quest fica. Ele lê as zonas da quest e procura essas zonas no mapa carregado. Quest de outro mapa fica sem posição e é ignorada.
- **Escolha por nota, com ruído.** Cada quest ganha pontos por estar perto e por ser desejável, e perde por afastar o bot da saída escolhida. Ganha a maior nota.
- **Bot atravessa o mapa.** Cada um mira a saída mais distante dele e prefere quests naquela direção. É a mesma ideia do "vetor de travessia" do Cortex.
- **Defeito sério:** o ângulo até a saída subtrai a posição do bot duas vezes. A travessia não funciona como foi desenhada.
- **Três outros defeitos:** tempo de plantio guardado sem olhar a zona, laço que pode girar 250 ms parado, e limite de tempo por quest que ninguém lê.
- **Custo:** a construção é bem dividida entre quadros. A escolha não: ela roda inteira quando o bot pede. Nada foi medido.
- **Licença:** o QuestingBots é CC BY-NC-SA. Os pontos à mão não entram no Cortex sem decisão sua (§6).

## 2. Respostas às perguntas do bloco

1. **Como transforma quests reais e dados de mapa em tarefas de bot?** Lê as condições da quest, tira as zonas e os itens, e casa tudo com o que existe no mapa carregado (§4).
2. **Como escolhe a próxima tarefa?** Filtra o que o bot pode fazer, dá nota, pega a maior nota e vai ao objetivo mais próximo dela (§5).
3. **O custo disso cabe na proposta do Cortex?** A lógica cabe. A execução não, porque a escolha roda sem limite de tempo por quadro, e o laço de 250 ms estoura o orçamento de 1,2 ms. Sem medição (§7).

## 3. Modelo — `Quest`, `QuestObjective`, `QuestObjectiveStep`, `QuestAction`, `LootAfterCompleting`, `QuestZoneObjective`, `QuestItemObjective`, `QuestSpawnPointObjective`, `SptRawQuestClass` e `StoredQuestLocation`

**`Quest`** (`Client/Models/Questing/Quest.cs:19`) guarda as regras de quem pode fazer. `CanAssignBot` (`Client/Models/Questing/Quest.cs:174`) confere:

| Regra | Campo |
|---|---|
| Raid começou e está na janela de tempo | `MinRaidET` (`Client/Models/Questing/Quest.cs:201`) |
| Alarme do mapa ligado, se for quest de alarme | `AlarmQuest` (`Client/Models/Questing/Quest.cs:183`) |
| Alavancas na posição exigida | `RequiredSwitches` (`Client/Models/Questing/Quest.cs:188`) |
| Bot tem arma permitida | `HasAnyAllowedWeapon` (`Client/Models/Questing/Quest.cs:193`) |
| Tipo de bot e nível | `canAssignForBotType` (`Client/Models/Questing/Quest.cs:286`) |

`RequiredSwitches` é o que interessa à ideia da D-2: uma quest pode exigir alavanca em certa posição. A ligação com a extração fica para o Q05.

Quantos bots cabem numa quest é limitado por `MaxBots` (`Client/Models/Questing/Quest.cs:40`). Isso espalha os bots pelo mapa.

**`QuestObjective`** (`Client/Models/Questing/QuestObjective.cs:23`) é um lugar. O bot só o recebe se estiver na faixa de distância (`CanAssignBot`, `Client/Models/Questing/QuestObjective.cs:196`). `LootAfterCompleting` (`Client/Models/Questing/QuestObjective.cs:16`) define se ele saqueia depois. Variantes: zona (`QuestZoneObjective`, `Client/Models/Questing/QuestZoneObjective.cs:10`), item (`QuestItemObjective`, `Client/Models/Questing/QuestItemObjective.cs:11`) e ponto de nascimento (`QuestSpawnPointObjective`, `Client/Models/Questing/QuestSpawnPointObjective.cs:11`).

**`QuestObjectiveStep`** (`Client/Models/Questing/QuestObjectiveStep.cs:32`) é uma ação. `QuestAction` (`Client/Models/Questing/QuestObjectiveStep.cs:17`) tem andar, teleportar, segurar posição, emboscar, atirar de longe, plantar, acionar alavanca, pedir extração, fechar e abrir portas. A execução está no Q05.

O desenho é bom: uma quest nova é só dado. Nada de código novo para cada tarefa.

`SptRawQuestClass` (`Client/Models/Questing/SptRawQuestClass.cs:8`) só acrescenta o nome que o servidor manda. `StoredQuestLocation` (`Client/Models/Questing/StoredQuestLocation.cs:11`) guarda posições salvas por quem cria quests.

⚠️ **Limite que ninguém lê.** `MaxTimeOnQuest` (`Client/Models/Questing/Quest.cs:55`) pode vir no arquivo da quest, mas o limite real usa só o valor global (`MaxTimePerQuest`, `Client/Controllers/BotJobAssignmentFactory.cs:441`). Hoje nenhuma quest padrão define esse campo, então o efeito é zero. O mesmo vale para `chanceForSelecting` e `priority`, presentes numa quest e sem leitor no código.

## 4. Construção — `BotQuestBuilder`, `QuestHelpers`, `QuestMinLevelFinder` e `QuestValidationComponent`

`BotQuestBuilder` (`Client/Components/BotQuestBuilder.cs:22`) monta tudo em `LoadAllQuests` (`Client/Components/BotQuestBuilder.cs:88`). Enquanto não termina, o bot fica em espera de dados, e a IA do jogo cuida dele.

| Ordem | Fonte | O que vira |
|---|---|---|
| 1 | Quests reais do servidor (`GetAllQuestTemplates`, `Client/Components/BotQuestBuilder.cs:99`) | Quest só para PMC (`PMCsOnly`, `Client/Components/BotQuestBuilder.cs:112`) |
| 2 | Zonas do mapa (`FindObjectsOfType`, `Client/Components/BotQuestBuilder.cs:151`) | Passos das quests reais |
| 3 | Itens de quest no mapa (`LocateQuestItems`, `Client/Helpers/QuestHelpers.cs:114`) | Objetivos de item |
| 4 | Pontos de nascimento (`createSpawnPointQuest`, `Client/Components/BotQuestBuilder.cs:549`) | Vagar pelo mapa |
| 5 | Nascimento do jogador (`createGoToPositionQuest`, `Client/Components/BotQuestBuilder.cs:513`) | Spawn Rush |
| 6 | Zonas dos chefes (`getBossSpawnZones`, `Client/Components/BotQuestBuilder.cs:598`) | Caça ao chefe |
| 7 | Arquivos JSON (`LoadCustomQuests`, `Client/Components/BotQuestBuilder.cs:227`) | Quests à mão |

**Quest real vira tarefa assim.** `getAllZoneIDs` (`Client/Helpers/QuestHelpers.cs:231`) percorre as condições para concluir a quest e coleta zonas de visita, plantio, sinalizador e "estar na zona". `LoadQuest` (`Client/Components/BotQuestBuilder.cs:278`) cria um objetivo por zona, ainda sem posição.

Depois, `ProcessTrigger` (`Client/Components/BotQuestBuilder.cs:321`) percorre as zonas que existem no mapa carregado e dá posição só aos objetivos delas. **Quest de outro mapa fica sem posição e é descartada pelos filtros.** Nenhuma tabela liga quest a mapa.

**Ponto dentro da zona.** Zona grande pode ser um prédio inteiro. `findNavMeshPointForCollider` (`Client/Components/BotQuestBuilder.cs:402`) gera uma grade de pontos e `getPointCostForCollider` (`Client/Components/BotQuestBuilder.cs:453`) escolhe: perto do centro, sem subir de andar, e dentro da zona. A subida custa mais que a descida. Boa solução para "o centro do prédio cai no telhado".

**Item de quest.** Só vale item que existe no mapa e é item de quest (`QuestItem`, `Client/Helpers/QuestHelpers.cs:156`). Uma tabela de 25 ajustes à mão corrige posição e indica porta a abrir.

**Nível.** `QuestMinLevelFinder` (`Client/Components/QuestMinLevelFinder.cs:15`) sobe pela corrente de quests exigidas (`ConditionQuest`, `Client/Components/QuestMinLevelFinder.cs:90`). Quest que depende de quest de nível 20 vale nível 20 mesmo sem dizer isso. A faixa aceita cresce com o nível (`LevelRange`, `Client/Components/BotQuestBuilder.cs:304`). Assim, PMC novato faz quest de novato.

**Pontos especiais:**

| Quest | Padrão | Observação |
|---|---|---|
| Spawn Rush | Nota 100, 1 PMC, até 75 m, só nos primeiros 30 s | Vai ao nascimento do jogador, não ao jogador |
| Airdrop Chaser | Nota 70, 3 bots, até 400 m, por 7 min | Criada na hora (`AddAirdropChaserQuest`, `Client/Components/BotQuestBuilder.cs:64`) |
| Caça ao chefe | Nota 30, 2 PMCs, nível 15+, só nos 5 min iniciais | Por zona de nascimento do chefe |
| Vagar | Nota 0 | **Desligada de fábrica**: nota 0 é filtrada (`Desirability`, `Client/Controllers/BotJobAssignmentFactory.cs:644`) |

**Quests ativas do jogador valem 20% a mais** (`IsActiveForPlayer`, `Client/Components/BotQuestBuilder.cs:312`). É um ímã leve e indireto: bots tendem aos lugares que você precisa visitar. Liga com a discussão de interesses (perguntas §10).

**Remoções fixas.** `RemoveBlacklistedQuestObjectives` (`Client/Controllers/BotJobAssignmentFactory.cs:102`) tira a ilha dos scavs em Shoreline, com coordenada escrita à mão, porque o caminho quebra lá (`visitsIsland`, `Client/Controllers/BotJobAssignmentFactory.cs:132`). Pista útil para o Cortex.

**Saque depois de quest real.** `updateEFTQuestObjectives` (`Client/Components/BotQuestBuilder.cs:474`) só permite se houver quest à mão com saque a até 5 m.

⚠️ **Tempo de plantio com cache errado.** `FindPlantTime` (`Client/Helpers/QuestHelpers.cs:297`) guarda o resultado só pela condição (`plantTimeForCondition`, `Client/Helpers/QuestHelpers.cs:299`), mas a pergunta inclui a zona. Em quest com mais de uma zona, a resposta da primeira vale para as outras:

- Quest com plantio na zona A e visita na zona C. Se A vem primeiro, C também ganha passo de plantar.
- Se C vem primeiro, o cache guarda "sem plantio" para a condição de A, e A perde o passo.

`FindBeaconTime` (`Client/Helpers/QuestHelpers.cs:325`) tem o mesmo erro (`beaconTimeForCondition`, `Client/Helpers/QuestHelpers.cs:327`). A ordem depende de como o mapa lista as zonas. Conclusão da leitura, sem teste em jogo.

**Pequeno:** `createSpawnPointQuest` confere a posição válida (`navMeshPosition`, `Client/Components/BotQuestBuilder.cs:580`) e depois usa a posição crua (`QuestSpawnPointObjective`, `Client/Components/BotQuestBuilder.cs:587`).

`QuestValidationComponent` (`Client/Components/QuestValidationComponent.cs:15`) confere, ao abrir o jogo, se cada mapa tem arquivo de quests (`ValidateQuestFiles`, `Client/Helpers/QuestHelpers.cs:50`).

## 5. Escolha da tarefa — `BotJobAssignmentFactory`, `JobAssignment`, `BotJobAssignment` e `JobAssignmentStatus`

`BotJobAssignmentFactory` (`Client/Controllers/BotJobAssignmentFactory.cs:20`) guarda as quests e o histórico de cada bot. Quest real sobrevive entre raids, só perde os objetivos (`Clear`, `Client/Controllers/BotJobAssignmentFactory.cs:31`).

**Fluxo.** A cada 200 ms, o bot sem tarefa pede outra (`GetCurrentJobAssignment`, `Client/Components/BotObjectiveManager.cs:225`). Seguidor não pede (`HasBoss`, `Client/Components/BotObjectiveManager.cs:209`): só o líder escolhe.

`GetNewBotJobAssignment` (`Client/Controllers/BotJobAssignmentFactory.cs:521`):

1. Se o bot quer extrair, não escolhe nada.
2. Se ele chegou perto da saída que mirava, escolhe outra.
3. Tenta continuar a quest atual, indo ao objetivo restante mais próximo (`NearestToBot`, `Client/Controllers/BotJobAssignmentFactory.cs:242`).
4. Se não há mais nada, sorteia outra quest (`GetRandomQuest`, `Client/Controllers/BotJobAssignmentFactory.cs:652`).

**Filtro.** `GetAllPossibleQuests` (`Client/Controllers/BotJobAssignmentFactory.cs:639`) exige nota diferente de zero, objetivo válido, grupo que caiba, vaga livre (`NumberOfActiveBots`, `Client/Controllers/BotJobAssignmentFactory.cs:199`) e bot apto (`CanAssignToBot`, `Client/Controllers/BotJobAssignmentFactory.cs:328`).

**Nota.** Apesar do nome, `GetRandomQuest` não sorteia. Ele soma três partes e pega a maior (`selectedQuest`, `Client/Controllers/BotJobAssignmentFactory.cs:743`):

| Parte | Cálculo | Ruído |
|---|---|---|
| Perto (`questDistanceFractions`, `Client/Controllers/BotJobAssignmentFactory.cs:723`) | 1 menos a fração da maior distância | ±30% da maior distância |
| Desejo (`questDesirabilityFractions`, `Client/Controllers/BotJobAssignmentFactory.cs:725`) | Nota da quest, sobre 100 | ±20 pontos |
| Rumo (`questExfilAngleFactor`, `Client/Controllers/BotJobAssignmentFactory.cs:731`) | Penalidade para ângulo acima de 90° | Nenhum |

O peso do rumo muda por mapa: 0,7 em Customs, Woods, Shoreline, Interchange e Streets, e 0,2 na Factory.

**Travessia.** O bot mira a saída **mais distante** dele (`SetExfiliationPointForQuesting`, `Client/Components/BotObjectiveManager.cs:446`). Ao chegar a 20% da maior distância entre saídas, escolhe outra. Essa saída é só um rumo, sem relação com sair do mapa. É a mesma ideia de `simulacao-quests-e-objetivos-raid.md` §3.2, e parente do que você levantou em perguntas §10.

⚠️ **O rumo está quebrado.** `vectorsToObjectivePositions` (`Client/Controllers/BotJobAssignmentFactory.cs:688`) já subtrai a posição do bot, e `anglesToObjectives` (`Client/Controllers/BotJobAssignmentFactory.cs:689`) subtrai de novo. O erro cresce com a distância do bot à origem das coordenadas do mapa.

Exemplo: bot a 300 m da origem, saída 600 m à frente, objetivo 300 m **atrás** dele. O ângulo certo é 180°, com penalidade total. O calculado é 0°, sem penalidade. O erro só some perto da origem. Sem teste em jogo, mas é aritmética direta.

**Histórico e memória.** `BotJobAssignment` (`Client/Models/Questing/BotJobAssignment.cs:27`) liga bot, quest, objetivo e passo. `JobAssignment` (`Client/Models/Questing/JobAssignment.cs:10`) é a mesma tríade sem o bot. `JobAssignmentStatus` (`Client/Models/Questing/BotJobAssignment.cs:17`) tem não iniciado, pendente, ativo, concluído, falhou e arquivado.

- **Falha tem memória.** Objetivo já tentado sai da lista do bot (`RemainingObjectivesForBot`, `Client/Controllers/BotJobAssignmentFactory.cs:218`).
- **Limite de falhas:** 8 falhas seguidas acabam com as quests daquele bot (`NumberOfConsecutiveFailedAssignments`, `Client/Components/BotObjectiveManager.cs:217`). É quase a sua regra da perguntas §13, mas só por bot, sem valer para os colegas.
- **Repetir:** quest repetível volta depois de 360 s (`TryArchiveIfBotCanRepeat`, `Client/Controllers/BotJobAssignmentFactory.cs:381`).
- **Tempo demais:** troca de quest após 300 s (`HasBotBeingDoingQuestTooLong`, `Client/Controllers/BotJobAssignmentFactory.cs:438`), contados do fim do primeiro objetivo (`TimeWhenBotStarted`, `Client/Controllers/BotJobAssignmentFactory.cs:297`).
- **Interrompido não é falha.** `Inactivate` (`Client/Models/Questing/BotJobAssignment.cs:211`) devolve a tarefa a pendente. Combina com OO5.
- **Grupo cresceu:** quest que não cabe mais é trocada (`CheckBotJobAssignmentValidity`, `Client/Controllers/BotJobAssignmentFactory.cs:948`).
- **Passo que vale para todos:** com `RequireForFollowers` (`Client/Models/Questing/BotJobAssignment.cs:150`), o líder passa o passo aos seguidores (`InstructFollowersToComplete`, `Client/Models/Questing/BotJobAssignment.cs:165`).

⚠️ **Laço que gira parado.** Sem quest possível, `GetRandomQuest` devolve nada e o laço repete a filtragem inteira até dar 250 ms (`QuestSelectionTimeout`, `Client/Controllers/BotJobAssignmentFactory.cs:589`). Nada muda entre as voltas, porque tudo roda no mesmo quadro. O jogo trava esses 250 ms, uma vez por bot que fica sem quest, antes de ele desistir e tentar extrair.

**Pergunta que muda estado.** `CanAssignToBot` arquiva tarefas por dentro (`TryArchiveIfBotCanRepeat`, `Client/Controllers/BotJobAssignmentFactory.cs:373`). Mesmo erro de Q3-C14.

**"Quest concluída" é menos do que parece.** `NumberOfCompletedOrAchivedQuests` (`Client/Controllers/BotJobAssignmentFactory.cs:766`) conta quests com ao menos um objetivo feito. A regra de extração do Q03 (3 a 8 quests) é mais fácil do que o número sugere.

## 6. Dados

| Arquivo | Conteúdo |
|---|---|
| `Shared/Quests/Standard/` | 13 mapas, **751 quests** à mão |
| `Shared/Config/zoneAndItemQuestPositions.json` | 25 ajustes de zona e item |
| `Shared/Config/eftQuestSettings.json` | 4 ajustes de quest real |

Quantidade por mapa (Factory e Ground Zero têm duas versões com o mesmo conteúdo):

| Mapa | Quests | Objetivos | Passos |
|---|---|---|---|
| Streets | 109 | 332 | 427 |
| Interchange | 82 | 193 | 252 |
| Customs | 79 | 226 | 310 |
| Lighthouse | 76 | 181 | 227 |
| Labs | 60 | 115 | 173 |
| Reserve | 57 | 209 | 288 |
| Shoreline | 54 | 153 | 214 |
| Factory | 49 | 62 | 98 |
| Ground Zero | 40 | 109 | 156 |
| Woods | 38 | 81 | 137 |
| Labyrinth | 18 | 46 | 86 |

**Esse é o maior valor do mod, e o mais trabalhoso de refazer.** Os pontos dizem onde vale parar, atirar de longe ou emboscar. O Cortex previa 15 a 25 pontos por mapa. O QuestingBots tem de 18 a 109 quests.

⚠️ **Licença.** `Shared/LICENSE.txt` é **CC BY-NC-SA 4.0**: exige crédito, proíbe uso comercial e obriga a mesma licença em derivados. O `mod.json` da nossa pasta diz "Unknown", mas o arquivo original é claro. Não sou advogado. Na prática, tratar os 751 pontos como dado com licença, e não usar no Cortex sem sua decisão. A lógica estudada aqui não é o problema, e a regra de código próprio já cobre isso. Decisão do usuário: Cortex livre (perguntas §14).

## 7. Custo

Nada aqui foi medido. É leitura do código.

| Parte | Quando | Forma | Avaliação |
|---|---|---|---|
| Construção | Início da raid | Dividida: até 5 ms por quadro (`EnumeratorWithTimeLimit`, `Client/Components/BotQuestBuilder.cs:27`) | Boa |
| Escolha | Quando o bot pede | Inteira, no mesmo quadro | Picos, com muitos bots juntos no início |
| Sem quest possível | Fim das opções | Laço de 250 ms | Trava visível |

Na escolha, para cada quest o filtro percorre todos os bots e todo o histórico deles. Depois a nota monta cinco dicionários. Só o líder escolhe, o que corta bastante.

**Comparação com o orçamento do Cortex** ([diretrizes](../diretrizes-de-desempenho-e-orcamento-cpu.md) §2): até 1,2 ms por quadro. O laço de 250 ms estoura isso cerca de 200 vezes. A lógica cabe se o Cortex fizer assim:

- Escolha por esquadrão, em poucos bots por quadro.
- Contador de vagas por quest, sem varrer histórico.
- Pontos prontos ao iniciar a raid.
- Sem espera ativa: sem quest, decide na hora.

**Correção no documento de design.** `simulacao-quests-e-objetivos-raid.md` §1 diz que o QuestingBots roda buscas "a cada 250ms". Errado: 250 ms é o limite do laço, não o ritmo. Ele também diz que o mod confere pré-requisitos de traders. Na verdade, lê só nível e quest anterior. O "≤ 0,01 ms" da solução do Cortex é meta sem medição. Registrar no 99.

## 8. FIKA

- **A escolha roda onde os bots vivem, no host.** O airdrop tem proteção explícita para não rodar no convidado (`IsHostRaid`, `Client/Patches/AirdropLandPatch.cs:28`).
- **Construção: só no host.** Ela nasce junto com o controlador de bots (`LocationData`, `Client/Patches/BotsControllerInitPatch.cs:30`), e o FIKA só inicia esse controlador no `HostGameController` (linha 604). O convidado não constrói nada. Pergunta do usuário em 2026-11-06 fechou esse ponto.
- **Quests ativas e Spawn Rush usam o jogador principal da máquina.** Em coop, os dos convidados não contam.
- **Com headless, não conferi** o que o perfil do headless devolve para essas duas regras.

## 9. Diferenças dos forks

O `modded` é igual ao `original` nos 15 arquivos.

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| Q4-C1 | Três níveis: quest, objetivo e passo, com tudo em dados. | **Aproveitar a lógica**: tarefa nova não exige código. |
| Q4-C2 | Achar o mapa pelas zonas carregadas, sem tabela. | **Aproveitar a lógica**. |
| Q4-C3 | Ponto dentro da zona por custo, punindo subir de andar. | **Aproveitar a lógica**. |
| Q4-C4 | Nível da quest pela corrente de quests exigidas. | **Aproveitar a lógica**, se o Cortex usar quests reais. |
| Q4-C5 | Nota com ruído: perto, desejo e rumo. | **Aproveitar a lógica**. |
| Q4-C6 | Rumo pela saída mais distante, trocada ao chegar. | **Aproveitar a lógica**: base do vetor de travessia (perguntas §10). |
| Q4-C7 | Vagas por quest espalham os bots. | **Aproveitar a lógica**. |
| Q4-C8 | Janela de tempo e pré-requisito de alavanca e alarme na quest. | **Aproveitar a lógica**: base do plano com pré-requisito (O5-C9). |
| Q4-C9 | Quest criada na hora, como no airdrop. | **Aproveitar a lógica**: eventos da raid viram interesse. |
| Q4-C10 | Memória de falha por bot, com limite. | **Aproveitar a lógica**, com o alcance da perguntas §13. |
| Q4-C11 | Interrompido volta a pendente. | **Aproveitar a lógica**: cumpre OO5. |
| Q4-C12 | Só o líder escolhe. | **Aproveitar a lógica**. |
| Q4-C13 | Construção dividida entre quadros. | **Aproveitar a lógica**: cumpre OO7. |
| Q4-C14 | Ângulo com a posição subtraída duas vezes. | Evitar: testar a nota com casos conhecidos. |
| Q4-C15 | Cache sem a zona na chave. | Evitar: a chave inclui tudo que muda a resposta. |
| Q4-C16 | Espera ativa no fio principal. | Evitar: nunca repetir a mesma busca no mesmo quadro (OO7). |
| Q4-C17 | Campo aceito no arquivo e ignorado no código. | Evitar: validar os dados ao carregar. |
| Q4-C18 | "Quest feita" com um só objetivo. | Definir bem o que conta no plano do Cortex. |
| Q4-C19 | Pontos à mão com licença CC BY-NC-SA. | **Decidido:** Cortex livre, pontos gerados do mapa e catálogo próprio pequeno (perguntas §14). |
| Q4-C20 | Documento de design com dados errados sobre o mod. | Corrigir ao fechar o QuestingBots (99). |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `BotQuestBuilder`

`IsBuildingQuests` · `HaveQuestsBeenBuilt` · `enumeratorWithTimeLimit` · `zoneAndItemQuestPositions` · `questPathFinder` · `zoneIDsInLocation` · `Awake` · `Update` · `GetStaticPaths` · `StartAddAirdropChaserQuest`

### `QuestMinLevelFinder`

`cachedMinLevelsForQuestIds` · `minLevelsForQuests` · `targetQuest` · `ClearCache` · `FindMinLevel` · `UpdateCache` · `UpdateMinLevelFromQuestRequirements` · `GetLevelFromConditionLevel` · `GetLevelFromConditionQuest` · `UpdateMinLevel` · `UpdateCachedMinLevel`

### `QuestValidationComponent`

`ignoredLocations` · `questsValidated` · `Update` · `validateAllQuestFiles`

### `BotJobAssignmentFactory`

`enumeratorWithTimeLimit` · `allQuests` · `botJobAssignments` · `QuestCount` · `FindQuestsWithZone` · `CanMoreBotsDoQuest` · `ProcessAllQuests` · `AddQuest` · `FindQuest` · `RemoveBlacklistedQuestObjectives` · `FailAllJobAssignmentsForBot` · `InactivateAllJobAssignmentsForBot` · `TimeWhenLastEndedForBot` · `ElapsedTimeWhenLastEndedForBot` · `ElapsedTimeSinceBotStarted` · `TryArchiveRepeatableAssignments` · `CanBotRepeatQuestObjective` · `DoesBotHaveNewJobAssignment` · `RegisterBotJobAssignment` · `GetAllQuests` · `GetCompletedOrAchivedQuests` · `NumberOfCompletedOrAchivedEFTQuests` · `WriteQuestLogFile` · `WriteBotJobAssignmentLogFile` · `CreateAllPossibleJobAssignments` · `GetQuestObjectivesNearPosition`

### `QuestHelpers`

`zoneAndItemQuestPositions` · `allZoneIDsForCondition` · `ClearCache` · `ApplyQuestSettingsFromConfig` · `LoadZoneAndItemQuestPositions` · `GetAllZoneIDs` · `findQuestValue` · `recursiveConditionSearch`

### `BotJobAssignment`

`BotOwner` · `BotName` · `BotNickname` · `BotLevel` · `DoorToUnlock` · `StartTime` · `EndTime` · `HasCompletePath` · `MinElapsedTime` · `IsActive` · `IsCompletedOrArchived` · `LookToPosition` · `TargetPosition` · `IgnoreHearing` · `ForceUnlock` · `PrioritizeOverFollowing` · `MustTeleport` · `_objectiveManager` · `TimeSinceStarted` · `TimeSinceEnded` · `HasWaitedLongEnoughAfterEnding` · `TrySetNextObjectiveStep` · `InitializeObjectiveStep` · `SetDoorToUnlock` · `DoorIsUnlocked` · `startInternal` · `endInternal` · `updateBotInfo`

### `JobAssignment`

`QuestAssignment` · `QuestObjectiveAssignment` · `QuestObjectiveStepAssignment` · `IsSpawnSearchQuest` · `ToString` · `Clone`

### `Quest`

`IsRepeatable` · `PMCsOnly` · `IsCamping` · `IsSniping` · `MinLevel` · `MaxLevel` · `MaxBotsInGroup` · `Desirability` · `MaxRaidET` · `CanRunBetweenObjectives` · `ForbiddenWeapons` · `BotRoleFilter` · `Template` · `IsActiveForPlayer` · `name` · `serializableWaypointPositions` · `objectives` · `waypointPositions` · `IsEFTQuest` · `AllObjectives` · `NumberOfObjectives` · `ValidObjectives` · `NumberOfValidObjectives` · `ToString` · `GetName` · `Clear` · `GetWaypointPositions` · `AddObjective` · `TryRemoveObjective` · `GetObjectiveForZoneID` · `GetObjectiveForLootItem` · `GetObjectiveForSpawnPoint` · `GetObjective` · `isSwitchInCorrectPosition`

### `QuestItemObjective`

`ItemName` · `Clear` · `ToString`

### `QuestObjective`

`IsRepeatable` · `MinDistanceFromBot` · `MaxDistanceFromBot` · `MaxRunDistance` · `LootAfterCompletingSetting` · `DoorIDToUnlock` · `InteractionPositionToUnlockDoor` · `IgnoreHearing` · `PrioritizeOverFollowing` · `name` · `questObjectiveSteps` · `Name` · `AllSteps` · `StepCount` · `ToString` · `Clear` · `DeleteAllSteps` · `AddStep` · `SetName` · `GetFirstStepPosition` · `SetFirstPosition` · `SetAllPositions` · `SetFirstWaitTimeAfterCompleting` · `GetAllPositions` · `TrySnapAllStepPositionsToNavMesh` · `TryFindAllInteractiveObjects` · `GetNextObjectiveStep` · `UpdateQuestObjectiveStepNumbers`

### `QuestObjectiveStep`

`WaitTimeAfterCompleting` · `SerializablePosition` · `SerializableLookToPosition` · `SerializableTargetPosition` · `ActionType` · `MinElapsedTime` · `SwitchID` · `MaxDistance` · `ChanceOfHavingKey` · `ForceUnlock` · `RequireForFollowers` · `StepNumber` · `InteractiveObject` · `ToString` · `GetPosition` · `GetLookToPosition` · `GetTargetPosition` · `SetPosition` · `TrySnapToNavMesh` · `TryFindSwitch` · `GetRandomMinElapsedTime`

### `QuestSpawnPointObjective`

`Clear` · `ToString`

### `QuestZoneObjective`

`ZoneID` · `Clear` · `ToString`

### `SptRawQuestClass`

`SptQuestName`

### `StoredQuestLocation`

`Name` · `Position`
