# 026 — quantidade-minima-bots-vivos

**Mod:** TRL-DynamicSpawn
**Status:** Backlog
**Criado:** 2026-11-09

## Visão geral

Depois que o mapa enche, o mod entra num cooldown longo (o "tempo entre ondas" por mapa, por exemplo 900 s na Labs) em que não verifica mais nada. Se os jogadores matam os bots nesse intervalo, o mapa fica vazio até o cooldown acabar. Este item cria uma **quantidade mínima de bots vivos por mapa**: quando os bots comuns (PMC e Scav) vivos ficam abaixo desse mínimo, o mod repõe bots até chegar nele, sem esperar o cooldown. O valor recomendado e padrão é 3, configurável por mapa no painel web, dentro do perfil de desempenho.

## Comportamento atual

- A cada ciclo o mod compara os bots vivos com o limite do mapa. Se está abaixo, dispara ondas a cada poucos segundos até encher. Quando enche, entra no cooldown longo: uma única espera cega (900 s na Labs), sem reavaliar nada até o fim.
- Se jogadores eliminam os bots durante essa espera, o mapa pode ficar com 0 bots comuns até o fim do cooldown.
- Existia um controle de mínimo de bots vivos (padrão 3, faixa 0 a 20) no painel antigo, mas ele não está ligado a nada no mod atual: o painel atual não tem esse controle e o código do mod não o lê.
- Bots especiais (boss, guardas, Raider, Rogue, cultista, sniper etc.) já são tratados à parte pelo mod: não entram na cota de PMCs e Scavs, mas aumentam o limite do mapa quando estão vivos.
- Cada mapa tem regras próprias do que pode nascer (por exemplo, a Labs só tem PMCs, sem Scav), e as ondas respeitam a bolha de spawn, a zona segura e a linha de visão do jogador.
- O mod já pausa o disparo de ondas novas enquanto um jogador convidado entra numa raid FIKA em andamento (item 022).

## Comportamento desejado

- Cada mapa tem um **mínimo de bots comuns vivos**, definido no painel dentro do perfil de desempenho, no mesmo lugar do tempo entre ondas. O valor padrão é 3, a faixa do slider é de 0 a 10, e o valor 0 desliga o recurso naquele mapa.
- A contagem do mínimo considera só bots comuns (PMC e Scav) vivos. Bots especiais, incluindo snipers, não contam para o mínimo, então um mapa com Raiders vivos mas sem nenhum PMC/Scav comum ainda aciona a reposição.
- O mínimo é do mapa inteiro, único para todos os jogadores; a posição dos bots repostos leva em conta todos os jogadores vivos (host e convidados).
- Quando os bots comuns vivos ficam abaixo do mínimo, o mod gera bots para voltar a pelo menos o mínimo, em vez de esperar o fim do cooldown. A verificação vale também durante o cooldown.
- **A detecção não varre o mapa a cada quadro.** Ela reage ao evento de morte ou saída de um bot comum: o mod mantém uma contagem de bots comuns vivos que sobe quando um bot comum nasce e desce quando morre ou sai, e só quando a contagem cai abaixo do mínimo agenda uma verificação para dali a ~5 s (o atraso junta várias mortes seguidas numa só verificação). Na verificação, o mod faz uma contagem real única (cobre qualquer divergência da contagem mantida) e só então repõe. Se a reposição não chegar ao mínimo, a nova tentativa espera ~10 s (sem tentar a cada quadro).
- Uma checagem de segurança barata, a cada ~15 s e só comparando a contagem mantida com o mínimo, cobre bots que sumiram sem passar pelo evento de morte (despawn, saída do mapa). A cada ~60 s o mod reconcilia a contagem mantida com uma contagem real.
- A detecção e a reposição rodam à parte do laço de ondas: o cooldown e o reenchimento normal não são alterados.
- A reposição gera só o necessário para chegar ao mínimo (com a margem de um grupo, se o tamanho do grupo passar um pouco), nunca acima do limite do mapa.
- O tipo do que é reposto (PMC, Scav, proporção) segue as mesmas regras de cada mapa e a distribuição do perfil usadas nas ondas normais; por exemplo, na Labs só PMC.
- A reposição usa as mesmas regras de posição das ondas normais: bolha de spawn, zona segura e linha de visão do jogador. O bot reposto não nasce à vista do jogador.
- Bots que já estão a caminho contam como "quase vivos": os de uma reposição em andamento e os de qualquer onda normal em andamento (incluindo a primeira onda do mod). Membros que ainda vão nascer de um grupo em formação (item 029) também contam como "a caminho". A reposição não dispara outra em cima deles.
- A reposição cria no máximo um grupo por vez; o próximo só começa depois que o anterior terminou de nascer, para não gerar travadas de carregamento em sequência.
- Durante o reenchimento normal (mapa abaixo do limite, ondas a cada 30 s) a reposição também vale; uma onda que dispara logo depois não é cancelada, apenas conta o que já foi reposto.
- A reposição **não reinicia o cooldown**: ele segue contando normalmente, e o reenchimento normal não é alterado (decisão do usuário em 2026-11-09).
- A reposição só vale depois que o mod assumiu o controle do mapa (fim da espera inicial) e enquanto há ao menos um jogador vivo. Durante a espera inicial (item 025) e a pausa de entrada de jogador (item 022) ela não dispara, para não sobrecarregar o host; assim que a pausa termina, a verificação pendente roda. Decisão do usuário em 2026-11-09: a reposição pausa junto com a entrada de jogador.
- O slider do painel tem texto em português e inglês, com uma explicação curta ("quantidade mínima de bots comuns vivos; abaixo disso o mod repõe sem esperar o cooldown"), e entra em "copiar configuração de outro mapa" e "restaurar padrão" (volta a 3).
- O log do mod registra cada reposição: mapa, bots comuns vivos, mínimo configurado e quantidade reposta; e registra quando o mínimo foi limitado pelo teto do mapa.
- Vale só no host ou em partida solo; o convidado FIKA não executa a lógica de spawn.

