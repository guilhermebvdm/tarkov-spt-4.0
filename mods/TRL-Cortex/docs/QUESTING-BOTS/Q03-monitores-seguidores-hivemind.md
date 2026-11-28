---
title: QuestingBots — Q03 — Monitores do bot, seguidores e hive mind
mod: QuestingBots 0.11.0
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (formato profundo)
---

# QuestingBots — Q03 — Monitores do bot, seguidores e hive mind

> Fonte: `mods/SPTQuestingBots/original` (caminhos relativos a essa pasta). Lista: [`Q03-lista-arquivos.txt`](Q03-lista-arquivos.txt). Inventário: [`Q03-inventario-membros.md`](Q03-inventario-membros.md) (25 arquivos, 3077 linhas, 28 tipos).
> Liga com: Q02 (camadas e ações), O02 e O05 (esquadrão do ORBIT), S05 (audição do SAIN).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **Uma decisão só por bot.** Oito monitores observam o bot, e um deles junta tudo numa decisão com 17 valores possíveis. As camadas só leem essa decisão. É o melhor desenho do bloco.
- **Só 4 decisões fazem o mod agir.** As outras 13 dizem por que o mod soltou o bot para a IA do jogo ou do SAIN.
- **Hive mind é um espelho.** Ele não inventa grupo: copia quem é chefe de quem nos dados do jogo, e guarda cinco perguntas de sim ou não por bot.
- **O grupo não trava por causa de um.** Bot que não se cura em 120 s, ou preso 8 vezes, sai do grupo. Se era o chefe, os seguidores ganham outro.
- **Grupo nasce fechado.** Um patch impede que bot de fora entre num grupo criado pelo mod.
- **Defeito sério:** seguidor preso não faz a pausa que o log anuncia, e o contador dele volta a zero. Ele nunca desiste de seguir.
- **Dois defeitos menores:** a "hora do último saque do chefe" lê a hora do próprio bot, e a pausa da saúde por suspeita é anulada por outro monitor.
- **Custo:** o hive mind é barato. O ponto caro é a audição, com um ouvinte por bot. Nada disso foi medido.

## 2. Respostas às perguntas do bloco

1. **Como decide se o bot pode fazer quest agora?** Por uma lista fixa de prioridades, refeita a cada 100 ms. A quest é o último item: só roda se nada mais urgente apareceu (§3).
2. **Como o grupo se mantém junto?** Por faixas de distância com folga. O seguidor anda atrás do chefe, e o chefe volta se os seguidores ficam longe (§5).
3. **O hive mind escala com muitos bots?** Sim, para as dezenas de bots de uma raid. O trabalho dele cresce pouco. Quem cresce mal é a audição (§8). Sem medição.

## 3. A decisão — `BotMonitorController`, `AbstractBotMonitor`, `BotQuestingDecision` e `BotQuestingDecisionMonitor`

`BotMonitorController` (`Client/BotLogic/BotMonitor/BotMonitorController.cs:14`) é um componente no objeto do jogador. A cada 100 ms (`UpdateInterval`, `Client/BehaviorExtensions/MonoBehaviourDelayedUpdate.cs:13`) ele roda os monitores na ordem em que foram criados (`addSensors`, `Client/BotLogic/BotMonitor/BotMonitorController.cs:32`).

`AbstractBotMonitor` (`Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:12`) tem dois ritmos: `UpdateAlways` (`Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:36`) roda sempre, e `UpdateIfQuesting` (`Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:37`) só se o bot pode fazer quest. Sem quest, a decisão é forçada para nada (`ForceDecision`, `Client/BotLogic/BotMonitor/BotMonitorController.cs:72`). Quem precisa de outro monitor pede por tipo (`GetMonitor`, `Client/BotLogic/BotMonitor/BotMonitorController.cs:84`).

`BotQuestingDecision` (`Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:16`) tem 17 valores. `getDecision` (`Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:82`) escolhe uma de duas listas:

| Ordem | Seguidor (`getFollowerDecision`) | Líder ou sozinho (`getSoloDecision`) |
|---|---|---|
| 1 | Lutar | Sem quest: nada |
| 2 | Investigar som | Quests ainda não prontas: esperar |
| 3 | Caçar (SAIN ativo) | Metralhadora fixa |
| 4 | Curar | Quer extrair: para as quests |
| 5 | Perdido (preso demais) | Lutar |
| 6 | Ajudar o chefe | Investigar som |
| 7 | Esperar o grupo | Caçar (SAIN ativo) |
| 8 | Saquear | Curar |
| 9 | Seguir, ou nada se está perto | Esperar o grupo |
| 10 | | Perdido |
| 11 | | Saquear |
| 12 | | Esperar teleporte dos seguidores |
| 13 | | Reagrupar |
| 14 | | Sem tarefa: esperar uma |
| 15 | | **Quest** |

