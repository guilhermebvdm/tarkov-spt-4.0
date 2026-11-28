---
title: ORBIT — Proposta de divisão em blocos
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovada pelo usuário (2026-11-04)
---

# ORBIT — Proposta de divisão em blocos

> Fonte: `mods/ORBIT/original`, versão 1.2.1. Inventário: [`00-inventario.md`](00-inventario.md) (77 arquivos, 18334 linhas, 166 tipos, 36 ocorrências de patch, 78 opções de configuração).

Executor: Claude, formato **profundo**, com a mesma bateria de checagem do SAIN. Objetivo: entender a lógica, para o Cortex escrever código próprio.

**Referência e delta.** O `original` é a 1.2.1. Os forks entram como delta anotado: `modded` (1.2.2, itens 001 e 002) e `modded-V2` (1.2.3, item 003, a versão instalada).

**O ORBIT é maior que saque.** Ele dá objetivos aos esquadrões, move os bots, faz vigia e extração, e foi construído sobre o Phobos. Boa parte disso cruza com o que o Cortex quer fazer, então o estudo vale além da decisão sobre saque.

## Blocos

| Bloco | Tema | Arquivos | Linhas |
|---|---|---|---|
| **O01** | Entrada, configuração, gestor central, cérebro e ciclo de vida | 19 | 2803 |
| **O02** | Agentes, esquadrões, objetivos e personalidade | 13 | 2073 |
| **O03** | Pontos de interesse: como o mapa vira objetivos | 10 | 3770 |
| **O04** | Movimento, portas, olhar e apoios | 12 | 2529 |
| **O05** | Estratégia do esquadrão, ida ao objetivo, vigia e extração | 4 | 2768 |
| **O06** | Saque: sessão, corpo, container e item solto | 8 | 2677 |
| **O07** | Troca de arma, colete, armadura, mochila e fone | 11 | 1714 |

Os 77 arquivos estão em exatamente um bloco. O `WaypointSystem` (2896 linhas), no O03, e o `GotoObjectiveStrategy` (1599 linhas), no O05, são os maiores. Se algum bloco ficar grande demais na leitura, divide-se em `a` e `b`, com aviso antes.

## Perguntas por bloco

**O01**
1. Como o ORBIT entra no cérebro e como convive com SAIN e BigBrain?
2. O que ele desliga ou intercepta no jogo?
3. Como limpa o estado no fim da raid?

**O02**
1. O que é um agente, um esquadrão e um objetivo?
2. Como usa a personalidade do SAIN?
3. O que acontece quando um membro morre ou sai?

**O03**
1. De onde vêm os pontos de interesse, e como são pontuados?
2. Como evita que todos vão ao mesmo lugar?
3. Qual o custo, e quando ele acontece?

**O04**
1. O movimento próprio substitui o do jogo? Em que condições?
2. Como trata portas e bot preso?
3. Quanto custa por frame?

**O05**
1. Como o esquadrão decide o próximo objetivo?
2. Como funcionam vigia e extração?
3. O que acontece se o bot sai ou é removido? (ligado ao caso do bot "vivo e desmontado")

**O06**
1. Como é uma sessão de saque, do início ao fim?
2. Como responde ao combate e ao cancelamento?
3. Como compara com o LootingBots em custo e controle?

**O07**
1. Como pontua arma e equipamento?
2. O que muda do `original` ao `modded-V2`, e o rollback faz sentido?
3. Vale trocar antes de transferir, como no LootingBots?

## Fechamento

`90-conclusao`, `91-indice-achados` e `99-divergencias-gemini-v1`, este contra [`_gemini-v1/ORBIT`](../_gemini-v1/ORBIT/). Inclui a decisão de saque embutido ou por mod separado.
