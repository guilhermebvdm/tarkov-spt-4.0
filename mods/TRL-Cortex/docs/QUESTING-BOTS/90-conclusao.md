---
title: QuestingBots — Conclusão
mod: QuestingBots 0.11.0
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude
---

# QuestingBots — Conclusão

> Fecha a análise do QuestingBots: 283 arquivos, 28217 linhas, em nove blocos aprovados: [Q01](Q01-entrada-config.md), [Q02](Q02-cerebro-integracao.md), [Q03](Q03-monitores-seguidores-hivemind.md), [Q04](Q04-quests-modelo-construcao.md), [Q05](Q05-execucao-objetivo.md), [Q06](Q06-mapa-ajustes.md), [Q07](Q07-spawn-pmc-pscav.md), [Q08](Q08-servidor.md) e [Q09](Q09-depuracao-medicao-testes.md). Provas nos blocos e em [`91-indice-achados.md`](91-indice-achados.md).

## Veredito

É o mod mais bem organizado dos analisados até aqui. Cada parte tem um lugar claro, o estado da raid é cuidado, e ele convive bem com outros mods e com o FIKA. Como **referência de arquitetura e de dados**, é o melhor do grupo.

O ponto fraco é o realismo do movimento, porque ele fica preso ao motor do jogo. E a falta de testes deixou passar defeitos de lógica simples, alguns no centro do mod, como o cálculo de rumo.

**Resumo em uma frase:** o ORBIT mostra como um bot deve se mover e pensar em grupo. O QuestingBots mostra como organizar o mod e o que dar para o bot fazer.

## QuestingBots e ORBIT lado a lado

| Tema | QuestingBots | ORBIT | Para o Cortex |
|---|---|---|---|
| Decisão | Uma decisão central por bot, com motivo | Laço do esquadrão com ordem de urgência | Os dois: central, por bot e por esquadrão |
| Objetivos | Quests em dados, com três níveis | Plano do esquadrão e pontos do mapa | Plano do esquadrão, com passos em dados |
| Escolha | Nota: perto, desejo e rumo | Grade de células e soma de forças | Avaliar os dois na construção |
| Movimento | Motor do jogo | Motor próprio | **Motor próprio, já decidido** |
| Portas | Caminho sincronizado, chave por sorteio | Receita detalhada, destrancar fora do sincronizado | Lógica própria, com as lições dos dois e o caminho sincronizado |
| Bot preso | Pula, escala, troca de objetivo | Sete vigias e teleporte | Regra única, sem teleporte |
| Saque | Abre janela para outro mod | Saque completo | Dentro do Cortex |
| Limpeza da raid | Boa | Com furos | A do QuestingBots, automática |
| Outros mods | Detecta, adapta e oferece API | Depende do SAIN | Modelo do QuestingBots |
| Coop | Pensado para o FIKA | Com furos | Modelo do QuestingBots |

## O que levar para o Cortex

### Aproveitar a lógica, com código próprio

| Ideia | Bloco |
|---|---|
| Capacidade com versão interna e versão de outro mod | Q02 |
| Arquivo de API seguro sem o mod instalado | Q02 |
| Ponto único de saída do bot | Q02 |
| Sono com o objeto inteiro desligado | Q02, Q06 |
| Decisão central, com motivo exposto | Q03 |
| Folga nas distâncias: começa num valor, para em outro | Q03 |
| Grupo que não trava por causa de um | Q03 |
| Grupo fechado, e espelho do grupo do jogo | Q03 |
| Desconfiança com teto por mapa | Q03 |
| Quest, objetivo e passo, tudo em dados | Q04 |
| Achar o mapa pelas zonas carregadas | Q04 |
| Nota com ruído e rumo pela saída mais distante | Q04 |
| Pré-requisito de alavanca, alarme e tempo | Q04, Q05 |
| Memória de falha com limite | Q04 |
| Plantar como teatro, e olhar de onde veio | Q05 |
| Chave por sorteio no container seguro | Q05 |
| Escada do caminho incompleto | Q05 |
| Detectar porta sem energia | Q06 |
| Filtro de pontos de nascimento e ponto mais distante | Q06 |
| Raio de segurança em proporção ao mapa | Q07 |
| Bot de teste com tecla | Q07 |
| Conferir a instalação ao carregar | Q08 |
| Detectar mods em conflito | Q08 |
| Etiqueta sobre o bot | Q09 |

