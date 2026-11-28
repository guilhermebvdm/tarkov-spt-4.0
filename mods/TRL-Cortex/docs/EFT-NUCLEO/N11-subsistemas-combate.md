---
title: EFT núcleo — N11 — Subsistemas de combate e reações
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-29
authors: [Saraiva, Gemini, Claude]
status: aprovado (2026-10-29)
executor: Gemini (descrições do catálogo) · Claude (§1, §2, §4)
---

# EFT núcleo — N11 — Subsistemas de combate e reações

> Documento baseado no esqueleto gerado por `mods/TRL-Cortex/scripts/gerar_esqueleto.py` em 2026-10-29. Tudo que não era marcador foi copiado do código ou do il-index: títulos de tipo, linhas de membro até o `—` e blocos "Fatos copiados" foram estritamente preservados.

## 1. Resumo

Os 27 arquivos do bloco são subsistemas que o `BotOwner.Create` instancia para cada bot (chamadores de `.ctor` no catálogo). Nenhum roda sozinho no laço do bot. Entram por três portas:
- um **nó** que os chama a cada frame enquanto a decisão dura;
- uma **camada** que os consulta ao decidir;
- um **evento** de outro objeto: um jogador, o grupo, o `BotEventHandler` global ou o controle de recortes do NavMesh.

A tabela da §2 resume quem chama cada um.

**Achados que entram no índice:**
1. **Bot chamado para ajudar fica preso ao chamador morto.** `BotCalledData.method_1` só solta o chamador ao receber `Disposed`, mas o `BotOwner.Dispose` zera o `OnBotStateChange` (`BotOwner.cs:723`) antes de mudar o estado (`BotOwner.cs:729`). O ajudante fica com `Caller` preenchido e por isso recusa novos pedidos (`BotCalledData.cs:124-127`). Ele também continua inscrito no grupo do morto (`BotCalledData.cs:140`, `BotCalledData.cs:143`). O mesmo defeito afeta o `GClass431` (`BossBoarSniper`, `GClass431.cs:60-66`), fora do bloco.
2. **A supressão com metralhadora fixa para sempre em 3 s.** `BotSuppressStationary.method_2` nunca é inscrito: só existe o `-=` (`BotSuppressStationary.cs:77`). Por isso o `LastHitTargetTime` fica em 0, e o `GClass81.EndSuppressStationary` encerra com `"noHit"` 3 s depois de começar (`GClass81.cs:117`), acertando ou não.
3. **Perto de minas, a checagem roda a cada frame e aloca.** `BotBewarePlantedMine.Update` é chamado pelos 46 chamadores do `method_0`, quase todos nós de movimento (via `GClass200-1.cs:20` e `GClass200-1.cs:28`). Longe de minas, ele sai cedo (`BotBewarePlantedMine.cs:94-97`). Com mina no voxel e caminho em andamento, porém, sai sem armar o temporizador em dois pontos (`BotBewarePlantedMine.cs:104-107` e `BotBewarePlantedMine.cs:132-135`). Nesses casos repete a cada frame, com `new List<Vector3>()` a cada chamada (`BotBewarePlantedMine.cs:112`). A chance de ignorar o tripwire é sorteada de novo a cada frame.
4. **A camada de emboscada do Tagilla trava em `attackMoving`.** O `GClass459.EndOneMeleeAttack` limpa a `DecisionQueue` e enfileira `attackMoving` (`GClass459.cs:257-258`). O `GClass160.GetDecision` devolve o `Peek()` enquanto a fila não está vazia (`GClass160.cs:105-107`), e ninguém chama `Dequeue`. A fila não cresce (tem no máximo 1 item), mas, depois da primeira vez, essa camada sempre devolve `attackMoving`. Falta confirmar em jogo.
5. **A busca de ponto de ataque ignora o temporizador quando o bot está sem cobertura.** O `BotAttackManager.TryPointGetting` tem 1 s de intervalo, mas a condição também deixa passar `!HaveCover` (`BotAttackManager.cs:44`, `BotAttackManager.cs:61`). Chamado por nó (ex.: `GClass205.cs:106`), vira uma busca de cobertura (`GetCoverPointMain`) a cada frame enquanto o bot não tem cobertura. Falta medir.
6. **Código sem uso:**
   - `BotNeutralsCheskData.ManualUpdate` não tem chamador.
   - `BotFlashGrenade.ShallShoot` não tem chamador, então o tiro às cegas sob flash não é usado.
   - `BotSuppressGrenade.Init(Vector3, AIGreandeAng)` não tem chamador.

**O que foi descartado:** o vazamento do `BotReceiver` em bot pré-ativo não existe. A inscrição só acontece na ativação (ver §4.2).

## 2. Quem chama

Chamadores externos tirados do il-index (lista completa no catálogo, em cada método). "Nó" = chamado a cada frame enquanto a decisão dura; "camada" = chamado quando a camada decide ou busca ponto. Todos são criados no `BotOwner.Create`.

| Subsistema | Entra por (chamador externo) | Frequência e trava interna |
|---|---|---|
| `BewareArtillery` | `UpdateByNode` ← `GClass230` (nó `runAwayArtillery`); `IsCoverSafe` ← `GClass48` | Nó; cobertura reconferida a cada 0,5 s, nova busca a cada 10 a 15 s, `Linecast` guardado por 2 s |
| `BotAmbushData` | `TryGetAmbushPoint` ← `GClass160`/`GClass161`/`GClass162.FindPoint` | Camada, ao buscar ponto |
| `BotAssaultBuildingData` | `PeriodCheckStart` ← `GClass43.ManualUpdate` (`ControlBuildingLayer`) | Camada; trava de 3 s |
| `BotAssaultDangerArea` | `SetActivaArea` ← construtor do `MiniAssaultBotsGroup`; `GetCloseCover` ← `GClass39.FindPoint` (`AssaultHaveEnemyLayer`) | Camada; trava de 3 s |
| `BotAttackManager` | `TryPointGetting` ← `BotRun`, `GClass39`, `GClass103`, `GClass158`, `GClass160`–`GClass162`, `GClass172`, `GClass205`, `GClass236`, `GClass513` e outros; `PointToGo` ← nós `GClass207`, `GClass208`, `GClass212`, `GClass258` | Nó e camada; trava de 1 s **ignorada sem cobertura** (§1, achado 5) |
| `BotBewareBTR` | `UpdateByNode` ← `GClass231` (nó `runAwayBTR`); `ShallRunAway` ← `GClass48` | Nó |
| `BotBewarePlantedMine` | `Update` ← `GClass200<T>.method_1`, via `method_0` dos 46 chamadores (quase todos nós de movimento) | **Todo frame de movimento**; trava só sem caminho ou após decidir (§1, achado 3) |
| `BotBtrData` | `SyncBotRotation`/`CanShoot` ← `GClass493.ManualUpdate`; `CanShoot` ← `ShootData.Shoot` | Por frame, só no bot que tripula o BTR |
| `BotCalcGoal` | `CalcGoalForBot` ← `BotsGroup.CalcGoalForBot` ← `BotOwner.CalcGoal` (temporizado por `UPDATE_GOAL_TIMER_SEC`), `BotHearingSensor`, `EnemyInfo.SetVisible` | Evento e temporizador; faz `Physics.Raycast` e `NavMesh.CalculatePath` |
| `BotCallForHelp` | `WantCallForSavages`/`CallForSavages` ← `GClass158`/`GClass159`/`GClass161`/`GClass162`; `FreeSavages` ← `GClass160` | Camada; chamado no máximo a cada 5 s, percorre **todos os bots** da raid; comprimento do caminho até o inimigo a cada 0,35 s |
| `BotCalledData` | `TryCall` ← `BotCallForHelp.method_3`, `ExUsecBrainClass`, `GClass430`, `GClass441`; lido por `GClass87` | Evento (pedido de ajuda) |
| `BotFlashGrenade` | `AddBlindEffect`/`AddSoundEffect` ← `GClass2080.ApplyLightAndSoundHealthEffects` | Evento (flash); `ShallShoot` sem chamador |
| `BotFriendlyTilt` | `ManualUpdate` ← `GClass262` (nó `friendlyTilt`); `TryAddRequest` ← `BotReceiver.method_4` | Nó e evento |
| `BotMinesData` | camadas de mina `GClass121`–`GClass127`, `GClass130`, `GClass131`; `StartPlant` ← `GClass272`; `PlantHereNow` ← chefes `GClass438`/`GClass442`; `ManualUpdate` ← `GClass122.EndPlantMine` | Camada e fim de plantio |
| `BotMinesRealtimePlaceFinder` | `TryFindAndPlant` ← `GClass127.method_16` | Camada |
| `BotSecondWeaponData` | `StartDo` ← `BotFriendChecker.ManualUpdate`; `ManualUpdate` ← `GClass271` (nó `watchSecondWeapon`) | Nó |
| `BotShootFromPlace` | `CheckTarget` ← `GClass276.method_1` (nó `shootFromPlace`) | Nó; trava de 2 s |
| `BotSmokeGrenade` | `SmokeEnter`/`SmokeExit` ← `BotsSmokesVisionSystem`; `ShallShoot` ← camadas `GClass46`, `GClass141`, `GClass142`, `GClass145`, `GClass158`, `GClass160`–`GClass163`, `Class99`, `Class104` | Evento e camada; trava `SMOKE_CHECK_DELTA` |
| `BotSuppressGrenade` | `Init` ← `GClass158`, `GClass161`, `GClass162`, `GClass62` | Camada |
| `BotSuppressStationary` | `SetTargetGetter` ← `ExUsecBrainClass`, `GClass430`, `GClass82`; `HaveEnemy`/`LastHitTargetTime` ← `GClass81.EndSuppressStationary` | Camada (§1, achado 2) |
| `BotTurnAwayLight` | `Activate` ← `BotBewareGrenade.TurnAwayFlash`; `Update` ← `GClass288` (nó `turnAwayLight`) | Evento e nó |
| `BotNeutralsCheskData` | `CanSeeNeautral` ← `BotGiftData`; `IsInPeriod` ← `GClass278.Look` | `ManualUpdate` sem chamador |
| `LookData` | `SetLookPointByHearing` ← `BotGoToPointData`, `BotPlayerFollowData`, `BotSearchData`, `BotPriorityAxeTarget`, `GClass160`, nós `GClass197`/`GClass198`/`GClass203`/`GClass205`/`GClass209` | Nó; trava `WAIT_NEW_SENSOR × (aleatório + 0,2)` |
| `DecisionQueue` | `Clear`/`Enqueue` ← `GClass459.EndOneMeleeAttack`; `Peek` ← `GClass160.GetDecision` | Tagilla (§1, achado 4) |
| `BotVoxelesPersonalData` | `GetVoxelSafe` ← `BotMover`, `BotCoversData`, `BotCoverSearchInfo`; `SetCurrectVoxel` ← `GClass588.SetPos` | Movimento e cobertura |
| `BotNavMeshCutterController` | handler ← `GClass636.OnCutComplete` (bot removido dentro de área de recorte) | Evento (§4.4) |
| `BotReceiver` | `Init` ← `BotOwner.method_10`; handlers ← 4 eventos do `BotEventHandler` | Evento (frase, gesto, inclinação, mira) |

## 3. Catálogo

## `BewareArtillery` — Proteção contra bombardeio de artilharia

`BewareArtillery.cs`, 97 linhas, herda de `GClass429`. Declaração: `public class BewareArtillery : GClass429` (`BewareArtillery.cs:6`), corpo até `:97`.

