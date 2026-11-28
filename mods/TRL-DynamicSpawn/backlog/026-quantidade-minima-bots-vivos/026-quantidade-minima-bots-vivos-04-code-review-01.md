# 026 — Quantidade mínima de bots vivos · Code Review 01

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [026-quantidade-minima-bots-vivos-01-spec.md](026-quantidade-minima-bots-vivos-01-spec.md)
**Spec técnica:** [026-quantidade-minima-bots-vivos-02-spec-tech.md](026-quantidade-minima-bots-vivos-02-spec-tech.md)
**Asbuild:** [026-quantidade-minima-bots-vivos-05-asbuild.md](026-quantidade-minima-bots-vivos-05-asbuild.md)
**Data:** 2026-11-09

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

Contexto: memória do mod sem snapshot recente, nenhuma pendência 🔴. Docs: `spt-antipatterns.md` e a skill de memory-leak (o item assina um evento do jogo e guarda estado da raid). Eventos conferidos no assembly: `BotSpawner.OnBotCreated`/`OnBotRemoved` são `event Action<BotOwner>` (`BotSpawner.cs:202`, `:204`); `OnBotRemoved` dispara dentro de `BotDied`, protegido por `IsDead` (`:657-676`).

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | E — Legibilidade | 🟢 Menor | Corpo do `try` do laço de grupos sem reindentação e campo `_minSafetyCoroutine` sem uso | ✅ Aplicado |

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

### CR-01-01 · E — Legibilidade/manutenção · 🟢 Menor · ✅ Aplicado em 2026-11-09

**Corpo do `try` do laço de grupos sem reindentação e campo `_minSafetyCoroutine` sem uso**

**Local:** `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs`, no laço `foreach (var tuple in spawnList)` de `ProcessWave` (o `try` aberto depois de `int reservedSlots = ...`) e no campo `_minSafetyCoroutine`

**Problema:**
1. O `try { ... } finally { ... }` que tira cada grupo da reserva foi aberto em volta de cerca de 190 linhas sem reindentar o corpo. O `}` que fecha o `try` fica na mesma coluna do código de dentro, o que dificulta ver onde o bloco termina. Isso importa num método que os itens 029 e 030 ainda vão editar.
2. `_minSafetyCoroutine` é atribuído em `FetchServerConfigAndStart` e zerado em `ResetMinAliveState`, mas nunca é lido. A corrotina morre pelo `StopAllCoroutines` de `StopSpawnLoops`.

**Por que importa:** só manutenção. O 029 e o 030 mexem exatamente nesse laço, e um `}` fora de lugar ali muda o escopo do `finally` sem erro de compilação.

**Sugestão:** reindentar o corpo do `try` em +4 espaços, sem mudar nenhuma linha de lógica, e remover o campo `_minSafetyCoroutine`: chamar `StartCoroutine(MinAliveSafetyLoop());` sem guardar o retorno e tirar a linha correspondente de `ResetMinAliveState`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `DynamicSpawnManager.cs`: corpo do `try` do laço de grupos de `ProcessWave` reindentado (+4 espaços, sem mudança de lógica; marcador na linha do `reservedSlots`); campo `_minSafetyCoroutine` removido (`StartCoroutine(MinAliveSafetyLoop())` sem guardar o retorno, linha retirada de `ResetMinAliveState`).

---

## Verificado sem achado

- **Evento e estado da raid:** `OnBotRemoved` é assinado no `Init` e solto em `StopSpawnLoops`, junto com `OnBotCreated`. `ResetMinAliveState` zera contagem, pendentes, reservas e flags. O componente é recriado a cada raid. O handler tem `try/catch` próprio, e uma exceção ali não interrompe os outros assinantes do evento do jogo.
- **Contagem:** `_commonAlive` sobe em `OnBotCreated` e desce em `OnBotRemoved`, só para os 4 papéis comuns (`IsNormalBotRole`). É reconciliada por varredura em cada verificação, a cada ~60 s e no início da raid. `CountCommonAlive` faz uma passada sem LINQ nem `ToArray`.
- **Reserva (PA-01-01):** dois campos atribuídos por dono, para cobrir o `StopCoroutine` que não roda o `finally` do iterador. São zerados no início do `ProcessWave`, no fim do laço (cobre o `break` por teto) e quando o `SpawnHordeLoop` para a onda por falta de humano vivo.
- **Portas:** espera inicial, primeira onda ainda não disparada, nenhum humano vivo, reposição em andamento, e pausa de join (reagenda em 10 s). O mínimo 0 desliga tudo, inclusive a rede de segurança.
- **Reposição:** o `ProcessWave` em modo reposição pula elites, Raiders e Rogues aleatórios, limita os slots ao que falta e soma os pendentes por tipo. A regra da Labs (só PMC), as zonas e a bolha são as mesmas da onda normal. A reposição roda em corrotina própria, então o `StopCoroutine(_activeWaveCoroutine)` do `SpawnHordeLoop` não a corta e o cooldown não reinicia.
- **Corrotina já concluída:** se o `ProcessWave` sair de imediato ("sem vaga"), o `yield return` do `ReplenishRoutine` retoma no quadro seguinte, então a atribuição de `_replenishCoroutine` acontece antes da limpeza. Não há identificador preso.
- **Pendentes:** expiram em 150 s, e `CancelPending` está pronto para o item 030.
- **Sobreposição temporária:** um grupo conta como reservado e "a caminho" ao mesmo tempo, entre a criação dos perfis e o fim do seu nascimento. Isso adia a reposição, nunca duplica bots, e é o lado seguro.
- **Painel:** slider de 0 a 10 com dica, textos em pt e en, padrão 3 em `ensureMapConfig`, e o campo entra na conferência pós-gravação do 025.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-09 | Code review 01 criada via `/code-review` |
| 2026-11-09 | Aplicação automática de 1 achado via `/apply-code-review` — IDs aplicados: CR-01-01; rejeitados: nenhum |
