---
title: SAIN — S06 — Estado por inimigo
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude
---

# SAIN — S06 — Estado por inimigo

> Fonte: `mods/SAIN/original` (caminhos relativos a essa pasta). Lista: [`S06-lista-arquivos.txt`](S06-lista-arquivos.txt). Inventário: [`S06-inventario-membros.md`](S06-inventario-membros.md) (13 arquivos, 3774 linhas, 21 tipos). A visão por inimigo está no [S04 §4](S04-visao-luz.md) e a audição por inimigo no [S05 §3.6](S05-audicao.md).
> Contexto vanilla: EFT núcleo [N06a](../EFT-NUCLEO/N06a-percepcao-do-inimigo.md) (`EnemyInfo`, `BotEnemiesController`).

## 1. Resumo em linguagem simples

- **Cada bot guarda, para cada inimigo, uma ficha `Enemy` própria** por cima da ficha vanilla (`EnemyInfo`). A ficha tem:
  - visão (S04) e audição (S05);
  - lugares conhecidos: último visto, último ouvido, último visto pelo grupo, último ouvido pelo grupo;
  - caminho até ele;
  - status: me atirou, atirou em mim, está me olhando, recarregando, curando, saqueando, com granada;
  - fator de mira.
  
  O controle de inimigos escolhe o **alvo** (o `GoalEnemy`) e o escreve na memória vanilla.
- **Quando o bot "conhece" um inimigo:** enquanto a última informação tem menos de `ForgetEnemyTime` (por personalidade, S14), ou enquanto ele ainda procura os lugares conhecidos desse inimigo. Depois de 400 s sem nada, esquece sempre.
- **Escolha do alvo:**
  1. luta próxima, se houver;
  2. senão o visível mais perto, trocando para um atirador visível se ele estiver 25% mais perto;
  3. senão quem atirou no bot nos últimos 2 s;
  4. senão o alvo atual, salvo se o bot está se cobrindo ou recuando;
  5. senão o visto mais recente que atirou;
  6. senão o conhecido mais perto.
- **Custo:**
  - o caminho até cada inimigo conhecido é recalculado com `NavMesh.CalculatePath` **síncrono**: a cada 0,25 a 0,75 s para o alvo, 1 a 3 s para humanos, 2 a 6 s para IA;
  - cada inimigo tem um vetor de 512 (IA) ou 1024 (humano) pontos de visão no caminho;
  - tudo isso por **bot × inimigo**.
- **Defeitos encontrados (nenhum corrigido pelo fork):**
  1. **Erro de índice na escolha do alvo.** Um laço percorre a lista de conhecidos, mas lê a lista dos "que me atiraram", que é menor. Isso lança exceção no caso "estou me cobrindo, sei de inimigos só por som e um deles atirou em mim". A exceção escapa do laço do bot e **interrompe o tick do mundo do SAIN naquele frame** (S02 §2.5).
  2. **O contador de humanos conhecidos desconta duas vezes por remoção.** Num coop com dois ou mais humanos, o bot pode passar a achar que "não há humano inimigo" sabendo de um. Isso faz o limite por distância (S02 §6.4) voltar a depender só da distância.
  3. **Assinatura da morte do inimigo que nunca é cancelada** ao remover o inimigo: bots mortos ficam presos ao jogador vivo até ele morrer ou a raid acabar. Um inimigo removido e readicionado gera aviso de morte duplicado.
  4. **Fator de mira por "partes visíveis" fixo.** O contador está comentado, então o fator é sempre 1,25 (padrão do preset). Como o patch de mira **divide** o tempo de mira por ele, **todo bot mira ~20% mais rápido** contra todo inimigo, visível inteiro ou não.
  5. **"Está apontando a arma para mim" invertido.** Só a tela de depuração lê.
- **Fork:**
  - ⚠️ passa a **esquecer o inimigo após 20 s sem contato pessoal nem do grupo, mesmo no meio de uma busca** (`DisengageWithoutContactTime`). Isso corta perseguições, e é forte candidato a parte da passividade;
  - acrescenta a "ameaça pessoal" (S03 §9, S05 §5).

## 2. Controle de inimigos — `SAINEnemyController`

`SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:8-535`. Tick "ativo" (todo frame com o bot ativo, S02 §6.1). O construtor `SAINEnemyController` cria `_listController` (§3) e `Events` (§5).
- Listas derivadas:
  - `KnownEnemies` (conhecidos), `EnemiesInLineOfSight` e `VisibleEnemies`, alimentadas pelos eventos de cada inimigo (`EnemyAdded`/`EnemyRemoved`, `:133-158`);
  - `Enemies` e `EnemiesArray` repassam a lista principal.
  - ⚠️ Os nomes estão trocados: `EnemiesInLineOfSight` assina a mudança de **visão** e `VisibleEnemies` a de **linha de visão** (`:136-138`).
