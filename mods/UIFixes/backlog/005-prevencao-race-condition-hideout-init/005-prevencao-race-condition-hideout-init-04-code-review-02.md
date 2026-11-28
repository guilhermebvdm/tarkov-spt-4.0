# 005 — Prevenção de race condition no init do Hideout — Code Review 02

**Mod:** UIFixes  
**Target:** `modded-V2` (v5.3.34)  
**Revisor:** Claude  
**Status:** ✅ Aprovado  
**Data:** 2026-10-29  

## Conferido no jogo (`references/eft-decompiled/Assembly-CSharp/HideoutClass.cs`)
- `Init` (`:846-860`) carrega as áreas em paralelo (`method_0` preenche `AreaTemplate_0`), depois faz `Bool_1 = true` e dispara `action_4` (`OnInited`, evento em `:816`). Re-init passa por `method_5` (`Bool_1 = false`, `:901`).
- `SetInventoryController` (`:1000`) chama `method_13` (`:1005`), que percorre `AreaTemplate_0` (`:1155`): com áreas ainda não carregadas, `NullReferenceException`.
- il-index: `method_13` só é chamado por `SetInventoryController`; este só por `MainMenuControllerClass.method_5`; `Init` por `TarkovApplication.method_25` e `MainMenuControllerClass.method_21`.

## Revisado (`modded-V2/src/Patches/HideoutInitPatches.cs`)
- `HideoutSetInventoryControllerPatch`: sem áreas ou sem `Bool_1`, adia a chamada para o `OnInited` com um handler que se remove, reexecuta com a flag `_isExecutingDeferred` e loga erro. Correto.
- `HideoutMethod13SafetyPatch`: redundante (o único chamador já passou pela guarda), inofensivo.
- Observação: se o `Init` falhar com exceção, o `OnInited` nunca dispara e o inventário do Hideout fica sem configurar; nesse cenário o Hideout já estaria quebrado de qualquer forma.
