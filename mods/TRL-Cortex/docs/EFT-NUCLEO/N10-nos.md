---
title: EFT núcleo — N10 — Nós (executores de decisão)
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-11-01
authors: [Saraiva, Claude]
status: catálogo enxuto (revisor Claude, aguardando validação)
executor: Claude (leitura e descrição por tipo; esqueleto por script)
---

# EFT núcleo — N10 — Nós (executores de decisão)

> **Formato enxuto:** cada tipo tem apelido, descrição e frequência escritos pelo revisor a partir da leitura do código; os membros trazem só a declaração e os chamadores (il-index), sem descrição individual.


## 1. Resumo

Os **92 nós concretos** (e 3 classes de parâmetro: `GClass29`, `GClass30`, `GClass31`) que executam as decisões do cérebro. Um nó é uma classe `BotNodeAbstractClass` (`UpdateNodeByMain`, `Dispose`) especializada em `GClass176<T>` (`Awake`, `UpdateNodeByBrain(T)` que converte o dado da decisão com `as T`), `GClass177<T>` (acrescenta `BotOwner_0`), `GClass178` (mira e tiro) e `GClass200<T>` (movimento: porta, mina e perigo). A fábrica `BotActionNodesClass` mapeia **93 decisões** para os nós: **67 são criadas no spawn** (`ActionsList`) e **26 sob demanda** (`CreateNode`); `GClass263` serve a `gesture` e `debugGestus`. **Esta versão (rodada de checagem 3, 2026-11-01) foi reescrita sobre o código**: a anterior trazia o nome da decisão errado em 22 dos 91 títulos e descrevia inicializações que não existem. **O que importa para o Cortex:** o Cortex escolhe uma `BotLogicDecision` e o jogo executa o nó; ele só precisa substituir o nó se quiser outro comportamento de execução. **Achados:** 1. ✅ **Os nós são finos:** dos 85 com `UpdateNodeByBrain` próprio, 27 têm no máximo dois comandos e só chamam um subsistema (`GClass194` suicídio com granada, `195` granada, `196` curar outro, `202` cadáveres, `204` seguir jogador, `230`/`231`/`232` fugir de artilharia/BTR/granada, `235` procurar, `246` machado, `261`/`262` comer e inclinar, `264`–`268` itens e paz, `271`, `273`, `282` espera, `291`, `292`…). O custo está nos subsistemas (N11, N12), não nos nós. 2. ✅ **Física e navegação direta nos nós é rara:** `GClass201` (`Linecast`, `GClass201.cs:34`), `GClass281` (`Linecast`, `GClass281.cs:215`) e os de depuração `GClass256`/`257` (`NavMesh.SamplePosition`, `:44`/`:56`); as classes-mãe `GClass208` (flanco, `NavMesh.CalculatePath`, `GClass208.cs:183`) e `GClass236` (movimento tático, `GClass236.cs:204`, `:376`) calculam caminho. 3. ✅ **`runToCover` com ponto dado só corre enquanto abre porta:** `GClass228` faz `Sprint(!flag)` com `flag = (porta != OpeningDoor)` (`GClass228.cs:17`, `:41`), o inverso dos outros nós de corrida; sem ponto, usa `BotRun.Run` com `flag` normal. Afeta quem usa `GClass31` (cobertura) com `runToCover`. 4. ✅ **`GClass191` (Natal) declara `Dispose` com `new`** (`GClass191.cs:66`): o agente chama o `Dispose` da base e o dele nunca roda. 5. ✅ **`GClass287`** assina `Grenades.OnGrenadeThrowComplete` com uma lambda uma única vez por bot (`Bool_1`, `GClass287.cs:50-55`): não acumula. 6. ✅ **Estado persiste entre usos:** os 67 nós do spawn vivem a raid inteira e a base não tem gancho de ativação (`BotNodeAbstractClass` só tem `UpdateNodeByMain` e `Dispose`); temporizadores e flags como `Float_0` ficam como estavam ao voltar à decisão. 7. ✅ **Teleporte como decisão:** `GClass258` (`teleportToCover`) chama `Mover.Teleport` (usado pelo Zryachiy); `StandBy` (`GClass282`) teleporta pelo subsistema. 8. ✅ **Código de depuração no jogo final:** a fábrica registra 24 decisões `debug*` (23 nós exclusivamente de depuração, de `GClass240` a `GClass308`, mais o `GClass263`, que também serve a `gesture`); alguns enchem a stamina (`Stamina.Current = 10000f`) ou usam `FindObjectOfType` (`GClass254`, `GClass256`).

**Tabela Decisão → Nó** (gerada da fábrica `BotActionNodesClass.cs`, 93 linhas):

| Decisão (`BotLogicDecision`) | Nó | `case` | Criação |
|---|---|---|---|
| `doorOpen` | `GClass259` | `BotActionNodesClass.cs:23` | spawn (`ActionsList`) |
| `warnPlayer` | `GClass289` | `BotActionNodesClass.cs:25` | spawn (`ActionsList`) |
| `shootToSmoke` | `GClass185` | `BotActionNodesClass.cs:27` | spawn (`ActionsList`) |
| `holdPosition` | `GClass278` | `BotActionNodesClass.cs:29` | spawn (`ActionsList`) |
| `runToCover` | `GClass228` | `BotActionNodesClass.cs:31` | spawn (`ActionsList`) |
| `attackMoving` | `GClass205` | `BotActionNodesClass.cs:33` | spawn (`ActionsList`) |
| `attackMovingWithSuppress` | `GClass206` | `BotActionNodesClass.cs:35` | spawn (`ActionsList`) |
| `shootFromPlace` | `GClass276` | `BotActionNodesClass.cs:37` | spawn (`ActionsList`) |
| `goToEnemy` | `GClass223` | `BotActionNodesClass.cs:39` | spawn (`ActionsList`) |
| `heal` | `GClass197` | `BotActionNodesClass.cs:41` | spawn (`ActionsList`) |
| `goToCoverPoint` | `GClass212` | `BotActionNodesClass.cs:43` | spawn (`ActionsList`) |
| `repairMalfunction` | `GClass273` | `BotActionNodesClass.cs:45` | spawn (`ActionsList`) |
| `goToCoverPointTactical` | `GClass238` | `BotActionNodesClass.cs:47` | spawn (`ActionsList`) |
| `goToPointTactical` | `GClass239` | `BotActionNodesClass.cs:49` | spawn (`ActionsList`) |
| `lay` | `GClass198` | `BotActionNodesClass.cs:51` | spawn (`ActionsList`) |
| `search` | `GClass235` | `BotActionNodesClass.cs:53` | spawn (`ActionsList`) |
| `shootFromCover` | `GClass277` | `BotActionNodesClass.cs:55` | spawn (`ActionsList`) |
| `dogFight` | `GClass203` | `BotActionNodesClass.cs:57` | spawn (`ActionsList`) |
| `turnAwayLight` | `GClass288` | `BotActionNodesClass.cs:59` | spawn (`ActionsList`) |
| `standBy` | `GClass282` | `BotActionNodesClass.cs:61` | spawn (`ActionsList`) |
| `suppressFire` | `GClass281` | `BotActionNodesClass.cs:63` | spawn (`ActionsList`) |
| `suppressGrenade` | `GClass195` | `BotActionNodesClass.cs:65` | spawn (`ActionsList`) |
| `throwGrenadeFromPlace` | `GClass287` | `BotActionNodesClass.cs:67` | spawn (`ActionsList`) |
| `runAndThrowGrenadeFromPlace` | `GClass286` | `BotActionNodesClass.cs:69` | spawn (`ActionsList`) |
| `runToEnemy` | `GClass227` | `BotActionNodesClass.cs:71` | spawn (`ActionsList`) |
| `runToEnemyZigZag` | `GClass226` | `BotActionNodesClass.cs:73` | spawn (`ActionsList`) |
| `goToEnemyZigZag` | `GClass225` | `BotActionNodesClass.cs:75` | sob demanda (`CreateNode`) |
| `goToPoint` | `GClass219` | `BotActionNodesClass.cs:77` | spawn (`ActionsList`) |
| `panicSitting` | `GClass260` | `BotActionNodesClass.cs:79` | spawn (`ActionsList`) |
| `runToStationary` | `GClass234` | `BotActionNodesClass.cs:81` | spawn (`ActionsList`) |
| `shootFromStationary` | `GClass280` | `BotActionNodesClass.cs:83` | spawn (`ActionsList`) |
| `suppressStationary` | `GClass284` | `BotActionNodesClass.cs:85` | spawn (`ActionsList`) |
| `healStimulators` | `GClass283` | `BotActionNodesClass.cs:87` | spawn (`ActionsList`) |
| `axeTarget` | `GClass246` | `BotActionNodesClass.cs:89` | spawn (`ActionsList`) |
| `healAnotherTarget` | `GClass196` | `BotActionNodesClass.cs:91` | spawn (`ActionsList`) |
| `oneMeleeAttack` | `GClass242` | `BotActionNodesClass.cs:93` | spawn (`ActionsList`) |
| `grenadeSuicide` | `GClass194` | `BotActionNodesClass.cs:95` | spawn (`ActionsList`) |
| `leaveMap` | `GClass243` | `BotActionNodesClass.cs:97` | spawn (`ActionsList`) |
| `deadBody` | `GClass202` | `BotActionNodesClass.cs:99` | spawn (`ActionsList`) |
| `friendlyTilt` | `GClass262` | `BotActionNodesClass.cs:101` | spawn (`ActionsList`) |
| `eatDrink` | `GClass261` | `BotActionNodesClass.cs:103` | spawn (`ActionsList`) |
| `watchSecondWeapon` | `GClass271` | `BotActionNodesClass.cs:105` | spawn (`ActionsList`) |
| `peaceHardAim` | `GClass267` | `BotActionNodesClass.cs:107` | spawn (`ActionsList`) |
| `peaceLook` | `GClass268` | `BotActionNodesClass.cs:109` | spawn (`ActionsList`) |
| `gesture` | `GClass263` | `BotActionNodesClass.cs:111` | spawn (`ActionsList`) |
| `debugGestus` | `GClass263` | `BotActionNodesClass.cs:169` | sob demanda (`CreateNode`) |
| `peaceful` | `GClass266` | `BotActionNodesClass.cs:113` | spawn (`ActionsList`) |
| `botDropItem` | `GClass264` | `BotActionNodesClass.cs:115` | spawn (`ActionsList`) |
| `botTakeItem` | `GClass265` | `BotActionNodesClass.cs:117` | spawn (`ActionsList`) |
| `followerPatrol` | `GClass248` | `BotActionNodesClass.cs:119` | spawn (`ActionsList`) |
| `alternativePatrol` | `GClass247` | `BotActionNodesClass.cs:121` | spawn (`ActionsList`) |
| `simplePatrol` | `GClass250` | `BotActionNodesClass.cs:123` | spawn (`ActionsList`) |
| `runAwayGrenade` | `GClass232` | `BotActionNodesClass.cs:125` | spawn (`ActionsList`) |
| `runAwayArtillery` | `GClass230` | `BotActionNodesClass.cs:127` | sob demanda (`CreateNode`) |
| `runAwayBTR` | `GClass231` | `BotActionNodesClass.cs:129` | spawn (`ActionsList`) |
| `followMeRequest` | `GClass215` | `BotActionNodesClass.cs:131` | spawn (`ActionsList`) |
| `runToCoverZigZag` | `GClass229` | `BotActionNodesClass.cs:133` | spawn (`ActionsList`) |
| `flashed` | `GClass188` | `BotActionNodesClass.cs:135` | spawn (`ActionsList`) |
| `teleportToCover` | `GClass258` | `BotActionNodesClass.cs:137` | spawn (`ActionsList`) |
| `crawl` | `GClass207` | `BotActionNodesClass.cs:139` | spawn (`ActionsList`) |
| `moveStealthy` | `GClass210` | `BotActionNodesClass.cs:141` | spawn (`ActionsList`) |
| `plantMine` | `GClass272` | `BotActionNodesClass.cs:143` | spawn (`ActionsList`) |
| `attackMovingFlank` | `GClass209` | `BotActionNodesClass.cs:145` | spawn (`ActionsList`) |
| `deactivateMine` | `GClass201` | `BotActionNodesClass.cs:147` | spawn (`ActionsList`) |
| `goToLootPointNode` | `GClass245` | `BotActionNodesClass.cs:149` | spawn (`ActionsList`) |
| `goToExfiltrationPointNode` | `GClass244` | `BotActionNodesClass.cs:151` | spawn (`ActionsList`) |
| `khorovodChristmasEvent` | `GClass191` | `BotActionNodesClass.cs:153` | spawn (`ActionsList`) |
| `doGiftChristmasEvent` | `GClass192` | `BotActionNodesClass.cs:155` | spawn (`ActionsList`) |
| `summon` | `GClass193` | `BotActionNodesClass.cs:157` | spawn (`ActionsList`) |
| `followPlayer` | `GClass204` | `BotActionNodesClass.cs:159` | spawn (`ActionsList`) |
| `debugMove` | `GClass252` | `BotActionNodesClass.cs:161` | sob demanda (`CreateNode`) |
| `debugRun` | `GClass255` | `BotActionNodesClass.cs:163` | sob demanda (`CreateNode`) |
| `debugDrop` | `GClass291` | `BotActionNodesClass.cs:165` | sob demanda (`CreateNode`) |
| `debugTake` | `GClass292` | `BotActionNodesClass.cs:167` | sob demanda (`CreateNode`) |
| `debugMeleeChange` | `GClass295` | `BotActionNodesClass.cs:171` | sob demanda (`CreateNode`) |
| `debugGrenade` | `GClass296` | `BotActionNodesClass.cs:173` | sob demanda (`CreateNode`) |
| `debugLay` | `GClass297` | `BotActionNodesClass.cs:175` | sob demanda (`CreateNode`) |
| `debugMelee` | `GClass299` | `BotActionNodesClass.cs:177` | sob demanda (`CreateNode`) |
| `debugShuttle` | `GClass253` | `BotActionNodesClass.cs:179` | sob demanda (`CreateNode`) |
| `debugTacticalShuttle` | `GClass240` | `BotActionNodesClass.cs:181` | sob demanda (`CreateNode`) |
| `debugRotateHead` | `GClass300` | `BotActionNodesClass.cs:183` | sob demanda (`CreateNode`) |
| `debugRotate` | `GClass301` | `BotActionNodesClass.cs:185` | sob demanda (`CreateNode`) |
| `debugRotateLay` | `GClass302` | `BotActionNodesClass.cs:187` | sob demanda (`CreateNode`) |
| `debugRunToPoint` | `GClass256` | `BotActionNodesClass.cs:189` | sob demanda (`CreateNode`) |
| `debugShoot` | `GClass304` | `BotActionNodesClass.cs:191` | sob demanda (`CreateNode`) |
| `debugStationary` | `GClass305` | `BotActionNodesClass.cs:193` | sob demanda (`CreateNode`) |
| `debugWeaponChange` | `GClass307` | `BotActionNodesClass.cs:195` | sob demanda (`CreateNode`) |
| `debugStationaryInstantTake` | `GClass306` | `BotActionNodesClass.cs:197` | sob demanda (`CreateNode`) |
| `debugRunToCloseCover` | `GClass254` | `BotActionNodesClass.cs:199` | sob demanda (`CreateNode`) |
| `debugZigZagRunNode` | `GClass257` | `BotActionNodesClass.cs:201` | sob demanda (`CreateNode`) |
| `debugMeds` | `GClass298` | `BotActionNodesClass.cs:203` | sob demanda (`CreateNode`) |
| `debugtacticalMove` | `GClass241` | `BotActionNodesClass.cs:205` | sob demanda (`CreateNode`) |
| `debugToggleLauncher` | `GClass308` | `BotActionNodesClass.cs:207` | sob demanda (`CreateNode`) |

## 2. Quem chama

Gerada pelo `gerar_esqueleto.py` a partir do il-index. **Entradas externas:** métodos do tipo chamados por outro tipo, sem o ciclo de vida do `BotOwner` (`Create`, `method_10`, `Dispose`). **Classe:** heurística pelo nome do chamador (`UpdateNodeByBrain` = nó, a cada frame enquanto a decisão dura; `GetDecision`/`ShallUseNow`/`FindPoint`/`End…` = camada; ponteiro = delegado ou evento; resto = outro). Tipo que entra por evento aparece como "só ciclo de vida" (a inscrição fica no `Activate`): veja "Inscrições em evento" no catálogo. A última coluna é do executor, com citação.

