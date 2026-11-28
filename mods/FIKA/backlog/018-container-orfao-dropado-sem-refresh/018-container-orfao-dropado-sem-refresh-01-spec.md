# 018 — Container dropado/órfão não sincroniza entre host e convidado (item fantasma travado)

**Mod:** FIKA
**Status:** Backlog
**Criado:** 2026-09-26

## Visão geral

Quando um jogador descarta no chão um item-container que estava equipado (rig, mochila, colete) com outros itens dentro, esse container passa a pertencer a ninguém — não é mais parte do inventário ativo de nenhum jogador conectado, mas também não é um corpo nem um item de loot gerado pelo mapa. O mecanismo de reconciliação de operações de inventário já existente no mod (que resolve divergências de posição para o inventário pessoal de cada jogador) acaba se aplicando também a esse tipo de container órfão, mesmo sem ele pertencer a ninguém — e, diferente do caso de inventário pessoal, aqui não existe um "dono" cuja versão deva prevalecer. Cada jogador que interage com o container pode acabar com uma cópia diferente do que há dentro dele, e essas cópias nunca se reconciliam de volta entre si: a reconciliação corrige a operação pontual de quem a enviou, mas nunca avisa visualmente quem já tinha aquele container aberto que o conteúdo mudou. Investigação real (host dropou o próprio rig, o convidado coletou itens de dentro) confirmou que isso produz "itens fantasmas" — duas cópias diferentes do mesmo tipo de item, uma delas inexistente na realidade, cada uma "presa" na visão de um jogador diferente — travando permanentemente qualquer ação futura sobre aquele slot (o item nunca é encontrado, sai ou entra), e deixando o próprio container preso visualmente num estado de "precisa ser inspecionado" sem oferecer a ação necessária pra sair desse estado.

## Comportamento atual

- Um jogador descarta um item-container equipado (com itens dentro) no chão. Esse container passa a existir livre no mundo, sem dono ativo.
- Outro jogador (ou o próprio jogador que descartou, ao tentar mexer nele de novo) abre esse container e move/retira itens de dentro. Essas operações são replicadas e reconciliadas pontualmente pelo mecanismo já existente no mod — mas sem levar em conta que este é um container sem dono, compartilhado por qualquer um que possa acessá-lo.
- Cada jogador que já tinha esse container "conhecido" (por exemplo, por tê-lo tido equipado antes de descartar) mantém sua própria cópia do que há dentro dele. Quando outro jogador mexe nesse container, a cópia de quem não fez a ação não é atualizada — só fica desatualizada, sem nenhum aviso.
- Quando o jogador com a cópia desatualizada tenta, mais tarde, fazer qualquer ação envolvendo um item que já mudou de lugar (ou que já foi retirado) dentro desse container, a ação falha, porque o que ele acha que existe ali não bate mais com a realidade — e o item citado na tentativa falha passa a ser tratado como se fosse diferente do item real que ocupa aquele espaço agora.
- O próprio container, na tela de quem tem a cópia desatualizada, fica visualmente preso num estado que normalmente pede uma ação de "examinar" pra ser resolvido — mas essa ação não está disponível nesse caso, deixando o container permanentemente inacessível pra esse jogador.

## Comportamento desejado

- Um container descartado no chão (com conteúdo) que deixa de pertencer a qualquer jogador conectado passa a ser tratado, pra fins de sincronização, como qualquer outro container de loot solto no mundo — não como inventário pessoal de alguém.
- Sempre que um container desse tipo é modificado por qualquer jogador, todos os outros jogadores que já tinham esse container "conhecido" (já abriram, já examinaram, ou já o tiveram equipado antes de descartar) recebem uma atualização real do conteúdo atual, não apenas uma correção silenciosa da operação pontual de quem mexeu.
- Nenhuma ação futura sobre um item dentro desse tipo de container falha por causa de uma cópia desatualizada do que existe ali — o jogador sempre vê e interage com o conteúdo real, mesmo que outro jogador tenha mexido nele antes.

## Critérios de aceite

