---
title: "036 — Isolamento Total entre Bússola Vanilla e Walkie-Talkie R-12 (v1.16.2)"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 036 — isolamento-bussola-radio — Spec & As-Built (`v1.16.2`)

## Problema (`✅` provado)
Em `GClass2725.cs:107-134`, quando o jogador usava a bússola e a guardava, o campo interno `Item_0` continuava apontando para a bússola. Ao sacar o Walkie-Talkie R-12 em seguida, `SetUseLeftHand(true)` disparava `OnTakeEvent` e o `GClass2725` instanciava a bússola em cima do R-12 na mão esquerda.

## Solução aplicada (`v1.16.2`)
- `GameSessionPatcher.cs` (`LeftHandControllerNullItemPatch.Prefix`): bloqueia `GClass2725.method_8(Item)` sempre que `WalkieTalkieHandController.IsLocalRadioInHand || WalkieTalkieHandController.IsHalfPowerAnimActive`, impedindo que a bússola (ou qualquer item nativo em cache) seja instanciada junto com o R-12.
- `WalkieTalkieHandController.cs`:
  - Expõe `IsHalfPowerAnimActive` e atualiza `IsLocalRadioInHand = true` **antes** de chamar `SetUseLeftHand(true)`.
  - Em `CanUseWalkieTalkie(Player)`: bloqueia sacar o R-12 enquanto `player.LeftHandController.IsUsing == true` (ex.: bússola aberta na mão).
  - Restaura `REMOVE_LEFT_HAND_SPEED_FLOAT_HASH = 1.0f` ao guardar o rádio.
