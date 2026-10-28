# 003 — reequip-apos-vault-saida-escada

**Mod:** Climbable Ladders
**Status:** Em andamento (desbloqueado pelo diagnóstico conclusivo do item 004 + auditoria `il-index`)
**Criado:** 2026-10-27

## Visão geral

Ao sair de uma escada, o mod deve devolver a última arma equipada sem travar as mãos do jogador (seja em single-player ou em coop FIKA, tanto no Host quanto no Convidado). O diagnóstico do item 004 combinado com a inspeção via `il-index` (`Assembly-CSharp.dll`, `Fika.Core.dll` e `tarkin.ladders.{bep,fika,shared}.dll`) comprovou **duas causas-raiz** para o bug das mãos travadas:

1. **Causa-raiz #1 (Principal em Coop FIKA — `DropPacket` reverso de `ObservedPlayerLadderController` + `EmptyHandsController` morto em `Class1262/Finished`):**
   - `ObservedPlayerLadderController.Init` e `OnDestroy` chamavam `player?.HideWeapon()` e `player.RevealWeapon()` diretamente no `ObservedPlayer` remoto. Como `ObservedPlayer` herda de `FikaPlayer` e possui o `NetId` do escalador, chamar `HideWeapon()`/`RevealWeapon()` nele executava `FikaPlayer.DropCurrentController`, enviando pela rede um `CommonPacket(Drop)` falsificado com o `NetId` do próprio escalador de volta para a máquina do escalador.
   - Esse `DropPacket` reverso executava `FikaPlayer.HandleDropPacket(false)` no `MainPlayer` do escalador enquanto ele subia a escada, marcando seu `EmptyHandsController` como `Destroyed = true` e encerrando sua operação `Class1262` (`State = Finished`) sem destruir o componente.
   - Ao sair da escada, `TrySetLastEquippedWeapon` chamava `EmptyHandsController.Drop(1f, callback)` sobre a `Class1262` já `Finished`, cujo `HideWeapon(callback)` apenas registra o delegate sem nunca invocá-lo (`M2` nunca avança para `M3`, prendendo `ProcessStatus = Scheduled`).
2. **Causa-raiz #2 (Timing na saída pelo topo — `RestoreWeaponWhenReady`):**
   - Em `RestoreWeaponWhenReady`, o laço `while` que verifica `PlayerAnimatorGetIsVaulting()` executava no mesmo frame de `OnDestroy()` (antes de qualquer `yield return null`), quando a transição para `ClimbUp`/`Vault` ainda não havia sido processada pelo Animator (`vaulting=False estado=Idle`). O laço saía imediatamente (`espera=0.00s`) e disparava `TrySetLastEquippedWeapon` no frame seguinte bem no início de `ClimbUp` (`vaulting=True estado=ClimbUp`).

Além das duas correções acima, a auditoria estrutural via `il-index` identificou duas melhorias seguras de qualidade/performance sem alterar o comportamento do mod:
- Remoção de alocações LINQ (`.Where(...).ToArray()`) em `ForceResetToEmptyHands` e `EnsureHandsReadyForEquip` ao limpar `traderController.List_0`.
- Guarda de vida (`player != null && player.HealthController != null && player.HealthController.IsAlive`) em `ObservedPlayerLadderController.LateUpdate()`.

## Comportamento atual

- Em sessões coop FIKA, `ObservedPlayerLadderController` chama `HideWeapon()` ao entrar e `RevealWeapon()` ao sair da escada no `ObservedPlayer`, disparando `DropPacket` reverso contra o jogador que está na escada e matando seu `EmptyHandsController` (`Class1262/Finished`).
- `EnsureHandsReadyForEquip` chama apenas `FastForwardCurrentOperations()`, que é no-op quando `EmptyHandsController` já está em `Class1262/Finished` (`Destroyed = true`), deixando o pedido de arma travar permanentemente em `M2 (dispensa-inicio)`.
- Na saída pelo topo, `RestoreWeaponWhenReady` checa `PlayerAnimatorGetIsVaulting()` antes do primeiro `yield return null`, encerrando a espera em `0.00s` antes da animação `ClimbUp` iniciar.
- `ForceResetToEmptyHands` e `EnsureHandsReadyForEquip` alocam closure + array via LINQ ao filtrar `traderController.List_0`.

## Comportamento desejado

