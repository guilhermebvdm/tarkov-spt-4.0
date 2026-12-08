# 006 — walkie-talkie-radio-hideout — Code Review 02 (v1.8.3)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **As-Built revisado:** [006-walkie-talkie-radio-hideout-05-asbuild.md](./006-walkie-talkie-radio-hideout-05-asbuild.md)
- **Data:** 2026-12-07
- **Resultado:** 0 🔴 críticos · 0 🟠 altos · 1 🟡 médio · 0 🔵 baixos

---

## Achados

### CR-02-01 🟡 — Verificação visual de timing do prop na mão esquerda

- **Arquivo:** `modded-V4/Radio/WalkieTalkieHandController.cs:72-80`
- **Análise:** Ao chamar `PlayerAnimator.SetUseLeftHand(true)`, o prop 3D do R-12 fica ativo imediatamente na `LeftPalm`. Como o `BodyAnimator` leva ~150–250ms para a mão soltar o guarda-mão e subir até a posição de visualização, pode haver um breve instante em que o rádio aparece na palma enquanto ela ainda está descendo do guarda-mão (antes de subir).
- **Ação:** Validar visualmente no teste in-raid; se incomodar, adicionar atraso curto (~120ms) ou vincular a visibilidade a `LEFT_HAND_WEIGHT` na próxima rodada.

---

## Veredito

Build `v1.8.3` (0 erros / 0 avisos) aprovado para teste in-raid.
