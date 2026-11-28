# 024 — raiders-fora-limite-despawn

**Mod:** TRL-DynamicSpawn
**Status:** Backlog
**Criado:** 2026-11-08

## Visão geral

Os Raiders nativos da Labs (as 16 ondas do jogo original, incluindo as das garagens abertas pelas alavancas de extração) não estão nascendo. A causa provável, ainda sem log de raid para confirmar, é que essas ondas respeitam o teto de bots do mapa, e o mod mantém esse teto cheio de PMCs; a onda de Raiders fica esperando uma vaga que não aparece. Este item trata o Raider, e todos os demais bots especiais (bosses, guardas, Rogues, Bloodhounds, cultistas e afins), como bots especiais de fato: eles não são Scav comum nem PMC, então não devem ficar presos ao limite configurado de bots, e também não devem ser removidos de perto do jogador pelo sistema de despawn/teleporte do mod. O caso do Raider é o que foi observado quebrado; os outros especiais seguem a mesma regra.

## Comportamento atual

- Cada onda nativa de Raider é marcada pelo jogo para respeitar o teto de bots. Na hora de nascer, o jogo confere se cabem o líder e seus escoltas (de 2 a 4 bots). Se não couberem, a onda entra numa fila de espera do jogo e tenta de novo a cada poucos segundos.
- O mod define o teto como o limite do mapa configurado no F12 mais os bots especiais já vivos, e enche esse limite com ondas de PMC. O teto só sobe depois que o Raider já existe, então com o mapa cheio a onda de Raider nunca encontra vaga.
- Na Labs, 2 ondas nativas de Raider são só por tempo (aos 5 e aos 15 minutos, 60% de chance cada) e 14 têm gatilho de alavanca/extração; 6 dessas 14 também têm um tempo (entre 7,5 e 20 minutos) e disparam no que vier primeiro. As das garagens têm chance própria de 35% e 45%. A chance de cada onda é sorteada uma vez, no início da raid. Nenhum dos bloqueadores de Scav e PMC do mod atinge o Raider (conferido por leitura de código: nenhum filtra por nome, por lado nem pelo tipo de Raider).
- Os bots especiais vivos (boss, guarda, Rogue, Raider etc.) já entram na conta do teto dos PMCs. Essa parte funciona e deve ser mantida.
- O sistema de despawn do mod (que na prática teleporta bots distantes e fora de vista para perto do jogador) já exclui a maior parte dos bots especiais, mas trata o Raider (e outros tipos conferidos por número solto no código) como bot comum e pode movê-lo, em mapas onde o despawn está ligado. Na Labs o despawn está desligado na configuração atual.
- Teleporte de grupo, conferido em 2026-11-09: o mod leva o grupo inteiro junto para **um único ponto de spawn** (um membro no ponto, os outros a poucos metros dele), e o cooldown de 30 s vale para o grupo todo. Mas a decisão de **quem pode ser teleportado** olha só um bot do grupo (o representante): distância à bolha e linha de visão do jogador são conferidas só para ele, e na hora de teleportar não há nova conferência por membro. Um grupo pode, por isso, ser teleportado com outro membro perto de um jogador ou à vista dele.
- Não foi conferido onda a onda quais ondas nativas de outros especiais (bosses, Rogues, Bloodhounds, cultistas) já são isentas do teto no jogo original e quais não são; isso entra na spec técnica.
- Os snipers vanilla não vêm das ondas de boss: vêm das ondas regulares do mapa (conferido na base de dados do SPT: Customs 5, Streets 4, Shoreline 2, Lighthouse 1, Ground Zero 1, Woods 1; Labs, Factory, Interchange e Reserve não têm). Todas disparam no início da raid, e essas ondas respeitam o teto de bots e o limite de bots por zona. Como nascem antes de o mod encher o mapa, hoje raramente são barradas pelo teto; o mod já bloqueia as zonas de sniper sorteadas como sem sniper e evita sniper duplicado na mesma zona.

## Comportamento desejado

