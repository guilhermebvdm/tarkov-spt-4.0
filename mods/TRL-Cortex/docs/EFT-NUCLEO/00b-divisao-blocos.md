---
title: EFT núcleo — Proposta de divisão em blocos
date: 2026-10-27
authors: [Saraiva, Claude]
status: aguardando validação do usuário
---

# EFT núcleo — Proposta de divisão em blocos

> Escopo e grupos: [`00-lista-arquivos.txt`](00-lista-arquivos.txt) · inventário: [`00-inventario.md`](00-inventario.md) (406 arquivos, ~69 mil linhas, 500 tipos) · tabela cérebro × camada: [`00a-tabela-cerebros-camadas.md`](00a-tabela-cerebros-camadas.md) (50 cérebros, 113 camadas distintas, 409 ocorrências; gerada por `scripts/tabela_cerebros_eft.py`).

## Como o escopo foi montado (sem chute)
Ponto de partida = o que o próprio jogo usa:
- **A** arquitetura do cérebro (classes que o BigBrain patcha e as vizinhas);
- **E** ciclo de vida (`BotOwner`, `BotsController`, `BotSpawner`, `BotsClass`, `BotsGroup`, `BotZone`);
- **F** os 27 subsistemas chamados **todo frame** em `BotOwner.UpdateManual` (`EFT/BotOwner.cs:1021-1070`);
- **F2** os demais campos-subsistema do `BotOwner` (72);
- **B** os 50 cérebros criados em `StandartBotBrain.Activate`;
- **C** as 118 camadas registradas pelos cérebros (113 + 5 de debug/evento do `BaseBrain`);
- **D** os 92 nós criados pela fábrica `BotActionNodesClass`;
- **C0** as 22 classes-mãe dessas camadas e nós.

## Níveis de profundidade
- **Profundo (Claude):** tudo que o Cortex vai substituir, usar ou contornar diretamente. Leitura integral, membro a membro.
- **Catálogo (Gemini, revisão do Claude):** comportamentos específicos de bosses, eventos e zumbis, e subsistemas secundários. Uma linha por tipo: o que faz, quando roda, custo evidente, `arquivo:linha`. Coberto no nível de tipo.

## Blocos propostos

| Bloco | Tema | Conteúdo | Linhas | Nível | Executor |
|---|---|---|---|---|---|
| **N01** | Arquitetura do cérebro | Grupo A (agente, estratégia, camada, nó, controlador, `BaseBrain`, `StandartBotBrain`, decisões) | ~3,3 mil | Profundo | Claude |
| **N02** | Classes-mãe de camadas e nós | Grupo C0 (`BaseLogicLayerAbstractClass` e herdeiras-base) | ~4,0 mil | Profundo | Claude |
| **N03** | Ciclo de vida e grupo | Grupo E (spawn, ativação, `UpdateManual`, `BotsGroup`, `BotZone`, remoção) | ~4,9 mil | Profundo | Claude |
| **N04** | Subsistemas por frame I — percepção, mira e tiro | `LookSensor`, `BotHeadData`, `ShootData`, `AimingManager`, `BotSuppressShoot`, `RecoilData`, `BotNightVisionData`, `BotTilt`, `BotFriendChecker`, `BotDogFight`, `BotWeaponManager`, `BotDifficultySettingsClass` | ~3,0 mil | Profundo | Claude |
| **N05** | Subsistemas por frame II — memória, movimento, portas, tática | `BotMemoryClass`, `BotMover`, `BotSteering`, `BotDoorOpener`, `BotNearDoorData`, `BotMedecine`, `BotTacticData`, `BotStandBy`, `BotBoss`, `BotTalk`, `BotRequestController`, `BotGrenadeToPortal`, `BotWarnData`, `ArtilleryDangerPlace`, `BotUnityEditorRunChecker` | ~5,1 mil | Profundo | Claude |
| **N06** | Percepção estendida, cobertura e pathfinding | `EnemyInfo`, `BotHearingSensor`, `BotEnemiesController`, `BotEnemyChooser`, `BotEnemyLookData`, `BotCoversData`, `CoverPointMaster`, `BotCoverSearchInfo`, `BotPathFinderClass`, `BotSearchData`, `BotMoveToEnemyData`, `BotDangerArea`, `BotDangerPointsData`, `BotAvoidDangerPlaces`, `BotBewareGrenade`, `BotRun`, `BotLay` | ~5,0 mil | Profundo | Claude |
| **N07** | Camadas de PMC/Scav — combate | Camadas de combate dos cérebros `PmcBear`, `PmcUsec`, `PMC` (raiders), `Assault` (Scav/default), `Marksman`, `CursAssault`, `ExUsec` e `assaultGroup` | ~3 mil* | Profundo | Claude |
| **N08** | Camadas de PMC/Scav — paz, patrulha, loot, extração | Idem, camadas não-combate | ~3 mil* | Profundo | Claude |
| N09 | Cérebros | Grupo B: construtores (condicionais, `EventsPriority`), conferência da tabela gerada | ~5,1 mil | Catálogo | Gemini |
| N10 | Nós (executores de decisão) | Grupo D | ~5,3 mil | Catálogo | Gemini |
| N11–N12 | Demais subsistemas do `BotOwner` | 55 arquivos do F2 fora do N06 | ~8,6 mil | Catálogo | Gemini |
| N13–N16 | Camadas de bosses, seguidores, eventos e zumbis | 91 arquivos do grupo C, agrupados por família de boss | ~18,5 mil | Catálogo | Gemini |

\* N07+N08 = 27 arquivos, ~6,3 mil linhas. A fronteira combate/paz é definida na abertura do N07, depois de ver cada camada.

**Total profundo (Claude):** ~31 mil linhas em 8 blocos. **Total catálogo (Gemini):** ~37 mil linhas em 8 blocos.

## Primeiros achados da tabela (já respondem perguntas do BigBrain)
- **Prioridades vanilla do PMC USEC** (`GClass350.cs:50-77`): `AvoidDanger` 80 > `Exfiltration` 79 > `Malfunction` 78 > `FightRequest` 70 > `PmcUsec` 60 > `AssaultHaveEnemy` 50 > `PeacefulRequest` 30 > `Pursuit` 25 > `AdvAssaultTarget` 9 > `Utility peace` 5 > `LootPatrol` 3 > `PatrolFollower` 2 > `PatrolAssault` 0. **O ICM (90) fica acima de todas as camadas vanilla do PMC.**
- `AvoidDanger` (`GClass48`) está em 46 dos 50 cérebros, com prioridades de 80 a 200.
- **Nomes não literais:** 69 ocorrências de camadas cujo `Name()` é calculado em runtime. Exemplo: `FightRequest` devolve `"FiReq:" + tipo do pedido` ou `"FightReqNull"` (`GClass84.cs:47-54`), **concatenando string a cada chamada** (alocação). O BigBrain remove camadas por nome (Bloco 01 §2.4), então uma camada dessas só é removida se o nome no momento da remoção bater. A conferir como o SAIN lida com isso.
- Lista de `ShortName()` (as chaves de cérebro do BigBrain) já disponível na tabela. Há dois cérebros com `ShortName` `None` e dois com `PMC`.

## Ordem sugerida
N01 → N02 → N03 → N04 → N05 → N06 → N07 → N08. Os blocos de catálogo (N09–N16) podem rodar com o Gemini **em paralelo**, a qualquer momento, porque não dependem dos profundos. O briefing do Gemini será escrito depois que N01 estiver aprovado, para ele ter o modelo de formato.