- `ManualUpdate` (`:57-63`), todo frame:
  - `UpdateEnemies` (`:160-222`): para cada inimigo, testa se ainda vale (`CheckValid`) e se virou aliado (`Allies.Contains`, busca linear numa lista, **por inimigo, por frame**), e chama `TickEnemy` (§4.1). Remove os inválidos e os aliados (`_invalidIdsToRemove`, `_allyIdsToRemove`);
  - a lista principal (§3) e `checkDiscrepency` (`:494-527`), que acrescenta o alvo vanilla se o SAIN não tem nenhum.
- `LateUpdate` (`:65-90`): **vazio**, com o corpo comentado. É o método que o BotMeter mede como `sain_enemy` (S02 §10).
- Alvo:
  - `GoalEnemy` (`:224-246`, campo `_goalEnemy`) só aceita inimigo com última posição conhecida e dispara `EnemyChanged`. `LastGoalEnemy` guarda o anterior;
  - `ChooseEnemy` (`:250-262`), chamado pela decisão (`Classes/Bot/Decision/BotDecisionManager.cs:107`, S09), e `ClearEnemy` (`:264-268`);
  - `setGoalEnemy` (`:474-492`) escreve no vanilla (`BotOwner.Memory.GoalEnemy`) e tira o bot da paz.
- `SelectEnemy` (`:272-412`), a escolha, com as constantes `CHANGE_ENEMY_DIST_RATIO_SHOOTER` (0,75), `CHANGE_ENEMY_DIST_RATIO_NON_SHOOTER` (0,33), `CHANGE_ENEMY_KNOWN_KNOWN_DIST_RATIO` (0,5), `CHANGE_ENEMY_KNOWN_SHOT_AT_ME_DIST_RATIO` (0,5) e `MAX_DISTANCE_NON_ENGAGED_PRIORITIZE_DIST` (50 m), e a lista reaproveitada `_preAllocList`:
  1. luta próxima (`CheckShallDogFight`, S09);
  2. descarta o alvo atual se perdeu a validade ou a posição;
  3. com visíveis, `SelectVisibleEnemy` (`:414-472`): o mais perto; troca para um atirador visível se ele está a menos de 75% da distância do alvo atual; e prefere o mais perto se ele estiver a menos de 33% da distância do atirador. ⚠️ O laço final repete o mesmo `if` duas vezes (`:451-469`). Sem efeito;
  4. quem atirou no bot há menos de 2 s;
  5. o alvo atual, salvo se a decisão é cobrir, recuar, fugir, trocar de cobertura, lutar com infectados ou nenhuma, ou se o bot está procurando esse alvo;
  6. o **visto** mais recente, preferindo um atirador que atirou no bot;
  7. o conhecido mais perto (até 50 m), ou um que está bem mais perto da última posição que o alvo atual;
  8. os que atiraram no bot.
  
  ⚠️ **Defeito, passo 8 (`:399-409`):** o laço vai até `KnownEnemies.Count`, mas lê `enemiesWhoEngagedMe[i]`. Quando há mais conhecidos que atiradores e nenhum atirador satisfaz a condição antes do fim da lista curta, lança `ArgumentOutOfRangeException`.
  - Não há `try/catch` no caminho (`TickClassGroup`, S02 §6.1). A exceção sobe pelo posfixo de `DoWorldTick` e **interrompe o resto do tick do mundo do SAIN naquele frame**: os bots seguintes ficam sem atualização.
  - Cenário: o bot está se cobrindo, conhece 2 ou mais inimigos **só por som**, e pelo menos um deles atirou nele.
  - O fork não mexe.
- Consultas repassadas à lista: `GetEnemy`, `CheckAddEnemy`, `RemoveEnemy`, `IsPlayerAnEnemy`, `IsPlayerFriendly` e `IsBotInBotsGroup`. Mais `Init` e `Dispose` (limpa as listas).

## 3. Lista de inimigos — `EnemyListController` e `EnemyList`

### 3.1 `EnemyListController`

`SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:10-444`. O construtor `EnemyListController` liga ao controle.
- `Enemies` (por `ProfileId`) e `EnemiesArray`.
- `Init` (`:21-32`) assina:
  - o jogador removido (`RemoveEnemy`);
  - o inimigo novo da memória vanilla (`OnAddEnemy`, `enemyAdded`, duas sobrecargas);
  - o inimigo novo e o removido do grupo vanilla.
  
  `Dispose` (`:87-108`) cancela tudo e destrói as fichas.
