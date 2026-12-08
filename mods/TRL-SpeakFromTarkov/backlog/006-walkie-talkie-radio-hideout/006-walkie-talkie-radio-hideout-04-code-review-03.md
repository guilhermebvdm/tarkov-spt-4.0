# 006 — walkie-talkie-radio-hideout — Code Review 03 (v1.8.6)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **As-Built revisado:** [006-walkie-talkie-radio-hideout-05-asbuild.md](./006-walkie-talkie-radio-hideout-05-asbuild.md)
- **Data:** 2026-12-07
- **Resultado:** 0 🔴 críticos · 0 🟠 altos · 1 🟡 médio · 0 🔵 baixos

---

## Achados

### CR-03-01 🟡 — Eixo local de flexão dos dedos no rig humano do EFT

- **Arquivo:** `modded-V4/Radio/WalkieTalkieHandController.cs:115-140`
- **Análise:** A flexão das falanges aplica rotação em torno do eixo local Z (`Quaternion.Euler(0, 0, -curl * blend)`), que é o eixo padrão do rig Biped/Humanoid do EFT (`Base HumanLDigit*`). Caso no teste in-raid o polegar (`LDigit1*`) dobre em outro eixo local (comum em rigs Biped onde o polegar tem orientação rotacionada ~45°), basta ajustar o eixo do `Thumb Curl` com base na observação visual (o slider aceita valores positivos e negativos `-45°..+90°` para testar a direção imediatamente).

---

## Veredito

Build `v1.8.6` (0 erros / 0 avisos) aprovado para teste e calibração ao vivo no F12.
