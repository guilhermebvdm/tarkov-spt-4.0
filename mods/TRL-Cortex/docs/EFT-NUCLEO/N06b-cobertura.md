---
title: EFT núcleo — N06b — Cobertura
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-28
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# EFT núcleo — N06b — Cobertura

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadas e campos confirmados com `scripts/il-index`. Valores de `references/spt-source/.../database/bots/types/*.json` (PMC `usec` e Scav `assault`, dificuldade normal) e `bots/core.json`; padrões das classes `BotGlobals*Settings` quando o JSON não traz a chave. Inventário: [`N06b-inventario-membros.md`](N06b-inventario-membros.md) (15 arquivos, lista em [`N06b-lista-arquivos.txt`](N06b-lista-arquivos.txt)).
> **Divisão revista do N06:** N06a percepção (aprovado); **N06b cobertura** (este); **N06c caminhos** (`BotPathFinderClass`, `PathControllerClass`); **N06d** perigo, procura, corrida e deitar. Entraram aqui, fora do escopo original de 406 arquivos, o motor de busca (`GClass379`, `GClass380`, `GClass381`, `GClass391`, `GClass394`, `GClass368`), os dados (`CoverSearchData`), os pontos do mapa (`GroupPoint`, `CustomNavigationPoint`), o cache por bot (`GClass411`) e `GClass531`. Ficam para o catálogo: `GClass369` (utilitários de IA, inclusive `CanShootToTarget` e `HaveWall`), `GClass383` (outro verificador de ponto), `GClass388` e `DebugCoverFindGraph*` (depuração), `AICoversData` e `BotVoxelesPersonalData` (a malha de pontos e os voxels).

## Resumo em linguagem simples

**Os pontos de cobertura são pré-calculados no mapa** (`GroupPoint`). Cada um sabe: para onde fica a parede (`WallDirection`), de que altura protege (em pé, agachado ou deitado), de onde atirar (`FirePosition`, 1,27 m acima), para que lado inclinar, se dá para espiar à esquerda e à direita, se é bom dentro de prédio, a que cômodo (`PlaceId`) e ambiente (dentro/fora) pertence, e quais pontos vizinhos estão ligados a ele (um **grafo**). Há tipos "cobertura", "emboscada" e "os dois".

**Como o bot escolhe uma cobertura:**
1. Monta a lista de "posições de que preciso me proteger": onde o grupo viu inimigos nos últimos 30 s, o perigo atual, a granada e a artilharia, até 230 m.
2. Parte do ponto do grafo mais perto do centro da busca e **expande pelos vizinhos**, sempre olhando primeiro o mais promissor (pela regra da busca: mais perto do bot, mais perto do alvo, a ~7 m de um ponto…).
3. **O primeiro ponto que passa nos testes ganha**: não é do Scav e de mato; está no cômodo/ambiente pedido; não fica "atrás" do inimigo; não está queimado (`IsSpotted`); não está reservado por outro bot; e, conforme a busca, **protege** (parede virada para cada inimigo, até 80° de desvio, e opcionalmente um raio confirma) e/ou **deixa atirar** (raio até o alvo).
4. Limites: 500 pontos olhados ou 100 raios por busca.
5. Se nada passa: o ponto livre mais próximo, depois qualquer um próximo, depois o ponto-semente do voxel.

**Na cobertura** (`BotCurrentCoverInfoClass`): o ponto fica **reservado** para o bot. Ele alterna "atirando" e "escondido": volta a se esconder depois de 4 tiros, ao acabar o tempo ou com o pente vazio. **Sai da cobertura** (marca como "descoberto") com **1 tiro levado**, 2 balas passando perto, inimigo a menos de 3 m (PMC; Scav 1 m) ou inimigo **olhando para ele** a menos de 10 m com linha livre. Ponto descoberto fica queimado por um tempo para todos.

**Achados principais:**
- ⚠️ **Memória que só cresce, por bot que nasce.** Cada bot ativado ganha uma **cópia de cada ponto de cobertura do mapa** (`CustomNavigationPoint`), guardada no dicionário `Childs` de cada `GroupPoint`. O jogo pré-cria cópias para os IDs 0 a 29. Do 30º jogador em diante, **cada bot novo cria cópias de todos os pontos e elas nunca são apagadas** até a raid acabar. Raid longa com spawn contínuo (e o headless do Fika) acumula memória proporcional a **bots nascidos × pontos do mapa**. Medir o número de pontos por mapa.
- **A busca é boa e está pronta para tática:** os dados do mapa (parede, altura, espiar, inclinar, cômodo) são exatamente o que CQB precisa. O Cortex pode reaproveitar os pontos e o grafo e trocar só a regra de escolha.
- **Reserva de ponto por bot** já evita dois bots no mesmo lugar. A penalidade por ficar perto do colega existe, mas vem **desligada** (`CHECK_CLOSEST_FRIEND`).
- **Muitas alocações por busca** (dados da busca, conjunto de posições, coletor de depuração, cronômetro, `StringBuilder`, um objeto por ponto olhado) e uma lista "ordenada" com inserção e remoção lineares. A busca é recursiva (até 500 níveis).
- **Rota pela camada ativa:** quase todo pedido de cobertura passa por `Brain.FindPoint` (N01 C6). Com a camada do Cortex ativa, os subsistemas vanilla que pedem cobertura (granada, artilharia, BTR, caminho) caem no "mais próximo livre", sem os testes de proteção. O Cortex precisa responder `FindPoint`.
- **Defeitos:** o teste "só atirar" (`GClass379.method_0`) parece **invertido** (recusa pontos longe o bastante do perigo); `CoverPointMaster.method_0` pode dar `NullReferenceException`; `GetClosePoints` procura em volta do **bot**, não da posição pedida; partes sem efeito (`HideLevel` fixo 51, laço vazio, `GClass391` e `GClass531` sem uso).
- **O SAIN não usa esta cobertura** (nenhuma chamada nos índices); o **UNTAR** chama `GetCoverPointMain`.

