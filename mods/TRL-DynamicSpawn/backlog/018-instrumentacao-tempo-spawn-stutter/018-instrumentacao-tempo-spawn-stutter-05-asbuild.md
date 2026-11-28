# 018 — instrumentacao-tempo-spawn-stutter · As-Built

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [018-instrumentacao-tempo-spawn-stutter-01-spec.md](018-instrumentacao-tempo-spawn-stutter-01-spec.md)
**Spec técnica:** [018-instrumentacao-tempo-spawn-stutter-02-spec-tech.md](018-instrumentacao-tempo-spawn-stutter-02-spec-tech.md)
**Última review técnica:** [018-instrumentacao-tempo-spawn-stutter-03-spec-tech-review-01.md](018-instrumentacao-tempo-spawn-stutter-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-21

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Helpers/Settings.cs` | Duas novas `ConfigEntry`: `enablePerfInstrumentation` (bool, default false) e `hitchThresholdMs` (float, 16-500, default 50) na seção `Debug Logs & Developer HUD` |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs` | `Update()` novo (monitor de quadro travado); marcadores de tempo em volta da geração de perfil e do pré-carregamento dentro de `SpawnGroupBotsCoroutine` |
| CRIADO | `mods/TRL-DynamicSpawn/modded/Client/Patches/PerfInstrumentationPatches.cs` | Dois patches Harmony (`PerfInstrBuildPhasePatch`, `PerfInstrRevealPhasePatch`) medindo as fases internas "montar"/"revelar" de `BotCreatorClass`, resolvidos por assinatura |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Plugin.cs` | Registro dos dois novos patches em `Awake()` |
| MODIFICADO | `mods/TRL-DynamicSpawn/PROPRIEDADES.md` | Nova seção "Debug Logs & Developer HUD" documentando as duas `ConfigEntry` + nota de que é recurso temporário (item 018) |

## PA-NN-MM resolvidos durante o build

> Pontos da última review técnica que foram **aplicados como parte da implementação** (não como /apply-code-review posterior).

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🟡 | Resolvido antes do build (na própria spec técnica): os 4 métodos de patch (Prefix/Postfix × build/reveal) ganharam `try/catch`, com `__state = null` antes do `try` no Prefix — a instrumentação nunca pode impedir o bot de nascer |
| PA-01-02 | A — Gap · 🟡 | Resolvido antes do build: checklist §8 da spec técnica ganhou um passo de validação da própria medição (comparar `BUILD phase` de um bot pesado contra o tempo observado até ele aparecer na tela) |

## Mudanças posteriores

> Atualizado por `/apply-code-review` a cada rodada. Cada entrada lista os achados aplicados/rejeitados/pulados naquela rodada e os arquivos tocados.

(vazio inicialmente — preenchido por `/apply-code-review`)

## Pendente de validação manual (fora do escopo do `/code-mod`)

- Compilar (`/compile-mod TRL-DynamicSpawn`, build local) e confirmar que os dois patches encontram seus alvos (log de sucesso do Harmony, sem exceção de patch ausente).
- Raid com `Enable Perf Instrumentation` ligado: coletar os logs `[PERF-INSTR]` de `Profile gen`, `Pre-warm`, `BUILD phase`, `REVEAL phase` e `Frame hitch`.
- Validar a própria medição (PA-01-02): confirmar que `BUILD phase` não vem suspeitosamente perto de 0ms pra bots com equipamento pesado.
- Confirmar que o intervalo entre `BUILD phase` do líder e do primeiro seguidor de um esquadrão corresponde ao `Smooth Spawning Delay` configurado.
- Cruzar os timestamps de `Frame hitch` com os de `BUILD`/`REVEAL` pra ver se ainda há correlação mesmo com o escalonamento já ativo.
- Confirmar que, com `Enable Perf Instrumentation` desligado (padrão), nenhum log `[PERF-INSTR]` aparece.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-21 | Build concluído via `/code-mod` |
