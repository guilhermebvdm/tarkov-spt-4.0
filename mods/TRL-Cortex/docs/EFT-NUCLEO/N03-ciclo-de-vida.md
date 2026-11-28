---
title: EFT núcleo — N03 — Ciclo de vida do bot e o esquadrão vanilla
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-28
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# EFT núcleo — N03 — Ciclo de vida do bot e o esquadrão vanilla

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadas, campos, eventos e patches confirmados com `scripts/il-index` (DLLs instaladas). Inventário: [`N03-inventario-membros.md`](N03-inventario-membros.md) (6 arquivos, 659 itens).

## Resumo em linguagem simples

**Ciclo de vida de um bot:**
1. **Pedido de spawn** (onda, boss ou forçado) → `BotSpawner` escolhe zona e pontos.
2. **Criação** (`BotCreatorClass`) → `BotOwner.Create` monta o bot com **~100 subsistemas** (visão, audição, mira, movimento, portas, medicina…).
3. **Pré-ativação** → entra num **grupo** (`BotsGroup`), ganha memória e movimento.
4. **Ativação** → assim que a arma está pronta e o bot está sobre o NavMesh, ativa os subsistemas e o **cérebro**.
5. **Vida** → em todo frame: cérebro (N01) e depois os 27 subsistemas.
6. **Morte ou saída** → avisa o spawner, descarta tudo e sai da lista.

**Achados mais importantes:**
- **O "esquadrão" vanilla coordena informação e busca, mas não manobra.** O `BotsGroup` roda em todo frame, compartilha inimigos e pontos para revistar, **limita quantos membros vão procurar o inimigo** e escolhe a tática do grupo (atacar ou emboscar) pela força do equipamento. Isso é matéria-prima direta para o Squad Coordinator do Cortex. O que ele **não** faz (avanço coordenado, cobertura mútua, quem passa primeiro num corredor) bate com o diagnóstico do Gemini v1 em `arquitetura-trl-cortex.md:32`; o que está errado ali é chamá-lo de "repositório passivo com timers longos (2s a 5s)".
- **Grupos nunca morrem antes do fim da raid:** cada grupo criado roda um update **por frame** até a raid acabar, mesmo vazio. Com spawn dinâmico (TRL-DynamicSpawn), o número de grupos só cresce.
- **O jogo já tem um "modo sono" para bots** (`StandBy`, distâncias de ativar e dormir por zona). Quando o bot dorme, quase todos os subsistemas param, **mas o cérebro continua rodando** (N01). Isso interessa direto ao LOD do Cortex.
- **Bots não colidem entre si:** ao nascer, cada bot desliga a colisão com todos os bots já existentes.
- Cada subsistema por frame do bot é envolvido em `try/catch` que **engole o erro sem log**, como o cérebro (N01).
- Também ficou resolvido que as estatísticas de decisão do N01 são **código de depuração morto**.

---

## 1. Fluxo completo (com quem chama)

| Etapa | Onde | Quem chama (il-index) | Detalhe |
|---|---|---|---|
| Pedido de onda | `BotSpawner.ActivateBotsByWave(BotWaveDataClass)` (`EFT/BotSpawner.cs:380-419`) | `BotsController.ActivateBotsByWave` (`EFT/BotsController.cs:520-526`) | Cria o perfil, sorteia grupo (`ChanceGroup` → 2 a `GROUP_WAVE_SIZE_MAX`), procura a zona por nome (`FirstOrDefault` + lambda `Class1167`) |
| Tentar spawnar | `TryToSpawnInZoneInner` (`:467-560`) | `TryToSpawnInZoneAndDelay`, `SpawnBotByTypeForce`, `method_8` (atraso) | Checa perfis carregados, zona permitida, espaço na zona, limite `MaxBots` (`CheckOnMax`); escolhe pontos (`SpawnSystem.SelectAISpawnPoints`). O que não cabe vira **atraso** (`GClass1884` em `SpawnDelaysService`) |
| Criar o bot | `method_10` (`:955-977`) → `BotCreator.ActivateBot(...)` | `method_7` (`:896-915`) | `BotCreatorClass.method_2` chama **`BotOwner.Create`**; `BotCreatorClass.method_3` chama **`BotOwner.PreActivate`** (il-index `callers`) |
| Montar o bot | `BotOwner.Create` (`EFT/BotOwner.cs:454-587`) | `BotCreatorClass.method_2` (async) | Adiciona o componente, carrega `Settings` por dificuldade e papel, cria ~100 subsistemas (matriz §2) |
| Entrar no grupo | `BotSpawner.GetGroupAndSetEnemies` (`EFT/BotSpawner.cs:318-365`) | passado como fábrica a `ActivateBot` | Reaproveita o grupo existente (zona + lado + papel) ou cria um `BotsGroup` novo (§4) |
| Pré-ativar | `BotOwner.PreActivate` (`EFT/BotOwner.cs:589-609`) | `BotCreatorClass.method_3` | Grupo, cobertura (`Covers.Init`), **`Mover`** e **`Memory`** criados aqui, eventos de vida (`method_4`), **desliga colisão com todos os bots** (`method_0`), estado `PreActive` |
| Registrar | `BotSpawner.method_11` (`:979-1017`) | callback de `ActivateBot` | `Bots.Add` (entra numa fila; efetivado no próximo frame por `AddFromList`), contadores, `OnBotCreated`, `method_12` (callback de morte + todos os grupos da zona), define o líder (`SetBoss`) |
| Ativar | `BotOwner.method_10` (`EFT/BotOwner.cs:938-998`) | `BotOwner.UpdateManual` quando `PreActive` e `WeaponManager.IsReady` | Se não estiver sobre o NavMesh (0,6 m), **teleporta para um ponto aleatório da zona** a cada 1 s (`:1065-1077`); ativa ~45 subsistemas e **`Brain.Activate()`** (N01 §3); qualquer exceção → `ActiveFail` sem log |
| Vida | `BotOwner.UpdateManual` (`:1021-1078`) | `BotsClass.UpdateByUnity` ← `BotsController.method_0` ← `IBotGame.UpdateByUnity` (registrado em `BotsController.Init`) | §3 |
| Morte | `BotOwner.method_6` (`:695-719`) | evento `HealthController.DiedEvent` | Som de corpo, larga a arma estacionária, `BotsController.BotDied` → `BotSpawner.BotDied`, `Dispose`, `IsDead`, perigo na zona, callback |
| Saída do mapa | `BotLeaveData.RemoveFromMap` | — | Também chama `BotOwner.Dispose` (il-index) |
| Fim da raid | `BotsController.StopGettingInfo` (`EFT/BotsController.cs:650-669`) | `IBotGame` (via `ldftn` em `BaseLocalGame.Stop`) | Para conexões, spawner (descarta **todos os grupos**), `Bots.Stop` (descarta todos os bots), eventos, `AICoreController.Stop` |
| Fika | `HostGameController.DespawnBot` | — | Chama `BotOwner.Dispose` (il-index `callers EFT.BotOwner::Dispose --asm eft,fika`) |

### 1.1 Mods instalados que interceptam o ciclo de vida (il-index `patches --target`)
| Método | Mod | Tipo | Observação |
|---|---|---|---|
| `BotOwner.Create` | TRL-DynamicSpawn (`BotSpawnLoggerPatch`) | postfix | Log de spawn |
| `BotOwner.PreActivate` | SAIN (`AddBotComponentPatch`) | postfix | Anexa o componente do SAIN |
| `BotOwner.method_10` (ativar) | SAIN (`ActivateBotComponentPatch`), UNTAR (`BotOwnerActivatePatch`), Waypoints (`PerfTimingPatch`, prefix+postfix) | postfix | Waypoints mede o tempo de ativação |
| `BotOwner.method_11` (trapaças de boss) | SAIN (`BotOwnerActivatePatch`) | **prefix que pode pular o original** | O SAIN desliga analgésico e regeneração dos bosses |
| `BotOwner.UpdateManual` | **TRL-ImmersiveCombatMedicine** (`BotUpdateManualPatch`) | postfix | **Roda em todo frame de todo bot** |
| `StandartBotBrain.Activate` | BigBrain, MoreBotsAPI, spt-custom | postfix (spt-custom também prefix com skip possível) | Ver N01 |

