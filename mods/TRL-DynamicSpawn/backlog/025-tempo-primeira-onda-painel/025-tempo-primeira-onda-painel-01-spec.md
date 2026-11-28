# 025 — tempo-primeira-onda-painel

**Mod:** TRL-DynamicSpawn
**Status:** Backlog
**Criado:** 2026-11-09

## Visão geral

O slider "Espera inicial da primeira onda (segundos)" do painel web do mod (0 a 120 s) não controla nada no jogo. O painel sempre volta a mostrar 60 s depois de atualizar a página, mesmo quando mostrou "salvo/sincronizado", e pela leitura do código o jogo usa um valor fixo de 30 s que não vem do painel. Este item faz o valor definido no painel ser o que vale na raid, **por mapa e dentro do perfil de desempenho**: 0 s significa bots já no início da raid, 30 s significa 30 s, e o painel mostra depois de recarregar o mesmo valor que foi salvo. O padrão, quando nada foi salvo, passa a ser 30 s em todo lugar.

## Comportamento atual

- O painel tem um único slider de espera da primeira onda, na área de ajustes globais (0 a 120 s, de 10 em 10, mostrando 60 s ao abrir).
- Ao mexer no slider, o painel guarda o valor dentro da configuração do primeiro mapa da lista (Customs) do perfil de desempenho ativo, num campo que o servidor e o mod do cliente não conhecem. Esse campo é descartado quando a configuração é gravada e lida de novo. O aviso de sincronizado/salvo aparece mesmo assim.
- Ao abrir a página, o painel lê o valor de outro lugar (os tempos por mapa, usando o de Customs) e, como esse trecho está vazio no arquivo de configuração atual (também na cópia instalada no servidor de teste), mostra sempre 60 s.
- No jogo, o mod procura a espera nos tempos por mapa e, não achando nada, usa 30 s fixos. Pela leitura do código, o valor efetivo hoje é 30 s, e não 60 s nem o do painel. Isso ainda não foi confirmado em log de raid, pois o log disponível não tem nenhuma raid.
- Depois da espera inicial o mod entra numa fase de **reenchimento**, que é o que o código chama de "aquecimento": enquanto o mapa tem menos bots vivos do que o limite, o mod dispara uma nova onda a cada N segundos até encher o mapa; quando enche, entra no cooldown longo (o "tempo entre ondas" por mapa, ex.: 900 s na Labs). Hoje esse N é o mesmo número da espera inicial, e quando ele é 0 vira 30 s. Ou seja, o slider de espera inicial também controla, sem estar dito na tela, o ritmo com que o mapa é reenchido.
- Os valores padrão estão espalhados e divergentes: 60 s no modelo de configuração, 30 s no mod do cliente e no painel antigo, 60 s no painel atual.
- Durante a espera inicial o jogo deixa os bosses e snipers nativos nascerem; ao fim dela o mod bloqueia os Scavs e PMCs nativos e assume o controle.

## Comportamento desejado

- O valor da espera inicial é definido **por mapa**, guardado **dentro do perfil de desempenho** (cada perfil tem os seus valores por mapa, como já acontece com o tempo entre ondas). O slider passa a ficar na configuração de cada mapa no painel, junto do tempo entre ondas, e não mais como um slider global único.
- A faixa do valor é de 0 a 120 s, em passos de 10 no painel.
- Na raid, o mod usa o valor do mapa carregado, do perfil de desempenho em uso, e espera exatamente esse número de segundos antes de assumir o controle dos spawns e disparar a primeira onda. Streets pode ter um valor, Customs outro.
- A contagem da espera começa quando o mod fica ativo na partida (a linha de log de início da espera), que normalmente acontece poucos segundos depois do início da raid. Não é contada a partir do relógio do jogo.
- O "perfil de desempenho em uso" segue a mesma regra das outras configurações por mapa: a escolha feita no F12 do jogo tem precedência; sem ela vale o perfil ativo no servidor.
- Com 0 s, a primeira onda do mod dispara logo no início da raid, sem janela de espera extra.
- O painel salva o valor e, ao atualizar a página ou reiniciar o servidor, mostra o mesmo valor salvo para aquele mapa e perfil. O aviso de sincronizado só aparece quando o valor realmente foi gravado.
- Existe uma única origem do valor: o que o painel grava é exatamente o que o servidor guarda, o que o mod lê e o que o painel mostra de volta. Não pode haver outro valor fixo sobrepondo o configurado.
- O valor padrão (quando nada foi salvo para aquele mapa e perfil) é **30 s**, igual em todo lugar (servidor, mod do cliente e painel), e aparece como valor inicial do slider.
- Uma configuração já salva, sem esse valor, continua carregando sem erro e usa os 30 s até o usuário mudar o slider.
- A espera inicial deixa de controlar o ritmo de reenchimento. O ritmo de reenchimento passa a ser um valor próprio, fixo em 30 s (o que vale na prática hoje, e que não é exposto no painel neste item). Decisão confirmada pelo usuário em 2026-11-09: mudar a espera inicial para 120 s não deixa mais o reenchimento lento.
- O log do mod, ao iniciar a raid, registra o valor efetivo da espera, o mapa, o perfil e de onde veio (painel ou padrão), no formato que já existe ("Waiting Ns").
- Vale só no host ou em partida solo; o convidado FIKA não executa a lógica de spawn.

