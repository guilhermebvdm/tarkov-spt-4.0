# 002 — Fix 01 · Tab (fechar inventário) nunca fechava o painel de container do corpo — causa real do empilhamento

**Mod:** UIFixes
**Item raiz:** [002-paineis-container-empilham-saque-01-spec.md](002-paineis-container-empilham-saque-01-spec.md)
**Asbuild:** [002-paineis-container-empilham-saque-05-asbuild.md](002-paineis-container-empilham-saque-05-asbuild.md)
**Criado:** 2026-09-26
**Disparado por:** Feedback in-raid do usuário (2 amigos, host+convidado via Fika, headless) — o build v5.3.27 (com o fix original do `WindowClosePatch`) compilou e passou no code review, mas o empilhamento de painéis de rig continuou acontecendo em raid real.

## Contexto

O fix original deste item (`WindowClosePatch` movido de `Window<WindowContext>.method_0` pra `UIInputNode.Close()`) resolveu uma causa raiz real e confirmada (instanciação genérica fechada errada impedindo `WindowManager.OnClose` de disparar pra `GridWindow`) — mas o usuário reportou que o empilhamento de rig continuou em teste real, com log do host/headless dessa vez disponível.

Investigação com logs de diagnóstico temporários (`[UIFixes-Diag-002]`, adicionados em `WindowOpenPatch`/`WindowClosePatch`, já removidos neste fix) confirmou algo inesperado: durante a raid inteira, **zero** `Close()` de `GridWindow` aconteceu — todos os `Close()` do log estavam agrupados exclusivamente em transições de cena (menu→raid, carregamento do mapa, raid→menu). O usuário confirmou o hábito de jogo do jogador que reportou o bug: ele aperta **Tab** pra abrir/fechar a tela de inventário quando termina de saquear um corpo — nunca clica no botão "X" de cada painel individualmente.

## Causa raiz

`ItemUiContext.CloseAllWindows()` (nativo do EFT — arquivo `EFT.UI/ItemUiContext.cs` do dump automático tem `// DECOMPILE-ERROR` nesse tipo por causa de um método não relacionado, `QuickFindAppropriatePlace`, que quebra o ILSpy; decompilado via `ilspycmd -il` diretamente nesta sessão) é chamado sempre que uma tela do jogo fecha (via `UserInterfaceClass<T>.method_4`, o "fechar tela" genérico usado por todo `Screen` do jogo, incluindo a tela de inventário aberta/fechada pelo Tab). Lendo o IL do método:

```
CloseAllWindows() fecha, na ordem: UI.Dispose(), _itemsListWindow, _handoverItemsWindow,
_handoverQuestItemsWindow, _clothingConfirmation, ContextMenu, splitDialog_0.Hide(),
_itemTooltip, _priceTooltip, _simpleTooltip, _skillTooltip, _customizationOfferTooltip,
_taskRewardsTooltip, _taskConditionsTooltip, _achievementGlobalProgressTooltip,
+ method_0() (mais tooltips fixos: _masteringTooltip, _multiLineTooltip, _compoundTooltip).
```

**Nenhuma dessas linhas itera `list_1`** — a lista interna do próprio jogo que rastreia todo `GridWindow`/`InfoWindow` de container aberto dinamicamente (a mesma lista que `WindowManager` espia via `___list_1` em `WindowOpenPatch`/`WindowClosePatch`). `CloseAllWindows()` só fecha um conjunto **fixo** de diálogos/tooltips especiais — nunca o painel do rig de um corpo, da mochila de um baú, etc.

Fluxo real do bug: apertar Tab pra "fechar" a tela → `InventoryScreen` roda seu `Close()`/`method_4`, que chama `CloseAllWindows()` → o painel do rig do corpo **nunca recebe `Close()`** — só fica escondido junto com o `GameObject` da tela de inventário (que desativa). Ao apertar Tab de novo (pra examinar outro corpo), a tela reativa → o painel antigo (nunca fechado de verdade) reaparece **junto** com o painel novo do corpo atual. Cada ciclo de Tab com um corpo diferente soma mais um painel "fantasma" — isso é o empilhamento.

Essa causa é **anterior e independente** da que o fix original deste item corrigiu (`WindowClosePatch` cobrindo só uma instanciação genérica) — as duas causas coexistem: mesmo com `WindowClosePatch` cobrindo `GridWindow` corretamente, `Close()` nunca era chamado no caminho real de "sair do saque via Tab", então não tinha nada pro patch corrigido interceptar.

## Mudanças aplicadas

| Arquivo | Mudança |
|---|---|
| `modded/src/Patches/WindowPatches.cs` | Removidos os logs `[UIFixes-Diag-002]` temporários (causa raiz confirmada). Adicionado `CloseAllWindowsPatch`: Postfix em `ItemUiContext.CloseAllWindows()` que chama `WindowManager.Instance.CloseAll()`. |
| `modded/src/WindowManager.cs` | Novo método `CloseAll()` — chama `.Close()` em todo `GridWindow`/`InfoWindow` rastreado em `_openWindows` (itera uma cópia via `ToArray()`, já que cada `Close()` dispara o `WindowClosePatch` que remove a entrada da coleção original durante a iteração). |
| `modded/Shared.props`, `mod.json` | Bump de versão: `5.3.27` → `5.3.28`. |

**Decisão de escopo (confirmada com o usuário):** apertar Tab fecha **todos** os painéis de container/inspeção rastreados, incluindo eventuais sub-janelas da própria mochila/colete do jogador — não só as de terceiros (corpo/baú). Comportamento mais parecido com o vanilla (Tab fecha tudo de uma vez).

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila via `dotnet build` sem erros (`Tyfon.UIFixes.dll` v5.3.28, `mods/UIFixes/builds/`)
- [ ] **In-raid:** saquear corpo A, apertar Tab, saquear corpo B, apertar Tab — confirmar que o painel de A não reaparece junto com o de B. **Pendente — in-game.**
- [ ] **Fika/multiplayer:** mesmo teste em sessão host + convidado via Fika (headless) — cenário exato do relato original. **Pendente — in-game.**
- [ ] **raid1 → exit → raid2:** sem estado vazado entre raids (crítério já validado indiretamente pelo fix original do `WindowClosePatch`, mas revalidar junto). **Pendente — in-game.**
- [ ] **alt-F4 / morte / MIA:** sem exceção no `LogOutput.log`. **Pendente — in-game.**
- [ ] Memória do mod atualizada (`/update-memory`) com a lição deste fix (duas causas raiz distintas e independentes pro mesmo sintoma).

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Fix criado — causa raiz real (Tab/`CloseAllWindows` nunca fechava `GridWindow`/`InfoWindow`) diagnosticada via log de raid real com instrumentação temporária, após o fix original (review 01 do item 002) se confirmar insuficiente em teste real |