---

## 2. `BotOwner` — o bot

### 2.1 Constantes, estado interno e identidade
| Membro | Linha | O que é |
|---|---|---|
| `DIST_CHECK_NAVMESH` | `:16` | 0,6 m: tolerância para "estar sobre o NavMesh" na ativação |
| `STAY_HEIGHT` / `SIT_HEIGHT` | `:18`, `:20` | Altura da cabeça em pé (1,15 m) e agachado (0,55 m); usada para mirar na última posição do inimigo |
| `PATH_TO_AI` / `PATH_TO_AI_DEBUG` | `:22`, `:24` | Nomes de pasta de recursos (`"AI"`, `"AIDebug"`) |
| `BotCount` | `:26` | Contador **estático** usado para nomear o bot (`"Bot{N}"`, `:476`); nunca é zerado |
| `_botDiedCallback` | `:28` | Callback de morte definido pelo spawner (`SetDieCallback`, `:1130-1133`) |
| `_botState` | `:30` | Estado (`NonActive`/`PreActive`/`Active`/`ActiveFail`/`Disposed`); o setter de `BotState` dispara `OnBotStateChange` (`:274-288`) |
| `_lastHitEvent` | `:32` | Marcado `true` quando os eventos de vida são desligados (`method_8`) |
| `_nextGetGoalTime` | `:34` | Próximo `CalcGoal` (a cada `UPDATE_GOAL_TIMER_SEC`) |
| `_preActivateTime` / `_activateTime` / `ActivateTime` | `:36`, `:38`, `:64` | Momentos da pré-ativação e da ativação |
| `_nextTimeCheckBorn` | `:40` | Próximo teleporte de recuperação quando o bot nasce fora do NavMesh (1 s) |
| `_isLocalGame` | `:52` | Jogo local vs. rede (gravado em `Create`) |
| `LookedTransform` | `:46` | Transform observado (sem escrita neste arquivo) |
| `InertiaonDownSpeedTEMP` / `CollectedAngDownSpeedTEMP` | `:54`, `:56` | Ajustes temporários de inércia (3 e 38), sem uso neste arquivo |
| `KeepZoneOnSpawn` | `:58` | Lê `SpawnProfileData.KeepZoneOnSpawn` |
| `ENEMY_LOOK_AT_ME` | `:62` | Cosseno do ângulo `Mind.ENEMY_LOOK_AT_ME_ANG` (calculado em `Create`, `:478`) |
| `Destination` | `:260` | Alvo atual do `Mover` |
| `AITaskManager` | `:270` | Gerenciador de tarefas do `BotsController` |
| `CanSprintPlayer` | `:306` | O físico do player permite correr? |
| `transform` | `:309` | Bloqueado (`Obsolete`, erro de compilação): o jogo obriga a usar `Player.Transform` |
| `Position` / `Transform` / `WeaponRoot` / `PlayerBones` / `MyHead` | `:313`, `:329`, `:331`, `:335`, `:248` | Posição do corpo, transform do corpo, raiz da arma, ossos e cabeça do `Player` |
| `GroupId` / `TeamId` / `Infiltration` / `AccountId` / `Side` / `Profile` | `:315`–`:327`, `:337` | Dados do perfil do player |
| `ProfileId` / `Id` | `:323`, `:325` | Identificadores copiados do `Player` em `Create` |
| `HealthController` / `InventoryController` / `SearchController` / `AIData` | `:333`, `:339`, `:341`, `:347` | Atalhos para componentes do `Player` |
| `IsAI` | `:349-359` | Lê `AIData.IsAI` (o SAIN força isso a `false` em outro ponto; ver catálogo de patches) |
| `IsInBufferZone` / `BtrState` | `:361`, `:363` | Zona-tampão e estado em relação ao BTR, escritos por outros sistemas |
| `StateIsSuitableForHandInput` / `Rotation` / `Velocity` / `LookDirection` / `MainParts` / `Loyalty` | `:365`–`:383` | Atalhos para o `Player` |
| `ChannelIndex` / `IsYourPlayer` / `CharacterController` / `PlayerBody` | `:371`–`:377` | Implementação de `IPlayer` para bot: canal fixo, nunca é o jogador local, sem controller nem corpo próprios |
| `IsDead` | `:385` | Marcado na morte (`method_6`) e no spawner (`BotDied`) |
| `HasPathAndNotComplete` | `:387` | Atalho do `Mover` |
| `ArmsUpdateMode` / `ArmsUpdateQueue` | `:389`, `:391` | Modo de atualização dos braços do `Player` |
| `VisibleToCameraType` / `IsVisibleToCamera` | `:393`, `:395` | Implementação de `IPlayer`; bot sempre "visível à câmera" |
| `OnBotStateChange` / `OnIPlayerDeadOrUnspawn` | `:397`, `:399` | Eventos de troca de estado e de morte/saída (o BigBrain se inscreve no do `Player`) |
| `Fireport` | `:290-304` | Boca do cano (multicano → primeiro; senão `Fireport`; senão `WeaponRoot`) |
| `Lean` | `:258` | Inclinação desejada (`SetLean`, `:1100-1103`) |
| `GameDateTime` / `StartCorePoint` / `SpawnProfileData` / `SpawnBotZone` / `BotsGroup` / `BotsController` | `:256`, `:254`, `:268`, `:343`, `:272`, `:246` | Contexto de spawn: hora do jogo, ponto-núcleo, perfil de spawn, zona, grupo e controlador |
| `PatrollingData` | `:311` | Dados de patrulha (criados em `PreActivate`) |
| `DecisionProxy` / `DebugMemory` / `DecisionQueue` | `:42`, `:44`, `:250` | Proxy e fila de decisões (`GClass410`, `DecisionQueue`) e memória de depuração (`GClass402`) |

### 2.2 Matriz de ciclo de vida dos subsistemas (gerada do código)
Para cada membro do tipo subsistema: linha onde é **criado** (`Create`/`PreActivate`), **ativado** (`method_10`), chamado **por frame** (`UpdateManual`/`FixedUpdate`), **descartado** (`Dispose`) e **zerado** (`= null` no `Dispose`). "—" = não acontece nesse método.

