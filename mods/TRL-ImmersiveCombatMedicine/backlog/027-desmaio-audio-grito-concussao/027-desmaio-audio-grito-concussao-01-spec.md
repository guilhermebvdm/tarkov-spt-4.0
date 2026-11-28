# 027 — Desmaio: áudio atrasado, sem grito, transição de visão e concussão ao acordar

**Mod:** TRL-ImmersiveCombatMedicine
**Status:** Backlog
**Criado:** 2026-11-08

## Visão geral

Quatro ajustes de feedback no desmaio do ICM: (1) o jogador deve **ouvir o corpo cair** antes do som do jogo ser abafado, então a redução de áudio passa a começar depois de um atraso configurável (padrão 1 s); (2) o personagem desmaiado ou caído **não grita de dor** — ninguém em coma grita, seja no desmaio do ICM, seja no estado de "caído" do FIKA; (3) ao **acordar**, o personagem sempre recebe uma concussão, hoje intermitente (às vezes acorda sem). (4) a **transição de visão** do desmaio passa a ser suave e confusa: a visão embaça antes de apagar e o jogador já **acorda com a visão embaçada**, sem nenhum instante de visão limpa entre o apagar e o embaçar. Este item garante que a concussão ao acordar sempre dispare; os efeitos completos da concussão (zunido, andar bêbado, sem sprint) pertencem ao item de concussão nativa.

## Definições usadas nesta spec

- **Desmaio do ICM:** o desmaio causado pelo ICM (dano pesado no tórax/cabeça). O ICM o implementa reaproveitando o estado de "caído" do FIKA, sem a tela de contagem de sangramento. Portanto todo desmaio do ICM é também um "caído" do ponto de vista do FIKA.
- **Caído real do FIKA:** o estado de caído do FIKA que **não** foi causado pelo desmaio do ICM (jogador derrubado pelo próprio FIKA, com contagem de sangramento e possibilidade de revive).
- **Acordar:** o momento em que o jogador local recupera consciência e controle. Acontece em três situações: (a) o fim da duração do desmaio do ICM, (b) revive por um aliado, (c) o desmaio é desligado no F12 enquanto o jogador está desmaiado.

## Comportamento atual

- **Áudio:** a redução do volume do jogo começa no instante em que o desmaio começa e chega ao máximo em ~1 s. O jogador não escuta o próprio corpo cair.
- **Grito:** ao entrar em desmaio, o personagem do jogador solta um grito de dor (a fala de "agonia") logo na queda. O silenciador de voz do próprio ICM não cobre esse som, porque ele é tocado por outro caminho. O texto "Bleeding out" e a repetição periódica do grito já não aparecem no desmaio do ICM (o componente de bleedout é removido pelo ICM). No estado de "caído" real do FIKA (fora do desmaio do ICM) o personagem também grita na queda e **repete o grito a cada 10 s** enquanto sangra, e esse som é enviado aos outros jogadores.
- **Visão:** o escurecimento e o embaçado ao cair, e a volta da visão ao acordar, são os do FIKA para o estado de caído. O ICM não controla essa transição nem adiciona efeito de confusão visual: ao acordar a visão volta ao normal e qualquer embaçado só existe se outro efeito tiver ficado ativo por acaso.
- **Concussão ao acordar:** o ICM não aplica concussão ao acordar. Quando o jogador acorda concussionado, é por acaso (efeito de um tiro na cabeça ou estilhaço, vindo de outro mod, que ficou pausado durante o desmaio). Desmaio por tiro no tórax, por exemplo, acorda sem concussão. A causa exata da intermitência é irrelevante para esta spec: o requisito é que o despertar **garanta** a concussão por mecanismo próprio do ICM, qualquer que seja a causa (ver Comportamento desejado).

## Comportamento desejado