- [ ] Um jogador descarta um rig/mochila/colete com itens dentro no chão. Outro jogador abre esse container e remove/reorganiza itens. O jogador que descartou, ao reabrir esse mesmo container depois, vê o conteúdo real e atualizado — não uma versão desatualizada, e não fica com o container preso num estado sem ação disponível.
- [ ] Nenhum item duplicado/fantasma aparece em nenhum dos dois jogadores depois de uma sequência de interações concorrentes com o mesmo container descartado.
- [ ] Uma ação (mover, remover, recarregar, etc.) usando um item que estava dentro de um container descartado nunca falha permanentemente por divergência de cópia — na pior hipótese, falha uma vez e se corrige na tentativa seguinte, já com informação atualizada.
- [ ] O comportamento de sincronização de inventário pessoal (equipamento ativo de cada jogador, não descartado) continua exatamente como está hoje — esta correção não pode alterar nada nesse caminho.
- [ ] **Fika/multiplayer:** o comportamento correto se aplica independente de quantos jogadores interagem com o mesmo container descartado, em qualquer ordem, e independente de qual jogador foi o dono original do item antes de descartá-lo.
- [ ] **Estado entre raids:** N/A — containers descartados e seu conteúdo existem só durante a raid em que foram descartados, sem persistência entre raids.

## Corner cases

- [ ] Dois jogadores abrem o mesmo container descartado ao mesmo tempo e mexem em itens diferentes dentro dele simultaneamente — nenhum dos dois perde a própria mudança, e ambos acabam vendo o resultado combinado.
- [ ] O jogador que descartou o container original nunca mais volta perto dele (vai embora, morre, extrai) — o container continua funcionando normalmente pra quem ainda estiver interagindo com ele.
- [ ] Um item dentro do container descartado é, ele mesmo, outro container (por exemplo, uma bolsa dentro da mochila descartada) — a sincronização precisa cobrir esse nível também, não só o container mais externo.
- [ ] Container descartado que nunca é reaberto por ninguém depois do descarte inicial — não deve gerar nenhum overhead nem tentativa de sincronização desnecessária.
- [ ] Distinção clara entre este caso (container que já foi equipamento de um jogador e foi descartado) e um item de container que nunca teve dono (gerado como loot do mapa desde o início da raid) — o comportamento esperado (tratar como loot solto comum) deve valer igualmente pros dois, já que depois do descarte não há mais diferença prática entre eles.

## Fora de escopo

- [ ] A definir

## Referências

- Investigação real desta sessão: log do host (`E:/Tarkov Red Line/BepInEx/LogOutput.log`) mostrando `MoveOperationDescriptorPatch` reconciliando operações num rig descartado (`item_equipment_rig_umka_m33`), com o próprio diagnóstico do patch confirmando "dono órfão/desconectado" — e `RaiseRefreshEvent` (mecanismo de atualização visual de container) com zero ocorrências no log inteiro.
- Log do convidado (kavera) mostrando a consequência concreta: `HandleInventoryPacket::Unable to process descriptor` com dois IDs de item diferentes (`...da6af` e `...da6ad`) do mesmo carregador, um deles fantasma — confirmando que as duas cópias (host e convidado) do mesmo container divergiram de verdade, não só a posição de um item, mas a própria existência de instâncias diferentes.
- Relato do usuário: rig ficou com grids "listrados" (estado visual de "precisa examinar") sem o botão de examinar disponível, e um carregador ficou permanentemente "travado como se alguém ainda estivesse mexendo nele" — mesmo sem ninguém interagindo, e mesmo fora do alcance do container.
- Relacionado, mas distinto, dos itens 016 (desync de inventário pessoal de quem invade a raid) e 017 (auto-cura indevida no reload) deste mesmo backlog — ambos assumem que o item em questão pertence ao inventário pessoal de um jogador específico; este item é especificamente sobre containers que deixaram de ter dono.
- Princípio já estabelecido nesta investigação: mecanismos de "confiar no jogador que mandou a operação" só fazem sentido quando existe um dono claro e único (inventário pessoal); loot solto no mundo (corpos, containers descartados, stash) precisa de sincronização própria baseada no conteúdo real, não em reconciliação pontual por operação.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Item criado via `/add-backlog-item`, a partir de investigação real de bug em raid (rig dropado do host, item fantasma no carregador do convidado kavera) — logs de ambos os lados analisados |
| 2026-09-26 | Revisão `/review-spec` — nenhum gap bloqueador; corner cases cobrem concorrência, container aninhado, ausência de reabertura, e a distinção (deliberadamente unificada) entre container ex-equipado vs. loot nativo do mapa |
