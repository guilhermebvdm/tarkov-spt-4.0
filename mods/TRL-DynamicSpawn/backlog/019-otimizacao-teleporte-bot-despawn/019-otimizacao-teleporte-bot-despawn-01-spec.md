# 019 — otimizacao-teleporte-bot-despawn

**Mod:** TRL-DynamicSpawn
**Status:** Backlog
**Criado:** 2026-10-21

## Visão geral

O sistema de "bolha de spawn" (`BotDespawnManager`) reposiciona bots vivos que ficaram longe/fora de vista de todo jogador, pra não deixar o jogo simulando IA de bot que ninguém está perto. Ele nunca deleta o bot — só teleporta. A instrumentação do item 018 mostrou engasgos de até 637ms durante o período de espera entre ondas (quando nenhum bot novo está sendo criado), e a investigação apontou esse sistema como causa provável: busca de reflection sem cache a cada teleporte, e nenhum espaçamento entre bots/grupos elegíveis no mesmo ciclo de varredura.

## Comportamento atual

Toda vez que um bot (ou grupo) é teleportado pela bolha de spawn, o reset de IA pós-teleporte resolve, via reflection, o método/propriedade que precisa chamar — refazendo essa busca do zero em toda chamada, nunca guardando o resultado. Além disso, o ciclo de varredura periódico avalia todos os bots vivos e teleporta cada um elegível imediatamente, no mesmo trecho síncrono — se vários bots/grupos ficam elegíveis no mesmo ciclo (comum logo depois que uma onda termina de preencher o mapa), todos são reposicionados de uma vez, no mesmo quadro, com a busca de reflection repetida pra cada um.

## Comportamento desejado

A busca de reflection usada no reset pós-teleporte é resolvida uma única vez e reaproveitada em todas as chamadas seguintes — o resultado final do reset continua idêntico, só sem repetir o custo da busca. Quando mais de um bot/grupo fica elegível pra teleporte no mesmo ciclo de varredura, eles entram numa fila e são processados um por vez, espaçados o suficiente pra nunca fazer o reposicionamento de mais de um bot/grupo no mesmo quadro — sem precisar de atraso perceptível ao jogador, já que um bot elegível pra teleporte já está, por definição, fora de vista de todo jogador humano no momento em que é avaliado.

## Critérios de aceite

- [ ] O resultado do reposicionamento de um bot elegível (posição final, reset de IA, reconvocação de patrulha) permanece idêntico ao comportamento atual — a mudança elimina custo repetido, não altera o efeito observável no bot.
- [ ] Quando 2 ou mais bots/grupos ficam elegíveis pra teleporte no mesmo ciclo de varredura, eles são processados um por vez — nunca mais de um bot/grupo reposicionado no mesmo quadro.
- [ ] O espaçamento entre teleportes da fila não introduz atraso perceptível ao jogador — cada bot da fila é reposicionado dentro de uma janela curta (segundos, não minutos) depois de entrar na fila.
- [ ] A fila de teleporte não acumula indefinidamente nem sobrevive além do próprio ciclo de varredura em que foi montada — cada ciclo gera e esvazia sua própria fila antes do próximo começar.
- [ ] **Fika/multiplayer:** N/A: o sistema de bolha de spawn já roda só no host/solo (guard já existente), a correção não abre nenhuma superfície de rede nova.
- [ ] **Estado entre raids:** o cache de reflection pode ser compartilhado entre raids sem problema (resolve sempre o mesmo tipo/método, não depende de estado de raid); a fila de teleporte não é estado de raid — é recriada a cada ciclo de varredura e não precisa de limpeza especial no fim da raid além de parar de rodar junto com o resto do loop.

## Corner cases

- [ ] Um bot elegível pra teleporte morre (ou para de estar vivo) enquanto espera a vez dele na fila — o processamento da fila deve pular esse bot sem erro, não tentar reposicionar um bot morto.
- [ ] Um grupo inteiro (vários bots do mesmo esquadrão) elegível pro mesmo teleporte — a fila trata o grupo inteiro como uma única entrada (continua teleportando todos os membros do grupo juntos quando chega a vez dele); o espaçamento é entre grupos/bots diferentes, nunca dentro do mesmo grupo.
- [ ] Raid termina (extração, morte, MIA, alt-F4) com a fila ainda tendo itens pendentes — o processamento da fila deve parar junto com o resto do loop de despawn, sem continuar depois do fim da raid.
- [ ] Componente de IA externa (usado no reset pós-teleporte) não está presente nesta instalação — o comportamento atual já degrada graciosamente nesse caso; o cache de reflection não pode mudar isso — se o método/propriedade não existir, continua não encontrando (sem erro, sem crash), só sem repetir a busca a cada vez.
- [ ] Dois ciclos de varredura consecutivos disparando antes do primeiro terminar de esvaziar sua fila (ciclo configurado curto, mínimo 5s) — confirmar que o segundo ciclo não duplica o processamento de um bot que ainda estava na fila do primeiro.
- [ ] O tempo gasto esvaziando a fila de um ciclo não deve esticar de forma perceptível o intervalo configurado entre varreduras (ex: se o intervalo é 30s, o próximo ciclo não deve demorar bem mais que 30s só porque a fila do ciclo anterior levou alguns segundos extras pra esvaziar).

## Fora de escopo

## Fora de escopo

- [ ] A definir

## Referências

- [018-instrumentacao-tempo-spawn-stutter/](../018-instrumentacao-tempo-spawn-stutter/) — item que mediu os engasgos (até 637ms) durante o cooldown de onda e apontou este sistema como causa provável.
- Investigação desta sessão: busca de reflection sem cache em dois pontos do reset pós-teleporte, e ausência de escalonamento entre bots/grupos elegíveis no mesmo ciclo de varredura.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-21 | Item criado via `/add-backlog-item` |
| 2026-10-21 | Revisão `/review-spec` — 1 corner case adicionado (tempo de esvaziar a fila não deve esticar perceptivelmente o intervalo configurado entre varreduras) |
