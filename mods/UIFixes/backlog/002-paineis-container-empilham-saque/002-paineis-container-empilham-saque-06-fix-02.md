# 002 — Fix 02 · Limpeza dos logs e patches temporários de diagnóstico (`[UIFixes-Diag-002b]`)

**Mod:** UIFixes
**Fork:** `modded-V2`
**Item raiz:** [002-paineis-container-empilham-saque-01-spec.md](002-paineis-container-empilham-saque-01-spec.md)
**Asbuild:** [002-paineis-container-empilham-saque-05-asbuild.md](002-paineis-container-empilham-saque-05-asbuild.md)
**Criado:** 2026-10-28
**Disparado por:** Limpeza pós-validação solicitada pelo usuário (`C-03`).

## Contexto

Durante a validação do [Fix 01](002-paineis-container-empilham-saque-06-fix-01.md), foram adicionados temporariamente o patch `InventoryScreenCloseDiagPatch`, o método `WindowManager.DebugOpenWindowCount()` e três chamadas `LogWarning("[UIFixes-Diag-002b]...")` em `WindowPatches.cs` para monitorar o fechamento de janelas via `Tab`.

## Causa raiz

Instrumentação diagnóstica temporária (`[UIFixes-Diag-002b]`) em [`WindowPatches.cs:24, 55-56, 87-91, 128-129, 143-155`](../../modded-V2/src/Patches/WindowPatches.cs#L24) e [`WindowManager.cs:173-176`](../../modded-V2/src/WindowManager.cs#L173) que não é mais necessária em produção. A correção funcional (`CloseAllWindowsPatch` chamando `WindowManager.Instance.CloseAll()`) permanece 100% intacta.

## Mudanças planejadas / aplicadas

| Arquivo | Mudança |
|---|---|
| `modded-V2/src/Patches/WindowPatches.cs` | Remover `InventoryScreenCloseDiagPatch` e os 3 `LogWarning("[UIFixes-Diag-002b]...")` em `WindowOpenPatch`, `WindowClosePatch` e `CloseAllWindowsPatch` |
| `modded-V2/src/WindowManager.cs` | Remover o método temporário `DebugOpenWindowCount()` |

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [ ] Compila via `/compile-mod` sem erros
- [ ] **In-raid:** abrir/fechar containers e pressionar `Tab` continua fechando todos os painéis sem emitir `[UIFixes-Diag-002b]` no log
- [ ] **Fika/multiplayer:** sem regressão com outros players
- [ ] **raid1 → exit → raid2:** sem estado vazado entre raids
- [ ] **alt-F4 / morte / MIA:** teardown idempotente, sem exceção no `LogOutput.log`
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-10-28 | Fix 02 criado (aguardando execução de `/code-mod` no fork `modded-V2`) |
