# 031 — grupo-fechado-faccao-mista

**Mod:** TRL-DynamicSpawn
**Status:** Backlog
**Criado:** 2026-11-10

## Visão geral

Todo grupo criado pelo mod passa a nascer **fechado**: só fazem parte dele os membros listados para aquele grupo, e nenhum bot que nascer depois entra nele nem o grupo absorve bots de outros grupos. Os grupos de PMC passam a ser **mistos por padrão**: cada grupo pode ter BEAR e USEC, distribuídos a partir do equilíbrio de facções que o mod já calcula para o mapa. Uma chave global no painel ("grupo sempre da mesma facção", desligada por padrão) volta ao comportamento de grupos de uma facção só. Decisões do usuário em 2026-11-09 e 2026-11-10; origem: notas deste item ([031-grupo-fechado-faccao-mista-00-notas.md](031-grupo-fechado-faccao-mista-00-notas.md)).

## Comportamento atual

- O mod não define inimigo nem aliado de propósito. Mas, pela regra do jogo, um bot que o mod faz nascer **sozinho** entra no grupo de bots do mesmo tipo que já esteja na mesma área do mapa, e um esquadrão novo entra num grupo existente da área que não esteja cheio. Um grupo criado por um bot sozinho nunca fica "cheio" e continua absorvendo quem nascer depois na área. Quem está no mesmo grupo é aliado. Efeito provável: PMCs da mesma facção que o mod faz nascer em momentos diferentes na mesma área viram um time só, sem passar pela chance de hostilidade do SPT. Confirmado pela leitura do código, não por log em raid.
- A hostilidade entre PMCs de grupos diferentes vem das configurações do SPT: BEAR × USEC sempre inimigos; mesma facção, 85% de chance de serem inimigos.
- Todo esquadrão de PMC é de uma facção só: o mod calcula quantos BEAR e quantos USEC faltam no mapa e cria grupos de BEAR e grupos de USEC separados.

## Comportamento desejado

### Grupo fechado

- Vale para **todos os grupos criados pelo mod**: PMC, Scav, Raider, Rogue, Bloodhound e chefe com guardas. Os grupos nativos do jogo (ondas nativas, bosses nativos, SPT) não mudam.
- O grupo aceita só os membros listados para ele no momento da criação. Membros listados que nascerem atrasados (dentro do prazo de formação do item 029) continuam entrando no próprio grupo.
- Nenhum bot de fora entra num grupo do mod: nem bots do mod de outro grupo, nem bots do jogo.
- **Bot que nasce sozinho também é um grupo fechado de um:** não entra no grupo de ninguém e ninguém entra no dele.
- Um bot do mod que nasce não pode ser absorvido por um grupo do jogo que já esteja na área.
- A relação entre grupos diferentes (inimigos ou não) continua decidida pelas configurações de hostilidade do SPT; o mod não força amizade nem inimizade.
- **Troca de líder quando o líder morre (decisão do usuário em 2026-11-10, opção b da review técnica):** primeiro vale a troca do próprio jogo. Se o jogo não promover ninguém em até 2 s (ele só promove seguidor do mesmo tipo do líder morto e só com mais de um seguidor), o mod nomeia o seguidor vivo mais próximo, de qualquer facção, verificando antes que não há chefe vivo e sem rebaixar ninguém. Vale para todos os grupos do mod e é uma exceção à regra do item 029 de não mexer na liderança fora do nascimento. Na unidade chefe + guardas (decisão do usuário em 2026-11-10): chefe morto → um guarda vira líder; se esse guarda morrer, outro guarda vira líder.
- Fechar o grupo não torna grupos do mesmo tipo inimigos por si só: Scavs de grupos diferentes continuam se tratando como hoje (o jogo não os faz inimigos), e o mesmo vale para Raiders, Rogues e Bloodhounds entre si. O que muda é que cada grupo segue o próprio líder e não absorve bots de outros.

### Facção mista nos grupos de PMC

