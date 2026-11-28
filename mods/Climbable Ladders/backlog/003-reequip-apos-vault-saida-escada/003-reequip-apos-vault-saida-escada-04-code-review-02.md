# 003 — Reequipar após vault na saída da escada — Code Review 02

**Mod:** Climbable Ladders  
**Target:** `modded/` (commit `c2127c66`)  
**Revisor:** Claude  
**Status:** 🟡 Aprovado com teste obrigatório em raid  
**Data:** 2026-10-29  

## Aprovado
- `ObservedPlayerLadderController` (fika): não chama mais `HideWeapon()`/`RevealWeapon()` no jogador observado. Conferido: `Player.HideWeapon()` (`references/eft-decompiled/.../EFT/Player.cs:31713-31720`) chama `SetEmptyHands`, e no Fika o `FikaPlayer.DropCurrentController` (`references/fika-plugin/.../FikaPlayer.cs:1047-1053`; `mods/FIKA/modded-V4-teste-sync/.../FikaPlayer.cs:1153-1159`) envia `CommonPacket(Drop)` com o `NetId` do jogador; o `ObservedPlayer` não sobrescreve esse método. Ou seja, esconder a arma do observado mandava um "largar" de volta para quem estava escalando. Correção certa.
- `RestoreWeaponWhenReady`: espera 1 frame antes do laço, considera `ClimbUp`/`ClimbOver` como vault, cancela se reentrou em escada ou se as mãos já foram preenchidas (zerando `IsInBufferZone`).
- Laços de limpeza de eventos sem LINQ.

## RV-02-01 🟡 — Destruição forçada do `EmptyHandsController` encerrado
`PlayerLadderController.cs:600` (e `:540`): se o controle de mãos vazias já está `Destroyed` ou com operação `Finished`, chama `player.DestroyController()` antes de reequipar. A justificativa (callback que nunca é invocado em `Class1262.HideWeapon` com estado `Finished`) vem do diagnóstico do item 004 e é plausível, mas é uma ação forte.
**Teste:** sair da escada pelo topo (com vault) e pela base, várias vezes, solo e no Fika (host e convidado): a arma volta e a troca por tecla funciona.
