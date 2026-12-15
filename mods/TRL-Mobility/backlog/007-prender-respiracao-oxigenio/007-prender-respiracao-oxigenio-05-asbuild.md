# 007 — Prender a respiração e oxigênio · As-Built

**Mod:** TRL-Mobility
**Spec funcional:** [007-prender-respiracao-oxigenio-01-spec.md](007-prender-respiracao-oxigenio-01-spec.md)
**Spec técnica:** [007-prender-respiracao-oxigenio-02-spec-tech.md](007-prender-respiracao-oxigenio-02-spec-tech.md)
**Build inicial:** 2026-12-14

Build: 0.11.0 (cliente 590.336 bytes, com os sons embutidos). **Não instalado. Não testado em jogo.** Roteiro: [docs/02-teste-em-jogo.md](../../docs/02-teste-em-jogo.md), linhas 007-1 a 007-8. Log: `[TRL-Mobility][M-007]`.

## Arquivos alterados (build inicial)

| Ação | Arquivo | O que faz |
|---|---|---|
| CRIADO | `modded/Client/Features/HoldBreathFeature.cs` | Gasto de oxigênio, som, barra |
| CRIADO | `modded/Client/Resources/*.ogg` | Inspirar, expirar, batimento |
| MODIFICADO | `modded/Client/TRL-Mobility.csproj`, `Core/MobilityConfig.cs`, `Plugin.cs` | Sons embutidos, seção `6. Hold Breath` |
| MODIFICADO | `modded/Server/EssentialsCatalog.cs` | `breath.oxygen` |

## Mudanças posteriores

| Data | Mudança |
|---|---|
| 2026-12-14 | 0.11.1: correções da [review 01](007-prender-respiracao-oxigenio-03-spec-tech-review-01.md) (R-11, R-12, R-14, R-16 a R-19) |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Build concluído via `/code-mod` |
