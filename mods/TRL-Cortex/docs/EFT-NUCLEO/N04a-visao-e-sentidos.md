---
title: EFT núcleo — N04a — Visão, sentidos e agendador de tarefas da IA
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-28
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# EFT núcleo — N04a — Visão, sentidos e agendador de tarefas da IA

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadas, campos e patches confirmados com `scripts/il-index`. Inventário: [`N04a-inventario-membros.md`](N04a-inventario-membros.md) (7 arquivos, 213 itens).
> **Divisão do N04 (2026-10-28):** o N04 previsto ficou em ~4,6 mil linhas depois de incluir as classes reais de mira (`BotAimingClass`, `GClass605`) e de disparo (`GClass275`), e foi dividido em **N04a** (este: visão e sentidos) e **N04b** (mira e tiro). O `AITaskManager` (agendador de tarefas), previsto no catálogo, foi trazido para cá porque é ele que agenda a visão. O `GClass530` ("BotTargeting") **nunca é instanciado** (il-index `callers GClass530::.ctor` → nenhum); a pedido do usuário, foi analisado no [N04b](N04b-mira-e-tiro.md) §6–§9, com o comparativo contra a mira atual.

## Resumo em linguagem simples

**Como o bot "vê":**
- A checagem de visão (quem está à vista, quão visível) **não roda em todo frame**. É uma **tarefa agendada**: a cada frame, o agendador atualiza só uma fatia dos bots, em rodízio, e o intervalo cresce com o número de bots (0,1 s até 10 bots; no máximo 0,6 s). **O jogo já faz time-slicing da visão**, o Pilar 2 das diretrizes do Cortex.
- A distância de visão é recalculada a cada 10 s (3 s se o bot estiver cego por flash), juntando hora do dia, chuva, neblina, visão noturna e lanterna.
- O campo de visão tem um cone configurável (mais estreito com lanterna ou NVG), e há uma opção de "visão 360°" por configuração.
- A cabeça gira sozinha: olhar para os lados em patrulha, ou virar para o inimigo mais "percebido".

**Pontos para o Cortex:**
- O agendador vanilla é bom, mas **não tem LOD**: um bot dormindo (`StandBy`) ou a 400 m entra no rodízio igual a um em combate.
- **Nenhum mod instalado intercepta a visão vanilla**, nem o SAIN. Se o SAIN faz visão própria por cima, há custo dobrado (a conferir no N06 e no SAIN).
- O vanilla **já tem cone de visão** (o diagnóstico de "raios para trás" era do SAIN, não do jogo).
- Ao ativar um bot com NVG, se o contêiner seguro estiver cheio, **o bot joga itens no chão** para abrir espaço. Ele usa transações de inventário de rede, o que tem relevância para o Fika.
- O comportamento "social" entre bots (inclinar, acenar, comer, mirar de brincadeira perto de um colega) é sorteado uma vez por segundo.

---

## 1. `AITaskManager` — o agendador de tarefas da IA
Criado por `BotsController.Init` (`EFT/BotsController.cs:184`) e atualizado **todo frame** por `BotsController.method_0` (`:309`). Descartado em `StopGettingInfo` (`:666`).

