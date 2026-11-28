# 010 — Handshake de compatibilidade Fika trava cedo demais pra invasão de raid em andamento

**Mod:** VisceralCombat
**Status:** Backlog
**Criado:** 2026-09-24

## Visão geral

Em coop (Fika), o mod decide, uma única vez logo no início da raid, se **todos** os jogadores humanos conectados têm o VisceralCombat instalado — essa decisão liga ou desliga a mecânica de Desmembramento Vivo (bot que perde uma perna fica em prona sangrando até morrer, sincronizado pela rede) pro resto da raid inteira. O problema é que essa contagem de "quantos jogadores humanos existem" é feita num instante fixo logo após o início da raid, contando só quem já está conectado naquele momento — um jogador que entra depois (via invasão de raid em andamento, especialmente relevante no fluxo headless, onde a raid pode começar sem nenhum jogador humano presente ainda) nunca é considerado nessa contagem original.

## Comportamento atual

- Logo no início da raid (só no host/dono da sala), o mod conta quantos jogadores humanos estão conectados naquele instante e espera uma confirmação de cada um de que tem o mod instalado, dentro de uma janela de tempo curta e fixa.
- Ao final dessa janela, o resultado (mecânica ligada ou desligada) fica travado pro resto da raid — não é recalculado depois, mesmo que a quantidade real de jogadores humanos na raid mude.
- Num host headless, é comum a raid começar sem nenhum jogador humano ainda presente (a sala existe, mas ninguém entrou de fato) — nesse cenário, a contagem inicial tende a fechar vazia/trivial antes de qualquer jogador real existir.
- Jogadores que entram na raid depois dessa janela (cenário de invasão/join-in-progress) nunca são incluídos na contagem nem têm chance de confirmar se têm o mod — o resultado já foi decidido sem eles.

## Comportamento desejado

- A decisão de "todo mundo tem o mod instalado" (ou o mecanismo que a substituir) precisa continuar válida mesmo quando jogadores entram na raid depois da janela inicial — um jogador que invade a raid com o mod instalado deve conseguir participar da mecânica de Desmembramento Vivo, e um jogador que invade sem o mod não deve fazer a mecânica quebrar/dessincronizar pros demais.
- O mecanismo não pode depender de uma contagem feita antes de qualquer jogador humano real estar presente (caso do host headless) para decidir algo que vale pro resto da raid.

## Critérios de aceite

- [ ] Uma raid iniciada no headless sem nenhum jogador humano presente, e onde o primeiro jogador humano só entra minutos depois (invasão), reconhece corretamente se esse jogador tem o mod instalado — a mecânica de Desmembramento Vivo funciona (ou é desabilitada de forma segura) de acordo com a real presença do mod nesse jogador, não com uma contagem feita antes dele existir.
- [ ] Um jogador que invade uma raid onde outros jogadores já validaram ter o mod consegue participar normalmente da mecânica, sem exigir que a raid inteira reinicie ou que os jogadores já presentes percam a mecânica.
- [ ] Um jogador sem o mod que invade uma raid onde a mecânica já está ativa pros demais não causa erro/dessincronização visível — a mecânica continua funcionando corretamente pra quem tem o mod.
- [ ] **Fika/multiplayer:** comportamento correto tanto em sessão hosteada por jogador comum quanto em host headless, com qualquer combinação de jogadores entrando desde o início ou depois.
- [ ] **Estado entre raids:** N/A — a validação de compatibilidade é decidida do zero a cada raid, sem herdar resultado de raids anteriores.

## Corner cases

- [ ] Jogador entra e sai da raid rapidamente (reconecta) antes de qualquer decisão de compatibilidade ser tomada — não deve contar como dois jogadores nem travar a decisão numa contagem inflada.
- [ ] Múltiplos jogadores invadindo em sequência rápida — a decisão de compatibilidade precisa lidar com todos eles corretamente, não só o primeiro.
- [ ] Host headless onde NENHUM jogador jamais entra com o mod instalado — a mecânica deve permanecer desligada de forma estável, sem erro, indefinidamente.
- [ ] Jogador que já estava na raid desde o início e tem o mod não pode ter a mecânica desligada retroativamente só porque um invasor sem o mod chegou depois.

## Fora de escopo

- [ ] A definir

## Referências

- Investigação técnica realizada em auditoria de compatibilidade com o item 010 do backlog do FIKA (Join In Progress / Invasão) — mecanismo identificado: a validação de compatibilidade entre jogadores é calculada uma única vez, numa janela de tempo curta logo após o início da raid, contando apenas os jogadores humanos conectados naquele instante exato, sem revalidação posterior.
- Mesma classe de problema identificada e corrigida no item 014 do backlog do FIKA (bots nunca reconheciam jogador invasor como inimigo, por causa de uma checagem pontual cedo demais que falhava silenciosamente pra quem chegava depois) — ainda não confirmado em raid real neste caso específico, só por leitura de código.
- Ligado ao item 001 deste mesmo backlog (Desmembramento de Perna em Bots Vivos), que depende do resultado dessa validação para funcionar.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-24 | Item criado via `/add-backlog-item`, a partir de auditoria de compatibilidade com a feature de invasão de raid em andamento do FIKA (item 010) |