- Com a chave global desligada (padrão), cada grupo de PMC do mod pode ter BEAR e USEC.
- **Distribuição a partir do equilíbrio do mapa:** o mod continua decidindo quantos BEAR e quantos USEC faltam no mapa como hoje; esses totais são distribuídos misturados entre os grupos da onda. O total de BEAR e de USEC que nasce numa onda é o mesmo que seria sem a mistura.
- **Sorteio livre (decisão do usuário em 2026-11-10):** cada membro de cada grupo é sorteado ao acaso entre os BEAR e USEC que ainda faltam distribuir na onda. Um grupo pode sair de uma facção só por acaso; não há mistura garantida.
- O tamanho de cada grupo continua sendo sorteado como hoje.
- **Ajustes do painel no grupo misto (decisão do usuário em 2026-11-10):** valem os ajustes da facção do **líder** do grupo (o primeiro membro sorteado): chance de formar grupo, tamanho máximo e zonas preferidas.
- Dentro de um grupo misto todos são aliados entre si. Para os outros grupos, cada membro continua sendo da sua facção (um USEC de um grupo misto é visto como USEC pelos demais).
- Cada membro mantém tudo da própria facção: equipamento, voz, plaqueta e dificuldade sorteada da onda.
- Com a chave global ligada, os grupos de PMC voltam a ser de uma facção só, como hoje. O grupo fechado continua valendo nos dois casos.
- Só PMC (BEAR/USEC) mistura. Scav, Raider, Rogue, Bloodhound e chefe com guardas não mudam de composição.

### Painel

- Chave global, fora dos perfis de desempenho e fora da configuração por mapa: "Grupos de PMC sempre da mesma facção" (pt) / "PMC groups always single-faction" (en), desligada por padrão, com a dica "desligado: cada grupo de PMC mistura BEAR e USEC".
- Vale a partir da raid seguinte (a configuração é lida uma vez por raid).

### Log

- Com o log de debug ligado: por grupo, a composição de facções (quantos BEAR e quantos USEC) e a confirmação de que o grupo foi fechado.
- Sempre: um aviso se um bot de fora for encontrado dentro de um grupo do mod (indicaria que o fechamento falhou ou outro mod o colocou lá). A conferência é feita quando o grupo termina de se formar (item 029); não há varredura contínua. No máximo um aviso por grupo.

## Critérios de aceite

- [ ] Com dois bots PMC da mesma facção nascidos sozinhos pelo mod na mesma área do mapa em momentos diferentes, o log de debug mostra dois grupos diferentes e eles não são aliados automaticamente (a relação segue a chance do SPT).
- [ ] Um esquadrão do mod que nasce numa área onde já existe outro grupo de PMC termina com exatamente os membros listados; nenhum membro do outro grupo aparece nele e vice-versa.
- [ ] Com a chave global desligada, numa raid com pelo menos 5 grupos de PMC de 2 ou mais membros, pelo menos um grupo tem BEAR e USEC (log de composição); o total de BEAR e USEC nascidos em cada onda é igual ao calculado pelo equilíbrio do mapa.
- [ ] Com a chave global ligada, todo grupo de PMC tem uma facção só.
- [ ] O aviso "bot de fora no grupo do mod" não aparece em raids normais.
- [ ] Scav, Raider, Rogue, Bloodhound e chefe com guardas do mod nascem fechados e com a composição de hoje.
- [ ] **Fika/multiplayer:** só o host (ou partida solo) cria e fecha os grupos; com convidado conectado, os grupos aparecem com os mesmos membros e o convidado não executa a lógica.
- [ ] **Estado entre raids:** nenhuma marcação de grupo fechado ou composição passa para a raid seguinte; raid1 → sair → raid2 começa sem grupos herdados, inclusive depois de morte, MIA ou alt-F4; trocar a chave no painel vale na raid seguinte.

## Corner cases

