# 001 — V2 otimizações e estabilidade — Code Review 02

**Mod:** SPT-ContinuousLoadAmmo  
**Target:** `modded-V2` (v1.2.0, não instalado no jogo)  
**Revisor:** Claude  
**Status:** ✅ Aprovado para teste em raid  
**Data:** 2026-10-29  

## Revisado
- `IsLoadAmmoAnimActiveOrPending` (`Controllers/LoadAmmoController.cs:371`): a varredura de todas as DLLs, que rodava **a cada troca de mãos**, agora roda uma vez e guarda um `Func<bool>` para `LoadAmmoAnimState.AnyIsOurAnimation`. Ganho real.
- `IsAtReachablePlace` (reescrita): sobe pela cadeia de contêineres até o slot do equipamento. Conferido contra o original (`modded/.../LoadAmmoController.cs:650-668`, `:732-745`): mesmos slots por modo (`_reachableOnly`: bolsos, colete, braçadeira, contêiner seguro; `_reachableAll` acrescenta mochila), mesma exclusão de `IAmmoContainer` e de contêiner não revistado, `Examined` mantido. Equivalente. (Não é O(1), é O(profundidade); `EquipmentSlot.ToString()` aloca uma string por nível, irrelevante.)
- `LoadMagazineStartPatch` / `UnloadMagazineStartPatch`: `try/catch/finally` no postfix assíncrono garante `OnLoadingEnd`.
- `ScreensPatches`: contador de profundidade + `Reset()` no fechamento do inventário (`InventoryScreenClosePatch`). `Interlocked` desnecessário (tudo na thread principal), inofensivo.
- `RegisterPlayerPatch`: `LoadAmmoUI` criada sob demanda. `ShowMagPresetsWindowPatch`: só renomeada.
- Compatibilidade com o LoadAmmoAnim preservada: `LoadAmmoController`, `Instance` (`:37`), `IsActive` (`:39`) e `StopLoadingOnHandsChange` (`:709`) com os mesmos nomes.

## Lembrete
`HandsDiag.Enabled = true`: ligado enquanto o item 002 do LoadAmmoAnim investiga; desligar antes de publicar.
