# 011 — Corrigir Bots Congelados em Pé na Morte (Colapso de Ragdoll Ativo) · Code Review 01

**Mod:** VisceralCombat  
**Spec funcional:** [011-corrigir-bots-congelados-morte-01-spec.md](011-corrigir-bots-congelados-morte-01-spec.md)  
**Spec técnica:** [011-corrigir-bots-congelados-morte-02-spec-tech.md](011-corrigir-bots-congelados-morte-02-spec-tech.md)  
**Asbuild:** [011-corrigir-bots-congelados-morte-05-asbuild.md](011-corrigir-bots-congelados-morte-05-asbuild.md)  
**Data:** 2026-09-27  

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| `CR-01-01` | B — Bug latente | 🟠 Forte | Reativação incondicional de `BodyAnimatorCommon` após 100ms anula o fallback de segurança quando animação falha | `[x]` Aceitar sugestão |
| `CR-01-02` | B — Bug latente | 🟡 Médio | Vinculação de `DecayMuscleWeight` ao MonoBehaviour do Player pode cancelar o decaimento prematuramente | `[x]` Aceitar sugestão |
| `CR-01-03` | F — Melhoria opcional | 🟢 Menor | Desativação explícita de `BodyAnimatorCommon.enabled` ao final de `DecayMuscleWeight` | `[x]` Aceitar sugestão |

## Categorias

- **A — Crítico** — bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente** — comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec** — código não implementa critério de aceite, corner case, ou AC da spec.
- **D — Arquitetura** — viola padrões do repo, duplica código, leak de estado, abuso de reflection.
- **E — Legibilidade/manutenção** — nomes ruins, comentário "porquê" ausente, código morto, complexidade desnecessária.
- **F — Melhoria opcional** — refactor de qualidade, micro-otimização, simplificação.

## Impacto

- 🔴 **Bloqueador** — fix obrigatório antes de fechar o item.
- 🟠 **Forte** — fix recomendado; pode ser deferido para `06-fix-NN.md` futuro.
- 🟡 **Médio** — anotar, decidir caso a caso.
- 🟢 **Menor** — opcional.

---

## Pontos

### CR-01-01 · B — Bug latente · 🟠 Forte · ✅ Aplicado em 2026-09-27

**Reativação incondicional de `BodyAnimatorCommon` após 100ms anula o fallback de segurança quando animação falha**

