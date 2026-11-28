---
title: Waypoints — Proposta de divisão em blocos
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovada pelo usuário (2026-11-01)
---

# Waypoints — Proposta de divisão em blocos

> Fonte: [`references/SPT-Waypoints-1.8.2`](../../../../references/SPT-Waypoints-1.8.2), a mesma versão instalada em `E:\Tarkov Red Line\BepInEx\plugins\DrakiaXYZ-Waypoints` (1.8.2). Inventário: [`00-inventario.md`](00-inventario.md) (15 arquivos, 1340 linhas, 18 tipos, 9 patches, 7 configurações). O mod também instala **11 malhas de navegação próprias** (`navmesh/<mapa>-navmesh.bundle`, 49 MB no total). A análise cobre como elas são carregadas e usadas, não o conteúdo binário.

Executor: Claude, formato **profundo**: cada membro descrito, prova `arquivo:linha`, mesma bateria de checagem do EFT núcleo. O Waypoints é dependência de base, como o BigBrain.

## Blocos

| Bloco | Tema | Arquivos | Linhas |
|---|---|---|---|
| **W01** | Malha de navegação, caminho e ativação | `WaypointsPlugin.cs` (inclui `PerfTimingPatch` em `BotOwner.method_10`), `Patches/WaypointPatch.cs` (`BotsController.Init`, carrega a malha), `Patches/FindPathPatch.cs` (`BotPathFinderClass.FindPath`), `Helpers/Settings.cs`, `Helpers/DependencyChecker.cs`, `Helpers/GameObjectHelper.cs`, `VersionChecker/TarkovVersion.cs`, `ConfigurationManagerAttributes.cs` | ~740 |
| **W02** | Portas, bloqueios e depuração | `Patches/DoorLinkPatch.cs` (`BotsController.Init`), `Patches/DoorLinkStateChangePatch.cs` (`NavMeshDoorLink`), `Patches/ExfilDoorBlockerPatch.cs` e `Patches/SwitchDoorBlockerPatch.cs` (`GameWorld.OnGameStarted`), `Patches/DebugPatch.cs`, `Components/BotZoneDebugComponent.cs`, `Components/NavMeshDebugComponent.cs` | ~600 |

## Perguntas que cada bloco precisa responder

**W01**
1. A malha do mod **substitui** a do jogo ou **soma** a ela? Quando é carregada e descarregada, e quanto custa (tempo de carga e memória por raid)?
2. O que o patch de `FindPath` muda? O EFT núcleo deixou a pergunta X-08: o Waypoints aceita caminho parcial; isso reduz teleportes e o plano B em cascata (D-05, T-19)?
3. O `PerfTimingPatch` em `BotOwner.method_10` (ativação do bot) tem custo ou efeito colateral em produção?
4. O que acontece sem a malha de um mapa (mapas sem bundle, mapa novo)?

**W02**
1. Como as portas entram na malha (`DoorLinkPatch`) e como isso conversa com o abridor de portas vanilla (achados P-01 a P-06 do EFT núcleo: porta fechada tratada como livre, abridor só em 6 nós, teleporte)?
2. O que os bloqueios de porta de extração e de interruptor fazem, e se ficam ativos a raid inteira?
3. A depuração (componentes e `DebugPatch`) roda em produção ou só com a configuração ligada?

## Ordem
W01 → W02 → fechamento (`90-conclusao`, `99-divergencias-gemini-v1` contra [`_gemini-v1/WAYPOINTS`](../_gemini-v1/WAYPOINTS/analise-mod-waypoints.md), linhas no índice de achados).
