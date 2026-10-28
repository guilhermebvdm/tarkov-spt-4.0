# 006 — fix-slide-entrada-escada

**Mod:** Climbable Ladders
**Status:** Em andamento
**Criado:** 2026-10-28

## Visão geral

Ao entrar em uma escada (especialmente pelo topo para iniciar a descida), o personagem do jogador executa a rotina `Transition()`, posiciona-se no topo da escada e inicia a ação de guardar a arma (`HideWeapon()`). 

Dois ajustes complementares foram identificados para refinar a experiência:
1. **Desarmamento durante o giro de 180°:** Ao entrar pelo topo, o jogador faz um giro de aproximação de 180°. Acionar `HideWeapon()` durante o próprio giro (`ApproachProgress >= 0.35f`) permite que a arma seja guardada enquanto o corpo gira, eliminando qualquer tempo morto de espera no topo.
2. **Free Look natural com o mouse na escada:** No Tarkov vanilla, olhar ao redor sem mover o corpo exige manter pressionado o clique do scroll do mouse (botão do meio). Durante a subida/descida na escada, o movimento do mouse deve rotacionar a cabeça (free look) diretamente sem precisar segurar o scroll. Ao sair da escada, a cabeça se recentraliza suavemente (`ResetLookDirection`) e o controle vanilla é restaurado.

## Comportamento atual

- O desarmamento só iniciava após o término completo do giro de 180°, fazendo o boneco esperar estático no topo para guardar a arma.
- Na escada, o movimento do mouse é ignorado devido a `IsAxesIgnored = true`, exigindo segurar o scroll do mouse para conseguir olhar para os lados com a cabeça.

## Comportamento desejado

- Durante o giro de aproximação do `ApproachState`, assim que `ApproachProgress >= 0.35f`, o mod dispara `player.HideWeapon()`. A arma é guardada concorrentemente à rotação do corpo.
- Ao término do giro, a âncora fixa a posição caso a arma ainda esteja completando o coldre, garantindo transição ágil e sem slide.
- Enquanto estiver na escada, a movimentação do mouse (eixos X/Y) é automaticamente redirecionada para a rotação da cabeça (free look vanilla), permitindo inspecionar o redor sem segurar o scroll.
- Ao sair ou soltar da escada, a cabeça é recentralizada via `player.ResetLookDirection()` e o controle do mouse volta ao modo vanilla.

## Critérios de aceite

- [ ] Ao iniciar a descida pelo topo, a animação de guardar a arma começa no meio do giro de 180°, completando o coldre junto com a chegada aos degraus.
- [ ] Nenhum slide ou queda livre ocorre durante ou após a transição.
- [ ] Na escada, mover o mouse rotaciona a cabeça do personagem (visão livre/free look) sem precisar pressionar ou segurar o botão do scroll.
- [ ] Ao sair da escada (topo, base, space ou queda), a visão se recentraliza para frente e o clique do scroll volta ao comportamento normal vanilla.
- [ ] A física das mãos e corpo na escada (IK procedural) permanece estável enquanto a cabeça se move.

## Corner cases

- [ ] O jogador tenta pular ou soltar com `Space` durante a transição: a rotina aborta e libera o jogador com segurança.
- [ ] O jogador é alvejado ou morre durante o desarmamento na entrada: `Transition` cancela via `CancellationToken` e destrói o componente.
- [ ] A arma já estava guardada antes de entrar na escada (`HandsIsEmpty == true`): o loop é pulado imediatamente e o controle é assumido no frame zero.
- [ ] Desarmamento falha ou atrasa anormalmente (> 1.0s): watchdog aciona `ForceResetToEmptyHands` defensivo sem travar o jogo.

## Fora de escopo

- Alteração da velocidade de descida ou subida na escada (`BaseClimbSpeed`).
- Alterações na física de saída da escada (já corrigida no item 003).

## Referências

- `mods/Climbable Ladders/modded/ladders.bep/PlayerLadderController.cs:180-281, 305-400`
- `references/eft-decompiled/Assembly-CSharp/EFT/Player.cs:31676-31688`

