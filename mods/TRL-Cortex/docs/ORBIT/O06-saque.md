---
title: ORBIT — O06 — Saque: sessão, corpo, container e item solto
mod: ORBIT 1.2.1 (original) + forks 1.2.2 e 1.2.3 como delta
date: 2026-11-05
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-05)
executor: Claude (formato profundo)
---

# ORBIT — O06 — Saque: sessão, corpo, container e item solto

> Fonte: `mods/ORBIT/original` (caminhos relativos a essa pasta). Lista: [`O06-lista-arquivos.txt`](O06-lista-arquivos.txt). Inventário: [`O06-inventario-membros.md`](O06-inventario-membros.md) (8 arquivos, 2677 linhas).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **O bot saqueia como uma pessoa.** Ele para, agacha, olha para o alvo e vê os itens aos poucos: abrir leva 2,5 s, e cada item aparece em seguida. Equipamento fica por último.
- **Decide pelo valor por espaço.** Item barato que ocupa muito fica para trás. O limite depende da personalidade, e dinheiro, granada de fragmentação e dogtag sempre entram.
- **Scav é diferente:** pega cada item por sorte, com 30% de chance.
- **Combate cancela na hora.** O bot fecha o container e larga tudo. Bom, mas tem um defeito: o esquadrão nunca mais volta àquele ponto, mesmo que a briga tenha sido só uma interrupção.
- **Prova do furo do O05:** o log tem 61 erros de um esquadrão com membro destruído que seguia na lista.
- **Comparado ao LootingBots:** o saque do ORBIT é mais humano e ligado ao plano do esquadrão. O LootingBots é melhor em limitar custo e em trocar equipamento.
- **Preço:** vem da tabela base do jogo. O ORBIT tem uma solução boa para servidor headless, onde essa tabela não existe.

## 2. Respostas às perguntas do bloco

1. **Como é uma sessão de saque, do início ao fim?** §3 e §4.
2. **Como responde ao combate e ao cancelamento?** §5.
3. **Como compara com o LootingBots em custo e controle?** §7.

## 3. A sessão — `LootContainerAction`, `BotLootState`, `ILootHandler`, `LootKind` e `OrbitLootHandler`

Quando o bot chega e ganha a reserva, `LootContainerAction` (`Orbit/Tasks/Actions/LootContainerAction.cs:19`) assume com nota 0,75, acima da ida ao objetivo. `BotLootState` (`Orbit/Tasks/Actions/LootContainerAction.cs:655`) cuida da sessão, e `OrbitLootHandler` (`Orbit/Looting/OrbitLootHandler.cs:18`), preso ao bot, faz o trabalho em tarefa assíncrona (`RunAsync`, `Orbit/Looting/OrbitLootHandler.cs:168`). `ILootHandler` (`Orbit/Looting/ILootHandler.cs:7`) é o contrato entre os dois, e `LootKind` (`Orbit/Looting/LootKind.cs:3`) diz o tipo.

`FreezeBotForLootSession` (`Orbit/Looting/OrbitLootHandler.cs:242`) agacha e trava o movimento, porque mexer nas armas com o bot andando quebrava o motor do jogo.

**Tempos.** Abrir container leva 2,5 s (`ContainerOpenAnimMs`, `Orbit/Looting/OrbitLootHandler.cs:23`). A busca começa em 1,5 s, e cada item aparece 0,4 s depois do anterior (`PerItemRevealMs`, `Orbit/Looting/OrbitLootHandler.cs:25`), até 8 s. No corpo, o que está à vista sai a cada 0,8 s (`InstantGrabDelayMs`, `Orbit/Looting/OrbitLootHandler.cs:27`), e bolsos, colete e mochila usam a busca.

**Quatro fases, em corpo e container** (`LootCorpseAsync`, `Orbit/Looting/OrbitLootHandler.cs:609`, e `LootContainerDrainAsync`, `Orbit/Looting/OrbitLootHandler.cs:337`):

1. Pega os itens comuns (`DrainProgressiveAsync`, `Orbit/Looting/OrbitLootHandler.cs:1016`).
2. Avalia armas e equipamentos, sem mexer em nada.
3. Tira as peças das armas que não vai usar.
4. Faz a troca por último, com 2,5 s de espera entre cada uma.

O motivo: trocar arma no meio de outras operações travava o jogo. Em container, só usa slot vazio. Trocar o que já veste vale só em corpo. Detalhes no O07.

**Item solto** (`LootLooseItemAsync`, `Orbit/Looting/OrbitLootHandler.cs:1046`) usa a animação de ajoelhar do jogador.

**No coop:** a transferência passa por `TryRunNetworkTransaction` (`Orbit/Looting/OrbitLootHandler.cs:1333`), o caminho sincronizado do jogo.

