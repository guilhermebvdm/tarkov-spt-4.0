---
title: "023 — Code Review 01 — Grupo A: Bugs Críticos e Estabilidade (v1.13.1)"
date: 2026-12-08
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 023 — Code Review 01 — Grupo A (`v1.13.1`)

## Veredito
✅ **Aprovado com ressalvas menores (nenhum bloqueador)** — Build `Release` compilado com **0 erros / 0 avisos** (`TRL-SpeakFromTarkov.dll` em `modded-V4/bin/Release/`).

## Revisão ponto a ponto

### 1. `AUD-04-01` + `AUD-04-11.1` — `RemoteSpeaker.cs`
- ✅ `isEmergency2DMode` agora é `volatile bool` (`RemoteSpeaker.cs:296`), evitando leitura obsoleta na audio thread.
- ✅ `OnAudioFilterRead` calcula `bool is3D = !isEmergency2DMode && currentSpatialBlend > 0f;` (`RemoteSpeaker.cs:483`) e pula atenuação por distância e panning 3D em canais 2D (Rádio Canal 3, Mortos Canal 2 e Menu).
- ✅ Zero chamadas de Unity API na audio thread: `transform.position` é cacheado em `_cachedSpeakerPos` no `Update()` (`RemoteSpeaker.cs:316`) e `audioSource.minDistance` foi substituído pela constante `DefaultMinDistance = 2.0f` (`RemoteSpeaker.cs:140,192,491`).
- ⚠️ **Trade-off / risco residual:** `Vector3` tem 12 bytes (3 floats) e não é atômico em C#. Em teoria, uma escrita concorrente de `_cachedSpeakerPos` no `Update()` e leitura em `OnAudioFilterRead` pode causar *struct tearing* de 1 frame (~20ms) quando um jogador remoto se teletransporta. O mesmo padrão já era aceito para `_cachedListenerPos` / `_cachedListenerRight` desde `AUD-03-02`, pois usar `lock` na audio thread causaria *priority inversion* e estalos de áudio. Risco aceitável.

### 2. `AUD-04-15` + `CONF-04-01` — `MicrophoneCapturer.cs`, `VoipController.cs`, `VOIPPlugin.cs`
- ✅ `MicrophoneCapturer.CurrentDevice` (`MicrophoneCapturer.cs:38`) expõe o `deviceName` real ativo (ou `null` para dispositivo padrão do SO).
- ✅ `VoipController.OnMicrophoneChanged` (`VoipController.cs:288-298`) agora retorna sem fazer nada se `!capturer.IsRecording`, evitando ligar o microfone indevidamente no menu ocioso.
- ✅ `VoipController.RestartCurrentMicrophoneIfRecording()` (`VoipController.cs:304-312`) preserva o dispositivo real do EFT ao ajustar `RNNoiseLatency` no F12, resolvendo o truncamento de 40 caracteres de `MicrophoneDevice.Value`.
- ⚠️ **Observação:** Caso `capturer.CurrentDevice` seja `null` (fallback do SO), `capturer.CurrentDevice ?? GetEftMicrophone()` tenta novamente o microfone configurado no EFT antes de cair no fallback do SO. Comportamento desejável, mas se o microfone do EFT falhar repetidamente em todas as taxas, haverá log de fallback uma vez por ajuste de `RNNoiseLatency`.

### 3. `AUD-04-02` — `PlayerVolumeMixerHUD.cs`, `SftSettingsModalView.cs`
- ✅ Throttle de `FlushPendingSave()` movido para fora de `if (IsOpen)` em `PlayerVolumeMixerHUD.Update()` (`PlayerVolumeMixerHUD.cs:319-324`).
- ✅ `FlushPendingSave()` promovido a `internal static` (`PlayerVolumeMixerHUD.cs:146`) e invocado em `SftSettingsModalView.OnDestroy()` (`SftSettingsModalView.cs:191`).
- ⚠️ **Dependência temporária:** Enquanto `PlayerVolumeMixerHUD` legado ainda existir (antes do Grupo C / Item `026`), o throttle de 1s roda no `Update()` dele. Quando o componente legado for limpo no Item `026`, o throttle precisará ser migrado para `SftSettingsModalView` ou `VoipController` (já previsto no escopo do Item `026`).

### 4. `AUD-04-04` + `AUD-04-05.1` + `AUD-04-05.2` — `VoipController.cs`, `ObservedRadioHandController.cs`, `GameSessionPatcher.cs`
- ✅ `VoipController.SetGameStateChannel(false)` (`VoipController.cs:646-658`) fecha imediatamente `SftSettingsModalView.ForceCloseImmediate()` e encerra `capturer.StopCapture()` quando não há canal de menu conectado — sem chamar `EnableMenuCapture(false)` (evitando a armadilha do `GameWorld.Instantiated == true` durante o Prefix de `GameWorld.Dispose`).
- ✅ `ObservedRadioHandController.ResetStaticCounters()` (`ObservedRadioHandController.cs:29`) zera `_activeObservedCount` no `GameWorldDisposePatch.Prefix()` (`GameSessionPatcher.cs:213`).
- ⚠️ **Cenário de borda:** Se o jogador estava em um canal de Menu (`ConnectedChannelId.HasValue == true`) e entrou/saiu de raid (cenário raro pois o canal de menu fecha ao iniciar raid), o guard `inMenuChannel` preserva corretamente a captura do menu.