### 1.1 Tarefas regulares (time-slicing) — `Class284`
- `AITaskManager` cria **um único grupo regular**: `EAITaskGroupType.LookSensor` com `new Class284(0.1f, 10, 0.6f)` (`AITaskManager.cs` construtor). Ou seja: `DefaultUpdatePeriod` = 0,1 s, `AverageTaskCount` = 10, `MaxUpdatePeriod` = 0,6 s.
- `RegisterRegularTask(grupo, tarefa)` → `Class284.AddNewTask`: cria um registro `Class285` (`Id`, `Updatable`, `LastUpdateTime = -1`, `RemoveRequested`) e guarda em `Datas` (lista) e `DataById` (dicionário); o par (grupo, id) vai para `DisposeInfoPerUpdatable`. `Int_0` é o próximo id; `Int_1` é a posição do rodízio.
- `UnregisterRegularTask` → `Class284.RemoveTask`: só marca `RemoveRequested`; a remoção real acontece no próximo `UpdateGroup`.
- **`Class284.UpdateGroup()`** — o coração do time-slicing (todo frame):
  1. período alvo = `0,1 s × (N / 10)` se houver mais de 10 tarefas, senão 0,1 s, **limitado a 0,6 s**;
  2. quadros por período = período ÷ `Time.deltaTime`;
  3. tarefas por frame = `ceil(N ÷ quadros por período)`;
  4. continua o rodízio de onde parou (`Int_1`), pula quem foi atualizado há menos que o período e chama `AIPeriodicUpdate(tempo desde a última)` nas escolhidas.
  - **Exemplos** (⚠️ cálculo pela fórmula, não medido): 30 bots a 60 FPS → período 0,3 s, ~2 bots por frame. 60 bots → período 0,6 s, ~2 por frame. 100 bots → período 0,6 s, ~3 por frame (cada bot a ~0,55 s).
- `Class284.Dispose` limpa as listas.
- **Custo:** a cada registro, um `Class285` (só no spawn); o laço é sem alocação; `RemoveAt` na lista é O(N) por remoção (rara).

### 1.2 Tarefas atrasadas (simples) — `GClass607`
- `RegisterDelayedTask(atraso, ação)` e a sobrecarga com `BotOwner`: pegam um `GClass607` de um **pool** (`SimpleTaskDataPool`, via `method_2`) e o colocam em `SimpleTasks`/`SimpleTaskById` com id de `SimpleTasksIdCounter`. Campos do `GClass607`: `Id`, `Task`, `Delay`, `StartTime`, `IsCancelRequested`, `Bot`; `Init` preenche, `Dispose` zera.
- `CancelDelayedTask(id)`: marca `IsCancelRequested`.
- `method_0` (todo frame): percorre `SimpleTasks`; cancelada → sai e volta ao pool (`method_3`); vencida → executa **se o bot for nulo ou estiver `Active`**, dentro de `try/catch` que **registra a exceção** (`GClass398.LogException`), e devolve ao pool se não houve erro.
- `method_1` (todo frame): `UpdateGroup` de cada grupo regular.
- `Update` = `method_0` + `method_1`. `Dispose` limpa tudo.
- **Custo:** os dados da tarefa são reaproveitados (pool), mas a `Action` passada costuma ser uma closure alocada por quem registra.

### 1.3 Para o Cortex
| # | Conclusão |
|---|---|
| A1 | **O time-slicing adaptativo já existe e funciona para a visão.** O Cortex pode **registrar as próprias tarefas** no mesmo agendador (adicionando grupos ao `RegularTasks`) ou replicar a fórmula com LOD. |
| A2 | **Falta LOD:** todo bot vivo e não saído entra no rodízio com o mesmo peso (§2.3, `method_3` só testa morte e saída). Bots dormindo (`StandBy`) continuam "olhando". |
| A3 | O período máximo de 0,6 s é o pior caso de reação visual no vanilla com muitos bots; isso é **latência de percepção**, relevante para a sensação de "bot lento" em raids cheias. |

