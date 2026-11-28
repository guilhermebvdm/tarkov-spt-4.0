---
title: ORBIT — Índice de achados
date: 2026-11-05
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-05)
---

# ORBIT — Índice de achados

> Uma linha por conclusão ou achado dos blocos aprovados, para consultar sem reler.
> - **Temas:** nas conclusões, foram marcados por script a partir do texto. Servem para busca, não como classificação fina.
> - Tudo aqui é **descoberta**: nenhum item vira backlog do Cortex antes do fim da reanálise.

## Achados de maior peso

| # | Achado | Código | Bloco | Temas |
|---|---|---|---|---|
| A-01 | Bot removido por outro sistema continua na lista | `DespawnAgent` (`Orbit/Tasks/Actions/ExtractAction.cs:204`) | [O05](O05-estrategia-extracao.md) | defeito |
| A-02 | Teleporte de resgate atravessa parede e porta | `RescueTeleportToConnectedPoint` (`Orbit/Systems/MovementSystem.cs:1023`) | [O04](O04-movimento-portas.md) | defeito, movimento |
| A-03 | Host não vê corpo nem item pego por convidado | `CreateCorpse` (`ObservedPlayer.cs:1096`) | [O03](O03-pontos-de-interesse.md) | Fika, defeito |
| A-04 | Rollback do colete pula no cancelamento (fork 1.2.3) | `TransferRigContentsAsync` (`Orbit/Looting/WeaponSwap/RigSwapper.cs:137`) | [O07](O07-troca-equipamento.md) | inventário, defeito |
| A-05 | Mochila perde itens em falha no meio | `TransferBackpackContentsAsync` (`Orbit/Looting/WeaponSwap/BackpackSwapper.cs:131`) | [O07](O07-troca-equipamento.md) | inventário, defeito |
| A-06 | Filtros copiados em três lugares divergiram | `fallbackPick` (`Orbit/Systems/WaypointSystem.cs:2196`) | [O03](O03-pontos-de-interesse.md) | defeito |
| A-07 | Interrupção de combate descarta o ponto para sempre | `CompletedPoiIds` (`Orbit/Tasks/Actions/LootContainerAction.cs:158`) | [O06](O06-saque.md) | defeito |
| A-08 | Colisão da porta fica desligada se a abertura falha | `IgnoreInteractionCollision` (`Orbit/Systems/MovementSystem.cs:630`) | [O04](O04-movimento-portas.md) | defeito, movimento |
| A-09 | Destrancar não passa pelo caminho do FIKA | `Unlock` (`Orbit/Systems/MovementSystem.cs:544`) | [O04](O04-movimento-portas.md) | Fika, defeito |
| A-10 | PMC abre porta trancada sem chave, 100% em objetivo | `proba` (`Orbit/Systems/WaypointSystem.cs:1779`) | [O04](O04-movimento-portas.md) | movimento |
| A-11 | Airdrop nunca vira ponto | `OnAirdropLanded` (`Orbit/Patches/AirdropLandedPatch.cs:14`) | [O03](O03-pontos-de-interesse.md) | defeito |
| A-12 | Reserve sem extração de bot | `RezervBase` (`Orbit/Systems/WaypointSystem.cs:2449`) | [O03](O03-pontos-de-interesse.md) | defeito |
| A-13 | Lista de humanos feita uma vez só | `humanPlayers` (`Orbit/Core/OrbitManager.cs:74`) | [O01](O01-entrada-gestor.md) | Fika, defeito |
| A-14 | O mod não carrega sem o SAIN | `BepInDependency` no `Plugin` (`Orbit/Plugin.cs:36`) | [O02](O02-agentes-objetivos.md) | mods |
| A-15 | Repulsão por ocupação espalha os esquadrões | `PropagateForce` (`Orbit/Systems/WaypointSystem.cs:2789`) | [O03](O03-pontos-de-interesse.md) | movimento |
| A-16 | Plano de longo prazo que não olha o jogador | `Generate` (`Orbit/Sain/MainObjectiveBuilder.cs:25`) | [O02](O02-agentes-objetivos.md) | geral |
| A-17 | Preço pelo servidor em headless | `HandbookPriceCache` (`Orbit/Looting/HandbookPriceCache.cs:19`) | [O06](O06-saque.md) | Fika, inventário |
| A-18 | Convergência puxa para os humanos | `CalculateConvergence` (`Orbit/Systems/WaypointSystem.cs:253`) | [O03](O03-pontos-de-interesse.md) | mods, movimento |
| A-19 | Handler de saque fica no objeto reaproveitado pelo pool (errata 2026-11-06) | `GetComponent` (`Orbit/Tasks/Actions/LootContainerAction.cs:687`) | [O05](O05-estrategia-extracao.md) | defeito, inventário |

