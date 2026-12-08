# 006 — walkie-talkie-radio-hideout — Review Técnica 03 (Rodada 3 — v1.8.6)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Spec revisada:** [006-walkie-talkie-radio-hideout-02-spec-tech.md](./006-walkie-talkie-radio-hideout-02-spec-tech.md) (§6)
- **Data:** 2026-12-07
- **Resultado:** 0 🔴 bloqueadores · 2 🟡 pontos de atenção (mitigados na implementação)

---

## Achados

### PA-03-01 🟡 — Patch em `Player.VisualPass()` roda para todos os players/bots no mundo (hot path)

- **Categoria:** C (Performance / `AP-02`)
- **Evidência:** `Player.cs:26369` chama `VisualPass()` a cada frame para todos os players/bots vivos.
- **Mitigação obrigatória:**
  1. Primeira linha do Postfix: `if (!__instance.IsYourPlayer) return;` (`AP-02`).
  2. Segunda linha: leitura rápida de um `bool` estático (`WalkieTalkieHandController.HasActivePoseBlend`) — quando o rádio não está levantado, o Postfix sai em 2 comparações de campo (zero alocação, custo desprezível).

### PA-03-02 🟡 — `LForearm2`/`LForearm3` (ossos de twist do antebraço) entre `LForearm1` e `LeftPalm`

- **Categoria:** B (Hierarquia de Rig do EFT)
- **Análise:** No esqueleto humano do Tarkov, `LeftPalm.parent` pode ser `Base HumanLForearm3` (osso de twist) e não diretamente `LForearm1` (cotovelo). Se o 2-Bone IK usar `LeftPalm.parent` como cotovelo, o braço dobraria no pulso em vez do cotovelo!
- **Mitigação obrigatória:** Em `CacheLeftArmAndFingerBones(player)`, subir a cadeia de `parent` a partir de `LeftPalm` procurando pelos nomes canônicos `LForearm1` (cotovelo) e `LUpperarm` (ombro), garantindo que o 2-Bone IK sempre pivote no ombro e cotovelo reais.

---

## Veredito

Com as mitigações de **PA-03-01** e **PA-03-02**, 0 🔴 abertos — liberado para `/code-mod` (`v1.8.6`).
