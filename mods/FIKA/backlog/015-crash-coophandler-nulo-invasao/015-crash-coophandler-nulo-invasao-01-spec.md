# 015 — Crash em cadeia ao invadir raid em andamento (janela sem handler de sala pronto)

**Mod:** FIKA
**Status:** Backlog
**Criado:** 2026-09-26

## Visão geral

Ao invadir uma raid já em andamento, o cliente do jogador que invade passa por uma janela de tempo em que já está conectado ao host e já está recebendo dados contínuos de posição de todos os outros jogadores da raid, mas ainda não terminou de montar a estrutura interna que organiza esses jogadores localmente. Durante essa janela, toda mensagem de posição recebida provoca um erro que impede aquele dado específico de ser processado — o erro não trava o jogo, mas se repete a cada mensagem recebida, e numa raid com vários jogadores isso significa uma quantidade grande de mensagens perdidas seguidas, bem no momento em que o jogador está entrando e mais precisa de informação atualizada de onde todo mundo está.

Confirmado em log real de uma invasão de raid: a falha se repetiu **479 vezes seguidas**, começando exatamente no instante em que a conexão é estabelecida e terminando exatamente no instante em que a estrutura interna de organização dos jogadores fica pronta — ou seja, a falha cobre 100% da janela de espera, sem exceção, e não é um evento raro ou esporádico.

## Comportamento atual

- Ao entrar numa raid (seja no início normal, seja invadindo uma em andamento), o cliente conecta ao host e imediatamente começa a receber várias mensagens de rede, incluindo atualizações contínuas de posição de todo mundo já presente na raid.
- Em paralelo, o cliente começa a montar sua própria estrutura interna de controle da sala (onde ele guarda a referência de cada jogador presente), mas isso não é instantâneo — depende de outras etapas de carregamento que podem levar um tempo perceptível.
- Se uma mensagem de posição de outro jogador chegar antes dessa estrutura estar pronta, o processamento dessa mensagem falha por completo — a mensagem é descartada, sem nenhuma tentativa de guardar ou reprocessar depois.
- Isso se repete para cada mensagem de posição recebida durante toda a janela em que a estrutura ainda não está pronta — numa invasão de raid em andamento (mais jogadores já presentes, mais mensagens chegando desde o primeiro instante), essa janela produziu, num caso real, quase 500 falhas seguidas.
- Quando a estrutura finalmente fica pronta, o problema desaparece completamente e o jogo passa a funcionar normalmente pelo resto da raid.

## Comportamento desejado

- Mensagens de posição recebidas antes da estrutura interna de controle da sala estar pronta não devem causar falha de processamento — devem ser ignoradas de forma segura (sem erro) até que a estrutura esteja pronta, momento a partir do qual as próximas mensagens (que chegam a alta frequência) já vão naturalmente atualizar a posição de todo mundo corretamente.
- Nenhuma mensagem de rede recebida durante a inicialização do cliente deve gerar uma falha registrada no console — nem durante entrada normal no início da raid, nem durante invasão de raid em andamento.

## Critérios de aceite

- [ ] Invadir uma raid já em andamento, com vários jogadores humanos já presentes, não produz nenhuma falha de processamento de mensagem de posição no console, independente de quanto tempo a estrutura interna de controle da sala demorar pra ficar pronta.
- [ ] Entrar numa raid normalmente (desde o início) continua funcionando exatamente como hoje — a correção não pode introduzir nenhum atraso perceptível na sincronização de posição de jogadores nesse caminho já validado.
- [ ] Assim que a estrutura interna de controle da sala fica pronta, a posição de todos os jogadores já presentes é atualizada corretamente a partir das próximas mensagens recebidas — não é necessário reconstruir manualmente nenhuma posição perdida durante a janela anterior.
- [ ] **Fika/multiplayer:** o comportamento correto se aplica independente de quantos jogadores humanos já estão na raid no momento da invasão, e independente da duração real da janela de inicialização (que pode variar por hardware, tamanho do mapa, ou latência).
- [ ] **Estado entre raids:** N/A — a janela de inicialização acontece do zero a cada entrada em raid, sem nenhuma persistência entre raids.

## Corner cases

- [ ] Jogador invade uma raid onde só existem bots (nenhum outro humano ainda presente) — não deve haver nenhuma mensagem de posição de jogador humano pra processar nesse caso, então o comportamento deve continuar normal (sem falha, mas também sem necessidade de nenhuma mensagem chegar).
- [ ] Vários jogadores invadindo a raid ao mesmo tempo — cada um deve passar pela própria janela de inicialização sem causar falha, independentemente dos outros.
- [ ] Conexão excepcionalmente lenta (janela de inicialização muito mais longa que o normal) — o comportamento seguro (ignorar mensagens até a estrutura ficar pronta) deve se manter estável mesmo se a janela durar bem mais que o observado no caso real (479 mensagens).
- [ ] Jogador desconecta e reconecta rapidamente durante a própria janela de inicialização — não deve deixar nenhum estado inconsistente que impeça a segunda tentativa de conexão de funcionar normalmente.

## Fora de escopo

- [ ] A definir

## Referências

- Confirmado em log real de uma invasão de raid pelo usuário (BepInEx `LogOutput.log`, sessão de 2026-09-26): 479 ocorrências idênticas do mesmo erro, todas contidas entre a mensagem de log que inicia a criação da estrutura de controle da sala e a mensagem de log que confirma essa estrutura pronta — cobrindo 100% da janela, sem exceção.
- Mesma classe de problema (estrutura/coleção assumida como pronta antes de realmente estar, exposta especificamente por invasão de raid em andamento) já identificada e corrigida no item 014 deste mesmo backlog (bots nunca reconheciam jogador invasor como inimigo pelo mesmo motivo estrutural).
- Investigação técnica realizada em auditoria de compatibilidade mais ampla com a feature de invasão de raid em andamento (item 010 deste backlog).

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Item criado via `/add-backlog-item`, a partir de log real de uma invasão de raid reportada pelo usuário — 479 falhas idênticas confirmadas |
| 2026-09-26 | Revisão `/review-spec` — nenhum gap ou corner case adicional identificado; critérios já verificáveis e ancorados em log real. Pendência `P-10.1` (validação in-game do item 010) segue aberta na memória do mod, sem bloquear este item |