| Membro (linha) | Tipo | Criado | Ativado (`method_10`) | Por frame (`UpdateManual`/`FixedUpdate`) | Descartado (`Dispose`) | Zerado no `Dispose` |
|---|---|---|---|---|---|---|
| `DecisionProxy` (`:42`) | `GClass410` | :486 | — | — | — | — |
| `DebugMemory` (`:44`) | `GClass402` | :559 | — | — | :750 | :831 |
| `Memory` (`:48`) | `BotMemoryClass` | :598 | :981 | :1052 | :810 | — |
| `Settings` (`:50`) | `BotDifficultySettingsClass` | :472 | :944 | :1053 | — | — |
| `Brain` (`:60`) | `StandartBotBrain` | :485 | :988 | — | :732 | :818 |
| `ENEMY_LOOK_AT_ME` (`:62`) | `float` | :478 | — | — | — | — |
| `LookSensor` (`:66`) | `LookSensor` | :553 | :943 | :1026 | :753 | — |
| `DeadBodyData` (`:68`) | `DeadBodyData` | :543 | — | — | — | — |
| `BotLay` (`:70`) | `BotLay` | :544 | :985 | — | :739 | :824 |
| `Tilt` (`:72`) | `BotTilt` | :545 | — | :1036 | — | — |
| `Exfiltration` (`:74`) | `BotExfiltrationData` | :500 | — | — | — | :846 |
| `GoalCulculator` (`:76`) | `BotCalcGoal` | :501 | — | — | — | — |
| `GoToSomePointData` (`:78`) | `BotGoToPointData` | :520, :546, :550 | — | — | — | — |
| `LookData` (`:80`) | `LookData` | :490 | — | — | — | — |
| `BotLight` (`:82`) | `BotLight` | :488 | — | — | — | — |
| `BotTurnAwayLight` (`:84`) | `BotTurnAwayLight` | :489 | — | — | — | — |
| `CoverSearchInfo` (`:86`) | `BotCoverSearchInfo` | :505 | — | — | — | — |
| `Boss` (`:88`) | `BotBoss` | :532 | — | :1046 | :742 | — |
| `LeaveData` (`:90`) | `BotLeaveData` | :528 | :960 | — | :747 | :829 |
| `BotFollower` (`:92`) | `BotFollower` | :529 | :954, :991 | — | :769 | :838 |
| `NeutralsCheskData` (`:94`) | `BotNeutralsCheskData` | :504 | — | — | :781 | :834 |
| `NightVision` (`:96`) | `BotNightVisionData` | :548 | :977 | :1037 | — | — |
| `LoyaltyData` (`:98`) | `BotLoyaltyData` | :516 | :964 | — | :741 | :825 |
| `MinesData` (`:100`) | `BotMinesData` | :517 | :950 | — | :771 | — |
| `MinesRealtimePlaceFinder` (`:102`) | `BotMinesRealtimePlaceFinder` | — | — | — | — | — |
| `VoxelesPersonalData` (`:104`) | `BotVoxelesPersonalData` | :498 | :942 | — | — | — |
| `AssaultBuildingData` (`:106`) | `BotAssaultBuildingData` | :518 | — | — | :740 | :822 |
| `BotRun` (`:108`) | `BotRun` | :539 | — | — | — | — |
| `Steering` (`:110`) | `BotSteering` | :541 | — | :1060, :1095 | — | — |
| `EnemyLookData` (`:112`) | `BotEnemyLookData` | :525 | — | — | — | — |
| `GrenadeToPortal` (`:114`) | `BotGrenadeToPortal` | :568 | — | :1050 | — | — |
| `FindPlaceToShoot` (`:116`) | `FindPlaceToShootManager` | :519 | — | — | — | — |
| `HealAnotherTarget` (`:118`) | `BotHealAnotherTarget` | :540 | — | — | — | — |
| `NearDoorData` (`:120`) | `BotNearDoorData` | :566 | :974 | :1038 | — | — |
| `RandomPlanItemDropper` (`:122`) | `BotRandomPlanItemDropper` | :514 | :956 | — | :777 | — |
| `PeaceHardAim` (`:124`) | `BotPeaceHardAim` | :507 | :971 | — | :774 | :840 |
| `PeaceLook` (`:126`) | `BotPeaceLook` | :508 | :973 | — | — | :816 |
| `UnityEditorRunChecker` (`:128`) | `BotUnityEditorRunChecker` | :530 | :976 | :1062 | :762 | :835 |
| `DogFight` (`:130`) | `BotDogFight` | :567 | — | :1039 | — | — |
| `PriorityAxeTarget` (`:132`) | `BotPriorityAxeTarget` | :572 | — | — | — | — |
| `FriendChecker` (`:134`) | `BotFriendChecker` | :521 | — | :1040 | — | — |
| `NavMeshCutterController` (`:136`) | `BotNavMeshCutterController` | :493 | :953 | — | :764 | — |
| `BotAvoidDangerPlaces` (`:138`) | `BotAvoidDangerPlaces` | :561 | — | — | — | — |
| `BewarePlantedMine` (`:140`) | `BotBewarePlantedMine` | :560 | :947 | — | :780 | — |
| `BewareGrenade` (`:142`) | `BotBewareGrenade` | :562 | — | — | — | — |
| `BewareBTR` (`:144`) | `BotBewareBTR` | :563 | — | — | — | — |
| `PlayerFollowData` (`:146`) | `BotPlayerFollowData` | :515 | — | — | :752 | — |
| `MoveToEnemyData` (`:148`) | `BotMoveToEnemyData` | :509 | — | — | — | — |
| `ArtilleryDangerPlace` (`:150`) | `ArtilleryDangerPlace` | :564 | — | :1056 | :733 | :819 |
| `BewareArtillery` (`:152`) | `BewareArtillery` | :511 | — | — | — | — |
| `FlashGrenade` (`:154`) | `BotFlashGrenade` | :565 | :970 | — | :765 | — |
| `GrenadeSuicide` (`:156`) | `GrenadeSuicideBotData` | :494 | — | — | — | — |
| `HealingBySomebody` (`:158`) | `BotHealingBySomebody` | :526 | — | — | — | — |
| `PeacefulActions` (`:160`) | `BotPeacefulActions` | :522 | — | — | :767 | — |
| `DeadBodyWork` (`:162`) | `BotDeadBodyWork` | :536 | — | — | — | — |
| `MagazineChecker` (`:164`) | `BotMagazineChecker` | :497 | — | — | — | — |
| `SmokeGrenade` (`:166`) | `BotSmokeGrenade` | :573 | — | — | — | — |
| `SuppressShoot` (`:168`) | `BotSuppressShoot` | :574 | :982 | :1033 | :737 | :823 |
| `SuppressStationary` (`:170`) | `BotSuppressStationary` | :577 | :952 | — | :738 | — |
| `EnemyChooser` (`:172`) | `BotEnemyChooser` | :579 | :948 | — | :748 | :817 |
| `GiftData` (`:174`) | `BotGiftData` | :580 | — | — | :776, :778 | :845 |
| `DangerPointsData` (`:176`) | `BotDangerPointsData` | :578 | — | — | — | — |
| `SuppressGrenade` (`:178`) | `BotSuppressGrenade` | :575 | :986 | — | :736 | :821 |
| `BotBtrData` (`:180`) | `BotBtrData` | :576 | — | — | — | — |
| `ShootData` (`:182`) | `ShootData` | :542 | :972 | :1035 | :770 | — |
| `EnemiesController` (`:184`) | `BotEnemiesController` | :531 | :958 | — | :768 | — |
| `AimingManager` (`:186`) | `AimingManager` | :538 | — | :1043 | — | — |
| `PlanDropItem` (`:188`) | `BotPlanDropItem` | :502 | :949 | — | — | — |
| `StandBy` (`:190`) | `BotStandBy` | :524 | :968 | :1025 | — | — |
| `HeadData` (`:192`) | `BotHeadData` | :491 | — | :1034 | — | — |
| `EatDrinkData` (`:194`) | `BotEatDrinkData` | :495 | :983 | — | :773 | :839 |
| `SecondWeaponData` (`:196`) | `BotSecondWeaponData` | :496 | :984 | — | — | — |
| `Medecine` (`:198`) | `BotMedecine` | :527 | :979 | :1045 | :763 | :836 |
| `RecoilData` (`:200`) | `RecoilData` | :534 | — | :1041 | — | — |
| `CallForHelp` (`:202`) | `BotCallForHelp` | :569 | — | — | — | — |
| `CalledData` (`:204`) | `BotCalledData` | :570 | — | — | :779 | — |
| `Ambush` (`:206`) | `BotAmbushData` | :571 | — | — | — | — |
| `FriendlyTilt` (`:208`) | `BotFriendlyTilt` | :499 | :955 | — | :744 | :826 |
| `LootOpener` (`:210`) | `BotLootOpener` | :535 | — | — | — | — |
| `Covers` (`:212`) | `BotCoversData` | :523 | — | — | :749 | :830 |
| `WeaponManager` (`:214`) | `BotWeaponManager` | :537 | :990 | :1048 | :761 | — |
| `Tactic` (`:216`) | `BotTacticData` | :475 | :957 | :1051 | :743 | — |
| `DoorOpener` (`:218`) | `BotDoorOpener` | :533 | — | :1044 | — | — |
| `Gesture` (`:220`) | `BotGesture` | :551 | — | — | — | — |
| `DangerArea` (`:222`) | `BotDangerArea` | :510 | :966 | — | :746 | :828 |
| `AssaultDangerArea` (`:224`) | `BotAssaultDangerArea` | :512 | :965 | — | — | — |
| `Receiver` (`:226`) | `BotReceiver` | :547 | :961 | — | :803 | :844 |
| `ItemTaker` (`:228`) | `BotItemTaker` | :503 | :946 | — | :775 | :841 |
| `ExternalItemsController` (`:230`) | `BotExternalItemsController` | :506 | :945 | — | :745 | :827 |
| `ItemDropper` (`:232`) | `BotItemDropper` | :513 | :951 | — | — | — |
| `SearchData` (`:234`) | `BotSearchData` | :549 | :978 | — | :751 | :832 |
| `BotPersonalStats` (`:236`) | `BotPersonalStats` | :557 | :967 | — | :811 | — |
| `ShootFromPlace` (`:238`) | `BotShootFromPlace` | :558 | — | — | — | — |
| `WarnData` (`:240`) | `BotWarnData` | :492 | — | :1055 | :754 | :833 |
| `HearingSensor` (`:242`) | `BotHearingSensor` | :555 | :959 | — | :802 | :843 |
| `BotRequestController` (`:244`) | `BotRequestController` | :556 | — | :1049, :1054 | :772 | — |
| `BotsController` (`:246`) | `BotsController` | :479 | — | — | — | — |
| `MyHead` (`:248`) | `BifacialTransform` | :484 | — | — | — | — |
| `DecisionQueue` (`:250`) | `DecisionQueue` | :487 | — | — | — | — |
| `GameEventsData` (`:252`) | `BotGameEventsData` | :600 | — | — | — | — |
| `StartCorePoint` (`:254`) | `AICorePoint` | :473 | — | — | — | — |
| `GameDateTime` (`:256`) | `GameDateTime` | :552 | — | — | — | — |
| `Lean` (`:258`) | `Vector2` | — | — | — | — | — |
| `BotAttackManager` (`:262`) | `BotAttackManager` | :554 | — | — | — | — |
| `Mover` (`:264`) | `BotMover` | :596 | :962 | :1042, :1059, :1096 | :735 | :820 |
| `BotTalk` (`:266`) | `BotTalk` | :474 | :963 | :1047 | — | — |
| `SpawnProfileData` (`:268`) | `IGetProfileData` | — | — | — | — | — |
| `BotsGroup` (`:272`) | `BotsGroup` | — | — | — | — | — |
| `PatrollingData` (`:311`) | `PatrollingData` | :599 | :989 | — | :766, :795 | :837, :842 |
| `ProfileId` (`:323`) | `string` | :482 | — | — | — | — |
| `Id` (`:325`) | `int` | :481 | — | — | — | — |
| `SpawnBotZone` (`:343`) | `BotZone` | — | — | — | — | — |
| `GetPlayer` (`:345`) | `Player` | :480 | — | — | — | — |
| `IsInBufferZone` (`:361`) | `bool` | — | — | — | — | — |
| `BtrState` (`:363`) | `EPlayerBtrState` | — | — | — | — | — |
| `IsDead` (`:385`) | `bool` | — | — | — | — | — |