Avalia o risco de bombardeio de artilharia e morteiro sobre o bot a partir de zonas de perigo ativas no mapa. Verifica periodicamente por meio de testes físicos de oclusão se a cobertura atual do combatente oferece proteção real contra os disparos aéreos. Quando a posição se torna insegura ou o bot se vê vulnerável, comanda a fuga e a busca de novo abrigo fora do raio letal.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (CoverSaveAndHasPathLastCheckTime < Time.time)` (`BewareArtillery.cs:36`), `CoverSaveAndHasPathLastCheckTime = Time.time + 0.5f;` (`BewareArtillery.cs:41`), `LastFindNewCoverTime = Time.time + UnityEngine.Random.Range(10f, 15f);` (`BewareArtillery.cs:61`), `if (LineCastResult.nextCheck > Time.time)` (`BewareArtillery.cs:79`), `LineCastResult.nextCheck = Time.time + 2f;` (`BewareArtillery.cs:83`)
  - Laços: `foreach (KeyValuePair<string, List<CustomNavigationPoint>> activeZonesSpottedCover in BotOwner_0.ArtilleryDangerPlace.ActiveZonesS …` (`BewareArtillery.cs:84`)
  - Física e navegação: `LineCastResult.lastResult = Physics.Linecast(zoneData.Position, cover.Position + Vector3.up, LayerMaskClass.HighPolyWithTerrainMask);` (`BewareArtillery.cs:88`)
- **Estado:**
  - `LastSafeResult` (`BewareArtillery.cs:12`): `public bool LastSafeResult;` — Armazena o resultado booleano da última avaliação de segurança da cobertura atual contra zonas de bombardeio.
  - `CoverSaveAndHasPathLastCheckTime` (`BewareArtillery.cs:15`): `public float CoverSaveAndHasPathLastCheckTime;` — Timestamp de controle que limita a rechecagem periódica da segurança da cobertura atual em intervalos de 0.5 segundos.
  - `LastFindNewCoverTime` (`BewareArtillery.cs:18`): `public float LastFindNewCoverTime;` — Timestamp que agenda a próxima busca de novo abrigo ao ar livre, sorteado entre 10 e 15 segundos à frente para evitar sobrecarga.
- **Métodos:**
  - `BewareArtillery` (`BewareArtillery.cs:20`): `public BewareArtillery(BotOwner owner)` — Construtor que inicializa o subsistema com o BotOwner informado.
  - `UpdateByNode` (`BewareArtillery.cs:25`): `public void UpdateByNode()` — Chamado por GClass230 a cada frame para invocar method_0 e acionar BotRun.RunAwayGrenade para evasão imediata. chamadores (il-index): `GClass230::UpdateNodeByBrain`
  - `method_0` (`BewareArtillery.cs:31`): `public void method_0()` — Executa a validação periódica da cobertura atual e, se for insegura, busca novo ponto de abrigo fora do raio das zonas de artilharia e comanda o deslocamento. chamadores (il-index): `BewareArtillery::UpdateByNode`
  - `IsCoverSafe` (`BewareArtillery.cs:77`): `public bool IsCoverSafe(CustomNavigationPoint cover)` — Realiza Physics.Linecast entre a origem da zona de perigo e o ponto de abrigo com LayerMaskClass.HighPolyWithTerrainMask, armazenando o resultado por 2 segundos. chamadores (il-index): `BewareArtillery::method_0` ×2, `GClass48::method_13`, `GClass48::method_17`
- **Para o Cortex:** Útil para integrar suporte tático a bombardeios dinâmicos, devendo-se ter cuidado com os custos de busca de coberturas e múltiplos Linecasts por zona.

## `BotAmbushData` — Ponto intermediário de emboscada

`BotAmbushData.cs`, 72 linhas, herda de `GClass429`. Declaração: `public class BotAmbushData : GClass429` (`BotAmbushData.cs:5`), corpo até `:72`.

Calcula e gerencia pontos de emboscada posicionados a meio caminho entre o bot e seu inimigo ou alvo principal. Fornece critérios específicos de busca de cobertura com nível restrito de perigo (máximo 1). Permite que classes de movimento e nós de emboscada obtenham um abrigo tático seguro.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Estado:**
  - `MAX_AMBUSH_DANGER_LEVEL` (`BotAmbushData.cs:8`): `public const int MAX_AMBUSH_DANGER_LEVEL = 1;` — Constante numérica que limita o nível máximo aceitável de perigo da cobertura de emboscada ao valor 1.
  - `CoverInMiddle` (`BotAmbushData.cs:11`): `public CustomNavigationPoint CoverInMiddle;` — Armazena o ponto de navegação intermediário selecionado para estabelecer a posição de emboscada.
- **Métodos:**
  - `BotAmbushData` (`BotAmbushData.cs:13`): `public BotAmbushData(BotOwner owner)` — Construtor que recebe o BotOwner e delega para a classe base GClass429.
  - `TryGetAmbushPoint` (`BotAmbushData.cs:18`): `public bool TryGetAmbushPoint(out CustomNavigationPoint ambushPoint)` — Tenta retornar o ponto de emboscada em CoverInMiddle, invalidando-o se o ponto já tiver sido avistado por oponentes. chamadores (il-index): `GClass160::FindPoint`, `GClass161::FindPoint`, `GClass162::FindPoint`
  - `SetCoverAtMiddle` (`BotAmbushData.cs:35`): `public void SetCoverAtMiddle(CustomNavigationPoint coverInMiddle)` — Define manualmente o ponto de navegação intermediário para a emboscada. chamadores (il-index): `GClass160::FindPoint`, `GClass160::method_16`
  - `GetCoverSearchData` (`BotAmbushData.cs:40`): `public CoverSearchData GetCoverSearchData()` — Monta a estrutura CoverSearchData configurada com ponto central equidistante entre o bot e o alvo e etiqueta de busca Ambush. chamadores (il-index): `GClass160::FindPoint`
  - `HaveCover` (`BotAmbushData.cs:68`): `public bool HaveCover()` — Indica se existe uma cobertura intermediária previamente atribuída e pronta para uso. chamadores (il-index): `GClass160::method_15`
- **Para o Cortex:** Estrutura leve e direta que pode ser adotada para avanços cautelosos ou emboscadas dinâmicas sem complexidade adicional.

## `BotAssaultBuildingData` — Assalto sincronizado a edifícios

`BotAssaultBuildingData.cs`, 95 linhas, herda de `GClass429`. Declaração: `public class BotAssaultBuildingData(BotOwner owner) : GClass429(owner)` (`BotAssaultBuildingData.cs:5`), corpo até `:95`.

Coordena ataques conjuntos de esquadrão contra inimigos abrigados no interior de estruturas. Avalia periodicamente se quase todos os integrantes do grupo estão em cobertura e agrupados a menos de 25 metros entre si. Ao confirmar as condições táticas, engatilha o modo de invasão por um período estipulado de 60 segundos.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (IsActive_1 || WantAssault > Time.time)` (`BotAssaultBuildingData.cs:39`), `WantAssault = Time.time + 3f;` (`BotAssaultBuildingData.cs:43`), `if (goalEnemy == null || Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal > 3f)` (`BotAssaultBuildingData.cs:45`)
  - Laços: `for (int i = 0; i < BotOwner_0.BotsGroup.MembersCount; i++)` (`BotAssaultBuildingData.cs:51`), `for (int j = i; j < BotOwner_0.BotsGroup.MembersCount; j++)` (`BotAssaultBuildingData.cs:58`), `for (int i = 0; i < BotOwner_0.BotsGroup.MembersCount; i++)` (`BotAssaultBuildingData.cs:75`)
- **Estado:**
  - `IsActive_1` (`BotAssaultBuildingData.cs:8`): `public bool IsActive_1;` — Sinalizador booleano privado que registra se o modo de assalto à construção está em andamento ativo.
  - `Timer` (`BotAssaultBuildingData.cs:11`): `public GClass641.IBotTimer Timer;` — Referência de temporizador da interface IBotTimer associada ao controle de tempo de ataque.
  - `TaskId` (`BotAssaultBuildingData.cs:14`): `public int TaskId = -1;` — Identificador da tarefa agendada no AITaskManager para desativação automática do assalto após o término do período.
  - `WantAssault` (`BotAssaultBuildingData.cs:17`): `public float WantAssault;` — Timestamp que impõe intervalo de 3 segundos entre verificações consecutivas de início de assalto.
  - `ATTACK_PERIOD` (`BotAssaultBuildingData.cs:20`): `public const float ATTACK_PERIOD = 60f;` — Duração padrão do assalto ao edifício, fixada em 60 segundos.
  - `SDIST_TO_START_ATTACK` (`BotAssaultBuildingData.cs:23`): `public const float SDIST_TO_START_ATTACK = 625f;` — Distância máxima quadrática permitida entre os membros do grupo para autorizar o assalto, fixada em 625 metros quadrados (25 metros lineares).
  - `IsActive` (`BotAssaultBuildingData.cs:25`): `public bool IsActive => IsActive_1;` — Propriedade pública que expõe o estado booleano de atividade mantido em IsActive_1.
- **Métodos:**
  - `StartFor` (`BotAssaultBuildingData.cs:27`): `public void StartFor(float period)` — Ativa o estado de assalto e agenda tarefa com retorno automático em method_1 ao final do período especificado. chamadores (il-index): `BotAssaultBuildingData::method_0`
  - `PeriodCheckStart` (`BotAssaultBuildingData.cs:37`): `public void PeriodCheckStart()` — Verifica periodicamente a cada 3 segundos se o esquadrão atende aos requisitos de abrigo e proximidade mútua para iniciar o ataque conjunto. chamadores (il-index): `GClass43::ManualUpdate`
  - `method_0` (`BotAssaultBuildingData.cs:73`): `public void method_0()` — Itera por todos os integrantes do BotsGroup e inicia o assalto sincronizado com duração de 60 segundos em cada um. chamadores (il-index): `BotAssaultBuildingData::PeriodCheckStart`
  - `Stop` (`BotAssaultBuildingData.cs:81`): `public void Stop()` — Cancela a tarefa agendada no AITaskManager e desliga o estado de atividade do assalto. chamadores (il-index): **nenhum**
  - `method_1` (`BotAssaultBuildingData.cs:87`): `public void method_1()` — Ação invocada ao término do temporizador de ataque para desativar a flag IsActive_1. chamadores (il-index): `BotAssaultBuildingData::StartFor` (ponteiro)
  - `Dispose` (`BotAssaultBuildingData.cs:92`): `public void Dispose()` — Método de liberação de recursos do subsistema com corpo vazio. chamadores (il-index): `EFT.BotOwner::Dispose`
- **Para o Cortex:** Mecanismo de coordenação em grupo valioso para invadir salas, podendo ser refinado com seleções de brechas e sincronismo de granadas.

## `BotAssaultDangerArea` — Contenção de área de perigo

`BotAssaultDangerArea.cs`, 73 linhas, herda de `GClass429`. Declaração: `public class BotAssaultDangerArea : GClass429` (`BotAssaultDangerArea.cs:5`), corpo até `:73`.

Gerencia o posicionamento em coberturas ao redor de uma área perigosa designada pelo MiniAssaultBotsGroup. Encontra posições de retenção e abrigo a aproximadamente 20 metros do ponto de assalto. Permite alternar o status do assalto e verificar o término do tempo de espera em posição.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (LastEndHoldPos < Time.time)` (`BotAssaultDangerArea.cs:56`), `LastEndHoldPos = Time.time + 3f;` (`BotAssaultDangerArea.cs:58`), `if (PointToBeClose == null && LastCHeckHoldPoint < Time.time)` (`BotAssaultDangerArea.cs:66`), `LastCHeckHoldPoint = Time.time + 3f;` (`BotAssaultDangerArea.cs:68`)
- **Estado:**
  - `DIST_TO_COME_CLOSE` (`BotAssaultDangerArea.cs:8`): `public const float DIST_TO_COME_CLOSE = 20f;` — Constante de aproximação que fixa a distância desejada da cobertura em 20 metros da área de assalto.
  - `PointToBeClose` (`BotAssaultDangerArea.cs:11`): `public CustomNavigationPoint PointToBeClose;` — Ponto de navegação selecionado como abrigo próximo à área de contenção.
  - `LastEndHoldPos` (`BotAssaultDangerArea.cs:14`): `public float LastEndHoldPos;` — Timestamp de controle que autoriza o término da posição de espera a cada 3 segundos.
  - `LastCHeckHoldPoint` (`BotAssaultDangerArea.cs:17`): `public float LastCHeckHoldPoint;` — Timestamp que controla o intervalo de 3 segundos para reavaliação do ponto de cobertura caso esteja nulo.
  - `AssaultGroup` (`BotAssaultDangerArea.cs:20`): `public MiniAssaultBotsGroup AssaultGroup { get; set; }` — Propriedade que referencia o grupo tático MiniAssaultBotsGroup associado a esta área de assalto.
  - `HaveTarget` (`BotAssaultDangerArea.cs:22`): `public bool HaveTarget => AssaultGroup != null;` — Propriedade booleana que verifica se há um grupo de assalto ativo vinculado.
  - `ShallAssault` (`BotAssaultDangerArea.cs:24`): `public EBotAssaultAreaStatus ShallAssault => AssaultGroup.Status;` — Propriedade que consulta o status operacional EBotAssaultAreaStatus fornecido pelo AssaultGroup.
- **Métodos:**
  - `BotAssaultDangerArea` (`BotAssaultDangerArea.cs:26`): `public BotAssaultDangerArea(BotOwner owner)` — Construtor que recebe o BotOwner e inicializa a classe base.
  - `AreaCompleted` (`BotAssaultDangerArea.cs:31`): `public void AreaCompleted()` — Redefine o AssaultGroup como nulo sinalizando que o assalto à área foi concluído. chamadores (il-index): **nenhum**
  - `FindCover` (`BotAssaultDangerArea.cs:36`): `public void FindCover()` — Calcula um vetor em direção à área de assalto recuado em 20 metros e obtém o CustomNavigationPoint mais próximo. chamadores (il-index): `BotAssaultDangerArea::GetCloseCover`
  - `Activate` (`BotAssaultDangerArea.cs:44`): `public void Activate()` — Inicializa o subsistema garantindo que AssaultGroup comece como nulo. chamadores (il-index): `EFT.BotOwner::method_10`
  - `SetActivaArea` (`BotAssaultDangerArea.cs:49`): `public void SetActivaArea(MiniAssaultBotsGroup botZoneDangerArea)` — Associa o MiniAssaultBotsGroup da zona de perigo como grupo ativo. chamadores (il-index): `MiniAssaultBotsGroup::.ctor`
  - `ShallEndHoldPosition` (`BotAssaultDangerArea.cs:54`): `public bool ShallEndHoldPosition()` — Avalia se o intervalo de 3 segundos expirou e agenda o próximo ciclo caso o bot deva encerrar a espera. chamadores (il-index): **nenhum**
  - `GetCloseCover` (`BotAssaultDangerArea.cs:64`): `public CustomNavigationPoint GetCloseCover()` — Retorna o ponto de cobertura próximo, recalculando-o a cada 3 segundos se estiver nulo. chamadores (il-index): `GClass39::FindPoint`
- **Para o Cortex:** Estrutura útil para cercos perimetrais de construções e áreas confinadas antes de invadir.

## `BotAttackManager` — Obtenção de posições de ataque

`BotAttackManager.cs`, 151 linhas. Declaração: `public class BotAttackManager` (`BotAttackManager.cs:6`), corpo até `:151`.

Centraliza a seleção e requisição de pontos de cobertura para avanço e disparo contra inimigos. Oferece múltiplas sobrecargas de TryPointGetting com limitação temporal de 1 segundo para evitar consultas repetitivas de malha. Determina dinamicamente coberturas de ataque ou ocultação conforme a tática e o estado de saúde do bot.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (UpdatePointTimer < Time.time || !Owner.Memory.BotCurrentCoverInfo.HaveCover)` (`BotAttackManager.cs:44`), `UpdatePointTimer = Time.time + 1f;` (`BotAttackManager.cs:46`), `if (UpdatePointTimer < Time.time || !Owner.Memory.BotCurrentCoverInfo.HaveCover || recalcNoTimer)` (`BotAttackManager.cs:61`), `UpdatePointTimer = Time.time + 1f;` (`BotAttackManager.cs:63`), `UpdatePointTimer = Time.time - 1f;` (`BotAttackManager.cs:84`), `else if (Time.time - Owner.BotsGroup.EnemyLastSeenTimeReal > Owner.Settings.FileSettings.Mind.FIND_COVER_TO_GET_POSITION_WITH_SHOOT)` (`BotAttackManager.cs:101`)
- **Estado:**
  - `UPDATE_TIME` (`BotAttackManager.cs:9`): `public const float UPDATE_TIME = 1f;` — Constante de intervalo que estipula o atraso padrão de 1 segundo entre atualizações sucessivas de posição.
  - `Owner` (`BotAttackManager.cs:12`): `public BotOwner Owner;` — Referência direta à entidade BotOwner controlada por este gerenciador de ataque.
  - `UpdatePointTimer` (`BotAttackManager.cs:15`): `public float UpdatePointTimer;` — Timestamp que restringe a frequência de requisições de novas posições pelo CoverPointMaster.
  - `LastFailSearch` (`BotAttackManager.cs:18`): `public float LastFailSearch { get; set; }` — Timestamp que registra o momento da última tentativa frustrada de encontrar uma cobertura válida.
- **Métodos:**
  - `BotAttackManager` (`BotAttackManager.cs:20`): `public BotAttackManager(BotOwner owner)` — Construtor que associa a instância hospedeira de BotOwner ao gerenciador.
  - `TryPointGetting` (`BotAttackManager.cs:25`): `public void TryPointGetting(bool withShoot, CoverSearchType searchType, ShootPointClass shoot2point, float deistStartSearchSqr, Ac …` — Sobrecarga que traduz o booleano withShoot para CoverShootType e inicia a busca a partir da posição atual do bot. chamadores (il-index (sobrecargas com o mesmo nº de parâmetros somadas)): `BotAttackManager::TryPointGetting`, `BotRun::method_0`, `GClass103::method_18`, `GClass205::UpdateNodeByBrain`, `GClass236::method_17`, `GClass39::GetDecision` ×2, `GClass513::Update`, `GClass158::method_24` e mais 6
  - `TryPointGetting` (`BotAttackManager.cs:31`): `public void TryPointGetting(CoverShootType coverShootType, CoverSearchType searchType, ShootPointClass shoot2point, float deistSta …` — Sobrecarga que recebe o tipo de tiro e utiliza a posição atual do bot sem recalcular fora do timer. chamadores (il-index (sobrecargas com o mesmo nº de parâmetros somadas)): `BotAttackManager::TryPointGetting`, `BotRun::method_0`, `GClass103::method_18`, `GClass205::UpdateNodeByBrain`, `GClass236::method_17`, `GClass39::GetDecision` ×2, `GClass513::Update`, `GClass158::method_24` e mais 6
  - `TryPointGetting` (`BotAttackManager.cs:36`): `public void TryPointGetting(Vector3 centerPos, bool withShoot, float distStart2SerachSqr, CoverSearchType searchType, ShootPointCl …` — Sobrecarga que aceita um centro espacial customizado e converte withShoot em CoverShootType para delegar a busca. chamadores (il-index (sobrecargas com o mesmo nº de parâmetros somadas)): `BotAttackManager::TryPointGetting`, `BotRun::method_0`, `GClass103::method_18`, `GClass205::UpdateNodeByBrain`, `GClass236::method_17`, `GClass39::GetDecision` ×2, `GClass513::Update`, `GClass158::method_24` e mais 6
  - `TryPointGetting` (`BotAttackManager.cs:42`): `public void TryPointGetting(CoverSearchData searchData, Action<CustomNavigationPoint> OnFind, Action OnFail)` — Sobrecarga primária com estrutura CoverSearchData que consulta CoverPointMaster respeitando o temporizador de 1 segundo. chamadores (il-index): `GClass172::GetDecision`
  - `TryPointGetting` (`BotAttackManager.cs:59`): `public void TryPointGetting(Vector3 centerPos, CoverShootType coverShootType, float distStart2SerachSqr, CoverSearchType searchTyp …` — Sobrecarga detalhada que constrói CoverSearchData considerando amigos próximos e aciona os callbacks OnFind ou OnFail. chamadores (il-index (sobrecargas com o mesmo nº de parâmetros somadas)): `BotAttackManager::TryPointGetting`, `BotRun::method_0`, `GClass103::method_18`, `GClass205::UpdateNodeByBrain`, `GClass236::method_17`, `GClass39::GetDecision` ×2, `GClass513::Update`, `GClass158::method_24` e mais 6
  - `PointAndPathDetecting` (`BotAttackManager.cs:77`): `public void PointAndPathDetecting()` — Comanda o deslocamento imediato do bot para o ponto de cobertura atual registrado em CurCustomCoverPoint. chamadores (il-index): **nenhum**
  - `UpdateNextTick` (`BotAttackManager.cs:82`): `public void UpdateNextTick()` — Redefine UpdatePointTimer para o passado forçando a reavaliação de ponto no próximo frame do nó. chamadores (il-index): `GClass205::UpdateNodeByBrain` ×2, `GClass208::method_8`, `GClass236::MoveToMainTarget` ×2, `GClass239::MoveToMainTarget` ×2
  - `PointToGo` (`BotAttackManager.cs:88`): `public CustomNavigationPoint PointToGo()` — Calcula e retorna a melhor cobertura de deslocamento baseando-se na tática atual, visibilidade do inimigo e necessidade de cura. chamadores (il-index): `GClass207::method_5`, `GClass208::method_6`, `GClass212::method_6`, `GClass258::UpdateNodeByBrain`
  - `CheckDestinations` (`BotAttackManager.cs:138`): `public CustomNavigationPoint CheckDestinations()` — Avalia destinos potenciais de cobertura com alvo inimigo sensoriado utilizando busca balanceada entre tiro e ocultação. chamadores (il-index): **nenhum**
- **Para o Cortex:** Subsistema central na escolha de coberturas dinâmicas em combate, devendo ser integrado ao sistema de tiro proprietário do mod.

## `BotBewareBTR` — Evasão de blindado BTR

`BotBewareBTR.cs`, 80 linhas, herda de `GClass429`. Declaração: `public class BotBewareBTR : GClass429` (`BotBewareBTR.cs:6`), corpo até `:80`.

Monitora a proximidade do veículo blindado BTR em relação ao combatente. Determina se o bot deve fugir caso a distância quadrática seja menor que AVOID_BTR_RADIUS_SQR. Comanda a fuga rápida em direção a coberturas distantes do trajeto do veículo.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if ((((NextPossibleRunTime < Time.time) ? 1u : 0u) | 0u) != 0)` (`BotBewareBTR.cs:62`), `NextPossibleRunTime = Time.time + (flag ? 0.5f : DELTA_CALC_TIME);` (`BotBewareBTR.cs:65`)
- **Estado:**
  - `OnBewareGrenade` (`BotBewareBTR.cs:8`): `public Action<Grenade> OnBewareGrenade;` — Ação delegada para eventos de alerta de granada associados ao contexto de fuga.
  - `EndPeriodOfIgnore` (`BotBewareBTR.cs:11`): `public float EndPeriodOfIgnore;` — Timestamp que delimita o fim do período em que a aproximação do veículo pode ser ignorada.
  - `NextPossibleRunTime` (`BotBewareBTR.cs:14`): `public float NextPossibleRunTime;` — Timestamp que restringe o recálculo periódico da rota de fuga a cada 2 segundos.
  - `DELTA_CALC_TIME` (`BotBewareBTR.cs:17`): `public float DELTA_CALC_TIME = 2f;` — Intervalo temporal padrão de 2 segundos entre avaliações de pontos de fuga.
  - `DeltaGoCheck` (`BotBewareBTR.cs:20`): `public float DeltaGoCheck = 2f;` — Margem temporal de tolerância para verificação de deslocamento configurada em 2 segundos.
- **Métodos:**
  - `BotBewareBTR` (`BotBewareBTR.cs:34`): `public BotBewareBTR(BotOwner owner)` — Construtor que inicializa o componente com o BotOwner correspondente.
  - `ShallRunAway` (`BotBewareBTR.cs:39`): `public bool ShallRunAway()` — Avalia se o BTR está presente e a uma distância ao quadrado inferior ao limite configurado em AVOID_BTR_RADIUS_SQR. chamadores (il-index): `GClass48::GetDecision`, `GClass48::ShallUseNow`, `GClass48::method_16`, `GClass48::method_17`, `GClass48::method_18`
  - `UpdateByNode` (`BotBewareBTR.cs:52`): `public void UpdateByNode()` — Chamado a cada frame pelo nó GClass231 para executar method_0 e comandar corrida de evasão via RunAwayGrenade. chamadores (il-index): `GClass231::UpdateNodeByBrain`
  - `method_0` (`BotBewareBTR.cs:58`): `public void method_0()` — Busca cobertura segura contra o blindado se NextPossibleRunTime expirou e direciona o bot para o ponto selecionado. chamadores (il-index): `BotBewareBTR::UpdateByNode`
  - `method_1` (`BotBewareBTR.cs:76`): `public CustomNavigationPoint method_1()` — Retorna ponto de ocultação alternativo via FindHidePoint caso a busca principal não localize abrigo livre. chamadores (il-index): `BotBewareBTR::method_0`
- **Para o Cortex:** Essencial nos mapas Streets of Tarkov e Woods para evitar que bots sejam atropelados ou metralhados pelo BTR.

## `BotBewarePlantedMine` — Detecção e desativação de minas

`BotBewarePlantedMine.cs`, 201 linhas, herda de `GClass429`. Declaração: `public class BotBewarePlantedMine : GClass429` (`BotBewarePlantedMine.cs:8`), corpo até `:201`.

Detecta minas terrestres e tripwires plantados nas proximidades do trajeto do combatente. Permite desviar a rota ao redor de armadilhas ou selecionar uma mina no caminho para desarme. Coordena o processo de desativação física com temporizador de 5 segundos e chance configurável.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `NextCheck = Time.time + 0.3f;` (`BotBewarePlantedMine.cs:74`), `if (NextCheck > Time.time)` (`BotBewarePlantedMine.cs:89`), `NextCheck = Time.time + 0.5f;` (`BotBewarePlantedMine.cs:100`), `NextCheck = Time.time + 4f;` (`BotBewarePlantedMine.cs:140`), `NextCheck = Time.time + 2f;` (`BotBewarePlantedMine.cs:147`), `if (BotOwner_0.Memory.HaveEnemy && Time.time - BotOwner_0.Memory.GoalEnemy.PersonalLastSeenTime < POSSIBLE_TIME_ENEMY_TO_DEAC)` (`BotBewarePlantedMine.cs:157`), `if (DistCheck < Time.time)` (`BotBewarePlantedMine.cs:171`), `DistCheck = Time.time + 3f;` (`BotBewarePlantedMine.cs:173`), `if (DeativateFinish < Time.time)` (`BotBewarePlantedMine.cs:184`), `DeativateFinish = Time.time + 5f;` (`BotBewarePlantedMine.cs:198`)
  - Inscrições em evento: `BotOwner_0.VoxelesPersonalData.OnVoxelChange += method_1;` (`BotBewarePlantedMine.cs:46`), `Deactivating.OnDisposed -= method_0;` (`BotBewarePlantedMine.cs:55`), `Deactivating.OnDisposed += method_0;` (`BotBewarePlantedMine.cs:61`), `Deactivating.OnDisposed -= method_0;` (`BotBewarePlantedMine.cs:81`), `BotOwner_0.VoxelesPersonalData.OnVoxelChange -= method_1;` (`BotBewarePlantedMine.cs:83`)
  - Laços: `foreach (PlantedMineAIInfo item in nearestMines)` (`BotBewarePlantedMine.cs:113`)
  - Alocações: `List<Vector3> list = new List<Vector3>();` (`BotBewarePlantedMine.cs:112`)
- **Estado:**
  - `NextCheck` (`BotBewarePlantedMine.cs:11`): `public float NextCheck;` — Timestamp que controla o intervalo de checagem de minas próximas na malha de voxels.
  - `Deactivating` (`BotBewarePlantedMine.cs:14`): `public PlantedMineAIInfo Deactivating;` — Referência da estrutura PlantedMineAIInfo da mina atualmente designada para desativação.
  - `NextChance` (`BotBewarePlantedMine.cs:17`): `public bool NextChance;` — Sinalizador booleano sorteado no momento da seleção da mina que define se o desarme terá sucesso.
  - `IsAtProcessDeactivating` (`BotBewarePlantedMine.cs:20`): `public bool IsAtProcessDeactivating;` — Indica se o bot está atualmente executando a rotina física de desativação do artefato explosivo.
  - `DeativateFinish` (`BotBewarePlantedMine.cs:23`): `public float DeativateFinish;` — Timestamp agendado para o término da ação de desarme, configurado para 5 segundos à frente.
  - `DistCheck` (`BotBewarePlantedMine.cs:26`): `public float DistCheck;` — Timestamp que restringe o recálculo da distância até a mina alvo a cada 3 segundos.
  - `LastDistCheck` (`BotBewarePlantedMine.cs:29`): `public bool LastDistCheck;` — Resultado booleano da última checagem de proximidade em relação à mina (distância quadrática menor que 625 metros quadrados).
  - `POSSIBLE_TIME_ENEMY_TO_DEAC` (`BotBewarePlantedMine.cs:32`): `public float POSSIBLE_TIME_ENEMY_TO_DEAC = 20f;` — Tempo máximo de 20 segundos desde o último contato com inimigo para autorizar o desarme seguro de mina.
  - `SDITS_TO_WORK_WITH` (`BotBewarePlantedMine.cs:35`): `public const float SDITS_TO_WORK_WITH = 625f;` — Constante que define o alcance quadrático de trabalho com minas em 625 metros quadrados (25 metros lineares).
  - `DeactivatingPlace` (`BotBewarePlantedMine.cs:37`): `public PlantedMineAIInfo DeactivatingPlace => Deactivating;` — Propriedade que expõe a referência da mina Deactivating selecionada para desarme.
- **Métodos:**
  - `BotBewarePlantedMine` (`BotBewarePlantedMine.cs:39`): `public BotBewarePlantedMine(BotOwner owner)` — Construtor que vincula o BotOwner à instância de proteção contra minas.
  - `Activate` (`BotBewarePlantedMine.cs:44`): `public void Activate()` — Inscreve o método method_1 no evento OnVoxelChange para reagendar checagens ao mudar de célula cúbica. chamadores (il-index): `EFT.BotOwner::method_10`
  - `SetMineToDeactivate` (`BotBewarePlantedMine.cs:49`): `public void SetMineToDeactivate(PlantedMineAIInfo toDeactivate)` — Atribui ou remove a mina alvo, gerencia a inscrição em OnDisposed e sorteia o sucesso em NextChance. chamadores (il-index): `BotBewarePlantedMine::Dispose`, `BotBewarePlantedMine::Update`, `BotBewarePlantedMine::method_0`
  - `method_0` (`BotBewarePlantedMine.cs:67`): `public void method_0(PlantedMineAIInfo obj)` — Callback de término ou destruição da mina que anula a referência ativa em SetMineToDeactivate. chamadores (il-index): `BotBewarePlantedMine::Dispose` (ponteiro), `BotBewarePlantedMine::SetMineToDeactivate` ×2 (ponteiro)
  - `method_1` (`BotBewarePlantedMine.cs:72`): `public void method_1(NavGraphVoxelSimple obj)` — Callback do evento OnVoxelChange que agenda uma checagem rápida em 0.3 segundos ao ingressar em novo voxel. chamadores (il-index): `BotBewarePlantedMine::Activate` (ponteiro), `BotBewarePlantedMine::Dispose` (ponteiro)
  - `Dispose` (`BotBewarePlantedMine.cs:77`): `public void Dispose()` — Remove as inscrições de eventos em Deactivating.OnDisposed e VoxelesPersonalData.OnVoxelChange. chamadores (il-index): `EFT.BotOwner::Dispose`
  - `Update` (`BotBewarePlantedMine.cs:87`): `public void Update()` — Varre minas no voxel atual, tenta contornar o trajeto com TryRelacePathAround ou seleciona a mina para desarme se estiver no caminho. chamadores (il-index): `GClass200<T>::method_1`
  - `CanDeactivate` (`BotBewarePlantedMine.cs:151`): `public bool CanDeactivate()` — Valida se o bot pode desarmar a mina checando ausência de inimigos recentes, validade do objeto e proximidade menor que 25 metros. chamadores (il-index): `GClass201::UpdateNodeByBrain`, `GClass48::GetDecision`, `GClass48::ShallUseNow`
  - `DoDeactivateCurrent` (`BotBewarePlantedMine.cs:180`): `public void DoDeactivateCurrent()` — Executa o ciclo de desarme de 5 segundos e, em caso de sucesso, aciona DeActivateTripwire no GameWorld e BotEventHandler. chamadores (il-index): `GClass201::method_6`
- **Para o Cortex:** Crítico para evitar que bots detonem minas em mapas como Woods, Ground Zero e Lighthouse ou fiquem travados em loops de desvio.

## `BotBtrData` — Operação de torre do BTR

`BotBtrData.cs`, 70 linhas, herda de `GClass429`. Declaração: `public class BotBtrData : GClass429` (`BotBtrData.cs:5`), corpo até `:70`.

Controla a mira e a torre de metralhadora de bots designados como atiradores embarcados no BTR (shooterBTR). Sincroniza a rotação do bot com a orientação da torre do veículo respeitando limites angulares e velocidade de giro. Avalia se o ângulo atual em relação ao alvo autoriza o disparo da metralhadora pesada.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Estado:**
  - `Single_0` (`BotBtrData.cs:7`): `public float Single_0 => BotOwner_0.Settings.FileSettings.Mind.ANGLE_TO_SHOOT_BTR;` — Propriedade que obtém o ângulo máximo de tolerância para abertura de tiro do BTR em FileSettings.Mind.ANGLE_TO_SHOOT_BTR.
  - `Single_1` (`BotBtrData.cs:9`): `public float Single_1 => BotOwner_0.Settings.FileSettings.Mind.ROTATION_SPEED_BTR;` — Propriedade que obtém a velocidade máxima angular de rotação do BTR configurada em FileSettings.Mind.ROTATION_SPEED_BTR.
  - `TurretMachineGunShootPoint` (`BotBtrData.cs:11`): `public Vector3 TurretMachineGunShootPoint => BTRControllerClass.Instance.BtrVehicle.BTRTurret.machineGunLaunchPoint.position;` — Ponto espacial do cano da metralhadora da torre obtido via BTRTurret.machineGunLaunchPoint.position.
- **Métodos:**
  - `BotBtrData` (`BotBtrData.cs:13`): `public BotBtrData(BotOwner owner)` — Construtor que registra o bot nos serviços do BTR caso seu papel seja WildSpawnType.shooterBTR.
  - `SyncBotRotation` (`BotBtrData.cs:22`): `public void SyncBotRotation(Vector3 btrLookDirection)` — Alinha suavemente o vetor de visão do combatente com a mira da torre e autoriza disparos se a diferença angular for menor que Single_0. chamadores (il-index): `GClass493::ManualUpdate` ×2
  - `CanShoot` (`BotBtrData.cs:61`): `public bool CanShoot()` — Verifica se a torre do BTR tem linha de tiro e se o desvio angular em relação ao alvo é inferior a Single_0. chamadores (il-index): `GClass493::ManualUpdate`, `ShootData::Shoot`
- **Para o Cortex:** Específico para o bot artilheiro do veículo BTR, não devendo ser alterado para bots convencionais de infantaria.

## `BotCalcGoal` — Cálculo de alvo prioritário

`BotCalcGoal.cs`, 257 linhas, herda de `GClass429`. Declaração: `public class BotCalcGoal : GClass429` (`BotCalcGoal.cs:8`), corpo até `:257`.

Determina o objetivo principal de checagem ou perseguição do bot a partir dos pontos suspeitos e inimigos avistados pelo grupo. Prioriza ameaças perigosas imediatas ou calcula a melhor posição para investigar ponderando tempo decorrido e distância euclidiana. Atualiza a memória de GoalTarget com o ponto selecionado ou redefine para objetivo nulo.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (NextCheckGoalIfHaveEnemy < Time.time || !BotOwner_0.Memory.HaveGoal)` (`BotCalcGoal.cs:66`), `NextCheckGoalIfHaveEnemy = Time.time + 3f;` (`BotCalcGoal.cs:68`), `float num3 = Time.time - botSettingsClass.EnemyLastSeenTimeSense;` (`BotCalcGoal.cs:132`), `float num = Time.time - placeForCheck.CreatedTime;` (`BotCalcGoal.cs:236`), `float num = Time.time - newestPosition;` (`BotCalcGoal.cs:250`)
  - Laços: `for (int num2 = 0; num2 < lastSeenPositions.Count; num2++)` (`BotCalcGoal.cs:127`), `for (int i = 0; i < PlacesForCheck.Count; i++)` (`BotCalcGoal.cs:230`)
  - Física e navegação: `flag = !Physics.Raycast(new Ray(suspectedPoint, direction), magnitude);` (`BotCalcGoal.cs:196`), `NavMesh.CalculatePath(bot.Transform.position, target, -1, navMeshPath);` (`BotCalcGoal.cs:213`)
- **Estado:**
  - `NextCheckGoalIfHaveEnemy` (`BotCalcGoal.cs:44`): `public float NextCheckGoalIfHaveEnemy;` — Timestamp que restringe o recálculo de objetivos em combate a intervalos de 3 segundos.
  - `PlacesForCheck` (`BotCalcGoal.cs:46`): `public List<PlaceForCheck> PlacesForCheck => BotOwner_0.BotsGroup.PlacesForCheck;` — Propriedade que obtém a lista compartilhada de pontos de inspeção mantida pelo grupo BotsGroup.
- **Métodos:**
  - `BotCalcGoal` (`BotCalcGoal.cs:48`): `public BotCalcGoal(BotOwner owner)` — Construtor que vincula o subsistema à entidade do bot.
  - `CalcGoalForBot` (`BotCalcGoal.cs:53`): `public void CalcGoalForBot()` — Ponto de entrada que seleciona o inimigo mais perigoso ou despacha a busca de novos alvos de inspeção. chamadores (il-index): `BotsGroup::CalcGoalForBot`
  - `method_0` (`BotCalcGoal.cs:78`): `public void method_0(bool withDropEnemy)` — Aplica o ponto de inspeção resultante na memória GoalTarget ou redefine para objetivo zero quando a lista estiver vazia. chamadores (il-index): `BotCalcGoal::CalcGoalForBot` ×2
  - `method_1` (`BotCalcGoal.cs:107`): `public PlaceForCheck method_1(BotOwner bot)` — Compara a pontuação heurística entre pontos registrados de checagem e últimas posições inimigas avistadas para retornar o melhor PlaceForCheck. chamadores (il-index): `BotCalcGoal::method_0`
  - `method_2` (`BotCalcGoal.cs:163`): `public double method_2(BotOwner owner, double sec, float dist, float coef)` — Função matemática de custo que eleva o tempo decorrido ao quadrado e soma à distância ponderada pelos coeficientes da mente do bot. chamadores (il-index): `BotCalcGoal::method_1`, `BotCalcGoal::method_6`
  - `method_3` (`BotCalcGoal.cs:168`): `public PlaceForCheck method_3(BotOwner bot, Vector3 pos)` — Verifica se a posição alvo já coincide com a meta atual em GoalTarget ou cria um novo ponto de perigo sem cobertura. chamadores (il-index): `BotCalcGoal::method_5` ×2
  - `method_4` (`BotCalcGoal.cs:181`): `public PlaceForCheck method_4(Vector3 suspectedPoint, PlaceForCheckType type, bool canUseCovrPoints = true)` — Instancia um novo PlaceForCheck testando desobstrução por Raycast até uma cobertura próxima se canUseCovrPoints for verdadeiro. chamadores (il-index): `BotCalcGoal::method_3` ×2
  - `method_5` (`BotCalcGoal.cs:210`): `public PlaceForCheck method_5(BotOwner bot, Vector3 target)` — Verifica a navegabilidade da rota pelo NavMesh até o ponto alvo, recorrendo à cobertura mais próxima se o caminho for parcial. chamadores (il-index): `BotCalcGoal::method_1`
  - `method_6` (`BotCalcGoal.cs:226`): `public void method_6(BotOwner bot, Func<PlaceForCheck, bool> condiction, out int minIndex, out double minPoint)` — Varre a lista PlacesForCheck avaliando a função de custo method_2 sob o predicado condicional e extrai o índice de menor pontuação. chamadores (il-index): `BotCalcGoal::method_1` ×3
  - `method_7` (`BotCalcGoal.cs:248`): `public bool method_7(float newestPosition)` — Verifica se a posição do último avistamento expirou comparando o tempo decorrido com LAST_SEEN_POS_LIFETIME. chamadores (il-index): `BotCalcGoal::method_1`
- **Para o Cortex:** Núcleo tático que define para onde o bot caminha quando não tem linha de visada direta; excelente ponto de injeção para patrulhas avançadas.

### `Class240` (aninhada em `BotCalcGoal`) — Predicados de filtragem de pontos

`BotCalcGoal.cs`, 257 linhas. Declaração: `public class Class240` (`BotCalcGoal.cs:11`), corpo até `:41`.

Classe aninhada compilada como closure para conter o ponteiro do bot e implementar predicados de seleção de PlaceForCheck. Suporta testes condicionais de alcance e posse de pontos de verificação.

- **Criação:** construtor chamado por (il-index): `BotCalcGoal::method_1`
- **Estado:**
  - `bot` (`BotCalcGoal.cs:13`): `public BotOwner bot;` — Referência ao BotOwner utilizada para validar se o ponto de checagem está associado ao bot atual ou desocupado.
- **Métodos:**
  - `method_0` (`BotCalcGoal.cs:15`): `public bool method_0(PlaceForCheck check)` — Predicado que aceita pontos alcançáveis, ainda não visitados e atribuídos ao próprio bot ou livres. chamadores (il-index): `BotCalcGoal::method_1` (ponteiro)
  - `method_1` (`BotCalcGoal.cs:24`): `public bool method_1(PlaceForCheck check)` — Predicado que valida se o ponto de checagem é alcançável e não está alocado para outro jogador. chamadores (il-index): `BotCalcGoal::method_1` (ponteiro)
  - `method_2` (`BotCalcGoal.cs:33`): `public bool method_2(PlaceForCheck check)` — Predicado simplificado que aceita pontos que pertençam ao bot ou estejam sem nenhum jogador vinculado. chamadores (il-index): `BotCalcGoal::method_1` (ponteiro)
- **Para o Cortex:** Utilizada internamente pelas buscas de alvos e rotas de checagem do BotCalcGoal.

## `BotCallForHelp` — Chamado de reforço de Scavs

`BotCallForHelp.cs`, 185 linhas, herda de `GClass429`. Declaração: `public class BotCallForHelp : GClass429` (`BotCallForHelp.cs:5`), corpo até `:185`.

Permite que chefes como Tagilla convoquem bots Scavs neutros próximos para auxiliá-lo em combate corpo a corpo ou perseguição de inimigos. Avalia o comprimento do caminho até o alvo e, ao acionar o chamado, remove o estado de pânico dos convocados e redireciona suas decisões. Libera os ajudantes caso o chefe perca ou troque seu oponente prioritário.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (LastSavageCallTime + 5f > Time.time)` (`BotCallForHelp.cs:70`), `if (LastSavageCallTime + 5f > Time.time || BotOwner_0.Memory.GoalEnemy == null)` (`BotCallForHelp.cs:90`), `if (PathToEnemyLength < 0f || PrevComputePathLengthTime + 0.35f < Time.time)` (`BotCallForHelp.cs:114`)
  - Inscrições em evento: `BotOwner_0.Memory.OnGoalEnemyChanged -= FreeSavages;` (`BotCallForHelp.cs:51`), `BotOwner_0.Memory.OnGoalEnemyChanged += FreeSavages;` (`BotCallForHelp.cs:101`)
  - Laços: `foreach (BotOwner botOwner in BotOwner_0.BotsController.Bots.BotOwners)` (`BotCallForHelp.cs:44`), `foreach (BotOwner botOwner in BotOwner_0.BotsController.Bots.BotOwners)` (`BotCallForHelp.cs:95`)
- **Estado:**
  - `COMPUTE_PATH_LENGTH_PERIOD` (`BotCallForHelp.cs:8`): `public const float COMPUTE_PATH_LENGTH_PERIOD = 0.35f;` — Intervalo mínimo de 0.35 segundos entre recálculos sucessivos do comprimento da trajetória até o inimigo.
  - `SAVAGE_CALL_PERIOD` (`BotCallForHelp.cs:11`): `public const float SAVAGE_CALL_PERIOD = 5f;` — Intervalo de 5 segundos imposto entre chamados sucessivos de convocação de reforços de Scavs.
  - `OriginalPanicType` (`BotCallForHelp.cs:14`): `public PanicType OriginalPanicType;` — Preserva o estado de pânico anterior do bot chamado para restaurá-lo após a desconvocação.
  - `PathToEnemyLength` (`BotCallForHelp.cs:17`): `public float PathToEnemyLength = -1f;` — Comprimento linear em metros da rota de navegação calculada até o oponente.
  - `PrevComputePathLengthTime` (`BotCallForHelp.cs:20`): `public float PrevComputePathLengthTime;` — Timestamp do último cálculo de distância da trajetória realizado pelo Mover.
  - `LastSavageCallTime` (`BotCallForHelp.cs:23`): `public float LastSavageCallTime;` — Timestamp da última convocação de reforços efetuada pelo chefe.
  - `SavagesCalled` (`BotCallForHelp.cs:26`): `public bool SavagesCalled;` — Sinalizador booleano indicando se os reforços foram ativamente chamados e estão vinculados ao evento OnGoalEnemyChanged.
  - `PrevTarget` (`BotCallForHelp.cs:29`): `public EnemyInfo PrevTarget;` — Armazena a referência do inimigo anterior para detectar alterações de alvo que justifiquem a liberação dos Scavs.
  - `BotGlobalsBossSettings_0` (`BotCallForHelp.cs:31`): `public BotGlobalsBossSettings BotGlobalsBossSettings_0 => BotOwner_0.Settings.FileSettings.Boss;` — Propriedade que obtém os parâmetros de configuração de chefes em FileSettings.Boss.
- **Métodos:**
  - `BotCallForHelp` (`BotCallForHelp.cs:33`): `public BotCallForHelp(BotOwner owner)` — Construtor que vincula o componente à entidade do BotOwner.
  - `FreeSavages` (`BotCallForHelp.cs:38`): `public void FreeSavages(BotOwner target)` — Libera todos os bots chamados restaurando seus estados anteriores e desinscrevendo o evento OnGoalEnemyChanged. chamadores (il-index): `BotCallForHelp::CallForSavages` (ponteiro), `BotCallForHelp::FreeSavages` (ponteiro), `GClass160::GetDecision`
  - `method_0` (`BotCallForHelp.cs:55`): `public bool method_0()` — Avalia se o chefe continua vivo e se o alvo inimigo foi eliminado ou alterado para justificar a desconvocação. chamadores (il-index): `BotCallForHelp::FreeSavages`
  - `WantCallForSavages` (`BotCallForHelp.cs:68`): `public bool WantCallForSavages()` — Verifica se o tempo de recarga expirou e se o inimigo está a menos de 20 metros de distância de rota. chamadores (il-index): `GClass158::GetDecision`, `GClass158::ShallUseNow`, `GClass159::GetDecision`, `GClass161::GetDecision`, `GClass162::GetDecision`, `GClass162::ShallUseNow`
  - `CallForSavages` (`BotCallForHelp.cs:88`): `public void CallForSavages()` — Percorre todos os bots ativos do mapa convocando os elegíveis e registrando o callback FreeSavages. chamadores (il-index): `GClass158::GetDecision`, `GClass158::ShallUseNow`, `GClass159::GetDecision`, `GClass161::GetDecision`, `GClass162::GetDecision`, `GClass162::ShallUseNow`
  - `method_1` (`BotCallForHelp.cs:106`): `public float method_1()` — Calcula e armazena em cache o comprimento do caminho no NavMesh até a posição do inimigo atual. chamadores (il-index): `BotCallForHelp::WantCallForSavages`
  - `method_2` (`BotCallForHelp.cs:122`): `public bool method_2(BotOwner neutral)` — Filtra bots elegíveis para auxílio checando distância quadrática, vitalidade e permissão em MAY_BE_CALLED_FOR_HELP. chamadores (il-index): `BotCallForHelp::method_3`
  - `method_3` (`BotCallForHelp.cs:159`): `public bool method_3(BotOwner calledBot)` — Remove o pânico do bot chamado, força recálculo de decisão e despacha a requisição via CalledData.TryCall. chamadores (il-index): `BotCallForHelp::CallForSavages`
  - `method_4` (`BotCallForHelp.cs:180`): `public void method_4(BotOwner neutral)` — Desativa a convocação no bot neutro chamando SetOff e restabelecendo seu pânico original. chamadores (il-index): `BotCallForHelp::FreeSavages`
- **Para o Cortex:** Mecanismo útil para replicar chefes carismáticos ou comandantes que mobilizam reforços locais contra o jogador.

## `BotCalledData` — Recepção de chamado de auxílio

`BotCalledData.cs`, 207 linhas, herda de `GClass429`. Declaração: `public class BotCalledData : GClass429` (`BotCalledData.cs:5`), corpo até `:207`.

Gerencia o estado de um bot que atendeu a um pedido de socorro de outro bot ou chefe. Guarda o chamador, adota os inimigos do grupo dele e tira os membros desse grupo da própria lista de inimigos. Só sai do estado de chamado por `SetOff`, que vem do `FreeSavages` do chamador vivo (`BotCallForHelp.cs:38-53`) ou do próprio `Dispose`; a saída pela morte do chamador (`method_1`) nunca dispara (ver §4.2).

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Caller.BotsGroup.OnEnemyAdd += method_0;` (`BotCalledData.cs:140`), `Caller.OnBotStateChange += method_1;` (`BotCalledData.cs:142`), `Caller.BotsGroup.OnMemberAdd += method_2;` (`BotCalledData.cs:143`), `Caller.OnBotStateChange -= method_1;` (`BotCalledData.cs:179`), `Caller.BotsGroup.OnMemberAdd -= method_2;` (`BotCalledData.cs:182`), `Caller.BotsGroup.OnEnemyAdd -= method_0;` (`BotCalledData.cs:183`)
  - Laços: `while (true)` (`BotCalledData.cs:48`), `while (true)` (`BotCalledData.cs:92`), `for (int i = 0; i < caller.BotsGroup.MembersCount; i++)` (`BotCalledData.cs:144`)
- **Estado:**
  - `Called` (`BotCalledData.cs:8`): `public bool Called;` — Sinalizador booleano que indica se o bot está atualmente respondendo a um chamado de auxílio ativo.
  - `Caller` (`BotCalledData.cs:11`): `public BotOwner Caller;` — Referência ao BotOwner que originou a convocação de suporte.
  - `HelpOnlyWithEnemy` (`BotCalledData.cs:14`): `public bool HelpOnlyWithEnemy;` — Flag indicando se a assistência é restrita exclusivamente a combates onde o chamador tenha inimigo identificado.
  - `Target` (`BotCalledData.cs:17`): `public CallEnemyTargetInfo Target { get; set; }` — Propriedade que armazena as coordenadas espaciais e o identificador de ambiente do alvo da convocação.
  - `CallerPosition` (`BotCalledData.cs:19`): `public Vector3 CallerPosition => Caller.Position;` — Propriedade que expõe a posição tridimensional atual do bot chamador.
  - `TargetEnvId` (`BotCalledData.cs:21`): `public int TargetEnvId => Target.EnvId;` — Propriedade que retorna o identificador de ambiente (indoor/outdoor) da posição do alvo.
- **Métodos:**
  - `ShouldComeNeartarget` (`BotCalledData.cs:65`): `public bool ShouldComeNeartarget()` — Indica se o bot socorrista precisa se aproximar fisicamente do alvo devido a diferenças de ambiente ou falta de inimigo ativo.. chamadores (il-index): `GClass87::GetDecision`, `GClass87::method_15`
  - `TryGetPriorityEnemyPosition` (`BotCalledData.cs:82`): `public bool TryGetPriorityEnemyPosition(out Vector3 position, out int idEnv)` — Obtém as coordenadas espaciais do inimigo prioritário do chamador ou de integrantes do seu esquadrão. chamadores (il-index): `GClass87::GetDecision`
  - `BotCalledData` (`BotCalledData.cs:113`): `public BotCalledData(BotOwner owner)` — Construtor básico que inicializa o componente associado ao BotOwner.
  - `TryCall` (`BotCalledData.cs:118`): `public bool TryCall(CallEnemyTargetInfo trg, BotOwner caller, bool helpOnlyWithEnemy = true)` — Vincula o socorrista ao chamador, adiciona o oponente aos inimigos e inscreve listeners em eventos do grupo convocador. chamadores (il-index): `BotCallForHelp::method_3`, `ExUsecBrainClass::method_15`, `GClass430/Class163::method_0`, `GClass441/Class171::method_0`
  - `method_0` (`BotCalledData.cs:153`): `public void method_0(IPlayer callerEnemy, EBotEnemyCause cause)` — Callback de adição de novos inimigos no grupo do chamador que os sincroniza na memória de combate. chamadores (il-index): `BotCalledData::SetOff` (ponteiro), `BotCalledData::TryCall` (ponteiro)
  - `SetOff` (`BotCalledData.cs:175`): `public void SetOff()` — Desinscreve todos os eventos no chamador, desfaz as referências cruzadas e encerra o estado de chamado. chamadores (il-index): `BotCallForHelp::method_4`, `BotCalledData::Dispose`, `BotCalledData::method_1`
  - `method_1` (`BotCalledData.cs:190`): `public void method_1(EBotState obj)` — Deveria soltar o chamador quando ele recebe o estado `Disposed`, mas nunca dispara: `BotOwner.Dispose` zera o `OnBotStateChange` (`BotOwner.cs:723`) antes de mudar o estado (`BotOwner.cs:729`). chamadores (il-index): `BotCalledData::SetOff` (ponteiro), `BotCalledData::TryCall` (ponteiro)
  - `method_2` (`BotCalledData.cs:198`): `public void method_2(BotOwner mem)` — Remove novos integrantes do grupo do chamador da lista de inimigos do socorrista. chamadores (il-index): `BotCalledData::SetOff` (ponteiro), `BotCalledData::TryCall` (ponteiro)
  - `Dispose` (`BotCalledData.cs:203`): `public void Dispose()` — Libera recursos e desinscreve listeners chamando SetOff. chamadores (il-index): `EFT.BotOwner::Dispose`
- **Para o Cortex:** Relevante para criar bandos e alianças dinâmicas onde Scavs comuns acodem PMCs ou líderes de facção.

## `BotFlashGrenade` — Reações a granadas de atordoamento

`BotFlashGrenade.cs`, 179 linhas, herda de `GClass429`. Declaração: `public class BotFlashGrenade : GClass429` (`BotFlashGrenade.cs:5`), corpo até `:179`.

Modela os efeitos visuais, auditivos e comportamentais sofridos pelo bot após a detonação de granadas flashbang. Aplica modificadores temporários de precisão, alcance visual e audição provenientes das configurações globais do jogo. Governa a possibilidade de disparos às cegas desferidos em pânico na última posição vista do oponente.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `IsFlashed_1 = FlashEndTimne > Time.time;` (`BotFlashGrenade.cs:39`), `if (ShootInFlashEndTime > Time.time)` (`BotFlashGrenade.cs:84`), `ShootInFlashEndTime = Time.time + BotOwner_0.Settings.FileSettings.Grenade.TIME_SHOOT_TO_FLASH;` (`BotFlashGrenade.cs:145`)
  - Física e navegação: `if (Physics.Linecast(BotOwner_0.WeaponRoot.position, placeToShoot.Value, out var _, LayerMaskClass.HighPolyWithTerrainMaskAI))` (`BotFlashGrenade.cs:95`)
- **Estado:**
  - `FlashEndTimne` (`BotFlashGrenade.cs:8`): `public float FlashEndTimne;` — Timestamp que delimita o término da cegueira total provocada pela detonação luminosa.
  - `ShootInFlashEndTime` (`BotFlashGrenade.cs:11`): `public float ShootInFlashEndTime;` — Timestamp que estabelece o início da janela autorizada para disparos de pânico às cegas.
  - `IsFlashed_1` (`BotFlashGrenade.cs:14`): `public bool IsFlashed_1;` — Sinalizador booleano privado que marca o estado de atordoamento enquanto o tempo limite não for superado.
  - `ShallRun` (`BotFlashGrenade.cs:17`): `public bool ShallRun;` — Indica se o combatente deve priorizar fuga desembestada em vez de revidar com tiros cegos.
  - `LastTargetToShoot` (`BotFlashGrenade.cs:20`): `public Vector3? LastTargetToShoot;` — Último vetor de posição conhecido do inimigo gravado no instante em que a granada cegou o combatente.
  - `LastBlindEffectModif` (`BotFlashGrenade.cs:23`): `public BotLastBlindEffectModifierClass LastBlindEffectModif;` — Instância primária do modificador que reduz acuidade visual, precisão e dispersão balística do bot.
  - `LastBlindEffectModif2` (`BotFlashGrenade.cs:26`): `public BotLastBlindEffectModifierClass LastBlindEffectModif2;` — Instância secundária atenuada aplicada por 70% da duração total do efeito de ofuscamento.
  - `LastSoundEffectModif` (`BotFlashGrenade.cs:29`): `public BotLastBlindEffectModifierClass LastSoundEffectModif;` — Modificador que atenua a percepção auditiva em virtude do estrondo sonoro da detonação.
- **Métodos:**
  - `BotFlashGrenade` (`BotFlashGrenade.cs:64`): `public BotFlashGrenade(BotOwner owner)` — Construtor que vincula o subsistema à entidade do bot.
  - `Activate` (`BotFlashGrenade.cs:69`): `public void Activate()` — Sorteia a chance de fuga em pânico baseando-se no parâmetro CHANCE_RUN_FLASHED_100. chamadores (il-index): `EFT.BotOwner::method_10`
  - `ShallShoot` (`BotFlashGrenade.cs:74`): `public bool ShallShoot()` — Verifica se o bot tem condições de disparar às cegas avaliando ausência de corrida, linha de visada e distância. chamadores (il-index): **nenhum**
  - `AddSoundEffect` (`BotFlashGrenade.cs:104`): `public void AddSoundEffect(float time, Vector3 position)` — Aplica redução severa no alcance auditivo por meio de modificador temporário no Settings.Current. chamadores (il-index): `GClass2080::ApplyLightAndSoundHealthEffects`
  - `AddBlindEffect` (`BotFlashGrenade.cs:115`): `public void AddBlindEffect(float time, Vector3 position)` — Configura os contadores de cegueira, oculta o inimigo da memória e aplica os modificadores de visão e precisão. chamadores (il-index): `GClass2080::ApplyLightAndSoundHealthEffects`
  - `method_0` (`BotFlashGrenade.cs:149`): `public void method_0()` — Remove os modificadores de atenuação visual aplicados em Settings.Current restaurando a percepção basal. chamadores (il-index): `BotFlashGrenade::AddBlindEffect`, `BotFlashGrenade::get_IsFlashed`
  - `method_1` (`BotFlashGrenade.cs:163`): `public void method_1(IEffect obj)` — Callback de notificação de encerramento de efeito sensorial com corpo vazio. chamadores (il-index): **nenhum**
  - `method_2` (`BotFlashGrenade.cs:167`): `public void method_2(IEffect obj)` — Callback de notificação de alteração de estado de efeito com corpo vazio. chamadores (il-index): **nenhum**
  - `method_3` (`BotFlashGrenade.cs:171`): `public BotLastBlindEffectModifierClass method_3()` — Constrói e devolve uma instância de BotLastBlindEffectModifierClass populada com os coeficientes de FileSettings.Change. chamadores (il-index): `BotFlashGrenade::AddBlindEffect` ×2
  - `Dispose` (`BotFlashGrenade.cs:176`): `public void Dispose()` — Método de encerramento de recursos do subsistema com corpo vazio. chamadores (il-index): `EFT.BotOwner::Dispose`
- **Para o Cortex:** Subsistema imprescindível para reproduzir atordoamento e perda sensorial convincentes sem travamento de nós.

## `BotFriendlyTilt` — Aceno amigável com inclinação

`BotFriendlyTilt.cs`, 189 linhas, herda de `GClass429`. Declaração: `public class BotFriendlyTilt(BotOwner owner) : GClass429(owner)` (`BotFriendlyTilt.cs:7`), corpo até `:189`.

Executa o movimento tático de inclinação alternada da postura (wiggle) em resposta a gestos amigáveis de jogadores humanos. Alterna quatro inclinações laterais em intervalos de 0.5 segundos e pode vocalizar cumprimentos neutros. Suspende imediatamente a amistosidade se o jogador observado morrer ou cometer atos hostis.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `Times[i] = Time.time + 0.5f * (float)i;` (`BotFriendlyTilt.cs:74`), `if (Times[TiltIndex] < Time.time)` (`BotFriendlyTilt.cs:101`), `if (!TimesRequests.TryGetValue(player, out var value) || value.Times <= 6 || !(Time.time - value.LastTime < 6f))` (`BotFriendlyTilt.cs:129`)
  - Inscrições em evento: `alivePlayerByProfileID.OnPlayerDeadOrUnspawn += method_0;` (`BotFriendlyTilt.cs:67`), `BotOwner_0.Memory.OnPeaceChange += method_1;` (`BotFriendlyTilt.cs:80`), `everExistedPlayerByID.OnPlayerDeadOrUnspawn -= method_0;` (`BotFriendlyTilt.cs:176`), `BotOwner_0.Memory.OnPeaceChange -= method_1;` (`BotFriendlyTilt.cs:186`)
  - Laços: `for (int i = 0; i < 4; i++)` (`BotFriendlyTilt.cs:72`)
  - Alocações: `public float[] Times = new float[4];` (`BotFriendlyTilt.cs:32`), `public Dictionary<IPlayer, Class261> TimesRequests = new Dictionary<IPlayer, Class261>();` (`BotFriendlyTilt.cs:47`)
- **Estado:**
  - `CHANCE_MUMBLE_TILT` (`BotFriendlyTilt.cs:17`): `public const float CHANCE_MUMBLE_TILT = 111f;` — Coeficiente configurado em 111f para sorteio de falas ou resmungos vocais durante a inclinação.
  - `PLAYER_ANSWER_PERIOD_AFTER_MAX` (`BotFriendlyTilt.cs:20`): `public const float PLAYER_ANSWER_PERIOD_AFTER_MAX = 6f;` — Janela temporal máxima de 6 segundos permitida para respostas consecutivas de aceno a um mesmo jogador.
  - `PLAYER_ANSWER_TIMES_MAX` (`BotFriendlyTilt.cs:23`): `public const int PLAYER_ANSWER_TIMES_MAX = 6;` — Limite máximo fixado em 6 respostas de inclinação antes de interromper respostas a novos acenos.
  - `SIDE_TILT_PERIOD` (`BotFriendlyTilt.cs:26`): `public const float SIDE_TILT_PERIOD = 0.5f;` — Duração temporal de 0.5 segundos para cada fase de inclinação lateral da postura.
  - `TILT_LENGHT` (`BotFriendlyTilt.cs:29`): `public const int TILT_LENGHT = 4;` — Número total fixado em 4 movimentos na sequência de inclinação corporal alternada.
  - `Times` (`BotFriendlyTilt.cs:32`): `public float[] Times = new float[4];` — Vetor de 4 elementos float que armazena os timestamps de cada fase do ciclo de inclinação.
  - `PrevTiltSide` (`BotFriendlyTilt.cs:35`): `public bool PrevTiltSide;` — Registra o lado anterior da inclinação corporal (esquerda ou direita) para garantir a alternância.
  - `TiltIndex` (`BotFriendlyTilt.cs:38`): `public int TiltIndex;` — Índice que acompanha a etapa corrente do ciclo de 4 inclinações amigáveis.
  - `Tilting` (`BotFriendlyTilt.cs:41`): `public bool Tilting;` — Sinalizador booleano que indica se o bot está atualmente executando a rotina física de inclinação.
  - `LookTo` (`BotFriendlyTilt.cs:44`): `public IPlayer LookTo;` — Referência do jogador para o qual a linha de visada do bot permanece alinhada durante a interação.
  - `TimesRequests` (`BotFriendlyTilt.cs:47`): `public Dictionary<IPlayer, Class261> TimesRequests = new Dictionary<IPlayer, Class261>();` — Dicionário que armazena o histórico de contagem e timestamps de requisições enviadas por cada jogador.
- **Métodos:**
  - `StartTilt` (`BotFriendlyTilt.cs:49`): `public void StartTilt(GClass413 closest)` — Inicia o ciclo de inclinação amigável mirando no jogador mais próximo identificado. chamadores (il-index (sobrecargas com o mesmo nº de parâmetros somadas)): `BotFriendChecker::ManualUpdate`, `BotFriendlyTilt::StartTilt`, `BotFriendlyTilt::method_2`
  - `StartTilt` (`BotFriendlyTilt.cs:54`): `public void StartTilt(IPlayer target)` — Inicializa os horários das 4 fases, foca a mira no alvo e inscreve o callback method_0 em OnPlayerDeadOrUnspawn. chamadores (il-index (sobrecargas com o mesmo nº de parâmetros somadas)): `BotFriendChecker::ManualUpdate`, `BotFriendlyTilt::StartTilt`, `BotFriendlyTilt::method_2`
  - `Activate` (`BotFriendlyTilt.cs:78`): `public void Activate()` — Conecta o método method_1 no evento OnPeaceChange para reagir a alterações na postura de paz. chamadores (il-index): `EFT.BotOwner::method_10`
  - `ManualUpdate` (`BotFriendlyTilt.cs:83`): `public void ManualUpdate()` — Atualiza a cada frame a transição das 4 etapas de inclinação alternada a cada 0.5 segundos até chamar EndTilt. chamadores (il-index): `GClass262::UpdateNodeByBrain`
  - `EndTilt` (`BotFriendlyTilt.cs:114`): `public void EndTilt()` — Finaliza a rotina de aceno, restaura a inclinação para zero e remove o ouvinte OnPlayerDeadOrUnspawn. chamadores (il-index): `BotFriendlyTilt::ManualUpdate`, `BotFriendlyTilt::method_0`, `BotFriendlyTilt::method_1`
  - `HaveActions` (`BotFriendlyTilt.cs:122`): `public bool HaveActions()` — Indica se há uma rotina física de inclinação amigável em execução ativa no momento. chamadores (il-index): `GClass133::method_13`, `GClass133::method_16`, `GClass86::method_13`
  - `TryAddRequest` (`BotFriendlyTilt.cs:127`): `public void TryAddRequest(IPlayer player)` — Registra e processa uma requisição de inclinação originada por outro jogador respeitando as cotas de resposta. chamadores (il-index): `BotReceiver::method_4`
  - `method_0` (`BotFriendlyTilt.cs:144`): `public void method_0(Player player)` — Callback disparado na morte ou despawn do jogador observado que encerra imediatamente o aceno. chamadores (il-index): `BotFriendlyTilt::StartTilt` (ponteiro), `BotFriendlyTilt::method_3` (ponteiro)
  - `method_1` (`BotFriendlyTilt.cs:149`): `public void method_1(bool isPeace)` — Callback do evento de paz que interrompe a inclinação amigável caso a condição de paz cesse. chamadores (il-index): `BotFriendlyTilt::Activate` (ponteiro), `BotFriendlyTilt::Dispose` (ponteiro)
  - `method_2` (`BotFriendlyTilt.cs:157`): `public void method_2(IPlayer player)` — Atualiza o registro de interações do jogador requisitante na tabela interna TimesRequests. chamadores (il-index): `BotFriendlyTilt::TryAddRequest`
  - `method_3` (`BotFriendlyTilt.cs:169`): `public void method_3()` — Desinscreve com segurança o evento OnPlayerDeadOrUnspawn da entidade do jogador anteriormente observado. chamadores (il-index): `BotFriendlyTilt::Dispose`, `BotFriendlyTilt::EndTilt`, `BotFriendlyTilt::StartTilt`
  - `Dispose` (`BotFriendlyTilt.cs:181`): `public void Dispose()` — Remove a inscrição de paz em OnPeaceChange e executa a limpeza de ouvintes via method_3. chamadores (il-index): `EFT.BotOwner::Dispose`
- **Para o Cortex:** Excelente para interações sociais entre Scavs e jogadores PMC em zonas de extração conjunta ou tréguas.

### `Class261` (aninhada em `BotFriendlyTilt`) — Controle de frequência de acenos

`BotFriendlyTilt.cs`, 189 linhas. Declaração: `public class Class261` (`BotFriendlyTilt.cs:9`), corpo até `:14`.

Estrutura aninhada em BotFriendlyTilt que contabiliza o número de acenos executados para um jogador específico e registra o horário do último contato para prevenir repetições excessivas.

- **Criação:** construtor chamado por (il-index): `BotFriendlyTilt::method_2`
- **Estado:**
  - `Times` (`BotFriendlyTilt.cs:11`): `public int Times;` — Contador inteiro de respostas de inclinação amigável já executadas para o interlocutor correspondente.
  - `LastTime` (`BotFriendlyTilt.cs:13`): `public float LastTime;` — Timestamp do registro mais recente em que o jogador solicitou ou recebeu um aceno amigável.
- **Para o Cortex:** Evita sobrecarga e comportamentos de loop social infinito diante de jogadores que ficam acenando repetidamente.

## `BotMinesData` — Armazenamento e armação de minas

`BotMinesData.cs`, 390 linhas, herda de `GClass429`. Declaração: `public class BotMinesData : GClass429` (`BotMinesData.cs:11`), corpo até `:390`.

Gerencia os pontos designados para plantio de minas terrestres e coordenadas de tripwires associadas ao bot. Realiza o cacheamento espacial de posições adequadas ao redor do combatente e valida a distância em relação a inimigos. Orquestra a sequência de armação consumindo granadas de fragmentação da mochila.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Planting && Time.time - StartPlaneTime > 20f)` (`BotMinesData.cs:296`)
  - Laços: `foreach (AIMinePoint item in minesSimple)` (`BotMinesData.cs:151`), `foreach (AIMinePoint item in PlacedMinesInfo)` (`BotMinesData.cs:172`), `foreach (AIMinePoint item in minesSimple)` (`BotMinesData.cs:190`), `foreach (AIMinePoint item2 in list)` (`BotMinesData.cs:200`), `foreach (AIMinePoint item3 in list2)` (`BotMinesData.cs:209`), `foreach (AIMinePoint item in PlacedMinesInfo)` (`BotMinesData.cs:258`), `foreach (ThrowWeapItemClass item in BotOwner_0.GetPlayer.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment).OfTy …` (`BotMinesData.cs:326`)
  - Alocações: `public HashSet<int> PlacesMineSetted = new HashSet<int>();` (`BotMinesData.cs:59`), `public HashSet<AIMinePoint> PlacesMineInfo = new HashSet<AIMinePoint>();` (`BotMinesData.cs:62`), `public List<AIMinePoint> PlacedMinesInfo = new List<AIMinePoint>();` (`BotMinesData.cs:65`), `List<AIMinePoint> list = new List<AIMinePoint>();` (`BotMinesData.cs:189`), `List<AIMinePoint> list2 = new List<AIMinePoint>();` (`BotMinesData.cs:199`), `foreach (ThrowWeapItemClass item in BotOwner_0.GetPlayer.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment).OfTy …` (`BotMinesData.cs:326`)
- **Estado:**
  - `MinesRealtimePlaceFinder` (`BotMinesData.cs:56`): `public BotMinesRealtimePlaceFinder MinesRealtimePlaceFinder;` — Instância do localizador em tempo real responsável por encontrar posições para tripwires durante o movimento.
  - `PlacesMineSetted` (`BotMinesData.cs:59`): `public HashSet<int> PlacesMineSetted = new HashSet<int>();` — Conjunto de identificadores de pontos de navegação onde minas já foram previamente assentadas.
  - `PlacesMineInfo` (`BotMinesData.cs:62`): `public HashSet<AIMinePoint> PlacesMineInfo = new HashSet<AIMinePoint>();` — Conjunto de pontos de mina AIMinePoint cadastrados para armação.
  - `PlacedMinesInfo` (`BotMinesData.cs:65`): `public List<AIMinePoint> PlacedMinesInfo = new List<AIMinePoint>();` — Apesar do nome, é a fila de pontos **ainda a minar** do cache atual: `CacheAllInRadius` a preenche (`BotMinesData.cs:225`) e `MinePlantedComplete` remove cada ponto minado (`BotMinesData.cs:130`); quando esvazia, dispara `OnMinesCacheCompleted` (`BotMinesData.cs:138-140`).
  - `MaxMinesPerCach` (`BotMinesData.cs:68`): `public int MaxMinesPerCach = 10;` — Capacidade máxima de pontos de mina retidos simultaneamente em cache, configurada em 10.
  - `DIST_BETWEEN_MINES` (`BotMinesData.cs:71`): `public const float DIST_BETWEEN_MINES = 10f;` — Distância linear mínima recomendada de 10 metros entre artefatos explosivos adjacentes.
  - `SDIST_BETWEEN_MINES` (`BotMinesData.cs:74`): `public const float SDIST_BETWEEN_MINES = 100f;` — Distância quadrática mínima de 100 metros quadrados requerida entre pontos de mina.
  - `DIST_NOT_CLOSE_TO_ENEMY` (`BotMinesData.cs:77`): `public const float DIST_NOT_CLOSE_TO_ENEMY = 10f;` — Distância de segurança mínima de 10 metros que deve separar a mina da posição de oponentes.
  - `SDIST_NOT_CLOSE_TO_ENEMY` (`BotMinesData.cs:80`): `public const float SDIST_NOT_CLOSE_TO_ENEMY = 100f;` — Distância quadrática mínima de 100 metros quadrados que deve isolar o plantio de minas de inimigos.
  - `SCLOSE_TO_MINE` (`BotMinesData.cs:82`): `public const float SCLOSE_TO_MINE = 2.25f;` — Distância quadrática máxima de 2.25 metros para considerar o combatente posicionado no local da mina.
  - `HaveUnplanted_1` (`BotMinesData.cs:85`): `public bool HaveUnplanted_1;` — Sinalizador booleano privado que registra a existência de minas pendentes de plantio no inventário.
  - `_lastPlantTime` (`BotMinesData.cs:87`): `public float _lastPlantTime = float.MinValue;` — Timestamp privado da última armação de mina concluída pelo bot.
  - `StartPlaneTime` (`BotMinesData.cs:90`): `public float StartPlaneTime;` — Timestamp que registra o momento em que a ação de armar o artefato foi deflagrada.
  - `LastCacheCenter` (`BotMinesData.cs:93`): `public Vector3 LastCacheCenter { get; set; }` — Propriedade que guarda as coordenadas centrais da última busca em raio de pontos de mina.
  - `Planting` (`BotMinesData.cs:96`): `public bool Planting { get; set; }` — Propriedade booleana que indica se o bot está ativamente ocupado no procedimento de plantio.
  - `HaveUnplanted` (`BotMinesData.cs:98`): `public bool HaveUnplanted => HaveUnplanted_1;` — Propriedade pública que reporta se há minas não armadas prontas para uso.
  - `LastPlanted` (`BotMinesData.cs:101`): `public AIMinePoint LastPlanted { get; set; }` — Propriedade que referencia o último ponto AIMinePoint onde uma mina foi armada com êxito.
  - `CurrentActive` (`BotMinesData.cs:104`): `public AIMinePoint CurrentActive { get; set; }` — Propriedade que referencia o ponto AIMinePoint atualmente selecionado para instalação.
  - `LastPlantTime` (`BotMinesData.cs:106`): `public float LastPlantTime => _lastPlantTime;` — Propriedade que retorna o timestamp _lastPlantTime da última instalação.
  - `OnMinesStartCache` (`BotMinesData.cs:108`): `public event Action OnMinesStartCache;` — Evento acionado antes de iniciar o processo de busca e cacheamento de pontos de mina.
  - `OnMinesCacheCompleted` (`BotMinesData.cs:110`): `public event Action OnMinesCacheCompleted;` — Evento emitido logo após a conclusão do preenchimento do cache de pontos de mina.
- **Métodos:**
  - `BotMinesData` (`BotMinesData.cs:112`): `public BotMinesData(BotOwner owner)` — Construtor que instancia o gerenciador e aloca o BotMinesRealtimePlaceFinder.
  - `Activate` (`BotMinesData.cs:118`): `public void Activate()` — Inicializa o subsistema com corpo vazio na ativação operacional do agente.. chamadores (il-index): `EFT.BotOwner::method_10`
  - `MinePlantedComplete` (`BotMinesData.cs:124`): `public void MinePlantedComplete(AIMinePoint point, bool succsec)` — Notificação de término do processo de plantio atualizando o histórico e disparando recálculo do cérebro. chamadores (il-index): `BotMinesData/Class187::method_0`, `BotMinesData/Class188::method_0`, `BotMinesData::method_1`
  - `FindClosestsUnplanted` (`BotMinesData.cs:146`): `public AIMinePoint FindClosestsUnplanted(Vector3 pos)` — Localiza o ponto de mina não armado mais próximo das coordenadas espaciais informadas. chamadores (il-index): `GClass121::method_13`, `GClass124::GetDecision`, `GClass127::method_17`
  - `GetClosestsPlanted` (`BotMinesData.cs:168`): `public AIMinePoint GetClosestsPlanted(Vector3 position)` — Retorna o ponto de mina armada mais próximo da posição fornecida. chamadores (il-index): `GClass131::method_13`
  - `CacheAllInRadius` (`BotMinesData.cs:184`): `public void CacheAllInRadius(Vector3 pos, float rad)` — Varre e popula a lista PlacesMineInfo com pontos de mina situados dentro do raio especificado. chamadores (il-index): `GClass130::EndHoldPosition`, `GClass316::method_6`
  - `method_0` (`BotMinesData.cs:228`): `public int method_0(AIMinePoint x, AIMinePoint y)` — Comparador de ordenação de `AIMinePoint` por `Priority`, da maior para a menor (`BotMinesData.cs:230-237`). chamadores (il-index): `BotMinesData::CacheAllInRadius` (ponteiro)
  - `Dispose` (`BotMinesData.cs:241`): `public void Dispose()` — Esvazia as coleções de cache e desvincula os pontos de mina retidos. chamadores (il-index): `EFT.BotOwner::Dispose`
  - `HaveAtCache` (`BotMinesData.cs:245`): `public bool HaveAtCache()` — Verifica se há pontos de mina disponíveis e pendentes no cache atual. chamadores (il-index): `GClass123::ShallUseNow`, `GClass126::ShallUseNow`
  - `GetClosestsFromCache` (`BotMinesData.cs:250`): `public AIMinePoint GetClosestsFromCache(Vector3 ownerPosition)` — Extrai do cache o ponto de mina não armado mais próximo da posição do bot. chamadores (il-index): `GClass123::GetDecision`
  - `SetActive` (`BotMinesData.cs:283`): `public void SetActive(AIMinePoint point)` — Designa o ponto AIMinePoint selecionado como o alvo ativo para armação. chamadores (il-index): `BotMinesData::MinePlantedComplete`, `GClass121::GetDecision`, `GClass123::GetDecision`, `GClass124::GetDecision`
  - `ClearCache` (`BotMinesData.cs:288`): `public void ClearCache()` — Esvazia totalmente a coleção de pontos de mina em cache. chamadores (il-index): `GClass123::GetDecision`, `GClass123::ShallUseNow`
  - `ManualUpdate` (`BotMinesData.cs:294`): `public void ManualUpdate()` — Método de atualização periódica de armação acionado por nós de plantio. chamadores (il-index): `GClass122::EndPlantMine`
  - `IsPlanted` (`BotMinesData.cs:307`): `public bool IsPlanted(AIMinePoint closests)` — Verifica se o ponto de mina especificado já consta como armado na lista PlacedMinesInfo. chamadores (il-index): `GClass121::method_14`
  - `StartPlant` (`BotMinesData.cs:312`): `public void StartPlant(AIMinePoint place)` — Obtém uma granada fragmentária do inventário e comanda a rotina física de plantio no local. chamadores (il-index): `GClass272::UpdateNodeByBrain`
  - `GetFirstFragGrenade` (`BotMinesData.cs:324`): `public bool GetFirstFragGrenade(out ThrowWeapItemClass grenade)` — Procura na bagagem e retorna a primeira granada de fragmentação disponível para uso em armadilha. chamadores (il-index): `BotMinesData::PlantHereNow`, `BotMinesData::StartPlant`, `GClass123::GetDecision`, `GClass124::GetDecision`
  - `method_1` (`BotMinesData.cs:338`): `public void method_1(AIMinePoint place, ThrowWeapItemClass potentialGrenade)` — Despacha a ordem física de manipulação da granada e prepara a instalação do fio de tropeço. chamadores (il-index): `BotMinesData::StartPlant`
  - `PlantHereNow` (`BotMinesData.cs:365`): `public bool PlantHereNow(AIMinePoint place)` — Sobrecarga que realiza o plantio imediato com base num ponto fixo de navegação AIMinePoint. chamadores (il-index): `GClass127::method_17`, `GClass438::BossLogicUpdate`, `GClass442::BossLogicUpdate`
  - `PlantHereNow` (`BotMinesData.cs:379`): `public bool PlantHereNow(Vector3 p1, Vector3 p2)` — Sobrecarga que arma tripwire entre duas posições tridimensionais no espaço utilizando o GameWorld. chamadores (il-index): `BotMinesRealtimePlaceFinder::TryFindAndPlant`
- **Para o Cortex:** Relevante para comportamentos defensivos e armadilhas táticas de Scavs e chefes especialistas em emboscadas.

### `Class186` (aninhada em `BotMinesData`) — Closure estática de callback de minas

`BotMinesData.cs`, 390 linhas. Declaração: `public class Class186` (`BotMinesData.cs:15`), corpo até `:24`.

Classe aninhada compilada como closure singleton estática contendo o callback de término de consulta estrutural assíncrona de pontos de mina.

- **Criação:** construtor chamado por (il-index): `BotMinesData/Class186::.cctor`
- **Estado:**
  - `class186_0` (`BotMinesData.cs:17`): `public static readonly Class186 class186_0 = new Class186();` — Instância estática singleton da closure de callback.
  - `callback_0` (`BotMinesData.cs:19`): `public static Callback callback_0;` — Delegado de callback estático invocado ao término da operação assíncrona.
- **Métodos:**
  - `method_0` (`BotMinesData.cs:21`): `public void method_0(IResult result)` — Manipulador que processa o resultado assíncrono do retorno estrutural de caminho. chamadores (il-index): `BotMinesData::PlantHereNow` (ponteiro)
- **Para o Cortex:** Utilizada pelo pipeline interno do EFT para operações assíncronas de busca de rotas de armadilhas.

### `Class187` (aninhada em `BotMinesData`) — Closure de seleção de ponto de mina

`BotMinesData.cs`, 390 linhas. Declaração: `public class Class187` (`BotMinesData.cs:27`), corpo até `:41`.

Classe aninhada em BotMinesData que retém o contexto do ponto de mina e da instância hospedeira para callbacks de validação assíncrona.

- **Criação:** construtor chamado por (il-index): `BotMinesData::method_1`
- **Estado:**
  - `botMinesData_0` (`BotMinesData.cs:29`): `public BotMinesData botMinesData_0;` — Referência para a instância proprietária de BotMinesData.
  - `place` (`BotMinesData.cs:31`): `public AIMinePoint place;` — Ponto de mina original considerado para a armadilha.
  - `aiMinePoint` (`BotMinesData.cs:33`): `public AIMinePoint aiMinePoint;` — Ponto de navegação AIMinePoint validado na consulta assíncrona.
- **Métodos:**
  - `method_0` (`BotMinesData.cs:35`): `public void method_0(IResult result)` — Callback que atribui o ponto selecionado e dá continuidade à rotina de instalação. chamadores (il-index): `BotMinesData::method_1` (ponteiro)
- **Para o Cortex:** Mecanismo interno do compilador C# para encadeamento de dados de plantio de mina.

### `Class188` (aninhada em `BotMinesData`) — Closure de posicionamento de mina

`BotMinesData.cs`, 390 linhas. Declaração: `public class Class188` (`BotMinesData.cs:44`), corpo até `:54`.

Classe aninhada em BotMinesData para reter o ponto de mina e despachar a conclusão da armação.

- **Criação:** construtor chamado por (il-index): `BotMinesData::PlantHereNow`
- **Estado:**
  - `botMinesData_0` (`BotMinesData.cs:46`): `public BotMinesData botMinesData_0;` — Instância hospedeira de BotMinesData associada ao procedimento.
  - `place` (`BotMinesData.cs:48`): `public AIMinePoint place;` — Ponto de assentamento da mina em processo de armação.
- **Métodos:**
  - `method_0` (`BotMinesData.cs:50`): `public void method_0(IResult result)` — Callback que registra a conclusão do plantio no subsistema hospedeiro. chamadores (il-index): `BotMinesData::PlantHereNow` (ponteiro)
- **Para o Cortex:** Encapsulamento de callback assíncrono de finalização de mina.

## `BotMinesRealtimePlaceFinder` — Localizador dinâmico de armadilhas

`BotMinesRealtimePlaceFinder.cs`, 73 linhas, herda de `GClass429`. Declaração: `public class BotMinesRealtimePlaceFinder : GClass429` (`BotMinesRealtimePlaceFinder.cs:8`), corpo até `:73`.

Calcula em tempo real posições ideais para instalação de armadilhas de fio de tropeço ao longo da rota de movimentação do bot. Analisa esquinas e cantos recém-ultrapassados, confere se não há jogadores humanos a menos de 9 metros e valida se os pontos de ancoragem estão firmes no NavMesh. Realiza a armação contínua de tripwires caso o local seja certificado pelo TripwireSynchronizableObject.

- **Criação:** construtor chamado por (il-index): `BotMinesData::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (NextPossibleFind > Time.time)` (`BotMinesRealtimePlaceFinder.cs:29`), `NextPossibleFind = Time.time + 1f;` (`BotMinesRealtimePlaceFinder.cs:33`)
  - Laços: `foreach (Player allAlivePlayers in Singleton<GameWorld>.Instance.AllAlivePlayersList)` (`BotMinesRealtimePlaceFinder.cs:41`)
  - Física e navegação: `if (!NavMesh.SamplePosition(sourcePosition, out var hit, 0.3f, -1))` (`BotMinesRealtimePlaceFinder.cs:58`), `if (NavMesh.SamplePosition(sourcePosition2, out hit, 0.3f, -1))` (`BotMinesRealtimePlaceFinder.cs:63`)
- **Estado:**
  - `NextPossibleFind` (`BotMinesRealtimePlaceFinder.cs:11`): `public float NextPossibleFind;` — Timestamp de controle que impede buscas de armadilha em intervalos menores que 1 segundo.
  - `LastPlaced` (`BotMinesRealtimePlaceFinder.cs:14`): `public Vector3 LastPlaced;` — Coordenadas da última posição espacial onde um fio de tropeço foi assentado com sucesso.
  - `SDIST_TOO_CLOSE_TO_PREV` (`BotMinesRealtimePlaceFinder.cs:17`): `public const float SDIST_TOO_CLOSE_TO_PREV = 4f;` — Distância quadrática mínima de 4 metros quadrados exigida em relação à armadilha anterior.
  - `SDIST__BY_POINT_ON_WAY` (`BotMinesRealtimePlaceFinder.cs:20`): `public const float SDIST__BY_POINT_ON_WAY = 9f;` — Distância quadrática mínima de 9 metros quadrados entre o bot e a esquina de referência.
- **Métodos:**
  - `BotMinesRealtimePlaceFinder` (`BotMinesRealtimePlaceFinder.cs:22`): `public BotMinesRealtimePlaceFinder(BotOwner owner)` — Construtor que conecta o localizador à entidade do BotOwner.
  - `TryFindAndPlant` (`BotMinesRealtimePlaceFinder.cs:27`): `public void TryFindAndPlant()` — Avalia o canto anterior da rota, confirma distância de segurança de jogadores e ancora o tripwire no NavMesh. chamadores (il-index): `GClass127::method_16`
- **Para o Cortex:** Recurso tático impressionante para bots patrulheiros criarem emboscadas na retaguarda enquanto recuam.

## `BotSecondWeaponData` — Transição para arma secundária

`BotSecondWeaponData.cs`, 161 linhas, herda de `GClass429`. Declaração: `public class BotSecondWeaponData : GClass429` (`BotSecondWeaponData.cs:7`), corpo até `:161`.

Controla a inspeção de carregador e o saque temporário de armas secundárias como pistolas durante momentos de patrulha ou calmaria. Permite que o combatente aponte para um companheiro de grupo e empunhe a arma de reserva. Retorna à arma primária após decorrido o intervalo estipulado de 2 segundos.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!(NextPossibleUseTime > Time.time) && HaveSecondWeapon)` (`BotSecondWeaponData.cs:59`), `if (AmmoActionTime < Time.time)` (`BotSecondWeaponData.cs:78`), `ReturnToMainTime = Time.time + 2f;` (`BotSecondWeaponData.cs:89`), `if (ReturnToMainTime < Time.time)` (`BotSecondWeaponData.cs:91`), `if (NextPossibleUseTime < Time.time)` (`BotSecondWeaponData.cs:109`), `NextPossibleUseTime = Time.time + GClass856.GreateRandom(BotOwner_0.Settings.FileSettings.Patrol.WATCH_SECOND_WEAPON_PERIOD) + 90f;` (`BotSecondWeaponData.cs:125`), `NextPossibleUseTime = Time.time + GClass856.GreateRandom(BotOwner_0.Settings.FileSettings.Patrol.WATCH_SECOND_WEAPON_PERIOD);` (`BotSecondWeaponData.cs:130`), `AmmoActionTime = Time.time + 1f;` (`BotSecondWeaponData.cs:148`), `AmmoActionTime = Time.time + 1f;` (`BotSecondWeaponData.cs:158`)
- **Estado:**
  - `START_TIME_OFFSET` (`BotSecondWeaponData.cs:10`): `public const float START_TIME_OFFSET = 90f;` — Atraso temporal inicial fixado em 90 segundos adicionado ao spawn para postergar o uso da arma secundária.
  - `DELAY_BEFORE_ACTION` (`BotSecondWeaponData.cs:13`): `public const float DELAY_BEFORE_ACTION = 1f;` — Intervalo de espera preliminar de 1 segundo antes de disparar o procedimento de checagem.
  - `DELAY_ACTION_TIME` (`BotSecondWeaponData.cs:16`): `public const float DELAY_ACTION_TIME = 2f;` — Duração temporal padrão de 2 segundos alocada para manipulação do armamento de reserva.
  - `NextPossibleUseTime` (`BotSecondWeaponData.cs:19`): `public float NextPossibleUseTime;` — Timestamp que agenda a próxima oportunidade permitida para manusear a arma secundária.
  - `ShallStart` (`BotSecondWeaponData.cs:22`): `public bool ShallStart;` — Sinalizador booleano indicando que a transição de arma foi autorizada e deve iniciar.
  - `AmmoActionTime` (`BotSecondWeaponData.cs:25`): `public float AmmoActionTime = float.MaxValue;` — Timestamp agendado para verificação de munição ou exame físico da arma secundária.
  - `ReturnToMainTime` (`BotSecondWeaponData.cs:28`): `public float ReturnToMainTime = float.MaxValue;` — Timestamp de agendamento para embainhar a arma secundária e reassumir a primária.
  - `LookTo` (`BotSecondWeaponData.cs:31`): `public IPlayer LookTo;` — Referência do combatente parceiro em direção ao qual a mira do bot permanece alinhada.
  - `CanUse` (`BotSecondWeaponData.cs:34`): `public bool CanUse;` — Permissão obtida das configurações em FileSettings.Patrol.CAN_WATCH_SECOND_WEAPON habilitando o recurso.
