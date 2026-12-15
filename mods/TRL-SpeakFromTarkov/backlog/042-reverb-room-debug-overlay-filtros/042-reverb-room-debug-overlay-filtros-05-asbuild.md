---
title: "042 — As-Built & Code Review: Overlay de Salas + Filtros de Reverb (v1.20.0)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 042 — reverb-room-debug-overlay-filtros — As-Built & Code Review (`v1.20.0`)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Versão compilada:** `1.20.0` (`0 erros / 0 avisos`, build isolada em `modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`)

---

## 1. Arquivos Alterados

- `modded-V4/Audio/RemoteSpeaker.cs`:
  - Cache zero-GC para listas CSV de filtros (`SyncRoomNameFilters`, `ParseCsvTokens`, `MatchesAnyToken`).
  - Prioridade em `ComputeRoomReverbProfile`: `EXCLUDED` (vence sempre) > `FORCED` (força piso `0.28 / 0.62 / 0.30` mesmo em salas pequenas/outdoor) > flags `EAudioRoomTypeMask` + `RoomSize`.
  - Struct `ReverbRoomDebugInfo` + `LastRoomDebugInfo` + `RefreshRoomDebugSnapshot()` (populado apenas quando `ShowReverbRoomDebugOverlay` está ligado).
- `modded-V4/UI/VoipHUD.cs`:
  - `DrawReverbRoomOverlay(float yPos)` independente de `EnableDebugVoipHUD`, `GUIStyle` cacheado, atualização throttled a cada `0.20s` (zero alocação em `Repaint` contínuo).
- `modded-V4/VOIPPlugin.cs`, `TRL-SpeakFromTarkov.csproj`, `Properties/AssemblyInfo.cs`:
  - Novas configs em `"Network & 3D Audio"`: `Show Reverb Room Debug Overlay`, `Reverb Excluded Room Names`, `Reverb Forced Room Names`.
  - Bump SemVer `1.19.0` → `1.20.0`.

## 2. Code Review Crítico

- **[CR-01] 🟢 `room.Type.ToString()` aloca string somente quando `ShowReverbRoomDebugOverlay == true` (1× a cada `0.20s`):** aceitável em modo debug; quando desligado (`default: false`), o custo de alocação é `0`.
- **[CR-02] 🟢 Substring match *case-insensitive*:** termos curtos demais (ex.: `"a"` ou `"in"`) em `Excluded`/`Forced` podem casar com muitas salas. Orientar o usuário a usar trechos específicos do `Name` mostrado no overlay (ex.: `dorm`, `bunker_d2`, `office`).
- **Bloqueios 🔴:** 0.