## Critérios de aceite

- [ ] Com o mínimo em 3 num mapa, eliminar os bots comuns durante o cooldown faz o primeiro bot reposto aparecer em até 20 s depois de a contagem cair abaixo de 3 (cerca de 5 s de agrupamento mais o tempo de criação do bot), e o mapa volta a 3 ou mais bots comuns vivos; o log mostra mapa, vivos, mínimo e quantidade reposta.
- [ ] A detecção não custa tempo por quadro: durante uma limpeza com várias mortes seguidas, o log de debug mostra no máximo uma verificação por ~5 s por mapa, e a instrumentação de quadro travado do item 018, ligada em raid de teste, não registra travada nos 2 s em volta de nenhuma verificação que não tenha reposição (as verificações com reposição podem ter a travada de criação de bot, já medida nos itens 018 e 021).
- [ ] Com o mínimo em 0, nenhuma reposição acontece e o comportamento do cooldown é idêntico ao de hoje.
- [ ] O mínimo é editável por mapa no painel (faixa de 0 a 10, padrão 3), salvo no perfil de desempenho, e o painel mostra o mesmo valor depois de atualizar a página e depois de reiniciar o servidor.
- [ ] Dois mapas com mínimos diferentes (ex.: Streets 5 e Labs 2): cada raid usa o mínimo do seu mapa.
- [ ] Bots especiais vivos não contam: com apenas Raiders ou bosses vivos e 0 bots comuns, a reposição dispara.
- [ ] A reposição nunca faz o total de bots comuns passar do limite do mapa; um mínimo maior que o limite é reduzido ao limite e o log registra o aviso.
- [ ] Os bots repostos respeitam bolha de spawn, zona segura e linha de visão: nenhum nasce a menos da distância segura de um jogador nem à vista dele (mesmas regras das ondas normais).
- [ ] Na Labs, a reposição gera só PMC (nunca Scav), como as ondas normais.
- [ ] Durante a espera inicial da raid e sem nenhum jogador vivo, a reposição não dispara.
- [ ] Na virada da espera inicial para a primeira onda do mod, a reposição não duplica a primeira onda: com o mapa ainda vazio, o log mostra a primeira onda e nenhuma reposição enquanto os bots dela estão a caminho.
- [ ] O slider de mínimo aparece em português e inglês no painel, entra em copiar configuração de mapa e restaurar padrão (volta a 3).
- [ ] **Fika/multiplayer:** no host/headless a reposição conta e repõe bots para todos os jogadores vivos (host e convidados); no convidado não há mudança. Com um convidado entrando na raid, a reposição não dispara durante a pausa de entrada.
- [ ] **Estado entre raids:** nenhum estado da reposição persiste entre raids; raid1 → sair → raid2 começa sem reposição pendente nem contagem herdada, inclusive depois de morte, MIA ou alt-F4, e o mínimo é lido de novo a cada raid (mudança no painel vale a partir da raid seguinte).

## Corner cases

