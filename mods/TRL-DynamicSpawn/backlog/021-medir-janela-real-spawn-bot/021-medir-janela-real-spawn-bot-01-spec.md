# 021 — medir-janela-real-spawn-bot

**Mod:** TRL-DynamicSpawn
**Status:** Backlog
**Criado:** 2026-10-23

## Visão geral

A instrumentação de performance temporária do item 018 ("Enable Perf Instrumentation") mede o custo do spawn de bot apenas até o ponto em que o mod dispara a criação do bot — não até o bot de fato existir e estar pronto no mapa. Em partidas FIKA Coop, a etapa que falta medir (o host aguardando cada peer conectado confirmar o carregamento do perfil do bot, antes do bot aparecer) pode levar vários segundos por bot, e é justamente essa janela que fica fora da medição atual. Numa raid de teste em 2026-10-21 (Customs, raid `7ACIPL`), o host teve travamentos fortes de quadro durante a entrada de um jogador convidado no meio da partida, mas o log da instrumentação não cobre essa janela — parou de registrar pouco antes da entrada do convidado, sem explicação registrada. Este item corrige a janela medida e investiga por que o log parou.

## Comportamento atual

- O cronômetro de instrumentação liga só durante a etapa síncrona em que o mod decide e dispara o spawn do bot — um trecho rápido, que termina muito antes do bot efetivamente aparecer no mapa.
- A etapa que seguinte — o jogo criar o perfil completo do bot, carregar os recursos visuais dele e, em partida FIKA Coop, esperar cada jogador conectado confirmar que recebeu esse bot antes de liberá-lo — não é coberta por nenhum cronômetro do mod hoje.
- O monitor de quadro travado (que detecta congelamentos e registra se a instrumentação do mod estava ativa naquele instante) roda a cada quadro, mas só enquanto o componente de spawn dinâmico do mod existir na partida e a propriedade "Enable Perf Instrumentation" estiver ligada no painel F12.
- Numa sessão de teste recente (2026-10-21, raid `7ACIPL`), o log de instrumentação registrou dados normalmente por um trecho da raid e depois parou de gerar qualquer linha nova — inclusive durante uma leva de congelamentos de quadro fortes que aconteceram logo depois, quando um jogador convidado entrou na partida em andamento. Não há registro do motivo da parada.

## Comportamento desejado

- O cronômetro de instrumentação passa a cobrir a janela completa do spawn de um bot do mod: do momento em que o mod decide spawná-lo até o momento em que o bot existe de fato na partida (incluindo a espera por confirmação de jogadores conectados, quando aplicável).
- O monitor de quadro travado passa a indicar, em cada congelamento detectado, se aquele instante caiu dentro da janela completa de "bot do mod sendo materializado" — não apenas dentro da chamada síncrona de disparo.
- Fica estabelecido (por teste e, se necessário, por log adicional) por que a instrumentação parou de registrar na sessão de 2026-10-21 antes da entrada do convidado, e esse cenário deixa de se repetir silenciosamente em testes futuros — ou, se a causa for uma ação do próprio usuário (ex: desligar a propriedade em runtime), isso fica documentado como comportamento esperado.
- Com a instrumentação corrigida, repetir o cenário de teste (host com ondas de spawn ativas + jogador convidado entrando no meio da raid) produz uma medição de quanto do tempo congelado observado é atribuível a bots do mod sendo materializados, versus outras causas.

## Critérios de aceite