- `tryAddEnemy` (`:200-255`): vivo, não é o próprio bot, IA fora do próprio grupo (`IsBotInBotsGroup`, `:181-198`, laço pelos membros). Se ainda não há ficha, cria com a ficha vanilla (`getEnemyInfo`, `:279-294`: pede ao vanilla se o grupo já o tem como inimigo). Se o jogador ainda não tem componente, recria (`getEnemyPlayerComponent`, `:257-277`). `CheckAddEnemy` é a entrada pública.
- `createEnemy` (`:296-308`) e `destroyEnemy` (`:154-164`): cria ou descarta a ficha. Ao descartar, também tira a ficha vanilla (`removeEnemyInfo`, `:361-388`).
- `GetEnemy` (`:110-132`) limpa a ficha se perdeu a validade. `RemoveEnemy` tem três sobrecargas.
- `compareEnemyLists` (`:390-435`): a cada 1 s (`COMPARE_ENEMY_LIST_FREQ`, `_nextCompareListsTime`), garante ficha para todo inimigo do grupo e da memória vanilla. `validateComponents` (`:437-440`) pula bots já sem jogador.
- `IsPlayerAnEnemy` e `IsPlayerFriendly` (`:310-359`): amizade pelo grupo, pelos neutros e aliados do vanilla, e por "ele está mirando em mim".
- `ManualUpdate` (`:42-85`) só desenha caminhos em modo de depuração.

### 3.2 `EnemyList`

`SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:7-169`, uma `List<Enemy>` com `Name`, contadores `Humans`/`Bots` e eventos `OnListEmptyOrGetFirst` e `OnListEmptyOrGetFirstHuman`.
- `Subscribe`/`Unsubscribe` (`:26-35`) ligam a lista ao evento de um inimigo. `AddOrRemoveEnemy` (`:73-85`) põe ou tira.
- `SortBy` (`:37-71`, enum `EBotListSortType`): por distância, tempo desde a informação, distância da última posição, comprimento do caminho, distância do ponto visível. `First` (`:92-105`) ordena por recência (`sortByLastUpdated`).
- `AddEnemy` (`:107-128`) não testa duplicata. `RemoveEnemy` (`:130-165`) **desconta o contador mesmo se o inimigo não estava na lista**.
- ⚠️ **Defeito, contagem dupla:** `SAINEnemyController.EnemyRemoved` (`SAINEnemyController.cs:141-158`) chama `Unsubscribe`, que já remove (`:34`), e depois `RemoveEnemy` de novo. Cada remoção de um inimigo humano desconta **2** de `Humans`.
  - Com 2 humanos conhecidos e 1 removido, `Humans` vai a 0 e dispara "nenhum humano".
  - `ActiveHumanEnemy` (`SAINEnemyController.cs:39-42`) fica falso com um humano ainda conhecido. O limite por distância (S02 §6.4) deixa de ser zerado por "inimigo humano ativo" e volta a depender só da distância ao humano mais próximo.
  - Afeta coop. Solo, com um humano só, não muda nada.

## 4. A ficha — `Enemy`, `EnemyData` e `EnemyBase`

### 4.1 `Enemy`

`SAIN/Classes/Bot/EnemyClasses/Enemy.cs:15-669`, uma por inimigo por bot.
- O construtor `Enemy` (`:325-351`) cria as peças:
  - `Events` (§5.2), `KnownChecker` (§4.3), `Status` (§7);
  - `Vision` (S04 §4), `Path` (§6), `KnownPlaces` (§5.1), `Aim` (§8) e `Hearing` (S05 §3.6).
  
  Também guarda a ficha vanilla `EnemyInfo`, os dados de distância do jogador (`EnemyPlayerData`) e `OwnerProfileId`. `Init` e `Dispose` (`:355-379`, dispara `OnEnemyDisposed`) propagam.
- Identidade: `EnemyName`, `EnemyProfileId`, `EnemyPlayerComponent`, `EnemyPlayer`, `EnemyTransform`, `IsAI`, `IsZombie`, `IsShooter` (com arma em mãos, `:151-154`) e `IsSamePlayer`.
- `TickEnemy` (`:106-127`), todo frame por inimigo:
  - `UpdateDistAndDirection` (`:596-610`) copia distância e direção também para a ficha vanilla (o setter de distância do vanilla só troca a posição na lista ordenada, `BotEnemiesController.UpdateFor`, custo constante);
  - atualiza "atirador de elite" (`IsSniper`, desligado abaixo da distância final da personalidade);
  - conhecido (§4.3), visão, audição, lugares e status.
- Agendamento da visão:
  - `ShallCheckLook` (`:19-34`), para a checagem vanilla, e `ShallCheckLoS` (`:36-49`), para os raios em lote, usam `LookUpdateInterval` (`:51-79`, controle em `_nextCheckLookTime` e `_nextCheckLoSTime`):
    - alvo atual: 15 Hz (IA) ou 30 Hz (humano);
    - longe: 4 a 12 Hz;
    - perto: 12 a 16 Hz;
    - bot ou inimigo inativo: 2 Hz;
    - ±25% de sorteio.
  - **É o agendamento real da percepção por inimigo.**
