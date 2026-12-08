# 006 — walkie-talkie-radio-hideout — Review Técnica 04 (Rodada 4 — v1.8.7)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Spec revisada:** [006-walkie-talkie-radio-hideout-02-spec-tech.md](./006-walkie-talkie-radio-hideout-02-spec-tech.md) (§7)
- **Data:** 2026-12-07
- **Resultado:** 0 🔴 bloqueadores · 1 🟡 ponto de atenção (mitigado)

---

## Achados

### PA-04-01 🟡 — Ambiguidade entre `ToggleHand(Item)` e `method_8(Item)` em `GClass2725`

- **Categoria:** A (Resolução Harmony / `AP-03`)
- **Evidência:** `GClass2725.cs:56` (`ToggleHand(Item)`) e `GClass2725.cs:128` (`method_8(Item)`) compartilham a mesma assinatura `(Item) -> void`.
- **Mitigação:** Filtrar explicitamente `m.Name != nameof(EFT.ItemInHandSubsystem.ILeftHandController.ToggleHand)` ao resolver o método em `typeof(GClass2725)`, garantindo match único e imune a renomeação ofuscada de `method_8`. Em caso de falha na busca, `TryEnablePatch` (`AP-09`) loga sem quebrar o plugin.

---

## Veredito

0 🔴 abertos — liberado para `/code-mod` (`v1.8.7`).
