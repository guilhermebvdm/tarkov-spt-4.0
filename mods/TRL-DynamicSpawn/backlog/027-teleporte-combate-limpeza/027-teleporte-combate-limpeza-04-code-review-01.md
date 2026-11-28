# 027 — Teleporte: combate e limpezas · Code Review 01

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [027-027-teleporte-combate-limpeza-01-spec.md](027-027-teleporte-combate-limpeza-01-spec.md)
**Spec técnica:** [027-027-teleporte-combate-limpeza-02-spec-tech.md](027-027-teleporte-combate-limpeza-02-spec-tech.md)
**Asbuild:** [027-027-teleporte-combate-limpeza-05-asbuild.md](027-027-teleporte-combate-limpeza-05-asbuild.md)
**Data:** 2026-11-10

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> > 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 0 · Total: 0

Contexto: memória do mod sem snapshot recente, nenhuma pendência 🔴. Docs: `spt-antipatterns.md`.

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| — | — | — | Nenhum achado | — |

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

Nenhum achado nesta rodada.

## Verificado sem achado

- **Combate:** `IsBotInCombat` usa membros públicos conferidos no assembly: `HaveEnemy` e `IsUnderFire` (`BotMemoryClass.cs:428-430`), `LastTimeHit` (`:209`) e `LastEnemyTimeSeen` (`:372`). Roda na primeira passada de `IsGroupEligibleForTeleport`, antes de bolha e visão. A reconferência na vez do grupo (`count:false`) não mexe nos contadores.
- **SAIN:** o nome correto é `GoalEnemy` do `BotComponent` (`SAIN/Components/BotComponent.cs:111`), que só fica preenchido com o inimigo "ativo" e "conhecido" (`Enemy.cs:292-320`, `SAINEnemyController.cs:288-290`). É equivalente ao alvo do próprio jogo e não prende o bot em combate para sempre.
- **Saída do mapa:** `LeaveData.WannaLeave` (`BotLeaveData.cs:31`). O bot não é teleportado, e a volta à patrulha não cancela a saída.
- **Limpezas:**
  - `LastEnemy` é limpo pela propriedade, que tem setter (`BotMemoryClass.cs:267`).
  - O `ComeToPatrol` inexistente foi removido.
  - `Unpause` e `RefreshStatus` existem (`PatrollingData.cs:166,419`).
  - Avisos únicos zerados no início e no fim da raid.
- **`StartCorePoint`:** é atualizado depois do `Teleport` e antes do reset. Vem de `CoversData.AICorePointsHolder.GetCorePoint` (`BotCreatorClass.cs:156`, `AICorePointHolder.cs:112`). Um ponto nulo não é escrito.
- **Ainda a confirmar em raid** (fica no asbuild): a semântica de `LastEnemyTimeSeen` e o efeito de `RefreshStatus`.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-10 | Code review 01 criada via `/code-review` |
