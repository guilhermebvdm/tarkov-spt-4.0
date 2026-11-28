# Backlog — UIFixes

> Índice de itens de backlog. Cada linha aponta para uma pasta `NNN-<slug>/` com a spec funcional, técnica e revisões.

| # | Título | Resumo | Pasta | Status |
|---|---|---|---|---|
| 006 | Fila de input não trava após exceção | As flags `InAttempt` de Mirar e Recarregar na fila de input segurado são ligadas/desligadas sem `try/finally`; uma exceção no retry deixa a fila daquele patch morta até reiniciar o jogo. | [006-fila-input-inattempt-presa/](./006-fila-input-inattempt-presa/) | ⚪ |
| 005 | Prevenção de race condition na inicialização do Hideout | Previne `NullReferenceException` e travamento do jogo no início do menu principal quando o carregamento assíncrono do Hideout atrasa em multitarefa ou I/O ocupado, adiando defensivamente `SetInventoryController` para o evento `OnInited` e adicionando guarda nula em `method_13` no fork `modded-V2` (v5.3.34). | [005-prevencao-race-condition-hideout-init/](./005-prevencao-race-condition-hideout-init/) | 🟢 |
| 004 | Otimização de hot-paths e correção de leaks de UI | Otimiza 5 hot-paths por frame (`Update`/`.R()`/reflection sem cache em `ContextMenuShortcutPatches`, `QuestKeysPatches`, `ScrollPatches`, `MultiSelectPatches`, `QueueInputPatches`) e corrige 6 bugs de ciclo de vida/eventos (`HoverTrigger` em `QuickAccessPanelPatches`, `ScrollTrigger` em `PlayerModelViewPatches`, `SettingChanged` em `FilterStockPresetsPatches`, zoom em `WeaponZoomPatches`, delegate em `RepairInteractions`, `IsYourPlayer` no Sprint e alocação dupla em `ContextMenuPatches`) no fork `modded-V2`. | [004-otimizacao-hotpaths-correcao-leaks-ui/](./004-otimizacao-hotpaths-correcao-leaks-ui/) | 🟢 |
| 003 | Recarga por arrastar/R trava arma do convidado no FIKA | Arrastar carregador pra arma na mão (ou R com rig cheio) usa `InteractionsHandlerClass.Swap` (troca de inventário) em vez de `ReloadMag` — em alguns builds do FIKA, a operação podia nunca concluir no host e a arma do convidado travava. Confirmado em log real (raid `FCGA3I`, convidado "Sivan"), inclusive pro caso de carregador de tambor (2x2). A causa raiz foi corrigida do lado do FIKA (item 030 do backlog do FIKA, `modded-V4-teste-sync` 2.10.4) e **confirmada funcionando pelo usuário em teste real** — swap de verdade, sem travar. **Fix 01 (2026-10-28, `modded-V2`):** removida definitivamente a `ConfigEntry` `Conservative Guest Magazine Swap` e `FikaIsClient()` (para evitar bloqueio por `.cfg` antigo da v5.3.31), além dos patches legados `ActiveWeaponMagDropPatch` e `FikaActiveWeaponMagSwapPatch`. | [003-recarga-arrastar-trava-convidado-fika/](./003-recarga-arrastar-trava-convidado-fika/) | 🟢 |
| 002 | Painéis de container se empilham ao saquear corpos, vaza pro stash | Duas causas raiz distintas, ambas corrigidas: (1) `WindowClosePatch` só cobria a instanciação genérica de `InfoWindow`, nunca `GridWindow` — corrigido movendo pra `UIInputNode.Close()`; (2) apertar Tab pra fechar a tela de inventário roda `ItemUiContext.CloseAllWindows()` nativo, que nunca fechava os `GridWindow`/`InfoWindow` de container (só tooltips/diálogos fixos) — painel do corpo nunca recebia `Close()`, só ficava escondido junto com a tela, reaparecendo empilhado ao reabrir com outro corpo. Corrigido com `CloseAllWindowsPatch` chamando `WindowManager.CloseAll()`. **Fix 02 (2026-10-28, `modded-V2`):** removidos os logs temporários `[UIFixes-Diag-002b]` e `InventoryScreenCloseDiagPatch`. | [002-paineis-container-empilham-saque/](./002-paineis-container-empilham-saque/) | 🟢 |
| 001 | Swap de magazine no mesmo slot ao recarregar com R sem espaço | Corrigir `SwapIfNoSpacePatch` para trocar o carregador antigo no mesmo slot do novo ao apertar R com o rig 100% cheio — **Fix 02 (2026-10-28, `modded-V2`):** estende o `Swap` atômico para sobreposição parcial ("meio espaço vazio") e remove os logs temporários `[UIFixes-Diag]`. | [001-reload-swap-sem-espaco/](./001-reload-swap-sem-espaco/) | 🟢 |

## Legenda

- ⚪ Backlog · 🟡 Em progresso · 🟢 Entregue · 🔴 Cancelado

## Fluxo

1. `/add-backlog-item <mod> <descrição>` → cria entrada + invoca `/create-spec`
2. `/create-spec <ref>` → spec funcional (critérios de aceite + corner cases)
3. `/review-spec <ref>` → editor crítico da spec funcional
4. `/create-technical-spec <ref>` → pré-código com refs ao Assembly
5. `/review-technical-spec <ref>` → cria review-NN.md (incremental); resolver até zerar
6. `/code-mod <ref>` → implementa em `modded/`
