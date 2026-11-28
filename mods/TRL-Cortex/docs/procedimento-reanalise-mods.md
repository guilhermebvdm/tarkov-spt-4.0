---
title: TRL-Cortex — Procedimento de Reanálise dos Mods de Referência
date: 2026-10-27
status: 🟢 Aprovado pelo usuário em 2026-10-27
authors: [Saraiva, Claude]
---

# Procedimento de Reanálise dos Mods de Referência

## 1. Objetivo

O TRL-Cortex será um **substituto completo do SAIN**: precisa cobrir todos os comportamentos de bot que o SAIN cobre, criar comportamentos novos e ter como meta principal a **otimização** (ver [`diretrizes-de-desempenho-e-orcamento-cpu.md`](diretrizes-de-desempenho-e-orcamento-cpu.md)).

A primeira análise de engenharia reversa (feita pelo Gemini em 2026-10-26/27) documentou antes de conferir, e cada revisão encontrava coisas que a passada anterior tinha perdido. Este procedimento refaz a análise de **todos os mods de referência** com uma regra simples: **inventário primeiro, leitura depois, prova de cobertura no fim**. A ordem é lenta e cirúrgica por escolha.

**Entregável final:** [`matriz-de-paridade.md`](matriz-de-paridade.md), com uma linha por comportamento (mod de origem, comportamento, `arquivo:linha`, custo, decisão no Cortex, fase A/B/C, status).

## 2. Papéis

| Papel | Quem | Responsabilidades |
|---|---|---|
| **Dono do projeto** | Usuário (Saraiva) | Aprova o plano, valida cada bloco, decide divergências de design, repassa briefings ao Gemini e devolve as entregas dele. |
| **Maestro e revisor** | Claude | Escreve o modelo de referência, gera os inventários, escreve os briefings do Gemini, revisa as entregas, lê pessoalmente os blocos críticos e mantém a matriz de paridade. |
| **Executor do volume** | Gemini (Antigravity) | Primeira passada de leitura e documentação dos blocos atribuídos, seguindo o briefing e o formato obrigatório. |
| **Verificação mecânica** | Script de inventário | Lista arquivos, classes, patches Harmony, camadas BigBrain e configurações; checa a cobertura. Não depende da qualidade de nenhum modelo. |

## 3. Fontes de código (sempre o fonte real; nunca DLL descompilada se existir fonte)

| Mod | Fonte | Tamanho | Quem analisa |
|---|---|---|---|
| BigBrain | [`references/spt-bigbrain`](../../../references/spt-bigbrain) | 22 arquivos / ~1,9 mil linhas | **Claude** (modelo de referência) |
| Waypoints | [`references/SPT-Waypoints-1.8.2`](../../../references/SPT-Waypoints-1.8.2) | 17 arquivos / ~1,4 mil linhas | **Claude** (modelo de referência) |
| LootingBots | [`mods/SPT-LootingBots/original`](../../SPT-LootingBots/original) | 45 arquivos / ~6,6 mil linhas | Gemini → revisão Claude |
| ORBIT | [`mods/ORBIT/original`](../../ORBIT/original) | 79 arquivos / ~18 mil linhas | Gemini → revisão Claude |
| QuestingBots | [`mods/SPTQuestingBots/original`](../../SPTQuestingBots/original) (cliente + servidor) | 293 arquivos / ~28 mil linhas | Gemini → revisão Claude |
| SAIN | [`mods/SAIN/original`](../../SAIN/original) = **referência**; [`modded-multithread`](../../SAIN/modded-multithread) = delta anotado | 418 arquivos / ~61 mil linhas | Gemini nos blocos comuns; **Claude lê direto** os blocos críticos (percepção, cobertura e decisão de combate) |

### 3.0 Fontes de base (jogo, servidor, coop)

