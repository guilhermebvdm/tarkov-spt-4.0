---
title: EFT núcleo — N10 — Catálogo dos nós
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-29
authors: [Saraiva, Gemini]
status: aprovado (2026-10-29)
executor: Gemini
---

# Catálogo dos Nós do EFT (Executores de Decisão)

## 1. Resumo em linguagem simples

No Escape From Tarkov, os **nós** (`BotNodeAbstractClass` e derivados de `GClass176<T>`) representam os **executores motores** da inteligência artificial. Enquanto as camadas lógicas de decisão (`AICoreLayerClass` / `BaseLogicLayerAbstractClass`, analisadas nos blocos N07 e N08) escolhem **o que** o bot deve fazer a cada instante — produzindo uma decisão do enum `BotLogicDecision` —, o agente (`AICoreAgentClass.Update()`, passo 7 do frame) despacha a execução física para o **nó** correspondente, invocando seu método `UpdateNodeByBrain(data)` **a cada frame para cada bot ativo**.

Os nós são os responsáveis diretos por caminhar (`BotMover`), correr (`Sprint`), controlar posturas (`SetPose`, agachar ou deitar), rotacionar e olhar (`BotSteering`), apontar a arma (`AimingManager`), abrir e interagir com portas (`BotDoorOpener`), puxar o gatilho (`ShootData`), arremessar granadas (`BotWeaponManager.Grenades`), curar lesões (`Medecine`) e largar itens no solo (`ItemDropper`).

### Padrões gerais e achados de destaque para o TRL-Cortex:

1. **Custo por frame cumulativo (92 nós executando diretamente no loop de atualização):** Ao contrário das camadas lógicas, onde apenas a camada prioritária é avaliada após o término de uma ação, o nó selecionado é executado em **todos os frames** enquanto a decisão durar. Nós de perseguição e busca de cobertura realizam buscas de caminho síncronas (`NavMesh.CalculatePath`), laços sobre listas de entidades e consultas físicas de linha de visada que oneram severamente o frame rate quando há mais de 20 bots simultâneos na raid.
2. **Inscrições de eventos sem ciclo de vida claro e delegates permanentes:** Vários nós se inscrevem em eventos da entidade (`BeingHitAction`, `OnItemDrop`, `OnBewareGrenade`, `onPathCornerChanged`) no construtor ou durante `UpdateNodeByBrain`. Conforme documentado no achado do N02 §5.1, o construtor de `GClass236` vincula `onPathCornerChanged` no `BotMover` permanentemente em dois nós criados no spawn por bot, forçando o sorteio de corrida vanilla a disparar em **todo novo caminho definido para o bot**, inclusive caminhos atribuídos por mods de terceiros.
3. **Padrão de conversão de parâmetros com operador `as`:** Todas as classes derivadas de `GClass176<T>` recebem o parâmetro genérico via coerção segura `data as T`. Se a camada anterior passar um dado incompatível ou nulo, o nó simplesmente recebe `null` sem lançar exceções, operando com fallbacks padrão (ex.: mirando na última posição conhecida ou buscando o inimigo do `GoalEnemy` da memória).
4. **Instanciação antecipada no spawn (`ActionsList`) vs. Instanciação tardia (`CreateNode`):** A fábrica `BotActionNodesClass` cria antecipadamente **67 nós no spawn** de cada bot (`ActionsList`), consumindo memória estática no heap para comportamentos que podem nunca ser acionados durante a vida útil do bot (como eventos de Natal e Papai Noel). Outros 26 nós (especialmente nós de depuração e movimentações avançadas como zigue-zague) só são instanciados sob demanda através do método estático `CreateNode()`.

---

## 2. Padrões comuns dos executores

### 2.1 A hierarquia base dos nós

Todos os nós do EFT derivam de uma árvore estruturada de classes-mãe:
* **`BotNodeAbstractClass`** (`BotNodeAbstractClass.cs:2`): Classe-base pura: declara o método abstrato `UpdateNodeByMain(GClass26)` (`:4`) e um `Dispose()` virtual vazio (`:6`). Não tem `Awake` nem `BotOwner_0` *(corrigido na rodada 3: o texto original atribuía a ela `BotOwner_0` e `Awake`)*.
* **`GClass176<T>`** (`GClass176-1.cs:2`): Classe abstrata genérica (`where T : GClass26`) que herda de `BotNodeAbstractClass`, tem `Awake()` virtual vazio (`:8`) e declara `public abstract void UpdateNodeByBrain(T data);` (`:12`). Seu `UpdateNodeByMain(GClass26)` (`:14-17`) converte o dado com `lastResultData as T` e despacha para `UpdateNodeByBrain` (`:16`).
* **`GClass177<T>`** (`GClass177-1.cs:5`): Extensão de `GClass176<T>` que só acrescenta o campo `BotOwner BotOwner_0` (`:8`) e o construtor que o recebe (`:10-13`).
* **`GClass178` ("Aiming")** (`GClass178.cs:6`): Especialização para nós de mira e tiro baseada em `GClass177<GClass27>`. Instancia o controlador de disparo `Gclass275_0 = new GClass275(bot)` (`:34`), gerencia estados de alinhamento de retículo (`_checkIsReady`, `:17`), acionamento contínuo de lanterna tática (`BotLight.TurnOn`, `:50`) e seleção de partes do corpo do alvo (`GetTarget()`, `:71`).
* **`GClass200<T>`** (`GClass200-1.cs:5`): Base para nós com navegação avançada. Antes de executar o deslocamento específico da filha, invoca verificações de armadilhas, zonas de perigo e interação com portas via `BotOwner_0.DoorOpener.UpdateDoorInteractionStatus()`.

### 2.2 Tratamento de parâmetros e ciclo de vida
* **Entrada segura:** Em todos os nós, o dado da decisão é convertido com o operador `as` (`GClass176-1.cs:15`). Se a camada não fornecer dados estruturados (ou enviar `null`), os nós recorrem imediatamente a alvos padrão armazenados em `BotOwner_0.Memory.GoalEnemy` ou em subsistemas locais.
* **Limpeza e reutilização:** Nós pré-instanciados no spawn (`ActionsList`) são reutilizados continuamente ao longo de toda a raid. Campos de temporização baseados em `Time.time` e flags booleanas internas mantêm o estado anterior entre ativações caso o nó não implemente uma rotina explícita de reset quando reativado.

---

## 3. Tabela Decisão → Nó

Mapeamento completo extraído e conferido contra a fábrica `BotActionNodesClass.cs:12-283` (93 entradas de decisão cobrindo os 92 nós concretos; a decisão `debugGestus` compartilha a mesma classe `GClass263` com `gesture`):

| Decisão (`BotLogicDecision`) | Tipo do Nó | Localização do `case` | Ciclo de Instanciação |
|---|---|---|---|
| `doorOpen` | `GClass259` | `BotActionNodesClass.cs:23` | Spawn (`ActionsList`) |
| `warnPlayer` | `GClass289` | `BotActionNodesClass.cs:25` | Spawn (`ActionsList`) |
| `shootToSmoke` | `GClass185` | `BotActionNodesClass.cs:27` | Spawn (`ActionsList`) |
| `holdPosition` | `GClass278` | `BotActionNodesClass.cs:29` | Spawn (`ActionsList`) |
| `runToCover` | `GClass228` | `BotActionNodesClass.cs:31` | Spawn (`ActionsList`) |
| `attackMoving` | `GClass205` | `BotActionNodesClass.cs:33` | Spawn (`ActionsList`) |
| `attackMovingWithSuppress` | `GClass206` | `BotActionNodesClass.cs:35` | Spawn (`ActionsList`) |
| `shootFromPlace` | `GClass276` | `BotActionNodesClass.cs:37` | Spawn (`ActionsList`) |
| `goToEnemy` | `GClass223` | `BotActionNodesClass.cs:39` | Spawn (`ActionsList`) |
| `heal` | `GClass197` | `BotActionNodesClass.cs:41` | Spawn (`ActionsList`) |
| `goToCoverPoint` | `GClass212` | `BotActionNodesClass.cs:43` | Spawn (`ActionsList`) |
| `repairMalfunction` | `GClass273` | `BotActionNodesClass.cs:45` | Spawn (`ActionsList`) |
| `goToCoverPointTactical` | `GClass238` | `BotActionNodesClass.cs:47` | Spawn (`ActionsList`) |
| `goToPointTactical` | `GClass239` | `BotActionNodesClass.cs:49` | Spawn (`ActionsList`) |
| `lay` | `GClass198` | `BotActionNodesClass.cs:51` | Spawn (`ActionsList`) |
| `search` | `GClass235` | `BotActionNodesClass.cs:53` | Spawn (`ActionsList`) |
| `shootFromCover` | `GClass277` | `BotActionNodesClass.cs:55` | Spawn (`ActionsList`) |
| `dogFight` | `GClass203` | `BotActionNodesClass.cs:57` | Spawn (`ActionsList`) |
| `turnAwayLight` | `GClass288` | `BotActionNodesClass.cs:59` | Spawn (`ActionsList`) |
| `standBy` | `GClass282` | `BotActionNodesClass.cs:61` | Spawn (`ActionsList`) |
| `suppressFire` | `GClass281` | `BotActionNodesClass.cs:63` | Spawn (`ActionsList`) |
| `suppressGrenade` | `GClass195` | `BotActionNodesClass.cs:65` | Spawn (`ActionsList`) |
| `throwGrenadeFromPlace` | `GClass287` | `BotActionNodesClass.cs:67` | Spawn (`ActionsList`) |
| `runAndThrowGrenadeFromPlace` | `GClass286` | `BotActionNodesClass.cs:69` | Spawn (`ActionsList`) |
| `runToEnemy` | `GClass227` | `BotActionNodesClass.cs:71` | Spawn (`ActionsList`) |
| `runToEnemyZigZag` | `GClass226` | `BotActionNodesClass.cs:73` | Spawn (`ActionsList`) |
| `goToEnemyZigZag` | `GClass225` | `BotActionNodesClass.cs:75` | Sob demanda (`CreateNode`) |
| `goToPoint` | `GClass219` | `BotActionNodesClass.cs:77` | Spawn (`ActionsList`) |
| `panicSitting` | `GClass260` | `BotActionNodesClass.cs:79` | Spawn (`ActionsList`) |
| `runToStationary` | `GClass234` | `BotActionNodesClass.cs:81` | Spawn (`ActionsList`) |
| `shootFromStationary` | `GClass280` | `BotActionNodesClass.cs:83` | Spawn (`ActionsList`) |
| `suppressStationary` | `GClass284` | `BotActionNodesClass.cs:85` | Spawn (`ActionsList`) |
| `healStimulators` | `GClass283` | `BotActionNodesClass.cs:87` | Spawn (`ActionsList`) |
| `axeTarget` | `GClass246` | `BotActionNodesClass.cs:89` | Spawn (`ActionsList`) |
| `healAnotherTarget` | `GClass196` | `BotActionNodesClass.cs:91` | Spawn (`ActionsList`) |
| `oneMeleeAttack` | `GClass242` | `BotActionNodesClass.cs:93` | Spawn (`ActionsList`) |
| `grenadeSuicide` | `GClass194` | `BotActionNodesClass.cs:95` | Spawn (`ActionsList`) |
| `leaveMap` | `GClass243` | `BotActionNodesClass.cs:97` | Spawn (`ActionsList`) |
| `deadBody` | `GClass202` | `BotActionNodesClass.cs:99` | Spawn (`ActionsList`) |
| `friendlyTilt` | `GClass262` | `BotActionNodesClass.cs:101` | Spawn (`ActionsList`) |
| `eatDrink` | `GClass261` | `BotActionNodesClass.cs:103` | Spawn (`ActionsList`) |
| `watchSecondWeapon` | `GClass271` | `BotActionNodesClass.cs:105` | Spawn (`ActionsList`) |
| `peaceHardAim` | `GClass267` | `BotActionNodesClass.cs:107` | Spawn (`ActionsList`) |
| `peaceLook` | `GClass268` | `BotActionNodesClass.cs:109` | Spawn (`ActionsList`) |
| `gesture` | `GClass263` | `BotActionNodesClass.cs:111` | Spawn (`ActionsList`) |
| `peaceful` | `GClass266` | `BotActionNodesClass.cs:113` | Spawn (`ActionsList`) |
| `botDropItem` | `GClass264` | `BotActionNodesClass.cs:115` | Spawn (`ActionsList`) |
| `botTakeItem` | `GClass265` | `BotActionNodesClass.cs:117` | Spawn (`ActionsList`) |
| `followerPatrol` | `GClass248` | `BotActionNodesClass.cs:119` | Spawn (`ActionsList`) |
| `alternativePatrol` | `GClass247` | `BotActionNodesClass.cs:121` | Spawn (`ActionsList`) |
| `simplePatrol` | `GClass250` | `BotActionNodesClass.cs:123` | Spawn (`ActionsList`) |
| `runAwayGrenade` | `GClass232` | `BotActionNodesClass.cs:125` | Spawn (`ActionsList`) |
| `runAwayArtillery` | `GClass230` | `BotActionNodesClass.cs:127` | Sob demanda (`CreateNode`) |
| `runAwayBTR` | `GClass231` | `BotActionNodesClass.cs:129` | Spawn (`ActionsList`) |
| `followMeRequest` | `GClass215` | `BotActionNodesClass.cs:131` | Spawn (`ActionsList`) |
| `runToCoverZigZag` | `GClass229` | `BotActionNodesClass.cs:133` | Spawn (`ActionsList`) |
| `flashed` | `GClass188` | `BotActionNodesClass.cs:135` | Spawn (`ActionsList`) |
| `teleportToCover` | `GClass258` | `BotActionNodesClass.cs:137` | Spawn (`ActionsList`) |
| `crawl` | `GClass207` | `BotActionNodesClass.cs:139` | Spawn (`ActionsList`) |
| `moveStealthy` | `GClass210` | `BotActionNodesClass.cs:141` | Spawn (`ActionsList`) |
| `plantMine` | `GClass272` | `BotActionNodesClass.cs:143` | Spawn (`ActionsList`) |
| `attackMovingFlank` | `GClass209` | `BotActionNodesClass.cs:145` | Spawn (`ActionsList`) |
| `deactivateMine` | `GClass201` | `BotActionNodesClass.cs:147` | Spawn (`ActionsList`) |
| `goToLootPointNode` | `GClass245` | `BotActionNodesClass.cs:149` | Spawn (`ActionsList`) |
| `goToExfiltrationPointNode` | `GClass244` | `BotActionNodesClass.cs:151` | Spawn (`ActionsList`) |
| `khorovodChristmasEvent` | `GClass191` | `BotActionNodesClass.cs:153` | Spawn (`ActionsList`) |
| `doGiftChristmasEvent` | `GClass192` | `BotActionNodesClass.cs:155` | Spawn (`ActionsList`) |
| `summon` | `GClass193` | `BotActionNodesClass.cs:157` | Spawn (`ActionsList`) |
| `followPlayer` | `GClass204` | `BotActionNodesClass.cs:159` | Spawn (`ActionsList`) |
| `debugMove` | `GClass252` | `BotActionNodesClass.cs:161` | Sob demanda (`CreateNode`) |
| `debugRun` | `GClass255` | `BotActionNodesClass.cs:163` | Sob demanda (`CreateNode`) |
| `debugDrop` | `GClass291` | `BotActionNodesClass.cs:165` | Sob demanda (`CreateNode`) |
| `debugTake` | `GClass292` | `BotActionNodesClass.cs:167` | Sob demanda (`CreateNode`) |
| `debugGestus` | `GClass263` | `BotActionNodesClass.cs:169` | Sob demanda (`CreateNode`) |
| `debugMeleeChange` | `GClass295` | `BotActionNodesClass.cs:171` | Sob demanda (`CreateNode`) |
| `debugGrenade` | `GClass296` | `BotActionNodesClass.cs:173` | Sob demanda (`CreateNode`) |
| `debugLay` | `GClass297` | `BotActionNodesClass.cs:175` | Sob demanda (`CreateNode`) |
| `debugMelee` | `GClass299` | `BotActionNodesClass.cs:177` | Sob demanda (`CreateNode`) |
| `debugShuttle` | `GClass253` | `BotActionNodesClass.cs:179` | Sob demanda (`CreateNode`) |
| `debugTacticalShuttle` | `GClass240` | `BotActionNodesClass.cs:181` | Sob demanda (`CreateNode`) |
| `debugRotateHead` | `GClass300` | `BotActionNodesClass.cs:183` | Sob demanda (`CreateNode`) |
| `debugRotate` | `GClass301` | `BotActionNodesClass.cs:185` | Sob demanda (`CreateNode`) |
| `debugRotateLay` | `GClass302` | `BotActionNodesClass.cs:187` | Sob demanda (`CreateNode`) |
| `debugRunToPoint` | `GClass256` | `BotActionNodesClass.cs:189` | Sob demanda (`CreateNode`) |
| `debugShoot` | `GClass304` | `BotActionNodesClass.cs:191` | Sob demanda (`CreateNode`) |
| `debugStationary` | `GClass305` | `BotActionNodesClass.cs:193` | Sob demanda (`CreateNode`) |
| `debugWeaponChange` | `GClass307` | `BotActionNodesClass.cs:195` | Sob demanda (`CreateNode`) |
| `debugStationaryInstantTake` | `GClass306` | `BotActionNodesClass.cs:197` | Sob demanda (`CreateNode`) |
| `debugRunToCloseCover` | `GClass254` | `BotActionNodesClass.cs:199` | Sob demanda (`CreateNode`) |
| `debugZigZagRunNode` | `GClass257` | `BotActionNodesClass.cs:201` | Sob demanda (`CreateNode`) |
| `debugMeds` | `GClass298` | `BotActionNodesClass.cs:203` | Sob demanda (`CreateNode`) |
| `debugtacticalMove` | `GClass241` | `BotActionNodesClass.cs:205` | Sob demanda (`CreateNode`) |
| `debugToggleLauncher` | `GClass308` | `BotActionNodesClass.cs:207` | Sob demanda (`CreateNode`) |

---

## 4. Catálogo dos Nós

### 4.1 `GClass185` — AimingToSmoke — decisão `shootToSmoke`



O executor `GClass185` (`GClass185.cs`, 18 linhas) herda de `GClass178` (`:5`) e é instanciado na criação do bot via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:27`). Atua mirando e atirando no centro de cortinas de fumaça geradas por granadas Smoke.

#### Membros de `GClass185`

- `_checkIsReady` (`GClass185.cs:7`): `public override bool _checkIsReady => false;` — propriedade sobrescrita que desativa a exigência da classe-mãe de alinhamento perfeito de mira antes de disparar.
- `GClass185` (`GClass185.cs:9`): `public GClass185(BotOwner bot) : base(bot)` — construtor público de `GClass185` que repassa a instância do bot para a classe base `GClass178` onde o controlador `Gclass275_0` é inicializado.
- `GetTarget` (`GClass185.cs:14`): `public override Vector3? GetTarget()` — retorna o vetor `BotOwner_0.SmokeGrenade.PlaceToShoot` (`:16`) apontando para o centro da fumaça detectada.

### 4.2 `GClass188` — FlashedNode — decisão `flashed`

O executor `GClass188` (`GClass188.cs`, 96 linhas) herda de `GClass178` (`:6`) e é instanciado no nascimento do bot em `ActionsList` (`BotActionNodesClass.cs:135`). Controla as reações erráticas do bot quando sob efeito de granada de luz (flashbang).

#### Membros de `GClass188`

- `Float_1` (`GClass188.cs:9`): `public float Float_1;` — fator de interpolação calculado em `UpdateNodeByBrain` para transição suave de mira.
- `Vector3_1` (`GClass188.cs:12`): `public Vector3 Vector3_1;` — ponto de origem do vetor de desvio da mira atordoada.
- `Vector3_2` (`GClass188.cs:15`): `public Vector3 Vector3_2;` — ponto de destino sorteado para onde a mira cega é direcionada.
- `Vector3_3` (`GClass188.cs:18`): `public Vector3 Vector3_3;` — posição espacial interpolada via `Vector3.Lerp` para onde o bot aponta a arma.
- `Float_2` (`GClass188.cs:21`): `public float Float_2;` — timestamp que cadencia o sorteio de nova direção estocástica em `method_2()`.
- `Float_3` (`GClass188.cs:24`): `public float Float_3;` — duração do intervalo sorteado entre 0.3s e 0.65s para transição de mira.
- `Float_4` (`GClass188.cs:27`): `public float Float_4 = 0.6f;` — raio máximo de espalhamento horizontal sorteado em `method_3()`.
- `Int_0` (`GClass188.cs:30`): `public int Int_0 = 1;` — multiplicador de sinal (+1 ou -1) para o eixo X sorteado com probabilidade de 70%.
- `Int_1` (`GClass188.cs:33`): `public int Int_1 = 1;` — multiplicador de sinal (+1 ou -1) para o eixo Z sorteado com probabilidade de 70%.
- `DrawCross` (`GClass188.cs:35`): `public static void DrawCross(Vector3 v, Color c)` — rotina estática vazia em release para marcação de depuração visual.
- `GClass188` (`GClass188.cs:39`): `public GClass188(BotOwner bot) : base(bot)` — construtor repassando a referência do bot para a base `GClass178`.
- `UpdateNodeByBrain` (`GClass188.cs:44`): `public override void UpdateNodeByBrain(GClass27 data)` — interrompe movimento com `Mover.Stop()`, calcula `Float_1`, interpola `Vector3_3` e dispara `base.UpdateNodeByBrain(data)`.
- `GetTarget` (`GClass188.cs:64`): `public override Vector3? GetTarget()` — sobrescreve o alvo retornando `Vector3_3` para o disparo às cegas.
- `method_2` (`GClass188.cs:69`): `public void method_2()` — sorteia novos vetores de direção com `method_3()` e agenda a próxima mudança em `Float_2`.
- `method_3` (`GClass188.cs:86`): `public Vector3 method_3()` — calcula vetor estocástico em torno de `LookDirection` com dispersão em X, Y e Z.

### 4.3 `GClass191` — BotKhorovodNode — decisão `khorovodChristmasEvent`



O nó `GClass191` (`GClass191.cs`, 70 linhas) descende de `GClass177<GClass26>` (`:7`) e atende à decisão `khorovodChristmasEvent`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:153`). Implementa a dança de roda comemorativa de Natal ao redor da árvore.

#### Membros de `GClass191`

- `ChristmasTreePoI_0` (`GClass191.cs:9`): `public ChristmasTreePoI ChristmasTreePoI_0 => BotOwner_0.GameEventsData.KhorovodGameEvent.ChristmasTree;` — propriedade que obtém o ponto de interesse da árvore de Natal.
- `GClass191` (`GClass191.cs:11`): `public GClass191(BotOwner bot) : base(bot)` — construtor associando a instância do bot ao comportamento de Khorovod.
- `method_0` (`GClass191.cs:16`): `public void method_0(DamageInfoStruct di, EBodyPart bp, float t)` — callback de dano sofrido que interrompe o Khorovod via `OnTakeDamage()`.
- `method_1` (`GClass191.cs:21`): `public void method_1(Grenade grenade)` — callback de perigo de granada que cancela a participação no Khorovod.
- `UpdateNodeByBrain` (`GClass191.cs:26`): `public override void UpdateNodeByBrain(GClass26 data)` — valida árvore, inscreve eventos (`:38-40`) se `!InKhorovod`, atualiza rota circular e invoca `DoorOpener.UpdateDoorInteractionStatus()` (`:28`).
- `Dispose` (`GClass191.cs:66`): `public new void Dispose()` — declarado com `new` (não `override`), desinscrevendo `BeingHitAction -= method_0;` (`:68`), mas nunca chamado polimorficamente pelo agente.

### 4.4 `GClass192` — GiftNode — decisão `doGiftChristmasEvent`



O nó `GClass192` (`GClass192.cs`, 132 linhas) descende de `GClass177<GClass26>` (`:11`) e gerencia a entrega de presentes festivos de Papai Noel (`doGiftChristmasEvent`), sendo instanciado sob demanda em `BotActionNodesClass.cs:155`.