- Toda onda nativa de Raider do mapa passa a ser isenta do teto de bots: ela nasce no momento em que o jogo a dispara (por tempo ou por alavanca), sem esperar vaga, mesmo com o mapa cheio de PMCs.
- O mesmo vale para toda onda nativa de qualquer outro bot especial (boss com seus guardas, Rogue, Bloodhound etc.): nasce sem esperar vaga, independentemente do teto configurado.
- Cultista é a exceção da isenção do teto (decisão do usuário em 2026-11-09): o próprio jogo já abre espaço para ele expulsando bots comuns do mapa, então ele continua com o fluxo do jogo. A exclusão do despawn/teleporte vale para o cultista como para os demais especiais.
- Os snipers vanilla entram na mesma regra: a onda de sniper também fica isenta do teto de bots. As regras atuais do mod continuam valendo por cima: zona de sniper sorteada como bloqueada continua bloqueada, e não nasce sniper duplicado na mesma zona.
- Depois que o bot especial nasce, ele continua contando como especial. O teto dos PMCs sobe sozinho, como já acontece com bosses, e o teto do jogo é recalculado no quadro seguinte ao nascimento (não só no próximo ciclo do mod).
- A chance de cada onda, os gatilhos, o tempo e as zonas nativas não mudam. Só deixa de existir a espera por vaga.
- A opção do mod que desliga os Raiders nativos continua valendo e tem prioridade: onda desligada continua sem nascer.
- **O teleporte de grupo avalia o grupo inteiro:** o grupo só é elegível se **todos** os membros vivos estão além da bolha de spawn e fora da linha de visão de todo jogador. Um único membro perto ou à vista segura o grupo todo. A elegibilidade é conferida de novo na hora de teleportar, porque as posições mudam entre o enfileiramento e a vez do grupo.
- O grupo é teleportado junto para o mesmo ponto de spawn: um membro exatamente no ponto e os demais a no máximo 2,5 m dele, todos sobre área caminhável. Seguidor nunca fica separado do grupo nem fora do mapa caminhável.
- Nenhum bot especial (Raider incluído) é teleportado nem removido pelo sistema de despawn/teleporte do mod, em nenhum mapa e com nenhuma combinação de configuração, incluindo quando faz parte de um grupo. Só Scavs comuns e PMCs comuns continuam elegíveis.
- O comportamento vale só no host ou em partida solo. O convidado FIKA não roda a lógica de spawn do mod.
- Há log de diagnóstico (sob a opção de logs de debug) para confirmar a causa em raid real: cada onda de bot especial encontrada (nome, zona, gatilho), a isenção aplicada e o nascimento efetivo.
- Os Raiders criados pelo próprio mod (grupo aleatório de Raiders do painel) mantêm o fluxo atual e não fazem parte da mudança.

## Critérios de aceite

- [ ] Na Labs, com o mapa no teto de bots (contagem de bots vivos igual ao teto configurado), disparar uma onda nativa de Raider (por tempo ou por alavanca) faz o grupo nascer sem esperar vaga; o log mostra a onda com a isenção aplicada e os bots Raider vivos depois.
- [ ] A isenção é aplicada a todas as ondas nativas de Raider do mapa carregado (na Labs, as 16), e também em outros mapas que tenham ondas nativas de Raider (ex.: Reserve).
- [ ] A isenção também é aplicada às ondas nativas dos demais bots especiais (boss e guardas, Rogue, Bloodhound etc.) do mapa carregado, menos cultista (que segue o fluxo do jogo); o log de cada disparo de onda mostra o valor da flag antes e depois, o que separa as que já vinham isentas das que o mod isentou.
- [ ] A isenção também vale para as ondas de sniper vanilla dos mapas que as têm (ex.: Customs, Streets); o log registra cada onda de sniper isenta ou barrada pelas regras de zona do mod.
- [ ] Depois que um bot especial nasce, o teto de bots dos PMCs aumenta pelo número de especiais vivos no quadro seguinte (o log "teto recalculado" mostra bots especiais ≥ número de Raiders vivos), e volta a cair quando eles morrem, no próximo ciclo do mod.
- [ ] Depois que Raiders ou bosses nascem e morrem, o mod não dispara ondas de PMC em laço por causa da variação do teto: o número de PMCs e Scavs vivos continua limitado ao teto configurado do mapa.
- [ ] Com o sistema de despawn ligado, nenhum bot especial (Raider, Bloodhound, Rogue, boss, guarda, cultista, sniper etc.) fora de vista e além da bolha de spawn entra na fila de teleporte nem é movido; o log de debug da varredura não o lista. O mesmo vale para um grupo desses bots (nenhum membro é teleportado), e um Scav ou PMC comum nas mesmas condições continua elegível.
- [ ] Grupo com um membro à vista ou dentro da bolha de um jogador não é teleportado, mesmo que o bot que seria o representante esteja longe e fora de vista; o grupo inteiro só é teleportado quando todos os membros vivos passam nas duas regras.
- [ ] Ao teleportar um grupo, o log mostra um único ponto de destino e o tamanho do grupo; depois do teleporte, nenhum membro está a mais de 2,5 m do ponto do grupo e todos ficam sobre área caminhável.
- [ ] Com a opção de desligar Raiders nativos ativa, nenhuma onda de Raider nasce (comportamento atual preservado).
- [ ] Todos os bloqueios e limites próprios do mod continuam valendo, porque a isenção remove só a espera pelo teto geral de bots: opção de desligar Rogues nativos, bloqueio de cultista em raid diurna, filtro de zona e limite de Rogues do Lighthouse, e a chance configurada no painel. Uma onda barrada por qualquer um deles continua barrada.
- [ ] O log de debug registra, por onda nativa de bot especial: nome, zona, gatilho e se a isenção foi aplicada; e registra o nascimento efetivo (quantidade e zona).
- [ ] Os Raiders gerados pelo próprio mod (grupo aleatório do painel) continuam nascendo exatamente como hoje, sem isenção nova.
- [ ] **Fika/multiplayer:** a isenção e a exclusão do teleporte só se aplicam no host/headless; no convidado o comportamento é o do jogo, sem mudança. Com um convidado presente, a lista de jogadores do FIKA mostra o mesmo número de Raiders vivos no host e no convidado, sem duplicação.
- [ ] **Estado entre raids:** nada persiste de uma raid para a outra: a isenção é reaplicada às ondas de cada raid ao carregá-las, e nenhum estado novo é guardado em memória estática. Raid1 → sair → raid2 na Labs tem o mesmo comportamento nas duas (o log da raid2 mostra a isenção aplicada de novo), inclusive quando a raid1 terminou por extração, morte, MIA ou alt-F4.