- **Métodos:**
  - `BotSecondWeaponData` (`BotSecondWeaponData.cs:48`): `public BotSecondWeaponData(BotOwner owner)` — Construtor que consulta os parâmetros de patrulha e inicializa a permissão CanUse.
  - `StartDo` (`BotSecondWeaponData.cs:54`): `public void StartDo(GClass413 closest)` — Inicia a rotina de conferência caso o bot possua arma secundária e o tempo de recarga tenha expirado. chamadores (il-index): `BotFriendChecker::ManualUpdate`
  - `HaveActions` (`BotSecondWeaponData.cs:67`): `public bool HaveActions()` — Informa se o subsistema está ativamente engajado na manipulação da arma secundária. chamadores (il-index): `GClass133::EndWatchSecondWeapon`, `GClass133::method_13` ×2, `GClass133::method_16`, `GClass86::EndWatchSecondWeapon`, `GClass86::GetDecision`
  - `ManualUpdate` (`BotSecondWeaponData.cs:72`): `public void ManualUpdate()` — Atualiza a cada frame os ciclos de exame de arma, conferência de munição e retorno à arma primária. chamadores (il-index): `GClass271::UpdateNodeByBrain`
  - `Activate` (`BotSecondWeaponData.cs:123`): `public void Activate()` — Agenda a primeira checagem de arma secundária somando jitter aleatório e o offset de 90 segundos. chamadores (il-index): `EFT.BotOwner::method_10`
  - `method_0` (`BotSecondWeaponData.cs:128`): `public void method_0()` — Reagenda a próxima verificação de arma secundária somando intervalo sorteado em WATCH_SECOND_WEAPON_PERIOD. chamadores (il-index): `BotSecondWeaponData::ManualUpdate`
  - `Apply` (`BotSecondWeaponData.cs:133`): `public void Apply()` — Solicita ao seletor de armas a troca para o armamento secundário com callback de conclusão. chamadores (il-index): `BotSecondWeaponData::ManualUpdate`
  - `method_1` (`BotSecondWeaponData.cs:154`): `public void method_1(Result<IHandsController> x)` — Callback de conclusão da troca de arma que agenda o exame de munição em 1 segundo à frente. chamadores (il-index): `BotSecondWeaponData::Apply` (ponteiro)
