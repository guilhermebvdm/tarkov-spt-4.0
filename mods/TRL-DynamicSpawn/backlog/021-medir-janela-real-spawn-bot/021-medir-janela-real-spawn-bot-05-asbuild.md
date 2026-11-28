# 021 — medir-janela-real-spawn-bot · As-Built

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [021-medir-janela-real-spawn-bot-01-spec.md](021-medir-janela-real-spawn-bot-01-spec.md)
**Spec técnica:** [021-medir-janela-real-spawn-bot-02-spec-tech.md](021-medir-janela-real-spawn-bot-02-spec-tech.md)
**Última review técnica:** [021-medir-janela-real-spawn-bot-03-spec-tech-review-01.md](021-medir-janela-real-spawn-bot-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-23

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs` | Janela de materialização por `Profile.Id` (`_materializingWindows`, `OpenMaterializationWindow`/`CloseMaterializationWindow`, teto de 150s) no caminho de bot único; monitor de hitch (`Update()`) agora reporta `MaterializingBots` e varre janelas órfãs; limpeza integrada ao `ClearStaticState()` já existente (sem método novo de limpeza — desvio consciente do stub da spec técnica, ver nota abaixo) |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Patches/PerfInstrumentationPatches.cs` | Postfix de `PerfInstrBuildPhasePatch` corrigido pra aguardar a `Task` real de `method_2` via `ContinueWith`, em vez de parar o cronômetro no retorno do kick-off assíncrono |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Plugin.cs` | Assinatura de `enablePerfInstrumentation.SettingChanged` logo após `Settings.Init(Config)` — loga toggle manual via F12 em runtime |

**Desvio da spec técnica:** o stub de `§5` propunha um método público `ClearMaterializationWindows()` chamado separadamente em `RaidLifecycle.OnRaidEnd`/`OnWorldDestroyed`. Durante o build descobri que `DynamicSpawnManager.ClearStaticState()` já existe e já é chamado por `RaidLifecycle.OnRaidEnd` (`RaidLifecycle.cs:52-53`) — reaproveitei esse método em vez de criar um novo, adicionando só `_materializingWindows.Clear();` dentro dele. Mesmo resultado funcional, menos um método público desnecessário.

## PA-NN-MM resolvidos durante o build

> Pontos da última review técnica que foram **aplicados como parte da implementação**.

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| — | — | Review 01 não teve achados (0 pontos) — nada a resolver aqui |

## Mudanças posteriores

| Ref | Arquivo | Mudança |
| --- | --- | --- |
| CR-01-01 | `modded/Client/Patches/PerfInstrumentationPatches.cs` | `OurWave` do BUILD capturado no Postfix, não na continuação |
| CR-01-02 | `modded/Client/Components/DynamicSpawnManager.cs` | assinatura em `OnBotCreated` só com `perfInstr` ligado |
| CR-01-03 | `modded/Client/Components/DynamicSpawnManager.cs` | log da janela sem gate de `enableDebugLogs`; `safety-timeout` em Warning |

## Pendente de validação manual (fora do escopo do `/code-mod`)

- Compilar (`/compile-mod TRL-DynamicSpawn`, build local) e confirmar 0 erros/0 avisos novos.
- Raid solo (sem FIKA) — confirmar que a janela de materialização fecha praticamente junto com a chamada síncrona (sem regressão de comportamento/log).
- Repetir o cenário de teste de referência (host com ondas ativas + peer entrando em raid em andamento, `enablePerfInstrumentation` ligado) e confirmar que hitches durante a espera de peer aparecem com `MaterializingBots > 0` no log.
- Confirmar a causa da parada de log de 2026-10-21: repetir o teste com o toggle-log novo e ver se a parada se repete (bug real a investigar mais) ou nunca mais acontece (foi um desligamento manual via F12 não registrado antes do fix).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-23 | Build concluído via `/code-mod` |
| 2026-10-23 | Aplicação de 3 achados de code-review 01 via /apply-code-review — IDs: CR-01-01, CR-01-02, CR-01-03 |
