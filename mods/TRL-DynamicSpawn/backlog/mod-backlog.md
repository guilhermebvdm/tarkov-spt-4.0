# Backlog — TRL-DynamicSpawn

> Índice de itens de backlog. Cada linha aponta para uma pasta `NNN-<slug>/` com a spec funcional, técnica e revisões.

| # | Título | Resumo | Pasta | Status |
|---|---|---|---|---|
| 031 | grupo-fechado-faccao-mista | Grupo do mod nasce fechado (só os membros listados; bots que nascem depois não entram) e PMCs de um grupo sorteados entre BEAR e USEC, com opção no painel para grupo de uma facção só (padrão desligado). Spec funcional criada em 2026-11-10 | [031-grupo-fechado-faccao-mista/](./031-grupo-fechado-faccao-mista/) | 🟢 |
| 030 | nascer-fora-bolha-nunca-a-vista | Ordem de escolha do ponto de nascimento: dentro da bolha sem visão, depois fora da bolha sem visão; nunca à vista nem perto do jogador (o teleporte cuida do bot que nasceu fora da bolha) | [030-nascer-fora-bolha-nunca-a-vista/](./030-nascer-fora-bolha-nunca-a-vista/) | 🟢 |
| 029 | grupos-lider-chefe-guardas | Um chefe só por grupo (líder atrasado, principalmente com FIKA, não pode gerar dois chefes), guardas de chefe não nativo seguindo o chefe, e o estado de grupo em formação que o teleporte respeita | [029-grupos-lider-chefe-guardas/](./029-grupos-lider-chefe-guardas/) | 🟢 |
| 028 | pontos-proprios-spawn | Ligar de verdade a opção de pontos de spawn próprios (PMC, Scav, Sniper) do painel: hoje as listas são baixadas do servidor mas o spawn nunca as usa | [028-pontos-proprios-spawn/](./028-pontos-proprios-spawn/) | 🟢 |
| 027 | teleporte-combate-limpeza | Bot ou grupo em combate não é teleportado até o combate acabar; as limpezas pós-teleporte (esquecer o último inimigo e voltar à patrulha) passam a funcionar | [027-teleporte-combate-limpeza/](./027-teleporte-combate-limpeza/) | 🟢 |
| 026 | quantidade-minima-bots-vivos | Reposição de bots comuns (PMC/Scav) quando os vivos ficam abaixo de um mínimo por mapa (recomendado 3), sem esperar o cooldown de ondas, para o mapa não ficar vazio até o fim do cooldown | [026-quantidade-minima-bots-vivos/](./026-quantidade-minima-bots-vivos/) | 🟢 |
| 025 | tempo-primeira-onda-painel | O slider de espera da primeira onda do painel web não vale no jogo: grava em campo descartado, o painel lê um mapTimers vazio (sempre 60) e o cliente cai num fallback fixo de 30 s; o valor do painel (0 a 120 s) deve ser respeitado | [025-tempo-primeira-onda-painel/](./025-tempo-primeira-onda-painel/) | 🟢 |
| 024 | raiders-fora-limite-despawn | Raiders (pmcBot) nativos não nascem na Labs porque as ondas respeitam o teto de bots cheio de PMCs; tratar Raider e todos os demais bots especiais como especiais: ondas nativas sem teto de bots e fora de despawn/teleporte | [024-raiders-fora-limite-despawn/](./024-raiders-fora-limite-despawn/) | 🟢 |
| 023 | defeitos-reanalise-cortex | Sete defeitos achados na reanálise do Cortex (teleporte por representante, filtro de especiais, limpezas sem efeito, pontos próprios sem uso, dois chefes, guardas sem chefe, nascer à vista). Só notas, ainda sem spec; dividir ou não na sessão própria | [023-defeitos-reanalise-cortex/](./023-defeitos-reanalise-cortex/) | ⚪ |
| 022 | pausar-ondas-durante-join-peer | Host dispara novas ondas de spawn normalmente enquanto um peer está entrando na raid FIKA, competindo com o carregamento do jogador novo e piorando travamentos; pausar ondas novas durante o join | [022-pausar-ondas-durante-join-peer/](./022-pausar-ondas-durante-join-peer/) | 🟢 |
| 021 | medir-janela-real-spawn-bot | PERF-INSTR (item 018) só mede a chamada síncrona de `TryToSpawnInZoneAndDelay`, não a materialização real do bot (perfil, bundles, espera de peers no FIKA — até 120s); corrigir a janela medida e investigar por que o log parou numa raid de teste com invasão de peer | [021-medir-janela-real-spawn-bot/](./021-medir-janela-real-spawn-bot/) | 🟢 |
| 020 | pmc-preso-zona-raider-labs | PMCs comuns (pmcUSEC/pmcBEAR) spawnam em `BotZoneGate1`/`BotZoneGate2` na Labs — zonas fechadas exclusivas de Raiders (`pmcBot`) — e ficam presos se matando entre si; fallback genérico de zona (`GetRegularZones`/`IsValidSpawnZone`) não exclui zonas exclusivas de outro role | [020-pmc-preso-zona-raider-labs/](./020-pmc-preso-zona-raider-labs/) | 🟢 |
| 019 | otimizacao-teleporte-bot-despawn | `BotDespawnManager` faz reflection sem cache (`GetMethod`/`GetProperty` em `ForceBackToPatrol`/`ResetExternalAI`) a cada teleporte de bot, e o loop não escalona entre bots/grupos elegíveis no mesmo ciclo de 30s — causa provável dos engasgos (637ms) medidos durante o cooldown de onda no item 018 | [019-otimizacao-teleporte-bot-despawn/](./019-otimizacao-teleporte-bot-despawn/) | 🟢 |
| 018 | instrumentacao-tempo-spawn-stutter | Cronômetros temporários (gated por debug) em cada fase do spawn de bot (gerar perfil, pré-carregar, montar, revelar) + monitor de frame travado, pra medir custo real e correlacionar com hitches antes de decidir se vale investir em pré-montagem/reveal adiado | [018-instrumentacao-tempo-spawn-stutter/](./018-instrumentacao-tempo-spawn-stutter/) | 🟢 |
| 017 | config-adicional-sobrescreve-raider-nativo | `AdjustVanillaBossWaves` aplica a config de "bots adicionais" (pmcbot/Raiders) às ondas nativas de Raiders em Labs, zerando a chance nativa (16 ondas vanilla, 35-60%, viram 0%); deve ficar restrito à fila dinâmica/RandomRaiderGroup, igual pmcUSEC/pmcBEAR já ficam de fora | [017-config-adicional-sobrescreve-raider-nativo/](./017-config-adicional-sobrescreve-raider-nativo/) | 🟢 |
| 016 | elite-nao-nativo-clona-boss | Esquadrão de elite não-nativo (ex: Sanitar em Labs) clona o próprio boss em vez de usar os seguidores nativos dele; grupo de múltiplos deve ser exclusivo de Rogues/Raiders/Bloodhounds | [016-elite-nao-nativo-clona-boss/](./016-elite-nao-nativo-clona-boss/) | 🟢 |
| 015 | spawn-point-reviewer-debug | Ferramenta interna de validação visual e ajuste fino 3D (X/Y/Z) de pontos de spawn via câmera livre e persistência JSON | [015-spawn-point-reviewer-debug/](./015-spawn-point-reviewer-debug/) | 🔵 |
| 014 | sincronizacao-rede-cadaver-fika | Sincronização de rede (FIKA Coop) para replicação de eventos de conversão e remoção de cadáveres nos clientes convidados com zero-alloc | [014-sincronizacao-rede-cadaver-fika/](./014-sincronizacao-rede-cadaver-fika/) | ⚪ |
| 013 | estabilizacao-spawn-e-visual-cadaver | Snap seguro contra queda no limbo em Customs, preload de bundle MBSS, fallback de renderers e desacoplamento físico contra efeito catapulta | [013-estabilizacao-spawn-e-visual-cadaver/](./013-estabilizacao-spawn-e-visual-cadaver/) | 🔵 |
| 012 | otimizacao-stutter-spawn | Eliminação de stuttering via pre-warming assíncrono de bundles, staggered spawning (1.2s-1.5s), cache de LoS com filtro de 150m e amarração de esquadrões (líder/seguidores) | [012-otimizacao-stutter-spawn/](./012-otimizacao-stutter-spawn/) | 🔵 |
| 011 | perf-estoque-dificuldade | Estoque de perfis com teto por mapa e numa dificuldade só + etiqueta de dificuldade reescrita na escolha + sorteio de dificuldade valendo com SAIN (reverte premissa do 004) | [011-perf-estoque-dificuldade/](./011-perf-estoque-dificuldade/) | ⚪ |
| 010 | perf-spawn-pipeline-r2 | Rodada 2 de performance (AUD-01-04/05/06/07/08): spawner vanilla barrado na fonte, pool de perfis estável, fila sem cancelamento periódico, waves só com raid ativa, logs sob gate | [010-perf-spawn-pipeline-r2/](./010-perf-spawn-pipeline-r2/) | 🟢 |
| 009 | perf-config-cache-raid | Rodada 1 de performance (AUD-01-01/02/03): config do servidor cacheada por raid, poller de despawn só em raid e backoff em falha de fetch | [009-perf-config-cache-raid/](./009-perf-config-cache-raid/) | 🟢 |
| 001 | portabilidade-spt-4 | Portar e corrigir a inicialização do mod TRL-DynamicSpawn para a versão SPT 4.0 | [001-portabilidade-spt-4/](./001-portabilidade-spt-4/) | 🟢 |
| 002 | webui-nomenclaturas-e-ajustes | Ajustar nomenclaturas (Ondas, Bots) e reduzir slider de espera inicial para 0-120s no painel Web | [002-webui-nomenclaturas-e-ajustes/](./002-webui-nomenclaturas-e-ajustes/) | 🟢 |
| 003 | labs-exclusivo-pmc | Remover spawns de SCAVs em Labs e distribuir a cota do MaxBot exclusivamente para PMCs (BEAR/USEC) | [003-labs-exclusivo-pmc/](./003-labs-exclusivo-pmc/) | 🟢 |
| 004 | dificuldade-bots-sain-integration | Corrigir aplicação da dificuldade de bots e ignorar configuração do mod caso o SAIN esteja ativo | [004-dificuldade-bots-sain-integration/](./004-dificuldade-bots-sain-integration/) | 🟢 |
| 005 | revisao-bloqueadores-spawn | Revisar regras de bloqueio de spawn (visão, distância, safezone, colisão) eliminando conflitos | [005-revisao-bloqueadores-spawn/](./005-revisao-bloqueadores-spawn/) | 🟢 |
| 006 | otimizacao-fila-spawn-warmup | Investigar atrito no atingo do MaxBot durante warmup e garantir limpeza completa da fila de spawn | [006-otimizacao-fila-spawn-warmup/](./006-otimizacao-fila-spawn-warmup/) | 🟢 |
| 007 | rogues-armas-montadas | Investigar e corrigir motivo dos Rogues se posicionarem em armas montadas sem usá-las | [007-rogues-armas-montadas/](./007-rogues-armas-montadas/) | 🟢 |

## Legenda

- ⚪ Backlog · 🟡 Em progresso · 🟢 Entregue · 🔴 Cancelado

## Fluxo

1. `/add-backlog-item <mod> <descrição>` → cria entrada + invoca `/create-spec`
2. `/create-spec <ref>` → spec funcional (critérios de aceite + corner cases)
3. `/review-spec <ref>` → editor crítico da spec funcional
4. `/create-technical-spec <ref>` → pré-código com refs ao Assembly
5. `/review-technical-spec <ref>` → cria review-NN.md (incremental); resolver até zerar
6. `/code-mod <ref>` → implementa em `modded/`
