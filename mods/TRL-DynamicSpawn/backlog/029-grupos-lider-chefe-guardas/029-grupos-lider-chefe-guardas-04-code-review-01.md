# 029 — Grupos: líder, chefe e guardas · Code Review 01

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [029-grupos-lider-chefe-guardas-01-spec.md](029-grupos-lider-chefe-guardas-01-spec.md)
**Spec técnica:** [029-grupos-lider-chefe-guardas-02-spec-tech.md](029-grupos-lider-chefe-guardas-02-spec-tech.md)
**Asbuild:** [029-grupos-lider-chefe-guardas-05-asbuild.md](029-grupos-lider-chefe-guardas-05-asbuild.md)
**Data:** 2026-11-09

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

Contexto: memória do mod sem snapshot recente, nenhuma pendência 🔴. Docs: `spt-antipatterns.md` e a skill de memory-leak (o item assina eventos do jogo e guarda estado da raid).

**Defeito achado e corrigido ainda no `/code-mod`, antes desta review:** a spec mandava passar uma lista vazia como `pointsToSpawn`. Com lista não-nula o jogo não escolhe ponto (`BotSpawner.cs:524-526`), e o prefix do mod sai sem preencher para `boss*`/`follower*` (`Patches.cs:663-666`): chefe e guardas nunca nasceriam. O asbuild registra a troca para `LastChosenPoint`.

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B — Bug latente | 🟡 Médio | Nomear um líder que ainda "segue" o chefe morto pode deixá-lo sem seguidores | ✅ Aplicado |
| CR-01-02 | D — Estado entre raids | 🟢 Menor | `LastChosenPoint` estático guarda o ponto de spawns do jogo até o próximo pedido do mod | ✅ Aplicado |
| CR-01-03 | E — Legibilidade | 🟢 Menor | A spec técnica ainda descreve a "lista vazia" descartada | ✅ Aplicado |

## Categorias

- **A — Crítico** — bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente** — comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec** — código não implementa critério de aceite, corner case, ou AC da spec.
- **D — Arquitetura** — viola padrões do repo, duplica código, leak de estado, abuso de reflection.
- **E — Legibilidade/manutenção** — nomes ruins, comentário "porquê" ausente, código morto, complexidade desnecessária.
- **F — Melhoria opcional** — refactor de qualidade, micro-otimização, simplificação.

## Impacto

- 🔴 **Bloqueador** — fix obrigatório antes de fechar o item.
- 🟠 **Forte** — fix recomendado; pode ser deferido para `06-fix-NN.md` futuro.
- 🟡 **Médio** — anotar, decidir caso a caso.
- 🟢 **Menor** — opcional.

---

## Pontos

### CR-01-01 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-11-09

**Nomear um líder que ainda "segue" o chefe morto pode deixá-lo sem seguidores**

**Local:** `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs`, `EnsureSingleLeader`

**Problema:** `EnsureSingleLeader` só age quando o chefe do grupo morreu durante a formação. Ele nomeia o primeiro membro vivo com `SetBoss`, que chama `UpdateFollowers` → `OfferSelf` para os outros. `OfferSelf` recusa quem tem `BotFollower.HaveBoss` (`BotBoss.cs:195`), e `HaveBoss` é só `BossToFollow != null` (`BotFollower.cs:50`). Quando o chefe morre, `BotBoss.Dispose` chama `BotFollower.Dispose` nos seguidores (`BotBoss.cs:324-329`), mas esse `Dispose` só limpa `BossToFollow` **se o chefe ainda estiver vivo** (`BotFollower.cs:249-258`). Se o chefe já consta como morto nesse momento, todos os seguidores, inclusive o nomeado, continuam apontando para o morto. O resultado é um chefe sem seguidores e um nomeado que é chefe e "seguidor de morto" ao mesmo tempo.

**Por que importa:** é exatamente o caso que a regra do usuário quer cobrir (o chefe morreu antes de o grupo terminar de nascer). Não está confirmado: depende de `IsAlive` já ser falso no `Dispose`, e o mesmo efeito valeria para a troca na morte do próprio jogo (`BossGroup.cs:18-29`). O log de debug `Group formed ... chiefFollowers=` mostra o efeito em raid.

**Sugestão:** em `EnsureSingleLeader`, antes do `SetBoss` e só para os membros vivos do próprio grupo em formação, zerar `BotFollower.BossToFollow` quando ele aponta para um jogador morto. O setter é público; o QuestingBots faz o mesmo em `BotHiveMindMonitor.cs:293`. Não mexe em `IamBoss` nem em ninguém fora do grupo, então a regra "nunca rebaixar" continua valendo. Registrar num log de debug quantos membros foram soltos.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `DynamicSpawnManager.cs` (`EnsureSingleLeader`): antes do `SetBoss`, zera `BotFollower.BossToFollow` dos membros vivos do grupo que apontam para um chefe morto; contagem no log de debug.

---

### CR-01-02 · D — Estado entre raids · 🟢 Menor · ✅ Aplicado em 2026-11-09

**`LastChosenPoint` estático guarda o ponto de spawns do jogo até o próximo pedido do mod**

