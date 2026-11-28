# 003 — Recarga por arrastar/R trava arma do convidado no FIKA

**Mod:** UIFixes
**Status:** Backlog
**Criado:** 2026-10-23

## Visão geral

Em raid coop via FIKA, quando um jogador **convidado** (não o dono/host da sessão) recarrega a arma que está segurando — seja arrastando um carregador sobre ela, seja apertando "R" com o colete/mochila genuinamente sem nenhuma vaga livre (o carregador ejetado só cabe na vaga exata que o carregador novo está deixando) — a ação é despachada hoje como uma troca de posição entre dois itens do inventário, em vez de como uma recarga de arma propriamente dita. No lado do host, essa troca nunca é concluída, o convidado nunca recebe confirmação, e a arma dele trava (para de disparar) pelo resto da raid. O host nunca é afetado, porque a ação dele roda localmente antes de qualquer coisa ser enviada pela rede.

## Comportamento atual

- Um jogador **convidado** arrasta um carregador compatível sobre a própria arma, já com um carregador no lugar: a troca acontece como uma operação de inventário comum (a mesma categoria de ação usada para mover qualquer item entre dois lugares do inventário).
- Um jogador **convidado** aperta "R" para recarregar com o colete/mochila 100% sem espaço livre, no cenário em que o carregador ejetado só cabe de volta exatamente na vaga que o carregador novo está deixando: a troca acontece pelo mesmo tipo de operação de inventário.
- Em ambos os casos, confirmado por log real de raid: a operação enviada pelo convidado nunca recebe confirmação do host. A arma do convidado trava — para de disparar — e esse estado não se desfaz sozinho pelo resto da raid.
- O host (dono da sessão) nunca apresenta esse problema fazendo a mesma ação, porque a ação dele acontece localmente, sem depender de confirmação de rede.
- Reproduzido e confirmado com logs reais de uma sessão de raid coop (2026-10-21 a 2026-10-23): a primeira tentativa do convidado já trava a arma; tentativas repetidas durante o travamento não destravam — ao contrário, geram mais operações pendentes em cima da que já está presa.
- Um comentário existente no código (ligado ao item `001` deste mesmo backlog) afirma hoje que esse tipo de troca "já funciona com sucesso" em coop via FIKA — essa afirmação está desatualizada frente à evidência de log coletada agora: o que havia sido observado antes era apenas o lado do próprio convidado aplicando a mudança otimisticamente na própria tela, nunca uma confirmação de que o host também concluiu a mesma operação.

## Comportamento desejado

- **Decisão de design (atualizada em 2026-10-23, revisada em 2026-10-24):** a correção deste item nasceu como um fallback **seguro por padrão** (ConfigEntry ligada): o convidado nunca tentava a troca que travava, caindo num fallback já existente no mod (derrubar o carregador antigo). **Atualização de 2026-10-24:** a sessão dedicada ao FIKA corrigiu a causa raiz na origem (item `030` do backlog do FIKA — o host força a conclusão da operação após alguns segundos sem resposta de animação), e o usuário confirmou em teste real que, com a ConfigEntry **desligada** e esse fix do FIKA, o swap de verdade funciona (arrastar/"R" fazem a recarga e trocam os carregadores no mesmo espaço, sem travar). Por isso a ConfigEntry passou a nascer **desligada por padrão** — o fallback seguro só entra em ação se o jogador ligar a opção manualmente (ex.: ao usar um fork do FIKA sem esse fix).
- Com a ConfigEntry **desligada** (padrão atual): recarregar a arma nas mãos funciona normalmente pro convidado — reload de verdade, trocando os carregadores no mesmo espaço do inventário, sem travar a arma (depende do fork do FIKA já ter a correção da causa raiz).
- Com a ConfigEntry **ligada** (opt-in, pra quem não tiver a correção do FIKA): recarregar a arma nas mãos — por arrastar o carregador ou por "R" com o colete/mochila genuinamente sem espaço — nunca trava a arma de um jogador **convidado** em coop via FIKA, mas sem fazer o swap de verdade. O resultado visível difere por tipo de ação (ver critérios de aceite): "R" derruba o carregador antigo no chão; arrastar simplesmente rejeita a ação (o carregador arrastado não entra na arma, fica onde estava).
- O comportamento do host fazendo a mesma ação, e o comportamento em partida solo (sem FIKA), **nunca mudam** — a ConfigEntry só tem efeito quando quem está jogando é, de fato, um convidado numa sessão FIKA (incluindo sessões via Headless, onde todo jogador humano conta como convidado).
- Recarregar uma arma que **não** está nas mãos do jogador (guardada num slot do colete/mochila, largada no chão, dentro de outro container) continua sendo tratado como uma troca de inventário comum — esse comportamento está correto hoje e não deve ser alterado por este item.

