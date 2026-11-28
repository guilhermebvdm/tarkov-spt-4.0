# Backlog — TRL-ActionPOV

> Índice de itens de backlog. Cada linha aponta para uma pasta `NNN-<slug>/` com a spec funcional, técnica e revisões.

| # | Título | Resumo | Pasta | Status |
|---|---|---|---|---|
| 001 | Interação com o balanço de câmera do ICM | Estudar, quando o ActionPOV voltar ao jogo, como seu Prefix em `SetHeadRotation` (soma pitch/yaw/roll) convive com o balanço de concussão do ICM (item 029): soma dos rolls, ordem dos patches, `Player.HeadRotation` contaminada e ADS. | [001-interacao-balanco-camera-icm/](./001-interacao-balanco-camera-icm/) | ⚪ |

## Legenda

- ⚪ Backlog · 🟡 Em progresso · 🟢 Entregue · 🔴 Cancelado

## Fluxo

1. `/add-backlog-item <mod> <descrição>` → cria entrada + invoca `/create-spec`
2. `/create-spec <ref>` → spec funcional (critérios de aceite + corner cases)
3. `/review-spec <ref>` → editor crítico da spec funcional
4. `/create-technical-spec <ref>` → pré-código com refs ao Assembly
5. `/review-technical-spec <ref>` → cria review-NN.md (incremental); resolver até zerar
6. `/code-mod <ref>` → implementa em `modded/`
