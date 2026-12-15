---
title: "037 — As-Built & Code Review — Pool de Speakers de Chão por ItemId (v1.16.4)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 037 — As-Built & Code Review (`v1.16.4`)

## Mudanças aplicadas
- `Network/SftNetwork.cs`:
  - Criado `_groundRadioSpeakers` (`Dictionary<string, RemoteSpeaker>`) + `_groundRadioKeyedUntil` indexados por `LootItem.ItemId`, desacoplando a reprodução do rádio no chão do `profileId` do remetente.
  - `FeedGroundRadios(opusData, voiceLevel, volumeScale, notifyBots)` percorre `GameWorld.LootList` e alimenta em 3D espacial (com atenuação curta e oclusão física por paredes) todos os R-12 dropados **ligados** dentro de `RadioNearbyAudibleDistance`, além de notificar bots no Host.
  - Chamado tanto em `HandleVoipPacket` (voz de aliados no Canal 3) quanto em `VoipController.OnOpusDataEncoded` (sua própria voz falando em um 2º R-12 — enquanto o aparelho em TX na sua mão permanece mudo).
  - Timeout de portadora em `UpdateRemoteRadioSquelchTimeouts()` e limpeza completa em `StopSession()`.

## Build
- ✅ **Build Release:** `0 Erros, 0 Avisos`.