## Critérios de aceite

- [x] **Confirmado pelo usuário em 2026-10-24:** com a ConfigEntry **desligada** (padrão atual) e o fork do FIKA com o fix do item 030, um jogador convidado arrasta um carregador sobre a própria arma já carregada (slot ocupado) — faz o swap de verdade (reload + troca no mesmo espaço), sem travar a arma.
- [ ] Com a ConfigEntry **ligada** (opt-in, sem o fix do FIKA): um jogador convidado, em raid coop via FIKA, arrasta um carregador compatível sobre a própria arma já carregada (slot ocupado) 20 vezes seguidas, em momentos diferentes da raid — a arma nunca trava; a ação de arrastar é rejeitada (o carregador não entra na arma, fica onde estava) em todas as 20 tentativas.
- [ ] Com a ConfigEntry **ligada**: o mesmo jogador aperta "R" com o colete/mochila genuinamente sem espaço livre (carregador ejetado só cabe na vaga exata do carregador novo) 20 vezes seguidas — a arma nunca trava; o carregador antigo cai no chão em todas as 20 tentativas.
- [ ] Depois de cada uma dessas 40 tentativas (20 arrastando + 20 com "R"), a arma do convidado dispara normalmente (sem travamento de mãos).
- [ ] O mesmo teste de "R" com rig cheio repetido especificamente com um carregador de formato grande (ex.: tambor que ocupa várias células) também não trava a arma do convidado — cenário já confirmado como reproduzido antes (relato informal anterior, mesmo sintoma, mesmo convidado) — testar com a ConfigEntry desligada (padrão) e ligada.
- [ ] **Fika/multiplayer:** este item É especificamente sobre o comportamento do jogador convidado em coop via FIKA — não é opcional nem N/A. O comportamento do host fazendo a mesma ação (hoje correto) não pode regredir, independente do valor da ConfigEntry.
- [ ] **Estado entre raids:** sair de uma raid logo após uma recarga desse tipo (arrastar ou "R" com colete cheio) e entrar em outra raid não carrega nenhum estado preso (trava de mão, operação pendente) para a raid seguinte.

## Corner cases

- [ ] O host faz a mesma ação (arrastar carregador sobre a própria arma, ou "R" com colete cheio) — continua funcionando exatamente como hoje, sem nenhuma mudança perceptível.
- [ ] Partida solo, sem FIKA ativo — o comportamento atual (troca no mesmo slot ao recarregar com colete cheio, item `001` deste backlog) continua funcionando sem nenhuma mudança.
- [ ] Arrastar um carregador sobre uma arma que está fora das mãos do jogador (num slot do colete/mochila, largada no chão, dentro de um baú ou outro container) continua sendo tratado como troca de inventário comum, não como recarga de arma.
- [ ] O jogador convidado tenta recarregar de novo rapidamente enquanto uma tentativa anterior ainda está em andamento — a tentativa nova não pode se empilhar em cima da anterior nem piorar um eventual estado travado; o comportamento esperado é o mesmo que já existe hoje para tentativas repetidas de uma recarga normal.
- [ ] O convidado se desconecta/a raid termina com uma recarga desse tipo em andamento — não deve deixar nenhum estado pendurado que afete a próxima raid desse jogador.
- [ ] Interação com o item `004` do backlog do FIKA (mão travada ao arrastar carregador logo após curar um aliado) — cenário relacionado mas distinto (gatilho é uma cura recente, não o fato de ser convidado); a correção deste item não deve piorar nem depender da resolução daquele.
- [ ] O comportamento corrigido não pode depender de qual versão/fork do FIKA está carregado no momento — já que a causa raiz está do lado do UIFixes (tratar a ação como troca de inventário em vez de recarga de arma), a correção deve funcionar de forma consistente independente de qual fork do FIKA (`modded/`, `modded-V2`, `modded-V4` etc.) estiver em uso, sem exigir nenhuma mudança correspondente do lado do FIKA.
- [ ] Disparo às cegas ("hip-fire"/blindfire) no momento de recarregar — a restrição que já existe hoje nesse estado (recarga não processada normalmente) continua valendo; este item não deve alterar esse comportamento.
- [ ] **Confirmado pelo usuário (2026-10-23):** o relato anterior e informal de carregador de tambor (2x2) travando a mão ao recarregar com o rig cheio também aconteceu com um jogador **convidado** — mesmo sintoma, mesmo trecho de código ("mesmo slot" em `ReloadInPlacePatches.cs`). É, com alta probabilidade, o mesmo bug deste item — a correção aqui deve resolver os dois casos. Vira critério de aceite adicional abaixo em vez de corner case em aberto.
- [ ] Carregadores de tamanho/formato maior que uma vaga padrão (ex.: tambores que ocupam múltiplas células) passando pelo mesmo caminho "mesmo slot" — a correção deste item não pode se comportar de forma diferente dependendo do tamanho/formato do carregador envolvido.