**Leituras da matriz:**
- `GoToSomePointData` é criado **três vezes** em `Create` (`:520`, `:546`, `:550`); as duas primeiras instâncias viram lixo na hora.
- `GiftData?.Dispose()` é chamado duas vezes (`:776`, `:778`); `PatrollingData = null` aparece duas vezes (`:837`, `:842`). Sem efeito, só redundância.
- `MinesRealtimePlaceFinder` nunca é criado em `BotOwner` (escrito em outro lugar, ou nunca).
- 62 membros são criados e nunca descartados no `Dispose`. Na maioria isso é normal (objetos sem eventos externos); os que se inscrevem em eventos serão conferidos nos N04–N06.

### 2.3 Métodos
| Método | Linha | O que faz | Quando roda / custo |
|---|---|---|---|
| `Create` | `:454-587` | Monta o bot: configura animação de arma, carrega `Settings` (`GClass620.GetSettings(dificuldade, papel, PvE)`), adiciona o componente, cria ~100 subsistemas, liga estamina infinita se `ETERNITY_STAMINA` | Uma vez por bot; **~100 alocações** + uma string interpolada no nome |
| `PreActivate` | `:589-609` | Grupo, zona de visão, cobertura, `Mover`, `WeaponManager.PreActivate`, `Memory`, patrulha, eventos de jogo, `method_4`, `method_0`, estado `PreActive` | Uma vez |
| `PostActivate` | `:611-617` | Se `NonActive`, passa a `PreActive` | Via `BotsClass.CheckActivation` |
| `method_0` | `:619-626` | **Ignora colisão** entre o colisor deste bot e o de **todos** os bots existentes (`EFTPhysicsClass.IgnoreCollision`) | Uma vez; O(bots vivos) |
| `method_10` | `:938-998` | Ativação completa (ver §1); termina com `Brain.Activate()`, `PatrollingData.Activate()`, `WeaponManager.Activate()` e `TryFindBoss` | Uma vez |
| `method_11` | `:1000-1014` | **Trapaças de boss** pela configuração: analgésico permanente, metabolismo desligado, regeneração por minuto | Na ativação; **o SAIN pula** (prefix) |
| `UpdateManual` | `:1021-1078` | Ver §3 | **Todo frame, todo bot** |
| `FixedUpdate` | `:1091-1098` | Mensagem Unity: se o player atualiza na fila de física, roda `Steering` e `Mover` aqui | Todo passo de física, todo bot (só o teste quando não se aplica) |
| `CalcGoal` | `:1085-1089` | Reagenda e pede ao grupo `CalcGoalForBot` → `GoalCulculator.CalcGoalForBot` | A cada `UPDATE_GOAL_TIMER_SEC` |
| `method_2` | `:658-662` | Inscreve `method_3` em `OnPlayerDead` e `method_9` em `BeingHitAction` | Na ativação |
| `method_3` | `:664-671` | Ao morrer com agressor: denuncia o agressor ao grupo como **visível** e processa como acerto | Evento |
| `method_4` | `:673-681` | Inscreve `method_7` (dano), `method_6` (morte) e `method_5` no evento **global** `BotEventHandler.OnBodyBotDead` | Pré-ativação |
| `method_5` | `:683-693` | Se em paz e um corpo cai a menos de `Hearing.DEAD_BODY_SOUND_RAD`: adiciona ponto de busca ao grupo (força 80) | Evento global, **para cada bot vivo** |
| `method_6` | `:695-719` | Morte (ver §1) | Evento |
| `method_7` | `:877-880` | Handler de dano aplicado; só consulta `IsSelfInflicted` e descarta o resultado (sem efeito) | Evento |
| `method_8` | `:898-909` | Desinscreve tudo de `method_2`/`method_4` | No `Dispose` |
| `method_9` | `:911-936` | Ao levar tiro: `StandBy.GetHit` (acorda o bot), marca Scav-jogador como "pode ser morto" se ele atacou um Scav, memória e estatísticas, tempo do último acerto no inimigo, fala "fogo amigo" se mesmo lado | Evento |
| `Dispose` | `:721-847` | Desliga e zera subsistemas em 5 blocos `try/catch` **vazios**, desinscreve eventos (`method_8`), desliga triggers dos colisores, estado `NonActive`. **Se o bot ainda estava `PreActive`, retorna logo no início** (`:725-728`) sem desinscrever nada | Morte, saída, fim da raid, Fika `DespawnBot` |
| `Sprint` | `:648-656` | Correr: fica em pé, **perde o alvo da mira** e repassa ao `Mover` | Sob pedido |
| `GoToPoint` (×2), `GoToByWay`, `StopMove`, `SetTargetMoveSpeed`, `MovementResume`, `MovementPause`, `SetPose` | `:449-452`, `:1135-1151`, `:1105-1128` | Repasses ao `Mover`; `GoToPoint(Vector3)` **força `getUpWithCheck: true`**, ignorando o parâmetro recebido (`:1150`) | Sob pedido |
| `CurrentEnemyTargetPosition` | `:629-637` | Aloca `ShootPointClass` com a parte do corpo do inimigo ou a última posição + `STAY_HEIGHT` | Sob pedido; **aloca por chamada** |
| `method_1` | `:639-646` | Remove informação de uma pessoa do grupo e limpa o alvo se for ela | — |
| `IsEnemyLookingAtMe` (×2) | `:882-896` | O inimigo aponta a arma para mim (cos 15°)? **Alvo do `NoAIESPPatch` do SAIN** | Sob pedido |
| `IsRole` / `IsFollower` | `:849-865` | Testes de papel | Sob pedido |
| `DistTo` / `SDistTo` / `SqrDistHorizontal` | `:867-875`, `:1186-1189` | Distâncias (com e sem raiz, horizontal) | Sob pedido |
| `Disable` / `Deactivate` | `:1016-1019`, `:1080-1083` | Estado `NonActive` | — |
| `SetDieCallback` | `:1130-1133` | Grava o callback de morte | No registro (`BotSpawner.method_12`) |
| `CarePositions` | `:1166-1169` | Posições de atenção das coberturas | — |
| `ShouldApplyDamage` | `:1191-1194` | Pergunta ao `MissController` se o tiro do bot deve causar dano (**erro proposital** do bot) | Por tiro |
| `GetArmsAnimatorCommon` / `SetArmsAnimatorCommon` / `FindItemById` / `PlayerColliderPointOnCenterAxis` / `SetInteractInHands` / `PlantItemLocalOnly` / `UpdateInteractionCast` | `:1171-1184`, `:440-434` | Repasses ao `Player` | — |
| `OnDeserializeFromServer` / `FindRadioTransmitter` / `FindCultistAmulet` / `HasMarkOfUnknown` / `HandleFlareSuccessEvent` / `SayGroupAboutEnemy` / `SetHandle` / `OnDrawGizmos` | `:401-447`, `:1162-1164`, `:1153-1155` | Implementações vazias de `IPlayer` para bot (devolvem `null`/`false` ou não fazem nada) | — |
| `OnDrawGizmosSelected` | `:1157-1160` | Desenho no editor | Só editor |