**Depois da sessão.** `TryScavengeSweep` (`Orbit/Tasks/Actions/LootContainerAction.cs:559`) procura outro item perto e o bot anda até ele, como um jogador pegando coisas vizinhas.

⚠️ Esse passo usa a cobertura padrão (`LootCoverage`, `Orbit/Tasks/Actions/LootContainerAction.cs:575`), e não a da personalidade, usada na entrada da célula.

**Lógica a aproveitar:** tempos humanos, e equipamento sempre por último.

## 4. O que o bot pega — `ItemPriceLookup`, `HandbookPriceCache`, `LootConfig`, `LootStats` e `DrainEntry`

`ValidatePickup` (`Orbit/Looting/OrbitLootHandler.cs:1251`) decide item a item:

1. **Sempre pega:** dinheiro, granada de fragmentação e dogtag (`IsValueGateBypass`, `Orbit/Looting/OrbitLootHandler.cs:1408`).
2. **Pega se serve:** carregador e munição da arma que ele terá **no fim** da sessão (`FitsPostSwapWeapon`, `Orbit/Looting/OrbitLootHandler.cs:1431`). Boa ideia: olha o futuro, não o presente.
3. **Scav comum:** sorteio de 30% (`ScavLootChancePct`, `Orbit/Looting/LootConfig.cs:23`).
4. **Os outros:** valor por espaço acima do limite (`GetPricePerSlot`, `Orbit/Looting/ItemPriceLookup.cs:23`). O limite vai de 0 a 20 mil rublos conforme a personalidade, e o padrão é 5 mil (`DefaultMinPickupPrice`, `Orbit/Looting/OrbitLootHandler.cs:22`).

⚠️ Timmy tem limite 0, para pegar quase tudo. Mas `GetMinPickupPrice` (`Orbit/Looting/OrbitLootHandler.cs:291`) trata 0 como "sem valor" e usa os 5 mil do padrão. Na prática, Timmy fica tão exigente quanto Cautious.

**Preço.** `ItemPriceLookup` (`Orbit/Looting/ItemPriceLookup.cs:7`) usa a tabela base do jogo. Em servidor headless essa tabela não existe, e todo item valeria zero. `HandbookPriceCache` (`Orbit/Looting/HandbookPriceCache.cs:19`) busca os preços no servidor SPT uma vez, com o arquivo em disco como reserva. **Isso vale direto para o Cortex**, que precisa funcionar em headless.

**Depois de não pegar nada.** `ApplyValueSkipBlacklist` (`Orbit/Tasks/Actions/LootContainerAction.cs:420`) descarta o ponto só para quem recusaria também. Um colega menos exigente ainda pode ir. Esperto.

**Limite para sair.** `CheckExtractTrigger` (`Orbit/Tasks/Actions/LootContainerAction.cs:314`) soma o loot do grupo e compara com a soma dos limites. `CheckSoloLootExtract` (`Orbit/Tasks/Actions/LootContainerAction.cs:376`) dá 50% de chance de um membro sair sozinho ao passar do próprio limite. `ReevaluateExtractOnDeath` (`Orbit/Tasks/Actions/LootContainerAction.cs:266`) cancela a saída se o morto carregava o que justificava sair, e os outros vão buscar o corpo se ele valia mais de 100 mil.

`LootStats` (`Orbit/Looting/LootStats.cs:3`) guarda esses totais, e `DrainEntry` (`Orbit/Looting/OrbitLootHandler.cs:1549`) é um item da fila.

## 5. Combate e cancelamento — `BotLootState`

`Tick` (`Orbit/Tasks/Actions/LootContainerAction.cs:759`) confere a cada frame. Se o bot vê inimigo ou leva tiro (`HaveEnemy`, `Orbit/Tasks/Actions/LootContainerAction.cs:790`), `Cancel` (`Orbit/Tasks/Actions/LootContainerAction.cs:810`) fecha o container e para tudo, sem esperar a troca de camada. Bot ajoelhado não fica exposto.

⚠️ **Interrupção vira descarte.** O ramo de falha coloca o ponto em `CompletedPoiIds` (`Orbit/Tasks/Actions/LootContainerAction.cs:158`) sem distinguir o motivo. O comentário cita o próprio "combat interrupt". Portanto, se a luta interrompe um saque, o esquadrão nunca volta àquele corpo ou container, mesmo que seja o corpo que ele matou. A regra existe para evitar laço em ponto quebrado, mas pega o caso errado.