## Conclusões dos blocos

| # | Conclusão | Ação | Bloco | Temas |
|---|---|---|---|---|
| O1-C1 | Gestor central, com a camada do bot só como chave. | **Aproveitar a lógica** com código próprio: é o desenho do Cortex. | [O01 §9](O01-entrada-gestor.md) | geral |
| O1-C2 | Decisão por pontuação com folga, esquadrão mais lento que o bot. | **Aproveitar a lógica**, ligada ao agendador (S2-C2). | [O01 §9](O01-entrada-gestor.md) | geral |
| O1-C3 | Só percebe saída do bot pela morte. | Escutar toda forma de saída do bot, e testar isso. | [O01 §9](O01-entrada-gestor.md) | geral |
| O1-C4 | Um erro no gestor parava todos os bots. | Isolar o erro por bot e por sistema (S6-C4). | [O01 §9](O01-entrada-gestor.md) | defeito |
| O1-C5 | Bots sem modo de espera. | LOD próprio, ligado por padrão (S2-C3). | [O01 §9](O01-entrada-gestor.md) | geral |
| O1-C6 | Patches ligados um a um, com falha isolada. | **Aproveitar a lógica** (S1-C4). | [O01 §9](O01-entrada-gestor.md) | geral |
| O1-C7 | Nomes de cérebro por enumeração. | **Aproveitar a lógica** (S1-C1). | [O01 §9](O01-entrada-gestor.md) | geral |
| O1-C8 | Log de depuração sem custo quando desligado. | **Aproveitar a lógica**. | [O01 §9](O01-entrada-gestor.md) | desempenho |
| O1-C9 | Aprender com o resgate do jogo que um alvo é inalcançável. | **Aproveitar a lógica**. | [O01 §9](O01-entrada-gestor.md) | geral |
| O1-C10 | Dependência de nome de camada de outro mod. | Evitar: perguntar o estado por uma API, não pelo nome. | [O01 §9](O01-entrada-gestor.md) | mods |
| O1-C11 | API pública com tipos próprios. | **Aproveitar a lógica** (SO7). | [O01 §9](O01-entrada-gestor.md) | mods |
| O1-C12 | 65 opções repetidas por personalidade. | Evitar, conforme perguntas §7. | [O01 §9](O01-entrada-gestor.md) | geral |
| O2-C1 | Dados compactos de agente e esquadrão, com id reaproveitado. | **Aproveitar a lógica** com código próprio. | [O02 §9](O02-agentes-objetivos.md) | geral |
| O2-C2 | Plano de longo prazo por esquadrão, sem olhar o jogador (a convergência do O03 é à parte). | **Aproveitar a lógica**: base das quests do Cortex (`simulacao-quests-e-objetivos-raid.md`). | [O02 §9](O02-agentes-objetivos.md) | movimento |
| O2-C3 | Tempo de saque que não conta durante combate. | **Aproveitar a lógica**. | [O02 §9](O02-agentes-objetivos.md) | inventário |
| O2-C4 | Memória de falha por bot e por esquadrão. | **Aproveitar a lógica**: alvo ruim sai sozinho do plano. | [O02 §9](O02-agentes-objetivos.md) | geral |
| O2-C5 | Detecção de ilha de malha. | **Aproveitar a lógica** no destravamento (S8-C2). | [O02 §9](O02-agentes-objetivos.md) | movimento |
| O2-C6 | Saída sozinha do ferido, olhando a tendência de vida. | **Aproveitar a lógica**. | [O02 §9](O02-agentes-objetivos.md) | geral |
| O2-C7 | Limite de saque por membro, somado no esquadrão. | **Aproveitar a lógica**. | [O02 §9](O02-agentes-objetivos.md) | inventário |
| O2-C8 | Personalidade em poucos tipos, sorteada uma vez. | **Aproveitar a lógica**, com um eixo só (S14a-C2). | [O02 §9](O02-agentes-objetivos.md) | geral |
| O2-C9 | O ORBIT exige o SAIN para carregar. | Decidir: com o Cortex, o ORBIT sai, ou precisa de uma adaptação. | [O02 §9](O02-agentes-objetivos.md) | mods |
| O2-C10 | Esquadrão de muitos campos soltos. | Agrupar por assunto no Cortex. | [O02 §9](O02-agentes-objetivos.md) | geral |
| O3-C1 | Grade de células e direção por soma de forças. | **Aproveitar a lógica** como base do movimento de longo alcance. | [O03 §11](O03-pontos-de-interesse.md) | movimento |
| O3-C2 | Repulsão por ocupação, aplicada só depois de escolher. | **Aproveitar a lógica**. | [O03 §11](O03-pontos-de-interesse.md) | geral |
| O3-C3 | Filtros copiados em três lugares divergiram. | Um filtro único, com lista explícita do que relaxar. | [O03 §11](O03-pontos-de-interesse.md) | defeito |
| O3-C4 | Alcance guardado: "sim" para todos, "não" por esquadrão. | **Aproveitar a lógica**, com cálculo na fila, fora do sorteio. | [O03 §11](O03-pontos-de-interesse.md) | geral |
| O3-C5 | Patches em método virtual não veem o convidado do FIKA. | Regra: escutar morte e item num ponto comum a todos. | [O03 §11](O03-pontos-de-interesse.md) | Fika |
| O3-C6 | Airdrop nunca virou ponto. | Implementar no Cortex. | [O03 §11](O03-pontos-de-interesse.md) | defeito |
| O3-C7 | Reserve sem extração de bot. | Definir como bot sai do Reserve, e dar vida às rotas de extração ([perguntas §10](../perguntas-para-depois.md)). | [O03 §11](O03-pontos-de-interesse.md) | geral |
| O3-C8 | Convergência puxa para humanos, com lista fixa. | Fica fora do núcleo do Cortex: quem precisa disso (DynamicSpawn) usa a API ([perguntas §9](../perguntas-para-depois.md)). | [O03 §11](O03-pontos-de-interesse.md) | mods |
| O3-C9 | Parecer humano: não notar loot, errar de célula, andar por andar. | **Aproveitar a lógica**. | [O03 §11](O03-pontos-de-interesse.md) | inventário |
| O3-C10 | Porta trancada: abrir o corte da malha e destrancar na chegada. | **Aproveitar a lógica**, conferindo o efeito no FIKA. Bot abre sem chave por chance, só com motivo de saque ([perguntas §11](../perguntas-para-depois.md)). | [O03 §11](O03-pontos-de-interesse.md) | Fika, inventário, movimento |
| O3-C11 | Corte da malha em minas, zonas de sniper e portas. | **Aproveitar a lógica**. | [O03 §11](O03-pontos-de-interesse.md) | movimento |
| O3-C12 | Trabalho pesado concentrado no início da raid. | Medir antes de escolher, e distribuir ou guardar por mapa. | [O03 §11](O03-pontos-de-interesse.md) | desempenho |
| O4-C1 | Movimento pelo caminho de controle humano, com quinas e mola. | **Aproveitar a lógica**, mantendo a âncora do motor original. | [O04 §10](O04-movimento-portas.md) | movimento |
| O4-C2 | Receita de porta: preparar, parar, esperar, não repetir. | **Aproveitar a lógica**. É a lista de armadilhas do jogo. | [O04 §10](O04-movimento-portas.md) | inventário, movimento |
| O4-C3 | Colisão de porta conforme o estado. | **Aproveitar a lógica**. | [O04 §10](O04-movimento-portas.md) | movimento |
| O4-C4 | Destrancar e gravar estado fora do caminho do FIKA. | Toda mudança de porta passa pelo caminho sincronizado. Testar em coop. | [O04 §10](O04-movimento-portas.md) | Fika, movimento |
| O4-C5 | Bot preso em dois níveis, com teleporte só sem testemunha. | **Aproveitar a detecção** em S8-C2. A saída é o bot resolver sozinho, não teleportar. | [O04 §10](O04-movimento-portas.md) | movimento |
| O4-C6 | Trabalho caro com espera crescente, nunca por frame. | Regra de desempenho do Cortex. | [O04 §10](O04-movimento-portas.md) | desempenho, defeito |
| O4-C7 | Estado estático sem limpeza entre raids. | Todo estado da raid nasce e morre com ela. | [O04 §10](O04-movimento-portas.md) | defeito |
| O4-C8 | Regras de corrida: fora de prédio, sem alvo, caminho reto. | **Aproveitar a lógica**. | [O04 §10](O04-movimento-portas.md) | movimento |
| O4-C9 | Olhar à frente no caminho. | **Aproveitar a lógica**. | [O04 §10](O04-movimento-portas.md) | movimento |
| O4-C10 | Medidor interno leve e diagnóstico que não custa quando desligado. | Ter desde o início no Cortex. | [O04 §10](O04-movimento-portas.md) | desempenho |
| O4-C11 | Bot entra em sala trancada sem chave, por teleporte ou pelo sorteio de porta. | Porta trancada é barreira real no Cortex: abre por chance, só com motivo de saque, e nunca é atravessada ([perguntas §11](../perguntas-para-depois.md)). | [O04 §10](O04-movimento-portas.md) | inventário, defeito, movimento |
| O5-C1 | Laço do esquadrão com ordem clara de urgência. | **Aproveitar a lógica**. | [O05 §9](O05-estrategia-extracao.md) | geral |
| O5-C2 | Alvo por membro em volta do alvo do grupo. | **Aproveitar a lógica**. | [O05 §9](O05-estrategia-extracao.md) | geral |
| O5-C3 | Socorro: colegas vão até quem entrou em combate. | **Aproveitar a lógica**, com combate e deslocamento no mesmo mod. | [O05 §9](O05-estrategia-extracao.md) | geral |
| O5-C4 | Sete vigias contra bot parado. | Uma regra de progresso real, com lista de saídas. | [O05 §9](O05-estrategia-extracao.md) | geral |
| O5-C5 | Vigia pelas linhas de visão mais longas. | **Aproveitar a lógica**. Serve de exemplo para a prova de Jobs. | [O05 §9](O05-estrategia-extracao.md) | geral |
| O5-C6 | Quatro motivos para extrair, com vida testada em duas janelas. | **Aproveitar a lógica**. | [O05 §9](O05-estrategia-extracao.md) | geral |
| O5-C7 | Saída forçada fora da zona. | Não usar. Bot sai pela zona, ou continua jogando. | [O05 §9](O05-estrategia-extracao.md) | geral |
| O5-C8 | Bot removido por outro sistema fica na lista. | Escutar toda saída do bot e limpar num ponto só. | [O05 §9](O05-estrategia-extracao.md) | defeito |
| O5-C12 | Componente de mod fica no objeto do jogador quando ele volta ao pool. | Todo componente do Cortex é removido ao voltar ao pool (Q1-C4). | [O05 §9](O05-estrategia-extracao.md) | defeito |
| O5-C9 | Nenhuma lógica de alavanca para saída. | Plano com pré-requisito (perguntas §10). | [O05 §9](O05-estrategia-extracao.md) | geral |
| O5-C10 | Bot leva o V-Ex e o jogador perde a saída. | Manter, com as regras do jogador: pagar e esperar 60 s no raio de ação ([perguntas §12](../perguntas-para-depois.md)). | [O05 §9](O05-estrategia-extracao.md) | geral |
| O5-C11 | Reserve: rondar até o fim da raid. | Definir saída real por mapa (O3-C7). | [O05 §9](O05-estrategia-extracao.md) | geral |
| O6-C1 | Sessão com tempos humanos e equipamento por último. | **Aproveitar a lógica**. | [O06 §9](O06-saque.md) | inventário |
| O6-C2 | Valor por espaço, com limite por personalidade e itens que sempre entram. | **Aproveitar a lógica**. | [O06 §9](O06-saque.md) | geral |
| O6-C3 | Munição da arma que o bot terá no fim da sessão. | **Aproveitar a lógica**. | [O06 §9](O06-saque.md) | inventário |
| O6-C4 | Cancelar na hora ao entrar em combate. | **Aproveitar a lógica**. | [O06 §9](O06-saque.md) | geral |
| O6-C5 | Interrupção de combate descarta o ponto para sempre. | Distinguir interrompido de quebrado. Interrompido volta. | [O06 §9](O06-saque.md) | defeito |
| O6-C6 | Preço pelo servidor quando a tabela do jogo não existe. | **Aproveitar a lógica**: o Cortex precisa rodar em headless. | [O06 §9](O06-saque.md) | geral |
| O6-C7 | Descartar ponto só para quem recusaria. | **Aproveitar a lógica**. | [O06 §9](O06-saque.md) | defeito |
| O6-C8 | Cancelar a saída se o morto levava o motivo, e buscar o corpo. | **Aproveitar a lógica**. | [O06 §9](O06-saque.md) | defeito |
| O6-C9 | Três vigias de saque, com um comentário errado. | Entra na regra única de progresso (O5-C4). | [O06 §9](O06-saque.md) | inventário |
| O6-C10 | Saque embutido, fases do ORBIT e fichas do LootingBots. | Levar para o fechamento (perguntas §9). | [O06 §9](O06-saque.md) | inventário |
| O6-C11 | Bot repete alvo impossível sem limite. | Limite de tentativas, com memória respeitada por todo sorteio ([perguntas §13](../perguntas-para-depois.md)). | [O06 §9](O06-saque.md) | defeito |
| O7-C1 | Margem mínima de 10% para trocar. | **Aproveitar a lógica**. | [O07 §9](O07-troca-equipamento.md) | inventário |
| O7-C2 | Nota de arma com munição carregada, tijolo e peso por mapa. | **Aproveitar a lógica**. | [O07 §9](O07-troca-equipamento.md) | inventário |
| O7-C3 | Proteção contra piora por penetração. | **Aproveitar a lógica**. | [O07 §9](O07-troca-equipamento.md) | geral |
| O7-C4 | Troca atômica, sem slot vazio no meio. | **Aproveitar a lógica**. | [O07 §9](O07-troca-equipamento.md) | inventário |
| O7-C5 | Transação com tempo-limite e espera entre operações. | **Aproveitar a lógica**. | [O07 §9](O07-troca-equipamento.md) | geral |
| O7-C6 | Trocar antes de transferir, em colete e mochila. | Adotar. Elimina o rollback. | [O07 §9](O07-troca-equipamento.md) | inventário |
| O7-C7 | Trabalho longo sem avisar o vigia, e limpeza pulada no cancelamento. | Progresso real avisa o vigia, e a limpeza sempre roda. | [O07 §9](O07-troca-equipamento.md) | geral |
| O7-C8 | Plate carrier avaliado errado. | Somar as placas, em armadura e colete. | [O07 §9](O07-troca-equipamento.md) | inventário |
| O7-C9 | Cinco trocadores copiados. | Um motor de troca, com regras por tipo. | [O07 §9](O07-troca-equipamento.md) | inventário, defeito |
| O7-C10 | Forçar sacar a arma nova depois da troca. | **Aproveitar a lógica**. | [O07 §9](O07-troca-equipamento.md) | inventário |
