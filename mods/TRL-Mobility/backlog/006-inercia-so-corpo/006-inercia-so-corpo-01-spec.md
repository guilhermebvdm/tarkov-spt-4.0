# 006 — Inércia só no corpo

**Mod:** TRL-Mobility
**Status:** Em progresso
**Criado:** 2026-12-14

## Visão geral

Refaz o C5 do TRL-StancesAndMobility ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) §5.3): deixa o corpo mais pesado (arrancada, freada, troca de direção, inclinar e pular), sem mexer na velocidade de virar a arma, que é do TRL-Handling.

## Comportamento atual

- A inércia ×3,0 do StancesAndMobility nunca chegou ao personagem do jogador nem aos bots (achado 1, por leitura do código). Hoje o jogo roda com a inércia normal; qualquer padrão ligado é uma sensação nova.

## Comportamento desejado

- Seção `5. Inertia`: `Body Inertia` (ligada), `Inertia Strength Adjust` (soma à força base 0,3 do servidor), `Inertia Cap Adjust` (soma ao teto base 0,7), `Bots Too (Host/Headless)` (**desligada**).
- A força, de 0 a 1, leva a inércia do jogo em direção ao teto: 0 = a do jogo, 1 = direto no teto. Acima do teto vale a do jogo. O teto vai até 0,9, porque em 1 a corrida do jogo não acelera.
- Próprio personagem pela chave dele; bots pela chave `Bots Too` de quem os simula (desenho do 003 e do 009); personagem de outro jogador nunca.
- Com "Use Inertia" desligado no FIKA, o personagem fica sem a inércia do Mobility.

## Padrão (decidido)

- 2026-12-14 23:34, Guilherme, por chamada de voz na sessão BodyCamera: ligada por padrão; desligada, o jogo normal.
- 2026-12-14 23:39, idem: "Faz um recomendado aí, só para a gente reduzir a velocidade, que não afete tanto, ainda mais quando tiver com peso. Tem que ser algo meio que padrão, para a gente não ficar gerando cálculo extremamente pesado." Os números são recomendação da sessão BodyCamera; ele não os escolheu.
- 2026-12-14 23:40: "a influência do peso tem que se manter original do jogo. Eu só quero reduzir a velocidade." 23:42: "A inércia também vem como ativada." Fica **ligada** para o próprio personagem e desligada para os bots (ele não falou dos bots). A inércia do jogo, com o peso, é a entrada da conta; o mod não muda como o jogo calcula o peso.
- **Conta:** `final = max(I, I + 0,3 × (0,7 − I))`, em que I é a inércia do jogo, que já conta o peso. O acréscimo diminui com a carga e some quando o jogo passa de 0,7 (perto de 60 kg). Calculada só quando o peso muda.

Tempo da arrancada da corrida, do início até a velocidade máxima, em linha reta. Cálculo pela leitura do código, com os valores do banco de dados do SPT, força no nível 0 e velocidade inicial de corrida 0,5 (valor do código; o do arquivo do jogo não foi conferido). **Não medido em jogo.**

| Peso | Inércia do jogo | Inércia nova | Tempo no jogo | Com o Mobility (inércia e correr ×0,8) | Só a inércia (correr normal) |
|---|---|---|---|---|---|
| 20 kg | 0,15 | 0,31 | 1,17 s | 1,02 s | 1,46 s |
| 25 kg | 0,19 | 0,34 | 1,24 s | 1,07 s | 1,52 s |
| 28 kg | 0,22 | 0,36 | 1,26 s | 1,08 s | 1,54 s |
| 40 kg | 0,36 | 0,46 | 1,34 s | 1,09 s | 1,60 s |

Com o Mobility, o tempo é menor porque a velocidade máxima também é menor (80%): ele ganha velocidade mais devagar, mas tem menos a alcançar. Em todos esses pesos a corrida chega à velocidade máxima. Perto de 73 kg ela não chega, como já acontece no jogo normal: ali o Mobility não acrescenta inércia.

### Histórico da decisão: a conta antiga, descartada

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

Tempos já com o ×0,8 do item 003 e força no nível 0. Levado ao Guilherme às 23:36; a resposta das 23:39 trocou a conta antiga pela leve, acima.

## Critérios de aceite

- [ ] Chave ligada: arrancada, freada e troca de direção ficam um pouco mais lentas, e a corrida sempre chega à velocidade máxima; com `Debug Log M-006`, linha com a inércia antes e depois.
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
| 2026-12-14 | Conta leve com teto (23:39) no lugar da antiga; ligada por padrão, bots desligados (0.12.0) |
| 2026-12-14 | Ligada por padrão confirmada (23:42); tabela com correr ×0,8 (0.12.1) |