| Fonte | Tamanho | Profundidade | O que interessa |
|---|---|---|---|
| [`references/eft-decompiled`](../../../references/eft-decompiled) | 1,12 mi linhas (727 arquivos / ~165 mil tocam `BotOwner`) | **Profunda, guiada**, em 3 níveis | **(1) Núcleo lido inteiro** (~30–50 mil linhas): arquitetura do cérebro (`StandartBotBrain`, `AICoreStrategyAbstractClass`, `BaseLogicLayerSimpleAbstractClass`, cérebros por papel), ciclo de vida (`BotsController`, `BotSpawner`, `BotOwner`), percepção (`LookSensor`, `EnemyInfo`, `BotsGroup`), movimento (`BotMover`), mira/tiro, cobertura (`CoverPointMaster`), configurações de dificuldade. **(2) Guiado pelos mods:** todo alvo de patch listado nos inventários dos outros mods é leitura obrigatória. **(3) Catálogo raso** do resto da IA (nome + uma linha) para achar recursos nativos não aproveitados. |
| [`references/fika-plugin`](../../../references/fika-plugin) | 85 mil linhas | **Média, focada em restrições** (~10–15 mil linhas) | Onde a IA roda (host/headless), o que o cliente recebe (`FikaBot`, `ObservedPlayer`, `CoopGame`, `HostGameController`), **quais ações de bot são sincronizadas pela rede** (lean, porta, lanterna, postura…), `BotStateManager` (liga/desliga bots por distância — interage com o LOD do Cortex). |
| [`references/spt-source`](../../../references/spt-source) | 116 mil linhas | **Rasa a média, só bots** (~10–15 mil linhas) | Geração de bots e tipo de cérebro por PMC/Scav, `pmcConfig`/`botConfig`, valores de dificuldade lidos pelo cérebro vanilla, spawn/waves (compatibilidade com TRL-DynamicSpawn). Decide se o Cortex precisa de mod de servidor. |
| [`references/fika-headless`](../../../references/fika-headless) | 6 mil linhas | **Rasa** | O que muda num cliente sem câmera/render (visão dependente de luz ou câmera). |
| [`references/fika-server`](../../../references/fika-server) | 25 mil linhas | **Dispensável** | Só busca pontual se aparecer configuração de bot. |
| Unity do EFT (`EscapeFromTarkov_Data/Managed`) | — | **Investigação + prova de conceito** | Existem `Unity.Burst.dll`, `Unity.Collections.dll`, `Unity.Mathematics.dll`, `Unity.AI.Navigation.dll`. ⚠️ HIPÓTESE: código Burst costuma ser compilado no build do jogo, então um mod talvez só consiga usar Jobs sem Burst (ou carregar uma biblioteca Burst adicional). Define o teto de otimização do Cortex; precisa de PoC antes da spec técnica. |

### 3.0.1 Ordem geral (aprovada em 2026-10-27)

1. BigBrain
2. **EFT — núcleo do cérebro** (nível 1)
3. Waypoints
4. SAIN original 4.4.3 (com leitura do EFT sob demanda — nível 2) — **antecipado pelo usuário em 2026-11-01**
5. LootingBots → ORBIT → QuestingBots — só a superfície de interop com a IA (o que patcheiam, camadas e prioridades, API que o Cortex precisa respeitar)
6. **Fika plugin + headless**
7. **SPT server (bots)**
8. EFT — catálogo raso (nível 3)
9. **Investigação Jobs/Burst** (PoC)

Fika e SPT vêm depois do SAIN porque aí já se sabe quais ações de bot precisam ter a sincronização conferida.

**Versões conferidas contra o jogo instalado** (`E:\Tarkov Red Line\BepInEx\plugins`, 2026-10-27): BigBrain **1.4.0** e Waypoints **1.8.2**, as mesmas versões do fonte em `references/`.

**Grafos de navegação (graphify, `references/graphs/`):** EFT decompilado, BigBrain, Waypoints (`spt-waypoints`, gerado em 2026-10-27), SAIN (`mods/SAIN`, de `modded/`, gerado em 2026-10-27), LootingBots, QuestingBots, ORBIT, Fika e SPT. Consulta por CLI: `graphify query "<termo>" --graph references/graphs/<escopo>/graph.json` (~1 s nos mods, ~10 s no EFT). **O grafo aponta, a leitura prova:** nenhuma afirmação de doc vem do grafo sem conferir `arquivo:linha`. Em cada bloco, usar o grafo antes da leitura para listar chamadores externos e overrides dos métodos do bloco. O servidor MCP `graphify-eft` está ativo desde 2026-10-27 (consulta imediata). ⚠️ **No EFT, o grafo resolve só parte das chamadas** para métodos de nome repetido (`ManualUpdate`, `Update`, `method_N`): `BotOwner.UpdateManual` mostra 10 de 27 chamadas e não mostra o chamador. Para chamadores e chamados, **grafo + grep**, nunca só o grafo.

