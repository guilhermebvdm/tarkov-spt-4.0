---
title: "023 — As-Built — Grupo A: Bugs Críticos e Estabilidade (v1.13.1)"
date: 2026-12-08
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 023 — As-Built — Grupo A (`v1.13.1`)

## Resumo das Entregas
Implementado o **Grupo A (Bugs Críticos e Estabilidade)** na versão **v1.13.1** (`TRL-SpeakFromTarkov/modded-V4`):

| Achado | Arquivo(s) | Mudança aplicada |
| :--- | :--- | :--- |
| `AUD-04-01` + `AUD-04-11.1` | `Audio/RemoteSpeaker.cs` | `isEmergency2DMode` marcado como `volatile`; `_cachedSpeakerPos` atualizado no `Update()` (main thread); `DefaultMinDistance = 2.0f`; `OnAudioFilterRead` usa `bool is3D = !isEmergency2DMode && currentSpatialBlend > 0f` e zero chamadas à Unity API. |
| `AUD-04-15` + `CONF-04-01` | `Audio/MicrophoneCapturer.cs`, `Core/VoipController.cs`, `VOIPPlugin.cs` | Exposto `CurrentDevice`; `OnMicrophoneChanged` só reinicia se `IsRecording`; adicionado `RestartCurrentMicrophoneIfRecording()` chamado em `RNNoiseLatency.SettingChanged`. |
| `AUD-04-02` | `UI/PlayerVolumeMixerHUD.cs`, `UI/SftSettingsModalView.cs` | Throttle de `FlushPendingSave()` movido para fora de `if (IsOpen)`; método tornado `internal static` e chamado em `SftSettingsModalView.OnDestroy()`. |
| `AUD-04-04` + `AUD-04-05.1` | `Core/VoipController.cs` | Em `SetGameStateChannel(false)`: chama `SftSettingsModalView.ForceCloseImmediate()` e `capturer.StopCapture()` quando não há canal de menu conectado. |
| `AUD-04-05.2` | `Radio/ObservedRadioHandController.cs`, `GameSessionPatcher.cs` | Adicionado `ResetStaticCounters()` e invocado em `GameWorldDisposePatch.Prefix()`. |
| Bump SemVer | `VOIPPlugin.cs`, `TRL-SpeakFromTarkov.csproj`, `Properties/AssemblyInfo.cs`, `UI/SftSettingsModalView.cs` | Versão sincronizada para `1.13.1` (`1.13.1.0`). |

## Validação de Build
- Comando: `dotnet build "mods/TRL-SpeakFromTarkov/modded-V4/TRL-SpeakFromTarkov.csproj" -c Release`
- Resultado: **0 Erros, 0 Avisos** (`3.26s`)
- Artefato: `mods/TRL-SpeakFromTarkov/modded-V4/bin/Release/TRL-SpeakFromTarkov.dll` (mantido isolado no workspace do mod).