## 2. `LookSensor` — a visão
### 2.1 Construção, ativação e configuração
- Construtor (`LookSensor.cs:126-155`): converte para cosseno os ângulos de visão `VISIBLE_ANGLE` (`Core.VisibleAngle`), `VISIBLE_ANGLE_LIGHT` (`Look.VISIBLE_ANG_LIGHT`) e `VISIBLE_ANGLE_NIGHTVISION` (`Look.VISIBLE_ANG_NIGHTVISION`) (padrões dos campos em `:10-14`); lê `ShootFromEyes` (`SHOOT_FROM_EYES`) e `IsFullSectorView_1` (`FULL_SECTOR_VIEW`); escolhe a curva de visão do dia (`VisionCurve`: noturna se `SELF_NIGHTVISION`, senão padrão); cria a posição de tiro (`LookSensorShootPosition`: `GClass610` para o artilheiro do BTR, `GClass609` para os demais); cria `CheckEnemiesLookAllData` (`LookAllDataClass`) e guarda o `TaskManager`. Também guarda `BotOwner`, `OwnerTransform`, `WeaponRootTransform` (boca do cano) e `BotSettings`.
- `UpdateZoneValue(zona)` (`:157-160`) e `UpdateGroupsValue(grupo)` (`:210-213`): multiplicam `PreferedFireDist` pelo `DistanceCoef` da zona.
- `Activate` (`:162-168`): calcula a distância de visão (`method_2`), grava `TaskMaxWaitPeriod` (**nunca lido**, il-index), `IsBossOrFollower`, e **registra a visão no agendador** (`RegisterRegularTask(LookSensor)`).
- `Init` (`:170-208`): visão através do mato (`CanLookThroughGrassBySettings`); se não pode e há `LOOK_THROUGH_PERIOD_BY_HIT`, inscreve `method_0` em `BeingHitAction` (levar tiro libera ver através do mato por um tempo); define a máscara de raios (`method_1`); `MaxShootDist` = alcance efetivo da arma × `MAX_DIST_COEF` (mínimo 30 m, ±10% aleatório); `PreferedFireDist` por tipo de arma (pistola/escopeta/rifle; mínimo 20 m, com um `Debug.LogError` de texto informal se ficar abaixo); `WeaponShootDistMaxSqr` (gravado duas vezes, `:206-207`).
- Propriedades: `ShootStartPos` (de onde sai o tiro), `Mask` (camadas de raio), `PreferedShootDist` (50 se `PreferedFireDist` < 1), `MaxShootDist` (200 por padrão), `VisibleDist`, `ClearVisibleDist`, `HourServer`, `CurLookThroughGrass`, `IsFullSectorView`. Campos de estado: `HeadPoint`, `WeaponRootPoint`, `NextUpdateVisibleDist`, `CacheToLookEnemyInfos` (lista reaproveitada, capacidade 16), `LookingThroughGrassTemporary`/`EndLookingThroughGrassTemporary`, `LookObstaclesBuffer` (buffer de 1 colisor para `OverlapCapsuleNonAlloc`).
- **Campos mortos** (il-index `field`): `UpdateTimer`, `LookCount` e `TimeAddTask` não têm leitura nem escrita; `IsTaskCompleted` e `TaskMaxWaitPeriod` são escritos e nunca lidos.

### 2.2 Distância de visão — `method_2` (`:277-301`)
- Só recalcula quando `NextUpdateVisibleDist` vence: **a cada 10 s, ou 3 s se cego por flash**.
- Distância base (`Settings.Current.CurrentVisibleDistance`) × curva da hora do dia (`VisionCurve.Evaluate(hora + minutos/60)`; também grava `HourServer`) × clima (`WeatherVisibilityK`, ignorado se o bot está **em ambiente fechado**, `AIData.IsInside`), com mínimo `MINIMUM_VISIBLE_DIST` → `ClearVisibleDist`.
- Depois a visão noturna (`NightVision.UpdateVision`) e a lanterna (`BotLight.UpdateLightEnable`) ajustam → `VisibleDist`.
- `BotLight.UpdateStrope()` roda a cada chamada (efeito estroboscópico da lanterna).
- `WeatherVisibilityK(rainMax, fogMax, out rainK, out fogK)` (`:422-429`): interpolação 1 → máximo pela chuva (`method_5`) e pela neblina normalizada (`method_4`), multiplicadas. `method_4`/`method_5` (`:396-420`) leem a curva de clima do jogo (0 se não houver controlador de clima).