---

## 1. Os pontos do mapa

### 1.1 `GroupPoint` — o ponto pré-calculado
- **Constantes:** `GROUP_POINT_NAV_SAMPLE_DIST` (1 m), `BASE_HIDE_VAL` (51), `CHECK_CAN_HIDE_STAY` (1,272 m, altura da posição de tiro), `LIGHT_WALL_ANG` (57°, abertura das bordas de luz).
- **Dados gravados no mapa:** `_position`/`Position` (com `SetPosition`, sem chamador), `FirePosition`, `Index`, `Id`, `PointWithNeighborType` (cobertura, emboscada ou os dois), `AlwaysGood` (bom de qualquer lado), `CoverLevel` (em pé, agachado, deitado), `DefenceInfo`/`DefenceLevel` (nível de defesa; `CalcDefenceLevel` sem chamador), `AltPosition`, `WallDirection`, `CoverType` (inclui `Foliage`, mato), `Special` (bandeiras especiais), `EnvironmentType` e `IdEnvironment` (dentro/fora), `ConnectionGroup` (ilha de navegação), `PlaceId` (cômodo/lugar), `IsGoodInsideBuilding`, `ParentNavPoint`, `CorePointId`/`CorePoint`/`CorePointInGame` (ponto do núcleo de IA), `NeighbourhoodsWays` e `NeighbourhoodsWaysIds` (arestas do grafo; `AddConnectedGroupPoint` e `RemoveWay` são do editor, via `AICoversData`).
- **Calculados ao iniciar** (`InitForGame`, `:183-191`): `method_0` testa se dá para **espiar** à esquerda e à direita (`CanLookLeft`, `CanLookRight`: raio lateral de `HOLD_MIN_LIGHT_DIST` = 3,5 m; em pé, a posição de tiro conta; `method_1` tenta pontos a cada 0,5 m ao longo do lado); `InitLightBorders` monta `LeftBorderLight`/`RightBorderLight` (parede girada ±57°) e `BordersLightHave`; `method_2` escolhe o lado da inclinação (`TiltType`) para pontos em pé; cria `InGame` (`GClass393`: dono, queimado, bloqueado) e zera `Childs`.
- **Estado em jogo** (via `InGame`): `IsSpotted`, `OwnerInGame`, `IsFreeById`, `SetOwner`, `Spotted`, `Block`, `Unblock`.
- **Por bot:** `Childs` (dicionário id do bot → `CustomNavigationPoint`), `CreateCustomNavigationPoint` (cria e **adiciona**), `GetById` (busca; lança exceção se o bot não tem cópia).
- `HideLevel` devolve **sempre 51**: o filtro `HideLevel > minLvl` de `FindHidePoint` (§3) não distingue pontos.
- `IsSameMeaning` (deduplicar emboscadas parecidas; sem chamador direto, via interface do editor), `DrawGizmos` (desenho), `MagnitudeForSort` e `CounterId` (auxiliares de ordenação do editor).

