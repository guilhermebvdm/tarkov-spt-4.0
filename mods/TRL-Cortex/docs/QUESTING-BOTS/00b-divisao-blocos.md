---
title: QuestingBots — Proposta de divisão em blocos
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovada pelo usuário (2026-11-06)
---

# QuestingBots — Proposta de divisão em blocos

> Fonte: `mods/SPTQuestingBots/original`, versão 0.11.0. Inventário: [`00-inventario.md`](00-inventario.md) (283 arquivos, 28217 linhas, 308 tipos, 141 ocorrências de patch, 45 opções de configuração).

Executor: Claude, formato **profundo**, com a mesma bateria de checagem do ORBIT. Objetivo: entender a lógica, para o Cortex escrever código próprio.

**Referência.** O `modded` é igual ao `original`, então não há delta de fork. O mod não está instalado no modpack: não há log de raid dele.

**Concorrente do ORBIT.** O QuestingBots declara incompatibilidade com o ORBIT e com o Phobos, e exige BigBrain e Waypoints. Não exige o SAIN. A comparação com o ORBIT é o ganho principal deste estudo.

**Dados.** Além do código, há cerca de 1,4 MB de JSON: quests por mapa e configuração. Entram no Q04.

## Blocos

| Bloco | Tema | Arquivos | Linhas |
|---|---|---|---|
| **Q01** | Entrada, configuração e ciclo de vida | 68 | 4116 |
| **Q02** | Cérebro, camadas e integração com outros mods | 41 | 4288 |
| **Q03** | Monitores do bot, seguidores e hive mind | 25 | 3077 |
| **Q04** | Quests: modelo, construção, atribuição e dados | 15 | 3451 |
| **Q05** | Execução do objetivo: ir, portas, alavanca, emboscada e caminho | 23 | 3512 |
| **Q06** | Mapa e ajustes de jogo | 13 | 2537 |
| **Q07** | Spawn de PMC e scav de jogador | 29 | 2920 |
| **Q08** | Servidor | 40 | 2051 |
| **Q09** | Depuração, medição e testes (formato enxuto) | 29 | 2265 |

Os 283 arquivos estão em exatamente um bloco: a divisão foi gerada por script, com listas em `Q0N-lista-arquivos.txt`.

## Perguntas por bloco

**Q01**
1. Como o mod entra no jogo, e o que exige ou recusa?
2. O que a configuração revela sobre o desenho?
3. Como limpa o estado no fim da raid?

**Q02**
1. Quais camadas registra, e com que prioridade?
2. Como conversa com SAIN e LootingBots?
3. Como faz bot dormir, e quanto economiza?

**Q03**
1. Como decide se o bot pode fazer quest agora?
2. Como o grupo se mantém junto?
3. O hive mind escala com muitos bots?

**Q04**
1. Como transforma quests reais e dados de mapa em tarefas de bot?
2. Como escolhe a próxima tarefa?
3. O custo disso cabe na proposta do Cortex?

**Q05**
1. Como executa cada tipo de passo?
2. A alavanca da D-2 tem ligação com a extração?
3. Como trata porta, chave e bot preso?
4. O que faz a ação de teleporte?

**Q06**
1. Como guarda os dados do mapa, e quanto custa?
2. O que muda no comportamento do jogo?
3. Como trata casos especiais, como a ilha do Lightkeeper?

**Q07**
1. Como cria PMC e scav de jogador?
2. O que o Cortex precisa saber antes de estudar o spawn no bloco 6a?

**Q08**
1. O que o servidor faz que o cliente não faz?
2. Quais rotas existem, e quem as usa?

**Q09**
1. O medidor de desempenho do mod serve de modelo?

## Fechamento

`90-conclusao`, `91-indice-achados` e `99-divergencias-gemini-v1`, este contra [`_gemini-v1/QUESTING-BOTS`](../_gemini-v1/QUESTING-BOTS/). Inclui a comparação com o ORBIT e as linhas da matriz.