**Vigias de saque:** 30 s sem nenhum progresso (`LootSessionInactivityTimeoutSeconds`, `Orbit/Looting/OrbitLootHandler.cs:69`), 25 s sem a sessão começar (`LootingWatchdogSeconds`, `Orbit/Tasks/Actions/LootContainerAction.cs:28`) e 210 s de teto (`StuckLootTimeoutSeconds`, `Orbit/Tasks/Actions/LootContainerAction.cs:662`).

⚠️ Comentário errado: ele diz que a sessão tem tempo-limite próprio de 180 s (`LootTimeout`, `Orbit/Looting/LootConfig.cs:11`). Esse valor só serve de base para o teto de 210 s.

**Lógica a aproveitar:** cancelar na hora, e distinguir "interrompido" de "quebrado". Interrompido volta depois da luta.

## 6. O que o log de 02/11 mostra — `OrbitLootHandler`

**Membro destruído na lista.** `Isadora Rola` gerou 61 erros em `CheckExtractTrigger`, ao ler `gameObject` de um membro. O jogador daquele membro já tinha sido destruído, mas ele seguia no esquadrão. É prova direta do furo do [O05 §7](O05-estrategia-extracao.md). O fork 1.2.3 evita o erro, sem tirar o membro da lista.

**Errata (2026-11-06).** O handler de saque não é removido quando o objeto do bot volta ao pool, e um bot novo pode herdar o handler do bot extraído ([O05 §7](O05-estrategia-extracao.md)). Isso explica o `Рауль Морган` melhor do que a remoção por outro sistema. No fork 1.2.3, `IsBotAliveAndValid` recusaria esse bot, e o bot novo deixaria de saquear em silêncio.

**Trimadol fantasma.** `Elma Maria` repetiu 162 vezes a tentativa em item sem conteúdo. `LootLooseItemAsync` sai logo, e a sessão conta como sucesso sem nada pego. Pela leitura, o ponto deveria sair da lista do esquadrão depois disso, e **não fechei por que repetiu**. Também pode ser que ninguém tenha pegado o item, e o bot só tenha repetido sem sucesso (observação do usuário, 2026-11-05). O fork 1.2.3 trata o caso como item fantasma e remove o ponto de vez.

⚠️ `_cycleWarningSeen` (`Orbit/Looting/OrbitLootHandler.cs:984`) é estático e nunca é limpo. Cresce muito pouco.

## 7. Comparação com o LootingBots

| Critério | ORBIT | LootingBots |
|---|---|---|
| Custo | Sessão leve, mas caminhos e busca por ponto ficam no despacho (O03) | Limitado por fichas e recuo |
| Controle | Embutido no plano do esquadrão | 5 comandos, por fora |
| Cancelamento | Imediato, mas descarta o ponto | Imediato, exceto em esperas do inventário |
| Inventário | Fases e equipamento por último, com rollback (O07) | Troca antes de transferir, reconhece plate carrier |
| Realismo | Tempos humanos, valor por espaço, munição futura | Mais simples |

Com a decisão em formação (perguntas §9), o saque fica dentro do Cortex. A parte boa de cada um cabe junto: fases e tempos do ORBIT, fichas e troca do LootingBots.

## 8. Diferenças dos forks

- **1.2.2:** isola o erro por agente e melhora `SumSquadLootedAlive` (item 002).
- **1.2.3:** acrescenta `IsBotAliveAndValid`, `InvalidTargetEncountered` e `TargetWasInvalid` (item 003), que tratam bot desmontado e item fantasma, e completa a checagem de objeto destruído.

Esses remendos tratam o sintoma. A causa é o ORBIT não saber que o bot saiu.

## 9. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| O6-C1 | Sessão com tempos humanos e equipamento por último. | **Aproveitar a lógica**. |
| O6-C2 | Valor por espaço, com limite por personalidade e itens que sempre entram. | **Aproveitar a lógica**. |
| O6-C3 | Munição da arma que o bot terá no fim da sessão. | **Aproveitar a lógica**. |
| O6-C4 | Cancelar na hora ao entrar em combate. | **Aproveitar a lógica**. |
| O6-C5 | Interrupção de combate descarta o ponto para sempre. | Distinguir interrompido de quebrado. Interrompido volta. |
| O6-C6 | Preço pelo servidor quando a tabela do jogo não existe. | **Aproveitar a lógica**: o Cortex precisa rodar em headless. |
| O6-C7 | Descartar ponto só para quem recusaria. | **Aproveitar a lógica**. |
| O6-C8 | Cancelar a saída se o morto levava o motivo, e buscar o corpo. | **Aproveitar a lógica**. |
| O6-C9 | Três vigias de saque, com um comentário errado. | Entra na regra única de progresso (O5-C4). |
| O6-C11 | Bot repete alvo impossível sem limite. | Limite de tentativas, com memória respeitada por todo sorteio ([perguntas §13](../perguntas-para-depois.md)). |
| O6-C10 | Saque embutido, fases do ORBIT e fichas do LootingBots. | Levar para o fechamento (perguntas §9). |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `LootConfig`

