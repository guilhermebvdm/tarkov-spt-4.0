# 020 — pmc-preso-zona-raider-labs

**Mod:** TRL-DynamicSpawn
**Status:** Backlog
**Criado:** 2026-10-21

## Visão geral

Na Labs, PMCs comuns (USEC/BEAR) gerados pelo sistema de ondas dinâmicas do mod estão sendo sorteados para nascer dentro das zonas `BotZoneGate1`/`BotZoneGate2` — duas áreas fechadas junto aos portões que, na configuração nativa do mapa, são exclusivas de Raiders (pmcBot). Um jogador relatou acúmulo de corpos de PMC nessas zonas, indicando que eles nascem presos ali e acabam se matando entre si sem conseguir sair.

## Comportamento atual

Na Labs, PMCs comuns (USEC/BEAR) não têm, por padrão, nenhuma zona de spawn "preferencial" configurada para esse mapa. Quando isso acontece, o sorteio de zona cai no mecanismo genérico de seleção, que escolhe entre todas as zonas de spawn "regulares" (não-sniper) do mapa — sem distinguir se aquela zona é fisicamente fechada/isolada e reservada a outro tipo de bot. As zonas `BotZoneGate1` e `BotZoneGate2` fazem parte desse pool genérico, mesmo sendo, na configuração nativa do mapa, exclusivas de Raiders. Resultado: PMCs comuns ocasionalmente nascem dentro dessas zonas fechadas, ficam presos sem rota de fuga fácil e morrem ali, deixando corpos acumulados numa área isolada que o jogador raramente visita.

## Comportamento desejado

PMCs comuns (USEC/BEAR) nunca devem ter `BotZoneGate1`/`BotZoneGate2` no **conjunto de zonas candidatas** na Labs, em nenhuma etapa da seleção — nem como zona preferencial sorteada, nem como candidata do fallback genérico, nem como escolha forçada de último recurso desse fallback (<!-- review: o fallback genérico hoje força a escolha de alguma zona do pool mesmo quando nenhuma candidata passa a validação de distância/LoS — ver corner case abaixo; a exclusão de Gate1/Gate2 precisa acontecer na composição do pool, não apenas como mais um critério de validação, senão o "último recurso" ainda pode cair nelas -->). Raiders (pmcBot) continuam podendo nascer normalmente nessas zonas, nativamente, sem qualquer alteração.

## Critérios de aceite

- [ ] PMCs comuns (USEC/BEAR) gerados pelo mod nunca nascem dentro de `BotZoneGate1` ou `BotZoneGate2` na Labs, em nenhuma onda da raid.
- [ ] Raiders (pmcBot) continuam nascendo normalmente em `BotZoneGate1`/`BotZoneGate2` na Labs, sem nenhuma mudança de comportamento.
- [ ] Nenhum outro mapa, zona ou tipo de bot sofre alteração de comportamento de seleção de zona além de PMC comum × Gate1/Gate2 na Labs.
- [ ] `BotZoneGate1`/`BotZoneGate2` nunca aparecem como escolha, mesmo no caso em que nenhuma outra zona regular passa na validação de distância/LoS (hoje, nesse caso extremo, o mecanismo força a escolha de alguma zona do pool mesmo sem validação completa — esse comportamento de "forçar uma escolha" pode continuar existindo, mas o pool de onde ele escolhe nunca deve conter Gate1/Gate2 pra PMC comum). <!-- review: confirmar se existe algum cenário em que o pool de zonas regulares da Labs fica vazio depois de excluir Gate1/Gate2 (ex: todos os jogadores concentrados num canto do mapa) — se sim, decidir no spec técnico se o grupo é pulado naquele ciclo ou se outro comportamento é aceitável -->
- [ ] **Fika/multiplayer:** o bloqueio de zona vale igualmente em raids coop (coop Fika) — qualquer jogador conectado observa o mesmo resultado (PMC comum nunca em Gate1/Gate2 na Labs), sem exceção dependente de quem é host ou quantos jogadores humanos estão na raid.
- [ ] **Estado entre raids:** o bloqueio se aplica em toda nova raid na Labs (raid1 → exit → raid2), sem depender de estado persistido ou reinício do jogo.

## Corner cases

- [ ] Configuração futura do painel web definir explicitamente `BotZoneGate1`/`BotZoneGate2` como zona preferencial para USEC/BEAR — decidir se o bloqueio tem prioridade mesmo sobre configuração explícita (a zona é fisicamente inadequada para PMC comum, independente de configuração).
- [ ] Nenhuma zona regular elegível restante depois de excluir Gate1/Gate2 (hipotético: todas as outras fora da bolha de distância/LoS, ex. todos os jogadores concentrados num canto do mapa) — ver `<!-- review -->` no critério de aceite correspondente; precisa de decisão no spec técnico sobre o que fazer nesse cenário raro, mas a opção "usar Gate1/Gate2" está descartada.
- [ ] Scav comum na Labs: a cota de Scav já é zerada nesse mapa (item 003), então o bloqueio não tem efeito prático hoje — mas não deve ser aplicado de forma que quebre o comportamento de Scav/PMC comum em outros mapas.
- [ ] Raiders adicionais (não-nativos, gerados pela fila dinâmica de "bots adicionais" do item 016/017) também passam pelo mesmo mecanismo genérico de seleção de zona quando não têm zona configurada — confirmar que a exclusão de Gate1/Gate2 é restrita ao role PMC comum (USEC/BEAR) e não afeta acidentalmente o role Raiders (pmcBot) nesse caminho dinâmico.

## Fora de escopo

- [ ] Teleporte/reposicionamento de bots já vivos pelo sistema de despawn (bots ociosos/fora de combate sendo movidos para outra zona durante a raid) — não investigado neste item; se um PMC comum for reposicionado para dentro de Gate1/Gate2 por esse mecanismo separado, tratar como item futuro.
- [ ] Revisar se outras zonas fechadas/isoladas de outros mapas têm o mesmo problema — não investigado, fora do escopo deste item.
- [ ] Mudar o comportamento nativo/vanilla de spawn de Raiders em `BotZoneGate1`/`BotZoneGate2` — permanece intocado.
- [ ] Aplicar o mesmo bloqueio para Scav comum (assault) na Labs — hoje sem efeito prático porque a cota de Scav é zerada nesse mapa (item 003); não expandir escopo a menos que esse comportamento mude no futuro.

## Referências

- Relacionado ao item [017-config-adicional-sobrescreve-raider-nativo](../017-config-adicional-sobrescreve-raider-nativo/) (mesmo tema: comportamento nativo de Raiders na Labs).
- Root cause identificado nesta sessão: o mecanismo genérico de seleção de zona não distingue zonas exclusivas de outro tipo de bot.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-21 | Item criado via `/add-backlog-item` |
| 2026-10-21 | Revisão `/review-spec` — 2 gaps + 2 corner cases corrigidos |