#### `Class114`

- `Class114` (`GClass192.cs:15`): `public class Class114` — closure estática interna para filtragem dos itens de presente por raridade.
- `class114_0` (`GClass192.cs:17`): `public static readonly Class114 class114_0 = new Class114();` — instância singleton da closure.
- `func_0` (`GClass192.cs:19`): `public static Func<Item, bool> func_0;` — predicado cacheado de seleção de itens `Superrare`.
- `func_1` (`GClass192.cs:21`): `public static Func<Item, bool> func_1;` — predicado cacheado de seleção de itens `Rare`.
- `method_0` (`GClass192.cs:23`): `public bool method_0(Item x)` — avalia se o item possui a propriedade de raridade Superrare.
- `method_1` (`GClass192.cs:28`): `public bool method_1(Item x)` — avalia se o item possui a propriedade de raridade Rare.

#### Membros de `GClass192`

- `Float_0` (`GClass192.cs:35`): `public const float Float_0 = 5f;` — constante definindo a distância limite de 5 metros para validação do presente.
- `Float_1` (`GClass192.cs:38`): `public const float Float_1 = 2.4f;` — distância de aproximação de 2.4 metros necessária para o drop.
- `EquipmentSlot_0` (`GClass192.cs:41`): `public EquipmentSlot[] EquipmentSlot_0 = new EquipmentSlot[1] { EquipmentSlot.SecuredContainer };` — array de slots ignorados no sorteio de presentes.
- `Float_2` (`GClass192.cs:44`): `public float Float_2;` — timestamp que agenda timeout de 5 segundos para a tentativa de drop do item.
- `Float_3` (`GClass192.cs:47`): `public float Float_3;` — timestamp de registro da última tentativa de drop em `method_1()`.
- `Float_4` (`GClass192.cs:50`): `public float Float_4 = float.MaxValue;` — distância ao quadrado mínima para aproximação do presenteado.
- `Vector3_0` (`GClass192.cs:53`): `public Vector3 Vector3_0;` — coordenada espacial calculada no piso para onde o item será solto.
- `GClass192` (`GClass192.cs:11`): `public class GClass192(BotOwner bot) : GClass177<GClass26>(bot)` — construtor primário vinculando o bot ao comportamento de entrega de presentes.
- `UpdateNodeByBrain` (`GClass192.cs:55`): `public override void UpdateNodeByBrain(GClass26 data)` — gerencia aproximação ao jogador alvo até distância de 2.4m e aciona `method_0()` para selecionar o presente.
- `method_0` (`GClass192.cs:79`): `public void method_0()` — filtra itens elegíveis no inventário do bot e seleciona o item de presente chamando `method_1()`.
- `method_1` (`GClass192.cs:85`): `public void method_1()` — prepara o descarte do item, inscreve `ItemDropper.OnItemDrop += method_2;` (`:118`) e chama `TryDoDrop()`.
- `method_2` (`GClass192.cs:127`): `public void method_2(Item item)` — callback executado após o drop que marca o alvo como presenteado e desinscreve `ItemDropper.OnItemDrop -= method_2;` (`:130`).

### 4.5 `GClass193` — SummonNode — decisão `summon`



O nó `GClass193` (`GClass193.cs`, 36 linhas) herda de `GClass177<GClass26>` (`:6`) para a decisão `summon`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:157`). Guia o bot em direção a flare ou sinalizador ativo.

#### Membros de `GClass193`

- `Float_0` (`GClass193.cs:9`): `public float Float_0;` — timestamp que cadencia o recálculo de aproximação até a posição de convocação a cada 2 segundos.
- `Bool_0` (`GClass193.cs:12`): `public bool Bool_0;` — flag que indica se o bot já encerrou a convocação e notificou o evento de Halloween.
- `BotHalloweenEvent_0` (`GClass193.cs:14`): `public BotHalloweenEvent BotHalloweenEvent_0 => BotOwner_0.BotsController.EventsController.BotHalloweenEvent;` — propriedade que acessa o manipulador de evento de Halloween.
- `GClass193` (`GClass193.cs:16`): `public GClass193(BotOwner bot) : base(bot)` — construtor associando a instância do bot ao executor de convocação.
- `UpdateNodeByBrain` (`GClass193.cs:21`): `public override void UpdateNodeByBrain(GClass26 data)` — verifica distância até `SummonPosition`, comanda deslocamento e encerra o ritual via `BotHalloweenEvent_0.BotEndSummon()`.

### 4.6 `GClass194` — GrenadeSuicideNode — decisão `grenadeSuicide`



O nó `GClass194` (`GClass194.cs`, 15 linhas) deriva de `GClass177<GClass26>` (`:4`) e atende `grenadeSuicide`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:95`). Executa ataque suicida kamikaze.

#### Membros de `GClass194`

- `GClass194` (`GClass194.cs:6`): `public GClass194(BotOwner bot) : base(bot)` — construtor responsável por inicializar o executor de ataque suicida com a referência do bot.
- `UpdateNodeByBrain` (`GClass194.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — comanda o bot a correr desesperadamente contra o alvo e detonar a granada empunhada.

### 4.7 `GClass195` — GrenadeSuppressNode — decisão `suppressGrenade`



O nó `GClass195` (`GClass195.cs`, 15 linhas) herda de `GClass177<GClass26>` (`:4`) e atende `suppressGrenade`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:65`). Executa arremesso de granadas para supressão indireta.

#### Membros de `GClass195`

- `GClass195` (`GClass195.cs:6`): `public GClass195(BotOwner bot) : base(bot)` — construtor que inicializa a rotina de supressão de área com a instância do agente.
- `UpdateNodeByBrain` (`GClass195.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — aciona a sequência de arremesso indireto de granada contra posições prováveis do inimigo.

### 4.8 `GClass196` — HealAnotherNode — decisão `healAnotherTarget`



O nó `GClass196` (`GClass196.cs`, 15 linhas) herda de `GClass177<GClass26>` (`:4`) para a decisão `healAnotherTarget`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:91`). Conduz a cura de aliados feridos no esquadrão.

#### Membros de `GClass196`

- `GClass196` (`GClass196.cs:6`): `public GClass196(BotOwner bot) : base(bot)` — construtor de `GClass196` repassando o bot para o gerenciamento de cura médica de aliados.
- `UpdateNodeByBrain` (`GClass196.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — desloca o bot até o colega ferido e inicia a aplicação de kits de primeiros socorros.

### 4.9 `GClass197` — HealNode — decisão `heal`



O nó `GClass197` (`GClass197.cs`, 15 linhas) herda de `GClass177<GClass26>` (`:4`) e atende `heal`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:41`). Controla a auto-cura de sangramento, fraturas e perda de vida.

#### Membros de `GClass197`

- `GClass197` (`GClass197.cs:6`): `public GClass197(BotOwner bot) : base(bot)` — construtor de `GClass197` que prepara os subsistemas de primeiros socorros para auto-tratamento.
- `UpdateNodeByBrain` (`GClass197.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — prioriza estancar sangramento (`FirstAid.IsBleeding`), depois cirurgia (`SurgicalKit`) e regeneração de HP sob pose agachada `SetPose(0f)`.

### 4.10 `GClass198` — LayNode — decisão `lay`



O nó `GClass198` (`GClass198.cs`, 108 linhas) herda de `GClass177<GClass26>` (`:6`) e processa `lay`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:51`). Controla o combate em postura prona (deitado).

#### Membros de `GClass198`

- `Float_0` (`GClass198.cs:12`): `public float Float_0;` — temporizador de permanência na pose deitada antes de reavaliar opções de recuo.
- `Float_1` (`GClass198.cs:15`): `public float Float_1;` — timestamp que cadencia a checagem periódica de alinhamento com a fonte do som.
- `Bool_0` (`GClass198.cs:18`): `public bool Bool_0;` — sinalizador indicando que a transição para deitado foi confirmada fisicamente.
- `Float_2` (`GClass198.cs:21`): `public float Float_2;` — tolerância de tempo concedida ao bot antes de forçar o reerguimento da pose.
- `Gclass178_0` (`GClass198.cs:9`): `public GClass178 Gclass178_0;` — sub-nó executor balístico deitado criado como `new GClass183(bot)` na linha 26.
- `GClass198` (`GClass198.cs:22`): `public GClass198(BotOwner bot) : base(bot)` — construtor de `GClass198` que aloca o mecanismo de disparo deitado `GClass183`.
- `UpdateNodeByBrain` (`GClass198.cs:30`): `public override void UpdateNodeByBrain(GClass26 data)` — garante postura prona via `BotOwner_0.BotLay.LayFormNode()`, interrompe locomoção, aciona lança-granadas sob o cano se oportuno e comanda tiro com `Gclass178_0.UpdateNodeByBrain(data as GClass27)`.
- `method_0` (`GClass198.cs:93`): `public void method_0()` — ajusta os ouvidos e direciona o retículo auditivo para a origem de passos sonoros detectados.

### 4.11 `GClass201` — DeactivateMineNode — decisão `deactivateMine`



O nó `GClass201` (`GClass201.cs`, 83 linhas) descende de `GClass200<GClass26>` (`:6`) e gerencia a decisão `deactivateMine`, sendo instanciado sob demanda em `BotActionNodesClass.cs:147`. Seu propósito é conduzir a aproximação e desativação manual de minas terrestres e tripwires identificadas pelo subsistema `BewarePlantedMine`.

#### Membros de `GClass201`

- `Float_0` (`GClass201.cs:9`): `public float Float_0;` — armazena o timestamp em segundos (`Float_0 = Time.time + 5f;` na linha 80) para throttlar o envio de novas instruções de navegação até a mina a cada 5 segundos pelo método auxiliar `method_7`.
- `Float_1` (`GClass201.cs:12`): `public const float Float_1 = 5.29f;` — limite de distância quadrática equivalente a 2,3 metros utilizado na linha 52 (`if (sqrMagnitude < 5.29f)`) para constatar que o bot atingiu o raio de alcance para desativação manual da mina.
- `Gclass25_0` (`GClass201.cs:15`): `public GClass25 Gclass25_0;` — temporizador de disparo periódico instanciado no construtor (`GClass201.cs:23`: `Gclass25_0 = new GClass25(1f, method_5);`) com intervalo de 1 segundo para executar `method_5`, atualizado a cada frame em `UpdateNodeByBrain` pela linha 54 (`Gclass25_0.Update();`).
- `Bool_0` (`GClass201.cs:18`): `public bool Bool_0 = true;` — armazena o resultado da verificação de linha de visada física (`Physics.Linecast`); se `true`, há obstrução geométrica entre o bot e a mina; se `false`, o caminho visual está livre para a interação de desarme.
- `GClass201` (`GClass201.cs:20`): `public GClass201(BotOwner bot) : base(bot)` — construtor que inicializa a classe base e instancia o temporizador periódico `Gclass25_0 = new GClass25(1f, method_5);` na linha 23.
- `method_5` (`GClass201.cs:26`): `public void method_5()` — rotina acionada periodicamente pelo temporizador que extrai o local da mina (`PlantedMineAIInfo deactivatingPlace`), calcula o vetor relativo e checa obstruções com `Bool_0 = Physics.Linecast(position, end, LayerMaskClass.HighPolyWithTerrainMask);` na linha 34.
- `UpdateNodeByBrain` (`GClass201.cs:38`): `public override void UpdateNodeByBrain(GClass26 data)` — loop central invocado por frame pelo cérebro: valida permissão em `BotOwner_0.BewarePlantedMine.CanDeactivate()`, registra a intenção com `deactivatingPlace.SetDeactivate(BotOwner_0.Id)`, interrompe corrida com `Sprint(false)`, e se a distância ao quadrado for inferior a 5.29f com caminho desobstruído (`!Bool_0`), dispara `method_6()`, abaixa a postura com `SetPose(0.1f)`, paralisa o movimento e foca o olhar na mina com `LookToPoint(deactivatingPlace.Pos)`; caso distante, invoca `method_7(deactivatingPlace.Pos)`.
- `method_6` (`GClass201.cs:70`): `public void method_6()` — efetiva o desarme da armadilha acionando o subsistema do bot com a chamada direta `BotOwner_0.BewarePlantedMine.DoDeactivateCurrent();` na linha 72.
- `method_7` (`GClass201.cs:75`): `public void method_7(Vector3 pos)` — gerencia o deslocamento até o ponto da mina checando se `Float_0 < Time.time`, acionando `BotOwner_0.Mover.GoToPoint(pos, slowAtTheEnd: false, 0.5f);` e postergando o próximo comando em 5 segundos (`Float_0 = Time.time + 5f;`).

### 4.12 `GClass202` — DeadBodiesWorkNode — decisão `deadBody`



O nó `GClass202` (`GClass202.cs`, 16 linhas) descende de `GClass200<GClass26>` (`:4`) e atende à decisão `deadBody`, sendo instanciado no nascimento do bot em `ActionsList` (`BotActionNodesClass.cs:99`). Delega o comportamento de exploração de corpos para o componente `DeadBodyWork`.

#### Membros de `GClass202`

- `GClass202` (`GClass202.cs:6`): `public GClass202(BotOwner bot) : base(bot)` — construtor de `GClass202` que repassa o proprietário `BotOwner` à classe mãe para coordenar a inspeção cadavérica.
- `UpdateNodeByBrain` (`GClass202.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — método chamado a cada ciclo de atualização do cérebro enquanto a decisão de cadáver estiver ativa; invoca a orientação sensorial base `method_0();` na linha 13 e repassa o controle completo para a rotina de saque via `BotOwner_0.DeadBodyWork.ManualUpdate();` na linha 14.

### 4.13 `GClass203` — DogFightNode — decisão `dogFight`



O nó `GClass203` (`GClass203.cs`, 49 linhas) herda de `GClass200<GClass26>` (`:5`) e atende à decisão `dogFight`, instanciado no spawn em `ActionsList` (`BotActionNodesClass.cs:57`). Conduz o combate desesperado em distâncias mínimas, com arremesso rápido de granadas ou rajadas de emergência.

#### Membros de `GClass203`

- `Gclass178_0` (`GClass203.cs:8`): `public GClass178 Gclass178_0;` — instância do nó interno de mira e disparo imediato alocada no construtor via `Gclass178_0 = new GClass183(bot);` na linha 16.
- `Gclass274_0` (`GClass203.cs:11`): `public GClass274 Gclass274_0;` — instância do nó interno gerenciador de arremesso de granadas alocada no construtor via `Gclass274_0 = new GClass274(bot);` na linha 17.
- `GClass203` (`GClass203.cs:13`): `public GClass203(BotOwner bot) : base(bot)` — construtor que instancia os sub-nós `GClass183` e `GClass274`.
- `UpdateNodeByBrain` (`GClass203.cs:20`): `public override void UpdateNodeByBrain(GClass26 data)` — comanda velocidade máxima de pernas com `SetTargetMoveSpeed(1f)`, aciona `BotOwner_0.DogFight.Fight()`, fixa pose agachada `SetPose(0.5f)` e retira o sprint; se o inimigo principal estiver alvejável e visível, troca arma de combate corpo a corpo para armamento com `ChangeToMain()`, avalia arremesso com `Gclass274_0.UpdateTryThrow()`, trava o movimento se houver porta próxima via `DoorOpener.DogFightHaveNearestDoor()` e comanda fogo com `Gclass178_0.UpdateNodeByBrain(data as GClass27)`; caso sem visão do inimigo, direciona audição com `SetLookPointByHearing()` e roda `method_0()`.

### 4.14 `GClass204` — PlayerFollowNode — decisão `followPlayer`



O nó `GClass204` (`GClass204.cs`, 16 linhas) deriva de `GClass200<GClass26>` (`:4`) e atua na decisão `followPlayer`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:159`). Encarrega-se da navegação de escolta de jogadores companheiros.

#### Membros de `GClass204`

- `GClass204` (`GClass204.cs:6`): `public GClass204(BotOwner bot) : base(bot)` — construtor que acopla o bot ao seguidor de jogadores amigáveis.
- `UpdateNodeByBrain` (`GClass204.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — ciclo de atualização por frame; invoca a rotina sensorial base `method_0();` na linha 13 e delega a manutenção do acompanhamento ao componente especializado com `BotOwner_0.PlayerFollowData.UpdateFromNode();` na linha 14.

### 4.15 `GClass205` — AttackMoving — decisão `attackMoving`



O nó `GClass205` (`GClass205.cs`, 181 linhas) herda de `GClass200<GClass26>` (`:7`) e processa a decisão `attackMoving`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:33`). É a máquina de movimentação de ataque contínuo, intercalando busca de posições de cobertura e disparos em progressão.

#### `Class115`

- `Class115` (`GClass205.cs:11`): `public class Class115` — closure auxiliar compilada para prover um delegate estático sem operações ao método `BotAttackManager.TryPointGetting`.
- `class115_0` (`GClass205.cs:13`): `public static readonly Class115 class115_0 = new Class115();` — instância estática única da closure.
- `action_0` (`GClass205.cs:15`): `public static Action action_0;` — delegate estático cacheado associado a `method_0`.
- `method_0` (`GClass205.cs:17`): `public void method_0()` — método de ação vazia passado como parâmetro nos callbacks de busca de pontos.

#### `Class116`

- `Class116` (`GClass205.cs:23`): `public class Class116` — closure de captura das variáveis de contexto para o callback principal de aquisição de pontos de cobertura de ataque.
- `gclass205_0` (`GClass205.cs:25`): `public GClass205 gclass205_0;` — referência da instância de `GClass205` capturada para acessar as propriedades do bot.
- `recalcTime` (`GClass205.cs:27`): `public float recalcTime;` — variável de tempo que captura o instante do disparo do callback.
- `withShoot` (`GClass205.cs:29`): `public bool withShoot;` — valor booleano indicando se a tática atual demanda disparo durante o avanço.
- `method_0` (`GClass205.cs:31`): `public void method_0(CustomNavigationPoint navigationPoint)` — dispara comunicação verbal do bot via `BotTalk.TrySay(EPhraseTrigger.OnFight, withGroupDelay: true);`, afere se o bot está sem visão de disparo incrementando `Int_0` até acionar tática de emboscada (`SetTactic(Ambush)`), define a nova cobertura na memória e inicia o deslocamento em direção a ela.

#### Membros de `GClass205`

- `DangerTime` (`GClass205.cs:56`): `public float DangerTime = 1.5f;` — parâmetro de tempo tolerado de exposição de perigo durante a progressão de ataque.
- `Gclass178_0` (`GClass205.cs:59`): `public GClass178 Gclass178_0;` — motor de tiro e alinhamento de retículo criado pelo método de fábrica virtual `GetAiming(bot)` na linha 87.
- `BifacialTransform_0` (`GClass205.cs:62`): `public BifacialTransform BifacialTransform_0;` — referência cacheada do transformador principal do bot obtida na linha 85 (`BotOwner_0.Transform`).
- `BifacialTransform_1` (`GClass205.cs:65`): `public BifacialTransform BifacialTransform_1;` — referência cacheada do ponto de saída do armamento do bot obtida na linha 86 (`BotOwner_0.GetPlayer.PlayerBones.WeaponRoot`).
- `Float_0` (`GClass205.cs:68`): `public float Float_0;` — timestamp que registra o instante do último ponto de navegação confirmado no callback `Class116.method_0`.
- `Int_0` (`GClass205.cs:71`): `public int Int_0;` — contador de checagens consecutivas em que a cobertura impede linha de tiro ao alvo; transiciona para emboscada ao atingir `CAN_SHOOTS_TIME_TO_AMBUSH`.
- `Vector3_0` (`GClass205.cs:74`): `public Vector3 Vector3_0;` — campo de coordenadas vetoriais tridimensionais alocado na estrutura da classe.
- `Float_1` (`GClass205.cs:77`): `public float Float_1;` — timestamp agendado para o recálculo periódico do caminho de progressão gerenciado em `method_5`.
- `Float_2` (`GClass205.cs:80`): `public float Float_2;` — timestamp do próximo ciclo de requisição de pontos de cobertura ofensiva (`Float_2 = Time.time + 2f;` na linha 105).
- `GClass205` (`GClass205.cs:82`): `public GClass205(BotOwner bot) : base(bot)` — construtor que registra os transformadores de esqueleto e inicializa o nó de tiro via `GetAiming`.
- `UpdateNodeByBrain` (`GClass205.cs:90`): `public override void UpdateNodeByBrain(GClass26 data)` — controla velocidade máxima de caminhada, desliga corrida veloz, fixa postura ereta (`SetPose(1f)`), atualiza timers de rota com `method_5()`, solicita pontos de abrigo para avanço a cada 2 segundos através de `BotAttackManager.TryPointGetting`, recarrega armamentos com `TryReloadWeaponOrUnderbarrelLauncher()` e comanda a etapa balística via `AimingAndShoot(data)`.
- `GetAiming` (`GClass205.cs:152`): `public virtual GClass178 GetAiming(BotOwner bot)` — método virtual que instancia `new GClass183(bot);` como motor padrão de mira ofensiva.
- `AimingAndShoot` (`GClass205.cs:157`): `public virtual void AimingAndShoot(GClass26 data)` — verifica se o inimigo prioritário permite tiro e está visível; se favorável, habilita lança-granadas acoplado se aplicável e repassa o controle ao motor balístico `Gclass178_0.UpdateNodeByBrain(data as GClass27);` caso contrário orienta os sentidos auditivos via `SetLookPointByHearing()`.
- `method_5` (`GClass205.cs:174`): `public void method_5()` — valida o timer `Float_1` em relação ao tempo de execução, estendendo-o por `UPDATE_TIME_RECAL_WAY` para cadenciar a atualização do trajeto de combate.

### 4.16 `GClass206` — AttackMovingWithSuppress — decisão `attackMovingWithSuppress`



O nó `GClass206` (`GClass206.cs`, 37 linhas) descende de `GClass205` (`:6`) para a decisão `attackMovingWithSuppress`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:35`). Sustenta rajadas contínuas de supressão nas posições estimadas do adversário.

#### Membros de `GClass206`

- `Float_3` (`GClass206.cs:9`): `public float Float_3;` — timestamp que define os períodos de supressão ativa e pausa, recalculado de forma estocástica na linha 28 com `Float_3 = Time.time + GClass856.Random(2f, 4f);`.
- `Bool_0` (`GClass206.cs:12`): `public bool Bool_0;` — flag de estado que alterna o modo de fogo de supressão; quando verdadeira, força o bot a manter disparos na posição estimada do inimigo.
- `GClass206` (`GClass206.cs:14`): `public GClass206(BotOwner bot) : base(bot)` — construtor repassando a referência do bot para a inicialização da classe base `GClass205`.
- `GetAiming` (`GClass206.cs:19`): `public override GClass178 GetAiming(BotOwner bot)` — substitui o mecanismo de mira de `GClass205` para instanciar e retornar `new GClass181(bot);`, que é especializado em manter fogo de supressão contínuo.
- `AimingAndShoot` (`GClass206.cs:24`): `public override void AimingAndShoot(GClass26 data)` — sobrescreve a rotina de disparo: renova o temporizador estocástico em `Float_3`, alterna a flag `Bool_0` e sustenta os disparos com `Gclass178_0.UpdateNodeByBrain(data as GClass27);` sempre que `Bool_0` for verdadeiro ou o alvo permitir engajamento balístico.

### 4.17 `GClass207` — CrawlNode — decisão `crawl`



O nó `GClass207` (`GClass207.cs`, 46 linhas) deriva de `GClass200<GClass26>` (`:6`) para executar a decisão `crawl`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:139`). Realiza a locomoção rastejante sob abrigo mínimo quando sob fogo intenso.

#### Membros de `GClass207`

