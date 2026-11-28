---
title: ORBIT — Conclusão
mod: ORBIT 1.2.1 (original) + forks 1.2.2 e 1.2.3
date: 2026-11-05
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-05)
executor: Claude
---

# ORBIT — Conclusão

> Fecha a análise do ORBIT: 77 arquivos, 18334 linhas, em sete blocos aprovados: [O01](O01-entrada-gestor.md), [O02](O02-agentes-objetivos.md), [O03](O03-pontos-de-interesse.md), [O04](O04-movimento-portas.md), [O05](O05-estrategia-extracao.md), [O06](O06-saque.md) e [O07](O07-troca-equipamento.md). Provas nos blocos e em [`91-indice-achados.md`](91-indice-achados.md).

## Veredito

É o mod mais parecido com o que o Cortex quer ser. Um gestor central comanda todos os bots, o esquadrão tem plano de longo prazo, e o movimento segue o caminho de controle de um humano. Como **referência de lógica**, é o material mais valioso analisado até aqui, para tudo que acontece fora de combate.

O problema está nas emendas. O ORBIT depende do SAIN para carregar e para combater, escuta o jogo por pontos que o FIKA contorna, e acumula vigias que remendam casos soltos. Vários comentários do código registram bugs reais: isso ajuda muito a estudar, e mostra quanto de remendo ele carrega.

**Quem comanda o quê:** o ORBIT comanda a paz, e o SAIN comanda a luta. Essa divisão é a origem de boa parte dos defeitos, e é exatamente o que a unificação no Cortex elimina.

## O saque fica dentro do Cortex?

**Sim: decisão do usuário, 2026-11-05** ([perguntas §9](../perguntas-para-depois.md)). Os critérios combinados na conclusão do LootingBots:

| Critério | ORBIT | LootingBots | Dentro do Cortex |
|---|---|---|---|
| Custo | Sessão leve | Limitado por fichas e recuo | Fichas e índice de loot, com orçamento único |
| Controle pelo Cortex | Ligado ao plano | 5 comandos, por fora | Total: o saque é parte do plano |
| Resposta ao cancelamento | Imediata, mas descarta o ponto | Imediata, exceto esperas do inventário | Imediata, e interrompido volta |
| Qualidade do inventário | Fases e equipamento por último | Troca antes de transferir | As duas coisas juntas |

Separado, o saque repetiria a emenda que causou os defeitos do ORBIT.

## O que levar para o Cortex

### Aproveitar a lógica, com código próprio

| Ideia | Bloco |
|---|---|
| Gestor central, com pontuação com folga | O01 |
| Dados compactos de agente e esquadrão | O02 |
| Plano de longo prazo por esquadrão, sem olhar o jogador | O02 |
| Grade de células e direção por soma de forças | O03 |
| Repulsão por ocupação, aplicada só depois de escolher | O03 |
| Parecer humano: não notar loot, errar de célula, andar por andar | O03 |
| Movimento por quinas, com mola e âncora do motor original | O04 |
| Receita de porta e colisão por estado | O04 |
| Detecção de bot preso e de pedaço solto do mapa | O02, O04 |
| Ordem de urgência no laço do esquadrão | O05 |
| Alvo por membro em volta do alvo do grupo | O05 |
| Vigia pelas linhas de visão mais longas | O05 |
| Quatro motivos para extrair, e vida testada em duas janelas | O05 |
| Sessão de saque com tempos humanos e equipamento por último | O06 |
| Valor por espaço, com limite por personalidade | O06 |
| Preço pelo servidor em headless | O06 |
| Nota de arma com munição carregada e peso por mapa | O07 |
| Troca atômica, com margem mínima | O07 |

### Refazer de outro jeito