## 3. O frame de um bot — `BotOwner.UpdateManual`
- Ordem global (N01/BigBrain 02): `BotsController.method_0` roda **o cérebro de todos os bots** (`AICoreController.Update`) e **depois** `Bots.UpdateByUnity` (`EFT/BotsController.cs:304-312`).
- `BotsClass.UpdateByUnity` (`BotsClass.cs:272-289`) chama `UpdateManual` de cada bot dentro de `try/catch`. Exceção → o `Id` do bot vai para `HashSet_1` (**sem log**) e o bot segue no próximo frame. Ao fim, `AddFromList` efetiva os bots novos.
- `UpdateManual` (`EFT/BotOwner.cs:1021-1078`), se `Active` e vivo:
  1. `StandBy.Update()` e `LookSensor.ManualUpdate()` **sempre**;
  2. se o `StandBy` **não** está pausado: `CalcGoal` (temporizador) e os 25 subsistemas restantes (lista no N01 / BigBrain 02), com `Mover` e `Steering` aqui quando a fila do player é `Update`;
  3. se `PreActive` e a arma pronta: tenta ativar (ver §1).
- **Modo sono vanilla (`BotStandBy`):** distâncias por zona (`Modifier.DistToActivate/DistToSleep`, `InitPoints` em `:968`); levar tiro acorda (`StandBy.GetHit`, `:913`). Pausado, o bot só roda `StandBy` + `LookSensor`. **O cérebro (`AICoreController`) continua atualizando o agente desse bot** (N01 §1). Detalhe do `BotStandBy` no N05.
- **Para o Cortex:** o "sono" vanilla é um LOD **parcial**: corta os subsistemas, não o cérebro nem a visão. O LOD do Cortex pode (a) reaproveitar o `StandBy` e (b) cortar também o cérebro dos bots dormindo (interceptando antes do `AICoreController`, BigBrain 90 "o que reabriria").

## 4. `BotsGroup` — o esquadrão vanilla
Criado por `BotSpawner.GetGroupAndSetEnemies` (único chamador do construtor) por **zona + lado + papel** (bosses e seguidores em grupos próprios). Descartado só em `GClass575.Dispose` ← `BotSpawner.Stop` (**fim da raid**).

### 4.1 O que o grupo coordena
| Mecanismo | Onde | Como |
|---|---|---|
| **Inimigos compartilhados** | `Enemies` (`:127`), `AddEnemy` (`:634-715`), `RemoveEnemy` (`:733-747`) | Dicionário pessoa → `BotSettingsClass`; ao adicionar, propaga para a memória de todos os membros (`Memory.AddEnemy`) |
| **Neutros e aliados** | `Neutrals` (`:129`), `Allies` (`:192`), `AddNeutral` (`:823-830`), `AddAlly` (`:503-509`), `IsAlly` (`:406-409`) | Listas de quem não atacar |
| **Quem é inimigo** | `IsPlayerEnemy` (`:355-404`), `method_1` (`:914-933`), `AddEnemyGroupIfAllowed` (`:428-444`), `CheckAndAddEnemy` (`:791-821`), `IsEnemy` (`:832-846`), `ContainsEnemy` (`:869-872`), `IsSuitable` (`:874-877`), `ShallRevengeFor` (`:1245-1260`) | Tipos amigos/aviso/inimigos da configuração, lado (USEC/BEAR/Scav), lealdade de Scav, Marca do Desconhecido, vingança (`REVENGE_BOT_TYPES`); Rogues contra grupos mistos com USEC (`method_1`) |
| **Pontos para revistar** | `PlacesForCheck` (`:275`, capacidade 70), `AddPointToSearch` (`:594-627`), `method_11`/`method_12`/`method_13`/`method_14`/`method_15`, `YoungestPlace` (`:478-501`), `YoungestFastPlace` (`:462-475`), `PlaceChecked` (`:728-731`), `PointChecked` (`:755-759`), `RemoveInfo` (`:629-632`) | Sons e suspeitas viram pontos (perto de cobertura se houver); o mais recente perto do bot é revistado; ao revistar, remove pontos próximos e marca a última posição do inimigo como checada |
| **Limite de quem procura o inimigo** | `method_10` (`:1063-1116`) | Para cada inimigo-alvo, ordena os membros pela distância e libera `CanISearch` só para os N mais próximos (`PERCENT_PERSON_SEARCH`, mínimo `MIN_MAX_PERSON_SEARCH`) e, na primeira passada, só para quem está em tática `Attack`. **É um "token de busca" vanilla.** |
| **Tática do grupo** | `method_16` (`:1200-1216`), `method_17` (`:1218-1224`), `GroupPower` (`:255-266`), `Single_0` (`:268`) | Força do grupo × agressividade média vs. força dos inimigos vistos → `Attack` ou `Ambush` (seguidores de boss não mudam). Se `MAIN_TACTIC_ONLY_ATTACK`, sempre ataque |
| **Fumaça** | `GrenadeSmokePlaces` (`:139`), `AddSmokePlace` (`:574-591`), `IsInSmoke` (`:554-572`) | Fumaça a até 150 m de um membro é registrada por `duration` (temporizador com closure `Class273`) e vira ponto de busca no local do arremesso |
| **Visão do inimigo** | `SetEnemyPos` (`:879-891`), `ReportAboutEnemy` (`:548-552`), `LoseVision` (`:761-769`), `GetVision` (`:771-774`), `SetLastVisionEnemyTimeSence` (`:848-852`) e `SetLastVisionEnemyTimeReal` (`:854-858`), que gravam `EnemyLastSeenTimeSence`/`EnemyLastSeenPositionSence` (`:202`, `:223`: por sentido, ex. som) e `EnemyLastSeenTimeReal`/`EnemyLastSeenPositionReal` (`:205`, `:220`: vista de fato); `IsLastPositionOld`/`method_4`/`method_5` (`:977-1006`) | Última posição vista e sentida de cada inimigo, compartilhada; `OnReportEnemy` avisa quem escuta |
| **Tática** (tipo) | enum `BotCurrentTactic` (`:16-21`): `Attack`, `Ambush`, `Protect` | Valores possíveis da tática do grupo e dos membros |
| **Morte de jogador** | `DeletePlayerCauseDead` (`:749-753`) | Chamado pelo spawner quando um jogador sai: remove dos inimigos (corpo vai para `DeadBodiesController`) e recalcula a tática |
| **Membros** | `Members` (`:136`), `AddMember` (`:953-968`), `method_2` (`:935-951`), `RemoveAlly` (`:511-546`), `Member`/`Contains`/`MembersCount`/`ClosestMemberToPoint`/`GetRandomMember`/`HaveMemberWithRole` | Entrada copia os inimigos para a memória do novo membro; saída reduz a agressividade dos outros (`FRIEND_DEAD_AGR_LOW`), registra o corpo e, se o grupo esvazia, limpa inimigos do mesmo lado |
| **Boss** | `BossGroup` (`:195`), `BossAppear` (`:860-867`), `HaveBoss` (`:1262-1271`), `OnBossSetted` (`:294`), `HaveFollowTarget` (`:1273-1283`) | Grupo de boss e seguidores |
| **Sub-sistemas do grupo** | `GroupTalk` (`:217`), `GroupGrenade` (`:211`), `GroupLaying` (`:214`), `RequestsController` (`:250`), `GroupMarkOfUnknown` (`:208`), `BotGroupWarnData` (`:238`), `LastSoundsController` (`:226`), `CoverPointMaster` (`:229`, **um por grupo**), `GroupDangerAreas` (`:148`), `CurrentEnemies` (`:133`), `DeadBodiesController` (`:235`) | Fala, granada e deitar coordenados, pedidos, aviso, sons, coberturas e áreas de perigo **por grupo**. Detalhes no N05/N06 e no catálogo |

