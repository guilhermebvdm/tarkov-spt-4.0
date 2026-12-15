# 002 — Medir velocidade de bots e jogador

**Mod:** TRL-Mobility
**Status:** Em progresso
**Criado:** 2026-12-14

## Visão geral

Leitura de depuração que mede a velocidade real (m/s) do próprio personagem e do personagem mais próximo, e mostra os limites de velocidade que o jogo informa para cada um. Responde à D5 da [reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) (os multiplicadores de andar e correr chegam aos bots hoje?) antes de construir o item 003. Só mede: não muda nada no jogo.

## Comportamento atual

- Os amigos relatam bots correndo rápido; os achados 5 e 6 da reanálise indicam que o multiplicador de corrida do StancesAndMobility não chega a eles. Não há medição.

## Comportamento desejado

- Chave `Speed Readout` na seção `9. Debug`, desligada por padrão. Com ela e o `Debug Overlay` ligados, o overlay mostra:
  - se o TRL-StancesAndMobility está carregado;
  - **Me:** velocidade horizontal real (m/s), pico, corrida ligada ou não, e os três limites que o jogo informa (velocidade máxima de andar, velocidade de corrida, velocidade de movimento atual);
  - **Nearest:** o mesmo para o personagem vivo mais próximo, com distância, nome e marca "(AI)" quando o jogo o marca como bot.
- Uma linha com os mesmos números no log a cada 2 segundos, para medir sem olhar a tela e mandar o log.
- A velocidade real vem da mudança de posição entre leituras (4 por segundo), então vale para qualquer personagem, inclusive bots do FIKA calculados no anfitrião ou no headless. Os limites mostrados para outro personagem são os que o seu cliente vê, não os do anfitrião.
- Não obedece à chave geral nem precisa da parte de servidor (é diagnóstico).

## Critérios de aceite

- [ ] Com as duas chaves ligadas em raid, o overlay mostra as linhas Me e Nearest, atualizando 4 vezes por segundo.
- [ ] Andando e correndo em linha reta, a velocidade real do Me muda e o pico fica no maior valor.
- [ ] O log recebe uma linha `[TRL-Mobility] speed ...` a cada 2 segundos enquanto ligado, e nenhuma com a chave desligada.
- [ ] O custo do `Speed Readout` aparece listado no overlay e não entra no total das mecânicas.
- [ ] **Fika/multiplayer:** num cliente, perto de um bot calculado no anfitrião ou headless, a velocidade real dele aparece (os limites podem não refletir os do anfitrião).
- [ ] **Estado entre raids:** ao sair da raid, a leitura some; na próxima, os picos começam do zero.

## Corner cases

- [ ] Ninguém por perto (ou só o próprio personagem): "Nearest: none".
- [ ] O mais próximo muda de uma leitura para outra: a medição dele recomeça (sem pico falso).
- [ ] Teleporte ou renascimento: saltos acima de 20 m/s não entram no pico.
- [ ] Hideout: só a linha Me (os limites do hideout são os do jogo).
- [ ] Headless: o overlay não existe lá, então a leitura também não; a medição dos bots é feita no cliente.

## Como usar o resultado (para o item 003)

Medir com e sem o StancesAndMobility, solo e FIKA: se a velocidade real de corrida dos bots não muda com o multiplicador de corrida do mod antigo, o achado 5 se confirma e o 003 precisa de outro ponto para a corrida.

**Acréscimo de 2026-12-14 (pedido do Guilherme, 23:26):** as linhas 002-6 a 002-10 da [lista de testes](../../docs/02-teste-em-jogo.md) separam velocidade máxima, arrancada (inércia) e velocidade do bot, com o mod antigo ligado e desligado. A arrancada é medida por vídeo: o `Speed Readout` lê a cada 0,25 s e não foi alterado.

## Fora de escopo

- [ ] Medição no headless (sem tela; os bots são medidos pelo cliente).

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec funcional criada, com revisão inline (`/review-spec`): troca do mais próximo, teleporte, hideout, headless |
| 2026-12-14 | Medição separada de velocidade máxima, arrancada e bot (002-6 a 002-10); sem mudança de código |
