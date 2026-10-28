# 001 — Estado de escada não sincroniza pra quem invade a raid em andamento

**Mod:** Climbable Ladders
**Status:** Backlog
**Criado:** 2026-09-24

## Visão geral

O mod sincroniza, em coop (Fika), o momento em que um jogador começa e termina de usar uma escada — isso é o que faz o jogador remoto aparecer com a pose correta (mãos ocupadas segurando a escada, arma escondida) pros outros jogadores da raid. Essa sincronização só é enviada nas duas bordas da ação (começou a usar a escada / terminou de usar a escada), nunca durante o meio da ação nem reenviada depois. Um jogador que entra numa raid já em andamento (invasão) enquanto outro jogador já está no meio de uma escalada nunca recebe a mensagem de "começou", porque ela foi enviada antes dele existir na raid — o resultado é que ele nunca aprende que aquele jogador está numa escada, e todo o resto da sincronização daquela escalada (ângulo do corpo, posição) é descartado silenciosamente por não ter contexto pra aplicar.

## Comportamento atual

- Quando um jogador começa a usar uma escada, o mod avisa os outros jogadores da raid uma única vez.
- Enquanto o jogador está na escada, o mod manda atualizações contínuas de ângulo/posição — mas essas atualizações só fazem sentido pra quem já recebeu o aviso de "começou".
- Quando o jogador termina de usar a escada, o mod avisa os outros uma última vez.
- Um jogador que entra na raid depois que o aviso de "começou" já foi mandado nunca recebe esse aviso — as atualizações de ângulo/posição que chegam depois são silenciosamente ignoradas (sem erro visível, sem log), porque não há contexto de que aquele jogador remoto está numa escada.
- Resultado visível: o jogador que entrou depois vê o outro jogador se comportando de forma incorreta enquanto ele está na escada (sem a pose de escalada, com a arma visível em vez de escondida) até esse outro jogador completar um ciclo inteiro de sair-e-entrar na escada de novo (só nesse momento um novo aviso de "começou" é enviado e finalmente recebido).

## Comportamento desejado

- Um jogador que entra numa raid já em andamento e vê outro jogador que já está usando uma escada precisa reconhecer esse estado corretamente desde o momento em que o vê — não só a partir do próximo ciclo de entrada/saída da escada daquele jogador.

## Critérios de aceite

- [ ] Jogador A está numa escada quando o Jogador B invade a raid em andamento — B, ao ver A pela primeira vez, já enxerga a pose correta de escalada (mãos na escada, arma escondida), sem precisar que A saia e entre na escada de novo.
- [ ] As atualizações de ângulo/posição da escalada de A continuam funcionando corretamente pra B a partir do momento em que B reconhece que A está numa escada.
- [ ] Jogadores que já estavam na raid desde o início continuam funcionando exatamente como hoje — a correção não pode regredir o caso já validado (raid iniciada normalmente, sem invasão).
- [ ] **Fika/multiplayer:** o comportamento correto se aplica independente de quantos jogadores invadem a raid depois do início, e independente de quantas escadas diferentes existem sendo usadas simultaneamente no mapa.
- [ ] **Estado entre raids:** N/A — o estado de uso de escada é por raid, sem nenhuma persistência entre raids.

## Corner cases

- [ ] Jogador A sai da escada exatamente no instante em que o Jogador B está entrando na raid (corrida entre o aviso de "terminou" e a entrada de B) — B não deve ficar com um estado travado de "A está na escada" que nunca é desfeito.
- [ ] Múltiplos jogadores já usando escadas diferentes no momento em que um novo jogador invade — o novo jogador precisa reconhecer o estado correto de cada um deles, não só do primeiro.
- [ ] Jogador que invade a raid e imediatamente vê outro jogador saindo de uma escada que ele nunca soube que estava sendo usada — não deve gerar erro nem comportamento visual quebrado (arma presa em pose de escada, por exemplo).
- [ ] Interação com outros mods que também mexem em pose/mãos do jogador (ex.: stancesAndCameraPosition, HandsAreNotBusy) — a correção não deve reintroduzir conflitos de FSM de mãos que já foram resolvidos separadamente para esses mods.

## Fora de escopo

- [ ] A definir

## Referências

- Investigação técnica realizada em auditoria de compatibilidade com o item 010 do backlog do FIKA (Join In Progress / Invasão) — mecanismo identificado: o pacote de início de uso de escada só é enviado uma vez, na borda da ação, sem nenhum reenvio ou consulta de "estado atual" quando um novo jogador entra na raid.
- Mesma classe de problema identificada e corrigida no item 014 do backlog do FIKA (bots nunca reconheciam jogador invasor como inimigo, por causa de uma checagem pontual cedo demais que falhava silenciosamente pra quem chegava depois) — nesse caso, o efeito é visual/cosmético, não uma falha de percepção de IA.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-24 | Item criado via `/add-backlog-item`, a partir de auditoria de compatibilidade com a feature de invasão de raid em andamento do FIKA (item 010) |
