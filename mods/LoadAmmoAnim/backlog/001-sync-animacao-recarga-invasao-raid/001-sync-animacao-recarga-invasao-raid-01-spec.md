# 001 — Animação de recarga em andamento não sincroniza pra quem invade a raid em andamento

**Mod:** LoadAmmoAnim
**Status:** Backlog
**Criado:** 2026-09-24

## Visão geral

O mod sincroniza, em coop (Fika), a animação visual de carregar munição diretamente no carregador (mostra a malha da munição sendo manipulada na mão do jogador). Essa sincronização é disparada só nas bordas da própria ação (começou a animação / trocou de munição / terminou a animação) — não existe nenhuma consulta de "estado atual" quando um jogador novo entra na raid. Um jogador que invade uma raid já em andamento, enquanto outro jogador já está no meio dessa animação, nunca recebe o aviso de "começou" (foi mandado antes dele existir na raid) — o resultado é que ele não vê a malha/animação de recarga daquele jogador até o próximo ciclo completo da ação (uma nova recarga que comece depois dele já estar conectado).

## Comportamento atual

- Quando um jogador começa a animação de carregar munição, o mod avisa os outros jogadores da raid uma única vez.
- Atualizações intermediárias (troca de munição durante a animação) e o aviso de término também são eventos pontuais, sem nenhum reenvio.
- Um jogador que entra na raid depois que o aviso de "começou" já foi mandado nunca recebe esse aviso nem os que vêm depois — ele simplesmente não vê a malha/animação de recarga daquele jogador remoto durante essa sessão específica de carregamento.
- O jogador que entrou depois só passa a ver corretamente a partir do próximo ciclo de recarga daquele jogador (quando ele começar a carregar munição de novo, já com o invasor conectado).

## Comportamento desejado

- Um jogador que invade uma raid já em andamento e vê outro jogador que já está no meio da animação de carregar munição precisa reconhecer esse estado corretamente desde o momento em que o vê, sem precisar esperar o próximo ciclo de recarga daquele jogador.

## Critérios de aceite

- [ ] Jogador A está no meio da animação de carregar munição quando o Jogador B invade a raid em andamento — B, ao ver A pela primeira vez, já enxerga a animação/malha de recarga em andamento corretamente, sem precisar que A termine e comece uma nova recarga.
- [ ] As atualizações de troca de munição durante a animação continuam funcionando corretamente pra B a partir do momento em que B reconhece que A está recarregando.
- [ ] Jogadores que já estavam na raid desde o início continuam funcionando exatamente como hoje — a correção não pode regredir o caso já validado (raid iniciada normalmente, sem invasão).
- [ ] **Fika/multiplayer:** o comportamento correto se aplica independente de quantos jogadores invadem a raid depois do início, e independente de quantos jogadores diferentes estão recarregando simultaneamente.
- [ ] **Estado entre raids:** N/A — o estado de animação de recarga é por raid, sem nenhuma persistência entre raids.

## Corner cases

- [ ] Jogador A termina a animação de recarga exatamente no instante em que o Jogador B está entrando na raid (corrida entre o aviso de "terminou" e a entrada de B) — B não deve ficar com uma malha de recarga presa na mão de A indefinidamente.
- [ ] Múltiplos jogadores recarregando simultaneamente no momento em que um novo jogador invade — o novo jogador precisa reconhecer o estado correto de cada um deles, não só do primeiro.
- [ ] Interação com o mod ContinuousLoadAmmo (compatibilidade já existente e documentada entre os dois) — a correção não pode reintroduzir os problemas de compatibilidade de rede FIKA já resolvidos anteriormente entre esses dois mods.

## Fora de escopo

- [ ] A definir

## Referências

- Investigação técnica realizada em auditoria de compatibilidade com o item 010 do backlog do FIKA (Join In Progress / Invasão) — mecanismo identificado: os pacotes de início/troca/fim de animação de recarga só disparam nas bordas da própria ação local, sem nenhuma consulta de "estado atual" quando um novo jogador conecta.
- Mesma classe de problema identificada e corrigida no item 014 do backlog do FIKA (bots nunca reconheciam jogador invasor como inimigo, por causa de uma checagem pontual cedo demais que falhava silenciosamente pra quem chegava depois) — nesse caso, o efeito é visual/cosmético, não uma falha de percepção de IA.
- Documentado em `docs/relatorio-compatibilidade-mods-fika-e-jogo.md` que a inicialização de rede FIKA deste mod já foi corrigida anteriormente pra usar o padrão correto de assinatura de evento (em vez de captura estática no `Awake`) — esse fix já cobre o problema de registro tardio de pacote, mas não cobre o problema de resync de estado em andamento descrito aqui, que é um problema diferente.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-24 | Item criado via `/add-backlog-item`, a partir de auditoria de compatibilidade com a feature de invasão de raid em andamento do FIKA (item 010) |