- `IsEnemyActive` (`:292-323`): componente ativo e, se IA, bot ativo e fora de espera. `CheckValid`/`IsEnemyValid` (`:522-571`): vivo, com jogador e bot (`WasValid` guarda o último). ⚠️ O teste "o inimigo é o próprio bot" (`:562-567`) está dentro do ramo `enemyBotOwner == null` e nunca roda. Sem efeito, porque a lista já barra o próprio bot.
- Ponto visível do caminho:
  - `VisiblePathPoint`, `VisiblePathPointDistanceToBot`, `VisiblePathPointDistanceToEnemyLastKnown` e `VisiblePathPointSignedAngle`;
  - gravados pelo job de caminho (S02 §8.6) com `SetLastVisiblePathPoint` (`:444-472`) ou `SetLastCornerAsVisiblePathPoint` (`:474-480`), apagados por `ClearVisiblePathPoint`;
  - distâncias por `UpdateVisiblePathPointDist`/`TryUpdateVisPathDist`. `GetVisibilePathPoint` (`:420-433`) devolve o ponto (com o deslocamento da arma se é quina, `_visPathPointIsCorner`).
  
  É **onde o bot aponta e suprime** quando não vê o inimigo.
- `SuppressionTarget` (`:182-201`) e `IsTargetInSuppRange` (`:573-594`): o ponto visível, se perto o bastante da última posição (ou dentro do ângulo do preset).
- `FindLookPoint` (`:482-520`): para onde olhar. Na ordem: inimigo visível, ponto visível do caminho, último visto (se perto do último conhecido) ou último conhecido.
- Posição e grupo:
  - `UpdateLastSeenPosition` e `UpdateCurrentEnemyPos` (`:620-641`) gravam o lugar visto e avisam o grupo a cada 0,25 s (`SQUADREPORT_SIGHT_INTERVAL`, `_nextReportSightTime`);
  - `EnemyPositionReported` (`:643-653`) recebe o aviso do grupo;
  - `SetEnemyAsSniper` (`:655-662`): fala "atirador!".
- `FindCenterMass` (`:612-618`): ponto entre a cabeça e o chão (preset). `PositionSmoother` (S02 §9). `OnEnemyKnownChanged` (`:381-389`) limpa o ponto visível e os marcadores (`FirstContactReported`) ao esquecer.
- Outros: `RealDistance`, `EnemyDirection`, `EnemyDirectionNormal`, `NextCheckFlashLightTime`, `GetDistanceToPlayer` e `IsPlayerInRange`.

### 4.2 `EnemyData` e `EnemyBase`

- `EnemyData` (`SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:11-18`): pacote `Enemy`, `EnemyInfo`, `EnemyTransform`, `EnemyPlayerComponent` e `EnemyPlayer`.
- `EnemyBase` (`:20-69`): base das peças da ficha, com os mesmos campos mais `Bot`, `PlayerComponent`, `BotOwner` e `Player`. O construtor `EnemyBase` os copia.
  - `Init` assina o descarte da ficha, o preset e o "conhecido mudou" (`OnEnemyKnownChanged`). `Dispose` cancela.
  - `UpdatePresetSettings` fica para as peças.

### 4.3 Conhecer e esquecer — `EnemyKnownChecker`

`SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:6-93`.
- `TickEnemy` → `ShallKnowEnemy` (`:39-81`):
  - inimigo inativo ou sem lugar conhecido → esquece;
  - mais de 400 s sem informação (`LAST_KNOWN_TIME_UPDATE_UPPER_LIMIT`) → esquece;
  - até `ForgetEnemyTime` → conhece;
  - depois disso, só enquanto o bot está procurando **e** ainda não passou por todos os lugares conhecidos (`BotIsSearchingForMe`, `:85-92`).
- `SetEnemyKnown` (`:34-37`) aciona o evento. `BotStateChanged` (`:26-32`, assinado em `Init` e cancelado em `Dispose`) esquece tudo quando o bot fica inativo. `Enemy` guarda a ficha.
- **No fork, a regra muda (§10):** esquece aos 20 s sem contato, antes de olhar a busca.

## 5. Lugares e eventos — `EnemyKnownPlaces`, `EnemyPlace`, `PlaceData`, `EEnemyPlaceType`, `EnemyEvents`, `EnemyToggleEvent` e `EnemyToggleEventTimeTracked`

### 5.1 `EnemyKnownPlaces`

`SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:9-344`. O construtor `EnemyKnownPlaces` monta `_placeData`; `Enemy` guarda a ficha.
- Quatro lugares, cada um um único objeto atualizado no lugar: `LastSeenPlace`, `LastHeardPlace`, `LastSquadSeenPlace` e `LastSquadHeardPlace`. Ficam todos em `AllEnemyPlaces`. O último atualizado vira `LastKnownPlace` (`SetLastKnown`, `:320-333`, com `TimeLastKnownUpdated`).
- Atualização:
  - `UpdateSeenPlace` (`:240-253`), chamado **todo frame** com o inimigo visível (S04 §4.1);
  - `UpdatePersonalHeardPosition` (`:276-291`);
  - `UpdateSquadSeenPlace` e `UpdateSquadHeardPlace` (`:255-318`), ignorados com o inimigo visível.
- Busca:
  - `SetPlaceAsSearched` (`:199-210`) marca o lugar como visitado (pelo bot ou pelo grupo) e fala "limpo" (`tryTalk`, com `_nextTalkClearTime`);
  - `checkSearched` (`:76-96`, a cada 0,25 s em `_nextCheckSearchTime`) marca `SearchedAllKnownLocations` e dispara o evento.
  - ⚠️ Só olha o **último conhecido**, apesar do nome.