Citações: `getFollowerDecision` (`Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:102`) e `getSoloDecision` (`Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:168`).

**Só quatro valores ativam camada do mod:**

| Decisão | Quem lê | Efeito |
|---|---|---|
| `Quest` | `BotObjectiveLayer` (`Client/BotLogic/Objective/BotObjectiveLayer.cs:71`) | Faz a tarefa |
| `Regroup` | `BotObjectiveLayer` (`Client/BotLogic/Objective/BotObjectiveLayer.cs:65`) | O chefe volta aos seguidores |
| `FollowBoss` | `BotFollowerLayer` (`Client/BotLogic/Follow/BotFollowerLayer.cs:46`) | O seguidor anda atrás do chefe |
| `HelpBoss` | `BotFollowerRegroupLayer` (`Client/BotLogic/Follow/BotFollowerRegroupLayer.cs:42`) | O seguidor corre para o chefe em combate |

As outras decisões desligam as camadas do mod, e a IA do jogo ou do SAIN assume. Elas funcionam como um "motivo" legível, útil para depuração e para a API (`CurrentDecision`, `Client/BotLogic/BotMonitor/BotMonitorController.cs:21`).

**Por que importa para o Cortex.** Em vez de cada camada perguntar sozinha "posso rodar?", uma lista central decide, e a prioridade fica num lugar só. Parecido com a ordem de urgência do ORBIT (O5-C1), mas por bot e com o motivo exposto. `Hunt` e parte de `Fight` só existem porque o combate está em outro mod. No Cortex, isso some.

**Quest antes de seguir.** Se a tarefa tem prioridade ou exige teleporte, o seguidor usa a lista de líder (`MustQuestBeforeFollowing`, `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:44`). Isso dá tarefa própria a um seguidor sem quebrar o grupo. Detalhes no Q04.

A cada passada, o seguidor cancela as próprias tarefas (`InactivateAllJobAssignmentsForBot`, `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:104`): quem segue não tem quest.

## 4. Monitores — `BotCombatMonitor`, `BotHearingMonitor`, `BotHealthMonitor`, `BotLootingMonitor`, `BotMountedGunMonitor`, `BotExtractMonitor` e `BotQuestingMonitor`

### 4.1 Combate — `BotCombatMonitor`

`BotCombatMonitor` (`Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:18`) não olha o inimigo. Olha a memória do bot: `shouldSearchForEnemy` (`Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:57`) vê quando ele levou tiro, viu inimigo ou ficou sob fogo. Depois do último sinal, o bot segue "em combate" por um tempo sorteado (`updateSearchTimeAfterCombat`, `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:69`). O padrão é 5 a 20 s para quem prioriza o SAIN e 20 a 45 s para quem prioriza a quest. A faixa depende do cérebro (`GetSearchTimeAfterCombat`, `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:31`).

### 4.2 Audição — `BotHearingMonitor`

`BotHearingMonitor` (`Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:18`) assina o evento de som do jogo (`OnSoundPlayed`, `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:44`). Em `enemySoundHeard` (`Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:170`), o som passa por filtros:

1. Ignora o som do próprio bot e de quem não é inimigo.
2. Ajusta a força pelo equipamento (`HearingMultiplier`, `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:191`): fone aumenta, capacete surdo reduz.
3. Descarta som fraco ou além do alcance de audição do bot.
4. Aplica o limite por tipo (`shouldIgnoreSound`, `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:217`): 20 m para passo, 50 m para tiro.

O bot fica desconfiado por 5 a 20 s. **O limite é a parte boa:** `isSuspicious` (`Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:88`) conta o tempo total desconfiado, com teto por mapa (`updateMaxSuspiciousTime`, `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:152`): 30 s na Factory de dia, 120 s nos mapas grandes. Depois do teto, ele volta à quest, e o contador só zera após 7 s tranquilo. Em tiroteio distante e constante, o bot não fica parado para sempre.

Outros mods pedem para ignorar sons (`TrySetIgnoreHearing`, `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:73`).