### 1.2 `CustomNavigationPoint` — a cópia por bot
- Embrulha o `GroupPoint` (`GroupPoint_1`/`GroupPoint`) e repassa quase tudo: `StrategyType`, `Id`, `IdPoint`, `ParentGroupPointId`, `AltPosition`, `HaveAltPosition`, `BasePosition`, `Position`, `ToWallVector`, `FirePosition`, `TiltType`, `CoverLevel`, `DefenceInfo`, `BordersLightHave`, `LeftBorderLight`, `RightBorderLight`, `AlwaysGood`, `CanLookLeft`, `CanLookRight`, `HideLevel`, `PlaceId`, `EnvironmentType`, `EnvironmentId`, `IsGoodInsideBuilding`, `IsSpotted`, `Special`, `CoverType`, `Owner`, `CorePointInGame`. Constantes `MAX_DEFENCE_LEVEL_SIDE` (8) e `MAX_HIDE_VAL` (100) sem uso aqui.
- **Estado próprio do bot:** `CanIShootToEnemy` (resultado da busca), `lastCanShoot` e `NextCheckCanShootTime` (cache de 2 s de `CanShootToTargetCast`), pesos `StartBaseWeight`/`BaseWeight`, `CoveringWeight`/`CoveringWeight_1`, `DecreasedWeightCoef` (`SetWeight` chamado só pelo `GClass383`; `SetDecreasedWeight` sem chamador).
- Construtor `CustomNavigationPoint`. Repasses ao ponto do mapa: `Block` (área de perigo), `Unblock`, `Spotted` (10 chamadores: memória, granada, fumaça, artilharia, camadas), `IsFreeById`, `SetOwner`, `SetFree`. `SetClose` e `SetLong` vazios.
- `IsDangerPositionFarEnough`, `CanIHide` e `CanIHideFromPos` repassam ao `GClass394` (§4.4).
- `CanShootToTargetCast` (`:175-203`): se o alvo está visível e dá para atirar, sim; senão um raio do ponto ao alvo, **no máximo a cada 2 s**, e só se o alvo foi visto há pouco. Usado para decidir **ficar atirando da cobertura** (5 camadas).
- `IsGoodForGrenade` (`:360-378`): a parede está virada para a granada e há obstáculo entre o bot e ela.
- Desenho: `OnDrawGizmosAsAmbush`, `OnDrawGizmosFullAsCover`, `method_0` (cor por `HideLevel`), `method_1` (marca "bom dentro de prédio").

## 2. `GClass411` — as cópias por bot (cache)
Alias comunitário: `AICoversDataCache`.
- `AicoversData_0` (a malha do mapa) e `Dictionary_0` (id → lista de cópias). Construtor `GClass411`.
- `PreCache` (`:19-29`): no `BotsController.Init`, `AICoversData.CachePoints` pede **30** (`PreCache(30)`, `AICoversData.cs:924-927`): cria as cópias para os ids 0 a 29.
- `method_0` (`:31-43`): uma lista com **uma cópia de cada ponto do mapa e de cada ponto manual**, cada uma também adicionada ao `Childs` do ponto.
- `GetCovers` (`:45-52`): chamado por `BotVoxelesPersonalData.Activate` na ativação do bot (`BotOwner.method_10`). Id em cache → devolve; **senão cria tudo de novo e não guarda no cache**.
- ⚠️ O id do bot é o `Player.Id` (`BotOwner.cs:481`), que cresce na raid. A partir do 30º jogador, cada bot ativado aloca uma cópia por ponto do mapa, e o `Childs` de cada ponto segura essas cópias **até o fim da raid** (ninguém remove; `Childs` só é recriado no `InitForGame`). Custo: memória e um pico de CPU no spawn, proporcionais ao número de pontos do mapa. No Fika os ids podem ser outros (conferir no bloco do Fika).

## 3. `BotCoversData` — o pedido de cobertura do bot
- **Estado:** `Gclass380_0` (a busca do "mais próximo", §3.2), `CoverFinderAnalyzer` (`GClass531`, sem efeito, §7), `LastSearchData` (com `SetLastCoverSearchInfo`, sem chamador), `LastClosestFriend` e `LastClosestFriendSDist`, `ConnectionGroupId`, `LastCustomNavigationPoint` (última cobertura). Construtor `BotCoversData`. `Init` e `Dispose` vazios.
- `CarePositions` (`:206-237`): conjunto **novo por chamada** com a última posição de cada inimigo do grupo visto nos últimos `CARE_ENEMY_ONLY_TIME` (30 s), o perigo do alvo, a granada e as zonas de artilharia ativas; remove as além de `MAX_DANGER_CARE_DIST_SQRT` (52 900 = 230 m). Chamado por cada criação de `CoverSearchData` e por 6 camadas.
- Buscas pelo "mais próximo que serve" (todas via `Gclass380_0.GetClosestPoint`, cada uma com uma closure de filtro):
  - `GetFreeClosePoint`: não queimado e longe do alvo atual (11 chamadores: alvo do grupo, mover-se ao inimigo, ataques…).
  - `ClosestGreenPoint`: só mato, nível mínimo (`method_0`), cômodo, longe do colega e do alvo.
  - `FindHidePoint`: cômodo, só bons dentro de prédio, e (se `HideLevel` maior que o mínimo) livre, não queimado e longe do colega (granada, artilharia, BTR, camadas).
  - `FindClosestPoint`: livre, não queimado, longe do alvo, filtro extra.
  - `GetClosestPoint`: filtro opcional; **40 chamadores** (perigo, ir até um ponto, sono, patrulha, procura, seguir jogador, camadas de boss…).
  - `FindClosestPoint_1` e `GetFreeClosePoint_1` implementam a interface `ICoversData`. ⚠️ A versão da interface de `GetFreeClosePoint` **ignora os filtros** (`noRestrictions: true`); quem chama pela interface recebe outro resultado que quem chama pela classe.
