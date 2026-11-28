---
title: LootingBots — L02 — Decidir e procurar
mod: LootingBots 1.7.0
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-04)
executor: Claude (formato profundo)
---

# LootingBots — L02 — Decidir e procurar

> Fonte: `mods/SPT-LootingBots/original` (caminhos relativos a essa pasta). Lista: [`L02-lista-arquivos.txt`](L02-lista-arquivos.txt). Inventário: [`L02-inventario-membros.md`](L02-inventario-membros.md) (9 arquivos, 1780 linhas, 11 tipos).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **Como funciona o ciclo.** A cada 15 s o bot varre em volta dele, escolhe o loot mais próximo que serve, anda até lá, agacha e saqueia. Se morrer ou entrar em combate, tudo é cancelado.
- **A varredura é bem pensada para não pesar.** Só 3 bots varrem ao mesmo tempo, por um sistema de "fichas". A varredura se divide em muitos frames, cedendo a vez depois de cada objeto. Quem não acha nada 4 vezes seguidas fica 3 minutos sem procurar.
- **Pontos de pico que ainda sobram:** ordenar tudo por distância acontece de uma vez só, num frame. E cada candidato pede um cálculo de caminho na hora.
- **Prioridades:** corpo de quem o bot matou e airdrop passam na frente da varredura normal.
- **Dois bots no mesmo alvo:** uma lista compartilhada reserva o alvo. Ela funciona na varredura normal, mas some quando o saque falha.
- **Combate:** a camada perde a vez, e o cancelamento é imediato. O bot guarda o alvo e tenta voltar depois.
- **Defeitos achados:**
  - Para bots que não são PMC, o teste "cérebro ligado" cria uma lista nova **a cada frame**. É lixo de memória constante, em quase todo Scav.
  - O teste de "bot preso" mistura metros com metros ao quadrado, então fica impreciso de longe.
  - Item inalcançável é ignorado para sempre: o comentário diz "limpa a cada 2 minutos", mas nada limpa.
  - A fila de prioridades nunca descarta o que está longe e repete o cálculo a cada varredura.
- **Enquanto varre, o bot não anda.** A varredura é um estado do bot, e a patrulha fica pausada. Isso vem da leitura do código, sem teste em jogo.

## 2. Respostas às perguntas do bloco

1. **Como acha loot, e com que custo?** Uma esfera de 80 m pega os objetos interativos, ordena por distância e testa um a um (§4). O custo fica diluído em frames, menos a ordenação e os cálculos de caminho.
2. **Como decide, e se o caminho falhar?** Corpo: sempre serve. Container: basta estar aberto ou destrancado. Item solto: valor por célula, armadura melhor ou item pesquisável. Sem caminho, o alvo é ignorado para sempre (§6).
3. **Como evita dois bots no mesmo alvo?** Com `ActiveLootCache` (§7).
4. **Como responde ao cancelamento?** Na hora, pelo token (§5.2). O que acontece no meio de uma transferência fica para o L03.

## 3. Ritmo da varredura — `ScanScheduler`, `FindLootLogic` e `PeacefulLogic`

### 3.1 `ScanScheduler`

`LootingBots/Utilities/ScanScheduler.cs:3`. Uma pilha de fichas limita varreduras simultâneas. `Init` cria uma ficha para cada vaga de `MaxConcurrentScans` (`_tickets`, `_capacity`, `_init`). `CanStartScan` tira uma ficha, e `Return` devolve. Com capacidade 0 não há limite. `Reset` limpa no fim da raid.

**Lógica a aproveitar:** é um orçamento simples e barato, uma pequena versão do agendador do Cortex.

### 3.2 `FindLootLogic`

`LootingBots/Logic/FindLootLogic.cs:8`. Guarda `_lootingBrain`, `_lootFinder` e `_log`.

- `Update` (`LootingBots/Logic/FindLootLogic.cs:14`): sem espaço, desfaz a trava e sai, para não entrar em laço. Se não há varredura em curso e existe ficha, começa.
- `Stop` (`LootingBots/Logic/FindLootLogic.cs:37`) reinicia o tempo e cancela a varredura.

Essa lógica não dá nenhuma ordem de movimento, e o `Start` da camada pausa a patrulha. Pela leitura, **o bot fica parado enquanto varre**.

### 3.3 `PeacefulLogic`

`LootingBots/Logic/PeacefulLogic.cs:11`. Repassa para o nó de paz do jogo, `_baseLogic`, em `Update`. Usa `GClass266` (`PeacefulNode`) direto por nome ofuscado, o que quebra em atualização do jogo.

