# 013 — Otimizações de Ciclo de Vida do PuppetMaster, Scalers, Corrotina de Atropelo e Limpeza de Rede · As-Built

**Mod:** VisceralCombat  
**Spec funcional:** [013-otimizacoes-ciclo-vida-rede-cleanup-01-spec.md](013-otimizacoes-ciclo-vida-rede-cleanup-01-spec.md)  
**Spec técnica:** [013-otimizacoes-ciclo-vida-rede-cleanup-02-spec-tech.md](013-otimizacoes-ciclo-vida-rede-cleanup-02-spec-tech.md)  
**Última review técnica:** [013-otimizacoes-ciclo-vida-rede-cleanup-03-spec-tech-review-01.md](013-otimizacoes-ciclo-vida-rede-cleanup-03-spec-tech-review-01.md)  
**Data da entrega:** 2026-10-28  

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e validado via compilação e inspeção IL.

## Arquivos alterados

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | [`RagdollHelperClass.cs`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs) | `DecayMuscleWeight`: desativa o GameObject do PuppetMaster e agenda sua destruição via `SchedulePuppetMasterDestroy(pm)` após a queda natural. `DismemberedLimbScaler`: desativa `enabled = false` após 5.0s, cessando o `LateUpdate` per-frame. |
| MODIFICADO | [`PlayerContactPushPatch.cs`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/PlayerContactPushPatch.cs) | `PeriodicCheckLoop`: laço alterado para `while (Singleton<GameWorld>.Instantiated)`, encerrando a corrotina graciosamente ao retornar ao menu principal e limpando `_lastPushTime`. |
| MODIFICADO | [`VisceralEntry.cs`](../../modded/VisceralCombat/VisceralCombat/VisceralEntry.cs) | Inserida guarda `if (VisceralCombatEnabled != null && !VisceralCombatEnabled.Value) return;` em `OnRagdollSyncPacketClient`; bump SemVer patch `3.13.6` → `3.13.7`. |
| MODIFICADO | [`VisceralCombat.csproj`](../../modded/VisceralCombat/VisceralCombat.csproj) | Tag `<Version>` sincronizada para `3.13.7`. |
| EXCLUÍDO | [`HitEffectPacket.cs`](../../modded/VisceralCombat/VisceralCombat.Dismemberment.Classes.Packets/HitEffectPacket.cs) | Removido struct de pacote morto não registrado nem utilizado. |
| ATUALIZADO | [`builds/VisceralCombat.dll`](../../builds/VisceralCombat.dll) | Binário de release atualizado isoladamente na pasta de builds do mod. |

## Achados e correções

### 1. `PuppetMaster` ativo indefinidamente após mortes naturais
* **Evidência:** `il-index callers "SchedulePuppetMasterDestroy"` revelava que apenas `InterruptAgony` e `DisableLiveActiveRagdoll` agendavam destruição do rig.
* **Correção:** Em `RagdollHelperClass.DecayMuscleWeight`, após o término da transição e desligamento do animator, um timer de 3.0s desativa o `GameObject` e chama `SchedulePuppetMasterDestroy(pm)`.

### 2. `DismemberedLimbScaler.LateUpdate()` executando per-frame eternamente
* **Evidência:** `il-index source "DismemberedLimbScaler::LateUpdate"` mostrava que todos os membros decepados da raid executavam `LateUpdate` a cada frame.
* **Correção:** Adicionado timer interno `_timeAlive += Time.deltaTime`. Após 5.0s (tempo suficiente para o Animator do corpo ser desligado e a pose estabilizar), o componente desativa a si mesmo (`enabled = false`), mantendo o Transform congelado na escala zerada (`limbSize`).

### 3. Corrotina de atropelamento viva no Menu Principal
* **Evidência:** `il-index source "PlayerContactPushPatch::PeriodicCheckLoop"` mostrava laço `while (true)` sem saída no singleton persistente `StaticManager.Instance`.
* **Correção:** Condição do laço alterada para `while (Singleton<GameWorld>.Instantiated)`. Ao voltar aos menus, a corrotina encerra o ciclo naturalmente, zera `_checkCoroutine = null` e chama `ClearContactPushCooldowns()`.

### 4. Cliente com mod OFF no F12 processando `RagdollSyncPacket`
* **Evidência:** `il-index source "VisceralEntry::OnRagdollSyncPacketClient"` revelava que `DeathSetup` era invocado sem validar `VisceralCombatEnabled.Value`.
* **Correção:** Inserida guarda de saída antecipada no topo do método. Clientes com mod desativado deixam o corpo cair com o ragdoll vanilla do EFT.

### 5. Limpeza de código morto
* **Correção:** Remoção definitiva de `HitEffectPacket.cs` (verificado 0 referências em todo o projeto).

