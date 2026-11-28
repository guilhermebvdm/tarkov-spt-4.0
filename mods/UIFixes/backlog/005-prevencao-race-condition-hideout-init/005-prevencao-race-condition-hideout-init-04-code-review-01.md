# 005 — Prevenção de race condition na inicialização do Hideout · Code Review 01

**Mod:** UIFixes  
**Fork:** `modded-V2`  
**Spec funcional:** [005-prevencao-race-condition-hideout-init-01-spec.md](005-prevencao-race-condition-hideout-init-01-spec.md)  
**Spec técnica:** [005-prevencao-race-condition-hideout-init-02-spec-tech.md](005-prevencao-race-condition-hideout-init-02-spec-tech.md)  
**Asbuild:** [005-prevencao-race-condition-hideout-init-05-asbuild.md](005-prevencao-race-condition-hideout-init-05-asbuild.md)  
**Data:** 2026-10-28  

> Análise crítica do código implementado no fork `modded-V2`. Cada achado recebe um ID `CR-01-MM`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 1 · ✅ Resolvidos: 1 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | E — Legibilidade/manutenção | 🟢 Menor | Comentários de rastreabilidade do ciclo de vida em `HideoutInitPatches.cs` | ✅ Resolvido em 2026-10-28 |

---

## Pontos

### CR-01-01 · E — Legibilidade/manutenção · 🟢 Menor

**Comentários de rastreabilidade do ciclo de vida em `HideoutInitPatches.cs`**

**Local:** [`mods/UIFixes/modded-V2/src/Patches/HideoutInitPatches.cs:17-80`](../../modded-V2/src/Patches/HideoutInitPatches.cs#L17-L80)

**Problema:** O fluxo de adiamento e reexecução de `SetInventoryController` precisa conter referências claras aos métodos e campos de `HideoutClass` (`Bool_1`, `AreaTemplate_0`, `OnInited`) para facilitar futuras manutenções e auditorias com o `il-index`.

**Por que importa:** Sem esses comentários, outro desenvolvedor poderia supor que a checagem `!Bool_1` é redundante com `AreaTemplate_0 == null`.

**Sugestão:** Manter os comentários explicativos sobre a precedência das threads nativas do EFT e descarte seguro de delegates.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Comentários inline devidamente presentes com links para `HideoutClass.cs:483`, `HideoutClass.cs:816` e `HideoutClass.cs:1000`.

