# 029 — otimizacoes-rede-caches-mic-truncado — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Achados de origem:** `AUD-04-12`, `AUD-04-13`, `AUD-04-14` e `AUD-04-15` ([relatorio-auditoria-codigo-04.md](../../docs/relatorio-auditoria-codigo-04.md))
- **Status:** ⚪ Backlog
- **Data:** 2026-12-08

---

## 1. Escopo

1. **Otimizações no hot path de rede (`AUD-04-12`, `Network/SftNetwork.cs`):**
   - Reutilizar `senderPlayer` no Canal 0 (eliminar busca dupla por pacote).
   - Usar um `Dictionary<string, RemoteSpeaker> _radioSpeakers` separado para o Canal 3 (eliminar alocação de string `$"{profileId}_radio"` em 50 pacotes/s).
   - Aplicar `SetEmergency2DMode`/`SetRadioProfile`/`SetVolume` apenas na criação do speaker ou mudança de estado/volume.
   - Trocar LINQ `FirstOrDefault` por `foreach` em `OnReceiveRadioState`.
2. **Caches de componentes e early-return em IK/HUD (`AUD-04-13`):**
   - `GameSessionPatcher.cs` / `ObservedRadioHandController.cs`: substituir `GetComponent<ObservedRadioHandController>()` todo frame em `ObservedRadioHandPosePatch` por um dicionário estático `Dictionary<ObservedPlayer, ObservedRadioHandController>`.
   - `WalkieTalkieHandController.cs` e `ObservedRadioHandController.cs`: early-return em `Update()` quando ociosos e cachear `Camera.main` 1x por frame em `ApplyLeftHandPoseOverride`.
   - `UI/InRaidVoipHUD.cs`: cachear `_battleStanceRect` uma vez ao encontrar `BattleStancePanel` e evitar `FindObjectsOfType<MonoBehaviour>()`.
3. **Eliminação de recomputações redundantes (`AUD-04-14`):**
   - Passar o RMS já calculado pelo `AudioFilter` para o `VoipProcessor` (evitar até 3x `GetRMS` no mesmo frame).
   - Cachear `_isHideoutGameWorld` 1x ao entrar na raid em `Core/VoipController.cs` (evitar `GetType().Name.IndexOf("Hideout")` todo frame).
4. **Fix do nome truncado de microfone (`AUD-04-15`):**
   - `VOIPPlugin.cs:503-509`: em `RNNoiseLatency.SettingChanged`, passar `GetSelectedMicrophone()` em vez de `MicrophoneDevice.Value` (que pode estar truncado em 40 caracteres).

---

## 2. Critérios de Aceite

- [ ] Zero alocação de string no Canal 3 em `SftNetwork.HandleVoipPacket` e busca única de `senderPlayer` no Canal 0.
- [ ] Zero `GetComponent` por frame em `ObservedRadioHandPosePatch` e `InRaidVoipHUD`.
- [ ] Alterar `RNNoiseLatency` no F12 reabre o microfone corretamente mesmo quando o nome do dispositivo ultrapassa 40 caracteres.
