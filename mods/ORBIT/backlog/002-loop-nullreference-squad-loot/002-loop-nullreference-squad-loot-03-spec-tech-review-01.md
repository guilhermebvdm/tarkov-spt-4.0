# 002 — Loop de NullReferenceException em LootContainerAction.SumSquadLootedAlive · Review Técnica 01

**Mod:** ORBIT
**Spec técnica revisada:** [002-loop-nullreference-squad-loot-02-spec-tech.md](002-loop-nullreference-squad-loot-02-spec-tech.md)
**Data:** 2026-10-19

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

**Memória consultada:** `mods/ORBIT/memory/sessions.md` não existe — sem memória prévia deste mod. Nenhuma pendência a reportar.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | B — Edge Case | 🟡 Importante | Catch por-agente sem throttle pode reproduzir o mesmo padrão de spam do item 023 do FIKA | ✅ Resolvido |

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

### PA-01-01 · B — Edge Case · 🟡 Importante · ✅ Resolvido em 2026-10-19

**Catch por-agente em `LootContainerAction.Update()` não é throttled — mesmo agente corrompido pode voltar a gerar spam de log**

**Problema:** O stub 3 de §5 da spec técnica envolve `UpdateAgent(agent)` em `try/catch`, mas chama `Log.Error(...)` **sem throttle**, com o comentário "não throttled — é por-agente, não por-tick, então não tem o mesmo risco de spam do caso de item 002 original". Essa justificativa está errada: se o MESMO agente continuar corrompido (ex.: `m.Player` ainda "fake null" por qualquer motivo não previsto), o `catch` vai disparar `Log.Error` em TODO tick, pra aquele agente, indefinidamente — exatamente o padrão (uma linha de log por tick, sem parar) que o usuário acabou de identificar como causa real de stuttering no item 023 do FIKA (`mods/FIKA/.../023-item-travado-permanente-corpo-compartilhado-06-fix-06.md`, 8.603 linhas numa única sessão).

**Por que importa:** A camada 2 (isolamento por agente) teria, no caso de reaparecer um bug parecido, o mesmo efeito colateral de performance que este item inteiro existe pra eliminar — só que numa escala menor (um agente, não a raid toda). Não é hipotético: é o padrão EXATO que a mesma investigação desta sessão (mas no FIKA) acabou de confirmar como causador de stuttering real.

**Sugestão:** Reusar `Orbit.Helpers.TimePacing` (já usado na camada 3, `OrbitTickPatch`) também aqui — um `private readonly TimePacing _agentErrorLogPacing = new(10f);` como campo de instância de `LootContainerAction`, e gatear o `Log.Error` do catch com `_agentErrorLogPacing.Allowed()`. Aceitável que isso rate-limite o log por TASK (não por agente individual) — é um caminho de erro raro, não precisa de granularidade por-agente na própria limitação de log.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Sugestão aplicada em 02-spec-tech.md §5 (stub 3) — `_agentErrorLogPacing` adicionado, `Log.Error` agora gated por `.Allowed()`.