- **Para o Cortex:** Relevante para criar rotinas estéticas de inspeção de equipamento em patrulha sem comprometer a prontidão de combate.

## `BotShootFromPlace` — Disparo estático e posturas

`BotShootFromPlace.cs`, 35 linhas, herda de `GClass429`. Declaração: `public class BotShootFromPlace : GClass429` (`BotShootFromPlace.cs:5`), corpo até `:35`.

Avalia a viabilidade de efetuar disparos estáticos contra alvos hostis a partir do ponto atual nas posturas agachada ou deitada. Executa testes de linha de tiro e validação de fogo amigo a cada 2 segundos. Permite que nós de decisão selecionem a melhor postura corporal de tiro sem precisar movimentar o bot.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (NextPosibleCheck < Time.time)` (`BotShootFromPlace.cs:23`), `NextPosibleCheck = Time.time + 2f;` (`BotShootFromPlace.cs:25`)
- **Estado:**
  - `NextPosibleCheck` (`BotShootFromPlace.cs:8`): `public float NextPosibleCheck;` — Timestamp que estrangula as checagens de linha de tiro nas posturas agachada e deitada em intervalos de 2 segundos.
  - `CanShootSit` (`BotShootFromPlace.cs:11`): `public bool CanShootSit { get; set; }` — Propriedade booleana que registra se a trajetória balística até o alvo está desobstruída na postura agachada.
  - `CanShootLay` (`BotShootFromPlace.cs:14`): `public bool CanShootLay { get; set; }` — Propriedade booleana que armazena se o disparo estático contra o inimigo é viável na postura deitada.
- **Métodos:**
  - `BotShootFromPlace` (`BotShootFromPlace.cs:16`): `public BotShootFromPlace(BotOwner owner)` — Construtor básico que inicializa o componente associado ao BotOwner.
  - `CheckTarget` (`BotShootFromPlace.cs:21`): `public void CheckTarget(Vector3 target)` — Executa testes de tiro e fogo amigo nas alturas de agachado e deitado se o temporizador expirou. chamadores (il-index): `GClass276::method_1`
- **Para o Cortex:** Útil para nós de emboscada e disparos de precisão em sniper, garantindo desobstrução de visão rente ao solo.

## `BotSmokeGrenade` — Reações a fumaça e tiros às cegas

`BotSmokeGrenade.cs`, 143 linhas, herda de `GClass429`. Declaração: `public class BotSmokeGrenade : GClass429` (`BotSmokeGrenade.cs:6`), corpo até `:143`.

Rastreia granadas de fumaça detonadas nas proximidades e processa a perda de visibilidade ao ingressar na cortina de fumaça. Aplica modificadores que atenuam drasticamente o alcance de visão e a acuidade do combatente. Governa a decisão de descarregar tiros de supressão às cegas através da névoa em direção a posições suspeitas.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (NextCheckTime > Time.time)` (`BotSmokeGrenade.cs:54`), `NextCheckTime = Time.time + BotOwner_0.Settings.FileSettings.Grenade.SMOKE_CHECK_DELTA;` (`BotSmokeGrenade.cs:58`), `flag = Time.time - goalEnemy.TimeLastSeen < BotOwner_0.Settings.FileSettings.Grenade.CLOSE_TO_SMOKE_TIME_DELTA && flag2;` (`BotSmokeGrenade.cs:70`), `flag = Time.time - placeForCheck.CreatedTime < BotOwner_0.Settings.FileSettings.Grenade.CLOSE_TO_SMOKE_TIME_DELTA && flag3;` (`BotSmokeGrenade.cs:78`)
  - Laços: `for (int i = 0; i < closePoints.Count; i++)` (`BotSmokeGrenade.cs:114`)
  - Física e navegação: `if (Physics.Raycast(ray, num, LayerMaskClass.HighPolyWithTerrainMask))` (`BotSmokeGrenade.cs:89`)
  - Alocações: `public HashSet<int> AffectedSmokes = new HashSet<int>();` (`BotSmokeGrenade.cs:9`)
