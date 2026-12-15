---
title: "027 — As-Built & Code Review — Otimização de Buffer do Microfone (v1.14.2)"
date: 2026-12-08
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 027 — As-Built & Code Review (`v1.14.2`)

## Mudanças aplicadas (`Audio/MicrophoneCapturer.cs`)
- `MicPollChunkSize = 4096` (`micPollBuffer` reduzido de 48.000 floats / 192 KB para 4.096 floats / 16 KB).
- `PollMicrophoneData()` agora delega a `ReadClipRangeToRingBuffer(int startOffset, int totalCount)`, lendo em laço `while (remaining > 0)` em chunks de até 4.096 samples para nunca descartar áudio mesmo após hitches de FPS > 85ms.
- `UpdateNoiseGateConfigIfChanged()` compara os 7 parâmetros ativos antes de alocar um novo `AudioFilter.NoiseGateConfig` (zero alocação por frame em regime estável).

## Code Review & Risco Residual
- ✅ **Build Release:** `0 Erros, 0 Avisos`.
- ⚠️ **Validação obrigatória pendente (em raid):** conforme alerta da spec, validar qualidade de áudio (sussurro, normal, grito e rádio) com microfones 48 kHz / 44,1 kHz e sob quedas de FPS/hitching antes de fechar definitivamente como `🟢`.
