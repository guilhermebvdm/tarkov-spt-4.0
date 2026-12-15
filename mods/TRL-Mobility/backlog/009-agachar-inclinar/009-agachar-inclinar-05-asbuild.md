# 009 — Agachar e inclinar · As-Built

**Mod:** TRL-Mobility
**Spec funcional:** [009-agachar-inclinar-01-spec.md](009-agachar-inclinar-01-spec.md)
**Spec técnica:** [009-agachar-inclinar-02-spec-tech.md](009-agachar-inclinar-02-spec-tech.md)
**Última review técnica:** [009-agachar-inclinar-03-spec-tech-review-02.md](009-agachar-inclinar-03-spec-tech-review-02.md)
**Build inicial:** 2026-12-14

Build: cliente 0.6.0 (44.544 bytes), servidor 0.6.0 (16.384 bytes), 0 avisos. **Não instalado. Não testado em jogo.** Roteiro: [docs/02-teste-em-jogo.md](../../docs/02-teste-em-jogo.md), linhas 009-1 a 009-7. Log: `[TRL-Mobility][M-009]`.

## Arquivos alterados (build inicial)

| Ação | Arquivo | O que faz |
|---|---|---|
| CRIADO | `modded/Client/Features/PoseSpeedFeature.cs` | Velocidades por personagem e dos bots |
| MODIFICADO | `modded/Client/Core/MobilityConfig.cs` | Seção `2. Crouch & Lean` |
| MODIFICADO | `modded/Client/Plugin.cs` | Registro, reinício e reaplicação |
| MODIFICADO | `modded/Server/EssentialsCatalog.cs` | `pose.speed` (×1,5), `lean.speed` (×1,0) |

## Mudanças posteriores

| Data | Mudança |
|---|---|
| 2026-12-14 | 0.6.1 (cliente 45.056 bytes): correções da review 02 — bots nascidos depois de ligar passam a ganhar as velocidades; sem dupla aplicação; aviso quando o StancesAndMobility está carregado; erro sem valores do servidor |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Build concluído via `/code-mod` |
