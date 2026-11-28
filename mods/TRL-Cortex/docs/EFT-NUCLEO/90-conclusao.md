---
title: EFT núcleo — Conclusão da reanálise (N01–N17)
date: 2026-11-01
authors: [Saraiva, Claude]
status: rascunho do revisor (aguarda ok do usuário)
---

# EFT núcleo — Conclusão da reanálise

> Fecha o item 2 do [procedimento](../procedimento-reanalise-mods.md). Tudo aqui vem dos blocos N01–N16 e do [índice de achados](91-indice-achados.md) (IDs `I-`, `D-`, `B-`, `P-`, `T-`, `R-`, `X-`, `Z-`). Nenhum item vira backlog antes do fim da reanálise dos demais mods. **Atualização 2026-11-01:** as medições do BotMeter mudaram o contexto do projeto (ver §6); a conclusão técnica abaixo continua valendo.

## 1. Em linguagem simples

O cérebro vanilla do bot é uma pilha de **camadas** com prioridade: a camada de maior prioridade que "quer agir" (`ShallUseNow`) escolhe uma **decisão** (`BotLogicDecision`: atirar, correr à cobertura, curar…), e um **nó** executa essa decisão. Há 50 cérebros (um por tipo de bot) e 113 camadas distintas (tabela [00a](00a-tabela-cerebros-camadas.md)). PMC e Scav usam as mesmas camadas com prioridades diferentes; bosses, seitas, eventos e zumbis têm camadas próprias que usam as **mesmas decisões** (N13–N16).

O jogo entrega quase tudo que uma IA tática precisa **pronto como subsistema** (visão, audição, cobertura, caminhos, mira, grupo, cura, granada). O que falta é **coordenação**: o PMC solo usa a lógica do Scav, o grupo quase não se combina, a procura é "andar até o último ponto", a escolha de alvo é "o mais perto" (T-10, T-09, T-20). Foi aí que o SAIN e o ORBIT entraram.

## 2. O que o Cortex herda do jogo sem refazer

| Peça | Estado no vanilla | Veredito |
|---|---|---|
| Pilha de camadas, decisões e nós (agente, estratégia, `BaseBrain`) | Estável e simples; a decisão é reavaliada todo frame (D-01). | **Usar.** O Cortex entra como camada hospedeira via BigBrain (T-14: abaixo de `AvoidDanger` 80). |
| `BotsGroup` (inimigos, pontos de busca e tática compartilhados) | Já existe como fonte de dados de grupo (T-02). | **Usar** como base; acrescentar o que falta. |
| Medidor de visibilidade e reações de primeiro contato | Bom modelo (R-03). | **Manter.** |
| Mira (reação, giro, assentar, erros de propósito) | Razoável (R-04); modelo antigo `GClass530` incompleto (R-05). | **Manter**, com o cuidado de `BotPersonalStats` (R-12). |
| Pontos de cobertura com parede, altura, vizinhos (`GroupPoint`) | Dados bons (T-18); a **busca** é cara e aloca (D-10); cada bot copia todos os pontos (I-06). | **Reusar os dados, trocar a busca** (mural compartilhado + cache). |
| Ações de apoio: granada em cômodo (T-05), pedidos de grupo (T-06), deitar e zigue-zague (T-17), `teleportToCover`/`crawl` do Zryachiy (Z-07), `moveStealthy` e `plantMine` do Partisan (Z-03) | Existem e estão subutilizadas. | **Aproveitar** como decisões prontas. |

## 3. Onde está o custo (alvos de otimização do Cortex)

Ordem de peso, com a ressalva de que o BotMeter (2026-10/11) mediu **a IA inteira em 1 a 2,5% do frame** e mostrou que o custo do SAIN está **fora** dos métodos medidos: estes itens são candidatos, não garantias.
1. **Visão por parte do corpo** (D-07) e **audição sem paredes** (D-08): maior custo de percepção.
2. **Grude no NavMesh por bot andando, por frame** (D-04): maior custo fixo de movimento.
3. **Pathfinding síncrono** com plano B em cascata (D-05, D-13).
4. **Busca de cobertura** com alocação por chamada (D-10) e **agendador de visão sem LOD** (D-06). O único LOD do jogo é o sono binário (T-07).
5. **Alocações recorrentes** (D-01, D-12, D-18) que alimentam o GC (no BotMeter: 115 KB/frame mesmo sem SAIN).

## 4. O que o Cortex deve cortar ou corrigir