**Índice de chamadas por IL — [`scripts/il-index/`](../../../scripts/il-index/README.md)** (aprovado em 2026-10-27 após auditoria: 6+6 testes da sessão que o construiu e 7 testes independentes, todos corretos). Lê as DLLs **instaladas** e responde quem chama quem (`callers`/`callees`), sobrescritas (`overrides`), leitura e escrita de campos (`field`), `+=`/`-=` em eventos com declarações relacionadas (`events`), trecho do fonte com `arquivo:linha` (`source`, `--src`) e mapa de patches Harmony de todos os plugins com conflitos (`patches`). Uso: `bash scripts/il-index.sh <consulta>`. **É a ferramenta principal para rastrear chamadas; o grafo fica para orientação.**
- ⚠️ **O SAIN instalado é o `modded-multithread` (4.8.0)**, não o `original` (4.4.3) nem o `modded` (4.5.1). As respostas do il-index sobre o SAIN refletem o multithread (e o `sources.json` aponta para ele). A referência de paridade continua sendo o `original` (§3.1): na análise do SAIN, ler o `original` e usar o il-index sobre o DLL instalado só como guia estrutural, anotando as diferenças; se for preciso o IL exato do `original`, compilá-lo numa pasta temporária e indexar com `--asm <caminho>`.
- ⚠️ O ICM não tem `modded/` nem `.active-fork`; o `source` cai no maior `modded-V<N>`. Conferir qual fork gerou o DLL instalado antes de confiar nas linhas.

**Script de inventário:** [`scripts/inventario_mod.py`](../scripts/inventario_mod.py) — `python -I mods/TRL-Cortex/scripts/inventario_mod.py <fonte> <saida.md> --nome "<Mod>"` (usar `--sem-membros` em mods grandes se a lista de membros ficar inviável).

### 3.1 SAIN multithread

O `original` define o comportamento esperado. Cada diferença do `modded-multithread` recebe um veredito:
- ✅ **otimização melhor** (mesmo comportamento, custa menos) → técnica candidata para o Cortex;
- 🔧 **correção de comportamento** (conserta defeito do original) → o Cortex já nasce corrigido;
- ➖ **correto sem ganho relevante**;
- ⚠️ **arriscado** (ex.: API Unity — Transform, Physics, NavMesh — chamada fora da main thread, estado compartilhado sem sincronização, efeito no comportamento não medido) → evitar ou medir antes;
- ❌ **descartar** (não faz sentido ou é pior que o original: perde comportamento, custa mais, introduz defeito, premissa errada) → fica o original, com o motivo registrado.

Vereditos 🔧 e ❌ acrescentados pelo usuário em 2026-11-01; formato da seção por bloco em [`SAIN/00b-divisao-blocos.md`](SAIN/00b-divisao-blocos.md).

## 4. Estrutura de arquivos

```
docs/
├── _gemini-v1/                  # docs de engenharia reversa antigos (somente leitura; lista de afirmações a conferir)
├── procedimento-reanalise-mods.md   # este documento
├── matriz-de-paridade.md        # entregável final (cresce mod a mod)
└── <MOD>/
    ├── 00-inventario.md         # gerado por script; coluna "coberto em" preenchida no fim
    ├── NN-bloco-<slug>.md       # um por bloco (frontmatter status: rascunho-gemini | revisado | aprovado)
    ├── NN-bloco-<slug>.review.md  # parecer do Claude sobre a entrega do Gemini
    ├── 90-conclusao.md          # dependência (mods base) ou linhas da matriz (mods de comportamento)
    └── 99-divergencias-gemini-v1.md  # o que a análise antiga errou, omitiu ou inventou
```

Os **docs de design** (`arquitetura-trl-cortex`, `doutrina-tatica-cqb`, `emboscadas-e-pontos-de-interesse`, `escalonamento-grupo-e-campos-abertos`, `simulacao-quests-e-objetivos-raid`, `diretrizes-de-desempenho-e-orcamento-cpu`, `mapa-topicos-e-funcionalidades`) registram as ideias do usuário e **ficam onde estão**. São ajustados só quando a nova análise contradisser algo.

## 5. Fluxo por mod