- `method_0` (`:494-511`): o ponto atende o nível pedido (em pé aceita tudo; agachado aceita agachado e deitado; deitado só deitado).
- `GetClosePoints` (`:253-279`): pontos num raio, voxel a voxel (`method_1` adiciona). ⚠️ O primeiro voxel é o da posição pedida, mas os anéis (`GetVoxelesInRadius`) são em volta do **voxel atual do bot**: para posição longe do bot, mistura áreas. Chamado pela memória (`Spotted`), granada, fumaça, área de perigo, mover-se ao inimigo e artilharia.
- `GetVoxelesInRadius` (`:385-423`): o anel de voxels a `step` do bot (lista nova por chamada).
- Amigos: `GetClosestFriend` (o colega mais próximo; 6 chamadores), `DistToClosestFriend` (sem chamador), `ClosestFriendCoverPoint` (a cobertura do colega mais próximo, ou a posição dele; usado pelo ataque e por camadas).
- `GetClosest` e `GetClosestByClosestsVoxeles`: repasses à malha do mapa. `SetClose` (chamado ao usar arma estacionária) e `SetLong`: vazios.

### 3.1 Closures do `BotCoversData` — `Class178`, `Struct9`, `Class179`, `Class180`, `Class181`, `Class182`
Geradas pelo compilador para os filtros acima (uma alocação por chamada): `Class178` (`botCoversData_0`, `minSDistToEnemy`, `method_0`) para `GetFreeClosePoint`; `Struct9` (`pos`, `sDist`, `list`, `botCoversData_0`) para `GetClosePoints` (struct, sem alocação própria); `Class179` (`botCoversData_0`, `coverLvl`, `checkPlaceID`, `placeId`, `friendCover`, `checksDistMinToTarget`, `trg`, `sDistMinToTarget`, `method_0`) para `ClosestGreenPoint`; `Class180` (`placeId`, `onlyWithInsideCover`, `minLvl`, `friednData`, `botCoversData_0`, `method_0`) para `FindHidePoint`; `Class181` (`botCoversData_0`, `trg`, `sMinDist`, `isGood`, `method_0`) para `FindClosestPoint`; `Class182` (`botPos`, `method_0`) para o corte de distância de `CarePositions`.

### 3.2 `GClass380` — busca do "mais próximo que serve"
Alias comunitário: `CoverFindGraphFunc`. Um por bot.
- **Estado:** `HashSet_0` (visitados), `Gclass368_0` (fronteira ordenada), `GroupPoint_0` e `Float_0` (melhor reserva: livre e não queimado, mais perto de 7 m da posição; `Float_1` = 49 = 7²), `Int_0` (passos), `Bool_0` (log de depuração), `StringBuilder_0`.
- `GetStartPoint` (estático, `:35-82`): a última cobertura se está a menos de 4 m e mesma altura; senão o ponto mais perto nos voxels vizinhos (Scav sem mato); senão o ponto-semente do voxel, a última cobertura, `FoundStartPointExtended` (procura em anéis 2 a 9) ou o mais perto da malha. Tem um laço que **percorre os pontos e não faz nada** (`:64-67`).
- `GetClosestPoint` (`:84-147`): ⚠️ **aloca um `StringBuilder` a cada chamada**, mesmo sem log. Se a semente serve, devolve. Senão `method_8`. Senão a reserva (`GroupPoint_0`). Senão **refaz a busca inteira sem filtro**.
- `method_8` (`:207-290`, **recursivo**, até `maxIterations` e 1000): tira o mais próximo da fronteira (`method_6` cria um `GroupPointSearchData` por ponto, peso = 1/distância²), testa, guarda a reserva e expande os vizinhos.
- `method_5` (registra a busca para depuração) e `method_7` (texto de depuração).

### 3.3 `GClass368` — a fila "ordenada"
Alias comunitário: `NetCalcSortedList`. `List_0`, `Count`, `Add` (inserção **linear** na posição), `Clear`, `AllData`, `Remove`, `FirstOrDefault` (LINQ), `TakeFirstAndRemove` (pega o primeiro e **remove por busca**, também linear). Fila de prioridade O(n) por operação: a busca fica O(n²) no número de pontos olhados. Um heap resolveria.

## 4. A busca principal de cobertura

