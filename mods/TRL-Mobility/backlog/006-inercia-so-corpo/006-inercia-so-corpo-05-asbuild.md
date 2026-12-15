# 006 — Inércia só no corpo · As-Built

**Mod:** TRL-Mobility
**Spec funcional:** [006-inercia-so-corpo-01-spec.md](006-inercia-so-corpo-01-spec.md)
**Spec técnica:** [006-inercia-so-corpo-02-spec-tech.md](006-inercia-so-corpo-02-spec-tech.md)
**Build inicial:** 2026-12-14

Build: 0.10.0 (código) e 0.10.1. **Não instalado. Não testado em jogo. Padrão pendente do Guilherme** (chave desligada até a resposta). Roteiro: [docs/02-teste-em-jogo.md](../../docs/02-teste-em-jogo.md), linhas 006-1 a 006-5. Log: `[TRL-Mobility][M-006]`.

## Arquivos alterados (build inicial)

| Ação | Arquivo | O que faz |
|---|---|---|
| CRIADO | `modded/Client/Features/InertiaFeature.cs` | Inércia do corpo, próprio e bots |
| MODIFICADO | `modded/Client/Core/MobilityConfig.cs`, `Plugin.cs` | Seção `5. Inertia` |
| MODIFICADO | `modded/Server/EssentialsCatalog.cs` | `inertia.strength` |

## Mudanças posteriores

| Data | Mudança |
|---|---|

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Build concluído via `/code-mod` |
