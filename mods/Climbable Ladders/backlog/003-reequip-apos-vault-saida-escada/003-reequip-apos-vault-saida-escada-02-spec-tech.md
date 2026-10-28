# 003 — reequip-apos-vault-saida-escada · Spec Técnica

**Mod:** Climbable Ladders
**Spec funcional:** [003-reequip-apos-vault-saida-escada-01-spec.md](003-reequip-apos-vault-saida-escada-01-spec.md)
**Data:** 2026-10-28

## 1. Contexto e Evidência Técnica

### 1.1 Causa-Raiz #1 — `DropPacket` reverso via `ObservedPlayerLadderController` (`ladders.fika`) + `EmptyHandsController` zumbi em `Class1262/Finished`

1. Quando o jogador local (`MainPlayer`) entra na escada e seu `EmptyHandsController` termina de nascer (`player.HandsIsEmpty == true`), `PlayerLadderController.LateUpdate()` (`mods/Climbable Ladders/modded/ladders.bep/PlayerLadderController.cs:169-175`) dispara `OnProceduralBodyCreate`, e `MainPlayerLadderControllerTracker` (`mods/Climbable Ladders/modded/ladders.fika/MainPlayerTracker.cs:38-47`) envia `LadderStatePacket(Enter, NetId = escalador)` para os pares remotos.
2. Na máquina remota, `FikaHandler.OnLadderStatePacketReceived` (`mods/Climbable Ladders/modded/ladders.fika/FikaHandler.cs:131`) adiciona `ObservedPlayerLadderController` ao `ObservedPlayer` do escalador e chama `Init(ladder)` (`mods/Climbable Ladders/modded/ladders.fika/ObservedPlayerLadderController.cs:29`), que executa:
   ```csharp
   player?.HideWeapon();
   ```
   E na saída da escada (`OnDestroy`, linha `72`):
   ```csharp
   player.RevealWeapon();
   ```
3. `ObservedPlayer` herda de `FikaPlayer` (`references/fika-plugin/Fika.Core/Main/Players/ObservedPlayer.cs:41`), e seu `CommonPacket.NetId` é inicializado com o `NetId` do jogador remoto (`ObservedPlayer.cs:219-222`).
4. `player.HideWeapon()` chama `ObservedPlayer.Proceed(true, callback, true)` (`ObservedPlayer.cs:622-625`) → `new Process<EmptyHandsController, IHandsController>(...).method_0(...)` (`references/eft-decompiled/Assembly-CSharp/EFT/Player.cs:22459-22526`). Em `Process.Execute()` (`Player.cs:22519-22525`), como `Item_0` é `null` e `HandsController.Item` nunca é `null` (`EmptyHandsController` usa `GClass3365`, `Player.cs:2272`), ele chama `Player_0.DropCurrentController(callback, fastDrop, null)`.
5. `ObservedPlayer` **não** sobrescreve `DropCurrentController`, portanto executa `FikaPlayer.DropCurrentController` (`references/fika-plugin/Fika.Core/Main/Players/FikaPlayer.cs:1047-1053`), que **envia um `CommonPacket` do tipo `ECommonSubPacketType.Drop` pela rede com `NetId = escalador` de volta para a máquina do escalador**!
6. Na máquina do escalador, `FikaServer.OnCommonPlayerPacketReceived` (`references/fika-plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:822-828`) ou `FikaClient.OnCommonPlayerPacketReceived` (`references/fika-plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:877-883`) resolve `_coopHandler.Players[packet.NetId]` para o próprio `MainPlayer` do escalador e executa `FikaPlayer.HandleDropPacket(false)` (`FikaPlayer.cs:1720-1724`):
   ```csharp
   public void HandleDropPacket(bool fastDrop)
   {
       base.DropCurrentController(delegate { }, fastDrop);
   }
   ```
7. Isso executa `EmptyHandsController.Drop(1f, delegate {})` (`Player.cs:2374-2392`) no `EmptyHandsController` do escalador **enquanto ele ainda está subindo a escada**:
   - Marca `EmptyHandsController.Destroyed = true` (`Player.cs:2376`).
   - Substitui `Class1258_0` (`CurrentHandsOperation`) por `Class1262` (`Player.cs:1975-2023`), cujo `Start()` conclui imediatamente (`State = EOperationState.Finished`, `Player.cs:2009`), mas **não** chama `DestroyController()` porque o callback de `HandleDropPacket` é vazio (`delegate {}`).
8. Quando o escalador sai da escada e `RestoreWeaponWhenReady` chama `player.TrySetLastEquippedWeapon(true, ...)` (`PlayerLadderController.cs:599`), `Process<FirearmController>.Execute()` (`Player.cs:22519-22525`) chama `EmptyHandsController.Drop(1f, method_2)`. Como `Class1258_0` já é `Class1262` no estado `Finished`, `Class1262.HideWeapon(method_2)` (`Player.cs:1993-1996`) apenas faz `Action_0 = Delegate.Combine(Action_0, method_2)` e **nunca invoca `method_2`**. `FastForward()` (`Player.cs:1998-2004`) também é no-op quando `State == EOperationState.Finished`. O processo fica eternamente em `ProcessStatus = EProcessStatus.Scheduled` (marco `M2`).

### 1.2 Causa-Raiz #2 — Espera da animação de saída pelo topo (`RestoreWeaponWhenReady`)