- `ObservedPlayerLadderController` (`ladders.fika`) **não** chama `HideWeapon()` nem `RevealWeapon()` no `ObservedPlayer` — a replicação de mãos vazias na entrada e de retorno da arma na saída já é feita nativamente pelo FIKA (`ProceedPacket`) a partir do `MainPlayer` do escalador.
- `EnsureHandsReadyForEquip` (`ladders.bep`) detecta se `player.HandsController` é um `EmptyHandsController` já destruído (`Destroyed == true`) ou cuja operação atual já terminou (`CurrentHandsOperation.State == EOperationState.Finished`) e chama `player.DestroyController()`, permitindo que `TrySetLastEquippedWeapon` vá direto para a criação da arma (`M4`) sem depender do callback de `Drop` (`M2`).
- `RestoreWeaponWhenReady` (`ladders.bep`) aguarda 1 frame (`yield return null`) **antes** do laço `while`, verifica tanto `PlayerAnimatorGetIsVaulting()` quanto `CurrentStateName == EPlayerState.ClimbUp || CurrentStateName == EPlayerState.ClimbOver` durante a espera, e cancela a restauração se o jogador tiver reentrado em uma escada ou já estiver com uma arma equipada.
- A limpeza de `GEventArgs9`/`GEventArgs10` em `traderController.List_0` usa laço `for` reverso sem alocações LINQ.

## Critérios de aceite

- [x] Sair pelo topo ou pela base de uma escada com arma na mão devolve a arma sem precisar do reset do `HandsAreNotBusy`, tanto no Host quanto no Convidado em coop FIKA.
- [x] No log `[Hands-Diag:Ladders]`, a saída pelo topo mostra `espera > 0.00s` no snapshot `pre-normalizacao` (quando há animação `ClimbUp`/vault) e `resultado-reequip` com `Result=OK`.
- [x] Caso `EmptyHandsController` esteja em `Destroyed = true` / `EOperationState.Finished` antes do reequip, `EnsureHandsReadyForEquip` destrói o controller zumbi e registra aviso no log, evitando trava em `M2`.
- [x] **Fika/multiplayer:** `ObservedPlayerLadderController` não envia `DropPacket` nem chama `HideWeapon`/`RevealWeapon`; outro jogador na mesma raid continua vendo a animação procedural na escada e a arma voltar para a mão ao sair.
- [x] **Estado entre raids:** morte durante a espera, reentrada imediata em escada ou fim de raid cancelam a restauração sem exceção no log.

## Corner cases

- [x] A animação de saída nunca começa (saída pela base, queda, Space): após 1 frame inicial (`~0.01–0.02s`), o laço `while` vê `isVaulting = false` e segue imediatamente para o pedido normal.
- [x] A animação de saída dura mais que o limite total de espera (`3.0s`): o mod segue após o limite e o log marca `timeout=SIM`.
- [x] O jogador morre durante a espera: `RestoreWeaponWhenReady` aborta sem chamar `TrySetLastEquippedWeapon`.
- [x] O jogador entra em outra escada ou já equipa outra arma durante a espera: `RestoreWeaponWhenReady` detecta `player.GetComponent<PlayerLadderController>() != null` ou `!player.HandsIsEmpty` e cancela a restauração.
- [x] O controle de mãos vazio (`EmptyHandsController`) já está em `Destroyed = true` ou `Class1262/Finished` (ex.: por pacote residual ou intervenção externa): `EnsureHandsReadyForEquip` chama `player.DestroyController()`, zerando `player.HandsController = null` para que `Process.Execute()` crie o `FirearmController` diretamente.

## Fora de escopo

- Alterar pacotes de rede do FIKA (`LadderStatePacket` / `BarAnglePacket`).
- Remover o diagnóstico `[Hands-Diag:Ladders]` (será mantido para validação in-game da versão corrigida).

## Referências

- [004-diag-etapa-pedido-maos-travado-05-asbuild.md](../004-diag-etapa-pedido-maos-travado/004-diag-etapa-pedido-maos-travado-05-asbuild.md) — comprovação da trava em `M2` (`Class1262/Finished`) e do `DropPacket` reverso via `ObservedPlayerLadderController`.
- `references/eft-decompiled/Assembly-CSharp/EFT/Player.cs:1993-2004, 2374-2392, 22514-22525, 31676-31688`
- `references/fika-plugin/Fika.Core/Main/Players/FikaPlayer.cs:1047-1053, 1720-1724`
- `references/fika-plugin/Fika.Core/Main/Players/ObservedPlayer.cs:41, 219-222, 622-662`

## Histórico

| Data | Evento |
|---|---|
| 2026-10-27 | Item criado via `/add-backlog-item` |
| 2026-10-27 | Revisão `/review-spec` e bloqueio temporário aguardando diagnóstico do item 004 |
| 2026-10-28 | Desbloqueado com diagnóstico conclusivo do item 004 (Host + Convidado Sivan) e auditoria `il-index`; escopo atualizado com Causa-Raiz #1 (`ladders.fika` + defesa em `EnsureHandsReadyForEquip`) e Causa-Raiz #2 (`RestoreWeaponWhenReady`) |
