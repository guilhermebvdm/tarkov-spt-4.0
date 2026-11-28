---
title: QuestingBots — Índice de achados
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
---

# QuestingBots — Índice de achados

> Uma linha por conclusão ou achado dos blocos aprovados, para consultar sem reler.
> - **Temas:** nas conclusões, foram marcados por script a partir do texto. Servem para busca, não como classificação fina.
> - Tudo aqui é **descoberta**: nenhum item vira backlog do Cortex antes do fim da reanálise.

## Achados de maior peso

| # | Achado | Código | Bloco | Temas |
|---|---|---|---|---|
| A-01 | Seguidor preso nunca desiste | `StuckCount` (`Client/BotLogic/Follow/FollowBossAction.cs:68`) | [Q03](Q03-monitores-seguidores-hivemind.md) | defeito, grupo |
| A-02 | Rumo calculado com a posição subtraída duas vezes | `anglesToObjectives` (`Client/Controllers/BotJobAssignmentFactory.cs:689`) | [Q04](Q04-quests-modelo-construcao.md) | defeito, quests |
| A-03 | Vaga de quest presa até o fim da raid | `NumberOfActiveBots` (`Client/Controllers/BotJobAssignmentFactory.cs:199`) | [Q06](Q06-mapa-ajustes.md) | defeito, quests |
| A-04 | Abrir portas chama a ação de fechar | `setNextAction` (`Client/BotLogic/Objective/BotObjectiveLayer.cs:160`) | [Q05](Q05-execucao-objetivo.md) | defeito, portas |
| A-05 | Laço de 250 ms parado sem quest possível | `QuestSelectionTimeout` (`Client/Controllers/BotJobAssignmentFactory.cs:589`) | [Q04](Q04-quests-modelo-construcao.md) | defeito, desempenho |
| A-06 | Tempo de plantio guardado sem a zona | `plantTimeForCondition` (`Client/Helpers/QuestHelpers.cs:299`) | [Q04](Q04-quests-modelo-construcao.md) | defeito, quests |
| A-07 | Chave criada só no host | `CreateFakeStash` (`Client/Helpers/ItemHelpers.cs:134`) | [Q06](Q06-mapa-ajustes.md) | Fika, portas |
| A-08 | Monitor de camada fora da limpeza do pool | `AddComponent` (`Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:20`) | [Q02](Q02-cerebro-integracao.md) | defeito |
| A-09 | Intervalo de camada em campo estático | `updateInterval` (`Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:33`) | [Q02](Q02-cerebro-integracao.md) | defeito |
| A-10 | Scav de jogador com a distância da Factory em todo mapa | `MinDistanceFromPlayersDuringRaidFactory` (`Client/Components/Spawning/PScavGenerator.cs:113`) | [Q07](Q07-spawn-pmc-pscav.md) | defeito, spawn |
| A-11 | Aliança pela metade ao separar do grupo | `AddAlly` (`Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:344`) | [Q03](Q03-monitores-seguidores-hivemind.md) | defeito, grupo |
| A-12 | Decisão central, com motivo | `getSoloDecision` (`Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:168`) | [Q03](Q03-monitores-seguidores-hivemind.md) | geral |
| A-13 | Ponto único de saída do bot | `BotDisposedPatch` (`Interop/Client-InteropTest/BotDisposedPatch.cs:14`) | [Q02](Q02-cerebro-integracao.md) | mods |
| A-14 | Sono com o objeto inteiro desligado | `SetActive` (`Client/BotLogic/Sleep/SleepingAction.cs:28`) | [Q02](Q02-cerebro-integracao.md) | desempenho |
| A-15 | Chave no container seguro | `SecuredContainer` (`Client/Helpers/ItemHelpers.cs:174`) | [Q05](Q05-execucao-objetivo.md) | portas |
| A-16 | Alavanca da D-2 sem extração no fim | `RequiredSwitches` (`Client/Models/Questing/Quest.cs:188`) | [Q05](Q05-execucao-objetivo.md) | portas, quests |
| A-17 | Bots gerados contam como humanos para o spawn | `ShouldPlayerBeTreatedAsHuman` (`Client/Helpers/BotBrainHelpers.cs:361`) | [Q07](Q07-spawn-pmc-pscav.md) | spawn |
| A-18 | PMC com cérebro sorteado | `RemoveBlacklistedPMCBrains` (`Server/Services/UpdatePMCAndPScavBrainTypesService.cs:59`) | [Q08](Q08-servidor.md) | spawn |
| A-19 | Licença CC BY-NC-SA nos dados e no código | `License` (`Server/ModMetadata.cs:17`) | [Q08](Q08-servidor.md) | geral |
| A-20 | Rumo pela saída mais distante | `SetExfiliationPointForQuesting` (`Client/Components/BotObjectiveManager.cs:446`) | [Q04](Q04-quests-modelo-construcao.md) | quests, movimento |
| A-21 | Porta sem energia detectada pelo aviso do jogo | `doorHasNoPowerTip` (`Client/Components/LocationData.cs:546`) | [Q06](Q06-mapa-ajustes.md) | portas |
| A-22 | Quase sem teste de lógica | `BuildPropertyTests` (`Tests/Server/BuildPropertyTests.cs:5`) | [Q09](Q09-depuracao-medicao-testes.md) | geral |

