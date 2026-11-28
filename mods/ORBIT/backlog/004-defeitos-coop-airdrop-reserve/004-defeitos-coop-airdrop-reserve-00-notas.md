# 004 — Defeitos de coop, airdrop e Reserve (notas para depois)

**Mod:** ORBIT
**Status:** ⚪ Backlog. Só anotação, sem spec nem código ainda.
**Criado:** 2026-11-05
**Origem:** bloco O03 da reanálise do Cortex ([O03-pontos-de-interesse.md](../../../TRL-Cortex/docs/ORBIT/O03-pontos-de-interesse.md)).

## Por que existe

A leitura do O03 achou defeitos que seguem iguais no original e nos forks 1.2.2 e 1.2.3. Se o Cortex absorver o ORBIT, talvez não valha corrigir aqui. Decidir antes de abrir spec.

## O que anotar

1. **Corpo de convidado no coop.** `CorpseRegistrationPatch` fica em `Player.CreateCorpse`, e o `ObservedPlayer` do FIKA cria o corpo sem chamar a base. Bots não são enviados ao corpo de um convidado. Em headless, valeria para todos os humanos.
2. **Item pego por convidado.** `InventoryChangePatch` fica em `Player.OnItemAddedOrRemoved`, e o `ObservedPlayer` deixa esse método vazio. O item continua no mapa do ORBIT. Pista em raid, sem prova: `Elma Maria`, 162 tentativas num Trimadol sem item, log de 02/11.
3. **Airdrop.** `OnAirdropLanded` é chamado, mas nada assina. Bots nunca vão a airdrop.
4. **Reserve.** `SquadCanUseWaypoint` recusa toda saída de `RezervBase`, então bot nunca extrai nesse mapa. Efeito completo a ver no O05.
5. **Repescagem de `PickFromCell`.** Perde filtros que o comentário diz manter: saída verificada, portas, andar e recusa por valor. Pode reenviar esquadrão a saída inalcançável. Vem da leitura, não foi visto em raid.
6. **Sorteio de porta que falhou.** `RollForceUnlockForPick` marca o ponto como concluído, mas `AssignWaypoint` devolve o mesmo ponto. O esquadrão faz a viagem perdida.
7. **Bot atravessando porta fechada.** `OpenDoor` desliga a colisão do bot com a porta. Se o jogo ignora a interação em silêncio, nada devolve a colisão: a porta segue fechada e o bot passa. Causa mais provável pela leitura, sem prova em log.
8. **Porta no coop.** Destrancar e gravar `DoorState` à mão não passam pelo caminho que o FIKA envia aos convidados. Sem teste em raid.
9. **Bot entra e sai de sala trancada.** O teleporte de resgate escolhe ponto ligado ao objetivo sem conferir parede nem porta. Relato de um amigo do usuário: bot em sala trancada, saiu sem abrir, e sala marcada vazia. Para provar, jogar com "Quiet logging" desligado e procurar `idle-island rescue`, `granted force-unlock` e `LOCKED-DOOR OPENED`.
10. **PMC abre porta trancada sem chave.** Chance de 10% a 60%, e 100% se o ponto é objetivo principal. É recurso do mod, não defeito, mas esvazia sala marcada.
11. **Rollback do colete pula no cancelamento (`modded-V2`).** O rollback só roda quando a transferência devolve falha. Cancelamento vem como exceção, e os itens ficam no colete do corpo. Os trocadores também não avisam o vigia de 30 s, e cada item espera 2,5 s: um colete com 12 itens já dispara o vigia. Melhor saída: trocar antes de transferir (O07 §7).
12. **Mochila perde itens em falha no meio.** `BackpackSwapper` não tem rollback em nenhum fork, embora o comentário diga que nada se perde.
13. **Handler de saque preso ao objeto do pool.** `OrbitLootHandler` não é removido quando o bot extrai, e um bot novo no mesmo objeto herda o bot antigo. Causa mais provável do `Рауль Морган`. Correção simples: remover o componente ao voltar ao pool, como faz o `ReturnToPoolPatch` do QuestingBots, ou chamar `Init` sempre.

## Liga com

Item [001](../001-lista-jogadores-invasao-raid/) (lista fixa de humanos) e item 033 do FIKA.