### 4.2 Update por frame de todo grupo — ⚠️ mesmo vazio
- O construtor faz `StaticManager.Instance.StaticUpdate += method_3` (`:345`); o `StaticManager` é um `MonoBehaviour` que dispara `StaticUpdate` **em todo `Update`** (`EFT/StaticManager.cs:103-106`). A remoção só acontece em `Dispose` (`:1242`), chamado **no fim da raid**.
- `method_3` (`:970-975`) roda **todo frame, por grupo**: `GroupMarkOfUnknown.ManualUpdate()`, `GroupDangerAreas.ManualUpdate()` e `method_8` (que, a cada `UPDATE_GOAL_TIMER_SEC`, roda `method_9` → `method_10` + `method_12` + `method_4`).
- **Alocações a cada ciclo de `method_9`:** `method_10` cria **2 dicionários + 1 lista por inimigo-alvo** e um `OrderBy(...).ToArray()` com lambda (`:1065-1091`); `method_12` usa `RemoveAll` com lambda estática (`:1133`).
- **Consequência:** grupos de bots já mortos continuam no `StaticUpdate` até o fim da raid. Com spawn dinâmico, o número de grupos cresce sem limite. ⚠️ ESTIMATIVA: custo pequeno por grupo vazio (dois `ManualUpdate` + temporizador), mas linear no número de grupos já criados.
- **Para o Cortex:** o Squad Coordinator precisa de ciclo de vida próprio (grupo morre quando esvazia) e orçamento por frame. Correção vanilla possível: desinscrever o grupo quando `Members.Count == 0` (avaliar efeitos colaterais em `GroupDangerAreas`).

### 4.3 Outros custos e detalhes do grupo
- `AddEnemy` **aloca a closure `Class274` em toda chamada**, mesmo quando retorna cedo (`:636-637`); com `REACT_ADD_DRUNK_ENEMY`, inscreve um handler em `enemy.AIData.OnBecomeDrunk` que só se desinscreve se o inimigo ficar bêbado (`:689-701`): o player inimigo retém o grupo até o fim da raid.
- `method_0` (`:717-726`) — inscrição em `OnIPlayerDeadOrUnspawn` com `method_18` (`:1291-1296`) — **não tem chamadores** (il-index): código morto.
- `method_6`/`method_7` (`:1008-1045`): validam se um ponto de busca é alcançável com **`new NavMeshPath()` + `NavMesh.CalculatePath` síncrono** a partir do primeiro ponto de spawn da zona (`FirstOrDefault`); com mais de 20 bots, limita a 1 cálculo por segundo, senão calcula sempre.
- `method_13` (`:1136-1165`): cria o ponto de busca perto da cobertura mais próxima, com um `Physics.Raycast` de validação.
- `RemoveAlly` aloca uma lista quando o grupo esvazia (`:526`); `MessageInfoWide`/`MessageInfo` (`:776-789`) montam strings (depuração).
- `GetLastSeenPositions` (`:1181-1186`) usa LINQ e aloca lista.
- `Lock`/`Locked` (`:350-353`, `:178`), `SetAggressiveToAllNewPlayers`/`ForcedAggressiveForNewPlayers` (`:411-414`, `:253`), `TargetMembersCount`/`IsFull` (`:281`, `:284`), `IsFirstMemberAdded`/`RecheckPersonsAfterInit` (`:169`, `:172`: inimigos pedidos antes do primeiro membro ficam guardados e são aplicados ao entrar o primeiro), `GroupsIds` (`:175`, contador estático de ids), `Id`/`Name` (`:241`, `:244`), `InitialBot`/`InitialBotType`/`InitialBotDifficulty`/`InitialFileSettings`/`InitialBotMindSettings`/`InitialBotMindSettings_1`/`DefWildSpawnType` (configuração copiada do primeiro bot), `EnemyPlayerGroups`/`EnemyByGroupsPmcPlayers`/`EnemyByGroupsSavagePlayers` (inimizade por grupo de jogadores), `NextGetGoalTime`/`NextCheckDestination` (temporizadores), `DangerAreasCount`/`AssaultGroupsCount` (contagens das áreas de perigo), `AllyCount`, `AnyBodyShootImmediately` (N01 §6), `Side`, `BotGame`, `BotZone`, `CalcGoalForBot` (`:456-459`), `Dispose` (`:1226-1243`).
- Eventos: `OnEnemyAdd`, `OnEnemyRemove`, `OnAddNeutral`, `OnReportEnemy`, `OnBossSetted`, `OnMemberRemove` (o cérebro de Scav `GClass355` se inscreve, N09), `OnMemberAdd`.
- Classes geradas: `Class272` (lambdas estáticas: `method_0` "já visto", `method_1` força do equipamento, `method_2` distância ao inimigo, `method_3` ponto antigo, `method_4` posição não checada e vivo, `method_5` valor, `method_6` agressividade; campos `class272_0`, `func_0`…`func_5` e `predicate_0` guardam esses delegates em cache: `func_0`, `func_1`, `func_2`, `func_3`, `func_4`, `func_5`), `Class273` (`botsGroup_0`, `place`, `method_0`: remove a fumaça ao fim do temporizador), `Class274` (`botsGroup_0`, `enemy`, `method_0`: remove o inimigo que ficou bêbado), `Class275` (`place`, `method_0`: ponto próximo).

## 5. `BotsClass` — a lista de bots
| Membro | Linha | O que é / faz |
|---|---|---|
| `HashSet_0` / `BotOwners` / `Count` | `:36`, `:58`, `:56` | Bots vivos registrados |
| `List_0` / `Add` / `AddFromList` | `:54`, `:213-216`, `:198-211` | **Fila de entrada**: `Add` só enfileira; `AddFromList` (no fim de cada `UpdateByUnity`) move para `HashSet_0`, registra nas conexões e dispara `OnBotAdd` |
| `HashSet_1` | `:42` | Ids de bots cujo `UpdateManual` lançou exceção (sem log) |
| `Gclass412_0` / `GetConnector` | `:39`, `:259-262` | Conexões (`GClass412`) entre pessoas |
| `action_0`/`OnBotAdd`, `action_1`/`OnBotRemove`, `action_2`/`OnPlayerRemove` | `:45-148` | Eventos de entrada e saída |
| `Remove` | `:218-233` | Tira das conexões, do grupo (`RemoveAlly`) e da lista; dispara `OnBotRemove` |
| `RemovePlayer` / `AddPlayer` | `:235-239`, `:264-270` | Jogadores nas conexões (só Scav é adicionado) |
| `UpdateByUnity` | `:272-289` | §3 |
| `Stop` / `Clear` | `:291-298`, `:241-244` | Fim da raid: `Dispose` em todos e limpa |
| `CheckActivation` | `:246-252` | `PostActivate` em todos |
| `GetListByZone` | `:155-166` | **Aloca uma lista** por chamada; chamada em `TryToSpawnInZoneInner` **com o resultado descartado** (`EFT/BotSpawner.cs:491`) e em `BotZone.HaveFreeSpace` |
| `GetOtherSideRule` / `GetEnemies` / `method_0` | `:168-196` | Filtros LINQ (closures `Class348` com `side`/`method_0` e `Class349` com `BotsClass`/`owner`/`method_0`); `method_0` decide inimizade por chance, tipos amigos, de aviso e inimigos |
| `FirstOrDefault` | `:254-257` | Primeiro bot |
| `BotsClass` (construtor) | `:150-153` | Recebe as conexões |