- A redução de áudio só começa **depois de um atraso** contado a partir do início do desmaio. Padrão: **1 s**. O atraso é ajustável no F12 do BepInEx; **0** reproduz o comportamento atual. O restante da curva de áudio (rampa, platô, retorno gradual no fim) não muda. O atraso afeta **somente o áudio**: o escurecimento/embaçamento da tela do estado de caído (efeito do FIKA) continua começando no instante da queda. Mudanças nas opções do F12 valem a partir do **próximo** desmaio; o desmaio em curso termina com os valores com que começou.
- Sempre que o personagem do jogador local estiver **desmaiado pelo ICM ou caído pelo FIKA**, ele **não emite o grito de dor** (nem na queda nem nas repetições periódicas). O silenciamento age na ação de gritar do próprio FIKA, no momento em que ela acontece, e vale para os dois estados. Os demais elementos do estado caído (texto, contagem de sangramento, tecla de desistir, revive) não são alterados por este item.
- **Visão ao desmaiar:** a sequência é: queda do personagem com a visão ficando embaçada e confusa, depois o escurecimento (fade) até apagar, e o áudio só começa a reduzir após o atraso configurado. As proteções do desmaio (imunidade a dano de combate, aggro dos bots) valem desde o instante do desmaio, sem esperar a sequência visual.
- **Visão ao acordar:** o jogador **acorda já com a visão embaçada e confusa**. O embaçado já está em andamento **antes** de a tela terminar de clarear, de modo que nunca existe um instante de visão limpa seguido de embaçado. A visão se normaliza gradualmente ao longo da duração da concussão.
- **Garantia da concussão:** o despertar nunca termina sem a concussão. O ICM aplica o efeito e **confirma** que ele ficou ativo; se não ficou, tenta de novo por um curto intervalo; falha persistente é registrada no log como erro.
- Ao acordar (qualquer das situações em **Definições**), o personagem **sempre** recebe uma concussão de **15 s** (duração ajustável no F12), qualquer que tenha sido a causa do desmaio, **inclusive quando é reanimado por um aliado** e **inclusive no revive de um caído real do FIKA**. Cada despertar registra no log do BepInEx se a concussão foi aplicada (ou o motivo de não ter sido), para permitir diagnosticar falhas intermitentes. No despertar (c) — desmaio desligado no F12 com o jogador desmaiado — o jogador acorda **normal**, sem concussão e sem embaçado (decisão do usuário). A concussão é aplicada somente depois que o jogador já está consciente e controlável (o jogo ignora silenciosamente a concussão aplicada enquanto o personagem está caído).

## Critérios de aceite

