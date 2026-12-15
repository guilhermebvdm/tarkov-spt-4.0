---
title: "026 — Code Review 01 — Grupo C: Limpeza de Código Morto, UI Legada e D1 (v1.14.1)"
date: 2026-12-08
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 026 — Code Review 01 — Grupo C (`v1.14.1`)

## Veredito
✅ **Aprovado com observação menor (nenhum bloqueador)** — Build `Release` compilado com **0 erros / 0 avisos** (`TRL-SpeakFromTarkov.dll` em `modded-V4/bin/Release/`).

## Revisão ponto a ponto

### 1. Remoção de UI IMGUI legada (`AUD-04-06`)
- ✅ `UI/VoiceCalibrationHUD.cs` (472 linhas + 10 `Texture2D`) removido do projeto e de `VoipController.cs`.
- ✅ `UI/PlayerVolumeMixerHUD.cs` convertido para `public static class` pura (zero `MonoBehaviour`, zero `OnGUI`, zero `Texture2D`/`GUIStyle`), mantendo 100% da persistência JSON e debounce.
- ✅ `PlayerVolumeMixerHUD.TickAutoSave()` ligado ao `VoipController.Update()` e `FlushPendingSave()` ligado ao `VoipController.Cleanup()` + `SftSettingsModalView.OnDestroy()`.

### 2. Recursos de microfone e HTTP (`AUD-04-07`, `AUD-04-03.1`, `AUD-04-03.4`)
- ✅ `MicrophoneCapturer.cs`: removidos `[RequireComponent(typeof(AudioSource))]`, `_audioSource`, `OnAudioFilterRead`, `ClipCount` e o loop de 1.920 iterações/frame em `ProcessFrame()`; `micClip = null` em `StopCapture()`.
- ✅ `SftNetwork.BroadcastChannelAnnouncement`: migrado de `new HttpClient()` + `.Result` para `await SPT.Common.Http.RequestHandler.PostJsonAsync("/sft/channels/announce", json)` dentro de `Task.Run(async () => ...)`.
- ⚠️ **Observação:** `RequestHandler.PostJsonAsync` retorna a string de resposta do servidor (que não é usada aqui). Caso o servidor SPT retorne erro HTTP, a exceção cai no `catch` com `LogErrorThrottled`, mantendo a mesma resiliência de antes sem vazamento de sockets.

### 3. Decisão D1 (`CONF-04-02`) e campos mortos (`AUD-04-08`, `AUD-04-09`)
- ✅ Removidas do F12 as 4 configurações sem efeito: `RNNoise VAD Threshold`, `RNNoise Hold Time (ms)`, `Debug Logs`, `Max Audio Level Ceiling`.
- ✅ Removidos os campos/propriedades/métodos sem consumidor em `RadioSquelchPlayer`, `RemoteSpeaker`, `VoipProcessor`, `AudioFilter`, `BotVoiceBridge`, `WalkieTalkieHandController`, `InRaidVoipHUD`, `VoipHUD`, `SftSettingsModalView` e `VoipController`.
- ⚠️ **Observação de `.cfg` existente:** Usuários que já possuíam `trl.speakfromtarkov.cfg` salvo verão as 4 chaves antigas marcadas como órfãs pelo BepInEx até o próximo save do ConfigManager (comportamento padrão e inofensivo do BepInEx).
