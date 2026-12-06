# 002 — Mão visível para outros jogadores no FIKA

**Mod:** Scope-Handjob
**Status:** Backlog
**Criado:** 2026-12-06

## Visão geral

Hoje a mão esquerda que vai até a mira (anel de zoom, alavanca, botão, magnificador, tampa de lente) só aparece para quem está segurando a arma. Os outros jogadores da raid no FIKA veem o corpo em terceira pessoa com a mão parada na empunhadura, e a ampliação muda sem nenhum gesto. Este item faz o gesto da mão ser enviado pela rede e reproduzido no corpo do jogador como os outros o veem.

## Comportamento atual

- O mod anima só o próprio jogador. Qualquer outro corpo da raid é ignorado, tanto o de outros humanos quanto o de bots.
- O FIKA já envia aos outros jogadores a troca de modo da mira, mas não o movimento da mão. O zoom contínuo do anel também não vai em tempo real.
- Resultado visto por outro jogador: a arma do colega muda de ampliação, e a mão esquerda dele continua na empunhadura o tempo todo.
- Fora de raid com FIKA (raid solo), não há o que sincronizar.

## Comportamento desejado

- Quando a mão de um jogador sai da empunhadura para mexer na mira, os outros jogadores que o veem passam a ver, no corpo dele em terceira pessoa, a mão esquerda indo até a mira, ficando lá enquanto ele mexe e voltando à empunhadura.
- A sequência vista pelos outros segue os tempos de quem fez o gesto (ida, troca, volta), não a configuração do F12 de quem assiste.
- O gesto chega pela rede como eventos (início, troca de peça, fim), mais o andamento do giro enquanto A gira o anel, com um limite de envios por segundo. Nunca a posição da mão a cada frame.
- A peça e a pose da mão são achadas no PC de quem assiste, pelos mesmos dados de pose que vêm dentro da DLL do mod. A pose não viaja na rede.
- O mod passa a ser obrigatório em todos os PCs da raid FIKA, inclusive no headless, na mesma versão. É regra do grupo, avisada no README; o servidor FIKA não confere (decisões do usuário PT-01 e PA-01-01, 2026-12-06).

## Critérios de aceite

- [ ] Com dois jogadores numa raid FIKA, o jogador B, olhando o jogador A a até 20 m, vê a mão esquerda de A ir até o anel quando A gira o zoom de uma luneta variável, ficar no anel enquanto A gira e voltar à empunhadura quando a mão de A volta na tela de A (por padrão, 3 s sem girar). Testar com A mirando e sem mirar.
- [ ] Enquanto A gira o anel, B vê o punho e a mão de A acompanharem o giro, no mesmo sentido em que A vê em primeira pessoa (decisão do usuário, 2026-12-06).
- [ ] B vê a mão de A ir até a alavanca ou o botão quando A aperta a tecla de modo numa mira de alavanca (ex.: Specter DR) ou de botão, e voltar em seguida.
- [ ] Com a mão de A na peça, B vê os dedos de A na mesma pose que A vê em primeira pessoa (ex.: fechados no anel), não a mão aberta da empunhadura.
- [ ] Com o balanço ligado no F12 de A, B vê a arma de A dar o tranco quando a mão sai da empunhadura e quando volta. Com o balanço desligado em A, B não vê tranco.
- [ ] Sem o FIKA instalado, o mod carrega e funciona como antes deste item, sem erro no log.
- [ ] Com A e B na mesma rede local, B nunca vê a mão de A na mira por mais de 1 s depois que a mão de A já voltou à empunhadura na tela de A (conferir gravando as duas telas, ou pelo horário dos eventos no log dos dois lados).
- [ ] Desligar "Enabled" no F12 de A faz B deixar de ver o gesto de A.
- [ ] Não há opção para B deixar de ver a mão dos outros: quem tem o mod sempre vê o gesto dos outros jogadores, mesmo com o próprio "Enabled" desligado (decisão do usuário, 2026-12-06). Nenhuma opção nova no F12.
- [ ] Enquanto A gira o anel sem parar, A envia o andamento do giro com um limite de envios por segundo, nunca um por frame (limite exato fica para a spec técnica; registrar a contagem por segundo no log de diagnóstico). Parado no anel sem girar, A não envia nada.
- [ ] **Fika/multiplayer:** funciona com host jogando e com servidor headless. O headless repassa os eventos e não anima nada. Todos os PCs da raid, inclusive o headless, têm a mesma versão do mod (regra do grupo; o servidor não confere). Motivo: um PC sem o mod que recebe o pacote dá erro e perde os outros pacotes daquele frame (spec técnica §7, PT-01). O README avisa isso.
- [ ] **Estado entre raids:** raid 1 → sair → raid 2: o gesto continua funcionando na raid 2, sem mão presa de um jogador da raid 1. Se A morre, sai por alt-F4 ou fica MIA com a mão na mira, a mão do corpo de A não fica presa na mira para B.

## Corner cases

