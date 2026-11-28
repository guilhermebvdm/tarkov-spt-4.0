# 001 — Correção de Stutter e Nulos na UI (BeltSlot) · As-Built

**Mod:** BeltSlot  
**Spec funcional:** [001-correcao-stutter-nulos-ui-01-spec.md](001-correcao-stutter-nulos-ui-01-spec.md)  
**Spec técnica:** [001-correcao-stutter-nulos-ui-02-spec-tech.md](001-correcao-stutter-nulos-ui-02-spec-tech.md)  
**Última review técnica:** [001-correcao-stutter-nulos-ui-03-spec-tech-review-01.md](001-correcao-stutter-nulos-ui-03-spec-tech-review-01.md)  
**Build inicial:** 2026-11-02  

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/BeltSlot/modded/Helpers/UI Mappings.cs` | Guard clauses contra `target == null` e verificação de quantidade mínima de filhos em `toggleBeltSlotFull` e `toggleArmBandSlotFull`. |
| MODIFICADO | `mods/BeltSlot/modded/Patches/ContainersPanelPatch.cs` | Otimização em `ItemViewPatch.Postfix`: verificação rápida de inventário ativo e filtro por pertinência de slot. |
| MODIFICADO | `mods/BeltSlot/modded/Plugin.cs` | Remoção de chamadas incondicionais redundantes a `RefreshBeltSlot`, implementação de `EnsurePlayerSlotsValid`, `LogErrorOnce`, restauração de estado visual ao desocupar slot e bump SemVer para `1.0.2`. |
| MODIFICADO | `mods/BeltSlot/modded/BeltSlot.csproj` | Configuração de `<Version>1.0.2</Version>`, referências canônicas em `References\` e desativação de cópia pós-build externa para isolamento estrito. |
| MODIFICADO | `mods/BeltSlot/modded/Patches/InventoryControllerPatch.cs` | Remoção do tipo obsoleto `GClass3180`, utilizando a API direta de `InventoryController`. |
| MODIFICADO | `mods/BeltSlot/modded/Patches/GetPrioritizedContainersPatch.cs` | Atualização do tipo ofuscado de priorização de containers para `GClass3372` (EFT 0.16.9 / SPT 4.0). |
| MODIFICADO | `mods/BeltSlot/modded/Patches/GetPrioritizedContainersPackNStrapPatch.cs` | Atualização do tipo ofuscado de priorização de containers para `GClass3372` (EFT 0.16.9 / SPT 4.0). |
| REMOVIDO | `mods/BeltSlot/modded/BeltSlot v1/` | Remoção de pasta legada duplicada presente no repositório upstream que impedia compilação. |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | B — Edge Cases · 🔴 | Implementado `EnsurePlayerSlotsValid()` para re-obter referências à UI sob demanda caso tenham sido destruídas na transição de cena. |
| PA-01-02 | C — Erros de Lógica · 🟡 | `ItemViewPatch.Postfix` filtra itens não relacionados antes de chamar métodos de atualização de slots. |
| PA-01-03 | C — Erros de Lógica · 🟡 | Removida invocação cega redundante antes de `TestItemChanged` em `UpdatePlayerArmBandSlot`, `UpdateLootArmBandSlot` e `UpdateScavInventoryArmbandSlot`. |
| PA-01-04 | A — Defesa · 🟢 | Implementado `LogErrorOnce` com `HashSet` e `try/catch` defensivo em `RefreshBeltSlot`. |

## Mudanças posteriores (via `/apply-code-review`)

| ID | Ação | Path | Resumo |
| --- | --- | --- | --- |
| CR-02-01 | MODIFICADO | `mods/BeltSlot/modded/Patches/ContainersPanelPatch.cs` | Adicionada guarda `if (item == null) return;` para evitar bypass do filtro por itens nulos em `ItemViewPatch.Postfix`. |
| CR-02-02 | MODIFICADO | `mods/BeltSlot/modded/Helpers/UI Mappings.cs` | Ajustada guarda para `< 5` em `toggleBeltSlotFull` para permitir alternância quando o painel tem exatamente 5 elementos. |
| CR-02-03 | MODIFICADO | `mods/BeltSlot/modded/Plugin.cs` | Redefinição de `isSavage = false;` em `SetPlayerArmbandSlotOnOpen()` para evitar bloqueio permanente por atraso na montagem da UI. |
| CR-02-04 | MODIFICADO | `mods/BeltSlot/modded/Patches/InventoryControllerPatch.cs` | Documentação inline do motivo de inatividade deliberada do patch para preservar a execução canônica do SPT 4.0. |
| CR-02-05 | MODIFICADO | `mods/BeltSlot/modded/Helpers/UI Mappings.cs` | Envolvimento de `setBeltSlot_Settings` em bloco `try/catch` com log único defensivo contra variações de layout. |
| BUMP | MODIFICADO | `mods/BeltSlot/modded/Plugin.cs` & `BeltSlot.csproj` | Bump SemVer para `1.0.3`. |

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-02 | Build inicial concluído via `/code-mod` |
| 2026-11-02 | Compilação com sucesso via `/compile-mod` — BeltSlot.dll v1.0.2 em `mods/BeltSlot/builds/client/` |
| 2026-11-02 | Code Review 02 realizada com 5 achados críticos |
| 2026-11-02 | Aplicação de 5 achados de code-review 02 via `/apply-code-review` — IDs: CR-02-01, CR-02-02, CR-02-03, CR-02-04, CR-02-05 |
| 2026-11-02 | Compilação com sucesso via `/compile-mod` — BeltSlot.dll v1.0.3 em `mods/BeltSlot/builds/client/` |
