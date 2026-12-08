# 006 — walkie-talkie-radio-hideout — Code Review 04 (v1.8.7)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **As-Built revisado:** [006-walkie-talkie-radio-hideout-05-asbuild.md](./006-walkie-talkie-radio-hideout-05-asbuild.md)
- **Data:** 2026-12-07
- **Resultado:** 0 🔴 críticos · 0 🟠 altos · 0 🟡 médios · 1 🔵 baixo

---

## Achados

### CR-04-01 🔵 — Cache de ícones em disco (`GClass930.Path`)

- **Evidência:** `GClass930.cs:7` define o cache de ícones em `Path.Combine(Application.temporaryCachePath, "Icon Cache")` (`%LOCALAPPDATA%\Temp\Battlestate Games\EscapeFromTarkov\Icon Cache`).
- **Nota:** Como o EFT persiste os PNGs por hash de item, mudanças em `PreviewPivot.Icon.rotation` só passam a refletir na miniatura do inventário após limpar esse diretório (ou pelo botão *Clean Temp Files* do SPT Launcher) com o jogo fechado.

---

## Veredito

Build `v1.8.7` (0 erros / 0 avisos) aprovado para teste in-raid.
