# 025 — Tempo da primeira onda no painel · Code Review 01

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [025-tempo-primeira-onda-painel-01-spec.md](025-tempo-primeira-onda-painel-01-spec.md)
**Spec técnica:** [025-tempo-primeira-onda-painel-02-spec-tech.md](025-tempo-primeira-onda-painel-02-spec-tech.md)
**Asbuild:** [025-tempo-primeira-onda-painel-05-asbuild.md](025-tempo-primeira-onda-painel-05-asbuild.md)
**Data:** 2026-11-09

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

Contexto: memória do mod sem snapshot recente (última entrada 2026-09-04), nenhuma pendência 🔴. Doc obrigatório: `spt-antipatterns.md`; o item não tem patch nem tipo do EFT. Revisado no estado do código após o `/code-mod` do 026 (que acrescentou `minAliveBots` à mesma conferência).

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B — Bug latente | 🟡 Médio | A conferência pós-gravação compara com o estado atual, não com o que foi enviado | ✅ Aplicado |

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

**A conferência pós-gravação compara com o estado atual, não com o que foi enviado**

**Local:** [`mods/TRL-DynamicSpawn/modded/Server/Web/Pages/Index.razor:1253-1275`](../../modded/Server/Web/Pages/Index.razor#L1253) e [`:1288-1309`](../../modded/Server/Web/Pages/Index.razor#L1288)

**Problema:** `saveConfig` envia `JSON.stringify(stateCurrent)` e espera duas respostas de rede (o POST e, agora, o `getConfig` da conferência). `verifySavedFields` lê os valores esperados de `stateCurrent` **depois** dessas esperas:

```javascript
const localPresets = stateCurrent?.presets || {};
...
if (savedMaps[mapId]?.[f] !== localVal) wrong.push(...)
```

Se o usuário mexe num slider por mapa enquanto o salvamento está em voo (o caso típico é o salvamento automático, disparado enquanto ele ainda ajusta valores), `stateCurrent` já tem o valor novo e o servidor tem o enviado. A conferência acusa "O servidor não guardou: ..." para um campo que o servidor guardou corretamente.

**Por que importa:** é exatamente o falso positivo que a conferência deveria evitar: o usuário vê um erro de gravação que não aconteceu e perde a confiança no aviso. O painel continua marcado como alterado, o que está certo, mas a mensagem fica errada. A janela entre o envio e a releitura dobrou com a conferência.

**Sugestão:** congelar o que foi enviado e conferir contra ele:

```javascript
const sentBody = JSON.stringify(stateCurrent);
const sent = JSON.parse(sentBody);
const res = await fetch("/trldynamicspawn/saveConfig", { ..., body: sentBody });
...
const wrong = await verifySavedFields(VERIFIED_MAP_FIELDS, sent);   // compara com 'sent', não com stateCurrent
```

Em `verifySavedFields(fields, sent)`, trocar `stateCurrent?.presets` por `sent?.presets`. Usar `sent` também para `stateInitial` (`stateInitial = sent;`), para que uma alteração feita durante o salvamento continue aparecendo como pendente em vez de ser marcada como salva.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto, com um ajuste: o estado "alterado" do painel é recalculado comparando o estado atual com o que foi enviado (`markDirty(JSON.stringify(stateCurrent) !== sentBody)`), para que uma mudança feita durante o salvamento continue marcada como pendente.
**Aplicação:** `Index.razor`: `saveConfig` congela `sentBody`/`sent` antes do POST; `verifySavedFields(fields, sent)` compara com o snapshot; `stateInitial = sent`.

---

## Verificado sem achado

- **Cliente:** `GetDelayBeforeFirstWaveForMap` lê `MapNameHelper.GetMapSettings` (perfil do F12 > servidor e apelidos de mapa), aplica o clamp de 0 a 120 com aviso e devolve a origem para o log. Não sobrou nenhuma leitura de `MapTimers` para a espera inicial. As duas atribuições de `warmupInterval` usam `WarmupRepeatIntervalSeconds`.
- **Config com falha de leitura:** o fallback `new TRLConfig()` leva a `MapSettings` com o padrão 30.
- **Modelos:** `DelayBeforeFirstWave` nos dois `MapSettings`. `WaveTimerConfig.DelayBeforeFirstWave` está `[Obsolete]` com padrão 30, e nenhum código o lê, por isso o build não tem aviso CS0618.
- **Painel:** o slider global e o bind que gravava em `MAP_LIST[0]` foram removidos, e nenhum outro código referencia o id antigo. O slider por mapa grava no perfil ativo. `ensureMapConfig` traz 30 como padrão. A cópia de mapa leva o campo, porque `Object.assign` copia o objeto inteiro. "Restaurar padrão" volta a 30 pelo padrão do modelo.
- **Conferência:** `getConfig` e `saveConfig` usam o mesmo `CurrentConfig` em memória (`TRLRouters.cs:35-38`, `:70-`). A conferência cobre todos os perfis e mapas e ignora campos ausentes no estado local.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-09 | Code review 01 criada via `/code-review` |
| 2026-11-09 | Aplicação automática de 1 achado via `/apply-code-review` — IDs aplicados: CR-01-01; rejeitados: nenhum |