| Tipo | Entradas externas (método ← chamador) | Classe | Frequência real e trava interna |
|---|---|---|---|
| `GClass185` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `shootToSmoke` dura; criado no spawn. |
| `GClass188` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `flashed` dura; criado no spawn. |
| `GClass191` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `khorovodChristmasEvent` dura; criado no spawn. |
| `GClass192` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `doGiftChristmasEvent` dura; criado no spawn. |
| `GClass193` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `summon` dura; criado no spawn. |
| `GClass194` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `grenadeSuicide` dura; criado no spawn. |
| `GClass195` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `suppressGrenade` dura; criado no spawn. |
| `GClass196` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `healAnotherTarget` dura; criado no spawn. |
| `GClass197` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `heal` dura; criado no spawn. |
| `GClass198` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `lay` dura; criado no spawn. |
| `GClass201` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `deactivateMine` dura; criado no spawn. |
| `GClass202` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `deadBody` dura; criado no spawn. |
| `GClass203` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `dogFight` dura; criado no spawn. |
| `GClass204` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `followPlayer` dura; criado no spawn. |
| `GClass205` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `attackMoving` dura; criado no spawn. |
| `GClass206` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `attackMovingWithSuppress` dura; criado no spawn. |
| `GClass207` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `crawl` dura; criado no spawn. |
| `GClass209` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `attackMovingFlank` dura; criado no spawn. |
| `GClass210` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `moveStealthy` dura; criado no spawn. |
| `GClass212` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `goToCoverPoint` dura; criado no spawn. |
| `GClass215` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `followMeRequest` dura; criado no spawn. |
| `GClass219` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `goToPoint` dura; criado no spawn. |
| `GClass223` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `goToEnemy` dura; criado no spawn. |
| `GClass225` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `goToEnemyZigZag` dura; criado sob demanda. |
| `GClass226` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `runToEnemyZigZag` dura; criado no spawn. |
| `GClass227` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `runToEnemy` dura; criado no spawn. |
| `GClass228` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `runToCover` dura; criado no spawn. |
| `GClass229` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `runToCoverZigZag` dura; criado no spawn. |
| `GClass230` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `runAwayArtillery` dura; criado sob demanda. |
| `GClass231` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `runAwayBTR` dura; criado no spawn. |
| `GClass232` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `runAwayGrenade` dura; criado no spawn. |
| `GClass234` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `runToStationary` dura; criado no spawn. |
| `GClass235` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `search` dura; criado no spawn. |
| `GClass238` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `goToCoverPointTactical` dura; criado no spawn. |
| `GClass239` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `goToPointTactical` dura; criado no spawn. |
| `GClass240` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugTacticalShuttle` dura; criado sob demanda. |
| `GClass241` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugtacticalMove` dura; criado sob demanda. |
| `GClass242` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `oneMeleeAttack` dura; criado no spawn. |
| `GClass243` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `leaveMap` dura; criado no spawn. |
| `GClass244` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `goToExfiltrationPointNode` dura; criado no spawn. |
| `GClass245` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `goToLootPointNode` dura; criado no spawn. |
| `GClass246` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `axeTarget` dura; criado no spawn. |
| `GClass247` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `alternativePatrol` dura; criado no spawn. |
| `GClass248` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `followerPatrol` dura; criado no spawn. |
| `GClass250` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `simplePatrol` dura; criado no spawn. |
| `GClass252` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugMove` dura; criado sob demanda. |
| `GClass253` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugShuttle` dura; criado sob demanda. |
| `GClass254` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugRunToCloseCover` dura; criado sob demanda. |
| `GClass255` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugRun` dura; criado sob demanda. |
| `GClass256` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugRunToPoint` dura; criado sob demanda. |
| `GClass257` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugZigZagRunNode` dura; criado sob demanda. |
| `GClass258` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `teleportToCover` dura; criado no spawn. |
| `GClass259` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `doorOpen` dura; criado no spawn. |
| `GClass260` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `panicSitting` dura; criado no spawn. |
| `GClass261` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `eatDrink` dura; criado no spawn. |
| `GClass262` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `friendlyTilt` dura; criado no spawn. |
| `GClass263` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `gesture` dura; criado no spawn. |
| `GClass264` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `botDropItem` dura; criado no spawn. |
| `GClass265` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `botTakeItem` dura; criado no spawn. |
| `GClass266` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `peaceful` dura; criado no spawn. |
| `GClass267` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `peaceHardAim` dura; criado no spawn. |
| `GClass268` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `peaceLook` dura; criado no spawn. |
| `GClass271` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `watchSecondWeapon` dura; criado no spawn. |
| `GClass272` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `plantMine` dura; criado no spawn. |
| `GClass273` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `repairMalfunction` dura; criado no spawn. |
| `GClass276` | `method_1` ← `GClass277::UpdateNodeByBrain`; `method_2` ← `GClass277::method_6` | nó, outro | A cada frame enquanto a decisão `shootFromPlace` dura; criado no spawn. |
| `GClass277` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `shootFromCover` dura; criado no spawn. |
| `GClass278` | `Look` ← `GClass279::Look` | outro | A cada frame enquanto a decisão `holdPosition` dura; criado no spawn. |
| `GClass280` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `shootFromStationary` dura; criado no spawn. |
| `GClass281` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `suppressFire` dura; criado no spawn. |
| `GClass282` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `standBy` dura; criado no spawn. |
| `GClass283` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `healStimulators` dura; criado no spawn. |
| `GClass284` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `suppressStationary` dura; criado no spawn. |
| `GClass286` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `runAndThrowGrenadeFromPlace` dura; criado no spawn. |
| `GClass287` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `throwGrenadeFromPlace` dura; criado no spawn. |
| `GClass288` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `turnAwayLight` dura; criado no spawn. |
| `GClass289` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `warnPlayer` dura; criado no spawn. |
| `GClass291` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugDrop` dura; criado sob demanda. |
| `GClass292` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugTake` dura; criado sob demanda. |
| `GClass295` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugMeleeChange` dura; criado sob demanda. |
| `GClass296` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugGrenade` dura; criado sob demanda. |
| `GClass297` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugLay` dura; criado sob demanda. |
| `GClass298` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugMeds` dura; criado sob demanda. |
| `GClass299` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugMelee` dura; criado sob demanda. |
| `GClass300` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugRotateHead` dura; criado sob demanda. |
| `GClass301` | `UpdateNodeByBrain` ← `GClass302::UpdateNodeByBrain` | nó | A cada frame enquanto a decisão `debugRotate` dura; criado sob demanda. |
| `GClass302` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugRotateLay` dura; criado sob demanda. |
| `GClass304` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugShoot` dura; criado sob demanda. |
| `GClass305` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugStationary` dura; criado sob demanda. |
| `GClass306` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugStationaryInstantTake` dura; criado sob demanda. |
| `GClass307` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugWeaponChange` dura; criado sob demanda. |
| `GClass308` | só ciclo de vida ou nenhuma | — | A cada frame enquanto a decisão `debugToggleLauncher` dura; criado sob demanda. |
| `GClass29` | só ciclo de vida ou nenhuma | — | Criado pelas camadas a cada decisão que o usa. |
| `GClass30` | só ciclo de vida ou nenhuma | — | Criado pelas camadas a cada decisão que o usa. |
| `GClass31` | só ciclo de vida ou nenhuma | — | Criado pelas camadas a cada decisão que o usa. |

## 3. Catálogo

## `GClass185` — AimingToSmoke

`GClass185.cs`, 18 linhas, herda de `GClass178`. Declaração: `public class GClass185 : GClass178` (`GClass185.cs:5`), corpo até `:18`.

`GClass185` (AimingToSmoke), herda de `GClass178`; decisão `shootToSmoke` (`BotActionNodesClass.cs:27`), criado no spawn (`ActionsList`). Mira em direção ao lugar de onde o bot deve atirar a granada de fumaça: `GetTarget` devolve `SmokeGrenade.PlaceToShoot` (`GClass185.cs:14-17`). Sem corpo próprio além do alvo; o tiro é da classe-mãe de mira (`GClass178`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Estado:**
  - `_checkIsReady` (`GClass185.cs:7`): `public override bool _checkIsReady => false;`
- **Métodos:**
  - `GClass185` (`GClass185.cs:9`): `public GClass185(BotOwner bot)`
  - `GetTarget` (`GClass185.cs:14`): `public override Vector3? GetTarget()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass188` — FlashedNode

`GClass188.cs`, 96 linhas, herda de `GClass178`. Declaração: `public class GClass188 : GClass178` (`GClass188.cs:6`), corpo até `:96`.

`GClass188` (FlashedNode), herda de `GClass178`; decisão `flashed` (`BotActionNodesClass.cs:135`), criado no spawn (`ActionsList`). Reação a flashbang: a cada frame para o movimento (`Mover.Stop()`) e interpola (`Vector3.Lerp`, fração `Float_1`) entre dois pontos (`Vector3_1` e `Vector3_2`), que `method_2` renova quando o tempo `Float_2` vence; `GetTarget` devolve o ponto interpolado, então a mira varre entre esses pontos. Desenha cruzes de depuração (`DrawCross`) a cada frame (`GClass188.cs:44-63`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time > Float_2)` (`GClass188.cs:47`), `Float_2 = Time.time + Float_3;` (`GClass188.cs:83`)
- **Estado:**
  - `Float_1` (`GClass188.cs:9`): `public float Float_1;`
  - `Vector3_1` (`GClass188.cs:12`): `public Vector3 Vector3_1;`
  - `Vector3_2` (`GClass188.cs:15`): `public Vector3 Vector3_2;`
  - `Vector3_3` (`GClass188.cs:18`): `public Vector3 Vector3_3;`
  - `Float_2` (`GClass188.cs:21`): `public float Float_2;`
  - `Float_3` (`GClass188.cs:24`): `public float Float_3;`
  - `Float_4` (`GClass188.cs:27`): `public float Float_4 = 0.6f;`
  - `Int_0` (`GClass188.cs:30`): `public int Int_0 = 1;`
  - `Int_1` (`GClass188.cs:33`): `public int Int_1 = 1;`
- **Métodos:**
  - `DrawCross` (`GClass188.cs:35`): `public static void DrawCross(Vector3 v, Color c)` — chamadores (il-index): `GClass188::UpdateNodeByBrain` ×3
  - `GClass188` (`GClass188.cs:39`): `public GClass188(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass188.cs:44`): `public override void UpdateNodeByBrain(GClass27 data)` — chamadores (il-index): **nenhum**
  - `GetTarget` (`GClass188.cs:64`): `public override Vector3? GetTarget()` — chamadores (il-index): **nenhum**
  - `method_2` (`GClass188.cs:69`): `public void method_2()` — chamadores (il-index): `GClass188::UpdateNodeByBrain`
  - `method_3` (`GClass188.cs:86`): `public Vector3 method_3()` — chamadores (il-index): `GClass188::method_2` ×2
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass191` — BotKhorovodNode

`GClass191.cs`, 70 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass191 : GClass177<GClass26>` (`GClass191.cs:7`), corpo até `:70`.

`GClass191` (BotKhorovodNode), herda de `GClass177<GClass26>`; decisão `khorovodChristmasEvent` (`BotActionNodesClass.cs:153`), criado no spawn (`ActionsList`). Evento de Natal (roda em volta da árvore): se não está perto do ponto da árvore (`ChristmasTreePoI_0`), vai a ele (`GoToSomePointData.SetPoint`/`UpdateToGo`, olhando na direção do movimento); perto, consulta o `KhorovodGameEvent`. Tem callbacks de dano (`method_0`) e de granada (`method_1`) e **declara `Dispose` com `new`** (`GClass191.cs:66`), então o `Dispose` que o agente chama é o da base e o dele nunca roda.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `BotOwner_0.GetPlayer.BeingHitAction += method_0;` (`GClass191.cs:38`), `bewareGrenade.OnBewareGrenade = (Action<Grenade>)Delegate.Combine(bewareGrenade.OnBewareGrenade, new Action<Grenade>(method_1));` (`GClass191.cs:40`), `BotOwner_0.GetPlayer.BeingHitAction -= method_0;` (`GClass191.cs:68`)
- **Estado:**
  - `ChristmasTreePoI_0` (`GClass191.cs:9`): `public ChristmasTreePoI ChristmasTreePoI_0 => BotOwner_0.GameEventsData.KhorovodGameEvent.ChristmasTree;`