- `Init`/`Dispose`, `TickEnemy`, `OnEnemyKnownChanged` e `clearAllPlaces` (apaga tudo ao esquecer). Depuração: `createDebug`, `updateDebugString`, `debugLastKnown` e `_guiObjects`.
- Distâncias: `EnemyDistanceFromLastKnown`, `BotDistanceFromLastKnown`, `EnemyDistanceFromLastSeen` e `EnemyDistanceFromLastHeard`.

### 5.2 `EnemyPlace`, `PlaceData`, `EEnemyPlaceType` e eventos

- `PlaceData` (`SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:9-15`) liga o lugar ao dono: `IsAI`, `OwnerEnemy`, `Owner` e `OwnerID`. `EEnemyPlaceType` (`:17-23`) diz a origem: visão, audição, lanterna ou ferimento.
- `EnemyPlace` (`:25-275`), com dois construtores `EnemyPlace`:
  - `PlaceData`, `PlaceType`, `SoundType`, `Visible`, `IsDanger`, `BotPositionWhenUpdated` e `EnemyRealPositionWhenUpdated`;
  - `BodyPartPositions` guarda as partes do corpo deslocadas para o lugar (`SetLastKnownPartPositions`, `:141-151`). É o que o bot mira quando atira na última posição. `EnemyHeadAtPosition` dá a cabeça;
  - `SetPosition`, `UpdatePosition` e `checkNewValue` (`ENEMY_DIST_RECHECK_MIN_SQRMAG`): cada atualização **zera** "visitado" e "visto";
  - `SetDistances`, `SetVisibilityOfPlace` e `updateDistancesNow` (job de lugares, S02 §8.5) dão `DistanceToBot` e `DistanceToEnemyRealPosition`. Chegar a menos de 1 m conta como visitado;
  - visitas e vistas: `HasArrivedPersonal`, `HasArrivedSquad`, `HasSeenPersonal` e `HasSeenSquad`, com as horas `_timeArrivedPers`, `_timeArrivedSquad`, `_timeSeenPers` e `_timeSquadSeen` (campos `_hasArrivedPers`, `_hasArrivedSquad`, `_hasSeenPers`, `_hasSquadSeen`);
  - `ShallClear` (o inimigo se afastou mais de 150 m, ou 125 m se IA; testado a cada 10 s; `ENEMY_DIST_TO_PLACE_CHECK_FREQ`, `ENEMY_DIST_TO_PLACE_FOR_LEAVE`, `ENEMY_DIST_TO_PLACE_FOR_LEAVE_AI`, `_nextCheckLeaveTime`);
  - `Distance`, `DistanceSqr`, `TimeSincePositionUpdated`, `_position`, `_timeLastUpdated`, `OnDispose` e `Dispose`.
- `EnemyEvents` (`SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:7-105`). O construtor `EnemyEvents` guarda `Enemy`.
  - Estados com hora: `OnEnemyLineOfSightChanged`, `OnEnemyKnownChanged`, `OnActiveThreatChanged`, `OnVisionChange`, `OnSearch` e `OnEnemyCanShootChanged`.
  - Eventos: `OnEnemyLocationsSearched`, `OnFirstSeen`, `OnEnemyShot`, `OnBeingShotByEnemy`, `OnPositionUpdated`, `OnEnemyHeard` e `OnHealthStatusChanged`.
  - `Init`/`Dispose` assinam e cancelam o acerto **do inimigo** (`BeingHitAction`, `enemyHit`: avisa quando o bot acerta esse inimigo). Diferente do vanilla (I-02), aqui a assinatura é cancelada.
  - Disparos: `EnemyLocationsSearched`, `LastKnownUpdated`, `ShotByEnemy`, `HealthStatusChanged`, `EnemyFirstSeen` e `EnemyHeard`.
  - Tipos `EnemyToggleEvent` e `EnemyToggleEventTimeTracked` (`:94-104`), especializações dos eventos de liga/desliga (S13).

## 6. Caminho até o inimigo — `SAINEnemyPath`, `PathVisibilityConfig` e `BotVisiblePathNode`

`SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:8-472`.
- `CheckCalcPath` (`:122-142`), chamado pelo job de caminho a 20 Hz (S02 §8.6):
  - se `ShallCalcNewPath` (`:189-220`) deixa, roda **`NavMesh.CalculatePath` síncrono** do bot até a última posição conhecida (`PathToEnemy`, `PathToEnemyStatus`, `PathCorners`);
  - gera os pontos de visão ao longo do caminho (`CalcPathLengthCreateVisionNodes`, `GeneratePoints`, `:222-361`): pilhas de pontos em alturas de corpo, espaçados pelo preset, até o comprimento máximo. Ficam em `AllPathNodes`, com `AllPathNodeCount`;
  - calcula `PathLength` e `DistanceToEnemyPositionFromLastCorner`. Esta última é a distância do fim do caminho ao inimigo: **já trata caminho parcial** (WO1 do Waypoints).