- [ ] Com o atraso no padrão (1 s), nos primeiros 1,0 s (±0,1 s) após a entrada em desmaio o volume do jogo permanece em 100% (verificável por log de debug ou por medição do volume) e só então começa a reduzir; o som da queda do corpo é percebido sem abafamento.
- [ ] Existe uma opção no F12 (seção do desmaio) para o atraso de áudio, padrão 1 s, faixa de 0 a 5 s; com valor 0 o áudio começa a reduzir no instante do desmaio, igual a hoje; mudar o valor durante um desmaio só vale no desmaio seguinte.
- [ ] Existem opções novas no F12, ligadas por padrão: concussão ao acordar (liga/desliga), duração da concussão ao acordar (padrão 15 s), silenciamento do grito e durações da sequência de visão (padrões 0,5 s ao desmaiar e 1 s ao acordar); desligadas, cada liga/desliga restaura o comportamento anterior daquela parte. Todas as opções novas constam em `PROPRIEDADES.md` com unidade, padrão e faixa.
- [ ] Em 10 desmaios seguidos (pelo menos 4 por tiro no tórax e 4 por tiro na cabeça), nenhum grito de dor do próprio personagem é audível durante todo o desmaio.
- [ ] No estado de "caído" real do FIKA (fora do desmaio do ICM), o personagem não grita na queda nem nas repetições de 10 s; permanecendo caído por pelo menos 30 s, nenhum grito é audível.
- [ ] Em 10 desmaios seguidos (pelo menos 4 por tiro no tórax e 4 por tiro na cabeça), o personagem acorda concussionado em todos: o ícone de concussão aparece na lista de efeitos de saúde e o balanço da câmera é visível, por toda a duração configurada (15 s por padrão), inclusive quando o desmaio veio de tiro no tórax.
- [ ] Ao entrar em desmaio, a visão fica embaçada e confusa antes de escurecer por completo: em gravação de tela, o embaçado aparece antes de a tela ficar totalmente preta, enquanto o personagem cai.
- [ ] Ao acordar, em gravação de tela quadro a quadro, nenhum quadro mostra visão limpa seguido de embaçado: o primeiro quadro em que a tela deixa de estar preta já mostra a visão embaçada.
- [ ] O embaçado se dissipa gradualmente e termina junto com a concussão (15 s por padrão), sem corte brusco.
- [ ] Em 10 despertares seguidos, o efeito de concussão consta ativo em até 0,5 s após o jogador recuperar o controle (confirmado pelo log do despertar).
- [ ] Reanimado por um aliado (revive), seja de desmaio do ICM ou de caído real do FIKA, o jogador também acorda com o ícone de concussão pela duração configurada.
- [ ] Cada despertar gera uma linha no log do BepInEx informando se a concussão do despertar foi aplicada (e, se não, o motivo).
- [ ] Fora do silenciamento do grito, o restante do estado de "caído" do FIKA (texto de bleeding, contagem, tecla de desistir, revive) funciona exatamente como antes.
- [ ] **Fika/multiplayer:** o grito silenciado não é transmitido aos outros jogadores (nenhum peer escuta grito do desmaiado nem do caído); a redução de áudio e a concussão afetam apenas o jogador dono do desmaio; peers não veem nem ouvem efeito de concussão no personagem remoto por causa deste item. Verificar nos dois papéis: desmaiado sendo o **host** e desmaiado sendo um **client** (o servidor dedicado/headless não tem jogador local: N/A para ele).
- [ ] **Estado entre raids:** o volume volta a 100% ao terminar a raid durante o desmaio por qualquer caminho — extração, morte, MIA/abandono e troca de mapa (transit); o atraso de áudio, a supressão do grito e qualquer concussão do despertar não vazam para a raid seguinte (começar a raid seguinte com volume 100%, grito liberado e sem efeito de concussão). Alt-F4: N/A: o processo termina e todo o estado é reiniciado no próximo início.

## Corner cases

