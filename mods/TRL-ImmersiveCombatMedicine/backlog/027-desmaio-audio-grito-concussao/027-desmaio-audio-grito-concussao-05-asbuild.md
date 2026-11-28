# 027 — Desmaio: áudio atrasado, sem grito, transição de visão e concussão ao acordar · As-Built

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [027-desmaio-audio-grito-concussao-01-spec.md](027-desmaio-audio-grito-concussao-01-spec.md)
**Spec técnica:** [027-desmaio-audio-grito-concussao-02-spec-tech.md](027-desmaio-audio-grito-concussao-02-spec-tech.md)
**Reviews técnicas:** [03-spec-tech-review-01](027-desmaio-audio-grito-concussao-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-12 (parcial; **sem teste em jogo**; compilado só em pasta temporária)

> Documentação pós-implementação. Entregue: concussão ao acordar (desmaio do ICM e revive), silêncio de toda voz de desmaiado/caído, atraso do áudio. Também entregue: 1 s de concussão visual antes de a tela escurecer ao desmaiar.

## Arquivos alterados

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `modded-V5/Patches/Trauma/TraumaWakeConcussion.cs` | Concussão `Wake` única (ApplyNative), confirmação pelo medidor, até 3 tentativas, idempotente, `SuppressNext` |
| CRIADO | `modded-V5/Patches/Trauma/FikaDownedPatches.cs` | Postfix de `FikaPlayer.ToggleDowned`: concussão no revive/queda real; `Prepare` sem FIKA |
| CRIADO | `modded-V5/Patches/Trauma/DownedVoicePatch.cs` | Prefix de `PhraseSpeakerClass.Play`: nenhuma fala de desmaiado/caído (jogador e bots) |
| MODIFICADO | `modded-V5/Patches/Trauma/ConcussionShockMeter.cs` | `Wake` sem zunido; ponte do ticket `Wake` (sem visão limpa antes da fonte nascer) |
| MODIFICADO | `modded-V5/TRLImmersiveCombatMedicinePlugin.cs` | 2 `ConfigEntry` novas; curva de áudio com atraso; `WakeLocalPlayer(forced)`; `Begin` no despertar |
| MODIFICADO | `modded-V5/Patches/Trauma/TraumaState.cs`, `TraumaFaint.cs` | `BlackoutAudioDelay` capturado na entrada e limpo no reset/despertar |
| MODIFICADO | `modded-V5/Patches/Trauma/ConcussionShockMeter.cs` (lead), `ConcussionPrototype.cs`, `PlayerGate.cs`, `TraumaFaint.cs` | Lead visual de desmaio (`StartFaintLead`, `FaintLeadActive`); protótipo o mostra com o jogador desmaiado e vivo; `IsFikaPlayer`; captura do lead e `DownedPendingAt` |
| MODIFICADO | `PROPRIEDADES.md` | `Blackout Audio Delay Seconds`, `Silence Downed Voice` e texto de `Wake Concussion Enabled` |

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-12 | Build parcial via `/code-mod` (027): voz, revive, atraso de áudio, despertar sem zunido |
| 2026-11-12 | Lead de 1 s de concussão visual antes de escurecer (`Blackout Blur Lead Seconds`); `ToggleDowned(true)` adiado com guardas |
