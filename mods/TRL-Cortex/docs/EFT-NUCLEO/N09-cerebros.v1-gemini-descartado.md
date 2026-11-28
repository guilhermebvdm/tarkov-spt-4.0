---
title: EFT núcleo — N09 — Catálogo dos cérebros
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-28
authors: [Saraiva, Gemini]
status: aprovado (2026-10-29)
executor: Gemini
---

# EFT núcleo — N09 — Catálogo dos 50 Cérebros de Bot

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadores, leituras/escritas de campos, sobrescritas e eventos confirmados via `scripts/il-index.sh --asm eft`. Inventário de referência: [`N09-inventario-membros.md`](N09-inventario-membros.md) (50 arquivos, 57 tipos).

---

## 1. Resumo em linguagem simples

Os 50 cérebros concretos do EFT (subclasses de `BaseBrain`) são as estratégias que montam a lista inicial de camadas de decisão de cada papel (`WildSpawnType`) quando o bot nasce em `StandartBotBrain.Activate()` (`StandartBotBrain.cs:40-209`). A grande maioria (19 cérebros) é puramente declarativa: apenas instancia suas camadas no construtor, define a string de depuração em `ShortName()` e devolve os pesos das camadas de eventos globais em `EventsPriority()`. Os outros 31 cérebros adicionam estado próprio, reação a eventos de combate/morte ou lógica por frame em `ManualUpdate()`.

### Os 6 achados mais relevantes para o TRL-Cortex

1. **Bug vanilla de reinscrição no `Dispose` do Rogue (`ExUsecBrainClass.cs:449-460`):** `Dispose()` chama `method_27()`, que percorre `CoversData.AIPlaceInfoHolder.Places` e executa `place.OnPlayerEnter += method_15` e `place.OnPlayerExit += method_13` (`+=` em vez de `-=`). Ao morrer ou sofrer despawn, o Rogue **se inscreve uma segunda vez** nas zonas do mapa; o objeto `ExUsecBrainClass` e o `BotOwner` morto ficam retidos até o fim da raid, e `method_15` continua disparando quando um jogador entra na zona.
2. **Inscrições globais permanentes sem `Dispose` em PMCs BEAR e USEC (`GClass348.cs:83`, `GClass350.cs:83`):** todo bot `pmcBEAR` e `pmcUSEC` inscreve `Singleton<BotEventHandler>.Instance.OnBeingHit += method_6` no construtor e **não sobrescreve `Dispose()`** (nem remove `-= method_6` em lugar algum). A cada tiro que acerta qualquer entidade na raid, todos os PMCs BEAR/USEC já criados (vivos e mortos) executam `method_6`. Além disso, `GClass310`, `GClass348`, `GClass349` e `GClass350` inscrevem `BotEventHandler.OnKill` quando `Owner.Boss.IamBoss` sem limpeza em `Dispose`, e `GClass341` (`OnScoutWannaAttack += method_8`) e `GClass344` (`OnGoalEnemyChanged += method_6`) também não desinscrevem ao morrer.
3. **Acúmulo de inscrições e falta de `Dispose` em `CultistEventsClass` (`GClass360.cs:129, 200, 318-353`; `CultistEventsClass.cs:46-51, 81-84`):** cada `sectantWarrior` (`GClass360`) chama `CultistEventsClass.ManualUpdate()` todo frame; a cada 5 s, se houver um jogador humano vivo portando o amuleto (`FindCultistAmulet() != null`), `CultistEventsClass.method_2` executa `Singleton<BotEventHandler>.Instance.OnBeingHit += method_4` sem remover a inscrição anterior, acumulando múltiplos delegates a cada 5 s. Para agravar, `GClass360.Dispose()` nunca chama `CultistEventsClass.Dispose()`.
4. **Custo real por frame nos 10 cérebros que sobrescrevem `ManualUpdate`:**
   - 2 são no-op (`GClass316` Partisan e `GClass330` BirdEye só chamam `base.ManualUpdate()`);
   - 1 **não chama `base.ManualUpdate()`** (`GClass341` Gluhar Scout só roda um timer de 2 s para `method_11()`);
   - 1 executa código morto todo frame (`GClass361` Predvestnik chama `method_8()`, que aborta em `if (!Bool_0)` porque `Bool_0` nunca é escrito na classe — cópia incompleta de `GClass362`);
   - `GClass315` (Killa Agro) roda um `GClass25` de **10 s** (`method_6`) que denuncia ao grupo inimigos a ≤ 2 m de `Vector3_0` com o **inventário aberto** (`IsInventoryOpen()`);
   - `ExUsecBrainClass` (Rogue) executa 4 checagens por frame (`method_16`, `method_19`, `method_23`, `method_20`) que ligam/desligam as camadas 17 (intruso em zona interna) e 10 (arma estacionária) e, a cada 7 s, configuram supressão estacionária (`method_21`/`method_22`);
   - `GClass324` (Infected) consulta o slot `Scabbard` do inventário todo frame para forçar arma branca fora do modo `Shooting`;
   - `GClass354` (ShooterBTR) aponta `btrVehicle.BTRTurret.targetPosition` para a cabeça do `GoalEnemy` visível todo frame.
5. **Camadas condicionais e duas omissões na tabela `00a`:** a camada 13 (`Class105` Pursuit) de `GClass348`, `GClass349` e `GClass350` depende de `if (withPursuit)`, mas `StandartBotBrain.Activate()` passa `withPursuit: false` para os três (só `GClass311` `assaultGroup` recebe `true`). Em `GClass355` (Scav `assault`), a camada 18 (`GClass41` `PushAndSup`) nasce ativa só em `BotDifficulty.hard` (`GClass355.cs:80-82`), podendo ativar com 20% de chance na primeira baixa do grupo (`method_6`). A conferência contra o código também revelou **2 camadas omitidas pela tabela `00a`**: camada 3 (`GClass135`, prio 0) em `GClass315.cs:56-67` e camada 10 (`GClass62`, prio 100, `activeOnStart: false`) em `GClass360.cs:109-110`.
6. **Explicação dos `ShortName` `None` e `PMC`:** `GClass331` e `GClass324` apareciam como `None` na tabela `00a` porque não retornam literal simples (`GClass331` retorna o campo `String_0`, que vale `"FlBoarCl"` ou `"FlBoarSt"`; `GClass324` usa um `switch` em `Gclass98_0.CurrentZombieMode` retornando `"InfectedSlow"`, `"InfectedFast"`, `"InfectedShooting"` ou `"Zombie[?]"`). Já `"PMC"` se repete em `GClass311` (`assaultGroup`, com `withPursuit: true`) e `GClass349` (`pmcBot`/`arenaFighterEvent`, com `withPursuit: false`).

---

## 2. Padrões comuns a todos os cérebros

1. **Seleção e criação do agente (`StandartBotBrain.cs:40-209`):** `StandartBotBrain.Activate()` faz `switch (BotOwner_0.Profile.Info.Settings.Role)` (`:42-204`), instancia a subclasse de `BaseBrain` em `BaseBrain` e em seguida cria `Agent = new AICoreAgentClass<BotLogicDecision>(BotOwner_0.BotsController.AICoreController, baseBrain, BotActionNodesClass.ActionsList(BotOwner_0), BotOwner_0.gameObject, name, (BotLogicDecision decision) => BotActionNodesClass.CreateNode(decision, BotOwner_0))` (`:207`), disparando `OnSetStrategy?.Invoke(BaseBrain)` (`:208`).
2. **Construtor de `BaseBrain` (`BaseBrain.cs:17-28`):**
   - grava `Owner = owner` (`:19`);
   - avalia `flag = DebugBotData.UseDebugData && DebugBotData.Instance.DebugBrain` (`:20`), instancia a camada `Debug = new GClass71(owner, 1000)` (`:21`) e a registra via `method_0(1000, Debug, flag)` (`:22`); se `flag` for verdadeiro, chama `ActivateDebug(DebugBotData.Instance.DebugBotDesition)` (`:23-26`);
   - chama `method_5(owner)` (`:27`) **antes** do corpo do construtor da classe filha rodar.
3. **Injeção das camadas de evento em `BaseBrain.method_5` (`BaseBrain.cs:82-118`):** chama o virtual `EventsPriority()` (`:84`). Se devolver `null` (apenas `GClass354`), nada é adicionado. Se devolver um `GClass671` (`GClass671.cs:25-33`, cujos 2 últimos parâmetros têm default `-1`), registra com `method_0` cada camada cujo peso seja `> 0`:
   - `Khorovod > 0` → ID `503`, `GClass73(owner, gClass.Khorovod)`, `activeOnStart: false` (`:87-91`);
   - `ForceAttack > 0` → ID `501`, `GClass62(owner, gClass.ForceAttack)`, `activeOnStart: false` (`:92-96`);
   - `ForcePersuit > 0` → ID `502`, `Class105(owner, gClass.ForcePersuit)`, `activeOnStart: false` (`:97-101`);
   - `FollowPlayer > 0` → ID `504`, `GClass72(owner, gClass.FollowPlayer)`, `activeOnStart: false` (`:102-106`);
   - `HalloweenHide > 0` → ID `506`, `GClass61(owner, gClass.HalloweenHide)`, **`activeOnStart: true`** (`:107-111`);
   - `GoToGenerator > 0` → ID `507`, `GClass136(owner, gClass.GoToGenerator, tryFinGreenFirst: false, CoverLevel.Lay, usePeriodForceReched: true)`, `activeOnStart: false` (`:112-116`).
4. **Classes-mãe intermediárias (fora do inventário N09, mas herdadas por 11 cérebros):**
   - `GClass326` (`ExUsecAbstractStrategy`, `GClass326.cs:7-65`): mãe de `BossKnightBrainClass` e `ExUsecBrainClass`. Mantém `HashSet_0` (`HashSet<BotsGroup>`). `method_6()` (`:17-25`) inscreve `Bots.OnBotAdd += method_7` e percorre os bots existentes chamando `method_8(botOwner.BotsGroup)` (`:32-42`), que inscreve `botsGroup.OnReportEnemy += method_9` em todo grupo diferente do próprio cujo boss seja `exUsec` ou `bossKnight`. Quando qualquer um desses grupos reporta inimigo, `method_9` (`:44-47`) replica a posição no grupo local via `Owner.BotsGroup.SetEnemyPos(..., EEnemyPartVisibleType.Sence)`. Sobrescreve `Dispose()` (`:49-53`) chamando `method_10()` (`:55-64`), que desinscreve `OnReportEnemy -= method_9` e `OnBotAdd -= method_7`.
   - `GClass337` (`GluharAbstractLayersStrategy`, `GClass337.cs:6-32`): mãe de `GClass338`, `GClass339`, `GClass340` e `GClass341`. Guarda `Gclass435_0` (`GClass435`, lógica de boss do Gluhar), define `SetBoss(GClass435 gluhar)` (`:28-31`) e `SubFindBoss(IBossToFollow bossToFollow)` (`:16-26`, que faz cast de `BossLogic` para `GClass435` e chama `SetBoss`).
   - `GClass356` (`StrategyLayersWithCorePositions`, `GClass356.cs:5-13`): mãe de `BossKojaniyBrainClass`, `GClass357`, `GClass361`, `GClass362`, `GClass363` e `GClass359`. Declara `public abstract void SetCorePosition(Vector3 pos);` (`:12`), chamado por `GClass445<T,U>.SetFollowersPositions()`.
   - `GClass359` (`SectantCoreLayersStrategy`, `GClass359.cs:4-20`): herda `GClass356`; mãe de `GClass360`. Declara `abstract BotOwner Bot { get; }`, `SetBoss(GClass448)`, `SetAttackWithDelay(float)`, `IsCurShootAndRun()` e `TryChangeToMelee()`.

---

## 3. Catálogo dos 50 cérebros

## `BossKnightBrainClass` — BossKnightLayersStrategy — ShortName `Knight`

