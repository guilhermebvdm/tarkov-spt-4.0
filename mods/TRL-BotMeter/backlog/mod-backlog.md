# Backlog — TRL-BotMeter

> Índice de itens de backlog. Cada linha aponta para uma pasta `NNN-<slug>/` com a spec funcional, técnica e revisões.

| # | Título | Resumo | Pasta | Status |
|---|---|---|---|---|
| 001 | Medidor de desempenho da IA dos bots | Grava por raid, em arquivo local, tempos agregados por sistema da IA, picos de frame, memória e nº de bots; sem identidade, envio manual. | [001-medidor-desempenho-ia-bots/](./001-medidor-desempenho-ia-bots/) | 🟡 |

## Anotado para depois (ainda sem item)

- **2026-11-01 — Ganchos do SAIN medem métodos vazios.** O usuário decidiu deixar a correção para depois da reanálise do Cortex; ainda não virou item.
  - **Problema:** `sain_bot` (`BotComponent.LateUpdate`) e `sain_enemy` (`SAINEnemyController.LateUpdate`) são vazios no SAIN original e no fork. Por isso o medidor nunca viu o custo real do SAIN.
  - **Correção proposta:** medir `SAIN.Components.GameWorldComponent.WorldTick` (cobre o mundo, os jogadores, o som e todos os bots), `SAIN.Components.BotComponent.ManualUpdate` (custo por bot) e as corrotinas de job (`EnemyVisionJob`, `DirectionDataJobLoop`, `EnemyPlaceJobLoop`, `PrimaryFunction` dos `SainJobTemplate`).
  - **Depois de corrigir:** refazer a comparação SAIN × vanilla do protocolo de teste do Cortex.
  - **Detalhe:** [`mods/TRL-Cortex/docs/SAIN/S02-ciclo-de-vida-custo.md` §10](../../TRL-Cortex/docs/SAIN/S02-ciclo-de-vida-custo.md).

## Legenda

- ⚪ Backlog · 🟡 Em progresso · 🟢 Entregue · 🔴 Cancelado

## Fluxo

1. `/add-backlog-item <mod> <descrição>` → cria entrada + invoca `/create-spec`
2. `/create-spec <ref>` → spec funcional (critérios de aceite + corner cases)
3. `/review-spec <ref>` → editor crítico da spec funcional
4. `/create-technical-spec <ref>` → pré-código com refs ao Assembly
5. `/review-technical-spec <ref>` → cria review-NN.md (incremental); resolver até zerar
6. `/code-mod <ref>` → implementa em `modded/`
