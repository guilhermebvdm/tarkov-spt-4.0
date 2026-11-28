# 026 — quantidade-minima-bots-vivos · As-Built

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [026-quantidade-minima-bots-vivos-01-spec.md](026-quantidade-minima-bots-vivos-01-spec.md)
**Spec técnica:** [026-quantidade-minima-bots-vivos-02-spec-tech.md](026-quantidade-minima-bots-vivos-02-spec-tech.md)
**Últimas reviews técnicas:** [01](026-quantidade-minima-bots-vivos-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-09

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Server/Models/TRLConfig.cs` | `MapSettings.MinAliveBots` (padrão 3) |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Models/TRLConfig.cs` | Idem no cliente |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs` | Campos e constantes do mínimo; assinatura/liberação de `BotSpawner.OnBotRemoved`; `ResolveMinAliveOncePerRaid` + `MinAliveSafetyLoop` no fim de `FetchServerConfigAndStart`; `OnCommonBotCreatedCount` no topo do `try` de `OnBotCreatedSafetySnap`; `OnCommonBotRemoved`, `ScheduleMinCheckIfBelowMinimum`, `MinAliveCheck`, `ReplenishRoutine`, `CountCommonAlive`, `SweepExpiredPending`, `CancelPending`, `ResetMinAliveState`; `ProcessWave(isFirstWave, slotLimit, replenish)`; registro de "a caminho" em `SpawnGroupBotsCoroutine`; `_firstWaveDispatched` no `SpawnHordeLoop` |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Server/Web/Pages/Index.razor` | Slider "quantidade mínima de bots comuns vivos" (`mc_min_alive`, 0 a 10) com dica; textos pt/en; `minAliveBots: 3` em `ensureMapConfig`; `"minAliveBots"` em `VERIFIED_MAP_FIELDS` (conferência pós-gravação do 025) |

## Desvios da spec técnica

- **Reserva do planejamento em dois campos** (`_plannedCommonWave` e `_plannedCommonReplenish`, somados por `PlannedCommon`) em vez de um único `_plannedCommon` com `+=`. Motivo: o `SpawnHordeLoop` para a onda anterior com `StopCoroutine`, e a Unity não executa o `finally` de um iterador parado. Cada dono **atribui** (=) a reserva ao planejar, zera no início do `ProcessWave` e no fim do laço (o `break` por teto deixa grupos não iterados), e o ramo "sem humano vivo" do `SpawnHordeLoop` zera a reserva da onda que ele parou. O `finally` por grupo continua como na spec.
- **Pendentes por tipo:** no modo reposição, BEAR e USEC somam aos respectivos vivos; qualquer outro papel comum (`assault`, `cursedAssault`) soma aos Scavs.
- **Log "No slots available"** fica atrás do log de debug no modo reposição (a reposição pode tentar a cada 10 s com o teto ocupado por especiais); na onda normal continua como antes.
- **Log de início por raid:** `Min-alive: mapa=... perfil=... minimo=... vivos_iniciais=...` em `LogInfo` (uma linha por raid), para conferir o valor efetivo sem ligar debug.
- `CancelPending` recebe `IList<Profile>` (é o tipo de `BotCreationDataClass.Profiles`) em vez de `IEnumerable`, para iterar sem alocar enumerador.
- `OnCommonBotRemoved` tem `try/catch` próprio, porque roda dentro do evento do jogo `BotSpawner.OnBotRemoved` e uma exceção ali interromperia os outros assinantes.

## PA-NN-MM resolvidos durante o build

| ID | Resumo da implementação |
| --- | --- |
| PA-01-01 | Reserva dos slots comuns planejados (`PlannedCommon`) entra na conta da reposição; sai por grupo no `finally` e é reatribuída a cada onda (ver desvio) |
| PA-01-02 | Mapa, teto e mínimo resolvidos uma vez por raid; o evento de morte só compara inteiros |
| PA-01-03 | `_commonAlive` iniciado com `CountCommonAlive()` em `ResolveMinAliveOncePerRaid` |
| PA-01-04 | Linhas do `SpawnHordeLoop` reconferidas no código antes de editar |

## Mudanças posteriores

- **CR-01-01** (code-review 01): corpo do `try` do laço de grupos reindentado; campo `_minSafetyCoroutine` removido.

## Verificação de compilação

`dotnet build` em pasta temporária (sem bump de versão e sem instalar): cliente 0 erros e 0 avisos; servidor 0 erros e 5 avisos (os mesmos de antes). `<script>` do painel validado com `node --check`.

## Pendente de validação manual (fora do escopo do `/code-mod`)

- Log por raid `Min-alive: ... minimo=N` com o valor do painel (perfil em uso).
- Matar bots comuns durante o cooldown até ficar abaixo do mínimo → log `Min-alive: ... repondo=K` e primeiro bot reposto em até ~20 s; o cooldown da onda continua contando (a próxima onda sai no horário previsto).
- Mínimo 0 → nada de reposição.
- Labs → reposição só com PMC.
- Raiders/bosses vivos não contam para o mínimo.
- Pausa de join (022) suspende a reposição e ela volta depois.
- Painel: slider salva e recarrega; trocar de perfil mantém valores independentes; copiar mapa leva o valor.
- Raid1 → sair → raid2 sem estado preso (contagem recomeça com `vivos_iniciais`).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-09 | Build concluído via `/code-mod` |
| 2026-11-09 | Aplicação de 1 achado de code-review 01 via /apply-code-review — IDs: CR-01-01 |