### 2.3 A checagem periódica — `AIPeriodicUpdate` → `method_3` (`:303-345`)
Chamada pelo agendador (§1.1), **não** por frame. Para bots vivos e que não saíram do mapa:
1. recalcula a distância de visão se vencida (`method_2`);
2. atualiza a posição da arma e de onde sai o tiro (`LookSensorShootPosition.UpdateShootPosition`) e a cabeça (`HeadPoint`);
3. **`CheckAllEnemies`** (`:347-377`): copia os `EnemyInfo` do bot para `CacheToLookEnemyInfos` (lista reaproveitada) e chama `EnemyInfo.CheckLookEnemy` de cada um, **o cálculo de visibilidade de verdade (N06)**, dentro de `try/catch` que, em erro, **remove o inimigo** e registra com `Debug.LogError` (string interpolada). Escolhe o `BestObservedEnemy`: o inimigo mais "percebido" (`VisibilityLevel > 0`) **ainda não visível**;
4. se o bot tem inimigos, não é boss nem seguidor e não está em tática `Protect`: **troca a própria tática para `Ambush` ou `Attack`** conforme a distância do inimigo mais próximo vs. `WeaponManager.AmbushDistance`. Isso **sobrescreve, bot a bot, a tática que o grupo escolhe** (N03 §4.1);
5. relata ao grupo cada inimigo visto (`ReportAboutEnemy`) e grava o último avistamento;
6. pede um novo objetivo (`CalcGoal`) se a checagem pediu.
- `AIPeriodicUpdate` aparece duas vezes no código (pública e implementação explícita de `GInterface13`).
- **Nenhum patch** em `method_3`, `CheckAllEnemies` ou `AITaskManager.Update` nos ~120 plugins instalados (il-index `patches --target`).

### 2.4 Outros métodos
- `ManualUpdate` (`:215-222`), **todo frame** (inclusive com o bot dormindo, N03 §3): só encerra a visão temporária através do mato.
- `IsPointInVisibleSector(ponto)` (`:379-387`): **cone de visão**; com `IsFullSectorView`, sempre verdadeiro. O cosseno usado é `VISIBLE_ANGLE_NIGHTVISION` com NVG ligada, `VISIBLE_ANGLE_LIGHT` com lanterna, senão `VISIBLE_ANGLE`. Chamado por `GClass542.method_4` (checagem de visibilidade de uma parte do corpo; il-index).
- `CheckLookSimple(de, para)` (`:224-231`): raycast cabeça a cabeça.
- `EnoughDistToShoot(out podeCorrerSemMunição)` (`:233-243`): inimigo dentro do alcance máximo da arma? (e longe o bastante para correr sem munição, `RUN_DIST_NO_AMMO_SQRT`).
- `HardToSeeFor(inimigo)` (`:431-434`): **vegetação no caminho?** (`OverlapCapsuleNonAlloc` com a máscara de folhagem, buffer reaproveitado).
- `method_0` (`:254-262`): ao levar tiro, libera ver através do mato por `LOOK_THROUGH_PERIOD_BY_HIT`.
- `method_1(val)` (`:264-275`): máscara de raio com ou sem mato (`HighPolyWithTerrainMask` vs. `...MaskAI`).
- `Dispose` (`:389-394`): desinscreve o tiro, limpa o cache e **desregistra a tarefa**.
- `DrawGizmosSelected` (`:245-252`): só editor.
- **`ShootFromEyes`** é lido pelo controlador de arma do `Player` (`EFT.Player/FirearmController/Class1239.method_0`, il-index): define se o tiro do bot sai dos olhos ou do cano. O SAIN força `SHOOT_FROM_EYES = false` (Gemini v1, a conferir no SAIN).