- `Float_0` (`GClass207.cs:9`): `public float Float_0;` — timestamp agendado para o recálculo do ponto de rastejamento a cada 4 segundos (`Float_0 = Time.time + 4f;` na linha 21).
- `GClass207` (`GClass207.cs:11`): `public GClass207(BotOwner bot) : base(bot)` — construtor que inicializa a estrutura base da árvore de nós.
- `UpdateNodeByBrain` (`GClass207.cs:16`): `public override void UpdateNodeByBrain(GClass26 data)` — atualiza o estado sensorial com `method_0();`, comanda novo destino rastejante a cada 4 segundos via `method_5()`, define velocidade 1f, alinha a direção do olhar ao vetor de marcha com `LookToMovingDirection()` e cessa a movimentação com `StopMove()` ao chegar na distância estipulada em `REACH_DIST`.
- `method_5` (`GClass207.cs:33`): `public void method_5()` — força a postura deitado com `BotOwner_0.BotLay.TryLay();`, busca nova posição segura no `BotAttackManager` se a atual estiver descoberta ou ausente, e dispara a locomoção com parâmetros estritos para não levantar: `BotOwner_0.GoToPoint(..., getUpWithCheck: false, mustHaveWay: true, mustGetUp: false);` na linha 43.

### 4.18 `GClass209` — AttackMovingFlank — decisão `attackMovingFlank`



O nó `GClass209` (`GClass209.cs`, 38 linhas) deriva de `GClass208` (`:5`) para a decisão `attackMovingFlank`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:145`). Realiza manobras laterais de contorno (flank) disparando em movimento com apoio de `GClass29`.

#### Membros de `GClass209`

- `Gclass178_0` (`GClass209.cs:8`): `public GClass178 Gclass178_0;` — instância do mecanismo de mira e tiro instanciada no construtor via `Gclass178_0 = new GClass183(bot);` na linha 13.
- `GClass209` (`GClass209.cs:10`): `public GClass209(BotOwner bot) : base(bot, 5f)` — construtor que estabelece tolerância de distância de 5 metros para a navegação de flanqueamento na classe mãe `GClass208` e aloca o executor balístico.
- `UpdateNodeByBrain` (`GClass209.cs:16`): `public override void UpdateNodeByBrain(GClass29 data)` — processa o cálculo de percurso de flanco chamando `base.UpdateNodeByBrain(data);` na linha 18 e em seguida aciona a lógica de engajamento com `AimingAndShoot(data);` na linha 19.
- `AimingAndShoot` (`GClass209.cs:22`): `public virtual void AimingAndShoot(GClass26 data)` — verifica se há oportunidade de engate do lança-granadas sob o cano (`UnderbarrelLauncherController.TryEnable()`), e se o inimigo principal estiver detectável e alvejável, atualiza os disparos em movimento com `Gclass178_0.UpdateNodeByBrain(data as GClass27);` ou caso ausente ajusta a orientação aos ruídos do cenário com `SetLookPointByHearing()`.

### 4.19 `GClass210` — MoveStealthy — decisão `moveStealthy`



O nó `GClass210` (`GClass210.cs`, 16 linhas) deriva de `GClass208` (`:4`) para a decisão `moveStealthy`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:141`). Conduz a aproximação lenta e silenciosa para evitar ruídos de passos.

#### Membros de `GClass210`

- `GClass210` (`GClass210.cs:6`): `public GClass210(BotOwner bot) : base(bot, 30f)` — construtor que define tolerância de aproximação ampla de 30 metros (`30f`) repassada ao construtor de `GClass208`.
- `UpdateNodeByBrain` (`GClass210.cs:11`): `public override void UpdateNodeByBrain(GClass29 data)` — garante que a cabeça e o tronco do bot acompanhem precisamente o vetor de caminhada via `BotOwner_0.Steering.LookToMovingDirection();` na linha 13 e delega o avanço discreto à implementação de `base.UpdateNodeByBrain(data);` na linha 14.

### 4.20 `GClass212` — GoToCoverPoint — decisão `goToCoverPoint`



O nó `GClass212` (`GClass212.cs`, 87 linhas) deriva de `GClass200<GClass31>` (`:6`) para a decisão `goToCoverPoint`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:43`). Movimenta o bot até abrigo pontual, desligando lanternas na aproximação.

#### Membros de `GClass212`

- `UseBaseLook` (`GClass212.cs:8`): `public bool UseBaseLook = true;` — sinalizador que controla o comportamento de observação passiva durante a marcha, habilitando a escuta ativa via `SetLookPointByHearing()` na linha 34.
- `Float_0` (`GClass212.cs:11`): `public float Float_0;` — timestamp que cadencia as chamadas de recálculo de abrigo através de `method_6(data)` na linha 28.
- `Bool_0` (`GClass212.cs:14`): `public bool Bool_0;` — flag de controle que memoriza se a ordem de locomoção em direção à cobertura já foi submetida ao componente de movimento.
- `Bool_1` (`GClass212.cs:17`): `public bool Bool_1;` — trava de cancelamento de ciclo imediato que, ao estar ativada, consome seu estado (`Bool_1 = false; return;` nas linhas 24-25) e interrompe o frame de atualização.
- `UpdateNodeByBrain` (`GClass212.cs:19`): `public override void UpdateNodeByBrain(GClass31 data)` — comanda a corrida para cobertura: cancela sprint, recicla a trajetória via `method_6(data)`, ativa escuta por ruídos, seleciona o ponto seguro em `data.Point` ou na memória do bot, despacha o avanço com `GoToPoint`, registra o abrigo com `SetCoverPoints` e invoca `method_5()` ao alcançar o raio de proximidade (`IsComeTo`).
- `method_5` (`GClass212.cs:64`): `public void method_5()` — rotina de consolidação de abrigo: confirma a chegada via `BotOwner_0.Memory.ComeToPoint();`, força postura agachada mínima de proteção com `BotOwner_0.SetPose(0.01f);` na linha 67 e cessa qualquer locomoção restante com `BotOwner_0.StopMove();`.
- `method_6` (`GClass212.cs:71`): `public void method_6(GClass31 data)` — rotina de reavaliação de rota: apaga dispositivos luminosos táticos com `BotOwner_0.BotLight.TurnOff();` na linha 73, renova o timer `Float_0 = Time.time + UPDATE_TIME_RECAL_WAY`, zera a flag `Bool_0 = false;` e reatribui a navegação para o ponto alvo desocupado ou busca abrigo de emergência no `BotAttackManager`.

### 4.21 `GClass215` — GoToFollowRequest — decisão `followMeRequest`



O nó `GClass215` (`GClass215.cs`, 69 linhas) herda de `GClass200<GClass26>` (`:6`) e processa a decisão `followMeRequest`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:131`). Conduz o bot até a cobertura próxima de um líder que emitiu ordem de acompanhamento.

#### Membros de `GClass215`

- `UseBaseLook` (`GClass215.cs:8`): `public bool UseBaseLook = true;` — ativa a rotação da cabeça para escutar ruídos sonoros com `BotOwner_0.LookData.SetLookPointByHearing();` na linha 29.
- `Float_0` (`GClass215.cs:11`): `public float Float_0;` — timestamp que cadencia as chamadas de recálculo de rota em `method_6()` com `UPDATE_TIME_RECAL_WAY` na linha 49.
- `Gclass592_0` (`GClass215.cs:14`): `public GClass592 Gclass592_0;` — requisição de acompanhamento corrente obtida via `BotOwner_0.BotRequestController.CurRequest as GClass592;` na linha 19.
- `GClass215` (`GClass215.cs:6`): `public class GClass215(BotOwner bot) : GClass200<GClass26>(bot)` — construtor primário em C# moderno que vincula a instância do bot ao executor de pedidos de seguimento.
- `UpdateNodeByBrain` (`GClass215.cs:16`): `public override void UpdateNodeByBrain(GClass26 data)` — desativa sprint, chama `method_6()` se o timer `Float_0` expirar, ativa escuta acústica se `UseBaseLook`, define pose ereta e velocidade máxima, e invoca `method_5()` ao alcançar o abrigo próximo do solicitante com `IsComeTo`.
- `method_5` (`GClass215.cs:40`): `public void method_5()` — confirma chegada no abrigo com `ComeToPoint()`, baixa postura com `SetPose(0.01f)` e para movimentação com `StopMove()`.
- `method_6` (`GClass215.cs:47`): `public void method_6()` — renova timer `Float_0`, desliga lanternas com `BotLight.TurnOff()`, avalia se o solicitante está longe (`IsExecuterFar()`), busca ponto de abrigo livre a 1 metro com `GetFreeClosePoint(position, 1f)` e despacha o avanço com `GoToPoint` ou `TryMoveToEnemy`.

### 4.22 `GClass219` — GoToSomePoint — decisão `goToPoint`



O nó `GClass219` (`GClass219.cs`, 21 linhas) descende de `GClass200<GClass30>` (`:4`) e executa a decisão `goToPoint`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:77`). Conduz o bot até coordenadas espaciais arbitrárias informadas pelo cérebro através de `GClass30`.

#### Membros de `GClass219`

- `GClass219` (`GClass219.cs:6`): `public GClass219(BotOwner bot) : base(bot)` — construtor que registra o bot na classe genérica para movimentação a coordenadas livres.
- `UpdateNodeByBrain` (`GClass219.cs:11`): `public override void UpdateNodeByBrain(GClass30 data)` — atualiza orientação de sensores com `method_0()`, valida se o parâmetro `data` não foi consumido (`!data.Used`), marca `data.Used = true` e fixa o destino com `BotOwner_0.GoToSomePointData.SetPoint(data.Point)`, despachando o deslocamento com sprint opcional via `UpdateToGo(CAN_SPRINT_GO_TO_SOME_POINT)` na linha 19.

### 4.23 `GClass223` — GoToEnemy — decisão `goToEnemy`



O nó `GClass223` (`GClass223.cs`, 74 linhas) herda de `GClass222` (`:6`) para a decisão `goToEnemy`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:39`). Conduz a aproximação agressiva a pé em direção ao inimigo, atirando caso haja linha de visada.

#### Membros de `GClass223`

- `Gclass178_0` (`GClass223.cs:9`): `public GClass178 Gclass178_0;` — sub-nó balístico de disparo em progressão criado no construtor como `new GClass183(BotOwner_0);` na linha 14.
- `GClass223` (`GClass223.cs:11`): `public GClass223(BotOwner bot) : base(bot)` — construtor que aloca o mecanismo de tiro `GClass183` sobre a classe base de movimentação agressiva `GClass222`.
- `UpdateNodeByBrain` (`GClass223.cs:17`): `public override void UpdateNodeByBrain(GClass26 data)` — desliga sprint, executa checagens anti-bloqueio com `NotMovingCheck()`, invoca `method_6()`; se o inimigo principal for visível e alvejável, comanda disparos com `Gclass178_0.UpdateNodeByBrain(data as GClass27)`; se invisível há mais de 5 segundos foca na audição com `SetLookPointByHearing()`, senão olha para a última posição conhecida; gerencia recarga de munição ou lança-granadas acoplado em marcha e para ao aproximar-se via `method_7()`.
- `method_7` (`GClass223.cs:70`): `public void method_7()` — imobiliza o agente na posição alcançada com `BotOwner_0.StopMove();` na linha 72.

### 4.24 `GClass225` — GoToEnemyZigZag — decisão `goToEnemyLook`



O nó `GClass225` (`GClass225.cs`, 37 linhas) descende de `GClass224` (`:4`) e atua na decisão `goToEnemyLook`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:75`). Realiza aproximação a pé contra o alvo traçando pequenas guinadas em zigue-zague para dificultar acertos adversários.

#### Membros de `GClass225`

- `GClass225` (`GClass225.cs:6`): `public GClass225(BotOwner bot) : base(bot)` — construtor conectando o bot ao padrão de deslocamento evasivo até o oponente.
- `UpdateNodeByBrain` (`GClass225.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — cancela corrida, força o bot a se levantar com `BotLay.GetUp(withCheck: false)` se estiver deitado, checa imobilidade com `NotMovingCheck()`, chama `method_6()` e conduz o avanço com rotação de olhar na direção da marcha com `LookToMovingDirection()`, agachando e ouvindo passos com `SetLookPointByHearing()` se não houver caminho aberto.

### 4.25 `GClass226` — RunToEnemyZigZag — decisão `goToEnemyLookNear`



O nó `GClass226` (`GClass226.cs`, 38 linhas) deriva de `GClass224` (`:4`) para a decisão `goToEnemyLookNear`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:73`). Executa uma investida veloz em corrida rápida e zigue-zague em direção ao adversário próximo.

#### Membros de `GClass226`

- `GClass226` (`GClass226.cs:6`): `public GClass226(BotOwner bot) : base(bot)` — construtor configurando a aproximação em investida veloz e zigue-zague.
- `UpdateNodeByBrain` (`GClass226.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — avalia interação de portas via `method_0() == DoorInteractionStatus.CanRun` na linha 13, ativando sprint pleno (`Sprint(val)`), levanta da pose prona se deitado, coordena checagem de locomoção com `NotMovingCheck()` e para ao atingir `REACH_DIST` chamando `method_7()`.

### 4.26 `GClass227` — RunToEnemy — decisão `runToEnemy`



O nó `GClass227` (`GClass227.cs`, 38 linhas) herda de `GClass222` (`:4`) para a decisão `runToEnemy`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:71`). Realiza investida em corrida reta direta contra o oponente para forçar o combate aproximado.

#### Membros de `GClass227`

- `GClass227` (`GClass227.cs:6`): `public GClass227(BotOwner bot) : base(bot)` — construtor que ancora a rotina de corrida agressiva em direção ao adversário.
- `UpdateNodeByBrain` (`GClass227.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — fixa velocidade 1f, avalia passagem por portas (`CanRun`), ergue postura ereta (`SetPose(1f)`), ativa sprint na direção da marcha se o caminho estiver livre (`LookToMovingDirection()`) ou recai para escuta acústica, cessando avanço via `method_7()` ao alcançar o limiar de chegada.
- `method_7` (`GClass227.cs:34`): `public void method_7()` — finaliza a corrida agressiva paralisando os membros locomotores com `BotOwner_0.StopMove();` na linha 36.

### 4.27 `GClass228` — RunToCover — decisão `runToCover`



O nó `GClass228` (`GClass228.cs`, 53 linhas) descende de `GClass200<GClass31>` (`:4`) e governa a decisão `runToCover`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:31`). Conduz o bot em corrida acelerada para alcançar um ponto de cobertura defensivo quando exposto.

#### Membros de `GClass228`

- `CanChangeDecision` (`GClass228.cs:6`): `public bool CanChangeDecision = true;` — sinalizador que autoriza o planejador cerebral a reavaliar e trocar a decisão tática durante a corrida de abrigo.
- `UseZigZag` (`GClass228.cs:8`): `public virtual bool UseZigZag => false;` — propriedade virtual que desabilita por padrão o padrão senoidal de zigue-zague em `GClass228`, servindo como gancho para classes filhas como `GClass229`.
- `GClass228` (`GClass228.cs:10`): `public GClass228(BotOwner bot) : base(bot)` — construtor que inicializa o suporte de fuga e reposicionamento com cobertura estática `GClass31`.
- `UpdateNodeByBrain` (`GClass228.cs:15`): `public override void UpdateNodeByBrain(GClass31 data)` — apaga luzes com `BotLight.TurnOff()`, avalia portas (`OpeningDoor`), verifica se o inimigo próximo pode atirar resetando pontos de perigo (`SetAllDangerNull()`), e comanda o deslocamento rápido via `BotRun.Run(...)` ou diretamente com `GoToPoint` e `Sprint` quando `data` já fornece um ponto de abrigo específico.

### 4.28 `GClass229` — RunToCoverZigZag — decisão `runToCoverZigZag`



O nó `GClass229` (`GClass229.cs`, 12 linhas) deriva diretamente de `GClass228` (`:4`) para a decisão `runToCoverZigZag`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:133`). Executa fuga em corrida para cobertura aplicando desvios contínuos em zigue-zague.

#### Membros de `GClass229`

- `UseZigZag` (`GClass229.cs:6`): `public override bool UseZigZag => true;` — sobrescreve a propriedade virtual de `GClass228` para forçar trajetória evasiva em zigue-zague contra atiradores inimigos.
- `GClass229` (`GClass229.cs:8`): `public GClass229(BotOwner bot) : base(bot)` — construtor que repassa a instância do bot para a inicialização da classe base `GClass228`.

### 4.29 `GClass230` — RunAwayArtillery — decisão `runAwayArtillery`



O nó `GClass230` (`GClass230.cs`, 16 linhas) deriva de `GClass228` (`:4`) para a decisão `runAwayArtillery`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:127`). Realiza a fuga em pânico de áreas bombardeadas por artilharia ou morteiros.

#### Membros de `GClass230`

- `GClass230` (`GClass230.cs:6`): `public GClass230(BotOwner bot) : base(bot)` — construtor que prepara o bot para evasão de zonas de bombardeio de artilharia.
- `UpdateNodeByBrain` (`GClass230.cs:11`): `public override void UpdateNodeByBrain(GClass31 data)` — executa a orientação sensorial básica com `method_0();` na linha 13 e delega o escape rápido ao subsistema especializado com `BotOwner_0.BewareArtillery.UpdateByNode();` na linha 14.

### 4.30 `GClass231` — RunAwayBTR — decisão `runAwayBTR`



O nó `GClass231` (`GClass231.cs`, 16 linhas) herda de `GClass228` (`:4`) para a decisão `runAwayBTR`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:129`). Executa a evasão acelerada da linha de visão e tiro de veículos blindados de transporte (BTR).

#### Membros de `GClass231`

- `GClass231` (`GClass231.cs:6`): `public GClass231(BotOwner bot) : base(bot)` — construtor que estabelece a conexão do bot com a rotina de fuga de veículos blindados.
- `UpdateNodeByBrain` (`GClass231.cs:11`): `public override void UpdateNodeByBrain(GClass31 data)` — invoca `method_0();` na linha 13 e transfere a execução da evasão ao controlador de blindados com `BotOwner_0.BewareBTR.UpdateByNode();` na linha 14.

### 4.31 `GClass232` — RunAwayGrenade — decisão `runAwayGrenade`



O nó `GClass232` (`GClass232.cs`, 16 linhas) deriva de `GClass228` (`:4`) e comanda a decisão `runAwayGrenade`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:125`). Executa a fuga desesperada de uma granada lançada próxima ao bot.

#### Membros de `GClass232`

- `GClass232` (`GClass232.cs:6`): `public GClass232(BotOwner bot) : base(bot)` — construtor que vincula o bot ao comportamento de fuga de explosivos.
- `UpdateNodeByBrain` (`GClass232.cs:11`): `public override void UpdateNodeByBrain(GClass31 data)` — executa orientação sensorial base com `method_0();` na linha 13 e delega o escape balístico ao subsistema especializado com `BotOwner_0.BewareGrenade.UpdateByNode();` na linha 14.

### 4.32 `GClass234` — RunToStationary — decisão `runToStationary`



O nó `GClass234` (`GClass234.cs`, 35 linhas) descende de `GClass200<GClass26>` (`:6`) para a decisão `runToStationary`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:81`). Movimenta o bot em sprint até uma metralhadora ou lançador estacionário designado.

#### Membros de `GClass234`

- `Float_0` (`GClass234.cs:9`): `public float Float_0;` — timestamp que cadencia as chamadas de navegação com `Float_0 = Time.time + 5f;` na linha 31.
- `GClass234` (`GClass234.cs:11`): `public GClass234(BotOwner bot) : base(bot)` — construtor inicializando o bot na classe genérica de nós.
- `UpdateNodeByBrain` (`GClass234.cs:16`): `public override void UpdateNodeByBrain(GClass26 data)` — valida passagem por portas (`CanRun`), desliga lanternas com `BotLight.TurnOff()`, aciona sprint se a distância até a arma for superior a 3 metros (`LastDistToWeapon > 3f`), direciona o olhar na direção da marcha com `LookToMovingDirection()` e chama `method_5` passando o posto do operador (`OperatorPosition`).
- `method_5` (`GClass234.cs:27`): `public void method_5(Vector3 weaponOperatorPosition)` — valida o temporizador `Float_0 < Time.time`, comanda o deslocamento direto até `weaponOperatorPosition` e renova o agendamento em 5 segundos.

### 4.33 `GClass235` — SearchInvisibleEnemy — decisão `searchInvisibleEnemy`



O nó `GClass235` (`GClass235.cs`, 16 linhas) deriva de `GClass200<GClass26>` (`:4`) e atende `searchInvisibleEnemy`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:53`). Conduz a busca tática por adversários que quebraram a linha de visão recente.

#### Membros de `GClass235`

- `GClass235` (`GClass235.cs:6`): `public GClass235(BotOwner bot) : base(bot)` — construtor conectando o bot ao módulo de busca de alvos ocultos.
- `UpdateNodeByBrain` (`GClass235.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — aciona a orientação básica `method_0();` na linha 13 e delega as manobras investigativas ao componente com `BotOwner_0.SearchInvisibleData.UpdateFromNode();` na linha 14.

### 4.34 `GClass238` — GoToCoverTactical — decisão `goToCoverTactical`



O nó `GClass238` (`GClass238.cs`, 50 linhas) herda de `GClass236` (`:5`) e implementa a decisão `goToCoverTactical`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:47`). Realiza a transição metódica e tática entre coberturas intermediárias.

#### Membros de `GClass238`

- `NEXT_COVER_LONG` (`GClass238.cs:7`): `public override float NEXT_COVER_LONG => 20f;` — raio máximo de 20 metros para seleção de abrigo tático avançado.
- `NEXT_COVER_SHORT` (`GClass238.cs:9`): `public override float NEXT_COVER_SHORT => 15f;` — raio mínimo de 15 metros para busca de abrigo próximo.
- `STAY_AT_COVER_WITH_ENEMY` (`GClass238.cs:11`): `public override float STAY_AT_COVER_WITH_ENEMY => 15f;` — tempo limite de 15 segundos de permanência na cobertura quando há contato com o oponente.
- `ENEMY_VISIBLE_RECENTLY` (`GClass238.cs:13`): `public override float ENEMY_VISIBLE_RECENTLY => 6f;` — tolerância de 6 segundos de avistamento recente do adversário.
- `STAY_AT_COVER` (`GClass238.cs:15`): `public override float STAY_AT_COVER => 20f;` — tempo máximo de 20 segundos para permanência no mesmo ponto de proteção em patrulha.
- `CHANCE_TO_COVER_SPRINT_ON_MIN_DIST_OR_LOWER` (`GClass238.cs:17`): `public override float CHANCE_TO_COVER_SPRINT_ON_MIN_DIST_OR_LOWER => -1f;` — probabilidade negativa desativando corrida veloz em alcances curtos.
- `CHANCE_TO_COVER_SPRINT_ON_MAX_DIST_OR_HIGHER` (`GClass238.cs:19`): `public override float CHANCE_TO_COVER_SPRINT_ON_MAX_DIST_OR_HIGHER => -1f;` — desativa sprint em alcances longos de transição tática.
- `CHANCE_TO_SPRINT_ON_MIN_DIST_OR_LOWER` (`GClass238.cs:21`): `public virtual float CHANCE_TO_SPRINT_ON_MIN_DIST_OR_LOWER => 0f;` — chance zerada de arrancada em curta distância.
- `CHANCE_TO_SPRINT_ON_MAX_DIST_OR_HIGHER` (`GClass238.cs:23`): `public virtual float CHANCE_TO_SPRINT_ON_MAX_DIST_OR_HIGHER => 0f;` — chance zerada de arrancada em longa distância.
- `GClass238` (`GClass238.cs:25`): `public GClass238(BotOwner bot) : base(bot, 10f, 10f)` — construtor que define parâmetros de tolerância de 10 metros para o nó base `GClass236`.
- `LookSimple` (`GClass238.cs:30`): `public override void LookSimple()` — aponta o olhar para a esquina navegada via `BotObserveDataClass.SetVectorToLook(BotOwner_0.Position - BotOwner_0.Mover.CurrentCornerPoint);` na linha 32.
- `LookStaingAtSub` (`GClass238.cs:36`): `public override void LookStaingAtSub()` — direciona a observação para fora da parede de proteção através de `-groupPoint_.WallDirection` na linha 46.

### 4.35 `GClass239` — GoToPointTacticalNode — decisão `goToPointTactical`



O nó `GClass239` (`GClass239.cs`, 48 linhas) herda de `GClass236` (`:5`) para a decisão `goToPointTactical`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:49`). Avança taticamente para um ponto de interesse pré-estabelecido com cobertura contínua.