- [ ] Vários bots comuns morrem quase juntos (jogador limpa uma área): uma única reposição cobre a falta; não dispara uma reposição por morte.
- [ ] Um bot comum some sem morrer (despawn, saída do mapa ou teleporte que o remove): a checagem de segurança de ~15 s percebe a falta e a reposição ocorre mesmo sem o evento de morte.
- [ ] A contagem mantida diverge da real (por exemplo, um bot que nasceu fora do fluxo normal): a contagem real feita na verificação e a reconciliação de ~60 s corrigem, sem repor demais nem de menos.
- [ ] Reposição em andamento (bots ainda sendo criados, com perfil e recursos carregando) enquanto a verificação seguinte roda: bots em criação contam como "a caminho"; não gerar reposição duplicada.
- [ ] Reposição em mapa que só tem posição de spawn válida muito longe dos jogadores (bolha de spawn pequena): os bots nascem onde as regras permitem, mesmo que longe, e nunca fora das regras de distância e visão.
- [ ] Um bot comum morre exatamente quando uma onda normal está sendo disparada: a verificação de ~5 s depois conta os bots da onda como a caminho e repõe só a diferença que ainda faltar.
- [ ] Bots comuns vivos mas longe de todo jogador e fora de vista contam normalmente como vivos (o mínimo é de quantidade, não de proximidade).
- [ ] Bots comuns movidos pelo sistema de despawn/teleporte continuam contando como vivos durante o movimento.
- [ ] Mínimo igual ao limite do mapa ou muito próximo dele: não gera laço de reposição a cada verificação.
- [ ] Mapa sem posição de spawn válida para a reposição (nenhum ponto passa nas regras de distância e visão): a reposição falha sem travar o mod, registra no log e tenta de novo na verificação seguinte, sem encher o log.
- [ ] Jogador morre durante a reposição, ou sai da raid: a reposição em andamento termina sem erro e nenhuma nova começa se não há jogador vivo.
- [ ] Mudança de perfil de desempenho entre raids: a raid seguinte usa o mínimo do perfil novo.
- [ ] Interação com a pausa de entrada de jogador (item 022) e com a espera inicial (item 025): nenhuma das duas fica sem efeito por causa da reposição.
- [ ] Interação com o item 024: Raiders e outros especiais que nascem isentos do limite não alteram a contagem de bots comuns; a reposição olha só os bots comuns.

## Fora de escopo

- [ ] Mudar o tempo entre ondas do cooldown longo ou o ritmo do reenchimento (itens 025 e anteriores).
- [ ] Mínimo separado por tipo (mínimo de PMC e mínimo de Scav): o mínimo é um só, de bots comuns.
- [ ] Repor bots especiais (boss, Raider, Rogue etc.).
- [ ] Máximo de bots vivos ou mudança no limite do mapa.
- [ ] Mínimo por jogador (escalonar com a quantidade de jogadores vivos).
- [ ] Varredura completa do mapa a cada quadro ou a cada poucos segundos: descartada em favor da detecção por evento, com checagem de segurança leve e contagem real só na verificação (decisão de 2026-11-09).

## Referências

- Cooldown atual: laço principal em `DynamicSpawnManager.cs` (espera de `secondsBetweenWaves`, linhas ~775-779).
- Controle antigo `minAliveBots` no painel original: `original/Server/wwwroot/index.html:213-215`.
- `mods/TRL-DynamicSpawn/memory/sessions.md` — pendência P-6.2 (aquecimento que não converge, ondas pequenas a cada 30 s); a reposição não pode reintroduzir ondas pequenas em laço.
- [022-pausar-ondas-durante-join-peer/](../022-pausar-ondas-durante-join-peer/) — pausa de ondas durante a entrada de jogador.
- [024-raiders-fora-limite-despawn/](../024-raiders-fora-limite-despawn/) — bots especiais fora do limite e fora do despawn.
- [025-tempo-primeira-onda-painel/](../025-tempo-primeira-onda-painel/) — espera inicial por mapa e perfil; o novo controle por mapa segue o mesmo modelo de armazenamento.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Item criado via `/add-backlog-item` |
| 2026-11-09 | Revisão `/review-spec` — 6 gaps/contradições corrigidos (conflito com a primeira onda, snipers na contagem, um grupo por vez, mínimo único do mapa, critério de desempenho mensurável, fora de escopo contraditório) + 3 corner cases; 0 trechos pendentes de decisão |
| 2026-11-09 | Decisões do usuário: cooldown não reinicia; reposição pausa junto com a entrada de jogador; faixa do slider 0 a 10. Detecção definida como por evento com agrupamento de ~5 s, checagem de segurança de ~15 s e reconciliação de ~60 s (sem varredura por quadro) |
