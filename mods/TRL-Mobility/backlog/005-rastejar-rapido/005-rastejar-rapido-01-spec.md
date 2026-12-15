# 005 — Rastejar rápido

**Mod:** TRL-Mobility
**Status:** Em progresso
**Criado:** 2026-12-14

## Visão geral

Refaz o C7 do TRL-StancesAndMobility ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) §4): segurar a tecla de correr deitado faz o personagem rastejar mais rápido, gastando stamina. Na primeira versão, **com pacote próprio no FIKA** (D4, revisão final), para que os outros jogadores vejam as pernas no ritmo certo; isso só é seguro porque todos na raid têm o Mobility (D10).

## Comportamento atual

- StancesAndMobility: `Enable Prone Run` desligada por padrão; ligada, acelera o rastejo pela velocidade de reprodução das animações do personagem e manda esse valor aos outros. Pendências antigas: P-17.1 (revalidar em jogo), P-17.4 (sem limite contra a corrida em pé; ativa mirando ou apoiado).

## Comportamento desejado

- Chave `Prone Run` na seção `4. Walk & Sprint`, **ligada por padrão** (Guilherme, 2026-12-14 23:58, por chamada de voz na sessão BodyCamera: "e o rastejar também"). Desligada, o rastejo normal do jogo.
- Ligada, deitado e se movendo com a tecla de correr: o rastejo acelera até ×1,25 do normal (base do servidor), no ritmo de arrancada da corrida do jogo.
- Gasto de stamina próprio, base 8 por segundo (o jogo não gasta stamina rastejando). Stamina ou fôlego no vermelho: volta ao rastejo normal até sair do vermelho.
- Com a chave ligada, a rodinha do mouse também deixa o rastejo normal mais lento, até o limite mínimo base de 40% (como no mod antigo).
- Toda saída do rastejo (parar, levantar, qualquer outro estado) devolve o ritmo normal das animações; voltar a deitar exige apertar correr de novo.
- Só o próprio personagem. Os outros jogadores veem a posição e as pernas no ritmo certo.

## Critérios de aceite

- [ ] Ligada, deitado, segurar correr + W: rasteja mais rápido (Speed Readout ≈ ×1,25 do rastejo normal) e a stamina cai.
- [ ] Stamina no vermelho: o rastejo volta ao normal; recuperada, acelera de novo com a tecla ainda segurada.
- [ ] Levantar, recarregar ou mirar depois de rastejar: nenhuma animação fica acelerada ou em câmera lenta.
- [ ] **Fika/multiplayer:** um amigo vê as pernas do personagem no ritmo do rastejo rápido (sem "patinar") e no normal depois que ele para; a chave de cada um vale só para o próprio personagem; no headless e em quem não rasteja, o pacote só é recebido.
- [ ] **Estado entre raids:** ao fim da sessão, ritmo das animações, gasto de stamina e tecla voltam ao normal; na raid seguinte, a tecla começa solta.

## Corner cases

- [ ] Correr em pé e se jogar no chão com a tecla ainda segurada (ou alternada): o rastejo rápido **não** começa sozinho; é preciso apertar correr deitado (review 02, R-03; o mod antigo começava sozinho).
- [ ] Desligar a chave no meio do rastejo rápido: tudo volta ao normal na hora, também para os outros.
- [ ] Rodinha do mouse para baixo e levantar: em pé, as animações ficam no ritmo normal (defeito de 2026-09-09 do mod antigo).
- [ ] Mirar ou apoiar a arma deitado com a tecla segurada: acelera igual (P-17.4b do mod antigo, mantido; anotar se incomodar).
- [ ] StancesAndMobility com `Enable Prone Run` ligada junto: os dois mexem no mesmo valor; desligar o dele (§7).
- [ ] Jogador com versão diferente do Mobility na mesma raid: impedido pela lista obrigatória do FIKA (D10), que exige a mesma DLL.

## Bônus (registro de uso)

Padrão: [docs/technical/trl-mechanic-usage-registry.md](../../../../docs/technical/trl-mechanic-usage-registry.md) §4.

- **Entra no bônus? Não** — decisão do Claude pelo critério (regra do Guilherme de 2026-12-14 22:44; ele pode mudar). Motivo: dá ao jogador um movimento a mais (rastejar mais rápido), o que deixa o jogo igual ou mais fácil, mesmo com o gasto de stamina, que é o preço desse movimento e não existe sem ele.
- Sem `mechanics[].id`.

## Fora de escopo

- [ ] Limite do rastejo rápido contra a velocidade de corrida em pé (P-17.4a): o limite é a faixa do ajuste (×1 a ×2).
- [ ] Bots rastejando rápido.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec funcional criada, com revisão inline (`/review-spec`): FIKA, saídas do rastejo, stamina, versões diferentes, pendências antigas |
| 2026-12-14 | Ligada por padrão (Guilherme, 23:58); ×1,25 e gasto de 8 por segundo mantidos (0.12.4) |