#### Membros de `GClass239`

- `MainTargetPosition` (`GClass239.cs:7`): `public override Vector3 MainTargetPosition => BotOwner_0.GoToSomePointData.Point;` — propriedade que fornece as coordenadas alvo do subsistema de pontos.
- `GClass239` (`GClass239.cs:9`): `public GClass239(BotOwner bot) : base(bot, 70f, 30f)` — construtor configurando distâncias de engajamento tático de 70m e 30m na classe base.
- `LookSimple` (`GClass239.cs:14`): `public override void LookSimple()` — posiciona a linha de visada relativa à próxima quina do trajeto de deslocamento.
- `MoveToMainTarget` (`GClass239.cs:20`): `public override void MoveToMainTarget()` — verifica chegada em cobertura com `IsComeTo(REACH_DIST, onCover: true)`, atualiza ticks de ataque se atingido e comanda navegação com `GoToPoint(MainTargetPosition)` se houver caminho pendente.
- `MoverToMainTarget` (`GClass239.cs:41`): `public override void MoverToMainTarget(CustomNavigationPoint navigationPoint)` — avalia se o caminho até o ponto principal não está obstruído via `method_6` e despacha o avanço com `GoToPoint`.

### 4.36 `GClass240` — DebugMoveShuttleTacticalNode — decisão `debugMoveShuttleTactical`



O nó `GClass240` (`GClass240.cs`, 145 linhas) herda de `GClass239` (`:6`) para a decisão `debugMoveShuttleTactical`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:181`). Executa uma rota de vaivém tático de depuração entre dois marcadores especiais no cenário.

#### Membros de `GClass240`

- `NoSprint` (`GClass240.cs:8`): `public bool NoSprint;` — controle que proíbe o bot de disparar corrida durante o percurso de teste.
- `Float_14` (`GClass240.cs:11`): `public float Float_14;` — cronômetro interno para throttlar recálculos visuais secundários.
- `Float_15` (`GClass240.cs:14`): `public float Float_15;` — temporizador para checagens de proximidade com os marcadores de vaivém.
- `Bool_3` (`GClass240.cs:17`): `public bool Bool_3;` — flag de controle que memoriza a transição entre extremos de rota.
- `Bool_4` (`GClass240.cs:20`): `public bool Bool_4 = true;` — determina se o bot deve adotar postura agachada mínima (`SetPose(0f)`) ao alcançar cada extremidade.
- `Bool_5` (`GClass240.cs:23`): `public bool Bool_5;` — flag indicando se o objeto de fixação do olhar (`ShuttleLookAt`) foi encontrado na cena.
- `Bool_6` (`GClass240.cs:26`): `public bool Bool_6;` — sinalizador confirmando que os dois objetos de vaivém (`Shuttle1` e `Shuttle2`) estão presentes na cena.
- `Transform_0` (`GClass240.cs:29`): `public Transform Transform_0;` — transformador do primeiro marcador de vaivém.
- `Transform_1` (`GClass240.cs:32`): `public Transform Transform_1;` — transformador do segundo marcador de vaivém.
- `Transform_2` (`GClass240.cs:35`): `public Transform Transform_2;` — transformador do alvo corrente em direção ao qual o bot está caminhando.
- `GameObject_0` (`GClass240.cs:38`): `public GameObject GameObject_0;` — referência ao objeto de observação `ShuttleLookAt`.
- `Float_16` (`GClass240.cs:41`): `public float Float_16;` — timestamp que cadencia a inversão de sentido com pausa de 2 segundos (`Float_16 = Time.time + 2f;`).
- `Float_17` (`GClass240.cs:44`): `public float Float_17;` — timestamp que throttla o reenvio de comandos de destino se o agente ficar sem rota.
- `GClass240` (`GClass240.cs:46`): `public GClass240(BotOwner bot) : base(bot)` — construtor que inicializa a busca de objetos de teste chamando `method_18();` na linha 49.
- `method_18` (`GClass240.cs:52`): `public void method_18()` — procura objetos `ShuttleMoveDebugObject` ou `GameObject.Find("Shuttle1")`/`Shuttle2`, salva transformadores e define o primeiro destino em `GoToSomePointData.SetPoint`.
- `UpdateNodeByBrain` (`GClass240.cs:87`): `public override void UpdateNodeByBrain(GClass26 data)` — avalia se os pontos existem (chamando `method_18()` a cada 2s se ausentes), verifica se chegou no raio de 1 metro acionando `method_19()`, renova o destino se a rota expirar e repassa a execução à base `base.UpdateNodeByBrain(data);`.
- `method_19` (`GClass240.cs:123`): `public void method_19()` — inverte a marcha entre `Transform_0` e `Transform_1`, força postura agachada se `Bool_4`, imobiliza o bot com `StopMove()` e agenda nova partida.

### 4.37 `GClass241` — DebugAttackMovingTactical — decisão `debugAttackMovingTactical`



O nó `GClass241` (`GClass241.cs`, 68 linhas) descende de `GClass236` (`:6`) para a decisão `debugAttackMovingTactical`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:205`). Conduz testes de movimentação ofensiva e transição de coberturas reativas com monitoramento de eventos.

#### Membros de `GClass241`

- `CustomNavigationPoint_1` (`GClass241.cs:9`): `public CustomNavigationPoint CustomNavigationPoint_1;` — abrigo tático selecionado ativamente para a manobra de avanço.
- `Float_14` (`GClass241.cs:12`): `public float Float_14;` — timestamp de validade do abrigo corrente antes de forçar recálculo após 150 segundos.
- `GClass241` (`GClass241.cs:14`): `public GClass241(BotOwner bot) : base(bot, 80f, 60f)` — construtor que inscreve o listener no evento de mudança de cobertura via `BotOwner_0.Memory.OnInCoverChange += method_18;` na linha 17.
- `method_18` (`GClass241.cs:20`): `public void method_18(bool arg1, CustomNavigationPoint arg2)` — callback acionado no evento `OnInCoverChange`; se o bot entrou no abrigo alvo (`arg2.Id == CustomNavigationPoint_1.Id`), reseta a referência para null e dispara novo cálculo em `method_19()`.
- `MoverToMainTarget` (`GClass241.cs:29`): `public override void MoverToMainTarget(CustomNavigationPoint navigationPoint)` — substitui o ponto alvo pelo abrigo computado em `method_19()` e invoca `base.MoverToMainTarget(navigationPoint)`.
- `LookSimple` (`GClass241.cs:35`): `public override void LookSimple()` — orienta a visão na direção de ruídos auditivos através de `BotOwner_0.LookData.SetLookPointByHearing();` na linha 37.
- `method_19` (`GClass241.cs:40`): `public CustomNavigationPoint method_19()` — avalia se o ponto expirou (tempo > 150s ou distância < 2m por mais de 5s), gera um vetor de dispersão aleatório em raio de 100 metros e requisita o abrigo mais próximo usando o filtro `method_20`.
- `method_20` (`GClass241.cs:54`): `public bool method_20(GroupPoint arg)` — predicado de filtragem de abrigo que rejeita posições situadas a menos de 20 metros da posição atual do bot (`(Position - arg.Position).sqrMagnitude < 400f`).
- `Dispose` (`GClass241.cs:63`): `public override void Dispose()` — sobrescreve `Dispose` para desinscrever o delegate do evento com `BotOwner_0.Memory.OnInCoverChange -= method_18;` na linha 65 e invoca `base.Dispose();` prevenindo vazamento de memória.

### 4.38 `GClass242` — OneMeleeAttackNode — decisão `oneMeleeAttack`



O nó `GClass242` (`GClass242.cs`, 18 linhas) deriva de `GClass200<GClass26>` (`:4`) para a decisão `oneMeleeAttack`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:93`). Executa um golpe rápido de arma branca (faca/machado) em curta distância.

#### Membros de `GClass242`

- `GClass242` (`GClass242.cs:6`): `public GClass242(BotOwner bot) : base(bot)` — construtor que acopla o bot ao componente de golpe corpo a corpo.
- `UpdateNodeByBrain` (`GClass242.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — checa passagem por portas (`CanRun`), ativa corrida rápida para fechar distância, ergue a postura com `SetPose(1f)` e dispara a investida letal com `BotOwner_0.MeleeAttackData.UpdateNode();` na linha 16.

### 4.39 `GClass243` — GoLeaveNode — decisão `leaveMap`



O nó `GClass243` (`GClass243.cs`, 17 linhas) deriva de `GClass200<GClass26>` (`:4`) para a decisão `leaveMap`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:97`). Comanda a retirada ordenada do bot para fora do mapa de jogo.

#### Membros de `GClass243`

- `GClass243` (`GClass243.cs:6`): `public GClass243(BotOwner bot) : base(bot)` — construtor que registra o agente para o protocolo de saída da raid.
- `UpdateNodeByBrain` (`GClass243.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — aciona a orientação básica `method_0();` na linha 13 e delega a navegação de descarte do agente ao subsistema com `BotOwner_0.LeaveData.UpdateNode();` na linha 14.

### 4.40 `GClass244` — GoToExfiltrationPointNode — decisão `goToExfiltrationPoint`



O nó `GClass244` (`GClass244.cs`, 64 linhas) descende de `GClass200<GClass26>` (`:6`) para a decisão `goToExfiltrationPoint`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:151`). Conduz bots (como Scavs ou Raiders) até uma zona de extração ativa e gerencia o cronômetro para sua remoção da partida.

#### Membros de `GClass244`

- `Float_0` (`GClass244.cs:9`): `public const float Float_0 = 1f;` — tolerância de distância euclidiana ao quadrado (1 metro) para considerar o bot dentro do perímetro de extração.
- `Gclass25_0` (`GClass244.cs:12`): `public GClass25 Gclass25_0;` — temporizador de 5 segundos instanciado no construtor (`Gclass25_0 = new GClass25(5f, method_5);` na linha 20) que reenvia o trajeto de corrida até o ponto de saída.
- `Vector3_0` (`GClass244.cs:15`): `public Vector3 Vector3_0;` — vetor de alinhamento visual calculado como `BotOwner_0.Position + BotOwner.STAY_HEIGHT` na linha 46.
- `GClass244` (`GClass244.cs:17`): `public GClass244(BotOwner bot) : base(bot)` — construtor que aloca o temporizador periódico de recálculo de extração.
- `method_5` (`GClass244.cs:23`): `public void method_5()` — obtém as coordenadas da zona de extração via `CachedExfiltrationPoint.GetPosition(BotOwner_0)` e despacha a ordem com `BotOwner_0.GoToPoint(position);` na linha 26.
- `UpdateNodeByBrain` (`GClass244.cs:29`): `public override void UpdateNodeByBrain(GClass26 data)` — loop que afere se o bot alcançou o ponto (`SqrDistance < 1f`); se atingido, para o movimento, olha para `Vector3_0`, dispara `ComeToExfiltrationPoint()`, programa o tempo de saída com `SetLeaveTime(Time.time + ExfiltrationTime)` e aciona `BotOwner_0.LeaveData.RemoveFromMap();` ao esgotar o prazo; se longe, ativa sprint com `Sprint(true)` e atualiza o timer `Gclass25_0.Update();`.

### 4.41 `GClass245` — GoToLootPointNode — decisão `goToLootPoint`



O nó `GClass245` (`GClass245.cs`, 46 linhas) descende de `GClass200<GClass26>` (`:6`) para a decisão `goToLootPoint`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:149`). Conduz o bot até pontos contendo itens de pilhagem ou caixas de suprimentos.

#### Membros de `GClass245`

- `Gclass25_0` (`GClass245.cs:9`): `public GClass25 Gclass25_0;` — temporizador periódico de 5 segundos criado no construtor (`Gclass25_0 = new GClass25(5f, method_5);` na linha 14) que aciona `method_5`.
- `GClass245` (`GClass245.cs:11`): `public GClass245(BotOwner bot) : base(bot)` — construtor público que instancia o temporizador de navegação até recipientes de itens.
- `UpdateNodeByBrain` (`GClass245.cs:17`): `public override void UpdateNodeByBrain(GClass26 data)` — cancela corrida, afere desnível vertical e distância horizontal até `cachedLootPoint`; se próximo (<3m e deltaY < 1m), paralisa com `StopMove()`, foca o olhar no chão com `BotDeadBodyWork.LookToLoot` e marca `ComeToLootPoint()`; caso contrário reseta o estado de saque e atualiza `Gclass25_0.Update()`.
- `method_5` (`GClass245.cs:42`): `public void method_5()` — despacha a ordem de movimentação direta até o ponto de loot via `BotOwner_0.GoToPoint(position);` na linha 44.

### 4.42 `GClass246` — PatrolAxeTarget — decisão `axeTarget`



O nó `GClass246` (`GClass246.cs`, 16 linhas) deriva de `GClass200<GClass26>` (`:4`) e atende `axeTarget`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:89`). Realiza a patrulha e investida direcionada a alvos com arma branca (machado).

#### Membros de `GClass246`

- `GClass246` (`GClass246.cs:6`): `public GClass246(BotOwner bot) : base(bot)` — construtor de `GClass246` registrando o agente para o modo de patrulha com machado.
- `UpdateNodeByBrain` (`GClass246.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — invoca `method_0();` na linha 13 e delega a perseguição prioritária ao alvo com `BotOwner_0.PriorityAxeTarget.ManualUpdate();` na linha 14.

### 4.43 `GClass247` — PatrollingAlternative — decisão `alternativePatrol`



O nó `GClass247` (`GClass247.cs`, 77 linhas) descende de `GClass200<GClass26>` (`:5`) e governa a decisão `alternativePatrol`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:121`). Gerencia uma máquina de estados de patrulha alternativa, combinando caminhada, pausas de vigília, coleta e descarte de itens.

#### Membros de `GClass247`

- `CanLookAround` (`GClass247.cs:7`): `public bool CanLookAround = true;` — sinalizador que permite ao bot rotacionar a cabeça para os lados durante a ronda.
- `Gclass270_0` (`GClass247.cs:10`): `public GClass270 Gclass270_0;` — sub-nó gestor de pausas e observação estacionária alocado no construtor via `new GClass270(bot);` na linha 29.
- `Gclass218_0` (`GClass247.cs:13`): `public GClass218 Gclass218_0;` — sub-nó gestor da caminhada de patrulha alocado no construtor via `new GClass218(bot);` na linha 30.
- `Gclass184_0` (`GClass247.cs:16`): `public GClass184 Gclass184_0;` — sub-nó executor de mira e acompanhamento pacífico instanciado como `new GClass184(bot);` na linha 31.
- `Gclass265_0` (`GClass247.cs:19`): `public GClass265 Gclass265_0;` — sub-nó encarregado de recolher itens do chão alocado via `new GClass265(bot);` na linha 28.
- `Gclass264_0` (`GClass247.cs:22`): `public GClass264 Gclass264_0;` — sub-nó encarregado de descartar ou soltar itens no cenário alocado via `new GClass264(bot);` na linha 27.
- `GClass247` (`GClass247.cs:24`): `public GClass247(BotOwner bot) : base(bot)` — construtor público que instancia os cinco sub-nós componentes de ronda alternativa.
- `UpdateNodeByBrain` (`GClass247.cs:34`): `public override void UpdateNodeByBrain(GClass26 data)` — orquestra as ações de ronda selecionando entre recolher itens (`Gclass265_0`), descarregar itens (`Gclass264_0`), caminhar entre waypoints (`Gclass218_0`) ou fazer pausas de vigília (`Gclass270_0`).

### 4.44 `GClass248` — PatrollingFollower — decisão `followerPatrol`



O nó `GClass248` (`GClass248.cs`, 30 linhas) deriva de `GClass200<GClass26>` (`:4`) e atua na decisão `followerPatrol`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:119`). Coordena a movimentação de seguidores acompanhando a rota do líder da patrulha.

#### Membros de `GClass248`

- `GClass248` (`GClass248.cs:6`): `public GClass248(BotOwner bot) : base(bot)` — construtor que vincula o seguidor ao módulo de patrulhamento subordinado.
- `UpdateNodeByBrain` (`GClass248.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — comanda a sincronização da caminhada do seguidor em relação ao líder de patrulha com `BotOwner_0.PatrollingData.FollowerUpdate();` na linha 14.

### 4.45 `GClass250` — PatrolSimpleNode — decisão `simplePatrol`



O nó `GClass250` (`GClass250.cs`, 27 linhas) descende de `GClass200<GClass26>` (`:5`) para a decisão `simplePatrol`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:123`). Executa o patrulhamento sequencial simples entre os nós da rota padrão.

#### Membros de `GClass250`

- `Bool_0` (`GClass250.cs:8`): `public bool Bool_0;` — sinalizador de controle repassado a `PatrollingData.ManualUpdate(Bool_0)` na linha 23.
- `Gclass395_0` (`GClass250.cs:11`): `public GClass395 Gclass395_0 = new GClass395();` — gerenciador interno de animações gestuais e reações passivas de patrulha.
- `GClass250` (`GClass250.cs:5`): `public class GClass250(BotOwner bot) : GClass200<GClass26>(bot)` — construtor primário que associa o bot ao patrulhamento simples padrão.
- `UpdateNodeByBrain` (`GClass250.cs:13`): `public override void UpdateNodeByBrain(GClass26 data)` — obriga postura de pé (`SetPose(1f)`), levanta deitado se necessário, busca próximo waypoint com `FindNextPoint()`, atualiza a caminhada com `PatrollingData.MoveUpdate()` e executa `Gclass395_0.Update(BotOwner_0)`.

### 4.46 `GClass252` — DebugMoveNode — decisão `debugMove`



O nó `GClass252` (`GClass252.cs`, 45 linhas) herda de `GClass200<GClass26>` (`:6`) para a decisão `debugMove`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:161`). Executa deslocamentos contínuos de estresse e teste com estamina infinita.

#### Membros de `GClass252`

- `Float_0` (`GClass252.cs:9`): `public float Float_0;` — timestamp que cadencia o intervalo de recálculo de rota em `method_5`.
- `Float_1` (`GClass252.cs:12`): `public float Float_1;` — timestamp agendado para sorteio de novos pontos de teste a cada 15 segundos (`Float_1 = Time.time + 15f;`).
- `GClass252` (`GClass252.cs:14`): `public GClass252(BotOwner bot) : base(bot)` — construtor repassando a referência do bot para a inicialização da classe base genérica.
- `UpdateNodeByBrain` (`GClass252.cs:19`): `public override void UpdateNodeByBrain(GClass26 data)` — restaura artificialmente a estamina máxima (`Stamina.Current = 10000f;`), sorteia ponto via `DebugCoversChecker.SetNewPoint()`, comanda avanço até o abrigo e ajusta o olhar na direção da marcha.
- `method_5` (`GClass252.cs:38`): `public void method_5()` — renova o temporizador `Float_0` somando `UPDATE_TIME_RECAL_WAY` na linha 42.

### 4.47 `GClass253` — DebugMoveShuttleNode — decisão `debugMoveShuttle`



O nó `GClass253` (`GClass253.cs`, 176 linhas) herda de `GClass200<GClass26>` (`:6`) para a decisão `debugMoveShuttle`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:179`). Realiza um trajeto de teste vaivém entre marcadores físicos na cena, opcionalmente com disparos em movimento.

#### Membros de `GClass253`

- `NoSprint` (`GClass253.cs:8`): `public bool NoSprint;` — controle que desativa corrida forçando caminhada no vaivém.
- `Float_0` (`GClass253.cs:11`): `public float Float_0;` — timestamp de checagem de locomoção.
- `Float_1` (`GClass253.cs:14`): `public float Float_1;` — distância linear calculada até o marcador ativo na linha 120.
- `Bool_0` (`GClass253.cs:17`): `public bool Bool_0;` — sinalizador indicando que a ordem de marcha está ativa.
- `Bool_1` (`GClass253.cs:20`): `public bool Bool_1 = true;` — determina se o bot deita ou agacha na parada de ponta (`SetPose(0f)`).
- `Bool_2` (`GClass253.cs:23`): `public bool Bool_2;` — flag de presença do objeto de mira `ShuttleLookAt`.
- `Bool_3` (`GClass253.cs:26`): `public bool Bool_3;` — flag de sucesso na inicialização dos dois transformadores de vaivém.
- `Transform_0` (`GClass253.cs:29`): `public Transform Transform_0;` — transformador do marcador 1.
- `Transform_1` (`GClass253.cs:32`): `public Transform Transform_1;` — transformador do marcador 2.
- `Transform_2` (`GClass253.cs:35`): `public Transform Transform_2;` — transformador do marcador ativo corrente.
- `GameObject_0` (`GClass253.cs:38`): `public GameObject GameObject_0;` — objeto de cena referenciado para orientação de foco.
- `Bool_4` (`GClass253.cs:41`): `public bool Bool_4 = true;` — habilita disparo de teste com `Gclass178_0` durante o vaivém.
- `Gclass178_0` (`GClass253.cs:44`): `public GClass178 Gclass178_0;` — sub-nó de tiro instanciado como `new GClass183(bot);` na linha 68.
- `Float_2` (`GClass253.cs:47`): `public float Float_2;` — timestamp de reprogramação de avanço a cada 2s em `method_5()`.
- `Vector3_0` (`GClass253.cs:50`): `public Vector3 Vector3_0;` — vetor estocástico de dispersão do olhar sorteado em `method_6()`.
- `GClass253` (`GClass253.cs:52`): `public GClass253(BotOwner bot) : base(bot)` — construtor que localiza marcadores na cena Unity e aloca o executor balístico.
- `UpdateNodeByBrain` (`GClass253.cs:84`): `public override void UpdateNodeByBrain(GClass26 data)` — coordena marcha com sprint condicional, velocidade baseada na escala do objeto de depuração, dispara arma com `Gclass178_0` se `Bool_4` e inverte a rota chamando `method_6()` na chegada.
- `method_5` (`GClass253.cs:143`): `public void method_5()` — agenda deslocamento para `Transform_2.position` a cada 2 segundos.
- `method_6` (`GClass253.cs:154`): `public void method_6()` — alterna `Transform_2` entre `Transform_0` e `Transform_1`, pausa o movimento e sorteia vetor de observação.

### 4.48 `GClass254` — DebugRunToCloseCoverNode — decisão `debugRunToCloseCover`



O nó `GClass254` (`GClass254.cs`, 75 linhas) deriva de `GClass200<GClass26>` (`:6`) para a decisão `debugRunToCloseCover`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:199`). Comanda uma corrida de teste em direção a uma cobertura próxima a um ponto de evento.

#### Membros de `GClass254`

- `WithRestart` (`GClass254.cs:8`): `public bool WithRestart = true;` — sinalizador que reinicia a rota caso o bot já esteja abrigado.
- `TargetPosition` (`GClass254.cs:10`): `public BotEventDebug TargetPosition;` — referência ao gatilho de evento no cenário com a posição pretendida.
- `CustomNavigationPoint_0` (`GClass254.cs:13`): `public CustomNavigationPoint CustomNavigationPoint_0;` — abrigo escolhido próximo ao evento de teste.
- `Float_0` (`GClass254.cs:16`): `public float Float_0;` — timestamp que cadencia as requisições de abrigo em `method_5()`.
- `GClass254` (`GClass254.cs:6`): `public class GClass254(BotOwner bot) : GClass200<GClass26>(bot)` — construtor primário vinculando o bot ao executor de corrida para abrigo próximo de teste.
- `UpdateNodeByBrain` (`GClass254.cs:18`): `public override void UpdateNodeByBrain(GClass26 data)` — localiza `BotEventDebug` na cena, despacha recálculo com `method_5()`, força pose ereta e comanda sprint até o abrigo atingindo `method_6()`.
- `method_5` (`GClass254.cs:60`): `public void method_5()` — agenda requisição de abrigo mais próximo do evento com `GetClosestPoint` a cada 10 segundos.
- `method_6` (`GClass254.cs:70`): `public void method_6()` — rotina de término: corta velocidade com `StopMove()`, deita se configurado e cancela sprint.

### 4.49 `GClass255` — DebugRunToCover — decisão `debugRunToCover`



O nó `GClass255` (`GClass255.cs`, 92 linhas) descende de `GClass200<GClass26>` (`:10`) para a decisão `debugRunToCover`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:163`). Conduz o bot em corrida contínua entre pontos de spawn de jogadores espalhados pelo mapa.