## 3. `BotHeadData` — giro da cabeça
- Estados `EHeadState` (`Disabled`, `Patrol`, `EnemyVisibility`) em `EHeadState_0`, e direção `EBotHeadDirection` (`Turn`, `LookStraight`) em `DirType`. — `BotHeadData.cs:8-19`, `:36-37`, `:27`
- `ManualUpdate` (**todo frame**, se o bot não dorme): `method_1` (máquina de estados) + `method_3` (gira a cabeça até `TargetHorizontalRotation` a `RotationSpeed`, via `Player.Look`). — `:49-53`, `:56-64`, `:84-93`
- `method_4` (desligado): em paz → patrulha; com `BestObservedEnemy` acima de `VISIBILITY_LEVEL_TO_TURN_HEAD` → olhar o inimigo; senão cabeça reta. — `:95-109`
- `method_5`: velocidade de giro de combate (`HEAD_ROTATE_SPEED`). `method_6`: segue o inimigo mais percebido (`method_0` calcula o ângulo até ele a partir de `LookSensor.HeadPoint`). — `:111-129`, `:55-59`
- `method_7`/`method_8` (patrulha): alterna "virar" (ângulo aleatório até `HEAD_ANG_ROTATE`, a cada `HEAD_TURN_PERIOD_TIME`, se a mira não estiver em `HardAim`) e "olhar reto" (por `HEAD_FRONT_PERIOD_TIME`). Temporizadores `NextHeadChange` e `UpdatePointTimer`. `BotGlobalPatrolSettings_0` atalha as configurações de patrulha; `Single_0` lê o giro atual da cabeça. — `:131-188`, `:39-41`
- `method_2(estado)`: troca de estado com inicialização. — `:66-82`
- ⚠️ **`Debug.Log("[head] patrol bot go to turn state")`** (`:157`): roda em toda volta de "olhar reto" para "virar" de **todo bot em patrulha**. Na Unity, `Debug.Log` em build vai para o log do jogo, com custo de string e de stack trace. ⚠️ HIPÓTESE: se o nível de log do jogo filtra `Log`, o custo cai; conferir no `Player.log` de uma raid.

## 4. `BotNightVisionData` — visão noturna
- `Activate` (**`async void`**, `BotNightVisionData.cs:55-85`): se o capacete tem NVG, **abre espaço no contêiner seguro jogando itens no chão** (`method_2` → `method_3` → `InventoryController.ThrowItem`, `:145-178`; closure `Class243` com `completion` e `method_0` para aguardar cada arremesso); define `HaveNightVision`, o item a guardar (`TradableItem`: o capacete, o NVG ou o conjunto, conforme a blindagem) e o equipa ou guarda (`method_0`). `NightVisionItem` é o componente de NVG; `SlotHeadwear`, o slot do capacete.
- `ManualUpdate` (**todo frame**): a cada 60 s (`CHECK_PERIOD_SEC`, `NextTimeCheck`) reavalia (`method_0`). — `:96-104`
- `method_0` (`:106-128`): se não está cego, liga a NVG quando `ClearVisibleDist < NIGHT_VISION_ON` (tirando do bolso se preciso: `method_4` = `method_6` + `method_5`) e guarda no contêiner seguro quando `> NIGHT_VISION_OFF` (`method_1` → `method_7`). `StopTryingMove` desiste de guardar se não couber. `NightVisionAtPocket` marca a NVG guardada; `UsingNow`, ligada.
- `UpdateVision(dist)` (`:87-94`): com NVG ligada e no rosto, a distância de visão vira `NIGHT_VISION_DIST`.
- `method_5`/`method_6`/`method_7` (`:186-253`): ligar (`Togglable.Set`), recolocar no capacete e guardar no contêiner, **todas via `TryRunNetworkTransaction`** (sincronizadas pela rede).
- **Para o Cortex/Fika:** essas transações de inventário de bot passam pela rede; a conferir no bloco do Fika se o cliente vê o bot "guardando a NVG" e os itens jogados no chão.

