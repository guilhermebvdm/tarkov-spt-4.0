# 030 — bloqueio-protetivo-radio-maos-ocupadas — Revisão Técnica 01

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Spec técnica:** [030-bloqueio-protetivo-radio-maos-ocupadas-02-spec-tech.md](./030-bloqueio-protetivo-radio-maos-ocupadas-02-spec-tech.md)
- **Data:** 2026-12-08

---

## Riscos e Mitigações

### [PA-30-01] `GetComponent("PlayerLadderController")` só quando necessário
- **Análise:** `GetComponent(string)` tem custo pequeno, mas `CanUseWalkieTalkie` roda em `HandleKeys()` todo frame em raid com R-12 equipado.
- **Mitigação:** Checar `PlayerLadderController` por último (após todas as checagens baratas de bool/enum) ou apenas quando o jogador realmente tentar usar o rádio / estiver com ele na mão (`_isRadioToggledInHand || capsHeldNow || _capsWasDown`). Assim o custo em idle é **zero**!

### [PA-30-02] `hands.IsInInteractionStrictCheck()` durante o próprio saque do rádio
- **Análise:** `PlayerAnimator.SetUseLeftHand(true)` atua na layer do `BodyAnimator` (mão esquerda), **não** na `LACTIONS_LAYER_INDEX` do `firearmsAnimator_0` (`Player.cs:13595`), portanto `IsInInteractionStrictCheck()` retorna `false` durante o uso normal do rádio e `true` durante abrir porta/pegar item/interações da arma.

## Veredito
**Aprovado para implementação** com `[PA-30-01]` aplicado.