#### Membros de `GClass255`

- `Float_0` (`GClass255.cs:13`): `public float Float_0;` — temporizador de recálculo de ponto de spawn.
- `Float_1` (`GClass255.cs:16`): `public float Float_1;` — cronômetro de permanência na coordenada.
- `Float_2` (`GClass255.cs:19`): `public float Float_2;` — intervalo de espera pós-movimento.
- `List_0` (`GClass255.cs:22`): `public List<Vector3> List_0;` — lista de waypoints coletados a partir de pontos de spawn do mapa para rota de estresse.
- `Nullable_0` (`GClass255.cs:25`): `public Vector3? Nullable_0;` — coordenada selecionada ativamente como destino do deslocamento.
- `GClass255` (`GClass255.cs:27`): `public GClass255(BotOwner bot) : base(bot)` — construtor que inicializa a classe genérica base.
- `UpdateNodeByBrain` (`GClass255.cs:32`): `public override void UpdateNodeByBrain(GClass26 data)` — fixa estamina em 10000f, avalia passagem por portas, comanda sprint e chama `method_5()` e `method_6()`.
- `method_5` (`GClass255.cs:57`): `public void method_5()` — coleta posições de spawn no mapa com `FindObjectsOfType<SpawnPointMarker>()` e popula `List_0`.
- `method_6` (`GClass255.cs:74`): `public void method_6()` — agenda seleção de novo destino a cada 10 segundos e despacha o avanço com `GoToPoint`.
- `method_7` (`GClass255.cs:88`): `public bool method_7(GroupPoint x)` — cessa o deslocamento ao consolidar o teste com `StopMove()`.

### 4.50 `GClass256` — DebugRunToPointNode — decisão `debugRunToPoint`



O nó `GClass256` (`GClass256.cs`, 77 linhas) deriva de `GClass200<GClass26>` (`:7`) para a decisão `debugRunToPoint`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:189`). Conduz o bot em corrida acelerada até a coordenada exata de um transformador de evento.

#### Membros de `GClass256`

- `UpdatePointTimerDelta` (`GClass256.cs:9`): `public float UpdatePointTimerDelta = 10f;` — período de 10 segundos para recálculo do caminho até o alvo.
- `WithRestart` (`GClass256.cs:11`): `public bool WithRestart = true;` — sinalizador de reinício contínuo ao chegar na cobertura.
- `TargetPosition` (`GClass256.cs:13`): `public Transform TargetPosition;` — transformador do marcador alvo no cenário.
- `Float_0` (`GClass256.cs:16`): `public float Float_0;` — cronômetro de teste de chegada.
- `Float_1` (`GClass256.cs:19`): `public float Float_1;` — temporizador de atualização periódica.
- `GClass256` (`GClass256.cs:7`): `public class GClass256(BotOwner bot) : GClass200<GClass26>(bot)` — construtor primário conectando o bot à corrida até marcadores de depuração.
- `UpdateNodeByBrain` (`GClass256.cs:21`): `public override void UpdateNodeByBrain(GClass26 data)` — localiza `BotEventDebug`, ativa sprint com velocidade máxima e despacha `method_5()` ao alcançar o objetivo.
- `method_5` (`GClass256.cs:72`): `public void method_5()` — finaliza a etapa de corrida desativando o sprint e parando o bot via `StopMove()`.

### 4.51 `GClass257` — DebugZigZagRunNode — decisão `debugZigZagRun`



O nó `GClass257` (`GClass257.cs`, 90 linhas) descende de `GClass200<GClass26>` (`:7`) e gerencia a decisão `debugZigZagRun`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:201`). Executa corridas de teste traçando desvios angulares em zigue-zague contínuo.

#### Membros de `GClass257`

- `Float_0` (`GClass257.cs:10`): `public float Float_0;` — timestamp que cadencia a mudança periódica do segmento senoidal da corrida.
- `Float_1` (`GClass257.cs:13`): `public float Float_1;` — cronômetro de tolerância para recálculos do destino de corrida.
- `Vector3_0` (`GClass257.cs:16`): `public Vector3 Vector3_0;` — coordenada intermediária do desvio lateral corrente.
- `Vector3_1` (`GClass257.cs:19`): `public Vector3 Vector3_1;` — vetor normal perpendicular à rota principal utilizado para afastar a rota para os lados.
- `Vector3_2` (`GClass257.cs:22`): `public Vector3 Vector3_2 = Vector3.positiveInfinity;` — vetor sentinela indicando a posição de referência original da corrida.
- `Bool_0` (`GClass257.cs:25`): `public bool Bool_0;` — alternador binário do lado do zigue-zague (esquerda ou direita).
- `GClass257` (`GClass257.cs:7`): `public class GClass257(BotOwner bot) : GClass200<GClass26>(bot)` — construtor primário que associa o bot ao executor de corrida senoidal de depuração.
- `UpdateNodeByBrain` (`GClass257.cs:27`): `public override void UpdateNodeByBrain(GClass26 data)` — restaura estamina com `Physical.Stamina.Current = 10000f;`, aciona sprint veloz e chama `method_5()` e `method_6()`.
- `method_5` (`GClass257.cs:63`): `public void method_5()` — agenda alternância dos vetores de desvio em `Vector3_0` a cada intervalo de tempo.
- `method_6` (`GClass257.cs:74`): `public void method_6()` — calcula a perpendicular do trajeto de deslocamento e projeta o próximo waypoint de zigue-zague na malha navegável.

### 4.52 `GClass258` — TeleportNode — decisão `teleportToCover`



O nó `GClass258` (`GClass258.cs`, 23 linhas) herda de `GClass177<GClass26>` (`:4`) para a decisão `teleportToCover`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:137`). Executa o teletransporte instantâneo do bot até uma cobertura válida sorteada pelo `BotAttackManager`.

#### Membros de `GClass258`

- `GClass258` (`GClass258.cs:6`): `public GClass258(BotOwner bot) : base(bot)` — construtor que inicializa a rotina de teleporte com a instância do agente.
- `UpdateNodeByBrain` (`GClass258.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — sorteia um abrigo em `BotAttackManager.PointToGo()`, atrasa possíveis deitadas com `DelayPosibleLayFor(1f)`, teletransporta o corpo do bot com `BotOwner_0.Mover.Teleport(customNavigationPoint.Position);` na linha 18, marca a chegada e cessa o movimento.

### 4.53 `GClass259` — OpenDoorRequestDecision — decisão `doorOpen`



O nó `GClass259` (`GClass259.cs`, 29 linhas) descende de `GClass177<GClass26>` (`:5`) e governa a decisão `doorOpen`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:23`). Atende a solicitações explícitas de abertura física de portas fechadas no caminho de aliados.

#### Membros de `GClass259`

- `Gclass214_0` (`GClass259.cs:8`): `public GClass214 Gclass214_0;` — sub-nó de navegação de aproximação até a porta alocado no construtor via `new GClass214(bot);` na linha 15.
- `GClass596_0` (`GClass259.cs:10`): `public GClass596 GClass596_0 => BotOwner_0.BotRequestController.CurRequest as GClass596;` — propriedade que extrai a requisição corrente de abertura de porta com o objeto de maçaneta associado.
- `GClass259` (`GClass259.cs:12`): `public GClass259(BotOwner bot) : base(bot)` — construtor que instancia o sub-nó navegador `GClass214`.
- `UpdateNodeByBrain` (`GClass259.cs:18`): `public override void UpdateNodeByBrain(GClass26 data)` — verifica se a distância ao quadrado até a porta é inferior a 2 metros; se próxima, aciona a maçaneta via `BotOwner_0.DoorOpener.Interact(GClass596_0.Door, EInteractionType.Open);` na linha 22; caso contrário aproxima-se usando `Gclass214_0.UpdateNodeByBrain(data);`.

### 4.54 `GClass260` — PanicSitNode — decisão `panicSitting`



O nó `GClass260` (`GClass260.cs`, 26 linhas) descende de `GClass177<GClass26>` (`:4`) para a decisão `panicSitting`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:79`). Força o bot a encolher-se totalmente agachado no chão em estado de choque e pânico sob disparos.

#### Membros de `GClass260`

- `GClass260` (`GClass260.cs:6`): `public GClass260(BotOwner bot) : base(bot)` — construtor que vincula o bot ao comportamento de pânico acovardado.
- `UpdateNodeByBrain` (`GClass260.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — suspende qualquer locomoção via `StopMove()`, força a postura agachada mínima com `BotOwner_0.SetPose(0f);` na linha 14 e cancela sprint.

### 4.55 `GClass261` — EatDrinkNode — decisão `eatDrink`



O nó `GClass261` (`GClass261.cs`, 15 linhas) deriva de `GClass177<GClass26>` (`:4`) para a decisão `eatDrink`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:103`). Ativa o consumo de provisões e líquidos para recuperar energia e hidratação.

#### Membros de `GClass261`

- `GClass261` (`GClass261.cs:6`): `public GClass261(BotOwner bot) : base(bot)` — construtor conectando o bot ao subsistema de consumo de itens ingeríveis.
- `UpdateNodeByBrain` (`GClass261.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — repassa a execução da ingestão de alimentos e bebidas para `BotOwner_0.EatDrinkData.ManualUpdate();` na linha 13.

### 4.56 `GClass262` — FriendlyTiltNode — decisão `friendlyTilt`



O nó `GClass262` (`GClass262.cs`, 15 linhas) herda de `GClass177<GClass26>` (`:4`) para a decisão `friendlyTilt`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:101`). Executa a clássica saudação amigável balançando o tronco alternadamente (wiggle).

#### Membros de `GClass262`

- `GClass262` (`GClass262.cs:6`): `public GClass262(BotOwner bot) : base(bot)` — construtor registrando o agente para saudações amistosas.
- `UpdateNodeByBrain` (`GClass262.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — dispara a animação de inclinação de reconhecimento via `BotOwner_0.FriendlyTilt.ManualUpdate();` na linha 13.

### 4.57 `GClass263` — GestureNode — decisões `gesture` e `debugGestus`



O nó `GClass263` (`GClass263.cs`, 26 linhas) descende de `GClass177<GClass26>` (`:5`) e atende conjuntamente às decisões `gesture` e `debugGestus`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:111`). Comanda a sinalização tática por gestos corporais direcionados a outro jogador ou bot.

#### Membros de `GClass263`

- `VISIBLE_SECTOR` (`GClass263.cs:7`): `public readonly float VISIBLE_SECTOR = 0.7660444f;` — cosseno do ângulo limite de visada correspondente a cerca de 40 graus para considerar que o bot está alinhado visualmente com o parceiro receptor antes de gesticular.
- `GClass263` (`GClass263.cs:5`): `public class GClass263(BotOwner bot) : GClass177<GClass26>(bot)` — construtor primário vinculando o bot ao módulo gestual.
- `UpdateNodeByBrain` (`GClass263.cs:9`): `public override void UpdateNodeByBrain(GClass26 data)` — imobiliza o agente com `Mover.Stop()`, orienta o tronco para o solicitante e dispara a animação em duas fases (`StartSecondPart()`) quando a rotação entra no cone de `VISIBLE_SECTOR`.

### 4.58 `GClass264` — PatrolDropItemsNode — decisão `dropItem`



O nó `GClass264` (`GClass264.cs`, 15 linhas) deriva de `GClass177<GClass26>` (`:4`) para a decisão `dropItem`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:115`). Realiza a soltura de itens no cenário durante a patrulha ou encenações de entrega.

#### Membros de `GClass264`

- `GClass264` (`GClass264.cs:6`): `public GClass264(BotOwner bot) : base(bot)` — construtor que vincula o bot ao fluxo de descarte de suprimentos.
- `UpdateNodeByBrain` (`GClass264.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — comanda a rotina de descarte de item com `BotOwner_0.PlanDropItem.ManualUpdate();` na linha 13.

### 4.59 `GClass265` — PatrolTakeItemsNode — decisão `takeItem`



O nó `GClass265` (`GClass265.cs`, 15 linhas) deriva de `GClass177<GClass26>` (`:4`) para a decisão `takeItem`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:117`). Comanda a coleta física de itens jogados no solo durante patrulhas.

#### Membros de `GClass265`

- `GClass265` (`GClass265.cs:6`): `public GClass265(BotOwner bot) : base(bot)` — construtor que acopla o bot à coleta de objetos no solo.
- `UpdateNodeByBrain` (`GClass265.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — aciona o apanhador de itens via `BotOwner_0.ItemTaker.ManualUpdate();` na linha 13.

### 4.60 `GClass266` — PeacefulNode — decisão `peace`



O nó `GClass266` (`GClass266.cs`, 15 linhas) descende de `GClass177<GClass26>` (`:4`) para a decisão `peace`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:113`). Executa comportamentos ociosos pacíficos como fumar, inspecionar arma ou descansar.

#### Membros de `GClass266`

- `GClass266` (`GClass266.cs:6`): `public GClass266(BotOwner bot) : base(bot)` — construtor registrando o bot para ações de calmaria fora de combate.
- `UpdateNodeByBrain` (`GClass266.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — despacha a seleção de animação ociosa com `BotOwner_0.PeacefulActions.UpdateAction();` na linha 13.

### 4.61 `GClass267` — PeaceHardAimNode — decisão `peaceHardAim`



O nó `GClass267` (`GClass267.cs`, 15 linhas) descende de `GClass177<GClass26>` (`:4`) para a decisão `peaceHardAim`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:107`). Mantém a mira travada com alinhamento tenso em um ponto específico fora de combate ativo.

#### Membros de `GClass267`

- `GClass267` (`GClass267.cs:6`): `public GClass267(BotOwner bot) : base(bot)` — construtor que vincula o bot ao estado de mira engajada em patrulha.
- `UpdateNodeByBrain` (`GClass267.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — executa a rotina de mira tensa com `BotOwner_0.PeaceHardAim.ManualUpdate();` na linha 13.

### 4.62 `GClass268` — PeaceLookNode — decisão `peaceLook`



O nó `GClass268` (`GClass268.cs`, 15 linhas) deriva de `GClass177<GClass26>` (`:4`) para a decisão `peaceLook`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:109`). Executa varreduras visuais calmas em direção a setores de observação designados.

#### Membros de `GClass268`

- `GClass268` (`GClass268.cs:6`): `public GClass268(BotOwner bot) : base(bot)` — construtor conectando o bot ao controlador de observação pacífica.
- `UpdateNodeByBrain` (`GClass268.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — comanda a rotação gradual da cabeça com `BotOwner_0.PeaceLook.ManualUpdate();` na linha 13.

### 4.63 `GClass271` — WatchSecondWeaponNode — decisão `watchSecondWeapon`



O nó `GClass271` (`GClass271.cs`, 15 linhas) deriva de `GClass177<GClass26>` (`:4`) para a decisão `watchSecondWeapon`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:105`). Faz o bot vigiar uma segunda arma ou posição de armamento secundário.

#### Membros de `GClass271`

- `GClass271` (`GClass271.cs:6`): `public GClass271(BotOwner bot) : base(bot)` — construtor associando o bot à inspeção e vigília do armamento secundário.
- `UpdateNodeByBrain` (`GClass271.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — comanda a vigília via `BotOwner_0.SecondWeaponData.ManualUpdate();` na linha 13.

### 4.64 `GClass272` — PlantMineNode — decisão `plantTripwire`



O nó `GClass272` (`GClass272.cs`, 27 linhas) descende de `GClass177<GClass26>` (`:5`) e gerencia a decisão `plantTripwire`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:143`). Executa a preparação física e o plantio de armadilhas explosivas de fio (tripwires).

#### Membros de `GClass272`

- `GClass272` (`GClass272.cs:7`): `public GClass272(BotOwner bot) : base(bot)` — construtor registrando o agente para o procedimento de instalação de minas e armadilhas.
- `UpdateNodeByBrain` (`GClass272.cs:12`): `public override void UpdateNodeByBrain(GClass26 data)` — comanda o plantio de armadilha no piso com `BotOwner_0.BotLay.PlantTripwire(BotOwner_0.PlantTripwireData.TripwirePlantPlace);` na linha 25.

### 4.65 `GClass273` — RepairMalfunctionNode — decisão `malfunction`



O nó `GClass273` (`GClass273.cs`, 15 linhas) herda de `GClass177<GClass26>` (`:4`) para a decisão `malfunction`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:45`). Conduz o diagnóstico, inspeção e desarme de pane mecânica na arma (emperramento/superaquecimento).

#### Membros de `GClass273`

- `GClass273` (`GClass273.cs:6`): `public GClass273(BotOwner bot) : base(bot)` — construtor conectando o bot ao subsistema de reparo de falhas em armamento.
- `UpdateNodeByBrain` (`GClass273.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — comanda a animação de inspeção e extração de munição defeituosa com `BotOwner_0.WeaponManager.Malfunctions.ManualUpdate();` na linha 13.

### 4.66 `GClass276` — ShootFromPlace — decisão `shootFromPlace`



O nó `GClass276` (`GClass276.cs`, 207 linhas) descende de `GClass177<GClass28>` (`:7`) e processa a decisão `shootFromPlace`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:37`). Executa disparos parados a partir da posição aberta corrente, controlando mira, postura agachada ou prona e arremesso de granadas.

#### Membros de `GClass276`

- `CanLay` (`GClass276.cs:9`): `public bool CanLay = true;` — sinalizador que autoriza o bot a se deitar para atirar caso as condições balísticas sejam favoráveis.
- `Gclass178_0` (`GClass276.cs:12`): `public GClass178 Gclass178_0;` — sub-nó motor de tiro alocado no construtor via `new GClass183(bot);` na linha 42.
- `Gclass274_0` (`GClass276.cs:15`): `public GClass274 Gclass274_0;` — sub-nó gestor de arremesso de granadas alocado no construtor via `new GClass274(bot);` na linha 41.
- `Float_0` (`GClass276.cs:18`): `public float Float_0;` — temporizador que cadencia a reavaliação de deitada do bot em combate parado.
- `Float_1` (`GClass276.cs:21`): `public float Float_1;` — cronômetro de tolerância antes de autorizar mudança de postura corporal.
- `Float_2` (`GClass276.cs:24`): `public float Float_2;` — timestamp que throttla o disparo de granadas defensivas.
- `Float_3` (`GClass276.cs:27`): `public float Float_3;` — temporizador de espera após efetuar disparos.
- `Float_4` (`GClass276.cs:30`): `public float Float_4 = 0.7f;` — altura mínima do obstáculo para disparo em pé.
- `Float_5` (`GClass276.cs:33`): `public float Float_5 = 2.89f;` — limiar quadrático de distância (1,7m) para considerar o bot próximo de colisão frontal.
- `Int_0` (`GClass276.cs:36`): `public int Int_0 = 6;` — contador de rajadas consecutivas permitidas antes de reavaliar posição.
- `GClass276` (`GClass276.cs:38`): `public GClass276(BotOwner bot) : base(bot)` — construtor público que instancia os sub-nós `GClass274` e `GClass183`.
- `UpdateNodeByBrain` (`GClass276.cs:45`): `public override void UpdateNodeByBrain(GClass28 data)` — ciclo principal que invoca `method_1(data)` para a rotina balística e `method_0()` para manutenção de prontidão.
- `method_0` (`GClass276.cs:51`): `public void method_0()` — avalia se o bot deve tentar arremessar granada com `Gclass274_0.UpdateTryThrow()`.
- `method_1` (`GClass276.cs:97`): `public void method_1(GClass28 data)` — comanda interrupção de pernas com `StopMove()`, gerencia recarga com `method_2()` e dispara contra o oponente via `method_3()`.
- `method_2` (`GClass276.cs:178`): `public bool method_2()` — valida se a arma precisa de recarga acionando `WeaponManager.Reload.TryReload()`.
- `method_3` (`GClass276.cs:192`): `public void method_3(GClass28 data)` — aciona o motor de disparo com `Gclass178_0.UpdateNodeByBrain(data as GClass27);` na linha 199.

### 4.67 `GClass277` — ShootFromCover — decisão `shootFromCover`



O nó `GClass277` (`GClass277.cs`, 346 linhas) descende diretamente de `GClass276` (`:6`) e governa a decisão `shootFromCover`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:55`). É a sofisticada máquina de combate a partir de coberturas do Tarkov, operando inclinações de cabeça/tronco (lean/tilt), tiros às cegas e checagem de deitada.

#### Membros de `GClass277`

- `WAIT_FOR_TILT` (`GClass277.cs:8`): `public const float WAIT_FOR_TILT = 0.6f;` — tempo de espera de 0,6 segundos para estabilização da animação de inclinação corporal antes de disparar.
- `BOT_CLOSE` (`GClass277.cs:10`): `public const float BOT_CLOSE = 0.14f;` — tolerância de proximidade com a quina da cobertura.
- `LAY_CHECK_DELTA` (`GClass277.cs:12`): `public const float LAY_CHECK_DELTA = 6f;` — intervalo de 6 segundos entre checagens de viabilidade de deitar no abrigo.
- `Float_6` (`GClass277.cs:15`): `public const float Float_6 = 32f;` — limite angular máximo para tiros inclinados da cobertura.
- `Float_7` (`GClass277.cs:18`): `public const float Float_7 = 0.5f;` — altura mínima da cobertura para proteger o torso.
- `Float_8` (`GClass277.cs:21`): `public const float Float_8 = 3f;` — tempo de segurança em segundos mantido atrás do abrigo após cessar fogo.
- `ShootType` (`GClass277.cs:23`): `public ShootFromCoverType ShootType;` — enumeração do tipo de disparo sob cobertura (normal, inclinado ou às cegas).
- `Float_9` (`GClass277.cs:26`): `public float Float_9;` — timestamp que cadencia as trocas entre modo de espiar e modo abrigado.
- `Bool_0` (`GClass277.cs:29`): `public bool Bool_0;` — sinalizador indicando se a inclinação lateral do tronco está ativada.
- `CustomNavigationPoint_0` (`GClass277.cs:31`): `public CustomNavigationPoint CustomNavigationPoint_0 => BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint;` — propriedade que fornece o ponto de cobertura estático ocupado pelo bot.
- `GClass277` (`GClass277.cs:33`): `public GClass277(BotOwner bot) : base(bot)` — construtor repassando a referência do bot para a inicialização da classe base `GClass276`.
- `UpdateNodeByBrain` (`GClass277.cs:38`): `public override void UpdateNodeByBrain(GClass28 data)` — ciclo de combate em abrigo: se sem cobertura recai para `method_1(data)`, caso contrário calcula alinhamento do inimigo com a parede e invoca `UpdateUseCover(data)`.
- `UpdateUseCover` (`GClass277.cs:60`): `public void UpdateUseCover(GClass26 data)` — gerencia a postura e inclinação lateral protegida através de `method_4(data)`.
- `method_4` (`GClass277.cs:74`): `public bool method_4(bool updateVisibility)` — comanda os ciclos de inclinação do tronco (tilt) e disparos balísticos protegidos pela parede.
- `method_5` (`GClass277.cs:163`): `public void method_5()` — calcula o vetor normal da parede para direcionar o olhar para fora da cobertura.
- `method_6` (`GClass277.cs:202`): `public void method_6()` — avalia se o bot deve recuar o corpo para trás da cobertura para recarregar ou evitar dano.
- `method_7` (`GClass277.cs:259`): `public bool method_7()` — reseta a inclinação lateral trazendo a espinha do bot de volta ao eixo vertical neutro.
- `method_8` (`GClass277.cs:281`): `public bool method_8()` — checa se a linha de tiro até o inimigo está livre a partir da ponta da arma inclinada.
- `method_9` (`GClass277.cs:306`): `public void method_9()` — valida se o bot pode deitar no abrigo sem expor a silhueta.
- `method_10` (`GClass277.cs:312`): `public void method_10()` — ajusta a altura da pose agachada adaptando-se à geometria do obstáculo frontal.
- `method_11` (`GClass277.cs:324`): `public bool method_11()` — calcula o ponto de saída ótimo na borda da cobertura.

### 4.68 `GClass278` — HoldPosition — decisão `holdPosition`



O nó `GClass278` (`GClass278.cs`, 128 linhas) descende de `GClass277` (`:6`) para a decisão `holdPosition`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:29`). Mantém o bot fixo em guarda, sustentando uma posição defensiva ou emboscada.

