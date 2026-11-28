# 002 — Diagnóstico de mãos travadas na escada — Code Review 01

**Mod:** Climbable Ladders  
**Target:** `modded/` (commit `c2127c66`)  
**Revisor:** Claude  
**Status:** 🟡 Aprovado como diagnóstico; ajuste antes de publicar  
**Data:** 2026-10-29  

## Revisado
- `LadderHandsDiag.cs` (novo, ~500 linhas) e os pontos de coleta em `PlayerLadderController.cs` (`MarkExit`, `diagEntryHeight`, `Snapshot`, `BeforeReequip`, `OnReequipCallback`, `OnFallbackResult`, `AfterReequipRequested`). O diagnóstico não altera o fluxo: cada chamada é opcional (`diag?.`) e protegida.

## RV-01-01 🟡 — Sem chave para desligar
`LadderHandsDiag.TryCreate` (`:66`) cria o registro em toda saída de escada e grava com `LogInfo`/`LogWarning` (`:497-502`). Não há `ConfigEntry` nem flag estática. Aceitável enquanto se investiga; **antes de publicar**, acrescentar uma chave (desligada por padrão) ou remover.