### 4.1 `CoverPointMaster` — porta de entrada (um por grupo)
- **Estado:** `BotZone`, `FinderByGraph` (`GClass381`, §4.2), `NearCoverGroupsCache` (**estático**, `GClass391`, §7), `CanDraw`, `ListToDel`, `NearGroups`, `NearGroupByPlace` (as três coleções só são limpas). Constante `LOWEST_ANG_COVER` (0,1736 = cos 80°, o desvio máximo entre parede e inimigo). `Create` (no construtor do `BotsGroup`) e construtor `CoverPointMaster`.
- `GetCoverPointMain` (`:94-101`): com `UseSelfFindPoint` (**padrão verdadeiro**), passa por **`Brain.FindPoint(data, method_0, checkCurrent)`**, ou seja, pela camada ativa (N01 C6); senão `method_0` direto. **54 chamadores**: ataque (`BotAttackManager`), granada, artilharia, BTR, caminho (`BotPathFinderClass`), seguidores, cura, emboscada… e o **UNTAR**.
- `method_0` (`:208-255`): força "esconder" se não há alvo de tiro; **cria um `Stopwatch` a cada busca** (o tempo não é usado); `FinderByGraph.GetCover`; se falhar, `GetFreeClosePoint`, `FindClosestPoint` e o ponto-semente do voxel (marcados como "não dá para atirar"). Com ponto a ficar perto, se o achado está longe demais (7 m × `GOOD_DIST_TO_POINT_COEF`: PMC 9999, sem efeito; Scav 1,8 → 12,6 m), troca pelo livre mais perto dele. ⚠️ Se tudo falhar, `customNavigationPoint` é nulo e a linha `:245` lança `NullReferenceException`; o ponto-semente também pode ser nulo (`:238`).
- `IsCurrentPointGood` (`:103-182`): a cobertura atual ainda serve? Scav em mato não; queimada, ocupada, outro cômodo não; precisa proteger de todas as posições de perigo; e, conforme o tipo de busca, deixar atirar ou estar perto do ponto pedido. Chamado pela camada base (`method_11`) e pelo `BotCoverSearchInfo`.
- Repasses: `GetFreeClosePoint`, `GetClosePoints`, `ClosestGreenPoint` (três sobrecargas: com nível deitado por padrão, com nível, com distância mínima ao alvo).
- `GetNearPoint`, `smethod_0` e `smethod_1`: **sem chamador**. `Class110` (`recursionLevel`, `method_0`) é a closure de `smethod_1`.
- `Dispose` (no `BotsGroup.Dispose`): limpa as coleções e **o cache estático compartilhado** (`NearCoverGroupsCache.Dispose`); limpa `NearGroups` e `NearGroupByPlace` duas vezes.
- `GStruct10` (`CoverPos`, `MinDistToFriend`): "fique longe da cobertura do colega".

### 4.2 `GClass381` — a busca pelo grafo
Alias comunitário: `CoverFindGraphSearchData`. Um por grupo.
- **Estado:** `HashSet_0` (na fronteira), `HashSet_1` (já tirados), `Gclass368_0` (fronteira).
- `GetCover` (`:20-40`): semente pelo `GClass380.GetStartPoint`, **cria um `DebugCoverFindGraphSearchData` por busca** (sempre) e roda `method_6`.
- `method_5` (`:42-57`): põe o ponto na fronteira com o peso de `CoverSearchData.GetPower` (§5); marca "não dá para atirar" se o alvo está além do alcance do bot.
- `method_6` (`:59-94`, **recursivo**): conta o ponto; para em `MAX_POINS_CHECK_TOTAL` (500) ou `MAX_POINS_CHECK_RAY` (100); testa (`method_7`); passou → devolve a cópia do bot; senão expande os vizinhos e segue pelo de maior peso. Afrouxa os filtros de lugar depois de 50 pontos na fronteira (`TryDropExtraPlacements`).
- `method_7` (`:96-140`): Scav recusa mato; bandeira especial; ambiente ou cômodo; **"atrás do inimigo"** (`DELETE_POINTS_BEHIND_ENEMIES`, padrão sim: `method_2` do §4.3); queimado; ocupado; e o teste final pelo modo: atirar e esconder (`method_1`), só atirar (`method_0`), só esconder (`method_4`).

### 4.3 `GClass379` — os testes do ponto
Alias comunitário: `CoverFindLibrary`. `List_0` (sem uso real; só limpa). Construtor `GClass379`.
- `method_1` (atirar e esconder, `:39-100`): ponto comum → precisa **proteger** (`GClass394.CanIHide`) e, conforme o modo, **atirar** (raio até o alvo, conta no limite de raios) ou **lançar granada** (trajetória a 45°). Ponto `AlwaysGood` → só distância ao perigo (exceto atirador de elite) e um raio até o alvo.
- `method_0` (só atirar, `:12-37`): ⚠️ recusa o ponto como "perto demais" quando `IsDangerPositionFarEnough` é **verdadeiro**, isto é, quando está **longe o bastante** do perigo. Parece invertido em relação ao `method_1` (`:78`). Usado por `GClass172` e `GClass76`. Confirmar o efeito em jogo antes de chamar de defeito.
- `method_4` (só esconder): proteger (ou distância ao perigo, se `AlwaysGood`).
- `method_2` (`:102-122`): "atrás do inimigo": recusa o ponto se, visto de alguma posição de perigo, ele está do lado oposto ao bot (produto escalar no plano).
- `method_3` (maior `CoveringWeight`): **sem chamador**.

