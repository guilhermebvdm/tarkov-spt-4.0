# 006 — Inércia só no corpo · As-Built

**Mod:** TRL-Mobility
**Spec funcional:** [006-inercia-so-corpo-01-spec.md](006-inercia-so-corpo-01-spec.md)
**Spec técnica:** [006-inercia-so-corpo-02-spec-tech.md](006-inercia-so-corpo-02-spec-tech.md)
**Build inicial:** 2026-12-14

Build: 0.10.0 (código) e 0.10.1. **Não instalado. Não testado em jogo.** Ligada por padrão desde a 0.12.0. Roteiro: [docs/02-teste-em-jogo.md](../../docs/02-teste-em-jogo.md), linhas 006-1 a 006-7. Log: `[TRL-Mobility][M-006]`.

## Arquivos alterados (build inicial)

| Ação | Arquivo | O que faz |
|---|---|---|
| CRIADO | `modded/Client/Features/InertiaFeature.cs` | Inércia do corpo, próprio e bots |
| MODIFICADO | `modded/Client/Core/MobilityConfig.cs`, `Plugin.cs` | Seção `5. Inertia` |
| MODIFICADO | `modded/Server/EssentialsCatalog.cs` | `inertia.strength` |

## Mudanças posteriores

| Data | Mudança |
|---|---|
| 2026-12-14 | 0.11.1: correções da [review 01](006-inercia-so-corpo-03-spec-tech-review-01.md) (R-13, R-15 e R-20) |
| 2026-12-14 | 0.12.0 (cliente 594.432 bytes): conta leve com teto 0,7, ligada por padrão, `Bots Too` desligada, `Inertia Cap Adjust`. Não passou por revisão independente |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Build concluído via `/code-mod` |
