# 022 — pausar-ondas-durante-join-peer

**Mod:** TRL-DynamicSpawn
**Status:** Backlog
**Criado:** 2026-10-23

## Visão geral

Em partida FIKA Coop, quando um jogador convidado entra numa raid já em andamento, o host demora pra registrar esse jogador completamente — e nessa janela, cada bot novo que nasce obriga o jogo a esperar o jogador que está entrando confirmar o carregamento daquele bot específico antes de liberar o próximo passo da entrada dele. O mod continua disparando ondas de spawn normalmente durante esse processo, o que significa que bots do mod nascendo competem diretamente com o próprio carregamento do jogador novo. Numa raid de teste (2026-10-21, Customs), isso coincidiu com travamentos fortes de quadro no host e demora anormal (acima de 30s) pra alguns bots carregarem no cliente que estava entrando. Este item pausa o disparo de ondas novas do mod enquanto um jogador está entrando, reduzindo essa disputa.

## Comportamento atual

- O mod dispara ondas de spawn (incluindo a "onda de aquecimento" dos primeiros minutos de raid) de forma independente de qualquer jogador estar entrando na partida ou não.
- Quando um jogador convidado conecta numa raid já em andamento, existe um intervalo entre a conexão dele e o momento em que ele está totalmente registrado e jogável — nesse intervalo, o jogo trata esse jogador como ainda carregando.
- Cada bot que o host cria enquanto há jogadores conectados faz o host aguardar que todo jogador conectado confirme ter recebido aquele bot, com um teto de tempo bem alto (minutos) antes de desistir de esperar e seguir em frente de qualquer forma.
- Numa raid de teste recente, o mod disparou a "onda de aquecimento" várias vezes seguidas (tentativas numeradas) durante exatamente o intervalo em que um jogador convidado estava entrando, e o log do jogo registrou bots demorando mais de 30 segundos pra carregar nesse mesmo intervalo.

## Comportamento desejado

- Quando o mod detecta que um jogador está no processo de entrar numa raid FIKA Coop já em andamento, ele para de iniciar ondas de spawn novas até esse jogador terminar de entrar, até **90 segundos** se passarem sem ele terminar (teto de segurança), ou até ficar claro que esse jogador não vai mais entrar (desconexão).
- Ondas que já estavam em andamento antes da pausa começar continuam e terminam normalmente — a pausa não cancela nem interrompe spawn em progresso.
- A tentativa periódica de disparar a onda de aquecimento (que hoje insiste a cada intervalo fixo) também fica suspensa durante a pausa, em vez de continuar tentando e sendo barrada repetidamente.
- Assim que o jogador termina de entrar (ou o tempo de segurança expira, ou ele desiste de entrar), o mod volta a disparar ondas normalmente, sem precisar reiniciar a raid.
- Esse comportamento só existe quando o mod está rodando no host (ou em partida solo sem ninguém entrando) — jogadores convidados não rodam a lógica de spawn do mod, então não há nada pra pausar do lado deles.

## Critérios de aceite

- [ ] Ao um jogador convidado conectar numa raid já em andamento no host, nenhuma onda de spawn nova (incluindo a onda de aquecimento) começa entre o momento da conexão e o momento em que esse jogador aparece vivo e jogável na partida.
- [ ] A tentativa periódica de disparar a onda de aquecimento não gera novas tentativas durante a pausa (não só falha silenciosamente — ela para de tentar).
- [ ] Se o jogador convidado demorar mais de **90 segundos** pra terminar de entrar, o mod retoma o disparo de ondas normalmente mesmo sem o registro completo ter acontecido, pra não travar o host indefinidamente.
- [ ] Se o jogador convidado desconectar antes de terminar de entrar, a pausa termina imediatamente (não fica esperando até o teto de segurança por nada).
- [ ] O log do mod registra, pra cada pausa: quando começou, quando terminou, duração total, e quantas ondas foram adiadas por causa dela.
- [ ] Em raid solo, ou em raid host onde ninguém entra depois do início, o comportamento de disparo de ondas é idêntico ao atual (sem regressão de cadência).
- [ ] **Fika/multiplayer:** a pausa só é avaliada/aplicada no host (ou solo); num cliente convidado o mod já não executa a lógica de spawn, então essa feature não tem efeito nele. Se dois ou mais jogadores entrarem em sequência rápida (um atrás do outro, ainda dentro da janela do primeiro), a pausa cobre o período combinado — só libera depois que todos os jogadores que estavam entrando terminarem (ou estourarem o teto/desconectarem).
- [ ] **Estado entre raids:** ao final de uma raid (extração, morte, MIA ou saída forçada), qualquer pausa ativa e qualquer inscrição em evento de conexão de jogador usada por essa feature são encerradas/limpas. A raid seguinte (raid1 → sair → raid2) começa sem nenhuma pausa herdada da raid anterior.

## Corner cases

- [ ] Jogador conecta e desconecta rapidamente (antes do mod sequer registrar o início da pausa) — não pode deixar uma pausa "fantasma" ativa pra sempre.
- [ ] Vários jogadores entrando quase ao mesmo tempo — a pausa não pode terminar cedo demais (liberada pelo primeiro a terminar de entrar) nem nunca terminar (um deles nunca completando o registro).
- [ ] Jogador entra bem no começo da raid, durante a primeira onda/configuração inicial do mod (antes do "estado normal" de spawn começar) — a pausa não pode impedir a primeira onda de nunca acontecer.
- [ ] Raid termina (de qualquer forma) enquanto a pausa está ativa — não pode deixar a assinatura do evento de conexão viva depois que a partida já encerrou, nem gerar erro ao tentar logar o fim da pausa numa raid que já não existe mais.
- [ ] Partida sem FIKA instalado ou sem o evento de conexão disponível (ex: versão mais antiga do FIKA) — o mod continua funcionando normalmente, sem a pausa (degrada graciosamente, não trava nem dá erro).
- [ ] Jogador tenta entrar mas é rejeitado/falha a conexão antes de qualquer confirmação — a pausa correspondente a essa tentativa precisa encerrar, não ficar esperando um jogador que nunca vai terminar de entrar.
- [ ] Jogador conecta muito cedo na raid, antes do próprio mod terminar de se inicializar na partida (a injeção do componente de spawn pode levar alguns segundos após o início da raid) — o evento de conexão não pode ser perdido silenciosamente nem causar erro por tentar pausar algo que ainda não existe.

## Fora de escopo

- [ ] Reduzir o próprio tempo que o jogo leva pra registrar um jogador entrando (isso é escopo do `mods/FIKA/`, itens 029/030 — não mexer em `mods/FIKA/` aqui).
- [ ] Mudar o teto de espera por bot do FIKA (os 120s citados no diagnóstico) — fora do controle deste mod.
- [ ] Qualquer otimização de performance do próprio processo de spawn (isso é escopo do item 021, que mede o impacto real antes de qualquer decisão adicional de design aqui).

## Referências

- [021-medir-janela-real-spawn-bot/](../021-medir-janela-real-spawn-bot/) — item irmão (Parte A do mesmo diagnóstico); os dados medidos lá confirmam o quanto esse mecanismo de pausa realmente ajuda.
- Raid de teste 2026-10-21 (Customs, raid `7ACIPL`) — evidência original do problema (log do host e do cliente convidado).

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Item criado via `/add-backlog-item`, a partir de diagnóstico de stutter em raid de teste com join de peer FIKA |
| 2026-10-23 | Revisão `/review-spec` — 1 gap corrigido (teto de segurança sem valor mensurável → fixado em 90s) + 1 corner case adicionado (peer conecta antes do mod terminar de se inicializar na raid) |
