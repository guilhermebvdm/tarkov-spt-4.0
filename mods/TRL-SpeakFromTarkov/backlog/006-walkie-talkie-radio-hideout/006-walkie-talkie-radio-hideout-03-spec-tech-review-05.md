# 006 — walkie-talkie-radio-hideout — Review Técnica 05 (Rodada 5 — v1.8.9)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Spec revisada:** [006-walkie-talkie-radio-hideout-02-spec-tech.md](./006-walkie-talkie-radio-hideout-02-spec-tech.md) (§8)
- **Data:** 2026-12-07
- **Resultado:** 0 🔴 bloqueadores · 2 🟡 pontos de atenção (mitigados)

---

## Achados

### PA-05-01 🟡 — Audio thread safety no `RadioSquelchPlayer.OnAudioFilterRead`

- **Categoria:** B (Threading / `csharp-mod-best-practices`)
- **Análise:** `PlayOpen()`, `PlayClose()` e `SetCarrierActive(bool)` são chamados na main thread, enquanto `OnAudioFilterRead` roda na audio thread.
- **Mitigação:** Usar `volatile` para `_carrierActive`, `_squelchVolume`, `_carrierStaticVolume`, e `Interlocked.Exchange` para `_activeClipId` (`0 = nenhum, 1 = open, 2 = close`) e `_playbackIndex = 0` — 100% lock-free e zero-alloc na audio thread.

### PA-05-02 🟡 — `AudioClip` dummy em loop precisa ser destruído em `OnDestroy` (`AUD-03-09`)

- **Categoria:** A (Lifecycle / `AP-01`)
- **Mitigação:** Guardar referência `_dummyClip` e chamar `Destroy(_dummyClip)` em `OnDestroy()`, além de cancelar timers de delay e setar `SetCarrierActive(false)` em `ResetRadioState()`.

---

## Veredito

0 🔴 abertos — liberado para `/code-mod` (`v1.8.9`).