**Local:** [`mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs:810-820`](../../modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs#L810-L820)

**Problema:** Em `DeathSetup`, quando `(int)eBodyPart > 0`, existia um callback assíncrono via `GClass855.WaitSeconds(StaticManager.Instance, 0.1f, ...)` que religava incondicionalmente `p.BodyAnimatorCommon.enabled = true;`. No entanto, se o bundle de animações não contiver o clipe ou se `tryPlayAnim` cair no fallback de segurança (`PA-01-03`), desativando o animator e zerando a musculatura para queda física imediata, este delegate reativava o animator 100ms depois.

```csharp
if ((int)eBodyPart > 0)
{
    GClass855.WaitSeconds((MonoBehaviour)(object)StaticManager.Instance, 0.1f, (Action)delegate
    {
        if ((Object)(object)p != (Object)null && p.BodyAnimatorCommon != null)
        {
            p.BodyAnimatorCommon.enabled = true;
        }
    });
}
```

**Por que importa:** Se o `BodyAnimatorCommon` for religado enquanto não há clipe de agonia tocando (Layer 18 inativa), o Animator do Unity continua avaliando as camadas de locomoção padrão (Layers 0..17, que mantêm a pose ereta de combate/parado), gerando conflito com a física de queda e podendo manter o bot parcialmente ereto se o `mappingWeight` estiver em transição.

**Sugestão:** Proteger a reativação com verificação do estado muscular do `PuppetMaster`:

```csharp
if ((int)eBodyPart > 0)
{
    GClass855.WaitSeconds((MonoBehaviour)(object)StaticManager.Instance, 0.1f, (Action)delegate
    {
        if ((Object)(object)p != (Object)null && p.BodyAnimatorCommon != null)
        {
            // ref: CR-01-01 — Só religa o animator se a animação realmente carregou e o PuppetMaster tiver musculatura ativa
            if (componentInChildren != null && componentInChildren.muscleWeight > 0.05f)
            {
                p.BodyAnimatorCommon.enabled = true;
            }
        }
    });
}
```

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.  
**Aplicação:** `mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs:810-820` — adicionada guarda `if (componentInChildren != null && componentInChildren.muscleWeight > 0.05f)` antes de reabilitar `BodyAnimatorCommon.enabled`.

---

### CR-01-02 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-09-27

**Vinculação de `DecayMuscleWeight` ao MonoBehaviour do Player pode cancelar o decaimento prematuramente**

**Local:** [`mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs:787-792`](../../modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs#L787-L792)

**Problema:** A corrotina `DecayMuscleWeight` era disparada utilizando `((MonoBehaviour)p).StartCoroutine(...)`. No Unity, se o GameObject do jogador morto for desativado (`SetActive(false)`) ou sofrer reciclagem/limpeza de componentes antes do término dos 1.2 segundos, todas as corrotinas atreladas àquela instância de MonoBehaviour são canceladas instantaneamente pela engine.

```csharp
if (componentInChildren.muscleWeight > 0f)
{
    ((MonoBehaviour)p).StartCoroutine(RagdollHelperClass.DecayMuscleWeight(componentInChildren, p, componentInChildren.muscleWeight, 1.2f));
}
```

**Por que importa:** Se a corrotina for interrompida no meio do percurso (por exemplo, em `elapsed = 0.4s` com `muscleWeight = 0.35f`), o código nunca alcança o bloco final que zera `muscleWeight` e `pinWeight`. O cadáver corre o risco de permanecer com rigidez residual em suspensão estática.

**Sugestão:** Disparar a corrotina no `StaticManager.Instance` (singleton persistente de MonoBehaviour raiz que nunca é desativado durante a raid):

```csharp
if (componentInChildren.muscleWeight > 0f)
{
    MonoBehaviour runner = (StaticManager.Instance != null) ? (MonoBehaviour)(object)StaticManager.Instance : (MonoBehaviour)p;
    runner.StartCoroutine(RagdollHelperClass.DecayMuscleWeight(componentInChildren, p, componentInChildren.muscleWeight, 1.2f));
}
```

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.  
**Aplicação:** `mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs:787-792` — `runner` resolvido via `StaticManager.Instance` com fallback em `p`.

---

### CR-01-03 · F — Melhoria opcional · 🟢 Menor · ✅ Aplicado em 2026-09-27

**Desativação explícita de `BodyAnimatorCommon.enabled` ao final de `DecayMuscleWeight`**

**Local:** [`mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs:402-411`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L402-L411)

**Problema:** Quando a corrotina `DecayMuscleWeight` conclui a transição de 1.2 segundos, ela zerava `pm.muscleWeight = 0f` e `pm.pinWeight = 0f`, mas não desativava o `p.BodyAnimatorCommon.enabled`.

```csharp
if (pm != null)
{
    pm.muscleWeight = 0f;
    pm.pinWeight = 0f;
}
```

**Por que importa:** Com os músculos zerados, o corpo já está totalmente sob controle do ragdoll físico vanilla. Manter o `BodyAnimatorCommon` ativo consome ciclos desnecessários de CPU calculando matrizes de skinning/transform no esqueleto para um corpo inanimado.

**Sugestão:** Desativar o `BodyAnimatorCommon` ao final do decaimento:

```csharp
if (pm != null)
{
    pm.muscleWeight = 0f;
    pm.pinWeight = 0f;
}
if (p != null && p.BodyAnimatorCommon != null)
{
    p.BodyAnimatorCommon.enabled = false;
}
```

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.  
**Aplicação:** `mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs:402-411` — `BodyAnimatorCommon.enabled` desligado logo após zerar os pesos musculares do PuppetMaster.

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-27 | Code review 01 criada via `/code-review` analisando o colapso de ragdoll ativo e salvaguardas de rigidez/altura |
| 2026-09-27 | Aplicação automática de 3 achados via `/apply-code-review` — IDs aplicados: CR-01-01, CR-01-02, CR-01-03 |
