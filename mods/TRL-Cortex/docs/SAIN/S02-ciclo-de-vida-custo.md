---
title: SAIN — S02 — Ciclo de vida e custo
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude
---

# SAIN — S02 — Ciclo de vida e custo

> Fonte: `mods/SAIN/original` (caminhos relativos a essa pasta). Lista: [`S02-lista-arquivos.txt`](S02-lista-arquivos.txt). Inventário: [`S02-inventario-membros.md`](S02-inventario-membros.md) (40 arquivos, 5306 linhas, 55 tipos, 5 patches).

## 1. Resumo em linguagem simples

- **Como o SAIN se pendura no jogo:** cinco patches. O mais importante é um posfixo no **tick do mundo** do jogo (`GameWorld.DoWorldTick`), que roda **uma vez por frame**. Dali o SAIN atualiza, em sequência: cada jogador, os caches de som e **cada bot do SAIN**. Os raycasts em lote e a busca de caminho até cada inimigo rodam à parte, em corrotinas de 10 a 30 vezes por segundo.
- **Achado principal: o BotMeter nunca mediu o SAIN.** Os ganchos `sain_bot` e `sain_enemy` medem `BotComponent.LateUpdate` e `SAINEnemyController.LateUpdate`. No original **e** no fork, esses métodos estão **vazios**, com o corpo comentado. O trabalho real roda no tick do mundo e nas corrotinas, e nenhum gancho do medidor cobre isso. É a explicação mais provável para os 8 a 10 fps que o SAIN custa e que não apareciam nos métodos medidos (protocolo de teste, §13).
- **Cada peça do bot roda todo frame.** O SAIN tem um campo de intervalo por peça (`TickInterval`) e um teste `ShallTick`. Só uma peça usa o teste (a inclinação, `LeanClass`); as outras ~32 rodam a cada frame enquanto o bot está ativo. Cada uma limita o próprio custo, ou não, por dentro (S04 a S12).
- **O limite de IA por distância do original não economiza CPU.** `SAINAILimit` só calcula uma faixa (perto, longe, muito longe, Nárnia) e reduz o alcance de visão e de audição. Nenhuma peça deixa de rodar. Quem economiza é o **LOD do fork**, que pula as peças dos bots longe e fora de combate (§12).
- **Dois vazamentos dentro da raid:**
  - um jogador que morre sai do dicionário, mas **nunca** sai do conjunto `AlivePlayerArray`, que é percorrido todo frame. O conjunto só cresce até o fim da raid (o fork corrige);
  - os bots com cérebro sem camada do SAIN (os 16 do S01) **recebem o componente completo**. Pagam o custo do SAIN sem nunca usar uma camada dele.
- **Os raycasts em lote têm um problema de alcance.** Vários raios são criados com direção não normalizada e alcance 1. A Unity normaliza a direção no `Physics.Raycast` comum, mas não no `RaycastCommand` (o IL prova). O alcance real desses raios depende do código nativo e precisa de teste em jogo (§8.9).

## 2. Ganchos no jogo (patches)

Todos são posfixos e ficam sempre ligados (S01 §2).

### 2.1 Criação do mundo — `AddGameWorldPatch`

- `GetTargetMethod` (`SAIN/Patches/GameWorld/AddGameWorldPatch.cs:16-19`): `AccessTools.Method(typeof(GameWorldUnityTickListener), nameof(GameWorldUnityTickListener.Create))`, com `[PatchPostfix]`.
- `PatchPostfix` (`:22-51`):
  - sai no esconderijo (`HideoutGameWorld`) e no cliente do FIKA (S01 §5);
  - destrói um `GameWorldComponent` antigo, se sobrou;
  - põe `GameWorldComponent` e `BotManagerComponent` no objeto do mundo, chama `Init` e `Activate`.

### 2.2 Controlador de bots pronto — `GetBotControllerPatch`

- `GetTargetMethod` (`SAIN/Patches/GameWorld/GetBotControllerPatch.cs:14-17`): `AccessTools.Method(typeof(BotsController), nameof(BotsController.Init))`, com `[PatchPostfix]`. É o mesmo alvo do Waypoints (W01 §3), aqui como posfixo, depois da malha trocada.
- `Patch` (`:20-29`): chama `GameWorldComponent.Activate`, que liga o mundo do SAIN e inicia os jobs.

### 2.3 Bot criado — `AddBotComponentPatch`

- `GetTargetMethod` (`SAIN/Patches/GameWorld/AddBotComponentPatch.cs:15-18`): `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.PreActivate))` (`EFT/BotOwner.cs:589`), com `[PatchPostfix]`.
- `PatchPostfix` (`:21-31`): `BotSpawnController.Instance.AddBot` (§5.3), protegido por `try/catch`.

### 2.4 Bot ativado — `ActivateBotComponentPatch`

- `GetTargetMethod` (`SAIN/Patches/GameWorld/ActivateBotComponentPatch.cs:14-17`): `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.method_10))` (`EFT/BotOwner.cs:938`, a ativação do bot), com `[PatchPostfix]`.
- `PatchPostfix` (`:20-28`): um `GetComponent<BotComponent>` por ativação e `Activate`.

### 2.5 Tick do mundo — `WorldTickPatch`

- `GetTargetMethod` (`SAIN/Patches/GameWorld/WorldTickPatch.cs:13-16`): `AccessTools.Method(typeof(EFT.GameWorld), nameof(EFT.GameWorld.DoWorldTick))`, com `[PatchPostfix]`.
- `Patch` (`:19-32`):
  - no cliente do FIKA, sai (teste por reflexão todo frame, S01 §5);
  - senão chama `GameWorldComponent.WorldTick(dt)`.
- **Frequência:** `DoWorldTick` roda uma vez por frame, no `Update` ou no `FixedUpdate`, conforme `UpdateQueue`. O jogo só o chama se houver câmera (`EFT/GameWorldUnityTickListener.cs:16-44`).
- **É aqui que roda quase tudo do SAIN na thread principal.**

## 3. Mundo do SAIN — `GameWorldComponent`

- Estado:
  - `Instance` (estático), `GameWorld`, `PlayerTracker` (§4.1), `SAINBotController`, `ExtractFinder` (S12), `Doors` (S08), `Location` (§3.1), `SpawnPointMarkers` e `JobManager` (§8.1);
  - controle: `_activated`, `_Sounds_PlayerCache_Time` e `_Sounds_BotCache_Time`. As constantes `_Sounds_PlayerCache_Interval` (1/30 s) e `_Sounds_BotCache_Interval` (1/15 s) estão em `SAIN/Components/GameWorldComponent.cs:109-117`, `:150-151` e `:268`.
- `Init` (`:270-304`): cria o rastreador de jogadores, as portas, o local, o localizador de saídas e os jobs. Assina `GameWorld.OnDispose` (estático, `EFT/GameWorld.cs:931`) e ajusta `EFTCoreSettings` (S13).
- `Activate` (`:259-266`): recebe o `BotsController`, liga o mundo e chama `JobManager.Start()`.
- `WorldTick` (`:119-124`), **todo frame**: `ManualUpdate` do mundo e depois `SAINBotController.ManualUpdate` (§5.1).
- `ManualUpdate` (`:126-148`), todo frame:
  1. saídas, portas e local;
  2. `findSpawnPointMarkers`;
  3. `ManualUpdate` de **cada** jogador em `AlivePlayerArray`;
  4. `TickSoundCaches`.
- `TickSoundCaches` (`:153-181`):
  - a **30 Hz**, `UpdatePlayerSoundCache` de cada jogador (`:183-219`): para cada som em cache do jogador × cada outro jogador ativo que seja bot do SAIN, testa o raio de audição e põe o som no cache do bot. Custo **jogadores × jogadores × sons** (até 4 sons por jogador, `PlayerComponent.cs:28`);
  - a **15 Hz**, cada bot ativo processa o próprio cache (`ProcessAISoundCache`, S05).