- **Estado:**
  - `AffectedSmokes` (`BotSmokeGrenade.cs:9`): `public HashSet<int> AffectedSmokes = new HashSet<int>();` — Coleção com os identificadores de granadas fumígenas cuja nuvem envolve atualmente o combatente.
  - `SmokeModif` (`BotSmokeGrenade.cs:12`): `public BotLastBlindEffectModifierClass SmokeModif;` — Instância do modificador de cegueira e precisão aplicado ao bot enquanto permanece sob o efeito da fumaça.
  - `LastPlace` (`BotSmokeGrenade.cs:15`): `public GClass578 LastPlace;` — Estrutura descritiva do centro e área de espalhamento da última granada de fumaça registrada.
  - `WillShootToSmoke` (`BotSmokeGrenade.cs:18`): `public bool WillShootToSmoke;` — Sinalizador booleano que expressa a intenção do combatente de efetuar disparos contínuos contra a fumaça.
  - `NextCheckTime` (`BotSmokeGrenade.cs:21`): `public float NextCheckTime;` — Timestamp de controle para reavaliação periódica das condições de disparo através do nevoeiro.
  - `SmokeEndTime` (`BotSmokeGrenade.cs:24`): `public float SmokeEndTime;` — Timestamp que marca a estimativa de dissipação final da cortina de fumaça.
  - `IsInSmoke` (`BotSmokeGrenade.cs:27`): `public bool IsInSmoke { get; set; }` — Propriedade booleana que indica se o bot está atualmente imerso em alguma nuvem de fumaça ativa.
  - `PlaceToShoot` (`BotSmokeGrenade.cs:29`): `public Vector3 PlaceToShoot => LastPlace.Position + Vector3.up * 1.3f;` — Propriedade que obtém a coordenada tridimensional alvo elevada em 1.3 metros para os disparos na fumaça.
