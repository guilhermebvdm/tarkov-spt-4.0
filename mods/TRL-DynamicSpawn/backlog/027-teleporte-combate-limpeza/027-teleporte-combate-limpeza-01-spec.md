# 027 — teleporte-combate-limpeza

**Mod:** TRL-DynamicSpawn
**Status:** Backlog
**Criado:** 2026-11-09

## Visão geral

O sistema de despawn do mod, que na prática teleporta bots distantes e fora de vista para dentro da bolha de spawn do jogador, tem três falhas que aparecem depois da elegibilidade do grupo (tratada no item 024). Ele não olha se o bot está em combate; as duas limpezas que deveriam deixar o bot teleportado "zerado" (esquecer o último inimigo e voltar à patrulha) não fazem efeito; e o motor do jogo pode continuar usando o ponto de origem antigo do bot para achar caminho. Este item corrige as três. Origem: defeitos 1 (parte do combate) e 3 das notas do item 023, decisão do usuário em 2026-11-09.

## Comportamento atual

- A varredura de teleporte confere distância à bolha e linha de visão, mas não olha se o bot está em combate. Um bot que está lutando (com outro bot ou com um jogador) e está longe e fora de vista pode ser teleportado no meio do tiroteio.
- Depois do teleporte o mod tenta (1) apagar a memória do último inimigo e (2) mandar o bot de volta à patrulha. As duas tentativas procuram nomes que não existem no jogo e falham em silêncio. O alvo de combate atual já é apagado por outra parte do reset (conferido na spec técnica), mas o registro do último inimigo permanece e a volta à patrulha fica incompleta.
- Conforme as notas do item 023, o ponto de origem usado pelo motor para calcular caminhos é gravado só na criação do bot, e o teleporte não o atualiza. Isso ainda precisa ser confirmado.
- Um bot ou grupo pulado pela varredura volta a ser avaliado na varredura seguinte (a cada intervalo configurado, 20 s por padrão); o cooldown de 30 s só entra depois de um teleporte efetivo.

## Comportamento desejado

- **Bot em combate não é teleportado.** Se qualquer membro do grupo está em combate, o grupo inteiro é pulado nessa varredura, volta a ser avaliado na varredura seguinte e só é teleportado quando nenhum membro estiver em combate. Isso vale também para uma conferência feita no instante do teleporte, depois do enfileiramento.
- Definição de "em combate": o bot tem um inimigo atual (alvo), ou atirou, foi atingido ou ouviu tiro próximo nos últimos 15 s (decisão do usuário em 2026-11-09). Na prática, cada sinal tem a sua janela: inimigo atual (enquanto existir), tiro ouvido (janela do próprio jogo, de 2,5 s), dano recebido e avistamento de inimigo (15 s). Com o SAIN instalado, o inimigo ativo do SAIN também conta como combate.
- O combate vale para qualquer inimigo: jogador, outro bot comum, Raider, boss.
- Um grupo que ainda está sendo formado (item 029) também não é teleportado.
- Depois de um teleporte, o bot esquece o último inimigo e volta à patrulha de verdade; as duas limpezas passam a ter efeito.
- O log de debug registra, por grupo teleportado (não por bot), o resultado das limpezas: quantos membros esqueceram o último inimigo e quantos voltaram à patrulha, e quantos não puderam (com o motivo).
- Se alguma das limpezas não puder ser feita (o jogo mudou), o log avisa uma vez por tipo de limpeza por raid, em vez de falhar em silêncio.
- Se for confirmado que o ponto de origem do bot não é atualizado, o teleporte passa a atualizá-lo para o novo local, para o motor calcular caminhos a partir de onde o bot está.
- O log de debug registra, por varredura, um resumo curto: quantos grupos foram pulados por combate e quantos por grupo em formação (sem uma linha por bot).
- Vale só no host ou em partida solo; o convidado FIKA não executa a lógica de despawn.

## Critérios de aceite