- [ ] O jogador morre durante o atraso de 1 s: o volume nunca chega a ser reduzido e não fica preso em nenhum valor.
- [ ] Desmaio mais curto que o atraso configurado (a duração mínima é 5 s; o atraso configurável poderia ser maior): a redução de áudio simplesmente não chega a acontecer, sem erro e sem volume preso.
- [ ] O desmaio é desligado no F12 enquanto o jogador está desmaiado (comportamento de acordar existente): o áudio retorna a 100% e o jogador acorda uma única vez, sem duplicar o despertar (sem concussão neste caso, conforme decidido).
- [ ] O jogador é reanimado por um aliado (revive do FIKA) durante o desmaio: o grito continua silenciado, o áudio normaliza e o personagem recebe a concussão do despertar.
- [ ] Jogador já concussionado por outro motivo (ex.: tiro na cabeça logo antes de acordar, BringBackConcussion ainda instalado) acorda: não pode haver erro nem efeito travado, e a concussão resultante dura **pelo menos** a duração configurada contada do despertar (nunca é encurtada por um efeito anterior mais curto).
- [ ] Duas fontes de dano em sequência no despertar (grace de 5 s após acordar): a concussão do despertar não pode cancelar nem reiniciar o grace, nem acordar o jogador de novo.
- [ ] **Pista sonora para aliados:** hoje o grito do caído real é ouvido pelos companheiros e ajuda a localizá-lo para o revive. Silenciando, essa pista some (perda aceita pelo usuário); o caído continua visível/localizável pelos demais meios do FIKA.
- [ ] O personagem cai, é reanimado e cai de novo: o silenciamento vale em cada queda, sem ficar preso ligado depois do revive (a fala de dor em outras situações volta ao normal).
- [ ] Jogador caído pelo FIKA que **não** é o jogador local (peer remoto) continua tocando a voz que o próprio peer decidir; este item só controla o personagem do jogador local.
- [ ] Transit (troca de mapa) ou fim de raid com desmaio ativo ou no atraso de 1 s: nada do desmaio (volume, grito suprimido, concussão pendente) atravessa para o mapa seguinte.
- [ ] Atraso de áudio grande somado à subida de 1 s chega perto do retorno gradual dos últimos 2 s do desmaio: não pode haver salto brusco de volume nem volume preso; o volume mínimo atingido é simplesmente menor do que o normal.
- [ ] Desligar a opção de concussão (ou mudar a duração) enquanto o jogador já está concussionado: o efeito em curso termina normalmente, sem ser cancelado nem prolongado.
- [ ] O jogador morre durante os 15 s de concussão do despertar: nenhum efeito pendente fica para a próxima raid e não há erro.
- [ ] O BringBackConcussion for removido antes do item de concussão nativa ser entregue: a concussão do despertar passa a tocar o zunido nativo do jogo (o outro mod hoje o bloqueia), com duração mínima do próprio jogo; isso é esperado e a duração do zunido só passa a ser controlada no item de concussão nativa.
- [ ] Bots que desmaiam e acordam (o ICM também desmaia bots): este item não altera áudio, grito, visão nem concussão deles. O comportamento de bots que acordam (reação lenta, mira péssima que melhora aos poucos) é tratado em item próprio (decisão do usuário).
- [ ] O jogador é atingido por mais tiros durante o embaçado que antecede o escurecimento: a imunidade do desmaio já está ativa e nenhum desses tiros pode matá-lo ou reiniciar o desmaio.
- [ ] Desmaio curto (5 s) com a sequência de visão (embaçar, apagar, anteceder o despertar): se as etapas somadas excederem a duração, são encurtadas proporcionalmente, sem corte brusco e sem deixar a visão presa escura ou embaçada.
- [ ] Revive por aliado ou morte durante a sequência visual do desmaio: a visão se normaliza ou termina sem efeito travado; nada de embaçado vaza para a raid seguinte.
- [ ] Outras vozes do personagem fora do grito de agonia (respiração, falas de dor por membro quebrado) não fazem parte do silenciamento deste item; só garantir que o desmaio não as reativa por engano.

## Decisões do usuário (2026-11-08)

- **Duração da concussão ao acordar:** 15 s por padrão, **ajustável no F12**, faixa de **1 a 60 s**. A força/grau fino fica com o item de concussão nativa; aqui vale a concussão padrão do jogo.
- **Opções no F12:** chaves novas, ligadas por padrão — concussão ao acordar, duração da concussão ao acordar, silenciamento do grito e as duas durações da sequência de visão.
- **Faixa do atraso de áudio:** 0 a 5 s (padrão 1 s).
- **Concussão ao acordar por revive de aliado:** **aplicar** (vale para qualquer despertar do estado caído/desmaiado do jogador local, não só o desmaio do ICM).
- **Pista sonora do caído:** o usuário **aceita** perdê-la; o grito do caído real é silenciado mesmo sendo uma pista para os aliados.
- **Concussão garantida:** o usuário não quer depender de hipótese; o despertar sempre concussiona (aplicar, confirmar e repetir se preciso).
- **Visão:** embaçada e confusa **antes** de apagar ao desmaiar, e o jogador **acorda já embaçado** (sem visão limpa antes do embaçado).
- **Durações da sequência de visão:** embaçado de 0,5 s antes de apagar ao desmaiar e embaçado já ativo 1 s antes de a tela terminar de clarear ao acordar; ambas **ajustáveis no F12** (padrões 0,5 s e 1 s).
- **Despertar forçado por desligar o desmaio no F12:** acorda normal.
- **Bots que acordam:** fora deste item; tratados em item próprio.

