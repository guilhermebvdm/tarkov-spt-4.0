---
title: Waypoints — Índice de achados
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
---

# Waypoints — Índice de achados

> Uma linha por achado de [W01](W01-malha-caminho-ativacao.md) e [W02](W02-portas-bloqueios-depuracao.md), para consultar sem reler os blocos. Mesmo formato do [índice do EFT núcleo](../EFT-NUCLEO/91-indice-achados.md).
> - **Código:** caminho relativo a `references/SPT-Waypoints-1.8.2/` (ou ao Assembly-CSharp, quando indicado).
> - **Temas:** `desempenho`, `memória`, `defeito`, `tática`, `portas`, `Fika`, `mods`, `morto`.
> - Tudo aqui é **descoberta**: nenhum item vira backlog antes do fim da reanálise.

## Como ler em 1 minuto
1. **A malha do mod substitui a do jogo** nos 11 mapas, uma vez por raid, só no host (WP-01, WP-02).
2. **Cobertura e voxels continuam os do jogo**, sobre uma malha nova (WP-03).
3. **`FindPath` aceita caminho parcial**: menos plano B e teleporte, mas o caminho pode parar antes do destino (WP-06).
4. **Porta trancada passa a bloquear o caminho**; o resto dos defeitos de porta do vanilla continua (WP-08 a WP-12).
5. **Custo por frame quase nulo**; custo por raid é a carga síncrona da malha (WP-04).

## Malha e caminho (W01)
| ID | Achado | Código | Temas | Bloco |
|---|---|---|---|---|
| WP-01 | `InjectNavmesh` apaga toda a malha (`RemoveAllNavMeshData`) e põe a do mod (`AddNavMeshData`) no prefixo de `BotsController.Init`; mapa sem arquivo fica com a malha do jogo. | `Patches/WaypointPatch.cs:84-85` | `mods` | [W01 §3.1](W01-malha-caminho-ativacao.md#31-o-patch) |
| WP-02 | Só o host troca a malha: no FIKA, só o `HostGameController` chama `BotsController.Init`. | `HostGameController.cs:604` (FIKA) | `Fika` | [W01 §3.2](W01-malha-caminho-ativacao.md#32-quando-roda-e-onde) |
| WP-03 | Pontos de cobertura e voxels são restaurados da cena depois do prefixo e não são refeitos para a malha nova: risco de ponto fora da malha. | `EFT/BotsController.cs:170-172` (Assembly) | `tática`, `defeito` | [W01 §3.2](W01-malha-caminho-ativacao.md#32-quando-roda-e-onde) |
| WP-04 | Carga síncrona de 0,1 a 11,4 MB na thread principal no início da raid; hipótese de parte do travamento de início. | `Patches/WaypointPatch.cs:62-82` | `desempenho` | [W01 §3.4](W01-malha-caminho-ativacao.md#34-custo-e-riscos) |
| WP-05 | `RemoveAllNavMeshData` apaga também malha adicionada antes por outro mod. | `Patches/WaypointPatch.cs:84` | `mods` | [W01 §3.4](W01-malha-caminho-ativacao.md#34-custo-e-riscos) |
| WP-06 | `FindPath` substituído; a única mudança é aceitar caminho parcial (qualquer status diferente de `PathInvalid`). Reduz a cascata e o teleporte (D-05, T-19); o bot pode receber caminho que termina antes. | `Patches/FindPathPatch.cs:16-31` | `tática` | [W01 §4](W01-malha-caminho-ativacao.md#4-busca-de-caminho--findpathpatch) |
| WP-07 | `PerfTimingPatch` está desligado (linha comentada): sem custo em produção. | `WaypointsPlugin.cs:51` | `morto` | [W01 §2.1](W01-malha-caminho-ativacao.md#21-perftimingpatch-medidor-de-tempo-de-ativação) |

## Portas, bloqueios e depuração (W02)
| ID | Achado | Código | Temas | Bloco |
|---|---|---|---|---|
| WP-08 | Recorte de porta fechada ligado em **todas** as ligações, só enquanto a porta está trancada: corrige P-01 para portas trancadas. | `Patches/DoorLinkPatch.cs:86-87` | `portas` | [W02 §2.1](W02-portas-bloqueios-depuracao.md#21-o-patch) |
| WP-09 | Ligações novas para portas fora da grade, com `NavMeshObstacle` (destruído pelo mod) ou trancadas com chave ou arrombáveis. | `Patches/DoorLinkPatch.cs:129-152` | `portas` | [W02 §2.2](W02-portas-bloqueios-depuracao.md#22-quais-portas-ganham-ligação--isvaliddoor) |
| WP-10 | Ligação registrada nos 27 voxels em volta da porta (melhora P-02); porta fora da grade cai nos voxels da borda (`GetVoxelSafeByIndexes` limita os índices). | `Patches/DoorLinkPatch.cs:97-127` | `portas`, `defeito` | [W02 §2.3](W02-portas-bloqueios-depuracao.md#23-registro-nos-voxels--addtocells-e-auxiliares) |
| WP-11 | Sem checagem de `AIDoorsHolder` nulo: mapa sem ele lança exceção dentro do `Init`. | `Patches/DoorLinkPatch.cs:55` | `defeito` | [W02 §2.1](W02-portas-bloqueios-depuracao.md#21-o-patch) |
| WP-12 | O bloqueio de porta trancada acompanha a porta a raid inteira (prefixo em `NavMeshDoorLink.method_0`). P-03 a P-05 não mudam. | `Patches/DoorLinkStateChangePatch.cs:19-33` | `portas` | [W02 §3](W02-portas-bloqueios-depuracao.md#3-mudança-de-estado-da-porta--doorlinkstatechangepatch) |
| WP-13 | Portas de extração e de interruptor bloqueiam a malha enquanto fechadas; postos também nos clientes do FIKA (`OnGameStarted`). | `Patches/ExfilDoorBlockerPatch.cs:20-55` | `portas`, `Fika` | [W02 §4](W02-portas-bloqueios-depuracao.md#4-bloqueios-de-extração-e-de-interruptor) |
| WP-14 | Por frame, cada ligação só testa um flag e dois recortes; sem vazamento entre raids (tudo pendurado na cena). | `NavMeshDoorLink.cs:174-180` (Assembly) | `desempenho`, `memória` | [W02 §2.4](W02-portas-bloqueios-depuracao.md#24-custo) |
| WP-15 | Depuração só com a opção ligada; lista estática `gameObjects` guarda objetos destruídos se a raid acaba sem `Disable` (só com depuração ligada). | `Components/BotZoneDebugComponent.cs:31-38` | `memória` | [W02 §5](W02-portas-bloqueios-depuracao.md#5-depuração) |

## Ligação com o EFT núcleo
- **X-08** (o Waypoints aceita caminho parcial?) → respondido por WP-06.
- **P-01** (porta fechada tratada como livre) → corrigido só para portas trancadas (WP-08).
- **P-02** (abridor restrito a poucos nós e às ligações que ele encontra) → melhorado: mais portas ganham ligação registrada nos voxels (WP-09, WP-10).
- **P-03 a P-05** → sem mudança; ficam para o Cortex (obrigação WO3 do [90](90-conclusao.md)).