- `RegisterShot` e `TrackBullet` (`:36-107`): **uma corrotina por tiro** registrado, que acompanha a bala frame a frame até ela acabar.
  - Cada tiro aloca uma lista e roda uma consulta LINQ (`from … where … select`) sobre os outros jogadores.
  - O alvo são bots ativos à frente do atirador (produto escalar > 0,75). Uma bala a menos de 10 m (`MaxFlyByDistSqr`) avisa o bot de que passou perto (`RegisterFlyBy`).
  - Com rajadas e vários bots atirando, são dezenas de corrotinas vivas e alocações por segundo. Quem chama: S05/S10 (patch de tiro).
- `findSpawnPointMarkers` (`:221-236`): um `FindObjectsOfType<SpawnPointMarker>` quando há câmera principal. Sem câmera (headless), roda o teste a cada frame (o fork limita a 1 s).
- `GetAllSpawnPointPositionsOnNavMesh` (`:238-257`): posições dos pontos de nascimento sobre a malha, com `SamplePosition` de 2 m. Usa `Contains` numa lista, quadrático no número de pontos. Só sob demanda.
- `TryGetPlayerComponent` (`:17-34`): busca pelo `ProfileId`.
- `DestroyComponent` (`:306-335`): descarta tudo, destrói o gerente de bots, para as corrotinas e cancela a assinatura. Zera `Instance` duas vezes.

### 3.1 Local e estação — `LocationClass`, `GameWorldBase` e `IGameWorldClass`

- `GameWorldBase` (`SAIN/Classes/PlayerManager/GameWorldBase.cs:3-11`): base com o `GameWorld` do SAIN. Construtor `GameWorldBase`.
- `IGameWorldClass` (`SAIN/Classes/PlayerManager/IGameWorldClass.cs:3-10`): contrato `Init`, `ManualUpdate` e `Dispose`.
- `LocationClass` (`SAIN/Classes/PlayerManager/Info/LocationClass.cs:6-143`):
  - `Season` e `Location`; o construtor `LocationClass`; `Init` e `Dispose` vazios;
  - `ManualUpdate` todo frame chama `findLocation` e `findWeather`;
  - `findWeather` (`:29-49`) pega a estação a cada 0,5 s até achar (`_weatherFound`, `_nextCheckWeatherTime`);
  - `findLocation` e `parseLocation` (`:51-138`) traduzem o `LocationId` para `ELocation` (15 nomes de mapa, inclusive `labyrinth`, `terminal` e `town`).
  - ⚠️ **Mapa desconhecido:** `_foundLocation` nunca vira verdadeiro. A tradução roda **todo frame**, com `ToLower` (aloca uma string) e um `LogError` por frame. Nos mapas atuais do SPT 4.0 não acontece. O fork limita a 0,5 s.

## 4. Jogadores

### 4.1 Rastreador — `PlayerSpawnTracker`

- Coleções:
  - `AlivePlayersDictionary` (por `ProfileId`);
  - `AlivePlayerArray` (conjunto percorrido todo frame);
  - `DeadPlayers`, **nunca preenchida** (os jobs leem, `SainJobTemplate.cs:129-132`);
  - eventos `OnPlayerAdded` e `OnPlayerRemoved` (`SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:10-14`).
- Construtor `PlayerSpawnTracker` (`:151-155`): assina `GameWorld.OnPersonAdd += AddPlayer`. `_sainGameWorld` guarda o dono.
- `AddPlayer` (`:97-125`) e `TryAddPlayerComponent` (`:178-197`): põem um `PlayerComponent` em **todo** jogador, humano ou bot, e assinam `OnIPlayerDeadOrUnspawn += RemovePerson`. `AddPlayerManual` (`:79-95`) refaz o componente.
- `RemovePerson` (`:127-149`) e `TryRemove` (`:199-219`): descartam o componente e o tiram do **dicionário**.
  - ⚠️ **Defeito: nada tira o componente de `AlivePlayerArray`.** O objeto destruído fica no conjunto até o fim da raid, e o laço o pula pelo teste de nulo da Unity. Resultado: o laço do mundo, o cache de som e os jobs percorrem **todos os jogadores que já existiram na raid**, e os componentes mortos (com os dados deles) ficam presos até o fim. O fork corrige.
- `ClearNullPlayers` (`:221-248`, lista `_ids`): limpa entradas nulas do dicionário quando se pede um id vazio.
- `GetPlayerComponent` (duas sobrecargas, `:16-34`).
- `FindClosestHumanPlayer` (duas sobrecargas):
  - por posição (`:36-58`): percorre o dicionário e devolve a distância **ao quadrado**;
  - por jogador (`:60-77`): **ordena** a lista compartilhada de outros jogadores do consultante e devolve a distância **linear**. ⚠️ Mesmo nome, unidades diferentes. A ordenação muda a ordem da lista usada por outros sistemas e aloca o comparador. Chamada a cada ~3 s por bot (§6.4).
- `Dispose` (`:157-176`): cancela `OnPersonAdd`, descarta e limpa o dicionário. Não limpa `AlivePlayerArray` nem os eventos (o fork limpa).

### 4.2 Componente do jogador — `PlayerComponent`

`SAIN/Components/PlayerComponent.cs:21-429`, um por jogador.
- Identidade: `ProfileId`, `Name`, `Player`, `BotOwner`, `BotComponent`, `IsAI` e `IsSAINBot`. `InitializeBotOwner` (`:57-69`) e `InitializeBotComponent` (`:71-82`) as preenchem.
- Peças (S04, S05, S08, S13):
  - `ActivationClass`, `Flashlight`, `AIData` e `Equipment`;
  - `Transform` (§4.3), `CharacterController` e `PlayerTickData` (§8.4);
  - `OtherPlayersData`, `BodyParts` e `SoundController`.
- `ManualUpdate` (`:244-260`), todo frame:
  - checa se está ativo e atualiza o `Transform`;
  - se é humano, ou bot ativo fora de espera, atualiza lanterna e equipamento.
- Som para a IA:
  - `PlayAISound` (`:144-163`) e `AddCachedAISoundEvent` (`:165-227`) guardam até `MaxCachedSounds` = 4 sons em `AISoundCachedEvents`, com volume ajustado por chuva e por tipo;
  - cada som é um `SoundEvent`, que é uma `struct` (sem alocação na heap; **corrigido no S05**, que leu o tipo). Com o cache cheio, o original **ordena a lista** para trocar o menor (o fork troca sem ordenar).
- Eventos:
  - `OnShoot` e `OnMakingShot` (`:280-291`, chamado no tiro, S10);
  - `OnBulletFlyBy` e `RegisterFlyBy` (`:275-278`);
  - `OnComponentDestroyed`;
  - `OnWeaponEquipped`, `OnItemEquipped` e `SetItemEquippedInHands` (`:138-142`, com `_currentItem` e `_currentWeapon`).
- `GetDistanceToPlayer` e `IsPlayerInRange` (`:229-242`).
- `GetPreparedTickData` e `SetTickData` (`:262-273`, §8.4).
- `Init` (`:298-328`):
  - cria as peças e assina `MovementContext.OnStateChanged` e `OnPlayerActiveChanged → HandleCoroutines`;
  - `StartCoroutines` (`:293-296`) liga a corrotina de equipamento (`_gearCoroutine`, S13);
  - `DelayInit` (`:343-351`) espera um frame para iniciar o equipamento.
- `OnDisable` (`:353-357`) e `Dispose` (`:359-375`): cancelam as assinaturas e destroem o componente.
- `PlayVoiceLine` (`:377-404`): fala pelo `Speaker` do jogo (S11).
- `drawTransformGizmos` (`:406-424`): só em build de depuração.

### 4.3 Posição e direção em cache — `PlayerTransformClass`

