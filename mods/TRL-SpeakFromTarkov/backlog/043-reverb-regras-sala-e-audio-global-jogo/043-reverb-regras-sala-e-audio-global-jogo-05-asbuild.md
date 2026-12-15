---
title: "043 — As-Built & Code Review: Regra Estrita de Salas + GameWorldReverbFilter (v1.22.0)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 043 — reverb-regras-sala-e-audio-global-jogo — As-Built (`v1.22.0`)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Versão compilada:** `1.22.1` (`0 erros / 0 avisos`, build isolada em `modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`) — *fix: `BetterAudio.AudioListener` fica `null` no EFT 0.16.9 (`BetterAudio.cs:448`); resolvido usando `Singleton<EFT.AudioListenerConsistencyManager>.Instance` (`BetterAudio.cs:1146`) com fallbacks + indicador `WorldFX: ON/OFF` no overlay*

---

## 1. Alterações

- [`RemoteSpeaker.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/Audio/RemoteSpeaker.cs):
  - Regra estrita em `ComputeRoomReverbProfile`: ativa apenas para `IndoorBasement`, `IndoorIsolated` (por flag `EAudioRoomTypeMask` ou substring no `room.Name`) ou qualquer outro ambiente indoor apenas quando `RoomSize > 5000`. Todos os demais ambientes ficam secos (`wet = 0`), mantendo prioridade dos filtros manuais `Excluded` / `Forced` do F12.
  - Anti-duplicação: quando `GameWorldReverbFilter.IsEffectivelyActive` está ativo, zera `_reverbTargetWet` em `RemoteSpeaker` (`!WetOnlyReverb`) para a voz 3D dos outros jogadores não receber reverb duas vezes.
- [`GameWorldReverbFilter.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/Audio/GameWorldReverbFilter.cs) *(novo)*:
  - Anexado ao `BetterAudio.AudioListener` em raid pelo `VoipController`, aplica o mesmo `BunkerConvolutionReverb` estéreo (com `Tail Size`, `Tone` e `Game Audio Reverb Mix`) a 100% do áudio do jogo (tiros, passos, explosões, ambiente e voz 3D), com soft-clipping suave acima de `±0.90` e bypass de 0% CPU fora das salas ativas.
- [`VoipController.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/Core/VoipController.cs):
  - `SyncGameWorldReverbAttachment()` anexa/atualiza o componente no `AudioListener` ativo e destrói limpo em `Cleanup()` / fora de raid.
- [`VOIPPlugin.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/VOIPPlugin.cs):
  - Novas opções em `"Network & 3D Audio"`: `Apply Reverb to Game Audio (Shots/Steps)` (`bool`, default `true`) e `Game Audio Reverb Mix` (`0.0–1.5`, default `0.75`).
  - Bump SemVer `1.21.0` → `1.22.0` sincronizado em `.csproj` e `AssemblyInfo.cs`.
