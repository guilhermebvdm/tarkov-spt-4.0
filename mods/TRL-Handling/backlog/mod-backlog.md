# Backlog — TRL-Handling

> Índice de itens de backlog. Cada linha aponta para uma pasta `NNN-<slug>/` com a spec funcional, técnica e revisões.
> Origem: [reanálise e arquitetura](../docs/01-reanalise-e-arquitetura.md) §6. O número do item é o do H-NNN do documento (001 = H-001).

| # | Título | Resumo | Pasta | Status |
|---|---|---|---|---|
| 001 | Base do mod | Identidade TRL, patches ligados só na raid e no hideout, estado da raid num objeto só, cronômetro de custo e convivência com o F12 do StancesAndMobility. | [001-base-mod/](./001-base-mod/) | 🟡 |
| 002 | Dono da postura e teclas | Estado único da postura (0 a 3) com pedidos por motivo e prioridade, teclas e roda do mouse, travas por evento (deitar, apoiar, arma fixa, escada), evento de troca e ponto público. | [002-dono-postura-teclas/](./002-dono-postura-teclas/) | 🟡 |
| 003 | Motor de pose | A postura move a arma: pose do servidor em seis canais nos eixos da câmera, somada como diferença à pose do jogo, ponto de giro por postura, cotovelos, proteções contra flip, posição da câmera. | [003-motor-pose/](./003-motor-pose/) | 🟡 |
| 004 | Transição por curvas | Cada canal da arma tem a própria curva por transição; a entrada na mira segue o tempo de mira da arma e a câmera não mergulha; compressão da velocidade de mira; régua no log. | [004-transicao-curvas/](./004-transicao-curvas/) | 🟡 |
| 034 | Parte de servidor | Servidor SPT próprio guarda e envia ao cliente os valores essenciais (curvas, posições-base, limites); sem resposta, as mecânicas ficam desligadas. | [034-parte-servidor/](./034-parte-servidor/) | 🟡 |
| 036 | Erro de manuseio sob estresse (depois) | Sob estresse, errar o encaixe do carregador, o cartucho da escopeta ou o ferrolho do bolt-action. Começa por estudo de viabilidade; depois do Manual Chambering. | (pasta ao abrir o item) | ⚪ |
| 037 | Destravar a arma completo (depois) | Depois de arrancar a cápsula, puxar o ferrolho duas vezes e olhar a câmara. Começa por estudo de viabilidade; depois do Manual Chambering. | (pasta ao abrir o item) | ⚪ |

## Legenda

- ⚪ Backlog · 🟡 Em progresso · 🟢 Entregue · 🔴 Cancelado

## Fluxo

1. `/add-backlog-item <mod> <descrição>` → cria entrada + invoca `/create-spec`
2. `/create-spec <ref>` → spec funcional (critérios de aceite + corner cases)
3. `/review-spec <ref>` → editor crítico da spec funcional
4. `/create-technical-spec <ref>` → pré-código com refs ao Assembly
5. `/review-technical-spec <ref>` → cria review-NN.md (incremental); resolver até zerar
6. `/code-mod <ref>` → implementa em `modded/`
