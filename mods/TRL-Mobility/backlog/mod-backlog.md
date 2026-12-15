# Backlog — TRL-Mobility

> Índice de itens de backlog. Cada linha aponta para uma pasta `NNN-<slug>/` com a spec funcional, técnica e revisões.
> Origem dos itens 001–009: [reanálise das partes de corpo do StancesAndMobility](../docs/01-reanalise-corpo-stancesandmobility.md) §8, aprovada em 2026-12-14. Item 010: decisão D13 da mesma reanálise.
> **Ordem de construção:** 001 → 010 → 009 → 008 → 002 → 003 → 004 → 005 → 006 → 007 (motivos na reanálise §8). A tabela segue o número do item, não a ordem.
> **Teste em jogo:** lista única em [docs/02-teste-em-jogo.md](../docs/02-teste-em-jogo.md).

| # | Título | Resumo | Pasta | Status |
|---|---|---|---|---|
| 010 | Parte de servidor | Parte de servidor SPT própria do TRL-Mobility: guarda curvas, valores-base, valores de fábrica e o mínimo e máximo de cada ajuste, e os envia ao cliente; sem resposta, o mod fica desligado e o jogo segue normal. No F12 o jogador liga e desliga (sem depender do servidor) e ajusta por deslocamento ou multiplicador sobre a base (reanálise D13). Entra logo depois do 001, antes das mecânicas. | [010-parte-servidor/](./010-parte-servidor/) | 🟡 |
| 009 | Agachar e inclinar | Porta o C9: velocidade de agachar/levantar; velocidade de inclinar Q/E pelo `MaxTiltStep` do jogador (o valor antigo só vale para a inclinação lenta, ver reanálise §5.5). | [009-agachar-inclinar/](./009-agachar-inclinar/) | 🟡 |
| 008 | Mão ocupada em prone | Porta o C8: bloqueia o movimento deitado enquanto uma ação de mão roda (checar carregador/câmara), com chave no F12. | [008-mao-ocupada-prone/](./008-mao-ocupada-prone/) | 🟡 |
| 007 | Prender a respiração e oxigênio | Porta C10–C12: dreno extra de oxigênio pelo canal nativo, áudio de respiração e barra de oxigênio no HUD nativo abaixo da stamina de corrida (D8). | [007-prender-respiracao-oxigenio/](./007-prender-respiracao-oxigenio/) | ⚪ |
| 006 | Inércia só no corpo | Prova de conceito e porta do C5: inércia ajustada sem saturar, só nos valores do corpo, sem mexer na velocidade da arma. | [006-inercia-so-corpo/](./006-inercia-so-corpo/) | ⚪ |
| 005 | Rastejar rápido | Porta o C7 com pacote próprio: o mod é obrigatório para todos na raid (D10), então as pernas aparecem certas para todos (D4). | [005-rastejar-rapido/](./005-rastejar-rapido/) | 🟡 |
| 004 | Correr agachado | Porta o C6: correr agachado mantém a postura e acelera, com filtro por referência no postfix único de MaxSpeed. | [004-correr-agachado/](./004-correr-agachado/) | 🟡 |
| 003 | Multiplicadores de andar e correr | Porta o C3 refeito pelo resultado da medição do item 002; um único postfix em MaxSpeed; correr num ponto que o jogo usa. | [003-multiplicadores-andar-correr/](./003-multiplicadores-andar-correr/) | 🟡 |
| 002 | Medir velocidade de bots e jogador | Tela de depuração com velocidade real do jogador e do bot mais próximo; medir solo e FIKA, com e sem StancesAndMobility (D5). | [002-medir-velocidade-bots-jogador/](./002-medir-velocidade-bots-jogador/) | 🟡 |
| 001 | Esqueleto do mod | Identidade TRL, ciclo de raid, patches de raid, filtro por referência, cache e tela de depuração única com cronômetro (D6). | [001-esqueleto-mod/](./001-esqueleto-mod/) | 🟡 |

## Legenda

- ⚪ Backlog · 🟡 Em progresso · 🟢 Entregue · 🔴 Cancelado

## Fluxo

1. `/add-backlog-item <mod> <descrição>` → cria entrada + invoca `/create-spec`
2. `/create-spec <ref>` → spec funcional (critérios de aceite + corner cases)
3. `/review-spec <ref>` → editor crítico da spec funcional
4. `/create-technical-spec <ref>` → pré-código com refs ao Assembly
5. `/review-technical-spec <ref>` → cria review-NN.md (incremental); resolver até zerar
6. `/code-mod <ref>` → implementa em `modded/`