- **Métodos:**
  - `BotSmokeGrenade` (`BotSmokeGrenade.cs:31`): `public BotSmokeGrenade(BotOwner owner)` — Construtor padrão que vincula o subsistema à entidade do bot.
  - `SmokeEnter` (`BotSmokeGrenade.cs:36`): `public void SmokeEnter(int throwableId)` — Registra o ingresso do bot no raio de efeito de uma granada de fumaça e aciona method_0. chamadores (il-index): `EFT.BotsSmokesVisionSystem::method_1`
  - `SmokeExit` (`BotSmokeGrenade.cs:42`): `public void SmokeExit(int throwableId)` — Remove o identificador da granada fumígena e reavalia a condição de exposição na fumaça. chamadores (il-index): `EFT.BotsSmokesVisionSystem::Update`, `EFT.BotsSmokesVisionSystem::method_1`
  - `ShallShoot` (`BotSmokeGrenade.cs:48`): `public bool ShallShoot()` — Verifica se o bot deve abrir fogo às cegas testando distância do inimigo, temporizadores e desobstrução por Raycast. chamadores (il-index): `Class104::EndShootToSmoke`, `Class99::EndShootToSmoke`, `GClass141::GetDecision`, `GClass142::GetDecision`, `GClass145::GetDecision`, `GClass158::GetDecision`, `GClass160::GetDecision`, `GClass161::GetDecision` e mais 7
  - `AddSmokeGrenadeData` (`BotSmokeGrenade.cs:100`): `public void AddSmokeGrenadeData(GClass578 place)` — Registra os dados de dispersão da fumaça, sorteia tática de emboscada e marca coberturas próximas como avistadas. chamadores (il-index): `BotsGroup::AddSmokePlace`
  - `method_0` (`BotSmokeGrenade.cs:121`): `public void method_0()` — Aplica ou remove os modificadores de atenuação visual e precisão em Settings.Current conforme o estado IsInSmoke. chamadores (il-index): `BotSmokeGrenade::SmokeEnter`, `BotSmokeGrenade::SmokeExit`
- **Para o Cortex:** Valioso para enriquecer reações atmosféricas e emboscadas com fumaça tática.

## `BotSuppressGrenade` — Supressão tática com granadas

`BotSuppressGrenade.cs`, 76 linhas, herda de `GClass519`. Declaração: `public class BotSuppressGrenade : GClass519` (`BotSuppressGrenade.cs:7`), corpo até `:76`.

Planeja e executa arremessos de granadas defensivas e de fragmentação voltados a suprimir posições de cobertura inimigas. Calcula trajetórias balísticas e arcos de lançamento em 45 graus para forçar o recuo de oponentes abrigados. Notifica a conclusão do arremesso por meio do evento OnSupressComplete para sincronizar manobras aliadas.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `BotOwner_0.WeaponManager.Grenades.OnGrenadeThrowComplete += method_3;` (`BotSuppressGrenade.cs:56`), `BotOwner_0.WeaponManager.Grenades.OnGrenadeThrowComplete -= method_3;` (`BotSuppressGrenade.cs:74`)
- **Estado:**
  - `OnSupressComplete` (`BotSuppressGrenade.cs:9`): `public event Action<BotSuppressGrenade> OnSupressComplete;` — Evento emitido logo após a conclusão física do lançamento da granada de supressão.
- **Métodos:**
  - `BotSuppressGrenade` (`BotSuppressGrenade.cs:11`): `public BotSuppressGrenade([NotNull] BotOwner owner)` — Construtor que recebe o BotOwner e inicializa a classe base de supressão GClass519.
  - `Init` (`BotSuppressGrenade.cs:16`): `public bool Init(EnemyInfo enemyToSuppress, ThrowWeapType? grenadeType, CustomNavigationPoint posToDo, AIGreandeAng throwAngle = A …` — Sobrecarga de inicialização que aceita tipo opcional de granada e delega para o cálculo balístico. chamadores (il-index): `GClass158::method_23` ×3, `GClass161::method_24` ×3, `GClass162::method_23` ×3, `GClass62::method_30` ×3
  - `Init` (`BotSuppressGrenade.cs:26`): `public bool Init(EnemyInfo enemyToSuppress, CustomNavigationPoint fromCurPos, AIGreandeAng throwAngle = AIGreandeAng.ang45)` — Calcula a trajetória balística de arremesso a partir do ponto atual até o alvo com ângulo configurado. chamadores (il-index): `BotSuppressGrenade::Init`
  - `Init` (`BotSuppressGrenade.cs:43`): `public bool Init(Vector3 targetPosition, AIGreandeAng throwAngle = AIGreandeAng.ang45)` — Sobrecarga que recebe diretamente a coordenada espacial de destino e valida se o arremesso é fisicamente viável. chamadores (il-index): **nenhum**
  - `Activate` (`BotSuppressGrenade.cs:54`): `public override void Activate()` — Inscreve o callback method_3 no evento OnGrenadeThrowComplete do gerenciador de armas. chamadores (il-index): **nenhum**
  - `method_3` (`BotSuppressGrenade.cs:59`): `public void method_3(ThrowWeapItemClass throwWeap)` — Callback de término do arremesso que aplica a duração de supressão configurada e dispara OnSupressComplete. chamadores (il-index): `BotSuppressGrenade::Activate` (ponteiro), `BotSuppressGrenade::Dispose` (ponteiro)
  - `Dispose` (`BotSuppressGrenade.cs:72`): `public override void Dispose()` — Desinscreve o listener method_3 do evento OnGrenadeThrowComplete. chamadores (il-index): **nenhum**
- **Para o Cortex:** Excelente para desentocar jogadores entrincheirados em salas ou atrás de muretas.

## `BotSuppressStationary` — Supressão com armas estacionárias

`BotSuppressStationary.cs`, 98 linhas, herda de `GClass429`. Declaração: `public class BotSuppressStationary : GClass429` (`BotSuppressStationary.cs:6`), corpo até `:98`.

Controla a operação de metralhadoras fixas montadas e lança-granadas pesados instalados no cenário para fogo de saturação contra alvos designados. Alterna entre modos táticos de fogo direto (MG) e bombardeio de área ao vincular-se a uma arma estacionária. Possui rotinas para direcionar a mira para inimigos conhecidos ou coordenadas de terreno.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `BotOwner_0.WeaponManager.Stationary.OnLinkedWeaponChange += method_0;` (`BotSuppressStationary.cs:40`), `Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(EnemyInfo.Person.ProfileId).BeingHitAction -= method_2;` (`BotSuppressStationary.cs:77`)
- **Estado:**
  - `NoSupress` (`BotSuppressStationary.cs:9`): `public GClass518 NoSupress;` — Instância da lógica inativa representando a ausência de supressão estacionária.
  - `MgSuppress` (`BotSuppressStationary.cs:12`): `public GClass517 MgSuppress;` — Instância da lógica operacional de supressão contínua com metralhadora pesada.
  - `ArtillerySuppress` (`BotSuppressStationary.cs:15`): `public GClass516 ArtillerySuppress;` — Instância da lógica de bombardeio contínuo com lança-granadas automático estacionário.
  - `EnemyInfo` (`BotSuppressStationary.cs:18`): `public EnemyInfo EnemyInfo;` — Referência aos dados de combate do oponente designado como alvo prioritário do fogo fixo.
  - `PointToArtSuppress` (`BotSuppressStationary.cs:21`): `public Func<Vector3> PointToArtSuppress { get; set; }` — Propriedade que guarda o delegado fornecedor das coordenadas espaciais para fogo de saturação.
  - `CurUsingLogic` (`BotSuppressStationary.cs:24`): `public AbstractSuppressStationary CurUsingLogic { get; set; }` — Propriedade que referencia a lógica de supressão atualmente em execução.
  - `LastHitTargetTime` (`BotSuppressStationary.cs:27`): `public float LastHitTargetTime { get; set; }` — Propriedade que registra o timestamp do último impacto de projétil desferido contra o alvo.
- **Métodos:**
  - `BotSuppressStationary` (`BotSuppressStationary.cs:29`): `public BotSuppressStationary(BotOwner owner)` — Construtor que aloca as três instâncias lógicas e define NoSupress como padrão.
  - `Activate` (`BotSuppressStationary.cs:38`): `public void Activate()` — Conecta o método method_0 ao evento OnLinkedWeaponChange para acompanhar a arma estacionária assumida. chamadores (il-index): `EFT.BotOwner::method_10`
  - `method_0` (`BotSuppressStationary.cs:43`): `public void method_0(StationaryWeaponLink obj)` — Atualiza a lógica ativa em CurUsingLogic conforme o tipo da arma estacionária acoplada. chamadores (il-index): `BotSuppressStationary::Activate` (ponteiro)
  - `SetTargetGetter` (`BotSuppressStationary.cs:59`): `public void SetTargetGetter(Func<Vector3> pointToArtSuppress)` — Define a função de obtenção de coordenadas espaciais para bombardeio de saturação. chamadores (il-index): `ExUsecBrainClass::method_21`, `GClass430::method_3`, `GClass82::method_15`
  - `SetTargetGetter` (`BotSuppressStationary.cs:66`): `public void SetTargetGetter(Func<Vector3> pointToArtSuppress, EnemyInfo enemyInfo)` — Sobrecarga que vincula tanto o fornecedor de coordenadas quanto o inimigo específico. chamadores (il-index): `ExUsecBrainClass::method_22`
  - `method_1` (`BotSuppressStationary.cs:73`): `public void method_1()` — Desinscreve a tentativa de callback de dano em BeingHitAction do alvo anterior. chamadores (il-index): `BotSuppressStationary::Dispose`, `BotSuppressStationary::SetTargetGetter`
  - `Dispose` (`BotSuppressStationary.cs:81`): `public void Dispose()` — Libera recursos invocando a desinscrição implementada em method_1. chamadores (il-index): `EFT.BotOwner::Dispose`
  - `method_2` (`BotSuppressStationary.cs:86`): `public void method_2(DamageInfoStruct damageInfo, EBodyPart arg2, float arg3)` — Callback pretendido para registrar impactos de projéteis em LastHitTargetTime (inatingível por ausência de inscrição). chamadores (il-index): `BotSuppressStationary::method_1` (ponteiro)
  - `HaveEnemy` (`BotSuppressStationary.cs:94`): `public bool HaveEnemy()` — Verifica se há um inimigo atualmente designado para o fogo estacionário. chamadores (il-index): `GClass81::EndSuppressStationary`
- **Para o Cortex:** Fulcral para metralhadores fixos em mapas com posições pesadas como Reserve, Customs e Streets.

## `BotTurnAwayLight` — Esquiva visual de lanternas

`BotTurnAwayLight.cs`, 110 linhas, herda de `GClass429`. Declaração: `public class BotTurnAwayLight : GClass429` (`BotTurnAwayLight.cs:7`), corpo até `:110`.