Cada etapa diz quem faz e **quem espera quem**. 🛑 marca um ponto de espera obrigatório.

### Etapa 0 — Preparação (Claude)
1. Roda o script de inventário no fonte e grava `00-inventario.md`.
2. Divide o inventário em blocos por subsistema (~2 a 5 mil linhas cada, sem dividir uma classe ao meio).
3. 🛑 **Usuário valida a divisão em blocos** antes de qualquer leitura.

### Etapa 1 — Briefing (Claude → Usuário → Gemini)
*Só nos mods atribuídos ao Gemini.*
1. Claude escreve o briefing do bloco: lista exata de arquivos, perguntas que o bloco precisa responder, formato obrigatório (§6), caminho do arquivo de saída e o aviso "não escrever fora deste caminho".
2. Usuário cola o briefing no Gemini.
3. 🛑 **Claude espera** a entrega. Se o Gemini fizer perguntas, o usuário as traz e Claude responde; o Gemini não decide escopo sozinho.

### Etapa 2 — Leitura e documentação (Gemini ou Claude)
1. Ler **todos** os arquivos do bloco por inteiro e seguir as chamadas para fora do bloco.
2. Escrever `NN-bloco-<slug>.md` no formato do §6.
3. Preencher, no fim do doc, o checklist de cobertura do bloco.
4. O Gemini avisa o usuário quando termina; o usuário avisa o Claude.

### Etapa 3 — Revisão (Claude)
*Nos blocos feitos pelo Gemini.*
1. `git status` da **árvore inteira**: o Gemini costuma escrever fora do escopo.
2. **Cobertura mecânica:** toda linha do inventário daquele bloco aponta para uma seção do doc? Se não aponta, o bloco é devolvido.
3. **Conferência de afirmações no código:**
   - **100%** das afirmações de alto impacto: custo de CPU, prioridade de camada, gatilhos, números e limiares, patches e seus alvos;
   - **amostra** das demais (mínimo 1 em cada 5).
4. Grava `NN-bloco-<slug>.review.md` com o veredito:
   - **Aprovado** → Claude corrige pequenos erros direto no doc e muda o status para `revisado`;
   - **Devolvido** → mais de ~20% da amostra errada, cobertura incompleta ou afirmações sem citação. Claude escreve o briefing de correção e o ciclo volta para a Etapa 1.

### Etapa 4 — Validação do usuário
1. Claude entrega um **resumo em linguagem simples**: o que o bloco faz, o que importa para o Cortex e o que diverge da análise antiga. Nunca apenas "leia o arquivo X".
2. 🛑 **Ninguém começa o próximo bloco** sem o ok do usuário.
3. Com o ok, o status muda para `aprovado`.

### Etapa 5 — Fechamento do mod (Claude)
1. Confere se `00-inventario.md` está 100% coberto.
2. Escreve `90-conclusao.md`:
   - **mods de base** (BigBrain, Waypoints): usar como está, envolver ou reimplementar;
   - **mods de comportamento:** acrescenta as linhas na `matriz-de-paridade.md`.
3. Escreve `99-divergencias-gemini-v1.md` comparando com `_gemini-v1/`.
4. Escreve `91-indice-achados.md` (pedido do usuário em 2026-10-28): uma linha por conclusão/achado dos blocos, com bloco + seção, `arquivo:linha` e temas (desempenho, memória, realismo, tática, Fika, SAIN, defeito), para consulta posterior sem reler os blocos. Estado: o do EFT núcleo começou antes do fechamento ([`EFT-NUCLEO/91-indice-achados.md`](EFT-NUCLEO/91-indice-achados.md), cobre N01–N12) e cresce a cada bloco aprovado.
5. Registra o fechamento em `memory/sessions.md`.
6. 🛑 **Usuário aprova** o fechamento antes do próximo mod.

## 6. Formato obrigatório de cada bloco

Vale para o Gemini **e** para o Claude.