- `ShallCalcNewPath` exige:
  - inimigo conhecido, com última posição;
  - alvo atual, ou até 500 m (humano) / 300 m (IA) (`isEnemyInRange`, `MAX_CALCPATH_RANGE`, `MAX_CALCPATH_RANGE_AI`);
  - posições mudadas (`checkPositionsChanged`, `_enemyLastPosChecked`, `_botLastPosChecked`);
  - o intervalo `calcDelayOnDistance` (`:371-429`) vencido (`_calcPathTime`). O intervalo vai de 1 a 3 s (humano) ou 2 a 6 s (IA), crescendo de 25 a 250 m. O alvo atual usa 0,25× e o modo de desempenho 1,5× (`MIN_FREQ_CALCPATH`, `MAX_FREQ_CALCPATH`, `MIN_FREQ_CALCPATH_AI`, `MAX_FREQ_CALCPATH_AI`, `MIN_FREQ_CALCPATH_DISTANCE`, `MAX_FREQ_CALCPATH_DISTANCE`, `DISTANCE_DIFFERENCE`, `CURRENTENEMY_COEF`, `PERFORMANCE_MODE_COEF`).
- `ShallCheckPathVision` (`:144-183`): checa a visão do caminho a 12 ou 2 Hz (IA, alvo ou não) e 20 ou 4 Hz (humano), ou logo depois de um caminho novo, e só se o bot se mexeu (`_newPath`, `_lastBotHeadPos`, `_nextPathVisionCheck`).
- `EPathDistance`: muito perto 8 m, perto 16, médio 32, longe 64 (`ENEMY_DISTANCE_VERYCLOSE`, `ENEMY_DISTANCE_CLOSE`, `ENEMY_DISTANCE_MID`, `ENEMY_DISTANCE_FAR`).
- `VisibleNodes` serve à passada de tiro desligada (S02 §8.6). `Clear` e `OnEnemyKnownChanged` apagam o caminho, e `Dispose` também.
- **Memória:** `AllPathNodes` é um vetor de **512 (IA) ou 1024 (humano)** pontos por ficha (~24 bytes cada, ~12 a 24 KB), criado com a ficha mesmo que nunca se calcule caminho. Com 20 bots × 20 inimigos, são 5 a 10 MB vivos durante a raid. Cada cálculo zera o resto do vetor (`:328-331`).
- `PathVisibilityConfig` (`:8-33`): `characterHeight`, `startHeight`, `startHeightOffset`, `maxPathLength`, `stackHeight`, `height`, `spacing`, `heightStep` e `distanceBetweenPoints`, montados do preset de direção (S08).
- `BotVisiblePathNode` (`:35-53`): `Point`, `Visible`, `CornerStartIndex` e `CornerEndIndex`, com dois construtores `BotVisiblePathNode`.

## 7. Status — `SAINEnemyStatus`

`SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:8-291`.
- `TickEnemy` (`:15-35`), com o inimigo conhecido, a cada 0,25 s (`_nextCheckEnemyLookTime`):
  - `EnemyLookAtMe`: o olhar do inimigo a menos de ~41° do bot (`DOT_THRESHOLD_LOOK_AT_ME` = 0,75). É o substituto do teste vanilla de ~15° que o SAIN desliga (S04 §2.3), **bem mais largo**;
  - `PointingWeaponAtMe` (`DOT_THRESHOLD_POINTWEAPON_AT_ME` = 0,75). ⚠️ **Defeito:** usa `< 0,75`, então vale verdadeiro quando o cano **não** aponta para o bot. Só a depuração lê (`Layers/DebugOverlay.cs:52`).
  
  Depois `UpdateVulnerableState`/`CheckVulnerableAction` (`:61-89`) e `updateHealthStatus` (`:37-51`, a cada 0,5 s, `_nextCheckHealthTime`).
- Ações vulneráveis (`VulnerableAction`, `SetVulnerableAction`, `ResetActions`, `:91-140`): recarregando, com granada, curando, saqueando ou em cirurgia, marcadas pela audição (S05 §3.6). Cada uma é uma flag que expira sozinha (`ExpirableBool`, S02 §6.7): `_enemyIsReloading` 4 s, `_enemyHasGrenade` 4 s, `_enemyIsHealing` 6 s, `_enemyLooting` 15 s, `_enemySurgery` 8 s, todas ×0,5 a 1,5.
- Tiro:
  - `GetHit` (`:239-253`): o inimigo acertou o bot (`ShotMe`, `TimeFirstShot`, `TimeLastShotMe`, `ShotMeRecently` 15 s em `_shotByEnemy`);
  - `RegisterEnemyFlyBy` (`:264-275`): bala passou perto (`ShotAtMe`, `TimeFirstShotAtMe`, `TimeLastShotAtMe`, `ShotAtMeRecently` 5 s em `_enemyShotAtMe`, evento `OnEnemyShotAtMe`).
  - `ShotMe` e `ShotAtMe` **nunca voltam a falso** (o fork comenta isso, §10). `UpdateShotStatus` e `UpdateShotPos` (vazio) não têm uso. `LastShotPosition` nunca é escrito fora do reset.
