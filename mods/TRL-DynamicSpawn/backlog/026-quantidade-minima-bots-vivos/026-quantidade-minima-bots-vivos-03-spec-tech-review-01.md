# 026 — quantidade-minima-bots-vivos · Review Técnica 01

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [026-quantidade-minima-bots-vivos-02-spec-tech.md](026-quantidade-minima-bots-vivos-02-spec-tech.md)
**Data:** 2026-11-09

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 4 · Total: 4

Memória consultada: `mods/TRL-DynamicSpawn/memory/sessions.md` (snapshot de 2026-09-04) · pendências que afetam: P-6.2 (aquecimento que não converge): tratada no §7 da spec. Docs técnicos: só `spt-antipatterns.md` (gatilho obrigatório; nenhum pacote FIKA próprio nem itens/inventário).

**Conferido e correto (sem achado):** `OnBotRemoved` existe e é disparado em `BotDied` com a guarda `!bot.IsDead` (`BotSpawner.cs:204, 657-677`); `OnBotCreated` em `:1007`; o jogo zera ambos no dispose (`:638-639`); o laço sequencial por grupo (`:1346`) e o cooldown cego (`:778-779`) existem como descritos; `SpawnStopped`/`StopAllCoroutines` (`:509`) cobrem o fim de raid. O desenho por evento com agrupamento de 5 s e verificação real única atende ao critério de custo.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | B — Edge Case | 🟡 Importante | Grupos já planejados e ainda sem perfil não entram em "a caminho" | ✅ Resolvido |
| PA-01-02 | A — Gap | 🟡 Importante | Mínimo e mapa são recalculados a cada morte | ✅ Resolvido |
| PA-01-03 | A — Gap | 🟢 Menor | `_commonAlive` começa em zero | ✅ Resolvido |
| PA-01-04 | A — Gap | 🟢 Menor | Linhas do `SpawnHordeLoop` deslocadas | ✅ Resolvido |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## Pontos

### PA-01-01 · B — Edge Case · 🟡 Importante · ✅ Resolvido em 2026-11-09

**Grupos já planejados e ainda sem perfil não entram em "a caminho"**

**Problema:** `_pendingBots` só é preenchido em `SpawnGroupBotsCoroutine`, depois que `BotCreationDataClass.Create` termina (`DynamicSpawnManager.cs:1402-1436`). `ProcessWave` monta toda a `spawnList` de uma vez (`:1107-1157`) e depois cria os grupos em sequência, cada um com criação de perfil e espera de 1 a 2 s (`:1346-1360`). Uma onda de 6 grupos leva dezenas de segundos; nesse tempo, os grupos ainda não iniciados não estão em `_pendingBots`.

**Por que importa:** Se um bot comum morre no meio de uma onda em andamento, a verificação de +5 s vê poucos "a caminho" e dispara reposição para vagas que a própria onda ainda vai preencher: bots a mais que o necessário (limitado só pelo teto do mapa).

**Sugestão:** Registrar a reserva no planejamento: ao fim de `ProcessWave` (`:1157`) somar ao contador de instância `_plannedCommon` os slots comuns de cada grupo da lista e decrementar no fim de cada grupo (no `finally` do laço `foreach` de `:1160`, tanto se nasceu quanto se foi descartado/adiado). O cálculo da reposição passa a usar `_commonAlive + _pendingBots.Count + _plannedCommon`. Descartar `_plannedCommon` no fim da raid. Acrescentar ao §1, §5 e ao checklist.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. `_plannedCommon` somado no planejamento e subtraído no `finally` de cada grupo; a conta da reposição usa vivos + a caminho + reservados.

---

### PA-01-02 · A — Gap · 🟡 Importante · ✅ Resolvido em 2026-11-09

**Mínimo e mapa são recalculados a cada morte**

**Problema:** `OnCommonBotRemoved` chama `ScheduleMinCheckIfBelowMinimum`, que chama `GetMinAliveForCurrentMap` (§5). Essa função chama `GetCurrentMapName()` duas vezes (`:784-791`, com `RegisteredPlayers.OfType<Player>().FirstOrDefault` quando `MainPlayer` não tem `Location`, caso do host headless) e `MapNameHelper.GetMapSettings` (várias comparações de string). Além disso `LogOnceMinCappedWarning` é citada e não definida.

**Por que importa:** Custo e alocação em cada morte de bot, justamente o evento mais frequente em limpeza de área, contra a promessa da spec funcional de custo ~zero entre eventos.

**Sugestão:** Resolver mapa, `MapSettings`, `playerCap` e o mínimo efetivo **uma vez por raid**, ao fim de `FetchServerConfigAndStart` (a config é lida 1×/raid, item 009), em campos `_minAlive`, `_mapKey`, `_playerCapCached`; `OnCommonBotRemoved` só compara inteiros. Definir `LogOnceMinCappedWarning` com uma flag de instância (um aviso por raid).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. `ResolveMinAliveOncePerRaid()` resolve mapa, perfil, teto e mínimo uma vez; aviso único por flag de instância.

---

### PA-01-03 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-11-09

**`_commonAlive` começa em zero**

**Problema:** A contagem mantida é incrementada em `OnBotCreated` depois do `Init()`. Bots comuns criados entre o início da raid e a assinatura (`DynamicSpawnManager.cs:167`) ficam fora da conta até a primeira reconciliação (até 60 s).

**Por que importa:** Uma primeira verificação pode repor bots a mais logo no começo, se a conta iniciar abaixo da real.

**Sugestão:** No fim de `FetchServerConfigAndStart`, antes de liberar as portas, fazer `_commonAlive = CountCommonAlive()` (uma varredura, uma vez).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. Linhas corrigidas para `:723-725`; `_firstWaveDispatched` marcado em `:725`.

---

### PA-01-04 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Linhas do `SpawnHordeLoop` deslocadas**

**Problema:** O §0.5, o §2 e o §5 citam `:714-716` e `:716` para o `StopCoroutine`/`StartCoroutine(ProcessWave)`. A busca de hoje os coloca em `:723` e `:725`.

**Por que importa:** Link quebrado; a marcação de `_firstWaveDispatched` ficaria no lugar errado se alguém seguir o número.

**Sugestão:** Corrigir para `:723-725` e marcar `_firstWaveDispatched = true` logo depois de `:725`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. `_commonAlive = CountCommonAlive()` no mesmo ponto da resolução única.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Review técnica 01 criada via `/review-technical-spec` |
| 2026-11-09 | Pontos PA-01-01 a PA-01-04 resolvidos na spec técnica (todos aceitos pelo usuário) |
