# 026 — Estado de desmaio/aggro de jogador remoto não sincroniza pra quem invade a raid em andamento · As-Built

**Mod:** TRL-ImmersiveCombatMedicine
**Fork / Target:** `modded-V4`
**Spec funcional:** [026-sync-desmaio-invasao-raid-01-spec.md](026-sync-desmaio-invasao-raid-01-spec.md)
**Spec técnica:** [026-sync-desmaio-invasao-raid-02-spec-tech.md](026-sync-desmaio-invasao-raid-02-spec-tech.md)
**Última review técnica:** [026-sync-desmaio-invasao-raid-03-spec-tech-review-01.md](026-sync-desmaio-invasao-raid-03-spec-tech-review-01.md)
**Build inicial:** 2026-09-24

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V4/Fika/FikaBridge.cs` | Adicionada escuta ao evento nativo `GameWorld.OnPersonAdd`, re-anúncio com duração remanescente (`SyncActiveFaintsOnPlayerJoined`), debounce de 1.0s e suporte a world swap / transit. |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V4/Patches/Medical/BandAidNetworkHandler.cs` | Em `OnTraumaFaintReceived`, pacotes com `DurationSeconds <= 0f` e alvos mortos no jogo nativo são descartados sem criar timers espúrios. |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V4/Patches/Trauma/TraumaState.cs` | Adicionada invocação a `FikaBridge.OnRaidEnded()` em `ResetAll()` garantindo desinscrição e limpeza de cache entre raids (AP-01/AP-04). |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V4/TRLImmersiveCombatMedicinePlugin.cs` | Integradas chamadas de ciclo de vida do `FikaBridge` em `OnRaidStartCleanup` e `Update()` (defesa N1), com bump de versão para 1.15.1. |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V4/TRL-ImmersiveCombatMedicine.csproj` | Bump de versão SemVer para 1.15.1. |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/backlog/mod-backlog.md` | Registrada entrega do item 026 com status 🟢. |

## PA-01-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | B — Edge Cases · 🟡 Importante | Implementado debounce de 1.0s por profileId (`_lastFaintSyncBroadcastTimes`) em `FikaBridge`, prevenindo spam de pacotes em conexões de squad. |
| PA-01-02 | C — Erros de Lógica · 🟡 Importante | Implementada detecção de troca de instância de `GameWorld` (World Swap / Transit) em `EnsureTrackingActive`, desinscrevendo o mundo anterior antes de assinar no novo. |
| PA-01-03 | A — Gaps · 🟢 Menor | Logs informativos formatados com 1 casa decimal e emitidos apenas quando a re-transmissão efetivamente ocorre. |

## Mudanças posteriores

### Rodada 01 (`04-code-review-01.md`) — 2026-09-24

- **CR-01-01 (🟡 Médio):** Guard defensivo em `CanBroadcastFaintSync` contra recuo de `Time.time` (world swap / transit), resetando o timestamp para `now`.
- **CR-01-02 (🟢 Menor):** Adicionada tag de rastreabilidade `// ref: item 026 (PA-01-01 / CR-01-01 / CR-01-02)` no método `CanBroadcastFaintSync`.
- **Arquivos tocados:** `modded-V4/Fika/FikaBridge.cs`.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-24 | Build inicial v1.15.1 concluído via `/code-mod` — `dotnet build` Release verde (0 erros, 0 warnings) |
| 2026-09-24 | Aplicação de 2 achados de code-review 01 via `/apply-code-review` — IDs: CR-01-01, CR-01-02 |