- [ ] Um congelamento de quadro que acontece enquanto um bot do mod está sendo materializado (da decisão de spawn até o bot existir na partida) é registrado no log como dentro dessa janela, mesmo que a etapa de espera por confirmação de jogadores conectados já tenha passado do trecho síncrono original.
- [ ] Um congelamento de quadro que acontece fora dessa janela continua sendo registrado como fora dela (sem falsos positivos).
- [ ] Repetindo a sessão de teste de referência (host com ondas ativas + jogador convidado entrando em partida já em andamento, com a propriedade de instrumentação ligada o tempo todo), o log cobre a raid inteira sem interrupção silenciosa.
- [ ] Se a propriedade "Enable Perf Instrumentation" for desligada pelo usuário no painel F12 no meio de uma raid, uma linha de log registra esse desligamento no momento em que acontece — uma parada de log sem essa linha correspondente passa a ser, por si só, evidência de que a causa foi outra (não o usuário desligando a propriedade).
- [ ] A causa da parada de log observada em 2026-10-21 está identificada e documentada (seja uma limitação da instrumentação corrigida neste item, seja confirmado como desligamento manual da propriedade via painel F12 durante aquela raid).
- [ ] **Fika/multiplayer:** a instrumentação roda apenas no host/solo (igual hoje); a espera por confirmação de jogadores conectados — que só existe em partida FIKA Coop com peers — entra na janela medida apenas quando essa espera de fato ocorre.
- [ ] **Estado entre raids:** o cronômetro e o monitor de quadro travado não vazam estado de uma raid pra outra (raid1 → sair → raid2 começa a medir do zero, sem arrastar janelas abertas da raid anterior).

## Corner cases

- [ ] Bot cujo spawn é cancelado ou falha no meio do processo (ex: zona inválida, perfil rejeitado) — a janela aberta pro cronômetro precisa fechar mesmo assim, sem ficar "pendurada" medindo um bot que nunca vai existir.
- [ ] Vários bots sendo spawnados em sequência rápida (esquadrão/grupo) — a instrumentação não pode confundir a janela de um bot com a de outro nem somar tempo de bots sobrepostos como se fosse um só congelamento.
- [ ] Raid termina (extração, morte, MIA, alt-F4) enquanto um bot ainda está no meio da janela de materialização — o cronômetro correspondente precisa ser descartado/fechado sem gerar log inválido ou exception.
- [ ] Partida solo ou host sem nenhum peer conectado — a etapa de espera por confirmação de jogadores simplesmente não existe; a janela medida deve refletir isso (não travar esperando algo que nunca vai acontecer).
- [ ] Propriedade "Enable Perf Instrumentation" desligada no meio da raid (via painel F12) — nenhuma janela aberta antes do desligamento deve gerar erro ao tentar fechar depois que a instrumentação já está desligada.
- [ ] Propriedade religada depois de ter sido desligada, ainda na mesma raid — a instrumentação volta a medir janelas novas normalmente, sem tentar "ressuscitar" ou fechar retroativamente janelas que ficaram abertas durante o período desligado.

## Fora de escopo

- [ ] Mudar o comportamento real de spawn (quando/onde bots nascem, quantos, etc.) — este item é só instrumentação/medição.
- [ ] Resolver o travamento em si (isso é o item 022, que depende dos dados medidos aqui).
- [ ] Qualquer mudança em `mods/FIKA/` — está fora do escopo deste mod.

## Referências

- [018-instrumentacao-tempo-spawn-stutter/](../018-instrumentacao-tempo-spawn-stutter/) — instrumentação original que este item corrige/estende.
- [022-pausar-ondas-durante-join-peer/](../022-pausar-ondas-durante-join-peer/) — item irmão (Parte B do mesmo diagnóstico), que usa os dados medidos aqui pra decidir a estratégia de pausa de ondas.
- `PROPRIEDADES.md` § "Debug Logs & Developer HUD" — propriedades F12 existentes da instrumentação (`Enable Perf Instrumentation`, `Hitch Threshold`).

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Item criado via `/add-backlog-item`, a partir de diagnóstico de stutter em raid de teste com join de peer FIKA |
| 2026-10-23 | Revisão `/review-spec` — 1 gap corrigido (critério de parada de log vago → log explícito de desligamento manual) + 1 corner case adicionado (religar a propriedade no meio da raid) |
