# 028 — Pontos próprios de spawn · Code Review 01

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [028-028-pontos-proprios-spawn-01-spec.md](028-028-pontos-proprios-spawn-01-spec.md)
**Spec técnica:** [028-028-pontos-proprios-spawn-02-spec-tech.md](028-028-pontos-proprios-spawn-02-spec-tech.md)
**Asbuild:** [028-028-pontos-proprios-spawn-05-asbuild.md](028-028-pontos-proprios-spawn-05-asbuild.md)
**Data:** 2026-11-10

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> > 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 0 · Total: 0

Contexto: memória do mod sem snapshot recente, nenhuma pendência 🔴. Docs: `spt-antipatterns.md` e a skill de memory-leak (o registro estático guarda `BotZone`).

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

- **Pontos próprios não viram "ponto de sniper" por engano:** `CustomSpawnPoint.Categories` devolve todos os bits, mas `ESpawnCategoryMask` não tem membro com "sniper" ou "marksman" (`EFT.Game.Spawning/ESpawnCategoryMask.cs`). O nome (`TRLCustomSpawn`), o `Id` (GUID) e o `Infiltration` vazio também não disparam o teste de `IsSniperSpawnPoint`.
- **Zona e `CorePointId`:** vêm do ponto de spawn do jogo mais próximo e compatível. Um ponto de PMC/Scav nunca cai numa zona de sniper, porque todo ponto de zona de sniper é tratado como de sniper.
- **Ciclo de vida:** `Build` no início da raid. `ClearStaticState` (que chama `CustomSpawnRegistry.Clear`) só roda no fim (`RaidLifecycle.cs:42-53`), então não apaga o registro no começo, e as `BotZone` não ficam presas entre raids.
- **Consumidores:** os pontos entram como candidatos no prefix (agora no `SpawnPointSelector`, item 030), nos seguidores e guardas (por meio do seletor) e no teleporte (`_teleportCandidates`). Os papéis especiais não recebem pontos próprios.
- **A observar no log da raid:** quantos pontos são descartados pelo NavMesh de 1 m. Se os pontos foram gravados acima do chão, muitos vão cair no descarte, e o aviso único mostra a contagem.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-10 | Code review 01 criada via `/code-review` |
