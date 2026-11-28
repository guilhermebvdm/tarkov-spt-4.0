# Backlog — BeltSlot

> Índice de itens de backlog. Cada linha aponta para uma pasta `NNN-<slug>/` com a spec funcional, técnica e revisões.

| # | Título | Resumo | Pasta | Status |
|---|---|---|---|---|
| 001 | correcao-stutter-nulos-ui | Correção de NullReferenceException por frame no ItemView.Update, eliminação de stuttering massivo na UI e estabilização de ciclo de vida. | [001-correcao-stutter-nulos-ui/](./001-correcao-stutter-nulos-ui/) | 🟡 |

## Legenda

- ⚪ Backlog · 🟡 Em progresso / validação · 🟢 Entregue · 🔴 Cancelado

## Fluxo

1. `/add-backlog-item <mod> <descrição>` → cria entrada + invoca `/create-spec`
2. `/create-spec <ref>` → spec funcional (critérios de aceite + corner cases)
3. `/review-spec <ref>` → editor crítico da spec funcional
4. `/create-technical-spec <ref>` → pré-código com refs ao Assembly
5. `/review-technical-spec <ref>` → cria review-NN.md (incremental); resolver até zerar
6. `/code-mod <ref>` → implementa em `modded/`