**Local:** `mods/TRL-DynamicSpawn/modded/Client/Patches/Patches.cs` (`TryToSpawnInZoneAndDelayPatch.LastChosenPoint`)

**Problema:** o prefix grava o ponto escolhido também nos spawns do jogo, que não passam por `RequestModSpawn`. Só `RequestModSpawn` zera o campo, então o último ponto de um spawn do jogo fica referenciado no campo estático até o próximo pedido do mod, inclusive de uma raid para a outra.

**Por que importa:** é só uma referência ao objeto do ponto de spawn da cena anterior, e não afeta o comportamento: `RequestModSpawn` zera o campo antes de ler. Mas é estado estático de raid sem ponto de limpeza, que o padrão do repositório não aceita.

**Sugestão:** zerar `TRLDynamicSpawn.Patches.TryToSpawnInZoneAndDelayPatch.LastChosenPoint = null;` em `DynamicSpawnManager.ClearStaticState` e em `StopSpawnLoops`. Opcionalmente, gravar o campo no prefix só quando `IsGeneratingDynamicWave` é verdadeiro.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto (sem a parte opcional).
**Aplicação:** `DynamicSpawnManager.cs`: `LastChosenPoint = null` em `ClearStaticState` e em `StopSpawnLoops`.

---

### CR-01-03 · E — Legibilidade/manutenção · 🟢 Menor · ✅ Aplicado em 2026-11-09

**A spec técnica ainda descreve a "lista vazia" descartada**

**Local:** `029-grupos-lider-chefe-guardas-02-spec-tech.md`, §0.6, §1.B, §2 (linha `Patches.cs:658, 790-791`) e o stub do grupo comum (`var leaderPoints = new List<ISpawnPoint>(1)`)

**Problema:** o asbuild registra o desvio, mas a spec continua mandando passar lista vazia, e é a spec que o item 030 vai ler. A PA-02-06 já passa obrigações ao 030 sobre o ponto do seguidor.

**Por que importa:** quem seguir a spec reintroduz o defeito que impede chefe e guardas de nascer.

**Sugestão:** reescrever na spec técnica os trechos §0.6, §1.B, §2 e o stub para o mecanismo implementado: `RequestModSpawn` com `null` e leitura de `LastChosenPoint`, com o aviso "nunca passar lista vazia ao jogo". Acrescentar uma linha no Histórico.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `029-...-02-spec-tech.md`: §0.6, §1.B, §2, stub do grupo comum e fluxo de dados reescritos para `RequestModSpawn` + `LastChosenPoint`; linha no Histórico.

---

## Verificado sem achado

- **Regra de liderança:**
  - O mod não chama mais `SetBoss` no fluxo do grupo comum, exceto em `EnsureSingleLeader`, que só age sem nenhum chefe vivo.
  - O ligador (`LinkToChief`) só faz `AddMember` e `OfferSelf`.
  - Nenhum código escreve `IamBoss = false`.
  - A checagem de chefe roda um quadro depois do `OnBotCreated`, já depois do `SetBoss` do jogo (`BotSpawner.cs:1007` e `:1012-1016`).
- **Chefe com guardas:**
  - O chefe é pedido sozinho, e os guardas só depois do `OnBotCreated` dele.
  - São no máximo 2 tentativas, com `StopSpawn` na que falhou (`BotCreationDataClass.cs:142-146`; um bot cancelado que termina de nascer depois é retirado do mapa, `BotSpawner.cs:981-995`).
  - Aviso na 1ª falha e erro na 2ª, sempre emitidos.
  - A 2ª tentativa escolhe a zona de novo.
  - Os guardas nascem na `BotZone` do chefe, e os que chegam tarde são ligados até o prazo.
  - A unidade roda em corrotina solta, e a onda segue.
- **Formação:**
  - `EndForming` é idempotente (`g.Ended`) e solta o handler mesmo quando chamado de dentro do próprio evento.
  - O prazo se estende durante a pausa de join.
  - `IsGroupForming` fica falso depois do fim.
  - O teleporte consulta o estado na primeira passada.
- **Ciclo de vida:**
  - `ResetGroupFormationState` em `StopSpawnLoops` solta os handlers de formação e de chefe/guarda. A Unity não roda o `finally` de corrotina parada, então a limpeza não depende dele.
  - `_hadPeerThisRaid` é limpo em `ClearStaticState`.
  - O componente é recriado a cada raid.
- **Pedido de spawn:**
  - `RequestModSpawn` liga e desliga `IsGeneratingDynamicWave` em `try/finally`.
  - Converte lista vazia em `null` e devolve o ponto escolhido.
  - Os chamadores passam `null` (líder e chefe) ou o ponto vizinho (seguidor e guarda).
- **Reaproveitamento:** `CreateBotDataCoroutine` mantém a nova tentativa, o recuo de dificuldade, o pré-carregamento, a instrumentação PERF e o registro "a caminho" do 026.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-09 | Code review 01 criada via `/code-review` |
| 2026-11-09 | Aplicação automática de 3 achados via `/apply-code-review` — IDs aplicados: CR-01-01, CR-01-02, CR-01-03; rejeitados: nenhum |
