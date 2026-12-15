---
title: "028 — As-Built & Code Review — Otimização do RemoteSpeaker (v1.14.2)"
date: 2026-12-08
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 028 — As-Built & Code Review (`v1.14.2`)

## Mudanças aplicadas (`Audio/RemoteSpeaker.cs`, `Core/VoipController.cs`)
- `AUD-04-11.2`: hoisting das constantes do DSP de rádio (`radioDist`, `radioDecimStep`, `radioLofiMix`, `radioDrive`, `radioShapedDenom`, `radioHasHighClip`, `radioClipCeil`, `radioGritMult`, `radioTargetCarrierFade`, `radioCarrierVol`, `radioBpHpfAlpha`, `radioBpLpfAlpha`) para fora do loop `for` de samples em `OnAudioFilterRead`; `targetSample` movido exclusivamente para o ramo `else` (não-rádio).
- `AUD-04-11.3`: adicionada propriedade `MeasureOutputLevel` (padrão `false`), ativada apenas em `echoSpeaker` (`VoipController.Awake()`), evitando loop de RMS em todos os `RemoteSpeaker`s remotos.
- `Update()`: cache local de `Camera.main` (1 lookup em vez de 2) e guard em `RefreshRadioDspConfig()` para só recalcular coeficientes IIR quando `LowCutHz`/`HighCutHz`/`sampleRate` mudarem.

## Code Review
- ✅ **Build Release:** `0 Erros, 0 Avisos`. Zero alteração funcional no timbre do rádio ou no eco local.
