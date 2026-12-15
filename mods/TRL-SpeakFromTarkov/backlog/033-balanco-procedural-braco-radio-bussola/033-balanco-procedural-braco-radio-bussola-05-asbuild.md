---
title: "033 — As-Built & Code Review — Balanço Procedural de Braço no R-12 (v1.15.0)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 033 — As-Built & Code Review (`v1.15.0`)

## Mudanças aplicadas
- `Radio/WalkieTalkieHandController.cs`:
  - `UpdateProceduralArmSway(dt)` calcula fase de passo (`_walkBobPhase` / `_walkBobWeight` a partir de `player.Velocity`) e inércia de câmera (`_camSwayX` / `_camSwayY` a partir do delta angular de `player.Rotation`), zero-alloc.
  - `ApplyLeftHandPoseOverride` soma o *walk bob* e a inércia no offset da mão esquerda e no roll do pulso (`wrz`), amortecendo automaticamente para `35%` durante TX.
  - Restaurado `REMOVE_LEFT_HAND_SPEED_FLOAT_HASH = 1.0f` ao concluir `OnLeftHandRemove` para não acelerar animações nativas (como a bússola).
- `VOIPPlugin.cs`: adicionado slider `Radio Arm Walk Bob & Sway` (`0.0`–`2.0`, default `1.0`).

## Build
- ✅ **Build Release:** `0 Erros, 0 Avisos`. *(Extensão à bússola vanilla fica como próximo passo opcional após validação do balanço no R-12.)*
