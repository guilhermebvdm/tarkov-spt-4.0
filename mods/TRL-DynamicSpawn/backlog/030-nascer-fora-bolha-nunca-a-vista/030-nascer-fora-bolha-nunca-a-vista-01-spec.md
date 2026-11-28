# 030 — nascer-fora-bolha-nunca-a-vista

**Mod:** TRL-DynamicSpawn
**Status:** Backlog
**Criado:** 2026-11-09

## Visão geral

Quando o mod escolhe onde um bot vai nascer, ele tenta primeiro pontos dentro da bolha de spawn e fora da vista do jogador. Se não há nenhum, hoje ele aceita um ponto dentro da bolha **mesmo à vista do jogador**, e só em seguida considera pontos fora da bolha. Se nada serve, devolve a escolha ao próprio jogo, sem raio nem visão do mod. Isso pode fazer o bot surgir diante do jogador ou ao lado dele, com risco imediato. Este item inverte a prioridade: nascer fora da bolha é melhor do que nascer à vista, e o sistema de teleporte traz depois o bot que nasceu fora. Origem: defeito 7 das notas do item 023, decisão do usuário em 2026-11-09.

## Comportamento atual

- Os pontos candidatos passam primeiro por um filtro que descarta qualquer ponto dentro da distância segura do jogador.
- Entre os que sobram, o mod tem uma ordem de preferência: (1) dentro da bolha e fora de vista; (2) dentro da bolha, sem conferir visão; (3) fora da bolha e fora de vista, com aviso no log de "master fallback". Se nenhum, devolve ao jogo.
- A etapa 2 aceita pontos à vista do jogador. A etapa 3 só vem depois.
- Quando nada serve, o jogo escolhe o ponto sozinho, sem as regras de distância e visão do mod.
- Na prática, um bot pode nascer à vista do jogador ou perto dele quando faltam pontos bons.

## Comportamento desejado

- A ordem de escolha do ponto de nascimento passa a ser: (1) dentro da bolha e fora de vista; (2) fora da bolha e fora de vista; (3) nenhum: o bot **não nasce neste ciclo** e a onda tenta de novo na próxima oportunidade. Não existe mais a opção "dentro da bolha mas à vista".
- A distância segura do jogador continua inviolável: nenhum ponto dentro dela é usado.
- O bot **nunca** nasce à vista de um jogador vivo, nem por escolha do mod nem por devolver a escolha ao jogo.
- Um bot que nasceu fora da bolha fica onde nasceu. O sistema de teleporte (itens 024 e 027) o traz para dentro da bolha na varredura seguinte, quando o despawn estiver ligado no mapa e o grupo estiver completo.
- Se o despawn estiver desligado no mapa, o bot que nasceu fora da bolha permanece onde nasceu. Mesmo assim nascer fora da bolha é preferido a nascer à vista.
- Grupos nascem juntos: o grupo segue o ponto do líder (item 029). Um grupo que nasce fora da bolha é teleportado inteiro e junto depois de formado.
- O log de debug registra, em cada nascimento de bot do mod, a distância ao jogador vivo mais próximo e se o ponto estava à vista de algum jogador; é a prova de que nenhum bot nasceu à vista.
- O log registra, quando a etapa 2 for usada, o mapa, o tipo de bot e a distância ao jogador mais próximo; e, quando a etapa 3 (nenhum ponto) ocorre, um aviso com limite de repetição para não encher o log.
- Vale para bots do mod. O que o jogo cria sozinho (bosses e snipers nativos) segue as regras do jogo, como hoje.
- Vale só no host ou em partida solo.

## Critérios de aceite

