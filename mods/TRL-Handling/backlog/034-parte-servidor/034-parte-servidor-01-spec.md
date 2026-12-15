# 034 — Parte de servidor

**Mod:** TRL-Handling
**Status:** Backlog
**Criado:** 2026-12-14

## Visão geral

O TRL-Handling ganha uma parte de servidor SPT, só dele, que guarda o trabalho de ajuste do autor: as curvas de postura, as posições-base, os valores de fábrica e o mínimo e o máximo de cada ajuste que o jogador pode fazer. O cliente pede esses valores ao servidor e só liga as mecânicas quando os recebe; quem copiar só a DLL de cliente fica sem os valores e o mod não age. As escolhas do jogador (F12, interruptores, ajuste fino) continuam locais. Decisões D-17 e D-18 do Guilherme, 14/12/2026, 22:05 a 22:09 ([reanálise §5.1 item 8](../../docs/01-reanalise-e-arquitetura.md)).

## Comportamento atual

O TRL-Handling 0.1.0 (H-001) só tem cliente. Ele não tem valores de postura nem de curva: a base liga e desliga recursos por sessão, e as mecânicas que vão usar esses valores (H-002 a H-005) ainda não existem. Nada pede dados ao servidor SPT.

## Comportamento desejado

- Uma parte de servidor do TRL-Handling, instalada na pasta de mods do servidor SPT, guarda o **documento de valores**: versão do formato, curvas, posições-base, valores de fábrica e limites (mínimo e máximo) de cada ajuste do jogador. Neste item o documento tem só a estrutura e um valor de prova; o conteúdo real entra com o H-003, o H-004 e o H-005.
- O cliente pede o documento ao servidor ao qual está conectado e guarda o resultado **só na memória**, nunca em arquivo. O pedido acontece mesmo com a chave `Enable Mod (Global)` desligada, para que religar a chave não dependa de novo pedido.
- As mecânicas só ligam com o documento recebido. Sem ele, ficam desligadas e o jogo segue normal; o log diz o motivo uma vez.
- Não dependem do servidor: o F12, a chave `Enable Mod (Global)`, os interruptores de cada mecânica e o cronômetro de custo.
- O ajuste fino do jogador é um **deslocamento** somado ao valor-base do servidor e limitado pelo mínimo e pelo máximo que o servidor envia. Sem o valor-base, o ajuste não tem efeito.
- Quem lê os valores (o motor de pose e as curvas, nos próximos itens) lê de uma **fonte única** no cliente, sem saber de onde ela veio.

**Termos criados neste item**

**Documento de valores** — o conjunto de valores essenciais que a parte de servidor guarda e envia: versão do formato, curvas, posições-base, valores de fábrica e limites dos ajustes.
**Fonte de valores** — o ponto único do cliente onde as mecânicas leem o documento de valores recebido.

## Critérios de aceite

