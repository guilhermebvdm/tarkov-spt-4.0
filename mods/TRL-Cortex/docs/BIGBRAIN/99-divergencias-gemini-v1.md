---
title: BigBrain — Divergências com a análise Gemini v1
date: 2026-10-27
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# BigBrain — Divergências com a análise Gemini v1

> Compara [`_gemini-v1/BIGBRAIN/analise-mod-bigbrain.md`](../_gemini-v1/BIGBRAIN/analise-mod-bigbrain.md) com a reanálise ([`01`](01-bloco-api-publica.md), [`02`](02-bloco-integracao-eft.md), [`90`](90-conclusao.md)).

## Resumo
A análise do Gemini **chegou ao mesmo veredito** (usar o BigBrain), mas **por motivos incompletos**. Ela deixou de fora os achados que mais importam para o mandato de desempenho e memória do Cortex: os dois vazamentos, a falta de aviso de morte, as armadilhas de `Start`/`Stop` e de `Data`, e principalmente o fato de que **o pipeline da BSG atualiza todos os bots em todo frame, sem LOD**. A conclusão de desempenho dela está errada em um ponto concreto (diz que não há reflection no loop). Os alvos de 3 dos 6 patches estão nomeados errado, e as faixas de linha não batem com o código.

## 1. Fonte analisada
| Gemini v1 | Reanálise |
|---|---|
| DLL descompilada na pasta temporária do Gemini (`scratch/bigbrain-decompiled`) | Fonte real `references/spt-bigbrain`, mesma versão do jogo instalado (1.4.0) |

## 2. Erros factuais
| # | Gemini v1 disse | O código mostra | Ref |
|---|---|---|---|
| E1 | `BotBaseBrainActivatePatch` → alvo `BaseBrain.Activate()` | Alvo é `AICoreStrategyAbstractClass<BotLogicDecision>.Activate(GClass32)` (classe base) | 02 §2.1 |
| E2 | `BotBaseBrainActivateLayerPatch` → `BaseBrain.ActivateLayer(AICoreLayerClass)`, "ordenação estrita por prioridade decrescente" | Alvo é `method_4(layer)` da estratégia. O patch só age em camadas de mod e muda o **desempate** (`>=` em vez de `>`); a ordenação decrescente já é vanilla | 02 §3.3 |
| E3 | `BotBaseBrainUpdatePatch` → `BaseBrain.Update()` | Alvo é `AICoreStrategyAbstractClass.Update(prevResult)`, prefix que **substitui** o original | 02 §3.1 |
| E4 | "Overhead desprezível; apenas itera ponteiros e invoca métodos virtuais diretos" | `BotBaseBrainUpdatePatch` usa **`FieldInfo.GetValue` + `MethodInfo.Invoke` a cada frame, por bot**, e `new object[]` na troca de camada. Pequeno, mas não é "virtual direto" | 02 §3.1 |
| E5 | "Praticamente Zero-GC no loop" | Há alocação na troca de camada (`new object[]`), no `Action` de cada decisão (depende do mod) e no `ToString()` de enum vanilla por troca de decisão. Mais importante: **há vazamentos por bot** (P1, P2), que não são "GC no loop" mas acumulam | 01 §4.1; 02 §1.3, §6 |
| E6 | Faixas de linha (`BrainManager.cs:11-315`, `CustomLayer.cs:7-60`, `CustomLogic.cs:6-28`, `BotStandartBotBrainActivatePatch :13-68`, `BotBaseBrainUpdatePatch :10-75`…) | Os arquivos reais têm 312, 48, 22, 44 e 110 linhas. Várias faixas excedem o arquivo ou não batem | 00-inventario |
| E7 | "20 arquivos em quatro blocos" | O diagrama mostra 3 blocos e omite 9 arquivos (abaixo) | 00-inventario |