## 6. `BotsController` — o controlador da raid
| Membro | Linha | O que é / faz |
|---|---|---|
| `Init` | `:165-281` | Prepara coberturas (`AICoversData`), portas, minas, armas estacionárias, tarefas, zonas, configurações (`GClass620`), spawner (`GClass1890`), ondas, **10 inscrições no `BotEventHandler` global** (abates, acertos, granadas, explosões, serviços do Faroleiro e do BTR) e o `UpdateByUnity` do jogo |
| `method_0` | `:304-312` | **O frame da IA** (ver §3 e BigBrain 02 §1.1) |
| `StopGettingInfo` | `:650-669` | Fim da raid (ver §1). As inscrições no `BotEventHandler` **não** são removidas uma a uma: `BotEventHandler.Stop()` zera todos os delegates (`BotEventHandler.cs:1350-1375`). ⚠️ O il-index lista `method_11` como "nunca removido" porque a limpeza é por atribuição (`= null`), não por `-=` |
| `method_3` / `method_4` | `:346-387` | Explosão de granada/foguete: som de tiro a 190 m; se fumaça, registra em **todos os grupos de todas as zonas** e no sistema de visão de fumaça |
| `method_5` | `:389-396` | Granada lançada: calcula o ponto de perigo e avisa **todos os bots** (`BewareGrenade.AddGrenadeDanger`) |
| `method_11` | `:544-581` | Abate: aumenta a agressividade dos bots de outro lado perto do morto (`DEAD_AGR_DIST`); Scav-jogador que mata Scav vira inimigo dos grupos próximos; vingança de boss/seguidor na zona |
| `method_12` | `:583-606` | Acerto de jogador em bot: vira inimigo de todos os grupos da zona e marca o jogador como "pode ser morto" |
| `AddEnemyToAllGroupsInBotZone` / `AddEnemyToAllGroups` | `:608-643` | Propaga agressão a grupos (com exceções: seguidores, Papai Noel, sectários, `NOT_ADD_TO_ENEMY_ON_KILLS`) |
| `method_6` / `method_7` | `:398-406` | Serviços do Faroleiro: Rogues (`OnFriendlyExUsecPurchased`) e Zryachiy (`OnFriendlyZryachiyPurchased`) amigáveis ao jogador que pagou |
| `method_8` / `method_9` / `method_10` | `:408-421` | Serviço do BTR: suporte comprado (com passageiros), suporte encerrado e suporte interrompido por traição |
| `method_1` / `method_2` | `:319-344` | Mapa ponto de patrulha → zona; inicializa `AIPlaceInfo` com as portas |
| `smethod_0` | `:283-293` | Desliga o `ServerSpatialController` não restaurado |
| `GetBossPosition` (×2) / `ZoneSpawnPoints` (×2) / `ZoneNames` (×2) / `AllZonesSpawnPoints` (×2) | `:423-518` | Consultas de zona (implementação de `IZones`); várias com LINQ e `ToArray` (closure estática `Class1152` com `class1152_0`, `func_0`, `func_1`, `method_0`, `method_1`) |
| `ActivateBotsByWave` (×2) / `ActivateBotsWithoutWave` | `:520-542` | Repasses ao spawner |
| `GetClosestZone` / `ClosestBotToPoint` / `GetAllBossPlayers` / `Groups` / `GetSpawner` / `BotDied` / `DestroyInfo` / `AddActivePLayer` / `SetSettings` | `:314-317`, `:645-711`, `:759-795` | Repasses ao spawner, limite de bots e configurações |
| `DevelopmentTeleportBot` (×2) | `:797-835` | Teleporte de desenvolvimento (closure `Class1153` com `requestedPosition`, `closetsGroupPoint`, `botsWithSameCG`, `method_0`, `method_1`) |
| `FindBotControllerEditorOnly` / `DebugUpdateSettingsToAllBots` / `DebugChangeParameter` / `SpawnBossDebug` / `ResetGameDateTime` / `DebugSpawnServerAnyway` / `SetAllPlayersPursuitDebug` / `DebugLogsAboultRemoveEnemies` / `FullBotsCountInfo` / `DebugSpawnErrorCase` | `:300-302`, `:713-790` | Depuração |
| `Disable` | `:295-298` | `CanSpawn = false` |
| Campos | `:59-142` | `OnlineDependenceSettings`, `AllTypes`/`AllTypes_1` (cache de `WildSpawnType`), `Bots`, `CanSpawn`, `BotSpawner`/`BotSpawner_1`, `AICoreController`, `StationaryWeapons`, `Connections`, `CoversData`/`CoversData_1`, `ZonesLeaveController`, `ArtilleryZonesController`, `AILayerLookObstaclesCache` (cache de obstáculos de visão por `GameObject`), `MaxCount`, `BotLocationModifier`, `CutController`, `SpawnControlScenario`, `BotPresets`, `BotScatterings`, `BotTradersServices`/`BotTradersServices_1`, `AiTaskManager`, `EventsController`, `BotGame`, `GameDateTime`, `IsEnable`, `AliveAndLoadingBotsCount`, `AliveLoadingDelayedBotsCount`, `Players`, `PlantedMines`, `BotSpawnLimiter`, `BotSmokesVisionSystem` (fumaça bloqueando visão, atualizado por frame), `IsPvE` (raid local/PvE). Construtor `BotsController` (`:156-163`) cria conexões, lista de bots, serviços e limitador |