O evento é removido na morte e ao destruir o monitor. O laço anônimo em `OnIPlayerDeadOrUnspawn` (`Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:47`) nunca é retirado, mas só desliga algo já desligado. Não conferi se o objeto do jogador limpa esse evento ao voltar ao pool.

### 4.3 Saúde — `BotHealthMonitor`

`BotHealthMonitor` (`Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:17`) responde: precisa curar, comer ou beber, tem vida baixa, está pesado? Vida baixa é menos de 50% em cabeça, peito, barriga ou pernas (`hasLowHealth`, `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:174`). Comida e água, menos de 20%.

`checkIfBotShouldSeparateFromGroup` (`Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:53`) tira do grupo quem passa de 120 s nesse estado. O grupo não espera para sempre um colega sem remédio. Parente da saída sozinha do ferido no ORBIT (O2-C6), mas aqui ele só deixa o grupo.

⚠️ **A pausa por suspeita não funciona.** Em combate e sob suspeita, o monitor deveria pausar esses relógios. A audição chama `PauseHealthMonitoring` (`Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:109`), mas o combate roda depois dela, no mesmo ciclo, e chama `ResumeHealthMonitoring` (`Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:85`) sempre que não há combate. A saúde roda em seguida e já encontra a pausa desfeita. Só a pausa por combate vale. O efeito é pequeno: bot desconfiado continua contando para os 120 s. A lição é maior: **dois monitores mexem no mesmo interruptor, e o resultado depende da ordem de criação.**

### 4.4 Saque — `BotLootingMonitor`

`BotLootingMonitor` (`Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:17`) não saqueia: abre uma janela para o saque de outro mod. `ShouldCheckForLoot` (`Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:58`) libera a pausa a cada 50 s, ou 80 s depois de achar loot, e procura por no máximo 4 s. Sem o LootingBots, nunca libera.

Para seguidores, `BossWillAllowLooting` (`Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:32`) exige um tempo sem saque e até 50 m do chefe. Esse nome parece uma simples leitura, mas ele chama `ShouldCheckForLoot`, que muda estado.

⚠️ **O nome mente.** `GetLastLootingTimeForBoss` (`Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:39`) confere que o bot tem chefe e devolve a hora do próprio bot (`botLastLootingTime`, `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:46`). Na prática, cada seguidor tem o próprio intervalo de 30 s. O chefe não influi. Não dá para saber qual era a intenção do autor, mas o nome e o código discordam.

⚠️ **Sobra entre raids.** `botLastLootingTime` (`Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:12`) é estático, e o `Clear` do hive mind não o limpa. Ele guarda uma referência a cada bot de cada raid até o jogo fechar. Tamanho não medido.

### 4.5 Metralhadora fixa — `BotMountedGunMonitor`

`BotMountedGunMonitor` (`Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:10`) observa se a camada `StationaryWS` do jogo quer rodar, e solta o bot. O monitor de camada vem de `AddComponent` (`Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:20`), o mesmo que fica fora da limpeza do pool (Q2-C7).

### 4.6 Extração — `BotExtractMonitor`

`BotExtractMonitor` (`Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:19`) decide em `isBotReadyToExtract` (`Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:65`):

| Ordem | Regra | Padrão |
|---|---|---|
| 1 | Vivo há pouco tempo: não | 60 s (`MinAliveTime`, `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:68`) |
| 2 | Raid acabando: sim | Menos de 300 s (`MustExtractTimeRemaining`, `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:75`) |
| 3 | Raid curta demais: não | Tempo de sobrevivência do jogo (`MinimumSurvivalTimeExceeded`, `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:82`) |
| 4 | Fez quests o bastante: sim | 3 a 8 no total, ou 2 a 4 do jogo |

O número de quests é sorteado por bot (`hasCompletedEnoughTotalQuests`, `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:100`). Nos grupos iniciais de uma raid encurtada, como a de scav, esse número cai junto com o tempo (`maxQuestsScalingFactor`, `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:52`). Uma vez pronto, o bot fica pronto.

**Sem o SAIN também extrai.** A versão interna trava a saída do jogo no início e depois a libera, zerando o tempo (`TimeToExfiltration`, `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs:46`), e a IA do jogo faz o resto. Ela avisa os seguidores junto.

Comparado aos quatro motivos do ORBIT (O5-C6): os dois olham o trabalho feito e o fim da raid. O ORBIT soma carga de loot e ferimento. O QuestingBots soma o sorteio por bot e a escala para raid encurtada. As regras se completam. Ligação de alavanca com extração fica para o Q05.