- [ ] Com despawn ligado, um bot (ou grupo) longe e fora de vista, mas em combate com outro bot, não é teleportado; o log de debug da varredura mostra o grupo pulado por combate.
- [ ] Quando nenhum membro tem inimigo atual, nem tiro ouvido nos últimos 2,5 s, nem dano ou avistamento há pelo menos 15 s, o grupo volta a ser elegível e é teleportado na varredura seguinte (sujeito às regras de bolha e visão do item 024).
- [ ] Se um membro entra em combate entre o enfileiramento e a vez do grupo, o teleporte é cancelado sem cooldown.
- [ ] Depois do teleporte de um grupo, o log de debug mostra, para esse grupo, todos os membros com o último inimigo esquecido e a volta à patrulha ordenada; e em jogo os bots do grupo se movem pela patrulha em vez de ficar parados ou perseguir o jogador que antes enfrentavam.
- [ ] Se uma limpeza não funcionar, o log mostra um único aviso por tipo por raid.
- [ ] O log de debug da varredura traz o resumo de grupos pulados (combate / em formação) sem uma linha por bot.
- [ ] **Fika/multiplayer:** no host/headless o combate é avaliado contra todos os inimigos, inclusive jogadores convidados; no convidado não há mudança.
- [ ] **Estado entre raids:** nenhum registro de combate ou de aviso de limpeza persiste entre raids; os avisos únicos por tipo voltam a valer na raid seguinte, inclusive depois de morte, MIA ou alt-F4.

## Corner cases

- [ ] Bots em guerra permanente (dois grupos de bots se enfrentando longe do jogador por minutos): nenhum dos grupos é teleportado enquanto durar; é o comportamento desejado.
- [ ] Bot que "perde" o inimigo e fica sem alvo, mas atirou há menos de 15 s: ainda conta como em combate até a janela passar.
- [ ] Bot com inimigo atual que já morreu: não conta como em combate.
- [ ] Membro do grupo morre durante a verificação: o grupo é avaliado só com os vivos.
- [ ] Limpeza de memória num bot cujo registro do último inimigo não existe ainda: não gera erro.
- [ ] Bot que já recebeu do jogo a ordem de sair do mapa (extração de bot): a volta à patrulha não cancela essa saída. A forma de distinguir fica para a spec técnica.
- [ ] Grupo pulado por combate várias varreduras seguidas: o log de debug mostra só o resumo por varredura, sem repetir uma linha por grupo.
- [ ] Sistema de despawn desligado no mapa: nada disso é executado.

## Fora de escopo

- [ ] Unificar as três checagens de linha de visão e as listas de altura por mapa (spawn e teleporte) — ficam nas notas do item 023.
- [ ] A elegibilidade do grupo inteiro e a classificação de bots especiais — item 024.
- [ ] A regra de grupo em formação em si (como o estado é definido) — item 029; este item só a respeita.
- [ ] Mudar o intervalo da varredura, a distância mínima de teleporte ou o cooldown de 30 s.

## Referências

- Notas do item 023, defeitos 1 e 3 e a conferência do ponto de origem do bot: [023-defeitos-reanalise-cortex-00-notas.md](../023-defeitos-reanalise-cortex/023-defeitos-reanalise-cortex-00-notas.md).
- [024-raiders-fora-limite-despawn/](../024-raiders-fora-limite-despawn/) — elegibilidade do grupo inteiro no teleporte.
- [029-grupos-lider-chefe-guardas/](../029-grupos-lider-chefe-guardas/) — estado de grupo em formação.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Item criado a partir das decisões do usuário sobre as notas do item 023 |
| 2026-11-09 | Usuário confirmou a definição de "em combate" (inimigo atual ou tiro nos últimos 15 s) |
| 2026-11-09 | Revisão `/review-spec` — 4 gaps corrigidos (alcance mensurável de combate, log de limpeza por grupo sem contradizer o resumo, critério de limpeza verificável, regra de saída do mapa) + 1 corner case; 0 trechos pendentes |
| 2026-11-09 | Definição de combate alinhada aos sinais reais do jogo: tiro ouvido 2,5 s, dano e avistamento 15 s; SAIN incluído (review técnica 01, PA-01-01 e PA-01-02) |