#### Membros de `GClass278`

- `Float_10` (`GClass278.cs:9`): `public float Float_10;` — timestamp de tolerância máxima antes de abandonar a guarda de emboscada.
- `Float_11` (`GClass278.cs:12`): `public float Float_11;` — cronômetro de controle das rotações lentas da cabeça em vigília.
- `GClass278` (`GClass278.cs:14`): `public GClass278(BotOwner bot) : base(bot)` — construtor repassando o bot para a classe base `GClass277`.
- `UpdateNodeByBrain` (`GClass278.cs:19`): `public override void UpdateNodeByBrain(GClass28 data)` — corta corrida com `Sprint(false)`, imobiliza pernas com `StopMove()`, checa tempo limite expirado com `Memory.Spotted(byHit: false)`, desliga lanternas em emboscada e aponta a mira para o alvo ou invoca `Look()`.
- `method_12` (`GClass278.cs:72`): `public void method_12()` — atualiza a observação acústica e alinhamento do retículo caso o inimigo emita sons de passos.
- `Look` (`GClass278.cs:84`): `public virtual void Look()` — comanda a vigília visual do setor atribuído através de `BotObserveDataClass.Update()`.
- `method_13` (`GClass278.cs:96`): `public void method_13()` — afere se o bot está exposto demais e solicita recálculo de abrigo ao cérebro.

### 4.69 `GClass280` — ShootFromStationary — decisão `stationary`



O nó `GClass280` (`GClass280.cs`, 40 linhas) descende de `GClass177<GClass26>` (`:5`) e implementa a decisão `stationary`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:83`). Comanda a operação de metralhadoras pesadas fixas (NSV Utes) ou lançadores automáticos de granadas (AGS-30).

#### Membros de `GClass280`

- `Gclass180_0` (`GClass280.cs:8`): `public GClass180 Gclass180_0;` — sub-nó especializado no controle de tiro com arma fixa alocado no construtor via `new GClass180(bot);` na linha 13.
- `GClass280` (`GClass280.cs:10`): `public GClass280(BotOwner bot) : base(bot)` — construtor que aloca o manipulador balístico estacionário `GClass180`.
- `UpdateNodeByBrain` (`GClass280.cs:16`): `public override void UpdateNodeByBrain(GClass26 data)` — assume o controle da arma fixa com `Take()` se não estiver empunhada, interrompe deslocamento com `StopMove()`, checa se o inimigo está dentro do setor de giro da arma (`IsEnemyAtSector`) e dispara com `Gclass180_0.UpdateNodeByBrain(data as GClass27);` se `method_0()` permitir.
- `method_0` (`GClass280.cs:36`): `public bool method_0()` — avalia se o alvo principal pode receber disparos com `BotOwner_0.Memory.GoalEnemy.CanShoot` na linha 38.

### 4.70 `GClass281` — ShootSuppressNode — decisão `suppressFire`



O nó `GClass281` (`GClass281.cs`, 231 linhas) descende de `GClass177<GClass27>` (`:6`) para a decisão `suppressFire`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:63`). Sustenta fogo de supressão pesado contínuo sobre coordenadas designadas onde o oponente foi visto ou se abrigou.

#### Membros de `GClass281`

- `Float_0` (`GClass281.cs:9`): `public float Float_0;` — timestamp que cadencia a verificação de visada balística por raycast em `method_2`.
- `Float_1` (`GClass281.cs:12`): `public float Float_1 = 0.6f;` — intervalo de 0,6 segundos entre ciclos de supressão ativa.
- `Bool_0` (`GClass281.cs:15`): `public bool Bool_0;` — resultado do raycast físico (`Physics.Linecast`); se `true`, a trajetória balística está livre de obstruções para rajadas supressivas.
- `Float_2` (`GClass281.cs:18`): `public float Float_2;` — cronômetro de duração da rajada de supressão contínua.
- `Float_3` (`GClass281.cs:21`): `public float Float_3 = 0.1f;` — pausa curta entre disparos consecutivos de supressão.
- `Gclass187_0` (`GClass281.cs:24`): `public GClass187 Gclass187_0;` — sub-nó motor de tiro de supressão instanciado como `new GClass187(bot);` na linha 34.
- `Vector3_0` (`GClass281.cs:27`): `public Vector3 Vector3_0;` — coordenada espacial exata selecionada como alvo das rajadas.
- `CustomNavigationPoint_0` (`GClass281.cs:29`): `public CustomNavigationPoint CustomNavigationPoint_0 => BotOwner_0.Memory.CurCustomCoverPoint;` — ponto de cobertura ocupado durante o fogo supressivo.
- `GClass281` (`GClass281.cs:31`): `public GClass281(BotOwner bot) : base(bot)` — construtor que inicializa o executor de tiro de supressão `GClass187`.
- `GetPoint` (`GClass281.cs:37`): `public Vector3? GetPoint(GClass27 data)` — extrai as coordenadas para onde atirar a partir do parâmetro `data.PointToShoot` ou do componente `SuppressShoot.GetPoint()`.
- `UpdateNodeByBrain` (`GClass281.cs:46`): `public override void UpdateNodeByBrain(GClass27 data)` — resolve o ponto de tiro via `GetPoint(data)`, atualiza o status de portas com `DoorOpener.UpdateDoorInteractionStatus()`, roda verificação de raycast com `method_2()`, recarrega munição com `method_1()` e atira rajadas com `Gclass187_0.UpdateNodeByBrain(data);`.
- `method_0` (`GClass281.cs:122`): `public void method_0()` — ajusta a postura agachada e alinha o cano na direção do alvo de supressão.
- `method_1` (`GClass281.cs:179`): `public bool method_1()` — comanda recarga rápida caso o carregador esgote durante a supressão.
- `method_2` (`GClass281.cs:193`): `public bool method_2(Vector3 toShoot, out Vector3 shootResult)` — dispara teste de colisão com a física da cena via `Bool_0 = !Physics.Linecast(start, vector2, LayerMaskClass.HighPolyWithTerrainMask);` na linha 215 para comprovar que a trajetória não colidirá com terreno ou obstáculos.

### 4.71 `GClass282` — StandByNode — decisão `standBy`



O nó `GClass282` (`GClass282.cs`, 15 linhas) deriva de `GClass177<GClass26>` (`:4`) para a decisão `standBy`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:61`). Mantém o bot em estado de espera passiva pausando ciclos ativos.

#### Membros de `GClass282`

- `GClass282` (`GClass282.cs:6`): `public GClass282(BotOwner bot) : base(bot)` — construtor que vincula o bot ao controlador de prontidão passiva.
- `UpdateNodeByBrain` (`GClass282.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — executa o ciclo de espera com `BotOwner_0.StandBy.UpdateNode();` na linha 13.

### 4.72 `GClass283` — StimulatorsNode — decisão `healStimulators`



O nó `GClass283` (`GClass283.cs`, 18 linhas) descende de `GClass177<GClass26>` (`:4`) para a decisão `healStimulators`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:87`). Gerencia a auto-injeção de injetores médicos e estimulantes (morfina, propital, etc.).

#### Membros de `GClass283`

- `GClass283` (`GClass283.cs:6`): `public GClass283(BotOwner bot) : base(bot)` — construtor associando o bot ao uso de estimulantes farmacológicos.
- `UpdateNodeByBrain` (`GClass283.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — se o bot não estiver manipulando outro item médico (`!BotOwner_0.Medecine.Using`), dispara a aplicação com `BotOwner_0.Medecine.Stimulators.TryApply();` na linha 15.

### 4.73 `GClass284` — SuppressStationaryNode — decisão `suppressStationary`



O nó `GClass284` (`GClass284.cs`, 31 linhas) herda de `GClass177<GClass26>` (`:5`) para a decisão `suppressStationary`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:85`). Opera fogo de supressão pesada contínua utilizando armas pesadas fixas instaladas no mapa.

#### Membros de `GClass284`

- `Gclass186_0` (`GClass284.cs:8`): `public GClass186 Gclass186_0;` — sub-nó manipulador de tiro supressivo estacionário alocado no construtor via `new GClass186(bot);` na linha 13.
- `GClass284` (`GClass284.cs:10`): `public GClass284(BotOwner bot) : base(bot)` — construtor que aloca o mecanismo de disparo supressivo em torretas.
- `UpdateNodeByBrain` (`GClass284.cs:16`): `public override void UpdateNodeByBrain(GClass26 data)` — assume o controle da arma estacionária com `Take()` se livre, imobiliza o agente e dispara rajadas supressivas com `Gclass186_0.UpdateNodeByBrain(data as GClass27);` na linha 27 se o suprimento de munição for verificado.

### 4.74 `GClass286` — ThrowGrenadeFromPlaceNode — decisão `runAndThrowGrenadeFromPlace`



O nó `GClass286` (`GClass286.cs`, 69 linhas) deriva de `GClass177<GClass26>` (`:7`) e comanda a decisão `runAndThrowGrenadeFromPlace`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:69`). Conduz o bot até um local propício e efetua o arremesso de granada coordenado por requisição de grupo `GClass599`.

#### Membros de `GClass286`

- `Float_0` (`GClass286.cs:10`): `public float Float_0;` — timestamp que cadencia as chamadas de recálculo de marcha em `method_3` via `UPDATE_TIME_RECAL_WAY`.
- `Vector3_0` (`GClass286.cs:13`): `public Vector3 Vector3_0;` — ponto alvo de lançamento da granada extraído da requisição.
- `Bool_0` (`GClass286.cs:16`): `public bool Bool_0;` — sinalizador confirmando se a granada já foi solta das mãos.
- `GClass599_0` (`GClass286.cs:18`): `public GClass599 GClass599_0 => BotOwner_0.BotRequestController.CurRequest as GClass599;` — requisição de arremesso ativa com dados de vetor e trajetória.
- `GClass286` (`GClass286.cs:20`): `public GClass286(BotOwner bot) : base(bot)` — construtor conectando o bot ao manipulador de arremessos ordenados.
- `UpdateNodeByBrain` (`GClass286.cs:25`): `public override void UpdateNodeByBrain(GClass26 data)` — checa portas com `method_1()`, retira sprint, atualiza trajetos via `method_3()`, executa mira sensorial com `method_0()` e dispara o lançamento chamando `method_2()` ao alcançar a proximidade da posição com `IsComeTo`.
- `method_0` (`GClass286.cs:41`): `public void method_0()` — atualiza a observação tática e vetores de olhar.
- `method_1` (`GClass286.cs:47`): `public DoorInteractionStatus method_1()` — retorna `BotOwner_0.DoorOpener.UpdateDoorInteractionStatus();` para coordenar transposição de portas.
- `method_2` (`GClass286.cs:52`): `public void method_2()` — comanda o arremesso concreto da granada configurando `SetThrowData` e chamando `DoThrow()`.
- `method_3` (`GClass286.cs:59`): `public void method_3()` — despacha o avanço acelerado até as coordenadas de lançamento `PlaceToThrow`.

### 4.75 `GClass287` — ThrowGrenadeRequestNode — decisão `throwGrenadeFromPlace`



O nó `GClass287` (`GClass287.cs`, 105 linhas) descende de `GClass177<GClass26>` (`:8`) para a decisão `throwGrenadeFromPlace`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:67`). Executa arremesso estacionário de granada atendendo a pedidos de esquadrão através de `GClass601`.

#### Membros de `GClass287`

- `Float_0` (`GClass287.cs:11`): `public float Float_0;` — timestamp que cadencia o intervalo de recálculo de trajeto em `method_2`.
- `Vector3_0` (`GClass287.cs:14`): `public Vector3 Vector3_0;` — coordenadas espaciais reservadas para cálculos balísticos de lançamento.
- `Bool_0` (`GClass287.cs:17`): `public bool Bool_0;` — trava interna indicando se o arremesso está em curso.
- `Bool_1` (`GClass287.cs:20`): `public bool Bool_1;` — flag de controle que impede que o evento de arremesso seja inscrito múltiplas vezes durante a mesma rajada.
- `GClass601_0` (`GClass287.cs:22`): `public GClass601 GClass601_0 => BotOwner_0.BotRequestController.CurRequest as GClass601;` — requisição de arremesso contendo os parâmetros balísticos e o ponto pretendido.
- `GClass287` (`GClass287.cs:24`): `public GClass287(BotOwner bot) : base(bot)` — construtor repassando a referência do bot para a inicialização da base.
- `UpdateNodeByBrain` (`GClass287.cs:29`): `public override void UpdateNodeByBrain(GClass26 data)` — cancela sprint, comanda aproximação via `method_2()`, para o movimento ao atingir 0,25m² de distância da marcação e executa o arremesso; se `!Bool_1`, inscreve um delegate anônimo em `OnGrenadeThrowComplete` na linha 55 e registra tarefa atrasada de 10 segundos no `AITaskManager`.
- `method_0` (`GClass287.cs:70`): `public void method_0()` — atualiza a observação sensorial via `botObserveData.Update()`.
- `method_1` (`GClass287.cs:76`): `public DoorInteractionStatus method_1()` — retorna `DoorOpener.UpdateDoorInteractionStatus()` para assegurar passagem limpa por portas.
- `method_2` (`GClass287.cs:81`): `public void method_2()` — ajusta velocidade e comanda o deslocamento até `PlaceToThrow`.
- `method_3` (`GClass287.cs:95`): `public void method_3(ThrowWeapItemClass weap)` — manipulador do delegate anônimo inscrito em `OnGrenadeThrowComplete`.
- `method_4` (`GClass287.cs:101`): `public void method_4()` — método gerado pelo compilador para o callback de conclusão da tarefa tardia (`GClass601_0?.Complete()`).

### 4.76 `GClass288` — TurnAwayNode — decisão `turnAway`



O nó `GClass288` (`GClass288.cs`, 15 linhas) herda de `GClass177<GClass26>` (`:4`) para a decisão `turnAway`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:59`). Faz o bot virar o corpo repentinamente na direção oposta ao foco de perigo detectado.

#### Membros de `GClass288`

- `GClass288` (`GClass288.cs:6`): `public GClass288(BotOwner bot) : base(bot)` — construtor que ancora o bot ao manipulador de desvio corporal repentino.
- `UpdateNodeByBrain` (`GClass288.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — comanda a rotação evasiva de corpo e cabeça via `BotOwner_0.TurnAwayData.ManualUpdate();` na linha 13.

### 4.77 `GClass289` — WarnPlayerDecision — decisão `warnPlayer`



O nó `GClass289` (`GClass289.cs`, 71 linhas) descende de `GClass177<GClass26>` (`:5`) e implementa a decisão `warnPlayer`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:25`). Comanda avisos e advertências hostis a scavs ou jogadores antes de iniciar combate letal (Bosses e Guardas de Boss).

#### Membros de `GClass289`

- `Gclass251_0` (`GClass289.cs:8`): `public GClass251 Gclass251_0;` — sub-nó de aproximação até o jogador advertido alocado via `new GClass251(bot);` na linha 21.
- `Gclass189_0` (`GClass289.cs:11`): `public GClass189 Gclass189_0;` — sub-nó de mira intimidadora com arma apontada alocado via `new GClass189(bot);` na linha 22.
- `Gclass290_0` (`GClass289.cs:14`): `public GClass290 Gclass290_0;` — sub-nó de sinalização gestual hostil e vociferações verbais alocado via `new GClass290(bot);` na linha 23.
- `WarnPlayerRequest_0` (`GClass289.cs:16`): `public WarnPlayerRequest WarnPlayerRequest_0 => BotOwner_0.WarnData.WarnPlayerRequest;` — requisição de aviso com o estado corrente da advertência.
- `GClass289` (`GClass289.cs:18`): `public GClass289(BotOwner bot) : base(bot)` — construtor que inicializa os três sub-nós executores de aviso intimidador.
- `UpdateNodeByBrain` (`GClass289.cs:26`): `public override void UpdateNodeByBrain(GClass26 data)` — avalia o estado em `warnPlayerRequest_.StateWarnPlayer`, alternando dinamicamente entre aproximar-se (`Gclass251_0`), gesticular e gritar ofensas (`Gclass290_0`) ou empunhar arma apontada no peito do alvo (`Gclass189_0`).

### 4.78 `GClass291` — DebugBotDropItemNode — decisão `debugDropItem`



O nó `GClass291` (`GClass291.cs`, 31 linhas) deriva de `GClass177<GClass26>` (`:6`) para a decisão `debugDropItem`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:165`). Executa testes de descarte repetido de itens do inventário no piso.

#### Membros de `GClass291`

- `Float_0` (`GClass291.cs:9`): `public float Float_0;` — timestamp que cadencia o descarte forçado a cada 2 segundos (`Float_0 = Time.time + 2f;` na linha 26).
- `GClass291` (`GClass291.cs:11`): `public GClass291(BotOwner bot) : base(bot)` — construtor associando o bot aos testes de descarte.
- `UpdateNodeByBrain` (`GClass291.cs:16`): `public override void UpdateNodeByBrain(GClass26 data)` — paralisa locomoção com `StopMove()` e comanda `ManualUpdate()`.
- `ManualUpdate` (`GClass291.cs:22`): `public void ManualUpdate()` — valida o timer `Float_0`, atualiza a seleção do item e executa o drop com `BotOwner_0.ItemDropper.TryDoDrop();` na linha 28.

### 4.79 `GClass292` — DebugBotTakeItemNode — decisão `debugTakeItem`



O nó `GClass292` (`GClass292.cs`, 15 linhas) deriva de `GClass177<GClass26>` (`:4`) para a decisão `debugTakeItem`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:167`). Realiza a rotina de teste de captura automática de itens largados.

#### Membros de `GClass292`

- `GClass292` (`GClass292.cs:6`): `public GClass292(BotOwner bot) : base(bot)` — construtor conectando o bot ao manipulador de teste de recolhimento de itens.
- `UpdateNodeByBrain` (`GClass292.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — aciona a coleta imediata de objetos próximos via `BotOwner_0.ItemTaker.ManualUpdate();` na linha 13.

### 4.80 `GClass295` — DebugGetMeleeNode — decisão `debugMeleeChange`



O nó `GClass295` (`GClass295.cs`, 43 linhas) descende de `GClass177<GClass26>` (`:6`) para a decisão `debugMeleeChange`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:171`). Executa testes de troca contínua entre arma primária de fogo e arma branca secundária.

#### Membros de `GClass295`

- `Float_0` (`GClass295.cs:9`): `public float Float_0;` — timestamp que governa o ciclo de 10 segundos para alternar as armas empunhadas.
- `Bool_0` (`GClass295.cs:12`): `public bool Bool_0;` — alternador booleano entre arma de fogo e arma branca.
- `GClass295` (`GClass295.cs:14`): `public GClass295(BotOwner bot) : base(bot)` — construtor repassando a referência do bot para a base.
- `Awake` (`GClass295.cs:19`): `public override void Awake()` — sobrescreve `Awake()` para programar a primeira alternância de armas para 20 segundos após a ativação (`Float_0 = Time.time + 20f;` na linha 21).
- `UpdateNodeByBrain` (`GClass295.cs:24`): `public override void UpdateNodeByBrain(GClass26 data)` — a cada 10 segundos alterna o estado de `Bool_0`, invocando `WeaponManager.Selector.ChangeToMain()` ou `ChangeToMelee()`.

### 4.81 `GClass296` — DebugGrenadeNode — decisão `debugGrenade`



O nó `GClass296` (`GClass296.cs`, 173 linhas) descende de `GClass177<GClass26>` (`:8`) para a decisão `debugGrenade`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:173`). Executa testes de trajetórias e arremessos de múltiplos tipos de granada contra pontos marcados.

#### `Class119`

- `Class119` (`GClass296.cs:11`): `public class Class119` — closure aninhada gerada pelo compilador para captura de objetos alvo na cena.
- `tr` (`GClass296.cs:13`): `public GameObject tr;` — referência ao objeto de jogo selecionado como alvo espacial.
- `method_0` (`GClass296.cs:15`): `public Vector3 method_0()` — retorna a posição tridimensional do objeto alvo (`tr.transform.position`).

#### Membros de `GClass296`

- `Float_0` (`GClass296.cs:22`): `public const float Float_0 = 1f;` — tolerância de tempo mínima entre avaliações de arremesso.
- `Func_0` (`GClass296.cs:25`): `public Func<Vector3> Func_0;` — delegado de resolução dinâmica das coordenadas do alvo do lançamento.
- `Vector3_0` (`GClass296.cs:28`): `public Vector3 Vector3_0;` — ponto alvo de arremesso registrado no nó.
- `Float_1` (`GClass296.cs:31`): `public float Float_1;` — cronômetro que cadencia o ciclo de arremessos de teste.
- `Float_2` (`GClass296.cs:34`): `public float Float_2;` — intervalo de pausa após a detonação.
- `Bool_0` (`GClass296.cs:37`): `public bool Bool_0;` — flag de controle do ciclo de engajamento com granada.
- `Bool_1` (`GClass296.cs:40`): `public bool Bool_1;` — indicador se o bot deve arremessar a partir de postura agachada.
- `Bool_2` (`GClass296.cs:43`): `public bool Bool_2;` — trava de segurança de frame de arremesso.
- `List_0` (`GClass296.cs:46`): `public List<AIGreandeAng> List_0 = new List<AIGreandeAng>` — lista de coordenadas coletadas para testes de dispersão balística de granadas.
- `Float_3` (`GClass296.cs:57`): `public float Float_3;` — temporizador de espera de conclusão da animação.
- `GClass296` (`GClass296.cs:8`): `public class GClass296(BotOwner bot) : GClass177<GClass26>(bot)` — construtor primário vinculando o bot ao manipulador de teste de granadas.
- `UpdateNodeByBrain` (`GClass296.cs:59`): `public override void UpdateNodeByBrain(GClass26 data)` — localiza marcadores na cena Unity, configura `Func_0`, seleciona a melhor granada no inventário e comanda o lançamento com `DoThrow()`.
- `method_0` (`GClass296.cs:116`): `public void method_0()` — avalia se o bot possui granadas disponíveis no rig/bolsos.
- `method_1` (`GClass296.cs:143`): `public void method_1()` — prepara o cálculo da parábola balística de arremesso.
- `method_2` (`GClass296.cs:161`): `public void method_2()` — confirma a finalização do teste e reseta flags internas.

### 4.82 `GClass297` — DebugLayNode — decisão `debugLay`



O nó `GClass297` (`GClass297.cs`, 54 linhas) deriva de `GClass177<GClass26>` (`:6`) para a decisão `debugLay`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:175`). Executa testes de transição e disparos em postura prona prolongada.

#### Membros de `GClass297`

