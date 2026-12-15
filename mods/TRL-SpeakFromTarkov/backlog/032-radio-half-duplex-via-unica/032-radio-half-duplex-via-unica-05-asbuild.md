---
title: "032 — As-Built & Code Review — Rádio Half-Duplex / Via Única (v1.15.0)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 032 — As-Built & Code Review (`v1.15.0`)

## Mudanças aplicadas
- `Radio/RadioSquelchPlayer.cs`: adicionado `CreateBusyToneSamples` (bip duplo grave ~540 Hz de canal ocupado) e `PlayBusy()` (`clipId = 5`).
- `Network/SftNetwork.cs`: exposto `IsRadioChannelBusy => _activeRadioSenders.Count > 0`; em `HandleVoipPacket`, quando `RadioHalfDuplex == true` e `processor.IsRadioPTTActive == true`, descarta recepção do Canal 3 (chaveamento exclusivo TX/RX), mantendo Canal 0 3D normal.
- `Core/VoipController.cs`: em `HandleRadioInput()`, se `RadioHalfDuplex == true` e `network.IsRadioChannelBusy`, bloqueia início de TX e toca `radioSquelch.PlayBusy()`.
- `VOIPPlugin.cs`: adicionado toggle `Radio Half-Duplex (Busy Lockout)` (default `true`).

## Build
- ✅ **Build Release:** `0 Erros, 0 Avisos`.
