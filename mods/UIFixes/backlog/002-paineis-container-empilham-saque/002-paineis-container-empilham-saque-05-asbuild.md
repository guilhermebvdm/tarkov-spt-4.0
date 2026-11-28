# 002 — Painéis de container se empilham ao saquear corpos, vaza pro stash · As-Built

**Mod:** UIFixes
**Spec funcional:** [002-paineis-container-empilham-saque-01-spec.md](002-paineis-container-empilham-saque-01-spec.md)
**Spec técnica:** [002-paineis-container-empilham-saque-02-spec-tech.md](002-paineis-container-empilham-saque-02-spec-tech.md)
**Última review técnica:** [002-paineis-container-empilham-saque-03-spec-tech-review-01.md](002-paineis-container-empilham-saque-03-spec-tech-review-01.md)
**Build inicial:** 2026-09-26

> Documentação pós-implementação. Reflete o estado real do código entregue pelo `/code-mod`.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/UIFixes/modded/src/Patches/WindowPatches.cs` | `WindowClosePatch.GetTargetMethod()` passa a resolver `UIInputNode.Close()` (ponto de roteamento não-genérico) em vez de `Window<WindowContext>.method_0`; `Postfix` recebe `UIInputNode __instance` envolvido em try/catch |
| MODIFICADO | `mods/UIFixes/modded/src/WindowManager.cs` | `OnClose` muda a assinatura do parâmetro de `Window<WindowContext>` para `UIInputNode` (corpo do método inalterado) |
| MODIFICADO | `mods/UIFixes/modded/Shared.props` | Bump `<Version>`: `5.3.26` → `5.3.27` |
| MODIFICADO | `mods/UIFixes/mod.json` | Bump `version`: `5.3.26` → `5.3.27` |

## PA-NN-MM resolvidos durante o build

> Pontos da última review técnica que foram aplicados como parte da implementação (não como `/apply-code-review` posterior — já haviam sido resolvidos diretamente na spec técnica antes do `/code-mod`, per histórico da review 01).

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🟡 | Auditoria AP-03 completada na spec técnica (overrides de `GridWindow.Close()` e `InfoWindow.Close()` citados e confirmados chamando `base.Close()` incondicionalmente) antes do código ser escrito — sem impacto no código em si, só na evidência documentada |
| PA-01-02 | B — Edge Case · 🟡 | Código implementado já nasce com o `try/catch` no `Postfix` de `WindowClosePatch`, logando via `Plugin.Instance.Logger.LogError` |

## Mudanças posteriores

> [Fix 01](002-paineis-container-empilham-saque-06-fix-01.md) (2026-09-26): validação in-game do build inicial (v5.3.27) mostrou o empilhamento continuando mesmo com o `WindowClosePatch` corrigido — causa raiz adicional e independente encontrada: apertar Tab (fechar a tela de inventário) roda `ItemUiContext.CloseAllWindows()` nativo, que nunca fechava `GridWindow`/`InfoWindow` de container (só tooltips/diálogos fixos). Diagnosticado com logs temporários `[UIFixes-Diag-002]` (adicionados e depois removidos neste mesmo fix) confirmando zero `Close()` de `GridWindow` durante toda a raid, só em transições de cena. Corrigido com `CloseAllWindowsPatch` (novo) + `WindowManager.CloseAll()` (novo). `Tyfon.UIFixes.dll` v5.3.28.
>
> | Ação | Path | Resumo |
> | --- | --- | --- |
> | MODIFICADO | `mods/UIFixes/modded/src/Patches/WindowPatches.cs` | Removidos os logs `[UIFixes-Diag-002]`; adicionado `CloseAllWindowsPatch` (Postfix em `ItemUiContext.CloseAllWindows()`) |
> | MODIFICADO | `mods/UIFixes/modded/src/WindowManager.cs` | Novo método `CloseAll()` — fecha (`.Close()`) todo `GridWindow`/`InfoWindow` rastreado em `_openWindows` |
> | MODIFICADO | `mods/UIFixes/modded/Shared.props`, `mods/UIFixes/mod.json` | Bump de versão: `5.3.27` → `5.3.28` |
>
> [Fix 02](002-paineis-container-empilham-saque-06-fix-02.md) (2026-10-28, fork `modded-V2`): removidos os logs temporários `[UIFixes-Diag-002b]`, o patch `InventoryScreenCloseDiagPatch` em `WindowPatches.cs` e `DebugOpenWindowCount()` em `WindowManager.cs` (`C-03`), mantendo intacta a correção `CloseAllWindowsPatch` / `WindowManager.CloseAll()`.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-26 | Build concluído via `/code-mod` — causa raiz (multiplicidade de instanciação genérica fechada em `Window<TContext>` impedindo `WindowClosePatch` de disparar pra `GridWindow`) corrigida movendo o patch pro ponto de roteamento comum `UIInputNode.Close()`. Pendente: `/compile-mod` (gerar `.dll`) e validação in-game (host+convidado via Fika, sem headless — cenário do relato original). |
| 2026-09-26 | [Fix 01](002-paineis-container-empilham-saque-06-fix-01.md): causa raiz adicional diagnosticada via log real com instrumentação temporária e corrigida (`CloseAllWindowsPatch`) — ver "Mudanças posteriores" acima. |
| 2026-10-28 | [Fix 02](002-paineis-container-empilham-saque-06-fix-02.md) (`modded-V2`): limpeza definitiva dos logs e patch de diagnóstico `[UIFixes-Diag-002b]` (`C-03`). |