## 7. `BotSpawner` — spawn, atrasos e grupos
| Membro | Linha | O que é / faz |
|---|---|---|
| Estado | `:119-206` | `BossSpawner`, `Bots`, `AllBotZones`/`OpenedZones`, `ZonesPatrols`/`ZonesPatrolsSnipe`, `SpawnDelaysService` (fila de atrasos), `AllPlayers` (capacidade 40), `GameEnd`, `FreeForAll`, `BotCreator`, `DeadBodiesController`, `SpawnSystem`, contadores `AllBotsCount`/`FollowersBotsCount`/`BossBotsCount`/`InSpawnProcess`, `DeletedPlayers`/`AddedPlayers` (ids, crescem durante a raid), `BlockedRoles`, `CancellationTokenSource`, `MaxBots`, `Groups` (zona → grupos), `BotGame`, propriedades `IsProfilesLoaded`, `AllBotsWithLoaded`, `AliveAndLoadingBotsCount`, `AllBotsWithDelayed`, `BotsDelayed`, `PlayersCount`; eventos `OnBotCreated`, `OnBotRemoved`, `OnSpawnedWave` |
| Construtor `BotSpawner` | `:208-235` | Separa patrulhas de sniper e normais, cria o `BossSpawner` |
| `GetGroupAndSetEnemies` | `:318-365` | §4 (aloca uma lista de inimigos iniciais) |
| `ActivateBotsByWave` (×2), `ActivateBotsWithoutWave`, `SpawnBotBTR`, `SpawnBotByTypeForce` | `:367-465` | Entradas de spawn (ondas, boss, sem onda, artilheiro do BTR, forçado); a busca da zona pelo nome usa a closure `Class1167` (campo `wave`, `method_0`) |
| `TryToSpawnInZoneInner` / `TryToSpawnInZoneAndDelay` / `TrySpawnFreeAndDelay` / `TrySpawnFreeInner` (abstrato) / `SpawnBotsInZoneOnPositions` | `:467-576`, `:749-758` | §1 |
| `CheckOnMax` | `:421-443` | Quantos spawnam agora e quantos atrasam (limite `MaxBots`) |
| `method_7` / `method_10` / `method_11` / `method_12` | `:896-1032` | Criação e registro (§1); `method_10` aloca um `Stopwatch` e uma closure (`Class1164`: `botSpawner_0`, `data`, `callback`, `shallBeGroup`, `stopWatch`, `method_0`) por bot |
| `method_8` / `method_9` | `:917-953` | Reprocessa atrasos; `method_9` compara dois atrasos |
| `method_4` | `:861-877` | Novo bot vira inimigo ou aliado de **todos os grupos de todas as zonas** (O(grupos)) |
| `method_5` / `method_6` | `:879-894` | Inimigos iniciais (todos se `FreeForAll`) e jogador novo em todos os grupos |
| `method_13` | `:1034-1040` | Player virou "atacante de Scav": todos os bots reavaliam perseguição |
| `BotDied` | `:657-677` | Contadores, `Bots.Remove`, `OnBotRemoved` |
| `DeletePlayer` / `AddPlayer` | `:679-704` | Saída e entrada de jogadores (inscreve `method_13` em `OnBecomeScavAttacker`; desinscreve na saída) |
| `Stop` | `:626-640` | Cancela, descarta atrasos e **todos os grupos**, zera eventos |
| `GetBotDebugData` | `:293-310` | **Sem chamadores**: único lugar que cria `ActorDataStruct` (resolve a pendência do N01; closure `Class1166` com `profileId`, `method_0`, `method_1`) |
| `GetRandomBotZone` / `GetZoneByName` / `SpawnZones` / `GetPmcZones` / `GetClosestZone` (×2) / `method_3` | `:283-291`, `:642-655`, `:445-448`, `:760-775`, `:828-859` | Consultas de zona (closures `Class1165`, `Class1168`, `Class1169` com `canBeSnipe`/`name` e `method_0`) |
| `GetAllBotsNearTarget` / `ClosestBotToPoint` / `GetAllBossPLayers` / `GetPlayer` | `:595-624`, `:273-281` | Varreduras lineares; `GetAllBotsNearTarget` e `GetAllBossPLayers` alocam lista (closure `Class1163`: `class1163_0`, `func_0`, `method_0`) |
| `CanSpawnRole` / `SetBlockedRoles` / `SetMaxBots` / `AddToTargetBackup` / `FillProfilesData` / `GetCancelToken` / `GetDebugSpawnsData` / `FullBotsCountInfo` / `DebugSpawnAnyway` / `SetAllPlayersPursuitDebug` / `DebugLogsAboultRemoveEnemies` / `method_0` / `method_1` / `method_2` | `:237-271`, `:706-747`, `:777-826`, `:1042-1045`, `:312-316`, `:579-593` | Papéis bloqueados, limite, perfis de reserva e funções de depuração (`method_1` vazio) |

## 8. `BotZone` — zona de spawn
| Membro | Linha | O que é / faz |
|---|---|---|
| `DistanceCoef`, `Id`, `CanSpawnBoss`, `SnipeZone`, `HasPmcBotSpawns`, `CoverPointCreatorPresetName` | `:27-59` | Configuração serializada da zona |
| `_maxPersons` / `MaxPersons` | `:35`, `:63` | Lotação (zona de sniper sem valor → 2, `NORMAL_SNIPERS_COUNT_PER_ZONE`, `:31`, `:167-170`) |
| `NORMAL_BOT_COUNT` | `:61` | 10 |
| `PatrolWays`, `SpawnPointMarkers`, `UnSpawnPoints`, `_spawnPoints`/`SpawnPoints` | `:41-47`, `:67-100` | Rotas de patrulha, marcadores, pontos de saída; `SpawnPoints` é calculado uma vez (LINQ, closure estática `Class267`: `class267_0`, `func_0`, `method_0`) |
| `Modifier` | `:52` | `BotLocationModifier` (inclui `DistToActivate`/`DistToSleep` do sono vanilla e `LeaveDist`) |
| `_botsController`, `ZoneNavMeshCutters`, `CenterOfSpawnPoints`, `NameZone`, `ShortName`, `ZoneDangerAreas` | `:54-106` | Contexto, cortadores de NavMesh, centro dos spawns, nomes e áreas de perigo da zona |
| `Awake` / `method_0` / `method_1` | `:108-111`, `:179-198` | Desliga os colisores da zona e dos filhos (menos marcadores) |
| `Init` | `:113-171` | Nome curto, áreas de perigo, restaura pontos de patrulha, **aterra marcadores fora do NavMesh** (`smethod_0` = `SamplePosition` 0,6 m) e calcula o centro |
| `IsValid` | `:200-207` | Tem marcadores e rotas |
| `HaveFreeSpace` | `:221-229` | Lotação livre (aloca lista via `GetListByZone`) |
| `ClearPools` / `OnDrawGizmosSelected` | `:217-219`, `:209-215` | Vazio / editor |

---

## 9. Conclusões do bloco para o Cortex
| # | Conclusão | Uso |
|---|---|---|
| C1 | **O `BotsGroup` já tem inimigos e pontos de busca compartilhados, limite de quem procura e tática de grupo** (§4.1). | O Squad Coordinator do Cortex pode **reaproveitar** o grupo vanilla como fonte de dados (inimigos, pontos) e **substituir** só a decisão (papéis, tokens). Evita reconstruir o compartilhamento de informação. |
| C2 | Grupos rodam `StaticUpdate` todo frame até o fim da raid, mesmo vazios; `method_10` aloca a cada ciclo (§4.2). | Ciclo de vida próprio no coordenador do Cortex; correção vanilla candidata: desinscrever o grupo vazio. |
| C3 | **Sono vanilla (`StandBy`)** corta subsistemas, mas não o cérebro nem o `LookSensor` (§3). | LOD do Cortex: reaproveitar o `StandBy` e cortar também o cérebro dos bots dormindo. |
| C4 | Todo bot tem `try/catch` sem log em `UpdateManual` e em `Dispose`; a ativação falha em silêncio (`ActiveFail`). | Diagnóstico do Cortex: log próprio (limitado por taxa) e verificação de `BotState`. |
| C5 | `Dispose` retorna cedo se o bot está `PreActive` (§2.3) e não desinscreve os eventos globais. | Bot que morre antes de ativar pode deixar `method_5` inscrito no `BotEventHandler` (global, limpo no fim da raid). ⚠️ HIPÓTESE: impacto pequeno; conferir se é possível morrer `PreActive`. |
| C6 | Bots não colidem entre si (§2.3, `method_0`). | O Cortex não pode contar com colisão física para separar bots em portas ou corredores: precisa de reserva de espaço (tokens de porta e de passagem). |
| C7 | `Sprint(true)` faz o bot **perder o alvo da mira** (§2.3). | Na coordenação de avanço com cobertura, correr e mirar são exclusivos no vanilla. |
| C8 | Pontos de interceptação já usados por mods: `PreActivate` (SAIN), `method_10` (SAIN, UNTAR, Waypoints), `method_11` (SAIN), `UpdateManual` (ICM) (§1.1). | O Cortex anexa o próprio componente no mesmo ponto que o SAIN (`PreActivate`/`method_10`), e o ICM continua rodando depois do `UpdateManual`. |
| C9 | A estatística de decisão (N01) é código de depuração morto. | Patch seguro para cortar a string por decisão (N01 §7, item 2). |

## 10. Pendências para os próximos blocos
1. **N05:** `BotStandBy` (regras de sono e despertar), `BotMover` (`Teleport`, `Sprint`, fila de física), `BotTacticData` (agressividade).
2. **N06:** `BotCoversData`, `CoverPointMaster` (um por grupo), `LastSoundsController`, `BotCurrentEnemiesClass`, `PlaceForCheck`.
3. **Catálogo:** `BotCreatorClass` (criação assíncrona, `method_2`/`method_3`), `GClass1890` (spawner concreto), `BossSpawnerClass`, `GClass575` (grupos por zona), `GClass412` (conexões), `BotEventHandler`.
4. ⚠️ Limitação do il-index registrada: eventos limpos por atribuição (`= null`) aparecem como "nunca removidos".

## Checklist de cobertura (N03)
Conferida com `checar_cobertura.py` contra [`N03-inventario-membros.md`](N03-inventario-membros.md), por seção de tipo, com a checagem de frases-padrão.
