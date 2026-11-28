# 027 — Headless encerra raid na hora ao fechar o jogo sem extrair · As-Built

**Mod:** FIKA
**Target / Fork:** `mods/FIKA/modded-V4/`
**Spec funcional:** [027-fechar-jogo-encerra-raid-headless-01-spec.md](027-fechar-jogo-encerra-raid-headless-01-spec.md)
**Spec técnica:** [027-fechar-jogo-encerra-raid-headless-02-spec-tech.md](027-fechar-jogo-encerra-raid-headless-02-spec-tech.md)
**Última review técnica:** [027-fechar-jogo-encerra-raid-headless-03-spec-tech-review-01.md](027-fechar-jogo-encerra-raid-headless-03-spec-tech-review-01.md)
**Versão Entregue:** `2.5.2`
**Build inicial:** 2026-10-15

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | [FikaServer.cs](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L1017) | `OnPeerDisconnected`: trocado o critério de decisão da janela de espera de 5min (`WaitBeforeStopping` vs. `DisconnectHeadless` imediato) de `disconnectInfo.Reason` pra `_coopHandler.ExtractedPlayers.Count > 0 && _coopHandler.HumanPlayers.Count == 0` (`everyoneExtracted`). |
| MODIFICADO | [FikaPlugin.cs](../../modded-V4/Fika-Plugin/Fika.Core/FikaPlugin.cs#L49) | Bump de versão SemVer patch `FikaVersion` de `2.5.1` → `2.5.2`. |
| MODIFICADO | [Fika.Core.csproj](../../modded-V4/Fika-Plugin/Fika.Core/Fika.Core.csproj#L6) | `<Version>` acompanha o bump acima (`2.5.2`). |

## PA-NN-MM resolvidos durante o build

> Pontos da última review técnica que foram **aplicados como parte da implementação** (não como `/apply-code-review` posterior — a review técnica 01 já tinha sido resolvida inteiramente antes do build iniciar).

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | A — Gap · 🟡 | Condição ampliada pra exigir também `ExtractedPlayers.Count > 0` — evita que uma desconexão durante o carregamento (antes do jogador entrar em `HumanPlayers`) seja confundida com "todo mundo já extraiu". |
| PA-01-02 | A — Gap · 🟡 | Documentação do risco em §7 corrigida (não mudou código) — distingue a folga real de timing entre o caminho normal (~4s de fade) e o caminho `AutoExtract`/Transit (quase sem folga). |
| PA-01-03 | B — Edge case · 🟢 | Documentação (não mudou código) — 2 testes novos adicionados ao checklist §8 da spec técnica. |

## Binários Produzidos (Release)

- **Binário:** `Fika.Core.dll` (v2.5.2), `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/bin/Release/netstandard2.1/Fika.Core.dll` — `dotnet build -c Release` (0 erros, 1 warning pré-existente e não relacionado — conflito de versão do `System.Runtime.CompilerServices.Unsafe`).
- `Fika.Core.dll` resincronizado nas 6 pastas de `References/` do `Fika-Headless`/`Fika-Server-CSharp` + a própria `Fika-Plugin/Fika.Core/References/`. `Fika.Headless` recompilado em Release (0 erros, 0 warnings).
- **Isolamento:** Nenhuma DLL foi copiada para a pasta do jogo (`D:/SPT`), cumprindo estritamente as regras de build.

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-15 | Build concluído via `/code-mod` — `Fika.Core` v2.5.2, fork `modded-V4`. Ciclo completo (spec funcional → review-spec → spec técnica → review técnica, 3 achados resolvidos → code-mod). Validação in-game pendente (ver checklist §8 da spec técnica). |
