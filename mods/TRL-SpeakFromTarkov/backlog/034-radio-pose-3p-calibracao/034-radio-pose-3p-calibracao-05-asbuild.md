---
title: "034 — As-Built & Code Review — Pose 3ª Pessoa do R-12 + Sliders Exclusivos 3P (v1.15.0)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 034 — As-Built & Code Review (`v1.15.0`)

## Mudanças aplicadas
- `Radio/ObservedRadioHandController.cs`:
  - `ApplyThirdPersonPose()` substituído para calcular `mouthTarget` em coordenadas de mundo usando `_observedPlayer.LookDirection.normalized`, `Vector3.up` e `Vector3.Cross(worldUp, lookForward).normalized` (eliminando o bug dos eixos locais rotacionados do osso Biped `Head` que puxava o braço para a mochila).
  - `ApplyPropLocalTransform()` passa a ler exclusivamente os sliders 3P (atualizados ao vivo em `ApplyThirdPersonPose()`).
- `VOIPPlugin.cs`: criada seção dedicada `Walkie-Talkie (R-12) — 3P Hand Calibration` com 12 sliders exclusivos de 3ª pessoa (`3P TX Forward/Up/Right`, `3P TX Wrist Rot X/Y/Z`, `3P Prop Pos X/Y/Z`, `3P Prop Rot X/Y/Z`), com zero impacto na 1ª pessoa.

## Build
- ✅ **Build Release:** `0 Erros, 0 Avisos`.
