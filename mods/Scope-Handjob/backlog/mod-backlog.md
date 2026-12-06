# Backlog — Scope-Handjob

> Índice de itens de backlog. Cada linha aponta para uma pasta `NNN-<slug>/` com a spec funcional, técnica e revisões.

| # | Título | Resumo | Pasta | Status |
|---|---|---|---|---|
| 001 | Port do SPT 4.1.6 para o 4.0.13 | Revisão da conversão do Antigravity (3 defeitos corrigidos); compilado, falta validar em jogo. | [001-port-spt-41-to-40/](./001-port-spt-41-to-40/) | 🟡 |
| 002 | Mão visível para outros jogadores no FIKA | Enviar os eventos da mão esquerda (anel de zoom, troca de modo) e reproduzi-los no corpo do jogador visto pelos outros. | [002-sync-mao-fika/](./002-sync-mao-fika/) | 🟡 |

## Legenda

- ⚪ Backlog · 🟡 Em progresso · 🟢 Entregue · 🔴 Cancelado

## Fluxo

1. `/add-backlog-item <mod> <descrição>` → cria entrada + invoca `/create-spec`
2. `/create-spec <ref>` → spec funcional (critérios de aceite + corner cases)
3. `/review-spec <ref>` → editor crítico da spec funcional
4. `/create-technical-spec <ref>` → pré-código com refs ao Assembly
5. `/review-technical-spec <ref>` → cria review-NN.md (incremental); resolver até zerar
6. `/code-mod <ref>` → implementa em `modded/`
