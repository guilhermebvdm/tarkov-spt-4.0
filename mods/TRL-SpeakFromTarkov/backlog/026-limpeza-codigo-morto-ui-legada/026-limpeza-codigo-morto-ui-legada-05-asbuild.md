---
title: "026 — As-Built — Grupo C: Limpeza de Código Morto, UI Legada e D1 (v1.14.1)"
date: 2026-12-08
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 026 — As-Built — Grupo C (`v1.14.1`)

## Resumo das Entregas
Implementado o **Grupo C (Limpeza de Código Morto, UI Legada, Recursos e Decisão D1)** na versão **v1.14.1** (`TRL-SpeakFromTarkov/modded-V4`):

| Achado | Arquivo(s) | Mudança aplicada |
| :--- | :--- | :--- |
| `AUD-04-06` | `UI/VoiceCalibrationHUD.cs` *(deletado)*, `UI/PlayerVolumeMixerHUD.cs`, `Core/VoipController.cs` | Removido `VoiceCalibrationHUD.cs` (472 linhas + 10 `Texture2D`); `PlayerVolumeMixerHUD` convertido em `static class` pura (sem `MonoBehaviour`/`OnGUI`/`Texture2D`/`GUIStyle`), com `TickAutoSave()` no `VoipController.Update()` e `FlushPendingSave()` no `Cleanup()`. |
| `AUD-04-07` + `AUD-04-03.1` | `Audio/MicrophoneCapturer.cs` | Removidos `[RequireComponent(typeof(AudioSource))]`, `_audioSource`, `OnAudioFilterRead`, `ClipCount` e loop de contagem por frame; `micClip = null` em `StopCapture()`. |
| `AUD-04-03.4` | `Network/SftNetwork.cs` | `BroadcastChannelAnnouncement` migrado de `new HttpClient()` + `.Result` para `await SPT.Common.Http.RequestHandler.PostJsonAsync("/sft/channels/announce", json)`. |
| `CONF-04-02` (D1) | `VOIPPlugin.cs`, `Audio/AudioFilter.cs`, `Audio/MicrophoneCapturer.cs` | Removidas as 4 entradas órfãs do F12 (`RNNoise VAD Threshold`, `RNNoise Hold Time (ms)`, `Debug Logs`, `Max Audio Level Ceiling`) e seus campos em `NoiseGateConfig`. |
| `AUD-04-08` + `AUD-04-09` | `RadioSquelchPlayer.cs`, `RemoteSpeaker.cs`, `VoipProcessor.cs`, `AudioFilter.cs`, `BotVoiceBridge.cs`, `WalkieTalkieHandController.cs`, `InRaidVoipHUD.cs`, `VoipHUD.cs`, `SftSettingsModalView.cs`, `VoipController.cs`, `SftNetwork.cs` | Removidos campos, propriedades, texturas e métodos sem consumidor (`_remoteCarrierActive`, `SetRemoteCarrierActive`, `_occlusionHits`, `SetRadioCarrierMixEnabled`, stats não lidas do `RemoteSpeaker`, `botVoiceBridge`, `LastOpusBytes`, `rnnoise_get_frame_size`, `_attackRate`, `_releaseRate`, `countResponding`, `IsRaised`, `CurrentChannel`/`_cyanTex`/`_peakMax`, `fillTexture`/`whiteTexture`, `_loudMin`, `DelayedStartVoipCaptureCo`). |
| Bump SemVer | `VOIPPlugin.cs`, `TRL-SpeakFromTarkov.csproj`, `Properties/AssemblyInfo.cs`, `UI/SftSettingsModalView.cs` | Versão sincronizada para `1.14.1` (`1.14.1.0`). |

## Validação de Build
- Comando: `dotnet build "mods/TRL-SpeakFromTarkov/modded-V4/TRL-SpeakFromTarkov.csproj" -c Release`
- Resultado: **0 Erros, 0 Avisos** (`2.10s`)
- Artefato: `mods/TRL-SpeakFromTarkov/modded-V4/bin/Release/TRL-SpeakFromTarkov.dll` (mantido isolado no workspace do mod).
