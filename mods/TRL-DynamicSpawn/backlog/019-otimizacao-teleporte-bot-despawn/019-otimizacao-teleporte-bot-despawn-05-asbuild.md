# 019 — otimizacao-teleporte-bot-despawn · As-Built

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [019-otimizacao-teleporte-bot-despawn-01-spec.md](019-otimizacao-teleporte-bot-despawn-01-spec.md)
**Spec técnica:** [019-otimizacao-teleporte-bot-despawn-02-spec-tech.md](019-otimizacao-teleporte-bot-despawn-02-spec-tech.md)
**Última review técnica:** [019-otimizacao-teleporte-bot-despawn-03-spec-tech-review-01.md](019-otimizacao-teleporte-bot-despawn-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-21

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/TRL-DynamicSpawn/modded/Client/Components/BotDespawnManager.cs` | Cache estático de reflection em `ForceBackToPatrol` e `ResetExternalAI` (resolvido 1x por processo); `DespawnLoop` separa varredura (enfileira bots/grupos elegíveis) de teleporte (dreno escalonado com `yield return null` entre itens, try/catch próprio) — `try`/`catch` original da varredura não foi tocado |

## PA-NN-MM resolvidos durante o build

> Pontos da última review técnica que foram **aplicados como parte da implementação** (não como /apply-code-review posterior).

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🔴 | Resolvido antes do build (na própria spec técnica): o terceiro stub foi reescrito em 3 edições pontuais que preservam o `try`/`catch` original de `DespawnLoop` intacto, em vez de reabrir um `try` novo onde já existia um |

## Mudanças posteriores

> Atualizado por `/apply-code-review` a cada rodada. Cada entrada lista os achados aplicados/rejeitados/pulados naquela rodada e os arquivos tocados.

(vazio inicialmente — preenchido por `/apply-code-review`)

## Pendente de validação manual (fora do escopo do `/code-mod`)

- Compilar (`/compile-mod TRL-DynamicSpawn`, build local) e confirmar 0 erros/0 avisos novos.
- Raid com `enableSpawnBubble`/`masterDespawnToggle` ativos e `Enable Perf Instrumentation` (item 018) ligado: confirmar que não há mais engasgo de centenas de ms correlacionado com o ciclo de despawn (comparar com o log anterior que mostrou 637ms).
- Confirmar visualmente/via log que bots continuam sendo reposicionados corretamente (grupo junto, patrulha reconvocada, SAIN resetado) — comportamento idêntico ao de antes, só sem o engasgo.
- Confirmar que o intervalo entre varreduras não ficou perceptivelmente maior que o configurado.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-21 | Build concluído via `/code-mod` |
