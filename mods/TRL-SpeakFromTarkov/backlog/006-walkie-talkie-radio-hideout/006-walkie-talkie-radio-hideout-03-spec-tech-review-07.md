# 006 — walkie-talkie-radio-hideout — Review Técnica 07 (v1.9.0)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Spec revisada:** [006-walkie-talkie-radio-hideout-02-spec-tech.md](./006-walkie-talkie-radio-hideout-02-spec-tech.md) (§10)
- **Data:** 2026-12-07
- **Resultado:** 0 🔴 bloqueadores · 2 🟡 pontos de atenção (mitigados)

---

## Achados

### PA-07-01 🟡 — Conflito entre `Ctrl + CapsLock` (Power) e `CapsLock` puro (Tap/Hold)

- **Mitigação:** Em `VoipController.HandleKeys()`, checar `RadioPowerToggleKey` (`Ctrl + CapsLock`) **antes** do `CapsLock` puro e exigir que `LeftControl`/`RightControl` não estejam pressionados ao detectar o `CapsLock` puro (ou consumir o evento de `KeyDown` no frame do `Ctrl + CapsLock`).

### PA-07-02 🟡 — `ResetRadioState()` entre raids (`AP-01`)

- **Mitigação:** Limpar `_isRadioToggledInHand`, `_capsPressTime`, `_capsWasDown`, `_capsHoldTriggered` em `ResetRadioState()`, e restaurar `RadioEquipmentManager.IsRadioPoweredOn = true` ao iniciar/resetar raid para o jogador não começar a próxima raid com o rádio silenciosamente desligado.

---

## Veredito

0 🔴 abertos — liberado para `/code-mod` (`v1.9.0`).
