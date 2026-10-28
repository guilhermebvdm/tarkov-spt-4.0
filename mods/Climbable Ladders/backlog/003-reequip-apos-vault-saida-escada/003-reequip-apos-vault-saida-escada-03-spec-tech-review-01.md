# 003 — reequip-apos-vault-saida-escada · Review Técnica 01

**Mod:** Climbable Ladders
**Spec técnica:** [003-reequip-apos-vault-saida-escada-02-spec-tech.md](003-reequip-apos-vault-saida-escada-02-spec-tech.md)
**Data:** 2026-10-28
**Veredito:** APROVADA COM RESSALVAS (incorporadas na implementação)

## 1. Análise Crítica e Riscos Avaliados

### PA-01-01 — Impacto visual em 3ª pessoa ao remover `HideWeapon()`/`RevealWeapon()` de `ObservedPlayerLadderController`
- **Questionamento:** Remover `player?.HideWeapon()` e `player.RevealWeapon()` em `ObservedPlayerLadderController` faria o clone remoto (`ObservedPlayer`) segurar a arma no ar enquanto sobe a escada?
- **Verificação no código (`Fika.Core` + `ladders.bep`):**
  1. No jogador que sobe (`MainPlayer`), `PlayerLadderController.Transition` (`PlayerLadderController.cs:225`) chama `player.HideWeapon()`, que executa `FikaPlayer.Proceed(true, ...)` (`FikaPlayer.cs:962-975`) e envia `ProceedPacket(EmptyHands)` pela rede para todos os pares. Além disso, `PlayerLadderController.LateUpdate()` (`PlayerLadderController.cs:169-172`) **só cria o `ProceduralLadderBody` (e portanto só envia `LadderStatePacket(Enter)` via `MainPlayerTracker.cs:38-47`) depois que `player.HandsIsEmpty` já é `true`**!
  2. Ou seja, quando `ObservedPlayerLadderController.Init` roda no par remoto, o `ProceedPacket(EmptyHands)` legítimo do escalador já foi enviado e processado pelo `ObservedPlayer.HandleProceedPacket`.
  3. Ademais, `ProceduralLadderBody` (`ProceduralLadderBody.cs:38, 128-145`) aplica IK procedural diretamente nos ossos dos braços e mãos em `LateUpdate` com `[DefaultExecutionOrder(100)]`.
  4. Na saída da escada, `MainPlayer` chama `TrySetLastEquippedWeapon`, que envia o `ProceedPacket` da arma para o `ObservedPlayer`.
- **Conclusão:** A chamada em `ObservedPlayerLadderController` era redundante e nociva (causava o `DropPacket` reverso com o `NetId` do escalador). Remoção segura.

### PA-01-02 — Efeito de `player.DestroyController()` sobre `LadderHandsDiag` e sobre `Player.Process<T, R>.Execute()`
- **Questionamento:** Se `EnsureHandsReadyForEquip` chamar `player.DestroyController()` quando `EmptyHandsController` estiver em `Destroyed == true` ou `EOperationState.Finished`, `player.HandsController` passará a ser `null` antes de `diag?.BeforeReequip()` e `player.TrySetLastEquippedWeapon(...)`. Isso quebra `LadderHandsDiag` ou `Process.Execute()`?
- **Verificação no código (`Assembly-CSharp/EFT/Player.cs` e `LadderHandsDiag.cs`):**
  1. Em `Player.Process<T, R>.Execute()` (`Player.cs:22514-22518`):
     ```csharp
     if (Player_0.HandsController == null)
     {
         execute();
         return;
     }
     ```
     Quando `HandsController == null`, `Process.Execute()` chama `execute()` imediatamente (que chama `method_4` → `CreateController`), criando o `FirearmController` de forma síncrona sem precisar de `DropCurrentController`.
  2. Em `LadderHandsDiag.cs`: `BeforeReequip()` grava `oldHands = null`. No primeiro `Step()`, `cur` já é o `FirearmController` recém-criado (`!ReferenceEquals(cur, oldHands)`), marcando `M3` e `M4`, e quando o callback chega marca `M5` (listando `M2(pulado)`) e `M6`. Nenhuma `NullReferenceException` ocorre porque `ReadOp(null, ...)` faz safe-cast `(hands as ItemHandsController)?.CurrentHandsOperation`.
- **Conclusão:** Seguro e compatível com o observador de diagnóstico do item 004.

### PA-01-03 — Checagem de reentrada em escada durante `RestoreWeaponWhenReady`
- **Questionamento:** Como `RestoreWeaponWhenReady` é iniciada dentro de `PlayerLadderController.OnDestroy()`, no frame 0 o componente `PlayerLadderController` que está sendo destruído ainda retorna não-nulo em `player.GetComponent<PlayerLadderController>()` até o fim do frame do Unity.
- **Mitigação:** Como o `yield return null;` inicial ocorre **antes** do laço `while`, qualquer checagem `player.GetComponent<PlayerLadderController>() != null` feita **após** o primeiro `yield return null` já enxerga o componente antigo destruído; se retornar não-nulo após o `yield return null`, é garantidamente uma **nova** instância de `PlayerLadderController` (reentrada em escada).