- **Toda afirmação tem `arquivo:linha`.** Afirmação sem citação é tratada como inexistente na revisão.
- **Cada membro é nomeado por extenso e com uma explicação curta.** Proibido resumir com intervalo ou "todos os membros" (`Float_1…Float_9`, "demais campos"): o script de cobertura procura cada nome do inventário no texto e acusa o que não está escrito, e um intervalo esconde o que cada campo faz.
- **Proibido texto-padrão.** A mesma frase repetida trocando só o nome ("Campo de estado interno `X`", "Método auxiliar…") não conta como cobertura: o `checar_cobertura.py` acusa frases repetidas 5+ vezes e recusa marcar o bloco. Descrições geradas por regra genérica em script são tratadas como não escritas (lição da Revisão 01 do N09, 2026-10-28).
- Para cada comportamento ou classe relevante, registrar:
  1. **O que faz**, em linguagem simples;
  2. **Onde está** (`arquivo:linha`);
  3. **Quando dispara e com que frequência** (por frame, timer, evento, uma vez por raid);
  4. **Custo**: alocações, raycasts, pathfinding, LINQ, coroutines, reflection;
  5. **Dependências**: quem chama e quem é chamado, inclusive fora do bloco;
  6. **Veredito para o Cortex**: copiar, melhorar, descartar ou substituir por algo novo, com justificativa curta.
- Para cada patch Harmony, registrar o **alvo exato** (classe e método do EFT), o tipo (prefix, postfix ou transpiler) e o efeito.
- Hipóteses ficam marcadas como **⚠️ HIPÓTESE** e nunca são escritas como fato.
- Números de desempenho só aparecem como estimativa explícita; medição real é etapa futura.
- O checklist de cobertura no fim do doc lista cada arquivo, classe e patch do bloco com a seção que o cobre.

## 7. Regras gerais

- **Lento e cirúrgico:** um bloco por vez, sem pular arquivo e sem resumir o que não foi lido.
- **Gemini só escreve no caminho indicado no briefing.** Qualquer arquivo fora disso é revertido na revisão.
- **Sem código no `modded/` do Cortex** durante a reanálise. A spec 001 vem só depois da matriz de paridade.
- **Medição de desempenho do SAIN no jogo** é etapa posterior, fora deste procedimento.

## 8. Andamento