`SAIN/Classes/PlayerTransformClass.cs:8-63`.
- Campos: `Position`, `EyePosition`, `BodyPosition`, `LookDirection`, `HeadData`, `NavData`, `VelocityData` e `WeaponData`.
- `ManualUpdate` (`:40-62`), todo frame por jogador:
  - lê posição, olhar e ossos;
  - procura a parte "olhos" no dicionário de colisores (os zumbis não têm);
  - atualiza arma, cabeça e velocidade;
  - atualiza a posição na malha, que faz um `SamplePosition` limitado por intervalo (`Extensions/PlayerDataExtensions.cs:99-128`, S13).
- `Right`, `Left` e `AngledLookDirection` (`:25-38`): direções giradas.

### 4.4 Contrato comum — `ISPlayer`

`SAIN/Components/ISPlayer.cs:5-11`: `NavMeshPosition`, `GetDistanceToPlayer` e `IsPlayerInRange`, implementado por `PlayerComponent` e `BotComponent`.

## 5. Gerente de bots

### 5.1 `BotManagerComponent`

`SAIN/Components/BotManagerComponent.cs:13-148`, o tipo que o ORBIT lê por reflexão (S01 §7.4).
- Estado: `Instance` (estático), `Bots` (o dicionário do `BotSpawnController`), `SAINGameWorld`, `DefaultController`, `BotSpawner` (o setter assina a remoção de bots; campo `_spawner`) e `BotEventHandler` (preguiçoso, assina granadas; campo `_eventHandler`).
- Subsistemas: `GrenadeController`, `BotJobs` (§8.2), `BotExtractManager`, `TimeVision`, `WeatherVision`, `BotSpawnController`, `BotSquads` e `BotHearing`.
- `Activate` (`:78-91`): cria tudo e assina `GameWorld.OnDispose += Dispose`.
- `ManualUpdate` (`:93-109`), **todo frame**: nascimento, extração, hora, clima, esquadrões e o **`ManualUpdate` de cada bot do SAIN** (`SAINBots`, §6.1).
- `PlayerEnviromentChanged` (`:73-76`): repassa a troca interior/exterior de um jogador.
- `GetSAIN` (`:143-147`).
- `Dispose` (`:111-141`): cancela assinaturas, descarta os jobs e os bots, limpa o dicionário e se destrói.
  - ⚠️ Não zera `Instance`.
  - ⚠️ Não limpa `SAINBots`, `BotGroup1` e `BotGroup2`.
  
  O `BotSpawnController.Instance` estático, que guarda esses conjuntos, só é trocado na raid seguinte. **A raid anterior (bots, jogadores, perfis) fica presa na memória durante o menu e o esconderijo, até a próxima raid começar.** Não acumula de raid em raid, mas segura a memória toda entre elas (o fork zera `Instance`).

### 5.2 Base — `BotManagerBase`

`SAIN/Classes/BotManager/BotManagerBase.cs:7-24`: `BotController`, `Bots`, `GameWorld` e `SAINGameWorld`.

### 5.3 Nascimento e remoção — `BotSpawnController`

`SAIN/Classes/BotManager/BotSpawnController.cs:9-250`.
- Coleções:
  - `BotDictionary`, por `ProfileId`;
  - `SAINBots`, o conjunto que o gerente percorre todo frame;
  - `BotGroup1`/`BotGroup2`: duas metades para alternar a visão (§8.3);
  - `VanillaBots`, **sem uso**.
- Outros membros:
  - `StrictExclusionList` (`:34-48`, S01 §4);
  - `Instance` (estático, `:30`);
  - os eventos `OnBotAdded` e `OnBotRemoved`, que ninguém de fora assina;
  - o construtor `BotSpawnController` (`:15-20`), que assina `PlayerTracker.OnPlayerRemoved += PlayerRemoved` (`:22-28`).
- `AddBot` (`:80-125`):
  1. `CheckExisting` (`:191-211`) limpa um registro antigo;
  2. inicializa o `PlayerComponent` como bot;
  3. **se o SAIN não está desligado para o bot** (S01 §4), põe um `BotComponent` e espera a ativação.
  
  ⚠️ A regra olha só o **papel**, não o cérebro. Os bots dos 16 cérebros sem camada (S01 §3.2) ganham o componente inteiro. O `VerifyBrain` do componente (§6.1) só barra PMC e Scav com cérebro inesperado; seguidores, seitas e afins passam.
- `OnBotActivated` (`:127-149`):
  - põe o bot em `SAINBots`, numa das duas metades e no dicionário;
  - assina `BotOwner.LeaveData.OnLeave += RemoveBot` (nunca cancelada; o `BotOwner` é da raid);
  - dispara `OnBotAdded`.
- `RemoveBot` (`:213-249`): tira o bot dos conjuntos e o descarta.
  - ⚠️ O segundo bloco testa `botComponent != null` (o do dicionário) em vez de `component`. Quando o bot estava no dicionário, ele dispara `OnBotRemoved` **duas vezes** e chama `Dispose` duas vezes no mesmo componente.
  - Sem efeito hoje, porque o evento não tem ouvintes.
- `Subscribe`/`UnSubscribe` (`:157-173`, flag `Subscribed`): assinam `BotSpawner.OnBotRemoved`.
- `ManualUpdate` (`:50-56`): cancela a assinatura quando o jogo está acabando (`GameEnding`, `GameStatus`).
- `GetSAIN` (duas sobrecargas, `:177-189`).

## 6. O bot

### 6.1 `BotComponent` e `BotComponentBase`

- `BotComponentBase` (`SAIN/Components/BotComponentBase.cs:9-45`):
  - campos `ProfileId`, `PlayerComponent`, `BotOwner`, `Player` e `Transform`;
  - `Init` (`:30-39`) chama `SetDamageCoeff(1f)` no controlador de vida;
  - `Dispose` dispara `OnDispose`.
- `BotComponent` (`SAIN/Components/BotComponent.cs:24-561`), o componente do bot. **33 peças**, criadas em `CreateClasses` (`:252-298`) nesta ordem: `Info`, `Squad`, `BusyHandsDetector`, `GlobalEvents`, `Shoot`, `WeightManagement`, `Memory`, `BotStuck`, `Hearing`, `Talk`, `Decision`, `Cover`, `SelfActions`, `Steering`, `Grenade`, `Mover`, `EnemyController`, `FriendlyFire`, `Vision`, `Search`, `Vault`, `Suppression`, `AILimit`, `AimDownSightsController`, `SpaceAwareness`, `DoorOpener`, `Medical`, `BotLight`, `BackpackDropper`, `CurrentTarget`, `ManualShoot`, `BotActivation` e `Aim`. Cada uma é analisada no bloco do tema.
- Ativação:
  - `ActivateIfBotActive` (`:41-47`) e `Activate` (`:49-73`): só com o bot `Active`, roda `InitializeBot` (`:230-250`), que chama `CreateClasses`, `AddToSquad` (`:338-350`), `InitClasses` (`:352-367`) e `FinishInit` (`:369-419`). Uma falha descarta o componente;
  - `_activated` e o evento `OnBotActivated` avisam o nascimento (§5.3).
- `FinishInit` muda o comportamento do jogo:
  - `BotOwner.LookSensor.MaxShootDist = float.MaxValue` (`:381`): **sem limite de distância de tiro** do vanilla;
  - `IsNoOffsetShooting = false` (`:382-385`);
  - piada opcional `IsCheater` (`RandomCheaters`, `false` por padrão, `Preset/GlobalSettings/Categories/General/JokeSettings.cs:11`), aplicada em `HandleDumbShit` (`:476-501`; velocidade 350 quando há inimigo, `_defaultMoveSpeed`/`_defaultSprintSpeed`).
