# 004 — Correr agachado

**Mod:** TRL-Mobility
**Status:** Em progresso
**Criado:** 2026-12-14

## Visão geral

Porta o C6 do TRL-StancesAndMobility com a mesma lógica ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) §4): segurar a tecla de correr agachado mantém o personagem agachado e aumenta a velocidade, em vez de levantá-lo. Muda a forma: comparação por referência em vez de busca do jogador a cada leitura, e dentro do postfix único de velocidade do item 003.

## Comportamento atual

- StancesAndMobility: `Enable Crouch Run` desligada por padrão; ligada, busca o jogador por reflexão a cada leitura da velocidade máxima, vários por quadro, para todos os personagens.

## Comportamento desejado

- Chave `Crouch Run` na seção `4. Walk & Sprint`, **ligada por padrão** (Guilherme, 2026-12-14 23:58, por chamada de voz na sessão BodyCamera: "o correr agachado pode colocar como padrão ativado"). Desligada, o jogo normal: segurar correr levanta o personagem.
- Ligada: abaixo do nível de postura base 0,5, segurar correr mantém a postura, acelera (base ×1,25) e abaixa os braços como na corrida; gasta a stamina de corrida do jogo, mais uma sobretaxa opcional (base 0/s). Acima do nível, a tecla levanta e corre normal.
- Ajustes no F12 sobre as bases do servidor: velocidade (×), nível de postura (soma), sobretaxa (soma).
- Só o próprio personagem (reage à tecla do próprio jogador). Bots não correm agachados por este mod.
- Com o item 003 ligado, o multiplicador de andar também vale aqui (×0,9 × ×1,25); o de correr não, porque o personagem continua no estado de andar.

## Critérios de aceite

- [ ] Ligada, agachado, segurar correr com W: continua agachado e anda mais rápido (Speed Readout: ≈ ×1,25 do andar agachado); soltar volta ao normal.
- [ ] Postura quase em pé (acima de 0,5): segurar correr levanta e corre normal.
- [ ] Segurar correr parado (por exemplo prendendo a respiração na mira) não acelera nem gasta stamina extra.
- [ ] Levantar correndo e depois tentar agachar: não volta a correr em pé sozinho (defeito de 2026-09-09 do mod antigo).
- [ ] **Fika/multiplayer:** só o próprio personagem; os outros veem o personagem agachado andando mais rápido (a posição chega pela rede); a animação de braços é local (não verificado como aparece para os outros).
- [ ] **Estado entre raids:** ao fim da sessão, braços e sobretaxa voltam ao normal; na raid seguinte, a tecla começa solta.

## Corner cases

- [ ] Desligar a chave no meio de uma corrida agachada: braços e sobretaxa voltam na hora.
- [ ] Deitado: a tecla segue o jogo (rastejar rápido é o item 005).
- [ ] Stamina acaba: o jogo corta a corrida e a aceleração para.
- [ ] StancesAndMobility com `Enable Crouch Run` ligada junto: os dois agem; aviso para desligar o dele (§7).

## Bônus (registro de uso)

Padrão: [docs/technical/trl-mechanic-usage-registry.md](../../../../docs/technical/trl-mechanic-usage-registry.md) §4.

- **Entra no bônus? Não** — decisão do Claude pelo critério (regra do Guilherme de 2026-12-14 22:44; ele pode mudar). Motivo: dá ao jogador um movimento a mais (correr sem levantar), o que deixa o jogo igual ou mais fácil; não é dificuldade.
- Sem `mechanics[].id`.

## Fora de escopo

- [ ] Rastejar rápido (item 005).
- [ ] Braços abaixados ficam como no mod antigo (limitação do Animator).

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec funcional criada, com revisão inline (`/review-spec`): tecla parada, defeito do estado de corrida em pé, desligar no meio, convivência |
| 2026-12-14 | Ligada por padrão (Guilherme, 23:58); ×1,25 mantido (0.12.3) |