- **Métodos:**
  - `GClass191` (`GClass191.cs:11`): `public GClass191(BotOwner bot)`
  - `method_0` (`GClass191.cs:16`): `public void method_0(DamageInfoStruct di, EBodyPart bp, float t)` — chamadores (il-index): `GClass191::Dispose` (ponteiro), `GClass191::UpdateNodeByBrain` (ponteiro)
  - `method_1` (`GClass191.cs:21`): `public void method_1(Grenade grenade)` — chamadores (il-index): `GClass191::UpdateNodeByBrain` (ponteiro)
  - `UpdateNodeByBrain` (`GClass191.cs:26`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `Dispose` (`GClass191.cs:66`): `public new void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass192` — GiftNode

`GClass192.cs`, 132 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass192(BotOwner bot) : GClass177<GClass26>(bot)` (`GClass192.cs:11`), corpo até `:132`.

`GClass192` (GiftNode), herda de `GClass177<GClass26>`; decisão `doGiftChristmasEvent` (`BotActionNodesClass.cs:155`), criado no spawn (`ActionsList`). Entrega de presente (Natal): a cada frame faz gestos (`ComeWithMeGesture` ou `ThereGesture`), olha para o jogador-alvo do presente (`GiftData.GiftTarget`) e chama `method_0` quando o tempo `Float_4` passa; se o jogador está a 5 m ou menos e `Float_2` já passou, chama `method_1` (`GClass192.cs:55-77`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time > Float_3 + 5f && !BotOwner_0.GiftData.GiftTarget.TargetLost())` (`GClass192.cs:57`), `Float_4 = Time.time + 2.4f;` (`GClass192.cs:65`), `if (Time.time > Float_4)` (`GClass192.cs:69`), `if (BotOwner_0.GiftData.IsPlayerOnDistance(BotOwner_0.GiftData.GiftTarget.player, 5f) && Float_2 < Time.time)` (`GClass192.cs:73`), `Float_2 = Time.time + 5f;` (`GClass192.cs:82`), `Float_2 = Time.time + 5f;` (`GClass192.cs:122`)
  - Inscrições em evento: `BotOwner_0.ItemDropper.OnItemDrop += method_2;` (`GClass192.cs:118`), `BotOwner_0.ItemDropper.OnItemDrop -= method_2;` (`GClass192.cs:130`)
  - Laços: `for (int num2 = 0; num2 < count; num2++)` (`GClass192.cs:111`)
  - Alocações: `public EquipmentSlot[] EquipmentSlot_0 = new EquipmentSlot[1] { EquipmentSlot.SecuredContainer };` (`GClass192.cs:41`), `List<Item> list = BotOwner_0.GetPlayer.InventoryController.Inventory.GetItemsInSlots(EquipmentSlot_0).ToList();` (`GClass192.cs:91`), `List<Item> list2 = list.Where((Item x) => x.Template.Rarity == ELootRarity.Superrare).ToList();` (`GClass192.cs:94`), `list2 = list.Where((Item x) => x.Template.Rarity == ELootRarity.Rare).ToList();` (`GClass192.cs:101`)
- **Estado:**
  - `Float_0` (`GClass192.cs:35`): `public const float Float_0 = 5f;`
  - `Float_1` (`GClass192.cs:38`): `public const float Float_1 = 2.4f;`
  - `EquipmentSlot_0` (`GClass192.cs:41`): `public EquipmentSlot[] EquipmentSlot_0 = new EquipmentSlot[1] { EquipmentSlot.SecuredContainer };`
  - `Float_2` (`GClass192.cs:44`): `public float Float_2;`
  - `Float_3` (`GClass192.cs:47`): `public float Float_3;`
  - `Float_4` (`GClass192.cs:50`): `public float Float_4 = float.MaxValue;`
  - `Vector3_0` (`GClass192.cs:53`): `public Vector3 Vector3_0;`
- **Métodos:**
  - `UpdateNodeByBrain` (`GClass192.cs:55`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_0` (`GClass192.cs:79`): `public void method_0()` — chamadores (il-index): `GClass192::UpdateNodeByBrain`
  - `method_1` (`GClass192.cs:85`): `public void method_1()` — chamadores (il-index): `GClass192::UpdateNodeByBrain`
  - `method_2` (`GClass192.cs:127`): `public void method_2(Item item)` — chamadores (il-index): `GClass192::method_1` (ponteiro), `GClass192::method_2` (ponteiro)
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

### `Class114` (aninhada em `GClass192`) — Fechamento do compilador

`GClass192.cs`, 132 linhas. Declaração: `public class Class114` (`GClass192.cs:15`), corpo até `:32`.

Classe de fechamento gerada pelo compilador: dois filtros estáticos em cache sobre itens: `method_0` aceita item de raridade `Superrare` e `method_1` de raridade `Rare` (`GClass192.cs:15-`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass192/Class114::.cctor`
- **Estado:**
  - `class114_0` (`GClass192.cs:17`): `public static readonly Class114 class114_0 = new Class114();`
  - `func_0` (`GClass192.cs:19`): `public static Func<Item, bool> func_0;`
  - `func_1` (`GClass192.cs:21`): `public static Func<Item, bool> func_1;`
- **Métodos:**
  - `method_0` (`GClass192.cs:23`): `public bool method_0(Item x)` — chamadores (il-index): `GClass192::method_1` (ponteiro)
  - `method_1` (`GClass192.cs:28`): `public bool method_1(Item x)` — chamadores (il-index): `GClass192::method_1` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass193` — SummonNode

`GClass193.cs`, 36 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass193 : GClass177<GClass26>` (`GClass193.cs:6`), corpo até `:36`.

`GClass193` (SummonNode), herda de `GClass177<GClass26>`; decisão `summon` (`BotActionNodesClass.cs:157`), criado no spawn (`ActionsList`). Invocação do Priest: para o movimento, agacha (`SetPose(1f)`), troca para arma branca se possível, e a cada 2 s define o peso 1 na camada de animação 17 e chama o evento `BotHalloweenEvent_0` (`GClass193.cs:21-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_0 < Time.time)` (`GClass193.cs:29`), `Float_0 = Time.time + 2f;` (`GClass193.cs:31`)
- **Estado:**
  - `Float_0` (`GClass193.cs:9`): `public float Float_0;`
  - `Bool_0` (`GClass193.cs:12`): `public bool Bool_0;`
  - `BotHalloweenEvent_0` (`GClass193.cs:14`): `public BotHalloweenEvent BotHalloweenEvent_0 => BotOwner_0.BotsController.EventsController.BotHalloweenEvent;`
- **Métodos:**
  - `GClass193` (`GClass193.cs:16`): `public GClass193(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass193.cs:21`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass194` — GrenadeSuicideNode

`GClass194.cs`, 15 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass194 : GClass177<GClass26>` (`GClass194.cs:4`), corpo até `:15`.

`GClass194` (GrenadeSuicideNode), herda de `GClass177<GClass26>`; decisão `grenadeSuicide` (`BotActionNodesClass.cs:95`), criado no spawn (`ActionsList`). Chama `GrenadeSuicide.UpdateByNode()` a cada frame (`GClass194.cs:11-14`): todo o comportamento de suicídio com granada está no subsistema.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass194` (`GClass194.cs:6`): `public GClass194(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass194.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass195` — GrenadeSuppressNode

`GClass195.cs`, 15 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass195 : GClass177<GClass26>` (`GClass195.cs:4`), corpo até `:15`.

`GClass195` (GrenadeSuppressNode), herda de `GClass177<GClass26>`; decisão `suppressGrenade` (`BotActionNodesClass.cs:65`), criado no spawn (`ActionsList`). Chama `WeaponManager.Grenades.DoThrow()` a cada frame (`GClass195.cs:11-14`): o arremesso de granada de supressão está no subsistema de granadas.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass195` (`GClass195.cs:6`): `public GClass195(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass195.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass196` — HealAnotherNode

`GClass196.cs`, 15 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass196 : GClass177<GClass26>` (`GClass196.cs:4`), corpo até `:15`.

`GClass196` (HealAnotherNode), herda de `GClass177<GClass26>`; decisão `healAnotherTarget` (`BotActionNodesClass.cs:91`), criado no spawn (`ActionsList`). Chama `HealAnotherTarget.ManualUpdate()` a cada frame (`GClass196.cs:11-14`): a cura de outro bot está no subsistema.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass196` (`GClass196.cs:6`): `public GClass196(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass196.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass197` — HealNode

`GClass197.cs`, 37 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass197 : GClass177<GClass26>` (`GClass197.cs:4`), corpo até `:37`.

`GClass197` (HealNode), herda de `GClass177<GClass26>`; decisão `heal` (`BotActionNodesClass.cs:41`), criado no spawn (`ActionsList`). Cura própria: fica de pé (`SetPose(0f)`), para de correr, interrompe recarga, olha na direção do som e, se não está usando remédio, aplica o primeiro-socorro (sangramento primeiro, `FirstAid.TryApplyToCurrentPart`), o kit cirúrgico (`SurgicalKit`) ou o primeiro-socorro restante, nessa ordem (`GClass197.cs:11-38`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass197` (`GClass197.cs:6`): `public GClass197(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass197.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass198` — LayNode

`GClass198.cs`, 100 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass198 : GClass177<GClass26>` (`GClass198.cs:6`), corpo até `:100`.

`GClass198` (LayNode), herda de `GClass177<GClass26>`; decisão `lay` (`BotActionNodesClass.cs:51`), criado no spawn (`ActionsList`). Atira deitado: para o movimento; se já está em pose prona liga `Bool_0`, senão tenta deitar (`BotLay.TryLay()`) a cada 2 s; a cada 6 s inverte `Bool_0`. O disparo é do sub-nó `GClass183`, criado no construtor (`GClass198.cs:23-26`, `:29-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_0 < Time.time)` (`GClass198.cs:38`), `Float_0 = Time.time + 2f;` (`GClass198.cs:40`), `if (Float_1 < Time.time)` (`GClass198.cs:43`), `Float_1 = Time.time + 6f;` (`GClass198.cs:46`), `else if (Float_2 < Time.time && Bool_0)` (`GClass198.cs:81`), `Float_2 = Time.time + 2f;` (`GClass198.cs:83`)
- **Estado:**
  - `Gclass178_0` (`GClass198.cs:9`): `public GClass178 Gclass178_0;`
  - `Float_0` (`GClass198.cs:12`): `public float Float_0;`
  - `Float_1` (`GClass198.cs:15`): `public float Float_1;`
  - `Bool_0` (`GClass198.cs:18`): `public bool Bool_0 = true;`
  - `Float_2` (`GClass198.cs:21`): `public float Float_2;`
- **Métodos:**
  - `GClass198` (`GClass198.cs:23`): `public GClass198(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass198.cs:29`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_0` (`GClass198.cs:93`): `public void method_0()` — chamadores (il-index): `GClass198::UpdateNodeByBrain` ×2
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass201` — DeactivateMineNode

`GClass201.cs`, 83 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass201 : GClass200<GClass26>` (`GClass201.cs:6`), corpo até `:83`.

`GClass201` (DeactivateMineNode), herda de `GClass200<GClass26>`; decisão `deactivateMine` (`BotActionNodesClass.cs:147`), criado no spawn (`ActionsList`). Desarma mina: só age se `BewarePlantedMine.CanDeactivate()`; marca a mina como em desarme por este bot (`SetDeactivate(Id)`), mede a distância até ela e delega a `method_5`, `method_6` e `method_7` (`GClass201.cs:38-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_0 < Time.time)` (`GClass201.cs:77`), `Float_0 = Time.time + 5f;` (`GClass201.cs:80`)
  - Física e navegação: `Bool_0 = Physics.Linecast(position, end, LayerMaskClass.HighPolyWithTerrainMask);` (`GClass201.cs:34`)
- **Estado:**
  - `Float_0` (`GClass201.cs:9`): `public float Float_0;`
  - `Float_1` (`GClass201.cs:12`): `public const float Float_1 = 5.29f;`
  - `Gclass25_0` (`GClass201.cs:15`): `public GClass25 Gclass25_0;`
  - `Bool_0` (`GClass201.cs:18`): `public bool Bool_0 = true;`
- **Métodos:**
  - `GClass201` (`GClass201.cs:20`): `public GClass201(BotOwner bot)`
  - `method_5` (`GClass201.cs:26`): `public void method_5()` — chamadores (il-index): `GClass201::.ctor` (ponteiro)
  - `UpdateNodeByBrain` (`GClass201.cs:38`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass201.cs:70`): `public void method_6()` — chamadores (il-index): `GClass201::UpdateNodeByBrain`
  - `method_7` (`GClass201.cs:75`): `public void method_7(Vector3 pos)` — chamadores (il-index): `GClass201::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass202` — DeadBodiesWorkNode

`GClass202.cs`, 16 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass202 : GClass200<GClass26>` (`GClass202.cs:4`), corpo até `:16`.

`GClass202` (DeadBodiesWorkNode), herda de `GClass200<GClass26>`; decisão `deadBody` (`BotActionNodesClass.cs:99`), criado no spawn (`ActionsList`). Trabalho em cadáveres: chama o auxiliar de movimento `method_0()` da classe-mãe e `DeadBodyWork.ManualUpdate()` a cada frame (`GClass202.cs:11-15`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass202` (`GClass202.cs:6`): `public GClass202(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass202.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass203` — DogFightNode

`GClass203.cs`, 49 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass203 : GClass200<GClass26>` (`GClass203.cs:5`), corpo até `:49`.

`GClass203` (DogFightNode), herda de `GClass200<GClass26>`; decisão `dogFight` (`BotActionNodesClass.cs:57`), criado no spawn (`ActionsList`). Luta corpo a corpo curta (dogFight): velocidade de movimento 1, `DogFight.Fight()`, pose 0,5, sem correr; se há alvo visível e atirável, passa para a arma de fogo caso estivesse com a branca e atira pelo sub-nó `GClass183`, criado no construtor (`GClass203.cs:16`, `:20-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Estado:**
  - `Gclass178_0` (`GClass203.cs:8`): `public GClass178 Gclass178_0;`
  - `Gclass274_0` (`GClass203.cs:11`): `public GClass274 Gclass274_0;`
- **Métodos:**
  - `GClass203` (`GClass203.cs:13`): `public GClass203(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass203.cs:20`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass204` — PlayerFollowNode

`GClass204.cs`, 16 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass204 : GClass200<GClass26>` (`GClass204.cs:4`), corpo até `:16`.

`GClass204` (PlayerFollowNode), herda de `GClass200<GClass26>`; decisão `followPlayer` (`BotActionNodesClass.cs:159`), criado no spawn (`ActionsList`). Segue um jogador: chama o auxiliar de movimento `method_0()` e `PlayerFollowData.UpdateFromNode()` a cada frame (`GClass204.cs:11-15`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass204` (`GClass204.cs:6`): `public GClass204(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass204.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass205` — AttackMoving

`GClass205.cs`, 181 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass205 : GClass200<GClass26>` (`GClass205.cs:7`), corpo até `:181`.

`GClass205` (AttackMoving), herda de `GClass200<GClass26>`; decisão `attackMoving` (`BotActionNodesClass.cs:33`), criado no spawn (`ActionsList`). Avança atirando (attackMoving): a cada frame fixa velocidade 1, não corre, pose 1, e escolhe o ponto central do movimento conforme cobertura (`Memory.IsInCover`), distância de tiro (`LookSensor.EnoughDistToShoot`) e tática do grupo (`Tactic.IsCurTactic`); atira enquanto anda com o sub-nó de mira `GClass183` (`GetAiming`, `:152`; `AimingAndShoot`, `:157`) (`GClass205.cs:90-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`, `GClass206::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_2 < Time.time)` (`GClass205.cs:103`), `Float_2 = Time.time + 2f;` (`GClass205.cs:105`), `if (Float_1 < Time.time)` (`GClass205.cs:176`), `Float_1 = Time.time + BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;` (`GClass205.cs:178`)
- **Estado:**
  - `DangerTime` (`GClass205.cs:56`): `public float DangerTime = 1.5f;`
  - `Gclass178_0` (`GClass205.cs:59`): `public GClass178 Gclass178_0;`
  - `BifacialTransform_0` (`GClass205.cs:62`): `public BifacialTransform BifacialTransform_0;`
  - `BifacialTransform_1` (`GClass205.cs:65`): `public BifacialTransform BifacialTransform_1;`
  - `Float_0` (`GClass205.cs:68`): `public float Float_0;`
  - `Int_0` (`GClass205.cs:71`): `public int Int_0;`
  - `Vector3_0` (`GClass205.cs:74`): `public Vector3 Vector3_0;`
  - `Float_1` (`GClass205.cs:77`): `public float Float_1;`
  - `Float_2` (`GClass205.cs:80`): `public float Float_2;`
- **Métodos:**
  - `GClass205` (`GClass205.cs:82`): `public GClass205(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass205.cs:90`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `GetAiming` (`GClass205.cs:152`): `public virtual GClass178 GetAiming(BotOwner bot)` — chamadores (il-index): `GClass205::.ctor`
  - `AimingAndShoot` (`GClass205.cs:157`): `public virtual void AimingAndShoot(GClass26 data)` — chamadores (il-index): `GClass205::UpdateNodeByBrain`
  - `method_5` (`GClass205.cs:174`): `public void method_5()` — chamadores (il-index): `GClass205::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

### `Class115` (aninhada em `GClass205`) — Fechamento do compilador

`GClass205.cs`, 181 linhas. Declaração: `public class Class115` (`GClass205.cs:11`), corpo até `:20`.

Classe de fechamento gerada pelo compilador: delegado estático em cache de uma ação vazia (`method_0` não faz nada) (`GClass205.cs:11-`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass205/Class115::.cctor`
- **Estado:**
  - `class115_0` (`GClass205.cs:13`): `public static readonly Class115 class115_0 = new Class115();`
  - `action_0` (`GClass205.cs:15`): `public static Action action_0;`
- **Métodos:**
  - `method_0` (`GClass205.cs:17`): `public void method_0()` — chamadores (il-index): `GClass205::UpdateNodeByBrain` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

### `Class116` (aninhada em `GClass205`) — Fechamento do compilador

`GClass205.cs`, 181 linhas. Declaração: `public class Class116` (`GClass205.cs:23`), corpo até `:54`.

Classe de fechamento gerada pelo compilador: callback com os valores capturados `recalcTime` e `withShoot`: ao receber um ponto de navegação faz o bot falar `OnFight` com atraso de grupo (`BotTalk.TrySay`), grava o instante e reavalia o recálculo do destino (`GClass205.cs:23-`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass205::UpdateNodeByBrain`
- **Estado:**
  - `gclass205_0` (`GClass205.cs:25`): `public GClass205 gclass205_0;`
  - `recalcTime` (`GClass205.cs:27`): `public float recalcTime;`
  - `withShoot` (`GClass205.cs:29`): `public bool withShoot;`
- **Métodos:**
  - `method_0` (`GClass205.cs:31`): `public void method_0(CustomNavigationPoint navigationPoint)` — chamadores (il-index): `GClass205::UpdateNodeByBrain` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass206` — AttackMovingWithSuppress

`GClass206.cs`, 37 linhas, herda de `GClass205`. Declaração: `public class GClass206 : GClass205` (`GClass206.cs:6`), corpo até `:37`.

`GClass206` (AttackMovingWithSuppress), herda de `GClass205`; decisão `attackMovingWithSuppress` (`BotActionNodesClass.cs:35`), criado no spawn (`ActionsList`). Variante do `attackMoving` com supressão: herda de `GClass205` e só sobrescreve `GetAiming` (`GClass206.cs:19`) e `AimingAndShoot` (`:24`) para usar a mira de supressão (`GClass206.cs:14-37`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_3 < Time.time)` (`GClass206.cs:26`), `Float_3 = Time.time + GClass856.Random(2f, 4f);` (`GClass206.cs:28`)
- **Estado:**
  - `Float_3` (`GClass206.cs:9`): `public float Float_3;`
  - `Bool_0` (`GClass206.cs:12`): `public bool Bool_0;`
- **Métodos:**
  - `GClass206` (`GClass206.cs:14`): `public GClass206(BotOwner bot)`
  - `GetAiming` (`GClass206.cs:19`): `public override GClass178 GetAiming(BotOwner bot)` — chamadores (il-index): **nenhum**
  - `AimingAndShoot` (`GClass206.cs:24`): `public override void AimingAndShoot(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass207` — CrawlNode

`GClass207.cs`, 46 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass207 : GClass200<GClass26>` (`GClass207.cs:6`), corpo até `:46`.

`GClass207` (CrawlNode), herda de `GClass200<GClass26>`; decisão `crawl` (`BotActionNodesClass.cs:139`), criado no spawn (`ActionsList`). Rasteja: a cada frame chama o auxiliar `method_0()`; a cada 4 s chama `method_5()`; fixa a velocidade em 1, olha na direção do movimento e, ao chegar (`Mover.IsComeTo(REACH_DIST)`), avisa `Memory.ComeToPoint()` e para o movimento (`GClass207.cs:16-32`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_0 < Time.time)` (`GClass207.cs:19`), `Float_0 = Time.time + 4f;` (`GClass207.cs:21`)
- **Estado:**
  - `Float_0` (`GClass207.cs:9`): `public float Float_0;`
- **Métodos:**
  - `GClass207` (`GClass207.cs:11`): `public GClass207(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass207.cs:16`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_5` (`GClass207.cs:33`): `public void method_5()` — chamadores (il-index): `GClass207::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass209` — AttackMovingFlank

`GClass209.cs`, 38 linhas, herda de `GClass208`. Declaração: `public class GClass209 : GClass208` (`GClass209.cs:5`), corpo até `:38`.

`GClass209` (AttackMovingFlank), herda de `GClass208`; decisão `attackMovingFlank` (`BotActionNodesClass.cs:145`), criado no spawn (`ActionsList`). Ataque pelo flanco: herda de `GClass208` (que recebe `GClass29` com o ponto de flanco), chama `base.UpdateNodeByBrain` e depois `AimingAndShoot` (`GClass209.cs:16-21`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Estado:**
  - `Gclass178_0` (`GClass209.cs:8`): `public GClass178 Gclass178_0;`
- **Métodos:**
  - `GClass209` (`GClass209.cs:10`): `public GClass209(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass209.cs:16`): `public override void UpdateNodeByBrain(GClass29 data)` — chamadores (il-index): **nenhum**
  - `AimingAndShoot` (`GClass209.cs:22`): `public virtual void AimingAndShoot(GClass26 data)` — chamadores (il-index): `GClass209::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass210` — MoveStealthy

`GClass210.cs`, 16 linhas, herda de `GClass208`. Declaração: `public class GClass210 : GClass208` (`GClass210.cs:4`), corpo até `:16`.

`GClass210` (MoveStealthy), herda de `GClass208`; decisão `moveStealthy` (`BotActionNodesClass.cs:141`), criado no spawn (`ActionsList`). Movimento furtivo: olha na direção do movimento e chama a base de movimento de `GClass208` (`GClass210.cs:11-15`). É o nó da decisão `moveStealthy` usada pelo Partisan.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass210` (`GClass210.cs:6`): `public GClass210(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass210.cs:11`): `public override void UpdateNodeByBrain(GClass29 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass212` — GoToCoverPoint

`GClass212.cs`, 87 linhas, herda de `GClass200<GClass31>`. Declaração: `public class GClass212(BotOwner bot) : GClass200<GClass31>(bot)` (`GClass212.cs:6`), corpo até `:87`.

`GClass212` (GoToCoverPoint), herda de `GClass200<GClass31>`; decisão `goToCoverPoint` (`BotActionNodesClass.cs:43`), criado no spawn (`ActionsList`). Vai a um ponto de cobertura (goToCoverPoint): chama `method_0()`, não corre, a cada intervalo (`Float_0`) recalcula (`method_6`), olha na direção do som se `UseBaseLook`, agacha (`SetPose(1f)`) quando `Bool_0` está desligado e escolhe o ponto vindo de `GClass31` (`CustomNavigationPoint`) (`GClass212.cs:19-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_0 < Time.time)` (`GClass212.cs:28`), `Float_0 = Time.time + BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;` (`GClass212.cs:74`)
- **Estado:**
  - `UseBaseLook` (`GClass212.cs:8`): `public bool UseBaseLook = true;`
  - `Float_0` (`GClass212.cs:11`): `public float Float_0;`
  - `Bool_0` (`GClass212.cs:14`): `public bool Bool_0;`
  - `Bool_1` (`GClass212.cs:17`): `public bool Bool_1;`
- **Métodos:**
  - `UpdateNodeByBrain` (`GClass212.cs:19`): `public override void UpdateNodeByBrain(GClass31 data)` — chamadores (il-index): **nenhum**
  - `method_5` (`GClass212.cs:64`): `public void method_5()` — chamadores (il-index): `GClass212::UpdateNodeByBrain`
  - `method_6` (`GClass212.cs:71`): `public void method_6(GClass31 data)` — chamadores (il-index): `GClass212::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass215` — GoToFollowRequest

`GClass215.cs`, 69 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass215(BotOwner bot) : GClass200<GClass26>(bot)` (`GClass215.cs:6`), corpo até `:69`.

`GClass215` (GoToFollowRequest), herda de `GClass200<GClass26>`; decisão `followMeRequest` (`BotActionNodesClass.cs:131`), criado no spawn (`ActionsList`). Pedido de seguir (followMeRequest): lê o pedido atual do `BotRequestController` como `GClass592`; se existe, não corre, recalcula o destino a cada intervalo (`method_6`), olha na direção do som se `UseBaseLook`, agacha e fixa velocidade 1 (`GClass215.cs:16-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_0 < Time.time)` (`GClass215.cs:23`), `Float_0 = Time.time + BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;` (`GClass215.cs:49`)
- **Estado:**
  - `UseBaseLook` (`GClass215.cs:8`): `public bool UseBaseLook = true;`
  - `Float_0` (`GClass215.cs:11`): `public float Float_0;`
  - `Gclass592_0` (`GClass215.cs:14`): `public GClass592 Gclass592_0;`
- **Métodos:**
  - `UpdateNodeByBrain` (`GClass215.cs:16`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_5` (`GClass215.cs:40`): `public void method_5()` — chamadores (il-index): `GClass215::UpdateNodeByBrain`
  - `method_6` (`GClass215.cs:47`): `public void method_6()` — chamadores (il-index): `GClass215::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass219` — GoToSomePoint

`GClass219.cs`, 21 linhas, herda de `GClass200<GClass30>`. Declaração: `public class GClass219 : GClass200<GClass30>` (`GClass219.cs:4`), corpo até `:21`.

`GClass219` (GoToSomePoint), herda de `GClass200<GClass30>`; decisão `goToPoint` (`BotActionNodesClass.cs:77`), criado no spawn (`ActionsList`). Vai a um ponto (goToPoint): chama `method_0()` e, se o dado `GClass30` ainda não foi usado, marca `Used = true`, define o ponto (`GoToSomePointData.SetPoint(data.Point)`) e manda andar (`UpdateToGo`, corrida permitida por `CAN_SPRINT_GO_TO_SOME_POINT`) (`GClass219.cs:11-20`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass219` (`GClass219.cs:6`): `public GClass219(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass219.cs:11`): `public override void UpdateNodeByBrain(GClass30 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass223` — GoToEnemy

`GClass223.cs`, 74 linhas, herda de `GClass222`. Declaração: `public class GClass223 : GClass222` (`GClass223.cs:6`), corpo até `:74`.

`GClass223` (GoToEnemy), herda de `GClass222`; decisão `goToEnemy` (`BotActionNodesClass.cs:39`), criado no spawn (`ActionsList`). Vai até o inimigo (goToEnemy): não corre, verifica parada (`NotMovingCheck`), atualiza o caminho (`method_6`); se o alvo está visível e atirável, atira pelo sub-nó `Gclass178_0`; se perdeu a visão há pouco, continua com a lógica de procura (`GClass223.cs:17-`, `:70`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `else if (!goalEnemy.IsVisible && Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeSense >= 5f)` (`GClass223.cs:30`)
- **Estado:**
  - `Gclass178_0` (`GClass223.cs:9`): `public GClass178 Gclass178_0;`
- **Métodos:**
  - `GClass223` (`GClass223.cs:11`): `public GClass223(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass223.cs:17`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_7` (`GClass223.cs:70`): `public void method_7()` — chamadores (il-index): `GClass223::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass225` — GoToEnemyZigZag

`GClass225.cs`, 37 linhas, herda de `GClass224`. Declaração: `public class GClass225 : GClass224` (`GClass225.cs:4`), corpo até `:37`.

`GClass225` (GoToEnemyZigZag), herda de `GClass224`; decisão `goToEnemyZigZag` (`BotActionNodesClass.cs:75`), criado sob demanda (`CreateNode`). Vai ao inimigo em zigue-zague (goToEnemyZigZag): não corre, levanta se estava deitado, verifica parada, atualiza o caminho, olha na direção do movimento quando há caminho em andamento, velocidade 1, pose 1 (`GClass225.cs:11-`). Herda de `GClass224`.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass225` (`GClass225.cs:6`): `public GClass225(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass225.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass226` — RunToEnemyZigZag

`GClass226.cs`, 38 linhas, herda de `GClass224`. Declaração: `public class GClass226 : GClass224` (`GClass226.cs:4`), corpo até `:38`.

`GClass226` (RunToEnemyZigZag), herda de `GClass224`; decisão `runToEnemyZigZag` (`BotActionNodesClass.cs:73`), criado no spawn (`ActionsList`). Corre até o inimigo em zigue-zague (runToEnemyZigZag): corre só se a porta permite (`method_0() == DoorInteractionStatus.CanRun`); levanta se estava deitado, verifica parada, atualiza o caminho, olha na direção do movimento, velocidade 1, pose 1 (`GClass226.cs:11-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass226` (`GClass226.cs:6`): `public GClass226(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass226.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass227` — RunToEnemy

`GClass227.cs`, 38 linhas, herda de `GClass222`. Declaração: `public class GClass227 : GClass222` (`GClass227.cs:4`), corpo até `:38`.

`GClass227` (RunToEnemy), herda de `GClass222`; decisão `runToEnemy` (`BotActionNodesClass.cs:71`), criado no spawn (`ActionsList`). Corre até o inimigo (runToEnemy): velocidade 1, pose 1; corre (`Sprint(true)`) quando a porta permite e há caminho em andamento, senão olha na direção do som (`LookData.SetLookPointByHearing`) (`GClass227.cs:11-33`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass227` (`GClass227.cs:6`): `public GClass227(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass227.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_7` (`GClass227.cs:34`): `public void method_7()` — chamadores (il-index): `GClass227::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass228` — RunToCover

`GClass228.cs`, 53 linhas, herda de `GClass200<GClass31>`. Declaração: `public class GClass228 : GClass200<GClass31>` (`GClass228.cs:4`), corpo até `:53`.

`GClass228` (RunToCover), herda de `GClass200<GClass31>`; decisão `runToCover` (`BotActionNodesClass.cs:31`), criado no spawn (`ActionsList`). Corre à cobertura (runToCover): desliga a lanterna (`BotLight.TurnOff()`); se a tática do grupo é de ataque, mira o alvo (`CurrentEnemyTargetPosition`) enquanto corre; corre salvo enquanto abre porta (`method_0() != OpeningDoor`) (`GClass228.cs:15-`). Base de `GClass229`, `GClass230`, `GClass231` e `GClass232`.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`, `GClass229::.ctor`, `GClass230::.ctor`, `GClass231::.ctor`, `GClass232::.ctor`, `GClass233::.ctor`
- **Estado:**
  - `CanChangeDecision` (`GClass228.cs:6`): `public bool CanChangeDecision = true;`
  - `UseZigZag` (`GClass228.cs:8`): `public virtual bool UseZigZag => false;`
- **Métodos:**
  - `GClass228` (`GClass228.cs:10`): `public GClass228(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass228.cs:15`): `public override void UpdateNodeByBrain(GClass31 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass229` — RunToCoverZigZag

`GClass229.cs`, 12 linhas, herda de `GClass228`. Declaração: `public class GClass229 : GClass228` (`GClass229.cs:4`), corpo até `:12`.

`GClass229` (RunToCoverZigZag), herda de `GClass228`; decisão `runToCoverZigZag` (`BotActionNodesClass.cs:133`), criado no spawn (`ActionsList`). Corre à cobertura em zigue-zague (runToCoverZigZag): só o construtor (`GClass229.cs:8`); herda tudo de `GClass228`.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Estado:**
  - `UseZigZag` (`GClass229.cs:6`): `public override bool UseZigZag => true;`
- **Métodos:**
  - `GClass229` (`GClass229.cs:8`): `public GClass229(BotOwner bot)`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass230` — RunAwayArtillery

`GClass230.cs`, 16 linhas, herda de `GClass228`. Declaração: `public class GClass230 : GClass228` (`GClass230.cs:4`), corpo até `:16`.

`GClass230` (RunAwayArtillery), herda de `GClass228`; decisão `runAwayArtillery` (`BotActionNodesClass.cs:127`), criado sob demanda (`CreateNode`). Foge de artilharia: `method_0()` e `BewareArtillery.UpdateByNode()` a cada frame (`GClass230.cs:11-15`); a lógica está no subsistema.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass230` (`GClass230.cs:6`): `public GClass230(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass230.cs:11`): `public override void UpdateNodeByBrain(GClass31 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass231` — RunAwayBTR

`GClass231.cs`, 16 linhas, herda de `GClass228`. Declaração: `public class GClass231 : GClass228` (`GClass231.cs:4`), corpo até `:16`.

`GClass231` (RunAwayBTR), herda de `GClass228`; decisão `runAwayBTR` (`BotActionNodesClass.cs:129`), criado no spawn (`ActionsList`). Foge do BTR: `method_0()` e `BewareBTR.UpdateByNode()` a cada frame (`GClass231.cs:11-15`); a lógica está no subsistema.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass231` (`GClass231.cs:6`): `public GClass231(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass231.cs:11`): `public override void UpdateNodeByBrain(GClass31 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass232` — RunAwayGrenade

`GClass232.cs`, 16 linhas, herda de `GClass228`. Declaração: `public class GClass232 : GClass228` (`GClass232.cs:4`), corpo até `:16`.

`GClass232` (RunAwayGrenade), herda de `GClass228`; decisão `runAwayGrenade` (`BotActionNodesClass.cs:125`), criado no spawn (`ActionsList`). Foge de granada: `method_0()` e `BewareGrenade.UpdateByNode()` a cada frame (`GClass232.cs:11-15`); a lógica está no subsistema.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass232` (`GClass232.cs:6`): `public GClass232(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass232.cs:11`): `public override void UpdateNodeByBrain(GClass31 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass234` — RunToStationary

`GClass234.cs`, 35 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass234 : GClass200<GClass26>` (`GClass234.cs:6`), corpo até `:35`.

`GClass234` (RunToStationary), herda de `GClass200<GClass26>`; decisão `runToStationary` (`BotActionNodesClass.cs:81`), criado no spawn (`ActionsList`). Corre até a arma estacionária: desliga a lanterna, agacha, corre só se a porta permite e a distância à arma é maior que 3 m (`Stationary.LastDistToWeapon`), olha na direção do movimento e vai à posição do operador da arma (`method_5`) (`GClass234.cs:16-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_0 < Time.time)` (`GClass234.cs:29`), `Float_0 = Time.time + 5f;` (`GClass234.cs:31`)
- **Estado:**
  - `Float_0` (`GClass234.cs:9`): `public float Float_0;`
- **Métodos:**
  - `GClass234` (`GClass234.cs:11`): `public GClass234(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass234.cs:16`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_5` (`GClass234.cs:27`): `public void method_5(Vector3 weaponOperatorPosition)` — chamadores (il-index): `GClass234::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass235` — SearchInvisibleEnemy

`GClass235.cs`, 16 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass235 : GClass200<GClass26>` (`GClass235.cs:4`), corpo até `:16`.

`GClass235` (SearchInvisibleEnemy), herda de `GClass200<GClass26>`; decisão `search` (`BotActionNodesClass.cs:53`), criado no spawn (`ActionsList`). Procura (search): `method_0()` e `SearchData.UpdateByNode()` a cada frame (`GClass235.cs:11-15`); a lógica está no subsistema.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass235` (`GClass235.cs:6`): `public GClass235(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass235.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass238` — GoToCoverTactical

`GClass238.cs`, 50 linhas, herda de `GClass236`. Declaração: `public class GClass238 : GClass236` (`GClass238.cs:5`), corpo até `:50`.

`GClass238` (GoToCoverTactical), herda de `GClass236`; decisão `goToCoverPointTactical` (`BotActionNodesClass.cs:47`), criado no spawn (`ActionsList`). Vai à cobertura em movimento tático (goToCoverPointTactical): herda de `GClass236` e sobrescreve só `LookSimple` (`GClass238.cs:30`) e `LookStaingAtSub` (`:36`), que definem para onde olhar enquanto anda (`GClass238.cs:25-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Bool_0 && Time.time - BotOwner_0.Memory.ComeToCoverTime < 3f)` (`GClass238.cs:38`)
- **Estado:**
  - `NEXT_COVER_LONG` (`GClass238.cs:7`): `public override float NEXT_COVER_LONG => 20f;`
  - `NEXT_COVER_SHORT` (`GClass238.cs:9`): `public override float NEXT_COVER_SHORT => 15f;`
  - `STAY_AT_COVER_WITH_ENEMY` (`GClass238.cs:11`): `public override float STAY_AT_COVER_WITH_ENEMY => 15f;`
  - `ENEMY_VISIBLE_RECENTLY` (`GClass238.cs:13`): `public override float ENEMY_VISIBLE_RECENTLY => 6f;`
  - `STAY_AT_COVER` (`GClass238.cs:15`): `public override float STAY_AT_COVER => 20f;`
  - `CHANCE_TO_COVER_SPRINT_ON_MIN_DIST_OR_LOWER` (`GClass238.cs:17`): `public override float CHANCE_TO_COVER_SPRINT_ON_MIN_DIST_OR_LOWER => -1f;`
  - `CHANCE_TO_COVER_SPRINT_ON_MAX_DIST_OR_HIGHER` (`GClass238.cs:19`): `public override float CHANCE_TO_COVER_SPRINT_ON_MAX_DIST_OR_HIGHER => -1f;`
  - `CHANCE_TO_SPRINT_ON_MIN_DIST_OR_LOWER` (`GClass238.cs:21`): `public virtual float CHANCE_TO_SPRINT_ON_MIN_DIST_OR_LOWER => 0f;`
  - `CHANCE_TO_SPRINT_ON_MAX_DIST_OR_HIGHER` (`GClass238.cs:23`): `public virtual float CHANCE_TO_SPRINT_ON_MAX_DIST_OR_HIGHER => 0f;`
- **Métodos:**
  - `GClass238` (`GClass238.cs:25`): `public GClass238(BotOwner bot)`
  - `LookSimple` (`GClass238.cs:30`): `public override void LookSimple()` — chamadores (il-index): **nenhum**
  - `LookStaingAtSub` (`GClass238.cs:36`): `public override void LookStaingAtSub()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass239` — GoToPointTacticalNode

`GClass239.cs`, 48 linhas, herda de `GClass236`. Declaração: `public class GClass239 : GClass236` (`GClass239.cs:5`), corpo até `:48`.

`GClass239` (GoToPointTacticalNode), herda de `GClass236`; decisão `goToPointTactical` (`BotActionNodesClass.cs:49`), criado no spawn (`ActionsList`). Vai a um ponto em movimento tático (goToPointTactical): herda de `GClass236` e sobrescreve `LookSimple` (`:14`), `MoveToMainTarget` (`:20`) e `MoverToMainTarget(CustomNavigationPoint)` (`:41`) (`GClass239.cs:9-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`, `GClass240::.ctor`
- **Estado:**
  - `MainTargetPosition` (`GClass239.cs:7`): `public override Vector3 MainTargetPosition => BotOwner_0.GoToSomePointData.Point;`
- **Métodos:**
  - `GClass239` (`GClass239.cs:9`): `public GClass239(BotOwner bot)`
  - `LookSimple` (`GClass239.cs:14`): `public override void LookSimple()` — chamadores (il-index): **nenhum**
  - `MoveToMainTarget` (`GClass239.cs:20`): `public override void MoveToMainTarget()` — chamadores (il-index): **nenhum**
  - `MoverToMainTarget` (`GClass239.cs:41`): `public override void MoverToMainTarget(CustomNavigationPoint navigationPoint)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass240` — DebugMoveShuttleTacticalNode

`GClass240.cs`, 145 linhas, herda de `GClass239`. Declaração: `public class GClass240 : GClass239` (`GClass240.cs:6`), corpo até `:145`.

`GClass240` (DebugMoveShuttleTacticalNode), herda de `GClass239`; decisão `debugTacticalShuttle` (`BotActionNodesClass.cs:181`), criado sob demanda (`CreateNode`). Nó de depuração do vaivém tático (debugTacticalShuttle): herda de `GClass239`; enquanto `Bool_6` está desligado chama `method_18` (`:52`) a cada 2 s e, ao chegar a menos de 1 m do ponto de `GoToSomePointData`, chama `method_19` (`GClass240.cs:87-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!(Float_16 > Time.time))` (`GClass240.cs:91`), `Float_16 = Time.time + 2f;` (`GClass240.cs:94`), `if (Float_17 > Time.time)` (`GClass240.cs:104`), `Float_17 = Time.time + 2f;` (`GClass240.cs:108`), `if (!(Float_16 > Time.time))` (`GClass240.cs:125`), `Float_16 = Time.time + 2f;` (`GClass240.cs:127`)
- **Estado:**
  - `NoSprint` (`GClass240.cs:8`): `public bool NoSprint;`
  - `Float_14` (`GClass240.cs:11`): `public float Float_14;`
  - `Float_15` (`GClass240.cs:14`): `public float Float_15;`
  - `Bool_3` (`GClass240.cs:17`): `public bool Bool_3;`
  - `Bool_4` (`GClass240.cs:20`): `public bool Bool_4 = true;`
  - `Bool_5` (`GClass240.cs:23`): `public bool Bool_5;`
  - `Bool_6` (`GClass240.cs:26`): `public bool Bool_6;`
  - `Transform_0` (`GClass240.cs:29`): `public Transform Transform_0;`
  - `Transform_1` (`GClass240.cs:32`): `public Transform Transform_1;`
  - `Transform_2` (`GClass240.cs:35`): `public Transform Transform_2;`
  - `GameObject_0` (`GClass240.cs:38`): `public GameObject GameObject_0;`
  - `Float_16` (`GClass240.cs:41`): `public float Float_16;`
  - `Float_17` (`GClass240.cs:44`): `public float Float_17;`
- **Métodos:**
  - `GClass240` (`GClass240.cs:46`): `public GClass240(BotOwner bot)`
  - `method_18` (`GClass240.cs:52`): `public void method_18()` — chamadores (il-index): `GClass240::.ctor`, `GClass240::UpdateNodeByBrain`
  - `UpdateNodeByBrain` (`GClass240.cs:87`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_19` (`GClass240.cs:123`): `public void method_19()` — chamadores (il-index): `GClass240::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass241` — DebugAttackMovingTactical

`GClass241.cs`, 68 linhas, herda de `GClass236`. Declaração: `public class GClass241 : GClass236` (`GClass241.cs:6`), corpo até `:68`.

`GClass241` (DebugAttackMovingTactical), herda de `GClass236`; decisão `debugtacticalMove` (`BotActionNodesClass.cs:205`), criado sob demanda (`CreateNode`). Nó de depuração do movimento tático (`debugtacticalMove`): herda de `GClass236`; define o ponto de movimento (`MoverToMainTarget`, `:29`), a mira (`LookSimple`, `:35`) e escolhe ponto de grupo com filtro (`method_19`, `method_20`) (`GClass241.cs:14-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (CustomNavigationPoint_1 == null || Time.time - Float_14 > 150f || ((CustomNavigationPoint_1.Position - BotOwner_0.Position).sq …` (`GClass241.cs:42`)
  - Inscrições em evento: `BotOwner_0.Memory.OnInCoverChange += method_18;` (`GClass241.cs:17`), `BotOwner_0.Memory.OnInCoverChange -= method_18;` (`GClass241.cs:65`)
- **Estado:**
  - `CustomNavigationPoint_1` (`GClass241.cs:9`): `public CustomNavigationPoint CustomNavigationPoint_1;`
  - `Float_14` (`GClass241.cs:12`): `public float Float_14;`
- **Métodos:**
  - `GClass241` (`GClass241.cs:14`): `public GClass241(BotOwner bot)`
  - `method_18` (`GClass241.cs:20`): `public void method_18(bool arg1, CustomNavigationPoint arg2)` — chamadores (il-index): `GClass241::.ctor` (ponteiro), `GClass241::Dispose` (ponteiro)
  - `MoverToMainTarget` (`GClass241.cs:29`): `public override void MoverToMainTarget(CustomNavigationPoint navigationPoint)` — chamadores (il-index): **nenhum**
  - `LookSimple` (`GClass241.cs:35`): `public override void LookSimple()` — chamadores (il-index): **nenhum**
  - `method_19` (`GClass241.cs:40`): `public CustomNavigationPoint method_19()` — chamadores (il-index): `GClass241::MoverToMainTarget`, `GClass241::method_18`
  - `method_20` (`GClass241.cs:54`): `public bool method_20(GroupPoint arg)` — chamadores (il-index): `GClass241::method_19` (ponteiro)
  - `Dispose` (`GClass241.cs:63`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass242` — OneMeleeAttackNode

`GClass242.cs`, 18 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass242 : GClass200<GClass26>` (`GClass242.cs:4`), corpo até `:18`.

`GClass242` (OneMeleeAttackNode), herda de `GClass200<GClass26>`; decisão `oneMeleeAttack` (`BotActionNodesClass.cs:93`), criado no spawn (`ActionsList`). Golpe corpo a corpo (oneMeleeAttack): se a porta permite correr (`method_0() == DoorInteractionStatus.CanRun`), chama `WeaponManager.Melee.RunToEnemyUpdate()` (`GClass242.cs:11-17`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass242` (`GClass242.cs:6`): `public GClass242(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass242.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass243` — GoLeaveNode

`GClass243.cs`, 17 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass243 : GClass200<GClass26>` (`GClass243.cs:4`), corpo até `:17`.

`GClass243` (GoLeaveNode), herda de `GClass200<GClass26>`; decisão `leaveMap` (`BotActionNodesClass.cs:97`), criado no spawn (`ActionsList`). Sair do mapa (leaveMap): `method_0()`, agacha (`SetPose(1f)`) e `LeaveData.UpdateByNode()` a cada frame (`GClass243.cs:11-16`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass243` (`GClass243.cs:6`): `public GClass243(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass243.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass244` — GoToExfiltrationPointNode

`GClass244.cs`, 64 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass244 : GClass200<GClass26>` (`GClass244.cs:6`), corpo até `:64`.

`GClass244` (GoToExfiltrationPointNode), herda de `GClass200<GClass26>`; decisão `goToExfiltrationPointNode` (`BotActionNodesClass.cs:151`), criado no spawn (`ActionsList`). Vai ao ponto de extração: lê o ponto de extração em cache (`PatrollingData.ExfiltrationData.CachedExfiltrationPoint`), calcula a distância ao quadrado até a posição dele (`GClass856.SqrDistance`) e usa `method_5` (`GClass244.cs:29-`). Este nó chama `SetLeaveTime`/`ResetLeaveTime` do `BotExfiltrationData` (N12).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (BotOwner_0.Exfiltration.LeaveTime > Time.time + 99999f)` (`GClass244.cs:50`), `BotOwner_0.Exfiltration.SetLeaveTime(Time.time + cachedExfiltrationPoint.ExfiltrationTime);` (`GClass244.cs:52`), `if (Time.time > BotOwner_0.Exfiltration.LeaveTime)` (`GClass244.cs:54`)
- **Estado:**
  - `Float_0` (`GClass244.cs:9`): `public const float Float_0 = 1f;`
  - `Gclass25_0` (`GClass244.cs:12`): `public GClass25 Gclass25_0;`
  - `Vector3_0` (`GClass244.cs:15`): `public Vector3 Vector3_0;`
- **Métodos:**
  - `GClass244` (`GClass244.cs:17`): `public GClass244(BotOwner bot)`
  - `method_5` (`GClass244.cs:23`): `public void method_5()` — chamadores (il-index): `GClass244::.ctor` (ponteiro)
  - `UpdateNodeByBrain` (`GClass244.cs:29`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass245` — GoToLootPointNode

`GClass245.cs`, 46 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass245 : GClass200<GClass26>` (`GClass245.cs:6`), corpo até `:46`.

`GClass245` (GoToLootPointNode), herda de `GClass200<GClass26>`; decisão `goToLootPointNode` (`BotActionNodesClass.cs:149`), criado no spawn (`ActionsList`). Vai a um ponto de loot: não corre, agacha, lê o ponto em cache (`PatrollingData.LootData.CachedLootPoint`) e, se a diferença de altura é menor que 1 m e a distância horizontal ao quadrado menor que 3, considera que chegou (`GClass245.cs:17-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Estado:**
  - `Gclass25_0` (`GClass245.cs:9`): `public GClass25 Gclass25_0;`
- **Métodos:**
  - `GClass245` (`GClass245.cs:11`): `public GClass245(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass245.cs:17`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_5` (`GClass245.cs:42`): `public void method_5()` — chamadores (il-index): `GClass245::.ctor` (ponteiro)
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass246` — PatrolAxeTarget

`GClass246.cs`, 16 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass246 : GClass200<GClass26>` (`GClass246.cs:4`), corpo até `:16`.

`GClass246` (PatrolAxeTarget), herda de `GClass200<GClass26>`; decisão `axeTarget` (`BotActionNodesClass.cs:89`), criado no spawn (`ActionsList`). Alvo do machado (axeTarget): `method_0()` e `PriorityAxeTarget.ManualUpdate()` a cada frame (`GClass246.cs:11-15`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass246` (`GClass246.cs:6`): `public GClass246(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass246.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass247` — PatrollingAlternative

`GClass247.cs`, 77 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass247 : GClass200<GClass26>` (`GClass247.cs:5`), corpo até `:77`.

`GClass247` (PatrollingAlternative), herda de `GClass200<GClass26>`; decisão `alternativePatrol` (`BotActionNodesClass.cs:121`), criado no spawn (`ActionsList`). Patrulha alternativa: `method_0()`; sem ponto de patrulha atual procura o próximo (`PatrollingData.FindNextPoint`); se o status é `go` e já chegou (`GClass510.IsCome`), chama `ComeToPoint` e `ReserveGoNextPoint` (`GClass247.cs:34-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Estado:**
  - `CanLookAround` (`GClass247.cs:7`): `public bool CanLookAround = true;`
  - `Gclass270_0` (`GClass247.cs:10`): `public GClass270 Gclass270_0;`
  - `Gclass218_0` (`GClass247.cs:13`): `public GClass218 Gclass218_0;`
  - `Gclass184_0` (`GClass247.cs:16`): `public GClass184 Gclass184_0;`
  - `Gclass265_0` (`GClass247.cs:19`): `public GClass265 Gclass265_0;`
  - `Gclass264_0` (`GClass247.cs:22`): `public GClass264 Gclass264_0;`
- **Métodos:**
  - `GClass247` (`GClass247.cs:24`): `public GClass247(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass247.cs:34`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass248` — PatrollingFollower

`GClass248.cs`, 30 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass248 : GClass200<GClass26>` (`GClass248.cs:4`), corpo até `:30`.

`GClass248` (PatrollingFollower), herda de `GClass200<GClass26>`; decisão `followerPatrol` (`BotActionNodesClass.cs:119`), criado no spawn (`ActionsList`). Patrulha de seguidor: `method_0()`, agacha; se o seguidor tem dados de patrulha iniciados (`BotFollower.PatrolDataFollower.IsInited`) atualiza-os (`ManualUpdate`) e sai; senão não corre e segue a patrulha normal (`FindNextPoint`) (`GClass248.cs:11-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass248` (`GClass248.cs:6`): `public GClass248(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass248.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass250` — PatrolSimpleNode

`GClass250.cs`, 27 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass250(BotOwner bot) : GClass200<GClass26>(bot)` (`GClass250.cs:5`), corpo até `:27`.

`GClass250` (PatrolSimpleNode), herda de `GClass200<GClass26>`; decisão `simplePatrol` (`BotActionNodesClass.cs:123`), criado no spawn (`ActionsList`). Patrulha simples: `method_0()`, agacha, levanta se deitado (`BotLay.GetUp(withCheck: true)`); sem ponto atual procura o próximo; senão `PatrollingData.ManualUpdate(Bool_0)`, `MoveUpdate()` e `Gclass395_0.Update` (`GClass250.cs:13-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Estado:**
  - `Bool_0` (`GClass250.cs:8`): `public bool Bool_0;`
  - `Gclass395_0` (`GClass250.cs:11`): `public GClass395 Gclass395_0 = new GClass395();`
- **Métodos:**
  - `UpdateNodeByBrain` (`GClass250.cs:13`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass252` — DebugMoveNode

`GClass252.cs`, 45 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass252 : GClass200<GClass26>` (`GClass252.cs:6`), corpo até `:45`.

`GClass252` (DebugMoveNode), herda de `GClass200<GClass26>`; decisão `debugMove` (`BotActionNodesClass.cs:161`), criado sob demanda (`CreateNode`). Nó de depuração (debugMove): enche a stamina (`Stamina.Current = 10000f`), não corre, agacha e a cada 15 s pede um ponto novo ao `DebugCoversChecker`; vai ao ponto de cobertura atual (`GoToPoint`) (`GClass252.cs:19-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_1 < Time.time)` (`GClass252.cs:25`), `Float_1 = Time.time + 15f;` (`GClass252.cs:27`), `if (Float_0 < Time.time)` (`GClass252.cs:40`), `Float_0 = Time.time + BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;` (`GClass252.cs:42`)
- **Estado:**
  - `Float_0` (`GClass252.cs:9`): `public float Float_0;`
  - `Float_1` (`GClass252.cs:12`): `public float Float_1;`
- **Métodos:**
  - `GClass252` (`GClass252.cs:14`): `public GClass252(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass252.cs:19`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_5` (`GClass252.cs:38`): `public void method_5()` — chamadores (il-index): `GClass252::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass253` — DebugMoveShuttleNode

`GClass253.cs`, 176 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass253 : GClass200<GClass26>` (`GClass253.cs:6`), corpo até `:176`.

`GClass253` (DebugMoveShuttleNode), herda de `GClass200<GClass26>`; decisão `debugShuttle` (`BotActionNodesClass.cs:179`), criado sob demanda (`CreateNode`). Nó de depuração do vaivém (debugShuttle): só roda com `Bool_3` ligado; atualiza o estado (`method_5`), usa uma referência de posição (`Transform_2`) e decide correr conforme `NoSprint` e a porta (`WithDoor`) (`GClass253.cs:84-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_2 < Time.time)` (`GClass253.cs:145`), `Float_2 = Time.time + 2f;` (`GClass253.cs:147`), `Float_2 = Time.time + 5f;` (`GClass253.cs:172`)
- **Estado:**
  - `NoSprint` (`GClass253.cs:8`): `public bool NoSprint;`
  - `Float_0` (`GClass253.cs:11`): `public float Float_0;`
  - `Float_1` (`GClass253.cs:14`): `public float Float_1;`
  - `Bool_0` (`GClass253.cs:17`): `public bool Bool_0;`
  - `Bool_1` (`GClass253.cs:20`): `public bool Bool_1 = true;`
  - `Bool_2` (`GClass253.cs:23`): `public bool Bool_2;`
  - `Bool_3` (`GClass253.cs:26`): `public bool Bool_3;`
  - `Transform_0` (`GClass253.cs:29`): `public Transform Transform_0;`
  - `Transform_1` (`GClass253.cs:32`): `public Transform Transform_1;`
  - `Transform_2` (`GClass253.cs:35`): `public Transform Transform_2;`
  - `GameObject_0` (`GClass253.cs:38`): `public GameObject GameObject_0;`
  - `Bool_4` (`GClass253.cs:41`): `public bool Bool_4 = true;`
  - `Gclass178_0` (`GClass253.cs:44`): `public GClass178 Gclass178_0;`
  - `Float_2` (`GClass253.cs:47`): `public float Float_2;`
  - `Vector3_0` (`GClass253.cs:50`): `public Vector3 Vector3_0;`
- **Métodos:**
  - `GClass253` (`GClass253.cs:52`): `public GClass253(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass253.cs:84`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_5` (`GClass253.cs:143`): `public void method_5()` — chamadores (il-index): `GClass253::UpdateNodeByBrain`
  - `method_6` (`GClass253.cs:154`): `public void method_6()` — chamadores (il-index): `GClass253::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass254` — DebugRunToCloseCoverNode

`GClass254.cs`, 75 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass254(BotOwner bot) : GClass200<GClass26>(bot)` (`GClass254.cs:6`), corpo até `:75`.

`GClass254` (DebugRunToCloseCoverNode), herda de `GClass200<GClass26>`; decisão `debugRunToCloseCover` (`BotActionNodesClass.cs:199`), criado sob demanda (`CreateNode`). Nó de depuração (debugRunToCloseCover): procura o objeto de depuração `BotEventDebug` na cena (`FindObjectOfType`) para obter o alvo; usa `method_5`/`method_6` para correr à cobertura mais próxima (`GClass254.cs:18-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!(Float_0 > Time.time))` (`GClass254.cs:62`), `Float_0 = Time.time + 3f;` (`GClass254.cs:64`)
- **Estado:**
  - `WithRestart` (`GClass254.cs:8`): `public bool WithRestart = true;`
  - `TargetPosition` (`GClass254.cs:10`): `public BotEventDebug TargetPosition;`
  - `CustomNavigationPoint_0` (`GClass254.cs:13`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Float_0` (`GClass254.cs:16`): `public float Float_0;`
- **Métodos:**
  - `UpdateNodeByBrain` (`GClass254.cs:18`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_5` (`GClass254.cs:60`): `public void method_5()` — chamadores (il-index): `GClass254::UpdateNodeByBrain`
  - `method_6` (`GClass254.cs:70`): `public void method_6()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass255` — DebugRunToCover

`GClass255.cs`, 92 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass255 : GClass200<GClass26>` (`GClass255.cs:10`), corpo até `:92`.

`GClass255` (DebugRunToCover), herda de `GClass200<GClass26>`; decisão `debugRun` (`BotActionNodesClass.cs:163`), criado sob demanda (`CreateNode`). Nó de depuração (debugRun): enche a stamina, corre, e a cada 13 s monta uma lista de posições de pontos de cobertura sorteados (`List_0`) para correr entre eles (`GClass255.cs:32-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_2 < Time.time)` (`GClass255.cs:37`), `Float_2 = Time.time + 13f;` (`GClass255.cs:39`), `if (!(Float_0 < Time.time))` (`GClass255.cs:59`), `Float_0 = Time.time + 3f;` (`GClass255.cs:63`), `if (Float_1 < Time.time)` (`GClass255.cs:76`), `Float_1 = Time.time + 1f;` (`GClass255.cs:78`)
  - Laços: `foreach (GroupPoint item in GClass856.RandomElement(BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.Points.Where((GroupPoin …` (`GClass255.cs:43`), `foreach (SpawnPointMarker spawnPointMarker in BotOwner_0.BotsGroup.BotZone.SpawnPointMarkers)` (`GClass255.cs:47`)
  - Alocações: `List_0 = new List<Vector3>();` (`GClass255.cs:42`), `foreach (GroupPoint item in GClass856.RandomElement(BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.Points.Where((GroupPoin …` (`GClass255.cs:43`)
- **Estado:**
  - `Float_0` (`GClass255.cs:13`): `public float Float_0;`
  - `Float_1` (`GClass255.cs:16`): `public float Float_1;`
  - `Float_2` (`GClass255.cs:19`): `public float Float_2;`
  - `List_0` (`GClass255.cs:22`): `public List<Vector3> List_0;`
  - `Nullable_0` (`GClass255.cs:25`): `public Vector3? Nullable_0;`
- **Métodos:**
  - `GClass255` (`GClass255.cs:27`): `public GClass255(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass255.cs:32`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_5` (`GClass255.cs:57`): `public void method_5()` — chamadores (il-index): `GClass255::UpdateNodeByBrain`
  - `method_6` (`GClass255.cs:74`): `public void method_6()` — chamadores (il-index): **nenhum**
  - `method_7` (`GClass255.cs:88`): `public bool method_7(GroupPoint x)` — chamadores (il-index): `GClass255::UpdateNodeByBrain` (ponteiro)
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass256` — DebugRunToPointNode

`GClass256.cs`, 77 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass256(BotOwner bot) : GClass200<GClass26>(bot)` (`GClass256.cs:7`), corpo até `:77`.

`GClass256` (DebugRunToPointNode), herda de `GClass200<GClass26>`; decisão `debugRunToPoint` (`BotActionNodesClass.cs:189`), criado sob demanda (`CreateNode`). Nó de depuração (debugRunToPoint): procura `BotEventDebug` na cena para obter o destino, desconta `Time.deltaTime` de um contador e corre ao ponto (`GClass256.cs:21-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Float_1 -= Time.deltaTime;` (`GClass256.cs:38`)
  - Física e navegação: `if (NavMesh.SamplePosition(TargetPosition.position, out var hit, 10f, -1))` (`GClass256.cs:44`)
- **Estado:**
  - `UpdatePointTimerDelta` (`GClass256.cs:9`): `public float UpdatePointTimerDelta = 10f;`
  - `WithRestart` (`GClass256.cs:11`): `public bool WithRestart = true;`
  - `TargetPosition` (`GClass256.cs:13`): `public Transform TargetPosition;`
  - `Float_0` (`GClass256.cs:16`): `public float Float_0;`
  - `Float_1` (`GClass256.cs:19`): `public float Float_1;`
- **Métodos:**
  - `UpdateNodeByBrain` (`GClass256.cs:21`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_5` (`GClass256.cs:72`): `public void method_5()` — chamadores (il-index): `GClass256::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass257` — DebugZigZagRunNode

`GClass257.cs`, 90 linhas, herda de `GClass200<GClass26>`. Declaração: `public class GClass257(BotOwner bot) : GClass200<GClass26>(bot)` (`GClass257.cs:7`), corpo até `:90`.

`GClass257` (DebugZigZagRunNode), herda de `GClass200<GClass26>`; decisão `debugZigZagRunNode` (`BotActionNodesClass.cs:201`), criado sob demanda (`CreateNode`). Nó de depuração (debugZigZagRunNode): enche a stamina, corre, e a cada 1 s confere a diferença de altura em relação ao ponto de destino (`GClass257.cs:27-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!(Float_0 < Time.time))` (`GClass257.cs:34`), `Float_0 = Time.time + 1f;` (`GClass257.cs:38`), `if (Float_1 > Time.time)` (`GClass257.cs:76`), `Float_1 = Time.time + 5f;` (`GClass257.cs:80`)
  - Física e navegação: `if (NavMesh.SamplePosition(new Vector3(x, y, z), out var hit, 100f, -1) && !BotRun.CalcPathToMoveZigZagAndGo(hit.position, BotOwne …` (`GClass257.cs:56`)
- **Estado:**
  - `Float_0` (`GClass257.cs:10`): `public float Float_0;`
  - `Float_1` (`GClass257.cs:13`): `public float Float_1;`
  - `Vector3_0` (`GClass257.cs:16`): `public Vector3 Vector3_0;`
  - `Vector3_1` (`GClass257.cs:19`): `public Vector3 Vector3_1;`
  - `Vector3_2` (`GClass257.cs:22`): `public Vector3 Vector3_2 = Vector3.positiveInfinity;`
  - `Bool_0` (`GClass257.cs:25`): `public bool Bool_0;`
- **Métodos:**
  - `UpdateNodeByBrain` (`GClass257.cs:27`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_5` (`GClass257.cs:63`): `public void method_5()` — chamadores (il-index): `GClass257::UpdateNodeByBrain`
  - `method_6` (`GClass257.cs:74`): `public void method_6()` — chamadores (il-index): `GClass257::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass258` — TeleportNode

`GClass258.cs`, 23 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass258 : GClass177<GClass26>` (`GClass258.cs:4`), corpo até `:23`.

`GClass258` (TeleportNode), herda de `GClass177<GClass26>`; decisão `teleportToCover` (`BotActionNodesClass.cs:137`), criado no spawn (`ActionsList`). Teleporte à cobertura (teleportToCover): pede o ponto a `BotAttackManager.PointToGo()`, o define como cobertura atual, adia deitar por 1 s (`BotLay.DelayPosibleLayFor`), **teleporta o bot** (`Mover.Teleport`), avisa `Memory.ComeToPoint()` e para o movimento (`GClass258.cs:11-`). Decisão usada pelo Zryachiy.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass258` (`GClass258.cs:6`): `public GClass258(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass258.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass259` — OpenDoorRequestDecision

`GClass259.cs`, 29 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass259 : GClass177<GClass26>` (`GClass259.cs:5`), corpo até `:29`.

`GClass259` (OpenDoorRequestDecision), herda de `GClass177<GClass26>`; decisão `doorOpen` (`BotActionNodesClass.cs:23`), criado no spawn (`ActionsList`). Abre porta (doorOpen): se o bot está a menos de ~1,4 m da porta (distância ao quadrado < 2) chama `DoorOpener.Interact(porta, Open)`; senão delega ao sub-nó `Gclass214_0` para chegar até ela (`GClass259.cs:18-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Estado:**
  - `Gclass214_0` (`GClass259.cs:8`): `public GClass214 Gclass214_0;`
  - `GClass596_0` (`GClass259.cs:10`): `public GClass596 GClass596_0 => BotOwner_0.BotRequestController.CurRequest as GClass596;`
- **Métodos:**
  - `GClass259` (`GClass259.cs:12`): `public GClass259(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass259.cs:18`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass260` — PanicSitNode

`GClass260.cs`, 26 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass260 : GClass177<GClass26>` (`GClass260.cs:4`), corpo até `:26`.

`GClass260` (PanicSitNode), herda de `GClass177<GClass26>`; decisão `panicSitting` (`BotActionNodesClass.cs:79`), criado no spawn (`ActionsList`). Sentar em pânico (panicSitting): lê `DangerPointsData.PanicPower`, não corre, usa-o como nível de pose (`SetPoseLevel`), para o movimento e olha para o inimigo visível ou para outro ponto (`GClass260.cs:11-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass260` (`GClass260.cs:6`): `public GClass260(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass260.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass261` — EatDrinkNode

`GClass261.cs`, 15 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass261 : GClass177<GClass26>` (`GClass261.cs:4`), corpo até `:15`.

`GClass261` (EatDrinkNode), herda de `GClass177<GClass26>`; decisão `eatDrink` (`BotActionNodesClass.cs:103`), criado no spawn (`ActionsList`). Comer e beber (eatDrink): `EatDrinkData.ManualUpdate()` a cada frame (`GClass261.cs:11-14`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass261` (`GClass261.cs:6`): `public GClass261(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass261.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass262` — FriendlyTiltNode

`GClass262.cs`, 15 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass262 : GClass177<GClass26>` (`GClass262.cs:4`), corpo até `:15`.

`GClass262` (FriendlyTiltNode), herda de `GClass177<GClass26>`; decisão `friendlyTilt` (`BotActionNodesClass.cs:101`), criado no spawn (`ActionsList`). Inclinar-se para amigo (friendlyTilt): `FriendlyTilt.ManualUpdate()` a cada frame (`GClass262.cs:11-14`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass262` (`GClass262.cs:6`): `public GClass262(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass262.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass263` — GestureNode

`GClass263.cs`, 26 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass263(BotOwner bot) : GClass177<GClass26>(bot)` (`GClass263.cs:5`), corpo até `:26`.

`GClass263` (GestureNode), herda de `GClass177<GClass26>`; decisão `gesture` (`BotActionNodesClass.cs:111`), criado no spawn (`ActionsList`); decisão `debugGestus` (`BotActionNodesClass.cs:169`), criado sob demanda (`CreateNode`). Gestos (gesture e debugGestus): para o movimento e, se há pedido de gesto em execução (`Gesture.CurRequestExecuting()`), vira para o solicitante e inicia a segunda parte do gesto quando o ângulo bate (`GClass263.cs:9-`). É o único nó mapeado por duas decisões.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode` ×2
- **Estado:**
  - `VISIBLE_SECTOR` (`GClass263.cs:7`): `public readonly float VISIBLE_SECTOR = 0.7660444f;`
- **Métodos:**
  - `UpdateNodeByBrain` (`GClass263.cs:9`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass264` — PatrolDropItemsNode

`GClass264.cs`, 15 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass264 : GClass177<GClass26>` (`GClass264.cs:4`), corpo até `:15`.

`GClass264` (PatrolDropItemsNode), herda de `GClass177<GClass26>`; decisão `botDropItem` (`BotActionNodesClass.cs:115`), criado no spawn (`ActionsList`). Largar item (botDropItem): `PlanDropItem.ManualUpdate()` a cada frame (`GClass264.cs:11-14`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`, `GClass247::.ctor`
- **Métodos:**
  - `GClass264` (`GClass264.cs:6`): `public GClass264(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass264.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass265` — PatrolTakeItemsNode

`GClass265.cs`, 15 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass265 : GClass177<GClass26>` (`GClass265.cs:4`), corpo até `:15`.

`GClass265` (PatrolTakeItemsNode), herda de `GClass177<GClass26>`; decisão `botTakeItem` (`BotActionNodesClass.cs:117`), criado no spawn (`ActionsList`). Pegar item (botTakeItem): `ItemTaker.ManualUpdate()` a cada frame (`GClass265.cs:11-14`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`, `GClass247::.ctor`
- **Métodos:**
  - `GClass265` (`GClass265.cs:6`): `public GClass265(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass265.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass266` — PeacefulNode

`GClass266.cs`, 15 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass266 : GClass177<GClass26>` (`GClass266.cs:4`), corpo até `:15`.

`GClass266` (PeacefulNode), herda de `GClass177<GClass26>`; decisão `peaceful` (`BotActionNodesClass.cs:113`), criado no spawn (`ActionsList`). Ação de paz (peaceful): `PeacefulActions.UpdateAction()` a cada frame (`GClass266.cs:11-14`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass266` (`GClass266.cs:6`): `public GClass266(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass266.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass267` — PeaceHardAimNode

`GClass267.cs`, 15 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass267 : GClass177<GClass26>` (`GClass267.cs:4`), corpo até `:15`.

`GClass267` (PeaceHardAimNode), herda de `GClass177<GClass26>`; decisão `peaceHardAim` (`BotActionNodesClass.cs:107`), criado no spawn (`ActionsList`). Mira difícil em paz (peaceHardAim): `PeaceHardAim.ManualUpdate()` a cada frame (`GClass267.cs:11-14`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass267` (`GClass267.cs:6`): `public GClass267(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass267.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass268` — PeaceLookNode

`GClass268.cs`, 15 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass268 : GClass177<GClass26>` (`GClass268.cs:4`), corpo até `:15`.

`GClass268` (PeaceLookNode), herda de `GClass177<GClass26>`; decisão `peaceLook` (`BotActionNodesClass.cs:109`), criado no spawn (`ActionsList`). Olhar em paz (peaceLook): `PeaceLook.ManualUpdate()` a cada frame (`GClass268.cs:11-14`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass268` (`GClass268.cs:6`): `public GClass268(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass268.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass271` — WatchSecondWeaponNode

`GClass271.cs`, 15 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass271 : GClass177<GClass26>` (`GClass271.cs:4`), corpo até `:15`.

`GClass271` (WatchSecondWeaponNode), herda de `GClass177<GClass26>`; decisão `watchSecondWeapon` (`BotActionNodesClass.cs:105`), criado no spawn (`ActionsList`). Olhar a segunda arma (watchSecondWeapon): `SecondWeaponData.ManualUpdate()` a cada frame (`GClass271.cs:11-14`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass271` (`GClass271.cs:6`): `public GClass271(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass271.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass272` — PlantMineNode

`GClass272.cs`, 27 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass272 : GClass177<GClass26>` (`GClass272.cs:5`), corpo até `:27`.

`GClass272` (PlantMineNode), herda de `GClass177<GClass26>`; decisão `plantMine` (`BotActionNodesClass.cs:143`), criado no spawn (`ActionsList`). Planta mina (plantMine): agacha quase até o chão (`SetPose(0.1f)`), para o movimento e, se não está plantando e há mina ativa (`MinesData.CurrentActive`), vira para a posição dela quando a distância horizontal ao quadrado passa de 0,01 (`GClass272.cs:12-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass272` (`GClass272.cs:7`): `public GClass272(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass272.cs:12`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass273` — RepairMalfunctionNode

`GClass273.cs`, 15 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass273 : GClass177<GClass26>` (`GClass273.cs:4`), corpo até `:15`.

`GClass273` (RepairMalfunctionNode), herda de `GClass177<GClass26>`; decisão `repairMalfunction` (`BotActionNodesClass.cs:45`), criado no spawn (`ActionsList`). Conserta pane da arma (repairMalfunction): `WeaponManager.Malfunctions.Update()` a cada frame (`GClass273.cs:11-14`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass273` (`GClass273.cs:6`): `public GClass273(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass273.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass276` — ShootFromPlace

`GClass276.cs`, 207 linhas, herda de `GClass177<GClass28>`. Declaração: `public class GClass276 : GClass177<GClass28>` (`GClass276.cs:7`), corpo até `:207`.

`GClass276` (ShootFromPlace), herda de `GClass177<GClass28>`; decisão `shootFromPlace` (`BotActionNodesClass.cs:37`), criado no spawn (`ActionsList`). Atira do lugar (shootFromPlace): `method_1(data)` e `method_0()` a cada frame (`GClass276.cs:45-49`); a lógica de escolher alvo e atirar está nesses métodos (`:51`, `:97`) e em `method_2`/`method_3` (`:178`, `:192`). Base de `GClass277`.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`, `GClass277::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_2 > Time.time)` (`GClass276.cs:53`), `Float_2 = Time.time + 2f;` (`GClass276.cs:57`), `Float_3 = Time.time + 1.5f;` (`GClass276.cs:92`), `if (BotOwner_0.BotLay.IsLay && Float_0 < Time.time)` (`GClass276.cs:107`), `if (Float_3 < Time.time)` (`GClass276.cs:111`), `Float_0 = Time.time + 3f;` (`GClass276.cs:126`), `if (!BotOwner_0.ShootFromPlace.CanShootLay && Float_0 < Time.time)` (`GClass276.cs:133`), `if (Float_1 < Time.time)` (`GClass276.cs:142`), `Float_1 = Time.time + 2f;` (`GClass276.cs:144`)
  - Laços: `for (int i = 0; i < Mathf.Min(BotOwner_0.BotsGroup.MembersCount, Int_0); i++)` (`GClass276.cs:62`)
- **Estado:**
  - `CanLay` (`GClass276.cs:9`): `public bool CanLay = true;`
  - `Gclass178_0` (`GClass276.cs:12`): `public GClass178 Gclass178_0;`
  - `Gclass274_0` (`GClass276.cs:15`): `public GClass274 Gclass274_0;`
  - `Float_0` (`GClass276.cs:18`): `public float Float_0;`
  - `Float_1` (`GClass276.cs:21`): `public float Float_1;`
  - `Float_2` (`GClass276.cs:24`): `public float Float_2;`
  - `Float_3` (`GClass276.cs:27`): `public float Float_3;`
  - `Float_4` (`GClass276.cs:30`): `public float Float_4 = 0.7f;`
  - `Float_5` (`GClass276.cs:33`): `public float Float_5 = 2.89f;`
  - `Int_0` (`GClass276.cs:36`): `public int Int_0 = 6;`
- **Métodos:**
  - `GClass276` (`GClass276.cs:38`): `public GClass276(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass276.cs:45`): `public override void UpdateNodeByBrain(GClass28 data)` — chamadores (il-index): **nenhum**
  - `method_0` (`GClass276.cs:51`): `public void method_0()` — chamadores (il-index): `GClass276::UpdateNodeByBrain`
  - `method_1` (`GClass276.cs:97`): `public void method_1(GClass28 data)` — chamadores (il-index): `GClass276::UpdateNodeByBrain`, `GClass277::UpdateNodeByBrain` ×2
  - `method_2` (`GClass276.cs:178`): `public bool method_2()` — chamadores (il-index): `GClass276::method_1`, `GClass277::method_6` ×2
  - `method_3` (`GClass276.cs:192`): `public void method_3(GClass28 data)` — chamadores (il-index): `GClass276::method_1` ×3
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass277` — ShootFromCover

`GClass277.cs`, 346 linhas, herda de `GClass276`. Declaração: `public class GClass277 : GClass276` (`GClass277.cs:6`), corpo até `:346`.

`GClass277` (ShootFromCover), herda de `GClass276`; decisão `shootFromCover` (`BotActionNodesClass.cs:55`), criado no spawn (`ActionsList`). Atira da cobertura (shootFromCover): herda de `GClass276`. Sem ponto de cobertura atual, usa o tiro do lugar (`method_1`); sem inimigo ou com o inimigo do lado da parede (produto escalar de `goalEnemy.Direction` com `ToWallVector` > 0) usa a cobertura (`UpdateUseCover`, `:60`); senão atira do lugar (`GClass277.cs:38-`). Base de `GClass278`.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`, `GClass278::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - BotOwner_0.Memory.BotCurrentCoverInfo.LastChangeCoverStatusTime > 0.6f)` (`GClass277.cs:241`), `if (Float_9 < Time.time)` (`GClass277.cs:269`), `Float_9 = Time.time + 6f;` (`GClass277.cs:271`), `if (goalEnemy != null && Time.time - goalEnemy.PersonalLastSeenTime < 3f && Time.time - BotOwner_0.Memory.BotCurrentCoverInfo.Last …` (`GClass277.cs:317`), `return BotOwner_0.Memory.BotCurrentCoverInfo.nextToLookTime < Time.time;` (`GClass277.cs:344`)
- **Estado:**
  - `WAIT_FOR_TILT` (`GClass277.cs:8`): `public const float WAIT_FOR_TILT = 0.6f;`
  - `BOT_CLOSE` (`GClass277.cs:10`): `public const float BOT_CLOSE = 0.14f;`
  - `LAY_CHECK_DELTA` (`GClass277.cs:12`): `public const float LAY_CHECK_DELTA = 6f;`
  - `Float_6` (`GClass277.cs:15`): `public const float Float_6 = 32f;`
  - `Float_7` (`GClass277.cs:18`): `public const float Float_7 = 0.5f;`
  - `Float_8` (`GClass277.cs:21`): `public const float Float_8 = 3f;`
  - `ShootType` (`GClass277.cs:23`): `public ShootFromCoverType ShootType;`
  - `Float_9` (`GClass277.cs:26`): `public float Float_9;`
  - `Bool_0` (`GClass277.cs:29`): `public bool Bool_0;`
  - `CustomNavigationPoint_0` (`GClass277.cs:31`): `public CustomNavigationPoint CustomNavigationPoint_0 => BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint;`
- **Métodos:**
  - `GClass277` (`GClass277.cs:33`): `public GClass277(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass277.cs:38`): `public override void UpdateNodeByBrain(GClass28 data)` — chamadores (il-index): **nenhum**
  - `UpdateUseCover` (`GClass277.cs:60`): `public void UpdateUseCover(GClass26 data)` — chamadores (il-index): `GClass277::UpdateNodeByBrain` ×2
  - `method_4` (`GClass277.cs:74`): `public bool method_4(bool updateVisibility)` — chamadores (il-index): `GClass277::UpdateUseCover`
  - `method_5` (`GClass277.cs:163`): `public void method_5()` — chamadores (il-index): `GClass277::method_4`
  - `method_6` (`GClass277.cs:202`): `public void method_6()` — chamadores (il-index): `GClass277::method_4`
  - `method_7` (`GClass277.cs:259`): `public bool method_7()` — chamadores (il-index): **nenhum**
  - `method_8` (`GClass277.cs:281`): `public bool method_8()` — chamadores (il-index): `GClass277::method_4` ×2
  - `method_9` (`GClass277.cs:306`): `public void method_9()` — chamadores (il-index): `GClass277::method_4` ×2
  - `method_10` (`GClass277.cs:312`): `public void method_10()` — chamadores (il-index): `GClass277::UpdateUseCover`
  - `method_11` (`GClass277.cs:324`): `public bool method_11()` — chamadores (il-index): `GClass277::method_4`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass278` — HoldPosition

`GClass278.cs`, 128 linhas, herda de `GClass277`. Declaração: `public class GClass278 : GClass277` (`GClass278.cs:6`), corpo até `:128`.

`GClass278` (HoldPosition), herda de `GClass277`; decisão `holdPosition` (`BotActionNodesClass.cs:29`), criado no spawn (`ActionsList`). Segura posição (holdPosition): não corre, para o movimento; se o tempo da decisão (`data.FinishTime`) acabou, avisa `Memory.Spotted(byHit: false)` e sai; senão atualiza (`method_13`, `method_12`) e, com inimigo visível, pode deitar na cobertura se `Cover.CAN_LAY_TO_COVER` permite (`GClass278.cs:19-`). Herda de `GClass277`.

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`, `GClass279::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (data != null && data.FinishTime < Time.time)` (`GClass278.cs:23`), `if (!(Float_11 > Time.time))` (`GClass278.cs:74`), `Float_11 = Time.time + 2f;` (`GClass278.cs:76`), `if (Float_10 > Time.time || BotOwner_0.WeaponManager.Reload.Reloading)` (`GClass278.cs:98`), `Float_10 = Time.time + 1f;` (`GClass278.cs:102`), `if (Time.time - BotOwner_0.Memory.GoalEnemy.GroupOwner.EnemyLastSeenTimeReal > 5f)` (`GClass278.cs:113`)
- **Estado:**
  - `Float_10` (`GClass278.cs:9`): `public float Float_10;`
  - `Float_11` (`GClass278.cs:12`): `public float Float_11;`
- **Métodos:**
  - `GClass278` (`GClass278.cs:14`): `public GClass278(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass278.cs:19`): `public override void UpdateNodeByBrain(GClass28 data)` — chamadores (il-index): **nenhum**
  - `method_12` (`GClass278.cs:72`): `public void method_12()` — chamadores (il-index): `GClass278::UpdateNodeByBrain`
  - `Look` (`GClass278.cs:84`): `public virtual void Look()` — chamadores (il-index): `GClass278::UpdateNodeByBrain`, `GClass279::Look`
  - `method_13` (`GClass278.cs:96`): `public void method_13()` — chamadores (il-index): `GClass278::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass280` — ShootFromStationary

`GClass280.cs`, 40 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass280 : GClass177<GClass26>` (`GClass280.cs:5`), corpo até `:40`.

`GClass280` (ShootFromStationary), herda de `GClass177<GClass26>`; decisão `shootFromStationary` (`BotActionNodesClass.cs:83`), criado no spawn (`ActionsList`). Atira da arma estacionária (shootFromStationary): sem ligação (`Stationary.CurLink`) sai; se a arma não foi tomada, toma (`Take()`); com inimigo e munição, para o movimento e confere se o inimigo está no setor da arma (`IsEnemyAtSector`) (`GClass280.cs:16-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Estado:**
  - `Gclass180_0` (`GClass280.cs:8`): `public GClass180 Gclass180_0;`
- **Métodos:**
  - `GClass280` (`GClass280.cs:10`): `public GClass280(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass280.cs:16`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_0` (`GClass280.cs:36`): `public bool method_0()` — chamadores (il-index): `GClass280::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass281` — ShootSuppressNode

`GClass281.cs`, 231 linhas, herda de `GClass177<GClass27>`. Declaração: `public class GClass281 : GClass177<GClass27>` (`GClass281.cs:6`), corpo até `:231`.

`GClass281` (ShootSuppressNode), herda de `GClass177<GClass27>`; decisão `suppressFire` (`BotActionNodesClass.cs:63`), criado no spawn (`ActionsList`). Supressão (suppressFire): obtém o ponto (`GetPoint`, `:37`), corrige-o por `method_2` e, se o lança-granadas sob o cano está ativo (`UnderbarrelLauncherController.IsActive`), atira com ele; há ainda `method_0` e `method_1` (`GClass281.cs:46-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (CustomNavigationPoint_0 == null || Float_0 > Time.time)` (`GClass281.cs:124`), `Float_0 = Time.time + 1f;` (`GClass281.cs:128`), `if (Time.time - BotOwner_0.Memory.BotCurrentCoverInfo.LastChangeCoverStatusTime > Float_1)` (`GClass281.cs:161`), `if (Float_2 > Time.time)` (`GClass281.cs:195`), `Float_2 = Time.time + 0.2f;` (`GClass281.cs:200`), `Float_2 = Time.time + 2.5f;` (`GClass281.cs:227`)
  - Física e navegação: `Bool_0 = !Physics.Linecast(start, vector2, LayerMaskClass.HighPolyWithTerrainMask);` (`GClass281.cs:215`)
- **Estado:**
  - `Float_0` (`GClass281.cs:9`): `public float Float_0;`
  - `Float_1` (`GClass281.cs:12`): `public float Float_1 = 0.6f;`
  - `Bool_0` (`GClass281.cs:15`): `public bool Bool_0;`
  - `Float_2` (`GClass281.cs:18`): `public float Float_2;`
  - `Float_3` (`GClass281.cs:21`): `public float Float_3 = 0.1f;`
  - `Gclass187_0` (`GClass281.cs:24`): `public GClass187 Gclass187_0;`
  - `Vector3_0` (`GClass281.cs:27`): `public Vector3 Vector3_0;`
  - `CustomNavigationPoint_0` (`GClass281.cs:29`): `public CustomNavigationPoint CustomNavigationPoint_0 => BotOwner_0.Memory.CurCustomCoverPoint;`
- **Métodos:**
  - `GClass281` (`GClass281.cs:31`): `public GClass281(BotOwner bot)`
  - `GetPoint` (`GClass281.cs:37`): `public Vector3? GetPoint(GClass27 data)` — chamadores (il-index): `GClass281::UpdateNodeByBrain`
  - `UpdateNodeByBrain` (`GClass281.cs:46`): `public override void UpdateNodeByBrain(GClass27 data)` — chamadores (il-index): **nenhum**
  - `method_0` (`GClass281.cs:122`): `public void method_0()` — chamadores (il-index): `GClass281::UpdateNodeByBrain`
  - `method_1` (`GClass281.cs:179`): `public bool method_1()` — chamadores (il-index): `GClass281::method_0` ×2
  - `method_2` (`GClass281.cs:193`): `public bool method_2(Vector3 toShoot, out Vector3 shootResult)` — chamadores (il-index): `GClass281::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass282` — StandByNode

`GClass282.cs`, 15 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass282 : GClass177<GClass26>` (`GClass282.cs:4`), corpo até `:15`.

`GClass282` (StandByNode), herda de `GClass177<GClass26>`; decisão `standBy` (`BotActionNodesClass.cs:61`), criado no spawn (`ActionsList`). Espera (standBy): `StandBy.UpdateNode()` a cada frame (`GClass282.cs:11-14`): o teleporte para a cobertura do sono está no subsistema (`BotStandBy`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass282` (`GClass282.cs:6`): `public GClass282(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass282.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass283` — StimulatorsNode

`GClass283.cs`, 18 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass283 : GClass177<GClass26>` (`GClass283.cs:4`), corpo até `:18`.

`GClass283` (StimulatorsNode), herda de `GClass177<GClass26>`; decisão `healStimulators` (`BotActionNodesClass.cs:87`), criado no spawn (`ActionsList`). Usa estimulantes (healStimulators): se não está usando remédio, `Medecine.Stimulators.TryApply()` (`GClass283.cs:11-16`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass283` (`GClass283.cs:6`): `public GClass283(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass283.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass284` — SuppressStationaryNode

`GClass284.cs`, 31 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass284 : GClass177<GClass26>` (`GClass284.cs:5`), corpo até `:31`.

`GClass284` (SuppressStationaryNode), herda de `GClass177<GClass26>`; decisão `suppressStationary` (`BotActionNodesClass.cs:85`), criado no spawn (`ActionsList`). Supressão com metralhadora fixa (suppressStationary): sem ligação (`Stationary.CurLink`) não faz nada; senão toma a arma se preciso, para o movimento se há munição em processo (`CheckAmmonProcess`) e delega o tiro ao sub-nó `Gclass186_0` (`GClass284.cs:16-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Estado:**
  - `Gclass186_0` (`GClass284.cs:8`): `public GClass186 Gclass186_0;`
- **Métodos:**
  - `GClass284` (`GClass284.cs:10`): `public GClass284(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass284.cs:16`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass286` — ThrowGrenadeFromPlaceNode

`GClass286.cs`, 69 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass286 : GClass177<GClass26>` (`GClass286.cs:7`), corpo até `:69`.

`GClass286` (ThrowGrenadeFromPlaceNode), herda de `GClass177<GClass26>`; decisão `runAndThrowGrenadeFromPlace` (`BotActionNodesClass.cs:69`), criado no spawn (`ActionsList`). Corre e arremessa granada do lugar (runAndThrowGrenadeFromPlace): não corre (`Mover.Sprint(false)`), atualiza o destino por intervalo (`method_3`), vai (`method_0`) e, ao chegar (`IsComeTo(REACH_DIST)`), chama `method_2` e `Grenades.DoThrow()` (`GClass286.cs:25-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_0 < Time.time)` (`GClass286.cs:29`), `Float_0 = Time.time + BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;` (`GClass286.cs:61`)
- **Estado:**
  - `Float_0` (`GClass286.cs:10`): `public float Float_0;`
  - `Vector3_0` (`GClass286.cs:13`): `public Vector3 Vector3_0;`
  - `Bool_0` (`GClass286.cs:16`): `public bool Bool_0;`
  - `GClass599_0` (`GClass286.cs:18`): `public GClass599 GClass599_0 => BotOwner_0.BotRequestController.CurRequest as GClass599;`
- **Métodos:**
  - `GClass286` (`GClass286.cs:20`): `public GClass286(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass286.cs:25`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_0` (`GClass286.cs:41`): `public void method_0()` — chamadores (il-index): `GClass286::UpdateNodeByBrain`
  - `method_1` (`GClass286.cs:47`): `public DoorInteractionStatus method_1()` — chamadores (il-index): `GClass286::UpdateNodeByBrain`
  - `method_2` (`GClass286.cs:52`): `public void method_2()` — chamadores (il-index): `GClass286::UpdateNodeByBrain`
  - `method_3` (`GClass286.cs:59`): `public void method_3()` — chamadores (il-index): `GClass286::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass287` — ThrowGrenadeRequestNode

`GClass287.cs`, 105 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass287 : GClass177<GClass26>` (`GClass287.cs:8`), corpo até `:105`.

`GClass287` (ThrowGrenadeRequestNode), herda de `GClass177<GClass26>`; decisão `throwGrenadeFromPlace` (`BotActionNodesClass.cs:67`), criado no spawn (`ActionsList`). Arremessa granada do lugar (throwGrenadeFromPlace): não corre, atualiza o plano por intervalo (`method_2`), vai ao `PlaceToThrow`; quando está a menos de 0,5 m (distância ao quadrado < 0,25), avisa `Memory.ComeToPoint()` e para o movimento para arremessar (`GClass287.cs:29-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_0 < Time.time)` (`GClass287.cs:33`), `Float_0 = Time.time + BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;` (`GClass287.cs:83`)
  - Inscrições em evento: `BotOwner_0.WeaponManager.Grenades.OnGrenadeThrowComplete += delegate` (`GClass287.cs:55`)
- **Estado:**
  - `Float_0` (`GClass287.cs:11`): `public float Float_0;`
  - `Vector3_0` (`GClass287.cs:14`): `public Vector3 Vector3_0;`
  - `Bool_0` (`GClass287.cs:17`): `public bool Bool_0;`
  - `Bool_1` (`GClass287.cs:20`): `public bool Bool_1;`
  - `GClass601_0` (`GClass287.cs:22`): `public GClass601 GClass601_0 => BotOwner_0.BotRequestController.CurRequest as GClass601;`
- **Métodos:**
  - `GClass287` (`GClass287.cs:24`): `public GClass287(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass287.cs:29`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_0` (`GClass287.cs:70`): `public void method_0()` — chamadores (il-index): `GClass287::UpdateNodeByBrain`
  - `method_1` (`GClass287.cs:76`): `public DoorInteractionStatus method_1()` — chamadores (il-index): `GClass287::UpdateNodeByBrain`
  - `method_2` (`GClass287.cs:81`): `public void method_2()` — chamadores (il-index): `GClass287::UpdateNodeByBrain`
  - `method_3` (`GClass287.cs:95`): `public void method_3(ThrowWeapItemClass weap)` — chamadores (il-index): `GClass287::UpdateNodeByBrain` (ponteiro)
  - `method_4` (`GClass287.cs:101`): `public void method_4()` — chamadores (il-index): `GClass287::UpdateNodeByBrain` (ponteiro)
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass288` — TurnAwayNode

`GClass288.cs`, 18 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass288 : GClass177<GClass26>` (`GClass288.cs:4`), corpo até `:18`.

`GClass288` (TurnAwayNode), herda de `GClass177<GClass26>`; decisão `turnAwayLight` (`BotActionNodesClass.cs:59`), criado no spawn (`ActionsList`). Desviar da luz (turnAwayLight): se `BotTurnAwayLight.IsActive`, chama `BotTurnAwayLight.Update()` (`GClass288.cs:11-17`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass288` (`GClass288.cs:6`): `public GClass288(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass288.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass289` — WarnPlayerDecision

`GClass289.cs`, 71 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass289 : GClass177<GClass26>` (`GClass289.cs:5`), corpo até `:71`.

`GClass289` (WarnPlayerDecision), herda de `GClass177<GClass26>`; decisão `warnPlayer` (`BotActionNodesClass.cs:25`), criado no spawn (`ActionsList`). Avisar jogador (warnPlayer): trabalha com um `WarnPlayerRequest` e sua máquina de estados `StateWarnPlayer` (`goTo` → `stay`…): enquanto está em `goTo`, vai até onde pode avisar e, quando `ShouldWarnFromCurrentPosition()`, marca o aviso como iniciado e passa a `stay` (`GClass289.cs:26-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Estado:**
  - `Gclass251_0` (`GClass289.cs:8`): `public GClass251 Gclass251_0;`
  - `Gclass189_0` (`GClass289.cs:11`): `public GClass189 Gclass189_0;`
  - `Gclass290_0` (`GClass289.cs:14`): `public GClass290 Gclass290_0;`
  - `WarnPlayerRequest_0` (`GClass289.cs:16`): `public WarnPlayerRequest WarnPlayerRequest_0 => BotOwner_0.WarnData.WarnPlayerRequest;`
- **Métodos:**
  - `GClass289` (`GClass289.cs:18`): `public GClass289(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass289.cs:26`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass291` — DebugBotDropItemNode

`GClass291.cs`, 31 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass291 : GClass177<GClass26>` (`GClass291.cs:6`), corpo até `:31`.

`GClass291` (DebugBotDropItemNode), herda de `GClass177<GClass26>`; decisão `debugDrop` (`BotActionNodesClass.cs:165`), criado sob demanda (`CreateNode`). Nó de depuração (debugDrop): para o movimento e roda o seu `ManualUpdate` (`GClass291.cs:16-`, `:22`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_0 < Time.time)` (`GClass291.cs:24`), `Float_0 = Time.time + 2f;` (`GClass291.cs:26`)
- **Estado:**
  - `Float_0` (`GClass291.cs:9`): `public float Float_0;`
- **Métodos:**
  - `GClass291` (`GClass291.cs:11`): `public GClass291(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass291.cs:16`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass291.cs:22`): `public void ManualUpdate()` — chamadores (il-index): `GClass291::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass292` — DebugBotTakeItemNode

`GClass292.cs`, 15 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass292 : GClass177<GClass26>` (`GClass292.cs:4`), corpo até `:15`.

`GClass292` (DebugBotTakeItemNode), herda de `GClass177<GClass26>`; decisão `debugTake` (`BotActionNodesClass.cs:167`), criado sob demanda (`CreateNode`). Nó de depuração (debugTake): `ItemTaker.ManualUpdate()` a cada frame (`GClass292.cs:11-14`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass292` (`GClass292.cs:6`): `public GClass292(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass292.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass295` — DebugGetMeleeNode

`GClass295.cs`, 43 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass295 : GClass177<GClass26>` (`GClass295.cs:6`), corpo até `:43`.

`GClass295` (DebugGetMeleeNode), herda de `GClass177<GClass26>`; decisão `debugMeleeChange` (`BotActionNodesClass.cs:171`), criado sob demanda (`CreateNode`). Nó de depuração (debugMeleeChange): a cada 10 s alterna entre arma principal (`ChangeToMain`) e arma branca (`ChangeToMelee`), registrando `Debug.LogError`, e para o movimento (`GClass295.cs:24-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `Float_0 = Time.time + 20f;` (`GClass295.cs:21`), `if (Float_0 < Time.time)` (`GClass295.cs:26`), `Float_0 = Time.time + 10f;` (`GClass295.cs:28`)
- **Estado:**
  - `Float_0` (`GClass295.cs:9`): `public float Float_0;`
  - `Bool_0` (`GClass295.cs:12`): `public bool Bool_0;`
- **Métodos:**
  - `GClass295` (`GClass295.cs:14`): `public GClass295(BotOwner bot)`
  - `Awake` (`GClass295.cs:19`): `public override void Awake()` — chamadores (il-index): **nenhum**
  - `UpdateNodeByBrain` (`GClass295.cs:24`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass296` — DebugGrenadeNode

`GClass296.cs`, 173 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass296(BotOwner bot) : GClass177<GClass26>(bot)` (`GClass296.cs:8`), corpo até `:173`.

`GClass296` (DebugGrenadeNode), herda de `GClass177<GClass26>`; decisão `debugGrenade` (`BotActionNodesClass.cs:173`), criado sob demanda (`CreateNode`). Nó de depuração (debugGrenade): sem granada para o movimento; com granada prepara o arremesso (`method_1`) e arremessa (`Grenades.DoThrow()`) quando `ReadyToThrow` (`GClass296.cs:59-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Bool_2 && Float_2 < Time.time)` (`GClass296.cs:92`), `Float_2 = Time.time + 5f;` (`GClass296.cs:94`), `if (Float_2 < Time.time)` (`GClass296.cs:130`), `Float_2 = Time.time + 5f;` (`GClass296.cs:132`), `if (!(Float_3 > Time.time))` (`GClass296.cs:145`), `Float_3 = Time.time + 1f;` (`GClass296.cs:147`)
  - Alocações: `public List<AIGreandeAng> List_0 = new List<AIGreandeAng>` (`GClass296.cs:46`)
- **Estado:**
  - `Float_0` (`GClass296.cs:22`): `public const float Float_0 = 1f;`
  - `Func_0` (`GClass296.cs:25`): `public Func<Vector3> Func_0;`
  - `Vector3_0` (`GClass296.cs:28`): `public Vector3 Vector3_0;`
  - `Float_1` (`GClass296.cs:31`): `public float Float_1;`
  - `Float_2` (`GClass296.cs:34`): `public float Float_2;`
  - `Bool_0` (`GClass296.cs:37`): `public bool Bool_0;`
  - `Bool_1` (`GClass296.cs:40`): `public bool Bool_1;`
  - `Bool_2` (`GClass296.cs:43`): `public bool Bool_2;`
  - `List_0` (`GClass296.cs:46`): `public List<AIGreandeAng> List_0 = new List<AIGreandeAng>`
  - `Float_3` (`GClass296.cs:57`): `public float Float_3;`
- **Métodos:**
  - `UpdateNodeByBrain` (`GClass296.cs:59`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_0` (`GClass296.cs:116`): `public void method_0()` — chamadores (il-index): `GClass296::UpdateNodeByBrain` ×2
  - `method_1` (`GClass296.cs:143`): `public void method_1()` — chamadores (il-index): `GClass296::UpdateNodeByBrain`
  - `method_2` (`GClass296.cs:161`): `public void method_2()` — chamadores (il-index): `GClass296::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

### `Class119` (aninhada em `GClass296`) — Fechamento do compilador

`GClass296.cs`, 173 linhas. Declaração: `public class Class119` (`GClass296.cs:11`), corpo até `:19`.

Classe de fechamento gerada pelo compilador: delegado que devolve a posição do objeto de cena capturado (`tr.transform.position`) (`GClass296.cs:11-`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass296::method_2`
- **Estado:**
  - `tr` (`GClass296.cs:13`): `public GameObject tr;`
- **Métodos:**
  - `method_0` (`GClass296.cs:15`): `public Vector3 method_0()` — chamadores (il-index): `GClass296::method_2` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass297` — DebugLayNode

`GClass297.cs`, 54 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass297 : GClass177<GClass26>` (`GClass297.cs:6`), corpo até `:54`.

`GClass297` (DebugLayNode), herda de `GClass177<GClass26>`; decisão `debugLay` (`BotActionNodesClass.cs:175`), criado sob demanda (`CreateNode`). Nó de depuração (debugLay): atualiza o temporizador `Gclass25_0`, para o movimento e, a cada 2–4 s sorteados, alterna entre deitar (`BotLay.TryLay`) e levantar (`GetUp`); com `Bool_0` ligado também atira pelo sub-nó `Gclass178_0` (`GClass297.cs:32-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_0 < Time.time)` (`GClass297.cs:36`), `Float_0 = Time.time + GClass856.Random(2f, 4f);` (`GClass297.cs:38`)
- **Estado:**
  - `Float_0` (`GClass297.cs:9`): `public float Float_0;`
  - `Gclass25_0` (`GClass297.cs:12`): `public GClass25 Gclass25_0;`
  - `Bool_0` (`GClass297.cs:15`): `public bool Bool_0;`
  - `Gclass178_0` (`GClass297.cs:18`): `public GClass178 Gclass178_0;`
- **Métodos:**
  - `GClass297` (`GClass297.cs:20`): `public GClass297(BotOwner bot)`
  - `method_0` (`GClass297.cs:27`): `public void method_0()` — chamadores (il-index): `GClass297::.ctor` (ponteiro)
  - `UpdateNodeByBrain` (`GClass297.cs:32`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass298` — DebugMedsNode

`GClass298.cs`, 53 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass298 : GClass177<GClass26>` (`GClass298.cs:6`), corpo até `:53`.

`GClass298` (DebugMedsNode), herda de `GClass177<GClass26>`; decisão `debugMeds` (`BotActionNodesClass.cs:203`), criado sob demanda (`CreateNode`). Nó de depuração (debugMeds): se há inimigo a mais de 10 m, a cada 5 s manda ir à própria posição (`GoToPoint(Position)`), senão para o movimento; agacha e, a cada 10 s, sorteia uma parte do corpo para curar (`FirstAid.SetRandomPartToHeal`) e aplica o remédio (`TryApplyToCurrentPart`). O `Awake` (`:19`) só chama a base; `Float_0` é só o temporizador de 10 s do `UpdateNodeByBrain` (`GClass298.cs:24-53`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_1 < Time.time)` (`GClass298.cs:30`), `Float_1 = Time.time + 5f;` (`GClass298.cs:32`), `if (Float_0 < Time.time)` (`GClass298.cs:46`), `Float_0 = Time.time + 10f;` (`GClass298.cs:48`)
- **Estado:**
  - `Float_0` (`GClass298.cs:9`): `public float Float_0;`
  - `Float_1` (`GClass298.cs:12`): `public float Float_1;`
- **Métodos:**
  - `GClass298` (`GClass298.cs:14`): `public GClass298(BotOwner bot)`
  - `Awake` (`GClass298.cs:19`): `public override void Awake()` — chamadores (il-index): **nenhum**
  - `UpdateNodeByBrain` (`GClass298.cs:24`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass299` — DebugMeleeAttackNode

`GClass299.cs`, 128 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass299 : GClass177<GClass26>` (`GClass299.cs:7`), corpo até `:128`.

`GClass299` (DebugMeleeAttackNode), herda de `GClass177<GClass26>`; decisão `debugMelee` (`BotActionNodesClass.cs:177`), criado sob demanda (`CreateNode`). Nó de depuração (debugMelee): enche a stamina, liga o combo de depuração do corpo a corpo (`Melee.SetDebugCombo(true)`), troca para a arma branca se possível e chama `method_0` (`GClass299.cs:63-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_0 > Time.time)` (`GClass299.cs:78`), `CS$<>8__locals19.gclass299_0.Float_0 = Time.time + 2f;` (`GClass299.cs:109`)
  - Inscrições em evento: `knifeController.OnAttackEnd = (Action)Delegate.Combine(knifeController.OnAttackEnd, (Action)delegate` (`GClass299.cs:89`), `knifeController3.OnAttackEnd = (Action)Delegate.Remove(knifeController3.OnAttackEnd, new Action(CS$<>8__locals19.method_1));` (`GClass299.cs:93`), `knifeController4.ComboPlanning = (Action)Delegate.Remove(knifeController4.ComboPlanning, (Action)delegate` (`GClass299.cs:95`), `knifeController5.ComboPlanning = (Action)Delegate.Remove(knifeController5.ComboPlanning, new Action(CS$<>8__locals19.method_0));` (`GClass299.cs:99`), `knifeController2.ComboPlanning = (Action)Delegate.Combine(knifeController2.ComboPlanning, (Action)delegate` (`GClass299.cs:112`), `knifeController3.ComboPlanning = (Action)Delegate.Remove(knifeController3.ComboPlanning, new Action(CS$<>8__locals19.method_0));` (`GClass299.cs:116`)
- **Estado:**
  - `Float_0` (`GClass299.cs:56`): `public float Float_0;`
- **Métodos:**
  - `GClass299` (`GClass299.cs:58`): `public GClass299(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass299.cs:63`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_0` (`GClass299.cs:74`): `public void method_0()` — chamadores (il-index): `GClass299::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

### `Class120` (aninhada em `GClass299`) — Fechamento do compilador

`GClass299.cs`, 128 linhas. Declaração: `public class Class120` (`GClass299.cs:10`), corpo até `:53`.

Classe de fechamento gerada pelo compilador: callback que remove, do controlador de faca (`Melee.KnifeController.ComboPlanning`), o próprio delegado do combo de depuração (`GClass299.cs:10-`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass299::method_0`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `gclass299_0.Float_0 = Time.time + 2f;` (`GClass299.cs:51`)
  - Inscrições em evento: `knifeController.ComboPlanning = (Action)Delegate.Remove(knifeController.ComboPlanning, new Action(method_0));` (`GClass299.cs:20`), `knifeController.OnAttackEnd = (Action)Delegate.Remove(knifeController.OnAttackEnd, new Action(method_1));` (`GClass299.cs:35`), `knifeController2.ComboPlanning = (Action)Delegate.Remove(knifeController2.ComboPlanning, (Action)delegate` (`GClass299.cs:37`), `knifeController3.ComboPlanning = (Action)Delegate.Remove(knifeController3.ComboPlanning, new Action(method_0));` (`GClass299.cs:41`)
- **Estado:**
  - `weapons` (`GClass299.cs:12`): `public BotWeaponManager weapons;`
  - `gclass299_0` (`GClass299.cs:14`): `public GClass299 gclass299_0;`
- **Métodos:**
  - `method_0` (`GClass299.cs:16`): `public void method_0()` — chamadores (il-index): `GClass299/Class120::method_0` (ponteiro), `GClass299/Class120::method_1` (ponteiro), `GClass299::method_0` (ponteiro)
  - `method_1` (`GClass299.cs:31`): `public void method_1()` — chamadores (il-index): `GClass299/Class120::method_1` (ponteiro), `GClass299::method_0` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass300` — DebugRotateHeadNode

`GClass300.cs`, 22 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass300(BotOwner bot) : GClass177<GClass26>(bot)` (`GClass300.cs:5`), corpo até `:22`.

`GClass300` (DebugRotateHeadNode), herda de `GClass177<GClass26>`; decisão `debugRotateHead` (`BotActionNodesClass.cs:183`), criado sob demanda (`CreateNode`). Nó de depuração (debugRotateHead): só para o movimento (`StopMove`); a rotação da cabeça é da classe-mãe (`GClass300.cs:18-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Estado:**
  - `OffHead` (`GClass300.cs:7`): `public bool OffHead;`
  - `Bool_0` (`GClass300.cs:10`): `public bool Bool_0;`
  - `Float_0` (`GClass300.cs:13`): `public float Float_0 = -15f;`
  - `Float_1` (`GClass300.cs:16`): `public float Float_1;`
- **Métodos:**
  - `UpdateNodeByBrain` (`GClass300.cs:18`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass301` — DebugRotateNode

`GClass301.cs`, 36 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass301(BotOwner bot) : GClass177<GClass26>(bot)` (`GClass301.cs:6`), corpo até `:36`.

`GClass301` (DebugRotateNode), herda de `GClass177<GClass26>`; decisão `debugRotate` (`BotActionNodesClass.cs:185`), criado sob demanda (`CreateNode`). Nó de depuração (debugRotate): a cada 5 s alterna uma direção (direita/esquerda, com ±20° de ruído), desenha uma seta (`DebugArrow`) e olha para essa direção (`Steering.LookToDirection`) (`GClass301.cs:17-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`, `GClass302::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_0 < Time.time)` (`GClass301.cs:19`), `Float_0 = Time.time + 5f;` (`GClass301.cs:21`)
- **Estado:**
  - `Bool_0` (`GClass301.cs:9`): `public bool Bool_0;`
  - `Vector3_0` (`GClass301.cs:12`): `public Vector3 Vector3_0 = Vector3.right;`
  - `Float_0` (`GClass301.cs:15`): `public float Float_0;`
- **Métodos:**
  - `UpdateNodeByBrain` (`GClass301.cs:17`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): `GClass302::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass302` — DebugRotateLayNode

`GClass302.cs`, 16 linhas, herda de `GClass301`. Declaração: `public class GClass302 : GClass301` (`GClass302.cs:4`), corpo até `:16`.

`GClass302` (DebugRotateLayNode), herda de `GClass301`; decisão `debugRotateLay` (`BotActionNodesClass.cs:187`), criado sob demanda (`CreateNode`). Nó de depuração (debugRotateLay): herda de `GClass301`; tenta deitar (`BotLay.TryLay()`) e chama a base (`GClass302.cs:11-15`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass302` (`GClass302.cs:6`): `public GClass302(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass302.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass304` — DebugShootNode

`GClass304.cs`, 105 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass304 : GClass177<GClass26>` (`GClass304.cs:7`), corpo até `:105`.

`GClass304` (DebugShootNode), herda de `GClass177<GClass26>`; decisão `debugShoot` (`BotActionNodesClass.cs:191`), criado sob demanda (`CreateNode`). Nó de depuração (debugShoot): sem `Bool_0` roda `method_0` e sai; depois abre portas, agacha, velocidade 1 e, a cada 1 s, manda ir a `Vector3_1`; também mexe no lança-granadas sob o cano (`GClass304.cs:33-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Float_1 -= Time.deltaTime;` (`GClass304.cs:43`)
- **Estado:**
  - `Float_0` (`GClass304.cs:10`): `public const float Float_0 = 1f;`
  - `Vector3_0` (`GClass304.cs:13`): `public Vector3 Vector3_0;`
  - `Vector3_1` (`GClass304.cs:16`): `public Vector3 Vector3_1;`
  - `Bool_0` (`GClass304.cs:19`): `public bool Bool_0;`
  - `Float_1` (`GClass304.cs:22`): `public float Float_1;`
  - `Gclass179_0` (`GClass304.cs:25`): `public GClass179 Gclass179_0;`
- **Métodos:**
  - `GClass304` (`GClass304.cs:27`): `public GClass304(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass304.cs:33`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_0` (`GClass304.cs:77`): `public void method_0()` — chamadores (il-index): `GClass304::UpdateNodeByBrain`
  - `method_1` (`GClass304.cs:99`): `public void method_1()` — chamadores (il-index): `GClass304::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass305` — DebugStationaryNode

`GClass305.cs`, 160 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass305 : GClass177<GClass26>` (`GClass305.cs:6`), corpo até `:160`.

`GClass305` (DebugStationaryNode), herda de `GClass177<GClass26>`; decisão `debugStationary` (`BotActionNodesClass.cs:193`), criado sob demanda (`CreateNode`). Nó de depuração (debugStationary): guarda a posição inicial; sem ligação à arma estacionária chama `method_0`; com a arma tomada, atira pelo sub-nó `Gclass178_0`; senão vai até ela (`GoToStationary`, virtual) (`GClass305.cs:39-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`, `GClass306::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_1 < Time.time)` (`GClass305.cs:74`), `Float_1 = Time.time + (Bool_1 ? 20f : 30f);` (`GClass305.cs:78`), `Float_2 = Time.time + 1f;` (`GClass305.cs:114`), `if (BotOwner_0.WeaponManager.Stationary.CurLink.Weapon.IsAvailable(BotOwner_0.Profile.Id) && !locked && Float_0 < Time.time)` (`GClass305.cs:130`), `Float_0 = Time.time + 1f;` (`GClass305.cs:132`)
- **Estado:**
  - `Float_0` (`GClass305.cs:9`): `public float Float_0;`
  - `Bool_0` (`GClass305.cs:12`): `public bool Bool_0;`
  - `Nullable_0` (`GClass305.cs:15`): `public Vector3? Nullable_0;`
  - `Bool_1` (`GClass305.cs:18`): `public bool Bool_1;`
  - `Float_1` (`GClass305.cs:21`): `public float Float_1;`
  - `Float_2` (`GClass305.cs:24`): `public float Float_2;`
  - `Gclass178_0` (`GClass305.cs:27`): `public GClass178 Gclass178_0;`
- **Métodos:**
  - `GClass305` (`GClass305.cs:29`): `public GClass305(BotOwner bot)`
  - `Awake` (`GClass305.cs:35`): `public override void Awake()` — chamadores (il-index): **nenhum**
  - `UpdateNodeByBrain` (`GClass305.cs:39`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
  - `method_0` (`GClass305.cs:63`): `public void method_0()` — chamadores (il-index): `GClass305::UpdateNodeByBrain`
  - `method_1` (`GClass305.cs:72`): `public void method_1()` — chamadores (il-index): **nenhum**
  - `method_2` (`GClass305.cs:82`): `public void method_2()` — chamadores (il-index): **nenhum**
  - `method_3` (`GClass305.cs:108`): `public void method_3()` — chamadores (il-index): **nenhum**
  - `method_4` (`GClass305.cs:117`): `public void method_4()` — chamadores (il-index): **nenhum**
  - `GoToStationary` (`GClass305.cs:137`): `public virtual void GoToStationary()` — chamadores (il-index): `GClass305::UpdateNodeByBrain`
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass306` — DebugStationaryInstantNode

`GClass306.cs`, 26 linhas, herda de `GClass305`. Declaração: `public class GClass306 : GClass305` (`GClass306.cs:4`), corpo até `:26`.

`GClass306` (DebugStationaryInstantNode), herda de `GClass305`; decisão `debugStationaryInstantTake` (`BotActionNodesClass.cs:197`), criado sob demanda (`CreateNode`). Nó de depuração (debugStationaryInstantTake): herda de `GClass305` e sobrescreve só `GoToStationary` (`GClass306.cs:11`) (`GClass306.cs:6-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Métodos:**
  - `GClass306` (`GClass306.cs:6`): `public GClass306(BotOwner bot)`
  - `GoToStationary` (`GClass306.cs:11`): `public override void GoToStationary()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass307` — DebugWeaponChangeNode

`GClass307.cs`, 25 linhas, herda de `GClass177<GClass26>`. Declaração: `public class GClass307 : GClass177<GClass26>` (`GClass307.cs:6`), corpo até `:25`.

`GClass307` (DebugWeaponChangeNode), herda de `GClass177<GClass26>`; decisão `debugWeaponChange` (`BotActionNodesClass.cs:195`), criado sob demanda (`CreateNode`). Nó de depuração (debugWeaponChange): para o movimento e, a cada 8 s, troca de arma (`Selector.TryChangeWeapon()`) (`GClass307.cs:16-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_0 < Time.time)` (`GClass307.cs:19`), `Float_0 = Time.time + 8f;` (`GClass307.cs:21`)
- **Estado:**
  - `Float_0` (`GClass307.cs:9`): `public float Float_0;`
- **Métodos:**
  - `GClass307` (`GClass307.cs:11`): `public GClass307(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass307.cs:16`): `public override void UpdateNodeByBrain(GClass26 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

## `GClass308` — CommonAssets.Scripts.AI.CustomBehaviourNodes.Debug.DebugUnderbarrelLauncherNode

`GClass308.cs`, 79 linhas, herda de `GClass177<GClass27>`. Declaração: `public class GClass308 : GClass177<GClass27>` (`GClass308.cs:8`), corpo até `:79`.

`GClass308` (CommonAssets.Scripts.AI.CustomBehaviourNodes.Debug.DebugUnderbarrelLauncherNode), herda de `GClass177<GClass27>`; decisão `debugToggleLauncher` (`BotActionNodesClass.cs:207`), criado sob demanda (`CreateNode`). Nó de depuração (debugToggleLauncher): com dois marcadores na cena, avisa `Memory.ComeToPoint()`, agacha, para o movimento, teleporta o jogador ao primeiro marcador se estiver a mais de 1 m (`Teleport`) e mexe no lança-granadas sob o cano (`GClass308.cs:55-`).

- **Criação:** construtor chamado por (il-index): `BotActionNodesClass::CreateNode`
- **Estado:**
  - `Float_0` (`GClass308.cs:32`): `public float Float_0;`
  - `DebugMarker_0` (`GClass308.cs:35`): `public DebugMarker[] DebugMarker_0;`
  - `Transform_0` (`GClass308.cs:38`): `public Transform Transform_0;`
  - `Transform_1` (`GClass308.cs:41`): `public Transform Transform_1;`
  - `Gclass179_0` (`GClass308.cs:44`): `public GClass179 Gclass179_0;`
- **Métodos:**
  - `GClass308` (`GClass308.cs:46`): `public GClass308(BotOwner bot)`
  - `UpdateNodeByBrain` (`GClass308.cs:55`): `public override void UpdateNodeByBrain(GClass27 data)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó

### `Class1007` (aninhada em `GClass308`) — Fechamento do compilador

`GClass308.cs`, 79 linhas. Declaração: `public class Class1007` (`GClass308.cs:12`), corpo até `:29`.

Classe de fechamento gerada pelo compilador: dois filtros estáticos em cache sobre marcadores de depuração: `method_0` aceita o marcador `BotShootPosition` (`GClass308.cs:12-`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass308/Class1007::.cctor`
- **Estado:**
  - `class1007_0` (`GClass308.cs:14`): `public static readonly Class1007 class1007_0 = new Class1007();`
  - `func_0` (`GClass308.cs:16`): `public static Func<DebugMarker, bool> func_0;`
  - `func_1` (`GClass308.cs:18`): `public static Func<DebugMarker, bool> func_1;`
- **Métodos:**
  - `method_0` (`GClass308.cs:20`): `public bool method_0(DebugMarker marker)` — chamadores (il-index): `GClass308::.ctor` (ponteiro)
  - `method_1` (`GClass308.cs:25`): `public bool method_1(DebugMarker marker)` — chamadores (il-index): `GClass308::.ctor` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass29` — CoreActionResultParamsFlankMove

`GClass29.cs`, 12 linhas, herda de `GClass26`. Declaração: `public class GClass29 : GClass26` (`GClass29.cs:4`), corpo até `:12`.

`GClass29` (CoreActionResultParamsFlankMove), herda de `GClass26`; não é um nó: é um parâmetro de decisão. Parâmetro de decisão de flanco: guarda `FlankPoint` (`GClass29.cs:8`); herda de `GClass26`. Usado por `GClass208`/`209`/`210`.

- **Criação:** construtor chamado por (il-index): `GClass39::GetDecision`
- **Estado:**
  - `FlankPoint` (`GClass29.cs:6`): `public Vector3 FlankPoint;`
- **Métodos:**
  - `GClass29` (`GClass29.cs:8`): `public GClass29(Vector3 flankPoint)`
- **Para o Cortex:** ficar no vanilla (dado de decisão)

## `GClass30` — CoreActionResultGoToPoint

`GClass30.cs`, 14 linhas, herda de `GClass26`. Declaração: `public class GClass30 : GClass26` (`GClass30.cs:4`), corpo até `:14`.

`GClass30` (CoreActionResultGoToPoint), herda de `GClass26`; não é um nó: é um parâmetro de decisão. Parâmetro de decisão de ponto: guarda `Point` e o flag `Used` (`GClass30.cs:10`); herda de `GClass26`. Usado por `GClass219` (goToPoint).

- **Criação:** construtor chamado por (il-index): `GClass121::GetDecision`, `GClass142::method_18`, `GClass146::GetDecision`, `GClass161::method_31`, `GClass162::method_30`, `GClass62::method_19`, `GClass76::method_13`, `GClass80::GetDecision` e mais 3
- **Estado:**
  - `Point` (`GClass30.cs:6`): `public Vector3 Point;`
  - `Used` (`GClass30.cs:8`): `public bool Used;`
- **Métodos:**
  - `GClass30` (`GClass30.cs:10`): `public GClass30(Vector3 p)`
- **Para o Cortex:** ficar no vanilla (dado de decisão)

## `GClass31` — MoveToCoverActionResultData

`GClass31.cs`, 10 linhas, herda de `GClass26`. Declaração: `public class GClass31 : GClass26` (`GClass31.cs:2`), corpo até `:10`.

`GClass31` (MoveToCoverActionResultData), herda de `GClass26`; não é um nó: é um parâmetro de decisão. Parâmetro de decisão de cobertura: guarda `Point` (um `CustomNavigationPoint`, `GClass31.cs:6`); herda de `GClass26`. Criado pelas camadas (`GClass159.cs:179`, `GClass41.cs:72`) e lido por `GClass212` e `GClass228`.

- **Criação:** construtor chamado por (il-index): `GClass159::GetDecision`, `GClass41::GetDecision`
- **Estado:**
  - `Point` (`GClass31.cs:4`): `public CustomNavigationPoint Point;`
- **Métodos:**
  - `GClass31` (`GClass31.cs:6`): `public GClass31(CustomNavigationPoint p)`
- **Para o Cortex:** ficar no vanilla (dado de decisão)

## 4. Respostas às perguntas do briefing

Sem briefing do Gemini. **(1) Quais decisões existem e quem as executa?** A tabela acima. **(2) Algum nó é caro?** Não por conta própria (achados 1 e 2). **(3) Há defeito de execução?** `runToCover` com ponto (achado 3) e o `Dispose` com `new` (achado 4).

## 5. Divergências com os docs do repositório

nenhuma

## 6. Achados candidatos e hipóteses

1. ✅ Reescrita: o texto anterior atribuía `Awake` e `BotOwner_0` à `BotNodeAbstractClass`, dizia que `GClass298` inicializa `Float_0` em `Awake`, e nomeava errado a decisão de 22 nós (por exemplo `searchInvisibleEnemy` no lugar de `search`, `peace` no lugar de `peaceful`, `dropItem` no lugar de `botDropItem`). 2. ⚠️ HIPÓTESE: os corpos de `GClass205`, `GClass276`, `GClass277`, `GClass281` e `GClass253` foram lidos só no início; a árvore completa não foi conferida. 3. ❓ Efeito em jogo do achado 3 (`runToCover` só correndo ao abrir porta) não testado.
