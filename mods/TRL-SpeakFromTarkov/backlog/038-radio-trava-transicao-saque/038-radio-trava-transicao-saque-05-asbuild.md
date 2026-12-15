---
title: "038 — Trava de Transição no Saque do R-12 (Eliminar 'Pegada no Ar')"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 038 — radio-trava-transicao-saque — Spec & As-Built (`v1.16.4`)

## Problema (`✅` provado)
Em `WalkieTalkieHandController.cs:935-951`, dar dois toques rápidos no `CapsLock` antes do rádio aparecer na mão (`!propWasVisible`) acionava `SetUseLeftHand(false)` com `REMOVE_LEFT_HAND_SPEED = 3.0f` no meio do state `LeftHand_Take`. Como o `FastAnimatorSystem` não transita direto do meio do saque para `Idle`, a mão vazia terminava de subir e recolhia em 3x, imitando visualmente a animação de coletar item no ar.

## Solução (`v1.16.4`)
- `WalkieTalkieHandController.cs`:
  - Adicionado `_raiseLockUntil` (`RaiseTransitionLockSec = 0.55f`) e `IsInRaiseTransition`.
  - Removido o `REMOVE_LEFT_HAND_SPEED = 3.0f` brusco em `LowerLeftHand` (mantém `1.35f` natural).
- `VoipController.cs`:
  - Se o jogador apertar `CapsLock` para guardar enquanto `IsInRaiseTransition == true`, o pedido é enfileirado (`_pendingStowAfterRaise = true`) e executado automaticamente assim que o saque termina, eliminando a animação de mão vazia.
