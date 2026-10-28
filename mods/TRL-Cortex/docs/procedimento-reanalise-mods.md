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
4. LootingBots → ORBIT → QuestingBots
5. SAIN (com leitura do EFT sob demanda — nível 2)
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
- ✅ **correto e melhor** → técnica candidata para o Cortex;
- ➖ **correto sem ganho relevante**;
- ⚠️ **arriscado** (ex.: API Unity — Transform, Physics, NavMesh — chamada fora da main thread, estado compartilhado sem sincronização).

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
4. Registra o fechamento em `memory/sessions.md`.
5. 🛑 **Usuário aprova** o fechamento antes do próximo mod.

## 6. Formato obrigatório de cada bloco

Vale para o Gemini **e** para o Claude.

- **Toda afirmação tem `arquivo:linha`.** Afirmação sem citação é tratada como inexistente na revisão.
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
| 2 | EFT — núcleo do cérebro | Claude (profundo) + Gemini (catálogo) — *proposto* | 🟢 406 arquivos / ~69 mil linhas | 🟡 [divisão proposta](EFT-NUCLEO/00b-divisao-blocos.md), aguardando validação · il-index pronto e auditado; N01 liberado após a validação da divisão | ⚪ | ⚪ |
| 3 | Waypoints | Claude | ⚪ | ⚪ | n/a | ⚪ |
| 4 | LootingBots | Gemini | ⚪ | ⚪ | ⚪ | ⚪ |
| 5 | ORBIT | Gemini | ⚪ | ⚪ | ⚪ | ⚪ |
| 6 | QuestingBots | Gemini | ⚪ | ⚪ | ⚪ | ⚪ |
| 7 | SAIN (+ EFT sob demanda) | Gemini + Claude (blocos críticos) | ⚪ | ⚪ | ⚪ | ⚪ |
| 8 | Fika plugin + headless | a definir | ⚪ | ⚪ | ⚪ | ⚪ |
| 9 | SPT server (bots) | a definir | ⚪ | ⚪ | ⚪ | ⚪ |
| 10 | EFT — catálogo raso | a definir | ⚪ | ⚪ | ⚪ | ⚪ |
| 11 | Investigação Jobs/Burst (PoC) | Claude | ⚪ | n/a | n/a | ⚪ |

Legenda: ⚪ não iniciado · 🟡 em andamento · 🟢 concluído

## 9. Decisões registradas (2026-10-27)

- O Cortex **substitui** o SAIN; não é uma camada sobre ele.
- A referência de paridade é o SAIN `original`; o `modded-multithread` entra como delta anotado (§3.1).
- Os docs de engenharia reversa do Gemini serão **refeitos do zero** e os antigos movidos para `docs/_gemini-v1/`. Os docs de design ficam.
- Ordem dos mods: BigBrain → Waypoints → LootingBots → ORBIT → QuestingBots → SAIN.
- Modelo híbrido: Claude faz os mods pequenos como modelo e revisa o volume feito pelo Gemini.
- **BigBrain fica como dependência, usado no mínimo** (uma camada hospedeira do Cortex por cérebro; gestor próprio dentro dela). Ver [`BIGBRAIN/90-conclusao.md`](BIGBRAIN/90-conclusao.md).
- **Loot embutido vs. LootingBots: em aberto**, decidido ao fechar a análise do LootingBots (custo por frame, controle pela interop, resposta ao cancelamento, qualidade do código de inventário). Independe do BigBrain, que continua no jogo por UNTAR, MoreBotsAPI e TRL-ImmersiveCombatMedicine.
- **Docs Gemini v1 dos outros mods:** usar só como lista de afirmações a conferir (no BigBrain, ~7 de ~25 afirmações checáveis estavam erradas ou imprecisas, e faltaram os achados de memória e de desempenho).