| Atributo | Detalhe (`BossKnightBrainClass.cs:1-81`, herda `GClass326` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossKnight` (`StandartBotBrain.cs:105-107`). |
| **Construtor** | `BossKnightBrainClass(BotOwner owner)` (`BossKnightBrainClass.cs:43-65`): recebe `owner`, chama `GClass326.method_6()` (`:46`) para assinar `OnReportEnemy` de outros grupos de Rogues/Knight e registra 7 camadas (`:47-64`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere integralmente com a tabela `00a` (7 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 55, 76)` (`BossKnightBrainClass.cs:67-70`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (55) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"Knight"` (`BossKnightBrainClass.cs:77-80`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate`. Herda `GClass326.Dispose()` (`GClass326.cs:49-53`), que remove `OnReportEnemy -= method_9` e `OnBotAdd -= method_7`. |
| **Para o Cortex** | Relevante: compartilha radar de inimigos inter-grupos via `GClass326` e expõe `ForceRecalcShootPos()` para o controlador `GClass440` dos Goons. |

- **`Gclass80_0`** (`BossKnightBrainClass.cs:41`, `GClass80`): referência direta à camada de assalto do Knight (`KnightFight`, ID `Int_0 = 1`, prioridade 62). Escrita uma única vez no construtor (`:57`) e lida em `:58` (`method_0`) e em `ForceRecalcShootPos()` (`:74`).
- **`ForceRecalcShootPos()`** (`BossKnightBrainClass.cs:72-75`): delega diretamente para `Gclass80_0.ForceRecalcShootPos()` (`:74`). Chamado por `GClass440.method_5(int)` quando o boss lógico dos Goons redistribui posições de tiro da patrulha; custo O(1) (apenas marca flag na camada `GClass80`).

---

## `BossKojaniyBrainClass` — FollowerKojaniyLayersStrategy — ShortName `FollowerKojaniy`

| Atributo | Detalhe (`BossKojaniyBrainClass.cs:1-79`, herda `GClass356` `:6`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.followerKojaniy` (`StandartBotBrain.cs:62-63`). |
| **Construtor** | `BossKojaniyBrainClass(BotOwner owner)` (`BossKojaniyBrainClass.cs:40-57`): recebe `owner` e registra 6 camadas (`:42-56`, todas `activeOnStart: true`), guardando 3 delas nos campos abaixo. |
| **Camadas vs `00a`** | Confere com a tabela `00a` (6 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 55, 76)` (`BossKojaniyBrainClass.cs:59-62`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (55) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"FollowerKojaniy"` (`BossKojaniyBrainClass.cs:75-78`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (sem inscrições em eventos). |
| **Para o Cortex** | Relevante apenas se o Cortex substituir a IA dos seguidores do Shturman (`GClass446` consulta `IAmReady` e injeta o boss via `SetBossKojaniy`). |

- **`Gclass105_0`** (`BossKojaniyBrainClass.cs:30`, `GClass105`): guarda a instância da camada de combate do seguidor do Shturman (`FlKojaniy`, ID `Int_0 = 1`, prio 60), criada em `:46`, registrada em `:47` e consultada por `IAmReady` (`:38`), `SetBossKojaniy` (`:66`) e `SetCorePosition` (`:71`).
- **`Gclass106_0`** (`BossKojaniyBrainClass.cs:33`, `GClass106`): guarda a camada `Kojaniy_Target` (ID `Int_2 = 3`, prio 40), atribuída em `:49` e passada a `method_0` em `:50` sem uso posterior na classe.
- **`Gclass135_0`** (`BossKojaniyBrainClass.cs:36`, `GClass135`): armazena a camada de patrulha em torno da serraria (`PatrolFollower`, ID `Int_1 = 2`, prio 11), criada em `:55` e atualizada quando `SetCorePosition` (`:72`) reposiciona a âncora do grupo.
- **`IAmReady`** (`BossKojaniyBrainClass.cs:38`, `bool`): propriedade somente-leitura que retorna `Gclass105_0.IAmReady`. Consultada por `GClass446.method_5()` no controlador do Shturman para saber se o seguidor está pronto para revezar tiro/ataque.
- **`SetBossKojaniy(GInterface7 Kojaniy)`** (`BossKojaniyBrainClass.cs:64-67`): repassa a instância do boss lógico (`GClass446`) para `Gclass105_0.SetBossKojaniy(Kojaniy)` (`:66`). Chamado uma vez por `GClass446.SetLogicToFollower` quando o seguidor se vincula ao Shturman.
- **`SetCorePosition(Vector3 corePosition)`** (`BossKojaniyBrainClass.cs:69-73`): sobrescrita de `GClass356.SetCorePosition`; propaga o ponto central da serraria para `Gclass105_0.SetCorePosition(corePosition)` (`:71`) e `Gclass135_0.SetCorePosition(corePosition)` (`:72`). Chamado polimorficamente por `GClass445<T,U>.SetFollowersPositions()`.

---

## `ExUsecBrainClass` — ExUsecLayersStrategy — ShortName `ExUsec`

| Atributo | Detalhe (`ExUsecBrainClass.cs:1-461`, herda `GClass326` `:9`, contém `Class233` `:12` e `Class234` `:23`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.exUsec` (`StandartBotBrain.cs:99-100`). |
| **Construtor** | `ExUsecBrainClass(BotOwner owner)` (`ExUsecBrainClass.cs:134-182`): busca arma estacionária mais próxima via `Owner.WeaponManager.Stationary.TryFindClosests(Owner.Position, withSetTarget: true, out StationaryWeaponLink_0)` (`:139`). Se encontrada, marca `Bool_0 = true` (`:141`), `Bool_1 = true` (`:142`), inscreve `Owner.GetPlayer.BeingHitAction += method_26` (`:143`) e `hearingSensor.OnEnemySounHearded` (`Delegate.Combine`, `:145`), avalia lança-granadas em `Bool_2 = StationaryWeaponLink_0.IsGrenade()` (`:146`) e ativa o loop de supressão `Bool_3 = true` (`:147`). Inscreve `Singleton<BotEventHandler>.Instance.OnBeingHit += method_17` (`:151`), chama `method_11()` (`:153`) e registra **14 camadas** (`:154-181`). |
| **Camadas vs `00a`** | Confere com `00a` (14 camadas). **2 camadas não nascem ativas incondicionalmente:** camada `10` (`GClass81` `StationaryWS`, prioridade 75, `:160-161`) passa `activeOnStart: Bool_0` (só nasce ativa se `TryFindClosests` achou arma fixa em `:139`) e camada `17` (`GClass88` `GroupForce`, prioridade 95, `:156-157`) nasce com `activeOnStart: false` (ativada em `method_15` quando um jogador entra numa zona `AIPlaceInfoLogicExUsecAttack`). |
| **`EventsPriority()`** | `new GClass671(-1, 85, 45, 86, 27)` (`ExUsecBrainClass.cs:184-187`) → ativa 501 `ForceAttack` (85), 502 `ForcePersuit` (45), 504 `FollowPlayer` (86) e 506 `HalloweenHide` (27, `activeOnStart: true`). |
| **`ShortName()`** | `"ExUsec"` (`ExUsecBrainClass.cs:198-201`). |
| **`ManualUpdate` / `Dispose`** | Sobrescreve ambos (`ManualUpdate` em `:189-196` e `Dispose` em `:439-447`); detalhados abaixo. **Contém bug vanilla severo em `Dispose` → `method_27` (`:449-460`).** |
| **Para o Cortex** | **Alto risco / candidato a fix no Cortex:** `method_27` faz `+=` em vez de `-=` ao destruir o bot, vazando o `BotOwner` morto nas zonas `AIPlaceInfo` da estação de tratamento em Lighthouse. |

### Campos e propriedades de `ExUsecBrainClass`

- **`Float_7`** (`ExUsecBrainClass.cs:100`, `float`): timestamp (`Time.time`) de quando a camada 10 (`GClass81`) foi desativada em `method_24(false)` (`:415`), ou `0f` quando `method_23` detecta aviso `warnPlayer` (`:381`). Lido em `method_23` (`:389`) para aguardar 45 s (se sem inimigo) ou 60 s (`Float_0`) antes de reativar a camada 10.
- **`Float_8`** (`ExUsecBrainClass.cs:103`, `float`): próximo instante (`Time.time + 7f`) para avaliar supressão na arma fixa. Lido e atualizado a cada 7 s (`Float_1`) em `method_20` (`:319-321`).
- **`Bool_0`** (`ExUsecBrainClass.cs:106`, `bool`): indica se o Rogue possui arma estacionária atribuída (`StationaryWeaponLink_0 != null`). Escrito no construtor (`:141`) quando `TryFindClosests` encontra arma fixa; lido no construtor (`:144`, `:161`) para definir `activeOnStart` da camada 10 e em `method_23` (`:378`) como pré-condição para operar a camada 10.
- **`Bool_1`** (`ExUsecBrainClass.cs:109`, `bool`, inicia `true`): espelha se a camada 10 (`GClass81`, `StationaryWS`) está ativa. Escrito no construtor (`:142`), em `method_23` (`:382`, onde cai para `false` durante `warnPlayer`) e em `method_24` (`:402`); lido em `method_19` (`:306`), `method_23` (`:380`, `:384`) e `method_24` (`:400`).
- **`Bool_2`** (`ExUsecBrainClass.cs:112`, `bool`): `true` se `StationaryWeaponLink_0.IsGrenade()` (lança-granadas automático AGS-30). Escrito no construtor (`:146`) e lido em `method_20` (`:322`) para escolher entre `method_22` (granada) e `method_21` (metralhadora).
- **`Bool_3`** (`ExUsecBrainClass.cs:115`, `bool`): habilita o loop de supressão estacionária em `method_20`. Escrito como `true` no construtor (`:145`) se há arma fixa e lido a cada frame em `method_20` (`:319`).
- **`StationaryWeaponLink_0`** (`ExUsecBrainClass.cs:118`, `StationaryWeaponLink`): vínculo com a arma estacionária mais próxima encontrada no spawn (`:139`). Lido no construtor (`:146`) e em `method_24` (`:408`) para chamar `Owner.WeaponManager.Stationary.SetTargetStationary(StationaryWeaponLink_0)`.
- **`HashSet_1`** (`ExUsecBrainClass.cs:121`, `HashSet<IPlayer>`): conjunto de jogadores humanos dentro das zonas internas `AIPlaceInfoLogicExUsecAttack`. Escrito em `method_15` (`Add`, `:238`) e `method_14` (`Remove`, `:228`); `Count` é lido em `method_14` (`:229`) para iniciar o timer de 15 s quando o último intruso sai ou morre.
- **`Bool_4`** (`ExUsecBrainClass.cs:124`, `bool`): indica que o timer de 15 s para desligar a camada 17 (`GClass88`) está correndo. Escrito em `method_14` (`true`, `:231`), `method_15` (`false`, `:240`) e `method_16` (`false`, `:258`); lido todo frame em `method_16` (`:256`).
- **`Bool_5`** (`ExUsecBrainClass.cs:127`, `bool`): **campo write-only (sem leituras no IL)**. Escrito como `true` em `method_15` (`:246`) e como `false` em `method_16` (`:260`), mas nunca lido em nenhum método.
- **`Float_9`** (`ExUsecBrainClass.cs:130`, `float`): instante (`Time.time + 15f`) em que a camada 17 deve ser desativada após as zonas ficarem vazias. Escrito em `method_14` (`:232`) e lido todo frame em `method_16` (`:256`).
- **`AbstractSuppressStationary_0`** (`ExUsecBrainClass.cs:132`, `GClass507`): propriedade que retorna `Owner.SuppressStationary.CurUsingLogic`. Lida em `method_21` (`:335`, `:344`) e `method_22` (`:350`, `:370`) ao ordenar fogo de supressão na arma fixa.

### Métodos de `ExUsecBrainClass`

- **`ManualUpdate()`** (`ExUsecBrainClass.cs:189-196`): roda **todo frame** (via `AICoreAgentClass.Update` → `Strategy.ManualUpdate`). Chama em sequência:
  1. `base.ManualUpdate()` (`:191`, vazio em `AICoreStrategyAbstractClass`);
  2. `method_16()` (`:192`, verifica expiração do timer `Float_9` para desligar a camada 17);
  3. `method_19()` (`:193`, verifica se `GoalEnemy` está visível a `< 50f` há `> 3f` para desligar a camada 10 via `method_24(false)`);
  4. `method_23()` (`:194`, sincroniza `Bool_1` durante aviso `warnPlayer` e reativa a camada 10 após 45 s ou 60 s via `method_24(true)`);
  5. `method_20()` (`:195`, a cada 7 s dispara `method_22` ou `method_21` se `Bool_3` for `true`).
  Custo por frame: 4 chamadas diretas com comparações escalares; a cada 7 s percorre `EnemiesInfo.EnemyInfos` em `method_22` quando usa AGS-30.
- **`method_11()`** (`ExUsecBrainClass.cs:203-214`): chamado uma vez no construtor (`:180`). Percorre `Owner.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places` e, para cada `AIPlaceInfo` cujo `InfoLogicAllEnemy` seja `AIPlaceInfoLogicExUsecAttack`, inscreve `place.OnPlayerEnter += method_15` (`:209`) e `place.OnPlayerExit += method_13` (`:210`). Também inscreve `Owner.BotsGroup.OnEnemyRemove += method_12` (`:213`).
- **`method_12(IPlayer obj)`** (`ExUsecBrainClass.cs:216-219`): callback de `BotsGroup.OnEnemyRemove`; repassa `obj` para `method_14(obj)` (`:218`).
- **`method_13(Player obj)`** (`ExUsecBrainClass.cs:221-224`): callback de `AIPlaceInfo.OnPlayerExit`; repassa `obj` para `method_14(obj)` (`:223`).
- **`method_14(IPlayer obj)`** (`ExUsecBrainClass.cs:226-234`): chamado por `method_12` e `method_13`. Remove `obj` de `HashSet_1` (`:228`); se `HashSet_1.Count == 0`, ativa o timer de 15 s (`Bool_4 = true; Float_9 = Time.time + 15f;` em `:231-232`).
- **`method_15(Player obj)`** (`ExUsecBrainClass.cs:236-252`): callback de `AIPlaceInfo.OnPlayerEnter`. Ignora IAs (`!obj.AIData.IsAI`, `:238`). A ordem real de execução é: zera `Bool_4 = false` (`:240`), adiciona o jogador em `HashSet_1.Add(obj)` (`:241`), **ativa a camada 17 via `method_1(17)`** (`:242`), instancia `CallEnemyTargetInfo trg = new CallEnemyTargetInfo(obj.Position, obj.AIData.EnvironmentId)` (`:243`) e chama `Owner.CalledData.TryCall(trg, Owner)` (`:244`), traça **um único** raio de debug `UnityEngine.Debug.DrawRay(obj.Position, Vector3.up * 100f, Color.yellow, 3f)` (`:245`), marca `Bool_5 = true` (`:246`) e, se `Owner.EnemiesController.EnemyInfos.TryGetValue(obj, out var value)` encontrar o inimigo (`:247`), força `value.SetVisible(value: true)` (`:249`). **Atenção:** como `AICoreStrategyAbstractClass.method_1` não verifica se a camada já está em `List_0`, múltiplas entradas em zonas sem esvaziar `HashSet_1` inserem a camada 17 repetidas vezes em `List_0`.
- **`method_16()`** (`ExUsecBrainClass.cs:254-262`): chamado todo frame por `ManualUpdate` (`:192`). Quando `Bool_4 && Float_9 < Time.time`, limpa `Bool_4 = false`, **desativa a camada 17 via `method_3(17)`** (`:259`, removendo-a de `List_0`) e seta `Bool_5 = false` (`:260`).
- **`method_17( DamageInfoStruct damageInfo, Player victim)`** (`ExUsecBrainClass.cs:264-294`): callback global de `BotEventHandler.OnBeingHit` (dispara a cada acerto em qualquer jogador na raid). Ignora se `victim.IsAI` ou se o atacante (`damageInfo.Player.iPlayer`) não for bot (`:266-277`). Se o bot atacante pertence ao mesmo `BotsGroup` ou é `exUsec`/`bossKnight`, registra `victim` como inimigo (`CheckAndAddEnemy`), atualiza sua posição no grupo com `EEnemyPartVisibleType.Sence` e agenda atraso de fala em `BotTalk.SetSilence` (`:282-292`).
- **`method_18(Vector3 pos, float dist, AISoundType type)`** (`ExUsecBrainClass.cs:296-302`): callback de `BotsGroup.OnEnemySounHearded`. Se `dist < 10f` (`Float_4`), chama `method_25(null, pos)` (`:300`) para verificar se o Rogue deve largar a arma estacionária.
- **`method_19()`** (`ExUsecBrainClass.cs:304-315`): chamado todo frame por `ManualUpdate` (`:193`). Se a camada 10 está ativa (`Bool_1`), há `GoalEnemy` a `< 50f` (`Float_3`) visível (`IsVisible`) e `Time.time - PersonalLastSeenTime > 3f`, chama `method_24(false)` (`:313`) para desativar a camada 10 de arma estacionária e combater a pé.
- **`method_20()`** (`ExUsecBrainClass.cs:317-331`): chamado todo frame por `ManualUpdate` (`:195`). Condição exata: `if (Bool_3 && Float_8 < Time.time)` (`:319`). Quando verdadeira, reagenda `Float_8 = Time.time + 7f` (`:321`) e avalia `Bool_2` (`:322`): se verdadeiro chama `method_22()` (lança-granadas AGS-30, `:324`), senão `method_21()` (metralhadora fixa, `:328`). Não existe checagem de `SuppressStationary.IsInProcess` neste método.
- **`method_21()`** (`ExUsecBrainClass.cs:333-346`): chamado por `method_20` para metralhadoras estacionárias. Se `AbstractSuppressStationary_0.CanStart()` e há `GoalEnemy` visto pela última vez entre `3f` e `7f` (`Float_2`) atrás (`:338-341`), instancia `Class233` com `enemy` e chama `AbstractSuppressStationary_0.SetPeriod(2f, @class.method_0)` (`:344`), alocando closure + delegate no heap.
- **`method_22()`** (`ExUsecBrainClass.cs:348-374`): chamado por `method_20` para lança-granadas AGS-30 (`Bool_2`). Se `AbstractSuppressStationary_0.CanStart()`, percorre `Owner.EnemiesController.EnemyInfos` (`:353`), filtra inimigos a `<= 250f` (`Float_5`, `:358`) vistos há `< 7f` (`:360`) dentro da `AtrZone` da arma (`Owner.WeaponManager.Stationary.CheckAmbitForSuppress`, `:367`), instancia `Class234` e chama `AbstractSuppressStationary_0.SetPeriod(10f, @class.method_0)` (`:370`).
- **`method_23()`** (`ExUsecBrainClass.cs:376-396`): chamado todo frame por `ManualUpdate` (`:194`). Só executa se `Bool_0` for `true` (`:378`). Se o cérebro está na decisão `warnPlayer` e `Bool_1` é `true`, zera `Float_7 = 0f` e `Bool_1 = false` (`:380-383`). Caso contrário, se `!Bool_1`, calcula o tempo desde `Float_7` (`:389`): se passou `> 60f` (`Float_0`) ou `> 45f` sem `HaveEnemy`, chama `method_24(true)` (`:393`) para reativar a camada 10.
- **`method_24(bool val)`** (`ExUsecBrainClass.cs:398-419`): chamado por `method_19` (`false`), `method_23` (`true`) e `method_25` (`false`). Se `val != Bool_1`, atualiza `Bool_1 = val` (`:402`). Quando `val == true`, ativa a camada 10 via `method_1(10)` (`:405`) e, se `StationaryWeaponLink_0 != null`, chama `SetTargetStationary(StationaryWeaponLink_0)` (`:408`); quando `val == false`, desativa a camada 10 via `method_3(10)` (`:413`), grava `Float_7 = Time.time` (`:415`) e chama `Owner.SuppressStationary.Stop()` (`:416`).
- **`method_25()`** (`ExUsecBrainClass.cs:421-432`): método sem parâmetros chamado internamente por `method_18` (`:300`) e `method_26` (`:436`). Se `Owner.Memory.GoalEnemy == null` (`:424`), chama `method_24(val: false)` (`:426`); senão, se `Owner.WeaponManager.Stationary != null && Owner.WeaponManager.Stationary.CheckeEnemyOutOfSector(goalEnemy)` (`:428`), também chama `method_24(val: false)` (`:430`) para soltar a arma fixa.
- **`method_26(DamageInfoStruct damageInfo, EBodyPart arg2, float arg3)`** (`ExUsecBrainClass.cs:434-437`): callback inscrito no construtor em `Owner.GetPlayer.BeingHitAction += method_26` (`:143`). Dispara `method_25()` (`:436`) quando o Rogue sofre dano para avaliar se o inimigo saiu do setor da arma fixa.
- **`Dispose()`** (`ExUsecBrainClass.cs:439-447`): chama `method_27()` (`:441`), remove `Singleton<BotEventHandler>.Instance.OnBeingHit -= method_17` (`:442`), `Owner.GetPlayer.BeingHitAction -= method_26` (`:443`), remove o listener de som do sensor auditivo via `hearingSensor.OnEnemySounHearded = (GDelegate7)Delegate.Remove(hearingSensor.OnEnemySounHearded, new GDelegate7(method_18))` (`:444-445`) e delega para `base.Dispose()` (`:446`).
- **`method_27()`** (`ExUsecBrainClass.cs:449-460`): chamado exclusivamente por `Dispose()` (`:441`). Remove `BotsGroup.OnEnemyRemove -= method_12` (`:451`), mas no loop de `CoversData.AIPlaceInfoHolder.Places` executa **`place.OnPlayerEnter += method_15`** (`:455`) e **`place.OnPlayerExit += method_13`** (`:456`) — um bug de copiar/colar de `method_11` que **duplica** as inscrições do Rogue morto nas zonas do mapa em vez de removê-las.

### Classes auxiliares aninhadas em `ExUsecBrainClass.cs`

- **`Class233`** (`ExUsecBrainClass.cs:12-20`): closure gerada pelo compilador em `method_21` (`:337`).
  - **`enemy`** (`ExUsecBrainClass.cs:14`, `EnemyInfo`): guarda o `Owner.Memory.GoalEnemy` capturado em `method_21` (`:337`).
  - **`method_0()`** (`ExUsecBrainClass.cs:16-19`, retorna `Vector3`): retorna `enemy.CurrPosition` (`:18`); passado como `Func<Vector3>` para `AbstractSuppressStationary_0.SetPeriod(2f, @class.method_0)` (`:344`).
- **`Class234`** (`ExUsecBrainClass.cs:23-31`): closure gerada pelo compilador em `method_22` (`:355`).
  - **`enemyInfo`** (`ExUsecBrainClass.cs:25`, `KeyValuePair<IPlayer, EnemyInfo>`): guarda o par jogador/inimigo selecionado no loop de `method_22` (`:355`).
  - **`method_0()`** (`ExUsecBrainClass.cs:27-30`, retorna `Vector3`): retorna `enemyInfo.Value.CurrPosition` (`:29`); passado como `Func<Vector3>` para `AbstractSuppressStationary_0.SetPeriod(10f, @class.method_0)` (`:370`).

---

## `GClass310` — ArenaFighterLayersStrategy — ShortName `ArenaFighter`

| Atributo | Detalhe (`GClass310.cs:1-93`, herda `BaseBrain` `:6`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.arenaFighter` (`StandartBotBrain.cs:126-127`). |
| **Construtor** | `GClass310(BotOwner owner)` (`GClass310.cs:38-65`): registra 10 camadas (`:40-59`, todas `activeOnStart: true`) e, se `Owner.Boss.IamBoss`, inscreve `Singleton<BotEventHandler>.Instance.OnKill += method_6` (`:60-64`). |
| **Camadas vs `00a`** | Confere com a tabela `00a` (10 camadas, nenhuma condicional; o `if (Owner.Boss.IamBoss)` na linha 60 condiciona apenas o evento `OnKill`, não uma camada). |
| **`EventsPriority()`** | `new GClass671(77, 75, 55, 76)` (`GClass310.cs:67-70`) → ativa 503 `Khorovod` (77), 501 `ForceAttack` (75), 502 `ForcePersuit` (55) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"ArenaFighter"` (`GClass310.cs:89-92`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose`. Se o bot líder (`IamBoss`) sofrer despawn sem morrer em combate, a inscrição em `BotEventHandler.OnKill` vaza. |
| **Para o Cortex** | Risco leve de vazamento de evento global (`BotEventHandler.OnKill`) quando o líder da patrulha `arenaFighter` não morre até o fim da raid. |

- **`method_6(IPlayer killer, IPlayer target)`** (`GClass310.cs:72-87`): callback de `BotEventHandler.OnKill`. Retorna imediatamente se `!Owner.Boss.IamBoss || target.Id != Owner.Id` (`:74-76`). Se o líder morreu, percorre `Singleton<GameWorld>.Instance.AllAlivePlayersList` (`:78`), adicionando todos os jogadores humanos (`!allAlivePlayers.AIData.IsAI`, `:80`) como inimigos via `Owner.BotsGroup.AddEnemy(allAlivePlayers, EBotEnemyCause.bossKillArena)` (`:82`), chama `Owner.BotsGroup.SetAggressiveToAllNewPlayers(state: true)` (`:85`) e remove o delegate em `Singleton<BotEventHandler>.Instance.OnKill -= method_6` (`:86`).

---

## `GClass311` — AssaultGroupLayersStrategy — ShortName `PMC`

| Atributo | Detalhe (`GClass311.cs:1-94`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.assaultGroup` (`StandartBotBrain.cs:87-89`, instanciado com `withPursuit: true`). |
| **Construtor** | `GClass311(BotOwner owner, bool withPursuit)` (`GClass311.cs:49-83`): registra 13 camadas (`:51-74`, todas `activeOnStart: true`, sendo a camada 13 condicional a `withPursuit`) e chama `owner.Loyalty.MarkAsCanBeFreeKilled()` (`:75`). |
| **Camadas vs `00a`** | Confere com `00a` (13 camadas). **Camada condicional:** camada `13` (`Class105`, prio 25) é registrada dentro de `if (withPursuit)` (`GClass311.cs:70-74`). Como `StandartBotBrain.cs:88` passa `true`, está sempre presente no jogo. |
| **`EventsPriority()`** | `new GClass671(77, 75, 55, 76, 47, 76)` (`GClass311.cs:85-88`) → ativa **todas as 6** camadas de evento: 503 `Khorovod` (77), 501 `ForceAttack` (75), 502 `ForcePersuit` (55), 504 `FollowPlayer` (76), 506 `HalloweenHide` (47, `activeOnStart: true`) e 507 `GoToGenerator` (76). |
| **`ShortName()`** | `"PMC"` (`GClass311.cs:90-93`) — colide em nome com `GClass349`, mas `GClass311` atende `assaultGroup` (Scav/Raider em grupo com `MarkAsCanBeFreeKilled()`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Relevante: único cérebro da família "PMC" onde `withPursuit` é `true` em `StandartBotBrain.Activate()`. |

---

## `GClass312` — BossBoarLayersStrategy — ShortName `BossBoar`

| Atributo | Detalhe (`GClass312.cs:1-46`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossBoar` (Kaban, `StandartBotBrain.cs:120-122`). |
| **Construtor** | `GClass312(BotOwner owner)` (`GClass312.cs:22-35`): registra 5 camadas (`:24-34`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (5 camadas: `GClass79`, `GClass51`, `GClass75`, `GClass125`, `GClass134`; nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 45, 76)` (`GClass312.cs:42-45`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (45) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"BossBoar"` (`GClass312.cs:37-40`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Ignorável como classe de estratégia (toda a lógica de metralhadora fixa e defesa da LexOs fica na camada `GClass51` e no boss lógico). |

---

## `GClass313` — BossBoarSniperLayersStrategy — ShortName `BoarSniper`

| Atributo | Detalhe (`GClass313.cs:1-44`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossBoarSniper` (`StandartBotBrain.cs:133-135`). |
| **Construtor** | `GClass313(BotOwner owner)` (`GClass313.cs:22-33`): registra 4 camadas (`:24-32`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (4 camadas: `GClass79`, `GClass54`, `GClass125`, `GClass133`; nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, -1, -1, 40)` (`GClass313.cs:35-38`) → ativa apenas 504 `FollowPlayer` (40). |
| **`ShortName()`** | `"BoarSniper"` (`GClass313.cs:40-43`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Ignorável como classe de estratégia (guarda sniper de telhado da LexOs, fixo na camada `GClass54`). |

---

## `GClass314` — BossBullyLayersStrategy — ShortName `BossBully`

| Atributo | Detalhe (`GClass314.cs:1-56`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossBully` (Reshala, `StandartBotBrain.cs:50-52`). |
| **Construtor** | `GClass314(BotOwner owner)` (`GClass314.cs:28-45`): registra 7 camadas (`:30-44`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (7 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 45, 76)` (`GClass314.cs:47-50`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (45) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"BossBully"` (`GClass314.cs:52-55`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Ignorável como estratégia; coordenação com os Zavodskoy ocorre no boss lógico do Reshala e na camada `GClass55`. |

---

## `GClass315` — BossKillaAgroLayersStrategy — ShortName `KillaAgro`

| Atributo | Detalhe (`GClass315.cs:1-101`, herda `BaseBrain` `:8`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossKillaAgro` (`StandartBotBrain.cs:198-200`). |
| **Construtor** | `GClass315(BotOwner owner)` (`GClass315.cs:40-68`): cria `Gclass25_0 = new GClass25(10f, method_6)` (`:43`), registra 6 camadas de combate/patrulha (`:44-55`), instancia `GClass135 gClass = new GClass135(owner, 0, tryFinGreenFirst: false);` (`:56`), lê `Vector3? controlPosition = Owner.BotsController.EventsController.BotsMinotaurLabirint.ControlPosition` (`:57-65`), aplica `gClass.SetCorePosition(Vector3_0);` (`:66`) e registra a 7ª camada com `method_0(3, gClass, activeOnStart: true);` (`:67`). |
| **Camadas vs `00a`** | **Divergência na tabela `00a`:** a tabela `00a` lista apenas 6 camadas (IDs 1, 2, 4, 5, 6, 7), **omitindo a camada ID `3` (`GClass135`, prioridade 0, `activeOnStart: true`)** instanciada em `GClass315.cs:56` (`GClass135 gClass = new GClass135(owner, 0, tryFinGreenFirst: false);`), configurada com `gClass.SetCorePosition(Vector3_0);` (`:66`) e registrada em `GClass315.cs:67` com `method_0(3, gClass, activeOnStart: true);`. |
| **`EventsPriority()`** | `new GClass671(77, -1, 45, 76)` (`GClass315.cs:92-95`) → ativa 503 `Khorovod` (77), 502 `ForcePersuit` (45) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"KillaAgro"` (`GClass315.cs:97-100`). |
| **`ManualUpdate` / `Dispose`** | Sobrescreve `ManualUpdate()` (`:70-74`). Não sobrescreve `Dispose`. |
| **Para o Cortex** | Relevante: possui mecânica específica do evento Labirinto que detecta jogador loteando (`IsInventoryOpen()`) a ≤ 2 m de `Vector3_0` a cada 10 s. |

- **`Gclass25_0`** (`GClass315.cs:35`, `GClass25`): temporizador de intervalo fixo configurado para **10 s** no construtor (`new GClass25(10f, method_6)`, `:43`). Lido todo frame em `ManualUpdate()` (`:72`).
- **`Vector3_0`** (`GClass315.cs:38`, `Vector3`, inicia `Vector3.zero`): posição de controle vigiada no Labirinto. Escrita no construtor (`:44-49`) com `Owner.BotsController.EventsController.BotsMinotaurLabirint.ControlPosition` (ou `Owner.Position` se nulo) e lida a cada 10 s em `method_6()` (`:81`).
- **`ManualUpdate()`** (`GClass315.cs:70-74`): roda **todo frame**; chama `Gclass25_0.Update()` (`:72`, que compara `Time.time` e dispara `method_6` a cada 10 s) e `base.ManualUpdate()` (`:73`). Custo por frame: 1 comparação de `float` nos frames normais; a cada 10 s executa `method_6()`.
- **`method_6()`** (`GClass315.cs:76-90`): callback invocado por `Gclass25_0.Update()` a cada 10 s. Percorre `Owner.EnemiesController.EnemyInfos.Values` (`:78`); se algum inimigo está a distância quadrada `< 4f` (≤ 2 m) de `Vector3_0` (`:81`) e seu `Player.HandsController` é um `Player.FirearmController` com **`IsInventoryOpen() == true`** (`:82-85`), chama `Owner.BotsGroup.ReportAboutEnemy(value.Person, EEnemyPartVisibleType.Visible, Owner)` (`:87`) e encerra o loop (`break`).

---

## `GClass316` — BossPartisanLayersStrategy — ShortName `BossPartisan`

| Atributo | Detalhe (`GClass316.cs:1-138`, herda `BaseBrain` `:7`, contém `Class231` `:11`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossPartisan` (`StandartBotBrain.cs:164-165`). |
| **Construtor** | `GClass316(BotOwner owner)` (`GClass316.cs:68-102`): registra 12 camadas (`:70-100`, todas `activeOnStart: true`; na camada 13 `GClass100` em `:93`, passa o predicado sempre-verdadeiro `Class231.class231_0.method_0`) e inscreve `Owner.Memory.OnGoalEnemyChanged += method_6` (`:101`). |
| **Camadas vs `00a`** | Confere com `00a` (12 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 45, -1)` (`GClass316.cs:129-132`) → ativa apenas 501 `ForceAttack` (75) e 502 `ForcePersuit` (45). |
| **`ShortName()`** | `"BossPartisan"` (`GClass316.cs:134-137`). |
| **`ManualUpdate` / `Dispose`** | Sobrescreve `ManualUpdate()` (`:104-107`, apenas chama `base.ManualUpdate()`) e `Dispose()` (`:123-127`, desinscreve `OnGoalEnemyChanged`). |
| **Para o Cortex** | Relevante: `method_6` faz cache de armadilhas (`MinesData.CacheAllInRadius`) num raio de 50 m em torno do `GoalEnemy` com cooldown de 180 s. |

- **`Float_0`** (`GClass316.cs:63`, `float`): timestamp da última atualização do cache de minas e posição central. Lido e escrito em `method_6` (`:112-113`) para impor cooldown de **180 s**.
- **`Gclass135_0`** (`GClass316.cs:66`, `GClass135`): camada de patrulha do Partisan (`PatrolFollower`, ID `Int_1 = 2`, prio 11), salva no construtor (`:100`) para que `method_6` (`:115`) desloque o centro de patrulha para a posição do `GoalEnemy`.
- **`ManualUpdate()`** (`GClass316.cs:104-107`): roda todo frame, mas **só chama `base.ManualUpdate()`** (`:106`, vazio). Custo zero.
- **`method_6(BotOwner obj)`** (`GClass316.cs:109-117`): callback de `Owner.Memory.OnGoalEnemyChanged` (`:101`). Se `Owner.Memory.GoalEnemy != null` e `Time.time - Float_0 > 180f` (ou `Float_0 <= 0f`), grava `Float_0 = Time.time`, chama `Owner.MinesData.CacheAllInRadius(Owner.Memory.GoalEnemy.CurrPosition, 50f)` (`:114`) e `Gclass135_0.SetCorePosition(Owner.Memory.GoalEnemy.CurrPosition)` (`:115`).
- **`method_7()`** (`GClass316.cs:119-121`): método de corpo vazio (`{ }`) e **0 chamadores no IL** (resquício de desenvolvimento).
- **`Dispose()`** (`GClass316.cs:123-127`): desinscreve o callback de troca de alvo (`Owner.Memory.OnGoalEnemyChanged -= method_6`, `:125`) antes de delegar a limpeza das camadas do Partisan para `base.Dispose()` (`:126`).
- **`Class231`** (`GClass316.cs:11-21`): classe auxiliar gerada pelo compilador para o lambda `(EnemyInfo info) => true` passado ao construtor de `GClass100` (`GClass316.cs:93`).
  - **`class231_0`** (`GClass316.cs:13`, ` static readonly Class231`): instância singleton da closure.
  - **`func_0`** (`GClass316.cs:15`, `static Func<EnemyInfo, bool>`): cache estático do delegate apontando para `method_0`.
  - **`method_0(EnemyInfo info)`** (`GClass316.cs:17-20`, retorna `bool`): retorna sempre `true` (`:19`); chamado pela camada `GClass100` (`PartisanMine`) ao filtrar inimigos elegíveis para armadilhas.

---

## `GClass317` — BossSanitarLayersStrategy — ShortName `BossSanitar`

| Atributo | Detalhe (`GClass317.cs:1-80`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossSanitar` (`StandartBotBrain.cs:84-85`). |
| **Construtor** | `GClass317(BotOwner owner)` (`GClass317.cs:48-69`): registra 7 camadas (`:50-68`, todas `activeOnStart: true`), salvando `Gclass147_0` e `Gclass149_0`. |
| **Camadas vs `00a`** | Confere com `00a` (7 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 55, 76)` (`GClass317.cs:43-46`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (55) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"BossSanitar"` (`GClass317.cs:76-79`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose`. |
| **Para o Cortex** | Relevante se o Cortex mantiver `BossLogicClass` do Sanitar, que chama `ForceRecalcShootPos()` na estratégia. |

- **`Gclass147_0`** (`GClass317.cs:38`, `GClass147`): ponteiro para a camada tática do Sanitar (`SanitarFight`, ID `Int_5 = 6`, prio 62), instanciada em `:58` e invocada em `ForceRecalcShootPos()` (`:73`).
- **`Gclass149_0`** (`GClass317.cs:41`, `GClass149`): camada de patrulha/acompanhamento do Sanitar (`SanitarFollow`, ID `Int_6 = 7`, prio 22), atribuída em `:67` e registrada em `:68` sem acessos posteriores.
- **`ForceRecalcShootPos()`** (`GClass317.cs:71-74`): chama `Gclass147_0.ForceRecalcShootPos()` (`:73`). Invocado por `BossLogicClass.method_4()` quando a lógica de boss do Sanitar recalcula posições de cobertura do grupo; custo O(1).

---

## `GClass318` — BossTagillaAgroLayersStrategy — ShortName `TagillaAgro`

| Atributo | Detalhe (`GClass318.cs:1-72`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossTagillaAgro` (`StandartBotBrain.cs:195-197`). |
| **Construtor** | `GClass318(BotOwner owner)` (`GClass318.cs:31-50`): chama `BotsMinotaurLabirint.Init(owner, Owner.BotsController)` (`:34`), inscreve `owner.GetPlayer.OnIPlayerDeadOrUnspawn += method_6` (`:35`) e registra 6 camadas (`:36-49`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (6 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(77, -1, 45, 76)` (`GClass318.cs:63-66`) → ativa 503 `Khorovod` (77), 502 `ForcePersuit` (45) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"TagillaAgro"` (`GClass318.cs:68-71`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate`. Sobrescreve `Dispose()` (`:57-61`) limpando `OnIPlayerDeadOrUnspawn`. |
| **Para o Cortex** | Relevante no Labirinto: avisa `BotsMinotaurLabirint.TagillaDeath(Owner)` ao morrer (`method_6`), o que aciona o spawn do `bossKillaAgro`. |

- **`method_6(IPlayer player)`** (`GClass318.cs:52-55`): callback registrado em `owner.GetPlayer.OnIPlayerDeadOrUnspawn` (`:35`), disparado exclusivamente quando o próprio Tagilla morre ou sofre despawn; notifica `Owner.BotsController.EventsController.BotsMinotaurLabirint.TagillaDeath(Owner)` (`:54`).
- **`Dispose()`** (`GClass318.cs:57-61`): desinscreve o evento de morte em `Owner.GetPlayer.OnIPlayerDeadOrUnspawn -= method_6` (`:59`) e chama `base.Dispose()` (`:60`).

---

## `GClass319` — BossTagillaLayersStrategy — ShortName `Tagilla`

| Atributo | Detalhe (`GClass319.cs:1-61`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossTagilla` (`StandartBotBrain.cs:191`) e `WildSpawnType.infectedTagilla` (`StandartBotBrain.cs:192-194`). |
| **Construtor** | `GClass319(BotOwner owner)` (`GClass319.cs:31-50`): registra 8 camadas (`:33-49`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (8 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, -1, 45, 76)` (`GClass319.cs:52-55`) → ativa 502 `ForcePersuit` (45) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"Tagilla"` (`GClass319.cs:57-60`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Ignorável como estratégia; compartilhado entre Tagilla normal e `infectedTagilla`. |

---

## `GClass320` — BossTestLayersStrategy — ShortName `BossTest`

| Atributo | Detalhe (`GClass320.cs:1-36`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossTest` (`StandartBotBrain.cs:47-49`). |
| **Construtor** | `GClass320(BotOwner owner)` (`GClass320.cs:16-25`): registra 3 camadas de teste (`GClass48` prio 180, `GClass164` prio 100, `GClass165` prio 80; todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (3 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 45, 76)` (`GClass320.cs:27-30`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (45) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"BossTest"` (`GClass320.cs:32-35`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Ignorável (papel de teste interno da BSG). |

---

## `GClass321` — BossZryachiyLayersStrategy — ShortName `BossZryachiy`

| Atributo | Detalhe (`GClass321.cs:1-56`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossZryachiy` (`StandartBotBrain.cs:114-116`). |
| **Construtor** | `GClass321(BotOwner owner)` (`GClass321.cs:28-45`): registra 7 camadas (`:30-44`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (7 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, -1, -1, -1)` (`GClass321.cs:52-55`) → não ativa nenhuma camada de evento (Zryachiy nunca abandona o farol por eventos globais). |
| **`ShortName()`** | `"BossZryachiy"` (`GClass321.cs:47-50`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Ignorável como estratégia; deve permanecer excluído de camadas de evento. |

---

## `GClass322` — CursedAssaultLayersStrategy — ShortName `CursAssault`

| Atributo | Detalhe (`GClass322.cs:1-83`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.cursedAssault` (`StandartBotBrain.cs:65-67`). |
| **Construtor** | `GClass322(BotOwner owner)` (`GClass322.cs:46-72`): registra 11 camadas (`:48-71`, todas `activeOnStart: true`) e, na linha 59, ativa `owner.PriorityAxeTarget.AllPursuit = true` (fazendo o bot perseguir implacavelmente jogadores "Tagged and Cursed"). |
| **Camadas vs `00a`** | Confere com `00a` (11 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, -1, -1, 76)` (`GClass322.cs:74-77`) → ativa apenas 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"CursAssault"` (`GClass322.cs:79-82`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Relevante: observar a flag `owner.PriorityAxeTarget.AllPursuit = true` (`GClass322.cs:59`) ao substituir o cérebro de `cursedAssault`. |

---

## `GClass324` — InfectedLayersStrategy — ShortName `None` (dinâmico)

| Atributo | Detalhe (`GClass324.cs:1-204`, herda `BaseBrain` `:11`, contém `Class232` `:14`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.infectedAssault`, `infectedPmc`, `infectedCivil` e `infectedLaborant` (`StandartBotBrain.cs:185-190`). |
| **Construtor** | `GClass324(BotOwner owner)` (`GClass324.cs:78-100`): calcula `EzombieMode_0 = GetZombieModeByDifficulty()` (`:81`), registra 6 camadas (`:82-95`), inscreve `HalloweenGameEvent.OnCallAction += method_7` (`:95`), obtém `nearestPursuitCenter` de `BotHalloweenWithZombies.GetNearestPursuitCenter(Owner)` (`:96`), executa teleporte inicial via `method_6(nearestPursuitCenter)` (`:97`), ajusta velocidade de movimento em `SetCharacterMovementSpeed` (`:98`) e marca `MarkAsCanBeFreeKilled()` (`:99`). |
| **Camadas vs `00a`** | Confere com `00a` (6 camadas). **Camada inativa no spawn:** camada `5` (`Class102` `MarksmanTarget`, prio 70, `GClass324.cs:88-89`) é registrada com **`activeOnStart: false`**, sendo ligada/desligada por `SetCanAttack(bool)`. |
| **`EventsPriority()`** | `new GClass671(-1, -1, -1, -1)` (`GClass324.cs:182-185`) → nenhuma camada de evento. |
| **`ShortName()`** | Dinâmico via `switch (Gclass98_0.CurrentZombieMode)` (`GClass324.cs:171-180`): retorna `"InfectedSlow"`, `"InfectedFast"`, `"InfectedShooting"` ou `"Zombie[?]"`. (A tabela `00a` exibia `None` porque o extrator regex buscava apenas `return "..."` literal.) |
| **`ManualUpdate` / `Dispose`** | Sobrescreve `ManualUpdate()` (`:102-114`) e `Dispose()` (`:199-203`). |
| **Para o Cortex** | Relevante: `ManualUpdate` consulta o slot `EquipmentSlot.Scabbard` a cada frame para zumbis não-atiradores. |

### Campos e propriedades de `GClass324`

- **`Gclass674_0`** (`GClass324.cs:65`, `GClass674`): controlador auxiliar de visão/chamado do zumbi instanciado no construtor (`:96`). Escrito em `:96` (0 leituras posteriores).
- **`Gclass98_0`** (`GClass324.cs:68`, `GClass98`): camada principal de combate dos infectados (`ZombieFight`, ID `Int_3 = 4`, prio 80), instanciada em `:86` e lida em `CurrentZombieMode` (`:76`), `.ctor` (`:87`, `:96`), `ManualUpdate` (`:105`), `method_7` (`:165`) e `ShortName` (`:173`).
- **`EzombieMode_0`** (`GClass324.cs:71`, `GClass98.EZombieMode`): modo inicial do zumbi derivado da `BotDifficulty`. Escrito em `:81` e passado a `new GClass98(...)` em `:86`.
- **`Class101_0`** (`GClass324.cs:74`, `Class101`): camada de perambulação do infectado (ID `Int_5 = 6`, prio 30), criada em `:90`, passada a `GClass674` (`:96`) e alimentada com coordenadas de chamado em `method_7` (`:166`).
- **`CurrentZombieMode`** (`GClass324.cs:76`, `GClass98.EZombieMode`): propriedade que retorna `Gclass98_0.CurrentZombieMode`. Lida por `GClass673.method_0()` (controlador de horda zumbi) ao agrupar infectados por tipo.

### Métodos de `GClass324` e classe `Class232`

- **`ManualUpdate()`** (`GClass324.cs:102-114`): roda **todo frame**. Chama `base.ManualUpdate()` (`:104`). Se `EzombieMode_0 != GClass98.EZombieMode.Shooting` (`:105`), compara o item em mãos `Owner.GetPlayer.HandsController.Item` com `Owner.GetPlayer.InventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.Scabbard).ContainedItem` (`:107-109`); se forem diferentes (`item != containedItem`), ordena `Owner.WeaponManager.Selector.ChangeToMelee()` (`:111`).
- **`method_6(Vector3 point)`** (`GClass324.cs:116-148`): chamado diretamente no construtor síncrono (`:97`) recebendo `nearestPursuitCenter` de `Owner.BotsController.EventsController.BotHalloweenWithZombies.GetNearestPursuitCenter(Owner)` (`:96`). Calcula o vetor radial normalizado `(Owner.Position - point).normalized` (`:118`). Obtém `minSpawnDistToPlayer` da configuração do evento de Halloween (`:120`) e define a distância quadrada mínima `sDistTooClose = minSpawnDistToPlayer * minSpawnDistToPlayer` (`:121`). Filtra jogadores vivos em `allPlayers = Singleton<GameWorld>.Instance.AllAlivePlayersList.Where((Player x) => !x.IsAI || Owner.EnemiesController.IsEnemy(x))` (`:122`). Itera em anéis de `minSpawnDistToPlayer` até `minSpawnDistToPlayer * 3f` com passo `20f` (`:123`), projetando `pos = point + normalized * num` (`:125`). Em cada passo, busca o ponto de cobertura mais próximo via `Owner.Covers.GetClosestPoint(pos, delegate)` (`:126-136`) validando se dista `>= sDistTooClose` de todos em `allPlayers` (`:130`) e `> sDistTooClose` do centro `point` (`:135`). Ao encontrar ponto válido (`customNavigationPoint != null`), encerra a busca (`:137-140`), desenha raios de debug (`:142`, `:145`) e teleporta o bot via `Owner.Mover.Teleport(customNavigationPoint.Position)` (`:146`).
- **`GetZombieModeByDifficulty()`** (`GClass324.cs:150-159`): converte `Owner.Profile.Info.Settings.BotDifficulty` em `EZombieMode.Slow` (`easy`), `Fast` (`normal`), `Shooting` (`hard`) ou `Slow` (demais). Chamado no construtor (`:81`) e por `GClass467.method_1(int)`.
- **`method_7(Vector3 position)`** (`GClass324.cs:161-169`): callback de `BotsController.EventsController.HalloweenGameEvent.OnCallAction` (`:99`). Se `(position - Owner.Position).sqrMagnitude <= 10000f` (≤ 100 m), repassa o ponto de chamado da horda para `Gclass98_0.SetPointToCheck(position)` (`:165`) e `Class101_0.AddPointToCheck(position)` (`:166`).
- **`SetCanAttack(bool canAttack)`** (`GClass324.cs:187-197`): chamado por `GClass673.method_0()`. Quando `canAttack` é `true`, **desativa** a camada 5 (`Class102`, ficar passivo/olhando) via `method_3(5)` (`:191`) para liberar a camada 4 (`GClass98` `ZombieFight`, prio 80); quando `false`, **ativa** a camada 5 via `method_1(5)` (`:195`), que por ter prioridade 70 ou bloquear ataque impede a agressão conforme o estado do evento.
- **`Dispose()`** (`GClass324.cs:199-203`): desinscreve o evento de horda em `Owner.GameEventsData.HalloweenGameEvent.OnCallAction -= method_7` (`:201`) e chama `base.Dispose()` (`:202`).
- **`Class232`** (`GClass324.cs:14-44`): closure gerada pelo compilador em `method_6()` para armazenar o contexto do predicado LINQ de jogadores e do delegado de busca de abrigo.
  - **`gclass324_0`** (`GClass324.cs:16`, `GClass324`): referência `this` ao cérebro do infectado, usada em `method_0` para consultar `gclass324_0.Owner.EnemiesController.IsEnemy(x)` (`:28`).
  - **`allPlayers`** (`GClass324.cs:18`, `IEnumerable<Player>`): coleção de jogadores vivos filtrada de `Singleton<GameWorld>.Instance.AllAlivePlayersList` onde `!x.IsAI || Owner.EnemiesController.IsEnemy(x)` (`:18`, `:122`).
  - **`sDistTooClose`** (`GClass324.cs:20`, `float`): distância mínima ao quadrado (`minSpawnDistToPlayer * minSpawnDistToPlayer`), lida de `BotHalloweenWithZombies.MinSpawnDistToPlayer` (`:20`, `:120-121`).
  - **`point`** (`GClass324.cs:22`, `Vector3`): coordenadas do centro de perseguição (`nearestPursuitCenter`) passadas como parâmetro a `method_6` (`:22`, `:96`, `:116`).
  - **`method_0(Player x)`** (`GClass324.cs:24-31`, retorna `bool`): predicado LINQ (`:122`); se o jogador for IA (`x.IsAI`), retorna `gclass324_0.Owner.EnemiesController.IsEnemy(x)` (`:28`), senão retorna sempre `true` para jogadores humanos (`:30`).
  - **`method_1(GroupPoint pointToCheck)`** (`GClass324.cs:33-43`, retorna `bool`): filtro de cobertura passado a `Owner.Covers.GetClosestPoint` (`:126-136`); verifica se `(item.Position - pointToCheck.Position).sqrMagnitude >= sDistTooClose` para todos em `allPlayers` (`:35-41`) e exige que a distância quadrada ao centro `point` seja `> sDistTooClose` (`:42`).

---

## `GClass325` — ObdolbosLayersStrategy — ShortName `Obdolbs`

| Atributo | Detalhe (`GClass325.cs:1-39`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.crazyAssaultEvent` (`StandartBotBrain.cs:136-138`). |
| **Construtor** | `GClass325(BotOwner owner)` (`GClass325.cs:19-28`): registra 3 camadas (`GClass79` prio 99, `GClass44` prio 66, `GClass125` prio 1; todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (3 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 55, 76)` (`GClass325.cs:30-33`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (55) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"Obdolbs"` (`GClass325.cs:35-38`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Ignorável como estratégia (Scav de evento com 3 camadas enxutas). |

---

## `GClass329` — FollowerBigPipeLayersStrategy — ShortName `BigPipe`

| Atributo | Detalhe (`GClass329.cs:1-61`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.followerBigPipe` (`StandartBotBrain.cs:108-110`). |
| **Construtor** | `GClass329(BotOwner owner)` (`GClass329.cs:31-50`): registra 8 camadas (`:33-49`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (8 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 45, 76)` (`GClass329.cs:52-55`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (45) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"BigPipe"` (`GClass329.cs:57-60`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). Curiosamente herda de `BaseBrain` em vez de `GClass326` (ao contrário do `BossKnightBrainClass`). |
| **Para o Cortex** | Ignorável como estratégia; a coordenação com Knight/Birdeye ocorre nas camadas `GClass81`/`GClass69` e no boss lógico `GClass440`. |

---

## `GClass330` — FollowerBirdEyeLayersStrategy — ShortName `BirdEye`

| Atributo | Detalhe (`GClass330.cs:1-71`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.followerBirdEye` (`StandartBotBrain.cs:111-113`). |
| **Construtor** | `GClass330(BotOwner owner)` (`GClass330.cs:34-55`): registra 9 camadas (`:36-54`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (9 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 45, 76)` (`GClass330.cs:57-60`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (45) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"BirdEye"` (`GClass330.cs:67-70`). |
| **`ManualUpdate` / `Dispose`** | Sobrescreve `ManualUpdate()` (`:62-65`, apenas chama `base.ManualUpdate()`). Não sobrescreve `Dispose`. |
| **Para o Cortex** | Ignorável como estratégia; sobrescrita de `ManualUpdate` é vazia. |

- **`ManualUpdate()`** (`GClass330.cs:62-65`): roda todo frame, mas **só chama `base.ManualUpdate()`** (`:64`, vazio em `AICoreStrategyAbstractClass`). Custo zero.

---

## `GClass331` — FollowerBoarLayersStrategy — ShortName `None` (`FlBoarCl` / `FlBoarSt`)

| Atributo | Detalhe (`GClass331.cs:1-79`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.followerBoar` (`StandartBotBrain.cs:123-125`, passa `closePatrol: false`), `WildSpawnType.followerBoarClose1` e `WildSpawnType.followerBoarClose2` (`StandartBotBrain.cs:126-129`, passa `closePatrol: true`). |
| **Construtor** | `GClass331(BotOwner owner, bool closePatrol)` (`GClass331.cs:37-68`): registra 7 camadas (`:39-67`, todas `activeOnStart: true`). O parâmetro `closePatrol` (`:55-65`) troca a classe da camada ID `2` (`Int_3 = 2`, prioridade 60) e o valor de `String_0`. |
| **Camadas vs `00a`** | **Camada mutuamente exclusiva (`if (closePatrol)` em `GClass331.cs:55-65`):** na tabela `00a`, o ID `2` aparece duas vezes como condicional (`GClass52` e `GClass53`). Em execução, apenas uma é registrada no ID `2`: se `closePatrol == true` (`followerBoarClose1`/`2`), registra `GClass52(owner, 60)` (`BoarClFight`, `:57-58`); se `closePatrol == false` (`followerBoar`), registra `GClass53(owner, 60)` (`BoarStFight`, `:63-64`). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 45, 76)` (`GClass331.cs:75-78`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (45) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | Retorna o campo `String_0` (`GClass331.cs:70-73`): `"FlBoarCl"` quando `closePatrol == true` ou `"FlBoarSt"` quando `closePatrol == false`. (Aparecia como `None` na tabela `00a` porque não é literal direto no `return`.) |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose`. |
| **Para o Cortex** | Relevante: distingue guarda-costas próximos do Kaban (`GClass52`) dos guardas externos da LexOs (`GClass53`) pelo booleano `closePatrol`. |

- **`String_0`** (`GClass331.cs:35`, `string`): armazena o nome curto da estratégia conforme o papel. Escrito no construtor (`"FlBoarCl"` em `:59` se `closePatrol`, ou `"FlBoarSt"` em `:62` caso contrário) e retornado por `ShortName()` (`:72`).

---

## `GClass332` — FollowerBullyLayersStrategy — ShortName `FollowerBully`

| Atributo | Detalhe (`GClass332.cs:1-71`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.followerBully` (Zavodskoy, guarda do Reshala, `StandartBotBrain.cs:53-55`). |
| **Construtor** | `GClass332(BotOwner owner)` (`GClass332.cs:37-60`): registra 10 camadas (`:39-59`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (10 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 55, 76)` (`GClass332.cs:62-65`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (55) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"FollowerBully"` (`GClass332.cs:67-70`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Ignorável como estratégia; comunicação com o Reshala fica nas camadas `GClass55`/`GClass57`. |

---

## `GClass333` — FollowerSanitarLayersStrategy — ShortName `FollowerSanitar`

| Atributo | Detalhe (`GClass333.cs:1-95`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.followerSanitar` (`StandartBotBrain.cs:81-82`). |
| **Construtor** | `GClass333(BotOwner owner)` (`GClass333.cs:48-73`): registra 8 camadas (`:50-72`, todas `activeOnStart: true`), salvando `Gclass148_0` e `Gclass149_0`. |
| **Camadas vs `00a`** | Confere com `00a` (8 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 55, 76)` (`GClass333.cs:75-78`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (55) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"FollowerSanitar"` (`GClass333.cs:91-94`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose`. |
| **Para o Cortex** | Relevante se o Cortex mantiver `BossLogicClass` (Sanitar) e `GClass440` (Goons), que acessam `Id`, `SetBossSanitar` e `ForceRecalcShootPos`. |

- **`Gclass148_0`** (`GClass333.cs:41`, `GClass148`): camada de combate do guarda-costas do Sanitar (ID `Int_5 = 6`, prio 62), armazenada em `:58` para receber chamadas de `ForceRecalcShootPos()` (`:82`) e `SetBossSanitar()` (`:87`).
- **`Gclass149_0`** (`GClass333.cs:44`, `GClass149`): camada de escolta do Sanitar (`SanitarFollow`, ID `Int_6 = 7`, prio 22), salva em `:69` e vinculada ao boss em `SetBossSanitar()` (`:88`).
- **`Id`** (`GClass333.cs:46`, `int`): propriedade que retorna `Owner.Id`. Lida por `BossLogicClass.method_4()`, `BossLogicClass.method_6(BotOwner)`, `BossLogicClass.SetFollowersPositions()` e `GClass440.method_5(int)` para indexar o seguidor nas tabelas de posições de cobertura do boss.
- **`ForceRecalcShootPos()`** (`GClass333.cs:80-83`): delega para `Gclass148_0.ForceRecalcShootPos()` (`:82`). Chamado por `BossLogicClass.method_4()`; custo O(1).
- **`SetBossSanitar(BossLogicClass Sanitar)`** (`GClass333.cs:85-89`): injeta a instância do boss lógico do Sanitar em `Gclass148_0.SetBoss(Sanitar)` (`:87`) e `Gclass149_0.SetBoss(Sanitar)` (`:88`). Chamado uma vez por `BossLogicClass.method_6(BotOwner)` quando o guarda se registra no boss.

---

## `GClass334` — FollowerTagillaLayersStrategy — ShortName `TagillaFollower`

| Atributo | Detalhe (`GClass334.cs:1-66`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.followerTagilla` (`StandartBotBrain.cs:96-98`). |
| **Construtor** | `GClass334(BotOwner owner)` (`GClass334.cs:34-55`): registra 9 camadas (`:36-54`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (9 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 67, 45, 74)` (`GClass334.cs:57-60`) → ativa 501 `ForceAttack` (67), 502 `ForcePersuit` (45) e 504 `FollowPlayer` (74). |
| **`ShortName()`** | `"TagillaFollower"` (`GClass334.cs:62-65`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Ignorável como estratégia. |

---

## `GClass335` — FollowerZryachiyLayersStrategy — ShortName `Fl_Zraychiy`

| Atributo | Detalhe (`GClass335.cs:1-56`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.followerZryachiy` (`StandartBotBrain.cs:117-119`). |
| **Construtor** | `GClass335(BotOwner owner)` (`GClass335.cs:28-45`): registra 7 camadas (`:30-44`, todas `activeOnStart: true` — idênticas às do `GClass321` `bossZryachiy`). |
| **Camadas vs `00a`** | Confere com `00a` (7 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, -1, -1, -1)` (`GClass335.cs:52-55`) → nenhuma camada de evento. |
| **`ShortName()`** | `"Fl_Zraychiy"` (`GClass335.cs:47-50`, grafia original com typo da BSG). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Ignorável como estratégia; compartilha exatamente a mesma árvore de camadas do Zryachiy (`GClass321`). |

---

## `GClass336` — GifterLayersStrategy — ShortName `Gifter`

| Atributo | Detalhe (`GClass336.cs:1-117`, herda `BaseBrain` `:8`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.gifter` (Papai Noel / Ded Moroz, `StandartBotBrain.cs:142-144`). |
| **Construtor** | `GClass336(BotOwner owner)` (`GClass336.cs:46-73`): registra 10 camadas (`:48-67`, todas `activeOnStart: true`) e inscreve `Owner.ItemTaker.OnItemTaken += method_6` (`:71`) e `Singleton<BotEventHandler>.Instance.OnKill += method_7` (`:72`). |
| **Camadas vs `00a`** | Confere com `00a` (10 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, -1, -1, -1)` (`GClass336.cs:75-78`) → nenhuma camada de evento. |
| **`ShortName()`** | `"Gifter"` (`GClass336.cs:106-109`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate`. Sobrescreve `Dispose()` (`:111-116`) desinscrevendo `OnItemTaken` e `OnKill`. |
| **Para o Cortex** | Relevante: preserva a mecânica de entrega de presentes (`method_6`) e hostilização global ao matar o Papai Noel (`method_7`). |

- **`method_6(Item item, IPlayer player)`** (`GClass336.cs:80-86`): callback de `Owner.ItemTaker.OnItemTaken` (`:71`). Quando qualquer jogador humano (`!player.IsAI`) pega um item, chama `Owner.GiftData.AllowToDropAdditionalGift(item)` (`:84`) para liberar um presente extra.
- **`method_7(IPlayer killer, IPlayer target)`** (`GClass336.cs:88-104`): callback global de `BotEventHandler.OnKill` (`:72`). Se `target.ProfileId == Owner.ProfileId` (o próprio Gifter foi morto), marca `killer.Loyalty.SetAttackByLoyalityScav()` (`:92`) e percorre todos os grupos de bots em `BotsController.Bots.BotOwners` adicionando `killer` como inimigo com causa `EBotEnemyCause.gifterKill` (`:93-102`).
- **`Dispose()`** (`GClass336.cs:111-116`): executa `base.Dispose()` (`:113`), remove `Owner.ItemTaker.OnItemTaken -= method_6` (`:114`) e `Singleton<BotEventHandler>.Instance.OnKill -= method_7` (`:115`).

---

## `GClass338` — BossGluharLayersStrategy — ShortName `BossGluhar`

| Atributo | Detalhe (`GClass338.cs:1-59`, herda `GClass337` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossGluhar` (`StandartBotBrain.cs:68-70`). |
| **Construtor** | `GClass338(BotOwner owner)` (`GClass338.cs:31-48`): registra 7 camadas (`:33-47`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (7 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 45, 76)` (`GClass338.cs:50-53`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (45) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"BossGluhar"` (`GClass338.cs:55-58`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra na subclasse; herda `GClass337`). |
| **Para o Cortex** | Ignorável como estratégia; coordenação dos guardas ocorre em `GClass435` (boss lógico do Gluhar) e nas estratégias filhas `GClass339`–`GClass341`. |

---

## `GClass339` — FollowerGluharAssaultLayersStrategy — ShortName `FollowerGluharAssault`

| Atributo | Detalhe (`GClass339.cs:1-120`, herda `GClass337` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.followerGluharAssault` (`StandartBotBrain.cs:71-73`). |
| **Construtor** | `GClass339(BotOwner owner)` (`GClass339.cs:52-80`): instancia e guarda `Gclass67_0`, `Gclass90_0` e `Gclass64_0` (`:54-56`), chama `method_6()` (`:57`) para vincular-se ao Gluhar e registra 10 camadas (`:58-79`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (10 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 53, 76)` (`GClass339.cs:82-85`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (53) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"FollowerGluharAssault"` (`GClass339.cs:87-90`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (`method_7` desinscreve `OnBossFinded` assim que o boss é encontrado, mas se o bot morrer antes de achar o boss a inscrição em `Owner.BotFollower.OnBossFinded` morre junto com o `BotOwner`). |
| **Para o Cortex** | Relevante se o Cortex preservar `GClass435` (boss lógico do Gluhar), que injeta referências nas camadas `GClass67`, `GClass90` e `GClass64` via `SetBoss`. |

- **`Gclass67_0`** (`GClass339.cs:44`, `GClass67`): instância da camada `FlGluhar` (ID `Int_3 = 4`, prio 64) criada em `:54` para que `SetBoss` (`:95`) vincule a ela o controlador `GClass435` do Gluhar.
- **`Gclass90_0`** (`GClass339.cs:47`, `GClass90`): instância da camada de combate agressivo `GluharKilla` (ID `Int_6 = 7`, prio 66), criada em `:55` e alimentada com a referência do Gluhar em `SetBoss` (`:96`).
- **`Gclass64_0`** (`GClass339.cs:50`, `GClass64`): instância da camada de patrulha `FollowerGluharPatrol` (ID `Int_1 = 2`, prio 29), criada em `:56` e conectada ao Gluhar em `SetBoss` (`:97`).
- **`SetBoss(GClass435 gluhar)`** (`GClass339.cs:92-98`): sobrescrita de `GClass337.SetBoss`. Chama `base.SetBoss(gluhar)` (`:94`) e injeta `gluhar` em `Gclass67_0.SetBoss(gluhar)` (`:95`), `Gclass90_0.SetBoss(gluhar)` (`:96`) e `Gclass64_0.SetBoss(gluhar)` (`:97`). Chamado por `method_6` ou `GClass337.SubFindBoss`.
- **`method_6()`** (`GClass339.cs:100-113`): chamado uma vez no construtor (`:57`). Se `Owner.BotFollower.BossToFollow != null`, chama `SubFindBoss(Owner.BotFollower.BossToFollow)` imediatamente (`:104`); caso contrário, inscreve `Owner.BotFollower.OnBossFinded += method_7` (`:108`). Se `Owner.Boss.IamBoss` e `Owner.Boss.BossLogic is GClass435 gluhar`, chama `SetBoss(gluhar)` (`:110-112`).
- **`method_7(IBossToFollow bossToFollow)`** (`GClass339.cs:115-119`): callback de `BotFollower.OnBossFinded`. Chama `SubFindBoss(bossToFollow)` (`:117`) e remove `Owner.BotFollower.OnBossFinded -= method_7` (`:118`).

---

## `GClass340` — FollowerGluharProtectLayersStrategy — ShortName `FollowerGluharProtect`

| Atributo | Detalhe (`GClass340.cs:1-103`, herda `GClass337` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.followerGluharSecurity` (`StandartBotBrain.cs:77-79`). |
| **Construtor** | `GClass340(BotOwner owner)` (`GClass340.cs:40-66`): chama `method_6()` (`:42`) e registra 9 camadas (`:43-65`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (9 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 55, 76)` (`GClass340.cs:68-71`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (55) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"FollowerGluharProtect"` (`GClass340.cs:73-76`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose`. |
| **Para o Cortex** | Ignorável como estratégia; `SetBoss` apenas preenche `Gclass435_0` na classe-mãe `GClass337`. |

- **`SetBoss(GClass435 gluhar)`** (`GClass340.cs:78-81`): sobrescrita de `GClass337.SetBoss` que apenas repassa para `base.SetBoss(gluhar)` (`:80`).
- **`method_6()`** (`GClass340.cs:83-96`): chamado uma vez no construtor (`:42`). Se já tem `BossToFollow`, chama `SubFindBoss` (`:87`); senão inscreve `Owner.BotFollower.OnBossFinded += method_7` (`:91`). Se o próprio bot for o boss `GClass435`, chama `SetBoss` (`:93-95`).
- **`method_7(IBossToFollow bossToFollow)`** (`GClass340.cs:98-102`): callback de `OnBossFinded`; chama `SubFindBoss(bossToFollow)` (`:100`) e desinscreve `OnBossFinded -= method_7` (`:101`).

---

## `GClass341` — FollowerGluharScoutLayersStrategy — ShortName `FollowerGluharScout`

| Atributo | Detalhe (`GClass341.cs:1-202`, herda `GClass337` `:7`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.followerGluharScout` (`StandartBotBrain.cs:74-75`). |
| **Construtor** | `GClass341(BotOwner owner)` (`GClass341.cs:54-76`): chama `method_6()` (`:56`), instancia `Gclass68_0 = new GClass68(owner, 60)` (`:62`) e registra 6 camadas (`:58-75`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (6 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 55, 76)` (`GClass341.cs:78-81`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (55) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"FollowerGluharScout"` (`GClass341.cs:92-95`). |
| **`ManualUpdate` / `Dispose`** | Sobrescreve `ManualUpdate()` (`:83-90`, **não chama `base.ManualUpdate()`**). **Não sobrescreve `Dispose()`** — vaza a inscrição `gClass.OnScoutWannaAttack += method_8` (`:119`) no boss lógico do Gluhar quando o Scout morre antes do Gluhar. |
| **Para o Cortex** | Relevante: implementa no próprio cérebro a máquina de estados de batedor (`ManualUpdate` → `method_11` a cada 2 s) que alterna dinamicamente a prioridade da camada `GClass68` entre 60 e 71 (`SetPriority`), além de vazar `OnScoutWannaAttack += method_8` em `GClass435`. |

- **`Gclass68_0`** (`GClass341.cs:37`, `GClass68`): referência à camada `FlGlScout` (ID `Int_3 = 4`, prioridade inicial 60). Escrita no construtor (`:62`) e lida em `:73`, `method_10` (`:142`, onde sobe prioridade para 71) e `method_11` (`:156`, `:198`, onde volta prioridade para 60).
- **`Float_0`** (`GClass341.cs:40`, `float`, inicia `900f`): distância quadrada máxima (`30 m × 30 m`) entre o Scout e o seguidor assaltante (ou boss) para autorizar o avanço conjunto. Lido em `method_11` (`:165`, `:186`, `:193`).
- **`Bool_0`** (`GClass341.cs:43`, `bool`): **campo write-only (sem leituras no IL)**. Escrito como `true` em `method_10` (`:141`), mas nunca lido em lugar algum.
- **`Bool_1`** (`GClass341.cs:46`, `bool`): flag de ataque coordenado ativo (quando `true`, a camada `GClass68` está com prioridade 71). Escrita em `method_10` (`true`, `:143`) e `method_11` (`false`, `:155`, `:197`); lida em `method_11` (`:149`) para ramificar entre manter o ataque ou iniciá-lo.
- **`Float_1`** (`GClass341.cs:49`, `float`): timestamp de término da janela mínima de 3 s de ataque (`Time.time + 3f`). Escrito em `method_10` (`:144`) e lido em `method_11` (`:153`).
- **`Float_2`** (`GClass341.cs:52`, `float`): próximo instante (`Time.time + 2f`) para executar `method_11()`. Lido e atualizado todo frame em `ManualUpdate()` (`:85-87`).
- **`ManualUpdate()`** (`GClass341.cs:83-90`): roda **todo frame** (nota: **não chama `base.ManualUpdate()`**). Quando `Float_2 < Time.time`, agenda `Float_2 = Time.time + 2f` (`:87`) e chama `method_11()` (`:88`). Custo por frame: 1 comparação de `float` na maioria dos frames; a cada 2 s percorre `Followers` do Gluhar em `method_11`.
- **`method_6()`** (`GClass341.cs:97-110`): chamado uma vez no construtor (`:56`). Se `Owner.BotFollower.HaveBoss`, chama `method_7(Owner.BotFollower.BossToFollow)` (`:101`); senão inscreve `Owner.BotFollower.OnBossFinded += method_9` (`:105`). Se `Owner.Boss.IamBoss`, chama `method_7(Owner.Boss)` (`:107-109`).
- **`method_7(IBossToFollow bossToFollow)`** (`GClass341.cs:112-123`): chamado por `method_6` ou `method_9`. Se `bossToFollow.IsAI`, obtém `bossToFollow.Player().AIData.BotOwner.Boss.BossLogic as GClass435`, inscreve **`gClass.OnScoutWannaAttack += method_8`** (`:119`, **sem desinscrição em `Dispose`**) e chama `SetBoss(gClass)` (`:120`).
- **`method_8(BotOwner obj)`** (`GClass341.cs:125-131`): callback de `GClass435.OnScoutWannaAttack`. Quando outro Scout do Gluhar avisa que quer atacar (`obj.Id != Owner.Id`), chama `method_10()` (`:129`) para elevar a prioridade de `Gclass68_0` deste Scout também.
- **`method_9(IBossToFollow bossToFollow)`** (`GClass341.cs:133-137`): callback de `BotFollower.OnBossFinded`; chama `method_7(bossToFollow)` (`:135`) e remove `OnBossFinded -= method_9` (`:136`).
- **`method_10()`** (`GClass341.cs:139-145`): chamado por `method_8` (`:129`). Atribui `Bool_0 = true` (`:141`), `Bool_1 = false` (`:142`), define `Owner.Tactic.SetTactic(BotsGroup.BotCurrentTactic.Protect)` (`:143`) e ordena `Gclass68_0.ShallAttack(Bool_1)` (`:144`).
- **`method_11()`** (`GClass341.cs:147-201`): chamado a cada 2 s por `ManualUpdate()` (`:88`). Se `Gclass435_0 == null` retorna (`:149-151`). Quando `Bool_1 == true`, se `Float_1 < Time.time` e `goalEnemy != null`, atualiza `Bool_1 = goalEnemy.Distance > Owner.Settings.FileSettings.Boss.GLUHAR_FOLLOWER_SCOUT_DIST_END_ATTACK` (`:160-161`), senão desmarca `Bool_1 = false` (`:165`) e reagenda `Float_1 = Time.time + 3f` (`:167`). Quando `Bool_1 == false`, se `Float_1 < Time.time` e há `goalEnemy`, valida aproximação visível (`:176`); caso contrário, se algum seguidor assaltante ou o próprio boss Gluhar estiver a distância quadrada `< Float_0` (`900f`, 30 m, `:195`), seta `Bool_1 = true` (`:197`) e notifica o líder do esquadrão via `Gclass435_0.OneScoutDoAttack(Owner)` (`:198`).

---

## `GClass342` — KillaLayersStrategy — ShortName `Killa`

| Atributo | Detalhe (`GClass342.cs:1-49`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossKilla` (`StandartBotBrain.cs:56-58`). |
| **Construtor** | `GClass342(BotOwner owner)` (`GClass342.cs:25-38`): registra 5 camadas (`:27-37`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (5 camadas: `GClass79`, `GClass89`, `GClass168`, `GClass125`, `GClass133`; nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(77, -1, 55, 76, -1, 76)` (`GClass342.cs:40-43`) → ativa 503 `Khorovod` (77), 502 `ForcePersuit` (55), 504 `FollowPlayer` (76) e 507 `GoToGenerator` (76). |
| **`ShortName()`** | `"Killa"` (`GClass342.cs:45-48`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Ignorável como estratégia; todo o comportamento agressivo do Killa reside na camada `GClass89` (`KillaLogic`). |

---

## `GClass343` — BossKolontayLayersStrategy — ShortName `BossKolontay`

| Atributo | Detalhe (`GClass343.cs:1-134`, herda `BaseBrain` `:6`, contém `Class235` `:9`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossKolontay` (`StandartBotBrain.cs:152-153`). |
| **Construtor** | `GClass343(BotOwner owner)` (`GClass343.cs:52-72`): inscreve `Owner.Memory.OnGoalEnemyChanged += method_8` (`:55`), `Owner.WeaponManager.Melee.OnTryHit += method_6` (`:56`), registra 7 camadas (`:57-70`, todas `activeOnStart: true`) e inscreve `Owner.GetPlayer.BeingHitAction += method_9` (`:71`). |
| **Camadas vs `00a`** | Confere com `00a` (7 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 45, 76)` (`GClass343.cs:107-110`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (45) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"BossKolontay"` (`GClass343.cs:130-133`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate`. Sobrescreve `Dispose()` (`:122-128`) removendo `OnGoalEnemyChanged`, `OnTryHit` e `BeingHitAction`. |
| **Para o Cortex** | Relevante: `method_7` faz a escolta gritar frases tóxicas após golpes de cassetete; `method_9` atualiza temporizador de tiro distante nas camadas 7 e 3. |

- **`Gclass111_0`** (`GClass343.cs:47`, `GClass111`): camada principal de combate corpo a corpo e tiro do Kolontay (`KolontayFight`, ID `Int_0 = 1`, prio 75), instanciada em `:63` e atualizada em `method_9` (`:117`).
- **`Gclass110_0`** (`GClass343.cs:50`, `GClass110`): camada tática do Kolontay (`Kln_NIMH`, ID `Int_6 = 7`, prio 65), instanciada em `:65` e atualizada em `method_9` (`:118`).
- **`method_6(BotOwner obj)`** (`GClass343.cs:74-77`): callback de `Owner.WeaponManager.Melee.OnTryHit` (`:56`). Repassa o disparo para `method_7()` (`:76`).
- **`method_7()`** (`GClass343.cs:79-96`): itera pelos membros de `Owner.BotsGroup` (`:81-95`); para cada seguidor (exceto o próprio Kolontay) com 70% de chance (`GClass856.IsTrue100(70f)`, `:83`), registra tarefa atrasada de 0 a 2 s para gritar `EPhraseTrigger.Toxic` com `sayImmediately: true` (`:90-93`).
- **`method_8(BotOwner obj)`** (`GClass343.cs:98-105`): callback de `Owner.Memory.OnGoalEnemyChanged` (`:55`). Se `GoalEnemy != null && !GoalEnemy.IsVisible`, silencia o bot por 30 s via `Owner.BotTalk.SetSilence(30f)` (`:103`).
- **`method_9(DamageInfoStruct damageInfo, EBodyPart bodyPart, float damageReducedByArmor)`** (`GClass343.cs:112-120`): callback de `Owner.GetPlayer.BeingHitAction` (`:71`). Se o tiro partiu do `GoalEnemy` e este está a mais de 5 metros (`goalEnemy.Distance > 5f`, `:115`), chama `Gclass111_0.UpdateLastFarShotTime()` (`:117`) e `Gclass110_0.UpdateLastFarShotTime()` (`:118`).
- **`Dispose()`** (`GClass343.cs:122-128`): remove `Owner.Memory.OnGoalEnemyChanged -= method_8` (`:124`), `Owner.WeaponManager.Melee.OnTryHit -= method_6` (`:125`), `Owner.GetPlayer.BeingHitAction -= method_9` (`:126`) e chama `base.Dispose()` (`:127`).
- **`Class235`** (`GClass343.cs:9-17`): closure gerada pelo compilador no loop de `method_7` (`:90`) contendo a referência `mem` ao seguidor (`BotOwner`, `:11`) para invocar `mem.BotTalk.Say(EPhraseTrigger.Toxic, sayImmediately: true)` em `method_0` (`:13-16`).

---

## `GClass344` — FollowerKolontayAssaultLayersStrategy — ShortName `FlKlnAslt`

| Atributo | Detalhe (`GClass344.cs:1-122`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.followerKolontayAssault` (`StandartBotBrain.cs:155-156`). |
| **Construtor** | `GClass344(BotOwner owner)` (`GClass344.cs:58-87`): registra 10 camadas (`:60-84`, todas `activeOnStart: true`), chama `SetProtect(true)` (`:85`) e inscreve **`Owner.Memory.OnGoalEnemyChanged += method_6`** (`:86`, **sem `Dispose`**, embora o evento pertença ao `Memory` do próprio bot). |
| **Camadas vs `00a`** | Confere com `00a` (10 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 67, 45, 74)` (`GClass344.cs:94-97`) → ativa 501 `ForceAttack` (67), 502 `ForcePersuit` (45) e 504 `FollowPlayer` (74). |
| **`ShortName()`** | `"FlKlnAslt"` (`GClass344.cs:89-92`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (diferente do irmão `GClass345`, esqueceu de sobrescrever `Dispose` para remover `OnGoalEnemyChanged`). |
| **Para o Cortex** | Relevante se o Cortex mantiver `GClass441` (boss lógico do Kolontay), que alterna o modo protetor via `SetProtect(bool)`. |

- **`Float_0`** (`GClass344.cs:47`, `float`): **campo morto (0 leituras e 0 escritas no IL)**.
- **`Gclass115_0`** (`GClass344.cs:50`, `GClass115`): instância da camada de proteção do Kolontay (`ProtectKolontay`, ID `Int_1 = 2`, prioridade 65), criada em `:64` e atualizada por `SetProtect` (`:119`).
- **`Gclass113_0`** (`GClass344.cs:53`, `GClass113`): instância da camada de investida do assaltante (`KlnAslt`, ID `Int_0 = 1`, prioridade 60), criada em `:62` e atualizada por `SetProtect` (`:120`).
- **`Gclass453_0`** (`GClass344.cs:56`, `GClass453`): subcontrolador de proteção criado no construtor (`new GClass453(owner)`, `:60`). Passado para `GClass115` (`:64`) e `GClass113` (`:62`).
- **`method_6(BotOwner obj)`** (`GClass344.cs:99-106`): callback de `Owner.Memory.OnGoalEnemyChanged` (`:86`). Quando `GoalEnemy != null`, silencia falas normais por 30 s (`Owner.BotTalk.SetSilence(30f)`, `:103`) e emite `EPhraseTrigger.OnFirstContact` (`:104`).
- **`method_7()`** (`GClass344.cs:108-115`): método órfão (**0 chamadores no IL**) que faria `SetSilence(30f)` e `Say(EPhraseTrigger.OnBeingHurt)` se não estivesse de faca.
- **`SetProtect(bool protectBoss)`** (`GClass344.cs:117-121`): repassa `protectBoss` para `Gclass115_0.SetProtect(protectBoss)` (`:119`) e `Gclass113_0.SetProtect(protectBoss)` (`:120`). Chamado no construtor (`:85`) e por `GClass441.MyAssaultCheckProtect(bool)` no boss lógico do Kolontay.

---

## `GClass345` — FollowerKolontaySecurityLayersStrategy — ShortName `KolonSec`

| Atributo | Detalhe (`GClass345.cs:1-95`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.followerKolontaySecurity` (`StandartBotBrain.cs:158-159`). |
| **Construtor** | `GClass345(BotOwner owner)` (`GClass345.cs:43-69`): registra 10 camadas (`:45-67`, todas `activeOnStart: true`) e inscreve `Owner.Memory.OnGoalEnemyChanged += method_6` (`:68`). |
| **Camadas vs `00a`** | Confere com `00a` (10 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 67, 48, 74)` (`GClass345.cs:85-88`) → ativa 501 `ForceAttack` (67), 502 `ForcePersuit` (48) e 504 `FollowPlayer` (74). |
| **`ShortName()`** | `"KolonSec"` (`GClass345.cs:80-83`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate`. Sobrescreve `Dispose()` (`:90-94`) removendo `OnGoalEnemyChanged -= method_6`. |
| **Para o Cortex** | Ignorável como estratégia; apenas silencia `BotTalk` por 30 s ao adquirir `GoalEnemy`. |

- **`method_6(BotOwner obj)`** (`GClass345.cs:71-78`): callback de `Owner.Memory.OnGoalEnemyChanged` (`:68`). Quando `Owner.Memory.GoalEnemy != null`, chama `Owner.BotTalk.SetSilence(30f)` (`:75`) e `Owner.BotTalk.Say(EPhraseTrigger.OnFirstContact, true)` (`:76`).
- **`Dispose()`** (`GClass345.cs:90-94`): desinscreve a reação a novo alvo em `Owner.Memory.OnGoalEnemyChanged -= method_6` (`:92`) e chama `base.Dispose()` (`:93`).

---

## `GClass346` — MarksmanLayersStrategy — ShortName `Marksman`

| Atributo | Detalhe (`GClass346.cs:1-46`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.marksman` (Scav Sniper, `StandartBotBrain.cs:44-46`). |
| **Construtor** | `GClass346(BotOwner owner)` (`GClass346.cs:22-35`): registra 5 camadas (`:24-34`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (5 camadas: `GClass79`, `GClass59`, `Class102`, `GClass125`, `GClass133`; nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, -1, -1, 40, 26)` (`GClass346.cs:37-40`) → ativa 504 `FollowPlayer` (40) e 506 `HalloweenHide` (26, `activeOnStart: true`). |
| **`ShortName()`** | `"Marksman"` (`GClass346.cs:42-45`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Ignorável como estratégia; Scav Sniper tem árvore enxuta de 5 camadas. |

---

## `GClass347` — PeaceZryachiyLayersStrategy — ShortName `PeaceZryachiy`

| Atributo | Detalhe (`GClass347.cs:1-76`, herda `BaseBrain` `:7`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.peacefullZryachiyEvent` (`StandartBotBrain.cs:139-140`). |
| **Construtor** | `GClass347(BotOwner owner)` (`GClass347.cs:27-41`): registra 3 camadas (`:29-34`, todas `activeOnStart: true`), chama `owner.Loyalty.MarkAsCanBeFreeKilled()` (`:35`) e inscreve `Singleton<BotEventHandler>.Instance.OnKill += method_6` (`:40`). |
| **Camadas vs `00a`** | Confere com `00a` (3 camadas: `GClass79`, `GClass132`, `GClass133`; nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, -1, -1, -1)` (`GClass347.cs:66-69`) → nenhuma camada de evento. |
| **`ShortName()`** | `"PeaceZryachiy"` (`GClass347.cs:43-46`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate`. Sobrescreve `Dispose()` (`:71-75`) removendo `OnKill -= method_6`. |
| **Para o Cortex** | Relevante apenas no evento ritual do Zryachiy: matar o Zryachiy pacífico hostiliza todos os grupos de bots contra o assassino (`method_6`). |

- **`method_6(IPlayer killer, IPlayer target)`** (`GClass347.cs:48-64`): callback global de `BotEventHandler.OnKill` (`:40`). Quando `target.ProfileId == Owner.ProfileId` (o próprio `peacefullZryachiyEvent` foi morto), chama `killer.Loyalty.SetAttackByLoyalityScav()` (`:52`) e percorre todos os `BotOwners` de `BotsController` adicionando `killer` como inimigo nos respectivos `BotsGroup` com causa `EBotEnemyCause.zryachiyLogic` (`:53-62`).
- **`Dispose()`** (`GClass347.cs:71-75`): desvincula o handler de morte em `Singleton<BotEventHandler>.Instance.OnKill -= method_6` (`:73`) e repassa a liberação das camadas para `base.Dispose()` (`:74`).

---

## `GClass348` — PmcBearLayersStrategy — ShortName `PmcBear`

| Atributo | Detalhe (`GClass348.cs:1-120`, herda `BaseBrain` `:6`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.pmcBEAR` (`StandartBotBrain.cs:157-159`, instanciado com `withPursuit: false`). |
| **Construtor** | `GClass348(BotOwner owner, bool withPursuit)` (`GClass348.cs:47-84`): registra 12 camadas fixas + 1 camada condicional (`:49-68`), marca `owner.Loyalty.MarkAsCanBeFreeKilled()` (`:69`), se `Owner.Boss.IamBoss` inscreve `BotEventHandler.OnKill += method_7` (`:74-81`) e **sempre** inscreve **`Singleton<BotEventHandler>.Instance.OnBeingHit += method_6`** (`:83`). |
| **Camadas vs `00a`** | Confere com `00a` (13 camadas listadas). **Camada condicional:** camada `13` (`Class105` `Pursuit`, prio 25) está dentro de `if (withPursuit)` (`GClass348.cs:64-68`). **Porém, `StandartBotBrain.cs:158` passa `withPursuit: false`**, logo a camada 13 nunca é registrada no `pmcBEAR` em jogo normal. |
| **`EventsPriority()`** | `new GClass671(-1, 75, 55, 76)` (`GClass348.cs:86-89`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (55) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"PmcBear"` (`GClass348.cs:116-119`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` **nem `Dispose()`**. |
| **Para o Cortex** | **Alto impacto (vazamento de evento global):** todo `pmcBEAR` assina `BotEventHandler.OnBeingHit += method_6` (`:83`) sem nunca desinscrever. Mesmo após morrer, o `GClass348` permanece referenciado pelo singleton `BotEventHandler` até o fim da raid e roda `method_6` a cada tiro que atinge qualquer jogador/bot na partida. |

- **`method_6(DamageInfoStruct damageInfo, Player victim)`** (`GClass348.cs:91-97`): callback global de `BotEventHandler.OnBeingHit` (`:83`). Quando qualquer `victim` leva dano de um `player` válido (`damageInfo.Player != null`) e o `victim` pertence à lista de aliados da missão do bot (`Owner.MissionRequestsData.CleanigendPlayers.Contains(victim)`), adiciona o agressor `player.iPlayer` como inimigo do grupo do PMC via `Owner.BotsGroup.AddEnemy(player.iPlayer, EBotEnemyCause.pmcBossKill)` (`:95`). Como não há `Dispose()`, executa para todos os PMCs BEAR vivos e mortos a cada acerto de projétil na raid.
- **`method_7(IPlayer killer, IPlayer target)`** (`GClass348.cs:99-114`): callback global de `BotEventHandler.OnKill` (inscrito em `:80` se `Owner.Boss.IamBoss`). Quando o próprio líder morre (`target.Id == Owner.Id`), remove `OnKill -= method_7` (`:113`) e adiciona todos os jogadores humanos vivos (`!item.IsAI && item.HealthController.IsAlive`) como inimigos do grupo com causa `EBotEnemyCause.pmcBossKill` (`:103-112`). Se o líder não morrer até o despawn, a inscrição também vaza.

---

## `GClass349` — PmcLayersStrategy — ShortName `PMC`

| Atributo | Detalhe (`GClass349.cs:1-106`, herda `BaseBrain` `:6`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.pmcBot` (Raider, `StandartBotBrain.cs:84`) e `WildSpawnType.arenaFighterEvent` (Bloodhound, `StandartBotBrain.cs:85-86`), ambos instanciados com `withPursuit: false`. |
| **Construtor** | `GClass349(BotOwner owner, bool withPursuit)` (`GClass349.cs:44-78`): registra 11 camadas fixas + 1 camada condicional (`:46-63`), chama `owner.Loyalty.MarkAsCanBeFreeKilled()` (`:64`) e, se `Owner.Boss.IamBoss`, inscreve `BotEventHandler.OnKill += method_6` (`:69-76`). |
| **Camadas vs `00a`** | Confere com `00a` (12 camadas listadas). **Camada condicional:** camada `13` (`Class105`, prio 25) depende de `if (withPursuit)` (`GClass349.cs:59-63`); como `StandartBotBrain.cs:85` passa `false`, **nunca é registrada** para `pmcBot` e `arenaFighterEvent`. (Diferente de `GClass348`/`GClass350`, `GClass349` não tem a camada 14 `GClass141` `Request` nem o handler `OnBeingHit`.) |
| **`EventsPriority()`** | `new GClass671(-1, 75, 55, 76, 56)` (`GClass349.cs:80-83`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (55), 504 `FollowPlayer` (76) e 506 `HalloweenHide` (56, `activeOnStart: true`). |
| **`ShortName()`** | `"PMC"` (`GClass349.cs:102-105`) — compartilha o mesmo `ShortName` de `GClass311`, mas serve aos papéis `pmcBot` e `arenaFighterEvent` com `withPursuit: false`. |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose()`. |
| **Para o Cortex** | Relevante: cérebro dos Raiders (`pmcBot`) e Bloodhounds (`arenaFighterEvent`); vaza `OnKill += method_6` se o boss do grupo não morrer em combate. |

- **`method_6(IPlayer killer, IPlayer target)`** (`GClass349.cs:85-100`): callback global de `BotEventHandler.OnKill` (`:75`). Quando o próprio líder (`target.Id == Owner.Id`) morre, remove `OnKill -= method_6` (`:99`) e adiciona todos os jogadores humanos vivos como inimigos do grupo com causa `EBotEnemyCause.pmcBossKill` (`:89-98`).

---

## `GClass350` — PmcUsecLayersStrategy — ShortName `PmcUsec`

| Atributo | Detalhe (`GClass350.cs:1-120`, herda `BaseBrain` `:6`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.pmcUSEC` (`StandartBotBrain.cs:154-156`, instanciado com `withPursuit: false`). |
| **Construtor** | `GClass350(BotOwner owner, bool withPursuit)` (`GClass350.cs:47-84`): idêntico linha por linha a `GClass348`: registra 12 camadas fixas + camada 13 sob `if (withPursuit)` (`:49-68`), chama `owner.Loyalty.MarkAsCanBeFreeKilled()` (`:69`), se `IamBoss` inscreve `OnKill += method_7` (`:74-81`) e sempre inscreve **`Singleton<BotEventHandler>.Instance.OnBeingHit += method_6`** (`:83`). |
| **Camadas vs `00a`** | Confere com `00a` (13 camadas listadas). **Camada condicional:** camada `13` (`Class105`, prio 25) está dentro de `if (withPursuit)` (`GClass350.cs:64-68`), mas `StandartBotBrain.cs:155` passa `withPursuit: false` (inativa em jogo normal). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 55, 76)` (`GClass350.cs:86-89`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (55) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"PmcUsec"` (`GClass350.cs:116-119`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` **nem `Dispose()`**. |
| **Para o Cortex** | **Alto impacto (mesmo vazamento global de `GClass348`):** todo `pmcUSEC` fica pendurado em `BotEventHandler.OnBeingHit` até o final da raid, mesmo depois de morto. |

- **`method_6(DamageInfoStruct damageInfo, Player victim)`** (`GClass350.cs:91-97`): callback global de `BotEventHandler.OnBeingHit` (`:83`). Se `damageInfo.Player != null` e `Owner.MissionRequestsData.CleanigendPlayers.Contains(victim)`, chama `Owner.BotsGroup.AddEnemy(player.iPlayer, EBotEnemyCause.pmcBossKill)` (`:95`). Sem `Dispose()`, executa a cada acerto de tiro na raid para todos os PMCs USEC já criados.
- **`method_7(IPlayer killer, IPlayer target)`** (`GClass350.cs:99-114`): callback global de `BotEventHandler.OnKill` (`:80`, apenas se `Owner.Boss.IamBoss`). Quando `target.Id == Owner.Id`, faz `OnKill -= method_7` (`:113`) e adiciona todos os jogadores humanos vivos como inimigos do grupo com causa `EBotEnemyCause.pmcBossKill` (`:103-112`).

---

## `GClass351` — RavangeZryachiyEventLayersStrategy — ShortName `RavangeZryachiy`

| Atributo | Detalhe (`GClass351.cs:1-45`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.ravangeZryachiyEvent` (`StandartBotBrain.cs:145-147`). |
| **Construtor** | `GClass351(BotOwner owner)` (`GClass351.cs:25-34`): registra 3 camadas (`GClass79` prio 99, `GClass44` prio 66, `GClass125` prio 1; todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (3 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, -1, -1, -1)` (`GClass351.cs:41-44`) → nenhuma camada de evento. |
| **`ShortName()`** | `"RavangeZryachiy"` (`GClass351.cs:36-39`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Ignorável como estratégia (papel de evento com 3 camadas). |

---

## `GClass352` — SectantPriestEventLayersStrategy — ShortName `Prst event`

| Atributo | Detalhe (`GClass352.cs:1-71`, herda `BaseBrain` `:6`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.sectactPriestEvent` (`StandartBotBrain.cs:142-143`; o nome do enum tem esse erro de grafia no jogo). |
| **Construtor** | `GClass352(BotOwner owner)` (`GClass352.cs:29-49`): registra 4 camadas (`:31-38`, todas `activeOnStart: true`), inscreve `Owner.BotsGroup.OnMemberRemove += method_6` (`:39`) e, se `BotHalloweenEvent.IsEventRaised` e `TargetCircle != null`, escolhe um ponto livre em `TargetCircle.CastPoints` e faz `Owner.GetPlayer.Teleport(position)` (`:40-48`). |
| **Camadas vs `00a`** | Confere com `00a` (4 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, -1, -1, -1)` (`GClass352.cs:67-70`) → nenhuma camada de evento. |
| **`ShortName()`** | `"Prst event"` (`GClass352.cs:62-65`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate`. Sobrescreve `Dispose()` (`:56-60`) removendo `OnMemberRemove -= method_6`. |
| **Para o Cortex** | Relevante apenas durante o ritual de Halloween: teleporta no spawn e avisa `BotHalloweenEvent.FirstContact()` quando morre um membro do grupo. |

- **`method_6(BotOwner obj)`** (`GClass352.cs:51-54`): callback de `Owner.BotsGroup.OnMemberRemove` (`:39`). Chama `Owner.BotsController.EventsController.BotHalloweenEvent.FirstContact()` (`:53`).
- **`Dispose()`** (`GClass352.cs:56-60`): desinscreve a notificação de baixa em `Owner.BotsGroup.OnMemberRemove -= method_6` (`:58`) e delega para `base.Dispose()` (`:59`).

---

## `GClass353` — SectantOniLayersStrategy — ShortName `Oni`

| Atributo | Detalhe (`GClass353.cs:1-49`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.sectantOni` (`StandartBotBrain.cs:182-184`). |
| **Construtor** | `GClass353(BotOwner owner)` (`GClass353.cs:25-38`): registra 5 camadas (`:27-37`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (5 camadas: `GClass79`, `GClass156`, `GClass125`, `GClass168`, `GClass133`; nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, -1, -1, -1)` (`GClass353.cs:40-43`) → nenhuma camada de evento. |
| **`ShortName()`** | `"Oni"` (`GClass353.cs:45-48`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Ignorável como estratégia; combate do Oni (Harbinger) reside na camada `GClass156`. |

---

## `GClass354` — ShooterBTRLayersStrategy — ShortName `BTR`

| Atributo | Detalhe (`GClass354.cs:1-101`, herda `BaseBrain` `:9`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.shooterBTR` (`StandartBotBrain.cs:161-162`). |
| **Construtor** | `GClass354(BotOwner owner)` (`GClass354.cs:23-37`): registra 2 camadas (`GClass49` prio 90, `GClass45` prio 20; ambas `activeOnStart: true`), torna o bot invulnerável (`owner.HealthController.SetDamageCoeff(0f)`, `:30`), marca `owner.Loyalty.MarkAsCanBeFreeKilled()` (`:31`) e registra o atirador em `BTRControllerClass.Instance.RegisterBotShooterBTR(Owner)` (`:32-36`). |
| **Camadas vs `00a`** | Confere com `00a` (2 camadas, nenhuma condicional). |
| **`EventsPriority()`** | Retorna **`null`** (`GClass354.cs:92-95`) → **único cérebro entre os 50 que devolve `null`**, fazendo `BaseBrain.method_5` pular toda a criação de camadas de evento. |
| **`ShortName()`** | `"BTR"` (`GClass354.cs:97-100`). |
| **`ManualUpdate` / `Dispose`** | Sobrescreve `ManualUpdate()` (`:59-90`). Não sobrescreve `Dispose`. |
| **Para o Cortex** | **Crítico manter intacto / não substituir no Cortex:** `ManualUpdate()` controla diretamente a rotação da torre física do veículo (`BTRTurret.targetPosition`) a cada frame. |

- **`Bool_0`** (`GClass354.cs:18`, `bool`): flag de erro que desativa permanentemente a atualização do atirador se o BTR não tiver veículo associado (`instance.BtrVehicle == null`, `:74`). Lida todo frame no início de `ManualUpdate()` (`:61`) para abortar a execução (`return`).
- **`Bool_1`** (`GClass354.cs:21`, `bool`): **campo morto (0 leituras e 0 escritas no IL)**.
- **`method_6()`** (`GClass354.cs:39-41`): método de corpo vazio (`{ }`) e **0 chamadores no IL**.
- **`method_7(IPlayer aggressor)`** (`GClass354.cs:43-57`): método órfão (**0 chamadores no IL**) que adicionaria `aggressor` como inimigo `btr` se não fosse o próprio BTR.
- **`ManualUpdate()`** (`GClass354.cs:59-90`): roda **todo frame**. Se `Bool_0` for `true`, aborta imediatamente (`:61-63`). Executa `method_6()` (`:65`), chama `base.ManualUpdate()` (`:66`), obtém `BTRControllerClass.Instance` (`:67-71`) e, se `instance.BtrVehicle == null`, marca `Bool_0 = true` e encerra (`:74`). Havendo veículo, se `GoalEnemy != null` e `goalEnemy.IsVisible`, direciona `btrVehicle.BTRTurret.targetPosition = goalEnemy.Person.PlayerBones.Head.position` (`:83`); se não houver inimigo (`goalEnemy == null`), redefine `btrVehicle.BTRTurret.targetPosition = Vector3.zero` (`:88`).

---

## `GClass355` — AssaultLayersStrategy — ShortName `Assault`

| Atributo | Detalhe (`GClass355.cs:1-128`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.assault`, `WildSpawnType.assaultTutorial` e todo papel sem `case` próprio caem no `default` de `StandartBotBrain.Activate()` (`StandartBotBrain.cs:173-174`); não há `Debug.LogError` nesse método. |
| **Construtor** | `GClass355(BotOwner owner)` (`GClass355.cs:67-102`): registra 16 camadas (`:69-100`) e inscreve `Owner.BotsGroup.OnMemberRemove += method_6` (`:101`). |
| **Camadas vs `00a`** | Confere com `00a` (16 camadas). **Camada com ativação inicial condicional:** a camada ID `18` (`Int_12 = 18`, `GClass41` `PushAndSup`, prioridade 58, `GClass355.cs:80-82`) é sempre registrada em `Dictionary_0`, mas com **`activeOnStart = (owner.Profile.Info.Settings.BotDifficulty == BotDifficulty.hard)`** (`:81`). Para Scavs `easy`/`normal`/`impossible`, nasce inativa e só tem 20% de chance de ser ativada em `method_6` quando o primeiro aliado do grupo morre. |
| **`EventsPriority()`** | `new GClass671(77, 55, 50, 76, 52, 76)` (`GClass355.cs:119-122`) → ativa **todas as 6** camadas de evento: 503 `Khorovod` (77), 501 `ForceAttack` (55), 502 `ForcePersuit` (50), 504 `FollowPlayer` (76), 506 `HalloweenHide` (52, `activeOnStart: true`) e 507 `GoToGenerator` (76). |
| **`ShortName()`** | `"Assault"` (`GClass355.cs:124-127`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate`. Sobrescreve `Dispose()` (`:113-117`) removendo `OnMemberRemove -= method_6`. |
| **Para o Cortex** | Relevante: cérebro padrão dos Scavs (`assault`); mecanismo de ativação tardia da camada `GClass41` (`PushAndSup`) por dificuldade ou baixa no grupo (`method_6`). |

- **`method_6(BotOwner member)`** (`GClass355.cs:104-111`): callback de `Owner.BotsGroup.OnMemberRemove` (`:101`). Na primeira vez que um membro é removido do grupo, desinscreve imediatamente `Owner.BotsGroup.OnMemberRemove -= method_6` (`:106`) e sorteia `GClass856.IsTrue100(20f)` (`:107`, 20% de chance); se verdadeiro, chama `method_1(18)` (`:109`) para ativar a camada 18 (`GClass41` `PushAndSup`). (Se o Scav já era `hard`, `method_1(18)` insere uma segunda referência a `GClass41` em `List_0`.)
- **`Dispose()`** (`GClass355.cs:113-117`): cancela a inscrição em `Owner.BotsGroup.OnMemberRemove -= method_6` (`:115`) e chama `base.Dispose()` (`:116`).

---

## `GClass357` — BossKojaniyLayersStrategy — ShortName `BossKojaniy`

| Atributo | Detalhe (`GClass357.cs:1-67`, herda `GClass356` `:6`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.bossKojaniy` (Shturman, `StandartBotBrain.cs:63-64`). |
| **Construtor** | `GClass357(BotOwner owner)` (`GClass357.cs:35-50`): registra 5 camadas (`:37-49`, todas `activeOnStart: true`), guardando `Gclass104_0`, `Gclass106_0` e `Gclass135_0`. |
| **Camadas vs `00a`** | Confere com `00a` (5 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 75, 45, 76)` (`GClass357.cs:52-55`) → ativa 501 `ForceAttack` (75), 502 `ForcePersuit` (45) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"BossKojaniy"` (`GClass357.cs:63-66`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose`. |
| **Para o Cortex** | Relevante se o Cortex mantiver `GClass445<T,U>.SetFollowersPositions()`, que injeta o ponto central da serraria via `SetCorePosition`. |

- **`Gclass104_0`** (`GClass357.cs:27`, `GClass104`): instância da camada de engajamento do Shturman (`KojaniyB_Enemy`, ID `Int_0 = 1`, prio 60), atribuída em `:41` e lida em `:42` e `SetCorePosition` (`:59`).
- **`Gclass106_0`** (`GClass357.cs:30`, `GClass106`): instância da camada `Kojaniy_Target` (ID `Int_2 = 3`, prio 40), gravada em `:44` e registrada em `:45` sem referências posteriores.
- **`Gclass135_0`** (`GClass357.cs:33`, `GClass135`): camada de patrulha do Shturman (`PatrolFollower`, ID `Int_1 = 2`, prio 11), criada em `:48` e atualizada em `SetCorePosition` (`:60`).
- **`SetCorePosition(Vector3 corePosition)`** (`GClass357.cs:57-61`): sobrescrita de `GClass356.SetCorePosition`. Repassa `corePosition` para `Gclass104_0.SetCorePosition(corePosition)` (`:59`) e `Gclass135_0.SetCorePosition(corePosition)` (`:60`). Chamado por `GClass445<T,U>.SetFollowersPositions()`.

---

## `GClass360` — SectantWarriorLayersStrategy — ShortName `SectantWarrior`

| Atributo | Detalhe (`GClass360.cs:1-354`, herda `GClass359` `:7`, contém `Class237` `:11`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.sectantWarrior` (`StandartBotBrain.cs:90-91`). |
| **Construtor** | `GClass360(BotOwner owner)` (`GClass360.cs:100-130`): registra 10 camadas (`:102-127`, sendo as camadas `10` `GClass62` e `8` `GClass155` registradas com **`activeOnStart: false`**), inscreve callbacks em `Subscribe()` (`:128`) e cria `CultistEventsClass = new CultistEventsClass(owner)` (`:129`). |
| **Camadas vs `00a`** | **Divergência na tabela `00a`:** a tabela `00a` lista apenas 9 camadas, **omitindo a camada ID `10` (`Int_8 = 10`, `GClass62`, `Assault Building`, prioridade 100, `activeOnStart: false`)** criada e registrada em `GClass360.cs:109-110` (`GClass62 layer4 = new GClass62(owner, 100); method_0(10, layer4, activeOnStart: false);`) porque o extrator regex da `00a` não capturou `Int_8` quando intercalado antes de `Gclass154_0`. Além disso, a camada `13` (`Int_3 = 13`, `GClass155` ` Sectantova `, prio 75, `:119-120`) também nasce com `activeOnStart: false` e é ativada/desativada por `ActivateMelee`/`ReturnToSupportShoot`. |
| **`EventsPriority()`** | `new GClass671(-1, 120, 55, -1)` (`GClass360.cs:132-135`) → ativa 501 `ForceAttack` (120) e 502 `ForcePersuit` (55). |
| **`ShortName()`** | `"SectantWarrior"` (`GClass360.cs:220-223`). |
| **`ManualUpdate` / `Dispose`** | Sobrescreve `ManualUpdate()` (`:184-202`) e `Dispose()` (`:318-353`). **Bug vanilla:** `Dispose()` não chama `CultistEventsClass.Dispose()`, e `CultistEventsClass.ManualUpdate()` reinscreve `BotEventHandler.OnBeingHit += method_4` a cada 5 s quando há jogador com amuleto cultista (`CultistEventsClass.cs:46-51, 81-84`). |
| **Para o Cortex** | **Alto risco de vazamento e candidato a fix no Cortex:** corrigir `CultistEventsClass` (que acumula inscrições em `BotEventHandler.OnBeingHit` a cada 5 s e nunca sofre `Dispose` em `GClass360.Dispose`). |

### Campos e propriedades de `GClass360`

- **`Gclass138_0`** (`GClass360.cs:60`, `GClass138`): referência à camada `PatrolAssault` (ID `Int_1 = 2`, prioridade 25). Escrita no construtor (`:121`) e lida em `:122` e em `SetCorePosition` (`:140`).
- **`Gclass153_0`** (`GClass360.cs:63`, `GClass153`): referência à camada `SectantFight` (ID `Int_0 = 1`, prioridade 60). Escrita no construtor (`:107`) e lida em `:108` e em `SetCorePosition` (`:139`).
- **`Gclass154_0`** (`GClass360.cs:66`, `GClass154`): referência à camada `WaitInCover` (ID `Int_4 = 12`, prioridade 65). Escrita no construtor (`:111`) e lida em `:112` e em `SetCorePosition` (`:141`).
- **`Gclass155_0`** (`GClass360.cs:69`, `GClass155`): referência à camada de emboscada com faca envenenada (ID `Int_3 = 13`, prioridade 75, nasce inativa). Escrita no construtor (`:119`) e lida em `:120`, `IsCurShootAndRun` (`:146`), `TryChangeToMelee` (`:206`) e `CanRunToEnemyWithShortPath` (`:211`).
- **`Float_1`** (`GClass360.cs:72`, `float`): próximo instante (`Time.time + 2f`) para avaliar se está em área abrigada via `method_6()`. Atualizado todo frame em `ManualUpdate()` (`:191-193`).
- **`Float_2`** (`GClass360.cs:75`, `float`): instante de expiração da postura de suporte (`Time.time + secPeriod`), gravado em `ReturnToSupportShoot` (`:217`) e lido em `ManualUpdate()` (`:186`).
- **`Bool_0`** (`GClass360.cs:78`, `bool`): indica que o cultista está temporariamente em postura de suporte aguardando `Float_2 < Time.time`. Ativado em `ReturnToSupportShoot` (`:216`) e desmarcado em `ManualUpdate()` (`:188`).
- **`Gclass448_0`** (`GClass360.cs:81`, `GClass448`): referência ao boss lógico do Sectant Priest. Escrita em `SetBoss` (`:168`); lida em `method_10` (`:255`), `method_11` (`:260-263`), `method_12` (`:269`), `method_16` (`:297`) e `Dispose` (`:322-328`).
- **`Float_3`** (`GClass360.cs:84`, `float`): timestamp do cooldown de 15 s para transição de postura tática, gravado em `method_17` (`:306`) e avaliado em `:304`.
- **`Float_4`** (`GClass360.cs:87`, `float`): timestamp da ativação de melee ou postura de suporte, gravado em `ActivateMelee` (`:151`) e `method_15` (`:288`), avaliado em `ManualUpdate()` (`:196`).
- **`Class103_0`** (`GClass360.cs:90`, `Class103`): referência à camada de armadilhas (`PartisanAll`, ID `Int_6 = 7`, prioridade 12). Escrita no construtor (`:121`) e registrada em `:122`.
- **`Bool_1`** (`GClass360.cs:93`, `bool`): espelha se o bot está dentro de área abrigada (`Owner.AIData.PlaceInfo.IsInside`). Escrito em `method_6()` (`:227`) e repassado às camadas de combate, faca e patrulha.
- **`CultistEventsClass`** (`GClass360.cs:96`, `CultistEventsClass`): subcontrolador de eventos de amuleto cultista instanciado no construtor (`:129`) e atualizado todo frame em `ManualUpdate` (`:200`).
- **`Bot`** (`GClass360.cs:98`, `BotOwner`): propriedade sobrescrita de `GClass359.Bot` que retorna `Owner`. Lida por `GClass448` (`method_11`, `method_14`, `method_17`, `method_18`, `method_20`, `method_22`, `SetLogicToFollower`).

### Métodos de `GClass360` e classe `Class237`

- **`SetCorePosition(Vector3 corePosition)`** (`GClass360.cs:137-142`): sobrescrita de `GClass356.SetCorePosition`; propaga as coordenadas centrais para `Gclass153_0.SetCorePosition(corePosition)` (`:139`), `Gclass138_0.SetCorePosition(corePosition)` (`:140`) e `Gclass154_0.SetCorePosition(corePosition)` (`:141`). Chamado por `GClass445<T,U>.SetFollowersPositions()`.
- **`IsCurShootAndRun()`** (`GClass360.cs:144-147`): sobrescrita de `GClass359.IsCurShootAndRun`; retorna `Gclass155_0.IsCurShootAndRun()` (`:146`). Chamado por `GClass448.method_14()`, em `ManualUpdate()` (`:196`) e em `method_15()` (`:286`).
- **`ActivateMelee()`** (`GClass360.cs:149-154`): atualiza `Float_4 = Time.time` (`:151`), ativa a camada 8 (`GClass155`, ataque de faca/melee) via `method_1(8)` (`:152`) e desmarca `Owner.Memory.Spotted(false)` (`:153`). Chamado por `TryChangeToMelee()` (`:206`).
- **`Subscribe()`** (`GClass360.cs:156-164`): chamado uma única vez no construtor (`:128`). Inscreve 6 callbacks de eventos: `Owner.Memory.OnGoalEnemyChanged += method_10` (`:158`), `Owner.Memory.OnBulletNear += method_16` (`:159`), `Owner.GetPlayer.GetPlayer.BeingHitAction += method_14` (`:160`), `Owner.Memory.OnPeaceChange += method_13` (`:161`), `Owner.Memory.OnSpottedByHit += method_11` (`:162`) e `Owner.ShootData.OnTriggerPressed += method_12` (`:163`).
- **`SetBoss(GClass448 sectantPriest)`** (`GClass360.cs:166-173`): sobrescrita de `GClass359.SetBoss`. Grava `Gclass448_0 = sectantPriest` (`:168`), inscreve eventos do líder do culto `Gclass448_0.Owner.GetPlayer.HealthController.DiedEvent += method_7` (`:169`) e `Gclass448_0.Owner.LeaveData.OnLeave += method_18` (`:170`), e repassa o líder para as camadas `Gclass153_0.SetBoss(sectantPriest)` (`:171`) e `Gclass155_0.SetBoss(sectantPriest)` (`:172`). Chamado por `GClass448.SetLogicToFollower`.
- **`SetAttackWithDelay(float delay)`** (`GClass360.cs:175-182`): sobrescrita de `GClass359.SetAttackWithDelay`. Tenta disparar transição para ataque via `method_17(method_8)` (`:177`); se autorizada pelo cooldown de 15 s, aciona fala `Owner.BotTalk.Say(EPhraseTrigger.NeedHelp)` (`:179`) e programa atraso em `Gclass155_0.SetDelay(delay)` (`:180`). Chamado por `GClass448.method_10`, em `ManualUpdate()` (`:189`) e em `method_7` (`:235`).
- **`ManualUpdate()`** (`GClass360.cs:184-202`): roda **todo frame**. Executa sequencialmente:
  1. Se `Bool_0 && Float_2 < Time.time`, desmarca `Bool_0 = false` e aciona `SetAttackWithDelay(0f)` (`:186-190`);
  2. Se `Float_1 < Time.time`, reagenda `Float_1 = Time.time + 2f` e executa `method_6()` (`:191-195`) para atualizar o estado abrigado (`PlaceInfo.IsInside`);
  3. Se `IsCurShootAndRun() && Time.time - Float_4 > 30f && TryChangeToMelee()`, ativa o modo fúria `Gclass153_0.SetRavangeMode()` (`:196-199`);
  4. Executa `CultistEventsClass.ManualUpdate()` (`:200`);
  5. Chama `base.ManualUpdate()` (`:201`).
- **`TryChangeToMelee()`** (`GClass360.cs:204-207`): sobrescrita de `GClass359.TryChangeToMelee`; invoca `ActivateMelee()` (`:206`) e retorna `true`. Chamado por `GClass448.method_14()`, em `ManualUpdate()` (`:196`) e no callback de restauração de paz `method_13()` (`:276`).
- **`CanRunToEnemyWithShortPath()`** (`GClass360.cs:209-212`): consulta `Gclass153_0.CanRunToEnemyWithShortPath()` (`:211`). Chamado por `GClass155.GetDecision()`.
- **`ReturnToSupportShoot(float secPeriod)`** (`GClass360.cs:214-218`): chamado por `GClass155.GetDecision()`. Ativa a flag temporizada de retorno `Bool_0 = true` (`:216`) e programa o fim do período `Float_2 = Time.time + secPeriod` (`:217`).
- **`method_6()`** (`GClass360.cs:225-231`): chamado a cada 2 s por `ManualUpdate()` (`:193`). Avalia se o cultista está em área abrigada `Bool_1 = Owner.AIData.PlaceInfo != null && Owner.AIData.PlaceInfo.IsInside` (`:227`) e propaga o valor para as camadas de combate `Gclass153_0.SetInside(Bool_1)` (`:228`), faca `Gclass155_0.SetInside(Bool_1)` (`:229`) e patrulha `Gclass138_0.SetInside(Bool_1)` (`:230`).
- **`method_7(EDamageType obj)`** (`GClass360.cs:233-237`): callback de `Gclass448_0.Owner.GetPlayer.HealthController.DiedEvent` (`:169`). Quando o sacerdote líder do culto morre, chama imediatamente `SetAttackWithDelay(0f)` (`:235`) e ativa a camada 10 (`GClass62`, assalto de prédio) via `method_1(10)` (`:236`).
- **`method_8()`** (`GClass360.cs:239-244`): ação delegada executada via `method_17(method_8)` em `SetAttackWithDelay` (`:177`). **Desativa a camada 1 (`GClass153`) via `method_3(1)`** (`:241`), **ativa a camada 8 (`GClass155`, faca/melee) via `method_1(8)`** (`:242`) e **desativa a camada 6 (`GClass154`, suporte) via `method_3(6)`** (`:243`).
- **`method_9()`** (`GClass360.cs:246-251`): ação delegada executada via `method_17(method_9)` em `method_15()` (`:289`). **Desativa a camada 1 (`GClass153`) via `method_3(1)`** (`:248`), **desativa a camada 8 (`GClass155`) via `method_3(8)`** (`:249`) e **ativa a camada 6 (`GClass154`, suporte) via `method_1(6)`** (`:250`).
- **`method_10(BotOwner obj)`** (`GClass360.cs:253-256`): callback de `Owner.Memory.OnGoalEnemyChanged` (`:158`). Notifica o sacerdote para verificar se o seguidor deve falar via `Gclass448_0?.FollowerTalkCheck()` (`:255`).
- **`method_11(Vector3? obj)`** (`GClass360.cs:258-265`): callback de `Owner.Memory.OnSpottedByHit` (`:162`). Se `Gclass448_0 != null`, executa a postura de suporte `method_15()` (`:262`) e notifica o líder que o seguidor está sob ataque `Gclass448_0.FollowerUnderAttack(Owner)` (`:263`).
- **`method_12()`** (`GClass360.cs:267-270`): callback de `Owner.ShootData.OnTriggerPressed` (`:163`). Notifica o líder do culto que o bot disparou via `Gclass448_0.TriggerPressedBy(Owner)` (`:269`).
- **`method_13(bool isPeace)`** (`GClass360.cs:272-278`): callback de `Owner.Memory.OnPeaceChange` (`:161`). Quando o estado de paz é restaurado (`isPeace == true`), força mudança para arma de contato via `TryChangeToMelee()` (`:276`).
- **`method_14(DamageInfoStruct arg1, EBodyPart arg2, float arg3)`** (`GClass360.cs:280-282`): callback de `Owner.GetPlayer.GetPlayer.BeingHitAction` (`:160`). Método vazio (`{ }`) no vanilla EFT.
- **`method_15()`** (`GClass360.cs:284-291`): chamado por `method_11` (`:262`) e `method_16` (`:298`). Se não estiver em modo de tiro em fuga (`!IsCurShootAndRun()`, `:286`), atualiza `Float_4 = Time.time` (`:288`) e comanda transição para postura de suporte via `method_17(method_9)` (`:289`).
- **`method_16(BotOwner bot, IPlayer source)`** (`GClass360.cs:293-300`): callback de `Owner.Memory.OnBulletNear` (`:159`). Se o cultista estiver abrigado (`Owner.Memory.IsInCover`, `:295`), notifica o líder `Gclass448_0?.FollowerUnderAttack(Owner)` (`:297`) e transiciona postura via `method_15()` (`:298`).
- **`method_17(Action changeAction)`** (`GClass360.cs:302-311`): controlador temporizado de transição de postura tática. Impõe cooldown de 15 s (`Float_3`): se `Float_3 < Time.time` (`:304`), atualiza `Float_3 = Time.time + 15f` (`:306`), invoca a ação recebida `changeAction()` (`:307`) e retorna `true`; caso contrário, retorna `false`. Chamado por `SetAttackWithDelay` (`:177`) passando `method_8` e por `method_15` (`:289`) passando `method_9`.
- **`method_18(BotOwner obj)`** (`GClass360.cs:313-316`): callback de `Gclass448_0.Owner.LeaveData.OnLeave` (`:170`). Quando o sacerdote líder abandona a área, ativa a camada 10 (`GClass62`, assalto de prédio) via `method_1(10)` (`:315`).
- **`Dispose()`** (`GClass360.cs:318-353`): protegido por três blocos `try/catch`. O primeiro (`:320-333`) cancela as inscrições no líder do culto `Gclass448_0.Owner.GetPlayer.HealthController.DiedEvent -= method_7` (`:324`) e `Gclass448_0.Owner.LeaveData.OnLeave -= method_18` (`:327`). O segundo bloco (`:334-345`) desinscreve os 6 eventos locais: `Owner.Memory.OnPeaceChange -= method_13` (`:336`), `Owner.GetPlayer.GetPlayer.BeingHitAction -= method_14` (`:337`), `Owner.Memory.OnBulletNear -= method_16` (`:338`), `Owner.Memory.OnSpottedByHit -= method_11` (`:339`), `Owner.ShootData.OnTriggerPressed -= method_12` (`:340`) e `Owner.Memory.OnGoalEnemyChanged -= method_10` (`:341`). O terceiro bloco (`:346-352`) invoca `base.Dispose()` (`:348`). **Vazamento vanilla:** não chama `CultistEventsClass.Dispose()`, retendo listeners globais.
- **`Class237`** (`GClass360.cs:11-21`): classe auxiliar gerada pelo compilador para o lambda `(EnemyInfo info) => info.HaveSeenPersonal` passado ao construtor de `Class103` (`GClass360.cs:122`).
  - **`class237_0`** (`GClass360.cs:13`, `static readonly Class237`): instância singleton da closure.
  - **`func_0`** (`GClass360.cs:15`, `static Func<EnemyInfo, bool>`): cache estático do delegate.
  - **`method_0(EnemyInfo info)`** (`GClass360.cs:17-20`, retorna `bool`): retorna `info.HaveSeenPersonal` (`:19`); usado pela camada `Class103` (`PartisanAll`) para restringir a colocação de armadilhas contra inimigos já avistados pessoalmente pelo cultista.

---

## `GClass361` — SectantPredvestnikLayersStrategy — ShortName `SctPredvst`

| Atributo | Detalhe (`GClass361.cs:1-133`, herda `GClass356` `:7`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.sectantPredvestnik` (Harbinger, `StandartBotBrain.cs:179-181`). |
| **Construtor** | `GClass361(BotOwner owner)` (`GClass361.cs:51-65`): registra 5 camadas (`:53-63`, todas `activeOnStart: true` — inclusive a camada 1 `GClass147` prio 100 em `:55-56`) e inscreve `Owner.Boss.OnFollowerStatusChange += method_6` (`:64`). |
| **Camadas vs `00a`** | Confere com `00a` (5 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, 125, 55, -1)` (`GClass361.cs:67-70`) → ativa 501 `ForceAttack` (125) e 502 `ForcePersuit` (55). |
| **`ShortName()`** | `"SctPredvst"` (`GClass361.cs:83-86`). |
| **`ManualUpdate` / `Dispose`** | Sobrescreve `ManualUpdate()` (`:72-76`) e `Dispose()` (`:128-132`). |
| **Para o Cortex** | Relevante: `GClass361` foi copiado de `GClass362` de forma incompleta — `Bool_0` nunca é escrito como `true`, tornando `method_8()` código morto em `ManualUpdate()`. |

- **`Float_1`** (`GClass361.cs:34`, `float`): **campo morto (0 leituras e 0 escritas no IL)**.
- **`Bool_0`** (`GClass361.cs:37`, `bool`): **campo nunca escrito (0 escritas no IL)**; lido apenas em `method_8()` (`:110`), onde vale sempre `false`.
- **`Gclass135_0`** (`GClass361.cs:40`, `GClass135`): camada de patrulha do Predvestnik (`PatrolFollower`, ID `Int_1 = 2`, prio 11), atribuída no construtor em `:62` e atualizada em `SetCorePosition` (`:80`).
- **`Gclass147_0`** (`GClass361.cs:43`, `GClass147`): camada de combate `SanitarFight` (ID `Int_0 = 1`, prioridade 100), criada e ativada imediatamente em `:55-56`.
- **`Class103_0`** (`GClass361.cs:46`, `Class103`): **campo morto (0 leituras e 0 escritas no IL)** — resquício da cópia de `GClass362`.
- **`Float_2`** (`GClass361.cs:49`, `float`): timestamp da última busca de minas (`Time.time`), escrito em `method_7` (`:101`) e lido em `method_7` (`:99`) e em `method_8` (`:110`).
- **`ManualUpdate()`** (`GClass361.cs:72-76`): roda **todo frame**; chama primeiro `method_8()` (`:74`) e em seguida `base.ManualUpdate()` (`:75`). Como `Bool_0` é sempre `false`, `method_8()` aborta na checagem inicial (`:110`). Custo por frame: 1 leitura de campo booleano.
- **`SetCorePosition(Vector3 corePosition)`** (`GClass361.cs:78-81`): sobrescrita de `GClass356.SetCorePosition`; chama `Gclass135_0.SetCorePosition(corePosition)` (`:80`).
- **`method_6(BotOwner arg1, FollowerStatusChange arg2)`** (`GClass361.cs:88-94`): callback de `Owner.Boss.OnFollowerStatusChange` (`:64`). Quando `Owner.Boss.Followers.Count < 1` (`:90`), invoca `method_7()` (`:92`).
- **`method_7()`** (`GClass361.cs:96-106`): chamado por `method_6` (`:92`). Se `Time.time - Float_2 > 180f` (ou `Float_2 <= 0f`), grava `Float_2 = Time.time` (`:101`), chama `Owner.MinesData.CacheAllInRadius(Owner.Memory.GoalEnemy.CurrPosition, 50f)` (`:102`), executa `method_1(1)` (`:103`) e `Owner.Brain.CalcActionNextFrame()` (`:104`).
- **`method_8()`** (`GClass361.cs:108-126`): chamado todo frame por `ManualUpdate()` (`:74`). Testa `if (!Bool_0 || !(Float_2 < Time.time)) return;` (`:110`); como `Bool_0` nunca é setado para `true`, o corpo do método nunca prossegue.
- **`Dispose()`** (`GClass361.cs:128-132`): desinscreve o monitoramento de seguidores em `Owner.Boss.OnFollowerStatusChange -= method_6` (`:130`) e finaliza em `base.Dispose()` (`:131`).

---

## `GClass362` — SectantPriestLayersStrategy — ShortName `SectantPriest`

| Atributo | Detalhe (`GClass362.cs:1-172`, herda `GClass356` `:8`, contém `Class236` `:12`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.sectantPriest` (`StandartBotBrain.cs:93`). |
| **Construtor** | `GClass362(BotOwner owner)` (`GClass362.cs:72-92`): registra 7 camadas (`:74-90`) e inscreve `Owner.Boss.OnFollowerStatusChange += method_7` (`:91`). |
| **Camadas vs `00a`** | Confere com `00a` (7 camadas). **Camada inativa no spawn:** camada `1` (`Int_0 = 1`, `GClass151` `LeaveMap`, prioridade 150, `GClass362.cs:75-76`) nasce com **`activeOnStart: false`**, sendo ativada por 120 s em `method_8()` quando os seguidores morrem. |
| **`EventsPriority()`** | `new GClass671(-1, 125, 55, -1)` (`GClass362.cs:94-97`) → ativa 501 `ForceAttack` (125) e 502 `ForcePersuit` (55). |
| **`ShortName()`** | `"SectantPriest"` (`GClass362.cs:115-118`). |
| **`ManualUpdate` / `Dispose`** | Sobrescreve `ManualUpdate()` (`:99-108`) e `Dispose()` (`:167-171`). |
| **Para o Cortex** | Relevante: `ManualUpdate()` executa `method_9()` todo frame e a cada 2 s roda `method_6()` para sincronizar áreas internas/cobertas nas camadas de fuga e combate. |

- **`Float_1`** (`GClass362.cs:52`, `float`): próximo instante (`Time.time + 2f`) para executar `method_6()`. Lido e escrito em `ManualUpdate()` (`:102-105`).
- **`Bool_0`** (`GClass362.cs:55`, `bool`): indica se o bot está dentro de prédio/área interna (`PlaceInfo.IsInside`). Escrito em `method_6` (`:122`) e repassado às camadas `Gclass152_0` e `Gclass151_0`.
- **`Gclass135_0`** (`GClass362.cs:58`, `GClass135`): camada de patrulha do sacerdote cultista (`PatrolFollower`, ID `Int_1 = 2`, prio 11), instanciada em `:89` e lida em `SetCorePosition` (`:112`).
- **`Gclass151_0`** (`GClass362.cs:61`, `GClass151`): camada de fuga/retirada `LeaveMap` (ID `Int_0 = 1`, prio 150), instanciada inativa em `:75-76` e ativada em `method_8`.
- **`Gclass152_0`** (`GClass362.cs:64`, `GClass152`): camada central de combate do Priest (`SectantPriest`, ID `Int_2 = 3`, prio 120), criada e registrada em `:81-82`.
- **`Class103_0`** (`GClass362.cs:67`, `Class103`): camada de armadilhas `PartisanAll` (ID `Int_6 = 14`, prio 12), instanciada e registrada em `:87-88`.
- **`Float_2`** (`GClass362.cs:70`, `float`): timestamp (`Time.time`) da última checagem de minas e ativação de retirada em `method_8`. Escrito em `method_8` (`:139`) e lido em `method_8` (`:137`, cooldown de 180 s) e `method_9` (`:150`).
- **`ManualUpdate()`** (`GClass362.cs:99-108`): roda **todo frame**. Executa primeiro `method_9()` (`:101`). Se `Float_1 < Time.time` (`:102`), agenda `Float_1 = Time.time + 2f` (`:104`) e dispara `method_6()` (`:105`). Finaliza chamando `base.ManualUpdate()` (`:107`). Custo por frame: 1 chamada a `method_9` e 1 comparação de float.
- **`SetCorePosition(Vector3 corePosition)`** (`GClass362.cs:110-113`): sobrescrita de `GClass356.SetCorePosition`; chama `Gclass135_0.SetCorePosition(corePosition)` (`:112`).
- **`method_6()`** (`GClass362.cs:120-125`): chamado a cada 2 s por `ManualUpdate()` (`:105`). Avalia se o Priest está abrigado (`Bool_0 = Owner.AIData.PlaceInfo != null && Owner.AIData.PlaceInfo.IsInside`, `:122`) e atualiza as camadas com `Gclass152_0.SetInside(Bool_0)` (`:123`) e `Gclass151_0.SetInside(Bool_0)` (`:124`).
- **`method_7(BotOwner arg1, FollowerStatusChange arg2)`** (`GClass362.cs:127-133`): callback de `Owner.Boss.OnFollowerStatusChange` (`:91`). Se todos os seguidores do Priest morrerem (`Owner.Boss.Followers.Count < 1`, `:129`), aciona `method_8()` (`:131`).
- **`method_8()`** (`GClass362.cs:135-145`): chamado por `method_7` (`:131`). Se `Time.time - Float_2 > 180f` (ou `Float_2 <= 0f`), grava `Float_2 = Time.time` (`:139`), executa `Owner.MinesData.CacheAllInRadius(Owner.Memory.GoalEnemy.CurrPosition, 50f)` (`:140`), **ativa a camada 1 (`GClass151`) via `method_1(1)`** (`:141`), marca `Bool_0 = true` (`:142`) e chama `Owner.Brain.CalcActionNextFrame()` (`:143`).
- **`method_9()`** (`GClass362.cs:147-165`): chamado todo frame por `ManualUpdate()` (`:101`). Se `Bool_0` for `true`, verifica se `Time.time - Float_2 > 120f` (`:150`) ou se `!Owner.Memory.HaveEnemy` (`:158`); nesses casos desmarca `Bool_0 = false`, **desativa a camada 1 via `method_3(1)`** (`:154` / `:160`) e chama `Owner.Brain.CalcActionNextFrame()` (`:156` / `:162`).
- **`Dispose()`** (`GClass362.cs:167-171`): cancela a inscrição em `Owner.Boss.OnFollowerStatusChange -= method_7` (`:169`) e chama `base.Dispose()` (`:170`).
- **`Class236`** (`GClass362.cs:12-22`): classe auxiliar gerada pelo compilador para o lambda `(EnemyInfo info) => info.HaveSeenPersonal` passado ao construtor de `Class103` (`GClass362.cs:87`).
  - **`class236_0`** (`GClass362.cs:14`, `static readonly Class236`): instância singleton da closure.
  - **`func_0`** (`GClass362.cs:16`, `static Func<EnemyInfo, bool>`): cache estático do delegate.
  - **`method_0(EnemyInfo info)`** (`GClass362.cs:18-21`, retorna `bool`): retorna `info.HaveSeenPersonal` (`:20`); usado pela camada `Class103` (`PartisanAll`) para filtrar inimigos vistos pessoalmente.

---

## `GClass363` — SectantPrizrakLayersStrategy — ShortName `PrizrakSt`

| Atributo | Detalhe (`GClass363.cs:1-65`, herda `GClass356` `:6`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.sectantPrizrak` (Ghost, `StandartBotBrain.cs:164-166`). |
| **Construtor** | `GClass363(BotOwner owner)` (`GClass363.cs:32-45`): registra 5 camadas (`:34-44`, todas `activeOnStart: true`), salvando `Gclass135_0`. |
| **Camadas vs `00a`** | Confere com `00a` (5 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(-1, -1, -1, -1)` (`GClass363.cs:47-50`) → nenhuma camada de evento. |
| **`ShortName()`** | `"PrizrakSt"` (`GClass363.cs:57-60`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose`. |
| **Para o Cortex** | Ignorável como estratégia; `SetBoss` é vazio. |

- **`Gclass106_0`** (`GClass363.cs:27`, `GClass106`): **campo morto (0 leituras e 0 escritas no IL)**.
- **`Gclass135_0`** (`GClass363.cs:30`, `GClass135`): camada de patrulha do fantasma cultista (`PatrolFollower`, ID `Int_1 = 2`, prio 11), instanciada em `:43` e sincronizada em `SetCorePosition` (`:54`).
- **`SetCorePosition(Vector3 corePosition)`** (`GClass363.cs:52-55`): sobrescrita de `GClass356.SetCorePosition`; chama `Gclass135_0.SetCorePosition(corePosition)` (`:54`).
- **`SetBoss(GClass447 sectantPriest)`** (`GClass363.cs:62-64`): método de corpo vazio (`{ }`) chamado por `GClass447.SetLogicToFollower`.

---

## `GClass364` — TagillaHelperAgroStrategy — ShortName `HelperAgro`

| Atributo | Detalhe (`GClass364.cs:1-60`, herda `BaseBrain` `:5`) |
|---|---|
| **Papéis (`StandartBotBrain.cs`)** | `WildSpawnType.tagillaHelperAgro` (`StandartBotBrain.cs:201-203`). |
| **Construtor** | `GClass364(BotOwner owner)` (`GClass364.cs:31-49`): chama `Owner.BotsController.EventsController.BotsMinotaurLabirint.Init(owner, Owner.BotsController)` (`:34`) e registra 7 camadas (`:35-48`, todas `activeOnStart: true`). |
| **Camadas vs `00a`** | Confere com `00a` (7 camadas, nenhuma condicional). |
| **`EventsPriority()`** | `new GClass671(77, -1, 45, 76)` (`GClass364.cs:51-54`) → ativa 503 `Khorovod` (77), 502 `ForcePersuit` (45) e 504 `FollowPlayer` (76). |
| **`ShortName()`** | `"HelperAgro"` (`GClass364.cs:56-59`). |
| **`ManualUpdate` / `Dispose`** | Não sobrescreve `ManualUpdate` nem `Dispose` (nenhum membro extra). |
| **Para o Cortex** | Relevante apenas no evento Labirinto: chama `BotsMinotaurLabirint.Init` no construtor (`:34`). |

---

## 4. Respostas às 6 perguntas da §6 do briefing

### 4.1. Quais cérebros sobrescrevem `ManualUpdate`? O que cada um faz por frame e qual o custo?

Confirmado via `bash scripts/il-index.sh overrides 'AICoreStrategyAbstractClass::ManualUpdate' --asm eft`: exatamente **10 cérebros** sobrescrevem `ManualUpdate()`:

| # | Cérebro (`arquivo:linha`) | Chama `base.ManualUpdate()`? | O que faz exatamente por frame | Custo por frame |
|---|---|---|---|---|
| 1 | `ExUsecBrainClass` (`ExUsecBrainClass.cs:189-196`) | Sim (`:191`) | Chama `method_16()` (`:192`, desativa camada 17 via `method_3(17)` após timer `Float_9` de 15 s), `method_19()` (`:193`, se `GoalEnemy` visível a `< 50 m` há `> 3 s`, desativa camada 10 via `method_24(false)`), `method_23()` (`:194`, se em `warnPlayer` desmarca `Bool_1`; se `!Bool_1`, reativa camada 10 via `method_24(true)` após 45/60 s) e `method_20()` (`:195`, a cada 7 s chama `method_22` ou `method_21` se `Bool_3` e `Float_8 < Time.time`). | 4 chamadas diretas por frame; a cada 7 s varre inimigos e aloca closure se em arma fixa. |
| 2 | `GClass315` (`GClass315.cs:70-74`) | Sim (`:73`) | Chama `Gclass25_0.Update()` (`:72`), que a cada **10 s** (`GClass315.cs:43`) dispara `method_6()` (`:76-90`): percorre `EnemyInfos.Values` e, se algum inimigo está a `<= 2 m` (`sqrMagnitude < 4f`) de `Vector3_0` com o inventário aberto (`firearmController.IsInventoryOpen()`), denuncia ao grupo via `ReportAboutEnemy`. | 1 comparação de `float` nos frames comuns; 1 iteração de `EnemyInfos.Values` a cada 10 s. |
| 3 | `GClass316` (`GClass316.cs:104-107`) | Sim (`:106`) | Nada além de `base.ManualUpdate()`. | Zero (no-op). |
| 4 | `GClass324` (`GClass324.cs:102-114`) | Sim (`:104`) | Se `EzombieMode_0 != GClass98.EZombieMode.Shooting` (`:105`), compara `HandsController.Item` com o slot `EquipmentSlot.Scabbard` (`:107-109`) e, se diferente, chama `ChangeToMelee()` (`:111`). | Acesso a slot de inventário enquanto a faca não estiver empunhada. |
| 5 | `GClass330` (`GClass330.cs:62-65`) | Sim (`:64`) | Nada além de `base.ManualUpdate()`. | Zero (no-op). |
| 6 | `GClass341` (`GClass341.cs:83-90`) | **Não** | Quando `Float_2 < Time.time` (a cada **2 s**), atualiza `Float_2 = Time.time + 2f` (`:87`) e chama `method_11()` (`:88`), que avalia distância ao alvo e comanda ataque coordenado via `Gclass435_0.OneScoutDoAttack(Owner)`. | 1 comparação de `float` nos frames comuns; 1 varredura dos seguidores a cada 2 s. |
| 7 | `GClass354` (`GClass354.cs:59-90`) | Sim (`:66`) | Se `Bool_0` for `true`, aborta imediatamente (`:61`). Chama `method_6()` (`:65`), `base.ManualUpdate()` (`:66`), e se `btrVehicle != null` aponta `BTRTurret.targetPosition` para a cabeça de `GoalEnemy` (`:83`) ou zera se sem inimigo (`:88`). Se sem veículo, trava em `Bool_0 = true` (`:74`). | Baixo (1 lookup de posição de cabeça por frame em combate). |
| 8 | `GClass360` (`GClass360.cs:184-202`) | Sim (`:201`) | (a) Se `Bool_0 && Float_2 < Time.time`, chama `SetAttackWithDelay(0f)` (`:186-190`); (b) se `Float_1 < Time.time`, executa `method_6()` a cada 2 s (`:191-195`); (c) se em combate prolongado chama `Gclass153_0.SetRavangeMode()` (`:196-199`); (d) chama `CultistEventsClass.ManualUpdate()` (`:200`); (e) chama `base.ManualUpdate()` (`:201`). | Baixo por frame; rotinas a cada 2 s (`method_6`) e 5 s (`CultistEventsClass`). |
| 9 | `GClass361` (`GClass361.cs:72-76`) | Sim (`:75`) | Chama `method_8()` (`:74`) e `base.ManualUpdate()` (`:75`). Como `Bool_0` é sempre `false`, `method_8()` retorna imediatamente na checagem inicial (`:110`). | 1 leitura booleana (código morto). |
| 10 | `GClass362` (`GClass362.cs:99-108`) | Sim (`:107`) | Executa `method_9()` todo frame (`:101`). A cada 2 s (`Float_1 < Time.time`, `:102-105`) chama `method_6()` para checar se está abrigado (`PlaceInfo.IsInside`). Chama `base.ManualUpdate()` (`:107`). | 2 comparações escalares por frame; 1 checagem de área abrigada a cada 2 s. |

### 4.2. Quais sobrescrevem `Dispose`? O que liberam? Algum se inscreve em evento (`+=`) e não se desinscreve?

Confirmado via `bash scripts/il-index.sh overrides 'AICoreStrategyAbstractClass::Dispose' --asm eft`: **12 classes de cérebro no inventário N09** sobrescrevem `Dispose()` diretamente (e `BossKnightBrainClass` herda o `Dispose()` da mãe `GClass326.cs:49-53`, totalizando 13 cérebros com `Dispose` customizado):

| Cérebro (`arquivo:linha`) | Eventos desinscritos em `Dispose()` | Problemas / vazamentos identificados |
|---|---|---|
| `ExUsecBrainClass` (`ExUsecBrainClass.cs:439-447`) | Chama `method_27()`, remove `BotEventHandler.OnBeingHit -= method_17`, `BeingHitAction -= method_26`, `hearingSensor.OnEnemySounHearded` (`Delegate.Remove`, `method_18`) e chama `GClass326.Dispose()`. | **BUG VANILLA (`ExUsecBrainClass.cs:455-456`):** `method_27()` usa **`+=` em vez de `-=`** em `place.OnPlayerEnter += method_15` e `place.OnPlayerExit += method_13`, duplicando a inscrição do Rogue morto em todas as zonas `AIPlaceInfoLogicExUsecAttack`. |
| `BossKnightBrainClass` (herda `GClass326.cs:49-64`) | Remove `botsGroup.OnReportEnemy -= method_9` de todos os grupos em `HashSet_0` e `Bots.OnBotAdd -= method_7`. | Limpo. |
| `GClass316` (`GClass316.cs:123-127`) | Remove `Owner.Memory.OnGoalEnemyChanged -= method_6`. | Limpo. |
| `GClass318` (`GClass318.cs:57-61`) | Remove `Owner.GetPlayer.OnIPlayerDeadOrUnspawn -= method_6`. | Limpo. |
| `GClass324` (`GClass324.cs:199-203`) | Remove `Owner.GameEventsData.HalloweenGameEvent.OnCallAction -= method_7`. | Limpo. |
| `GClass336` (`GClass336.cs:111-116`) | Executa `base.Dispose()`, remove `Owner.ItemTaker.OnItemTaken -= method_6` e `BotEventHandler.OnKill -= method_7`. | Limpo. |
| `GClass343` (`GClass343.cs:122-128`) | Remove `Memory.OnGoalEnemyChanged -= method_8`, `WeaponManager.Melee.OnTryHit -= method_6` e `GetPlayer.BeingHitAction -= method_9`. | Limpo. |
| `GClass345` (`GClass345.cs:90-94`) | Remove `Owner.Memory.OnGoalEnemyChanged -= method_6`. | Limpo. |
| `GClass347` (`GClass347.cs:71-75`) | Executa `base.Dispose()`, remove `BotEventHandler.OnKill -= method_6`. | Limpo. |
| `GClass352` (`GClass352.cs:56-60`) | Remove `Owner.BotsGroup.OnMemberRemove -= method_6`. | Limpo. |
| `GClass355` (`GClass355.cs:113-117`) | Remove `Owner.BotsGroup.OnMemberRemove -= method_6`. | Limpo. |
| `GClass360` (`GClass360.cs:318-353`) | Em 3 blocos `try/catch`: desconecta `DiedEvent -= method_7`, `OnLeave -= method_18`, `OnPeaceChange -= method_13`, `BeingHitAction -= method_14`, `OnBulletNear -= method_16`, `OnSpottedByHit -= method_11`, `OnTriggerPressed -= method_12`, `OnGoalEnemyChanged -= method_10` e chama `base.Dispose()`. | **Vazamento em `CultistEventsClass`:** `GClass360.Dispose()` **não chama `CultistEventsClass.Dispose()`**, deixando `BotEventHandler.OnBeingHit += method_4` inscrito (e acumulado a cada 5 s em `CultistEventsClass.cs:83`). |
| `GClass361` (`GClass361.cs:128-132`) | Remove `Owner.Boss.OnFollowerStatusChange -= method_6`. | Limpo. |
| `GClass362` (`GClass362.cs:167-171`) | Remove `Owner.Boss.OnFollowerStatusChange -= method_7`. | Limpo. |

**Cérebros que se inscrevem em eventos (`+=`) e NÃO possuem `Dispose()`:**
1. **`GClass348` (`pmcBEAR`, `GClass348.cs:81, 83`) e `GClass350` (`pmcUSEC`, `GClass350.cs:81, 83`):** inscrevem `Singleton<BotEventHandler>.Instance.OnBeingHit += method_6` para **todos** os bots BEAR/USEC (sem nenhuma desinscrição em lugar algum) e `OnKill += method_7` quando `Owner.Boss.IamBoss` (só desinscrito se o próprio líder morrer em combate).
2. **`GClass310` (`arenaFighter`, `GClass310.cs:63`) e `GClass349` (`pmcBot`/`arenaFighterEvent`, `GClass349.cs:76`):** inscrevem `Singleton<BotEventHandler>.Instance.OnKill += method_6` quando `Owner.Boss.IamBoss`, sem `Dispose()` (só removem se o próprio líder for morto).
3. **`GClass341` (`followerGluharScout`, `GClass341.cs:105, 119`):** inscreve `gClass.OnScoutWannaAttack += method_8` no boss lógico `GClass435` do Gluhar e não remove ao morrer.
4. **`GClass344` (`followerKolontayAssault`, `GClass344.cs:86`):** inscreve `Owner.Memory.OnGoalEnemyChanged += method_6` sem `Dispose()` (impacto menor pois `Owner.Memory` tem o mesmo ciclo de vida do bot).
5. **`GClass339` (`GClass339.cs:110`) e `GClass340` (`GClass340.cs:93`):** inscrevem `Owner.BotFollower.OnBossFinded += method_7` (desinscrito no próprio callback `method_7` quando encontra o boss).

### 4.3. Quais camadas são condicionais e sob que condição?

Conferência completa das camadas condicionais (no registro em `Dictionary_0` ou no parâmetro `activeOnStart` de `method_0`):

1. **`GClass311` (`GClass311.cs:70-74`):** camada `13` (`Class105`, prio 25) registrada sob `if (withPursuit)`. Em `StandartBotBrain.cs:88`, `assaultGroup` recebe `withPursuit: true` → **sempre registrada**.
2. **`GClass348` (`GClass348.cs:64-68`), `GClass349` (`GClass349.cs:59-63`) e `GClass350` (`GClass350.cs:64-68`):** camada `13` (`Class105`, prio 25) registrada sob `if (withPursuit)`. Em `StandartBotBrain.cs:85, 155, 158`, todos os três recebem `withPursuit: false` → **nunca registrada no jogo base**.
3. **`GClass331` (`GClass331.cs:55-65`):** camada `2` (prio 60) usa `if (closePatrol)` para registrar `GClass52` (`followerBoarClose1`/`Close2`, `StandartBotBrain.cs:128`) ou `GClass53` (`followerBoar`, `StandartBotBrain.cs:124`).
4. **`GClass355` (`GClass355.cs:80-82`):** camada `18` (`GClass41` `PushAndSup`, prio 58) é sempre registrada em `Dictionary_0`, mas com **`activeOnStart = (owner.Profile.Info.Settings.BotDifficulty == BotDifficulty.hard)`** (e 20% de chance de ativar via `method_6` na 1ª baixa do grupo).
5. **`ExUsecBrainClass` (`ExUsecBrainClass.cs:156-161`):** camada `10` (`GClass81` `StationaryWS`, prioridade 75) nasce com `activeOnStart: Bool_0` (verdadeiro apenas se `TryFindClosests` achou arma fixa em `:139`); camada `17` (`GClass88` `GroupForce`, prioridade 95) nasce com `activeOnStart: false` (ativada quando um jogador entra numa zona `AIPlaceInfoLogicExUsecAttack` em `method_15`).
6. **`GClass324` (`GClass324.cs:88-89`):** camada `5` (`Class102` `MarksmanTarget`, prio 70) nasce com `activeOnStart: false` (controlada por `SetCanAttack(bool)`).
7. **`GClass360` (`GClass360.cs:109-110, 119-120`):** camada `10` (`GClass62` `Assault Building`, prio 100) e camada `13` (`GClass155` `Sectantova`, prio 75) nascem com `activeOnStart: false` (ativadas por `method_15()` e `ActivateMelee()`, respectivamente).
8. **`GClass362` (`GClass362.cs:76-77`):** camada `1` (`GClass151` `LeaveMap`, prio 150) nasce com `activeOnStart: false` (ativada por 120 s em `method_8()` quando o Priest adquire `GoalEnemy`).
9. **Falso positivo da tabela `00a` em `GClass310`:** a tabela `00a` não marcou camada condicional em `GClass310`, o que está correto (o `if (Owner.Boss.IamBoss)` em `GClass310.cs:60` envolve apenas `OnKill += method_6`).

### 4.4. `EventsPriority` de cada cérebro: quais ganham camadas de evento, e de quais tipos?

`BaseBrain.method_5` (`BaseBrain.cs:82-118`) cria até 6 camadas de evento conforme os pesos `> 0` do `GClass671(Khorovod[503], ForceAttack[501], ForcePersuit[502], FollowPlayer[504], HalloweenHide[506], GoToGenerator[507])`:

| Retorno de `EventsPriority()` (`Khorovod, ForceAttack, ForcePersuit, FollowPlayer, HalloweenHide, GoToGenerator`) | Camadas de evento criadas | Cérebros que usam esta configuração |
|---|---|---|
| **`null`** | **Nenhuma** (`method_5` ignora o `if (gClass != null)`) | `GClass354` (`shooterBTR`). |
| **`(-1, -1, -1, -1, -1, -1)`** | **Nenhuma** (todos `<= 0`) | **9 cérebros:** `GClass321` (`bossZryachiy`), `GClass324` (`infected*`), `GClass335` (`followerZryachiy`), `GClass336` (`gifter`), `GClass347` (`peacefullZryachiyEvent`), `GClass351` (`ravangeZryachiyEvent`), `GClass352` (`sectantPriestEvent`), `GClass353` (`sectantOni`), `GClass363` (`sectantPrizrak`). |
| **`(-1, -1, -1, 40, -1, -1)`** | **504** (`FollowPlayer`=40) | `GClass313` (`bossBoarSniper`). |
| **`(-1, -1, -1, 76, -1, -1)`** | **504** (`FollowPlayer`=76) | `GClass322` (`cursedAssault`). |
| **`(-1, -1, -1, 40, 26, -1)`** | **504** (40), **506** (`HalloweenHide`=26, `activeOnStart: true`) | `GClass346` (`marksman`). |
| **`(-1, -1, 45, 76, -1, -1)`** | **502** (`ForcePersuit`=45), **504** (`FollowPlayer`=76) | `GClass319` (`bossTagilla`, `infectedTagilla`). |
| **`(-1, 75, 45, -1, -1, -1)`** | **501** (`ForceAttack`=75), **502** (`ForcePersuit`=45) | `GClass316` (`bossPartisan`). |
| **`(-1, 120, 55, -1, -1, -1)`** | **501** (120), **502** (55) | `GClass360` (`sectantWarrior`). |
| **`(-1, 125, 55, -1, -1, -1)`** | **501** (125), **502** (55) | `GClass361` (`sectantPredvestnik`), `GClass362` (`sectantPriest`). |
| **`(-1, 67, 45, 74, -1, -1)`** | **501** (67), **502** (45), **504** (74) | `GClass334` (`followerTagilla`), `GClass344` (`followerKolontayAssault`). |
| **`(-1, 67, 48, 74, -1, -1)`** | **501** (67), **502** (48), **504** (74) | `GClass345` (`followerKolontaySecurity`). |
| **`(-1, 75, 45, 76, -1, -1)`** | **501** (75), **502** (45), **504** (76) | **10 cérebros:** `GClass312` (`bossBoar`), `GClass314` (`bossBully`), `GClass320` (`bossTest`), `GClass329` (`followerBigPipe`), `GClass330` (`followerBirdEye`), `GClass331` (`followerBoar*`), `GClass338` (`bossGluhar`), `GClass343` (`bossKolontay`), `GClass357` (`bossKojaniy`). |
| **`(-1, 75, 53, 76, -1, -1)`** | **501** (75), **502** (53), **504** (76) | `GClass339` (`followerGluharAssault`). |
| **`(-1, 75, 55, 76, -1, -1)`** | **501** (75), **502** (55), **504** (76) | **10 cérebros:** `BossKnightBrainClass` (`bossKnight`), `BossKojaniyBrainClass` (`followerKojaniy`), `GClass317` (`bossSanitar`), `GClass325` (`crazyAssaultEvent`), `GClass332` (`followerBully`), `GClass333` (`followerSanitar`), `GClass340` (`followerGluharSecurity`), `GClass341` (`followerGluharScout`), `GClass348` (`pmcBEAR`), `GClass350` (`pmcUSEC`). |
| **`(77, -1, 45, 76, -1, -1)`** | **503** (`Khorovod`=77), **502** (45), **504** (76) | `GClass315` (`bossKillaAgro`), `GClass318` (`bossTagillaAgro`), `GClass364` (`tagillaHelperAgro`). |
| **`(77, 75, 55, 76, -1, -1)`** | **503** (77), **501** (75), **502** (55), **504** (76) | `GClass310` (`arenaFighter`). |
| **`(-1, 75, 55, 76, 56, -1)`** | **501** (75), **502** (55), **504** (76), **506** (56, `activeOnStart: true`) | `GClass349` (`pmcBot`, `arenaFighterEvent`). |
| **`(-1, 85, 45, 86, 27, -1)`** | **501** (85), **502** (45), **504** (86), **506** (27, `activeOnStart: true`) | `ExUsecBrainClass` (`exUsec`). |
| **`(77, -1, 55, 76, -1, 76)`** | **503** (77), **502** (55), **504** (76), **507** (`GoToGenerator`=76) | `GClass342` (`bossKilla`). |
| **`(77, 55, 50, 76, 52, 76)`** | **Todas as 6:** **503** (77), **501** (55), **502** (50), **504** (76), **506** (52, `activeOnStart: true`), **507** (76) | `GClass355` (`assault`, `assaultTutorial`, `default`). |
| **`(77, 75, 55, 76, 47, 76)`** | **Todas as 6:** **503** (77), **501** (75), **502** (55), **504** (76), **506** (47, `activeOnStart: true`), **507** (76) | `GClass311` (`assaultGroup`). |

### 4.5. Por que existem dois cérebros com `ShortName` `None` e dois com `PMC`? Quais são e para quais papéis?

- **Dois cérebros com `ShortName` `None` na tabela `00a`:**
  1. **`GClass324` (`InfectedLayersStrategy`, `GClass324.cs:171-180`):** atende `infectedAssault`, `infectedPmc`, `infectedCivil` e `infectedLaborant` (`StandartBotBrain.cs:185-190`). Não retorna `None` em tempo de execução; faz `switch (Gclass98_0.CurrentZombieMode)` retornando `"InfectedSlow"`, `"InfectedFast"`, `"InfectedShooting"` ou `"Zombie[?]"`. Apareceu como `None` na tabela `00a` porque o script gerador buscava apenas `ShortName() => "..."` ou `return "..."` direto.
  2. **`GClass331` (`FollowerBoarLayersStrategy`, `GClass331.cs:70-73`):** atende `followerBoar` (`closePatrol: false`, `StandartBotBrain.cs:124`) e `followerBoarClose1`/`followerBoarClose2` (`closePatrol: true`, `StandartBotBrain.cs:128`). Retorna o campo `String_0`, que vale `"FlBoarCl"` ou `"FlBoarSt"` (`GClass331.cs:57, 62`).
- **Dois cérebros com `ShortName` `"PMC"`:**
  1. **`GClass311` (`AssaultGroupLayersStrategy`, `GClass311.cs:90-93`):** usado por `WildSpawnType.assaultGroup` (`StandartBotBrain.cs:87-89`) com `withPursuit: true` (13 camadas, incluindo `GClass141` `Request`, e todas as 6 camadas de evento).
  2. **`GClass349` (`PmcLayersStrategy`, `GClass349.cs:102-105`):** usado por `WildSpawnType.pmcBot` (Raiders) e `WildSpawnType.arenaFighterEvent` (Bloodhounds) (`StandartBotBrain.cs:84-86`) com `withPursuit: false` (11 camadas ativas, sem `GClass141` `Request`, mais inscrição `OnKill += method_6` para o líder).

### 4.6. Algum cérebro tem lógica fora do padrão (campos estáticos, eventos, temporizadores, chamadas a sistemas externos)?

1. **Comunicação inter-grupos de Rogues e Knight (`GClass326.cs:17-64`):** `BossKnightBrainClass` e `ExUsecBrainClass` herdam `GClass326`, que assina `Bots.OnBotAdd` e `botsGroup.OnReportEnemy` de todos os grupos cujo boss seja `exUsec` ou `bossKnight`, sincronizando a posição de inimigos (`EEnemyPartVisibleType.Sence`) entre esquadrões independentes.
2. **Controle direto da torre do veículo BTR (`GClass354.cs:23-90`):** torna o bot imune a dano (`SetDamageCoeff(0f)`), registra-se em `BTRControllerClass.Instance.RegisterBotShooterBTR(Owner)` e escreve diretamente `btrVehicle.BTRTurret.targetPosition` a cada frame em `ManualUpdate()`.
3. **Subcontrolador `CultistEventsClass` em `GClass360` (`GClass360.cs:129, 200`; `CultistEventsClass.cs:1-92`):** monitora jogadores com amuleto cultista (`FindCultistAmulet()`) e acumula inscrições repetidas em `BotEventHandler.OnBeingHit` a cada 5 s.
4. **Integração com `BotsMinotaurLabirint` (`GClass318.cs:34, 54`, `GClass364.cs:34`, `GClass315.cs:43, 57`):** `GClass318` e `GClass364` inicializam o controlador `BotsMinotaurLabirint.Init(owner, Owner.BotsController)` no construtor (`:34` nos dois); `GClass318` reporta `TagillaDeath(Owner)` em `OnIPlayerDeadOrUnspawn` (`:54`). `GClass315` **não chama `Init`**: só lê `BotsMinotaurLabirint.ControlPosition` (`:57`) e usa `GClass25(10f, method_6)` (`:43`) para detectar, a cada 10 s, jogadores com inventário aberto (`IsInventoryOpen()`) a ≤ 2 m da posição (`:81-84`). *(Corrigido na checagem de 2026-11-01: o texto original dizia que os três cérebros chamavam `Init`.)*
5. **Teleporte posicional no spawn (`GClass324.cs:97, 116-148` e `GClass352.cs:40-48`):** `GClass324` executa teleporte síncrono no spawn via `method_6(nearestPursuitCenter)` no construtor para posicionar o infectado em abrigo válido longe do centro de perseguição e dos jogadores humanos; `GClass352` teleporta o sacerdote do evento de Halloween para `TargetCircle.CastPoints` já no construtor.
6. **Cache de minas/tripwires (`GClass316.cs:111-113`):** só o cérebro do Partisan (`GClass316`) chama `Owner.MinesData.CacheAllInRadius(GoalEnemy.CurrPosition, 50f)`, com cooldown de 180 s, quando `OnGoalEnemyChanged` dispara (`:97`, desinscrito em `:125`). A camada `PrtStalk` (`GClass130.cs:210`) também chama. *(Corrigido na checagem de 2026-11-01: o texto original incluía `GClass361` e `GClass362`, que não chamam `CacheAllInRadius`; as linhas citadas eram de outro código.)*
7. **Mutação dinâmica de prioridade de camada (`GClass341.cs:142, 156, 198`):** o Scout do Gluhar chama `Gclass68_0.SetPriority(71)` / `SetPriority(60)` a cada 2 s conforme a distância ao seguidor `Assault` (`< 30 m`).

---

## 5. Divergências encontradas na tabela `00a` e em outros documentos

1. **`GClass315` (`00a-tabela-cerebros-camadas.md`):** a tabela `00a` lista apenas 6 camadas para `GClass315` (`bossKillaAgro`), omitindo a **7ª camada (ID `3`, `GClass135` `PatrolFollower`, prioridade 0, `activeOnStart: true`)**, instanciada em `GClass315.cs:56` e registrada em `GClass315.cs:67` (`method_0(3, layer3, activeOnStart: true)`).
2. **`GClass360` (`00a-tabela-cerebros-camadas.md`):** a tabela `00a` lista apenas 9 camadas para `GClass360` (`sectantWarrior`), omitindo a **10ª camada (ID `10`, `GClass62` `Assault Building`, prioridade 100, `activeOnStart: false`)**, instanciada e registrada em `GClass360.cs:109-110` (`GClass62 layer4 = new GClass62(owner, 100); method_0(10, layer4, activeOnStart: false);`).
3. **`ShortName` `None` em `GClass324` e `GClass331` (`00a-tabela-cerebros-camadas.md`):** ambos têm `ShortName` válido em execução (`GClass324` retorna `"InfectedSlow"`/`"InfectedFast"`/`"InfectedShooting"`/`"Zombie[?]"` via `switch`; `GClass331` retorna `"FlBoarCl"` ou `"FlBoarSt"` via campo `String_0`).

---

## 6. Hipóteses abertas

- **⚠️ HIPÓTESE 1 (`GClass341.cs:142, 156, 198` — `SetPriority` sem reordenação de `List_0`):** `GClass341` chama `Gclass68_0.SetPriority(71)` e `SetPriority(60)`, que apenas atribui o campo `Priority` em `AICoreLayerClass<T>` sem reordenar `AICoreStrategyAbstractClass<T>.List_0` (`AICoreStrategyAbstractClass-1.cs:172-192` só ordena `List_0` dentro de `method_4` quando uma camada é ativada). É provável que a mudança de prioridade do Scout do Gluhar só surta efeito prático quando alguma camada de evento (`501`–`504`) for ativada depois, ou que seja um bug silencioso da BSG onde `GClass68` continua na posição original (abaixo de `GClass90`, prio 66) em `List_0`.
- **⚠️ HIPÓTESE 2 (`GClass361.cs:37, 96-126` — cópia inacabada de `GClass362`):** `GClass361` (`SectantPredvestnik`) parece ter sido copiado de `GClass362` (`SectantPriest`), trocando `GClass151` por `GClass147` (`activeOnStart: true`) e removendo `Bool_0 = true` de `method_7`, mas esquecendo de remover `method_1(1)` em `method_7` e todo o `method_8()` em `ManualUpdate()`.

---

## 7. Checklist de cobertura

Resultado de `python -I mods/TRL-Cortex/scripts/checar_cobertura.py mods/TRL-Cortex/docs/EFT-NUCLEO/N09-cerebros.md mods/TRL-Cortex/docs/EFT-NUCLEO/N09-inventario-membros.md N09 --sem-const`:

- **Arquivos `.cs`:** 50 / 50 cobertos (0 faltando)
- **Tipos:** 57 / 57 cobertos (0 faltando)
- **Membros (`--sem-const`):** 275 / 275 cobertos (0 faltando)
- **Frases-padrão repetidas (5+ vezes):** 0


---

## 8. Autoconferência

Conferência exata de todos os 10 cérebros que sobrescrevem ManualUpdate e dos 13 que sobrescrevem Dispose no IL descompilado do Escape From Tarkov (conforme §11.6 do briefing):

### 8.1. ManualUpdate (10 cérebros)

| # | Tipo::método — conferido — arquivo:linha — Linha de código exata |
|---|---|
| 1 | ExUsecBrainClass::ManualUpdate — conferido — ExUsecBrainClass.cs:189-196 — base.ManualUpdate(); method_16(); method_19(); method_23(); method_20(); |
| 2 | GClass315::ManualUpdate — conferido — GClass315.cs:70-74 — Gclass25_0.Update(); base.ManualUpdate(); |
| 3 | GClass316::ManualUpdate — conferido — GClass316.cs:104-107 — base.ManualUpdate(); |
| 4 | GClass324::ManualUpdate — conferido — GClass324.cs:102-114 — base.ManualUpdate(); if (EzombieMode_0 != GClass98.EZombieMode.Shooting) { Item item = Owner.GetPlayer.HandsController.Item; Item containedItem = Owner.GetPlayer.InventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.Scabbard).ContainedItem; if (item != containedItem) { Owner.WeaponManager.Selector.ChangeToMelee(); } } |
| 5 | GClass330::ManualUpdate — conferido — GClass330.cs:62-65 — base.ManualUpdate(); |
| 6 | GClass341::ManualUpdate — conferido — GClass341.cs:83-90 — if (Float_2 < Time.time) { Float_2 = Time.time + 2f; method_11(); } |
| 7 | GClass354::ManualUpdate — conferido — GClass354.cs:59-90 — if (Bool_0) { return; } method_6(); base.ManualUpdate(); BTRControllerClass instance = BTRControllerClass.Instance; if (instance == null) { return; } if (instance.BtrVehicle == null) { Bool_0 = true; return; } BTRVehicle btrVehicle = instance.BtrVehicle; EnemyInfo goalEnemy = Owner.Memory.GoalEnemy; if (goalEnemy != null) { if (goalEnemy.IsVisible) { btrVehicle.BTRTurret.targetPosition = goalEnemy.Person.PlayerBones.Head.position; } } else { btrVehicle.BTRTurret.targetPosition = Vector3.zero; } |
| 8 | GClass360::ManualUpdate — conferido — GClass360.cs:184-202 — if (Bool_0 && Float_2 < Time.time) { Bool_0 = false; SetAttackWithDelay(0f); } if (Float_1 < Time.time) { Float_1 = Time.time + 2f; method_6(); } if (IsCurShootAndRun() && Time.time - Float_4 > 30f && TryChangeToMelee()) { Gclass153_0.SetRavangeMode(); } CultistEventsClass.ManualUpdate(); base.ManualUpdate(); |
| 9 | GClass361::ManualUpdate — conferido — GClass361.cs:72-76 — method_8(); base.ManualUpdate(); |
| 10 | GClass362::ManualUpdate — conferido — GClass362.cs:99-108 — method_9(); if (Float_1 < Time.time) { Float_1 = Time.time + 2f; method_6(); } base.ManualUpdate(); |

### 8.2. Dispose (13 cérebros)

| # | Tipo::método — conferido — arquivo:linha — Linha de código exata |
|---|---|
| 1 | ExUsecBrainClass::Dispose — conferido — ExUsecBrainClass.cs:439-447 — method_27(); Singleton<BotEventHandler>.Instance.OnBeingHit -= method_17; Owner.GetPlayer.BeingHitAction -= method_26; BotHearingSensor hearingSensor = Owner.HearingSensor; hearingSensor.OnEnemySounHearded = (GDelegate7)Delegate.Remove(hearingSensor.OnEnemySounHearded, new GDelegate7(method_18)); base.Dispose(); |
| 2 | GClass316::Dispose — conferido — GClass316.cs:123-127 — Owner.Memory.OnGoalEnemyChanged -= method_6; base.Dispose(); |
| 3 | GClass318::Dispose — conferido — GClass318.cs:57-61 — Owner.GetPlayer.OnIPlayerDeadOrUnspawn -= method_6; base.Dispose(); |
| 4 | GClass324::Dispose — conferido — GClass324.cs:199-203 — Owner.GameEventsData.HalloweenGameEvent.OnCallAction -= method_7; base.Dispose(); |
| 5 | GClass336::Dispose — conferido — GClass336.cs:111-116 — base.Dispose(); Owner.ItemTaker.OnItemTaken -= method_6; Singleton<BotEventHandler>.Instance.OnKill -= method_7; |
| 6 | GClass343::Dispose — conferido — GClass343.cs:122-128 — Owner.Memory.OnGoalEnemyChanged -= method_8; Owner.WeaponManager.Melee.OnTryHit -= method_6; Owner.GetPlayer.BeingHitAction -= method_9; base.Dispose(); |
| 7 | GClass345::Dispose — conferido — GClass345.cs:90-94 — Owner.Memory.OnGoalEnemyChanged -= method_6; base.Dispose(); |
| 8 | GClass347::Dispose — conferido — GClass347.cs:71-75 — base.Dispose(); Singleton<BotEventHandler>.Instance.OnKill -= method_6; |
| 9 | GClass352::Dispose — conferido — GClass352.cs:56-60 — Owner.BotsGroup.OnMemberRemove -= method_6; base.Dispose(); |
| 10 | GClass355::Dispose — conferido — GClass355.cs:113-117 — Owner.BotsGroup.OnMemberRemove -= method_6; base.Dispose(); |
| 11 | GClass360::Dispose — conferido — GClass360.cs:318-353 — try { if (Gclass448_0 != null && Gclass448_0.Owner != null) { Gclass448_0.Owner.GetPlayer.HealthController.DiedEvent -= method_7; if (Gclass448_0.Owner.LeaveData != null) { Gclass448_0.Owner.LeaveData.OnLeave -= method_18; } } } catch (Exception) { } try { Owner.Memory.OnPeaceChange -= method_13; Owner.GetPlayer.GetPlayer.BeingHitAction -= method_14; Owner.Memory.OnBulletNear -= method_16; Owner.Memory.OnSpottedByHit -= method_11; Owner.ShootData.OnTriggerPressed -= method_12; Owner.Memory.OnGoalEnemyChanged -= method_10; } catch (Exception) { } try { base.Dispose(); } catch (Exception) { } |
| 12 | GClass361::Dispose — conferido — GClass361.cs:128-132 — Owner.Boss.OnFollowerStatusChange -= method_6; base.Dispose(); |
| 13 | GClass362::Dispose — conferido — GClass362.cs:167-171 — Owner.Boss.OnFollowerStatusChange -= method_7; base.Dispose(); |

*(Nota: BossKnightBrainClass herda o Dispose() da classe mãe GClass326.cs:49-64: Singleton<BotEventHandler>.Instance.OnBeingHit -= method_8; Singleton<IBotGame>.Instance.BotsController.Bots.OnBotAdd -= method_7; foreach (BotsGroup item in HashSet_0) { item.OnReportEnemy -= method_9; } base.Dispose();)*

---

## 9. Gatilhos reconferidos

Reconferência sistemática de todos os 139 métodos dos cérebros documentados no catálogo contra as instruções de chamada do IL descompilado do EFT (`bash scripts/il-index.sh callers '<Tipo>::<método>'`):

| # | Tipo::método | Chamador real (il-index / código EFT) | Status | Detalhes do gatilho |
|---|---|---|---|---|
| 1 | `BossKnightBrainClass::ForceRecalcShootPos` | `call      GClass440::method_5(Int32)` | ok | (`BossKnightBrainClass |
| 2 | `BossKojaniyBrainClass::SetBossKojaniy` | `callvirt  GClass446::SetLogicToFollower(BossKojaniyBrainClass)` | ok | (`BossKojaniyBrainClass |
| 3 | `BossKojaniyBrainClass::SetCorePosition` | `GClass445.SetFollowersPositions (via GClass356)` | ok | (`BossKojaniyBrainClass |
| 4 | `ExUsecBrainClass::Bool_1` | `AICore loop / base virtual` | ok | (`ExUsecBrainClass |
| 5 | `ExUsecBrainClass::ManualUpdate` | `AICore loop / base virtual` | ok | (`ExUsecBrainClass |
| 6 | `ExUsecBrainClass::method_11` | `call      ExUsecBrainClass::.ctor(BotOwner)` | ok | (`ExUsecBrainClass |
| 7 | `ExUsecBrainClass::method_12` | `ldftn     ExUsecBrainClass::method_11(); ldftn     ExUsecBrainClass::method_27()` | ok | (`ExUsecBrainClass |
| 8 | `ExUsecBrainClass::method_13` | `ldftn     ExUsecBrainClass::method_11(); ldftn     ExUsecBrainClass::method_27()` | ok | (`ExUsecBrainClass |
| 9 | `ExUsecBrainClass::method_14` | `call      ExUsecBrainClass::method_12(IPlayer); call      ExUsecBrainClass::method_13(Player)` | ok | (`ExUsecBrainClass |
| 10 | `ExUsecBrainClass::method_15` | `ldftn     ExUsecBrainClass::method_11(); ldftn     ExUsecBrainClass::method_27()` | ok | (`ExUsecBrainClass |
| 11 | `ExUsecBrainClass::method_16` | `call      ExUsecBrainClass::ManualUpdate()` | ok | (`ExUsecBrainClass |
| 12 | `ExUsecBrainClass::method_17` | `ldftn     ExUsecBrainClass::.ctor(BotOwner); ldftn     ExUsecBrainClass::Dispose()` | ok | (`ExUsecBrainClass |
| 13 | `ExUsecBrainClass::method_18` | `ldftn     ExUsecBrainClass::.ctor(BotOwner); ldftn     ExUsecBrainClass::Dispose()` | ok | (`ExUsecBrainClass |
| 14 | `ExUsecBrainClass::method_19` | `call      ExUsecBrainClass::ManualUpdate()` | ok | (`ExUsecBrainClass |
| 15 | `ExUsecBrainClass::method_20` | `call      ExUsecBrainClass::ManualUpdate()` | ok | (`ExUsecBrainClass |
| 16 | `ExUsecBrainClass::method_21` | `call      ExUsecBrainClass::method_20()` | ok | (`ExUsecBrainClass |
| 17 | `ExUsecBrainClass::method_22` | `call      ExUsecBrainClass::method_20()` | ok | (`ExUsecBrainClass |
| 18 | `ExUsecBrainClass::method_23` | `call      ExUsecBrainClass::ManualUpdate()` | ok | (`ExUsecBrainClass |
| 19 | `ExUsecBrainClass::method_24` | `call      ExUsecBrainClass::method_19(); call      ExUsecBrainClass::method_23()  x2; call      ExUsecBrainClass::method_25()  x2` | ok | (`ExUsecBrainClass |
| 20 | `ExUsecBrainClass::method_25` | `call      ExUsecBrainClass::method_18(Vector3,Single,AISoundType); call      ExUsecBrainClass::method_26(DamageInfoStruct,EBodyPart,Single)` | ok | (`ExUsecBrainClass |
| 21 | `ExUsecBrainClass::method_26` | `ldftn     ExUsecBrainClass::.ctor(BotOwner); ldftn     ExUsecBrainClass::Dispose()` | ok | (`ExUsecBrainClass |
| 22 | `ExUsecBrainClass::Dispose` | `AICore loop / base virtual` | ok | (`ExUsecBrainClass |
| 23 | `ExUsecBrainClass::method_27` | `call      ExUsecBrainClass::Dispose()` | ok | (`ExUsecBrainClass |
| 24 | `ExUsecBrainClass::Class233` | `AICore loop / base virtual` | ok | (`ExUsecBrainClass |
| 25 | `ExUsecBrainClass::method_0` | `AICore loop / base virtual` | ok | (`ExUsecBrainClass |
| 26 | `ExUsecBrainClass::Class234` | `AICore loop / base virtual` | ok | (`ExUsecBrainClass |
| 27 | `ExUsecBrainClass::enemyInfo` | `AICore loop / base virtual` | ok | (`ExUsecBrainClass |
| 28 | `ExUsecBrainClass::method_0` | `AICore loop / base virtual` | ok | (`ExUsecBrainClass |
| 29 | `GClass310::method_6` | `ldftn     GClass310::.ctor(BotOwner); ldftn     GClass310::method_6(IPlayer,IPlayer)` | ok | (`GClass310 |
| 30 | `GClass315::Vector3_0` | `AICore loop / base virtual` | ok | (`GClass315 |
| 31 | `GClass315::ManualUpdate` | `AICore loop / base virtual` | ok | (`GClass315 |
| 32 | `GClass315::method_6` | `ldftn     GClass315::.ctor(BotOwner)` | ok | (`GClass315 |
| 33 | `GClass316::ManualUpdate` | `AICore loop / base virtual` | ok | (`GClass316 |
| 34 | `GClass316::method_6` | `ldftn     GClass316::.ctor(BotOwner); ldftn     GClass316::Dispose()` | ok | (`GClass316 |
| 35 | `GClass316::method_7` | `(nenhum - método vazio de desenvolvimento)` | ok | (`GClass316 |
| 36 | `GClass316::Dispose` | `AICore loop / base virtual` | ok | (`GClass316 |
| 37 | `GClass316::Class231` | `AICore loop / base virtual` | ok | (`GClass316 |
| 38 | `GClass316::class231_0` | `AICore loop / base virtual` | ok | (`GClass316 |
| 39 | `GClass316::method_0` | `AICore loop / base virtual` | ok | (`GClass316 |
| 40 | `GClass317::ForceRecalcShootPos` | `call      BossLogicClass::method_4(Int32)` | ok | (`GClass317 |
| 41 | `GClass318::method_6` | `ldftn     GClass318::.ctor(BotOwner); ldftn     GClass318::Dispose()` | ok | (`GClass318 |
| 42 | `GClass318::Dispose` | `AICore loop / base virtual` | ok | (`GClass318 |
| 43 | `GClass324::EzombieMode_0` | `AICore loop / base virtual` | ok | (`GClass324 |
| 44 | `GClass324::CurrentZombieMode` | `AICore loop / base virtual` | ok | (`GClass324 |
| 45 | `GClass324::ManualUpdate` | `AICore loop / base virtual` | ok | (`GClass324 |
| 46 | `GClass324::method_6` | `call      GClass324::.ctor(BotOwner)` | corrigido | Corrigido de RunDelayed(2f, method_6) para chamada direta no construtor síncrono GClass324.cs:97 |
| 47 | `GClass324::GetZombieModeByDifficulty` | `call      GClass324::.ctor(BotOwner); call      GClass467::method_1()` | ok | (`GClass324 |
| 48 | `GClass324::method_7` | `ldftn     GClass324::.ctor(BotOwner); ldftn     GClass324::Dispose()` | ok | (`GClass324 |
| 49 | `GClass324::SetCanAttack` | `callvirt  GClass673::method_0()` | ok | (`GClass324 |
| 50 | `GClass324::Dispose` | `AICore loop / base virtual` | ok | (`GClass324 |
| 51 | `GClass324::method_0` | `AICore loop / base virtual` | ok | (`GClass324 |
| 52 | `GClass324::method_1` | `AICore loop / base virtual` | ok | (`GClass324 |
| 53 | `GClass330::ManualUpdate` | `AICore loop / base virtual` | ok | (`GClass330 |
| 54 | `GClass333::ForceRecalcShootPos` | `call      BossLogicClass::method_4(Int32); call      GClass440::method_5(Int32)` | ok | (`GClass333 |
| 55 | `GClass333::SetBossSanitar` | `callvirt  BossLogicClass::method_6(BotOwner,FollowerStatusChange)  x2` | ok | (`GClass333 |
| 56 | `GClass336::method_6` | `ldftn     GClass336::.ctor(BotOwner); ldftn     GClass336::Dispose()` | ok | (`GClass336 |
| 57 | `GClass336::method_7` | `ldftn     GClass336::.ctor(BotOwner); ldftn     GClass336::Dispose(); ldftn     GClass336::method_7(IPlayer,IPlayer)` | ok | (`GClass336 |
| 58 | `GClass336::Dispose` | `AICore loop / base virtual` | ok | (`GClass336 |
| 59 | `GClass339::SetBoss` | `GClass447/GClass448 (via GClass337/GClass359)` | ok | (`GClass339 |
| 60 | `GClass339::method_6` | `call      GClass339::.ctor(BotOwner)` | ok | (`GClass339 |
| 61 | `GClass339::method_7` | `ldftn     GClass339::method_6(); ldftn     GClass339::method_7(IBossToFollow)` | ok | (`GClass339 |
| 62 | `GClass340::SetBoss` | `GClass447/GClass448 (via GClass337/GClass359)` | ok | (`GClass340 |
| 63 | `GClass340::method_6` | `call      GClass340::.ctor(BotOwner)` | ok | (`GClass340 |
| 64 | `GClass340::method_7` | `ldftn     GClass340::method_6(); ldftn     GClass340::method_7(IBossToFollow)` | ok | (`GClass340 |
| 65 | `GClass341::Float_0` | `AICore loop / base virtual` | ok | (`GClass341 |
| 66 | `GClass341::ManualUpdate` | `AICore loop / base virtual` | ok | (`GClass341 |
| 67 | `GClass341::method_6` | `call      GClass341::.ctor(BotOwner)` | ok | (`GClass341 |
| 68 | `GClass341::method_7` | `call      GClass341::method_6(); call      GClass341::method_9(IBossToFollow)` | ok | (`GClass341 |
| 69 | `GClass341::method_8` | `ldftn     GClass341::method_7(IBossToFollow)` | ok | (`GClass341 |
| 70 | `GClass341::method_9` | `ldftn     GClass341::method_6(); ldftn     GClass341::method_9(IBossToFollow)` | ok | (`GClass341 |
| 71 | `GClass341::method_10` | `call      GClass341::method_8(BotOwner)` | ok | (`GClass341 |
| 72 | `GClass341::method_11` | `call      GClass341::ManualUpdate()` | ok | (`GClass341 |
| 73 | `GClass343::method_6` | `ldftn     GClass343::.ctor(BotOwner); ldftn     GClass343::Dispose()` | ok | (`GClass343 |
| 74 | `GClass343::method_7` | `call      GClass343::method_6(BotOwner)` | ok | (`GClass343 |
| 75 | `GClass343::method_8` | `ldftn     GClass343::.ctor(BotOwner); ldftn     GClass343::Dispose()` | ok | (`GClass343 |
| 76 | `GClass343::method_9` | `ldftn     GClass343::.ctor(BotOwner); ldftn     GClass343::Dispose()` | ok | (`GClass343 |
| 77 | `GClass343::Dispose` | `AICore loop / base virtual` | ok | (`GClass343 |
| 78 | `GClass343::Class235` | `AICore loop / base virtual` | ok | (`GClass343 |
| 79 | `GClass344::method_6` | `ldftn     GClass344::.ctor(BotOwner)` | ok | (`GClass344 |
| 80 | `GClass344::method_7` | `call      GClass344::method_6(BotOwner)` | ok | (`GClass344 |
| 81 | `GClass344::SetProtect` | `call      GClass344::.ctor(BotOwner); callvirt  GClass441::MyAssaultCheckProtect(Boolean)` | ok | (`GClass344 |
| 82 | `GClass345::method_6` | `ldftn     GClass345::.ctor(BotOwner); ldftn     GClass345::Dispose()` | ok | (`GClass345 |
| 83 | `GClass345::Dispose` | `AICore loop / base virtual` | ok | (`GClass345 |
| 84 | `GClass347::method_6` | `ldftn     GClass347::.ctor(BotOwner); ldftn     GClass347::Dispose(); ldftn     GClass347::method_6(IPlayer,IPlayer)` | ok | (`GClass347 |
| 85 | `GClass347::Dispose` | `AICore loop / base virtual` | ok | (`GClass347 |
| 86 | `GClass348::method_6` | `ldftn     GClass348::.ctor(BotOwner,Boolean)` | ok | (`GClass348 |
| 87 | `GClass348::method_7` | `ldftn     GClass348::.ctor(BotOwner,Boolean); ldftn     GClass348::method_7(IPlayer,IPlayer)` | ok | (`GClass348 |
| 88 | `GClass349::method_6` | `ldftn     GClass349::.ctor(BotOwner,Boolean); ldftn     GClass349::method_6(IPlayer,IPlayer)` | ok | (`GClass349 |
| 89 | `GClass350::method_6` | `ldftn     GClass350::.ctor(BotOwner,Boolean)` | ok | (`GClass350 |
| 90 | `GClass350::method_7` | `ldftn     GClass350::.ctor(BotOwner,Boolean); ldftn     GClass350::method_7(IPlayer,IPlayer)` | ok | (`GClass350 |
| 91 | `GClass352::method_6` | `ldftn     GClass352::.ctor(BotOwner); ldftn     GClass352::Dispose()` | ok | (`GClass352 |
| 92 | `GClass352::Dispose` | `AICore loop / base virtual` | ok | (`GClass352 |
| 93 | `GClass354::method_6` | `call      GClass354::ManualUpdate()` | ok | (`GClass354 |
| 94 | `GClass354::method_7` | `(nenhum - método órfão no IL)` | ok | (`GClass354 |
| 95 | `GClass354::ManualUpdate` | `AICore loop / base virtual` | ok | (`GClass354 |
| 96 | `GClass355::method_6` | `ldftn     GClass355::.ctor(BotOwner); ldftn     GClass355::Dispose(); ldftn     GClass355::method_6(BotOwner)` | ok | (`GClass355 |
| 97 | `GClass355::Dispose` | `AICore loop / base virtual` | ok | (`GClass355 |
| 98 | `GClass357::SetCorePosition` | `GClass445.SetFollowersPositions (via GClass356)` | ok | (`GClass357 |
| 99 | `GClass360::SetCorePosition` | `GClass445.SetFollowersPositions (via GClass356)` | ok | (`GClass360 |
| 100 | `GClass360::IsCurShootAndRun` | `GClass155.GetDecision / GClass448.method_14` | ok | (`GClass360 |
| 101 | `GClass360::ActivateMelee` | `ldftn     GClass360::TryChangeToMelee()` | ok | (`GClass360 |
| 102 | `GClass360::Subscribe` | `call      GClass360::.ctor(BotOwner)` | ok | (`GClass360 |
| 103 | `GClass360::SetBoss` | `GClass447/GClass448 (via GClass337/GClass359)` | ok | (`GClass360 |
| 104 | `GClass360::SetAttackWithDelay` | `GClass448.method_10 / GClass360.method_7` | ok | (`GClass360 |
| 105 | `GClass360::ManualUpdate` | `AICore loop / base virtual` | ok | (`GClass360 |
| 106 | `GClass360::TryChangeToMelee` | `GClass448.method_14 / GClass360.method_13` | ok | (`GClass360 |
| 107 | `GClass360::CanRunToEnemyWithShortPath` | `callvirt  GClass155::GetDecision()` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 108 | `GClass360::ReturnToSupportShoot` | `callvirt  GClass155::GetDecision()` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 109 | `GClass360::method_6` | `call      GClass360::ManualUpdate()` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 110 | `GClass360::method_7` | `ldftn     GClass360::Dispose(); ldftn     GClass360::SetBoss(GClass448)` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 111 | `GClass360::method_8` | `ldftn     GClass360::SetAttackWithDelay(Single)` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 112 | `GClass360::method_9` | `ldftn     GClass360::method_15()` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 113 | `GClass360::method_10` | `ldftn     GClass360::Dispose(); ldftn     GClass360::Subscribe()` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 114 | `GClass360::method_11` | `ldftn     GClass360::Dispose(); ldftn     GClass360::Subscribe()` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 115 | `GClass360::method_12` | `ldftn     GClass360::Dispose(); ldftn     GClass360::Subscribe()` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 116 | `GClass360::method_13` | `ldftn     GClass360::Dispose(); ldftn     GClass360::Subscribe()` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 117 | `GClass360::method_14` | `ldftn     GClass360::Dispose(); ldftn     GClass360::Subscribe()` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 118 | `GClass360::method_15` | `call      GClass360::method_11(Nullable<Vector3>); call      GClass360::method_16(BotOwner,IPlayer)` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 119 | `GClass360::method_16` | `ldftn     GClass360::Dispose(); ldftn     GClass360::Subscribe()` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 120 | `GClass360::method_17` | `call      GClass360::SetAttackWithDelay(Single); call      GClass360::TryChangeToMelee(); call      GClass360::method_15()` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 121 | `GClass360::method_18` | `ldftn     GClass360::Dispose(); ldftn     GClass360::SetBoss(GClass448)` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 122 | `GClass360::Dispose` | `AICore loop / base virtual` | ok | (`GClass360 |
| 123 | `GClass360::method_0` | `AICore loop / base virtual` | corrigido | Reconferido e corrigido conforme código real de GClass360.cs e callers do IL |
| 124 | `GClass361::ManualUpdate` | `AICore loop / base virtual` | ok | (`GClass361 |
| 125 | `GClass361::SetCorePosition` | `GClass445.SetFollowersPositions (via GClass356)` | ok | (`GClass361 |
| 126 | `GClass361::method_6` | `ldftn     GClass361::.ctor(BotOwner); ldftn     GClass361::Dispose()` | ok | (`GClass361 |
| 127 | `GClass361::method_7` | `call      GClass361::method_6(BotOwner,FollowerStatusChange)` | ok | (`GClass361 |
| 128 | `GClass361::method_8` | `call      GClass361::ManualUpdate()` | ok | (`GClass361 |
| 129 | `GClass361::Dispose` | `AICore loop / base virtual` | ok | (`GClass361 |
| 130 | `GClass362::ManualUpdate` | `AICore loop / base virtual` | ok | (`GClass362 |
| 131 | `GClass362::SetCorePosition` | `GClass445.SetFollowersPositions (via GClass356)` | ok | (`GClass362 |
| 132 | `GClass362::method_6` | `call      GClass362::ManualUpdate()` | ok | (`GClass362 |
| 133 | `GClass362::method_7` | `ldftn     GClass362::.ctor(BotOwner); ldftn     GClass362::Dispose()` | ok | (`GClass362 |
| 134 | `GClass362::method_8` | `call      GClass362::method_7(BotOwner,FollowerStatusChange)` | ok | (`GClass362 |
| 135 | `GClass362::method_9` | `call      GClass362::ManualUpdate()` | ok | (`GClass362 |
| 136 | `GClass362::Dispose` | `AICore loop / base virtual` | ok | (`GClass362 |
| 137 | `GClass362::method_0` | `AICore loop / base virtual` | ok | (`GClass362 |
| 138 | `GClass363::SetCorePosition` | `GClass445.SetFollowersPositions (via GClass356)` | ok | (`GClass363 |
| 139 | `GClass363::SetBoss` | `callvirt  GClass447::SetLogicToFollower(GClass363)` | ok | (`GClass363 |
