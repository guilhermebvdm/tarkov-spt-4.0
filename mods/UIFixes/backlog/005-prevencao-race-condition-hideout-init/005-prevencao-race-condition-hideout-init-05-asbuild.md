# 005 — Prevenção de race condition na inicialização do Hideout · As-Built

**Mod:** UIFixes  
**Fork:** `modded-V2`  
**Spec funcional:** [005-prevencao-race-condition-hideout-init-01-spec.md](005-prevencao-race-condition-hideout-init-01-spec.md)  
**Spec técnica:** [005-prevencao-race-condition-hideout-init-02-spec-tech.md](005-prevencao-race-condition-hideout-init-02-spec-tech.md)  
**Última review técnica:** [005-prevencao-race-condition-hideout-init-03-spec-tech-review-01.md](005-prevencao-race-condition-hideout-init-03-spec-tech-review-01.md)  
**Build inicial:** 2026-10-28  

> Documentação **pós-implementação**. Reflete o estado real do código entregue no fork `modded-V2` e validado via compilação.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/UIFixes/modded-V2/src/Patches/HideoutInitPatches.cs` | Patches `HideoutSetInventoryControllerPatch` (adia execução via `OnInited`) e `HideoutMethod13SafetyPatch` (guarda nula em `method_13`). |
| MODIFICADO | `mods/UIFixes/modded-V2/src/Plugin.cs` | Habilita `HideoutInitPatches.Enable()` no `Awake()`. |
| MODIFICADO | `mods/UIFixes/modded-V2/Shared.props` | Bump de versão SemVer `5.3.33` → `5.3.34`. |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | B — Edge Case · 🟡 | Adicionada guarda de delegate estático com desinscrição e substituição atômica para impedir inscrições duplicadas em `OnInited`. |
| PA-01-02 | A — Gap · 🟢 | Mensagens de logging padronizadas com prefixo `[UIFixes]` registrando o adiamento e conclusão da sincronização. |

## Mudanças posteriores

Nenhuma alteração pós-build necessária (Code Review 01 com 0 bloqueadores).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-28 | Implementação concluída via `/code-mod` e compilada com sucesso na versão `5.3.34` (0 avisos, 0 erros). |

