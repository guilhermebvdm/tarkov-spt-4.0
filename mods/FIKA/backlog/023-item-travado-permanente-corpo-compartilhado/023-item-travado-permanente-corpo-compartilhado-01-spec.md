# 023 — Item travado permanentemente num corpo compartilhado entre jogadores

**Mod:** FIKA
**Status:** Backlog
**Criado:** 2026-10-11

## Visão geral

Quando dois jogadores interagem com o mesmo corpo (de um bot morto, por exemplo) ao mesmo tempo, um item dentro dele (ex.: um carregador dentro do rig) pode ficar bloqueado de forma permanente para o segundo jogador, mesmo depois que o primeiro já terminou sua ação e saiu do inventário. O jogo mostra a mensagem nativa de "item sendo usado por outro jogador", mas, diferente do comportamento esperado (bloqueio temporário que se resolve sozinho), esse bloqueio nunca desaparece pelo resto da raid — o item fica permanentemente inacessível para esse jogador.

## Comportamento atual

- Dois jogadores (A e B) interagem simultaneamente com o mesmo corpo, cada um vendo o mesmo conteúdo (ex.: um carregador dentro de um rig).
- O jogador A realiza uma ação sobre um item do corpo (confirmado com a ação de descarregar munição de um carregador, mas o mecanismo de bloqueio pode se aplicar a outras ações também — ver corner cases).
- O jogador B, ao tentar interagir com esse mesmo item, vê a mensagem "Impossível interagir com o item enquanto está sendo usado por outro jogador" — um bloqueio esperado e correto nesse instante, já que a ação de A ainda está em andamento.
- O problema: depois que A termina a ação por completo e até sai do menu de inventário, o item continua bloqueado pra B com a mesma mensagem, indefinidamente, pelo resto da raid. B nunca recupera a capacidade de interagir com aquele item.
- Investigação confirmou (com log real do jogador afetado) que isso acontece de forma intermitente — não em toda interação com corpo compartilhado, mas especificamente observado ao replicar pro jogador B a ação de descarregar munição de um carregador.

## Comportamento desejado

- O bloqueio de "item sendo usado por outro jogador" continua existindo (é um comportamento correto e esperado do jogo evitar que dois jogadores mexam no mesmo item ao mesmo tempo), mas ele deve ser sempre temporário: assim que o jogador que estava mexendo termina a ação, qualquer outro jogador que estava vendo aquele item recupera a capacidade de interagir com ele normalmente.
- Esse comportamento deve valer para qualquer item dentro de um corpo compartilhado por múltiplos jogadores, não só carregadores, e não só durante a ação de descarregar munição. <!-- review: generalização ainda não confirmada por evidência — a investigação desta sessão só reproduziu e confirmou o bug na ação de descarregar munição de um carregador. Mantido como objetivo da spec funcional (a mensagem de bloqueio e o mecanismo nativo por trás dela não são exclusivos de carregador/unload), mas a spec técnica precisa decidir se a correção é genérica (resolve a causa raiz pra qualquer ação/item) ou só cobre o caso confirmado, e marcar explicitamente a diferença entre "confirmado" e "esperado por generalização" no checklist de implementação -->
- O bloqueio continua funcionando normalmente *enquanto* a ação de origem ainda está em andamento — esta correção não pode enfraquecer a proteção contra dois jogadores editando o mesmo item ao mesmo tempo, só eliminar o travamento que sobra depois que a ação termina.

## Critérios de aceite

- [ ] Dois jogadores interagem com o mesmo corpo. O jogador A descarrega a munição de um carregador que está dentro dele. Depois que A termina, o jogador B consegue interagir normalmente com esse carregador (mover, examinar, recarregar a própria arma com ele, etc.) sem nenhuma mensagem de bloqueio.
- [ ] Nenhum item dentro de um corpo compartilhado por jogadores conectados fica bloqueado por mais que o tempo real da ação que está causando o bloqueio — o bloqueio sempre se resolve sozinho assim que a ação termina, sem exigir nenhuma ação extra do jogador bloqueado (reconectar, reabrir o corpo, etc.).
- [ ] Enquanto o jogador A ainda está realizando a ação (antes de terminar), o jogador B continua vendo o bloqueio normalmente — a correção não pode fazer o bloqueio parar de funcionar durante a janela real de uso.
- [ ] O comportamento bate com o que já existia antes das mudanças feitas neste repositório (FIKA original/upstream): o item mostra um estado temporário de "em uso"/não sincronizado enquanto o outro jogador mexe, e atualiza normalmente assim que a ação termina.
- [ ] **Fika/multiplayer:** este item é inteiramente sobre o cenário multiplayer — o comportamento correto vale independente de quantos jogadores estão olhando/interagindo com o mesmo corpo ao mesmo tempo, e independente de quem (host, convidado, qualquer combinação) realizou a ação original.
- [ ] **Estado entre raids:** N/A — corpos e seu conteúdo existem só durante a raid em que foram criados, sem persistência entre raids.

