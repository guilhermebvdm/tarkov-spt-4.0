# 004 — Otimização de hot-paths e correção de leaks de UI — Code Review 02

**Mod:** UIFixes  
**Target:** `modded-V2` (v5.3.34)  
**Revisor:** Claude  
**Status:** ✅ Aprovado  
**Data:** 2026-10-29  

## Revisado
- Saída antecipada com `Input.anyKeyDown` em `Update`/`Postfix` por frame: `ContextMenuShortcutPatches.cs:46`, `QuestKeysPatches.cs` (`Input.GetKeyDown(KeyCode.Return)` antes do `.R()`), `ScrollPatches.cs`, `MultiSelectPatches.cs:346` (`SelectAllPatch`). Correto: os atalhos usam `KeyboardShortcut.IsDown()`, que exige `GetKeyDown` da tecla principal no mesmo frame, então `anyKeyDown` é verdadeiro sempre que o atalho dispara.
- `QuickAccessPanelPatches.cs:111`: `HoverTrigger.Init(...)` no lugar de `+=` (sem acumular delegates). O `Init(null, null)` em `:131` está no ramo `else` (desligar o recurso), correto.
- `QueueInputPatches.cs`: cache de `PropertyInfo` por tipo de jogo e guarda `IsYourPlayer` (não afeta bots nem observados).
- `WeaponZoomPatches.cs`: não duplica `ScrollTrigger`; o teste da opção passou para dentro do callback (liga/desliga sem reiniciar).
- `PlayerModelViewPatches.cs` (`GetOrAddComponent`), `FilterStockPresetsPatches.cs` (`!InPatch`, `TryGetValue`, Toggle nulo), `RepairInteractions.cs` (`-= Noop; += Noop`), `ContextMenuPatches.cs` (instanciação duplicada removida).
- Remoção de BOM no início de ~50 arquivos: cosmético.

Sem achados.