- [ ] A está longe ou fora da visão de B: o corpo de A não passa pelo cálculo de mãos em B. O evento recebido não pode deixar a mão presa quando A volta a aparecer.
- [ ] A dispara, recarrega ou abre uma porta no meio do gesto: no PC de A a mão volta antes. B deve ver a mão voltar e não ficar na mira por cima da recarga.
- [ ] Pacote perdido ou fora de ordem: um "fim" que não chega não pode prender a mão na mira para sempre. Precisa de um tempo máximo de segurança.
- [ ] A troca de arma ou de mira no meio do gesto: o evento antigo não pode mandar a mão de B para uma peça que não existe mais na arma nova.
- [ ] A mira de A não tem pose no mod (ex.: luneta de outro mod que B também não tem): B não deve ver a mão ir para um ponto errado.
- [ ] Interação com o TRL-StancesAndMobility, que também mexe na posição da arma do corpo remoto: a mão deve ir à mira na posição da arma depois da postura, não antes.
- [ ] Interação com o Climbable Ladders: na escada as duas mãos são do mod da escada. Um evento de mira recebido nesse momento não pode tirar a mão da barra.
- [ ] Bots: nunca enviam nem recebem o gesto.
- [ ] Versões diferentes do mod entre A e B: todos precisam da mesma versão (PT-01). Se mesmo assim B tiver uma versão com outras poses (ex.: sem os links do fix 02), B não anima a mira que não acha e não mostra erro. Se a forma do pacote mudar numa versão futura, o tipo do pacote muda de nome (regra AP-11).
- [ ] B entra na raid ou reconecta com a mão de A já na mira: B perdeu o evento de início. B vê a mão de A na empunhadura até o próximo gesto, e não pode receber um "fim" sem "início" como erro.
- [ ] A distância e visão: além da distância em que o jogo para de calcular as mãos do corpo remoto, B não vê o gesto. Isso é esperado e não é defeito; o critério de 20 m precisa caber dentro dessa distância (conferir na spec técnica).
- [ ] A muda de postura no meio do gesto (TRL-StancesAndMobility, ex.: "Short Stock: Lower To Change Zoom" baixa a arma antes de trocar): B vê a mão seguir a mira na arma já baixada.
- [ ] B morto assistindo A pela câmera de espectador do FIKA: o gesto aparece igual.
- [ ] Erro ao ler um pacote do mod não pode descartar os outros pacotes que chegaram no mesmo frame (movimento, inventário, outros mods). Regra AP-11 do repositório.

## Fora de escopo

- [x] Girar o anel de zoom no corpo de A visto por B. Decisão do usuário (2026-12-06): o próprio jogo cuidaria disso. **Não verificado:** a investigação inicial achou que o FIKA envia a troca de modo na hora, mas o valor do zoom contínuo só vai no estado completo da arma. Pode ser que, para B, o anel de uma luneta variável não gire em tempo real. Isso fica registrado e não é tratado neste item.

## Decisões do usuário (2026-12-06)

- **Mão e dedos:** B vê a mão ir e voltar e também a pose dos dedos na peça (fechados no anel, apertando o botão, empurrando a alavanca).
- **Balanço da arma:** B vê o tranco da arma de A nos mesmos momentos em que A vê na própria tela, desde que A esteja com a opção de balanço ligada.
- **Giro do punho:** B vê o punho de A acompanhar o anel enquanto A gira. O anel em si continua fora de escopo.
- **Opção para B:** nenhuma. Quem tem o mod sempre vê a mão dos outros; o "Enabled" só controla a própria animação.
- **Onde fica o código:** dentro da DLL atual do mod, com o FIKA como dependência opcional, como o TRL-StancesAndMobility faz. Sem o FIKA instalado, o mod carrega e funciona como hoje.

## Referências

- Investigação inicial: diagrama "proposta de sincronização da mão no FIKA" em [`.diagramas.md`](../../../../.diagramas.md).
- Precedente de animação no corpo remoto: `mods/Climbable Ladders/modded/ladders.fika/` (braços e dedos na escada, validado em jogo).
- Precedente de pacote próprio com dependência opcional do FIKA: `mods/TRL-StancesAndMobility/modded/Networking/`.
- Regras de pacote FIKA do repositório: [`docs/technical/fika-packet-desync-prevention-plan.md`](../../../../docs/technical/fika-packet-desync-prevention-plan.md).
- Item anterior: [001 — port 4.1 → 4.0](../001-port-spt-41-to-40/001-port-spt-41-to-40-01-spec.md).

## Histórico

| Data | Evento |
|---|---|
| 2026-12-06 | Item criado via `/add-backlog-item`, após investigação do sync e estudo do Climbable Ladders e do TRL-StancesAndMobility |
| 2026-12-06 | Decisões do usuário: mão + dedos, balanço da arma, código dentro da DLL atual; giro do anel fora de escopo |
| 2026-12-06 | Revisão `/review-spec` — 4 gaps (onde a pose é achada, critério de 1 s mensurável, "Enabled" de B, limite de pacotes) + 7 corner cases; 2 trechos marcados com `<!-- review -->` |
| 2026-12-06 | PA-01-01 (review técnica 01): sem lista de mods obrigatórios no servidor, que barraria todos os outros mods; regra do grupo |
| 2026-12-06 | PT-01 (spec técnica): mod obrigatório em todos os PCs, inclusive headless, pela lista de mods obrigatórios do FIKA; critério Fika e caso de versões ajustados |
| 2026-12-06 | Decisões do usuário sobre os 2 trechos: giro do punho entra; sem opção para B desligar a visão dos outros. Spec sem pendências |
