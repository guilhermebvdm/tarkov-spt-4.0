# 023 — Grupo A (Bugs Críticos da Auditoria 04) — Spec Funcional & Técnica

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Referências:** [relatorio-auditoria-codigo-04.md](../../docs/relatorio-auditoria-codigo-04.md) · [relatorio-conferencia-auditoria-codigo-04.md](../../docs/relatorio-conferencia-auditoria-codigo-04.md) (Grupo A, Decisão D3)
- **Status:** 🟡 Em progresso
- **Data:** 2026-12-08

---

## 1. Escopo Consolidado (Grupo A — Bugs)

1. **`AUD-04-01` + `AUD-04-11.1` (`Audio/RemoteSpeaker.cs`):**
   - Declarar `private volatile bool isEmergency2DMode = false;`.
   - Cachear `private Vector3 _cachedSpeakerPos = Vector3.zero;` em `Update()` e usar constante `private const float DefaultMinDistance = 2.0f;` (zero leitura de `transform.position` ou `audioSource.minDistance` na audio thread).
   - Em `OnAudioFilterRead`: calcular `bool is3D = !isEmergency2DMode && currentSpatialBlend > 0f;` e usar `is3D` nas 3 checagens (`listenerPos`, atenuação 3D e panning), garantindo que Canal 2 (Mortos), Canal 3 (Rádio) e Menu sejam 100% 2D sem atenuação até `(0,0,0)`.
2. **`AUD-04-15` + `CONF-04-01` (`Audio/MicrophoneCapturer.cs`, `Core/VoipController.cs`, `VOIPPlugin.cs`):**
   - Expor `public string? CurrentDevice => deviceName;` em `MicrophoneCapturer`.
   - Em `VoipController.OnMicrophoneChanged(string newDevice)`: guardar `bool wasRecording = capturer.IsRecording;`, chamar `StopCapture()`, e **só** reabrir se `wasRecording == true` (`CONF-04-01`).
   - Adicionar `VoipController.RestartCurrentMicrophoneIfRecording()`: só se `capturer != null && capturer.IsRecording`, para e reabre com `capturer.CurrentDevice` (`AUD-04-15`).
   - `VOIPPlugin.cs`: `RNNoiseLatency.SettingChanged` chama `RestartCurrentMicrophoneIfRecording()`.
3. **`AUD-04-02` (`UI/PlayerVolumeMixerHUD.cs`, `UI/SftSettingsModalView.cs`):**
   - Mover o throttle `FlushPendingSave()` em `PlayerVolumeMixerHUD.Update()` para fora de `if (IsOpen)`.
   - Tornar `internal static void FlushPendingSave()` e chamar em `SftSettingsModalView.OnDestroy()`.
4. **`AUD-04-04` + `AUD-04-05.1` + `AUD-04-05.2` (`Core/VoipController.cs`, `Radio/ObservedRadioHandController.cs`, `GameSessionPatcher.cs`):**
   - Em `SetGameStateChannel(false)`: chamar `UI.SftSettingsModalView.ForceCloseImmediate()` (`AUD-04-05.1`) e chamar `capturer?.StopCapture()` quando `UI.MenuVoipHUD.Instance == null || !UI.MenuVoipHUD.Instance.ConnectedChannelId.HasValue` (`AUD-04-04`, sem usar `EnableMenuCapture(false)`).
   - Em `ObservedRadioHandController`: adicionar `internal static void ResetStaticCounters() => _activeObservedCount = 0;` e chamar em `GameWorldDisposePatch.Prefix()` (`AUD-04-05.2`).

---

## 2. Critérios de Aceite

- [ ] Com 2 jogadores reais a > 100m do `(0,0,0)`, Canal 3 (Rádio), Canal 2 (Mortos) e Canal de Menu tocam em volume constante 2D sem atenuação/panning; Canal 0 continua 3D normal.
- [ ] Zero acesso a `transform.position` ou `audioSource.minDistance` dentro de `OnAudioFilterRead`.
- [ ] Trocar mic ou `RNNoiseLatency` no menu sem canal não acende o indicador de mic do Windows; em raid, mantém o mesmo microfone do EFT.
- [ ] Mover slider no Mixer `Alt + P` salva o JSON em até ~2s e ao fechar o modal.
- [ ] Sair da raid (ou hideout) sem canal de menu apaga o indicador de mic do Windows e fecha `Alt + P` se ainda aberto.
