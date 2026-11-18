# Backlog — TRL-NoPunishment

> Índice de itens de backlog. Cada linha aponta para uma pasta `NNN-<slug>/` com a spec funcional, técnica e revisões.

| # | Título | Resumo | Pasta | Status |
|---|---|---|---|---|
| 003 | Renomear para TRL-NoPunishment | Renomeia mod/GUID/namespace para `TRL-NoPunishment` (`1.0.0`) e remove override de `ReturnTimeOverrideSeconds` para não conflitar com SVM | [003-renomear-para-trl-no-punishment/](./003-renomear-para-trl-no-punishment/) | 🟢 |
| 002 | ReturnTime 120s e log do sorteio | Define `ReturnTimeOverrideSeconds = 120` no boot e loga a chance aplicada e o valor sorteado em `RollForDelete` | [002-return-time-e-log-sorteio/](./002-return-time-e-log-sorteio/) | 🟢 |
| 001 | Bloquear punições ClientLog | Impede `ClientLogCallbacks.HandleClientLog` de sobrescrever seguro, cap de bots, durabilidade e loot PMC ao receber `-1` em `/singleplayer/log` | [001-bloquear-punicoes-clientlog/](./001-bloquear-punicoes-clientlog/) | 🟢 |

## Legenda

- ⚪ Backlog · 🟡 Em progresso · 🟢 Entregue · 🔴 Cancelado

## Fluxo

1. `/add-backlog-item <mod> <descrição>` → cria entrada + invoca `/create-spec`
2. `/create-spec <ref>` → spec funcional (critérios de aceite + corner cases)
3. `/review-spec <ref>` → editor crítico da spec funcional
4. `/create-technical-spec <ref>` → pré-código com refs ao Assembly
5. `/review-technical-spec <ref>` → cria review-NN.md (incremental); resolver até zerar
6. `/code-mod <ref>` → implementa em `modded/`
