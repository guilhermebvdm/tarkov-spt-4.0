# 021 — medir-janela-real-spawn-bot · Review Técnica 01

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [021-medir-janela-real-spawn-bot-02-spec-tech.md](021-medir-janela-real-spawn-bot-02-spec-tech.md)
**Data:** 2026-10-23

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 0 · Total: 0

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| — | — | — | Nenhum achado | — |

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

Nenhum achado nesta rodada. Verificação de fidelidade feita contra:

- **`BotCreatorClass.method_2`/`method_3`** ([`references/eft-decompiled/Assembly-CSharp/BotCreatorClass.cs:99-225`](../../../../references/eft-decompiled/Assembly-CSharp/BotCreatorClass.cs#L99)) — lido diretamente (não só citado de memória do item 018): confirma que `method_2` é `async Task` começando com `await Func_0(...)` (explica por que o Postfix atual mede ~0ms em host FIKA) e que `method_3` é 100% síncrono (sem `await`) — a correção proposta no §1/§5 da spec técnica bate exatamente com esse corpo.
- **`HostGameController.CreateBot`/`WaitForPlayersToLoadBotProfile`** ([`mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:195-335`](../../../FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs#L195)) — assinatura de `CreateBot` (`Task<LocalPlayer> CreateBot(GameWorld, Profile, Vector3)`) bate com o parâmetro `Func_0` do construtor de `BotCreatorClass` (`:99`), e a construção em `HostGameController.cs:579` confirma que `CreateBot` É o `Func_0` injetado — a cadeia descrita no fluxo de dados (§6 da spec técnica) está correta de ponta a ponta, não é inferência.
- **Padrão `OnBotCreated` por correlação de `Profile.Id`** — já existe código idêntico em produção (`DynamicSpawnManager.cs:1352-1360`, `:1415-1423`, spawn de esquadrão escalonado) — a spec técnica reaproveita um padrão comprovado, não inventa um mecanismo novo.
- **Limpeza de estado estático entre raids** — `RaidLifecycle.OnRaidEnd` (`:42`) e `OnWorldDestroyed` (`:59`) confirmados como hooks existentes, idempotentes, cobrindo extração/morte/MIA e alt-F4 — a chamada nova (`ClearMaterializationWindows()`) só se soma a hooks já corretos.
- **Thread-safety do `ContinueWith`** — a continuação só faz log (`ManualLogSource`, thread-safe) e leitura de `bool` estático; nenhuma API Unity é tocada fora da main thread, consistente com `csharp-mod-best-practices` §2.

Nenhum gap, edge case não coberto ou erro de lógica encontrado que justifique um achado formal.

## Status

Item pronto para `/code-mod` — nenhum bloqueador pendente.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Review técnica 01 criada via `/review-technical-spec` — 0 achados |