## Corner cases

- [ ] Onda de Raider disparada com o mapa já acima do teto (por exemplo, vários bosses vivos): nasce mesmo assim; o teto dos PMCs sobe, e nenhum PMC vivo é removido por causa disso.
- [ ] Muitos Raiders vivos ao mesmo tempo (várias alavancas acionadas): com 16 ondas de 2 a 4 bots o total pode ficar alto. A spec não impõe um novo limite (isso é decisão de produto); o número de bots especiais vivos já aparece no log de teto existente, e esse número é o que o usuário usa para avaliar o impacto no desempenho.
- [ ] Onda de Raider cuja chance foi sorteada como "não nasce" no início da raid: continua não nascendo; a isenção do teto não altera o sorteio.
- [ ] Onda de Raider que dispara antes de o mod terminar de se inicializar na raid (a injeção do componente leva alguns segundos): a isenção precisa estar valendo ou ser aplicada a tempo; não pode ser perdida em silêncio.
- [ ] Ondas que disparam no instante zero da raid (sem tempo e sem gatilho): também recebem a isenção, ou o log registra explicitamente que já nasceram antes dela.
- [ ] Raider que se afasta muito do jogador e fica fora de vista por muito tempo com o despawn ligado: permanece onde está, sem ser teleportado, mesmo que o bot comum ao lado seja.
- [ ] Interação com mods de IA (SAIN, ORBIT) que já configuram o Raider: o item não altera o comportamento de IA do Raider, só o limite de nascimento e a exclusão do teleporte.
- [ ] Boss que nasce junto com os guardas dele, sem vaga no teto: o grupo inteiro (boss e guardas) nasce, sem nascer só o boss ou só os guardas.
- [ ] Membro do grupo morre entre o enfileiramento e a vez do grupo: o grupo é reavaliado só com os membros vivos; se sobrou um só, ele é tratado como bot individual.
- [ ] Grupo cujo ponto de destino não tem área caminhável suficiente para todos: o seguidor sem lugar usa o ponto exato do grupo em vez de uma posição fora do mapa; nunca é deixado para trás no local antigo.
- [ ] Grupo misto no despawn: se qualquer membro do grupo for bot especial, o grupo inteiro fica fora do teleporte, mesmo que o bot que seria o representante da fila seja comum.
- [ ] Sniper vanilla que nasce pelo spawner contínuo do jogo (fora das ondas regulares): também não pode ficar preso ao teto, desde que as regras de zona de sniper do mod o permitam. <!-- review: a spec técnica precisa confirmar qual mecanismo cobre esse caso; há indício de que ele passa pela mesma checagem de teto das ondas regulares, mas isso não foi provado. -->
- [ ] Ciclo de reposição de PMCs do mod (aquecimento que reenche o mapa): com a isenção, o teto sobe quando o especial nasce; o mod não pode entrar em laço de disparar ondas de PMC só porque o teto subiu e depois desceu (pendência P-6.2 da memória do mod, tolerância de teto no aquecimento).
- [ ] Sniper vanilla: com o mapa no teto de bots, a onda de sniper do início da raid nasce sem esperar vaga; uma zona de sniper sorteada como bloqueada continua sem sniper, e uma zona que já tem sniper vivo não recebe outro.
- [ ] Sniper vanilla e o limite de bots por zona: a isenção não pode gerar dois snipers na mesma posição; a checagem de duplicação do mod continua valendo.
- [ ] Partida sem FIKA ou em modo solo: comportamento idêntico ao do host, sem erro.