- [ ] Com o cliente e a parte de servidor instalados, ao começar a primeira raid ou hideout, o log do cliente informa que recebeu o documento de valores e a versão do formato; o log do servidor SPT informa que a parte de servidor carregou o documento.
- [ ] Com só o cliente instalado (servidor SPT sem a parte de servidor): o jogo inicia e entra na raid normalmente; o log do cliente informa uma vez que não recebeu os valores e que as mecânicas ficam desligadas; o recurso de mecânica de teste (build de desenvolvimento) não liga, e o cronômetro de custo liga normalmente.
- [ ] Com o servidor enviando um documento de formato diferente do que o cliente espera (versões desencontradas), o cliente trata como sem resposta e o log diz as duas versões.
- [ ] Com o documento do servidor com defeito (arquivo de valores ilegível ou incompleto), a parte de servidor registra o erro no log do servidor, não derruba o servidor SPT e não envia documento; o cliente se comporta como sem resposta.
- [ ] O pedido ao servidor nunca trava a raid em andamento: ele corre em segundo plano; se a resposta não chega em 5 segundos, o log avisa que as mecânicas seguem desligadas, e se ela chegar depois as mecânicas ligam (corner case do servidor lento). O log mostra o tempo do pedido até a resposta.
- [ ] Depois de recebido, o documento não é pedido de novo a cada quadro nem a cada sessão: um pedido por execução do jogo, com nova tentativa no início da sessão seguinte só se a anterior falhou.
- [ ] O cliente não grava os valores recebidos em nenhum arquivo (conferir a pasta do BepInEx depois de uma raid: nenhum arquivo novo do TRL-Handling além do `.cfg` e do log).
- [ ] Um ajuste fino fora dos limites enviados pelo servidor é limitado ao mínimo ou ao máximo (conferido com o valor de prova na build de desenvolvimento).
- [ ] **Fika/multiplayer:** cada jogador e o headless pedem o documento ao servidor SPT do host, ao qual estão conectados, e todos recebem os mesmos valores-base. O ajuste fino e os interruptores de cada um continuam só no próprio cliente. Um servidor do host sem a parte de servidor deixa as mecânicas desligadas para todos, sem erro e sem desconectar ninguém.
- [ ] **Estado entre raids:** o documento recebido vale para todas as sessões da mesma execução do jogo (raid 1 → sair → raid 2, e também por morte, MIA e saída pelo menu) sem novo pedido; a falha numa sessão não impede a nova tentativa na seguinte. Fechar e abrir o jogo pede de novo.

## Corner cases

- [ ] Servidor SPT lento (FIKA com host remoto): a primeira sessão pode começar antes de o documento chegar; as mecânicas ligam quando ele chega, na mesma sessão, sem precisar sair.
- [ ] O documento chega durante a raid com a chave geral desligada: nada liga; ao religar a chave, as mecânicas ligam com os valores já recebidos.
- [ ] O jogador sai da sessão enquanto o pedido está em andamento: a resposta que chega depois é guardada para a próxima sessão e não liga nada fora de sessão.
- [ ] Parte de servidor de outra versão do TRL-Handling (host atualizou o cliente e não o servidor, ou o contrário): coberto pelo critério de versões desencontradas.
- [ ] TRL-Mobility com a parte de servidor dele instalada junto: as duas partes carregam no servidor SPT sem conflito de rota nem de nome.
- [ ] Hideout como primeira sessão da execução: o pedido acontece lá, igual à raid, e o documento vale para a raid seguinte.
- [ ] Headless do FIKA: pede o documento como um cliente; não tem jogador local, então as mecânicas ficam sem efeito como no H-001.
- [ ] Documento grande no futuro (curvas de muitas posturas e armas): o tamanho não entra no critério deste item; a medição fica no H-004.

## Fora de escopo

- [ ] O conteúdo real do documento (curvas, posições-base, valores de fábrica): entra no H-003, no H-004 e no H-005.
- [ ] Gravar valores no servidor a partir do editor de curvas no jogo: entra no H-005.
- [ ] Proteção contra quem altera o próprio cliente para inventar os valores: o objetivo é só impedir o uso com a DLL de cliente copiada sozinha (D-17).
- [ ] A parte de servidor do TRL-Mobility (item 010 dele).

## Referências

- [Reanálise e arquitetura](../../docs/01-reanalise-e-arquitetura.md): §5.1 item 8, D-17, D-18.
- [Spec 001 — Base do mod](../001-base-mod/001-base-mod-01-spec.md): sessão, recursos e chave geral.
- Modelo de parte de servidor no repositório: `mods/CustomClasses/modded/Server/` (rotas de dados que o cliente pede).

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Item criado via `/add-backlog-item` |
| 2026-12-14 | Critério dos 5 s alinhado ao corner case do servidor lento (spec técnica) |
| 2026-12-14 | Revisão `/review-spec` — 1 gap (pedido com a chave geral desligada) + 1 corner case (hideout como primeira sessão) corrigidos |