### 4.4 `GClass394` — "dá para me esconder daqui?"
Alias comunitário: `PointsSearchHelper`.
- `CanIHide` (`:29-39`): para **cada** posição de perigo, `CanIHideFromPos`.
- `CanIHideFromPos` (`:53-69`): perigo mais perto que `MIN_TO_ENEMY_TO_BE_NOT_SAFE` (PMC 15 m, Scav 8 m) → não; senão, por padrão, **a parede precisa estar virada para o perigo** (até 80°, `Class111`: `sDistToEnemy`, `dirEnemy`, `wallVector`, `method_0`); com `UseLineCastToCover`, também um raio que **bata** em algo entre o ponto e o perigo. A closure é alocada a cada chamada.
- `IsDangerPositionFarEnough` (`:41-51`): todas as posições de perigo estão além da distância mínima.

## 5. `CoverSearchData` — o pedido de busca
Criado **a cada busca** (30+ lugares). Dois construtores `CoverSearchData`: o comum chama `bot.CarePositions()` (conjunto novo) e lê as configurações; o completo recebe tudo. Os dois chamam `RefreshCollectionInfo`, que **cria um coletor de depuração** (`GClass388`) por busca.
- **Campos:** `Bot`, `CenterPos`, `MinDistSqr`, `MaxDistSqr`, `MinSDistToCarePos` (`MIN_TO_ENEMY_TO_BE_NOT_SAFE_SQRT`), `SearchType`, `Shoot2Point`, `CarePositions`, `CheckShootHide`, `PointToBeClose`, `UseLineCastToCover` (falso por padrão), `UseAngCastToCover` (verdadeiro), `shootType`, `ArrayType`, `UseSelfFindPoint`, `EditorsCoverPointDebugData`, `DebugCoverPointsDataCollector`, `PlaceInfo`, `EnvironmentId`, `Special`, `CloseFriendCover`, `coverSearchDefenceData` (obsoleto), `searchLabel`, `ExtraPlacementsDropped`, `StepToDropExtraPlacements` (50; `SetStepToDropsExtraPlacements` sem chamador), `PointsCheckedTotal`, `PointsCheckedRay`, `MaxIterations`.
- Contadores: `IncreasePointCheckCounter`, `AddPointCheckRay`, `TryDropExtraPlacements`.
- **Pesos** (`GetPower`, `:190-201`), maior primeiro:
  - `CalcPowerPoint` (atirar, cobrir e perto do bot): 1/distância ao bot (`method_3`) + penalidade de colega.
  - `CalcPowerOnlyDistToBot` → `CalcDist`: `method_2` (1/distância; sem alvo visto há 6 s, pesa o nível de defesa menos `DEFENCE_LEVEL_SHIFT` = 0) e, com `DEPENDS_Y_DIST_TO_BOT` (falso), corta 90% se o andar é outro. Padrão das buscas.
  - `PowerDistToBot`: idem, com o nível de defesa no modo esconder.
  - `PowerDistToBotAndToTarget`: 50,3/distância ao centro + 10/distância ao bot.
  - `PowerDistToCenter`: 1/distância² ao centro.
  - `PowerDistToPoint`: prefere **7 m** (`GOOD_DIST_TO_POINT`) do ponto pedido; outro andar (mais de 1 m de altura) recebe −55 150.
  - `method_1`: −550 se a menos de `CHECK_CLOSEST_FRIEND_DIST` (12 m) da cobertura do colega, **só com `CHECK_CLOSEST_FRIEND`, desligado por padrão**.
  - `DistToBot`/`method_0`: distância ao bot. `method_4` (fórmula antiga com tiro, distância e colega; `FORMUL_COEF_*`): **sem chamador**.

