# 028 — Bot acorda do desmaio desorientado

**Mod:** TRL-ImmersiveCombatMedicine
**Status:** Backlog
**Criado:** 2026-11-08

## Visão geral

Um bot que desmaia por dano pesado (mecânica do ICM) acorda hoje totalmente recuperado e atirando na hora, o que já matou um jogador: o amigo do usuário atirou num bot, o bot desmaiou, acordou e o matou. Este item faz o bot **acordar desorientado**: primeiro demora para reagir (não atira nem mira), depois atira com **precisão extremamente ruim** que melhora aos poucos até o bot recuperar o desempenho normal. O objetivo é dar ao jogador uma janela justa depois de derrubar um bot, sem tornar o bot inofensivo para sempre.

## Comportamento atual

- Durante o desmaio o bot fica deitado e inerte: não atira, não mira e é ignorado pelos outros bots como alvo.
- Ao acordar o bot é devolvido **imediatamente ativo**, com a stamina cheia, a memória do último dano apagada e um ponto de busca na própria posição, que o deixa em alerta. Não existe nenhum atraso de reação nem penalidade de precisão.
- Depois de acordar o bot só fica protegido de desmaiar de novo por 8 s (isso não tem relação com a reação ou a mira).
- O bot que acorda perto do jogador que o derrubou pode levantar e atirar já nos primeiros instantes.

## Comportamento desejado

O desmaio e o estado do bot enquanto desmaiado **não mudam**. Muda apenas o que acontece **a partir do instante em que o bot acorda**, em duas fases seguidas:

1. **Desorientado (não reage):** por um tempo sorteado entre um mínimo e um máximo (valores iniciais **2 a 4 s**), o bot não atira, não mira e não inicia combate. Ele **cambaleia**: se move devagar e de forma irregular, sem correr, e **não persegue nem flanqueia** o jogador nem busca posição de tiro nesse período. Também não arremessa granada nem usa outra ação ofensiva. O sorteio é independente por bot e por desmaio.
2. **Recuperação (precisão péssima que melhora):** terminada a fase 1, o bot volta a reagir e pode atirar e agir normalmente (inclusive arremessar granada), mas com a **precisão no pior nível** logo no início; ela melhora de forma contínua e gradual até voltar ao desempenho normal do bot, num tempo sorteado entre um mínimo e um máximo (valores iniciais **10 a 15 s**). Ao fim da fase 2 o bot está exatamente como estaria sem o efeito.

Controles (todos no F12): liga/desliga geral do comportamento; tempo mínimo e máximo da fase 1; tempo mínimo e máximo da fase 2; e um **multiplicador de intensidade** para bots (padrão 1,0, faixa 0 a 2). O multiplicador escala a duração das duas fases; abaixo de 1 também suaviza a penalidade de precisão inicial, e acima de 1 a penalidade já é a pior possível e só as durações crescem; **0 desliga o efeito** (o bot acorda como hoje).

O efeito vale para qualquer bot que acorde do desmaio do ICM (PMC, scav, boss e outros). Não depende de o jogador estar por perto nem de o bot ter inimigo à vista.

## Critérios de aceite

- [ ] Com os padrões, depois que um bot acorda, ele não dispara nenhum tiro nem sobe a mira por pelo menos 2 s (verificável observando o bot e por log do efeito).
- [ ] Durante a fase 1, se o bot se desloca, ele não corre (sem sprint) e anda visivelmente mais devagar e de forma irregular (cambaleando), não se aproxima ativamente do jogador nem procura posição de tiro (deslocamento total de no máximo 3 m na fase 1), e não arremessa granada; a velocidade exata é definida na spec técnica.
- [ ] Cenário do relato: o jogador derruba um bot a 10 m e fica à vista; quando o bot acorda, o jogador tem pelo menos 2 s para reagir (atirar de volta, recuar ou se abrigar) antes de qualquer disparo do bot.
- [ ] Na fase 2, no início da recuperação, a taxa de acertos do bot contra um alvo a até 10 m é de no máximo 10% (em teste controlado com alvo parado e em pelo menos 20 tiros observados), e no fim da fase 2 volta ao nível normal daquele bot, dentro de 10 pontos percentuais da taxa de acertos de um bot igual que nunca desmaiou.
- [ ] A melhora de precisão entre o início e o fim da fase 2 é contínua: não há degrau em que a precisão pule de péssima para normal de uma vez.
- [ ] O multiplicador 0 devolve o comportamento atual (bot acorda ativo e atirando); o liga/desliga geral desligado tem o mesmo efeito.
- [ ] Todas as opções novas constam em `PROPRIEDADES.md` com unidade, padrão e faixa; mudar as opções durante uma raid vale a partir do **próximo** despertar de bot.
- [ ] Cada despertar de bot que recebe o efeito gera uma linha no log do BepInEx com a duração sorteada das duas fases (para diagnóstico), e outra linha ao fim da recuperação confirmando que os valores originais do bot foram restaurados.
- [ ] **Fika/multiplayer:** o comportamento do bot é o mesmo visto pelo host e por qualquer client: com um client que ainda não tem a versão nova do mod na raid, ele também vê o bot demorar a reagir e errar mais. O efeito exige a versão nova apenas no processo que hospeda os bots (jogador host ou servidor headless); sem ela, o bot acorda como hoje. Verificar com o jogador sendo host e com servidor headless.
- [ ] **Estado entre raids:** nenhum bot (nem o seguinte) mantém precisão alterada; os valores de precisão voltam exatamente aos originais ao fim da fase 2, na morte do bot, no fim da raid e na troca de mapa (transit). Bots que nascem depois do efeito não herdam nada dele. A raid seguinte começa sem nenhum efeito pendente. Alt-F4: N/A: o processo termina e o estado é reiniciado no próximo início.

