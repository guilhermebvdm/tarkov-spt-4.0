---
title: Waypoints — Divergências com a análise Gemini v1
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
---

# Waypoints — Divergências com a análise Gemini v1

> Compara [`_gemini-v1/WAYPOINTS/analise-mod-waypoints.md`](../_gemini-v1/WAYPOINTS/analise-mod-waypoints.md) com a reanálise ([W01](W01-malha-caminho-ativacao.md), [W02](W02-portas-bloqueios-depuracao.md), [90](90-conclusao.md)).

## Resumo
O Gemini **chegou ao mesmo veredito** (consumir o Waypoints como dependência) e descreveu bem a estrutura e a maior parte do fluxo dos patches. Mas **errou o ponto mais importante do `FindPath`**: inventou que o original "bloqueava caminhos fora das zonas". Também trocou dois campos da ligação de porta, errou quem depende do mod e deu faixas de linha que passam do fim dos arquivos.

## 1. Erros factuais
| # | Gemini v1 disse | O código mostra | Ref |
|---|---|---|---|
| E1 | O `FindPath` original "verificava permissões de zonas de scav e abortava cálculos de caminho fora dos limites da área local do bot"; o patch "permite que qualquer bot navegue de qualquer ponto A até qualquer ponto B do mapa inteiro". | O original (`BotPathFinderClass.cs:458-468`) só calcula o caminho e exige `PathComplete`. **A única mudança do patch é aceitar caminho parcial** (status diferente de `PathInvalid`). Não há checagem de zona. | W01 §4 |
| E2 | `Close2_Normal` = posição de `GetAngle(EDoorState.Shut)`; `Open2` = posição de `GetAngle(EDoorState.Open)`. | Ao contrário: `Close2_Normal = openPos` e `Open2 = shutPos` (`Patches/DoorLinkPatch.cs:39-50`). | W02 §2.1 |
| E3 | "SAIN, QuestingBots, LootingBots e Orbit exigem o Waypoints como dependência obrigatória." | Só QuestingBots (`QuestingBotsPlugin.cs:21`) e ORBIT (`Plugin.cs:33`) declaram a dependência; SAIN e LootingBots não. | 90 §Por quê |
| E4 | O registro nos voxels (`AddToCells`) serve para que "qualquer bot pesquisando cobertura próxima à porta receba o ponteiro da conexão". | Os `DoorLinks` do voxel são o que o **abridor de portas** consulta (P-02), não a busca de cobertura. | W02 §2.3 |
| E5 | "Ele não aloca memória no heap no combate." | O `FindPath` substituído aloca um `NavMeshPath` por chamada, igual ao vanilla (D-13). | W01 §4 |
| E6 | Faixas de linha (transcritas sem o formato de citação, para não confundir o checador): no plugin, Awake de 63 a 89 e PerfTimingPatch de 21 a 53; FindPathPatch de 8 a 37; DoorLinkPatch de 13 a 231, com PatchPostfix de 20 a 137 e AddToCells de 139 a 172; ExfilDoorBlockerPatch de 13 a 61; SwitchDoorBlockerPatch de 13 a 63. | Reais: `Awake` em `WaypointsPlugin.cs:26-58`, `PerfTimingPatch` em `WaypointsPlugin.cs:60-104`; `FindPathPatch.cs` tem 33 linhas; `DoorLinkPatch.cs` tem 183, com `PatchPostfix` em `Patches/DoorLinkPatch.cs:20-95` e `AddToCells` em `Patches/DoorLinkPatch.cs:97-127`; `ExfilDoorBlockerPatch.cs` tem 57 linhas e `SwitchDoorBlockerPatch.cs` 55. Várias faixas do Gemini passam do fim do arquivo. | inventário |

## 2. Omissões relevantes
| # | Não citado no Gemini v1 | Por que importa | Ref |
|---|---|---|---|
| O1 | Pontos de cobertura e voxels **não** são refeitos para a malha nova (vêm da cena). | Possível ponto de cobertura fora da malha (obrigação WO2). | W01 §3.2 |
| O2 | A malha só é trocada no **host**: no FIKA, só o `HostGameController` chama `BotsController.Init`. | Clientes não pagam o custo da carga. | W01 §3.2 |
| O3 | A carga é **síncrona**, de 0,1 a 11,4 MB, no início da raid. | Hipótese do travamento de início (WO5). | W01 §3.4 |
| O4 | O `PerfTimingPatch` está **desligado** (linha comentada). | O Gemini o descreve como se rodasse. | W01 §2.1 |
| O5 | `RemoveAllNavMeshData` apaga qualquer malha adicionada antes, inclusive de outro mod. | Compatibilidade. | W01 §3.4 |
| O6 | O `DoorLinkPatch` liga `ShallTryInteract` e o recorte de porta fechada de **todas** as ligações, inclusive as vanilla; destrói o `NavMeshObstacle` das portas que o tinham; não confere `AIDoorsHolder` nulo. | É o que de fato corrige P-01; risco em mapa novo. | W02 §2.1, §2.2 |
| O7 | Critérios de `IsValidDoor` (fora da grade, com obstáculo, trancada arrombável ou com chave) e o registro de porta fora da grade nos voxels da borda. | Explica quais portas ganham ligação e um caso em que o abridor pode não enxergá-la. | W02 §2.2, §2.3 |
| O8 | A depuração confere a opção antes de criar algo; as listas estáticas `gameObjects`. | Custo zero em produção; pequeno resíduo só com depuração ligada. | W02 §5 |
| O9 | `PointsFolder` declarado e sem uso. | Código morto. | W01 §2 |

## 3. Afirmações não verificadas no Gemini v1
- "A NavMesh nativa da BSG é fatiada e restrita a pequenas bolhas ao redor de zonas de patrulha." Não conferido; virou a pergunta 2 do 90 (medir a área da malha com e sem o mod).
- "Portões de extração tinham a NavMesh passando por dentro deles mesmo fechados." Coerente com o que o patch corrige, mas não conferido em jogo.

## 4. O que o Gemini v1 acertou
- Os sete patches, os alvos de `WaypointPatch`, `DoorLinkPatch`, `DoorLinkStateChangePatch`, dos dois bloqueios e da depuração, e o fluxo do `InjectNavmesh` (normalização de `factory4`/`sandbox`, `RemoveAllNavMeshData` + `AddNavMeshData`, `Unload(false)`).
- A lógica de recorte de porta trancada e dos bloqueios de extração e interruptor (inclusive os valores `Shut` = 2 e `Open` = 4 de `EDoorState`).
- As cores da depuração, o tamanho do DLL (~29 KB) e das malhas (~50 MB; medido 49 MB).
- O veredito de consumir o Waypoints como dependência.

## 5. Avaliação de confiabilidade
De ~22 afirmações técnicas checáveis, 6 estão erradas (E1–E6). E1 é a mais grave, porque inventa um comportamento do jogo para justificar o patch. As omissões cobrem justamente o que importa para o Cortex: a cobertura que não acompanha a malha, a carga síncrona e o que de fato corrige as portas.
