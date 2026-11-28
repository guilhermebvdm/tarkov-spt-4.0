# 004 — Otimização de hot-paths e correção de leaks de UI · As-Built

**Mod:** UIFixes
**Fork:** `modded-V2`
**Spec funcional:** [004-otimizacao-hotpaths-correcao-leaks-ui-01-spec.md](004-otimizacao-hotpaths-correcao-leaks-ui-01-spec.md)
**Spec técnica:** [004-otimizacao-hotpaths-correcao-leaks-ui-02-spec-tech.md](004-otimizacao-hotpaths-correcao-leaks-ui-02-spec-tech.md)
**Última review técnica:** [004-otimizacao-hotpaths-correcao-leaks-ui-03-spec-tech-review-02.md](004-otimizacao-hotpaths-correcao-leaks-ui-03-spec-tech-review-02.md)
**Build inicial:** 2026-10-28

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/UIFixes/modded-V2/src/Patches/ContextMenuShortcutPatches.cs` | Guard `if (!Input.anyKeyDown \|\| ___itemContextClass != null) return;` antes de `__instance.R().ItemContext` (`P-01`, `PA-01-02`) |
| MODIFICADO | `mods/UIFixes/modded-V2/src/Patches/QuestKeysPatches.cs` | Checa `Input.GetKeyDown(KeyCode.Return)` e `Button.Interactable` antes de `ItemUiContext.Instance.R().DelayTypeWindow` (`P-02`) |
| MODIFICADO | `mods/UIFixes/modded-V2/src/Patches/ScrollPatches.cs` | Guard `if (!Input.anyKeyDown) return;` em `EnhanceStashScrollingPatch.Prefix` e `HandleInput` (`P-03`) |
| MODIFICADO | `mods/UIFixes/modded-V2/src/Patches/MultiSelectPatches.cs` | Guard `!Input.anyKeyDown` antes de `Settings.SelectAllOfTypeKeyBind.Value.IsDown()` (`P-04`) |
| MODIFICADO | `mods/UIFixes/modded-V2/src/Patches/QueueInputPatches.cs` | Cache de `PropertyInfo` em `ReloadPatch.GetInputTranslator` (`P-05`); guard `IsYourPlayer` em `SprintPatch.Prefix` e `PreSprintPatch.Prefix` (`B-06.2`) |
| MODIFICADO | `mods/UIFixes/modded-V2/src/Patches/QuickAccessPanelPatches.cs` | Usa `HoverTrigger.Init(...)` em vez de `+=` e limpa com `Init(null, null)` antes de destruir (`B-01`) |
| MODIFICADO | `mods/UIFixes/modded-V2/src/Patches/PlayerModelViewPatches.cs` | Troca `AddComponent<ScrollTrigger>()` por `GetOrAddComponent<ScrollTrigger>()` (`B-02`) |
| MODIFICADO | `mods/UIFixes/modded-V2/src/Patches/FilterStockPresetsPatches.cs` | Guard `!InPatch` no `Postfix`, null-check em `builds[node.Data.Id]?.FromPreset` e `stockCheckbox != null` (`B-03`) |
| MODIFICADO | `mods/UIFixes/modded-V2/src/Patches/WeaponZoomPatches.cs` | Checa `GetComponent<ScrollTrigger>() != null` antes de adicionar (`PA-01-01`) e move check `WeaponZoomScroll.Value` para dentro do callback em `WeaponModdingScreenZoomPatch` (`B-04`) |
| MODIFICADO | `mods/UIFixes/modded-V2/src/ContextMenus/RepairInteractions.cs` | Usa delegate estático `Noop` com `-= Noop; += Noop;` (`B-05`) |
| MODIFICADO | `mods/UIFixes/modded-V2/src/Patches/ContextMenuPatches.cs` | Remove instanciação duplicada de `CurrentInsuranceInteractions` (`B-06.1`) |

## PA-NN-MM resolvidos durante o build

> Pontos da última review técnica que foram **aplicados como parte da implementação** (não como /apply-code-review posterior).

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | B — Edge Case · 🟡 | `EditBuildScreenZoomPatch.Prefix` e `WeaponModdingScreenZoomPatch.Prefix` verificam `if (__instance.gameObject.GetComponent<ScrollTrigger>() != null) return;` antes de adicionar componente e handler |
| PA-01-02 | A — Gap · 🟢 | Comentário adicionado em `ContextMenuShortcutPatches.cs` e `MultiSelectPatches.cs` explicando a equivalência de `Input.anyKeyDown` com `KeyboardShortcut.IsDown()` |

## Mudanças posteriores

> Atualizado por `/apply-code-review` a cada rodada. Cada entrada lista os achados aplicados/rejeitados/pulados naquela rodada e os arquivos tocados.

- **Rodada 01 ([`004-otimizacao-hotpaths-correcao-leaks-ui-04-code-review-01.md`](004-otimizacao-hotpaths-correcao-leaks-ui-04-code-review-01.md)):**
  - `CR-01-01` (🟠 Forte, aplicado): `FilterStockPresetsPatches.cs:110` — usado `builds.Dictionary_0.TryGetValue(node.Data.Id, out WeaponBuildClass build)` em vez de `builds[node.Data.Id]` (que lançava `KeyNotFoundException`).
  - `CR-01-02` (🟠 Forte, aplicado): `ReloadInPlacePatches.cs:219-269` — adicionado `LocationsOverlap(currentMagazine, candidateAddress, magazine, magAddress)` para executar `InteractionsHandlerClass.Swap` atômico sempre que houver interseção total ou parcial ("meio espaço vazio") no grid, preservando o caminho nativo com animação completa quando `candidateAddress` for uma vaga livre sem interseção.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-28 | Build concluído via `/code-mod` no fork `modded-V2` (junto com Fix 02 do item 001, Fix 02 do item 002 e Fix 01 do item 003) |
| 2026-10-28 | Aplicação de 2 achados de code-review 01 via `/apply-code-review` — IDs: CR-01-01, CR-01-02 |
