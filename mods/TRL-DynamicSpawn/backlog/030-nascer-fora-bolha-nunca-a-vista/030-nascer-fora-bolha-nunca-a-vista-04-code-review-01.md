# 030 — Nascer fora da bolha, nunca à vista · Code Review 01

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [030-030-nascer-fora-bolha-nunca-a-vista-01-spec.md](030-030-nascer-fora-bolha-nunca-a-vista-01-spec.md)
**Spec técnica:** [030-030-nascer-fora-bolha-nunca-a-vista-02-spec-tech.md](030-030-nascer-fora-bolha-nunca-a-vista-02-spec-tech.md)
**Asbuild:** [030-030-nascer-fora-bolha-nunca-a-vista-05-asbuild.md](030-030-nascer-fora-bolha-nunca-a-vista-05-asbuild.md)
**Data:** 2026-11-10

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> > 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

Contexto: memória do mod sem snapshot recente, nenhuma pendência 🔴. Docs: `spt-antipatterns.md`. Um desvio do próprio build já foi corrigido antes desta review: a primeira versão do seletor tinha mudado também a ordem para chamadas do jogo; restaurada (ver asbuild).

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B — Bug latente | 🟢 Menor | `_lastGroupDeferred` é compartilhado entre a onda normal e a reposição do mínimo | ✅ Aplicado |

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

### CR-01-01 · B — Bug latente · 🟢 Menor · ✅ Aplicado em 2026-11-10

**`_lastGroupDeferred` é compartilhado entre a onda normal e a reposição do mínimo**

**Local:** `mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs` (`_lastGroupDeferred`, escrito em `SpawnGroupBotsCoroutine` e lido no `ProcessWave` logo depois do `yield return StartCoroutine(SpawnGroupBotsCoroutine(...))`)

**Problema:** a onda normal e a reposição do item 026 rodam `ProcessWave` em corrotinas diferentes ao mesmo tempo. As duas chamam `SpawnGroupBotsCoroutine`, que zera e grava o mesmo campo de instância. Se a reposição começar um grupo enquanto a onda normal está esperando o seu, o `ProcessWave` da onda normal pode ler o valor do outro grupo.

**Por que importa:** o efeito é pequeno. No pior caso, falta ou sobra uma tentativa na zona alternativa. Nunca há spawn à vista, porque toda escolha passa pelo seletor.

**Sugestão:** trocar o campo por um retorno próprio de cada chamada: `SpawnGroupBotsCoroutine(..., Action<bool> onDeferred = null)`. O `ProcessWave` passa `d => deferred = d` numa variável local e lê essa variável depois do `yield`. Remover o campo `_lastGroupDeferred`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `DynamicSpawnManager.cs`: campo `_lastGroupDeferred` removido; `SpawnGroupBotsCoroutine(..., Action<bool> onDeferred = null)` chama `onDeferred?.Invoke(true)` nos três pontos de adiamento; `ProcessWave` lê uma variável local `groupDeferred` preenchida pelo callback.

---

## Verificado sem achado

- **Mod nunca nasce à vista:** todo pedido do mod passa por `TryRequestModSpawn` → `SpawnPointSelector.Choose(modOwned:true)`, que só devolve as etapas 1 e 2, e vai ao jogo com lista de 1 ponto. Com isso, o prefix desvia na primeira checagem e o jogo usa só esse ponto (`BotSpawner.cs:524-526`, `forcedSpawn` pula `IsValidSpawn`). Não sobrou chamada a `RequestModSpawn` com `null`.
- **Rede de segurança:** um pedido do mod sem ponto que chegue ao prefix devolve `false` e chama `NotifySpawnDeferred`; nunca volta ao jogo.
- **Jogo:** ordem antiga preservada para `!modOwned` (dentro da bolha mesmo à vista, depois fora da bolha com "MASTER FALLBACK", depois devolve ao jogo). O atalho de boss/seguidor nativo também foi mantido.
- **Adiamento:**
  - A pré-checagem antes de criar perfis não consome o pool.
  - Na segunda escolha, o bot único ou o líder sem ponto chama `CancelPending` (026) e `CancelForming` (029).
  - O seguidor sem ponto sai da formação (`DropExpectedMember`).
  - O chefe sem ponto conta como tentativa falha (029). O guarda sem ponto não nasce.
  - O aviso tem limite de 1 a cada 30 s, com a contagem do período.
- **Chamadas do mod e do jogo usam a mesma lógica de avaliação**, movida sem mudança: bolha, elipse de distância segura, `LoSCache` e regra bilateral de sniper.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-10 | Code review 01 criada via `/code-review` |
| 2026-11-10 | Aplicação automática de 1 achado via `/apply-code-review` — IDs aplicados: CR-01-01; rejeitados: nenhum |