## 4. A busca — `LootFinder`, `LootType`, `PathExtensions` e `ColliderDistanceComparer`

`LootingBots/Components/LootFinder.cs:13`.

**Estado.** `_lootingBrain`, `_botOwner` e `_log`; o relógio `_scanTimer`; a trava `_lockUntilNextScan`; os limites `MaxEmptyAttempts` (3), `EmptyAttemptsCooldown` (180 s) e `_emptyAttempts`; o que o bot pode (`_containerLootingEnabled`, `_needsContainerSight`, `_itemLootingEnabled`, `_needsItemSight`, `_corpseLootingEnabled`, `_needsCorpseSight`); `IsScanRunning`, `_lootFinderCts`; as filas `_priorityLootableContainers` e `_priorityCorpses`; `_colliderPool`, que reaproveita o vetor de colisores.

`LootType` (`LootingBots/Components/LootFinder.cs:58`) diz o que é o alvo: nada, corpo, container ou item.

**Controle.**
- `Init` (`LootingBots/Components/LootFinder.cs:72`) lê as opções uma vez e assina airdrop e morte (`OnKillTarget`, `LootingBots/Components/LootFinder.cs:93`).
- `ResetScanTimer`, respeitando a trava.
- `BeginSearch` (`LootingBots/Components/LootFinder.cs:106`) tenta as prioridades e, se não houver, começa a varredura normal.
- `ForceScan`, `OverrideNextScanTime` e `SetLockUntilNextScan` são os comandos externos do L01.
- `StopFindingLoot` cancela.
- `OnDestroy` cancela e desfaz as assinaturas. Disciplina boa.

### 4.1 Varredura normal — `FindLootAsync`

`LootingBots/Components/LootFinder.cs:165`:

1. pega um vetor de 3000 colisores do pool (`Rent`, `LootingBots/Components/LootFinder.cs:169`);
2. faz `OverlapSphereNonAlloc` com o maior dos alcances (`LootingBots/Components/LootFinder.cs:188`) e cede a vez;
3. ordena por distância com `Array.Sort` (`LootingBots/Components/LootFinder.cs:208`), usando `ColliderDistanceComparer`, cujo `Compare` lê `bounds` dos dois lados a cada comparação;
4. testa cada colisor, cedendo a vez com `Task.Yield`:
   - identifica o tipo: corpo de bot, container ativo e destrancado, ou item solto;
   - item solto só entra se for pesquisável, armadura melhor que a do bot, ou valioso o bastante com espaço;
   - pula o que está ignorado ou reservado;
   - calcula o destino e confere alcance e visão;
   - reserva e define o alvo;
5. no fim, conta tentativas vazias. Na quarta seguida, fica 180 s sem procurar (`LootingBots/Components/LootFinder.cs:365`).

⚠️ **Picos.** A ordenação roda num frame só, chamando código nativo em cada comparação. O limite `maxRangeCalculations` (`LootingBots/Components/LootFinder.cs:217`) conta só caminho achado e longo: caminho que falha (`dist` = -1) não conta (`LootingBots/Components/LootFinder.cs:324`). Em lugar com muitos alvos sem caminho, são vários cálculos síncronos, embora um por vez.

**Lógica a aproveitar:** ceder a vez entre objetos, pool de vetor, ordenar antes para parar no primeiro bom, e recuar quando a região está vazia.

### 4.2 Prioridades — `FindPrioritizedLoot`

`LootingBots/Components/LootFinder.cs:382`. Roda antes da varredura e **sem ceder a vez**.

- Airdrops vêm de `OnAirdropLanded` (`LootingBots/Components/LootFinder.cs:580`).
- Corpos de quem o bot matou vêm de `OnKilledEnemyPlayer` (`LootingBots/Components/LootFinder.cs:590`). Sem teste de visão, "porque foi ele que matou".

⚠️ **Defeito:** alvo fora de alcance volta para a fila e nunca sai. Cada varredura repete um cálculo de caminho síncrono para cada um deles, no mesmo frame. O custo cresce com as mortes e os airdrops do bot.

### 4.3 Testes — `IsLootInRange`, `IsLootInSight` e `GetDestination`