## Fora de escopo

- [ ] Alterar a chance, o tempo, as zonas ou os gatilhos das ondas nativas de Raider.
- [ ] Mudar o comportamento dos Raiders nas zonas fechadas das garagens (`BotZoneGate1`/`BotZoneGate2`) para PMCs comuns — isso é do item 020.
- [ ] Os outros defeitos de teleporte listados no item 023 (limpezas de mente que não surtem efeito, atualização de ponto de origem do bot teleportado etc.): continuam no 023. Este item resolve só a elegibilidade do grupo inteiro e a classificação de especiais.
- [ ] Reescrever o filtro de bots especiais do despawn para usar os tipos do jogo no lugar dos números soltos — isso é o defeito 2 do item 023. Este item só muda a classificação dos tipos que hoje escapam do filtro (Raider e demais especiais), seja qual for a forma de escrevê-la; o 023 e o 024 precisam ser combinados para não editar a mesma linha duas vezes.
- [ ] Alterar o tempo de espera do jogo na fila de ondas ou qualquer comportamento do FIKA (`mods/FIKA/`).
- [ ] Mudar o fluxo dos Raiders (ou de qualquer bot) criados pelo próprio mod, como o grupo aleatório de Raiders do painel: seguem como hoje (decisão do usuário em 2026-11-08).
- [ ] Impor um limite novo ao total de bots especiais vivos.

## Referências

- Investigação de 2026-11-08 (comparação com o botplacementsystem 2.0.19 e leitura do jogo original e do SPT); as referências de código ao jogo ficam para a spec técnica.
- [020-pmc-preso-zona-raider-labs/](../020-pmc-preso-zona-raider-labs/) — mesmo mapa e mesma família de bots (PMC comum fora das zonas de Raider).
- [023-defeitos-reanalise-cortex/](../023-defeitos-reanalise-cortex/) — defeito 2 toca a mesma função do despawn.
- `mods/TRL-DynamicSpawn/memory/sessions.md` — sessão 2026-08-16 (Rogues/Raiders a 0% não podem vazar) e pendência P-6.2 (aquecimento que não converge).
- [017-config-adicional-sobrescreve-raider-nativo/](../017-config-adicional-sobrescreve-raider-nativo/) — decisão de deixar as ondas nativas de Raider fora da configuração do painel.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-08 | Item criado via `/add-backlog-item` |
| 2026-11-08 | Conferência dos snipers vanilla (base do SPT + jogo original): são ondas regulares, respeitam o teto, todas no início da raid; incluídos na isenção |
| 2026-11-08 | Revisão `/review-spec` — 5 gaps/contradições corrigidos (contagem de ondas da Labs, conflito com o item 023, critérios Fika e estado entre raids mais verificáveis, bloqueios próprios do mod preservados) + 5 corner cases adicionados; 1 trecho marcado com `<!-- review: -->` |
| 2026-11-09 | Aprovado pelo usuário: o teleporte de grupo passa a exigir elegibilidade de todos os membros (reconferida na hora de teleportar) e posicionar o grupo junto no mesmo ponto, ancorado no NavMesh |
| 2026-11-09 | Decisões do usuário após a review técnica 01: cultista fora da isenção do teto (o jogo já abre espaço para ele); teto do jogo recalculado no quadro seguinte ao nascimento de especial; verificar o laço do aquecimento no código e na raid |
| 2026-11-08 | Decisões do usuário: todos os bots especiais seguem a mesma regra (isenção do teto + fora do despawn/teleporte); Raiders gerados pelo mod ficam como estão |
| 2026-11-09 | Medida de proximidade do grupo no teleporte ajustada de 1,5 m para 2,5 m (review técnica 02, PA-02-01): o desvio de 1,5 m somado ao ajuste de NavMesh de 1 m dá no máximo 2,5 m |