- `VerifyBrain` e `IsAssignedBrainAllowed` (`:421-460`):
  - bosses sempre passam;
  - PMC e Scav precisam ter um cérebro das listas permitidas (S01 §3.1), senão o SAIN se desliga para o bot com aviso na tela;
  - **os outros papéis passam sem conferência**.
- **O laço por frame — `ManualUpdate` (`:189-220`):**
  1. `TickClassGroup(_alwaysTickClasses)`: sempre;
  2. `_tickWhenActiveClasses`: com o bot ativo;
  3. `_tickWhenNoSleepClasses` + `HandleDumbShit`: fora de espera;
  4. `SetInCombat` e `_tickWhenCombatClasses`: com camada SAIN ativa e inimigo alvo.
  
  As listas (`_botClasses`, `_alwaysTickClasses`, `_tickWhenActiveClasses`, `_tickWhenNoSleepClasses`, `_tickWhenCombatClasses`, `:537-557`) são preenchidas por `AddBotClass` e `AddBotTickClass` (`:300-336`), conforme o `TickRequirement` de cada peça.
- ⚠️ **`TickClassGroup` (`:222-228`) chama `ManualUpdate` de cada peça todo frame.** O parâmetro de tempo não é usado e o `ShallTick` (§6.2) nunca é chamado aqui.
  - Contagem no código: 19 peças em "fora de espera", 5 em "ativo", 3 em "combate", 14 com `CanEverTick = false`; o resto fica no padrão "sempre". Só 2 atribuições de `TickInterval` em todo o mod.
- Atalhos:
  - `IsInCombat`, `BotActive`, `BotInStandBy`, `SAINLayersActive`, `GameEnding` e `ActiveLayer` leem `BotActivation`;
  - `CurrentAction`, `CurrentAILimit`, `HasEnemy`, `GoalEnemy`, `IsDead` e `DistanceToAimTarget` também são atalhos;
  - `GetDistanceToPlayer` e `IsPlayerInRange` (`:31-39`);
  - `LastCheckVisibleTime` (`:181`).
- `LateUpdate` (`:470-474`): **vazio**, com as chamadas comentadas. É o método que o BotMeter mede como `sain_bot` (§10).
- `OnDisable` (`:462-466`) desativa e para as corrotinas. `OnEnable` é vazio.
- `Dispose` (`:503-527`) descarta as peças e cancela `OnBotStateChange -= ResetBot`. ⚠️ Esse `+=` não existe no mod: `ResetBot` (`:529-532`) nunca é chamado.

### 6.2 Peças — `BotBase`, `BotComponentClassBase` e `BotSubClass`

- `BotBase` (`SAIN/Classes/Bot/BotBase.cs:15-72`): base de toda peça, com `Bot`, `PlayerComponent`, `BotOwner`, `Player` e `GlobalSettings`.
  - `Init` assina `PresetHandler.OnPresetUpdated += UpdatePresetSettings`, e `Dispose` cancela.
  - `ShallTick` (`:46-54`) testa `CanEverTick` e `LastTickTime + TickInterval`. **Só a inclinação o usa** (`Classes/Bot/Mover/LeanClass.cs:80`).
  - `ManualUpdate` é vazio. `TickRequirement` vale "sempre" por padrão e `CanEverTick` vale `true`. `TickInterval` e `LastTickTime` também ficam aqui.
- `BotComponentClassBase` (`:77-123`):
  - o construtor `BotComponentClassBase` registra a peça no bot;
  - `Init` a coloca na lista de tick e inicializa as `SubClasses`;
  - `ManualUpdate` chama o `ManualUpdate` de cada subpeça (`AddSubClass`) todo frame; a variável local `time` não é usada;
  - `Dispose` descarta as subpeças.
- `BotSubClass<T>` (`:125-129`): subpeça com `BaseClass`.

### 6.3 Ativação — `SAINActivationClass`

`SAIN/Classes/Bot/SAINActivationClass.cs:12-179`. Tick "sempre".
- Estados como `ToggleEvent` (S13): `BotActiveToggle`, `BotStandByToggle`, `GameEndingToggle`, `SAINLayersActiveToggle` e `BotInCombatToggle`, mais `ActiveLayer` e `CurrentAction` (`SetCurrentAction`, `SetActiveLayer`).
- `ManualUpdate` (`:83-98`), todo frame:
  - `CheckGameEnding` (`:159-164`, singleton de jogo);
  - `CheckBotActive` (`:100-118`);
  - `CheckStandBy` (`:120-130`, espera do vanilla via `IsBotActive`);
  - quando a camada SAIN sai, para o movimento e a mira.
- `SetActive` (`:57-71`) e `SetInCombat` (`:73-76`). `Init` e `Dispose` ativam e desativam.
- `CheckAllEnemies` (`:132-157`): acordaria o bot em espera se um inimigo estiver na linha de visão ou a menos de 50 m (IA) ou 150 m (humano) (`_activate_standby_ai`, `_activate_standby_human`, a cada `_activate_standby_check_freq` = 3 s, `_nextCheckEnemiesTime`). **Nada o chama**: código morto. A espera fica toda com o vanilla.

### 6.4 Limite por distância — `SAINAILimit`

`SAIN/Classes/Bot/SAINAILimit.cs:8-73`. Tick "ativo".
- `ManualUpdate` → `CheckAILimit` (`:26-52`):
  - com inimigo humano ativo, faixa `None`;
  - senão, a cada `AILimitUpdateFrequency` (3 s ±10%, `Preset/GlobalSettings/Categories/General/AILimitSettings.cs:16`), procura o humano mais próximo e escolhe a faixa em `CheckDistances` (`:54-70`): até 150 m `None`, até 250 m `Far`, até 400 m `VeryFar`, além disso `Narnia` (`AILimitSettings.cs:24-29`).
- Campos: `CurrentAILimit`, `ClosestPlayerDistanceSqr` (apesar do nome, é distância **linear**, ver §4.1), `_checkDistanceTime` e o evento `OnAILimitChanged`, que ninguém assina.
- **Uso:**
  - alcance máximo da visão (`EnemyVisionClass.cs:70`) e da audição (`HearingAnalysisClass.cs:211`, `:219`);
  - inclinação e tiro às cegas contra IA (`LeanClass.cs:131`, `BlindFireController.cs:45`).
  
  **Não pula nenhuma peça**: o bot a 400 m paga o mesmo laço que o bot a 10 m.

### 6.5 Eventos de paz — `BotGlobalEventsClass`

`SAIN/Classes/Bot/BotGlobalEventsClass.cs:6-41`. `CanEverTick = false`.
- `Init` assina `OnPeaceChanged` do controlador de inimigos, e `Dispose` cancela.
- `PeaceChanged` repassa para `OnEnterPeace` e `OnExitPeace`.

### 6.6 Jogador que não olha — `SAINNotLooking`

`SAIN/Classes/Bot/SAINNotLooking.cs:7-73`, estático.
- `GetSpreadIncrease` (`:14-21`): mais dispersão quando o alvo não está olhando para o bot.
- `GetVisionSpeedDecrease` (`:23-30`): ver mais devagar nesse caso.
- `CheckIfPlayerNotLooking` (duas sobrecargas, `:32-72`): ângulo entre o olhar do jogador e a direção do bot.

Ligado e desligado pelo preset (o impossível desliga, S01 §6.2). Usado nos patches de mira e de visão (S04, S10).

### 6.7 Utilitários — `OperationResult` e `ExpirableBool`

- `OperationResult` (`SAIN/Classes/Bot/OperationResult.cs:3-13`): `Success` e `Error`, com o construtor `OperationResult`.
- `ExpirableBool` (`SAIN/Classes/ExpirableBool.cs:6-42`): flag que expira sozinha depois de um tempo sorteado. Construtor `ExpirableBool`; campos `TimeSet`, `_value`, `_resetTime`, `_expireTime`, `_randomMin` e `_randomMax`.