- [ ] Num cenário em que todos os pontos dentro da bolha estão à vista do jogador e existe ponto fora da bolha e fora de vista, o bot nasce no ponto de fora da bolha; o log mostra o uso da etapa 2.
- [ ] Num cenário em que não existe ponto válido fora de vista, o bot não nasce nesse ciclo; o log mostra o aviso da etapa 3 e a onda tenta de novo depois, sem devolver a escolha ao jogo.
- [ ] Em uma raid de teste de pelo menos 20 minutos, o log de nascimento mostra todos os bots do mod nascendo fora da distância segura e sem estar à vista de jogador algum.
- [ ] Quando o nascimento é adiado (etapa 3), o mesmo grupo é tentado de novo em até 30 s (próximo ciclo do reenchimento ou verificação do mínimo de bots do item 026), sem laço rápido e sem encher o log.
- [ ] Com o despawn ligado no mapa, o bot que nasceu fora da bolha é teleportado para dentro dela na varredura seguinte (sujeito às regras de combate, grupo completo e bolha dos itens 024 e 027).
- [ ] Com o despawn desligado, o bot que nasceu fora da bolha permanece onde nasceu e a onda não falha.
- [ ] Um grupo que nasce fora da bolha nasce junto no ponto do líder e só é teleportado depois de completo, inteiro.
- [ ] O aviso de falta de pontos aparece no máximo uma vez por 30 s por mapa.
- [ ] **Fika/multiplayer:** a visão e a distância segura são conferidas contra todos os jogadores vivos (host e convidados); nenhum jogador vê um bot nascer à sua frente. No convidado não há mudança de regra.
- [ ] **Estado entre raids:** nada da escolha de ponto persiste entre raids, nem o limite de repetição do aviso; raid1 → sair → raid2 recomeça sem avisos suprimidos nem pontos recentes herdados, inclusive depois de morte, MIA ou alt-F4.

## Corner cases

- [ ] Mapa pequeno (Factory, Labs) onde a bolha cobre quase tudo: a etapa 2 raramente existe; o bot espera um ciclo em vez de nascer à vista. A primeira onda pode demorar mais para nascer nesses mapas; o usuário aceitou esse custo em 2026-11-09 e a regra de visão nunca é relaxada. O log de aviso permite ver quantos ciclos a onda esperou.
- [ ] Jogador no meio de um grupo grande, em espaço aberto: pontos fora de vista podem ser raros; a onda se divide em ciclos sucessivos sem que o mod entre em laço rápido.
- [ ] Jogador se move durante a escolha: um ponto fora de vista no momento da escolha pode ficar à vista alguns segundos depois; a regra vale no instante do nascimento e o teleporte não toca em bot em combate.
- [ ] Ponto candidato fora da bolha mas muito longe do mapa jogável: usar só pontos com área caminhável; ponto inválido é descartado.
- [ ] Bots especiais criados pelo mod (Raiders aleatórios, elites): continuam isentos da bolha, como hoje, e passam a seguir só a regra de nunca nascer à vista nem perto; se todos os pontos estão à vista, o nascimento é adiado, nunca devolvido ao jogo.
- [ ] Snipers: a regra de bolha continua a que já existe para eles; a novidade para eles é só a de nunca nascer à vista.
- [ ] Interação com os pontos próprios do item 028: os pontos próprios entram na mesma ordem (1, 2, 3).
- [ ] Interação com o mínimo de bots do item 026: quando a etapa 3 adia um nascimento, a reposição tenta de novo em até 10 s, sem laço.

## Fora de escopo

- [ ] Conferir a distância entre bots no nascimento, para dois não caírem no mesmo ponto (nota menor do item 023).
- [ ] Unificar as três checagens de visão e as listas de altura por mapa (notas do item 023).
- [ ] Mudar a distância segura, a bolha de spawn, a regra de bolha dos snipers ou o teleporte em si.
- [ ] Mudar onde bosses e snipers nativos nascem.

## Referências

- Notas do item 023, defeito 7 (e a nota menor sobre distância entre bots): [023-defeitos-reanalise-cortex-00-notas.md](../023-defeitos-reanalise-cortex/023-defeitos-reanalise-cortex-00-notas.md).
- [024-raiders-fora-limite-despawn/](../024-raiders-fora-limite-despawn/), [027-teleporte-combate-limpeza/](../027-teleporte-combate-limpeza/) — o teleporte que traz o bot de volta.
- [028-pontos-proprios-spawn/](../028-pontos-proprios-spawn/), [029-grupos-lider-chefe-guardas/](../029-grupos-lider-chefe-guardas/), [026-quantidade-minima-bots-vivos/](../026-quantidade-minima-bots-vivos/) — itens que interagem com a escolha do ponto.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Item criado a partir da decisão do usuário sobre o defeito 7 das notas do item 023 |
| 2026-11-09 | Usuário aceitou que, em mapas pequenos, a primeira onda possa demorar mais: a regra de visão nunca é relaxada |
| 2026-11-09 | Revisão `/review-spec` — 4 gaps corrigidos (log por nascimento que prova o critério, retomada em até 30 s do nascimento adiado, bots especiais do mod continuam isentos da bolha conforme a memória do mod, regra dos snipers) + 2 corner cases; 0 trechos pendentes |
