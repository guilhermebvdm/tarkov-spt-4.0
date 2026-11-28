# 025 — Invasor sempre spawna no mesmo ponto do host

**Mod:** FIKA
**Status:** Backlog
**Criado:** 2026-10-14

## Visão geral

Ao invadir uma raid já em andamento (item 010), o jogador invasor sempre aparece exatamente no mesmo ponto do mapa onde o host (quem iniciou a raid) apareceu — confirmado pelo usuário em teste real. Isso é diferente do comportamento que o próprio jogo já oferece nativamente pra squads normais (não-invasão): existe uma configuração de raid que controla se os membros de um grupo spawnam todos juntos no mesmo lugar ou espalhados em pontos diferentes do mapa. No fluxo de invasão de raid, essa configuração nunca é propagada corretamente pro invasor — ele sempre recebe o valor equivalente a "mesmo lugar", independente do que faria sentido pro cenário de invasão.

## Comportamento atual

- Ao invadir, o invasor monta as próprias configurações de raid do zero (não herda nada do host além do mapa/lado).
- O campo que controla "spawnar junto ou espalhado" é preenchido com o valor padrão do tipo de dado (equivalente a "mesmo lugar"), nunca lendo nem a configuração real do host nem sendo setado explicitamente pra "espalhado".
- Resultado: o invasor sempre aparece na mesma posição que o host apareceu ao iniciar a raid, mesmo que o host esteja agora em outro lugar completamente diferente do mapa (já que algum tempo se passou desde o início da raid).

## Comportamento desejado

- O invasor deve spawnar num ponto diferente de onde o host apareceu ao iniciar a raid, usando a mesma mecânica nativa que o jogo já oferece pra espalhar squads — sem precisar inventar um sistema de posicionamento novo.
- O comportamento deve ser consistente: toda invasão usa essa distribuição, não só às vezes.

## Critérios de aceite

- [ ] Invadir uma raid em andamento faz o invasor aparecer num ponto de spawn diferente do ponto onde o host apareceu ao iniciar a raid.
- [ ] O ponto de spawn do invasor continua sendo um ponto de spawn **válido** pro lado/facção dele no mapa atual (não um ponto arbitrário fora da área jogável).
- [ ] Mapas com apenas um único ponto de spawn válido pro lado do invasor continuam funcionando sem erro (spawna nesse único ponto disponível, sem quebrar).
- [ ] **Fika/multiplayer:** aplica-se a qualquer invasor, em qualquer mapa, independente de quantos outros jogadores (humanos ou bots) já estão na raid.
- [ ] **Estado entre raids:** N/A — a escolha de ponto de spawn é recalculada do zero a cada nova invasão, sem herdar nada de raids anteriores.

## Corner cases

- [ ] Mapa com poucos pontos de spawn válidos pro lado do invasor (ex.: só 2 ou 3 no total) — o sistema não pode travar nem cair num ponto inválido só porque as opções são limitadas.
- [ ] Vários jogadores invadindo a mesma raid em sequência, um atrás do outro — cada um deve conseguir um ponto de spawn, mesmo que os pontos "preferenciais" já tenham sido usados por invasores anteriores.
- [ ] Jogador que invade logo nos primeiros segundos da raid (host ainda praticamente no próprio ponto de spawn) — o comportamento de espalhar continua válido mesmo nesse caso, não é uma correção que só faz sentido tarde na raid.
- [ ] Interação com o item 026 (proteção temporária ao spawnar) — os dois itens mexem no momento de spawn do invasor; a ordem de aplicação entre eles não pode quebrar nenhum dos dois.
- [ ] Jogador que **reconecta** depois de cair da raid (não é uma invasão nova — é o mesmo jogador voltando) — precisa continuar usando o mecanismo de reposicionamento já existente (item 009, que o devolve pra posição exata de onde caiu), **não** passar a sortear um ponto de spawn novo. Os dois fluxos (invasão nova vs. reconexão) não podem se confundir.
- [ ] Host (quem iniciou a raid) e jogadores que entraram pelo fluxo normal (não invadindo, início da raid) — o próprio spawn deles não pode ser afetado por esta mudança; só o fluxo de invasão muda.

## Fora de escopo

- [ ] Alterar o comportamento de reconexão (item 009) — ele já tem mecanismo próprio de reposicionamento (volta pra onde o jogador estava antes de cair), não relacionado à escolha de ponto de spawn tratada aqui.
- [ ] Demais itens: a definir

## Referências

- Confirmado pelo usuário em teste real: invasor sempre aparece no mesmo lugar que o host.
- Usuário lembrou que o próprio jogo já tem uma configuração nativa pra isso (opção que aparece quando o host configura a raid antes dela começar, controlando se o squad spawna junto ou espalhado) — a investigação técnica (fora do escopo desta spec funcional) deve confirmar como reaproveitar essa mecânica em vez de construir um sistema de posicionamento do zero.
- Investigação preliminar de código (sessão 2026-10-13/14, ver `mods/FIKA/memory/sessions.md`) encontrou que o campo equivalente já existe no fluxo de invasão mas está fixado no valor "mesmo lugar", nunca alterado — indício forte de que a correção é simples (mudar um valor), mas a spec técnica precisa confirmar se isso basta sozinho ou se depende também de algo do lado do servidor.
- Relacionado ao item 010 (Join In Progress / Invasão) — este item é um refinamento do comportamento de spawn já entregue por ele.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-14 | Item criado via `/add-backlog-item`, a partir de teste real do usuário e investigação preliminar de código na mesma sessão |
| 2026-10-14 | Revisão `/review-spec` — 0 gaps bloqueadores + 2 corner cases adicionados (reconexão não pode se confundir com invasão nova; host/jogadores normais não afetados) + seção "Fora de escopo" preenchida (reconexão explicitamente excluída) |