- `IsLootInRange` (`LootingBots/Components/LootFinder.cs:503`) usa `CalcPath` (`BotMover.cs:457`), síncrono, e mede o caminho real com `CalculatePathLengthWithMaxRange` (`LootingBots/Components/LootFinder.cs:633`), de `PathExtensions`, que para ao passar do alcance.
- `IsLootInSight` (`LootingBots/Components/LootFinder.cs:524`) só lança raio se a opção pedir. Por padrão, não pede: o bot "sabe" do loot através da parede.
- `GetDestination` (`LootingBots/Components/LootFinder.cs:552`) acha um ponto na malha perto do alvo e o afasta 1,5 m, com dois `SamplePosition`.
- `ExceptionHandler` registra erro e ignora cancelamento.

## 5. O cérebro — `LootingBrain`

`LootingBots/Components/LootingBrain.cs:10`.

**Estado.** `BotOwner`, `InventoryController`; o alvo (`ActiveLoot`, `ActiveLootType`, `Destination`, `LootObjectPosition`, `DistanceToLoot`); as listas `IgnoredLootIds` e `NonNavigableLootIds`; `IsPlayerScav`; `ForceBrainEnabled`; `LootTaskRunning`; `LootingStartDelay` (2,5 s para simular abrir o inventário); `PeformanceTimerInterval` (3 s); `_isDisabledForPerformance`, `_performanceTimer`, `_log`, `_lootingCts`, `_lootTimer` e `_itemsToLoot`.

`LockUntilNextScan` (`LootingBots/Components/LootingBrain.cs:37`) não é usado: quem vale é o de `LootFinder`.

### 5.1 Por frame — `Update`

- `Init` e `Start` (`LootingBots/Components/LootingBrain.cs:135`) montam o estado. `Start` entra no limite de bots ativos ou desliga o cérebro.
- `Update` (`LootingBots/Components/LootingBrain.cs:166`) revê esse limite a cada 3 s, chama `UpdateDoorInteractionStatus` todo frame, para abrir portas (`LootingBots/Components/LootingBrain.cs:224`), e limpa o alvo se ele sumiu.

⚠️ **Defeito, lixo por frame:** `IsBrainEnabled` passa por `IsBotEnabled`, e para quem não é PMC isso chama `IsBoss`, que cria uma lista nova por chamada (`LootingBots/Utilities/BotTypes.cs:146`). A camada lê `IsBrainEnabled` a cada frame e o `Update` também. Pelo menos duas listas por frame por Scav.

### 5.2 Saquear e cancelar

- `StartLooting` (`LootingBots/Components/LootingBrain.cs:253`) cria o token com tempo-limite de 180 s (`LootingBots/Components/LootingBrain.cs:258`) e escolhe a rotina.
- `StopLooting` (`LootingBots/Components/LootingBrain.cs:279`) cancela. `OnDestroy` também.
- `LootCorpseAsync` (`LootingBots/Components/LootingBrain.cs:302`): pega os itens do corpo por ordem de prioridade, espera e transfere.
- `LootContainerAsync` (`LootingBots/Components/LootingBrain.cs:343`): abre se fechado, espera, transfere e fecha.
- `LootItemAsync` (`LootingBots/Components/LootingBrain.cs:393`): transfere.
- As três terminam em `OnLootTaskEnd` (`LootingBots/Components/LootingBrain.cs:427`), num `finally`: ignora o alvo se deu certo, atualiza arma e espaço e recalcula o poder do bot. Sempre roda, inclusive no cancelamento.
- `ExceptionHandler` registra.

⚠️ **Falha sem ser cancelamento:** `OnLootTaskEnd` com falha mantém `ActiveLoot` (`LootingBots/Components/LootingBrain.cs:434`), então o bot volta a tentar o mesmo alvo a cada 2 s. Depende de quando a transferência devolve falso, o que o L03 confere. Ao mesmo tempo, a reserva é liberada e outro bot pode pegar o alvo.

### 5.3 Decisão e limpeza

- `UpdateGridStats` atualiza o espaço livre.
- `IsLootIgnored` (`LootingBots/Components/LootingBrain.cs:452`) testa as duas listas.
- `IsValuableEnough` (`LootingBots/Components/LootingBrain.cs:461`) usa valor **por célula**.
- `HandleNonNavigableLoot` (`LootingBots/Components/LootingBrain.cs:473`) marca o alvo sem rota. O comentário de `NonNavigableLootIds` diz que limpa a cada 2 minutos, mas nada limpa: vale para a raid toda.
- `IgnoreLoot`, `Cleanup`, `CleanupLoot` e `SetLoot` cuidam do alvo.

