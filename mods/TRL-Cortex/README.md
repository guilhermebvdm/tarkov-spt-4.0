# TRL-Cortex

**Versão base:** 1.0.0 · **Licença:** MIT  
**SPT Version:** 4.0.13 · **EFT Version:** 0.16.9  
**Tipo:** Client Mod (BepInEx / C#)

> [!IMPORTANT]
> **ALVO PRINCIPAL DE CONSTRUÇÃO: DESEMPENHO E ZERO-STUTTER**  
> O TRL-Cortex é projetado sob a **Regra de Ouro da Proteção de FPS**: nenhuma rotina tática é permitida se degradar o framerate ou causar micro-travamentos (*stuttering*). O consumo da *Main Thread* é rigorosamente limitado ($\le 1.0\text{ms}$ por frame) com política estrita de Zero Alocação de GC, time-slicing intercalado, culling cônico de visão e watchdog de frame time.

---

## O que é

**TRL-Cortex** é um mod de inteligência artificial tática e governança centralizada para Escape From Tarkov (SPT 4.0).

Inspirado nas arquiteturas consagradas de jogos como *F.E.A.R.*, *Halo* e *Left 4 Dead*, o mod implementa uma **Arquitetura Hierárquica em Três Camadas (Raid Director / Blackboard $\rightarrow$ Squad Coordinator $\rightarrow$ Bot Executor)**. 

O objetivo do mod é duplo:
1. **Otimização Extrema de Desempenho (Meta Primária):** Elimina a computação redundante de dezenas de cérebros isolados rodando no ciclo de frame do Unity, centralizando avaliações espaciais (varredura de cobertura em cache único, time-slicing intercalado, culling prévio de frustum para raycasts e LOD de distância).
2. **Combate Militar Tático e Comportamento Orgânico:** Diferenciação profunda entre a doutrina militar profissional (PMCs e Bosses: avanço alternado *bounding overwatch*, fatiamento de cantos CQB, uso prévio de flashbangs, recuo com fogo de cobertura) e a conduta de sobrevivência caótica (Scavs: pânico, disparos desordenados, dispersão sem rádio).

---

## Estrutura da Pasta

| Pasta / Arquivo | Descrição |
|---|---|
| `docs/` | Documentação técnica, arquitetura de sistemas e especificações de design. |
| `docs/SAIN/` | Análise de engenharia reversa e benchmarking do SAIN. |
| `docs/ORBIT/` | Análise de estratégias de objetivos e navegação do ORBIT. |
| `docs/QUESTING-BOTS/` | Análise de integração de tarefas e rotinas do QuestingBots. |
| `docs/LOOTING-BOTS/` | Análise de varredura e interação com loot do LootingBots. |
| `docs/BIGBRAIN/` | Análise da biblioteca de Brain Layers e transições do BigBrain. |
| `docs/WAYPOINTS/` | Análise da malha de navegação e pontos customizados do Waypoints. |
| `backlog/` | Itens de backlog numerados do ciclo de desenvolvimento (`NNN-<slug>/`). |
| `mod-backlog.md` | Índice de itens de backlog com status e links. |
| `memory/` | Memória viva de sessões, lições aprendidas e decisões técnicas (`sessions.md`). |
| `modded/` | Código-fonte C# de trabalho do plugin BepInEx. |
| `builds/` | Binários compilados para distribuição local. |
| `mod.json` | Metadados do mod para o ecossistema do repositório. |

---

## Documentação Principal

* **Procedimento de Reanálise dos Mods (em andamento):** [`docs/procedimento-reanalise-mods.md`](docs/procedimento-reanalise-mods.md)
* **Diretrizes de Desempenho e Orçamento de CPU (Alvo Principal):** [`docs/diretrizes-de-desempenho-e-orcamento-cpu.md`](docs/diretrizes-de-desempenho-e-orcamento-cpu.md)
* Documento de Arquitetura e Engenharia: [`docs/arquitetura-trl-cortex.md`](docs/arquitetura-trl-cortex.md)
* Mapa de Tópicos, Funcionalidades e Requisitos: [`docs/mapa-topicos-e-funcionalidades.md`](docs/mapa-topicos-e-funcionalidades.md)
* Doutrina Tática de Movimentação CQB: [`docs/doutrina-tatica-cqb.md`](docs/doutrina-tatica-cqb.md)
* Escalonamento de Grupo e Campos Abertos: [`docs/escalonamento-grupo-e-campos-abertos.md`](docs/escalonamento-grupo-e-campos-abertos.md)
* Emboscadas, Ocultamento e "Ratting": [`docs/emboscadas-e-pontos-de-interesse.md`](docs/emboscadas-e-pontos-de-interesse.md)
* Simulação de Quests, Objetivos e Fluxo de PMCs: [`docs/simulacao-quests-e-objetivos-raid.md`](docs/simulacao-quests-e-objetivos-raid.md)
* **[Gemini v1, em reanálise] Análise de Engenharia Reversa — DrakiaXYZ-Waypoints:** [`docs/_gemini-v1/WAYPOINTS/analise-mod-waypoints.md`](docs/_gemini-v1/WAYPOINTS/analise-mod-waypoints.md)
* **[Gemini v1, em reanálise] Análise de Engenharia Reversa — DrakiaXYZ-BigBrain:** [`docs/_gemini-v1/BIGBRAIN/analise-mod-bigbrain.md`](docs/_gemini-v1/BIGBRAIN/analise-mod-bigbrain.md)
* **[Gemini v1, em reanálise] Análise de Engenharia Reversa — Mod ORBIT:** [`docs/_gemini-v1/ORBIT/analise-mod-orbit.md`](docs/_gemini-v1/ORBIT/analise-mod-orbit.md)
* **[Gemini v1, em reanálise] Análise de Engenharia Reversa — SPTQuestingBots e Comparativo com ORBIT:** [`docs/_gemini-v1/QUESTING-BOTS/analise-mod-questing-bots.md`](docs/_gemini-v1/QUESTING-BOTS/analise-mod-questing-bots.md)
* **[Gemini v1, em reanálise] Análise de Engenharia Reversa — SPT-LootingBots:** [`docs/_gemini-v1/LOOTING-BOTS/analise-mod-looting-bots.md`](docs/_gemini-v1/LOOTING-BOTS/analise-mod-looting-bots.md)
* **[Gemini v1, em reanálise] Análise de Engenharia Reversa — SAIN (Parte 1: Arquitetura e Camadas):** [`docs/_gemini-v1/SAIN/analise-sain-parte-1-arquitetura-e-camadas.md`](docs/_gemini-v1/SAIN/analise-sain-parte-1-arquitetura-e-camadas.md)
* **[Gemini v1, em reanálise] Análise de Engenharia Reversa — SAIN (Parte 2: Percepção, Visão, Audição e Raycasts):** [`docs/_gemini-v1/SAIN/analise-sain-parte-2-visao-e-audicao.md`](docs/_gemini-v1/SAIN/analise-sain-parte-2-visao-e-audicao.md)
* **[Gemini v1, em reanálise] Análise de Engenharia Reversa — SAIN (Parte 3: Buscador de Cobertura CoverFinder):** [`docs/_gemini-v1/SAIN/analise-sain-parte-3-cobertura-e-cover-finder.md`](docs/_gemini-v1/SAIN/analise-sain-parte-3-cobertura-e-cover-finder.md)
* **[Gemini v1, em reanálise] Análise de Engenharia Reversa — SAIN (Parte 4: Decisão de Combate e Comportamento Balístico):** [`docs/_gemini-v1/SAIN/analise-sain-parte-4-decisao-e-balistica.md`](docs/_gemini-v1/SAIN/analise-sain-parte-4-decisao-e-balistica.md)
* **[Gemini v1, em reanálise] Análise de Engenharia Reversa — SAIN (Parte 5: Personalidades, Busca, Steering e Talk System):** [`docs/_gemini-v1/SAIN/analise-sain-parte-5-personalidades-busca-e-comunicacao.md`](docs/_gemini-v1/SAIN/analise-sain-parte-5-personalidades-busca-e-comunicacao.md)
* **[Gemini v1, em reanálise] Análise de Engenharia Reversa — SAIN (Parte 6: Sistema Médico, Comportamentos Físicos de Ambiente e Extração de Raid):** [`docs/_gemini-v1/SAIN/analise-sain-parte-6-medicina-fisica-e-extracao.md`](docs/_gemini-v1/SAIN/analise-sain-parte-6-medicina-fisica-e-extracao.md)
* Ciclo de Backlog e Workflow do Repo: [WORKFLOW.md](../../WORKFLOW.md)


