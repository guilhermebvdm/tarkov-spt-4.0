# 013 — Otimizações de Ciclo de Vida do PuppetMaster, Scalers, Corrotina de Atropelo e Limpeza de Rede · Code Review 01

**Mod:** VisceralCombat  
**Spec funcional:** [013-otimizacoes-ciclo-vida-rede-cleanup-01-spec.md](013-otimizacoes-ciclo-vida-rede-cleanup-01-spec.md)  
**Spec técnica:** [013-otimizacoes-ciclo-vida-rede-cleanup-02-spec-tech.md](013-otimizacoes-ciclo-vida-rede-cleanup-02-spec-tech.md)  
**Asbuild:** [013-otimizacoes-ciclo-vida-rede-cleanup-05-asbuild.md](013-otimizacoes-ciclo-vida-rede-cleanup-05-asbuild.md)  
**Data:** 2026-10-28  

> Análise crítica do código implementado. Cada achado recebe um ID `CR-01-MM`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Validados: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| `CR-01-01` | D — Arquitetura | 🟢 Menor | Temporização de 3.0s e segurança nula em `DecayMuscleWeight` | ✅ Validado |
| `CR-01-02` | F — Micro-otimização | 🟢 Menor | Desativação segura do componente `DismemberedLimbScaler` | ✅ Validado |
| `CR-01-03` | D — Arquitetura | 🟢 Menor | Saída limpa de corrotina e liberação de referências no menu principal | ✅ Validado |

---

## Pontos

### CR-01-01 · D — Arquitetura · 🟢 Menor · ✅ Validado

**Temporização de 3.0s e segurança nula em `DecayMuscleWeight`**

**Local:** [`RagdollHelperClass.cs:415-425`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L415-L425)

**Análise:**
A inclusão do timer de 3.0s pós-decaimento garante que o corpo já atingiu o repouso no solo antes de desativar o GameObject do PuppetMaster e agendar `SchedulePuppetMasterDestroy(pm)`. O delegate checa `pm != null`, `pm.gameObject != null` e `Singleton<GameWorld>.Instantiated` antes de manipular a cena. A idempotência contra chamadas concorrentes de `InterruptAgony` está assegurada porque `DestroyPuppetMaster` faz checagem defensiva de nulos.

---

### CR-01-02 · F — Micro-otimização · 🟢 Menor · ✅ Validado

**Desativação segura do componente `DismemberedLimbScaler`**

**Local:** [`RagdollHelperClass.cs:1000-1010`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L1000-L1010)

**Análise:**
O script desativa `enabled = false` após 5 segundos de vida. Como o Animator do personagem é desligado no término da agonia, o valor de `transform.localScale = limbSize` permanece inalterado no Transform pela própria engine gráfica, eliminando a sobrecarga de chamar `LateUpdate` per-frame para cada membro amputado da raid.

---

### CR-01-03 · D — Arquitetura · 🟢 Menor · ✅ Validado

**Saída limpa de corrotina e liberação de referências no menu principal**

**Local:** [`PlayerContactPushPatch.cs:78-97`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/PlayerContactPushPatch.cs#L78-L97)

**Análise:**
O laço agora é estritamente condicionado a `while (Singleton<GameWorld>.Instantiated)`. Quando o jogador retorna ao menu principal, a corrotina finaliza sua execução graciosamente, zera `_checkCoroutine = null` e chama `ClearContactPushCooldowns()`, eliminando o polling em segundo plano fora de raid e limpando referências estáticas de `Rigidbody` e `Collider`.