### 4.7 Grupo do ponto de vista do bot — `BotQuestingMonitor`

`BotQuestingMonitor` (`Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:20`) responde: tenho chefe, ele faz quest, ele precisa de ajuda (`doesBossNeedHelp`, `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:102`), meus seguidores estão longe (`shouldWaitForFollowers`, `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:74`), alguém deles precisa de teleporte (`followersNeedToTeleport`, `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:122`)?

Preso 8 vezes (`StuckTooManyTimes`, `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:36`), o bot desiste das quests, para e deixa o grupo (`SeparateBotFromGroup`, `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:66`).

## 5. Seguir o chefe — `BotFollowerLayer`, `BotFollowerRegroupLayer`, `FollowBossAction`, `FollowerRegroupAction` e `BossRegroupAction`

Três movimentos mantêm o grupo:

| Movimento | Quem | Começa | Para |
|---|---|---|---|
| Seguir (`FollowBossAction`) | Seguidor | A mais de 12 m do chefe | A menos de 7 m |
| Ajudar (`FollowerRegroupAction`) | Seguidor | Chefe em perigo e mais de 35 m | A menos de 15 m |
| Reagrupar (`BossRegroupAction`) | Chefe | Por 5 s, algum seguidor a mais de 25 m ou todos a mais de 15 m | Perto do seguidor mais próximo |

**Folga nas distâncias.** `getFollowerTargetDistanceQuesting` (`Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:269`) usa 7 m se o bot já está seguindo e 12 m se não está. `getFollowerTargetDistanceCombat` (`Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:282`) faz o mesmo com 15 e 35 m. Com um número só, o bot ligaria e desligaria sem parar perto do limite. É uma ideia simples que vale para todo o Cortex.

Perto do chefe, a decisão é nada, e a IA do jogo cuida do seguidor. O seguidor só corre se o chefe pode correr (`CanSprintToObjective`, `Client/BotLogic/Follow/FollowBossAction.cs:47`).

⚠️ **Seguidor preso nunca desiste. Dois erros se somam:**

1. **A pausa não existe.** `FollowBossAction` (`Client/BotLogic/Follow/FollowBossAction.cs:13`) grava `PauseRequest` (`Client/BotLogic/Follow/FollowBossAction.cs:63`) e registra no log que o bot vai fazer uma pausa. Só `BotObjectiveLayer` lê esse pedido (`getPauseRequestTime`, `Client/BotLogic/Objective/BotObjectiveLayer.cs:57`). E, para um seguidor, essa camada sai antes da leitura. A camada de seguir continua ativa, e os 10 s de pausa nunca acontecem. Para `FollowerRegroupAction` (`Client/BotLogic/Follow/FollowerRegroupAction.cs:15`) é igual (`PauseRequest`, `Client/BotLogic/Follow/FollowerRegroupAction.cs:70`).
2. **O contador volta a zero.** Ao notar o bot preso, a ação soma 1 em `StuckCount` (`Client/BotLogic/Follow/FollowBossAction.cs:58`) e reinicia o relógio (`restartStuckTimer`, `Client/BotLogic/Follow/FollowBossAction.cs:64`). Na checagem seguinte, o relógio está zerado, o bot "não está preso", e o `else` zera `StuckCount` (`Client/BotLogic/Follow/FollowBossAction.cs:68`). Por esse caminho, o contador nunca passa de 1 e os 8 nunca chegam.

O efeito é um seguidor empacado que só tenta pular e escalar, e fica. Conclusão tirada da leitura do código, sem teste em jogo. O pedido gravado ainda sobra: se o bot perder o chefe depois, a camada de quest faz essa pausa atrasada.

**Risco de erro.** `FollowerRegroupAction` confere se o chefe sumiu (`getTargetPosition`, `Client/BotLogic/Follow/FollowerRegroupAction.cs:90`). `FollowBossAction` não: `GetBoss` (`Client/BotLogic/Follow/FollowBossAction.cs:45`) pode devolver nulo entre a morte do chefe e a decisão seguinte, e aí `GetValueForBot` (`Client/BotLogic/Follow/FollowBossAction.cs:47`) daria erro. Janela curta, não vista em log.

`BossRegroupAction` (`Client/BotLogic/Follow/BossRegroupAction.cs:15`) vai ao membro mais próximo (`GetLocationOfNearestGroupMember`, `Client/BotLogic/Follow/BossRegroupAction.cs:52`). Nessa ação, a pausa funciona, porque o chefe usa a camada de quest (`PauseRequest`, `Client/BotLogic/Follow/BossRegroupAction.cs:63`).