## 5. `BotFriendChecker` — comportamento social
- Constantes de distância por ação: `DIST_TO_AIM`, `DIST_TO_LOOK`, `DIST_TO_EAT`, `DIST_TO_TILT`, `DIST_TO_WATCH_WEAPON` (50 m) e `DIST_TO_GESTUS` (20 m); `DistToBeClose` = 50 m. — `BotFriendChecker.cs:8-26`
- Construtor: guarda as conexões (`BotsConnections`, `GClass412`) e duas tabelas de sorteio (`ChancesNoEat` sem comer, `ChancesTotal` com comer), todas com peso 1. — `:40-46`
- `ManualUpdate` (**todo frame**, efetivo a cada 1 s via `NextTimeCheck`): pega o bot conectado mais próximo; se estiver a menos de 50 m, pode "fazer sinal" e há linha de visão (`Physics.Linecast` a 1,5 m de altura), sorteia uma ação: inclinar (`FriendlyTilt`), acenar (`PeacefulActions`), comer (`EatDrinkData`), mirar de brincadeira (`PeaceHardAim`), olhar (`PeaceLook`), mostrar a arma secundária (`SecondWeaponData`) ou nada. Depois espera `PERIOD_NEXT_HELLO_ACTION_SEC`. — `:48-112`
- **Custo:** um `Linecast` por bot por segundo quando há colega próximo.

## 6. `BotTilt` — inclinação (lean)
- `CanITilt`: sorteado uma vez por bot (`TILT_CHANCE`). — `BotTilt.cs:22-26`
- `Set(lado)`: se pode e `CAN_TILT` está ligado, inclina **±5°** fixos por **1,5 s** (`TiltOff`, `CurTilt`, `CoreTilt`, `MovementContext.SetTilt`). — `:43-52`
- `ManualUpdate` (**todo frame**): ao vencer, `Stop` (endireita). — `:28-34`, `:36-41`
- `BotTiltType`: lado atual. — `:18`
- **Para o Cortex:** o lean vanilla é curto e fixo (5°). As doutrinas de "cravado no ângulo" e "espiadinha" (`docs/simulacao-quests-e-objetivos-raid.md`) exigem controlar `SetTilt` diretamente, e o `BotTilt.ManualUpdate` vai desfazer o lean depois de 1,5 s se ele tiver sido ligado por aqui.

## 7. `BotDifficultySettingsClass` — configurações e hostilidade
- Construtor (`BotDifficultySettingsClass.cs:127-135`): papel (`WildSpawnType_0`), dificuldade (`BotDifficulty_0`), curvas (`BotCurvSettings_0`/`Curv`), configurações do arquivo (`FileSettings`/`BotSettingsComponents_0`, via `LocalBotSettingsProviderClass.GetSettings(dificuldade, papel, PvE)`), dispersão (`CurrentScatteringSetting`/`ScatteringSettingsClass`) e as derivadas (`Current`/`Gclass615_0`, criadas em `method_0`, `:269-272`). `HaveDamaged`/`Bool_0`: marcação de dano.
- `Copy` (`:137-143`): cópia com configurações próprias. `ApplyPresetLocation` (`:145-161`): multiplicadores do mapa (precisão, ganho de visão, dispersão, distância de visão, chuva, neblina, perseguição de quem ataca com faca). `ApplyPreset` (`:163-205`): preset com limites (ângulo de visão 50–90°, distância de visão 40–500 m etc.). `Activate` (`:207-215`): valida a dispersão.
- **Hostilidade** (`:283-680`), com listas preguiçosas (preenchidas na primeira chamada) e as `AdditionalHostilitySettings` do mapa (vindas do servidor):
  - `GetAlwaysFriendlyBotTypes` → `List_0`; `GetFriendNoWarnBotTypes` → `List_1`; `GetFriendlyBotTypes` → `List_2`; `GetWarnBotTypes` → `List_3`; `GetEnemyBotTypes` → `List_4`; `GetPotentialByChanceEnemyBotTypes` → `List_5`;
  - `IsEnemyByChance(bot)`: sorteia **uma vez por grupo** e guarda em `List_6` (inimigo) ou `List_7` (não inimigo);
  - `IsPlayerEnemy` / `IsPlayerWarn` / `IsPlayerAlwaysFriends`: comportamento por lado do jogador (USEC/BEAR/Scav) com flags `EWarnBehaviour`;
  - `IgnoreBackendHostility`: chave de depuração.
  - **Custo:** `Enum.HasFlag` em Mono faz **box do enum** (aloca) a cada teste; essas funções rodam em eventos (entrada de inimigo, grupo), não por frame.
