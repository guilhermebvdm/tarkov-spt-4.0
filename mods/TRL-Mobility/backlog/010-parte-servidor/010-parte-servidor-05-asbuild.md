# 010 — Parte de servidor · As-Built

**Mod:** TRL-Mobility
**Spec funcional:** [010-parte-servidor-01-spec.md](010-parte-servidor-01-spec.md)
**Spec técnica:** [010-parte-servidor-02-spec-tech.md](010-parte-servidor-02-spec-tech.md)
**Última review técnica:** [010-parte-servidor-03-spec-tech-review-01.md](010-parte-servidor-03-spec-tech-review-01.md)
**Build inicial:** 2026-12-14

Build: `/compile-mod TRL-Mobility` (sem `--install`): `builds/client/TRL-Mobility.dll` 0.3.0 (28.672 bytes) e `builds/server/TRL-Mobility.Server.dll` 0.3.0 (15.872 bytes), 0 avisos, 0 erros. **Não instalado. Não testado em jogo.** Roteiro: [docs/02-teste-em-jogo.md](../../docs/02-teste-em-jogo.md), linhas 010-1 a 010-5.

## Arquivos alterados (build inicial)

| Ação | Arquivo | O que faz |
|---|---|---|
| MOVIDO | `modded/*` → `modded/Client/` | Separa o projeto do cliente do projeto do servidor |
| CRIADO | `modded/Server/TRL-Mobility.Server.csproj`, `MobilityServerMetadata.cs` | Mod de servidor SPT 4.0 |
| CRIADO | `modded/Server/EssentialsCatalog.cs`, `EssentialsRouter.cs` | Catálogo de valores e rota `/trl/mobility/essentials` |
| CRIADO | `modded/Client/Core/EssentialValues.cs` | Pede, confere e guarda os valores; `Apply` do ajuste do jogador |
| MODIFICADO | `modded/Client/Plugin.cs` | Pedido no boot; `Update` só enquanto há pedido |
| MODIFICADO | `modded/Client/Core/Feature.cs`, `SessionLifecycle.cs` | Mecânica não liga sem os valores do servidor |
| MODIFICADO | `modded/Client/Features/DevTestFeature.cs`, `DebugOverlayFeature.cs` | Confere o canal; mostra o estado dos valores |

## PA-NN-MM resolvidos durante o build

Ver review 01 (PA-01-01 a PA-01-08 no código; PA-01-03 e PA-01-09 como nota).

## Mudanças posteriores

| Data | Mudança |
|---|---|

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Build concluído via `/code-mod` |