## 6. Hive mind — `BotHiveMindMonitor`, `BotHiveMindSensorType`, `BotHiveMindAbstractSensor`, `BotHiveMindCanQuestSensor`, `BotHiveMindCanSprintToObjectiveSensor`, `BotHiveMindIsInCombatSensor`, `BotHiveMindIsSuspiciousSensor` e `BotHiveMindWantsToLootSensor`

Apesar do nome, não é uma inteligência de grupo. `BotHiveMindMonitor` (`Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:32`) é uma tabela central, atualizada a cada 50 ms (`UpdateInterval`, `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:42`).

**Quem é chefe de quem.** `updateBosses` (`Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:356`) copia do jogo (`BossToFollow`, `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:368`) só quando não sabe o chefe. `updateBossFollowers` (`Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:425`) tira os mortos. Assim, o mod não cria um segundo conceito de grupo que possa divergir do jogo.

**Morte e saída contam igual.** O hive mind só testa morte, mas isso cobre as saídas: `BotDespawn` chama `BotDied` (`EFT/BaseLocalGame-1.cs:998`), e ele marca `IsDead` (`EFT/BotSpawner.cs:661`). O `BotDespawn` do FIKA faz o mesmo. Para o Cortex: `IsDead` do jogo não quer dizer "foi morto".

**Cinco perguntas por bot** (`BotHiveMindSensorType`, `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:22`):

| Sensor | Como atualiza | Valor padrão |
|---|---|---|
| `BotHiveMindIsInCombatSensor` | O monitor do bot escreve | Não |
| `BotHiveMindIsSuspiciousSensor` | O monitor do bot escreve | Não |
| `BotHiveMindWantsToLootSensor` | O monitor do bot escreve | Não |
| `BotHiveMindCanQuestSensor` | A tabela lê do bot | Não |
| `BotHiveMindCanSprintToObjectiveSensor` | A tabela lê do bot | Sim |

`BotHiveMindAbstractSensor` (`Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:10`) responde em quatro escopos: o bot, o chefe, os seguidores ou o grupo todo. É isso que torna a lista de decisão curta: "alguém do grupo está em combate?" vira uma linha (`CheckForGroup`, `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:90`).

**Defeito pequeno:** bot morto ou inativo recebe o valor padrão (`isActiveAndEnabled`, `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:58`), mas logo depois os dois sensores que leem do bot sobrescrevem esse valor (`additionalAction`, `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:65`).

`CheckForBossOfBot` (`Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:80`) daria erro com bot sem chefe. O único chamador confere antes. Sem uso dentro do mod: `GetValueForFollowers` (`Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:100`), `GetLocationOfBoss` (`Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:206`) e `HasFollowers` (`Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:159`). Também sem leitor: `IsFollowing` (`Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:27`) e `IsRegrouping` (`Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:28`).

**Vida útil.** As tabelas são estáticas, mas o `Clear` roda no fim da raid (`BotHiveMindMonitor`, `Client/Patches/BotsControllerStopPatch.cs:60`). A exceção é o dicionário de saque (§4.4).

## 7. Mudar de grupo — `BotGroupHelpers`, `BotRegistrationManager`, `BotType` e `IsFollowerSuitableForBossPatch`

**Sair do grupo.** `SeparateBotFromGroup` (`Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:244`) é a rotina mais delicada do bloco:

1. Apaga o bot das tabelas de chefe e seguidores.
2. Tira o bot da lista de nascimento do grupo.
3. Se era seguidor, solta do chefe. Se era chefe com dois ou mais seguidores, sorteia um novo (`SetBoss`, `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:315`). Com um só, esse fica sem chefe.
4. Cria um grupo novo só para ele (`CreateGroup`, `Client/Helpers/BotGroupHelpers.cs:16`), na zona mais próxima.
5. Marca os ex-colegas como aliados (`AddAlly`, `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:344`).

