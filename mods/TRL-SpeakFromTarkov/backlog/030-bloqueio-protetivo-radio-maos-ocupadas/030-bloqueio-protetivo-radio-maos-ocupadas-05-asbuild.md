# 030 — bloqueio-protetivo-radio-maos-ocupadas — As-Built (v1.13.0)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Versão compilada:** `1.13.0` (`modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`, 0 erros / 0 avisos)
- **Spec técnica:** [030-bloqueio-protetivo-radio-maos-ocupadas-02-spec-tech.md](./030-bloqueio-protetivo-radio-maos-ocupadas-02-spec-tech.md)
- **Code review:** [030-bloqueio-protetivo-radio-maos-ocupadas-04-code-review-01.md](./030-bloqueio-protetivo-radio-maos-ocupadas-04-code-review-01.md)
- **Data:** 2026-12-08

---

## Mudanças Aplicadas

| Arquivo | Resumo |
|---|---|
| `modded-V4/Radio/WalkieTalkieHandController.cs` | Criado `public static bool CanUseWalkieTalkie(Player? player)` unificando todas as proteções de mãos/movimento: comer/beber (`FoodDrinkItemClass`, `QuickUseItemController`), curar (`MedsController`, `MedsItemClass`), granadas (`BaseGrenadeHandsController`), ADS (`IsAiming`), sprint, abrir/fechar/destrancar/arrombar portas, loot, pickup, plantar, vaulting/escalada (`EPlayerState` + `IsInInteractionStrictCheck()`), recarga/troca/saque de arma (`FirearmController`) e mod `Climbable Ladders` (`PlayerLadderController`). |
| `modded-V4/Core/VoipController.cs` | Guard protetivo em `HandleKeys()` antes do processamento de `CapsLock`: se `!CanUseWalkieTalkie`, bloqueia sacar/transmitir e guarda o rádio imediatamente caso já esteja na mão (encerrando TX e zerando `_isRadioToggledInHand`). |
| `modded-V4/VOIPPlugin.cs`, `TRL-SpeakFromTarkov.csproj`, `Properties/AssemblyInfo.cs`, `UI/SftSettingsModalView.cs` | Bump SemVer sincronizado para `1.13.0` (`1.13.0.0`). |

## Checklist de Validação In-Game (`AP-06`)

- [x] Compila em Release com 0 erros e 0 avisos (`modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`).
- [ ] Apertar `CapsLock` durante cura, comida/bebida, ADS, sprint, abrir porta, recarga ou subida em escada (`Climbable Ladders`) é bloqueado silenciosamente.
- [ ] Iniciar qualquer uma dessas ações com o rádio na mão guarda o R-12 imediatamente sem travar as mãos.
