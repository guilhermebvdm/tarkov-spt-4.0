# Backlog — BodyCamera

> Índice de itens de backlog. Cada linha aponta para uma pasta `NNN-<slug>/` com a spec funcional, técnica e revisões.

| # | Título | Resumo | Pasta | Status |
|---|---|---|---|---|
| 003 | camera-olha-acoes-arma | Câmera olha para o ponto de cada ação da arma (recarga, câmara, esvaziar, desengasgar, inspeção, carregador), com força 0–1 por ação no F8. Só no modded-V2. Codado, revisado (code review 01 aplicada) e compilado (2.1.1), falta teste em jogo. | [003-camera-olha-acoes-arma/](./003-camera-olha-acoes-arma/) | 🟡 |
| 002 | correcao-auditoria-01 | Corrigir no modded-V2 os 27 achados aceitos da auditoria de código 01 (lente como shader único; FIKA; fim de raid; custo por quadro). Codado, revisado (code review 01 aplicada) e compilado (2.0.1), falta teste em jogo. | [002-correcao-auditoria-01/](./002-correcao-auditoria-01/) | 🟡 |
| 001 | port-spt-41-to-40 | Port do BodyCamera 1.1.0 do SPT 4.1.6 para o 4.0.13, só troca de nomes do EFT. Compilado, não testado em jogo. | [001-port-spt-41-to-40/](./001-port-spt-41-to-40/) | 🟡 |

## Legenda

- ⚪ Backlog · 🟡 Em progresso · 🟢 Entregue · 🔴 Cancelado

## Fluxo

1. `/add-backlog-item <mod> <descrição>` → cria entrada + invoca `/create-spec`
2. `/create-spec <ref>` → spec funcional (critérios de aceite + corner cases)
3. `/review-spec <ref>` → editor crítico da spec funcional
4. `/create-technical-spec <ref>` → pré-código com refs ao Assembly
5. `/review-technical-spec <ref>` → cria review-NN.md (incremental); resolver até zerar
6. `/code-mod <ref>` → implementa em `modded/`
