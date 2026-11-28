# 024 — Item vira "desconhecido" ao mover dentro de corpo compartilhado

**Mod:** FIKA
**Status:** Backlog
**Criado:** 2026-10-12

## Visão geral

Quando dois jogadores estão olhando o mesmo corpo morto no chão e um deles move um item de lugar dentro do inventário desse corpo, o outro jogador vê uma representação errada do que aconteceu: o item some da posição original e um item "desconhecido" (não identificado, com o botão de "procurar"/examinar disponível) aparece do lado. Diferente do comportamento esperado quando se examina um item pela primeira vez, usar "procurar" nesse item desconhecido não resolve nada — ele continua aparecendo como desconhecido indefinidamente, e só sair da tela de inventário e abrir de novo mostra o conteúdo correto.

## Comportamento atual

- Dois jogadores (A e B) estão com a tela de inventário do mesmo corpo aberta ao mesmo tempo (ou B abriu o mesmo corpo que A já tinha aberto antes).
- O jogador A move um item de uma posição pra outra dentro desse inventário (ex.: reorganiza um item de um bolso pro rig, ou dentro do mesmo container).
- Na tela do jogador B: o item some da posição onde estava antes, e aparece um item "desconhecido" (sem nome/ícone reconhecível) numa posição próxima, com a ação de "procurar"/examinar disponível — como se fosse um item nunca visto antes.
- B tenta "procurar" esse item desconhecido, esperando que isso revele o que é (igual funciona normalmente ao examinar um item novo) — mas isso não resolve o problema. O item continua aparecendo como desconhecido.
- A única forma de B ver o conteúdo correto do corpo é fechar a tela de inventário (ex.: apertar Tab) e abrir de novo — aí sim o item aparece certo, na posição certa, já identificado.

## Comportamento desejado

- Quando o jogador A move um item dentro do inventário de um corpo compartilhado, o jogador B vê a atualização correta automaticamente — o item aparece na nova posição, já identificado (sem precisar de "procurar"), sem nunca passar por um estado de "item desconhecido".
- B nunca precisa sair e reentrar na tela de inventário pra ver o estado correto depois dessa movimentação.

## Critérios de aceite

- [ ] Dois jogadores com o mesmo corpo aberto. O jogador A move um item de posição dentro do inventário do corpo. O jogador B vê o item aparecer corretamente identificado na posição nova, sem precisar fechar/reabrir a tela de inventário.
- [ ] Em nenhum momento desse fluxo aparece um item "desconhecido"/não identificado como resultado da movimentação feita por outro jogador.
- [ ] A ação de "procurar"/examinar nunca fica disponível pra um item que o jogador já tinha visto/identificado antes dessa movimentação.
- [ ] **Fika/multiplayer:** este item é inteiramente sobre sincronização entre jogadores — o comportamento correto vale independente de quantos jogadores estão olhando o mesmo corpo ao mesmo tempo, e independente de quem (host, convidado) fez a movimentação.
- [ ] **Estado entre raids:** N/A — corpos e seu conteúdo existem só durante a raid em que foram criados, sem persistência entre raids.

## Corner cases

- [ ] O item movido está aninhado mais fundo (ex.: dentro de uma bolsa que está dentro do rig do corpo) — o comportamento correto vale pra esse caso também.
- [ ] Três ou mais jogadores olhando o mesmo corpo ao mesmo tempo — todos devem ver a atualização correta, não só um.
- [ ] O item movido é ele mesmo um container com itens dentro (ex.: mover uma bolsa cheia de um lugar pro outro) — o conteúdo interno também precisa continuar correto e identificado pros outros jogadores.
- [ ] O jogador B está no meio de examinar ou mover um item diferente do mesmo corpo exatamente quando a movimentação de A chega — a ação de B em andamento não pode ser interrompida nem corrompida por isso.
- [ ] O jogador A move o item pra **fora** do corpo (pro próprio inventário dele), não só reposiciona dentro do mesmo corpo — confirmar que o item desaparece corretamente da visão de B nesse caso, sem deixar nenhuma cópia fantasma.
- [ ] O jogador B **não** está com o inventário aberto no momento em que A move o item — só abre a tela depois. Confirmar se o conteúdo aparece correto de cara (bate com o relato original, que diz que fechar/reabrir resolve) ou se o problema também aparece numa abertura "fresca" — isso diferencia um problema de **atualização ao vivo** (dado correto, só não é empurrado pra tela já aberta) de um problema de **dado realmente errado** (persiste mesmo numa tela nova).
- [ ] O jogador B também está mexendo/movendo algo no mesmo corpo **ao mesmo tempo** que A (não só observando passivamente) — confirmar que os dois lados acabam vendo o mesmo resultado final correto, não dois estados divergentes.

## Fora de escopo

- [ ] A definir

## Referências

- Relato original do usuário nesta sessão, no contexto da investigação do item 023 (mesma área: sincronização de inventário de corpo compartilhado entre jogadores).
- Possível relação, ainda não confirmada, com o item 018 (`018-container-orfao-dropado-sem-refresh`) deste mesmo backlog — aquele item documentou um sintoma visual parecido (item "fantasma"/estado preso pedindo "procurar" sem resolver) em containers **descartados** (sem dono), não em corpos. Pode ser o mesmo mecanismo de fundo ou um mecanismo totalmente diferente — a confirmar na spec técnica.
- Possível relação, também não confirmada, com o item 023 (`023-item-travado-permanente-corpo-compartilhado`) — mesma área de sincronização de corpo compartilhado, mas mecanismo diferente: o 023 é sobre uma trava de interação nunca liberar (bloqueio, `GClass1561`); este item é sobre o **conteúdo/identidade do item** aparecer errado (desync visual, não bloqueio de interação).

## Histórico

| Data | Evento |
|---|---|
| 2026-10-11 | Item criado via `/add-backlog-item`, a partir de relato do usuário durante a validação do item 023 — deliberadamente deixado pra investigar depois, a pedido do usuário |
| 2026-10-12 | Spec funcional criada via `/create-spec` |
| 2026-10-12 | Revisão `/review-spec` — 0 gaps + 2 corner cases corrigidos |
