# 015 — Crash em cadeia ao invadir raid em andamento (janela sem handler de sala pronto) · As-Built

**Mod:** FIKA
**Spec funcional:** [015-crash-coophandler-nulo-invasao-01-spec.md](015-crash-coophandler-nulo-invasao-01-spec.md)
**Spec técnica:** [015-crash-coophandler-nulo-invasao-02-spec-tech.md](015-crash-coophandler-nulo-invasao-02-spec-tech.md)
**Última review técnica:** [015-crash-coophandler-nulo-invasao-03-spec-tech-review-01.md](015-crash-coophandler-nulo-invasao-03-spec-tech-review-01.md)
**Build inicial:** 2026-09-26

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs` | `OnNetworkReceive` — cases `PlayerState` e `BTR` extraídos pros métodos `TryHandlePlayerState`/`TryHandleBTR`, com try/catch (por jogador, no case `PlayerState`) e log throttled via `_playerStateFailureCount`/`_btrFailureCount`, mesmo padrão de `TryReadAllPackets` (AUD-01-02) já existente no arquivo. |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/FikaPlugin.cs` | Bump de versão `FikaVersion` 2.4.6 → 2.4.7 (patch, fix de bug). |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Fika.Core.csproj` | `<Version>` acompanha o bump acima (2.4.7). |

## PA-NN-MM resolvidos durante o build

> Pontos da última review técnica que foram **aplicados como parte da implementação** (não como /apply-code-review posterior).

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🟡 | Try/catch do case `PlayerState` movido pra dentro do laço (por jogador) em vez de em volta do laço inteiro — uma falha isolada num jogador não descarta mais as snapshots válidas de outros jogadores no mesmo pacote. |

## Mudanças posteriores

### Rodada `/code-review` 01 (2026-09-26)

- **CR-01-01** (✅ Aplicado) — `FikaClient.cs`: mensagens de log de `TryHandlePlayerState`/`TryHandleBTR` deixaram de presumir a causa da falha ("provavelmente recebido antes de..."), ficando neutras — evita diagnóstico enganoso se o contador subir por outro motivo além da janela de invasão.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-26 | Build concluído via `/code-mod` — `Fika.Core` v2.4.7 (fork `modded-V2-instavel`) |
| 2026-09-26 | Aplicação de 1 achado de code-review 01 via `/apply-code-review` — ID: CR-01-01 |