Força o bot a desviar imediatamente a linha de visada na direção oposta a lanternas táticas ofuscantes miradas em seus olhos. Interrompe a visada direta com deslocamento angular motor por até 4 segundos. Restaura o controle visual após o tempo limite ou quando a fonte ofuscante cessa.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - StartTime > 4f)` (`BotTurnAwayLight.cs:48`), `if (Time.time - StartTime > 4f)` (`BotTurnAwayLight.cs:72`)
  - Inscrições em evento: `Timer.OnTimer += action;` (`BotTurnAwayLight.cs:103`)
- **Estado:**
  - `MAX_TURN_AWAY_TIME` (`BotTurnAwayLight.cs:30`): `public const float MAX_TURN_AWAY_TIME = 4f;` — Constante de tempo limite de 4 segundos que define a duração máxima da esquiva de luz.
  - `IsActive_1` (`BotTurnAwayLight.cs:33`): `public bool IsActive_1;` — Sinalizador booleano privado que marca se a manobra de desvio visual está em execução ativa.
  - `StartTime` (`BotTurnAwayLight.cs:36`): `public float StartTime;` — Timestamp do início da manobra de esquiva visual contra a lanterna.
  - `PosToTurnAway` (`BotTurnAwayLight.cs:39`): `public Func<Vector3?> PosToTurnAway;` — Delegado que fornece as coordenadas tridimensionais da fonte de luz ofuscante a ser evitada.
  - `Timer` (`BotTurnAwayLight.cs:42`): `public GClass641.IBotTimer Timer;` — Temporizador da interface IBotTimer utilizado para aplicar atraso de reação programado.
- **Métodos:**
  - `BotTurnAwayLight` (`BotTurnAwayLight.cs:56`): `public BotTurnAwayLight([NotNull] BotOwner owner)` — Construtor que inicializa o componente com o BotOwner correspondente.
  - `Update` (`BotTurnAwayLight.cs:61`): `public void Update()` — Orienta a visão na direção contrária à fonte luminosa a cada frame e cancela o desvio ao expirar 4 segundos. chamadores (il-index): `GClass288::UpdateNodeByBrain`
  - `Activate` (`BotTurnAwayLight.cs:83`): `public void Activate(Func<Vector3?> posToTurnAway, float delay = 0f)` — Agenda ou dispara imediatamente o desvio da mira contra a luz utilizando delegado ou temporizador. chamadores (il-index): `BotBewareGrenade::TurnAwayFlash`
- **Para o Cortex:** Essencial para combates em corredores escuros e raids noturnas, valorizando o uso de lanternas táticas pelo jogador.

### `Class244` (aninhada em `BotTurnAwayLight`) — Closure de ativação de esquiva

`BotTurnAwayLight.cs`, 110 linhas. Declaração: `public class Class244` (`BotTurnAwayLight.cs:10`), corpo até `:27`.

Classe aninhada em BotTurnAwayLight para encapsular o provedor da posição da lanterna e disparar a ativação da manobra após o atraso do temporizador.

- **Criação:** construtor chamado por (il-index): `BotTurnAwayLight::Activate`
- **Estado:**
  - `botTurnAwayLight_0` (`BotTurnAwayLight.cs:12`): `public BotTurnAwayLight botTurnAwayLight_0;` — Referência à instância hospedeira de BotTurnAwayLight.
  - `posToTurnAway` (`BotTurnAwayLight.cs:14`): `public Func<Vector3?> posToTurnAway;` — Função que calcula as coordenadas da luz ofuscante.
- **Métodos:**
  - `method_0` (`BotTurnAwayLight.cs:16`): `public void method_0()` — Ação executada ao término do temporizador para configurar PosToTurnAway e marcar IsActive_1 como verdadeiro. chamadores (il-index): `BotTurnAwayLight::Activate` (ponteiro)
- **Para o Cortex:** Mecanismo interno do compilador para agendamento assíncrono de reação a lanternas.

## `BotNeutralsCheskData` — Checagem de jogadores neutros

`BotNeutralsCheskData.cs`, 84 linhas, herda de `GClass429`. Declaração: `public class BotNeutralsCheskData : GClass429` (`BotNeutralsCheskData.cs:6`), corpo até `:84`.

Contém rotinas para escanear e monitorar jogadores neutros visíveis dentro de um raio de 100 metros. Projeta a identificação do neutro mais próximo através de Linecasts de cabeça a cabeça. Mantém a referência do neutro ativa até sua morte ou descarte da partida (método de varredura não é chamado no EFT nativo).

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (PeriodUpdate > Time.time)` (`BotNeutralsCheskData.cs:29`), `PeriodUpdate = Time.time + 5f;` (`BotNeutralsCheskData.cs:33`), `return Time.time - SettedTime < 5.5f;` (`BotNeutralsCheskData.cs:82`)
  - Inscrições em evento: `ClosestsVisible_1.OnIPlayerDeadOrUnspawn -= method_1;` (`BotNeutralsCheskData.cs:57`), `ClosestsVisible_1.OnIPlayerDeadOrUnspawn += method_1;` (`BotNeutralsCheskData.cs:63`), `ClosestsVisible_1.OnIPlayerDeadOrUnspawn -= method_1;` (`BotNeutralsCheskData.cs:76`)
  - Laços: `foreach (KeyValuePair<IPlayer, BotSettingsClass> neutral in BotOwner_0.BotsGroup.Neutrals)` (`BotNeutralsCheskData.cs:36`)
  - Física e navegação: `return Physics.Linecast(player.PlayerBones.Head.position, position);` (`BotNeutralsCheskData.cs:50`)
- **Estado:**
  - `ClosestsVisible_1` (`BotNeutralsCheskData.cs:9`): `public IPlayer ClosestsVisible_1;` — Referência do jogador neutro mais próximo atualmente identificado no campo de visão.
  - `PeriodUpdate` (`BotNeutralsCheskData.cs:12`): `public float PeriodUpdate;` — Timestamp de controle para espaçar as varreduras de jogadores neutros a cada 5 segundos.
  - `SettedTime` (`BotNeutralsCheskData.cs:15`): `public float SettedTime;` — Timestamp em que o contato visual com o neutro foi estabelecido.
  - `PERIOD_CHECK` (`BotNeutralsCheskData.cs:18`): `public const float PERIOD_CHECK = 5f;` — Constante de intervalo de 5 segundos entre checagens periódicas de neutros.
  - `ClosestsVisible` (`BotNeutralsCheskData.cs:20`): `public IPlayer ClosestsVisible => ClosestsVisible_1;` — Propriedade pública de acesso ao jogador neutro ClosestsVisible_1.
- **Métodos:**
  - `BotNeutralsCheskData` (`BotNeutralsCheskData.cs:22`): `public BotNeutralsCheskData(BotOwner owner)` — Construtor padrão que vincula o subsistema à entidade do bot.
  - `ManualUpdate` (`BotNeutralsCheskData.cs:27`): `public void ManualUpdate()` — Varre a lista de neutros do grupo a cada 5 segundos selecionando o mais próximo com linha de visão (sem chamador ativo no EFT). chamadores (il-index): **nenhum**
  - `CanSeeNeautral` (`BotNeutralsCheskData.cs:47`): `public bool CanSeeNeautral(IPlayer player)` — Executa Physics.Linecast entre as cabeças dos combatentes para validar linha de visada direta. chamadores (il-index): `BotGiftData::IsPlayerOnDistance`, `BotNeutralsCheskData::ManualUpdate`
  - `method_0` (`BotNeutralsCheskData.cs:53`): `public void method_0(IPlayer player)` — Atualiza a referência do jogador neutro, marca o tempo e gerencia a inscrição em OnIPlayerDeadOrUnspawn. chamadores (il-index): `BotNeutralsCheskData::ManualUpdate`, `BotNeutralsCheskData::method_1`
  - `method_1` (`BotNeutralsCheskData.cs:67`): `public void method_1(IPlayer obj)` — Callback de término do jogador neutro que anula a referência ativa. chamadores (il-index): `BotNeutralsCheskData::Dispose` (ponteiro), `BotNeutralsCheskData::method_0` ×2 (ponteiro)
  - `Dispose` (`BotNeutralsCheskData.cs:72`): `public void Dispose()` — Desinscreve o evento OnIPlayerDeadOrUnspawn da entidade do jogador neutro monitorado. chamadores (il-index): `EFT.BotOwner::Dispose`
  - `IsInPeriod` (`BotNeutralsCheskData.cs:80`): `public bool IsInPeriod()` — Verifica se o contato com o jogador neutro ocorreu há menos de 5.5 segundos. chamadores (il-index): `GClass278::Look`
- **Para o Cortex:** Útil para IA cooperativa de Scavs com jogadores com bom karma, mas deve ser ativado com chamador explícito.

## `LookData` — Orientação visual e cantos de cobertura

`LookData.cs`, 248 linhas, herda de `GClass429`. Declaração: `public class LookData : GClass429` (`LookData.cs:5`), corpo até `:248`.

Calcula os ângulos e direções para onde o bot deve apontar a cabeça e os olhos em situações táticas de combate e patrulha. Alterna a observação entre lados opostos de paredes de abrigo e orienta a atenção em direção a estímulos auditivos. Oferece método de fábrica estático que deriva subtipos especializados para chefes infectados.

- **Criação:** construtor chamado por (il-index): `GClass499::.ctor`, `LookData::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!(Time.time > NextCheckTimeSetLookHearing))` (`LookData.cs:58`), `NextCheckTimeSetLookHearing = Time.time + BotOwner_0.Settings.FileSettings.Look.WAIT_NEW_SENSOR * (UnityEngine.Random.value + 0.2f);` (`LookData.cs:63`), `if (BotOwner_0.Memory.GoalEnemy != null && Time.time - BotOwner_0.Memory.GoalEnemy.TimeLastSeenReal < LOOK_TO_ENEMY_TIME)` (`LookData.cs:68`), `if (BotOwner_0.Memory.LastEnemy != null && Time.time - BotOwner_0.Memory.LastEnemy.TimeLastSeenReal < LOOK_TO_ENEMY_TIME)` (`LookData.cs:71`), `num = Time.time - enemyInfo.TimeLastSeen;` (`LookData.cs:78`), `if (!(Time.time - placeForCheck.CreatedTime < BotOwner_0.Settings.FileSettings.Hearing.LOOK_ONLY_DANGER_DELTA) || placeForCheck.Ty …` (`LookData.cs:94`), `bool flag3 = enemyInfo != null && Time.time - enemyInfo.TimeLastSeen < BotOwner_0.Settings.FileSettings.Hearing.LOOK_ONLY_DANGER_DELTA;` (`LookData.cs:113`), `if (placeForCheck != null && Time.time - placeForCheck.CreatedTime < BotOwner_0.Settings.FileSettings.Look.OLD_TIME_POINT)` (`LookData.cs:120`), `if (Time.time > NextCheckTimeSetLookAnotherSide && closestPoint != null)` (`LookData.cs:138`), `NextCheckTimeSetLookAnotherSide = Time.time + num3;` (`LookData.cs:141`), `if (!vector.HasValue && BotOwner_0.Memory.LastEnemy != null && Time.time - BotOwner_0.Memory.LastEnemy.TimeLastSeen < BotOwner_0.S …` (`LookData.cs:169`), `bool flag4 = enemyInfo == null || Time.time - enemyInfo.TimeLastSeen > 20f;` (`LookData.cs:180`)
  - Física e navegação: `if (Physics.Raycast(new Ray(BotOwner_0.MyHead.position, vector), out var _, BotOwner_0.Settings.FileSettings.Look.DIST_CHECK_WALL, …` (`LookData.cs:242`)
- **Estado:**
  - `LastSideSign` (`LookData.cs:8`): `public int LastSideSign = 1;` — Sinal multiplicador (-1 ou 1) que registra o último lado da cobertura para onde a visão alternou.
  - `NextCheckTimeSetLookAnotherSide` (`LookData.cs:11`): `public float NextCheckTimeSetLookAnotherSide;` — Timestamp que restringe a alternância de visada entre cantos da cobertura.
  - `LOOK_TO_ENEMY_TIME` (`LookData.cs:14`): `public float LOOK_TO_ENEMY_TIME = 10f;` — Constante de 10 segundos delimitando o tempo de manutenção do olhar cravado no inimigo visto recentemente.
  - `NextCheckTimeSetLookHearing` (`LookData.cs:17`): `public float NextCheckTimeSetLookHearing;` — Timestamp que agenda a próxima avaliação de olhar orientada por sons.
- **Métodos:**
  - `Create` (`LookData.cs:19`): `public static LookData Create(BotOwner owner)` — Método de fábrica estático que instancia GClass499 para zumbis e infectados ou LookData convencional para bots normais. chamadores (il-index): `EFT.BotOwner::Create`
  - `LookData` (`LookData.cs:28`): `public LookData(BotOwner owner)` — Construtor que associa o subsistema à entidade do BotOwner.
  - `ResetUpdateTime` (`LookData.cs:34`): `public void ResetUpdateTime()` — Redefine contadores forçando nova reavaliação imediata de visada. chamadores (il-index): `BotHearingSensor::method_2`, `GClass236::method_14`
  - `IsLookPointExistAndValid` (`LookData.cs:42`): `public virtual bool IsLookPointExistAndValid(CustomNavigationPoint point)` — Valida virtualmente se o ponto de observação na cobertura está definido e operacional. chamadores (il-index): `GClass499::SetLookPointByHearing`, `LookData::SetLookPointByHearing`
  - `SetLookPointByHearing` (`LookData.cs:47`): `public virtual void SetLookPointByHearing(CustomNavigationPoint closestPoint = null)` — Atualiza a direção do olhar com base em estímulos sonoros recentes respeitando o temporizador de novos sensores. chamadores (il-index): `BotGoToPointData::UpdateToGo`, `BotPlayerFollowData::UpdateFromNode`, `BotPriorityAxeTarget::method_0`, `BotSearchData::GoStraightCoverPoint`, `BotSearchData::UpdateByNode`, `GClass160::GetDecision`, `GClass197::UpdateNodeByBrain`, `GClass198::method_0` e mais 28
  - `RotateWallBySide` (`LookData.cs:222`): `public Vector3 RotateWallBySide(CustomNavigationPoint covPoint, int side = 0)` — Calcula a rotação do vetor perpendicular da parede de cobertura para espiar pelo lado correspondente. chamadores (il-index): `BotMover::ModifVectorByWallSide`, `GClass499::SetLookPointByHearing` ×3, `LookData::SetLookPointByHearing` ×4
  - `UsePlaceForCheck` (`LookData.cs:235`): `public Vector3 UsePlaceForCheck(PlaceForCheck palce)` — Converte um ponto suspeito PlaceForCheck em vetor espacial de direção visual utilizável. chamadores (il-index): `GClass499::SetLookPointByHearing` ×3, `LookData::SetLookPointByHearing` ×3
- **Para o Cortex:** Núcleo primordial de controle visual dos bots, determinante para a percepção humana crível de atenção e vigilância.

## `DecisionQueue` — Fila sequencial de decisões

`DecisionQueue.cs`, 41 linhas, herda de `GClass429`. Declaração: `public class DecisionQueue : GClass429` (`DecisionQueue.cs:5`), corpo até `:41`.

Estrutura FIFO para enfileiramento de decisões táticas subsequentes do bot. Permite enfileirar e consultar decisões pontuais (Peek e Enqueue), mas os métodos de consumo Dequeue e HaveDeferredDecisions não possuem chamadores ativos no loop do EFT nativo.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Alocações: `public Queue<GClass537> DecisionQueue = new Queue<GClass537>();` (`DecisionQueue.cs:8`)
- **Estado:**
  - `DecisionQueue` (`DecisionQueue.cs:8`): `public Queue<GClass537> DecisionQueue = new Queue<GClass537>();` — Construtor que aloca a fila de decisões de combate.
  - `Count` (`DecisionQueue.cs:10`): `public int Count => DecisionQueue.Count;` — Propriedade que expõe o número de elementos pendentes na fila de decisões.
- **Métodos:**
  - `DecisionQueue` (`DecisionQueue.cs:12`): `public DecisionQueue(BotOwner owner)` — Construtor que aloca a fila de decisões de combate.
  - `Clear` (`DecisionQueue.cs:17`): `public void Clear()` — Esvazia todos os elementos atualmente retidos na fila. chamadores (il-index): `GClass459::EndOneMeleeAttack`
  - `Enqueue` (`DecisionQueue.cs:22`): `public void Enqueue(GClass537 nextDecision)` — Enfileira nova decisão tática na cauda da fila (invocado ao fim de ataques corpo a corpo). chamadores (il-index): `GClass459::EndOneMeleeAttack`
  - `Peek` (`DecisionQueue.cs:27`): `public GClass537 Peek()` — Examina o elemento no início da fila de decisões sem removê-lo. chamadores (il-index): `GClass160::GetDecision`
  - `Dequeue` (`DecisionQueue.cs:32`): `public GClass537 Dequeue()` — Desenfileira e retorna a decisão no início da fila (sem chamador ativo no EFT). chamadores (il-index): **nenhum**
  - `HaveDeferredDecisions` (`DecisionQueue.cs:37`): `public bool HaveDeferredDecisions()` — Indica se há decisões pendentes na fila (sem chamador ativo no EFT). chamadores (il-index): **nenhum**
- **Para o Cortex:** Não é morta: o Tagilla a usa e ela trava a camada de emboscada dele em `attackMoving` (ver §4.6). O Cortex não precisa dessa fila; se tiver fila de decisões, precisa consumir o item.

## `BotVoxelesPersonalData` — Particionamento volumétrico em voxels

`BotVoxelesPersonalData.cs`, 132 linhas, herda de `GClass429`. Declaração: `public class BotVoxelesPersonalData : GClass429` (`BotVoxelesPersonalData.cs:7`), corpo até `:132`.

Provê o mapeamento espacial tridimensional do mapa em células cúbicas (voxels) de 10m x 5m x 10m para consultas de coberturas e pontos de interesse em tempo constante. Converte coordenadas globais contínuas em índices de voxel discretizados e emite notificações via OnVoxelChange ao cruzar fronteiras de células. Permite buscas expandidas em anéis concêntricos de vizinhança volumétrica.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Laços: `for (int i = 1; i < 10; i++)` (`BotVoxelesPersonalData.cs:74`), `foreach (NavGraphVoxelSimple item in Data.GetVoxelesExtended(value, value2, value3, i, onlyWithPoints: false))` (`BotVoxelesPersonalData.cs:76`)
  - Alocações: `public List<CustomNavigationPoint> AllPoints = new List<CustomNavigationPoint>();` (`BotVoxelesPersonalData.cs:10`), `return AllPoints.Where(func).ToList();` (`BotVoxelesPersonalData.cs:35`)
- **Estado:**
  - `AllPoints` (`BotVoxelesPersonalData.cs:10`): `public List<CustomNavigationPoint> AllPoints = new List<CustomNavigationPoint>();` — Coleção de todos os nós CustomNavigationPoint atribuídos ao bot no mapa.
  - `Data` (`BotVoxelesPersonalData.cs:13`): `public AICoversData Data;` — Referência à estrutura global AICoversData contendo a matriz tridimensional de voxels do mapa.
  - `MaxX` (`BotVoxelesPersonalData.cs:15`): `public int MaxX => Data.MaxX;` — Dimensão máxima da grade volumétrica ao longo do eixo horizontal X.
  - `MaxY` (`BotVoxelesPersonalData.cs:17`): `public int MaxY => Data.MaxY;` — Dimensão máxima da grade volumétrica ao longo do eixo vertical Y.
  - `MaxZ` (`BotVoxelesPersonalData.cs:19`): `public int MaxZ => Data.MaxZ;` — Dimensão máxima da grade volumétrica ao longo do eixo horizontal Z.
  - `_min` (`BotVoxelesPersonalData.cs:21`): `public Vector3 _min => Data.MinVoxelesValues;` — Coordenadas mínimas da bounding box de navegação do mapa obtidas em MinVoxelesValues.
  - `CurVoxel` (`BotVoxelesPersonalData.cs:24`): `public NavGraphVoxelSimple CurVoxel { get; set; }` — Propriedade que referencia a célula cúbica NavGraphVoxelSimple onde o combatente está localizado.
  - `OnVoxelChange` (`BotVoxelesPersonalData.cs:26`): `public event Action<NavGraphVoxelSimple> OnVoxelChange;` — Evento emitido sempre que o bot se desloca para um voxel volumétrico diferente.
- **Métodos:**
  - `BotVoxelesPersonalData` (`BotVoxelesPersonalData.cs:28`): `public BotVoxelesPersonalData(BotOwner owner)` — Construtor padrão que vincula o subsistema ao BotOwner.
  - `Points` (`BotVoxelesPersonalData.cs:33`): `public List<CustomNavigationPoint> Points(Func<CustomNavigationPoint, bool> func)` — Filtra e retorna pontos de navegação válidos utilizando predicado condicional fornecido. chamadores (il-index): `GClass170::.ctor`, `GClass172::.ctor`, `GClass409::GetPoint`
  - `Activate` (`BotVoxelesPersonalData.cs:38`): `public void Activate(AICoversData data)` — Conecta a estrutura AICoversData e extrai os pontos atribuídos ao bot. chamadores (il-index): `EFT.BotOwner::method_10`
  - `GetLastConnectionId` (`BotVoxelesPersonalData.cs:45`): `public int GetLastConnectionId()` — Retorna o identificador do grupo de conexão da última cobertura ou do voxel atual. chamadores (il-index): `BotStationaryWeaponData::TryFindClosests`
  - `GetVoxelSafe` (`BotVoxelesPersonalData.cs:54`): `public NavGraphVoxelSimple GetVoxelSafe(Vector3 pos, bool withLogs = false)` — Converte posição contínua em índices discretizados X, Y, Z e busca o voxel na matriz com fallback expansivo. chamadores (il-index): `BotCoverSearchInfo::GetVoxelSafe`, `BotCoversData::GetClosePoints`, `BotMover::Activate`, `BotMover::method_9`
  - `GetVoxelesExtended` (`BotVoxelesPersonalData.cs:94`): `public List<NavGraphVoxelSimple> GetVoxelesExtended(Vector3 pos, int rad, bool onlyWithPoints)` — Retorna lista de células cúbicas em um raio de vizinhança ao redor da coordenada informada. chamadores (il-index): `BotCoverSearchInfo::GetVoxelesExtended`, `BotUnderbarrelLauncherController::method_0`, `PatrolLootPointsData::UpdateFindNextLootPoint`
  - `GetClosestsPointVoxelesExtended` (`BotVoxelesPersonalData.cs:105`): `public GroupPoint GetClosestsPointVoxelesExtended(Vector3 pos, int rad, int connectionGroup, bool withFoliage)` — Localiza o ponto de cobertura navegável mais próximo nos voxels vizinhos considerando folhagem e conexões. chamadores (il-index): `BotCoverSearchInfo::GetClosestsPointVoxelesExtended`
  - `SetCurrectVoxel` (`BotVoxelesPersonalData.cs:116`): `public void SetCurrectVoxel(NavGraphVoxelSimple prevVoxel)` — Atualiza a célula CurVoxel e dispara o evento OnVoxelChange se houve transição de célula. chamadores (il-index): `GClass588::SetPos`
  - `GetVoxelSafeByIndex` (`BotVoxelesPersonalData.cs:125`): `public NavGraphVoxelSimple GetVoxelSafeByIndex(int x, int y, int z)` — Acessa diretamente a célula da matriz tridimensional a partir de índices inteiros com proteção de clamp. chamadores (il-index): `BotCoversData::GetVoxelesInRadius` ×4