## Corner cases

- [ ] O bot é atingido enquanto está desorientado (fase 1) ou em recuperação: o dano não encurta nem prolonga as fases; se o bot morrer, nenhum efeito fica pendente.
- [ ] O bot desmaia de novo durante a fase 2 (depois da proteção de 8 s): o ciclo recomeça do zero ao acordar, sem somar penalidades de forma indefinida e sem perder a precisão original.
- [ ] Outro mod de IA (Cortex/SAIN) ajusta a precisão do mesmo bot durante a janela: o ICM não sobrescreve nem perde a alteração do outro mod; ao fim, a precisão fica no valor que ela teria sem o ICM, nunca em um valor "congelado".
- [ ] O bot é despawnado, desativado ou morto no meio de qualquer fase: sem erro, sem referência pendente e sem efeito vazando para outro bot.
- [ ] Vários bots acordam ao mesmo tempo (por exemplo, após uma granada): cada um tem as suas próprias durações e a sua própria recuperação, sem queda perceptível de FPS.
- [ ] Bot acorda e o jogador está colado nele (distância curta): o bot não ataca durante a fase 1, mas o comportamento de outros bots do mesmo grupo não é alterado.
- [ ] Bot que acorda com as pernas quebradas e em queda forçada pelo ICM (ciclo de queda de bots): o comportamento de pernas continua valendo; as duas fases do efeito correm em paralelo, sem conflito, sem deixar o bot preso nem fora do estado correto ao fim.
- [ ] O grupo do bot continua em combate quando ele acorda: o grupo age normalmente; só o bot que acordou fica passivo durante a fase 1.
- [ ] Jogador entra na raid (invasão/late join) com um bot na fase 1 ou 2: o efeito é só do processo que hospeda os bots; o recém-chegado vê o bot normalmente, sem estado que precise ser sincronizado.
- [ ] Um bot que acorda e é morto pelo jogador durante a fase 1 morre normalmente: a desorientação não dá imunidade nem impede o dano.
- [ ] Configuração inválida (mínimo maior que o máximo, valores zero ou extremos): é normalizada sem erro e sem comportamento instável.
- [ ] Bot que acorda sem nenhum inimigo por perto: nada de visível acontece e o custo é desprezível.

## Decisões do usuário (2026-11-08)

- **Movimento na fase 1:** o bot **cambaleia** (anda devagar e de forma irregular, sem correr nem atacar).
- **Dano recebido durante as fases:** o usuário delegou; vale a regra mais simples — o dano **não altera** a duração das fases (nem encurta nem prolonga). Se o bot morrer, nenhum efeito fica pendente.
- **Números de precisão:** o usuário delegou; valem os do critério (no máximo 10% de acerto a até 10 m no início da recuperação).

## Pontos em aberto (perguntar antes da spec técnica)

- Nenhum ponto funcional em aberto. A velocidade exata do cambaleio, como atrasar o retorno à atividade e como alterar a precisão ficam para a spec técnica.

## Fora de escopo

- [ ] Concussão simulada de bots em geral (tiro na cabeça, explosão, medidor de choque): item de concussão nativa.
- [ ] Alterar quando ou por que os bots desmaiam e a duração do desmaio dos bots.
- [ ] Áudio, grito, visão ou concussão do **jogador** (item 027).
- [ ] Alterar a proteção de 8 s contra novo desmaio do bot.

## Referências

- Plano geral e decisões: memória `project_icm_efeitos_colaterais_combate` (2026-11-08).
- Relato original: amigo do usuário morto por bot que acordou do desmaio atirando.
- Item 027 (`027-desmaio-audio-grito-concussao`) — mesma área (desmaio), mas para o jogador local.
- Item 026 (`026-sync-desmaio-invasao-raid`) — sincronização do estado de desmaio.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-08 | Item criado via `/add-backlog-item` |
| 2026-11-08 | Spec funcional criada via `/create-spec` |
| 2026-11-08 | Decisões do usuário: bot cambaleia na fase 1; dano não altera as fases; números de precisão mantidos; sem pontos funcionais em aberto |
| 2026-11-08 | Revisão `/review-spec` — 8 gaps + 4 corner cases corrigidos; 1 trecho marcado com `<!-- review: -->` |
| 2026-11-08 | Faixa do multiplicador (0 a 2) confirmada pelo usuário; spec sem pendências |
| 2026-11-08 | Critério da fase 1 ganhou limite mensurável: deslocamento ≤ 3 m (PA-01-04 da review técnica) |
