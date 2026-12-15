---
title: "043 — Regra Estrita de Salas + Reverb no Áudio Global do Jogo (Tiros/Passos)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 043 — reverb-regras-sala-e-audio-global-jogo — Spec & Revisão Técnica

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Versão alvo:** `1.22.0` (bump minor a partir de `1.21.0`)

---

## 1. Regra Estrita de Ativação por Sala (`RemoteSpeaker.ComputeRoomReverbProfile`)

1. `EXCLUDED` (lista manual F12) → `wet = 0` (vence sempre).
2. `FORCED` (lista manual F12) → ativa (`baseWet >= 0.28`).
3. `room.IsOutdoor` → `wet = 0`.
4. `IndoorBasement` (`(type & EAudioRoomTypeMask.IndoorBasement) != 0` ou `room.Name` contendo `"IndoorBasement"` case-insensitive) → `baseWet = 0.40, baseDecay = 0.72, baseDamp = 0.28`.
5. `IndoorIsolated` (`(type & EAudioRoomTypeMask.IndoorIsolated) != 0` ou `room.Name` contendo `"IndoorIsolated"` case-insensitive) → `baseWet = 0.34, baseDecay = 0.66, baseDamp = 0.28`.
6. Qualquer outro ambiente indoor **somente** se `room.RoomSize > 5000f` → `baseWet = 0.28, baseDecay = 0.64, baseDamp = 0.30`.
7. Todos os demais ambientes (`RoomSize <= 5000` e fora de `IndoorBasement`/`IndoorIsolated`) → `wet = 0` (`DRY`).

---

## 2. Reverb Global do Jogo (`Audio/GameWorldReverbFilter.cs`)

- **Ponto de ancoragem (`✅`):** `MonoBehaviourSingleton<BetterAudio>.Instance.AudioListener` (`BetterAudio.cs:600`).
- **Processamento:** `OnAudioFilterRead(float[] data, int channels)` aplica `BunkerConvolutionReverb` estéreo (`spectralSmear = 0`, `lateTailOnly = false` — IR completo com reflexões reais de concreto), respeitando `Dynamic Reverb Intensity`, `Dynamic Reverb Tail Size`, `Dynamic Reverb Tone` e o novo multiplicador `Game Audio Reverb Mix` (`0.0–1.5`, default `0.75`).
- **Soft-clipping na saída:** compressão suave acima de `±0.90` para tiros de alto calibre/explosões não cliparem.
- **Anti-duplicação (Voz de Outros Jogadores):** Quando `GameWorldReverbFilter.IsEffectivelyActive == true`, `RemoteSpeaker` (para voz 3D/R-12, `!WetOnlyReverb`) zera seu Schroeder interno (`_reverbTargetWet = 0f`), pois o `AudioSource` do `RemoteSpeaker` já passa pelo `AudioListener` e recebe exatamente o mesmo `BunkerConvolutionReverb` junto com tiros e passos (**zero duplicação**). O `WasapiSelfReverbEngine` sai direto pelo WASAPI do Windows (fora da Unity) e portanto também nunca é duplicado.
- **Limitação conhecida (`✅`):** Por atuar no `AudioListener` master da Unity, sons 2D que tocarem enquanto o jogador estiver dentro de um bunker (`IndoorBasement`/`IndoorIsolated`/`Size > 5000`) — como cliques de inventário — também passam pelo filtro. Fora dessas salas o bypass é 0% CPU e 100% seco.