- Outros: `HeardRecently` (2 s, `_heardRecently`), `EnemyIsSuppressed` (4 s, `_enemyIsSuppressed`), `_lookAtMe` e `_pointWeaponAtMe` (2 s); `PositionalFlareEnabled` (inimigo a menos de 10 m da última posição, `_maxDistFromPosFlareEnabled`; usado na visão, S04 §4.3); `EnemyHealthStatus`; `SearchingBecauseLooting` e `NumberOfSearchesStarted` (S11); `OnEnemyKnownChanged` zera as ações.

## 8. Fator de mira — `EnemyAim`

`SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:9-199`. O construtor `EnemyAim` liga à ficha.
- `AimAndScatterMultiplier` (`:17-28`), recalculado a cada 25 ms (humano) ou 100 ms (IA) (`CALC_SCATTER_FREQ`, `CALC_SCATTER_FREQ_AI`, `_getModTime`, `_modifier`), é o produto de cinco fatores.
- Quem usa o resultado: o patch de mira (`AimAndScatterMultiplier` em `Patches/Shoot/AimDataPatches.cs:379`, S10), que **divide o tempo de mira** por ele. Apesar do nome, não entra na dispersão.
- Os fatores:
  - postura do inimigo (deitado; agachado proporcional);
  - visibilidade (§abaixo);
  - mira óptica, red dot ou mira aberta pela distância (multiplicadores do preset);
  - ferimento no braço do bot;
  - velocidade do inimigo (correndo pesa mais).
- ⚠️ **Defeito em `CalcVisFactor` (`:155-194`):** a contagem de partes visíveis está comentada. `visCount` fica 0 e o resultado é sempre `ScatterMulti_PartVis` (1,25 no preset, `AimSettings.cs:61`), com `_visFactor`, `_checkVisTime` e `_checkVisFreq`. Com a divisão do patch, **todo bot mira ~20% mais rápido contra todo inimigo** (tempo ÷ 1,25), mesmo com ele inteiro à vista. A intenção, pela fórmula, era um fator que varia com as partes visíveis; ficou um bônus fixo de velocidade de mira.

## 9. Eventos do controle — `EnemyControllerEvents`

`SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:7-109`. O construtor `EnemyControllerEvents` liga ao controle.
- Estados:
  - `OnPeaceChanged` (paz = lista de conhecidos vazia; `AtPeace` pede mais de 1 s);
  - `ActiveHumanEnemyEvent` (há humano conhecido);
  - `HumanInLineOfSightEvent`.
  
  São assinados nas listas em `Init`, cancelados em `Dispose`.
- Eventos repassados: `OnEnemyHit`, `OnEnemyAdded`, `OnEnemyRemoved`, `OnEnemyKilled`, `OnEnemyHeard`, `OnEnemyKnownChanged`, `OnEnemyChanged` e `OnEnemyHealthChanged`. Os repasses são `enemyHealthChanged`, `EnemyChanged`, `enemyKnownChanged`, `enemyHit` e `enemyHeard`.
- `EnemyAdded` (`:61-69`) assina, no **jogador inimigo**, `OnPlayerDead += enemyKilled`, mais os eventos da ficha. `EnemyRemoved` (`:71-81`) cancela os eventos da ficha, mas **não** o `OnPlayerDead`. Esse só é cancelado dentro de `enemyKilled` (`:93-103`), quando o inimigo morre.
- ⚠️ **Defeito, vazamento dentro da raid:** um inimigo esquecido ou removido continua com uma assinatura apontando para os eventos deste bot. Se o **bot** morre antes, o jogador inimigo (por exemplo o humano, vivo a raid inteira) **segura a ficha do bot morto** até morrer ou a raid acabar. Um inimigo removido e readicionado assina de novo: `OnEnemyKilled` dispara duas vezes. É o mesmo padrão do I-02 do vanilla, do lado do SAIN.

## 10. Diferenças do fork multithread

| Arquivo | Original | Fork | Origem | Veredito |
|---|---|---|---|---|
| `EnemyKnownChecker.cs` (fork, linhas 70 a 86) | Conhece até `ForgetEnemyTime`, e depois enquanto procura os lugares conhecidos | **Antes** dessa regra, esquece o inimigo se há mais de `DisengageWithoutContactTime` (**20 s**) sem vê-lo, ouvi-lo, levar tiro dele ou atirar nele, e sem posição nova do grupo, **mesmo durante a busca** | Item de comportamento do fork ("01-spec"), `CR-01-01` | ⚠️ Arriscado, forte candidato à passividade: encurta a memória do inimigo e **interrompe buscas** aos 20 s sem contato. O motivo declarado (dois bots que se metralham sem desengajar) é legítimo, mas a regra vale para todo inimigo, inclusive o humano que se escondeu. Medir antes de adotar; no Cortex, desengajar por decisão tática, não por esquecimento |
| `SAINEnemyStatus.cs` | — | `PersonalThreat`, `TimeLastPersonalThreat`, `RegisterPersonalThreat` | Mesmo item | ⚠️ (alimenta o "parar de atirar em cobertura", S03 §9) |
| `EnemyKnownPlaces.cs` | — | `TimeLastSquadPositionUpdate`/`TimeSinceSquadPositionUpdated` (usado pela regra acima) | Mesmo item | ➖ |
| `Enemy.cs:630`, `:639` | `ReportEnemyPosition(this, …)` | `ReportEnemyPosition(Bot, this, …)` | — | ➖ (assinatura do S11) |