`LootingEnabled = config.Bind("01. Essentials", "Enable looting", LootingFactionsDefault,` · `DetectDistance = config.Bind(section, "Detect loot distance (m)", 80f,` · `CorpseRequiresSightOrSquadKill = config.Bind(section, "Corpse requires LoS or squad kill", true,` · `ExtractAllowedFor = config.Bind(section, "Extract allowed for", ExtractFaction.Pmc \| ExtractFaction.PlayerScav,` · `ExtractAtLootValuePlayerScav = config.Bind("03. PlayerScav", "Extract at loot value (₽)", 200000f,` · `SoloLootExtractChancePct = config.Bind(section, "Solo extract on own loot threshold (%)", 50,` · `EmergencyExtractEnabled = config.Bind("01. Essentials", "Emergency extract when wounded", true,` · `ScavLootChancePct = config.Bind(section, "Scav: per-item loot chance (%)", 30,` · `LootingFactionsDefault` · `LootTimeout` · `ExtractAtLootValuePmc` · `LootingEnabled` · `DetectDistance` · `CorpseRequiresSightOrSquadKill` · `ExtractAllowedFor` · `ExtractAtLootValuePlayerScav` · `SoloLootExtractChancePct` · `EmergencyExtractEnabled` · `SwapMargin` · `_initialized` · `Init` · `section`

### `OrbitLootHandler`

`DefaultMinPickupPrice` · `InitialSearchMs` · `MaxRevealCapMs` · `CorpseLootableSlotsPmc` · `CorpseLootableSlotsNonPmc` · `SearchableCorpseSlots` · `_bot` · `_cts` · `_lastLootActivityTime` · `LootSessionInactivityTimeoutSeconds` · `BumpLootActivity` · `_currentSourceRoot` · `_swappedWeaponIds` · `_allowWeaponSwapPath` · `_postSwapWeapons` · `Stats` · `LootTaskRunning` · `CurrentTarget` · `CurrentTargetKind` · `ApproachPosition` · `TargetWorldPosition` · `ForceEnabled` · `Nick` · `Init` · `Update` · `StartLooting` · `LookAtLootTarget` · `UnfreezeBotAfterLootSession` · `StopLooting` · `Cancel` · `GetMinPickupPrice` · `LootContainerAsync` · `ResolveBestGearForEmptySlot` · `CanEquipWeaponIntoEmptySlot` · `IsDescendantOfWeaponSet` · `maxDepth` · `TransferItemAsync` · `SyncBotWeaponStateAfterSwap` · `WaitForHandsControllerSettleAsync` · `maxWaitMs` · `pollIntervalMs` · `SyncBotWeaponStateAtSessionEnd` · `IsDescendantOfSwappedWeapon` · `PickupLooseAsync` · `ValidatePickup` · `IsBotScav` · `FindPlace` · `RunTransactionAsync` · `RecordPickup` · `EnumerateItemsForDrain` · `CollectImmediateChildren` · `IsValueGateBypass` · `FitsPostSwapWeapon` · `ResolvePostSwapWeapons` · `DescribeFreeSpace` · `AppendSlotFreeSpace`

### `DrainEntry`

`Path`

### `LootContainerAction`

`UtilityScore` · `LootingWatchdogSeconds` · `_states` · `_lootingStartTime` · `UpdateScore` · `Update` · `UpdateAgent` · `ScavengeSweepMaxCandidates` · `SumSquadLootedAlive` · `ReevaluateExtractForSquad` · `ReevaluateExtractOnDeath` · `CheckExtractTrigger` · `CheckSoloLootExtract` · `ApplyValueSkipBlacklist` · `GetOrResolveAgentMiniLootThreshold` · `ResolveFallbackThreshold` · `IsBotScavProfile` · `GetOrResolveAgentExtractThreshold` · `Deactivate`

### `BotLootState`

`_agent` · `_location` · `_brain` · `_lootedAtStart` · `_beganAt` · `_started` · `IsDone` · `Success` · `ItemsTaken` · `Begin` · `CleanupBrainTarget`

### `HandbookPriceCache`

`_prices` · `Loaded` · `Count` · `TryGet` · `Init` · `LoadFromHttp` · `LoadFromDisk` · `ParseHandbook`

### `ItemPriceLookup`

`SumInventoryWorth`

### `LootStats`

`TotalGained` · `InventoryValue` · `SpawnValue` · `FreeGridCells` · `LastItemsTaken` · `LastMaxPerSlotSeen` · `LastHadBypassItem`