- **Vazamentos de bot morto** (I-01 a I-07, I-12): corrigir só cancelando assinaturas **depois de `OnDead`**, para não quebrar placar, dogtag e quests (I-02). **A lista estática `GClass628.List_0` (I-17) é um ganho independente do Cortex** e foi confirmada pelo BotMeter: cresce a cada raid, também sem SAIN.
- **Código morto e de desenvolvimento** que roda no jogo final (D-02, D-16, Z-08, Z-09): cortar por patch seguro.
- **Defeitos vanilla** com efeito tático (B-03, B-16, B-17, T-12): decidir caso a caso se o Cortex substitui a camada ou só conserta.
- **Armadilha P5 do BigBrain** (X-01): o `Data` da decisão anterior é convertido à força e pode lançar exceção; confirmar em jogo antes de depender de decisões vanilla encadeadas.
- **Sorteio de corrida a cada caminho** (T-01): o vanilla sobrescreve a corrida definida por qualquer mod; o Cortex precisa assumir esse sorteio.

## 5. Compatibilidade e pontos de interceptação

- Pontos usados pelos mods: `PreActivate` (SAIN), `method_10` (SAIN, UNTAR, Waypoints), `method_11` (SAIN), `UpdateManual` (ICM) (X-04). SAIN e ORBIT pulam o mover vanilla (X-07); o SAIN faz visão própria e ainda chama a vanilla (X-06).
- `FindPoint` é roteado pela camada ativa (X-02); com a hospedeira do Cortex ativa, granada, artilharia, BTR e caminho caem no fallback.
- **Bosses, eventos e zumbis ficam no vanilla.** O Cortex não pode capturar cérebros por `ShortName` sem excluir os de evento (o cérebro dos infectados, `GClass324`, tem `ShortName` calculado em runtime; o seguidor do Boar, `GClass331`, tem `None`; Z-11). Nenhum mod conhecido patcha as camadas de boss (Z-01).
- Fika: transações de inventário de bot e sincronização de abates passam pela rede (X-09). Medição de rede (BotMeter 0.1.4, 1 convidado): 0,6% do frame no host.

## 6. O que mudou desde o início da reanálise (leitura obrigatória)

- **Meta do Cortex (decisão do usuário, 2026-10-31):** IA com táticas melhores que o SAIN original e otimizada.
- **Fato novo (2026-11-01):** o SAIN do fork com a **config padrão** se comporta como o original; a passividade vinha da config personalizada. Portanto o motivo "substituir o SAIN por perda de comportamento" caiu. Decisão do usuário (2026-11-01): **seguir com a reanálise completa e criar o mod de IA**.
- **Custo do SAIN medido:** 8 a 10 FPS a menos com o mesmo número de bots acordados (16 a 23%), ~0,4 ms por bot acordado; o custo extra não está nos métodos medidos (protocolo, seções 12 e 13). Isto é o orçamento a bater.

## 7. Pendências que continuam abertas

- Peso por bot da lista estática (I-17), ainda a medir; efeito em jogo de B-14, B-17 e B-18; confirmar P5 (X-01) em jogo.
- Itens de fechamento já feitos: tabela `00a` corrigida (B-12, 411 ocorrências), índice até N17 e rodada de checagem (§8).
- Lacuna do procedimento: não há `99-divergencias-gemini-v1.md` para o EFT, porque o Gemini v1 não analisou o núcleo do EFT (só os mods); as divergências do EFT contra os docs de design estão nos blocos (§5 de cada um).
- Formato enxuto: N13–N16 foram escritos no formato enxuto (descrição por tipo, membros só com declaração), por decisão de poupar cota; cobertura mecânica 100%, citações conferidas (`checar_citacoes.py`: 0 divergências em 2210 citações).

## 8. Rodada de checagem de N01–N17 (2026-11-01)

Feita a pedido do usuário, antes de abrir o próximo mod. Resultado:

| Passo | O que foi feito | Resultado |
|---|---|---|
| A. Escopo | Conferência dos 406 arquivos do escopo contra os inventários de todos os blocos. | **16 classes-mãe (2914 linhas) estavam sem bloco** (grupo C0). Fechadas no [N17](N17-classes-mae-bosses.md). Nenhum outro arquivo do escopo ficou de fora. |
| B. Citações com arquivo completo | `checar_citacoes.py` em N01–N17. | N09 (34) e N10 (20) acusaram divergência. **12 eram erros reais**, já corrigidos: linhas deslocadas em `GClass348/349/350/339/340/362/331`, `GClass159/41/203/205`, e **duas afirmações erradas do N09**: `GClass361`/`GClass362` não chamam `CacheAllInRadius` (só `GClass316` e a camada `GClass130`) e `GClass315` não chama `BotsMinotaurLabirint.Init` (só `GClass318` e `GClass364`). O resto é desvio de uma linha ou falso positivo do formato de tabela. |
| C. Referências curtas | Novo `scripts/checar_citacoes_curtas.py` (lê `:374-377` resolvendo o arquivo pela seção). | ~1500 referências curtas nos blocos profundos: **0 apontam para além do fim do arquivo**. O teste de identificador dá ~300 sinais fracos, em maioria ruído (o identificador é o método que contém a linha); não foi triado um a um. |
| D. Verificação independente | 11 afirmações de maior peso relidas no código sem usar o texto dos blocos. | Nenhuma desmentida; **três ganharam nuance** (I-06, D-04, T-01) (ver [índice §10](91-indice-achados.md)). A mais relevante: o custo medido do `mover` é pequeno (0,02 a 0,07 ms/frame), então D-04 é estrutural e não o maior custo; o tick de decisão (`brain`) e a visão (`vision`) dominam o custo médio. |
| Erro meu | Eu havia escrito que o cérebro dos infectados tem `ShortName` `None`. | Corrigido em N14, N16, índice e conclusão (o `None` real é do `GClass331`, seguidor do Boar). |

**Limites da rodada:** a checagem prova que as linhas existem e que as afirmações verificadas são verdadeiras; não prova que os blocos profundos não deixaram nada de fora na leitura (isso só aparece quando o Cortex tentar usar a peça). Dos 11 itens verificados em D, 10 foram confirmados e 1 não era verificável pela faixa citada (D-01).

## 9. Rodadas de revisão 3 a 6 (2026-11-01): até passar sem achar nada

Regra do usuário: repetir a revisão enquanto ela encontrar algo. Resultado por rodada:

| Rodada | O que achou | O que foi feito |
|---|---|---|
| 3 | (a) `Coberto em` vazio em 359 dos 406 arquivos do inventário mestre e nos inventários de N13–N17; (b) **N09 e N10, de origem Gemini, com afirmações inventadas**: o N09 descrevia métodos e chamadas que não existem (`GClass361`/`362` chamando `CacheAllInRadius`, `Class236` "devolvendo `HaveSeenPersonal`", `MarkAsCanBeFreeKilled` em cérebros que não o chamam, prioridade 80 que é 61); o N10 trazia o nome da decisão errado em **22 de 91 títulos** e inicializações inexistentes (`Awake` da `BotNodeAbstractClass`, `Float_0` do `GClass298`); (c) I-03 citava eventos errados em `GClass341`/`GClass344`; D-19 e P-06 com contagens imprecisas. | Inventários marcados (406 arquivos, 500 tipos); **N09 e N10 reescritos do zero sobre o código** (formato enxuto, cada frase lida; a tabela decisão→nó do N10 é gerada da fábrica e conferida 93/93); versões antigas guardadas como `*.v1-gemini-descartado.md`; índice corrigido (I-03, I-04, I-05, D-14, D-19, P-06, T-21, B-12/14). Novos checadores: `checar_identificadores.py` e `rodada_checagem.py` (com linha de base de 96 falsos positivos já lidos). |
| 4 | Uma imprecisão minha no N13 (a `GClass161` "repete" a `GClass162`; na verdade usa as mesmas decisões, exceto `goToCoverPoint`). Conferidos também, sem erro: 81 prioridades e 79 listas de cérebros de N13–N16 contra a `00a`, 88 decisões citadas contra o código, e os achados B-15, B-16, B-17, D-22, R-11 (B-17: `DecisionQueue.Dequeue` não tem chamador, il-index). | Frase corrigida. |
| 5 | Defeito do meu gerador: 11 nós do N10 com "herda de `?`" (construtor primário `class X(BotOwner bot) : Base(bot)`). | Gerador corrigido e N10 regenerado. |
| 6 | **Nada.** Bateria mecânica sem ocorrência nova, varredura de artefatos sem achado real, 12 afirmações sorteadas (índice, N09, N10, N12, N13, N15) corretas. | — |
| 7 | **Nada** (pedida pelo usuário para confirmar, N01–N16 completo). Bateria mecânica sem ocorrência nova; **43 afirmações sorteadas, duas por bloco de N01 a N16** (incluindo referências curtas resolvidas pelo arquivo da seção), todas conferidas no código. Quatro caíram no arquivo errado por limite do sorteador e foram conferidas no arquivo certo (`BotMemoryClass.cs:966`, `GClass575.cs:197`, `BotDoorOpener.cs:791`, `GClass236.cs:345`, `GClass117.cs:106`/`:259`). | — |

**Limite:** a checagem prova existência de linhas e identificadores, coerência com a fábrica de nós e com a tabela `00a`, e a veracidade das afirmações sorteadas e das de maior peso. Não prova que nenhum bloco deixou de mencionar algo do código.
