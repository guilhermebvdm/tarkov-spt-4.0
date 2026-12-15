# 007 — Prender a respiração e oxigênio

**Mod:** TRL-Mobility
**Status:** Em progresso
**Criado:** 2026-12-14

## Visão geral

Refaz os C10, C11 e C12 do TRL-StancesAndMobility: gasto extra de oxigênio ao prender a respiração, som de respiração e batimento, e barra de oxigênio no HUD do jogo, abaixo da stamina de corrida (D8).

## Comportamento atual

- StancesAndMobility: gasto extra de 5 de oxigênio por segundo, calculado a cada quadro dentro do código da arma; sons de inspirar, expirar e batimento ligados por padrão (volume 0,05); barra de oxigênio desenhada por cima da tela, desligada por padrão.
- BodyCamera: abaixa a própria respiração enquanto a respiração está presa e não tem inspirar, expirar nem batimento (leitura do código dele). Os dois não tocam o mesmo som.

## Comportamento desejado

- Seção `6. Hold Breath`:
  - `Oxygen Drain` (ligada): 5 de oxigênio a mais por segundo, com ajuste; valor do servidor.
  - `Breath Audio` (ligada): inspirar ao prender, expirar ao soltar, batimento enquanto presa; volumes separados, padrão 0,05.
  - `Oxygen Bar` (desligada, como no antigo): barra dentro do HUD do jogo, cópia da barra de stamina de corrida, logo abaixo dela, visível só com a respiração presa.
- Só o próprio personagem. `Enable Mod (Global)` desliga os três.

## Critérios de aceite

- [ ] Prender a respiração gasta o oxigênio mais rápido que sem o mod; soltar, o oxigênio recupera normalmente.
- [ ] Deixar o oxigênio acabar: o jogo solta a respiração; o gasto extra, o batimento e a barra param juntos.
- [ ] Sons: inspirar, batimento e expirar tocam nos momentos certos, sem som dobrado com o BodyCamera.
- [ ] `Oxygen Bar` ligada: barra alinhada abaixo da stamina de corrida, em mais de uma resolução, só com a respiração presa.
- [ ] **Fika/multiplayer:** tudo só para o próprio personagem, na própria máquina.
- [ ] **Estado entre raids:** ao fim da sessão, gasto, sons e barra saem; na raid seguinte, voltam.

## Corner cases

- [ ] Stamina de braço no vermelho: o jogo não deixa prender; nada muda.
- [ ] Morrer com a respiração presa: batimento e barra param.
- [ ] StancesAndMobility junto com o dreno, o áudio e a barra dele ligados: somam; desligar os dele (§7 da reanálise).

## Bônus (registro de uso)

Padrão: [docs/technical/trl-mechanic-usage-registry.md](../../../../docs/technical/trl-mechanic-usage-registry.md) §4. Decisões do Claude pelo critério (regra do Guilherme de 2026-12-14 22:44; ele pode mudar):

- **Gasto de oxigênio (`Oxygen Drain`): entra.** `mechanics[].id`: `hold-breath-oxygen`. Motivo: prender a respiração dura menos, o que deixa o tiro de longe mais difícil e muda o momento de atirar. Conta só com a chave ligada e o gasto extra final acima de 0, porque o ajuste do F12 pode zerá-lo e aí o jogo fica o normal.
- **Som e barra: fora.** São imersão e informação na tela, não dificuldade.

## Fora de escopo

- [ ] Gasto de braço ao prender a respiração (TRL-Handling, com o C1).

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec funcional criada, com revisão inline (`/review-spec`): oxigênio no fim, som com o BodyCamera, barra em resoluções diferentes |
| 2026-12-14 | Bônus: motivo e condição de contagem do `hold-breath-oxygen` (só com gasto extra acima de 0) |
