# 030 — bloqueio-protetivo-radio-maos-ocupadas — Spec Técnica

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Spec funcional:** [030-bloqueio-protetivo-radio-maos-ocupadas-01-spec.md](./030-bloqueio-protetivo-radio-maos-ocupadas-01-spec.md)
- **Data:** 2026-12-08

---

## 1. Guarda Unificada (`WalkieTalkieHandController.CanUseWalkieTalkie(Player player)`)

Substituir/promover `CanRaiseLeftHand(Player)` para `public static bool CanUseWalkieTalkie(Player? player)` com as seguintes verificações (`✅` provadas no `Assembly-CSharp` e `TRL-StancesAndMobility`):
1. **Vida e `MovementContext`:** `player != null && player.HealthController != null && player.HealthController.IsAlive`, `mc != null && mc.PlayerAnimator != null`.
2. **Flags de `MovementContext`:** bloqueia se `mc.LeftStanceEnabled || mc.IsSprintEnabled || mc.PlayerAnimatorGetIsVaulting() || mc.IsStationaryWeaponInHands || mc.IsInMountedState`.
3. **Estados `EPlayerState` (`Assembly-CSharp/EPlayerState.cs:1-39`):** bloqueia se `mc.CurrentState?.Name` for `Sprint`, `BreachDoor`, `DoorInteraction`, `Open`, `Close`, `Unlock`, `Approach`, `Loot`, `Pickup`, `Plant`, `Stationary`, `IdleWeaponMounting`, `BlindFire`, `ClimbOver`, `ClimbUp`, `VaultingFallDown` ou `VaultingLanding`.
4. **Climbable Ladders (`tarkin.ladders`, `TRL-StancesAndMobility/modded/StanceManager.cs:162`):** bloqueia se `player.gameObject.GetComponent("PlayerLadderController") != null`.
5. **Mãos ocupadas (`Player.cs:13593, 14499-14517, 17291, 19439` + `HandsStateGuard.cs:32`):**
   - `hands == null || hands.IsAiming || hands.IsInInteractionStrictCheck()`
   - `hands is Player.MedsController || hands is Player.QuickUseItemController || hands is Player.GrenadeController`
   - `hands.Item is EFT.InventoryLogic.MedsItemClass || hands.Item is EFT.InventoryLogic.FoodDrinkItemClass`
   - `hands is Player.FirearmController fc && (fc.IsInReloadOperation() || fc.IsInRemoveOperation() || fc.IsInSpawnOperation())`

## 2. Integração em `VoipController.HandleKeys()`

- Checar `CanUseWalkieTalkie(mainPlayer)` antes do processamento de `CapsLock` (exceto `Keep Radio Raised (Calibrate)` no F12).
- Se `!canUseRadio`: zerar `_isRadioToggledInHand`, `_capsWasDown`, `_capsHoldTriggered`, encerrar TX se `_wasRadioTxHeld` e chamar `radioHandController.SetRadioRaised(false)` — garantindo que nenhuma ação de mãos seja interrompida nem o rádio fique preso.
