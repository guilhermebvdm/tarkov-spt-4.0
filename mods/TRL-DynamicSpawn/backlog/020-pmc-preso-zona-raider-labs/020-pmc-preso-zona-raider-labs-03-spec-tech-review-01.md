# 020 — pmc-preso-zona-raider-labs · Review Técnica 01

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [020-pmc-preso-zona-raider-labs-02-spec-tech.md](020-pmc-preso-zona-raider-labs-02-spec-tech.md)
**Data:** 2026-10-21

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

**Memória consultada:** snapshot de 2026-09-04 (desatualizado) · pendências que afetam: nenhuma.
**Docs técnicos lidos:** `spt-antipatterns.md` (obrigatório) — nenhuma contradição com os 11 AP encontrada; todos os checks da §9 da spec técnica marcados N/A têm razão coerente com o escopo (nenhum Harmony patch, nenhum ConfigEntry novo).

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 1 · 🟢 Menores: 1 · ✅ Resolvidos: 2 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🟢 Menor | Comentário do stub 5.8 descreve destino errado após rejeição | ✅ Resolvido |
| PA-01-02 | A — Gap | 🟡 Importante | Corner case "pool vazio após excluir Gate1/Gate2" não endereçado explicitamente | ✅ Resolvido |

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

### PA-01-01 · C — Erro de Lógica · 🟢 Menor

**Comentário do stub 5.8 descreve destino errado após rejeição em `GetHotzone`**

**Problema:** O comentário no stub 5.8 (`020-pmc-preso-zona-raider-labs-02-spec-tech.md`, bloco "Depois" de `GetHotzone`) diz: *"recusar e deixar o fallback genérico decidir"*. Isso não é o que acontece quando `BossZone.Laboratory` está explicitamente configurado para `sptUsec`/`sptBear`. Reconferindo `DynamicSpawnManager.cs:1012-1024`: se `zoneToUse` vier `null` (porque `GetHotzone` rejeitou Gate1/Gate2) **e** `gData.Info.BossZone.Laboratory` estiver configurado (não-vazio), o código entra no branch `if (!string.IsNullOrEmpty(configuredZones))` e **descarta o slot** (`continue`, log de warning "Dropping spawn... Disallowing spawn in unconfigured map zones") — nunca chega no pool genérico (`:1049`). O "fallback genérico" só é alcançado quando `BossZone.Laboratory` está **vazio** (o cenário padrão, que é o bug relatado) — não no cenário de configuração explícita que o stub 5.8 trata.

**Por que importa:** Não muda o resultado de segurança (PMC comum continua nunca nascendo em Gate1/Gate2 em nenhum dos dois casos — só muda entre "não nasce em lugar nenhum nesse ciclo" vs "nasce em outra zona do pool"), mas a explicação errada pode confundir uma revisão de código futura que tente validar o comportamento esperado contra esse comentário.

**Sugestão:** Corrigir o comentário do stub 5.8 para: `// ref: 020 — se BossZone.Laboratory estiver configurado (não-vazio) pra sptUsec/sptBear, rejeitar aqui faz o slot ser descartado neste ciclo (comportamento já existente em DynamicSpawnManager.cs:1016-1024 pra "zona configurada indisponível"); se BossZone.Laboratory estiver vazio (cenário padrão/relatado), cai no pool genérico já filtrado (passo 5.4). Em ambos os casos, PMC comum nunca nasce em Gate1/Gate2.`

**Decisão:**
- [x] Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-10-21):** Comentário do stub 5.8 corrigido na spec técnica para refletir o destino real (descarte do slot vs. pool genérico, dependendo de `BossZone.Laboratory` estar configurado ou vazio).

---

### PA-01-02 · A — Gap · 🟡 Importante

**Corner case "pool vazio após excluir Gate1/Gate2" não endereçado explicitamente**

**Problema:** A spec funcional (`020-pmc-preso-zona-raider-labs-01-spec.md`) marca com `<!-- review: ... -->` o cenário em que, depois de excluir Gate1/Gate2, nenhuma outra zona regular passa a validação de distância/LoS — pedindo decisão explícita antes do código. A spec técnica (`02-spec-tech.md`) não trata esse cenário em nenhuma seção (nem §1, nem §6 Fluxo de dados, nem §7 Riscos).

**Por que importa:** Sem essa decisão documentada, um revisor de código futuro não sabe se o comportamento atual (forçar `poolToPick[startIndex]` mesmo sem validação completa, `DynamicSpawnManager.cs:1155`) é aceitável quando o pool só tem as 3 zonas restantes (Basement/Floor1/Floor2), ou se precisa de um caminho de "pular o grupo" dedicado.

**Sugestão:** Fechar o corner case com um fato verificável: censo completo de `BotZoneName`/`BossZone` em `references/spt-source/.../locations/laboratory/base.json` mostra que a Labs tem exatamente **5** `BotZone` no total — `BotZoneBasement`, `BotZoneFloor1`, `BotZoneFloor2`, `BotZoneGate1`, `BotZoneGate2`. Excluir Gate1/Gate2 deixa exatamente as mesmas 3 zonas (`Basement`/`Floor1`/`Floor2`) que `Raiders.BossZone.Laboratory` já usa como pool próprio por padrão (`TRLConfig.cs:154`) — ou seja, "pool vazio" exigiria que nenhuma dessas 3 zonas, espalhadas pelo mapa mais compacto do jogo, estivesse dentro da bolha de distância de nenhum jogador humano simultaneamente, o que é fisicamente improvável. Adicionar esse fato à §7 (Riscos) da spec técnica como justificativa para **não** adicionar um caminho especial de "pular o grupo" — o comportamento de fallback forçado existente (`:1155`) permanece, mas agora só pode escolher entre essas 3 zonas, nunca Gate1/Gate2, porque elas já não estão no pool desde o passo 5.4.

**Decisão:**
- [x] Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-10-21):** Adicionado item em §7 (Riscos e dependências) da spec técnica documentando o censo de zonas (5 totais na Labs) e a justificativa de por que "pool vazio" é fisicamente improvável, fechando o corner case da spec funcional sem necessidade de um caminho de código novo.

---

## Status

Pode iniciar `/code-mod` — 0 🔴, e os 2 pontos levantados (🟡 e 🟢) já foram resolvidos nesta mesma revisão, com as correções aplicadas de volta na spec técnica.
