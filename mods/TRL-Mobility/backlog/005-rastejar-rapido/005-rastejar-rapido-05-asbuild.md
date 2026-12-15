# 005 — Rastejar rápido · As-Built

**Mod:** TRL-Mobility
**Spec funcional:** [005-rastejar-rapido-01-spec.md](005-rastejar-rapido-01-spec.md)
**Spec técnica:** [005-rastejar-rapido-02-spec-tech.md](005-rastejar-rapido-02-spec-tech.md)
**Build inicial:** 2026-12-14

Build: cliente 0.9.0 (67.584 bytes), servidor 0.9.0 (17.408 bytes), 0 avisos. **Não instalado. Não testado em jogo.** Roteiro: [docs/02-teste-em-jogo.md](../../docs/02-teste-em-jogo.md), linhas 005-1 a 005-6. Log: `[TRL-Mobility][M-005]`.

## Arquivos alterados (build inicial)

| Ação | Arquivo | O que faz |
|---|---|---|
| CRIADO | `modded/Client/Features/ProneRunFeature.cs` | Rastejar rápido |
| CRIADO | `modded/Client/Net/ProneRunNet.cs` | Pacote do FIKA |
| MODIFICADO | `modded/Client/TRL-Mobility.csproj` | Referência ao FIKA |
| MODIFICADO | `modded/Client/Core/SessionLifecycle.cs`, `MobilityConfig.cs`, `Plugin.cs` | Registro, chaves, dependência fraca |
| MODIFICADO | `modded/Server/EssentialsCatalog.cs` | `pronerun.speed`, `pronerun.stamina`, `pronerun.floor` |

## Mudanças posteriores

| Data | Mudança |
|---|---|
| 2026-12-14 | Review 02 aplicada (0.10.1, cliente 75.264 bytes): R-03, R-06, R-09 |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Build concluído via `/code-mod` |
| 2026-12-14 | 0.12.4: `Prone Run` ligada por padrão (Guilherme, 23:58) |