## 6. `BotCurrentCoverInfoClass` — o bot na cobertura
Alias comunitário: `BotCurrentCoverInfo`. Uma por bot (dentro da memória, N05b).
- **Estado:** `CovPoint`/`CustomNavigationPoint_1` (cobertura atual) e `HaveCover`; `LastCover`/`CustomNavigationPoint_0`; `CoverStatus`/`ShootCoverStatus_0` (atirando, escondido, indo atirar, indo esconder); `AttackFromCoverType_0` (tiro ou granada); `ShootsFromCover`; `nextToLookTime`; `ComeToCoverTime`/`Float_7`, `LeaveCoverTime`/`Float_8`, `LastChangeCoverStatusTime`/`Float_9`; `Float_4` e `Float_5` (fim da transição; `IsCoveringComplete`, `IsOutOfCoverComplete`); `Float_6` (quanto agachar, `CalcSit`); `Float_2` (próxima checagem de segurança); `Float_3` (janela de "bala perto"); contadores `Int_0` (balas perto), `Int_1` (tiros levados de inimigo), `Int_2` (tiros de origem desconhecida); `Bool_0` (sair em "briga de cão"); `CoverWithPath` (`GClass423`, com `SetPathToCover` sem chamador); `BotOwner_0`. Constantes `Float_0` (2) e `Float_1` (1,2). Construtor `BotCurrentCoverInfoClass`.
- **Ciclo:** `ComeToCover` (ao entrar, via `Memory.IsInCover`): apaga a lanterna, zera tiros, para de correr, status "atirando". O setter de `CoverStatus` (`:133-168`) marca os tempos: transição de `HIDE_TO_COVER_TIME` (PMC 5 s, Scav 1,5 s); "atirando" escolhe granada se tem uma e espera `WaitInCoverBetweenShotsSecCurrent`. `ShouldGoToCover` (`:238-257`): volta a se esconder depois de `SHOOT_FROM_COVER` (4) tiros, ao fim do tempo ou com pente vazio. `CalcSit` reduz o agachar com o tempo. Os três são usados pelo nó de cobertura `GClass277`.
- **Saída:** `Leaved` (ao sair: zera, solta o ponto), `Spotted` (solta o ponto), `HitInCoverByEnemy`/`HitInCoverByUnknown` (contam tiros; `HITS_TO_LEAVE_COVER` e `_UNKNOWN` = **1** → "descoberto" no primeiro tiro), `AddShootDirection` (bala perto, no máximo a cada 0,5 s; 2 → "descoberto"), `TryCheckSafe` → `method_1` (a cada `TIME_CHECK_SAFE` = 2 s, com `CHECK_COVER_ENEMY_LOOK`): alvo visível a menos de `ENEMY_DIST_TO_GO_OUT` (PMC 3 m, Scav 1 m) → "descoberto" e briga de cão; ou alvo **olhando para o bot** a menos de `DIST_CHECK_SFETY` (PMC 10 m, Scav 9 m) com linha livre da arma dele → idem.
- `SetCover` (`:273-307`): guarda a anterior, **solta** a anterior (`SetFree`), **reserva** a nova (`SetOwner`). 69 chamadores.
- `method_0` (liga a saída em briga de cão) e `UseDogFight` (janela após sair). `CanChangeWayByDist`: sem chamador.

## 7. `BotCoverSearchInfo`, `GClass391` e `GClass531`
- **`BotCoverSearchInfo`** (implementa `IBot`, a visão que a busca tem do bot): `Brain`, `LastCover`, `ConnectionGroupId`, `Type`, `Position`, `BossToFollow`, `Covers`, `Id`, `IsDamaged`, `BotGrenadeController`, `LookSensorMask`, `CurCustomCoverPoint`, `Settings`, `GoalEnemy`, `MaxShootDist`, `CarePositions`, `GetVoxelesInRadius`, `GetVoxelSafe`, `GetVoxelesExtended`, `GetClosestsPointVoxelesExtended`, `GetClosest`, `IsCurrentPointGood` (repasses). Depuração: `LastDebug`/`LastDebugFunc`/`SetLastSearchDebug` (guarda a última busca: **o objeto de depuração criado em toda busca fica preso aqui até a próxima**), `LastDebugClosests`/`LastDebugClosest`/`SetLastSearchClosestsDebug`, `DebugLastCoverDrawSteps`, `DebugLastCoverDrawClosests`, `TryDrawGizmosLastSearchDebugByFull`, `TryDrawGizmosLastSearchDebugClosest`. Construtor `BotCoverSearchInfo`.
- **`GClass391`** (alias `NearCoverGroupsCache`): faixas de distância (`List_2`) e pontos por faixa (`List_0`, `List_1`), `HashSet_0`, delegate `GDelegate2`; `GetSearchRadius` (aloca `Tuple`), `GetNearGroups` (percorreria **todos** os pontos do mapa), `method_0`, `method_1`, `method_2` (busca binária da faixa), `Dispose`. **Só alcançável por `CoverPointMaster.smethod_0`/`smethod_1`, que não têm chamador**: código morto, exceto o `Dispose`.
- **`GClass531`** (alias `CoverFinderAnalyzer`): `Float_0`, `Int_0`, `Float_1`, `Float_2`, `Int_1`, `Bool_0`, construtor `GClass531`, `DoCalcCover` (conta buscas por segundo com trace): **sem chamador**.

---

## 8. Patches de mods nesta área

Nenhum patch nos ~120 plugins instalados. Por **chamada**: o **UNTAR** usa `GetCoverPointMain` (`BotUntarManager.GetCheckpointCoverPoint`). O SAIN não chama estas classes nos índices.

---

## 9. Conclusões do bloco para o Cortex

