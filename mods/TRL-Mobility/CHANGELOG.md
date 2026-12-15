# Changelog — TRL-Mobility

## 0.12.4 — 2026-12-14

- Item 005: `Prone Run` ligada por padrão.

## 0.12.3 — 2026-12-14

- Item 004: `Crouch Run` ligada por padrão.

## 0.12.2 — 2026-12-14

- Item 003: correr logo depois de pular não recebe mais o multiplicador duas vezes; a velocidade de corrida que a IA grava nos bots também recebe o ×0,8; `Walk Speed Adjust` vai até 1,75.

## 0.12.1 — 2026-12-14

- Item 003: andar e correr em ×0,8 da velocidade geral, com o peso influenciando como no jogo, por cima. Desfaz a regra "vale a menor redução" da 0.12.0. Ligado por padrão para o jogador e para os bots.

## 0.12.0 — 2026-12-14

- Item 003: o andar (90%) deixa de multiplicar com peso, armadura e postura; vale a menor redução. Correr passa de ×0,8 para ×0,9.
- Item 006: inércia leve com teto (força 0,3 em direção a 0,7), ligada por padrão; `Bots Too` dela desligada; `Inertia Cap Adjust`.

## 0.11.1 — 2026-12-14

- Review independente dos itens 006 e 007: a morte encerra o batimento, o gasto e a barra; sons recarregados quando chegam vazios à raid; barra de oxigênio aparece mesmo com o painel de stamina apagado; inércia não recalcula personagem morto; aviso quando o StancesAndMobility está junto.

## 0.11.0 — 2026-12-14

- Item 007: prender a respiração: gasto extra de oxigênio (5 por segundo), sons de inspirar, expirar e batimento, e barra de oxigênio no HUD do jogo (desligada por padrão).

## 0.10.1 — 2026-12-14

- Review independente dos itens 003 a 005: limites de peso e colete recalculados quando o andar muda; correr agachado para quando o jogo desliga a corrida; rastejar rápido só com aperto deitado e volta ao normal na morte; pacote só pelo gerenciador de rede vivo; bots mortos saem dos conjuntos.

## 0.10.0 — 2026-12-14

- Item 006: código da inércia só no corpo, com a chave desligada (padrão aguardando o Guilherme).

## 0.9.0 — 2026-12-14

- Item 005: `Prone Run` (desligada por padrão): rastejar rápido ×1,25 com gasto de stamina; pacote próprio do FIKA para os outros verem as pernas no ritmo certo.
- Dependência fraca do FIKA (carrega depois dele).

## 0.8.0 — 2026-12-14

- Item 004: `Crouch Run` (desligada por padrão): correr agachado sem levantar, ×1,25.
- Postfix único de velocidade compartilhado entre os itens 003 e 004.

## 0.7.0 — 2026-12-14

- Item 003: andar (base ×0,9) e correr (base ×0,8) por personagem, com `Bots Too (Host/Headless)` para os bots de quem os simula. Construído pela leitura do código; falta medir.

## 0.6.1 — 2026-12-14

- Item 009: correções da revisão independente (bots que nascem depois passam a ganhar as velocidades; aviso quando o StancesAndMobility está carregado).
- Log: um erro de um item não cala mais o de outro.

## 0.6.0 — 2026-12-14

- Item 009: velocidade de agachar e deitar (base ×1,5) e de inclinar com Q/E (base ×1,0, ajustável até ×5), por personagem; chave `Bots Too (Host/Headless)` para os bots de quem os simula.

## 0.5.0 — 2026-12-14

- Log por item: toda linha começa com `[TRL-Mobility][M-NNN]`; chaves `Debug Log M-NNN (...)` e `Debug Log (All)` (seção Debug, avançada).

## 0.4.0 — 2026-12-14

- Item 002: chave `Speed Readout` (Debug) mede a velocidade real do seu personagem e do mais próximo, para decidir o item 003. Só mede.
- Debug Overlay: o total soma só as mecânicas.

## 0.3.0 — 2026-12-14

- Item 008: deitado, o personagem não se move enquanto uma ação de mão acontece (chave `Block Movement While Hands Busy`).
- Item 010: ajustes da revisão (para de pedir quando o servidor não tem a parte de servidor; resposta aplicada na linha principal).

## 0.2.0 — 2026-12-14

- Item 010: parte de servidor própria (`TRL-Mobility-Server`), que envia os valores essenciais; sem resposta dela, nenhuma mecânica liga.

## 0.1.0 — 2026-12-14

- Base do mod (item 001): ciclo de sessão de raid e hideout, chave geral "Enable Mod (Global)", tela de depuração "Debug Overlay" com custo por recurso, recurso de teste de desenvolvimento. Nenhuma mecânica de jogo.
