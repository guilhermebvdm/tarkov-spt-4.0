# 030 — bloqueio-protetivo-radio-maos-ocupadas — Code Review 01

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Build avaliada:** `v1.13.0` (`modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`, 0 erros / 0 avisos)
- **Data:** 2026-12-08

---

## Verificações

- ✅ **Cobertura completa em `WalkieTalkieHandController.CanUseWalkieTalkie`:** cobre vida/morte, `MovementContext` (sprint, left stance, vaulting, arma estacionária/montada), 17 estados `EPlayerState` (portas, arrombar, destrancar, loot, pegar item, plantar, escalada, blind fire), `MedsController`, `QuickUseItemController`, `BaseGrenadeHandsController`, `MedsItemClass`, `FoodDrinkItemClass`, `IsInInteractionStrictCheck()`, recarga/remoção/spawn de arma e `PlayerLadderController` (`Climbable Ladders`).
- ✅ **Mitigação `PA-30-01`:** `CanUseWalkieTalkie` só é invocado em `VoipController.HandleKeys` quando há rádio na mão, TX ativa ou aperto de `CapsLock`, mantendo custo zero em idle.
- ✅ **Bloqueio bidirecional:** impede sacar/transmitir durante ação de mãos em andamento e guarda o rádio imediatamente (encerrando TX e zerando `_isRadioToggledInHand`) se uma ação começar com o rádio já na mão.

## Veredito
**Aprovado** para validação in-game (`v1.13.0`).