## Fora de escopo

- [x] Qualquer mudança em `mods/FIKA/` — a investigação pode ler código de lá como contexto (já documentado na causa raiz), mas a correção deste item é inteiramente do lado do UIFixes.
- [x] Instalação automática do build no jogo — este item só produz um build local; instalar no jogo exige confirmação explícita do usuário.
- [ ] A definir (demais itens)

## Referências

- Relato original com logs reais: raid `FCGA3I`, jogador convidado "Sivan", 2026-10-21 a 2026-10-23.
- [001-reload-swap-sem-espaco/](../001-reload-swap-sem-espaco/) — item que introduziu o caminho de troca-no-mesmo-slot para "R" com colete cheio; o comentário desatualizado mencionado na causa raiz vive no código entregue por esse item.
- `mods/FIKA/backlog/004-colisao-cura-swap-magazine/` (não deste mod) — cenário relacionado de mão travada ao trocar carregador em arma, gatilho diferente (cura recente, não "ser convidado").
- `mods/FIKA/backlog/023-item-travado-permanente-corpo-compartilhado/` (não deste mod) — trava nativa do FIKA que motivou o estreitamento recente de um dos patches citados na causa raiz deste item (Sessão 10 da memória deste mod).

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Item criado via `/add-backlog-item`, a partir de relatório técnico do usuário com causa raiz já investigada e logs reais de raid coop via FIKA |
| 2026-10-23 | Revisão `/review-spec` — 3 corner cases adicionados (independência de fork do FIKA, blindfire preservado, carregadores de formato grande no mesmo caminho) + 1 trecho marcado `<!-- review: --> ` (possível mesma causa raiz de um relato anterior informal sobre carregador de tambor travando a mão — precisa confirmação do usuário) |
| 2026-10-23 | Usuário confirmou que o relato do carregador de tambor também envolvia um convidado — mesmo bug com alta probabilidade; promovido de corner case em aberto para critério de aceite formal |
| 2026-10-23 | Decisão de design atualizada após troca com a sessão dedicada ao FIKA (que encontrou e corrigiu uma causa raiz mais profunda no fork de teste, `modded-V4-teste-sync` 2.10.4, item `030` do backlog do FIKA): a restrição deste item vira uma `ConfigEntry` no F12, ligada por padrão, desligável pra testar a correção do lado do FIKA sem recompilar o UIFixes. Critérios de aceite reescritos pra refletir o comportamento real de cada ação (arrastar rejeita, "R" derruba no chão) e a opção de desligar |
| 2026-10-24 | Usuário confirmou em teste real: com a ConfigEntry desligada e o fix do item 030 do FIKA, arrastar o carregador faz o swap de verdade (reload + troca no mesmo espaço), sem travar. Padrão trocado de ligada pra desligada; critérios de aceite atualizados pra refletir o novo padrão e a confirmação |
