# 029 — grupos-lider-chefe-guardas · Review Técnica 01

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [029-grupos-lider-chefe-guardas-02-spec-tech.md](029-grupos-lider-chefe-guardas-02-spec-tech.md)
**Data:** 2026-11-09

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 4 · Total: 4

Memória consultada: `mods/TRL-DynamicSpawn/memory/sessions.md` (snapshot de 2026-09-04) · pendências que afetam: nenhuma nova. Docs técnicos: só `spt-antipatterns.md` (gatilho obrigatório; nenhum pacote FIKA próprio nem itens/inventário).

**Conferido e correto (sem achado):** o jogo marca como chefe o primeiro membro cuja criação termina (`BotSpawner.cs:1012-1016`) e o `ShallBeGroupParams` é o mesmo objeto em todos os membros porque `CreateWithoutProfile(botResult._profileData)` guarda a referência (`BotCreationDataClass.cs:114`); `IsBossSetted` tem setter público (`ShallBeGroupParams.cs:13`); `SetBoss(int)` está em `BotBoss.cs:151`; a busca de chefe do seguidor exige `IamBoss`, mesma zona e vaga (`BotFollower.cs:203-222`); `ProcessWave` embaralha `elites` (`DynamicSpawnManager.cs:1122`) e espera cada grupo (`:1346`). As linhas citadas do `SpawnGroupBotsCoroutine` (`:1389-1393`, `:1528`, `:1565`, `:1608`) conferem por busca.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | B — Edge Case | 🟡 Importante | A espera do líder trava a onda inteira e a decisão do usuário está em aberto | ✅ Resolvido |
| PA-01-02 | A — Gap | 🟡 Importante | Detecção de "há convidado" pode errar durante o carregamento | ✅ Resolvido |
| PA-01-03 | B — Edge Case | 🟢 Menor | Spawn adiado pelo item 030 não encerra a espera do líder | ✅ Resolvido |
| PA-01-04 | C — Erro de Lógica | 🟢 Menor | Fase 2C dependente de log não tem critério de saída explícito | ✅ Resolvido |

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

**A espera do líder trava a onda inteira e a decisão do usuário está em aberto**

**Problema:** O §7 reconhece que `ProcessWave` espera cada grupo (`yield return StartCoroutine(SpawnGroupBotsCoroutine(...))`, `:1346`) e que a nova espera pelo líder (até 30 s solo, 150 s com convidado) atrasa os grupos seguintes e a verificação do mínimo (item 026). A pergunta ficou sem resposta do usuário e a spec não escolhe.

**Por que importa:** Com FIKA e um líder lento, uma onda de vários grupos pode ficar parada por minutos, e a reposição do item 026 fica atrás dessa onda.

**Sugestão:** Escolher já: bloquear a onda por no máximo **20 s** esperando o líder; passado isso, `SpawnGroupBotsCoroutine` devolve o controle para `ProcessWave` e o resto da formação (seguidores, promoção, `EndForming`) segue numa corrotina separada (`StartCoroutine` sem `yield`), com o `FormingGroup` já ativo (por isso o teleporte e o item 026 enxergam o grupo). Registrar no §1.B e no checklist.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. Bloqueio da onda de no máximo 20 s e `FinishFormationDetached`; o grupo continua em formação para teleporte e reposição.

---

### PA-01-02 · A — Gap · 🟡 Importante · ✅ Resolvido em 2026-11-09

**Detecção de "há convidado" pode errar durante o carregamento**

**Problema:** O §1.A decide o prazo por `GetAliveHumanCount() > 1 || IsJoinPauseActive`. Um convidado que está carregando ainda não está vivo no `AllAlivePlayersList`, e a pausa de join só vale entre `OnPeerConnected` e o jogador vivo (item 022).

**Por que importa:** Um grupo disparado enquanto o convidado carrega (ou quando a pausa já terminou, mas o FIKA ainda espera o peer por bot) recebe o prazo curto de 30 s e a promoção manual pode acontecer cedo, gerando o duplo chefe que o item quer evitar.

**Sugestão:** Marcar `_hadPeerThisRaid = true` em `DynamicSpawnManager.OnPeerJoinStarted()` (item 022) e usar `GetAliveHumanCount() > 1 || _hadPeerThisRaid || IsJoinPauseActive` para o prazo de 150 s. Limpar a flag em `ClearStaticState`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. `_hadPeerThisRaid` marcado em `OnPeerJoinStarted()` e usado no prazo de 150 s.

---

### PA-01-03 · B — Edge Case · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Spawn adiado pelo item 030 não encerra a espera do líder**

**Problema:** Se o prefixo de `TryToSpawnInZoneAndDelay` devolver `false` (rede de segurança do item 030) o líder nunca é criado e o laço de espera só termina no prazo. O item 030 pré-escolhe o ponto, então o caso é raro, mas existe.

**Por que importa:** Espera de até 30/150 s por um líder que nunca virá.

**Sugestão:** Expor um campo de instância `_lastSpawnDeferred` (escrito por `NotifySpawnDeferred`, item 030, e lido logo depois da chamada de spawn do líder) e sair da espera imediatamente com `CancelForming`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. `_lastSpawnDeferred` encerra a espera do líder e cancela a formação.

---

### PA-01-04 · C — Erro de Lógica · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Fase 2C dependente de log não tem critério de saída explícito**

**Problema:** O §1.C é "proposta" e o §8 diz "conforme o log", sem dizer qual leitura do log decide aplicar ou descartar a 2C nem onde o resultado será registrado.

**Por que importa:** A fase 2C pode ser implementada sem que o dado que a justifica exista.

**Sugestão:** Acrescentar ao §8: "aplicar a 2C se o log mostrar `IamBoss=false` no chefe não nativo; descartar se mostrar `IamBoss=true` e `followers == guardas`; registrar a decisão no asbuild".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. Critério de saída da fase 2C registrado no §8 (log `IamBoss`/`followers`).

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Review técnica 01 criada via `/review-technical-spec` |
| 2026-11-09 | Pontos PA-01-01 a PA-01-04 resolvidos na spec técnica (todos aceitos pelo usuário) |
