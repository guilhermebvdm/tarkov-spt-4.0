# 005 — Limpeza de código morto (notas para depois)

**Mod:** ORBIT
**Fork de trabalho:** `modded-V2`
**Status:** ⚪ Backlog. Só anotação, sem spec nem código ainda.
**Criado:** 2026-11-05
**Origem:** blocos O03 e O04 da reanálise do Cortex.

## O que anotar

1. `FramePacing` (`Helpers/MiscHelpers.cs`): nada usa. Compara segundos com número de frames, e travaria para sempre se fosse usado.
2. `MoveToDirect` (`Systems/MovementSystem.cs`): nada chama, e só lança erro.
3. `_pendingRemoval` (`Systems/WaypointSystem.cs`): a fila é lida, mas nunca recebe nada.
4. `Cell.Congestion` (`Systems/WaypointSystem.cs`): só é escrito, nunca lido para decidir.
5. Caso `Synthetic` em `CreateBuiltinWaypoint` (`Navigation/WaypointGatherer.cs`): pontos de patrulha são criados por outro método.

## Cuidado antes de remover

`FramePacing`, `MoveToDirect` e `Cell.Congestion` são públicos. Mod externo pode usá-los, mesmo sem nenhum consumidor no repo. Conferir antes de apagar.

O airdrop morto (`OnAirdropLanded`) está no [item 004](../004-defeitos-coop-airdrop-reserve/), porque ali a decisão é ligar a função, não apagá-la.
