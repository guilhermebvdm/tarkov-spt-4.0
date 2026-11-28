# 028 — pontos-proprios-spawn

**Mod:** TRL-DynamicSpawn
**Status:** Backlog
**Criado:** 2026-11-09

## Visão geral

O painel tem as opções "pontos de spawn próprios" para PMC, Scav e Sniper, e o servidor guarda as listas de pontos de cada mapa (Customs, por exemplo, tem 40 pontos de PMC e 74 de Scav). Ligar a opção não muda nada: o mod baixa as listas, mas o spawn nunca as lê, e só o revisor de pontos as usa. Este item liga a opção de verdade, para que os bots nasçam nos pontos curados pelo usuário. Origem: defeito 4 das notas do item 023, decisão do usuário em 2026-11-09 ("vamos ativar").

## Comportamento atual

- O painel tem as chaves de pontos próprios para PMC, Scav, Sniper (e jogador). No `config.json` atual elas aparecem ligadas, e o servidor entrega ao mod as listas por mapa.
- O mod baixa as listas ao entrar na raid, mas as ondas escolhem o ponto de nascimento só entre os pontos do próprio jogo (filtrando por bolha de spawn, zona segura e linha de visão).
- Nada no spawn lê as listas próprias; ligar ou desligar a chave não tem efeito. Só o revisor de pontos (item 015) usa as listas.
- As listas têm dados para PMC e Scav em vários mapas; as de Sniper estão vazias.

## Comportamento desejado

- Com a chave de um tipo ligada, os pontos próprios do mapa para aquele tipo **são somados** aos pontos do jogo na escolha do ponto de nascimento (decisão do usuário em 2026-11-09): o sorteio da zona não muda; dentro da zona sorteada, os pontos próprios que ficam nela (cada ponto é atribuído à zona do jogo mais próxima) entram no sorteio junto com os pontos do jogo, com o mesmo peso por ponto. As regras de bolha de spawn, zona segura e linha de visão valem igualmente para os dois grupos de pontos.
- Quando a lista do mapa para aquele tipo está vazia, ou nenhum ponto próprio passa nas regras, o sorteio usa só os pontos do jogo, como hoje, e o log registra o motivo. O bot não deixa de nascer por falta de ponto próprio.
- **O teleporte de bots para dentro da bolha também usa os pontos próprios**, somados aos do jogo, com as mesmas regras (decisão do usuário em 2026-11-09). Cada grupo teleportado continua indo inteiro para um único ponto.
- Com a chave desligada, o comportamento é exatamente o de hoje.
- A regra de cada mapa continua mandando: por exemplo, na Labs só nascem PMCs, mesmo que a lista de Scav tenha pontos.
- Os pontos próprios valem para os bots comuns de cada tipo (PMC, Scav, Sniper). Raiders, Rogues, bosses e outros especiais criados pelo mod continuam usando as zonas e regras que já têm; não entram nos pontos próprios nesta versão.
- O tipo do ponto é respeitado: ponto de sniper só para sniper, e sniper só em ponto de sniper, como hoje.
- Os pontos próprios têm a mesma proteção de altura e de solo dos pontos do jogo (o bot não nasce enterrado nem flutuando).
- O painel explica a chave em português e inglês ("usar os pontos de spawn definidos por você; se faltar ponto válido, usa os do jogo").
- O log do mod registra, na raid, quantos pontos próprios foram carregados por tipo e, em cada onda e em cada teleporte, quantos candidatos próprios e do jogo entraram no sorteio e de qual tipo foi o ponto escolhido.
- Vale só no host ou em partida solo.

## Critérios de aceite

- [ ] Com a chave de PMC ligada num mapa com lista de pontos, o log de debug de cada onda mostra candidatos próprios e do jogo no mesmo sorteio; numa amostra de 20 nascimentos de PMC de teste pelo menos um nasce num ponto próprio (conferido por posição no log e no revisor de pontos), e nenhum fica fora das regras de bolha, distância segura e visão.
- [ ] O mesmo para Scav, nos mapas em que Scav é permitido.
- [ ] O teleporte de um grupo com a chave ligada mostra, no log, candidatos próprios e do jogo; numa amostra de teleportes de teste, algum grupo vai para um ponto próprio, sempre inteiro e junto num único ponto.
- [ ] Com a chave desligada, os bots nascem exatamente como antes (mesmos critérios de pontos do jogo).
- [ ] Com a lista do tipo vazia (Sniper, hoje), o sorteio usa só os pontos do jogo e o log registra que a lista estava vazia, uma vez por raid.
- [ ] Nenhum bot nasce dentro da distância segura do jogador nem à vista, usando pontos próprios (as regras de posição não são relaxadas).
- [ ] Na Labs, mesmo com a chave de Scav ligada e a lista de Scav com pontos, nenhum Scav nasce.
- [ ] Alterar a chave no painel e salvar vale a partir da raid seguinte; o painel mostra o mesmo estado depois de recarregar.
- [ ] **Fika/multiplayer:** no host/headless os pontos próprios valem para todos os bots; no convidado não há mudança. Um ponto próprio perto de um convidado respeita a distância segura e a visão em relação a ele também.
- [ ] **Estado entre raids:** as listas são lidas de novo a cada raid; trocar de mapa entre raids não reaproveita pontos do mapa anterior; raid1 → sair → raid2 em outro mapa usa as listas do mapa novo, inclusive depois de morte, MIA ou alt-F4.

