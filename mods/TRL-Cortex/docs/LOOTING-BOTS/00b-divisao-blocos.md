---
title: LootingBots — Proposta de divisão em blocos
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovada pelo usuário (2026-11-04)
---

# LootingBots — Proposta de divisão em blocos

> Fonte: `mods/SPT-LootingBots/original`, versão 1.7.0. Inventário: [`00-inventario.md`](00-inventario.md) (39 arquivos, 6573 linhas, 49 tipos, 19 ocorrências de patch, 34 opções de configuração).

Executor: Claude, formato **profundo**: desmontagem completa, cada membro descrito, prova `arquivo:linha` e a mesma bateria de checagem do SAIN. Objetivo: entender a lógica, para o Cortex escrever código próprio.

O LootingBots **não está instalado** no modpack atual (`E:\Tarkov Red Line`). Vale como estudo, e o ORBIT faz esse papel hoje.

## Blocos

| Bloco | Tema | Arquivos | Linhas |
|---|---|---|---|
| **L01** | Entrada, configuração, camada, integração com outros mods, patches e mod de servidor | 20 | 1900 |
| **L02** | Decidir e procurar: o cérebro do saque, a busca de loot, a lógica de ir até o alvo e os caches | 9 | 1780 |
| **L03** | Mexer no inventário: avaliar item, escolher, equipar, trocar, transferir e largar | 10 | 2893 |

Os 39 arquivos estão em exatamente um bloco. Listas: [`L01`](L01-lista-arquivos.txt), [`L02`](L02-lista-arquivos.txt) e [`L03`](L03-lista-arquivos.txt).

## Perguntas por bloco

**L01**
1. Como o saque entra no cérebro do bot e quando ele cede ao combate?
2. O que outros mods conseguem pedir e ler pela interop?
3. O que o mod de servidor muda?
4. Funciona em coop no FIKA? Quem decide, host ou cliente?

**L02**
1. Como o bot acha loot, e qual o custo dessa busca?
2. Como decide o que vale a ida, e o que acontece se o caminho falhar?
3. Como evita dois bots no mesmo alvo?
4. Como responde ao cancelamento quando o combate começa?

**L03**
1. Como avalia o preço de um item, e com que fonte?
2. Como decide equipar, trocar ou largar? Compare com o `RigSwapper` do ORBIT.
3. A transferência pode falhar no meio? O que acontece com os itens?
4. Quais cuidados de inventário valem para qualquer mod (itens, slots, operações)?

## Fechamento

`90-conclusao`, `91-indice-achados` e `99-divergencias-gemini-v1`, este contra [`_gemini-v1/LOOTING-BOTS`](../_gemini-v1/LOOTING-BOTS/). Inclui o critério da decisão em aberto de saque embutido ou por mod separado (custo, controle pela interop, resposta ao cancelamento e qualidade do código de inventário), que depende também do ORBIT.