## 7. Mapa de custo por frame (thread principal)

| O quê | Frequência | Escala com | Onde |
|---|---|---|---|
| `ManualUpdate` de cada jogador (posição, ossos, lanterna, equipamento) | todo frame | jogadores **que já existiram** na raid (§4.1) | §3, §4.2 |
| Cache de som jogador→bot | 30 Hz | jogadores × jogadores × sons | §3 |
| Processamento do cache de som do bot | 15 Hz | bots | §3, S05 |
| `ManualUpdate` de cada bot e das suas 33 peças | **todo frame** | bots do SAIN (inclui os sem camada, §5.3) | §6.1 |
| Corrotina por tiro | por frame enquanto a bala voa | tiros × bots à frente | §3 |
| Direções jogador→jogador (`DirectionDataJob`) | todo frame | jogadores² (preparo na thread principal) | §8.4 |
| Visão: raycasts de partes do corpo | 30 Hz | inimigos × partes × 3 | §8.3 |
| Visão vanilla (`UpdateLook`) em metades | a cada `FixedUpdate`, metade dos bots | bots | §8.3 |
| Caminho até cada inimigo conhecido (`NavMesh.CalculatePath`) + raios no caminho | 20 Hz, com intervalo por inimigo | bots em combate × inimigos | §8.6 |
| Lugares do inimigo (distâncias + raio) | todo frame (original) | lugares conhecidos | §8.5 |
| Lanternas e lasers | 10 Hz | jogadores com luz × 49 raios; bots × inimigos com luz | §8.7 |

## 8. Jobs (raycasts em lote)

Os "jobs" são **corrotinas na thread principal**. Elas montam lotes de `RaycastCommand` ou `IJobFor`, agendam, esperam um frame e leem o resultado. Só o raycast em si roda em outra thread. A montagem e a leitura custam na thread principal e **não aparecem em nenhum gancho do BotMeter**.

### 8.1 `JobManager`

`SAIN/Classes/BotManager/Jobs/JobManager.cs:8-39`, no mundo.
- O construtor `JobManager` cria os jobs `FlashlightRaycastJob` e `EnemyPathVisibilityRaycastJob`. O de pontos aleatórios está comentado (`:14`).
- `Start` inicia, `Stop` chama `Dispose`, e `Dispose` para os da lista `Jobs`.

### 8.2 `BotJobsClass`

`SAIN/Classes/BotManager/Jobs/BotJobsClass.cs:5-17`, no gerente de bots.
- Cria `PlayerDistancesJob` (`DirectionDataJob`), `VisionJob` (`VisionRaycastJob`) e `EnemyPlaceJob` (`EnemyPlaceRaycastJob`). Cada um inicia a própria corrotina no construtor.
- `Dispose` os descarta.

### 8.3 Visão — `VisionRaycastJob`

`SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:13-228`. Duas corrotinas no construtor `VisionRaycastJob` (`:28-33`).
- `EnemyVisionJob` (`:35-69`), a 30 Hz (`VISION_JOB_INTERVAL`):
  1. `FindEnemies` (`:210-227`) junta os inimigos que pedem checagem (`ShallCheckLoS`) em `_enemies`;
  2. aloca dois `NativeArray` (`TempJob`) e monta 3 raios por parte do corpo (`RAYCAST_CHECKS`) em `CreateCommands` (`:125-170`):
     - linha de visão (`_losParams`);
     - visão IA (`_visParams`);
     - tiro a partir do cano (`_shootParams`).
     
     As constantes `MinDist` e `Padding` ajustam o alcance;
  3. agenda e espera um frame;
  4. `AnalyzeHits` (`:172-208`) grava o resultado em cada parte (S04), com `_colliderTypes` e `_castPoints` alinhados.
  
  ⚠️ **Defeito:** o raio de tiro usa `weaponDist = Mathf.Max(eyeMag, MinDist)` (`:163`), a distância do **olho**, e não a do cano (`weaponMag`). O raio de tiro fica do comprimento errado, mais curto ou mais longo conforme a diferença entre olho e cano. Detalhe do efeito no S04. O fork mantém o defeito.
- `UpdateEFTVision` (`:71-102`, `VISION_UPDATE_INTERVAL`): alterna `BotGroup1` e `BotGroup2` a cada `FixedUpdate` e chama `BotLook.UpdateLook` de cada bot (S04). **O SAIN dirige a atualização da visão por conta própria**, metade dos bots por passo de física.
- `Dispose` (`:104-121`): conclui o `_handle` e limpa as listas. A flag `_disposed` só encerra a primeira corrotina; a segunda segue até o gerente sumir.

### 8.4 Direções entre jogadores — `DirectionDataJob`, `PlayerTickData` e `PlayerTickJob`

`SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:12-167`.
- `DirectionDataJobLoop` (`:103-160`), **todo frame**:
  1. para cada jogador, `GetPreparedTickData` → `PlayerTickData.Prepare` (`:23-38`) aloca um `NativeArray` por jogador e calcula, na thread principal, um dado de direção por outro jogador. Custo **jogadores²**;
  2. agenda um `PlayerTickJob` (`:62-89`, `Input`/`Output`, `Execute` e `Dispose`), que roda `PlayerTickData.Execute` (`:40-49`, produto escalar e normal) em outra thread;
  3. no frame seguinte, `ReadData` (`:51-59`) grava o resultado e libera tudo.
- Estado: `_PlayerTickJobHandle`, `_PlayerTickJob` e `_playerTickData`. `PlayerTickData` carrega `currentOwner`, `OwnerProfileId`, `OwnerViewPosition`, `OwnerPosition`, `OwnerLookDirection`, `OtherPlayerData` e `OtherPlayerDirectionData`.
- ⚠️ `PlayerTickData` guarda **referências gerenciadas** (`PlayerComponent`, `List`) dentro de um `NativeArray`. A Unity só deixa passar porque a checagem fica desligada no build do jogo. O job em si não toca nelas, mas é frágil (é o tipo de coisa que o fork precisou proteger, §12).
- `Dispose` (`:162-166`).

### 8.5 Lugares do inimigo — `EnemyPlaceRaycastJob` e `CalcEnemyPlaceJob`

`SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:10-241`.
- `EnemyPlaceJobLoop` (`:77-210`), **todo frame** no original:
  1. junta os últimos lugares ouvidos e vistos, do bot e do esquadrão, de cada inimigo conhecido de cada bot ativo (`PlacesToCheck`);
  2. calcula as distâncias num `CalcEnemyPlaceJob` (`:12-65`: `PlacePositions`, `BotPositions`, `EnemyPositions`, `PlaceDistancesToBot`, `PlaceDistancesToEnemy`, `Execute`, `Dispose`);
  3. lança um raio do olho até 1 m acima do lugar (`Mask`, `_commands`, `_hits`, `RaycastJobHandle`, `EnemyPlaceJobHandle`, `EnemyPlaceJob`);
  4. no frame seguinte, grava distância e "lugar visível" (S06).
  
  Sete `NativeArray` por ciclo.
- O raio é `new RaycastCommand(HeadPosition, PlacePosition - HeadPosition, …, 1f)` (`:171`): direção não normalizada e alcance 1 (§8.9).
- O construtor `EnemyPlaceRaycastJob` inicia a corrotina. `Dispose` (`:212-234`) conclui e libera.

### 8.6 Caminho até o inimigo — `EnemyPathVisibilityRaycastJob`

`SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:14-313`. Herda de `SainJobTemplate` a 20 Hz.
- Configuração: o construtor estático `EnemyPathVisibilityRaycastJob` (`:16-20`) assina o preset; `updateSettings` lê `_commandsPerJob` (`PathVisionMinCommandsPerJob` = 256). O construtor de instância (`:33-40`) monta `queryParams` (malha alta + terreno, sem portas).
- `PrimaryFunction` (`:42-61`):
  1. `CalcEnemyPaths` (`:265-279`): para cada inimigo conhecido de cada bot com camada SAIN ativa, `CheckCalcPath`, que faz **`NavMesh.CalculatePath` síncrono** quando o intervalo do inimigo vence (`Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:122-128`, S06). **É busca de caminho fora do `BotPathFinderClass`**, invisível ao gancho `path` do BotMeter;
  2. espera um frame;
  3. `CreateJobs` (`:73-113`): para cada inimigo não visível que pede checagem, um `PathVisionJob` com um raio do ponto da arma até cada nó do caminho (`VisionJobs`);
  4. `ScheduleJobs` (`:63-71`);
  5. no frame seguinte, `CheckVisionCommandsTest` (`:170-218`): o **último nó sem obstáculo** vira o "ponto visível do caminho" do inimigo (S06/S07).
- `ScheduleShootCommands` (`:115-168`) e `ReadResults` (`:220-263`), com `ShootJobs`: segunda passada de tiro, **comentada** (`:53-59`). Código morto.
- `CanProceed`, `LoopCondition`, `Stop` e `Dispose` (`:281-312`).

### 8.7 Lanternas e lasers — `FlashlightRaycastJob`

`SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:12-263`. Herda de `SainJobTemplate` a 10 Hz.
- O construtor `FlashlightRaycastJob` sorteia uma vez os cones de 32 e 16 raios (`GenerateRandomYawPitchRotationsNonAlloc`, `:202-212`; listas `_rotationsList_Wide`/`_rotationsList_Tight`). As constantes `LaserTraceDistance` 75, `Wide_FlashLightBeamAngle`/`Wide_FlashlightBeamPointCount`/`Wide_FlashlightTraceDistance` (16°, 32, 30 m) e `Tight_FlashLightBeamAngle`/`Tight_FlashlightBeamPointCount`/`Tight_FlashlightTraceDistance` (8°, 16, 60 m) estão em `:14-22`.
- `PrimaryFunction` (`:35-56`), em duas fases:
  1. `CreateFlashlightJobs` (`:58-91`, `CreateFlashlightBeam` em `:214-225`, `_directionsList`): para cada jogador com luz ou laser ligado, até 49 raios a partir da arma. `ReadFlashlightJobData` (`:93-124`) grava os pontos iluminados;
  2. `CreateLightDetectionJobs` (`:126-157`): para cada bot ativo × inimigo com luz a até 125 m, cujo facho o bot "vê", raios do olho até os pontos iluminados. `ReadLightDetectionJobData` (`:159-183`): um ponto sem obstáculo faz o bot investigar (S04).
- `ScheduleJobs` (`:187-193`), `RaycastJobs`, `GenerateRandomDirections` (`:227-235`, sem uso), `CanProceed`, `LoopCondition`, `Stop` e `Dispose`.
- ⚠️ Cada raio de detecção usa o construtor de lista de `RaycastJob`, com direção não normalizada e alcance 1 (§8.9).

### 8.8 Pontos visíveis aleatórios — `RandomVisiblePointGeneratorJob`

`SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:13-161`: 500 raios aleatórios por jogador (`PrimaryFunction`, `ScheduleJobs`, `GenerateRandomDirections`, `AwaitCompletion`, `MaxFramesToWait`, `RaycastJobs`, `CanProceed`, `LoopCondition`, `Dispose`; construtor `RandomVisiblePointGeneratorJob`). **Desligado**: a criação está comentada (`JobManager.cs:14`). Código morto.

### 8.9 Tipos de job — `RaycastJob`, `PathVisionJob`, `SainJobTemplate`, `ISainJob`, `IRaycastJob`, `IBotRaycastJobSingleOwner`, `IBotRaycastJobSingleTarget`, `IDisposableJobFor` e `RandomDir`

- `SainJobTemplate` (`SAIN/Types/Jobs/SainJobTemplate.cs:19-162`):
  - corrotina `Loop` com espera fixa (`Name`, `Looping`, `LoopInterval`, `Owner`, `Coroutine`);
  - ganchos `PrimaryFunction`, `LoopCondition` e `CanProceed`;
  - `Start` e `Stop`; atalhos estáticos para o mundo, o jogo e os dicionários.
  
  `ISainJob` (`:12-17`) define `Start` e `Stop`.
- `RaycastJob` (`SAIN/Types/Jobs/RaycastJob.cs:10-176`), lote de raios de um dono (`Owner`) para um alvo (`Target`):
  - quatro construtores `RaycastJob` (pontos em array ou lista, direções em array ou lista) e quatro `CreateCommands`;
  - `Schedule`, `Complete` e `Dispose`;
  - `TotalRaycasts`, `Mask`, `Hits`, `Commands`, `Handle`, `OffsetCount` (sem uso), `_IsScheduled` e `Points`.
- `PathVisionJob` (`:178-228`): raios até os nós do caminho. Dois construtores `PathVisionJob`; `Enemy`, `Handle`, `Hits`, `Commands` e `Dispose`.
- Interfaces (`SAIN/Types/Jobs/JobInterfaces.cs:9-35`):
  - `IBotRaycastJobSingleOwner` (`Owner`) e `IBotRaycastJobSingleTarget` (`Target`);
  - `IDisposableJobFor`, sem uso;
  - `IRaycastJob`, com `Schedule`, `Complete`, `IsScheduled`, `IsCompleted`, `IsCreated`, `Handle`, `Hits`, `Commands`, `TotalRaycasts` e `Mask`.
- `RandomDir` (`SAIN/Types/Jobs/VectorJobTypes.cs:6-32`): direção sorteada com comprimento. Três construtores `RandomDir`; `Direction`, `DirectionNormal` e `Magnitude`.
- ⚠️ **Alcance dos raios "ponto a ponto".** Os construtores por lista de pontos (`RaycastJob.cs:138`) e os de `PathVisionJob` (`:186`, `:199`) criam o raio com a direção **não normalizada** (alvo − origem) e alcance **1**. O de lugares do inimigo (§8.5) faz o mesmo. Os construtores por array normalizam e usam o comprimento real (`:121-127`).
  - O IL mostra que o `Physics.Raycast` comum da Unity normaliza a direção antes de ir ao nativo (`PhysicsScene::Raycast` chama `get_magnitude` e divide). O construtor de `RaycastCommand` só guarda a direção crua (callees: `set_from`, `set_direction`, `set_distance`).
  - ⚠️ HIPÓTESE, a testar em jogo, com duas leituras:
    - o código nativo trata o raio como segmento até o alvo (alcance 1 × direção crua = segmento inteiro). Então funciona por acaso;
    - o nativo normaliza a direção. Então **só o primeiro metro é testado**: o lugar do inimigo, o caminho e a luz pareceriam visíveis quase sempre.
  - O fork corrigiu só o construtor de lista do `RaycastJob` (com um comentário `AUD-01-04` que aponta para outro achado). Depois reescreveu o job de lanterna e o de caminho com o mesmo padrão de alcance 1 (§12).

## 9. Suavização de posição e de olhar — `PredictivePositionSmoother`, `SmoothingDebugger`, `TurnSettings`, `EBotLookMode`, `EBotLookSmoothingMode`, `BotTurnData`, `SmoothTurnConfig` e `PredictiveLookSmoothing`

- `PredictivePositionSmoother` (`SAIN/Types/PlayerSmoothing.cs:6-128`): suaviza a posição percebida de um inimigo com previsão pela velocidade, usada no `Enemy` (`Classes/Bot/EnemyClasses/Enemy.cs:17`, S06).
  - Parâmetros: `SmoothTime` 0,35 s, `PredictionStrength`, `VelocitySmoothTime` e `MaxPredictionDistance` 5 m.
  - Estado: `_smoothedPosition`, `_targetVelocity`, `_currentVelocity`, `_velocitySmoothing` e `_initialized`.
  - Métodos `Initialize`, `Update` (`:57-119`, dois `SmoothDamp` e um limite de previsão) e `Snap`.