## Critérios de aceite

- [ ] Com o slider de um mapa em 30 s e a configuração salva, a linha de log de início da espera mostra "Waiting 30s" e a primeira onda do mod (linha "Triggering ... Warmup Wave (Attempt 1)") aparece de 30 s a 33 s depois dela, não 60 s.
- [ ] Com o slider em 0 s, o log mostra "Waiting 0s" e a primeira onda do mod aparece em no máximo 5 s depois dessa linha.
- [ ] Com o slider em 120 s, o log mostra "Waiting 120s" e nenhuma onda do mod é disparada antes de 120 s depois dessa linha.
- [ ] Dois mapas com valores diferentes (ex.: Streets 0 s e Customs 60 s): cada raid usa o valor do seu mapa, e o painel mostra cada valor no mapa certo depois de atualizar a página.
- [ ] Depois de mexer no slider, salvar e atualizar a página (e depois reiniciar o servidor), o slider mostra o valor salvo em vez de voltar a 60 s.
- [ ] O aviso de "sincronizado/salvo" do painel só aparece quando o valor mudou de fato no servidor; se a gravação falhar, o painel avisa o erro.
- [ ] Trocar o perfil de desempenho no painel mostra os valores desse perfil; o valor do perfil em uso é o aplicado na raid, e a escolha de perfil feita no F12 do jogo tem precedência sobre a do servidor, como nas outras configurações por mapa.
- [ ] "Copiar configuração de um mapa" e "Restaurar padrão" do painel levam a espera inicial junto: copiar leva o valor, restaurar volta o mapa para 30 s.
- [ ] Abrir o painel e salvar outra configuração sem mexer no slider não altera o valor da espera de nenhum mapa (inclusive valores que não são múltiplos de 10).
- [ ] Sem nada salvo, o log da raid indica a origem "padrão" e a espera de 30 s, igual ao valor mostrado no slider.
- [ ] Mudar a espera inicial (0, 30 ou 120 s) não altera o ritmo com que o mapa é reenchido depois da primeira onda (reenchimento continua a cada 30 s).
- [ ] **Fika/multiplayer:** no host/headless o valor do painel é o usado; no convidado não há mudança (ele não roda spawn do mod). Com um convidado na raid, a espera conta a partir do momento em que o mod fica ativo no host/headless, e o convidado não vê a espera de forma diferente.
- [ ] **Estado entre raids:** o valor é lido de novo a cada raid. Mudar o slider durante uma raid vale só a partir da raid seguinte; raid1 (30 s) → mudar para 0 s → raid2 usa 0 s, sem manter o valor da raid1, inclusive depois de morte, MIA ou alt-F4.

## Corner cases

