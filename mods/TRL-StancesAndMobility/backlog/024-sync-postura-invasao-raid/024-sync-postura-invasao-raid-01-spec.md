# 024 — Postura de jogador remoto não sincroniza pra quem invade a raid em andamento

**Mod:** stancesAndCameraPositionSPT4.0.11
**Status:** Backlog
**Criado:** 2026-09-24

## Visão geral

O mod sincroniza, em coop (Fika), a postura do jogador (agachado, mira baixa/Low Ready, lean) pros outros jogadores da raid verem visualmente. Essa sincronização só é enviada quando o próprio jogador muda de postura ou liga/desliga a mira enquanto já está numa postura não-padrão — não existe nenhum reenvio periódico nem uma consulta de "qual é a postura atual" quando um novo jogador entra na raid. Um jogador que invade uma raid já em andamento, e vê outro jogador que já está numa postura não-padrão há um tempo, não recebe nenhuma atualização até esse outro jogador mudar de postura ou de mira de novo — o que pode demorar bastante ou nunca acontecer durante a permanência do invasor.

## Comportamento atual

- A sincronização de postura é disparada só por eventos no jogador de origem: ele mudou de postura, ou ligou/desligou a mira enquanto já estava numa postura não-padrão.
- Não existe nenhum mecanismo de reenvio periódico (heartbeat) nem de resposta a "jogador novo conectou" que reenvie o estado atual de postura de quem já está na raid.
- Um jogador que invade a raid enquanto outro já está, por exemplo, agachado ou em Low Ready, vê esse outro jogador numa pose neutra/padrão (reta) até ele mudar de postura ou de mira de novo — o que corrige o problema sozinho, mas só quando (e se) esse evento acontecer.

## Comportamento desejado

- Um jogador que invade uma raid já em andamento e vê outro jogador que já está numa postura não-padrão precisa enxergar essa postura corretamente desde o momento em que o vê, sem depender de uma mudança de postura futura daquele jogador.

## Critérios de aceite

- [ ] Jogador A está agachado (ou em qualquer postura não-padrão sincronizada pelo mod) quando o Jogador B invade a raid em andamento — B, ao ver A pela primeira vez, já enxerga a postura correta, sem precisar que A mude de postura de novo.
- [ ] O mesmo vale pra qualquer combinação de postura + mira ativa que o mod sincroniza hoje.
- [ ] Jogadores que já estavam na raid desde o início continuam funcionando exatamente como hoje — a correção não pode regredir o caso já validado (raid iniciada normalmente, sem invasão).
- [ ] **Fika/multiplayer:** o comportamento correto se aplica independente de quantos jogadores invadem a raid depois do início, e independente de quantos jogadores diferentes estão em posturas não-padrão simultaneamente.
- [ ] **Estado entre raids:** N/A — a postura é decidida a cada raid, sem herdar estado de raids anteriores.

## Corner cases

- [ ] Jogador A muda de postura exatamente no instante em que o Jogador B está entrando na raid (corrida entre a atualização de postura e a entrada de B) — B não deve ficar com um estado inconsistente (nem a postura antiga nem a nova aplicada corretamente).
- [ ] Múltiplos jogadores em posturas diferentes no momento em que um novo jogador invade — o novo jogador precisa reconhecer a postura correta de cada um deles, não só do primeiro.
- [ ] Jogador que invade e imediatamente vê outro jogador voltando pra postura padrão — não deve haver nenhum estado residual da postura anterior (nunca recebida) causando comportamento visual incorreto.

## Fora de escopo

- [ ] A definir

## Referências

- Investigação técnica realizada em auditoria de compatibilidade com o item 010 do backlog do FIKA (Join In Progress / Invasão) — mecanismo identificado: a sincronização de postura é orientada só a eventos de mudança no jogador de origem, sem nenhum reenvio de estado atual pra jogador que conecta depois.
- Mesma classe de problema identificada e corrigida no item 014 do backlog do FIKA (bots nunca reconheciam jogador invasor como inimigo, por causa de uma checagem pontual cedo demais que falhava silenciosamente pra quem chegava depois) — nesse caso, o efeito é visual/cosmético, não uma falha de percepção de IA.
- O mesmo mod já tem um precedente de proteção contra esse tipo de corrida em outro sistema (checagem de inventário de jogador humano com fallback ao vivo em vez de depender de indexação pontual) — pode servir de referência de padrão a seguir na correção técnica.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-24 | Item criado via `/add-backlog-item`, a partir de auditoria de compatibilidade com a feature de invasão de raid em andamento do FIKA (item 010) |