| # | Mod | Executor | Inventário | Blocos | Revisão | Fechamento |
|---|---|---|---|---|---|---|
| 1 | BigBrain | Claude | 🟢 100% coberto | 🟢 01 e 02 aprovados | n/a | 🟢 [90-conclusao](BIGBRAIN/90-conclusao.md) · [99-divergencias](BIGBRAIN/99-divergencias-gemini-v1.md) |
| 2 | EFT — núcleo do cérebro | Claude (profundo) + Gemini (catálogo) | 🟢 406 arquivos / ~69 mil linhas | 🟡 [divisão aprovada](EFT-NUCLEO/00b-divisao-blocos.md) · N01 aprovado · N02 aprovado · N03 aprovado · N04a aprovado · N04b aprovado (mira e tiro + modelo antigo `GClass530` e comparativo; `BotLight` saiu do catálogo N11–N12) · N05 dividido em N05a (movimento, giro e portas; aprovado) e N05b (memória, tática e demais subsistemas; aprovado) · N06 dividido em N06a (percepção do inimigo, + `GClass474`; aprovado), N06b (cobertura; aprovado), N06c (caminhos + nota de portas; aprovado) e N06d (perigo, procura, corrida e deitar; aprovado), com vizinhos fora do escopo original (`GClass542`, `LookAllDataClass`, `BotCurrentEnemiesClass`, `LastSoundsController`, `PlaceForCheck`, `BotCurrentCoverInfoClass`, `PathControllerClass`, `GClass474`, e no N06b o motor de busca `GClass379`, `GClass380`, `GClass381`, `GClass391`, `GClass394`, `GClass368`, `CoverSearchData`, `GroupPoint`, `CustomNavigationPoint`, `GClass411`, `GClass531`) · N07 dividido em N07a (camadas de combate; aprovado), N07b (reações e grupo; aprovado) e N08 (paz, patrulha, loot e extração; aprovado) · blocos profundos concluídos · N09 aprovado (catálogo do Gemini, 3 rodadas de correção; [Revisão 03](EFT-NUCLEO/N09-cerebros.review-03.md)) · N10 aprovado (catálogo do Gemini, 1 correção + ajustes do revisor; [Revisão 02](EFT-NUCLEO/N10-nos.review-02.md)) · N11 aprovado (1ª entrega descartada; refeito sobre esqueleto gerado pelo `gerar_esqueleto.py`; [Revisão 02](EFT-NUCLEO/N11-subsistemas-combate.review-02.md)) · N12 aprovado (catálogo do Gemini corrigido pelo revisor, que o assumiu; [Revisão 01](EFT-NUCLEO/N12-subsistemas-paz-itens-grupo.review.md), [Revisão 02](EFT-NUCLEO/N12-subsistemas-paz-itens-grupo.review-02.md)) · **N13–N16 escritos pelo Claude em formato enxuto em 2026-11-01** (descrição por tipo, membros só com declaração; cobertura 100%, 2210 citações conferidas): [N13](EFT-NUCLEO/N13-bosses-goons-tagilla-killa.md), [N14](EFT-NUCLEO/N14-bosses-seguidores-partisan.md), [N15](EFT-NUCLEO/N15-bosses-zryachiy-kolontay.md), [N16](EFT-NUCLEO/N16-seitas-eventos-zumbis.md), aguardando ok do usuário · **rodadas de checagem 2026-11-01 (ver [90-conclusao §8 e §9](EFT-NUCLEO/90-conclusao.md)): N09 e N10 reescritos sobre o código; rodada 6 limpa** · **N17** (16 classes-mãe das camadas de boss que ficaram sem bloco, achadas na rodada de checagem de 2026-11-01): [N17](EFT-NUCLEO/N17-classes-mae-bosses.md) | ⚪ | 🟡 [90-conclusao](EFT-NUCLEO/90-conclusao.md) em rascunho (2026-11-01); tabela `00a` corrigida (411 ocorrências); índice cobre N01–N16 |
| 3 | Waypoints | Claude | 🟢 [15 arquivos / 1340 linhas](WAYPOINTS/00-inventario.md), 100% coberto | 🟢 [W01](WAYPOINTS/W01-malha-caminho-ativacao.md) e [W02](WAYPOINTS/W02-portas-bloqueios-depuracao.md) aprovados | n/a | 🟢 [90-conclusao](WAYPOINTS/90-conclusao.md) · [91-indice](WAYPOINTS/91-indice-achados.md) · [99-divergencias](WAYPOINTS/99-divergencias-gemini-v1.md) aprovados (2026-11-01) |
| 4 | LootingBots | Claude | 🟢 [39 arquivos / 6573 linhas](LOOTING-BOTS/00-inventario.md) | 🟡 [divisão L01–L03 aprovada](LOOTING-BOTS/00b-divisao-blocos.md) · [L01](LOOTING-BOTS/L01-entrada-integracao.md) aprovado · [L02](LOOTING-BOTS/L02-decidir-procurar.md) aprovado · [L03](LOOTING-BOTS/L03-inventario.md) aprovado | n/a | 🟢 [90](LOOTING-BOTS/90-conclusao.md), [91](LOOTING-BOTS/91-indice-achados.md) e [99](LOOTING-BOTS/99-divergencias-gemini-v1.md) aprovados |
| 5 | ORBIT | Claude | 🟢 [77 arquivos / 18334 linhas](ORBIT/00-inventario.md) | 🟢 [divisão O01–O07](ORBIT/00b-divisao-blocos.md), todos aprovados | 🟢 [divergências](ORBIT/99-divergencias-gemini-v1.md) | 🟢 [conclusão](ORBIT/90-conclusao.md) · [índice](ORBIT/91-indice-achados.md) · matriz atualizada |
| 6 | QuestingBots | Claude | 🟢 [283 arquivos / 28217 linhas](QUESTING-BOTS/00-inventario.md) | 🟢 [Q01 a Q09 aprovados](QUESTING-BOTS/00b-divisao-blocos.md) | 🟢 [conclusão](QUESTING-BOTS/90-conclusao.md), [índice](QUESTING-BOTS/91-indice-achados.md) e [divergências](QUESTING-BOTS/99-divergencias-gemini-v1.md) aprovados | 🟢 matriz |
| 6a | Bloco curto de aprendizado: TRL-DynamicSpawn, ABPS 2.0.19 (`mods/botplacementsystem-csharp-2.0.19`) e APBS 2.2.1 (`mods/progressivebotsystem-csharp`), só no que afeta os bots | Claude | 🟢 [D01](SPAWN-6A/D01-inventario-membros.md), [B01](SPAWN-6A/B01-inventario-membros.md) e [P01](SPAWN-6A/P01-inventario-membros.md) | 🟢 [D01](SPAWN-6A/D01-dynamicspawn.md), [B01](SPAWN-6A/B01-abps.md) e [P01](SPAWN-6A/P01-apbs.md) aprovados | n/a | 🟢 [conclusão](SPAWN-6A/90-conclusao.md) · matriz atualizada |
| 6b | BeltSlot 2.0.4, WTT-PackNStrap 2.0.4 e UseItemsFromAnywhere 1.3.2 (fonte descompilada em `gemini-investigacao`; `mods/BeltSlot/original` é a 1.0.1) | Claude | 🟢 [C01](CINTO-6B/C01-inventario-membros.md) | 🟢 [C01](CINTO-6B/C01-cinto.md) aprovado | n/a | 🟢 matriz atualizada |
| 7 | SAIN original 4.4.3 (+ EFT sob demanda) | Claude (Gemini dispensado) | 🟢 [413 arquivos / 61 mil linhas](SAIN/00-inventario.md) | 🟡 [divisão S01–S15 aprovada](SAIN/00b-divisao-blocos.md) (2026-11-01) · [S01](SAIN/S01-entrada-registro-interop.md) aprovado · [S02](SAIN/S02-ciclo-de-vida-custo.md) aprovado · [S03](SAIN/S03-camadas.md) aprovado · [S04](SAIN/S04-visao-luz.md) aprovado (divisão S04–S06 ajustada) · [S05](SAIN/S05-audicao.md) aprovado · [S06](SAIN/S06-estado-por-inimigo.md) aprovado · [S07](SAIN/S07-cobertura.md) aprovado · [S08](SAIN/S08-movimento.md) aprovado · [S09](SAIN/S09-decisao-combate.md) aprovado · [S10](SAIN/S10-armas-tiro-granadas.md) aprovado · [S11](SAIN/S11-grupo-busca-fala.md) aprovado · [S12](SAIN/S12-medicina-extracao-ambiente.md) aprovado · [S13](SAIN/S13-patches-gerais-utilitarios.md) aprovado · [S14a](SAIN/S14a-config-global.md) e [S14b](SAIN/S14b-config-bot-personalidades.md) aprovados (S14 dividido) · [S15](SAIN/S15-editor-presets.md) aprovado · fechamento ([90](SAIN/90-conclusao.md), [91](SAIN/91-indice-achados.md), [99](SAIN/99-divergencias-gemini-v1.md)) aprovado | ⚪ | ⚪ |
| 8 | Fika plugin 2.3.9 + headless 1.4.15 (`mods/FIKA/original`; fork `modded-V4-teste-sync` 2.10.6 como delta) | Claude | 🟢 [637 arquivos / 65448 linhas](FIKA/00-inventario.md) | 🟡 [divisão F01–F13](FIKA/00b-divisao-blocos.md) aprovada (2026-11-06) · [F01](FIKA/F01-entrada-config-api.md) aprovado (defeitos no item 034 do FIKA) · [F02](FIKA/F02-partida-raid.md) aprovado · [F03](FIKA/F03-bots-host.md) aprovado · [F04](FIKA/F04-jogador-host.md) aprovado · [F05a](FIKA/F05a-personagem-observado.md) aprovado (com errata no F04) · [F05b](FIKA/F05b-maos-inventario-observados.md) aprovado · [F06](FIKA/F06-convidado-maos.md) aprovado · [F07](FIKA/F07-rede.md) aprovado · [F08](FIKA/F08-pacotes-jogador-arma.md) aprovado · [F09](FIKA/F09-pacotes-mundo.md) aprovado · [F10](FIKA/F10-mundo.md) aprovado · [F11](FIKA/F11-serializacao-modelos.md) aprovado · [F12a](FIKA/F12a-interface.md), [F12b](FIKA/F12b-camera-voz-console.md) e [F13](FIKA/F13-headless.md) escritos · fechamento [90](FIKA/90-conclusao.md) e [91](FIKA/91-indice-achados.md) escritos, 106 linhas na matriz (2026-11-18), aguardam ok · delta contra o `modded-V4-teste-sync` 2.10.6, que é o instalado | ⚪ | ⚪ |
| 9 | SPT server (bots) | Claude | ⚪ | ⚪ | ⚪ | ⚪ |
| 10 | EFT — catálogo raso | Claude | ⚪ | ⚪ | ⚪ | ⚪ |
| 11 | Investigação Jobs/Burst (PoC) | Claude | ⚪ | n/a | n/a | ⚪ |