## Corner cases

- [ ] Três ou mais jogadores interagindo com o mesmo corpo ao mesmo tempo (não só dois) — o bloqueio deve se resolver corretamente para todos, não só para um.
- [ ] A ação do jogador A é rejeitada pelo servidor no meio do caminho (falha, não sucesso) — o bloqueio do jogador B não pode ficar preso por causa de uma ação que nem completou com sucesso.
- [ ] O jogador A desconecta ou o jogo dele trava no meio da ação — o bloqueio do jogador B precisa se resolver mesmo assim (seja por timeout, seja por alguma forma de recuperação), não ficar preso esperando um sinal que nunca vai chegar.
- [ ] O item bloqueado está aninhado mais fundo (ex.: um carregador dentro de uma bolsa, dentro do rig do corpo) — o comportamento correto vale pra esse caso também, não só pro item no nível mais externo do corpo.
- [ ] Outros tipos de ação além de descarregar munição (mover o item, dividir uma pilha, examinar) nesse mesmo cenário de corpo compartilhado — confirmar se o mesmo risco de bloqueio permanente existe pra essas ações também, já que a investigação até agora confirmou o problema especificamente na ação de descarregar munição.
- [ ] O corpo compartilhado é de um **jogador morto** (não de um bot) — confirmar que o comportamento correto vale igual nos dois casos, já que o jogo pode tratar o "dono" do conteúdo de forma diferente dependendo se é corpo de bot ou de jogador.
- [ ] A ação do jogador A **remove o item por completo** do corpo (não só modifica ele — ex.: pega o carregador inteiro e sai com ele) enquanto o jogador B ainda está com a tela aberta olhando aquele slot — B precisa ver o item sumir/atualizar corretamente, não ficar com uma referência bloqueada a um item que não existe mais ali.

## Fora de escopo

- [ ] A definir

## Referências

- Investigação realizada nesta sessão, com log real do jogador afetado (`BepInEx/LogOutput.log`): confirmado que a ação do jogador A, ao ser replicada na máquina do jogador B, é processada duas vezes para o mesmo item interno do carregador, mas só recebe um sinal de conclusão — deixando uma trava "órfã" que nunca libera. O mecanismo de trava em si (nativo do jogo) é idêntico entre a versão `original` e a `modded` deste repositório; a causa da duplicação na replicação ainda não foi localizada — fica para a spec técnica.
- Relato do usuário: no FIKA original (antes das mudanças deste repositório), o mesmo cenário mostrava um estado temporário de "piscando"/não sincronizado que se resolvia sozinho — nunca um bloqueio permanente.
- Relacionado, mas de mecanismo distinto, do item 018 (`018-container-orfao-dropado-sem-refresh`) deste mesmo backlog — aquele item trata de containers **descartados** (que deixaram de ter dono) não sincronizando conteúdo entre jogadores; este item é sobre um **bloqueio de interação** (não desync de conteúdo) em itens de **corpos**, mecanismo diferente mesmo que o sintoma visual (item preso, mensagem de bloqueio) seja parecido.
- Instrumentação de diagnóstico temporária já foi adicionada em `mods/FIKA/modded/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/CheckItemActionDiagnosticsPatch.cs` e `InventoryLockLifecyclePatch.cs` (logs com a tag `[INVESTIGAÇÃO-UNLOAD]`) — decidir na spec técnica se são mantidos, ajustados ou removidos.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-11 | Item criado via `/add-backlog-item`, a partir de investigação real nesta sessão (relato do usuário + log real do BepInEx confirmando o mecanismo de bloqueio duplicado) |
| 2026-10-11 | Revisão `/review-spec` — 1 gap (generalização sem evidência, marcado para decisão na spec técnica) + 4 corner cases adicionados + 1 critério de regressão (bloqueio continua funcionando durante a ação real) |