⚠️ **Aliança pela metade.** O passo 5 só vale de um lado: o novo grupo aceita os antigos, e o grupo antigo não recebe nada. Além disso, o construtor do grupo novo classifica todos os jogadores pela regra do jogo (`IsPlayerEnemy`, `BotsGroup.cs:325`), e `AddAlly` (`BotsGroup.cs:503`) só soma a uma lista, sem tirar ninguém dos inimigos. `FormAlliance` (`Client/Helpers/BotGroupHelpers.cs:87`), do próprio mod, faz certo: retira o inimigo (`RemoveEnemy`, `Client/Helpers/BotGroupHelpers.cs:105`) e é chamada dos dois lados. Não testei se ex-colegas passam a atirar um no outro. **Atualização (Q07 §7):** o lado do grupo novo fica protegido por um cache, meio por acaso. O risco real é o grupo antigo.

`CreateGroup` usa o método ofuscado por nome (`method_5`, `Client/Helpers/BotGroupHelpers.cs:24`), mais um caso de Q2-C11. `GetPlayer` (`Client/Helpers/BotGroupHelpers.cs:51`) e `GetBotOwner` (`Client/Helpers/BotGroupHelpers.cs:64`) varrem a lista inteira a cada chamada. Elas servem à ilha do Lightkeeper (Q06).

**Grupo fechado.** No jogo, bot sem chefe procura o chefe mais perto na mesma zona (`BotZone`, `BotFollower.cs:215`) e se oferece (`OfferSelf`, `BotFollower.cs:229`). Se o grupo foi criado pelo mod, `IsFollowerSuitableForBossPatch` (`Client/Patches/IsFollowerSuitableForBossPatch.cs:15`) corta isso: só entra quem nasceu naquele grupo (`GetGeneratedProfiles`, `Client/Patches/IsFollowerSuitableForBossPatch.cs:36`). O alvo é `OfferSelf` (`Client/Patches/IsFollowerSuitableForBossPatch.cs:21`). Sem o patch, um PMC isolado poderia virar seguidor de um chefe qualquer.

**Registro.** `BotRegistrationManager` (`Client/Controllers/BotRegistrationManager.cs:25`) guarda listas de PMC, chefes, bots dormindo e grupos hostis, e as limpa ao fim da raid. `GetBotType` (`Client/Controllers/BotRegistrationManager.cs:69`) classifica em `BotType` (`Client/Controllers/BotRegistrationManager.cs:16`). `MakeBotGroupHostileTowardAllBosses` (`Client/Controllers/BotRegistrationManager.cs:193`) torna o grupo inimigo de todos os chefes, exceto os de `neverForceHostilityRoles` (`Client/Controllers/BotRegistrationManager.cs:40`), como Zryachiy e o atirador do BTR.

`RegisterSleepingBot` (`Client/Controllers/BotRegistrationManager.cs:160`) força a decisão de sono. Ela se mantém porque o objeto apagado para de rodar os monitores, que moram nele (`GetOrAddComponent`, `Client/Components/BotObjectiveManager.cs:100`).

## 8. Custo

Nada aqui foi medido. É leitura do código.

| Parte | Ritmo | Trabalho | Avaliação |
|---|---|---|---|
| Hive mind | 50 ms | Algumas cópias de lista e uma passada por bot por sensor | Barato para dezenas de bots |
| Monitores | 100 ms por bot | 8 monitores, com consultas por tipo | Moderado |
| `shouldWaitForFollowers` | 100 ms por chefe | Consultas com alocação | Pequeno |
| **Audição** | **A cada som** | **Todos os bots ouvintes recebem cada som** | **O ponto caro** |

**Audição.** Cada bot assina o evento, então um som chama todos os ouvintes (`PlaySound`, `BotEventHandler.cs:1277`). O primeiro filtro caro percorre os inimigos do bot (`EnemyInfos`, `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:185`), e só depois vem a distância, que é barata. O custo cresce com sons × ouvintes × inimigos. O jogo já limita os passos por jogador (`NextStepNoise`, `EFT/MovementContext.cs:1741`) e os tiros a um por segundo (`Float_0`, `PlayerAIDataClass.cs:841`), o que ajuda.

**No Cortex:** um ouvinte central, com distância primeiro. O S05 do SAIN tem outra forma de lidar com som, e os dois devem ser comparados na construção.

## 9. FIKA

- **Tudo roda no host.** Bots, monitores e hive mind vivem onde a IA roda.
- **Passo do convidado chega.** `ObservedMovementContext` substitui o movimento sem o ruído, e isso pareceu um furo. Conferi: o `ObservedPlayer` do FIKA chama o mesmo ruído à mão (linhas 986 e 1021). Falso alarme.
- **Saída do bot:** o `BotDespawn` do FIKA também marca `IsDead` (§6).
- **Separar grupo em coop:** o grupo é dado local do host. Não testei.

