---
title: "031 — As-Built & Code Review — Áudio 3D Espacial do R-12 (v1.15.0)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 031 — As-Built & Code Review (`v1.15.0`)

## Mudanças aplicadas
- **Nível 1 (`WalkieTalkieHandController`, `RadioSquelchPlayer`, `RemoteSpeaker`, `SftNetwork`, `VoipController`):**
  - `GetLocalRadioAudioAnchor(Player)` retorna `_radioPropInstance.transform` (mão esquerda) quando sacado ou `PlayerBones.Pelvis.Original` (cintura, fallback `Spine1` / `Ribcage.Original`) quando guardado.
  - `RemoteSpeaker.SetRadioSpatialProfile(spatial3D: true, bypassOcclusion: true, minDist: 0.5f, maxDist: 6.0f)` ativa `spatialBlend = 0.85f` e panning 3D sem auto-oclusão do próprio corpo.
  - `RadioSquelchPlayer.UpdateSpatialAnchor(...)` ancora os bips e chiado no mesmo ponto 3D.
  - Espectador morto (Canal 2) e toggle `3D Spatial Radio Audio = false` mantêm fallback 2D limpo.
- **Nível 2 (`SftRadioStatePacket`, `ObservedRadioHandController`, `SftNetwork`):**
  - Adicionado `SftRadioStatePacket.StatePoweredOnStowed = 3` (100% compatível com o envelope atual) para sinalizar rádio ligado guardado na cintura.
  - Ouvinte vivo **sem rádio** busca o aliado próximo mais perto dentro de `RadioNearbyAudibleDistance` (default `7m`) com `HasPoweredRadio == true` e ancora o speaker na mão esquerda ou cintura (`Pelvis`) dele com `bypassOcclusion: false` (oclusão física por paredes ativa).
  - Ouvinte que já possui R-12 ligado ouve apenas do próprio aparelho (proteção anti-eco).

## Build & Trade-off
- ✅ **Build Release:** `0 Erros, 0 Avisos`.
- ⚠️ **Trade-off Nível 2:** Se dois aliados com rádio ligado estão perto de um terceiro sem rádio, o terceiro ouve a transmissão ancorada no aliado mais próximo (`FindClosestNearbyPoweredRadioAnchor`), evitando eco duplo e mantendo 1 speaker por remetente.