- [ ] Membro listado que nasce depois do prazo de formação (FIKA lento): entra no próprio grupo se ainda houver membro vivo dele; se o grupo inteiro já morreu, forma um grupo fechado de um. Nunca entra no grupo de outro.
- [ ] Líder do grupo misto morre e só sobram seguidores de outra facção: em até ~2 s o mod nomeia o seguidor vivo mais próximo como chefe; o grupo continua o mesmo e o detector de dois chefes não acusa nada.
- [ ] Líder morre e resta um único membro vivo: ele fica sozinho, sem precisar de chefe (o mod não nomeia).
- [ ] Onda com só 1 vaga de PMC: nasce um bot sozinho, de uma facção, fechado.
- [ ] Equilíbrio da onda com só BEAR faltando (ou só USEC): todos os grupos da onda saem de uma facção, mesmo com a chave desligada.
- [ ] Reposição do mínimo (item 026) e zona alternativa (item 030) criam grupos pelo mesmo caminho: também fechados e mistos.
- [ ] Teleporte (itens 024/027): o grupo inteiro continua indo junto; nada muda por ser misto.
- [ ] Item 020 (Labs, zonas exclusivas de Raider): continua barrando PMC das duas zonas, misto ou não.
- [ ] Outro mod que adiciona bots a um grupo (ex.: QuestingBots, se instalado no futuro): o aviso "bot de fora" aparece; o mod não remove o bot.
- [ ] Bot do jogo (não do mod) nascendo sozinho na área de um grupo do mod: forma o próprio grupo, como se o grupo do mod estivesse cheio.
- [ ] SAIN monta os esquadrões dele a partir dos grupos do jogo: com grupos fechados, os esquadrões do SAIN passam a ter só os membros listados (menores do que os "grupos acidentais" de hoje). Esperado, não é defeito.
- [ ] Zonas preferidas diferentes para BEAR e USEC no painel e grupo misto: o grupo usa as zonas da facção do líder.
- [ ] Líder sorteado de uma facção cujo tamanho máximo de grupo é 1 (ou chance de grupo 0) no painel: o grupo nasce com 1 membro, conforme os ajustes do líder.

## Fora de escopo

- [ ] Mudar as chances de hostilidade do SPT entre facções ou entre grupos.
- [ ] Fechar ou misturar grupos nativos do jogo ou do SPT.
- [ ] Misturar facções fora de PMC (Scav com PMC, Raider com Rogue, etc.).
- [ ] Mudar o tamanho dos grupos ou a distribuição de PMC/Scav por preset.

## Referências

- Notas: [031-grupo-fechado-faccao-mista-00-notas.md](031-grupo-fechado-faccao-mista-00-notas.md).
- [029-grupos-lider-chefe-guardas/](../029-grupos-lider-chefe-guardas/) — formação de grupo, liderança, chefe com guardas.
- [026-quantidade-minima-bots-vivos/](../026-quantidade-minima-bots-vivos/) e [030-nascer-fora-bolha-nunca-a-vista/](../030-nascer-fora-bolha-nunca-a-vista/) — outros caminhos que criam grupos.
- [020-pmc-preso-zona-raider-labs/](../020-pmc-preso-zona-raider-labs/) — zonas exclusivas de Raider na Labs.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Item criado como nota de backlog (pedido do usuário) |
| 2026-11-10 | Spec funcional criada via `/create-spec` com as decisões do usuário: distribuição pelo equilíbrio do mapa (1a), grupo fechado em todos os grupos do mod (2), bot sozinho também fechado (3), chave global fora dos perfis (4c) |
| 2026-11-10 | Revisão `/review-spec` — 4 gaps corrigidos (membro atrasado, Scav fechado continua amigo de Scav, momento do aviso "bot de fora", identidade do bot inalterada) + 2 corner cases (SAIN, zona por facção); 2 decisões marcadas com `<!-- review: -->` (A: forma de misturar; B: configuração por facção no grupo misto) |
| 2026-11-10 | Decisões do usuário aplicadas: A = sorteio livre (a1); B = ajustes da facção do líder (b1) |
| 2026-11-10 | Ajuste pós-review técnica 01 (PA-01-03 b): troca de líder nos grupos do mod quando o jogo não promove ninguém em 2 s |
| 2026-11-10 | Code review 01 (CR-01-01): troca de líder também na unidade chefe + guardas — chefe morto → um guarda vira líder; se esse guarda morrer, outro guarda vira líder |