Legenda: ⚪ não iniciado · 🟡 em andamento · 🟢 concluído

## 8.1 Formato enxuto para blocos de catálogo (decisão do usuário de poupar cota, 2026-11-01)

Nos blocos de catálogo de baixo valor para o Cortex (bosses, eventos, zumbis) o revisor escreve **apelido, descrição, frequência e veredito por tipo**; os **membros** ficam só com a declaração copiada e os chamadores do il-index, sem descrição individual. O esqueleto vem do `gerar_esqueleto.py` e o preenchimento do `preencher_enxuto.py`; a cobertura (`checar_cobertura.py`) e as citações (`checar_citacoes.py`) continuam obrigatórias. Blocos profundos (N01–N08) e os mods de comportamento (SAIN) **não** usam este formato.

## 9. Decisões registradas (2026-10-27)

- O Cortex **substitui** o SAIN; não é uma camada sobre ele.
- A referência de paridade é o SAIN `original`; o `modded-multithread` entra como delta anotado (§3.1).
- Os docs de engenharia reversa do Gemini serão **refeitos do zero** e os antigos movidos para `docs/_gemini-v1/`. Os docs de design ficam.
- Ordem dos mods: BigBrain → Waypoints → LootingBots → ORBIT → QuestingBots → SAIN. **Revista em 2026-11-01:** BigBrain → EFT núcleo → Waypoints → **SAIN original** → LootingBots, ORBIT e QuestingBots só na superfície de interop. **Revista em 2026-11-04 (usuário):** LootingBots, ORBIT e QuestingBots serão **desmontados por completo**, e a base (FIKA, SPT server, EFT) também, porque esse material serve para outros mods e evita bugs. Executor: Claude.
- **Código próprio (2026-11-04, usuário):** o Cortex não copia código de nenhum mod. Estudamos a lógica e escrevemos a nossa. Onde os blocos dizem "copiar", leia-se "aproveitar a ideia, com código próprio".
- **Alvo de compatibilidade: os mods originais (2026-11-07, usuário).** O Cortex funciona com FIKA, SPT e demais mods na versão original, sem nenhum fork do usuário. Os forks entram só como extra:
  - **fork que corrige defeito:** o Cortex não conta com a correção e se protege sozinho (ex.: repetir a inscrição de inimigo, item 014 do FIKA);
  - **fork que acrescenta algo:** uso só opcional, detectado em tempo de execução, com caminho alternativo quando não existir (ex.: `ObservedMedsSpeedHook`, `ForceTeleport`);
  - **fork que muda comportamento:** o Cortex funciona dos dois jeitos, e o ponto entra na lista de testes (ex.: bot ocupar arma fixa com a mão ocupada).
  Testes em duas montagens: só originais e a do usuário com os forks (`E:\Tarkov Red Line`). O caminho contrário também vale: o Cortex nunca exige mudança num fork, e os defeitos achados nos mods (ex.: item 034 do FIKA) são correções para o jogo do usuário, não dependências do Cortex. Na matriz, a coluna "Depende de fork?" deve ser sempre "não".
- **BotMeter sem prioridade (2026-11-04, usuário):** o foco é desmontar e planejar, não testar para comparar.
- Modelo híbrido: Claude faz os mods pequenos como modelo e revisa o volume feito pelo Gemini.
- **BigBrain fica como dependência, usado no mínimo** (uma camada hospedeira do Cortex por cérebro; gestor próprio dentro dela). Ver [`BIGBRAIN/90-conclusao.md`](BIGBRAIN/90-conclusao.md).
- **Loot embutido vs. LootingBots: em aberto**, decidido ao fechar a análise do LootingBots (custo por frame, controle pela interop, resposta ao cancelamento, qualidade do código de inventário). Independe do BigBrain, que continua no jogo por UNTAR, MoreBotsAPI e TRL-ImmersiveCombatMedicine.
- **Docs Gemini v1 dos outros mods:** usar só como lista de afirmações a conferir (no BigBrain, ~7 de ~25 afirmações checáveis estavam erradas ou imprecisas, e faltaram os achados de memória e de desempenho).