## Conclusões dos blocos

| # | Conclusão | Ação | Bloco | Temas |
|---|---|---|---|---|
| Q1-C1 | Fatiar trabalho por milissegundos por frame. | **Aproveitar a lógica** no agendador (S2-C2). | [Q01 §8](Q01-entrada-config.md) | desempenho |
| Q1-C2 | Conviver com outro mod detectando, sem exigir. | **Aproveitar a lógica** para os mods que ficarem ao lado do Cortex. | [Q01 §8](Q01-entrada-config.md) | mods |
| Q1-C3 | Estado da raid preso ao `GameWorld`. | **Aproveitar a lógica**: reforça OO8. | [Q01 §8](Q01-entrada-config.md) | movimento |
| Q1-C4 | Remover componentes ao voltar ao pool. | **Aproveitar a lógica**: obrigatório para o Cortex (OO10). | [Q01 §8](Q01-entrada-config.md) | geral |
| Q1-C5 | Tipo ofuscado achado por membro, com resultado único. | **Aproveitar a lógica** (migração 4.1). | [Q01 §8](Q01-entrada-config.md) | geral |
| Q1-C6 | Erro de carga visível ao jogador, com conferência de versão. | **Aproveitar a lógica**. | [Q01 §8](Q01-entrada-config.md) | geral |
| Q1-C7 | Configuração única, vinda do servidor. | Decidir se o Cortex precisa de servidor. | [Q01 §8](Q01-entrada-config.md) | geral |
| Q1-C8 | Limpeza da raid sem proteção contra erro. | Cada passo da limpeza roda mesmo se o anterior falhar. | [Q01 §8](Q01-entrada-config.md) | quests |
| Q1-C9 | Patches ligados sem isolar falha. | Isolar, como o ORBIT (O1-C6). | [Q01 §8](Q01-entrada-config.md) | geral |
| Q1-C10 | Bot precisa estar apto para sair em missão. | **Aproveitar a lógica**: vida, fome, sede e peso entram na decisão. | [Q01 §8](Q01-entrada-config.md) | geral |
| Q2-C1 | Capacidade como interface, com versão interna e versão de outro mod. | **Aproveitar a lógica** na API do Cortex (perguntas §9). | [Q02 §9](Q02-cerebro-integracao.md) | mods |
| Q2-C2 | Arquivo de interop que outro mod copia, seguro sem o mod instalado. | **Aproveitar a lógica** como forma da API. | [Q02 §9](Q02-cerebro-integracao.md) | mods |
| Q2-C3 | Escutar `BotOwner.Dispose` cobre toda saída de bot. | **Aproveitar a lógica**: cumpre OO1. | [Q02 §9](Q02-cerebro-integracao.md) | geral |
| Q2-C4 | Sono com o objeto inteiro desligado. | **Aproveitar a lógica** no modo de espera, depois de testar em coop e medir. | [Q02 §9](Q02-cerebro-integracao.md) | Fika, desempenho |
| Q2-C5 | Trocar a zona do grupo ao parar. | **Aproveitar a lógica**. | [Q02 §9](Q02-cerebro-integracao.md) | grupo |
| Q2-C6 | Campo estático com valor por camada. | Evitar: intervalo é da instância. | [Q02 §9](Q02-cerebro-integracao.md) | geral |
| Q2-C7 | Monitor fora da limpeza do pool. | Limpeza automática de tudo que o Cortex cria (OO10). | [Q02 §9](Q02-cerebro-integracao.md) | geral |
| Q2-C8 | Motor do jogo ou motor próprio. | Decidir na arquitetura: comparar O04 e Q05 lado a lado. | [Q02 §9](Q02-cerebro-integracao.md) | movimento |
| Q2-C9 | Regras de corrida: curva e porta fechada. | **Aproveitar a lógica**, junto com as do ORBIT (O4-C8). | [Q02 §9](Q02-cerebro-integracao.md) | movimento, portas |
| Q2-C10 | Desligar o modo de espera do jogo. | **Aproveitar a lógica** se o problema se confirmar no Cortex. | [Q02 §9](Q02-cerebro-integracao.md) | desempenho |
| Q2-C11 | Depender de nome de camada e de método ofuscado por nome. | Evitar (O1-C10, Q1-C5). | [Q02 §9](Q02-cerebro-integracao.md) | geral |
| Q3-C1 | Uma decisão central por bot, com camadas que só leem. | **Aproveitar a lógica**: prioridade num lugar só. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | geral |
| Q3-C2 | Decisão guarda o motivo, mesmo quando o mod não age. | **Aproveitar a lógica**: depuração e API pública. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | mods |
| Q3-C3 | Listas separadas para líder e seguidor. | **Aproveitar a lógica**, junto com O5-C1. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | grupo |
| Q3-C4 | Folga nas distâncias: começa num valor, para em outro. | **Aproveitar a lógica** em toda regra de distância. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | movimento |
| Q3-C5 | O grupo não trava por um: ferido ou preso sai, e chefe é substituído. | **Aproveitar a lógica**, junto com O2-C6. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | movimento, grupo |
| Q3-C6 | Grupo nasce fechado: bot de fora não entra. | **Aproveitar a lógica**. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | grupo |
| Q3-C7 | Espelhar o grupo do jogo em vez de criar outro. | **Aproveitar a lógica**, com os dados compactos de O2-C1. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | grupo |
| Q3-C8 | Perguntas por escopo: bot, chefe, seguidores, grupo. | **Aproveitar a lógica**. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | grupo |
| Q3-C9 | Desconfiança com teto por mapa e descanso. | **Aproveitar a lógica**. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | geral |
| Q3-C10 | Extrair pelo trabalho feito, com escala para raid encurtada. | **Aproveitar a lógica**, somado a O5-C6. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | geral |
| Q3-C11 | Pedido que ninguém lê e contador que zera sozinho. | Evitar: uma regra de progresso real (O5-C4), com teste de seguidor preso. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | movimento, grupo |
| Q3-C12 | Dois monitores no mesmo interruptor. | Evitar: estado derivado, sem depender da ordem de criação. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | geral |
| Q3-C13 | Estático fora da limpeza da raid. | Evitar: cumprir OO8. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | geral |
| Q3-C14 | Nome que promete o chefe e entrega o bot; leitura que muda estado. | Evitar: leitura não muda estado. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | grupo |
| Q3-C15 | Um ouvinte de som por bot, com filtro caro antes da distância. | Evitar: ouvinte central e filtro barato primeiro (OO7). | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | desempenho, movimento |
| Q3-C16 | Separar grupo com aliança pela metade. | Fazer dos dois lados, tirar dos inimigos, e testar. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | grupo |
| Q3-C17 | `IsDead` do jogo também marca bot que saiu. | Cuidado: distinguir morte de saída no Cortex. | [Q03 §11](Q03-monitores-seguidores-hivemind.md) | geral |
| Q4-C1 | Três níveis: quest, objetivo e passo, com tudo em dados. | **Aproveitar a lógica**: tarefa nova não exige código. | [Q04 §10](Q04-quests-modelo-construcao.md) | quests |
| Q4-C2 | Achar o mapa pelas zonas carregadas, sem tabela. | **Aproveitar a lógica**. | [Q04 §10](Q04-quests-modelo-construcao.md) | geral |
| Q4-C3 | Ponto dentro da zona por custo, punindo subir de andar. | **Aproveitar a lógica**. | [Q04 §10](Q04-quests-modelo-construcao.md) | desempenho |
| Q4-C4 | Nível da quest pela corrente de quests exigidas. | **Aproveitar a lógica**, se o Cortex usar quests reais. | [Q04 §10](Q04-quests-modelo-construcao.md) | quests |
| Q4-C5 | Nota com ruído: perto, desejo e rumo. | **Aproveitar a lógica**. | [Q04 §10](Q04-quests-modelo-construcao.md) | quests |
| Q4-C6 | Rumo pela saída mais distante, trocada ao chegar. | **Aproveitar a lógica**: base do vetor de travessia (perguntas §10). | [Q04 §10](Q04-quests-modelo-construcao.md) | quests |
| Q4-C7 | Vagas por quest espalham os bots. | **Aproveitar a lógica**. | [Q04 §10](Q04-quests-modelo-construcao.md) | quests |
| Q4-C8 | Janela de tempo e pré-requisito de alavanca e alarme na quest. | **Aproveitar a lógica**: base do plano com pré-requisito (O5-C9). | [Q04 §10](Q04-quests-modelo-construcao.md) | portas, quests |
| Q4-C9 | Quest criada na hora, como no airdrop. | **Aproveitar a lógica**: eventos da raid viram interesse. | [Q04 §10](Q04-quests-modelo-construcao.md) | quests |
| Q4-C10 | Memória de falha por bot, com limite. | **Aproveitar a lógica**, com o alcance da perguntas §13. | [Q04 §10](Q04-quests-modelo-construcao.md) | geral |
| Q4-C11 | Interrompido volta a pendente. | **Aproveitar a lógica**: cumpre OO5. | [Q04 §10](Q04-quests-modelo-construcao.md) | geral |
| Q4-C12 | Só o líder escolhe. | **Aproveitar a lógica**. | [Q04 §10](Q04-quests-modelo-construcao.md) | geral |
| Q4-C13 | Construção dividida entre quadros. | **Aproveitar a lógica**: cumpre OO7. | [Q04 §10](Q04-quests-modelo-construcao.md) | geral |
| Q4-C14 | Ângulo com a posição subtraída duas vezes. | Evitar: testar a nota com casos conhecidos. | [Q04 §10](Q04-quests-modelo-construcao.md) | quests |
| Q4-C15 | Cache sem a zona na chave. | Evitar: a chave inclui tudo que muda a resposta. | [Q04 §10](Q04-quests-modelo-construcao.md) | desempenho, portas |
| Q4-C16 | Espera ativa no fio principal. | Evitar: nunca repetir a mesma busca no mesmo quadro (OO7). | [Q04 §10](Q04-quests-modelo-construcao.md) | desempenho |
| Q4-C17 | Campo aceito no arquivo e ignorado no código. | Evitar: validar os dados ao carregar. | [Q04 §10](Q04-quests-modelo-construcao.md) | geral |
| Q4-C18 | "Quest feita" com um só objetivo. | Definir bem o que conta no plano do Cortex. | [Q04 §10](Q04-quests-modelo-construcao.md) | quests |
| Q4-C19 | Pontos à mão com licença CC BY-NC-SA. | **Decidido:** Cortex livre, pontos gerados do mapa e catálogo próprio pequeno (perguntas §14). | [Q04 §10](Q04-quests-modelo-construcao.md) | geral |
| Q4-C20 | Documento de design com dados errados sobre o mod. | Corrigir ao fechar o QuestingBots (99). | [Q04 §10](Q04-quests-modelo-construcao.md) | quests |
| Q5-C1 | Ações pequenas sobre ações prontas do jogo. | **Aproveitar a lógica**. | [Q05 §13](Q05-execucao-objetivo.md) | geral |
| Q5-C2 | Plantar como teatro: deitar pelo tempo certo. | **Aproveitar a lógica**. | [Q05 §13](Q05-execucao-objetivo.md) | geral |
| Q5-C3 | Olhar para a última quina. | **Aproveitar a lógica**. | [Q05 §13](Q05-execucao-objetivo.md) | geral |
| Q5-C4 | Corrente de pré-requisitos com alavanca. | **Aproveitar a lógica**, com o elo de sair pela D-2 (O5-C9, perguntas §10). | [Q05 §13](Q05-execucao-objetivo.md) | portas |
| Q5-C5 | Chave por sorteio no container seguro. | **Aproveitar a lógica**: é a regra da perguntas §11, com motivo de saque. | [Q05 §13](Q05-execucao-objetivo.md) | portas |
| Q5-C6 | Pausa após destrancar, até a malha atualizar. | **Aproveitar a lógica**. | [Q05 §13](Q05-execucao-objetivo.md) | movimento |
| Q5-C7 | Carregar o modelo da chave antes da animação. | **Aproveitar a lógica**. | [Q05 §13](Q05-execucao-objetivo.md) | portas |
| Q5-C8 | Interação pelo caminho sincronizado. | **Aproveitar a lógica**: cumpre OO3. | [Q05 §13](Q05-execucao-objetivo.md) | Fika, movimento |
| Q5-C9 | Escada do caminho incompleto. | **Aproveitar a lógica**. | [Q05 §13](Q05-execucao-objetivo.md) | movimento |
| Q5-C10 | Recalcular só com motivo. | **Aproveitar a lógica**. | [Q05 §13](Q05-execucao-objetivo.md) | geral |
| Q5-C11 | Rotas costuradas onde a malha está partida. | Avaliar com O2-C5: pontos à mão têm a licença da perguntas §14. | [Q05 §13](Q05-execucao-objetivo.md) | movimento |
| Q5-C12 | Bot preso: pular, escalar, trocar, desistir. | **Aproveitar a lógica** na regra de progresso (O5-C4). | [Q05 §13](Q05-execucao-objetivo.md) | movimento |
| Q5-C13 | Fôlego com folga. | **Aproveitar a lógica**. | [Q05 §13](Q05-execucao-objetivo.md) | movimento |
| Q5-C14 | Abrir chama fechar. | Evitar: teste por tipo de passo. | [Q05 §13](Q05-execucao-objetivo.md) | quests |
| Q5-C15 | Estado de alavanca escrito direto. | Evitar: cumprir OO3. | [Q05 §13](Q05-execucao-objetivo.md) | portas |
| Q5-C16 | Teste de rota que nunca dispara e eixo repetido. | Evitar: teste das regras de caminho. | [Q05 §13](Q05-execucao-objetivo.md) | movimento |
| Q5-C17 | Devolver bot à malha, até 2 m. | Por enquanto, não usar: conta como teleporte (usuário, 2026-11-06). Rediscutir se der problema. | [Q05 §13](Q05-execucao-objetivo.md) | movimento |
| Q5-C18 | Motor do jogo ou próprio. | **Decidido:** motor próprio, único para paz e combate (perguntas §15). | [Q05 §13](Q05-execucao-objetivo.md) | movimento |
| Q6-C1 | Dados do mapa num objeto que nasce e morre com a raid. | **Aproveitar a lógica**: cumpre OO8. | [Q06 §10](Q06-mapa-ajustes.md) | geral |
| Q6-C2 | Perigo fixo vira obstáculo na malha, ligado à alavanca. | Não usar para perigo: o bot só sabe do que viu (perguntas §16). Vale para obstáculo físico. | [Q06 §10](Q06-mapa-ajustes.md) | movimento, portas |
| Q6-C3 | Ligar alavanca e armadilha pelos ids do jogo. | **Aproveitar a lógica**: serve para o bot saber o que a alavanca faz. | [Q06 §10](Q06-mapa-ajustes.md) | portas |
| Q6-C4 | Detectar porta sem energia. | **Aproveitar a lógica**: o bot tenta, entende o que falta, e cumpre o requisito ou muda de rota (perguntas §16). | [Q06 §10](Q06-mapa-ajustes.md) | movimento, portas |
| Q6-C5 | Filtro de pontos de nascimento ruins por mapa. | **Aproveitar a lógica** no último recurso (perguntas §11). | [Q06 §10](Q06-mapa-ajustes.md) | spawn |
| Q6-C6 | Ponto mais distante de todos os jogadores. | **Aproveitar a lógica** no último recurso. | [Q06 §10](Q06-mapa-ajustes.md) | geral |
| Q6-C7 | Tecla que grava posição. | **Aproveitar a lógica** se a decisão da perguntas §14 for catálogo próprio. | [Q06 §10](Q06-mapa-ajustes.md) | geral |
| Q6-C8 | Bot dormindo invisível aos outros. | **Aproveitar a lógica** junto com o sono (Q2-C4). | [Q06 §10](Q06-mapa-ajustes.md) | geral |
| Q6-C9 | Só desarmar o que dá para alcançar. | **Aproveitar a lógica**. | [Q06 §10](Q06-mapa-ajustes.md) | geral |
| Q6-C10 | Headless sem jogador principal. | **Aproveitar a lógica**: cumpre OO9. | [Q06 §10](Q06-mapa-ajustes.md) | Fika |
| Q6-C11 | Vaga presa por só escutar a morte. | Evitar: liberar pelo ponto único de saída (OO1, Q2-C3). | [Q06 §10](Q06-mapa-ajustes.md) | geral |
| Q6-C12 | Caches sem a chave completa, em três lugares. | Evitar: a chave inclui tudo que muda a resposta (Q4-C15). | [Q06 §10](Q06-mapa-ajustes.md) | desempenho, portas |
| Q6-C13 | Reflexão repetida em caminho quente. | Evitar: resolver uma vez e guardar. | [Q06 §10](Q06-mapa-ajustes.md) | desempenho, movimento |
| Q6-C14 | Estático sem limpeza em patch. | Evitar: cumprir OO8. | [Q06 §10](Q06-mapa-ajustes.md) | geral |
| Q6-C15 | Chave criada só no host. | Requisito: animação de abrir e destrancar no host e no convidado (perguntas §16). | [Q06 §10](Q06-mapa-ajustes.md) | Fika, portas |
| Q6-C16 | Desvio entre bots desligado de fábrica. | Avaliar no motor próprio, sem obrigação de refazer (perguntas §15). | [Q06 §10](Q06-mapa-ajustes.md) | movimento |
| Q6-C17 | Ilha do Lightkeeper, cheia de exceções. | **Decidido:** começar sem quests na ilha e voltar depois (perguntas §16). | [Q06 §10](Q06-mapa-ajustes.md) | quests |
| Q7-C1 | Gerar perfis na carga e ativar na raid. | Levar ao bloco 6a: é trabalho de quem spawna. | [Q07 §12](Q07-spawn-pmc-pscav.md) | spawn |
| Q7-C2 | Gerador como base pública e extensível. | Levar ao bloco 6a. | [Q07 §12](Q07-spawn-pmc-pscav.md) | geral |
| Q7-C3 | Bots simulados contam como humanos para o spawn do jogo. | Levar ao bloco 6a: decidir onde isso mora. | [Q07 §12](Q07-spawn-pmc-pscav.md) | spawn |
| Q7-C4 | Raio de segurança como fração do mapa. | **Aproveitar a lógica** no último recurso (perguntas §11). | [Q07 §12](Q07-spawn-pmc-pscav.md) | geral |
| Q7-C5 | Ritmo e teto de scavs. | Levar ao bloco 6a. | [Q07 §12](Q07-spawn-pmc-pscav.md) | spawn |
| Q7-C6 | Espera na carga, com progresso e caminho para o headless. | **Aproveitar a lógica** se o Cortex precisar preparar algo antes da raid. | [Q07 §12](Q07-spawn-pmc-pscav.md) | Fika, desempenho, movimento |
| Q7-C7 | Membro do grupo nunca é inimigo. | **Aproveitar a lógica**, por regra explícita, sem depender de cache. | [Q07 §12](Q07-spawn-pmc-pscav.md) | desempenho, grupo |
| Q7-C8 | Contrato com quem spawna (§8). | Definir na API do Cortex (perguntas §9). | [Q07 §12](Q07-spawn-pmc-pscav.md) | spawn, mods |
| Q7-C9 | Bot de teste com tecla e camada que o segura. | **Aproveitar a lógica** na ferramenta de teste do motor (perguntas §15). | [Q07 §12](Q07-spawn-pmc-pscav.md) | movimento |
| Q7-C10 | Distância da Factory em todo mapa, e checagem final sem humanos. | Levar ao bloco 6a: conferir o erro no DynamicSpawn. | [Q07 §12](Q07-spawn-pmc-pscav.md) | movimento, spawn |
| Q7-C11 | Laço de geração sem limite. | Evitar: toda espera tem saída (OO7). | [Q07 §12](Q07-spawn-pmc-pscav.md) | desempenho |
| Q7-C12 | Lista estática que cresce a cada raid. | Evitar: cumprir OO8. | [Q07 §12](Q07-spawn-pmc-pscav.md) | geral |
| Q7-C13 | Falta de `return` que conta duas vezes. | Evitar: teste das regras de limite. | [Q07 §12](Q07-spawn-pmc-pscav.md) | geral |
| Q8-C1 | Conferir a instalação ao carregar e desligar com aviso. | **Aproveitar a lógica**. | [Q08 §11](Q08-servidor.md) | geral |
| Q8-C2 | Detectar mods em conflito e recuar só na parte afetada. | **Aproveitar a lógica**: SAIN, ORBIT, LootingBots e QuestingBots. | [Q08 §11](Q08-servidor.md) | quests, mods |
| Q8-C3 | Configuração no servidor, lida pelo cliente. | **Aproveitar a lógica**, se o Cortex tiver parte no servidor. | [Q08 §11](Q08-servidor.md) | geral |
| Q8-C4 | Campo que falta recebe o padrão. | **Aproveitar a lógica**. | [Q08 §11](Q08-servidor.md) | geral |
| Q8-C5 | Ordem de carga por prioridade. | **Aproveitar a lógica**. | [Q08 §11](Q08-servidor.md) | geral |
| Q8-C6 | Marca no pedido, sem rota nova. | Levar ao bloco 6a. | [Q08 §11](Q08-servidor.md) | movimento |
| Q8-C7 | Hostilidade gravada no banco, com exceção no cliente. | Levar ao bloco 6a: de quem spawna. | [Q08 §11](Q08-servidor.md) | spawn |
| Q8-C8 | PMC com cérebro de outro tipo, e lista de exclusão. | Identidade do bot vem do papel, não do cérebro (S1-C1). | [Q08 §11](Q08-servidor.md) | geral |
| Q8-C9 | Chave de configuração lida sem conferir. | Evitar. | [Q08 §11](Q08-servidor.md) | portas |
| Q8-C10 | Peças sem uso no mod. | Evitar: nada de código morto. | [Q08 §11](Q08-servidor.md) | geral |
| Q8-C11 | Cortex precisa de pouca coisa no servidor. | Decidir depois do bloco do servidor SPT. | [Q08 §11](Q08-servidor.md) | geral |
| Q9-C1 | Marcar método por etiqueta, sem custo na versão final. | **Aproveitar a lógica**. | [Q09 §8](Q09-depuracao-medicao-testes.md) | desempenho |
| Q9-C2 | Medir somando por bloco, com contagem, média e pico. | Fazer diferente do mod (O4-C10). | [Q09 §8](Q09-depuracao-medicao-testes.md) | desempenho |
| Q9-C3 | Etiqueta sobre o bot com decisão e motivo. | **Aproveitar a lógica**, desde o primeiro dia. | [Q09 §8](Q09-depuracao-medicao-testes.md) | geral |
| Q9-C4 | Separar a lógica do jogo, para testar sem abrir o jogo. | **Regra do Cortex**: os defeitos do mod mostram o valor disso. | [Q09 §8](Q09-depuracao-medicao-testes.md) | geral |
| Q9-C5 | Eventos de configuração sem cancelar. | Evitar: cumprir OO8. | [Q09 §8](Q09-depuracao-medicao-testes.md) | geral |
| Q9-C6 | Depuração desligada ainda custa. | Evitar: desligada custa zero. | [Q09 §8](Q09-depuracao-medicao-testes.md) | geral |
