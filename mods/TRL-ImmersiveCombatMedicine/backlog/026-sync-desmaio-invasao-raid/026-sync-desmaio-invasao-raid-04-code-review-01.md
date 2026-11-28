# 026 — Estado de desmaio/aggro de jogador remoto não sincroniza pra quem invade a raid em andamento · Code Review 01

**Mod:** TRL-ImmersiveCombatMedicine
**Fork / Target:** `modded-V4`
**Spec funcional:** [026-sync-desmaio-invasao-raid-01-spec.md](026-sync-desmaio-invasao-raid-01-spec.md)
**Spec técnica:** [026-sync-desmaio-invasao-raid-02-spec-tech.md](026-sync-desmaio-invasao-raid-02-spec-tech.md)
**Asbuild:** [026-sync-desmaio-invasao-raid-05-asbuild.md](026-sync-desmaio-invasao-raid-05-asbuild.md)
**Data:** 2026-09-24

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 2 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B — Bug latente | 🟡 Médio | Guard defensivo para recuo de relógio em CanBroadcastFaintSync | ✅ Aplicado |
| CR-01-02 | E — Legibilidade/manutenção | 🟢 Menor | Rastreabilidade explícita com tag de referência // ref: item 026 / CR-01-01 | ✅ Aplicado |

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

### CR-01-01 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-09-24

**Guard defensivo para recuo de relógio em CanBroadcastFaintSync**

**Local:** [`mods/TRL-ImmersiveCombatMedicine/modded-V4/Fika/FikaBridge.cs:136-150`](../../modded-V4/Fika/FikaBridge.cs#L136)

**Problema:** Em `CanBroadcastFaintSync`, a checagem `if (now - lastTime < 1.0f) return false;` pressupõe monotonicidade estrita de `Time.time`. Em casos raros de transit de mapa ou recuo de frame rate/escala de tempo de engine, se `now < lastTime`, o cálculo `now - lastTime` resultaria em número negativo (passando na checagem), mas mantendo um timestamp futuro preso no cache.

**Por que importa:** Se o relógio do Unity for reiniciado em transição contínua sem recarregar o assembly, pode atrasar a liberação do debounce.

**Sugestão:** Adicionar guarda explícita: se `now < lastTime`, resetar `_lastFaintSyncBroadcastTimes[profileId] = now`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `modded-V4/Fika/FikaBridge.cs` — adicionado reset defensivo de timestamp caso `now < lastTime`.

---

### CR-01-02 · E — Legibilidade/manutenção · 🟢 Menor · ✅ Aplicado em 2026-09-24

**Rastreabilidade explícita com tag de referência // ref: item 026 / CR-01-01**

**Local:** [`mods/TRL-ImmersiveCombatMedicine/modded-V4/Fika/FikaBridge.cs:135-136`](../../modded-V4/Fika/FikaBridge.cs#L135)

**Problema:** O método `CanBroadcastFaintSync` foi introduzido para atender a review técnica PA-01-01, mas carece da tag de comentário padronizada de rastreabilidade.

**Por que importa:** A convenção do projeto exige comentários `// ref: item 026` / `// ref: CR-01-01` para contextualizar decisões para futuros agentes e desenvolvedores.

**Sugestão:** Anotar `// ref: item 026 (PA-01-01 / CR-01-01 / CR-01-02) — debounce defensivo contra tempestade de pacotes em squad`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `modded-V4/Fika/FikaBridge.cs` — adicionada anotação padronizada de rastreabilidade.

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-24 | Code review 01 criada via `/code-review` |
| 2026-09-24 | Aplicação automática de 2 achados via `/apply-code-review` — IDs aplicados: CR-01-01, CR-01-02 |
