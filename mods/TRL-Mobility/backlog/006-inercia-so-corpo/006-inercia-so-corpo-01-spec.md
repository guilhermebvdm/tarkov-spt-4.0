# 006 — Inércia só no corpo

**Mod:** TRL-Mobility
**Status:** Em progresso (**padrão da chave e da força aguardando o Guilherme**)
**Criado:** 2026-12-14

## Visão geral

Refaz o C5 do TRL-StancesAndMobility ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) §5.3): deixa o corpo mais pesado (arrancada, freada, troca de direção, inclinar e pular), sem mexer na velocidade de virar a arma, que é do TRL-Handling.

## Comportamento atual

- A inércia ×3,0 do StancesAndMobility nunca chegou ao personagem do jogador nem aos bots (achado 1, por leitura do código). Hoje o jogo roda com a inércia normal; qualquer padrão ligado é uma sensação nova.

## Comportamento desejado

- Seção `5. Inertia`: `Body Inertia` (chave), `Inertia Strength Adjust` (soma à força base do servidor), `Bots Too (Host/Headless)`.
- Força de 0 a 1 que leva a inércia do jogo em direção ao máximo do jogo: 0 = a do jogo, 1 = sempre o máximo. Nunca passa do máximo (o ×3 antigo passaria, achado 2).
- Próprio personagem pela chave dele; bots pela chave `Bots Too` de quem os simula (desenho do 003 e do 009); personagem de outro jogador nunca.
- Com "Use Inertia" desligado no FIKA, o personagem fica sem a inércia do Mobility.

## Padrão (decisão do Guilherme, pendente)

Pergunta enviada em 2026-12-14 22:58: desligada (recomendação do Claude: nunca foi testado como ele sente em jogo), ligada com força leve 0,3, ou ligada com força média 0,5. Até a resposta, o código fica com a chave **desligada** (o jogo como ele joga hoje) e força base 0,3, usada só por quem ligar a chave.

**Para a escolha:** a força pesa mais em quem está leve. Com 0,3, a inércia 0 vira 0,30; a inércia 1 (peso máximo do jogo) continua 1. Se a ideia for que o peso da carga é que deixe o corpo mais lento, a conta precisa ser outra.

### Resposta do Guilherme e o que ainda falta

2026-12-14 23:34, por chamada de voz na sessão BodyCamera: "Coloca esse padrão igual, só que daí quem desligar a função volta à velocidade vanilla." Ou seja: chave **ligada** por padrão, com o padrão do StancesAndMobility; desligada, o jogo normal. Leitura da sessão BodyCamera: a mesma conta do mod antigo (inércia do jogo × curva de peso × 3,0, limitada a 1,0), ajuste do F12 na mesma escala, `Bots Too` desligada por padrão no 006.

**Parado antes de codar (leitura do código e cálculo com os valores de fábrica do SPT; não medido):** a aceleração da corrida no jogo é 1 menos a inércia (`SprintAccelerationLimits` de 1 a 0). Com a inércia em 1,0 ela é zero, e o personagem fica na velocidade inicial da corrida (`StartingSprintSpeed` 0,5) sem nunca chegar à máxima. No jogo, isso só acontece com 73 kg. Com a conta antiga:

| Multiplicador | Peso em que a inércia chega a 1,0 |
|---|---|
| 3,0 | 28 kg |
| 2,0 | 35 kg |
| 1,0 | 48 kg |

| Peso | Tempo até a corrida máxima, no jogo | Com 3,0 |
|---|---|---|
| 20 kg | 0,8 s | 1,7 s |
| 25 kg | 0,9 s | 3,9 s |
| 28 kg ou mais | 0,9 s em 28 kg | nunca |

Tempos já com o ×0,8 do item 003 e força no nível 0. Proposta levada ao Guilherme: a mesma conta com teto de 0,7 (pior arrancada de uns 2,3 s). Até a resposta, a chave continua desligada.

## Critérios de aceite

- [ ] Chave ligada: arrancada, freada e troca de direção ficam visivelmente mais lentas; com `Debug Log M-006`, linha com a inércia antes e depois.
- [ ] Virar a arma para os lados: igual ao jogo, com a chave ligada ou desligada.
- [ ] Desligar no meio da raid: volta à inércia do jogo na hora.
- [ ] Trocar de equipamento com a chave ligada: a inércia é recalculada com o peso novo.
- [ ] **Fika/multiplayer:** cada jogador com a própria chave; bots pela `Bots Too` de quem os simula; com "Use Inertia" desligado no FIKA, nada muda e o log diz isso.
- [ ] **Estado entre raids:** ao fim da sessão, volta ao do jogo; na raid seguinte, aplica de novo.

## Corner cases

- [ ] Elite de força e skill: a força do ajuste se aplica sobre a inércia que o jogo calculou.
- [ ] Bot que nasce no meio da raid recebe a inércia.
- [ ] StancesAndMobility junto: o ajuste dele não chega a estes personagens; não há conflito.

## Bônus (registro de uso)

Padrão: [docs/technical/trl-mechanic-usage-registry.md](../../../../docs/technical/trl-mechanic-usage-registry.md) §4.

- **Entra no bônus? Sim** — decisão do Claude pelo critério (regra do Guilherme de 2026-12-14 22:44; ele pode mudar). Motivo: base do mod, muda muito o movimento e deixa o jogo mais difícil. Conta só com a chave ligada e o valor final acima do jogo normal (decidido em 2026-12-14 23:34).
- **`mechanics[].id`:** `body-inertia`.

## Fora de escopo

- [ ] Velocidade de virar a arma (TRL-Handling).
- [ ] Curva global de aceleração do jogo (`MovementAccelerationRange`), que todo personagem regrava.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Padrão decidido (ligada, igual ao StancesAndMobility); conta antiga parada porque zera a aceleração da corrida acima de 28 kg |
| 2026-12-14 | Spec funcional criada, com revisão inline (`/review-spec`): arma intocada, FIKA sem inércia, padrão pendente |
