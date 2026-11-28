# 022 — Watchdog Passivo e Telemetria de Latência de Inventário por Limiar · Review Técnica 01

**Mod:** FIKA  
**Target / Fork:** `mods/FIKA/modded-V3-instavel/`  
**Spec técnica revisada:** [022-watchdog-passivo-telemetria-latencia-inventario-02-spec-tech.md](022-watchdog-passivo-telemetria-latencia-inventario-02-spec-tech.md)  
**Data:** 2026-09-28  

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 1 · ✅ Resolvidos: 1 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| [PA-01-01](#pa-01-01--f--qualidade--🟢-menor) | F | 🟢 | Remoção de log de pacote tardio órfão em `HandleCallbackFromServer` | ✅ Resolvido |

## Pontos

### PA-01-01 · F — Qualidade · 🟢 Menor · ✅ Resolvido

**Remoção de log de pacote tardio órfão em `HandleCallbackFromServer`**

**Problema:** Em `FikaPlayer.cs:1938-1941`, existia um bloco `else if (_recentlyTimedOutOperationIds.Remove(...))` que registrava pacotes do servidor sendo jogados no lixo como "pacotes tardios ignorados". Como callbacks não sofrem mais auto-dreno forçado, esse bloco se torna código morto.

**Por que importa:** Manter ramos mortos ou referências a `_recentlyTimedOutOperationIds` pode induzir desenvolvedores a acreditarem que o timeout ainda descarta pacotes.

**Sugestão:** Limpar o ramo obsoleto de `_recentlyTimedOutOperationIds` em `HandleCallbackFromServer` e manter apenas a resolução direta com log limpo de sucesso quando atrasado.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Incorporado nos stubs do §5 da spec técnica.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-09-28 | Review técnica 01 criada via `/review-technical-spec` — 0 bloqueadores 🔴 |