- `UpdateManual` (`:265-267`): **vazio**, mas chamado **todo frame** por `BotOwner.UpdateManual` (il-index).
- Depuração por reflection: `SetAttribute`, `GetAttribute`, `DebugChangeParameter`, `DebugUpdateSettingsExternal`.
- **Para o Cortex:** a hostilidade entre facções vem do servidor (`AdditionalHostilitySettings`) e das listas do arquivo de configuração; a diferenciação PMC vs. Scav do Cortex deve **ler** essas regras, não reinventá-las (conferir o lado do servidor no bloco SPT).

---

## 8. Conclusões do bloco para o Cortex
| # | Conclusão | Uso |
|---|---|---|
| C1 | **Time-slicing da visão já existe** (`AITaskManager`, período 0,1–0,6 s adaptado ao número de bots). | Base para o orçamento de CPU do Cortex: registrar tarefas no mesmo agendador ou replicar a fórmula. |
| C2 | O agendador **não tem LOD**: bots dormindo ou distantes "olham" no mesmo ritmo. | Ganho direto do Cortex: peso por distância/relevância no rodízio. |
| C3 | Cada checagem de visão pode **trocar a tática do bot** (ataque/emboscada), passando por cima da tática do grupo. | O Squad Coordinator do Cortex precisa ser a autoridade da tática nos bots dele (ou neutralizar essa troca). |
| C4 | **Nenhum mod intercepta a visão vanilla**; o SAIN faz visão própria (Gemini v1). | Hipótese de **custo dobrado** de visão com o SAIN; o Cortex deve substituir, não somar. |
| C5 | O cone de visão vanilla existe (`IsPointInVisibleSector`). | Corrige uma leitura possível do Gemini v1: o problema de raios "para trás" era do SAIN. |
| C6 | `BotTilt` desfaz qualquer lean após 1,5 s. | As doutrinas de lean do Cortex precisam controlar o tilt diretamente e conviver com isso. |
| C7 | `Debug.Log` na patrulha da cabeça e `BotDifficultySettingsClass.UpdateManual` vazio por frame. | Pequenos custos vanilla, candidatos a corte. |
| C8 | Transações de inventário de bot (NVG, itens jogados) passam pela rede. | Verificar no bloco do Fika. |

## 9. Pendências para os próximos blocos
1. **N04b:** `BotLight` (`UpdateLightEnable`, `UpdateStrope`), mira (`BotAimingClass`, `GClass605`), disparo (`GClass275`), `ShootData`, `RecoilData`, `BotSuppressShoot`, `BotDogFight`, `BotWeaponManager` (`AmbushDistance`).
2. **N06:** `EnemyInfo.CheckLookEnemy`, `GClass542` (visibilidade por parte do corpo), `LookAllDataClass`, `BotEnemiesController.BestObservedEnemy`.
3. **SAIN:** quanto da visão vanilla roda com o SAIN instalado (custo dobrado?) e o `SHOOT_FROM_EYES`.
4. **Fika:** sincronização das transações de inventário dos bots.

## Checklist de cobertura (N04a)
Conferida com `checar_cobertura.py` contra [`N04a-inventario-membros.md`](N04a-inventario-membros.md), por seção de tipo, com a checagem de frases-padrão.
