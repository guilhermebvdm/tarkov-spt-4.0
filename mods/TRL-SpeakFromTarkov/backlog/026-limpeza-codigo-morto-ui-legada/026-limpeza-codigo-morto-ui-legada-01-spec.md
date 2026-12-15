# 026 — limpeza-codigo-morto-ui-legada — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Achados de origem:** Grupo C (Limpeza) da [conferência da auditoria 04](../../docs/relatorio-conferencia-auditoria-codigo-04.md): `AUD-04-06` a `AUD-04-09`, `AUD-04-03.1`, `AUD-04-03.4` (`RequestHandler.PostJsonAsync`) e **Decisão D1 (`CONF-04-02`) aprovada: remover as 4 entradas sem efeito do F12**.
- **Status:** ⚪ Backlog
- **Data:** 2026-12-08

---

## 1. Escopo

1. **Remover UI IMGUI legada substituída pelo painel `Alt + P` (`AUD-04-06`):**
   - Remover `UI/VoiceCalibrationHUD.cs` (472 linhas + 10 `Texture2D`) e sua instanciação em `VoipController.cs`.
   - Extrair a camada de dados/persistência estática de `UI/PlayerVolumeMixerHUD.cs` removendo toda a camada IMGUI (`OnGUI`, `DrawPlayerRow`, `GetRemoteRaidPlayers`, 8 `Texture2D`, 9 `GUIStyle`, `IsOpen`, `Toggle/Open/Close`).
2. **Remover `AudioSource` inativo e loop de `ClipCount` em `MicrophoneCapturer.cs` (`AUD-04-07`):**
   - Remover `_audioSource`, `OnAudioFilterRead()`, o loop de contagem de `ClipCount` por frame em `ProcessFrame()` e zerar `micClip = null` em `StopCapture()` (`AUD-04-03.1`).
   - Migrar `SftNetwork.BroadcastChannelAnnouncement` de `new HttpClient()` + `.Result` para `SPT.Common.Http.RequestHandler.PostJsonAsync("/sft/channels/announce", json)` (`AUD-04-03.4`).
   - **Decisão D1 (`CONF-04-02`):** remover do F12 as 4 configurações sem efeito (`RNNoise VAD Threshold`, `RNNoise Hold Time (ms)`, `Debug Logs`, `Max Audio Level Ceiling`).
3. **Remover campos, propriedades e métodos sem consumidor (`AUD-04-08` e `AUD-04-09`):**
   - `RadioSquelchPlayer._remoteCarrierActive` / `SetRemoteCarrierActive`.
   - `RemoteSpeaker._occlusionHits`, `SetRadioCarrierMixEnabled`, estatísticas não lidas (`UnderrunCount`, `FilterCalls`, `PacketsEnqueued`, `IsBuffering`, `BufferAvailable`, `GetRecentUnderruns`).
   - `VoipProcessor.botVoiceBridge`, `LastOpusBytes`; `AudioFilter`: `rnnoise_get_frame_size`, `_attackRate`, `_releaseRate`, `CloseThreshold`, `RNNoiseVADThreshold`, `RNNoiseGateHold`; `BotVoiceBridge.countResponding`; `WalkieTalkieHandController.IsRaised`.
   - `VOIPPlugin.EnableDebugLogs`, `MaxAudioLevel`; `VoipController.DelayedStartVoipCaptureCo`; `InRaidVoipHUD`: `CurrentChannel`, `_cyanTex`, `_peakMax`; `VoipHUD`: `fillTexture`, `whiteTexture`; `SftSettingsModalView._loudMin`.

---

## 2. Critérios de Aceite

- [ ] Nenhuma janela IMGUI legada (`VoiceCalibrationHUD` / `PlayerVolumeMixerHUD`) instanciada ou alocando texturas em memória.
- [ ] Zero avisos/erros de compilação e nenhuma alteração de comportamento visível para o jogador.