## Corner cases

- [ ] Ponto próprio fora da malha caminhável (editado em coordenada errada): o bot não nasce nele; o ponto é descartado com aviso único no log e o sorteio continua com os demais.
- [ ] Ponto próprio praticamente no mesmo lugar de um ponto do jogo: os dois contam como candidatos separados; não há tratamento especial nem erro.
- [ ] Peso do sorteio: o sorteio da zona não muda; dentro de cada zona os pontos próprios pesam igual aos do jogo. Zonas com muitos pontos próprios (Customs tem 40 de PMC e 74 de Scav) passam a nascer mais neles; isso é esperado e não é ajustado neste item.
- [ ] Chaves já ligadas: no arquivo de configuração atual as quatro chaves de pontos próprios já estão ligadas, então os pontos próprios passam a valer na primeira raid depois da atualização, sem ação do usuário.
- [ ] Ponto próprio sem ponto do jogo de tipo compatível a até 60 m (por exemplo, um ponto comum no meio de uma área só de snipers): o ponto é descartado com aviso único; um ponto próprio é sempre atribuído à zona do ponto de spawn do jogo mais próximo e herda o grupo de caminho dele.
- [ ] Todos os pontos próprios muito perto de jogadores no começo da raid: usa os pontos do jogo, sem travar a onda.
- [ ] Muitos bots escolhendo o mesmo ponto próprio: os bots do mesmo grupo ficam juntos (item 029), mas bots de grupos diferentes não nascem empilhados no mesmo ponto.
- [ ] Lista com ponto duplicado ou com campos faltando: o ponto inválido é ignorado e as demais continuam valendo.
- [ ] Mapa com nomes diferentes para a mesma lista (por exemplo, Customs): a lista certa é escolhida.
- [ ] Ponto próprio de PMC usado por Scav e vice-versa: não acontece; cada tipo usa a sua lista.
- [ ] Chave de PMC ligada e um Raider criado pelo mod na mesma onda: o Raider não usa os pontos próprios de PMC; só os PMCs usam.
- [ ] Interação com a ordem de escolha do item 030 (dentro da bolha, depois fora da bolha, nunca à vista): os pontos próprios entram nessa mesma ordem.

## Fora de escopo

- [ ] Pontos de spawn de jogador: a chave existe no painel, mas esta spec trata só de bots.
- [ ] Criar ou editar pontos (isso é o revisor de pontos, item 015).
- [ ] Preencher a lista de Sniper (hoje vazia): fica por conta do usuário com o revisor de pontos.
- [ ] Dar peso diferente aos pontos próprios (por exemplo, preferir sempre os próprios): fora desta versão.

## Referências

- Notas do item 023, defeito 4: [023-defeitos-reanalise-cortex-00-notas.md](../023-defeitos-reanalise-cortex/023-defeitos-reanalise-cortex-00-notas.md).
- [015-spawn-point-reviewer-debug/](../015-spawn-point-reviewer-debug/) — ferramenta que cria e ajusta os pontos.
- [030-nascer-fora-bolha-nunca-a-vista/](../030-nascer-fora-bolha-nunca-a-vista/) — ordem de escolha do ponto.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Item criado a partir das decisões do usuário sobre as notas do item 023 |
| 2026-11-09 | Decisões do usuário: pontos próprios somados aos do jogo; o teleporte também usa os pontos próprios |
| 2026-11-09 | Revisão `/review-spec` — 1 gap corrigido (bots especiais criados pelo mod ficam fora dos pontos próprios) + 1 corner case; 0 trechos pendentes |
| 2026-11-09 | Critério de atribuição de zona ajustado: ponto de spawn do jogo mais próximo, até 60 m (review técnica 01, PA-01-01) |