- `SmoothingDebugger` (`:130-221`): componente de depuração (`player`, `_sphere1`, `_line1`, `_sphere2`, `_line2`, `_naiveSmoothedPosition`, `_naiveSmoothedVelocity`, `_positionSmoother`, `Awake`, `FixedUpdate`, `UpdatePositions`, `CreateLine`, `CreateSphere`). Nada o adiciona: código morto.
- `TurnSettings` (`SAIN/Types/RotationTypes.cs:5-16`): `SmoothingValue`, `MaxTurnSpeed` e `SmoothingMode`, ajustáveis no preset de direção (S08).
- `EBotLookMode` (`:18-26`) lista os modos de olhar: `Peace`, `Combat`, `CombatSprint`, `CombatVisibleEnemy`, `Aiming` e `RandomLook`. `EBotLookSmoothingMode` (`:28-33`) lista as suavizações: `Linear`, `SmoothDamp` e `SmoothDampAngle`.
- `BotTurnData`, `SmoothTurnConfig` e `PredictiveLookSmoothing` (`SAIN/Types/predictivesmooth.cs:5-153`): giro suave do olhar com previsão da velocidade angular, usado pelo controle de movimento do jogador (`Classes/Player/PlayerMovementController.cs`, S08).
  - `BotTurnData`: `CurrentLookDirection`, `NewTargetLookDirection`, `LastTargetLookDirection`, `TargetVelocity`, `TargetVelocityMagnitude`, `RandomSwayOffset` e `Config`.
  - `SmoothTurnConfig`: `SmoothingFactor`, `MaxAngularVelocity`, `ConvergenceBoost` e `MinPitch`.
  - Métodos: `UpdateSmoothedDirection`, `UpdateTargetVelocity`, `CalculateAdaptiveSmoothingFactor` (reforço acima de `CONVERGENCE_THRESHOLD` = 45°) e `SmoothTowardsTarget`.

## 10. Por que o BotMeter não viu o custo do SAIN

`mods/TRL-BotMeter/modded/Client/Patches/PatchRegistry.cs:130-132` mede três pontos do SAIN:

| Gancho | Alvo | No SAIN (original e fork) |
|---|---|---|
| `sain_bot` | `BotComponent.LateUpdate` | **vazio** (`BotComponent.cs:470-474`; no fork, linhas 605 a 609 do mesmo arquivo) |
| `sain_enemy` | `SAINEnemyController.LateUpdate` | **vazio** (corpo comentado, `Classes/Bot/EnemyControllers/SAINEnemyController.cs:65`; igual no fork) |
| `sain_cover` | `CoverFinderComponent.Update` | a confirmar no S07 |

Os outros ganchos do medidor (`mover`, `path`, `vision`, `hearing`, `cover`, `layers`, `logics`) medem o **vanilla** e o BigBrain. O que o SAIN faz por conta própria fica fora:
- o tick do mundo e o laço dos bots (§3, §5.1, §6.1);
- as corrotinas de jobs (§8);
- a busca de caminho direta (§8.6);
- a corrotina por tiro (§3).

A parte do SAIN que roda **dentro** das camadas BigBrain (`layers`/`logics`) aparece, mas é pequena perto do resto.

**Correção do medidor (proposta, não feita):**
- medir `SAIN.Components.GameWorldComponent.WorldTick`, que cobre o mundo, os jogadores, os caches de som e todos os bots numa só medida;
- medir `SAIN.Components.BotComponent.ManualUpdate`, para o custo por bot;
- medir o `MoveNext` das corrotinas de job, ou envolver `PrimaryFunction`, `EnemyVisionJob`, `DirectionDataJobLoop` e `EnemyPlaceJobLoop`, que são as fases que montam e leem os lotes.

No fork, os nomes são os mesmos.

## 11. Respostas às perguntas do S02

1. **O que roda por frame, por bot e por intervalo, e onde estão os 8 a 10 fps?** Tabela do §7.
   - Por frame: o laço do mundo, os jogadores, todas as peças de cada bot, as direções entre jogadores e os lugares do inimigo.
   - Por intervalo: o som a 30 e 15 Hz, a visão a 30 Hz, o caminho a 20 Hz e a luz a 10 Hz.
   - O custo nunca foi medido porque os ganchos do BotMeter apontam para métodos vazios (§10). Os candidatos principais:
     - as 33 peças por bot rodando todo frame (§6.1);
     - o `AlivePlayerArray` que só cresce (§4.1);
     - os pares jogador×jogador todo frame (§8.4);
     - o caminho síncrono por inimigo (§8.6).
     
     Precisa de medição com os ganchos corrigidos.
2. **Como funciona o limite por distância e o que o fork mudou?**
   - No original, `SAINAILimit` só reduz o alcance de visão e de audição e alguns comportamentos contra IA. Não economiza laço (§6.4).
   - O fork acrescenta um LOD que pula as peças "ativo" e "fora de espera" dos bots longe e fora de combate, com despertar imediato (§12).
3. **Alocações e vazamentos entre raids:**
   - Dentro da raid:
     - `AlivePlayerArray` cresce (§4.1);
     - uma lista e uma consulta LINQ por tiro (§3);
     - comparadores de ordenação (§4.1, §4.2);
     - `ToLower` todo frame em mapa desconhecido (§3.1).
   - Entre raids: a raid anterior fica presa até a próxima pelos singletons não zerados (`BotSpawnController.Instance`, `BotManagerComponent.Instance`, §5.1). Não acumula raid a raid.
   - Assinaturas presas a objetos da raid (`LeaveData.OnLeave`, `OnPersonAdd`, `GameWorld.OnDispose`) são canceladas ou morrem com a raid.

## 12. Diferenças do fork multithread

14 arquivos, 1162 linhas. Fora o BOM (➖).

