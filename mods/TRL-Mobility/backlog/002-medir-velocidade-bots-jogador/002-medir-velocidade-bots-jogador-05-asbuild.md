# 002 — Medir velocidade de bots e jogador · As-Built

**Mod:** TRL-Mobility
**Spec funcional:** [002-medir-velocidade-bots-jogador-01-spec.md](002-medir-velocidade-bots-jogador-01-spec.md)
**Spec técnica:** [002-medir-velocidade-bots-jogador-02-spec-tech.md](002-medir-velocidade-bots-jogador-02-spec-tech.md)
**Última review técnica:** [002-medir-velocidade-bots-jogador-03-spec-tech-review-01.md](002-medir-velocidade-bots-jogador-03-spec-tech-review-01.md)
**Build inicial:** 2026-12-14

Build: cliente 0.4.0 (32.768 bytes), servidor 0.4.0 (15.872 bytes), 0 avisos. **Não instalado. Não testado em jogo.** Roteiro: [docs/02-teste-em-jogo.md](../../docs/02-teste-em-jogo.md), linhas 002-1 a 002-10.

## Arquivos alterados (build inicial)

| Ação | Arquivo | O que faz |
|---|---|---|
| CRIADO | `modded/Client/Features/SpeedReadoutFeature.cs` | Mede e mostra as velocidades |
| MODIFICADO | `modded/Client/Features/DebugOverlayFeature.cs` | Mostra a leitura; total só de mecânicas |
| MODIFICADO | `modded/Client/Core/MobilityConfig.cs` | Chave `Speed Readout` |
| MODIFICADO | `modded/Client/Plugin.cs`, `modded/Server/*` | Registra; versões 0.4.0 |

## Mudanças posteriores

| Data | Mudança |
|---|---|

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Build concluído via `/code-mod` |