| O que no ORBIT | Como no Cortex | Bloco |
|---|---|---|
| Só percebe saída do bot pela morte | Escutar toda saída, e limpar num ponto só | O01, O05 |
| Patches que não veem o convidado do FIKA | Escutar num ponto comum a todos | O03 |
| Lista fixa de humanos | Lista viva | O01, O03 |
| Filtros copiados em três lugares | Um filtro só, com lista do que relaxar | O03 |
| Sete vigias soltas | Uma regra de progresso real | O05 |
| Interrupção descarta o ponto | Interrompido volta, quebrado é marcado | O06 |
| Alvo impossível sem limite | Limite de tentativas, com memória | O06 |
| Teleporte de resgate | Bot resolve sozinho; último recurso é outro ponto de spawn | O04 |
| Saída forçada fora da zona | Sai pela zona, ou continua jogando | O05 |
| Porta atravessada ou aberta sem motivo | Barreira real, abre por chance só para saquear | O03, O04 |
| Transferir antes de trocar, com rollback | Trocar antes de transferir | O07 |
| Plate carrier mal avaliado | Somar as placas | O07 |
| Cinco trocadores copiados | Um motor de troca | O07 |
| Depender do SAIN por nome de camada | Combate e paz no mesmo mod | O01, O02 |

## Obrigações do Cortex decorrentes

| # | Obrigação | Origem |
|---|---|---|
| OO1 | Toda saída de bot, por qualquer caminho, limpa o estado num ponto só. | O1-C3, O5-C8 |
| OO2 | Toda escuta de morte ou item cobre host, bot e convidado do FIKA. | O3-C5 |
| OO3 | Toda mudança de porta e de inventário passa pelo caminho sincronizado. | O4-C4 |
| OO4 | Um filtro único decide alvos, e todo sorteio passa por ele. | O3-C3 |
| OO5 | Interrompido e quebrado são estados diferentes. | O6-C5 |
| OO6 | Trabalho longo avisa a regra de progresso, e a limpeza roda mesmo em cancelamento. | O7-C7 |
| OO7 | Trabalho caro usa espera crescente, nunca roda por frame sem freio. | O4-C6 |
| OO8 | Todo estado da raid nasce e morre com ela. | O4-C7 |
| OO9 | O Cortex roda em headless, inclusive preço. | O6-C6 |
| OO10 | Componente do Cortex no objeto do jogador é removido ao voltar ao pool. | O5-C12 |

## Decisões do usuário nesta análise

| Assunto | Decisão | Onde |
|---|---|---|
| Saque | Dentro do Cortex | perguntas §9 |
| Unificar o resto da decisão da IA no Cortex | Em formação, com API pública | perguntas §9 |
| Convergência | Fora do núcleo: o DynamicSpawn usa a API | perguntas §9 |
| Rotas de extração e sistema de interesses | Decidir na construção | perguntas §10 |
| Bot preso | Resolve sozinho; último recurso validado vai a outro spawn | perguntas §11 |
| Porta trancada | Abre por chance, só para saquear, moderada em sala marcada | perguntas §11 |
| V-Ex | Bot usa, com as regras do jogador | perguntas §12 |
| Alvo impossível | Limite de tentativas, com memória | perguntas §13 |

## Vale fora do Cortex

- **ORBIT `modded-V2`:** defeitos anotados nos itens [001](../../../ORBIT/backlog/001-lista-jogadores-invasao-raid/), [004](../../../ORBIT/backlog/004-defeitos-coop-airdrop-reserve/) e [005](../../../ORBIT/backlog/005-limpeza-codigo-morto/). O mais útil: trocar antes de transferir e dar rollback à mochila.
- **Qualquer mod que escute `Player`:** método virtual pode não rodar para o convidado do FIKA.
- **Qualquer mod com porta:** a receita do O04 §4.

## Pendências levadas adiante

1. Custo: o ORBIT não foi medido. O início da raid é o ponto a observar.
2. O caso do `Рауль Морган`, se voltar a importar: a causa mais provável é o handler herdado pelo pool (errata em O05 §7, 2026-11-06).
3. Ver se o convidado comum entra na lista de humanos (item 001).
4. Conferir no bloco do FIKA como portas e alavancas acionadas por bot chegam aos convidados.
5. ~~Ver no bloco do QuestingBots se ele liga alavanca à extração.~~ Respondido em Q05 §4: liga a alavanca e acampa a saída, mas nenhum bot sai por ali.
