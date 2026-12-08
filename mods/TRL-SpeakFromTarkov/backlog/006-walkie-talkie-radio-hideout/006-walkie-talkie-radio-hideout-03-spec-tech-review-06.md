# 006 — walkie-talkie-radio-hideout — Review Técnica 06 (Rodada 7 — v1.8.11)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Spec revisada:** [006-walkie-talkie-radio-hideout-02-spec-tech.md](./006-walkie-talkie-radio-hideout-02-spec-tech.md) (§9)
- **Data:** 2026-12-07
- **Resultado:** 0 🔴 bloqueadores · 1 🟡 ponto de atenção (mitigado)

---

## Achados

### PA-06-01 🟡 — Garantir que `CrossFade` nunca toque na `BASE_LAYER_INDEX` (locomoção)

- **Categoria:** B (Segurança de Animator)
- **Mitigação:** Na auto-descoberta de `_leftHandLayerIndex`, exigir sempre `layer > 0` (nunca `BASE_LAYER_INDEX = 0` nem `TP_WEAPON_LAYER_INDEX = 1`) e validar `0 < _leftHandLayerIndex < bodyAnimator.layerCount && _leftHandIdleStateHash != 0` antes de chamar `CrossFade`. Limpar `_bodyUnityAnimator`, `_leftHandLayerIndex` e `_leftHandIdleStateHash` em `ForceReset()` (`AP-01`).

---

## Veredito

0 🔴 abertos — liberado para `/code-mod` (`v1.8.11`).
