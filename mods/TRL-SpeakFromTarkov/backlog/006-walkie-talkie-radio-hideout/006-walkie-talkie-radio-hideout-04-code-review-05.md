# 006 — walkie-talkie-radio-hideout — Code Review 05 (v1.8.9)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **As-Built revisado:** [006-walkie-talkie-radio-hideout-05-asbuild.md](./006-walkie-talkie-radio-hideout-05-asbuild.md)
- **Data:** 2026-12-07
- **Resultado:** 0 🔴 críticos · 0 🟠 altos · 0 🟡 médios · 1 🔵 baixo

---

## Achados

### CR-05-01 🔵 — Sincronização do `SetCarrierActive` ao receber de aliados no Canal 3

- **Arquivo:** `modded-V4/Core/VoipController.cs:465`
- **Nota:** `SetCarrierActive(radioHeld)` está ativo para o transmissor local ao segurar o PTT. Para aliados recebendo no Canal 3, o `SftNetwork` já chama `PlayOpen()` / `PlayClose()` no início e fim da transmissão remota (que agora também tocam via `OnAudioFilterRead`); se desejar estender o piso de estática grave também na recepção remota, basta chamar `SetCarrierActive` no timeout de recepção do Canal 3 em uma próxima rodada.

---

## Veredito

Build `v1.8.9` (0 erros / 0 avisos) aprovado para teste in-raid.
