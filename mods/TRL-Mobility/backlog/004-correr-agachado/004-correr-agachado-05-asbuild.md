# 004 — Correr agachado · As-Built

**Mod:** TRL-Mobility
**Spec funcional:** [004-correr-agachado-01-spec.md](004-correr-agachado-01-spec.md)
**Spec técnica:** [004-correr-agachado-02-spec-tech.md](004-correr-agachado-02-spec-tech.md)
**Última review técnica:** [004-correr-agachado-03-spec-tech-review-01.md](004-correr-agachado-03-spec-tech-review-01.md)
**Build inicial:** 2026-12-14

Build: cliente 0.8.0 (57.856 bytes), servidor 0.8.0 (16.896 bytes), 0 avisos. **Não instalado. Não testado em jogo.** Roteiro: [docs/02-teste-em-jogo.md](../../docs/02-teste-em-jogo.md), linhas 004-1 a 004-5. Log: `[TRL-Mobility][M-004]`.

## Arquivos alterados (build inicial)

| Ação | Arquivo | O que faz |
|---|---|---|
| CRIADO | `modded/Client/Features/CrouchRunFeature.cs` | Correr agachado |
| CRIADO | `modded/Client/Patches/SpeedPatches.cs` | Postfix único de velocidade (003 e 004) |
| MODIFICADO | `modded/Client/Features/WalkSprintFeature.cs` | Usa os patches compartilhados |
| MODIFICADO | `modded/Client/Core/MobilityConfig.cs`, `Plugin.cs` | Chaves `Crouch Run` |
| MODIFICADO | `modded/Server/EssentialsCatalog.cs` | `crouchrun.speed`, `crouchrun.pose`, `crouchrun.stamina` |

## Mudanças posteriores

| Data | Mudança |
|---|---|
| 2026-12-14 | Review 02 aplicada (0.10.1, cliente 75.264 bytes): R-01, R-02, R-04 |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Build concluído via `/code-mod` |
| 2026-12-14 | 0.12.3 (cliente 595.968 bytes): `Crouch Run` ligada por padrão (Guilherme, 23:58) |