## 10. Diferenças dos forks

O `modded` é igual ao `original`.

## 11. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| Q3-C1 | Uma decisão central por bot, com camadas que só leem. | **Aproveitar a lógica**: prioridade num lugar só. |
| Q3-C2 | Decisão guarda o motivo, mesmo quando o mod não age. | **Aproveitar a lógica**: depuração e API pública. |
| Q3-C3 | Listas separadas para líder e seguidor. | **Aproveitar a lógica**, junto com O5-C1. |
| Q3-C4 | Folga nas distâncias: começa num valor, para em outro. | **Aproveitar a lógica** em toda regra de distância. |
| Q3-C5 | O grupo não trava por um: ferido ou preso sai, e chefe é substituído. | **Aproveitar a lógica**, junto com O2-C6. |
| Q3-C6 | Grupo nasce fechado: bot de fora não entra. | **Aproveitar a lógica**. |
| Q3-C7 | Espelhar o grupo do jogo em vez de criar outro. | **Aproveitar a lógica**, com os dados compactos de O2-C1. |
| Q3-C8 | Perguntas por escopo: bot, chefe, seguidores, grupo. | **Aproveitar a lógica**. |
| Q3-C9 | Desconfiança com teto por mapa e descanso. | **Aproveitar a lógica**. |
| Q3-C10 | Extrair pelo trabalho feito, com escala para raid encurtada. | **Aproveitar a lógica**, somado a O5-C6. |
| Q3-C11 | Pedido que ninguém lê e contador que zera sozinho. | Evitar: uma regra de progresso real (O5-C4), com teste de seguidor preso. |
| Q3-C12 | Dois monitores no mesmo interruptor. | Evitar: estado derivado, sem depender da ordem de criação. |
| Q3-C13 | Estático fora da limpeza da raid. | Evitar: cumprir OO8. |
| Q3-C14 | Nome que promete o chefe e entrega o bot; leitura que muda estado. | Evitar: leitura não muda estado. |
| Q3-C15 | Um ouvinte de som por bot, com filtro caro antes da distância. | Evitar: ouvinte central e filtro barato primeiro (OO7). |
| Q3-C16 | Separar grupo com aliança pela metade. | Fazer dos dois lados, tirar dos inimigos, e testar. |
| Q3-C17 | `IsDead` do jogo também marca bot que saiu. | Cuidado: distinguir morte de saída no Cortex. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `IsFollowerSuitableForBossPatch`

`typeof(BotBoss).GetMethod(nameof(BotBoss.OfferSelf), BindingFlags.Public \| BindingFlags.Instance)` · `emptyProfileCollection` · `GetTargetMethod` · `PatchPrefix`

### `BotMonitorController`

`botOwner` · `objectiveManager` · `monitors` · `questingDecisionMonitor` · `HasAQuestingBoss` · `Init` · `Start` · `OnDestroy`

### `AbstractBotMonitor`

`BotOwner` · `ObjectiveManager` · `Start` · `OnDestroy`

### `BotCombatMonitor`

`IsInCombat` · `minMaxSearchTimeAfterCombat` · `searchTimeAfterCombat` · `random` · `Start` · `UpdateIfQuesting` · `IsSAINLayerActive` · `isInCombat` · `updateCombatState`

### `BotExtractMonitor`

`IsTryingToExtract` · `_isBotReadyToExtract` · `extractFunction` · `minTotalQuestsForExtract` · `minEFTQuestsForExtract` · `random` · `Start` · `UpdateAlways` · `TryInstructBotToExtract` · `hasCompletedEnoughEFTQuests`

### `BotHealthMonitor`

`IsMonitoringPaused` · `NeedsToHeal` · `NeedsToEatOrDrink` · `HasLowHealth` · `IsOverweight` · `IsAbleBodied` · `notAbleBodiedTimer` · `mustHealTimer` · `NotAbleBodiedTime` · `NeedsToHealTime` · `UpdateIfQuesting` · `isAbleBodied` · `needsToHeal` · `needsToEatOrDrink` · `isOverweight`

### `BotHearingMonitor`

`IsSuspicious` · `soundPlayedEventAdded` · `lastEnemySoundHeardTime` · `hearingFunction` · `suspiciousTime` · `maxSuspiciousTime` · `nextTimeSuspicionAllowed` · `totalSuspiciousTimer` · `notSuspiciousTimer` · `SuspicionAllowedByTime` · `Start` · `UpdateIfQuesting` · `OnDestroy` · `removeSoundPlayedEvent` · `shouldBeSuspicious` · `updateSuspiciousTime`

