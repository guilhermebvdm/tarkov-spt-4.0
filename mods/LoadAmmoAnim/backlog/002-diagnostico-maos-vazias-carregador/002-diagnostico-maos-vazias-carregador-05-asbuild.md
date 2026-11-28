# 002 — diagnostico-maos-vazias-carregador · As-Built

**Mod:** LoadAmmoAnim (escopo cruzado: SPT-ContinuousLoadAmmo)
**Spec funcional:** [002-diagnostico-maos-vazias-carregador-01-spec.md](002-diagnostico-maos-vazias-carregador-01-spec.md)
**Spec técnica:** [002-diagnostico-maos-vazias-carregador-02-spec-tech.md](002-diagnostico-maos-vazias-carregador-02-spec-tech.md)
**Última review técnica:** [002-diagnostico-maos-vazias-carregador-03-spec-tech-review-01.md](002-diagnostico-maos-vazias-carregador-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-24

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/LoadAmmoAnim/modded/LoadAmmoAnimClient/Diagnostics/HandsDiag.cs` | Helper `[Hands-Diag:LoadAmmo]`: ticket, snapshot, callback de reequip, coroutine de 1,5 s, linha de bloqueio de `SetEmptyHands` (throttle 1/s), leitura reflexiva do CLA em cache |
| MODIFICADO | `mods/LoadAmmoAnim/modded/LoadAmmoAnimClient/Patches/LoadAmmoAnimDriver.cs` | `PlayerSession` +`SessionStartedAt/DiagSeq/DiagLastBlockLogAt`; `PlayPutawayThenRestore(…, diagAcao)` com `TrySetLastEquippedWeapon` instrumentado; 4 chamadores em `AnimLoop` passam `acao`; `EndAcao`; diag em `CreateAndSpawnBundleController` (controller nulo / `catch`) |
| MODIFICADO | `mods/LoadAmmoAnim/modded/LoadAmmoAnimClient/Patches/ContinuousLoadAmmoCompatPatches.cs` | `ClaSetEmptyHandsPatch` loga bloqueio; `ClaTrySetLastEquippedWeaponPatch` loga teardown — retornos dos prefixes inalterados |
| MODIFICADO | `mods/LoadAmmoAnim/modded/Directory.Build.props` | `ModVersion` 1.8.16 → 1.8.17 |
| CRIADO | `mods/SPT-ContinuousLoadAmmo/modded/Utils/HandsDiag.cs` | Helper equivalente; `Begin(seq, …, fase)`; lê a sessão do LoadAmmoAnim por reflection |
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded/Controllers/LoadAmmoController.cs` | `StopLoading()` público delega a `StopLoadingInternal(acao)`; `_diagTipo/_diagAlvo/_diagSeq`; `LoadingEnd` classifica a `acao` antes de `ResetLoading()`; os 2 pontos de `TrySetLastEquippedWeapon` viram `DiagDevolve/DiagDelegado/DiagSemDevolucao` |
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded/ContinuousLoadAmmo.cs`, `ContinuousLoadAmmo.csproj`, `mods/SPT-ContinuousLoadAmmo/mod.json` | versão 1.1.15 → 1.1.16 |

## PA-NN-MM resolvidos durante o build

> A review 01 não teve 🔴; todos os 8 pontos foram resolvidos na própria spec técnica **antes** do build (ver Histórico da spec). Aqui, como foram refletidos no código.

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro · 🟢 | Linhas corrigidas só na spec; código usa `// ref:` com as linhas certas |
| PA-01-02 | A — Gap · 🟡 | `DiagSemDevolucao` nos dois pontos do CLA (`StopLoadingInternal` e rotina de fim) |
| PA-01-03 | A — Gap · 🟡 | Stubs viraram código real (compila: 0 erros, 0 avisos) |
| PA-01-04 | B — Edge · 🟡 | Sem código (hipótese de leitura); `laa.carga` já vai em toda linha |
| PA-01-05 | B — Edge · 🟢 | Sem código (nota de leitura do log) |
| PA-01-06 | A — Gap · 🟢 | `StopLoading()` público mantido; nenhuma assinatura pública/protected alterada |
| PA-01-07 | A — Gap · 🟢 | Desvios do pedido listados na §1 da spec e na resposta final |
| PA-01-08 | B — Edge · 🟢 | `AfterRoutine` só emite `MÃO VAZIA` se o jogador estiver vivo; campo `vivo=` |

## Desvios entre a spec técnica e o código

- `LoadAmmoController.DiagEstado()` usa `IsActive` (que lê `PlayerInventoryController.Interface19_0`); se o controller estiver em descarte, `HandsDiag` captura a exceção e imprime `cla=n/d`.
- Nenhum outro desvio.

## Build

| Mod | Resultado | Versão |
| --- | --- | --- |
| LoadAmmoAnim (`LoadAmmoAnimClient.dll`, `LoadAmmoAnimClientFika.dll`, `LoadAmmoAnimServer.dll`) | 0 erros · 0 avisos | 1.8.16 → **1.8.17** (confirmado em `FileVersion` do DLL; o script avisou "VERSÃO NÃO DETECTADA" por ler a versão de `Directory.Build.props`) |
| SPT-ContinuousLoadAmmo (`ContinuousLoadAmmo.dll`) | 0 erros · 0 avisos | 1.1.15 → **1.1.16** (BepInPlugin) |

Compilado **sem `--install`**: nada foi copiado para o jogo. DLLs em `mods/LoadAmmoAnim/builds/client/` e `mods/SPT-ContinuousLoadAmmo/builds/client/`.

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-24 | Build concluído via `/code-mod`; compilado via `/compile-mod` (sem `--install`). **Validação in-raid pendente (AP-06)** |
| 2026-11-13 | **Lado do CLA removido** a pedido do usuário (CLA modded-V2 **1.2.3**): apagado `Utils/HandsDiag.cs` e os helpers `Diag*`; a devolução da arma voltou a ser `TrySetLastEquippedWeapon(true)` sem callback, nos mesmos dois pontos e com as mesmas condições. O diagnóstico do LoadAmmoAnim continua no mod dele. Se as mãos vazias voltarem, o log só terá o lado do LAA |
