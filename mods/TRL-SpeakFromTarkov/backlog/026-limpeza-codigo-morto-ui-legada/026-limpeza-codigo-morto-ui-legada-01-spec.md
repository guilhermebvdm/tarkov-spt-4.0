# 026 — limpeza-codigo-morto-ui-legada — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Achados de origem:** `AUD-04-06`, `AUD-04-07`, `AUD-04-08`, `AUD-04-09` ([relatorio-auditoria-codigo-04.md](../../docs/relatorio-auditoria-codigo-04.md))
- **Status:** ⚪ Backlog
- **Data:** 2026-12-08

---

## 1. Escopo

1. **Remover UI IMGUI legada substituída pelo painel `Alt + P` (`AUD-04-06`):**
   - Remover `UI/VoiceCalibrationHUD.cs` (472 linhas + 10 `Texture2D`) e sua instanciação em `VoipController.cs`.
   - Extrair a camada de dados/persistência estática de `UI/PlayerVolumeMixerHUD.cs` removendo toda a camada IMGUI (`OnGUI`, `DrawPlayerRow`, `GetRemoteRaidPlayers`, 8 `Texture2D`, 9 `GUIStyle`, `IsOpen`, `Toggle/Open/Close`).
2. **Remover `AudioSource` inativo e loop de `ClipCount` em `MicrophoneCapturer.cs` (`AUD-04-07`):**
   - Remover `_audioSource`, `OnAudioFilterRead()` e o loop de contagem de `ClipCount` por frame em `ProcessFrame()`.
3. **Remover campos, propriedades e métodos sem consumidor (`AUD-04-08` e `AUD-04-09`):**
   - `RadioSquelchPlayer._remoteCarrierActive` / `SetRemoteCarrierActive`.
   - `RemoteSpeaker._occlusionHits`, `SetRadioCarrierMixEnabled`, estatísticas não lidas (`UnderrunCount`, `FilterCalls`, `PacketsEnqueued`, `IsBuffering`, `BufferAvailable`, `GetRecentUnderruns`).
   - `VoipProcessor.botVoiceBridge`, `LastOpusBytes`; `AudioFilter`: `rnnoise_get_frame_size`, `_attackRate`, `_releaseRate`, `CloseThreshold`, `RNNoiseVADThreshold`, `RNNoiseGateHold`; `BotVoiceBridge.countResponding`; `WalkieTalkieHandController.IsRaised`.
   - `VOIPPlugin.EnableDebugLogs`, `MaxAudioLevel`; `VoipController.DelayedStartVoipCaptureCo`; `InRaidVoipHUD`: `CurrentChannel`, `_cyanTex`, `_peakMax`; `VoipHUD`: `fillTexture`, `whiteTexture`; `SftSettingsModalView._loudMin`.

---

## 2. Critérios de Aceite

- [ ] Nenhuma janela IMGUI legada (`VoiceCalibrationHUD` / `PlayerVolumeMixerHUD`) instanciada ou alocando texturas em memória.
- [ ] Zero avisos/erros de compilação e nenhuma alteração de comportamento visível para o jogador.