O fork **não** corrige:
- o erro de índice da escolha do alvo;
- a contagem dupla de humanos;
- o `OnPlayerDead` sem cancelamento;
- o fator de mira fixo em 1,25;
- o "apontando para mim" invertido.

## 11. Respostas às perguntas do S06

1. **Que estado o bot guarda por inimigo, com que frequência atualiza e quanto custa.**
   - Estado: §4 a §8.
   - Frequência:
     - ficha e status: todo frame por inimigo;
     - ângulos: 4 a 30 Hz (S04);
     - checagem vanilla: 2 a 30 Hz;
     - visão do caminho: 2 a 20 Hz;
     - caminho: 0,25 a 6 s.
   - Custo: escala com **bots × inimigos conhecidos**. O caro é o `CalculatePath` síncrono e os vetores de pontos do caminho (5 a 10 MB numa raid cheia).
2. **Como o bot decide que perdeu o inimigo e quando procura.**
   - Perde quando a última informação passa de `ForgetEnemyTime` e ele não está procurando; no fork, também aos 20 s sem contato.
   - Procura quando a decisão escolhe busca (S09, S11). Durante a busca, o inimigo continua "conhecido" até os lugares conhecidos serem visitados, ou até 400 s.

## 12. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S6-C1 | Ficha por inimigo com lugares separados (visto, ouvido, do grupo) e ponto visível do caminho para mirar e suprimir. | **Copiar o modelo**, que é o núcleo da percepção tática. |
| S6-C2 | Caminho síncrono por bot × inimigo. | Caminho por **grupo** (uma vez por esquadrão por inimigo) e em serviço com orçamento (S2-C5). |
| S6-C3 | Vetores de 512/1024 pontos por ficha. | Pontos gerados sob demanda, num buffer compartilhado por frame. |
| S6-C4 | Escolha de alvo rica, com um erro de índice que derruba o tick. | **Copiar a lógica** com testes; isolar o tick de cada bot (exceção de um bot não para os outros). |
| S6-C5 | Contagem de humanos e assinaturas de morte frágeis. | Contadores derivados da lista (sem incremento manual); assinaturas canceladas na remoção (regra do vazamento: só após `OnDead` para placar e quests, mas aqui é assinatura do bot, não do jogo). |
| S6-C6 | Fator de mira 1,25 fixo por defeito (mira ~20% mais rápida). | Recalibrar o tempo de mira do Cortex sem esse bônus escondido (S10, S14); o SAIN "perigoso" que o usuário prefere inclui esse bônus. |
| S6-C7 | Fork: esquecer aos 20 s mesmo na busca. | **Não adotar** como está. Desengajar é decisão tática (com memória do inimigo), não apagar a ficha. |

## Checklist de cobertura (S06)

| Arquivo | Tipos | Seção |
|---|---|---|
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs` | `SAINEnemyController` | §2 |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs`, `EnemyList.cs` | `EnemyListController`, `EnemyList`, `EBotListSortType` | §3 |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs`, `EnemyBase.cs`, `Checkers/EnemyKnownChecker.cs` | `Enemy`, `EnemyData`, `EnemyBase`, `EnemyKnownChecker` | §4 |
| `SAIN/Classes/Bot/EnemyClasses/Position/*`, `Other/EnemyEvents.cs` | `EnemyKnownPlaces`, `EnemyPlace`, `PlaceData`, `EEnemyPlaceType`, `EnemyEvents`, `EnemyToggleEvent`, `EnemyToggleEventTimeTracked` | §5 |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs` | `SAINEnemyPath`, `PathVisibilityConfig`, `BotVisiblePathNode` | §6 |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs` | `SAINEnemyStatus` | §7 |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs` | `EnemyAim` | §8 |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs` | `EnemyControllerEvents` | §9 |

## Errata

- **2026-11-01 (achado no S11):** o S06 marcou como ⚠️ o esquecimento do fork aos 20 s sem contato. Com o tempo antes da busca lido no S11 (40 a 240 s na maioria das personalidades), o veredito sobe para **❌ como está**. O corte vem antes da exceção "estou buscando", então a busca de um inimigo silencioso quase nunca começa (e, se começou, é cortada). Detalhe e correção sugerida no [S11 §2.1](S11-grupo-busca-fala.md).
