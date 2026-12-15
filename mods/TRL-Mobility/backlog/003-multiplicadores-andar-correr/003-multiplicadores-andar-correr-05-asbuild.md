# 003 — Multiplicadores de andar e correr · As-Built

**Mod:** TRL-Mobility
**Spec funcional:** [003-multiplicadores-andar-correr-01-spec.md](003-multiplicadores-andar-correr-01-spec.md)
**Spec técnica:** [003-multiplicadores-andar-correr-02-spec-tech.md](003-multiplicadores-andar-correr-02-spec-tech.md)
**Última review técnica:** [003-multiplicadores-andar-correr-03-spec-tech-review-01.md](003-multiplicadores-andar-correr-03-spec-tech-review-01.md)
**Build inicial:** 2026-12-14

Build: cliente 0.7.0 (51.712 bytes), servidor 0.7.0 (16.384 bytes), 0 avisos. **Não instalado. Não testado em jogo. Construído pela leitura do código, sem medição** (decisão do Guilherme). Roteiro: [docs/02-teste-em-jogo.md](../../docs/02-teste-em-jogo.md), linhas 003-1 a 003-6. Log: `[TRL-Mobility][M-003]`.

## Arquivos alterados (build inicial)

| Ação | Arquivo | O que faz |
|---|---|---|
| CRIADO | `modded/Client/Features/WalkSprintFeature.cs` | Andar e correr, próprio e bots |
| CRIADO | `modded/Client/Core/SimulatedBots.cs` | Critério único de bot simulado aqui |
| CRIADO | `modded/Client/Core/SharedPatchSet.cs` | Patch compartilhado entre recursos |
| MODIFICADO | `modded/Client/Features/PoseSpeedFeature.cs` | Usa o critério único |
| MODIFICADO | `modded/Client/Core/MobilityConfig.cs`, `Plugin.cs` | Seção `4. Walk & Sprint` |
| MODIFICADO | `modded/Server/EssentialsCatalog.cs` | `walk.speed` ×0,9, `sprint.speed` ×0,8 |

## Mudanças posteriores

| Data | Mudança |
|---|---|
| 2026-12-14 | Review 02 aplicada (0.10.1, cliente 75.264 bytes): R-01, R-05, R-07, R-08 |
| 2026-12-14 | 0.12.0 (cliente 594.432 bytes): andar como mais um limite na lista do jogo, sem patch e sem multiplicar com peso, armadura e postura; correr ×0,9 no lugar de ×0,8. Substituída pela 0.12.1 |
| 2026-12-14 | 0.12.1 (cliente 594.432 bytes): andar volta ao multiplicador em `MaxSpeed`, agora ×0,8; correr ×0,8; o código é o da 0.11.1, com as bases novas |
| 2026-12-14 | 0.12.2 (cliente 595.968 bytes): [revisão 03](./003-multiplicadores-andar-correr-03-spec-tech-review-03.md) aplicada: R-21, R-23, R-26, R-27 e R-28 |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Build concluído via `/code-mod` |
