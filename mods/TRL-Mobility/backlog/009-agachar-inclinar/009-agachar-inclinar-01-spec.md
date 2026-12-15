# 009 — Agachar e inclinar

**Mod:** TRL-Mobility
**Status:** Em progresso
**Criado:** 2026-12-14

## Visão geral

Refaz o C9 do TRL-StancesAndMobility ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) §4 e §5.5): velocidade de agachar, levantar e deitar, e velocidade de inclinar com Q/E. Vale para o próprio personagem, pela chave de cada jogador; uma chave a mais deixa quem simula os bots aplicar as mesmas velocidades a eles.

## Decisão do Guilherme

2026-12-14 22:20, por chamada de voz na sessão BodyCamera: "o 009 eu quero colocar para o próprio personagem, mas o host também diz se os bots também fazem isso. Ou seja, o convidado não é obrigado, a não ser que ele esteja usando o mod ativado."

Leitura registrada (da sessão BodyCamera, confirmada no código abaixo):
1. A velocidade vale para o próprio personagem, pela chave dele, usando o valor de cada personagem, e não a configuração do jogo inteiro que o mod antigo muda.
2. Uma chave a mais, "bots também", só tem efeito em quem simula os bots (jogo solo, anfitrião sem headless, ou o headless). Ligada, aplica as mesmas velocidades aos bots que aquela máquina simula. Mesma regra do headless do item 001: a configuração de quem simula vale só para os bots, nunca para o personagem de um jogador.
3. O convidado não é afetado pela escolha do anfitrião sobre o próprio personagem; ele só ganha a velocidade se ligar a mecânica no próprio F12.

## Comportamento atual

- O StancesAndMobility multiplica `POSE_CHANGING_SPEED` e `TILT_CHANGING_SPEED`, configurações do jogo inteiro: o agachar fica ×1,5 para todos os personagens que aquela máquina calcula ou mostra, mesmo com a chave do jogador desligada em outra máquina.
- A velocidade de Q/E nunca mudou: o valor que o mod antigo muda só vale para a inclinação lenta (D11, §5.5).

## Comportamento desejado

- Seção `2. Crouch & Lean` no F12:
  - `Faster Crouch & Prone` (ligada) e `Crouch & Prone Speed Adjust` (1 = a base do servidor);
  - `Faster Lean (Q/E)` (ligada) e `Lean Speed Adjust` (1 = a base do servidor);
  - `Bots Too (Host/Headless)` (ligada).
- Bases no servidor (regra 10): agachar e deitar ×1,5, que é o padrão do mod antigo, então o padrão continua igual ao de hoje; inclinar ×1,0, porque o multiplicador do mod antigo nunca agiu no Q/E, então o padrão também continua igual ao de hoje. O jogador sobe ou desce pelo ajuste; o servidor limita o resultado a ×1 a ×5.
- Mudar o ajuste no meio da raid vale na hora; mudar as chaves de ligar também.
- Sem patch e sem nada a cada quadro: os valores de cada personagem são mudados uma vez e devolvidos ao desligar.

## Critérios de aceite

- [ ] Com `Faster Crouch & Prone` ligada, agachar, levantar e deitar ficam mais rápidos no próprio personagem; desligada, voltam ao normal do jogo na hora.
- [ ] `Lean Speed Adjust` em 2 deixa o Q/E visivelmente mais rápido; em 1, igual ao jogo.
- [ ] Com `Bots Too` ligada na máquina que simula os bots, os bots dela trocam de postura mais rápido; desligada, voltam ao normal.
- [ ] **Fika/multiplayer:** o convidado só muda o próprio personagem pela própria chave; a chave `Bots Too` do convidado não faz nada; no FIKA com headless, quem decide os bots é o `.cfg` do headless.
- [ ] **Estado entre raids:** ao fim da sessão, os valores originais voltam a todos os personagens tocados; na sessão seguinte, aplica de novo.
- [ ] Debug Overlay: custo por quadro zero (nada roda a cada quadro).

## Corner cases

- [ ] Bot que nasce no meio da raid recebe as velocidades.
- [ ] Bot que morre: nada a devolver (o jogo descarta os valores dele).
- [ ] Servidor sem os valores `pose.speed` e `lean.speed` (parte de servidor antiga): aviso único e nada muda.
- [ ] StancesAndMobility instalado junto com o multiplicador dele: as velocidades se multiplicam; para trocar, pôr o dele em 1,0 (§7).
- [ ] Hideout: o próprio personagem também.

## Como os outros jogadores veem (conferido no código do FIKA, não testado)

- **Postura:** o FIKA envia a postura alvo (`PlayerStateData.cs:352`, `player.PoseLevel`) e quem assiste suaviza com a velocidade do próprio jogo dele (`ObservedMovementContext.SmoothPoseLevel`, `ObservedMovementContext.cs:261-274`, que usa `POSE_CHANGING_SPEED` da máquina de quem assiste). Então os outros jogadores, e os convidados olhando os bots, veem a troca de postura na velocidade normal do jogo deles. A altura real do personagem (câmera, colisão) muda na velocidade nova na máquina que o calcula.
- **Inclinação:** o FIKA envia a inclinação do momento (`ObservedPlayer.cs:921`, interpolada) e aplica direto (`:1056-1058`): os outros veem a velocidade real.

## Bônus (registro de uso)

Padrão: [docs/technical/trl-mechanic-usage-registry.md](../../../../docs/technical/trl-mechanic-usage-registry.md) §4.

- **Entra no bônus?** <!-- review: pergunta enviada ao Guilherme em 2026-12-14 22:33; aguardando resposta --> Aguardando o Guilherme. Leitura do Claude: com os padrões (agachar ×1,5, inclinar ×1,0) as duas chaves deixam o jogo igual ou mais fácil que o vanilla, então não parecem candidatas; ficariam candidatas só se o jogador baixasse a velocidade abaixo do vanilla, o que hoje o limite do servidor (×1 a ×5) não permite.
- **`mechanics[].id` propostos, se entrarem:** `crouch-speed` (chave `Faster Crouch & Prone`) e `lean-speed` (chave `Faster Lean (Q/E)`). A chave `Bots Too` não entra (não é do jogador).

## Fora de escopo

- [ ] Inclinação lenta (inclinação gradual e arma apoiada): continua do jogo.
- [ ] Aceleração do Q/E (inércia): item 006.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec funcional criada com a decisão do Guilherme (22:20), com revisão inline (`/review-spec`): FIKA, headless, bots novos e mortos, convivência |
| 2026-12-14 | Seção Bônus (padrão `trl-mechanic-usage-registry.md`); pergunta ao Guilherme pendente |