## 3. Omissões relevantes
| # | Não citado no Gemini v1 | Por que importa | Ref |
|---|---|---|---|
| O1 | **`CustomBrain` é uma classe vazia com `TODO`**: não dá para criar cérebro novo | Define que o Cortex trabalha **dentro** dos cérebros da BSG | 01 §4.3 |
| O2 | **O pipeline da BSG atualiza todos os bots em todo frame, sem LOD; exceções são engolidas sem log** | É o ponto central do mandato de desempenho e de depuração | 02 §1.1 |
| O3 | **Vazamento `ExcludedLayers`** (referências a `BotOwner` de bots mortos, raid após raid) | Memória no headless do Fika | 02 P1 |
| O4 | **Vazamento de `ManualLogSource`** por camada por bot | Crescimento sem limite | 02 P2 |
| O5 | Sem `Dispose` nos wrappers: o mod não sabe quando o bot morre | Ciclo de vida do Cortex | 02 P3 |
| O6 | Armadilhas `Stop` sem `Start` (P4) e `Data` atrasado com cast forçado (P5) | Robustez das lógicas | 02 P4, P5 |
| O7 | `AddCustomLayer` não é retroativo nem tem desfazer; `RemoveLayer`/`RestoreLayer` são | Modelo de ligar/desligar do Cortex | 01 §2.3–2.5 |
| O8 | Filtros só por cérebro e papel | Condições ficam no `IsActive()` | 01 §3.1 |
| O9 | Sistema de regras (`ExcludeLayerSplitter`, `ExcludeLayerHelpers`, `CollectionIntersection`, `AbstractLayerInfo`, `BrainHelpers`) inteiro | Coexistência entre mods | 01 §3; 02 §5 |
| O10 | Checagem de versão (`TarkovVersion`) e `Utils` (achar campos ofuscados pelo tipo) | Técnicas a copiar | 01 §1.2, §5 |
| O11 | Ordem real no spawn (injeção no prefix, remoção no postfix) e instâncias por bot (camada uma vez, lógica uma vez por tipo, lazy) | Custo de spawn e modelo de estado | 02 §2 |
| O12 | O TRL-ImmersiveCombatMedicine usa camada BigBrain prioridade 90 | A sugestão do Gemini de "Cortex com prioridade 85 a 95" colidiria com o ciclo de trauma do ICM | 90 O2 |

## 4. Afirmações não verificadas no Gemini v1
- ~~Exemplos de nomes de cérebro (`"PMC"`, `"Assault"`, `"BossBully"`): os `ShortName()` reais ainda não foram levantados.~~ **Conferido em 2026-11-01:** os três existem na tabela [`00a`](../EFT-NUCLEO/00a-tabela-cerebros-camadas.md) (`PMC` em `GClass311` e `GClass349`, `Assault` em `GClass355`, `BossBully` em `GClass314`); o Gemini acertou este ponto.
- "O SAIN coloca cálculos pesados dentro de `IsActive()`/`Update()`": a conferir na análise do SAIN.
- "LootingBots prioridade 30": a conferir na análise do LootingBots.

## 5. O que o Gemini v1 acertou
- IDs 9000+ para camadas e lógicas, sem colisão com `BotLogicDecision`.
- Papel geral de `BrainManager`, `CustomLayer`, `CustomLogic` e dos dois wrappers.
- O `CustomLogicWrapper` herda `GClass200<GClass26>`.
- Ideia de a camada do Cortex ser uma "casca leve" lendo estado pré-calculado (coincide com O1 do 90).
- Veredito de usar o BigBrain pela coexistência.
- Os exemplos de `ShortName` `PMC`, `Assault` e `BossBully` (conferido em 2026-11-01).

## 6. Avaliação de confiabilidade
De ~25 afirmações técnicas checáveis, ~7 estão erradas ou imprecisas (E1–E7). Faltaram todos os achados de memória e ciclo de vida, e o achado central de desempenho (O2). **Uso dos docs Gemini v1 dos outros mods: só como lista de afirmações a conferir, nunca como fonte.**