- [ ] Configuração antiga já salva, sem o campo novo: carrega sem erro e usa 30 s. Quem nunca mexeu continua com a mesma espera efetiva de hoje (30 s), e o painel passa a mostrar 30 s em vez de 60 s.
- [ ] Valor fora da faixa (negativo, acima de 120, ou texto) vindo de um arquivo editado à mão: o mod usa o valor válido mais próximo e registra um aviso, sem travar a raid nem disparar ondas em laço.
- [ ] Espera de 0 s com o jogador ainda carregando a raid: a primeira onda não pode disparar antes de o mod estar ativo na partida nem antes de existir um jogador vivo; o disparo acontece assim que as duas condições valerem.
- [ ] Servidor reiniciado entre salvar e iniciar a raid: o valor salvo é o que vale (não volta ao padrão).
- [ ] Seção antiga de tempos por mapa: o arquivo de configuração tem hoje uma seção de tempos que está vazia, e o modelo do servidor, quando essa seção não existe no arquivo, cria entradas com espera padrão de 60 s para todos os mapas. A espera inicial **não é mais lida** dessa seção antiga, para um arquivo sem ela não trazer o 60 s de volta; o valor vem só da configuração por mapa do perfil, com padrão de 30 s (decisão do usuário em 2026-11-09).
- [ ] Valor salvo à mão que não é múltiplo de 10 (ex.: 45 s): o mod usa 45 s e o painel mostra 45 s sem arredondar e sem gravar outro valor por conta própria.
- [ ] Mapa sem valor salvo num perfil que tem valor em outros mapas: usa 30 s só nesse mapa.
- [ ] Mapas com apelido (Factory dia/noite, Customs `bigmap`/`customs`): cada mapa usa a entrada que o painel tem para ele; se essa entrada não existir, usa a do apelido (Factory noite → dia), como já acontece com o tempo entre ondas.
- [ ] Perfil de desempenho trocado entre raids: a raid seguinte usa o valor do perfil novo; um perfil que nunca foi editado usa 30 s.
- [ ] Interação com bosses e snipers nativos: com a espera em 0 s, os bosses e snipers nativos continuam nascendo normalmente, e os Scavs e PMCs nativos continuam bloqueados.
- [ ] Espera de 0 s e reenchimento: a primeira onda não pode disparar em laço a cada quadro; o intervalo de reenchimento de 30 s vale desde a primeira onda.

## Fora de escopo

- [ ] Mudar o intervalo entre ondas do cooldown longo (já tem controle próprio por mapa e funciona).
- [ ] Expor o ritmo de reenchimento como opção no painel (fica fixo em 30 s neste item).
- [ ] Redesenhar o painel além de mover o slider da espera inicial para a configuração de cada mapa e do aviso de gravação.
- [ ] Mudar a lógica de quantos bots cada onda cria ou o teto de bots.
- [ ] Manter as cópias antigas do painel (arquivos de design e versão 1) com os valores antigos: só o painel atual importa.
- [ ] Quantidade mínima de bots vivos por mapa durante o cooldown — pedido separado, tratado no item 026.

## Referências

- Diagnóstico de 2026-11-09 por leitura de código: gravação no painel (`Index.razor:2251-2254`), leitura no painel (`:1399-1400`), modelos de configuração do servidor e do cliente (`Models/TRLConfig.cs`), leitura no mod (`DynamicSpawnManager.cs:447-451`, `:663-664`, `:700-701`) e `config.json` com a seção de tempos vazia.
- [024-raiders-fora-limite-despawn/](../024-raiders-fora-limite-despawn/) — item irmão desta sessão; a espera inicial é a janela em que os bosses nativos (Raiders etc.) ainda nascem antes de o mod assumir.
- [026-quantidade-minima-bots-vivos/](../026-quantidade-minima-bots-vivos/) — item que lida com o mapa vazio durante o cooldown.
- `mods/TRL-DynamicSpawn/PROPRIEDADES.md` — propriedades do F12 (não há equivalente da espera inicial lá).

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Item criado via `/add-backlog-item` |
| 2026-11-09 | Decisões do usuário: padrão único 30 s; valor por mapa; guardado no perfil de desempenho. Reenchimento: o usuário não conhecia a fase, proposta de desacoplar em 30 s fixos marcada para confirmação |
| 2026-11-09 | Usuário confirmou desacoplar o reenchimento e fixá-lo em 30 s |
| 2026-11-09 | Usuário confirmou ignorar a seção antiga de tempos por mapa para a espera inicial |
| 2026-11-09 | Revisão `/review-spec` — 5 gaps corrigidos (ponto de referência da contagem, critérios medidos pelo log, faixa, perfil do F12, copiar/restaurar e valores fora do passo) + 2 corner cases adicionados; 1 trecho marcado com `<!-- review: -->` |
| 2026-11-09 | Corner case dos apelidos de mapa corrigido para refletir o painel (review técnica 01, PA-01-03) |