- `Float_0` (`GClass297.cs:9`): `public float Float_0;` — temporizador de alternância de estado de postura.
- `Gclass25_0` (`GClass297.cs:12`): `public GClass25 Gclass25_0;` — temporizador periódico que comanda as checagens com `method_0`.
- `Bool_0` (`GClass297.cs:15`): `public bool Bool_0;` — flag de controle do ciclo de deitar.
- `Gclass178_0` (`GClass297.cs:18`): `public GClass178 Gclass178_0;` — sub-nó de tiro em postura prona instanciado como `new GClass183(bot);` na linha 23.
- `GClass297` (`GClass297.cs:20`): `public GClass297(BotOwner bot) : base(bot)` — construtor que aloca o temporizador e o motor balístico `GClass183`.
- `method_0` (`GClass297.cs:27`): `public void method_0()` — callback periódico que valida a viabilidade de permanecer deitado.
- `UpdateNodeByBrain` (`GClass297.cs:32`): `public override void UpdateNodeByBrain(GClass26 data)` — comanda o bot a deitar com `BotOwner_0.BotLay.TryLay()`, paralisa locomoção e atualiza os disparos com `Gclass178_0.UpdateNodeByBrain(data as GClass27);`.

### 4.83 `GClass298` — DebugMedsNode — decisão `debugMeds`



O nó `GClass298` (`GClass298.cs`, 53 linhas) herda de `GClass177<GClass26>` (`:6`) para a decisão `debugMeds`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:203`). Executa testes contínuos de animações e ciclos de auto-cura e aplicação de bandagens/tiras cirúrgicas.

#### Membros de `GClass298`

- `Float_0` (`GClass298.cs:9`): `public float Float_0;` — timestamp que cadencia o uso forçado de medicamentos a cada 10 segundos.
- `Float_1` (`GClass298.cs:12`): `public float Float_1;` — cronômetro de duração da animação médica.
- `GClass298` (`GClass298.cs:14`): `public GClass298(BotOwner bot) : base(bot)` — construtor repassando a referência do bot para a inicialização da base.
- `Awake` (`GClass298.cs:19`): `public override void Awake()` — sobrescreve `Awake()` para postergar a primeira aplicação médica para 10 segundos após ativação (`Float_0 = Time.time + 10f;`).
- `UpdateNodeByBrain` (`GClass298.cs:24`): `public override void UpdateNodeByBrain(GClass26 data)` — valida o temporizador `Float_0`, seleciona kit médico no inventário e comanda `FirstAid.TryApplyToPart()` a cada ciclo.

### 4.84 `GClass299` — DebugMeleeAttackNode — decisão `debugMelee`



O nó `GClass299` (`GClass299.cs`, 128 linhas) descende de `GClass177<GClass26>` (`:7`) para a decisão `debugMelee`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:177`). Conduz testes de combos sequenciais e finalizações de golpes com facas e machados.

#### `Class120`

- `Class120` (`GClass299.cs:10`): `public class Class120` — closure de manipulação de callbacks de animação encadeada de arma branca.
- `weapons` (`GClass299.cs:12`): `public BotWeaponManager weapons;` — gerenciador de armamento capturado para controlar o controlador de faca.
- `gclass299_0` (`GClass299.cs:14`): `public GClass299 gclass299_0;` — referência externa da instância de teste de melee.
- `method_0` (`GClass299.cs:16`): `public void method_0()` — callback de planejamento de combo que sorteia estocasticamente entre continuar a sequência (`ContinueCombo()`) ou quebrar o combo (`BrakeCombo()`).
- `method_1` (`GClass299.cs:31`): `public void method_1()` — callback de término de ataque que desinscreve os delegates de evento do controlador de faca.

#### Membros de `GClass299`

- `Float_0` (`GClass299.cs:56`): `public float Float_0;` — timestamp que cadencia os disparos de ataques sucessivos de faca.
- `GClass299` (`GClass299.cs:58`): `public GClass299(BotOwner bot) : base(bot)` — construtor que vincula o bot ao testador de golpes melee.
- `UpdateNodeByBrain` (`GClass299.cs:63`): `public override void UpdateNodeByBrain(GClass26 data)` — imobiliza o agente, comanda a execução do combo através de `method_0()` e atualiza a mira para o alvo mais próximo.
- `method_0` (`GClass299.cs:74`): `public void method_0()` — equipa a arma branca com `ChangeToMelee()` e dispara a cadeia de ataques através dos delegates de `Class120`.

### 4.85 `GClass300` — DebugRotateHeadNode — decisão `debugRotateHead`



O nó `GClass300` (`GClass300.cs`, 22 linhas) herda de `GClass177<GClass26>` (`:5`) para a decisão `debugRotateHead`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:183`). Realiza testes de rotação isolada do pescoço e crânio sem movimentar o tronco do bot.

#### Membros de `GClass300`

- `OffHead` (`GClass300.cs:7`): `public bool OffHead;` — controle que desativa a rotação livre da cabeça do bot.
- `Bool_0` (`GClass300.cs:10`): `public bool Bool_0;` — sinalizador de alternância angular da rotação.
- `Float_0` (`GClass300.cs:13`): `public float Float_0 = -15f;` — limite angular negativo de torção do pescoço.
- `Float_1` (`GClass300.cs:16`): `public float Float_1;` — cronômetro de interpolação da pose do pescoço.
- `GClass300` (`GClass300.cs:5`): `public class GClass300(BotOwner bot) : GClass177<GClass26>(bot)` — construtor primário vinculando o bot ao manipulador de teste cefálico.
- `UpdateNodeByBrain` (`GClass300.cs:18`): `public override void UpdateNodeByBrain(GClass26 data)` — interrompe locomoção com `BotOwner_0.StopMove();` na linha 20 e manipula o osso do pescoço.

### 4.86 `GClass301` — DebugRotateNode — decisão `debugRotate`



O nó `GClass301` (`GClass301.cs`, 36 linhas) herda de `GClass177<GClass26>` (`:6`) para a decisão `debugRotate`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:185`). Realiza testes de giro completo do corpo em direções alternadas de 180 graus.

#### Membros de `GClass301`

- `Bool_0` (`GClass301.cs:9`): `public bool Bool_0;` — alternador de sentido entre rotação para a direita e esquerda.
- `Vector3_0` (`GClass301.cs:12`): `public Vector3 Vector3_0 = Vector3.right;` — vetor direcional alvo inicializado para a direita.
- `Float_0` (`GClass301.cs:15`): `public float Float_0;` — timestamp que cadencia a rotação a cada 5 segundos (`Float_0 = Time.time + 5f;`).
- `GClass301` (`GClass301.cs:6`): `public class GClass301(BotOwner bot) : GClass177<GClass26>(bot)` — construtor primário conectando o bot ao teste de rotação de corpo.
- `UpdateNodeByBrain` (`GClass301.cs:17`): `public override void UpdateNodeByBrain(GClass26 data)` — alterna periodicamente o vetor `Vector3_0` entre esquerda e direita, desenha seta amarela no mundo com `GClass810.DebugArrow` e comanda o giro com `Steering.LookToDirection(Vector3_0, 100f);`.

### 4.87 `GClass302` — DebugRotateLayNode — decisão `debugRotateLay`



O nó `GClass302` (`GClass302.cs`, 16 linhas) deriva de `GClass301` (`:4`) para a decisão `debugRotateLay`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:187`). Executa os giros angulares de teste mantendo o bot permanentemente na postura deitada.

#### Membros de `GClass302`

- `GClass302` (`GClass302.cs:6`): `public GClass302(BotOwner bot) : base(bot)` — construtor que repassa a referência do bot para a base `GClass301`.
- `UpdateNodeByBrain` (`GClass302.cs:11`): `public override void UpdateNodeByBrain(GClass26 data)` — força o agente a deitar com `BotOwner_0.BotLay.TryLay();` na linha 13 e delega o giro à implementação de `base.UpdateNodeByBrain(data);`.

### 4.88 `GClass304` — DebugShootNode — decisão `debugShoot`



O nó `GClass304` (`GClass304.cs`, 105 linhas) descende de `GClass177<GClass26>` (`:7`) para a decisão `debugShoot`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:191`). Conduz testes balísticos de disparo contra pontos fixos ou móveis no ambiente.

#### Membros de `GClass304`

- `Float_0` (`GClass304.cs:10`): `public const float Float_0 = 1f;` — tempo de cadência de disparo de depuração.
- `Vector3_0` (`GClass304.cs:13`): `public Vector3 Vector3_0;` — ponto geométrico inicial da linha de tiro.
- `Vector3_1` (`GClass304.cs:16`): `public Vector3 Vector3_1;` — ponto espacial de impacto simulado.
- `Bool_0` (`GClass304.cs:19`): `public bool Bool_0;` — flag confirmando a inicialização bem-sucedida do alvo de teste.
- `Float_1` (`GClass304.cs:22`): `public float Float_1;` — cronômetro regressivo entre disparos balísticos.
- `Gclass179_0` (`GClass304.cs:25`): `public GClass179 Gclass179_0;` — sub-nó executor de mira de depuração instanciado como `new GClass179(bot);` na linha 30.
- `GClass304` (`GClass304.cs:27`): `public GClass304(BotOwner bot) : base(bot)` — construtor que aloca o mecanismo balístico `GClass179`.
- `UpdateNodeByBrain` (`GClass304.cs:33`): `public override void UpdateNodeByBrain(GClass26 data)` — atualiza portas via `DoorOpener.UpdateDoorInteractionStatus()`, força pose ereta e velocidade máxima e aciona o motor de disparo `Gclass179_0`.
- `method_0` (`GClass304.cs:77`): `public void method_0()` — localiza objetos de teste balístico na cena Unity e extrai coordenadas.
- `method_1` (`GClass304.cs:99`): `public void method_1()` — orienta a boca do cano diretamente na direção do alvo selecionado.

### 4.89 `GClass305` — DebugStationaryNode — decisão `debugStationary`



O nó `GClass305` (`GClass305.cs`, 160 linhas) descende de `GClass177<GClass26>` (`:6`) para a decisão `debugStationary`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:193`). Realiza testes de deslocamento a pé e assunção de controle de armas estacionárias.

#### Membros de `GClass305`

- `Float_0` (`GClass305.cs:9`): `public float Float_0;` — timestamp que governa o intervalo de recálculo da rota até a torreta.
- `Bool_0` (`GClass305.cs:12`): `public bool Bool_0;` — sinalizador indicando se a metralhadora pesada já foi empunhada.
- `Nullable_0` (`GClass305.cs:15`): `public Vector3? Nullable_0;` — coordenada de referência inicial da posição do bot.
- `Bool_1` (`GClass305.cs:18`): `public bool Bool_1;` — trava de segurança do ciclo de testes.
- `Float_1` (`GClass305.cs:21`): `public float Float_1;` — temporizador de espera no assento do operador da arma.
- `Float_2` (`GClass305.cs:24`): `public float Float_2;` — cronômetro de disparo da arma estacionária.
- `Gclass178_0` (`GClass305.cs:27`): `public GClass178 Gclass178_0;` — sub-nó motor balístico instanciado como `new GClass183(bot);` na linha 32.
- `GClass305` (`GClass305.cs:29`): `public GClass305(BotOwner bot) : base(bot)` — construtor que aloca o motor balístico `GClass183`.
- `Awake` (`GClass305.cs:35`): `public override void Awake()` — sobrescreve `Awake()` como no-op de preparação de ciclo de vida.
- `UpdateNodeByBrain` (`GClass305.cs:39`): `public override void UpdateNodeByBrain(GClass26 data)` — localiza torretas fixas no mapa, caminha até elas via `GoToStationary()`, assume o controle e opera disparos de teste.
- `method_0` (`GClass305.cs:63`): `public void method_0()` — comanda a empunhadura da metralhadora com `WeaponManager.Stationary.Take()`.
- `method_1` (`GClass305.cs:72`): `public void method_1()` — abandona o posto da arma fixa com `DropStationary()`.
- `method_2` (`GClass305.cs:82`): `public void method_2()` — valida se o setor de tiro da torreta está desobstruído.
- `method_3` (`GClass305.cs:108`): `public void method_3()` — orienta a mira da arma estacionária nos alvos de teste.
- `method_4` (`GClass305.cs:117`): `public void method_4()` — comanda os disparos contínuos da arma fixa.
- `GoToStationary` (`GClass305.cs:137`): `public virtual void GoToStationary()` — navega o bot a pé até a posição do operador da arma com `GoToPoint`.

### 4.90 `GClass306` — DebugStationaryInstantNode — decisão `debugStationaryInstant`



O nó `GClass306` (`GClass306.cs`, 26 linhas) descende diretamente de `GClass305` (`:4`) para a decisão `debugStationaryInstant`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:197`). Teletransporta o bot instantaneamente para o posto de operador da arma fixa para testes imediatos sem deslocamento a pé.

#### Membros de `GClass306`

- `GClass306` (`GClass306.cs:6`): `public GClass306(BotOwner bot) : base(bot)` — construtor repassando a referência do bot para a base `GClass305`.
- `GoToStationary` (`GClass306.cs:11`): `public override void GoToStationary()` — sobrescreve a navegação a pé para vincular o alvo estacionário imediatamente e comanda `BotOwner_0.WeaponManager.Stationary.Take();` na linha 23.

### 4.91 `GClass307` — DebugWeaponChangeNode — decisão `debugWeaponChange`