## 6. Ir até o alvo — `LootingLogic`

`LootingBots/Logic/LootingLogic.cs:10`. Guarda `_lootingBrain`, `_log`, `_closeEnoughTimer`, `_moveTimer`, `_stuckCount`, `_navigationAttempts` e `_destination`.

- `Update` chama `TryLoot` se não estiver saqueando. `Stop` zera tudo e cancela o saque.
- `TryLoot` (`LootingBots/Logic/LootingLogic.cs:45`): a cada 2 s confere se chegou. Se chegou, agacha, olha e saqueia. Se não, fica de pé e anda. A cada 4 s tenta mover.
- `TryMoveToLoot` (`LootingBots/Logic/LootingLogic.cs:134`): pede o caminho **uma só vez**, na primeira tentativa (`LootingBots/Logic/LootingLogic.cs:158`). Desiste com 2 checagens preso ou 30 tentativas, cerca de 2 minutos. Caminho parcial segue, com aviso.
- `IsCloseEnough` (`LootingBots/Logic/LootingLogic.cs:208`): cerca de 0,92 m na horizontal e 0,5 m na vertical.
- `IsBotStuck` (`LootingBots/Logic/LootingLogic.cs:244`): movimento menor que 0,3 entre checagens.
- `HasLOS` (`LootingBots/Logic/LootingLogic.cs:111`) não tem chamador. Código morto.

⚠️ **Defeito, unidades misturadas.** `DistanceToLoot` entra em metros pelo `SetLoot`, mas `IsCloseEnough` grava a distância **ao quadrado** (`LootingBots/Logic/LootingLogic.cs:229`). Daí:
- `slowDown` testa menor que 6 (`LootingBots/Logic/LootingLogic.cs:57`), o que dá cerca de 2,4 m, e o comentário fala em 4 m;
- `IsBotStuck` compara quadrados: longe, um passinho muda muito o número, e o bot preso pode não ser notado.

## 7. Reserva — `ActiveLootCache`

`LootingBots/Utilities/LootCache.cs:10`. Dicionário `ActiveLoot` de alvo para bot, compartilhado, e `ActivePlayers`.

- `Init` guarda os humanos vivos uma vez só, então quem entra depois fica de fora.
- `Reset` limpa.
- `CacheActiveLootId` reserva. `IsLootInUse` consulta.
- `Cleanup` (`LootingBots/Utilities/LootCache.cs:58`) tira as reservas do bot, comparando pelo nome, com a lista de apoio `_keysToRemoveScratch`.

Reserva só entre bots: **não** bloqueia jogador.

**Lógica a aproveitar:** reservar antes de andar. No Cortex, a reserva pode ser do grupo.

## 8. Apoios — `NonLinqUtils`

`IsChangingWeaponNonLinq` e `HasAnyHandsActionNonLinq` testam eventos ativos do inventário sem LINQ, para o L03.

## 9. Diferenças do fork

Não há fork de lógica neste bloco.

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| L2-C1 | Fichas limitam varreduras, com recuo em região vazia. | **Aproveitar a lógica** no agendador, com código próprio. |
| L2-C2 | Varredura dividida em frames, mas com ordenação e prioridades num frame só. | Dividir tudo, e usar índice de loot por região em vez de varrer por bot. |
| L2-C3 | Varredura é estado do bot, que fica parado. | Procurar em segundo plano, sem parar o bot. |
| L2-C4 | Loot conhecido através da parede por padrão. | Ligar o saque à percepção: o bot só vai ao que viu, ouviu ou conhece. |
| L2-C5 | Prioridade para quem o bot matou e airdrop. | **Aproveitar a lógica**, com descarte do que ficou longe. |
| L2-C6 | Reserva de alvo entre bots. | **Aproveitar a lógica**, no nível do grupo. |
| L2-C7 | Cancelamento por token e `finally` que sempre limpa. | **Aproveitar a lógica**: toda tarefa longa do bot termina limpa. |
| L2-C8 | Lista nova por frame e unidades misturadas. | Evitar: nada de alocação no caminho quente, e unidade no nome do campo. |
| L2-C9 | Alvo sem rota ignorado para sempre. | Esquecer depois de um tempo, porque a rota pode abrir. |

## Errata

- **2026-11-04 (achado no L03):** o §5.2 deixou em aberto o laço de nova tentativa depois de falha. A transferência quase sempre devolve sucesso, então o laço só acontece depois de uma exceção. Detalhe no [L03 §4.5](L03-inventario.md).
