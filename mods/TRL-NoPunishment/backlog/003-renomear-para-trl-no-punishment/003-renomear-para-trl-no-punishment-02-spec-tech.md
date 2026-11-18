# 003 — Renomear para TRL-NoPunishment · Spec Técnica

**Mod:** TRL-NoPunishment
**Spec funcional:** [003-renomear-para-trl-no-punishment-01-spec.md](003-renomear-para-trl-no-punishment-01-spec.md)
**Criado:** 2026-11-18T00:36:30Z

## 1. Estratégia

Refatoração de identidade (`TRL-InsuranceControl` → `TRL-NoPunishment`, namespace `TRLNoPunishment`, `ModGuid` `com.trl.nopunishment`, versão `1.0.0`) e remoção da atribuição `cfg.ReturnTimeOverrideSeconds = 120;` em `NoPunishmentMod.OnLoad()`.

## 2. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Server/TRL-NoPunishment.csproj` | MODIFICAR | `AssemblyName`, `RootNamespace`, `Version` = `1.0.0` |
| `modded/Server/NoPunishmentMod.cs` | MODIFICAR | Novo `ModMetadata`, classe `NoPunishmentMod`, remove override de `120s`, prefixo `[NoPunishment]` |
| `modded/Server/Patches/HandleClientLogPatch.cs` | MODIFICAR | Namespace `TRLNoPunishment.Patches` |
| `modded/Server/Patches/RollForDeletePatch.cs` | MODIFICAR | Namespace `TRLNoPunishment.Patches`, usa `NoPunishmentMod` no logger, prefixo `[NoPunishment]` |

## 3. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid (AP-01) | N/A | Server-side |
| 2 | Filtro MainPlayer/Fika (AP-02) | N/A | Server-side |
| 3 | Alvos ofuscados/virtuais (AP-03) | ✅ | Mesmos alvos já validados nos itens `001` e `002` |
| 4 | API canônica / side-effects (AP-04) | ✅ | Não muta mais `InsuranceConfig` |
| 5 | Estado entre raids | ✅ | Sem estado mutável |
| 6 | ConfigEntry (AP-05) | N/A | Server-side |
| 7 | Re-invocação sem recursão (AP-07) | ✅ | Mesmos `Prefix` dos itens `001` e `002` |
| 8 | Caches/flags (AP-08) | N/A | Sem caches |
| 9 | Patch-point reconfirmado (AP-09) | ✅ | `ClientLogCallbacks.cs:75`, `InsuranceController.cs:690` |
| 10 | Skill EFT (AP-10) | N/A | Server-side |
| 11 | Pacote FIKA (AP-11) | N/A | Server-side |