| Arquivo | Original | Fork | Origem | Veredito |
|---|---|---|---|---|
| `Components/BotComponent.cs:189-348` | Todas as peças todo frame | **LOD**: as peças "ativo" e "fora de espera" pulam em bots longe e fora de combate (intervalos e distâncias no preset, faixa com margem para não oscilar). Despertar imediato ao levar tiro, entrar em combate ou estar perto de humano, propagado ao esquadrão (`ForceInstantWakeup`) | `AUD-LOD-01`, `AUD-01-01..03`, `CR-01-01`, `CR-01-03` | ✅ Otimização melhor: o teste em raid com a config padrão respondeu como o original (protocolo, §12). Atenção: o "combate" e o "perto" ainda rodam todo frame, então o ganho é só nos bots longe |
| `Classes/PlayerManager/Players/PlayerSpawnTracker.cs` | `AlivePlayerArray` nunca encolhe; a busca do humano mais próximo ordena a lista compartilhada; `Dispose` não limpa tudo | Remove do conjunto na morte; busca linear sem ordenar; limpa conjuntos e eventos no fim | `AUD-01-01`, `AUD-07-01`, `AUD-13-01` | 🔧 Correção (o conjunto) + ✅ (busca) |
| `Components/PlayerComponent.cs` | Ordena o cache de som (comparador alocado) | Troca o menor sem ordenar; limpa eventos e cache no fim; testes de nulo | `AUD-01-03`, `AUD-01-07`, `AUD-07-03`, `AUD-25-02` | ✅ + 🔧 |
| `Components/GameWorldComponent.cs` | LINQ por tiro; procura de pontos sem intervalo | Laço simples com capacidade; procura a cada 1 s; limpa pontos de vault e marcadores no fim | `AUD-01-02`, `AUD-01-05`, `AUD-13-02`, `AUD-22-01` | ✅ |
| `Components/BotManagerComponent.cs` | Não zera `Instance`; não descarta esquadrões | Zera `Instance`, descarta esquadrões, testes de nulo | `AUD-07-02`, `AUD-03-03`, `AUD-25-01` | 🔧 (solta a raid anterior). ⚠️ `BotSpawnController.Instance` continua sem zerar |
| `Classes/PlayerManager/Info/LocationClass.cs` | Tradução do mapa todo frame se desconhecido | A cada 0,5 s | `AUD-19-01` | ✅ |
| `Classes/BotManager/Jobs/VisionRaycastJob.cs` | 2 `NativeArray` por ciclo | Buffers persistentes reaproveitados; índices protegidos se o bot sumir no meio | `AUD-09-01` + correção | ✅. ⚠️ O defeito do raio de tiro (`weaponDist`) continua (`:196`) |
| `Classes/BotManager/Jobs/DirectionDataJob.cs` | `NativeArray` por jogador por frame | Buffer persistente; revalida o tamanho da lista e o dono destruído durante o voo do job | `AUD-09-03`, `CR-02-02` + correções | ✅ + 🔧 (as correções mostram que o original pode lançar exceção quando um jogador morre com o job em voo) |
| `Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs` | Todo frame, 7 `NativeArray` por ciclo | A cada 0,1 s, buffers persistentes | `AUD-09-02`, `CR-02-01` | ✅. ⚠️ O raio de alcance 1 continua (`:152`) |
| `Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs` | Um lote por inimigo | Um lote único por ciclo; bots longe checam o caminho com menos frequência | `AUD-09-04` | ✅. ⚠️ Alcance 1 continua (`:410-415`) |
| `Classes/BotManager/Jobs/FlashlightRaycastJob.cs` | Lotes por jogador, alocação por ciclo | Reescrito com buffer único (duas fases) | `AUD-09-07` | ✅ no custo. ⚠️ Alcance 1 na detecção (`:290-295`) |
| `Types/Jobs/RaycastJob.cs:138` | Lista de pontos: alcance 1, direção crua | Normaliza e usa o comprimento | Comentário diz `AUD-01-04`, que no relatório do fork é outro achado (limite de IA duplicado) | 🔧 se a hipótese do §8.9 se confirmar; rastreabilidade errada. No fork, a lanterna nem usa mais esse construtor |
| `Classes/BotManager/Jobs/JobManager.cs` | Não limpa a lista | `Jobs.Clear()` | `AUD-01-04` | ➖ |
| `Patches/GameWorld/AddBotComponentPatch.cs` | `Instance.AddBot` | `Instance?.AddBot` | `AUD-01-06` | 🔧 defensiva |

O fork **não** muda:
- os ganchos do BotMeter (os métodos medidos continuam vazios);
- o `TickClassGroup` sem `ShallTick`;
- os bots sem camada que recebem o componente;
- o `RemoveBot` com teste trocado;
- o `CheckAllEnemies` morto.

## 13. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S2-C1 | O custo do SAIN está no tick do mundo, nas peças por bot e nas corrotinas de job, e nunca foi medido. | **Corrigir o BotMeter** (§10) e medir de novo SAIN × vanilla antes de fechar o orçamento do Cortex. É a medição que decide quanto o Cortex precisa ganhar. |
| S2-C2 | Peças sem intervalo próprio, rodando todo frame. | No Cortex, **todo sistema declara frequência e orçamento** (agendador central por fatias, como previsto nas diretrizes de desempenho), sem `ManualUpdate` livre por frame. |
| S2-C3 | O LOD do fork funciona e é a técnica certa, mas só corta bots longe. | **Copiar** o LOD com despertar imediato e **estender** às peças de combate (frequência por distância e visibilidade, não liga/desliga). |
| S2-C4 | Coleções de jogadores que não encolhem; pares jogador×jogador todo frame. | **Uma lista viva só**, com remoção na morte; distâncias e direções em lote a frequência fixa (10–20 Hz), não todo frame. |
| S2-C5 | Busca de caminho direta por inimigo, fora do controle do vanilla. | Passar **toda** busca de caminho do Cortex por um serviço único com orçamento por frame (liga com D-05 do EFT núcleo e WO1 do Waypoints). |
| S2-C6 | Raios em lote com direção crua e alcance 1. | **Testar em jogo** (§8.9) e, no Cortex, montar sempre o comando com direção normalizada e comprimento real. |
| S2-C7 | Componente completo para bots sem camada do SAIN. | O Cortex só cria estado para bots que ele realmente comanda (registro gerado do S01, S1-C1). |
| S2-C8 | Singletons que seguram a raid anterior. | Zerar tudo no fim da raid (o fork já faz parte). |

## Checklist de cobertura (S02)

| Arquivo | Tipos | Seção |
|---|---|---|
| `Patches/GameWorld/*.cs` (5) | `AddGameWorldPatch`, `GetBotControllerPatch`, `AddBotComponentPatch`, `ActivateBotComponentPatch`, `WorldTickPatch` | §2 |
| `Components/GameWorldComponent.cs` | `GameWorldComponent` | §3 |
| `Classes/PlayerManager/*` (menos portas) | `LocationClass`, `GameWorldBase`, `IGameWorldClass`, `PlayerSpawnTracker` | §3.1, §4.1 |
| `Components/PlayerComponent.cs`, `Classes/PlayerTransformClass.cs`, `Components/ISPlayer.cs` | `PlayerComponent`, `PlayerTransformClass`, `ISPlayer` | §4 |
| `Components/BotManagerComponent.cs`, `Classes/BotManager/BotManagerBase.cs`, `Classes/BotManager/BotSpawnController.cs` | `BotManagerComponent`, `BotManagerBase`, `BotSpawnController` | §5 |
| `Components/BotComponent.cs`, `Components/BotComponentBase.cs`, `Classes/Bot/*` (6) , `Classes/ExpirableBool.cs` | `BotComponent`, `BotComponentBase`, `BotBase`, `BotComponentClassBase`, `BotSubClass`, `SAINActivationClass`, `SAINAILimit`, `BotGlobalEventsClass`, `SAINNotLooking`, `OperationResult`, `ExpirableBool` | §6 |
| `Classes/BotManager/Jobs/*` (8), `Types/Jobs/*` (4) | `JobManager`, `BotJobsClass`, `VisionRaycastJob`, `DirectionDataJob`, `PlayerTickData`, `PlayerTickJob`, `EnemyPlaceRaycastJob`, `CalcEnemyPlaceJob`, `EnemyPathVisibilityRaycastJob`, `FlashlightRaycastJob`, `RandomVisiblePointGeneratorJob`, `SainJobTemplate`, `ISainJob`, `RaycastJob`, `PathVisionJob`, `IRaycastJob`, `IBotRaycastJobSingleOwner`, `IBotRaycastJobSingleTarget`, `IDisposableJobFor`, `RandomDir` | §8 |
| `Types/PlayerSmoothing.cs`, `Types/RotationTypes.cs`, `Types/predictivesmooth.cs` | `PredictivePositionSmoother`, `SmoothingDebugger`, `TurnSettings`, `EBotLookMode`, `EBotLookSmoothingMode`, `BotTurnData`, `SmoothTurnConfig`, `PredictiveLookSmoothing` | §9 |

## Errata
- **2026-11-01 (achado ao escrever o S05):** o §4.2 dizia que cada som do cache era "um objeto novo". O `SoundEvent` é uma `readonly struct` (`SAIN/Classes/Player/SoundEvent.cs:7`), então não aloca na heap. O texto foi corrigido. O resto do bloco não muda.
- **2026-11-04 (achado no fechamento):** S2-C1 diz que o custo "nunca foi medido". Vale para o custo **por sistema**. O custo total foi medido na sessão 03: 8 a 10 FPS a mais que o vanilla, cerca de 0,4 ms por bot acordado (`protocolo-teste-ab-sain.md` §8 a §13). O §10 explica por que o medidor não vê o interior.