### `BotLootingMonitor`

`IsLooting` · `IsSearchingForLoot` · `NextLootCheckDelay` · `lootFunction` · `lootSearchTimer` · `forcedLootSearchTimer` · `wasLooting` · `hasFoundLoot` · `TimeSinceBossLastLooted` · `BossWillAllowLootingByTime` · `BossWillAllowLootingByDistance` · `IsForcedToSearchForLoot` · `Start` · `UpdateIfQuesting` · `TryPreventBotFromLooting` · `TryForceBotToScanLoot` · `allowedToCheckForLoot`

### `BotMountedGunMonitor`

`WantsToUseStationaryWeapon` · `stationaryWSLayerMonitor` · `Start` · `UpdateIfQuesting` · `wantsToUseStationaryWeapon`

### `BotQuestingDecisionMonitor`

`HasAQuestingBoss` · `botQuestBuilder` · `allowedToTakeABreak` · `allowedToInvestigate` · `IsAllowedToQuest` · `Start` · `setLootingHiveMindState` · `isFollowerTooFarFromBossForQuesting` · `getFollowerTargetDistanceQuesting` · `isFollowerTooFarFromBossForCombat` · `getFollowerTargetDistanceCombat`

### `BotQuestingMonitor`

`HasABoss` · `HasAQuestingBoss` · `DoesBossNeedHelp` · `IsQuesting` · `IsFollowing` · `IsRegrouping` · `ShouldWaitForFollowers` · `FollowersNeedToTeleport` · `followersTooFarTimer` · `DistanceToBoss` · `NeedToRegroupWithFollowers` · `UpdateIfQuesting` · `isQuesting` · `isFollowing` · `isRegrouping`

### `BossRegroupAction`

`wasStuck` · `Start` · `Stop` · `Update`

### `BotFollowerLayer`

`maxDistanceFromBoss` · `GetName` · `GetNextAction` · `IsCurrentActionEnding` · `IsActive`

### `BotFollowerRegroupLayer`

`GetName` · `GetNextAction` · `IsCurrentActionEnding` · `IsActive`

### `FollowBossAction`

`wasStuck` · `Start` · `Stop` · `Update`

### `FollowerRegroupAction`

`wasStuck` · `Start` · `Stop` · `Update`

### `BotHiveMindAbstractSensor`

`botState` · `defaultValue` · `RegisterBot` · `IsBotRegistered` · `UpdateForBot` · `CheckForBot` · `CheckForFollowers` · `updateDictionaryValue` · `checkBotState` · `checkStateForAnyFollowers` · `checkStateForAnyGroupMembers`

### `BotHiveMindMonitor`

`deadBots` · `botBosses` · `botFollowers` · `sensors` · `UpdateValueForBot` · `GetValueForBot` · `GetValueForBossOfBot` · `GetValueForGroup` · `GetLastLootingTimeForBoss` · `RegisterBot` · `IsRegistered` · `HasBoss` · `GetBoss` · `GetFollowers` · `GetAllGroupMembers` · `GetActiveBrainLayerOfBoss` · `GetDistanceToBoss` · `GetLocationOfNearestGroupMember` · `SeparateBotFromGroup` · `throwIfSensorNotRegistred` · `addBossFollower`

### `BotHiveMindWantsToLootSensor`

`botLastLootingTime` · `RegisterBot` · `UpdateForBot` · `GetLastLootingTimeForBoss`

### `BotRegistrationManager`

`SpawnedBotCount` · `SpawnedBossCount` · `SpawnedRogueCount` · `SpawnedBossWaves` · `ZeroWaveCount` · `ZeroWaveTotalBotCount` · `ZeroWaveTotalRogueCount` · `registeredPMCs` · `registeredBosses` · `hostileGroups` · `sleepingBotIds` · `PMCs` · `IsARegisteredPMC` · `IsARegisteredBoss` · `Clear` · `GetValue` · `WriteMessageForNewBotSpawn` · `RegisterPMC` · `IsBotAPMC` · `RegisterBoss` · `IsBotABoss` · `UnregisterSleepingBot` · `IsBotSleeping` · `updateAllHostileGroupEnemies` · `updateHostileGroupEnemies` · `getAliveGroupMembers`

### `BotGroupHelpers`

`FindZryachiyAndFollowers`