- **Decisões de 2026-11-12 (usuário):** (1) desmaiado ou caído **não fala nada**, jogador e bots — qualquer fala, não só o grito de dor do FIKA (o jogo base também: dor de perna/braço). Morto continua gritando. (2) Ao acordar o embaçado **é a concussão visual própria do ICM** (a do shader), **sem zunido**; o som continua abafado/distorcido como na concussão normal. Não se usa o `FastBlur` do jogo nem véu preto. (3) Reanimado por aliado: mesma concussão do desmaio (15 s, mesma força); durante o desmaio do ICM o revive não concussiona na hora — a concussão vem no despertar do ICM. (4) Antes de apagar ao desmaiar: **1 s** (ajustável no F12, 0 a 2 s) com a mesma concussão visual do ICM, sem zunido, enquanto o personagem cai (decisão de 2026-11-12: era 0,5 s no texto original); depois a tela escurece pelo FIKA com a concussão ainda por baixo.

## Pontos em aberto (perguntar antes da spec técnica)

- Nenhum ponto funcional em aberto. Os detalhes de implementação (como controlar a transição visual do FIKA, como confirmar o efeito, onde interceptar o grito) ficam para a spec técnica.

## Fora de escopo

- [ ] Tradução "Foi de Vasco" do texto de bleeding (já alterada manualmente no `po.json` do servidor FIKA; não envolve o código do ICM).
- [ ] Zunido, andar bêbado e corte de sprint da concussão — item de concussão nativa.
- [ ] Comportamento de bots que acordam do desmaio (reação lenta e mira péssima gradual) — item próprio.
- [ ] Medidor de choque e punição por tiros — item próprio.
- [ ] Concussão por explosão de granada próxima — item próprio.
- [ ] Sons de impacto na cabeça, de morte e de interface da morte — item próprio.
- [ ] Remoção do BringBackConcussion do pacote de mods (decisão do usuário, feita quando o item de concussão nativa for entregue).

## Referências

- Plano geral e decisões: memória `project_icm_efeitos_colaterais_combate` (2026-11-08).
- Docs de configuração atuais do desmaio: `PROPRIEDADES.md` (seções 2, 3 e 11).
- Item 026 (`026-sync-desmaio-invasao-raid`) — mesma área (estado de desmaio), para checar interação.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-08 | Item criado via `/add-backlog-item` |
| 2026-11-08 | Spec funcional criada via `/create-spec` |
| 2026-11-08 | Ajuste do usuário: o grito do "caído" real do FIKA também deve ser silenciado (não só o do desmaio ICM) |
| 2026-11-08 | Decisões do usuário: concussão ao acordar 15 s; opções no F12 (concussão e grito); faixa do atraso 0–5 s |
| 2026-11-08 | Fechado: concussão também no revive; perda da pista sonora aceita; duração da concussão (15 s) ajustável no F12 |
| 2026-11-08 | Revisão `/review-spec` — 11 gaps + 8 corner cases (6 novos, 2 reescritos) corrigidos; 4 trechos marcados com `<!-- review: -->` |
| 2026-11-08 | Decisões do usuário pós-review: concussão garantida, transição de visão (embaçar antes de apagar e acordar embaçado), F12 forçado acorda normal, bots em item próprio, faixa 1–60 s |
| 2026-11-08 | Fechado: durações da sequência de visão 0,5 s (ao desmaiar) e 1 s (ao acordar), ajustáveis no F12; sem pontos funcionais em aberto |
