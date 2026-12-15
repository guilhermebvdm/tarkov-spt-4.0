# 002 — Dono da postura e teclas · Review Técnica 01

**Mod:** TRL-Handling
**Spec técnica revisada:** [002-dono-postura-teclas-02-spec-tech.md](002-dono-postura-teclas-02-spec-tech.md)
**Data:** 2026-12-14

> Análise crítica da spec técnica e do código (os stubs são o código). Cada ponto recebe um ID `PA-01-MM`.

Revisão feita por um subagente independente, que não escreveu o código. Ele leu o Assembly, o FIKA e o Climbable Ladders e descompilou `SPT.Reflection` e `0Harmony`. Provou o PA-01-03 com uma compilação descartável. Memória do mod: não existe.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 13 · Total: 13
>
> Nenhum ponto pedia decisão do Guilherme; o Claude aceitou as sugestões e aplicou no código (0.3.1).

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | B | 🟡 | `Player.ChangeSpeed` é alvo pequeno; patch ligado tarde pode não rodar (inline) | ✅ Resolvido em 2026-12-14 |
| PA-01-02 | C | 🟡 | `Feature.TurnOff` pulava `OnDisable` se um `Disable()` lançasse | ✅ Resolvido em 2026-12-14 |
| PA-01-03 | C | 🟡 | `HandlingApi.ApiVersion` como `const` fica copiado no consumidor | ✅ Resolvido em 2026-12-14 |
| PA-01-04 | C | 🟢 | Alvo ausente não marcava "quebrado até reiniciar" (`PatchException`) | ✅ Resolvido em 2026-12-14 |
| PA-01-05 | B | 🟢 | Falha no `TurnOn` chamava `Disable()` em patch nunca tentado | ✅ Resolvido em 2026-12-14 |
| PA-01-06 | A | 🟢 | Sem o Climbable Ladders, aviso do Harmony no log e varredura de assemblies | ✅ Resolvido em 2026-12-14 |
| PA-01-07 | B | 🟢 | Evento de Low Ready saía antes de a mecânica estar ligada; reentrada no `SetActive` | ✅ Resolvido em 2026-12-14 |
| PA-01-08 | C | 🟢 | `ThrottledLog` global podia esconder o erro de um assinante | ✅ Resolvido em 2026-12-14 |
| PA-01-09 | B | 🟢 | Mãos nulas com arma fixa gravada (morte) gerariam erro | ✅ Resolvido em 2026-12-14 |
| PA-01-10 | B | 🟢 | Trava de escada perdida se a mecânica ligar com o jogador já na escada | ✅ Resolvido em 2026-12-14 |
| PA-01-11 | A | 🟢 | Texto de log montado com o log desligado | ✅ Resolvido em 2026-12-14 |
| PA-01-12 | A | 🟢 | Bloqueio do apoio aparecia no cronômetro sem medir nada | ✅ Resolvido em 2026-12-14 |
| PA-01-13 | B | 🟢 | `StanceInput` de uma ligação antiga ainda vivo até o fim do quadro | ✅ Resolvido em 2026-12-14 |

## Pontos

| ID | Problema e evidência | Decisão aplicada |
|---|---|---|
| PA-01-01 | `Player.cs:25795-25798` repassa a chamada (cerca de 13 bytes); o patch era ligado com a mecânica. HIPÓTESE do revisor: o Mono pode copiar o método antes. O StancesAndMobility liga o mesmo patch no carregamento (`SAM/Plugin.cs:1619`) | `ChangeSpeedPatch` ligado uma vez no `Plugin.Awake`, inerte sem `StancesFeature.CurrentOwner`. Exceção registrada ao princípio "só na sessão". Conferir no T-002-02 |
| PA-01-02 | `Core/Feature.cs:59-72` | Cada `Disable()` com `try` próprio; `OnDisable` no `finally`; `StanceInput` sai se o dono não é o atual |
| PA-01-03 | `Api/HandlingApi.cs:26`; prova: consumidor com 1, biblioteca 2, valor lido 1 | `public static int ApiVersion => 1` |
| PA-01-04 | `ModulePatch.Enable` lança `PatchException` (descompilado) | `HandlingPatch.ResolveTarget()` conferido antes de ligar; `MissingMemberException` marca quebrado até reiniciar; também testa `InnerException is HarmonyException` |
| PA-01-05 | `HarmonyLib.PatchProcessor.Unpatch` refaz o método mesmo sem patch | Só desfaz os patches tentados |
| PA-01-06 | `AccessTools.TypeByName` avisa e varre tudo | Resolvido por `Chainloader.PluginInfos["com.tarkin.ladders"]` e `Assembly.GetType` |
| PA-01-07 | `StancesFeature.cs:71-79`, `Feature.cs:41-44` | Novo `Feature.OnEnabled` depois de `IsActive = true` (Low Ready ali) e trava de reentrada no `SetActive` |
| PA-01-08 | `ThrottledLog.cs:10-21` | Limite por (item, contexto, tipo); a mensagem do assinante leva o tipo dele |
| PA-01-09 | `MovementContext.cs:1446-1455` | `newHands != null && …` |
| PA-01-10 | spec técnica §7; mod antigo `StanceManager.cs:162` | Leitura única do componente no `OnEnable` |
| PA-01-11 | `StancesFeature.cs:178-187` | Código `KeyBlock`; texto só dentro de `if (On)` |
| PA-01-12 | `ActiveMountBlockFeature.cs` | `Measured => false`; só a entrada de teclas é medida |
| PA-01-13 | `Object.Destroy` no fim do quadro | Mesma guarda do PA-01-02 |
