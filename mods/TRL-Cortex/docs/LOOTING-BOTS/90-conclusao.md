---
title: LootingBots — Conclusão
mod: LootingBots 1.7.0
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-04)
executor: Claude
---

# LootingBots — Conclusão

> Fecha a análise do LootingBots: 39 arquivos, 6573 linhas, em três blocos aprovados ([L01](L01-entrada-integracao.md), [L02](L02-decidir-procurar.md) e [L03](L03-inventario.md)). Provas nos blocos e no [índice de achados](91-indice-achados.md). As linhas de comportamento foram para a [matriz de paridade](../matriz-de-paridade.md).

## Veredito

É um mod bem construído, com disciplina de desempenho e de limpeza acima da média. Vale como **referência de lógica**, principalmente em inventário. O mod não está instalado no modpack atual.

**Saque dentro do Cortex ou em mod separado:** decidido em 2026-11-05: fica dentro do Cortex ([ORBIT 90](../ORBIT/90-conclusao.md)). Na data desta conclusão, a pergunta dependia do ORBIT. Os critérios (custo, controle, cancelamento e qualidade do inventário) já têm a parte do LootingBots:

| Critério | LootingBots |
|---|---|
| Custo | Bem limitado por fichas e por recuo; sobram picos na ordenação e nos caminhos síncronos |
| Controle pelo Cortex | 5 comandos, suficientes para ligar, desligar e consultar |
| Resposta ao cancelamento | Imediata, exceto nas esperas sem saída do inventário |
| Qualidade do inventário | Boa: troca antes de transferir e reconhece plate carrier |

Em qualquer caminho, o Cortex escreve código próprio (decisão do usuário, 2026-11-04).

## O que levar para o Cortex

### Aproveitar a lógica, com código próprio

| Ideia | Bloco |
|---|---|
| Saque como tarefa de baixa prioridade, que cede ao combate sem teste | L01 |
| Fichas de varredura e recuo em região vazia | L02 |
| Reserva de alvo, agora no nível do grupo | L02 |
| Prioridade para quem o bot matou e airdrop | L02 |
| Cancelamento por token e limpeza que sempre roda | L02 |
| Trocar antes de transferir | L03 |
| Reconhecer plate carrier por slot de placa e testar bloqueio de slot | L03 |
| Decisão de equipamento por armadura, tamanho e valor | L03 |
| Tempo de jogador simulado, ajustável por personalidade | L03 |

### Refazer de outro jeito

| O que no LootingBots | Como no Cortex | Bloco |
|---|---|---|
| Varredura por bot, com o bot parado | Índice de loot por região, em segundo plano, sem parar o bot | L02 |
| Conhece loot através da parede | O bot só vai ao que viu, ouviu ou conhece | L02 |
| Alvo sem rota ignorado para sempre | Esquecer depois de um tempo | L02 |
| Esperas sem limite | Toda espera tem limite e token, com vigia | L03 |
| Sucesso mesmo sem pegar nada | Devolver o resultado real | L03 |
| Preço só do manual do jogo | Fonte de preço que funcione em headless | L03 |
| Mudanças globais (troca de arma, limite de descarte) | Só nos bots do Cortex, e estudar o limite de descarte | L01 |

## Obrigações do Cortex decorrentes

| # | Obrigação | Origem |
|---|---|---|
| LO1 | Em troca de equipamento, trocar primeiro e transferir depois. | L3-C1 |
| LO2 | Nenhuma espera de inventário sem limite e token. | L3-C3 |
| LO3 | Simular logo antes de executar, nunca antes de uma espera. | L03 §8 |
| LO4 | Nada de alocação no caminho quente. | L2-C8 |
| LO5 | Unidade explícita em campos de distância. | L2-C8 |
| LO6 | Testar a assinatura dos comandos de interop. | L1-C5 |

## Vale fora do Cortex

- **ORBIT:** trocar antes de transferir resolve melhor o problema do colete do que o rollback atual.
- **Qualquer mod de inventário:** a lista de cuidados do [L03 §8](L03-inventario.md).
- **Limite de descarte:** o mod de servidor o desliga para o jogo todo. Vale estudar o efeito no bloco do SPT.

## Pendências levadas adiante

1. ~~Decidir saque embutido ou separado, depois do ORBIT.~~ Decidido: embutido (2026-11-05).
2. Comparar o inventário do ORBIT com este, no bloco do ORBIT.
3. Cinto nos bots: o `GetEquipAction` já trata braçadeira, mas sem tratamento próprio para cinto (perguntas §8).