### Refazer de outro jeito

| O que no QuestingBots | Como no Cortex | Bloco |
|---|---|---|
| Motor do jogo | Motor próprio, com o corpo do jogo | Q05 |
| Chave criada só no host | Chave que existe no convidado, com animação nos dois | Q06 |
| Perigo recortado na malha | Bot só sabe do que viu, e campo minado pode ser pisado por descuido | Q06 |
| Vaga liberada só pela morte | Liberar pelo ponto único de saída | Q06 |
| Ouvinte de som por bot | Ouvinte central, com filtro barato primeiro | Q03 |
| Escolha inteira no mesmo frame | Poucos bots por frame, com contador de vagas | Q04 |
| Laço que gira parado | Sem espera ativa | Q04 |
| Medidor de uma linha por chamada | Soma por bloco, com média e pico | Q09 |

## Obrigações do Cortex decorrentes

Somam-se às obrigações OO1 a OO10 do ORBIT.

| # | Obrigação | Origem |
|---|---|---|
| OQ1 | Lógica separada do jogo, com teste que roda sem abrir o Tarkov. | Q9-C4 |
| OQ2 | Toda decisão guarda o motivo, para tela e API. | Q3-C2 |
| OQ3 | Cache tem na chave tudo que muda a resposta. | Q4-C15, Q6-C12 |
| OQ4 | Animação de abrir e destrancar no host e no convidado. | Q6-C15 |
| OQ5 | Leitura não muda estado. | Q3-C14 |
| OQ6 | Toda espera tem saída, e nada repete a mesma busca no mesmo frame. | Q4-C16, Q7-C11 |

## Decisões do usuário nesta análise

| Assunto | Decisão | Onde |
|---|---|---|
| Motor de movimento | Motor próprio, com saída no passo 1 | perguntas §15 |
| Salto curto até a malha | Conta como teleporte, por enquanto | perguntas §11 |
| Armadilha | Bot só sabe se viu | perguntas §16 |
| Campo minado | Conhecido, mas pisado por descuido ao recuar | perguntas §16 |
| Porta sem energia | A tentativa ensina, e vira requisito | perguntas §16 |
| Animação de porta | No host e no convidado | perguntas §16 |
| Ilha do Lightkeeper | Sem quests no começo, voltar depois | perguntas §16 |
| Licença dos 751 pontos | Cortex livre: gerar do mapa e catálogo próprio pequeno | perguntas §14 |

## Decisões pendentes

| Assunto | Onde |
|---|---|
| Quanto o Cortex precisa de parte no servidor | Q8-C11 |
| Nota de quest ou grade de células | Quando definir o plano do esquadrão |

## Vale fora do Cortex

- **TRL-DynamicSpawn:** conferir o erro de distância do scav de jogador e como trata grupo, hostilidade e PMC como humano (Q07 §8).
- **Quem usar o QuestingBots:** os defeitos estão nos blocos e no índice. O mod não recebeu fork nosso.

## Pendências levadas adiante

1. Bloco 6a: as seis perguntas de spawn (Q07 §8).
2. Bloco do FIKA: chave no convidado, como a animação de porta chega a ele, e a espera de geração no host comum.
3. Conferir em jogo: se o campo minado do mapa pega bot, e se ex-colegas se atacam depois de separados.
4. Custo: nada do QuestingBots foi medido.
5. Quests ativas no perfil do headless.
