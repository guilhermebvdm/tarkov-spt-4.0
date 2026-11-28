# 017 — config-adicional-sobrescreve-raider-nativo · Review Técnica 01

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [017-config-adicional-sobrescreve-raider-nativo-02-spec-tech.md](017-config-adicional-sobrescreve-raider-nativo-02-spec-tech.md)
**Data:** 2026-10-21

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

Memória consultada: snapshot de 2026-09-04 (sessions.md) · pendências que afetam: nenhuma
Docs técnicos lidos (gatilho disparado): `docs/technical/spt-antipatterns.md` (obrigatório)

Todas as citações de linha da spec foram reconferidas contra `DynamicSpawnManager.cs` e `Patches.cs` atuais e batem exatamente (1667, 1669-1726, 1688, 1734-1752, 1688 removido, Patches.cs:547-554 e :557). Confirmei também, via grep isolado, que `AdjustVanillaBossWaves` e `HasNativeVanillaWave` são os **únicos** dois pontos do Client que tocam `BossSpawnScenario.BossSpawnWaves` — a afirmação da §7 ("nenhum outro patch toca `AdjustVanillaBossWaves`") está correta. A correção é mínima, cirúrgica e bem fundamentada; não encontrei erro de lógica nem gap de especificação. Pode seguir pro `/code-mod`.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | B | 🟢 Menor | Critério de teste manual "chance variando por onda" é estatisticamente difícil de confirmar numa raid só | ✅ Resolvido 2026-10-21 |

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

### PA-01-01 · B — Edge Case · 🟢 Menor · ✅ Resolvido em 2026-10-21

**Critério de teste manual "chance variando por onda" é estatisticamente difícil de confirmar numa raid só**

**Problema:** O checklist (§8) tem o item: *"Teste manual — raid em Labs com `DisableVanillaRaiders=false`: confirmar Raiders nativos nascendo nas 5 zonas originais (incluindo Gate1/Gate2), chances variando por onda (não mais um valor fixo)."* A parte "chances variando por onda" não é observável numa única raid — é uma propriedade estatística de várias ondas (35%-60%, 16 entradas) que só fica visível com volume de amostras. Como critério de teste manual de 1 raid, é mais fácil de falsificar por acaso (ex: nenhum Raider nasce numa raid, o que pode acontecer mesmo com as chances corretas) do que confirmar.

**Por que importa:** Não bloqueia a implementação nem o fix em si (que está correto), mas pode levar o usuário/testador a concluir erroneamente que o fix "não funcionou" só por não ver Raiders numa raid, ou a achar que confirmou "variação de chance" com uma amostra insuficiente pra isso.

**Sugestão:** Reescrever o item do checklist pra algo verificável numa única raid com o log de diagnóstico (que a própria spec já adiciona): *"Teste manual — raid em Labs com `DisableVanillaRaiders=false` e `enableDebugLogs=true`: no log `[SPY]`, confirmar que as ~16 entradas nativas de `pmcBot` aparecem com `VanillaChance` entre 35% e 60% (não 0%) e `VanillaZone` incluindo `BotZoneGate1`/`BotZoneGate2`, e que a mensagem é a de 'não reconhecido — intocado' pra cada uma delas."* Isso confirma o fix lendo o log, sem depender de um Raider efetivamente spawnar durante aquela sessão.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Checklist §8 da spec técnica reescrito conforme sugerido — critério agora lê o log `[SPY]` em vez de depender de observação direta numa raid só.
