# 025 — Invasor sempre spawna no mesmo ponto do host · As-Built

**Mod:** FIKA
**Spec funcional:** [025-invasor-mesmo-ponto-spawn-01-spec.md](025-invasor-mesmo-ponto-spawn-01-spec.md)
**Spec técnica:** [025-invasor-mesmo-ponto-spawn-02-spec-tech.md](025-invasor-mesmo-ponto-spawn-02-spec-tech.md)
**Última review técnica:** [025-invasor-mesmo-ponto-spawn-03-spec-tech-review-01.md](025-invasor-mesmo-ponto-spawn-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-14

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs` | `PlayersSpawnPlace = default` (`SamePlace`) → `EPlayersSpawnPlace.DifferentPlaces` no `RaidSettings` montado pro invasor (ponto de entrada "lista de jogadores online"). |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs` | Mesmo fix aplicado no ponto de entrada do MatchMaker — `RaidSettings.PlayersSpawnPlace = EPlayersSpawnPlace.DifferentPlaces` setado só quando `isInvade` é verdadeiro (raid já em andamento), não afetando o join normal de pré-raid. |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/FikaPlugin.cs` | `FikaVersion` 2.4.1 → 2.4.2 (patch, fix de bug). |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Fika.Core.csproj` | `<Version>` acompanha o bump acima. |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 (review técnica) | C — Erro de Lógica · 🟡 | Afirmação sobre reconexão nunca passar por `SelectSpawnPoint` corrigida na própria spec técnica antes do build — não mudou a implementação. |

## Investigação concluída durante o build

- **`MatchMakerUIScript.cs` confirmado como precisando do mesmo fix** (item pendente da spec técnica §2): o fluxo de invasão desse ponto de entrada reaproveita o campo `RaidSettings` compartilhado da tela inteira (usado também pra comparar local/hora/lado das raids listadas), não monta um objeto novo como o `MainMenuUIScript.cs` faz. O fix foi aplicado condicionalmente (`if (isInvade)`) só no instante de confirmar a invasão, evitando mutar esse campo compartilhado fora desse momento específico.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-14 | Build concluído via `/code-mod` — `Fika.Core` v2.4.2 (fork `modded-V4`) |