| # | Conclusão | Uso |
|---|---|---|
| C1 | **Cópias de todos os pontos de cobertura por bot nascido**, nunca liberadas (`GroupPoint.Childs`; cache só para ids 0 a 29). | Corrigir no Cortex: guardar o estado por bot só dos pontos que ele usa (dicionário esparso) ou remover as cópias ao fim do bot. Medir: pontos por mapa × bots nascidos numa raid longa, no headless. Cuidado: só remover cópias de bot **descartado** (a cobertura reservada é solta no `Leaved`/`Spotted`). Desenho discutido com o usuário (2026-10-28, descoberta, sem backlog): **"mural + caderninho"**: o `GroupPoint` já é o mural compartilhado (dados e reserva); a cópia só guarda estado pequeno do bot (`CanIShootToEnemy`, `lastCanShoot`, `NextCheckCanShootTime`, pesos). Criar a anotação **sob demanda** no `GetById` (10 chamadores), atender os 3 que percorrem a lista inteira (`BotVoxelesPersonalData.Points` ← `GClass170`, `GClass172`, `GClass409`) filtrando no mural, e remover as anotações do bot no descarte pela lista do que ele tocou. O tipo `CustomNavigationPoint` não pode sumir (69 chamadores de `SetCover`, UNTAR). Conferir a liberação da reserva em toda forma de saída do bot. |
| C2 | Os pontos do mapa já trazem **parede, altura, posição de tiro, espiar, inclinar, cômodo, dentro/fora** e um **grafo** de vizinhos. | Base direta para CQB: escolher canto para segurar porta, posição de cobertura mútua, progressão de ponto a ponto pelo grafo. Não precisa recalcular geometria. |
| C3 | A busca é "melhor primeiro" pelo grafo, **o primeiro que passa ganha**, com regras de peso por tipo; proteção = parede virada para o inimigo (80°); "não ficar atrás do inimigo". | Manter a estrutura; trocar a regra de peso pela do coordenador (setor, cobertura mútua, distância ao colega, rota de recuo). |
| C4 | **Reserva** de ponto por bot; penalidade por colega perto existe mas está **desligada**. | O coordenador do Cortex distribui pontos no esquadrão (espaçamento real). |
| C5 | Sai da cobertura com **1 tiro levado**, 2 balas perto, inimigo muito perto ou olhando de perto. | Comportamento reativo bom para começar; o Cortex pode separar "suprimido" (ficar abaixado) de "flanqueado" (trocar). |
| C6 | Quase todo pedido passa por `Brain.FindPoint` (N01 C6). | A hospedeira do Cortex precisa implementar `FindPoint` (pelo menos repassar ao `method_0`), senão granada, artilharia, BTR e caminho perdem a proteção. |
| C7 | Alocações por busca: `CoverSearchData`, `HashSet` de perigos, `GClass388`, `DebugCoverFindGraphSearchData`, `Stopwatch`, `StringBuilder`, um `GroupPointSearchData` por ponto, closures. Fila O(n). Recursão. | Pool dos dados de busca, heap no lugar da fila, laço no lugar da recursão, depuração só com flag. |
| C8 | Defeitos: `GClass379.method_0` parece invertido; `NullReferenceException` possível em `CoverPointMaster.method_0`; `GetClosePoints` em volta do bot; versão da interface de `GetFreeClosePoint` sem filtros; laço vazio em `GetStartPoint`; `HideLevel` fixo. | Lista de correções e de pontos a confirmar em jogo. |
| C9 | Código morto: `GClass391` (exceto `Dispose`), `GClass531`, `GetNearPoint`, `smethod_0`, `smethod_1`, `GClass379.method_3`, `CoverSearchData.method_4`, `SetStepToDropsExtraPlacements`, `DistToClosestFriend`, `SetLastCoverSearchInfo`, `CanChangeWayByDist`, `SetPathToCover`, `SetDecreasedWeight`, `CalcDefenceLevel`, `SetPosition`. | Inventário de corte. |

## 10. Pendências para os próximos blocos
1. **N06c:** `BotPathFinderClass` (chama `GetCoverPointMain` e `GetClosestPoint`), `PathControllerClass`.
2. **N06d:** `BotDangerArea` (`Block`, `GetClosePoints`), `BotBewareGrenade` (`FindHidePoint`, `Spotted`), `BotRun` (`SetCover`), `BotSearchData` (`GetClosestFriend`, `GoStraightCoverPoint`), `BotMoveToEnemyData`.
3. **Catálogo:** `GClass369` (`CanShootToTarget`, `HaveWall`, `TestDir`), `GClass383` (`CheckPointOnShootHide`), `GClass393` (estado em jogo do ponto), `GClass277` (nó de cobertura), `BotAttackManager`, `AICoversData`/`BotVoxelesPersonalData` (malha, voxels, ilhas), `GClass172` e `GClass76` (usuários do modo "só atirar").
4. **Em jogo:** número de pontos de cobertura por mapa e memória das cópias por bot (C1); efeito do `GClass379.method_0`.
5. **Fika:** como os ids de jogador são atribuídos no headless (afeta o cache de 30 ids do C1).

## Checklist de cobertura (N06b)
Conferida com `checar_cobertura.py` contra [`N06b-inventario-membros.md`](N06b-inventario-membros.md), por seção de tipo, com a checagem de frases-padrão.