Em `PlayerLadderController.RestoreWeaponWhenReady` (`PlayerLadderController.cs:566-586`), o laço `while` é executado sincronamente no mesmo frame em que `OnDestroy()` iniciou a corrotina (antes de qualquer `yield return null`). Na saída pelo topo (`TryVaultAndExitLadder`), `player.MovementContext.TryVaulting()` acabou de ser chamado (`PlayerLadderController.cs:367`), mas o Animator e o `MovementContext` só entram em `vaulting=True` / `CurrentStateName = EPlayerState.ClimbUp` no frame seguinte. Assim, o `while` lê `isVaulting = false` no frame 0, sai com `elapsed = 0.00s`, espera 1 frame na linha `585` e dispara `TrySetLastEquippedWeapon` exatamente quando `ClimbUp` começa.

## 2. Solução Proposta

### 2.1 `mods/Climbable Ladders/modded/ladders.fika/ObservedPlayerLadderController.cs`
1. **Remover `player?.HideWeapon()` em `Init(Ladder ladder)` e `player.RevealWeapon()` em `OnDestroy()`:**
   - O `MainPlayer` do escalador já chama `player.HideWeapon()` em `Transition()` (`PlayerLadderController.cs:225`) e `player.TrySetLastEquippedWeapon()` em `RestoreWeaponWhenReady()` (`PlayerLadderController.cs:599`). O FIKA replica nativamente ambos os `ProceedPacket` para todos os `ObservedPlayer` remotos (`FikaPlayer.Proceed` → `ObservedPlayer.HandleProceedPacket`).
   - Jamais se deve chamar `HideWeapon()` ou `RevealWeapon()` diretamente em um `ObservedPlayer`, pois isso dispara `FikaPlayer.DropCurrentController` com o `NetId` do jogador observado.
2. **Guarda de vida em `LateUpdate()`:**
   - Verificar `if (body == null || player == null || player.HealthController == null || !player.HealthController.IsAlive) return;` antes de aplicar `body.Update(...)`.

### 2.2 `mods/Climbable Ladders/modded/ladders.bep/PlayerLadderController.cs`
1. **Defesa local em `EnsureHandsReadyForEquip(Player player)` contra `EmptyHandsController` zumbi (`Destroyed` ou `EOperationState.Finished`):**
   - Após `player.FastForwardCurrentOperations()`, verificar:
     ```csharp
     if (player.HandsController is Player.EmptyHandsController emptyHands &&
         (emptyHands.Destroyed || (emptyHands.CurrentHandsOperation != null && emptyHands.CurrentHandsOperation.State == Player.EOperationState.Finished)))
     {
         Plugin.Logger.LogWarning($"[PlayerLadderController] Destruindo EmptyHandsController já encerrado antes de equipar (Destroyed={emptyHands.Destroyed}, Op={emptyHands.CurrentHandsOperation?.GetType().Name}/{emptyHands.CurrentHandsOperation?.State}). [Hands-Diag:Ladders] fila={filaInicio}");
         player.DestroyController();
     }
     ```
   - `player.DestroyController()` (`Player.cs:31676-31688`) destrói o componente `EmptyHandsController` e define `player.HandsController = null`. Com `HandsController == null`, `Player.Process<T, R>.Execute()` (`Player.cs:22514-22518`) entra no caminho direto `if (Player_0.HandsController == null) { execute(); return; }`, criando o `FirearmController` (`M4`) sem passar por `DropCurrentController` (`M2`).
2. **Correção do timing de espera em `RestoreWeaponWhenReady(Player player, LadderHandsDiag diag)`:**
   - Mover `yield return null;` para **antes** do laço `while`, dando 1 frame para o `MovementContext`/Animator transicionar para `ClimbUp`/`ClimbOver`/`IsVaulting` após `TryVaulting()`.
   - No laço `while`, considerar em vaulting quando:
     ```csharp
     bool isVaulting = player.MovementContext != null &&
         (player.MovementContext.PlayerAnimatorGetIsVaulting()
          || player.CurrentStateName == EPlayerState.ClimbUp
          || player.CurrentStateName == EPlayerState.ClimbOver);
     ```
   - Se o laço aguardou (`elapsed > 0f`), dar 1 frame adicional (`yield return null;`) ao sair do laço para estabilizar a transição de saída do estado de subida.
   - Após a espera, abortar caso o jogador tenha reentrado em uma escada (`player.GetComponent<PlayerLadderController>() != null`) ou já tenha uma arma equipada (`player.HandsController != null && !player.HandsIsEmpty`).
3. **Remoção de alocação LINQ em `ForceResetToEmptyHands` e `EnsureHandsReadyForEquip`:**
   - Substituir `traderController.List_0.Where(x => x is GEventArgs10 || x is GEventArgs9).ToArray()` por iteração reversa (`for (int i = list.Count - 1; i >= 0; i--)`) sobre `traderController.List_0`.

## 3. Arquivos a Modificar

| Arquivo | Alteração |
|---|---|
| `mods/Climbable Ladders/modded/ladders.fika/ObservedPlayerLadderController.cs` | Remover `HideWeapon()` e `RevealWeapon()`; adicionar guarda de vida em `LateUpdate()` |
| `mods/Climbable Ladders/modded/ladders.bep/PlayerLadderController.cs` | Destruir `EmptyHandsController` zumbi em `EnsureHandsReadyForEquip`; corrigir espera em `RestoreWeaponWhenReady`; substituir LINQ em `List_0` por laço reverso |
| `mods/Climbable Ladders/modded/ladders.bep/Plugin.cs` e `tarkin.ladders.bep.csproj` | Bump SemVer `1.0.10` → `1.0.11` |
| `mods/Climbable Ladders/modded/ladders.fika/Plugin.cs` e `tarkin.ladders.fika.csproj` | Bump SemVer `1.1.3` → `1.1.4` |

