# 013 — Otimizações de Ciclo de Vida do PuppetMaster, Scalers, Corrotina de Atropelo e Limpeza de Rede · Review Técnica 01

**Mod:** VisceralCombat  
**Spec técnica revisada:** [013-otimizacoes-ciclo-vida-rede-cleanup-02-spec-tech.md](013-otimizacoes-ciclo-vida-rede-cleanup-02-spec-tech.md)  
**Data:** 2026-10-28  

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| `PA-01-01` | B — Edge Case | 🟡 Importante | Idempotência no agendamento de destruição do `PuppetMaster` | ✅ Resolvido |
| `PA-01-02` | B — Edge Case | 🟡 Importante | Garantia de escala zerada permanente ao desligar `DismemberedLimbScaler` | ✅ Resolvido |
| `PA-01-03` | C — Erro de Lógica | 🟢 Menor | Reinício do loop de atropelo entre raids sem loops zumbis duplicados | ✅ Resolvido |

---

## Pontos

### PA-01-01 · B — Edge Case · 🟡 Importante · ✅ Resolvido na spec técnica

**Idempotência no agendamento de destruição do `PuppetMaster`**

**Problema:** Se um bot estiver no meio da corrotina `DecayMuscleWeight` e receber um novo tiro fatal no torso/cabeça, `InterruptAgony` é disparado. Tanto `InterruptAgony` quanto o novo bloco de `DecayMuscleWeight` agendam `SchedulePuppetMasterDestroy(pm)` via `GClass855.WaitSeconds`.
**Análise de Risco:** `DestroyPuppetMaster` em `RagdollHelperClass.cs:520` checa:
```csharp
if (pm == null || (UnityEngine.Object)pm == null || pm.gameObject == null) return;
```
Além disso, `Destroy(pm.gameObject)` e a desconexão de músculos são protegidos contra nulos.
**Resolução:** A chamada é estritamente idempotente. Quando o primeiro agendamento destrói o rig, o segundo agendamento encontra `pm == null` e sai sem lançar exceções.

---

### PA-01-02 · B — Edge Case · 🟡 Importante · ✅ Resolvido na spec técnica

**Garantia de escala zerada permanente ao desligar `DismemberedLimbScaler`**

**Problema:** Ao desligar `this.enabled = false` após 5 segundos em `DismemberedLimbScaler`, o osso do membro decepado não pode voltar a ter escala normal por alguma física residual.
**Análise de Risco:** No Unity, um Transform só tem sua escala modificada se algum script escrever em `transform.localScale` ou se uma animação estiver ativamente avaliando a curva daquele osso no frame. Como o `BodyAnimatorCommon` do cadáver é explicitamente desativado (`enabled = false`) no término da agonia / colapso, nenhuma curva de animação roda mais sobre o esqueleto. A escala `limbSize` (0.001f) permanece congelada nativamente no Transform sem precisar de escritas C# per-frame.
**Resolução:** Validado. O Transform retém `limbSize` permanentemente após a desativação do componente.

---

### PA-01-03 · C — Erro de Lógica · 🟢 Menor · ✅ Resolvido na spec técnica

**Reinício do loop de atropelo entre raids sem loops zumbis duplicados**

**Problema:** Ao usar `while (Singleton<GameWorld>.Instantiated)`, o loop se encerra naturalmente ao voltar para o menu principal. No entanto, se o jogador iniciar uma nova raid, `PlayerContactPushPatch.StartPeriodicCheck()` é chamado novamente por `GameStartedPatch.Postfix`.
**Análise de Risco:** `StartPeriodicCheck()` chama `StopPeriodicCheck()` antes de iniciar uma nova corrotina (`_checkCoroutine`), garantindo que qualquer corrotina residual seja interrompida antes de alocar a nova.
**Resolução:** Confirmado. A terminação graciosa ao fim da raid combinada com a guarda de substituição em `StartPeriodicCheck()` garante 1 único loop ativo por raid e zero loops nos menus.

