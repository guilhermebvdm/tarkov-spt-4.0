# 025 — tempo-primeira-onda-painel · As-Built

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [025-tempo-primeira-onda-painel-01-spec.md](025-tempo-primeira-onda-painel-01-spec.md)
**Spec técnica:** [025-tempo-primeira-onda-painel-02-spec-tech.md](025-tempo-primeira-onda-painel-02-spec-tech.md)
**Últimas reviews técnicas:** [01](025-tempo-primeira-onda-painel-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-09

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Server/Models/TRLConfig.cs` | `MapSettings.DelayBeforeFirstWave` (padrão 30); `WaveTimerConfig.DelayBeforeFirstWave` marcado `[Obsolete]`, padrão 60 → 30 |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Models/TRLConfig.cs` | Mesmo campo no `MapSettings` do cliente; `WaveTimerConfig.DelayBeforeFirstWave` `[Obsolete]`, padrão 30 |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs` | Constantes `DefaultDelayBeforeFirstWave = 30`, `MaxDelayBeforeFirstWave = 120`, `WarmupRepeatIntervalSeconds = 30`; `GetDelayBeforeFirstWaveForMap(mapa, out origem)` lê `MapNameHelper.GetMapSettings` com clamp 0..120 e aviso; log da janela inicial com mapa, perfil e origem; `warmupInterval` fixo em 30 s nas duas atribuições |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Server/Web/Pages/Index.razor` | Slider global removido (HTML, leitura de `mapTimers.bigmap` e bind que gravava em `MAP_LIST[0]`); slider "espera inicial" por mapa (`mc_delay_first`, 0 a 120, passo 10) ao lado do intervalo entre ondas; `ensureMapConfig` com padrão 30; `verifySavedFields` + `VERIFIED_MAP_FIELDS` conferem a gravação; textos `toast_save_mismatch` (pt/en) |

`config.default.json` conferido sem alteração: `mapTimers` continua `{}` e o campo novo não precisa estar no arquivo (o modelo traz o padrão 30).

## Desvios da spec técnica

- **`verifySavedFields` confere todos os perfis e mapas**, não só o mapa ativo do perfil ativo, como mostrava o stub: um campo descartado em qualquer mapa vira erro. Compara apenas os campos que existem no estado local, para que o 026 só precise acrescentar `"minAliveBots"` em `VERIFIED_MAP_FIELDS`.
- **Falha da conferência** (HTTP ou exceção ao reler) também conta como "não guardou" e mantém o painel como alterado, em vez de mostrar "salvo".
- **Texto do erro traduzido** (`toast_save_mismatch` em pt e en) em vez da frase fixa do stub.
- O stub da spec mostrava o log de origem só na chamada da janela inicial; a leitura no momento da conexão (`:317`) usa `out _`, porque a linha de log da conexão já existe e a origem aparece logo depois, no início da espera.

## PA-NN-MM resolvidos durante o build

| ID | Resumo da implementação |
| --- | --- |
| PA-01-01 | `verifySavedFields` relê `getConfig` depois do `saveConfig`; diferença vira erro "O servidor não guardou: perfil/mapa.campo" e o painel continua marcado como alterado |
| PA-01-02 | Linhas do `SpawnHordeLoop` reconferidas no código antes de editar |
| PA-01-03 | Apelidos de mapa resolvidos pelo próprio `MapNameHelper.GetMapSettings` (sem código novo) |

## Mudanças posteriores

- **CR-01-01** (code-review 01): `saveConfig` congela o corpo enviado; a conferência pós-gravação e o `stateInitial` usam esse snapshot, e o painel continua marcado como alterado se algo mudou durante o salvamento.

## Verificação de compilação

`dotnet build` em pasta temporária (sem bump de versão e sem instalar): cliente 0 erros e 0 avisos; servidor 0 erros e 5 avisos (os mesmos de antes, em `ModMetadata.cs` e `TRLRouters.cs`). O `<script>` do painel foi extraído e validado com `node --check`.

## Pendente de validação manual (fora do escopo do `/code-mod`)

- Painel: salvar 0, 30 e 120 → recarregar → mesmo valor; reiniciar o servidor → mesmo valor; trocar de perfil → valores independentes; copiar mapa → leva o valor; restaurar padrão → 30.
- Painel: valor fora do passo (45 colocado direto no arquivo) aparece como 45 e não muda ao salvar sem mexer no slider.
- Painel: com um campo que o servidor não conhece em `VERIFIED_MAP_FIELDS`, o aviso de erro aparece no lugar de "salvo".
- Raid: log `Waiting Ns ... (mapa=..., perfil=..., origem=configuração do mapa (painel))` com o valor do painel; primeira onda ≈ N s depois; com N = 0 a primeira onda sai ≈1 s depois; reenchimento a cada 30 s com N = 0 e N = 120.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-09 | Build concluído via `/code-mod` |
| 2026-11-09 | Aplicação de 1 achado de code-review 01 via /apply-code-review — IDs: CR-01-01 |
