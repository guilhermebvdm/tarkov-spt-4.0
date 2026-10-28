# 003 — reequip-apos-vault-saida-escada · Code Review 01

**Mod:** Climbable Ladders
**Spec técnica:** [003-reequip-apos-vault-saida-escada-02-spec-tech.md](003-reequip-apos-vault-saida-escada-02-spec-tech.md)
**As-Built:** [003-reequip-apos-vault-saida-escada-05-asbuild.md](003-reequip-apos-vault-saida-escada-05-asbuild.md)
**Data:** 2026-10-28
**Veredito:** APROVADO (0 Bloqueadores · 0 Fortes · 0 Médios · 0 Menores)

## 1. Verificação com `il-index` nas DLLs Compiladas (`Release`)

1. **`tarkin.ladders.fika.dll` (`1.1.4.0`):**
   - `il-index callees tarkin.ladders.fika.ObservedPlayerLadderController::Init` confirma que `EFT.Player::HideWeapon()` não é mais chamado (apenas `GetComponent<Player>`, `new ProceduralLadderBody` e `add_OnPlayerDead`).
   - `il-index callees tarkin.ladders.fika.ObservedPlayerLadderController::OnDestroy` confirma que `EFT.Player::RevealWeapon()` não é mais chamado (apenas `remove_OnPlayerDead` e `ProceduralLadderBody::Dispose()`).
   - `ObservedPlayerLadderController.LateUpdate()` verifica `body == null || player == null || player.HealthController == null || !player.HealthController.IsAlive` antes de atualizar o rig procedural.
2. **`tarkin.ladders.bep.dll` (`1.0.11.0`):**
   - `il-index callees tarkin.ladders.bep.PlayerLadderController::EnsureHandsReadyForEquip` confirma:
     - Chamada a `EFT.Player::DestroyController()` quando `EmptyHandsController` está em `Destroyed == true` ou `CurrentHandsOperation.State == EOperationState.Finished`.
     - Ausência total de `System.Linq.Enumerable::Where` e `ToArray` (substituídos por laço `for` reverso sobre `TraderControllerClass.List_0`).
   - `RestoreWeaponWhenReady` executa `yield return null` antes do laço `while`, checa `PlayerAnimatorGetIsVaulting() || CurrentStateName == EPlayerState.ClimbUp || CurrentStateName == EPlayerState.ClimbOver`, e cancela com segurança se o jogador morreu, reentrou em outra escada (`GetComponent<PlayerLadderController>() != null`) ou já equipou outra arma (`HandsController != null && !HandsIsEmpty`).

## 2. Checagem de Anti-Padrões SPT 4.0 (`docs/technical/spt-antipatterns.md`)

- **AP-01 / AP-02 (Ciclo de vida e eventos):** Todas as inscrições (`OnPlayerDead`, `OnPlayerLadderControllerInit`, `Patch_GameWorld_*`) possuem desinscrição simétrica em `OnDestroy`/`Dispose`.
- **AP-03 (Subclasses em patches):** Validado via `il-index overrides` que `FikaClientPhysical` não sobrescreve `CanClimb`/`CanVault`, e `ClientGameWorld`/`FikaHostGameWorld`/`FikaClientGameWorld` invocam `base.Dispose()`.
- **AP-04 (Alocações por frame):** Zero alocações em `Update`/`LateUpdate`; removidas alocações LINQ em `ForceResetToEmptyHands` e `EnsureHandsReadyForEquip`.