- **Para o Cortex:** Subsistema de altíssimo valor de engenharia espacial, devendo ser integralmente reaproveitado pelo Cortex para otimizar queries.

## `BotNavMeshCutterController` — Reação a cortes de NavMesh

`BotNavMeshCutterController.cs`, 30 linhas, herda de `GClass429`. Declaração: `public class BotNavMeshCutterController : GClass429` (`BotNavMeshCutterController.cs:4`), corpo até `:30`.

Monitora eventos de corte dinâmico de malha de navegação (portas rompidas, obstáculos destruídos ou bloqueios novos) notificados pelo controlador global da raid. Avalia se o obstáculo cortado está na mesma BotZone e a uma distância ao quadrado inferior a 225 metros quadrados (15 metros lineares). Caso seja relevante, força o recálculo imediato de rota pelo Mover.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `cutController.OnCutComplete = (Action<BotOwner, NavMeshCutElement>)Delegate.Combine(cutController.OnCutComplete, new Action<BotOwn …` (`BotNavMeshCutterController.cs:14`), `cutController.OnCutComplete = (Action<BotOwner, NavMeshCutElement>)Delegate.Remove(cutController.OnCutComplete, new Action<BotOwne …` (`BotNavMeshCutterController.cs:28`)
- **Métodos:**
  - `BotNavMeshCutterController` (`BotNavMeshCutterController.cs:6`): `public BotNavMeshCutterController(BotOwner owner)` — Construtor que vincula o componente à entidade do BotOwner.
  - `Activate` (`BotNavMeshCutterController.cs:11`): `public void Activate()` — Inscreve o handler method_0 no evento global CutController.OnCutComplete. chamadores (il-index): `EFT.BotOwner::method_10`
  - `method_0` (`BotNavMeshCutterController.cs:17`): `public void method_0(BotOwner bot, NavMeshCutElement element)` — Verifica proximidade euclidiana de até 15 metros na mesma BotZone e comanda RecalcWay para atualizar a rota. chamadores (il-index): `BotNavMeshCutterController::Activate` (ponteiro), `BotNavMeshCutterController::Dispose` (ponteiro)
  - `Dispose` (`BotNavMeshCutterController.cs:25`): `public void Dispose()` — Desinscreve o delegate method_0 de CutController.OnCutComplete. chamadores (il-index): `EFT.BotOwner::Dispose`
- **Para o Cortex:** Relevante para desobstrução de caminhos e reação dinâmica a brechas sem bots ficarem correndo contra paredes.

## `BotReceiver` — Recepção de comandos e gestos

`BotReceiver.cs`, 322 linhas, herda de `GClass429`. Declaração: `public class BotReceiver : GClass429` (`BotReceiver.cs:6`), corpo até `:322`.

Interpreta vocalizações de ordens (siga-me, socorro, pare, cobertura), gestos manuais e inclinações amistosas emitidos por jogadores humanos e líderes de esquadrão. Aplica filtros rigorosos de facção, distância máxima e cooldowns de 120 segundos por tipo de ordem. Inscreve-se em 4 eventos globais do `BotEventHandler` só na ativação (`BotReceiver.cs:64-67`, via `BotOwner.method_10`) e se desinscreve no `Dispose` (`BotReceiver.cs:317-320`), que o `BotOwner.Dispose` sempre alcança para um bot ativado (ver §4.2).

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!method_5(info.PlayerRequester) || (NextPossibleUse.TryGet(info.PlayerRequester.Id, info.phrase, out var val) && val > Time.ti …` (`BotReceiver.cs:73`), `NextPossibleUse.Set(info.PlayerRequester.Id, info.phrase, Time.time + 120f);` (`BotReceiver.cs:107`), `NextPossibleUse.Set(info.PlayerRequester.Id, info.phrase, Time.time + 120f);` (`BotReceiver.cs:120`), `NextPossibleUse.Set(info.PlayerRequester.Id, info.phrase, Time.time + 120f);` (`BotReceiver.cs:127`), `NextPossibleUse.Set(info.PlayerRequester.Id, info.phrase, Time.time + 120f);` (`BotReceiver.cs:130`), `NextPossibleUse.Set(info.PlayerRequester.Id, info.phrase, Time.time + 120f);` (`BotReceiver.cs:137`), `NextPossibleUse.Set(info.PlayerRequester.Id, info.phrase, Time.time + 120f);` (`BotReceiver.cs:150`), `NextPossibleUse.Set(info.PlayerRequester.Id, info.phrase, Time.time + 120f);` (`BotReceiver.cs:157`)
  - Inscrições em evento: `Singleton<BotEventHandler>.Instance.OnQETilt += method_4;` (`BotReceiver.cs:64`), `Singleton<BotEventHandler>.Instance.OnGestusShow += method_6;` (`BotReceiver.cs:65`), `Singleton<BotEventHandler>.Instance.OnPhraseSay += method_0;` (`BotReceiver.cs:66`), `Singleton<BotEventHandler>.Instance.OnHardAimDelegate += method_3;` (`BotReceiver.cs:67`), `Singleton<BotEventHandler>.Instance.OnHardAimDelegate -= method_3;` (`BotReceiver.cs:317`), `Singleton<BotEventHandler>.Instance.OnQETilt -= method_4;` (`BotReceiver.cs:318`), `Singleton<BotEventHandler>.Instance.OnGestusShow -= method_6;` (`BotReceiver.cs:319`), `Singleton<BotEventHandler>.Instance.OnPhraseSay -= method_0;` (`BotReceiver.cs:320`)
- **Estado:**
  - `BIG_SDIST` (`BotReceiver.cs:9`): `public const float BIG_SDIST = 10000f;` — Constante de alcance quadrático de 10000 metros quadrados (100 metros lineares) para comandos de voz de longo alcance.
  - `DELAY_FollowMe` (`BotReceiver.cs:12`): `public const float DELAY_FollowMe = 120f;` — Atraso de recarga fixado em 120 segundos para repetição da ordem verbal de siga-me.
  - `DELAY_GetInCover` (`BotReceiver.cs:15`): `public const float DELAY_GetInCover = 120f;` — Atraso de recarga de 120 segundos para novas ordens de busca de abrigo.
  - `DELAY_NeedHelp` (`BotReceiver.cs:18`): `public const float DELAY_NeedHelp = 120f;` — Atraso de 120 segundos imposto entre pedidos sucessivos de socorro.
  - `DELAY_Silence` (`BotReceiver.cs:21`): `public const float DELAY_Silence = 120f;` — Atraso de recarga de 120 segundos para comandos de silêncio.
  - `DELAY_Spreadout` (`BotReceiver.cs:24`): `public const float DELAY_Spreadout = 120f;` — Atraso de 120 segundos para requisições verbais de dispersão de esquadrão.
  - `DELAY_Stop` (`BotReceiver.cs:27`): `public const float DELAY_Stop = 120f;` — Atraso de recarga de 120 segundos para comandos de parada.
  - `MED_SDIST` (`BotReceiver.cs:30`): `public const float MED_SDIST = 625f;` — Alcance quadrático médio fixado em 625 metros quadrados (25 metros lineares) para ordens de dispersão.
  - `SMALL_SDIST` (`BotReceiver.cs:33`): `public const float SMALL_SDIST = 100f;` — Alcance quadrático curto de 100 metros quadrados (10 metros lineares) para comandos de proximidade.
  - `STANDART_DELAY` (`BotReceiver.cs:36`): `public const float STANDART_DELAY = 120f;` — Atraso de recarga padrão fixado em 120 segundos para frases genéricas.
  - `TALK_DELAY` (`BotReceiver.cs:39`): `public const float TALK_DELAY = 30f;` — Intervalo mínimo de 30 segundos entre vocalizações de resposta.
  - `NextPossibleUse` (`BotReceiver.cs:42`): `public GClass624<int, EPhraseTrigger, float> NextPossibleUse = new GClass624<int, EPhraseTrigger, float>();` — Tabela bidimensional que armazena os horários de liberação de uso para cada jogador e gatilho de frase.
  - `ForeverBlock` (`BotReceiver.cs:45`): `public GClass624<int, EPhraseTrigger, bool> ForeverBlock = new GClass624<int, EPhraseTrigger, bool>();` — Tabela bidimensional que registra bloqueio permanente contra ordens de jogadores rejeitadas com recusa.
- **Métodos:**
  - `CanReceiveFromPoint` (`BotReceiver.cs:47`): `public static bool CanReceiveFromPoint(Vector3 p, Vector3 from, Vector3 dir, float cos)` — Função geométrica estática que afere se o emissor está posicionado dentro do cone visual angular do bot. chamadores (il-index): `BotFriendlyTilt::TryAddRequest`, `BotGesture::TryAddRequest`, `BotPeaceHardAim::TryAddRequest`, `BotPeaceLook::TryAddRequest`
  - `BotReceiver` (`BotReceiver.cs:57`): `public BotReceiver(BotOwner owner)` — Construtor básico que inicializa o componente associado ao BotOwner.
  - `Init` (`BotReceiver.cs:62`): `public void Init()` — Conecta quatro manipuladores de evento no singleton persistente Singleton de BotEventHandler. chamadores (il-index): `EFT.BotOwner::method_10`
  - `method_0` (`BotReceiver.cs:71`): `public void method_0(BotEventHandler.GClass692 info)` — Processa frases verbais recebidas, valida proximidade e delega ordens de abrigo, parada ou acompanhamento. chamadores (il-index): `BotReceiver::Dispose` (ponteiro), `BotReceiver::Init` (ponteiro)
  - `method_1` (`BotReceiver.cs:162`): `public void method_1(BotEventHandler.GClass692 info, float distToCenter, float period)` — Calcula posições circunferenciais de cobertura para o bot ao redor do jogador utilizando BaseDirections. chamadores (il-index): `BotReceiver::method_0` ×4
  - `method_2` (`BotReceiver.cs:174`): `public bool method_2(BotEventHandler.GClass692 info)` — Avalia probabilidade de obediência do bot baseada na lealdade e estado ébrio do interlocutor. chamadores (il-index): `BotReceiver::method_0` ×6
  - `method_3` (`BotReceiver.cs:192`): `public void method_3(IPlayer player, bool status)` — Responde ao ato de outro combatente apontar a mira fixamente registrando requisição em PeaceHardAim. chamadores (il-index): `BotReceiver::Dispose` (ponteiro), `BotReceiver::Init` (ponteiro)
  - `method_4` (`BotReceiver.cs:200`): `public void method_4(IPlayer player)` — Responde a inclinações sucessivas de corpo invocando FriendlyTilt.TryAddRequest. chamadores (il-index): `BotReceiver::Dispose` (ponteiro), `BotReceiver::Init` (ponteiro)
  - `method_5` (`BotReceiver.cs:208`): `public bool method_5(IPlayer player)` — Filtro que valida se o jogador emissor é elegível, humano, amigável e pertencente a facção autorizada. chamadores (il-index): `BotReceiver::method_0`, `BotReceiver::method_3`, `BotReceiver::method_4`, `BotReceiver::method_6`
  - `method_6` (`BotReceiver.cs:249`): `public void method_6(GClass532 data)` — Interpreta gestos manuais recebidos e aciona requisições de avanço, contenção ou supressão. chamadores (il-index): `BotReceiver::Dispose` (ponteiro), `BotReceiver::Init` (ponteiro)
  - `method_7` (`BotReceiver.cs:290`): `public bool method_7(bool comandFromMyBoss, bool addVal)` — Averigua se o bot é o primeiro seguidor da formação do chefe de esquadrão. chamadores (il-index): **nenhum**
  - `method_8` (`BotReceiver.cs:303`): `public void method_8(IPlayer player)` — Direciona pedido de contenção ou avanço para RequestsController dependendo da existência de inimigo ativo. chamadores (il-index): `BotReceiver::method_6`
  - `Dispose` (`BotReceiver.cs:315`): `public void Dispose()` — Desconecta os quatro delegados globais de Singleton de BotEventHandler. chamadores (il-index): `EFT.BotOwner::Dispose`
- **Para o Cortex:** Canal de interação humano-bot (frases, gestos, inclinação); a limpeza dos eventos globais está correta, e o Cortex pode reaproveitar o filtro de distância e as recargas por jogador e frase.

## 4. Respostas às perguntas do briefing

### 4.1 Frequência
- **Minas:** `BotBewarePlantedMine.Update` roda a cada frame em todo nó que chama `GClass200<T>.method_0`. Os chamadores são 46, quase todos nós de movimento. O `method_0` chama o `method_1` (`GClass200-1.cs:20`), que chama o `Update` (`GClass200-1.cs:28`). Por frame, o `Update`:
  - sai se o temporizador não venceu (`BotBewarePlantedMine.cs:89`);
  - pega as minas do voxel atual (`BotBewarePlantedMine.cs:93`) e sai se não houver nenhuma (`BotBewarePlantedMine.cs:94-97`).

  O custo real e o sorteio repetido estão no §1, achado 3. O raio usado em outras checagens é `SDITS_TO_WORK_WITH = 625f` (25 m, `BotBewarePlantedMine.cs:35`).
- **Nós:** `BotFriendlyTilt.ManualUpdate` ← `GClass262`, `BotSecondWeaponData.ManualUpdate` ← `GClass271` e `BotTurnAwayLight.Update` ← `GClass288` rodam a cada frame só enquanto a decisão do nó dura.
- **Fim de plantio:** `BotMinesData.ManualUpdate` ← `GClass122.EndPlantMine`. Ele só fecha um plantio que passou de 20 s.
- **Sem chamador:** `BotNeutralsCheskData.ManualUpdate` (`BotNeutralsCheskData.cs:27`) não tem chamador no il-index. Confirmado.

### 4.2 Eventos de outros objetos
- **`BotCalledData`:** é o defeito do §1, achado 1.
  - O `-=` (`BotCalledData.cs:179-183`) só roda por `SetOff`, que vem do `FreeSavages` do chamador vivo (`GClass160.cs:90`) ou do `Dispose` do próprio ajudante.
  - A saída pela morte do chamador (`BotCalledData.cs:190-196`) nunca dispara.
  - Enquanto isso, o ajudante segura o `BotOwner` morto e o `PanicType` original não volta (`BotCallForHelp.cs:180-184`).
- **`BotFriendlyTilt`:** inscreve-se no `OnPlayerDeadOrUnspawn` de outro jogador (`BotFriendlyTilt.cs:67`) e se desinscreve em `method_3` (`BotFriendlyTilt.cs:176`). O `method_3` é chamado pelo `Dispose` e pelo `EndTilt`, e também quando o outro jogador morre, então a limpeza está correta.
- **`BotSuppressStationary`:** não existe `+=`. O il-index só acha o `method_2` como ponteiro dentro do `method_1`, isto é, no `-=` (`BotSuppressStationary.cs:77`). A consequência está no §1, achado 2.
- **`BotNeutralsCheskData`:** troca a inscrição ao mudar de neutro (`BotNeutralsCheskData.cs:57`, `BotNeutralsCheskData.cs:63`) e se desinscreve no `Dispose` (`BotNeutralsCheskData.cs:72-78`). A limpeza está correta, mas o `ManualUpdate` que alimentaria isso não tem chamador.
- **`BotReceiver`:** os 4 eventos globais (`BotReceiver.cs:64-67`) são inscritos em `Receiver.Init()`, chamado só por `BotOwner.method_10` (`BotOwner.cs:961`).
  - O `method_10` termina em `Active` (`BotOwner.cs:980`) ou `ActiveFail` (`BotOwner.cs:996`).
  - Logo, o `return` de bot pré-ativo no `Dispose` (`BotOwner.cs:725-728`) nunca pula um receptor inscrito.
  - O `Receiver?.Dispose()` está em `BotOwner.cs:803`. **Não há vazamento.**

  A pergunta do briefing sugeria essa hipótese e a 1ª entrega a afirmou como fato; ficou refutada.

### 4.3 Estáticos
- **`BotMinesData`:** `Class186.class186_0` (`BotMinesData.cs:17`) e `callback_0` (`BotMinesData.cs:19`) são o cache de lambda que o compilador gera, sem estado de bot.
- **`LookData.Create`** (`LookData.cs:19`): fábrica, sem campo estático.
- **`BotReceiver.CanReceiveFromPoint`** (`BotReceiver.cs:47`): função pura.

Nada cresce durante a raid.

### 4.4 `BotNavMeshCutterController`
- **O que é:** o `GClass636` (`NavMeshCutController`) junta, na inicialização, os elementos de recorte de NavMesh de cada `BotZone` e os deixa desligados (`GClass636.cs:32`). Ele assina `OnBotRemove` (`GClass636.cs:20`).
- **O que dispara o recorte:** quando um bot é removido dentro de um elemento, `TryCut` liga o recorte (`GClass636.cs:45`) e avisa os bots (`GClass636.cs:47`).
- **O que o bot faz:** o handler de cada bot (`BotNavMeshCutterController.cs:14`) recalcula o caminho se o recorte for da mesma zona e estiver a menos de 15 m (`BotNavMeshCutterController.cs:19`, `BotNavMeshCutterController.cs:21`). A inscrição é desfeita no `Dispose` (`BotNavMeshCutterController.cs:28`).
- **Relação com portas:** não há relação com o `NavMeshDoorLink`. São obstáculos de zona ativados pela remoção de bots, não portas.

### 4.5 `BotAttackManager.TryPointGetting` e `BotAssaultDangerArea`
- **`TryPointGetting`:**
  - Tem 5 sobrecargas que terminam em `BotsGroup.CoverPointMaster.GetCoverPointMain` (busca de cobertura do N06b).
  - Recebe callbacks de achou e de falhou.
  - Trava de 1 s, que não vale quando o bot está sem cobertura (`BotAttackManager.cs:44`, `BotAttackManager.cs:61`).
  - Chamadores na §2.
- **`BotAssaultDangerArea`:**
  - O `MiniAssaultBotsGroup` atribui a área ao bot.
  - `GetCloseCover`, chamado em `GClass39.cs:42` (camada `AssaultHaveEnemyLayer`), escolhe uma vez, com trava de 3 s, a cobertura mais próxima de um ponto 20 m antes da área, na direção do bot (`BotAssaultDangerArea.cs:36-42`, `BotAssaultDangerArea.cs:64-72`).
  - `ShallEndHoldPosition` libera o fim da espera a cada 3 s (`BotAssaultDangerArea.cs:54-62`).

### 4.6 `LookData` e `DecisionQueue`
- **`LookData`:** decide para onde o bot olha.
  - `SetLookPointByHearing` dá prioridade, nesta ordem: à porta em uso (`LookData.cs:49-55`), ao inimigo visto há pouco, ao último dano e ao lugar de som mais novo do grupo.
  - Reavalia com intervalo aleatório (`LookData.cs:63`).
  - `LookData.Create` devolve `GClass499` para zumbis (`LookData.cs:19`).
- **`DecisionQueue`:** é viva, mas só no Tagilla, e sem consumo. É o §1, achado 4.

## 5. Divergências com os docs do repositório

Nenhuma. (O `N03-ciclo-de-vida.md` só lista o `NeutralsCheskData` na tabela de criação e descarte, sem falar de frequência.)

## 6. Hipóteses abertas

- ⚠️ HIPÓTESE (intenção): `BotSuppressStationary.method_2` foi feito para registrar acertos no alvo e a inscrição (`BeingHitAction += method_2`) foi esquecida. O **efeito** não é hipótese: sem a inscrição, `LastHitTargetTime` fica em 0 e a camada `StationaryWithSuppress` sempre encerra a supressão com `"noHit"` após 3 s (ver §4.2).
- ⚠️ HIPÓTESE: a `DecisionQueue` era uma fila de uso geral; hoje só o Tagilla a usa, e falta o `Dequeue` no consumo (ver §4.6). Confirmar em jogo se o Tagilla fica preso em `attackMoving`.