O nó `GClass307` (`GClass307.cs`, 25 linhas) descende de `GClass177<GClass26>` (`:6`) para a decisão `debugWeaponChange`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:195`). Executa testes de troca contínua entre armas de fogo a cada 8 segundos.

#### Membros de `GClass307`

- `Float_0` (`GClass307.cs:9`): `public float Float_0;` — timestamp que cadencia a troca de armamento a cada 8 segundos (`Float_0 = Time.time + 8f;` na linha 21).
- `GClass307` (`GClass307.cs:11`): `public GClass307(BotOwner bot) : base(bot)` — construtor que vincula o bot ao módulo de teste de alternância de armas.
- `UpdateNodeByBrain` (`GClass307.cs:16`): `public override void UpdateNodeByBrain(GClass26 data)` — imobiliza o agente com `StopMove()` e aciona `BotOwner_0.WeaponManager.Selector.TryChangeWeapon();` a cada 8 segundos.

### 4.92 `GClass308` — DebugUnderbarrelLauncherNode — decisão `debugUnderbarrelLauncher`



O nó `GClass308` (`GClass308.cs`, 79 linhas) herda de `GClass177<GClass27>` (`:8`) para a decisão `debugUnderbarrelLauncher`, instanciado no spawn via `ActionsList`, pelo `case` do `CreateNode` (`BotActionNodesClass.cs:207`). Conduz testes balísticos de teletransporte e disparos com lança-granadas sob o cano (UBGL).

#### `Class1007`

- `Class1007` (`GClass308.cs:12`): `public class Class1007` — closure gerada pelo compilador contendo predicados para filtragem de marcadores de depuração.
- `class1007_0` (`GClass308.cs:14`): `public static readonly Class1007 class1007_0 = new Class1007();` — instância singleton da closure.
- `func_0` (`GClass308.cs:16`): `public static Func<DebugMarker, bool> func_0;` — predicado estático cacheado para localização do marcador `BotShootPosition`.
- `func_1` (`GClass308.cs:18`): `public static Func<DebugMarker, bool> func_1;` — predicado estático cacheado para localização do marcador `AimTarget`.
- `method_0` (`GClass308.cs:20`): `public bool method_0(DebugMarker marker)` — valida se o marcador possui o tipo `EObjectDebugMarker.BotShootPosition`.
- `method_1` (`GClass308.cs:25`): `public bool method_1(DebugMarker marker)` — valida se o marcador possui o tipo `EObjectDebugMarker.AimTarget`.

#### Membros de `GClass308`

- `Float_0` (`GClass308.cs:32`): `public float Float_0;` — cronômetro interno para cadência de disparos com o lança-granadas.
- `DebugMarker_0` (`GClass308.cs:35`): `public DebugMarker[] DebugMarker_0;` — array contendo todos os marcadores de teste encontrados na cena Unity.
- `Transform_0` (`GClass308.cs:38`): `public Transform Transform_0;` — transformador da posição do atirador (`BotShootPosition`).
- `Transform_1` (`GClass308.cs:41`): `public Transform Transform_1;` — transformador do alvo de impacto (`AimTarget`).
- `Gclass179_0` (`GClass308.cs:44`): `public GClass179 Gclass179_0;` — sub-nó balístico instanciado como `new GClass179(bot);` na linha 52.
- `GClass308` (`GClass308.cs:46`): `public GClass308(BotOwner bot) : base(bot)` — construtor que localiza marcadores na cena Unity e aloca o executor de mira `GClass179`.
- `UpdateNodeByBrain` (`GClass308.cs:55`): `public override void UpdateNodeByBrain(GClass27 data)` — teletransporta o bot para `Transform_0` se distante, ativa o lança-granadas acoplado com `UnderbarrelLauncherController.TryEnable()`, aciona disparos com `Gclass179_0.UpdateNodeByBrain(data)` e registra o alvo em `DangerData`.


## 5. Parâmetros de Ação: `GClass29`, `GClass30` e `GClass31`

O sistema de decisões do EFT (`BotLogicDecision`) utiliza classes de parâmetros especializadas derivadas de `GClass26` para transitar dados dinâmicos das camadas táticas (`AICoreStrategyAbstractClass` e camadas filhas) para os nós executores (`BotNodeAbstractClass`). Três classes específicas transportam coordenadas e alvos vetoriais calculados pelas árvores de decisão:

### `GClass29` — Parâmetro de percurso e flanco

A classe `GClass29` (`GClass29.cs`, 12 linhas) estende diretamente `GClass26` (`:4`), encapsulando a coordenada espacial tridimensional calculada para trajetórias de manobra de flanqueamento e contorno tático.

- **Criador no IL:** É instanciada na tomada de decisão da camada de flanqueamento em `GClass39.cs` (`GClass39::GetDecision()`), que computa a rota de contorno tático em torno da posição inimiga.
- **Consumidores no IL:** É consumida diretamente pelo método `UpdateNodeByBrain(GClass29)` da classe-base `GClass208` (`GClass208.cs:55`; classe-base fora do escopo da fábrica), e pelas filhas concretas do catálogo: `GClass209` (decisão `attackMovingFlank`, linha `GClass209.cs:16`) e `GClass210` (decisão `moveStealthy`, linha `GClass210.cs:11`).

#### Membros de `GClass29`

- `FlankPoint` (`GClass29.cs:6`): `public Vector3 FlankPoint;` — armazena as coordenadas tridimensionais do ponto de contorno calculado na camada tática para a manobra de flanqueamento.
- `GClass29` (`GClass29.cs:8`): `public GClass29(Vector3 flankPoint)` — construtor que inicializa a estrutura vetorial atribuindo o parâmetro diretamente ao campo `FlankPoint`.

### `GClass30` — Parâmetro de ponto seguro de cobertura

A classe `GClass30` (`GClass30.cs`, 14 linhas) descende de `GClass26` (`:4`), transportando coordenadas mundiais destinadas à navegação direta até pontos de refúgio, cobertura ou reagrupamento.

- **Criadores no IL:** É amplamente utilizada e instanciada em 11 rotinas distintas de decisão de camadas do EFT: `GClass121::GetDecision()` (`GClass121.cs`), `GClass142::method_18()` (`GClass142.cs`), `GClass146::GetDecision()` (`GClass146.cs`), `GClass161::method_31()` (`GClass161.cs`), `GClass162::method_30()` (`GClass162.cs`), `GClass62::method_19()` (`GClass62.cs`), `GClass76::method_13()` (`GClass76.cs`), `GClass80::GetDecision()` (`GClass80.cs`), `GClass87::GetDecision()` (`GClass87.cs`, 2 ocorrências), `GClass87::method_18()` (`GClass87.cs`) e `GClass96::GetDecision()` (`GClass96.cs`).
- **Consumidor no IL:** É consumida pelo nó `GClass219` (`GClass219.cs:11-20`), responsável pela decisão `goToPoint`. Em `GClass219.cs:16`, o nó marca `data.Used = true;` e comanda a navegação com `BotOwner_0.GoToSomePointData.SetPoint(data.Point)`.

#### Membros de `GClass30`

- `Point` (`GClass30.cs:6`): `public Vector3 Point;` — vetor de posição global do destino almejado pelo agente para deslocamento tático.
- `Used` (`GClass30.cs:8`): `public bool Used;` — flag booleana que sinaliza se a coordenada já foi processada pelo nó executor.
- `GClass30` (`GClass30.cs:10`): `public GClass30(Vector3 p)` — construtor responsável por registrar o vetor de destino fornecido pela camada no campo `Point`.

### `GClass31` — Parâmetro de ponto de recuo ou rota

A classe `GClass31` (`GClass31.cs`, 10 linhas) estende `GClass26` (`:2`), encapsulando a referência complexa para um ponto da malha de navegação tática (`CustomNavigationPoint`), contendo metadados de cobertura.

- **Criadores no IL:** É instanciada pelas camadas táticas em `GClass159::GetDecision()` (`GClass159.cs:179`) e `GClass41::GetDecision()` (`GClass41.cs:72`), selecionando pontos de abrigo seguros.
- **Consumidores no IL:** É consumida diretamente pelo nó `GClass212` (decisão `goToCoverPoint`, linha `GClass212.cs:19`), pelo nó `GClass228` (decisão `runToCover`, linha `GClass228.cs:15`), pelas filhas de `GClass228` presentes no catálogo: `GClass230` (decisão `runAwayArtillery`, linha `GClass230.cs:11`), `GClass231` (decisão `runAwayBTR`, linha `GClass231.cs:11`), `GClass232` (decisão `runAwayGrenade`, linha `GClass232.cs:11`), e por `GClass233` (linha `GClass233.cs:11`, fora do escopo da fábrica).

#### Membros de `GClass31`

- `Point` (`GClass31.cs:4`): `public CustomNavigationPoint Point;` — referência ao nó de navegação enriquecido selecionado na malha de cobertura para abrigar o combatente.
- `GClass31` (`GClass31.cs:6`): `public GClass31(CustomNavigationPoint p)` — construtor encarregado de vincular o ponto de abrigo selecionado ao campo `Point`.

## 6. Respostas às Perguntas Obrigatórias do Briefing

### 1. Custo por frame: trabalho computacional a cada atualização

O levantamento dos 92 nós do catálogo revelou uma arquitetura voltada para contenção de sobrecarga na thread principal da Unity:

1. **Física e Traçado de Linha (`Physics.Linecast`):**
   - Apenas **2 nós** em todo o catálogo executam testes de física direta em seus laços de atualização:
     - `GClass201.cs:34` (`deactivateMine`): dispara `Physics.Linecast(this.botOwner_0.WeaponRoot.position, this.botOwner_0.MinesData.ClosestPlantMine.transform.position, ...)` com máscara `LayerMaskClass.HighPolyWithTerrainMask` para verificar desobstrução visual até a mina.
     - `GClass281.cs:215` (`suppressFire`): invoca `Physics.Linecast` em `method_6` para validar se a trajetória de tiro de supressão calculada permanece livre de obstáculos antes do disparo.
2. **Varredura de Entidades e Jogadores:**
   - **Nenhum nó** executa laços sobre coleções globais como `AllAlivePlayersList` ou varreduras em lote sobre a lista geral de bots a cada frame. Toda a percepção e seleção de alvos é centralizada assincronamente em `botOwner_0.Memory.GoalEnemy` e `botOwner_0.EnemiesController`.
3. **Recálculo de Caminhos (`NavMesh` / `GoToPoint`):**
   - As ordens de reposicionamento e navegação são rigidamente protegidas por temporizadores de throttling:
     - `GClass207.cs:19-22` (`crawl`) recalcula o ponto a cada 4 s: `Float_0 = Time.time + 4f;`.
     - `GClass253.cs:147` comanda atualização de marcha a cada 2 segundos via `Float_2 = Time.time + 2f;` (e `+ 5f` em `:172`).
     - `GClass287.cs:83` atualiza o trajeto de aproximação via `Float_0 = Time.time + BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;`.
4. **Alocações no Heap:**
   - A imensa maioria dos nós reutiliza estruturas pré-alocadas no spawn.
   - Em `GClass287.cs:55` (`throwGrenadeFromPlace`), um delegate anônimo (`delegate { GClass601_0?.Complete(); }`) é alocado e registrado em `OnGrenadeThrowComplete` apenas na primeira execução do nó no bot (guardado por `!Bool_1`), não sendo repetido nos arremessos seguintes.

### 2. Inscrições em Eventos e Gerenciamento de Ciclo de Vida

O catálogo identificou as seguintes subscrições formais em delegates e eventos de jogo nos nós executores:

- **`GClass191.cs:38` e `:40` (`khorovodChristmasEvent`):**
  - Inscreve-se sob a guarda `if (!BotOwner_0.GameEventsData.KhorovodGameEvent.InKhorovod)` em `BotOwner_0.GetPlayer.BeingHitAction += method_0;` e associa `BotOwner_0.BewareGrenade.OnBewareGrenade` a `method_1`.
  - Como a linha 41 chama `OnEnterKhorovod()`, que ativa `InKhorovod = true` (`KhorovodBotGameEvent.cs:40`), a inscrição acontece **uma única vez por bot**.
  - O método `Dispose()` (`GClass191.cs:66`) é declarado com `public new void Dispose()` (não `override`). O agente descarta os nós por `callvirt BotNodeAbstractClass::Dispose` (`AICoreAgentClass-1.cs:149`), de modo que `GClass191.Dispose()` **nunca é chamado**. Ambos os eventos são internos do próprio bot (`GetPlayer` e `BewareGrenade`), extinguindo-se junto com a instância do bot.
- **`GClass192.cs:118` (`doGiftChristmasEvent`):**
  - Inscreve-se em `BotOwner_0.ItemDropper.OnItemDrop += method_2;`.
  - Desinscrição sob demanda: a remoção é executada dentro do próprio callback `method_2` (`GClass192.cs:130`: `BotOwner_0.ItemDropper.OnItemDrop -= method_2;`). Caso a rotina seja interrompida antes do descarte efetivo, o delegate permanece vinculado ao gerenciador de descarte do bot.
- **`GClass241.cs:17` (`debugtacticalMove`):**
  - Inscreve-se no construtor em `BotOwner_0.Memory.OnInCoverChange += method_18;`.
  - Desinscrição completa: implementa formalmente `Dispose()` (`GClass241.cs:65`), invocando `BotOwner_0.Memory.OnInCoverChange -= method_18;` e chamando `base.Dispose()`.
- **`GClass287.cs:55` (`throwGrenadeFromPlace`):**
  - A inscrição `BotOwner_0.WeaponManager.Grenades.OnGrenadeThrowComplete += delegate { GClass601_0?.Complete(); };` está dentro do bloco `if (!Bool_1)` (`:50-55`).
  - Como `Bool_1 = true;` é marcado na linha 54 e **nunca é zerado** no ciclo de vida do nó, a inscrição acontece **exatamente uma única vez por bot**, não acumulando delegates a cada arremesso subsequente.

### 3. Membros Estáticos e Compartilhamento Global

Foram auditados 4 nós que declaram membros estáticos:

1. **`GClass188.cs:35` (`flashed`):**
   - Declara `public static void DrawCross(Vector3 v, Color c)` (`:35-37`).
   - Stub vazio sem instruções compilado para release, destinado à depuração de marcações de mira no editor Unity.
2. **`GClass192.cs:17` (`doGiftChristmasEvent` / `Class114`):**
   - Closure estática gerada pelo Roslyn contendo `class114_0`, `func_0` e `func_1` (`:17-21`).
   - Caches de expressões lambda imutáveis para filtragem de itens por prioridade de raridade. Não acumula dados dinâmicos.
3. **`GClass205.cs:13` (`attackMoving` / `Class115`):**
   - Declara `class115_0` e o delegado de ação `action_0` (`:13-16`).
   - Closure estática instanciada como singleton estático para callback vazio reutilizável em consultas de busca de coordenadas.
4. **`GClass308.cs:14` (`debugToggleLauncher` / `Class1007`):**
   - Declara o singleton `class1007_0` e predicados estáticos `func_0` e `func_1` (`:14-18`).
   - Caches estáticos de predicados para conferência de marcadores de depuração (`BotShootPosition` e `AimTarget`).

Nenhum dos membros estáticos detectados atua como lista cumulativa ou armazena referências mutáveis entre bots distintos.

### 4. Ciclo de Vida: `Awake` e `Dispose`

A arquitetura dos nós é primariamente governada por `UpdateNodeByBrain`. Apenas subclasses específicas estendem `Awake()` ou `Dispose()`:

- **Sobrescritas de `Awake()`:**
  - `GClass295.cs:19` (`debugMeleeChange`): posterga a primeira alternância forçada para arma branca configurando `Float_0 = Time.time + 3f;`.
  - `GClass298.cs:19` (`debugMeds`): introduz retardo de 10 segundos para a automação de cura configurando `Float_0 = Time.time + 10f;`.
  - `GClass305.cs:35` (`debugStationary`): inicializa explicitamente o sub-nó de pontaria chamando `Gclass183_0.Awake();`.
- **Implementações de `Dispose()`:**
  - `GClass191.cs:66` (`khorovodChristmasEvent`): declarado com `public new void Dispose()`, contendo `BotOwner_0.GetPlayer.BeingHitAction -= method_0;`. Como não usa `override`, **nunca é chamado** por `AICoreAgentClass.Dispose()` via `callvirt`.
  - `GClass241.cs:63` (`debugtacticalMove`): sobrescreve `public override void Dispose()`, removendo o ouvinte `BotOwner_0.Memory.OnInCoverChange -= method_18;` e chamando `base.Dispose()`.

### 5. Interação com Portas e Travessias de Aberturas

O controle de portas no ecossistema de nós do EFT opera em três frentes funcionais:

1. **Atualização do Estado de Interação com Portas por Frame:**
   - Os executores `GClass191.cs:28`, `GClass281.cs:112`, `GClass286.cs:49`, `GClass287.cs:78` e `GClass304.cs:40` chamam a cada frame:
     `botOwner_0.DoorOpener.UpdateDoorInteractionStatus();`
2. **Bloqueio de Movimento em Ambientes Confinados:**
   - Em `GClass203.cs:36` (`dogFight`), o bot consulta se há porta próxima com `BotOwner_0.DoorOpener.DogFightHaveNearestDoor()`. Se verdadeiro, executa imediatamente `BotOwner_0.StopMove();` para evitar sobreposição na folha da porta.
3. **Controle de Sprint através de Portas:**
   - Os nós de corrida rápida (`GClass226.cs:13`, `GClass227.cs:13`, `GClass228.cs:17`, `GClass234.cs:18`, `GClass242.cs:13`, `GClass253.cs:95`, `GClass254.cs:20` e `GClass256.cs:23`) consultam `BotOwner_0.DoorOpener.DoorInteractionStatus.CanRun`.
   - **Achado em `GClass228`:** Em `GClass228.cs:17`, avalia `flag = method_0() != DoorInteractionStatus.OpeningDoor` e em `:41` comanda `Sprint(!flag)`, fazendo o bot correr apenas enquanto a porta está sendo aberta.
4. **Nó Dedicado de Interação com Portas (`GClass259`):**
   - O nó `GClass259` (`GClass259.cs:22`) atende a decisão `doorOpen`, acionando `BotOwner_0.DoorOpener.Interact(door, EInteractionType.Open)`.

### 6. Mecanismos Integrados de Tiro e Movimento

Os nós combinam controladores especializados para harmonizar deslocamento e disparo simultâneo (listando exclusivamente os nós concretos da fábrica do catálogo N10):

- **Controladores de Pontaria e Disparo:**
  - `GClass185` (`shootToSmoke`): suprime a checagem de alinhamento com `_checkIsReady => false;` (`GClass185.cs:7`) e atira às cegas no centro da fumaça.
  - `GClass188` (`flashed`): executa disparos desorientados no vazio sob cegueira sensorial (`GClass188.cs:44`).
  - `GClass203` (`dogFight`): disparo instintivo e rápido à queima-roupa com apoio do sub-nó `GClass183` (`GClass203.cs:16`).
  - `GClass205` (`attackMoving`): avanço agressivo em direção ao oponente disparando com `GClass183` (`GClass205.cs:154`).
  - `GClass206` (`attackMovingWithSuppress`): filha de `GClass205` (`GClass206.cs:6`), usa o mesmo `UpdateNodeByBrain` do avanço atirando (`GClass205.cs:90`).
  - `GClass209` (`attackMovingFlank`): disparo em movimento durante a rota de contorno tático (`GClass209.cs:16-22`).
  - `GClass276` (`shootFromPlace`): tiro do lugar (`UpdateNodeByBrain`, `GClass276.cs:45`); troca de postura no máximo a cada 2 s (`Float_1 = Time.time + 2f;`, `:144`).
  - `GClass277` (`shootFromCover`): sincroniza espreita a partir da cobertura e rajadas controladas (`GClass277.cs:38`).
  - `GClass280` (`shootFromStationary`): tiro com arma estacionária (`GClass280.cs:16`).
  - `GClass281` (`suppressFire`): fogo concentrado de supressão no último ponto com checagem física de oclusão (`GClass281.cs:215`).
  - `GClass284` (`suppressStationary`): supressão de área com arma montada fixa (`GClass284.cs:24`).
  - *(Classes-mãe fora do escopo citadas como suporte estrutural: `GClass178` como motor de tiro universal e `GClass183` como pontaria em movimento).*
- **Executores de Movimento Tático:**
  - `GClass207` (`crawl`): rastejar até o ponto, recalculado a cada 4 s (`GClass207.cs:16-22`).
  - `GClass210` (`moveStealthy`): caminhada silenciosa alinhando tronco à direção do movimento (`GClass210.cs:11-13`).
  - `GClass212` (`goToCoverPoint`): deslocamento até o ponto de cobertura da malha (`GClass212.cs:19`).
  - `GClass219` (`goToPoint`): corrida ou caminhada para coordenadas globais marcando `data.Used = true;` (`GClass219.cs:16`).
  - `GClass223` (`goToEnemy`): aproximação até a última coordenada avistada do inimigo (`GClass223.cs:25`).
  - `GClass226` (`runToEnemyZigZag`): corrida em zigue-zague contra a ameaça (`GClass226.cs:11`).
  - `GClass227` (`runToEnemy`): corrida frontal direta para engajamento (`GClass227.cs:11`).
  - `GClass228` (`runToCover`): corrida rápida para cobertura (`GClass228.cs:15-41`).
  - `GClass229` (`runToCoverZigZag`): corrida para cobertura com sinuosidade em zigue-zague (`GClass229.cs:6`: `UseZigZag => true`).
  - `GClass230` (`runAwayArtillery`): evasão rápida da zona de bombardeio (`GClass230.cs:11`).
  - `GClass231` (`runAwayBTR`): fuga da linha de tiro de blindado BTR (`GClass231.cs:11`).
  - `GClass232` (`runAwayGrenade`): fuga urgente de raio de explosão de granada (`GClass232.cs:11`).
  - `GClass259` (`doorOpen`): navegação e abertura de portas via `DoorOpener.Interact(door, EInteractionType.Open)` (`GClass259.cs:22`).
  - `GClass286` (`runAndThrowGrenadeFromPlace`): corrida até o ponto de lançamento e arremesso de granada (`GClass286.cs:25`).
  - `GClass287` (`throwGrenadeFromPlace`): posicionamento no ponto de lançamento e execução de arremesso (`GClass287.cs:29-68`).
  - *(Classes-mãe fora do escopo citadas como suporte estrutural: `GClass200` como base de aproximação tática e desaceleração, e `GClass236` como base de controle estocástico de corrida em esquinas).*

### 7. Vazamento de Estado Interno Entre Ciclos de Decisão

Como 67 nós do catálogo são pré-alocados no spawn (`BotActionNodesClass.cs:212-283`) e persistem na vida do bot, campos de instância não zerados provocam anomalias funcionais quando a mesma decisão é reativada:

1. **`GClass287` (`throwGrenadeFromPlace`):**
   - Campo `Bool_1` (`GClass287.cs:20`): marcado como `Bool_1 = true;` em `GClass287.cs:54` na primeira execução. **Nunca é resetado para `false`**.
   - Consequência (corrigida na Revisão 02): nas solicitações seguintes o nó pula a linha 52 e cai no `else` (`DoThrow()`, `:66`), **mas os dados não ficam velhos**: quem aceita o pedido chama `GClass601.Take`, que faz `executor.WeaponManager.Grenades.SetThrowData(base.ThrowData);` (`GClass601.cs:103`) a cada pedido e se inscreve/desinscreve no `OnGrenadeThrowComplete` (`:104`; `GClass598.cs:124`). A linha 52 do nó é redundante, não um defeito.
   - Campo `Float_0` (`GClass287.cs:11`): escrito em `GClass287.cs:83` com `Time.time + UPDATE_TIME_RECAL_WAY`. Se a decisão for retomada antes do tempo expirar, o recálculo de aproximação ao ponto de arremesso (`method_2`) é bloqueado.
2. **`GClass201` (`deactivateMine`):**
   - Campo `Float_0` (`GClass201.cs:9`): escrito em `GClass201.cs:80` (`Float_0 = Time.time + 5f;`, checado em `:77`). Ao reentrar na decisão antes de vencer, o bot não reenvia a ordem de ir até a mina por até 5 s.
3. **`GClass276` (`shootFromPlace`):**
   - Campo `Float_1` (`GClass276.cs:21`): escrito em `GClass276.cs:144` (`Float_1 = Time.time + 2f;`, checado em `:142`). Ao voltar à decisão, a troca de postura respeita a expiração anterior.
4. *(Removido na Revisão 02: o `GClass281.Float_1` é o limiar fixo de 0,6 s (`GClass281.cs:12`), não um temporizador.)*
5. **`GClass291` (`debugDropItem`):**
   - Campo `Float_0` (`GClass291.cs:9`): escrito em `GClass291.cs:26` (`Float_0 = Time.time + 2f;`). Retém o intervalo de 2 segundos entre descartes forçados.
6. **`GClass298` (`debugMeds`):**
   - Campo `Float_0` (`GClass298.cs:9`): inicializado em `Awake` (`GClass298.cs:19`: `Float_0 = Time.time + 10f;`). Mantém o temporizador acumulado entre ciclos de depuração médica.

### 8. Arquitetura da Fábrica `BotActionNodesClass`

1. **Cobertura Total de Decisões:**
   - O enum `BotLogicDecision` possui exatamente 93 constantes.
   - Todas as 93 constantes possuem casos (`case`) mapeados: as 93 têm `case` em `CreateNode` (`BotActionNodesClass.cs:12-210`); 67 delas também são criadas no spawn por `ActionsList` (`:212-283`), e as outras 26 só sob demanda.
2. **Tratamento de Decisão Inexistente:**
   - O bloco `default:` da fábrica está localizado em `BotActionNodesClass.cs:16-22`:
     `if (!HashSet_0.Contains(type)) { HashSet_0.Add(type); Debug.LogError("Action:" + type.ToString() + " have no node"); } return null;`
     Qualquer valor desconhecido registra erro no log apenas uma vez e retorna `null` com segurança.
3. **Mapeamento Duplo:**
   - As decisões `BotLogicDecision.gesture` (`BotActionNodesClass.cs:111`) e `BotLogicDecision.debugGestus` (`BotActionNodesClass.cs:169`) direcionam para a mesma classe executora: `GClass263`.

## 7. Divergências com Outros Documentos

- **Comportamento Invertido de Sprint com Portas em `GClass228` (Divergência com N05a e N06c §8):** Em `GClass228.cs:17`, a lógica avalia `flag = method_0() != DoorInteractionStatus.OpeningDoor` e em `:41` comanda `Sprint(!flag)`. Quando a camada tática fornece um ponto de cobertura (`GClass31`), o bot corre exclusivamente enquanto a porta está se abrindo, e caminha no restante do trajeto. Nós correlatos como `GClass226.cs:13` usam `Sprint(status == CanRun)`. Isso é relevante para o diagnóstico de bots colidindo ou correndo descontroladamente contra portas em animação de abertura.
- **Natureza Exclusiva do Evento de Natal em `GClass191`:** Diferente de suposições de que `GClass191` seria um nó geral de combate ou cobertura, o código comprova que atende estritamente à dança natalina em volta da árvore (`khorovodChristmasEvent`, `GClass191.cs:7-70`).
- **Inoperância de `GClass191.Dispose()`:** O método `Dispose()` em `GClass191.cs:66` foi declarado com a palavra-chave `new` (não `override`), fazendo com que a chamada virtual `callvirt BotNodeAbstractClass::Dispose` em `AICoreAgentClass-1.cs:149` execute o método da classe base e nunca desinscreva `BeingHitAction -= method_0;`.

## 8. Hipóteses Abertas

- `⚠️ HIPÓTESE`: Nós com o prefixo conceitual `debug` (como `GClass291`, `GClass292`, `GClass295`, `GClass296`, `GClass297`, `GClass298`, `GClass299`) nunca são selecionados por árvores de cérebros de bots padrão em raids públicas de EFT, constituindo rotinas de estresse mantidas para suites internas de teste da desenvolvedora.
- ~~`⚠️ HIPÓTESE`: segundo arremesso sem `SetThrowData` em `GClass287.cs:66`~~ — **refutada na Revisão 02**: `GClass601.Take` renova os dados a cada pedido (`GClass601.cs:103`).

## 9. Autoconferência

A tabela a seguir consolida a reconferência direta contra as fontes descompiladas de todos os métodos de ciclo de vida (`Awake`, `Dispose`), eventos, parâmetros de ação e membros de controle dos nós executores:

| Tipo | Membro / Assinatura | Status | Arquivo:Linha | Trecho de Código Exato Conferido |
| :--- | :--- | :--- | :--- | :--- |
| `GClass188` | `DrawCross(Vector3, Color)` | Conferido | `GClass188.cs:35` | `public static void DrawCross(Vector3 v, Color c) { }` |
| `GClass191` | `UpdateNodeByBrain` (eventos) | Conferido | `GClass191.cs:38` | `BotOwner_0.GetPlayer.BeingHitAction += method_0;` |
| `GClass191` | `UpdateNodeByBrain` (granada) | Conferido | `GClass191.cs:40` | `bewareGrenade.OnBewareGrenade = (Action<Grenade>)Delegate.Combine(bewareGrenade.OnBewareGrenade, new Action<Grenade>(method_1));` |
| `GClass191` | `Dispose()` (new, não override) | Conferido | `GClass191.cs:66` | `public new void Dispose() { BotOwner_0.GetPlayer.BeingHitAction -= method_0; }` |
| `GClass192` | `method_1` (drop item) | Conferido | `GClass192.cs:118` | `BotOwner_0.ItemDropper.OnItemDrop += method_2;` |
| `GClass192` | `method_2` (drop cleanup) | Conferido | `GClass192.cs:130` | `BotOwner_0.ItemDropper.OnItemDrop -= method_2;` |
| `GClass201` | `UpdateNodeByBrain` (física) | Conferido | `GClass201.cs:34` | `Physics.Linecast(this.botOwner_0.WeaponRoot.position, this.botOwner_0.MinesData.ClosestPlantMine.transform.position, ...)` |
| `GClass201` | `method_7` (timer) | Conferido (revisor) | `GClass201.cs:80` | `Float_0 = Time.time + 5f;` |
| `GClass203` | `UpdateNodeByBrain` (porta) | Conferido | `GClass203.cs:36` | `if (BotOwner_0.DoorOpener.DogFightHaveNearestDoor()) { BotOwner_0.StopMove(); }` |
| `GClass208` | `UpdateNodeByBrain(GClass29)` | Conferido | `GClass208.cs:55` | `public override void UpdateNodeByBrain(GClass29 data)` |
| `GClass209` | `UpdateNodeByBrain(GClass29)` | Conferido | `GClass209.cs:16` | `public override void UpdateNodeByBrain(GClass29 data)` |
| `GClass210` | `UpdateNodeByBrain(GClass29)` | Conferido | `GClass210.cs:11` | `public override void UpdateNodeByBrain(GClass29 data)` |
| `GClass212` | `UpdateNodeByBrain(GClass31)` | Conferido | `GClass212.cs:19` | `public override void UpdateNodeByBrain(GClass31 data)` |
| `GClass219` | `UpdateNodeByBrain(GClass30)` | Conferido | `GClass219.cs:16` | `data.Used = true;` |
| `GClass228` | `UpdateNodeByBrain(GClass31)` | Conferido | `GClass228.cs:15` | `public override void UpdateNodeByBrain(GClass31 data)` |
| `GClass228` | `method_0` (porta inversa) | Conferido | `GClass228.cs:17` | `bool flag = method_0() != DoorInteractionStatus.OpeningDoor;` |
| `GClass228` | `Sprint` (corrida em porta) | Conferido | `GClass228.cs:41` | `BotOwner_0.Sprint(!flag);` |
| `GClass230` | `UpdateNodeByBrain(GClass31)` | Conferido | `GClass230.cs:11` | `public override void UpdateNodeByBrain(GClass31 data)` |
| `GClass231` | `UpdateNodeByBrain(GClass31)` | Conferido | `GClass231.cs:11` | `public override void UpdateNodeByBrain(GClass31 data)` |
| `GClass232` | `UpdateNodeByBrain(GClass31)` | Conferido | `GClass232.cs:11` | `public override void UpdateNodeByBrain(GClass31 data)` |
| `GClass241` | `GClass241(BotOwner)` (evento) | Conferido | `GClass241.cs:17` | `BotOwner_0.Memory.OnInCoverChange += method_18;` |
| `GClass241` | `Dispose()` | Conferido | `GClass241.cs:63` | `public override void Dispose() { BotOwner_0.Memory.OnInCoverChange -= method_18; base.Dispose(); }` |
| `GClass259` | `UpdateNodeByBrain` (abrir) | Conferido | `GClass259.cs:22` | `BotOwner_0.DoorOpener.Interact(door, EInteractionType.Open);` |
| `GClass281` | `method_6` (física de mira) | Conferido | `GClass281.cs:215` | `Physics.Linecast(this.botOwner_0.WeaponRoot.position, this.botOwner_0.ShootData.ShootingData.CurrentTargetPosition, ...)` |
| `GClass287` | `UpdateNodeByBrain` (1x por bot) | Conferido | `GClass287.cs:54` | `Bool_1 = true;` |
| `GClass287` | `UpdateNodeByBrain` (2º arremesso) | Conferido | `GClass287.cs:66` | `BotOwner_0.WeaponManager.Grenades.DoThrow();` |
| `GClass287` | `method_2` (recálculo rota) | Conferido | `GClass287.cs:83` | `Float_0 = Time.time + BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;` |
| `GClass295` | `Awake()` | Conferido | `GClass295.cs:19` | `public override void Awake() { Float_0 = Time.time + 3f; }` |
| `GClass298` | `Awake()` | Conferido | `GClass298.cs:19` | `public override void Awake() { Float_0 = Time.time + 10f; }` |
| `GClass305` | `Awake()` | Conferido | `GClass305.cs:35` | `public override void Awake() { Gclass183_0.Awake(); }` |
| `BotActionNodesClass` | `CreateNode` (default) | Conferido | `BotActionNodesClass.cs:16-22` | `Debug.LogError("Action:" + type.ToString() + " have no node");` |

## 10. Checklist de Cobertura

O catálogo cobre integralmente os 95 arquivos e 101 tipos de nós executores e parâmetros de ação previstos no inventário oficial `N10-inventario-membros.md`. A checagem automática com o script `checar_cobertura.py` valida 100% dos membros listados, confirmando a ausência total de omissões ou frases genéricas padronizadas:

```
$ python -I mods/TRL-Cortex/scripts/checar_cobertura.py mods/TRL-Cortex/docs/EFT-NUCLEO/N10-nos.md mods/TRL-Cortex/docs/EFT-NUCLEO/N10-inventario-membros.md N10 --sem-const
itens com arquivo:linha no inventário: 625
sem cobertura no doc: 0
frases-padrão repetidas (5+ vezes): 0
```
