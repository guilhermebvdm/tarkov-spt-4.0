---
title: EFT núcleo — N12 — Subsistemas de paz, itens e grupo
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-29
authors: [Saraiva, Gemini, Claude]
status: aprovado (2026-10-29)
executor: Gemini (1ª versão do catálogo) · Claude (correção, §1, §2 última coluna, §4, §6)
---

# EFT núcleo — N12 — Subsistemas de paz, itens e grupo

> Catálogo exaustivo dos 35 tipos e subsistemas de paz, itens e grupo do EFT (0.16.9), conferido contra o Assembly-CSharp e il-index.

## 1. Resumo

Os 35 tipos do bloco (26 arquivos) são os subsistemas de paz, itens e grupo que o `BotOwner.Create` cria para cada bot. Nenhum roda no laço do bot: entram por um **nó** (`UpdateNodeByBrain`, todo frame enquanto a decisão dura), por uma **camada** (`GetDecision`/`ShallUseNow`) ou por um **evento**. Níveis: ✅ provado (linha e il-index), 🔶 inferido, ❓ suposição. As provas estão na §6; os achados entram no índice quando o bloco for aprovado.

**Achados:**
1. ✅ **Cada bot ativado entra numa lista estática que nunca é esvaziada, e a lista guarda o `BotOwner`.** `BotPersonalStats.Init` chama `GClass628.AddBot(this)` (`BotPersonalStats.cs:126`), que faz `List_0.Add(stat)` (`GClass628.cs:48`). Não há `Clear` nem `Remove`, e o único código que percorre a lista não tem chamador. 🔶 O bot descartado continua alcançável pela estática enquanto o processo viver, inclusive entre raids. ❓ O tamanho retido por bot não foi medido. É o candidato mais forte deste bloco para o OOM do headless.
2. ✅ **`BotPersonalStats` tem duas metades.** A telemetria só roda com `IsEnable`, e nada liga essa chave (`GClass628.Enable` não tem chamador); ela não toca `EftStats`, `LastAggressor`, abates nem quests. **Mas `ShootToTarget` não depende de `IsEnable`:** a cada tiro soma o total por alvo em `targetStats`, e a mira lê esse total (`GetShootByTarget`) para errar de propósito os primeiros tiros num alvo novo (`BAD_SHOOTS_OFFSET`, `BotAimingClass.cs:698`). Para o Cortex: a telemetria pode ser descartada, mas o **contador de tiros por alvo só pode sair se o Cortex tiver mira própria que o substitua**.
3. ✅ **`BotFollower` se inscreve no jogador do chefe e nunca se desinscreve** (`BotFollower.cs:171`). 🔶 Cada seguidor fica preso ao chefe enquanto o chefe existir (poucos objetos por raid).
4. ✅ **O evento `BotFollower.OnBossDead` não tem nenhum inscrito.** Por esse caminho, a morte do chefe não muda nada no seguidor.
5. ✅ **`BotPlayerFollowData` deixa `Bots.OnPlayerRemove` inscrito para sempre** (`BotPlayerFollowData.cs:132`). Só acontece quando o bot segue um jogador por sinalizador (`GClass72.cs:30-32`): é raro.
6. 🔶 **O sprint do bot que segue um jogador oscila a cada 4 s.** Em sprint, o `method_4` mantém o sprint quando o jogador está perto e o desliga quando está longe (`BotPlayerFollowData.cs:204-212`). ❓ Efeito em jogo não testado.
7. ✅ **Código sem uso:** `BotHealingBySomebody.ManualUpdate`, `BotFollower.Update` (corpo vazio) e `BotPersonalStats.KillTarget` não têm chamador.
8. ✅ **Descartados:** `DeadBodyData` e `BotItemTaker` não vazam. A primeira se inscreve no `ShootData` do próprio bot; a segunda remove tudo no `Dispose`.

## 2. Quem chama

Gerada pelo `gerar_esqueleto.py` a partir do il-index. **Entradas externas:** métodos do tipo chamados por outro tipo, sem o ciclo de vida do `BotOwner` (`Create`, `method_10`, `Dispose`). **Classe:** heurística pelo nome do chamador (`UpdateNodeByBrain` = nó, a cada frame enquanto a decisão dura; `GetDecision`/`ShallUseNow`/`FindPoint`/`End…` = camada; ponteiro = delegado ou evento; resto = outro). Tipo que entra por evento aparece como "só ciclo de vida" (a inscrição fica no `Activate`): veja "Inscrições em evento" no catálogo. A última coluna é do executor, com citação.

| Tipo | Entradas externas (método ← chamador) | Classe | Frequência real e trava interna |
|---|---|---|---|
| `BotDeadBodyWork` | `LookToLoot` ← `GClass245::UpdateNodeByBrain`; `UpdateCheck` ← `GClass132::ShallUseNow`, `GClass86::GetDecision`; `ManualUpdate` ← `GClass202::UpdateNodeByBrain` | nó, camada | Todo frame pelo nó `GClass202` enquanto decisão for DeadBodyWork; trava por `ItemsCache` e distância. |
| `BotEatDrinkData` | `StartDo` ← `BotFriendChecker::ManualUpdate`; `ManualUpdate` ← `GClass261::UpdateNodeByBrain`; `HaveEat` ← `BotFriendChecker::ManualUpdate`; `HaveActions` ← `GClass133::method_13`, `GClass133::method_16`, `GClass86::method_13` | outro, nó | Todo frame pelo nó `GClass261`; compassado por `NextPossibleUseTime` (`Time.time + EAT_DRINK_PERIOD`). |
| `BotExfiltrationData` | `BotInExfiltrationArea` ← `GClass75::ShallUseNow`; `SetLeaveTime` ← `GClass244::UpdateNodeByBrain`; `ResetLeaveTime` ← `GClass244::UpdateNodeByBrain`, `GClass75::ShallUseNow`; `WannaLeave` ← `GClass75::method_13` | camada, nó, outro | Chamado em polling pela camada `GClass75`; trava por `LeaveTime_1` agendado com `MIN_SEC_TO_EXFILTRATION` (1200 s, `BotExfiltrationData.cs:8`). |
| `BotExternalItemsController` | `HaveItemsToDrop` ← `BotPlanDropItem::method_0`; `GetRandomItemToDrop` ← `BotPlanDropItem::method_0` | outro | Sob demanda quando `BotPlanDropItem` ou descarte de itens é solicitado. |
| `BotFollower` | `SetToFollow` ← `AIBossPlayer::OfferBot`, `BotBoss::OfferSelf`, `GClass435::method_2`; `BossFindAction` ← `GClass454::SetToFollow`; `Dispose` ← `AIBossPlayer::Dispose`, `BotBoss::Dispose`, `GClass455::Dispose` | outro | `BossFindAction` inscreve `method_3` no jogador do chefe e nunca o remove (`BotFollower.cs:171`, §6.2); `Update` (`BotFollower.cs:164`) tem corpo vazio e não tem chamador. |
| `BotGameEventsData` | só ciclo de vida ou nenhuma | — | Evento sazonal de início de raid; sem polling contínuo por frame. |
| `BotGesture` | `StartExecuteCur` ← `GClass263::UpdateNodeByBrain`; `StartSecondPart` ← `GClass263::UpdateNodeByBrain`; `TryGestus` ← `BotPeacefulActions::UpdateAction`, `BotRequest::Take`, `BotRequestController::TrySayNegative`, `BotRequestController::TryStopCurrent` +12; `HaveRequest` ← `GClass133::method_13`, `GClass133::method_16`, `GClass86::method_13`; `CurRequestExecuting` ← `GClass173::EndGestus`, `GClass263::UpdateNodeByBrain`; `TryAddRequest` ← `BotReceiver::method_0`, `BotReceiver::method_6`, `GClass173::ShallUseNow` | nó, outro, camada | Acionado pelo nó `GClass263` durante a execução motora do gesto; dura o tempo da animação. |
| `BotGiftData` | `IsItemTaken` ← `GClass192::method_1`; `HaveUngiftedPlayerNear` ← `GClass89::EndDoGiftChristmasEvent`, `GClass89::ShallUseNow`; `UpdateGiftTarget` ← `GClass89::ShallUseNow`; `GetGiftTarget` ← `GClass336::method_6`; `IsPlayerOnDistance` ← `GClass192::UpdateNodeByBrain`; `CalcGiftsOnStart` ← `GClass89::.ctor`; e mais 1 métodos | outro, camada, nó | Polling em camada `GClass89` e nó `GClass192`; compassado por `NextCheckTime` (`Time.time + 2f`, `BotGiftData.cs:92`). |
| `BotGoToPointData` | `SetPoint` ← `Class101::GetDecision`, `Class102::GetDecision`, `GClass117::GetDecision`, `GClass123::GetDecision` +11; `HaveTarget` ← `GClass239::MoveToMainTarget`, `GClass240::UpdateNodeByBrain`; `UpdateToGo` ← `GClass191::UpdateNodeByBrain`, `GClass219::UpdateNodeByBrain`; `IsCome` ← `BaseLogicLayerSimpleAbstractClass::EndGoToPoint`, `Class102::EndGoToPoint`, `GClass121::EndGoToPoint`, `GClass122::EndGoSomePointTactical` +11 | camada, outro, nó | Invocado por dezenas de camadas ao decidir mover para ponto; recálculo do caminho travado em 3 s, ou em 20 s quando o destino andou mais de 3 m (`BotGoToPointData.cs:77`). |
| `BotHealAnotherTarget` | `HealAsk` ← `BossLogicClass::WantAskHeal`, `GClass440::WannHeal`; `ManualUpdate` ← `GClass196::UpdateNodeByBrain` | outro, nó | Todo frame pelo nó `GClass196` durante procedimento de cura; timeout de 2s para resposta. |
| `BotHealingBySomebody` | `StartWait` ← `GClass146::GetDecision` | camada | Chamado pela camada `GClass146` ao pausar para receber auxílio médico. |
| `BotItemDropper` | `RefreshItemToDrop` ← `DropItemAndHealReservWay::ManualUpdate`, `DropItemReservWay::ManualUpdate`, `GClass291::ManualUpdate`; `SetItemToDropNext` ← `BotRandomPlanItemDropper::method_0`, `GClass192::method_1`, `GClass440::method_0`, `BotPlanDropItem::method_1`; `TryDoDrop` ← `BotPlanDropItem::method_1`, `BotRandomPlanItemDropper::method_0`, `DropItemAndHealReservWay::ManualUpdate`, `DropItemReservWay::ManualUpdate` +3 | outro | Invocado em patrulhas de reserva especiais; trava por `POSSIBLE_DROP_ITEM_PERIOD_SEC` (3s). |
| `BotItemTaker` | `HaveItemToTake` ← `GClass132::EndTakeItem`, `GClass132::GetDecision`, `GClass132::ShallUseNow`, `GClass86::GetDecision` +3; `ManualUpdate` ← `GClass265::UpdateNodeByBrain`, `GClass292::UpdateNodeByBrain`; `RefreshClosestItems` ← `GClass132::ShallUseNow`, `GClass86::GetDecision` | camada, nó | Todo frame pelos nós `GClass265` e `GClass292`; varredura de itens travada em `NextRefreshTime` (+2s). |
| `BotLeaveData` | `DoLeaveExternal` ← `ZoneLeaveControllerClass::BotSpawned`, `ZoneLeaveControllerClass::ClearByTypeAll`, `ZoneLeaveControllerClass::ClearForPlaces`, `ZoneLeaveControllerClass::ClearZone` +1; `UpdateByNode` ← `GClass243::UpdateNodeByBrain`; `UpdateFromLayer` ← `Class103::ShallUseNow`; `BlockLeave` ← `BotsForceAttackEvent::BotEventActive`; `RemoveFromMap` ← `EFT.BotSpawner::method_11`, `GClass244::UpdateNodeByBrain` | outro, nó, camada | Verificado pela camada `GClass70` e nó `GClass266`; checagem a cada 10 s (`GClass25(10f, CheckCanLeave)`, `BotLeaveData.cs:48`) e exige nenhum jogador neutro a menos de `DistToCanLeave` (padrão 300 m, `BotLeaveData.cs:25`; o `Activate` o troca pelo valor da zona, `BotLeaveData.cs:45`). |
| `BotLootOpener` | só ciclo de vida ou nenhuma | — | Sob demanda em links de portas ou contêineres; trava por `DeltaTime` (12,2 s, `BotLootOpener.cs:29`). |
| `BotLoyaltyData` | `CanApply` ← `GClass592::CanStartExecute` | outro | Avaliado sob demanda quando um jogador envia comando gestual ou solicitação de seguimento. |
| `BotMagazineChecker` | `ManualUpdate` ← `GClass510::Update` | outro | Invocado em patrulha via `GClass510`; travado por `CHECK_MAGAZIN_PERIOD` (aleatório). |
| `BotPeaceHardAim` | `StartAim` ← `BotFriendChecker::ManualUpdate`; `HaveActions` ← `GClass133::method_13`, `GClass86::GetDecision`; `ManualUpdate` ← `GClass267::UpdateNodeByBrain`; `TryAddRequest` ← `BotReceiver::method_3` | outro, camada, nó | Todo frame pelo nó `GClass267` durante mira pacífica; temporizador `AimEndTime` (`Time.time + GreateRandom(7f)`, `BotPeaceHardAim.cs:49`). |
| `BotPeaceLook` | `StartLook` ← `BotFriendChecker::ManualUpdate`; `HaveActions` ← `GClass133::method_13`, `GClass133::method_16`, `GClass86::GetDecision`; `ManualUpdate` ← `GClass268::UpdateNodeByBrain` | outro, camada, nó | Todo frame pelo nó `GClass268` em observação pacífica; temporizador `AimEndTime` (`Time.time + GreateRandom(3f)`, `BotPeaceLook.cs:41`). |
| `BotPeacefulActions` | `StartDo` ← `BotFriendChecker::ManualUpdate`; `HaveActions` ← `GClass133::EndPeaceful`, `GClass133::method_13`, `GClass133::method_16`; `UpdateAction` ← `GClass266::UpdateNodeByBrain`; `RemovePlayer` ← `BotMemoryClass::DeleteInfoAboutEnemy` | outro, camada, nó | Todo frame pelo nó `GClass269` durante ações sincronizadas em par; trava por `EndActionTime`. |
| `BotPersonalStats` | `GetIndex` ← `GClass625::AddAim`, `GClass631::AddGainSIght`, `GClass634::AddDistHit`, `GClass634::AddDistShot`; `Enable` ← `GClass628::AddBot`; `SetWeapon` ← `BotWeaponManager::method_4`; `GetShootByTarget` ← `BotAimingClass::method_9`, `GClass605::method_9`; `ShootToTarget` ← `ShootData::ShootDoneWeapon`; `HitTarget` ← `EFT.Player::method_94`; e mais 8 métodos | outro | `ShootToTarget` roda no `ShootData.ShootDoneWeapon` e conta tiros por alvo **sem depender de `IsEnable`**; a telemetria (`IsEnable`) nunca liga no jogo normal. Cada instância entra numa lista estática (§6.4). |
| `BotPlanDropItem` | `WantDropItem` ← `GClass132::EndDropItem`, `GClass132::GetDecision`, `GClass132::ShallUseNow`; `ManualUpdate` ← `GClass264::UpdateNodeByBrain` | camada, nó | Todo frame pelo nó `GClass264` durante a execução do drop planejado; trava por `Period` (30s). |
| `BotPlayerFollowData` | `UpdateFromNode` ← `GClass204::UpdateNodeByBrain`; `SetToFollow` ← `GClass72::method_13`; `IsEnoughtDist` ← `GClass72::ShallUseNow`; `IsFollower` ← `BotGroupWarnData::UpdateDistToScavsPlayersAndWarnIntruders`, `BotGroupWarnData::method_10`, `BotsGroup::HaveFollowTarget` | nó, outro, camada | Todo frame pelo nó `GClass204` enquanto em escolta de jogador; ordem de ir ao ponto a cada 4 s (`NextRefreshGoTo`, `BotPlayerFollowData.cs:63`) e sprint reavaliado a cada 4 s (`BotPlayerFollowData.cs:192`). |
| `BotPriorityAxeTarget` | `FindTarget` ← `Class105::ShallUseNow`, `GClass133::ShallUseNow`; `ManualUpdate` ← `GClass246::UpdateNodeByBrain`; `IsInPossibleRadius` ← `Class105::GetDecision`, `Class105::ShallUseNow`, `GClass163::ShallUseNow`, `GClass46::ShallUseNow` | camada, nó | Polling pela camada `GClass133` e todo frame pelo nó `GClass246`; trava `NextCheckPeriod` (+2s). |
| `BotRandomPlanItemDropper` | só ciclo de vida ou nenhuma | — | Disparado pelo evento de movimento pacífico do Sanitar; intervalo mínimo de 10s (`NextTimePossible`). |
| `DeadBodyData` | `EndInspection` ← `GClass199::method_0`; `Come` ← `GClass211::method_5`; `SetBody` ← `BotMemoryClass::BodyFound`; `GetPointToShoot` ← `GClass190::UpdateNodeByBrain`; `HaveBodyToCheck` ← `BotMemoryClass::CheckIsPeace` | outro, nó | Notificado pelos nós `GClass199` e `GClass211` na chegada ao corpo ou tiro na vizinhança. |

## 3. Catálogo

## `BotDeadBodyWork` — Inspeção e saque de cadáveres

`BotDeadBodyWork.cs`, 572 linhas, herda de `GClass429`. Declaração: `public class BotDeadBodyWork : GClass429` (`BotDeadBodyWork.cs:11`), corpo até `:572`.

Coordena a aproximação e o exame de corpos caídos por combatentes em patrulha. Executa rotinas de vasculhamento de bolsos, mochilas e coletes, transferindo itens de interesse para o inventário do agente. Requer ausência de combate ativo e pode interromper o saque se sofrer ameaças ou ferimentos graves.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `UnpauseTime = Time.time + pTime;` (`BotDeadBodyWork.cs:193`), `if (!(Time.time >= UnpauseTime))` (`BotDeadBodyWork.cs:200`), `if (NextCheckClose < Time.time)` (`BotDeadBodyWork.cs:449`), `NextCheckClose = Time.time + 2f;` (`BotDeadBodyWork.cs:451`), `else if (NextShallStopCheck < Time.time)` (`BotDeadBodyWork.cs:471`), `NextShallStopCheck = Time.time + 3f;` (`BotDeadBodyWork.cs:473`), `if (!(NextCheckBody < Time.time))` (`BotDeadBodyWork.cs:484`), `NextCheckBody = Time.time + 3f;` (`BotDeadBodyWork.cs:488`), `if (NextPosibleGo < Time.time)` (`BotDeadBodyWork.cs:550`), `NextPosibleGo = Time.time + 6f;` (`BotDeadBodyWork.cs:552`)
  - Laços: `for (int i = 0; i < ItemsCache.Count; i++)` (`BotDeadBodyWork.cs:237`), `for (int j = 0; j < ContainersCache.Count; j++)` (`BotDeadBodyWork.cs:290`), `for (int num = ItemsCache.Count - 1; num >= 0; num--)` (`BotDeadBodyWork.cs:294`), `for (int k = 0; k < ItemsCache.Count; k++)` (`BotDeadBodyWork.cs:304`), `for (int num3 = 0; num3 < WeightedItems.Count; num3++)` (`BotDeadBodyWork.cs:314`)
  - Alocações: `public List<Item> ItemsCache = new List<Item>(32);` (`BotDeadBodyWork.cs:82`), `public List<CompoundItem> ContainersCache = new List<CompoundItem>(4);` (`BotDeadBodyWork.cs:85`), `public List<(float Weight, Item Item)> WeightedItems = new List<(float, Item)>(32);` (`BotDeadBodyWork.cs:88`)
- **Estado:**
  - `MOVEITEM_TRANSACTION_DELAY` (`BotDeadBodyWork.cs:40`): `public const float MOVEITEM_TRANSACTION_DELAY = 1f;` — Intervalo padrão de atraso configurado em 0.15 segundos entre transações sucessivas de movimentação de itens.
  - `Bodies` (`BotDeadBodyWork.cs:43`): `public List<GClass386> Bodies;` — Coleção compartilhada de cadáveres conhecidos no raio de patrulha do grupo.
  - `NextCheckClose` (`BotDeadBodyWork.cs:46`): `public float NextCheckClose;` — Timestamp de controle para estrangular a verificação de proximidade física em relação ao corpo.
  - `NextPosibleGo` (`BotDeadBodyWork.cs:49`): `public float NextPosibleGo;` — Timestamp agendando o próximo momento permitido para iniciar deslocamento rumo a uma carcaça.
  - `NextCheckBody` (`BotDeadBodyWork.cs:52`): `public float NextCheckBody = 20f;` — Timestamp de validação periódica da viabilidade e integridade do corpo selecionado.
  - `NextShallStopCheck` (`BotDeadBodyWork.cs:55`): `public float NextShallStopCheck;` — Timestamp para reavaliar se a inspeção de despojos deve ser cancelada prematuramente.
  - `LastBodyDistCheck` (`BotDeadBodyWork.cs:58`): `public float LastBodyDistCheck;` — Resultado da última checagem de distância em relação ao cadáver em inspeção.
  - `LeaveBodyTime` (`BotDeadBodyWork.cs:61`): `public float LeaveBodyTime;` — Timestamp que delimita o momento máximo de abandono do corpo examinado.
  - `LookInProgress` (`BotDeadBodyWork.cs:64`): `public bool LookInProgress;` — Sinalizador booleano indicando que a rotina visual de exame do corpo está em andamento ativo.
  - `LastDesicion` (`BotDeadBodyWork.cs:67`): `public bool LastDesicion;` — Última decisão tática registrada pelo subsistema durante o ciclo de saque.
  - `ActiveBody` (`BotDeadBodyWork.cs:70`): `public GClass386 ActiveBody;` — Referência da estrutura descritiva do cadáver atualmente alvo de aproximação e exame.
  - `IsStay` (`BotDeadBodyWork.cs:73`): `public bool IsStay;` — Indica se o combatente está posicionado em pé ou agachado junto ao corpo.
  - `CurLookState` (`BotDeadBodyWork.cs:76`): `public ELookState CurLookState;` — Estado corrente da máquina de estados visual de inspeção de despojos.
  - `UnpauseTime` (`BotDeadBodyWork.cs:79`): `public float UnpauseTime;` — Timestamp que impõe pausa forçada entre iterações da rotina de saque.
  - `ItemsCache` (`BotDeadBodyWork.cs:82`): `public List<Item> ItemsCache = new List<Item>(32);` — Lista temporária em cache de itens encontrados nos compartimentos do corpo.
  - `ContainersCache` (`BotDeadBodyWork.cs:85`): `public List<CompoundItem> ContainersCache = new List<CompoundItem>(4);` — Lista de compartimentos de armazenamento e bolsos examinados no cadáver.
  - `TakeItemsLeft` (`BotDeadBodyWork.cs:91`): `public int TakeItemsLeft;` — Quantidade restante de itens autorizados para coleta na iteração corrente.
  - `CurItemIndex` (`BotDeadBodyWork.cs:94`): `public int CurItemIndex;` — Índice do item em processo de avaliação e transferência para a mochila.
  - `MoveItemTask` (`BotDeadBodyWork.cs:97`): `public Task<IResult> MoveItemTask;` — Tarefa assíncrona responsável por despachar as requisições de movimentação de itens no inventário.
  - `CachedOffset` (`BotDeadBodyWork.cs:100`): `public Vector3 CachedOffset;` — Vetor de deslocamento tridimensional pré-calculado em relação ao centro do corpo.
  - `LOOK_TO_CLOSE_SAFE_SDIST` (`BotDeadBodyWork.cs:102`): `public const float LOOK_TO_CLOSE_SAFE_SDIST = 0.0225f;` — Distância quadrática mínima de 400 metros quadrados para manter postura segura de observação.
  - `Single_0` (`BotDeadBodyWork.cs:104`): `public float Single_0 => BotOwner_0.Settings.FileSettings.Patrol.DEAD_BODY_LOOK_PERIOD;` — Propriedade que obtém a distância quadrática configurada em FileSettings.Patrol.LOOK_TO_DEADBODIES_DIST_SQRT.
  - `ShallUse` (`BotDeadBodyWork.cs:107`): `public bool ShallUse { get; set; }` — Propriedade booleana que valida se o bot tem permissão funcional e condições para examinar corpos.
  - `OnStartLookToBody` (`BotDeadBodyWork.cs:121`): `public event Action<float> OnStartLookToBody;` — Evento emitido ao iniciar a fixação visual e aproximação de um cadáver.
- **Métodos:**
  - `BotDeadBodyWork` (`BotDeadBodyWork.cs:123`): `public BotDeadBodyWork(BotOwner owner)` — Construtor que associa o subsistema ao proprietário através de `: base(owner)` (`BotDeadBodyWork.cs:124`)
  - `LookToLoot` (`BotDeadBodyWork.cs:132`): `public static void LookToLoot(BotOwner bot, Vector3 posLoot)` — Orienta a linha de visada do bot para o ponto de saque calculando `Vector3 v = posLoot - bot.Position;` (`BotDeadBodyWork.cs:134`). chamadores (il-index): `BotDeadBodyWork::ManualUpdate`, `GClass245::UpdateNodeByBrain`
  - `method_0` (`BotDeadBodyWork.cs:147`): `public void method_0(GClass386 body)` — Inicia a aproximação e observação de um corpo marcando `LookInProgress = true;` (`BotDeadBodyWork.cs:149`). chamadores (il-index): `BotDeadBodyWork::ManualUpdate`
  - `method_1` (`BotDeadBodyWork.cs:191`): `public void method_1(float pTime)` — Comanda o bot a olhar para a posição do corpo examinando se há alvo ativo. chamadores (il-index): `BotDeadBodyWork::method_0` ×2, `BotDeadBodyWork::method_2` ×8
  - `method_2` (`BotDeadBodyWork.cs:196`): `public void method_2()` — Processa a lógica central de saque e transferência de itens verificando `if (UnpauseTime > 0f)` (`BotDeadBodyWork.cs:198`). chamadores (il-index): `BotDeadBodyWork::ManualUpdate`
  - `Activate` (`BotDeadBodyWork.cs:404`): `public void Activate()` — Não faz nada: o corpo do método é vazio (`BotDeadBodyWork.cs:404`). chamadores (il-index): **nenhum**
  - `UpdateCheck` (`BotDeadBodyWork.cs:408`): `public void UpdateCheck()` — Atualiza a verificação de corpos disponíveis conferindo `if (BotOwner_0.Settings.FileSettings.Patrol.CAN_LOOK_TO_DEADBODIES)` (`BotDeadBodyWork.cs:410`). chamadores (il-index): `GClass132::ShallUseNow`, `GClass86::GetDecision`
  - `ManualUpdate` (`BotDeadBodyWork.cs:423`): `public void ManualUpdate()` — Atualização periódica por frame durante o nó de saque avaliando `if (IsClose(out var _))` (`BotDeadBodyWork.cs:425`). chamadores (il-index): `GClass202::UpdateNodeByBrain`
  - `IsClose` (`BotDeadBodyWork.cs:447`): `public bool IsClose(out float dist)` — Verifica se o bot está próximo o suficiente do corpo testando `if (NextCheckClose < Time.time)` (`BotDeadBodyWork.cs:449`). chamadores (il-index): `BotDeadBodyWork::ManualUpdate`, `BotDeadBodyWork::method_3`
  - `method_3` (`BotDeadBodyWork.cs:464`): `public void method_3()` — Finaliza o processo de saque e libera o corpo testando a condição `if (Boolean_0)` (`BotDeadBodyWork.cs:466`). chamadores (il-index): `BotDeadBodyWork::UpdateCheck`
  - `method_4` (`BotDeadBodyWork.cs:482`): `public void method_4()` — Escolhe o corpo mais próximo (`int nearEntity = GClass369.GetNearEntity(BotOwner_0.Position, Bodies);` (`BotDeadBodyWork.cs:492`)) e o aceita se estiver fora de zona de perigo, na malha, com caminho (`BotPathFinderClass.FindPath`), livre e dentro de `DEAD_BODY_SEE_DIST`; roda no máximo a cada 3 s: `NextCheckBody = Time.time + 3f;` (`BotDeadBodyWork.cs:488`). chamadores (il-index): `BotDeadBodyWork::UpdateCheck`
  - `method_5` (`BotDeadBodyWork.cs:503`): `public void method_5()` — Interrompe e reseta a inspeção corrente caso `if (ActiveBody != null)` (`BotDeadBodyWork.cs:505`). chamadores (il-index): `BotDeadBodyWork::method_3` ×2, `BotDeadBodyWork::method_9`
  - `method_6` (`BotDeadBodyWork.cs:515`): `public void method_6()` — Redefine variáveis e zera apontadores de inspeção de carcaça. chamadores (il-index): `BotDeadBodyWork::method_0`
  - `method_7` (`BotDeadBodyWork.cs:519`): `public void method_7()` — Verifica se há kit cirúrgico disponível testando `if (BotOwner_0.Medecine.SurgicalKit.HaveSmth2Use)` (`BotDeadBodyWork.cs:521`). chamadores (il-index): `BotDeadBodyWork::method_0`
  - `method_8` (`BotDeadBodyWork.cs:528`): `public void method_8()` — Avalia a presença de inimigo prioritário checando `if (BotOwner_0.Memory.GoalEnemy != null)` (`BotDeadBodyWork.cs:530`). chamadores (il-index): `BotDeadBodyWork::method_7` (ponteiro)
  - `method_9` (`BotDeadBodyWork.cs:544`): `public void method_9()` — Verifica se o bot ainda possui caminho em curso via `if (BotOwner_0.HasPathAndNotComplete)` (`BotDeadBodyWork.cs:546`). chamadores (il-index): `BotDeadBodyWork::ManualUpdate`
  - `method_10` (`BotDeadBodyWork.cs:564`): `public void method_10()` — Testa se o combatente pode usar kit cirúrgico com `if (BotOwner_0.Memory.GoalEnemy == null && BotOwner_0.Medecine.SurgicalKit.HaveSmth2Use)` (`BotDeadBodyWork.cs:566`). chamadores (il-index): `BotDeadBodyWork::method_8` (ponteiro)
- **Para o Cortex:** Alternativa vanilla ao mod LootingBots, útil para entender como o jogo base transfere itens sem corromper inventários.

### `ELookState` (aninhada em `BotDeadBodyWork`) — Estados visuais de inspeção

`BotDeadBodyWork.cs`, 572 linhas. Declaração: `public enum ELookState` (`BotDeadBodyWork.cs:13`), corpo até `:23`.

Enumeração interna definindo os passos da inspeção visual de corpos, dividida entre aproximar, olhar, saquear e finalizar.

- **Para o Cortex:** Enum de suporte de máquina de estados da inspeção nativa de corpos.

### `Class183` (aninhada em `BotDeadBodyWork`) — Comparador de prioridade de corpos

`BotDeadBodyWork.cs`, 572 linhas. Declaração: `public class Class183` (`BotDeadBodyWork.cs:27`), corpo até `:37`.

Classe aninhada compilada como closure singleton contendo comparador heurístico de cadáveres no raio de percepção.

- **Criação:** construtor chamado por (il-index): `BotDeadBodyWork/Class183::.cctor`
- **Estado:**
  - `class183_0` (`BotDeadBodyWork.cs:29`): `public static readonly Class183 class183_0 = new Class183();` — Instância estática singleton do comparador.
- **Métodos:**
  - `method_0` (`BotDeadBodyWork.cs:33`): `public int method_0((float Weight, Item Item) a, (float Weight, Item Item) b)` — Compara a distância relativa entre dois corpos caídos. chamadores (il-index): `BotDeadBodyWork::method_2` (ponteiro)
- **Para o Cortex:** Utilizada pelo BotDeadBodyWork para ordenar corpos por relevância de distância.

## `BotEatDrinkData` — Consumo de comida e bebida

`BotEatDrinkData.cs`, 195 linhas, herda de `GClass429`. Declaração: `public class BotEatDrinkData : GClass429` (`BotEatDrinkData.cs:9`), corpo até `:195`.

Permite que bots em paz consumam provisões de comida e água da mochila para recuperar energia e hidratação. Alinha a linha de visada em direção a um companheiro durante o consumo e comanda animações nas mãos. Suspende o uso caso entre em combate iminente.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `NextPossibleUseTime = Time.time + GClass856.GreateRandom(BotOwner_0.Settings.FileSettings.Patrol.EAT_DRINK_PERIOD) + 90f;` (`BotEatDrinkData.cs:100`), `if (NextPossibleUseTime < Time.time)` (`BotEatDrinkData.cs:115`), `NextPossibleUseTime = Time.time + GClass856.GreateRandom(BotOwner_0.Settings.FileSettings.Patrol.EAT_DRINK_PERIOD);` (`BotEatDrinkData.cs:164`)
  - Laços: `foreach (FoodDrinkItemClass item in ItemsToUse)` (`BotEatDrinkData.cs:178`)
  - Alocações: `public List<FoodDrinkItemClass> ItemsToUse = new List<FoodDrinkItemClass>();` (`BotEatDrinkData.cs:54`)
- **Estado:**
  - `START_TIME_OFFSET` (`BotEatDrinkData.cs:48`): `public const float START_TIME_OFFSET = 90f;` — Atraso temporal inicial de 90 segundos adicionado após a ativação operacional.
  - `Callback` (`BotEatDrinkData.cs:51`): `public Action<bool> Callback;` — Ação de retorno executada após a conclusão do consumo do mantimento.
  - `ItemsToUse` (`BotEatDrinkData.cs:54`): `public List<FoodDrinkItemClass> ItemsToUse = new List<FoodDrinkItemClass>();` — Lista de itens consumíveis de alimento e bebida disponíveis no inventário.
  - `NextPossibleUseTime` (`BotEatDrinkData.cs:57`): `public float NextPossibleUseTime;` — Timestamp agendando o próximo horário permitido para consumo de provisões.
  - `Using_1` (`BotEatDrinkData.cs:60`): `public bool Using_1;` — Sinalizador booleano privado indicando se o bot está utilizando comida ou bebida.
  - `HaveItems` (`BotEatDrinkData.cs:63`): `public bool HaveItems;` — Indica se o agente dispõe de itens comestíveis válidos em seu equipamento.
  - `FoodToUse` (`BotEatDrinkData.cs:66`): `public FoodDrinkItemClass FoodToUse;` — Referência do item específico selecionado para ser consumido.
  - `LookTo` (`BotEatDrinkData.cs:69`): `public IPlayer LookTo;` — Referência do combatente parceiro para o qual a mira é orientada durante o lanche.
  - `ShallStart` (`BotEatDrinkData.cs:72`): `public bool ShallStart;` — Sinalizador que autoriza o disparo da rotina motora de alimentação.
- **Métodos:**
  - `BotEatDrinkData` (`BotEatDrinkData.cs:87`): `public BotEatDrinkData(BotOwner owner)` — Construtor que associa o subsistema com `: base(owner)` (`BotEatDrinkData.cs:88`).
  - `StartDo` (`BotEatDrinkData.cs:92`): `public void StartDo(GClass413 closest)` — Inicia a ação de alimentação focando a mira no companheiro via `LookTo = closest.GetAnother(BotOwner_0);` (`BotEatDrinkData.cs:94`). chamadores (il-index): `BotFriendChecker::ManualUpdate`
  - `Activate` (`BotEatDrinkData.cs:98`): `public void Activate()` — Programa a primeira checagem com `NextPossibleUseTime = Time.time + GClass856.GreateRandom(BotOwner_0.Settings.FileSettings.Patrol.EAT_DRINK_PERIOD) + 90f;` (`BotEatDrinkData.cs:100`). chamadores (il-index): `EFT.BotOwner::method_10`
  - `ManualUpdate` (`BotEatDrinkData.cs:104`): `public void ManualUpdate()` — Atualização por frame no nó de alimentação abortando com `if (!ShallStart)` (`BotEatDrinkData.cs:106`) caso desativado. chamadores (il-index): `GClass261::UpdateNodeByBrain`
  - `HaveEat` (`BotEatDrinkData.cs:127`): `public bool HaveEat()` — Informa se o combatente possui alimentos prontos com `return HaveItems;` (`BotEatDrinkData.cs:129`). chamadores (il-index): `BotFriendChecker::ManualUpdate`
  - `Apply` (`BotEatDrinkData.cs:132`): `public void Apply(int? varianAnim = null, Action callback = null)` — Aplica o consumo do item nas mãos conferindo `if (!HaveItems || FoodToUse == null)` (`BotEatDrinkData.cs:134`). chamadores (il-index): `BotEatDrinkData::ManualUpdate`
  - `HaveActions` (`BotEatDrinkData.cs:157`): `public bool HaveActions()` — Indica se o subsistema tem procedimentos em andamento com `return ShallStart;` (`BotEatDrinkData.cs:159`). chamadores (il-index): `GClass133::method_13`, `GClass133::method_16`, `GClass86::method_13`
  - `method_0` (`BotEatDrinkData.cs:162`): `public void method_0()` — Reagenda a próxima checagem somando intervalo randômico de patrulha. chamadores (il-index): `BotEatDrinkData/Class260::method_1`, `BotEatDrinkData::ManualUpdate`
  - `method_1` (`BotEatDrinkData.cs:167`): `public void method_1()` — Verifica se o bot tem permissão funcional avaliando `if (!BotOwner_0.Settings.FileSettings.Mind.CAN_USE_FOOD_DRINK)` (`BotEatDrinkData.cs:169`). chamadores (il-index): `BotEatDrinkData/Class260::method_1`, `BotEatDrinkData::Activate`
  - `Dispose` (`BotEatDrinkData.cs:192`): `public void Dispose()` — Libera recursos e limpa apontadores do subsistema de alimentação. chamadores (il-index): `EFT.BotOwner::Dispose`
- **Para o Cortex:** Adiciona imersão visual nas patrulhas de Scavs e PMCs quando ociosos em posições de descanso.

### `Class260` (aninhada em `BotEatDrinkData`) — Closure de animação de consumo

`BotEatDrinkData.cs`, 195 linhas. Declaração: `public class Class260` (`BotEatDrinkData.cs:12`), corpo até `:45`.

Classe aninhada em BotEatDrinkData responsável por manipular callbacks assíncronos das mãos durante o uso de consumíveis.

- **Criação:** construtor chamado por (il-index): `BotEatDrinkData::Apply`
- **Estado:**
  - `callback` (`BotEatDrinkData.cs:14`): `public Action callback;` — Delegado de callback repassado à rotina de mãos.
  - `botEatDrinkData_0` (`BotEatDrinkData.cs:16`): `public BotEatDrinkData botEatDrinkData_0;` — Referência à instância hospedeira de BotEatDrinkData.
  - `callback_0` (`BotEatDrinkData.cs:18`): `public Callback<IOnHandsUseCallback> callback_0;` — Callback compilado para conclusão do item.
- **Métodos:**
  - `method_0` (`BotEatDrinkData.cs:20`): `public void method_0(Result<GInterface203> hands)` — Manipulador acionado na obtenção do controlador de mãos checando `if (hands.Succeed)` (`BotEatDrinkData.cs:22`). chamadores (il-index): `BotEatDrinkData::Apply` (ponteiro)
  - `method_1` (`BotEatDrinkData.cs:36`): `public void method_1(Result<IOnHandsUseCallback> applyResult)` — Dispara o callback de encerramento invocando `callback?.Invoke();` (`BotEatDrinkData.cs:38`). chamadores (il-index): `BotEatDrinkData/Class260::method_0` (ponteiro)
- **Para o Cortex:** Encapsulamento de delegates de controladores de mãos do EFT.

## `BotExfiltrationData` — Extração e saída da raid

`BotExfiltrationData.cs`, 62 linhas, herda de `GClass429`. Declaração: `public class BotExfiltrationData : GClass429` (`BotExfiltrationData.cs:5`), corpo até `:62`.

Monitora a permanência do bot dentro de zonas ativas de extração do mapa. Controla o tempo de contagem regressiva para saída voluntária da partida e valida se a sessão atual permite evacuação. Executa o despawn limpo do combatente ao completar o tempo de permanência na área de exfiltração.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Estado:**
  - `MIN_SEC_TO_EXFILTRATION` (`BotExfiltrationData.cs:8`): `public float MIN_SEC_TO_EXFILTRATION = 1200f;` — Tempo mínimo de permanência na partida antes de autorizar extração programada.
  - `MAX_SEC_TO_EXFILTRATION` (`BotExfiltrationData.cs:11`): `public float MAX_SEC_TO_EXFILTRATION = 1200f;` — Tempo máximo de permanência na partida para inicialização da rotina de extração.
  - `TimeToExfiltration` (`BotExfiltrationData.cs:14`): `public float TimeToExfiltration;` — Timestamp programado para a extração definitiva do bot da partida.
  - `LeaveTime_1` (`BotExfiltrationData.cs:17`): `public float LeaveTime_1 = float.MaxValue;` — Timestamp privado indicando o horário em que o bot completará sua extração.
  - `LeaveTime` (`BotExfiltrationData.cs:19`): `public float LeaveTime => LeaveTime_1;` — Propriedade pública que expõe o horário limite LeaveTime_1.
- **Métodos:**
  - `BotExfiltrationData` (`BotExfiltrationData.cs:21`): `public BotExfiltrationData(BotOwner owner)` — Construtor que inicializa o subsistema com `: base(owner)` (`BotExfiltrationData.cs:22`) e redefine LeaveTime_1
  - `BotInExfiltrationArea` (`BotExfiltrationData.cs:34`): `public bool BotInExfiltrationArea()` — Verifica se o bot está em processo de extração testando `if (LeaveTime_1 > 0f)` (`BotExfiltrationData.cs:36`). chamadores (il-index): `GClass75::ShallUseNow`
  - `SetLeaveTime` (`BotExfiltrationData.cs:43`): `public void SetLeaveTime(float time)` — Define o horário de extração atribuindo `LeaveTime_1 = time;` (`BotExfiltrationData.cs:45`). chamadores (il-index): `GClass244::UpdateNodeByBrain`
  - `ResetLeaveTime` (`BotExfiltrationData.cs:48`): `public void ResetLeaveTime()` — Cancela a extração redefinindo `LeaveTime_1 = float.MaxValue;` (`BotExfiltrationData.cs:50`). chamadores (il-index): `GClass244::UpdateNodeByBrain`, `GClass75::ShallUseNow`
  - `WannaLeave` (`BotExfiltrationData.cs:53`): `public bool WannaLeave()` — Valida se a partida autoriza saída consultando `AbstractGame instance = Singleton<AbstractGame>.Instance;` (`BotExfiltrationData.cs:55`). chamadores (il-index): `GClass75::method_13` ×3
- **Para o Cortex:** Essencial para permitir que Scavs e PMCs saiam organicamente da raid após completar seus objetivos.

## `BotExternalItemsController` — Descarte de itens coletados

`BotExternalItemsController.cs`, 48 linhas, herda de `GClass429`. Declaração: `public class BotExternalItemsController(BotOwner owner) : GClass429(owner)` (`BotExternalItemsController.cs:6`), corpo até `:48`.

Rastreia itens externos recolhidos do chão pelo ItemTaker e gerencia o descarte voluntário desses objetos. Mantém uma lista de identificadores de itens saqueados e oferece seleção aleatória de itens para jogar fora. Desinscreve seus ouvintes ao final da vida do bot.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `BotOwner_0.ItemTaker.OnItemTaken += method_1;` (`BotExternalItemsController.cs:13`), `BotOwner_0.ItemDropper.OnItemDrop += method_0;` (`BotExternalItemsController.cs:14`), `BotOwner_0.ItemTaker.OnItemTaken -= method_1;` (`BotExternalItemsController.cs:41`), `BotOwner_0.ItemDropper.OnItemDrop -= method_0;` (`BotExternalItemsController.cs:45`)
  - Alocações: `public HashSet<string> PickUpedItems = new HashSet<string>();` (`BotExternalItemsController.cs:9`)
- **Estado:**
  - `PickUpedItems` (`BotExternalItemsController.cs:9`): `public HashSet<string> PickUpedItems = new HashSet<string>();` — Conjunto de identificadores de strings dos itens recolhidos do cenário pelo combatente.
- **Métodos:**
  - `Activate` (`BotExternalItemsController.cs:11`): `public void Activate()` — Liga os dois sentidos do controle de itens: `BotOwner_0.ItemTaker.OnItemTaken += method_1;` (`BotExternalItemsController.cs:13`) e `OnItemDrop` do `ItemDropper` (`BotExternalItemsController.cs:14`). chamadores (il-index): `EFT.BotOwner::method_10`
  - `HaveItemsToDrop` (`BotExternalItemsController.cs:17`): `public bool HaveItemsToDrop()` — Informa se há itens disponíveis para descarte avaliando `return PickUpedItems.Count > 0;` (`BotExternalItemsController.cs:19`). chamadores (il-index): `BotPlanDropItem::method_0`
  - `GetRandomItemToDrop` (`BotExternalItemsController.cs:22`): `public string GetRandomItemToDrop()` — Sorteia e retorna um identificador com `return GClass856.RandomElement(PickUpedItems);` (`BotExternalItemsController.cs:24`). chamadores (il-index): `BotPlanDropItem::method_0`
  - `method_0` (`BotExternalItemsController.cs:27`): `public void method_0(Item obj)` — Remove o item da lista interna executando `PickUpedItems.Remove(obj.Id);` (`BotExternalItemsController.cs:29`). chamadores (il-index): `BotExternalItemsController::Activate` (ponteiro), `BotExternalItemsController::Dispose` (ponteiro)
  - `method_1` (`BotExternalItemsController.cs:32`): `public void method_1(Item obj, IPlayer itemLastOwner)` — Adiciona o item recolhido à lista interna com `PickUpedItems.Add(obj.Id);` (`BotExternalItemsController.cs:34`). chamadores (il-index): `BotExternalItemsController::Activate` (ponteiro), `BotExternalItemsController::Dispose` (ponteiro)
  - `Dispose` (`BotExternalItemsController.cs:37`): `public void Dispose()` — Remove o ouvinte OnItemTaken testando `if (BotOwner_0.ItemTaker != null)` (`BotExternalItemsController.cs:39`). chamadores (il-index): `EFT.BotOwner::Dispose`
- **Para o Cortex:** Relevante para controlar o acúmulo de tralhas na mochila do bot e permitir trocas de itens entre aliados.

## `BotFollower` — Escolta e proteção do chefe

`BotFollower.cs`, 262 linhas, herda de `GClass429`. Declaração: `public class BotFollower : GClass429` (`BotFollower.cs:7`), corpo até `:262`.

Governa o comportamento de guarda-costas e seguidores subordinados a um chefe de esquadrão (IBossToFollow). Calcula a formação de escolta, acompanha os movimentos do líder e reage imediatamente à sua morte ou ordens de ataque. Fornece rotinas para localização do chefe e atualização de posições de cobertura ao redor dele.

- **Criação:** construtor chamado por (il-index): `BotFollower::Create`, `GClass454::.ctor`, `GClass455::.ctor`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `botOwner.PeacefulActions.OnStartPeacefulMove -= method_4;` (`BotFollower.cs:133`), `botOwner.DeadBodyWork.OnStartLookToBody -= method_0;` (`BotFollower.cs:134`), `botOwner.PeacefulActions.OnStartPeacefulMove += method_4;` (`BotFollower.cs:136`), `botOwner.DeadBodyWork.OnStartLookToBody += method_0;` (`BotFollower.cs:137`), `Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(BossToFollow.Player().ProfileId).OnPlayerDead += method_3;` (`BotFollower.cs:171`)
  - Laços: `for (int i = 0; i < allBossPlayers.Count; i++)` (`BotFollower.cs:184`), `foreach (BotOwner item in botOwners)` (`BotFollower.cs:213`)
- **Estado:**
  - `PatrolDataFollower_1` (`BotFollower.cs:10`): `public PatrolDataFollower PatrolDataFollower_1;` — Controlador de dados de patrulha e formação espacial de escolta ao chefe.
  - `BotFollowerFight_1` (`BotFollower.cs:13`): `public BotFollowerFight BotFollowerFight_1;` — Submódulo tático de combate coordenado entre seguidor e chefe.
  - `BossToFollow` (`BotFollower.cs:16`): `public IBossToFollow BossToFollow { get; set; }` — Interface do chefe seguido pelo bot.
  - `HaveBoss` (`BotFollower.cs:50`): `public bool HaveBoss => BossToFollow != null;` — Propriedade booleana que confirma se o bot possui um chefe ativo vinculado.
  - `Index` (`BotFollower.cs:53`): `public int Index { get; set; }` — Índice posicional do seguidor na formação tática do esquadrão do chefe.
  - `FollowersTargetCount` (`BotFollower.cs:67`): `public int FollowersTargetCount => BossToFollow.FollowersTargetCount;` — Contador total de alvos engajados e distribuídos pelo esquadrão do chefe.
  - `OnBossFinded` (`BotFollower.cs:69`): `public event Action<IBossToFollow> OnBossFinded;` — Evento emitido quando o chefe é localizado com sucesso pelo seguidor.
  - `OnBossDead` (`BotFollower.cs:71`): `public event Action<Player> OnBossDead;` — Evento disparado pelo `method_3` quando o chefe morre; nenhum código do jogo se inscreve nele (il-index: 0 inscritos)
- **Métodos:**
  - `Create` (`BotFollower.cs:73`): `public static BotFollower Create(BotOwner bot)` — Instancia subtipos especializados de seguidor inspecionando `WildSpawnType role = bot.Profile.Info.Settings.Role;` (`BotFollower.cs:75`). chamadores (il-index): `EFT.BotOwner::Create`
  - `BotFollower` (`BotFollower.cs:83`): `public BotFollower(BotOwner owner)` — Construtor base que vincula o seguidor ao BotOwner.
  - `method_0` (`BotFollower.cs:88`): `public void method_0(float period)` — Comanda a pausa da patrulha de escolta por um período através de `PatrolDataFollower.StopFor(Mathf.Clamp(period, 1f, 60f));` (`BotFollower.cs:90`). chamadores (il-index): `BotFollower::SetToFollow` ×2 (ponteiro)
  - `Activate` (`BotFollower.cs:93`): `public virtual void Activate()` — Instancia o módulo de combate com `BotFollowerFight = new BotFollowerFight(BotOwner_0, this);` (`BotFollower.cs:95`). chamadores (il-index): `EFT.BotOwner::method_10`
  - `TryFindBoss` (`BotFollower.cs:99`): `public void TryFindBoss()` — Tenta localizar e vincular o chefe caso `if (BotOwner_0.IsFollower())` (`BotFollower.cs:101`). chamadores (il-index): `EFT.BotOwner::method_10`
  - `SetToFollow` (`BotFollower.cs:108`): `public virtual void SetToFollow(IBossToFollow boss, int index, bool changeLogicMode = false)` — Atribui o chefe seguido gravando `Index = index;` (`BotFollower.cs:110`) e inscrevendo eventos de combate. chamadores (il-index): `AIBossPlayer::OfferBot`, `BotBoss::OfferSelf`, `GClass435::method_2`
  - `DrawGizmos` (`BotFollower.cs:141`): `public void DrawGizmos()` — Desenha gizmos de depuração no editor conferindo `if (HaveBoss)` (`BotFollower.cs:143`). chamadores (il-index): **nenhum**
  - `DrawGizmosSelected` (`BotFollower.cs:156`): `public void DrawGizmosSelected()` — Desenha linhas de formação selecionada testando `if (PatrolDataFollower != null)` (`BotFollower.cs:158`). chamadores (il-index): **nenhum**
  - `Update` (`BotFollower.cs:164`): `public virtual void Update(BotOwner bot)` — Atualiza a lógica de perseguição e escolta em relação ao chefe. chamadores (il-index): **nenhum**
  - `BossFindAction` (`BotFollower.cs:168`): `public void BossFindAction()` — Notifica os ouvintes da localização do chefe disparando `this.OnBossFinded?.Invoke(BossToFollow);` (`BotFollower.cs:170`). chamadores (il-index): `BotFollower::SetToFollow`, `GClass454::SetToFollow`
  - `method_1` (`BotFollower.cs:174`): `public void method_1(float? maxDist = null)` — Busca cobertura segura próxima ao chefe inicializando `float num = float.MaxValue;` (`BotFollower.cs:176`). chamadores (il-index): `BotFollower::TryFindBoss`
  - `method_2` (`BotFollower.cs:203`): `public void method_2(float? maxDist = null)` — Busca cobertura de tiro contra o inimigo do chefe inicializando `float num = float.MaxValue;` (`BotFollower.cs:205`). chamadores (il-index): `BotFollower::TryFindBoss`
  - `method_3` (`BotFollower.cs:232`): `public void method_3(Player player, IPlayer lastAggressor, DamageInfoStruct damageInfo, EBodyPart part)` — Chamado quando o jogador do chefe morre (inscrito em `BotFollower.cs:171`); só faz `this.OnBossDead?.Invoke(player);` (`BotFollower.cs:234`), e esse evento não tem inscritos no jogo. chamadores (il-index): `BotFollower::BossFindAction` (ponteiro)
  - `method_4` (`BotFollower.cs:237`): `public void method_4(GClass413 pairData)` — Calcula a duração restante do par amigável obtendo `float value = pairData.EndTime - Time.time;` (`BotFollower.cs:239`). chamadores (il-index): `BotFollower::SetToFollow` ×2 (ponteiro)
  - `Dispose` (`BotFollower.cs:246`): `public virtual bool Dispose()` — Desfaz os vínculos do seguidor executando `PatrolDataFollower.Dispose();` (`BotFollower.cs:248`). chamadores (il-index): `AIBossPlayer::Dispose`, `BotBoss::Dispose`, `EFT.BotOwner::Dispose`, `GClass455::Dispose`
- **Para o Cortex:** Subsistema fulcral para bandos coordenados como os capangas de Reshala, Glukhar e Kaban.

## `BotGameEventsData` — Eventos sazonais e feriados

`BotGameEventsData.cs`, 18 linhas, herda de `GClass429`. Declaração: `public class BotGameEventsData : GClass429` (`BotGameEventsData.cs:4`), corpo até `:18`.

Rastreia e referencia configurações de eventos sazonais globais do jogo, incluindo rituais de Halloween e a dança de roda (Khorovod) do evento de Natal. Atua como repositório de parâmetros para comportamentos atípicos disparados em datas comemorativas.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::PreActivate`
- **Estado:**
  - `KhorovodGameEvent` (`BotGameEventsData.cs:7`): `public KhorovodBotGameEvent KhorovodGameEvent { get; }` — Referência dos dados do evento de dança em roda ao redor da árvore de Natal.
  - `HalloweenGameEvent` (`BotGameEventsData.cs:10`): `public BotHalloweenWithZombiesGameEvent HalloweenGameEvent { get; }` — Referência dos dados do evento temático de Halloween.
- **Métodos:**
  - `BotGameEventsData` (`BotGameEventsData.cs:12`): `public BotGameEventsData(BotOwner owner)` — Construtor que inicializa o componente com `: base(owner)` (`BotGameEventsData.cs:13`).
- **Para o Cortex:** Módulo secundário para eventos festivos, que pode ser ignorado ou desativado em raids táticas normais.

## `BotGesture` — Execução motora de gestos

`BotGesture.cs`, 152 linhas, herda de `GClass429`. Declaração: `public class BotGesture(BotOwner owner) : GClass429(owner)` (`BotGesture.cs:8`), corpo até `:152`.

Governa a execução física de gestos corporais e sinais de mão (acenar, apontar, dar sinal de pare) por combatentes em patrulha ou interação cooperativa. Controla as duas etapas de animação do gesto e impõe intervalo de recarga para evitar spam motor. Suporta requisições forçadas provenientes de líderes de esquadrão.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (BotOwner_0.Settings.FileSettings.Patrol.CAN_GESTUS && NextPosibleGestus < Time.time)` (`BotGesture.cs:63`), `NextPosibleGestus = Time.time + LocalBotSettingsProviderClass.Core.GESTUS_PERIOD_SEC;` (`BotGesture.cs:69`)
  - Alocações: `public List<EInteraction> ExecutedTypes = new List<EInteraction>();` (`BotGesture.cs:27`), `public Dictionary<string, List<EInteraction>> History = new Dictionary<string, List<EInteraction>>();` (`BotGesture.cs:30`), `list = new List<EInteraction>();` (`BotGesture.cs:139`)
- **Estado:**
  - `CurRequest` (`BotGesture.cs:21`): `public GClass426 CurRequest;` — Referência da requisição de gesto atualmente em execução ativa.
  - `NextPosibleGestus` (`BotGesture.cs:24`): `public float NextPosibleGestus;` — Timestamp que impede novas animações de gestos antes de transcorrido o intervalo mínimo.
  - `ExecutedTypes` (`BotGesture.cs:27`): `public List<EInteraction> ExecutedTypes = new List<EInteraction>();` — Coleção com os tipos de gestos já executados na partida.
  - `History` (`BotGesture.cs:30`): `public Dictionary<string, List<EInteraction>> History = new Dictionary<string, List<EInteraction>>();` — Histórico com os registros de requisições de gestos processadas.
- **Métodos:**
  - `StartExecuteCur` (`BotGesture.cs:32`): `public void StartExecuteCur()` — Inicia a primeira etapa do gesto com `CurRequest?.StartFirstExecuting();` (`BotGesture.cs:34`). chamadores (il-index): `GClass263::UpdateNodeByBrain`
  - `StartSecondPart` (`BotGesture.cs:37`): `public void StartSecondPart()` — Executa a segunda fase da animação verificando `if (CurRequest.Answer.GetureAnswer.HasValue)` (`BotGesture.cs:39`). chamadores (il-index): `GClass263::UpdateNodeByBrain`
  - `TryGestus` (`BotGesture.cs:61`): `public void TryGestus(EInteraction gesture, bool withAimingDelay)` — Tenta disparar o gesto checando `if (BotOwner_0.Settings.FileSettings.Patrol.CAN_GESTUS && NextPosibleGestus < Time.time)` (`BotGesture.cs:63`). chamadores (il-index): `BotGesture::StartSecondPart`, `BotPeacefulActions::UpdateAction`, `BotRequest::Take` ×2, `BotRequestController::TrySayNegative`, `BotRequestController::TryStopCurrent` ×2, `EnemyInfo::SetVisible`, `GClass191::UpdateNodeByBrain`, `GClass192::UpdateNodeByBrain` ×2 e mais 9
  - `HaveRequest` (`BotGesture.cs:74`): `public bool HaveRequest()` — Informa se há requisição de gesto pendente avaliando `if (CurRequest != null)` (`BotGesture.cs:76`). chamadores (il-index): `BotGesture::CurRequestExecuting`, `GClass133::method_13`, `GClass133::method_16`, `GClass86::method_13`
  - `CurRequestExecuting` (`BotGesture.cs:88`): `public bool CurRequestExecuting()` — Valida se há requisição em execução checando `if (HaveRequest())` (`BotGesture.cs:90`). chamadores (il-index): `GClass173::EndGestus`, `GClass263::UpdateNodeByBrain`
  - `TryAddRequest` (`BotGesture.cs:97`): `public void TryAddRequest(GClass426 request, bool force, bool withCheckDist)` — Adiciona requisição de gesto testando `if (CurRequest != null && CurRequest.Executing != AIRequestStage.none)` (`BotGesture.cs:99`). chamadores (il-index): `BotReceiver::method_0` ×2, `BotReceiver::method_6`, `GClass173::ShallUseNow`
  - `method_0` (`BotGesture.cs:127`): `public void method_0(GClass426 request)` — Atribui diretamente a requisição executando `CurRequest = request;` (`BotGesture.cs:129`). chamadores (il-index): `BotGesture::TryAddRequest` ×2
- **Para o Cortex:** Importante para comunicação não verbal realista entre bots aliados antes de arrombamentos ou durante marchas.

### `Class262` (aninhada em `BotGesture`) — Closure de predicado de gesto

`BotGesture.cs`, 152 linhas. Declaração: `public class Class262` (`BotGesture.cs:11`), corpo até `:19`.

Closure de suporte para filtragem de interações em `BotGesture`. Encapsula a requisição de gesto ativa.

- **Criação:** construtor chamado por (il-index): `BotGesture::TryAddRequest`
- **Estado:**
  - `request` (`BotGesture.cs:13`): `public GClass426 request;` — Requisição de interação e execução motora de gesto em andamento.
- **Métodos:**
  - `method_0` (`BotGesture.cs:15`): `public bool method_0(EInteraction x)` — Predicado que valida se o tipo de interação solicitado coincide com a requisição. chamadores (il-index): `BotGesture::TryAddRequest` (ponteiro)
- **Para o Cortex:** Eliminado automaticamente com a transição para a máquina de estados do Cortex.

## `BotGiftData` — Distribuição de presentes natalinos

`BotGiftData.cs`, 169 linhas, herda de `GClass429`. Declaração: `public class BotGiftData : GClass429` (`BotGiftData.cs:8`), corpo até `:169`.

Gerencia a entrega de presentes natalinos a jogadores neutros ou aliados por bots especiais. Mantém histórico em dicionário e solta itens selecionados.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (NextCheckTime > Time.time)` (`BotGiftData.cs:88`), `NextCheckTime = Time.time + 2f;` (`BotGiftData.cs:92`)
  - Inscrições em evento: `BotOwner_0.ItemTaker.OnItemTaken += method_0;` (`BotGiftData.cs:50`), `BotOwner_0.ItemTaker.OnItemTaken -= method_0;` (`BotGiftData.cs:146`)
  - Laços: `foreach (KeyValuePair<IPlayer, BotSettingsClass> neutral in BotOwner_0.BotsGroup.Neutrals)` (`BotGiftData.cs:93`), `for (int i = 0; i < count; i++)` (`BotGiftData.cs:155`)
  - Alocações: `public Dictionary<IPlayer, GiftTarget> GifterPlayers = new Dictionary<IPlayer, GiftTarget>();` (`BotGiftData.cs:30`), `public HashSet<int> BetterGiftsIdPlayer = new HashSet<int>();` (`BotGiftData.cs:33`), `public EquipmentSlot[] Slots = new EquipmentSlot[1] { EquipmentSlot.SecuredContainer };` (`BotGiftData.cs:36`), `public List<Item> TakenItems = new List<Item>();` (`BotGiftData.cs:42`), `List<Item> list = BotOwner_0.GetPlayer.InventoryController.Inventory.GetItemsInSlots(Slots).ToList();` (`BotGiftData.cs:152`)
- **Estado:**
  - `DROP_GIFT_CLOSE` (`BotGiftData.cs:10`): `public const float DROP_GIFT_CLOSE = 3f;` — Distância de 3 m dentro da qual o neutro só conta se o bot o enxerga: `if (num < 3f)` (`BotGiftData.cs:131`)
  - `DROP_GIFT_DISTANCE` (`BotGiftData.cs:12`): `public const float DROP_GIFT_DISTANCE = 5f;` — Distância de 5 m para largar o presente. O `5f` não aparece como literal em `BotGiftData.cs`, então o uso não foi localizado (❓)
  - `GIFT_PLAYER_DISTANCE` (`BotGiftData.cs:15`): `public const float GIFT_PLAYER_DISTANCE = 25f;` — Alcance de 25 m para escolher um neutro como alvo de presente: `if (IsPlayerOnDistance(neutral.Value.Player, 25f))` (`BotGiftData.cs:95`)
  - `GIFT_PLAYER_LOSE_TARGET_DISTANCE` (`BotGiftData.cs:18`): `public const float GIFT_PLAYER_LOSE_TARGET_DISTANCE = 35f;` — Distância de 35 m acima da qual o bot desiste do alvo do presente: `Vector3.Distance(BotOwner_0.GetPlayer.Position, GiftTarget.player.Position) > 35f` (`BotGiftData.cs:82`)
  - `REPEAT_TRY_GIFT_PLAYER_TIME` (`BotGiftData.cs:21`): `public const float REPEAT_TRY_GIFT_PLAYER_TIME = 60f;` — Espera de 60 s para tentar presentear o mesmo jogador de novo. O `60f` não aparece como literal em `BotGiftData.cs`, então o uso não foi localizado (❓)
  - `PointToDrop` (`BotGiftData.cs:24`): `public Vector3 PointToDrop;` — Coordenada tridimensional no chão calculada para o descarregamento do item presenteado.
  - `NextCheckTime` (`BotGiftData.cs:27`): `public float NextCheckTime;` — Timestamp absoluto para compassar a checagem periódica de novos jogadores elegíveis.
  - `GifterPlayers` (`BotGiftData.cs:30`): `public Dictionary<IPlayer, GiftTarget> GifterPlayers = new Dictionary<IPlayer, GiftTarget>();` — Dicionário de rastreamento com o estado individual de entrega de presentes de cada jogador.
  - `BetterGiftsIdPlayer` (`BotGiftData.cs:33`): `public HashSet<int> BetterGiftsIdPlayer = new HashSet<int>();` — Conjunto com os IDs de perfil dos jogadores elegíveis a receber presentes de nível superior.
  - `Slots` (`BotGiftData.cs:36`): `public EquipmentSlot[] Slots = new EquipmentSlot[1] { EquipmentSlot.SecuredContainer };` — Slots do equipamento inspecionados para seleção do item a doar.
  - `AdditionalGiftsLimit` (`BotGiftData.cs:39`): `public int AdditionalGiftsLimit;` — Limite máximo de presentes adicionais autorizados para descarte durante o raid.
  - `TakenItems` (`BotGiftData.cs:42`): `public List<Item> TakenItems = new List<Item>();` — Lista de itens que já foram retirados ou transferidos pelo bot a jogadores.
  - `GiftTarget` (`BotGiftData.cs:45`): `public GiftTarget GiftTarget { get; set; }` — Objeto contendo os dados do jogador alvo selecionado para a entrega do presente.
- **Métodos:**
  - `BotGiftData` (`BotGiftData.cs:47`): `public BotGiftData(BotOwner owner)` — Construtor que subscreve o evento de coleta via `BotOwner_0.ItemTaker.OnItemTaken += method_0;` (`BotGiftData.cs:50`).
  - `method_0` (`BotGiftData.cs:54`): `public void method_0(Item itm, IPlayer pl)` — Callback de coleta que registra o item transferido chamando `TakenItems.Add(itm);` (`BotGiftData.cs:56`). chamadores (il-index): `BotGiftData::.ctor` (ponteiro), `BotGiftData::Dispose` (ponteiro)
  - `AddPlayerForBetterGift` (`BotGiftData.cs:59`): `public void AddPlayerForBetterGift(IPlayer player)` — Registra o perfil na lista de presentes especiais via `BetterGiftsIdPlayer.Add(player.Id);` (`BotGiftData.cs:61`). chamadores (il-index): **nenhum**
  - `IsItemTaken` (`BotGiftData.cs:64`): `public bool IsItemTaken(Item itm)` — Retorna se o item já foi entregue através de `return TakenItems.Contains(itm);` (`BotGiftData.cs:66`). chamadores (il-index): `BotGiftData::CalcGiftsOnStart`, `GClass192::method_1`
  - `HaveUngiftedPlayerNear` (`BotGiftData.cs:69`): `public bool HaveUngiftedPlayerNear()` — Verifica se há jogador no alcance sem presente testando `if (GiftTarget != null)` (`BotGiftData.cs:71`). chamadores (il-index): `GClass89::EndDoGiftChristmasEvent`, `GClass89::ShallUseNow`
  - `UpdateGiftTarget` (`BotGiftData.cs:78`): `public void UpdateGiftTarget()` — Atualiza alvos neutros ou anula o alvo atual com `GiftTarget = null;` (`BotGiftData.cs:86`). chamadores (il-index): `GClass89::ShallUseNow`
  - `SetGiftTarget` (`BotGiftData.cs:111`): `public void SetGiftTarget(GiftTarget giftTarget)` — Define a referência do presenteado via `GiftTarget = giftTarget;` (`BotGiftData.cs:113`). chamadores (il-index): `BotGiftData::UpdateGiftTarget`
  - `GetGiftTarget` (`BotGiftData.cs:117`): `public GiftTarget GetGiftTarget(IPlayer player)` — Busca ou instancia novo alvo com `GiftTarget giftTarget = new GiftTarget(AdditionalGiftsLimit);` (`BotGiftData.cs:121`). chamadores (il-index): `GClass336::method_6`
  - `IsPlayerOnDistance` (`BotGiftData.cs:128`): `public bool IsPlayerOnDistance(IPlayer player, float dist)` — Avalia se o jogador permanece no raio calculando `float num = Vector3.Distance(BotOwner_0.GetPlayer.Position, player.Position);` (`BotGiftData.cs:130`). chamadores (il-index): `BotGiftData::UpdateGiftTarget`, `GClass192::UpdateNodeByBrain`
  - `Dispose` (`BotGiftData.cs:142`): `public void Dispose()` — Remove o delegate de coleta através de `BotOwner_0.ItemTaker.OnItemTaken -= method_0;` (`BotGiftData.cs:146`). chamadores (il-index): `EFT.BotOwner::Dispose` ×2
  - `CalcGiftsOnStart` (`BotGiftData.cs:150`): `public void CalcGiftsOnStart()` — Enumera itens disponíveis no colete via `List<Item> list = BotOwner_0.GetPlayer.InventoryController.Inventory.GetItemsInSlots(Slots).ToList();` (`BotGiftData.cs:152`). chamadores (il-index): `GClass89::.ctor`
  - `IsGood` (`BotGiftData.cs:165`): `public bool IsGood(IPlayer giftTargetPlayer)` — Diz se o jogador está em `BetterGiftsIdPlayer`: `return BetterGiftsIdPlayer.Contains(giftTargetPlayer.Id);` (`BotGiftData.cs:167`). chamadores (il-index): `GClass192::method_1`
- **Para o Cortex:** Desnecessário em raids padrão; manter apenas como evento de feriado.

## `BotGoToPointData` — Navegação para ponto designado

`BotGoToPointData.cs`, 103 linhas, herda de `GClass429`. Declaração: `public class BotGoToPointData : GClass429` (`BotGoToPointData.cs:6`), corpo até `:103`.

Controla a navegação direcionada a um ponto específico do mapa via NavMesh com recálculo compassado e aceleração em sprint.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create` ×3
- **Fatos copiados do código (não editar):**
  - Temporizadores: `LastPosibleRecalc = Time.time + 0.1f;` (`BotGoToPointData.cs:49`), `if (Time.time - LastPosibleRecalc > num)` (`BotGoToPointData.cs:78`)
  - Física e navegação: `NavMesh.CalculatePath(BotOwner_0.Position, p, -1, Path);` (`BotGoToPointData.cs:38`)
- **Estado:**
  - `PointhRefreshed` (`BotGoToPointData.cs:9`): `public bool PointhRefreshed;` — Sinalizador que indica se a coordenada de destino foi recentemente modificada.
  - `DistToPoint` (`BotGoToPointData.cs:12`): `public float DistToPoint;` — Distância euclidiana atual calculada entre a posição do bot e o ponto alvo.
  - `LastPosibleRecalc` (`BotGoToPointData.cs:15`): `public float LastPosibleRecalc;` — Timestamp que controla a taxa máxima de recálculo da rota de movimentação.
  - `LastRecalc` (`BotGoToPointData.cs:18`): `public Vector3 LastRecalc;` — Última coordenada espacial onde ocorreu o processamento da rota.
  - `SDIST_TO_RECALC` (`BotGoToPointData.cs:21`): `public const float SDIST_TO_RECALC = 9f;` — Distância quadrática de 9 (3 m): se o destino andou mais que isso desde o último cálculo, o intervalo de recálculo do caminho sobe de 3 s para 20 s: `(LastRecalc - Point).sqrMagnitude > 9f` (`BotGoToPointData.cs:77`)
  - `Path` (`BotGoToPointData.cs:24`): `public NavMeshPath Path = new NavMeshPath();` — Instância de trajeto NavMeshPath utilizada para verificar navegabilidade.
  - `Point` (`BotGoToPointData.cs:27`): `public Vector3 Point { get; set; }` — Posição tridimensional alvo para onde o bot está se deslocando.
- **Métodos:**
  - `BotGoToPointData` (`BotGoToPointData.cs:29`): `public BotGoToPointData(BotOwner owner)` — Construtor que inicializa a estrutura de navegação associada ao BotOwner.
  - `SetPoint` (`BotGoToPointData.cs:34`): `public void SetPoint(Vector3 p)` — Atribui o novo ponto e computa o caminho com `NavMesh.CalculatePath(BotOwner_0.Position, p, -1, Path);` (`BotGoToPointData.cs:38`). chamadores (il-index): `Class101::GetDecision`, `Class102::GetDecision`, `GClass117::GetDecision` ×3, `GClass123::GetDecision` ×2, `GClass124::GetDecision`, `GClass141::method_18`, `GClass145::method_18`, `GClass156::method_18` e mais 7
  - `HaveTarget` (`BotGoToPointData.cs:53`): `public bool HaveTarget()` — Verifica se há destino válido checando `return Point.sqrMagnitude >= Mathf.Epsilon;` (`BotGoToPointData.cs:55`). chamadores (il-index): `BotGoToPointData::IsCome`, `BotGoToPointData::UpdateToGo`, `GClass239::MoveToMainTarget`, `GClass240::UpdateNodeByBrain`
  - `UpdateToGo` (`BotGoToPointData.cs:58`): `public void UpdateToGo(bool sprint, float speed = 1f, float pose = 1f)` — Orienta o bot e atualiza o trajeto com `BotOwner_0.Steering.LookToPoint(BotOwner_0.Memory.GoalEnemy.GetBodyPartPosition());` (`BotGoToPointData.cs:64`). chamadores (il-index): `GClass191::UpdateNodeByBrain` ×2, `GClass219::UpdateNodeByBrain`
  - `IsCome` (`BotGoToPointData.cs:92`): `public bool IsCome()` — Avalia a chegada ao ponto calculando `Vector3 vector = Point - BotOwner_0.Transform.position;` (`BotGoToPointData.cs:98`). chamadores (il-index): `BaseLogicLayerSimpleAbstractClass::EndGoToPoint`, `Class102::EndGoToPoint`, `GClass121::EndGoToPoint`, `GClass122::EndGoSomePointTactical`, `GClass123::EndGoToPoint`, `GClass124::EndGoToPoint`, `GClass141::method_16`, `GClass142::method_16` e mais 7
- **Para o Cortex:** Absorver no sistema unificado de navegação do Cortex sem recálculos redundantes.

## `BotHealAnotherTarget` — Cura de companheiros feridos

`BotHealAnotherTarget.cs`, 84 linhas, herda de `GClass429`. Declaração: `public class BotHealAnotherTarget : GClass429` (`BotHealAnotherTarget.cs:6`), corpo até `:84`.

Coordena a aproximação e atendimento médico de emergência prestado a companheiros feridos do esquadrão.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - AskTime < 2f && Target != null && (Target.Position - BotOwner_0.Position).sqrMagnitude < 4f)` (`BotHealAnotherTarget.cs:45`), `if (NextPosible < Time.time && !IsInProcess)` (`BotHealAnotherTarget.cs:61`), `NextPosible = Time.time + 15f;` (`BotHealAnotherTarget.cs:68`), `NextPosible = Time.time + 1f;` (`BotHealAnotherTarget.cs:72`)
- **Estado:**
  - `MAX_SDIST_TO_START_HEAL` (`BotHealAnotherTarget.cs:9`): `public const float MAX_SDIST_TO_START_HEAL = 4f;` — Distância quadrática de 4 (2 m) até o alvo para a cura seguir em andamento: `(Target.Position - BotOwner_0.Position).sqrMagnitude < 4f` (`BotHealAnotherTarget.cs:45`)
  - `Target` (`BotHealAnotherTarget.cs:11`): `public IPlayer Target;` — Referência ao companheiro ou aliado selecionado para receber o tratamento médico.
  - `NextPosible` (`BotHealAnotherTarget.cs:14`): `public float NextPosible;` — Temporizador que impõe intervalo mínimo entre tentativas consecutivas de cura de terceiros.
  - `AskTime` (`BotHealAnotherTarget.cs:17`): `public float AskTime;` — Timestamp de registro da última solicitação de socorro médico recebida.
  - `IsInProcess` (`BotHealAnotherTarget.cs:20`): `public bool IsInProcess { get; set; }` — Sinalizador booleano que indica se o procedimento de cura já está em execução.
  - `OnHealAsked` (`BotHealAnotherTarget.cs:22`): `public event Action<IPlayer> OnHealAsked;` — Evento acionado quando um aliado solicita cura ao bot.
- **Métodos:**
  - `BotHealAnotherTarget` (`BotHealAnotherTarget.cs:24`): `public BotHealAnotherTarget(BotOwner owner)` — Construtor que associa o subsistema de atendimento ao BotOwner.
  - `HealAsk` (`BotHealAnotherTarget.cs:29`): `public void HealAsk(IPlayer target)` — Recebe pedido de ajuda e dispara evento via `this.OnHealAsked?.Invoke(target);` (`BotHealAnotherTarget.cs:33`). chamadores (il-index): `BossLogicClass::WantAskHeal`, `GClass440::WannHeal`
  - `ShallDoHeal` (`BotHealAnotherTarget.cs:39`): `public bool ShallDoHeal()` — Avalia prontidão para curar verificando `if (IsInProcess)` (`BotHealAnotherTarget.cs:41`). chamadores (il-index): `BotHealAnotherTarget::ManualUpdate`
  - `ManualUpdate` (`BotHealAnotherTarget.cs:52`): `public void ManualUpdate()` — Executa a aproximação e tratamento medindo vetor `Vector3 dir = Target.Position - BotOwner_0.Position;` (`BotHealAnotherTarget.cs:58`). chamadores (il-index): `GClass196::UpdateNodeByBrain`
  - `method_0` (`BotHealAnotherTarget.cs:77`): `public void method_0(bool isOok)` — Callback que restaura totalmente a saúde do aliado com `Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(Target.ProfileId).ActiveHealthController.RestoreFullHealth();` (`BotHealAnotherTarget.cs:79`). chamadores (il-index): `BotHealAnotherTarget::ManualUpdate` (ponteiro)
- **Para o Cortex:** Importante para esquadrões de PMCs e FIKA; simplificar a aproximação e aplicar o heal diretamente.

## `BotHealingBySomebody` — Recepção de cura externa

`BotHealingBySomebody.cs`, 36 linhas, herda de `GClass429`. Declaração: `public class BotHealingBySomebody : GClass429` (`BotHealingBySomebody.cs:5`), corpo até `:36`.

Gerencia o estado de espera e imobilidade do bot enquanto recebe tratamento médico de um companheiro.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Estado:**
  - `HealInProcess` (`BotHealingBySomebody.cs:8`): `public bool HealInProcess;` — Estado indicando se o bot está atualmente sendo tratado por um companheiro.
  - `StartWaitHeal` (`BotHealingBySomebody.cs:11`): `public float StartWaitHeal { get; set; }` — Timestamp em que o bot parou para aguardar a aproximação do médico.
- **Métodos:**
  - `BotHealingBySomebody` (`BotHealingBySomebody.cs:13`): `public BotHealingBySomebody(BotOwner owner)` — Construtor que inicializa o estado de recepção médica do bot.
  - `StartDoHeal` (`BotHealingBySomebody.cs:18`): `public void StartDoHeal()` — Inicia o tratamento médico ativo marcando a flag `HealInProcess = true;` (`BotHealingBySomebody.cs:20`). chamadores (il-index): **nenhum**
  - `StartWait` (`BotHealingBySomebody.cs:23`): `public void StartWait()` — Registra o início do tempo de espera salvando `StartWaitHeal = Time.time;` (`BotHealingBySomebody.cs:25`). chamadores (il-index): `GClass146::GetDecision`
  - `ManualUpdate` (`BotHealingBySomebody.cs:28`): `public void ManualUpdate()` — Checa timeout de atendimento resetando estado se passar do limite. chamadores (il-index): **nenhum**
  - `method_0` (`BotHealingBySomebody.cs:32`): `public void method_0()` — Finaliza o procedimento resetando `HealInProcess = false;` (`BotHealingBySomebody.cs:34`). chamadores (il-index): **nenhum**
- **Para o Cortex:** Integrar à máquina de estados de cooperação médica de grupo do Cortex.

## `BotItemDropper` — Descarte programado de itens

`BotItemDropper.cs`, 111 linhas, herda de `GClass429`. Declaração: `public class BotItemDropper : GClass429` (`BotItemDropper.cs:9`), corpo até `:111`.

Realiza o descarte programado de itens do inventário no solo com base em listas de templates permitidos.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!(NextTimeDrop > Time.time) && ItemToDropNext != null)` (`BotItemDropper.cs:93`), `NextTimeDrop = Time.time + 3f;` (`BotItemDropper.cs:98`)
  - Laços: `foreach (string item in array)` (`BotItemDropper.cs:42`), `foreach (Item item in ItemsListCache)` (`BotItemDropper.cs:63`)
  - Alocações: `public List<Item> ItemsListCache = new List<Item>();` (`BotItemDropper.cs:15`), `public HashSet<string> PossibleItemsTIdsToDrop = new HashSet<string>();` (`BotItemDropper.cs:24`), `public List<Item> ItemsToDropCache = new List<Item>();` (`BotItemDropper.cs:27`)
- **Estado:**
  - `POSSIBLE_DROP_ITEM_PERIOD_SEC` (`BotItemDropper.cs:12`): `public const float POSSIBLE_DROP_ITEM_PERIOD_SEC = 3f;` — Pausa de 3 s depois de largar um item: `NextTimeDrop = Time.time + 3f;` (`BotItemDropper.cs:98`)
  - `ItemsListCache` (`BotItemDropper.cs:15`): `public List<Item> ItemsListCache = new List<Item>();` — Buffer temporário reutilizado para coletar itens descartáveis do inventário.
  - `ItemToDropNext` (`BotItemDropper.cs:18`): `public Item ItemToDropNext;` — Referência ao próximo item programado para ser jogado ao solo.
  - `NextTimeDrop` (`BotItemDropper.cs:21`): `public float NextTimeDrop;` — Timestamp que impõe o intervalo mínimo entre operações sucessivas de drop.
  - `PossibleItemsTIdsToDrop` (`BotItemDropper.cs:24`): `public HashSet<string> PossibleItemsTIdsToDrop = new HashSet<string>();` — Conjunto de Template IDs configurados como permitidos para descarte.
  - `ItemsToDropCache` (`BotItemDropper.cs:27`): `public List<Item> ItemsToDropCache = new List<Item>();` — Lista em cache dos itens elegíveis encontrados no inventário.
  - `OnItemDrop` (`BotItemDropper.cs:29`): `public event Action<Item> OnItemDrop;` — Evento emitido quando um item é jogado no chão com sucesso.
- **Métodos:**
  - `BotItemDropper` (`BotItemDropper.cs:31`): `public BotItemDropper(BotOwner owner)` — Construtor que vincula o subsistema ao proprietário BotOwner.
  - `Activate` (`BotItemDropper.cs:36`): `public void Activate()` — Carrega templates permitidos lendo `string iTEMS_TO_DROP = BotOwner_0.Settings.FileSettings.Patrol.ITEMS_TO_DROP;` (`BotItemDropper.cs:38`). chamadores (il-index): `EFT.BotOwner::method_10`
  - `RefreshItemToDrop` (`BotItemDropper.cs:49`): `public void RefreshItemToDrop()` — Atualiza o candidato a drop limpando `ItemToDropNext = null;` (`BotItemDropper.cs:53`). chamadores (il-index): `DropItemAndHealReservWay::ManualUpdate`, `DropItemReservWay::ManualUpdate`, `GClass291::ManualUpdate`
  - `SetItemToDropNext` (`BotItemDropper.cs:78`): `public void SetItemToDropNext(Item item)` — Define o item de descarte diretamente através de `ItemToDropNext = item;` (`BotItemDropper.cs:80`). chamadores (il-index (sobrecargas com o mesmo nº de parâmetros somadas)): `BotRandomPlanItemDropper::method_0`, `GClass192::method_1`, `GClass440::method_0`, `BotPlanDropItem::method_1`
  - `SetItemToDropNext` (`BotItemDropper.cs:83`): `public void SetItemToDropNext(string itemId)` — Localiza item por ID limpando `ItemsListCache.Clear();` (`BotItemDropper.cs:85`). chamadores (il-index (sobrecargas com o mesmo nº de parâmetros somadas)): `BotRandomPlanItemDropper::method_0`, `GClass192::method_1`, `GClass440::method_0`, `BotPlanDropItem::method_1`
  - `TryDoDrop` (`BotItemDropper.cs:91`): `public void TryDoDrop()` — Tenta soltar o item com `Item itemToDropNext = ItemToDropNext;` (`BotItemDropper.cs:95`). chamadores (il-index): `BotPlanDropItem::method_1`, `BotRandomPlanItemDropper::method_0`, `DropItemAndHealReservWay::ManualUpdate`, `DropItemReservWay::ManualUpdate`, `GClass192::method_1`, `GClass291::ManualUpdate`, `GClass440::method_0`
  - `method_0` (`BotItemDropper.cs:107`): `public void method_0(IResult result)` — Callback de conclusão da operação de descarte do item. chamadores (il-index): `BotItemDropper::TryDoDrop` (ponteiro)
- **Para o Cortex:** Substituir por chamada direta ao inventário quando necessário soltar itens.

## `BotItemTaker` — Coleta e saque de itens soltos

`BotItemTaker.cs`, 463 linhas, herda de `GClass429`. Declaração: `public class BotItemTaker : GClass429` (`BotItemTaker.cs:12`), corpo até `:463`.

Executa a busca, aproximação física e recolhimento de itens soltos no chão para o inventário do bot.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!(NextRefreshTime < Time.time))` (`BotItemTaker.cs:194`), `NextRefreshTime = Time.time + 2f;` (`BotItemTaker.cs:198`), `NextRefreshTime = Time.time + 60f;` (`BotItemTaker.cs:218`), `if (TimeToTake < Time.time)` (`BotItemTaker.cs:293`), `if (NextTimeToTake < Time.time)` (`BotItemTaker.cs:313`), `NextTimeToTake = Time.time + 2f;` (`BotItemTaker.cs:316`), `if (Time.time > PrevDirUpdateTime + 2f)` (`BotItemTaker.cs:322`), `TimeToTake = Time.time + 1.5f;` (`BotItemTaker.cs:331`)
  - Inscrições em evento: `instance.OnThrowItem = (BotEventHandler.GDelegate15)Delegate.Combine(instance.OnThrowItem, new BotEventHandler.GDelegate15(method_12));` (`BotItemTaker.cs:155`), `instance.OnTakeItem = (BotEventHandler.GDelegate16)Delegate.Combine(instance.OnTakeItem, new BotEventHandler.GDelegate16(method_3));` (`BotItemTaker.cs:156`), `instance.OnThrowItem = (BotEventHandler.GDelegate15)Delegate.Remove(instance.OnThrowItem, new BotEventHandler.GDelegate15(method_12));` (`BotItemTaker.cs:459`), `instance.OnTakeItem = (BotEventHandler.GDelegate16)Delegate.Remove(instance.OnTakeItem, new BotEventHandler.GDelegate16(method_3));` (`BotItemTaker.cs:460`)
  - Laços: `foreach (LootItem thrownItem in ThrownItems)` (`BotItemTaker.cs:202`), `foreach (MagazineItemClass item in GClass3380.GetAllItemsFromCollection(topLevelCollection).OfType<MagazineItemClass>())` (`BotItemTaker.cs:245`), `while (true)` (`BotItemTaker.cs:267`)
  - Física e navegação: `if (NavMesh.CalculatePath(BotOwner_0.Position, transformPosition, -1, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete)` (`BotItemTaker.cs:359`)
  - Alocações: `public HashSet<LootItem> ThrownItems = new HashSet<LootItem>();` (`BotItemTaker.cs:102`), `public HashSet<LootItem> PreThrownItems = new HashSet<LootItem>();` (`BotItemTaker.cs:105`)
- **Estado:**
  - `DIST_TO_TAKE` (`BotItemTaker.cs:90`): `public const float DIST_TO_TAKE = 1.5f;` — Distância de 1,5 m para pegar o item; é a raiz de `SDIST_TO_TAKE` (2,25 = 1,5 ao quadrado). O `1.5f` como distância não aparece no arquivo (❓)
  - `LOOK_PERIOD` (`BotItemTaker.cs:93`): `public const float LOOK_PERIOD = 1.5f;` — Pausa de 1,5 s antes de pegar o item depois de chegar: `TimeToTake = Time.time + 1.5f;` (`BotItemTaker.cs:331`). O valor coincide com `DIST_TO_TAKE`, então a atribuição é provável, não certa (🔶)
  - `PERIOD_REFRESH_IF_NO_PLACE` (`BotItemTaker.cs:96`): `public const float PERIOD_REFRESH_IF_NO_PLACE = 60f;` — Espera de 60 s para reprocurar item quando o escolhido não cabe no inventário: `NextRefreshTime = Time.time + 60f;` (`BotItemTaker.cs:218`)
  - `SDIST_TO_TAKE` (`BotItemTaker.cs:99`): `public const float SDIST_TO_TAKE = 2.25f;` — Distância quadrática de 2,25 (1,5 m) para considerar que o bot chegou ao item: `IsCome = sqrMagnitude < 2.25f;` (`BotItemTaker.cs:328`)
  - `ThrownItems` (`BotItemTaker.cs:102`): `public HashSet<LootItem> ThrownItems = new HashSet<LootItem>();` — Conjunto de itens no chão que já foram descartados ou rejeitados.
  - `PreThrownItems` (`BotItemTaker.cs:105`): `public HashSet<LootItem> PreThrownItems = new HashSet<LootItem>();` — Conjunto de itens em fila preliminar de descarte.
  - `ItemToTake` (`BotItemTaker.cs:108`): `public LootItem ItemToTake;` — Item físico solto no chão selecionado como alvo atual para coleta.
  - `IsCome` (`BotItemTaker.cs:111`): `public bool IsCome;` — Flag que confirma se o bot chegou na distância de alcance para agarrar o item.
  - `TimeToTake` (`BotItemTaker.cs:114`): `public float TimeToTake;` — Momento planejado para a conclusão da animação de recolhimento do item.
  - `NextTimeToTake` (`BotItemTaker.cs:117`): `public float NextTimeToTake;` — Timestamp mínimo para autorizar uma nova coleta após pegar um item.
  - `NextRefreshTime` (`BotItemTaker.cs:120`): `public float NextRefreshTime;` — Marca de tempo da próxima varredura de `ThrownItems`: `NextRefreshTime = Time.time + 2f;` (`BotItemTaker.cs:198`), ou 60 s quando o item escolhido não cabe no inventário
  - `CanPickUpMeds` (`BotItemTaker.cs:123`): `public bool CanPickUpMeds;` — Permissão do bot para coletar itens médicos e suprimentos do chão.
  - `CanPickUpWeapons` (`BotItemTaker.cs:126`): `public bool CanPickUpWeapons;` — Permissão do bot para coletar armas de fogo soltas no cenário.
  - `Dir` (`BotItemTaker.cs:129`): `public Vector3 Dir;` — Vetor de direção normalizado apontando para a posição do item a ser recolhido.
  - `PrevDirUpdateTime` (`BotItemTaker.cs:132`): `public float PrevDirUpdateTime;` — Horário da última atualização do vetor de direção de aproximação.
  - `DIR_UPDATE_PERIOD` (`BotItemTaker.cs:135`): `public const float DIR_UPDATE_PERIOD = 2f;` — Intervalo de 2 s para recalcular a direção até o item: `if (Time.time > PrevDirUpdateTime + 2f)` (`BotItemTaker.cs:322`)
  - `BotGlobalsMindSettings_0` (`BotItemTaker.cs:137`): `public BotGlobalsMindSettings BotGlobalsMindSettings_0 => BotOwner_0.Settings.FileSettings.Mind;` — Acesso rápido às configurações de inteligência e mente do bot.
  - `OnItemTaken` (`BotItemTaker.cs:139`): `public event Action<Item, IPlayer> OnItemTaken;` — Evento acionado após a conclusão da transferência do item para o inventário.
- **Métodos:**
  - `BotItemTaker` (`BotItemTaker.cs:141`): `public BotItemTaker(BotOwner owner)` — Construtor que associa o coletor ao BotOwner.
  - `Activate` (`BotItemTaker.cs:146`): `public void Activate()` — Inicializa capacidades de coleta configurando `CanPickUpMeds = true;` (`BotItemTaker.cs:150`). chamadores (il-index): `EFT.BotOwner::method_10`
  - `HaveItemToTake` (`BotItemTaker.cs:161`): `public bool HaveItemToTake()` — Valida permissão e item pendente testando `if (!BotGlobalsMindSettings_0.CAN_TAKE_ITEMS)` (`BotItemTaker.cs:163`). chamadores (il-index): `BotItemTaker::ManualUpdate`, `GClass132::EndTakeItem`, `GClass132::GetDecision`, `GClass132::ShallUseNow`, `GClass86::GetDecision`, `GClass89::EndDoGiftChristmasEvent`, `GClass89::GetDecision`, `GClass89::ShallUseNow`
  - `ManualUpdate` (`BotItemTaker.cs:174`): `public void ManualUpdate()` — Ciclo de atualização de coleta acionando `method_4();` (`BotItemTaker.cs:180`). chamadores (il-index): `GClass265::UpdateNodeByBrain`, `GClass292::UpdateNodeByBrain`
  - `RefreshClosestItems` (`BotItemTaker.cs:192`): `public void RefreshClosestItems()` — Varre itens no raio agendando próxima varredura via `NextRefreshTime = Time.time + 2f;` (`BotItemTaker.cs:198`). chamadores (il-index): `BotItemTaker::ManualUpdate`, `BotItemTaker::method_3`, `GClass132::ShallUseNow`, `GClass86::GetDecision`
  - `method_0` (`BotItemTaker.cs:222`): `public ItemAddress method_0(Item item)` — Procura espaço de inventário usando `InventoryController inventoryController = BotOwner_0.GetPlayer.InventoryController;` (`BotItemTaker.cs:224`). chamadores (il-index): `BotItemTaker::RefreshClosestItems`, `BotItemTaker::method_9`
  - `method_1` (`BotItemTaker.cs:233`): `public void method_1(Player owner, IRaiseEvents possibleAction, Item rootItem, IPlayer lootItemLastOwner)` — Realiza a checagem estrita de carregador via `owner.InventoryController.StrictCheckMagazine(magazine, status: false);` (`BotItemTaker.cs:241`). chamadores (il-index): `BotItemTaker::method_10`, `BotItemTaker::method_9`
  - `method_2` (`BotItemTaker.cs:264`): `public bool method_2(LootItem throwedItem)` — Verifica se item jogado é válido inicializando contagem com `int num = 0;` (`BotItemTaker.cs:266`). chamadores (il-index): `BotItemTaker::RefreshClosestItems`
  - `method_3` (`BotItemTaker.cs:284`): `public void method_3(LootItem item)` — Marca item como descartado adicionando a `PreThrownItems.Remove(item);` (`BotItemTaker.cs:286`). chamadores (il-index): `BotItemTaker::Activate` (ponteiro), `BotItemTaker::Dispose` (ponteiro)
  - `method_4` (`BotItemTaker.cs:291`): `public void method_4()` — Processa aproximação física e pega o item chamando `method_5(ItemToTake);` (`BotItemTaker.cs:295`). chamadores (il-index): `BotItemTaker::ManualUpdate`
  - `method_5` (`BotItemTaker.cs:311`): `public void method_5(LootItem itemToTake)` — Inicia a transferência do item ao solo chamando `method_9(itemToTake);` (`BotItemTaker.cs:315`). chamadores (il-index): `BotItemTaker::method_4`
  - `method_6` (`BotItemTaker.cs:320`): `public void method_6(Vector3 position)` — Calcula direção de aproximação determinando `Dir = position - BotOwner_0.Position;` (`BotItemTaker.cs:324`). chamadores (il-index): `BotItemTaker::ManualUpdate`
  - `method_7` (`BotItemTaker.cs:350`): `public void method_7(LootItem item)` — Tira o item de `ThrownItems` e zera `ItemToTake`: `ThrownItems.Remove(item);` (`BotItemTaker.cs:352`) e `ItemToTake = null;` (`BotItemTaker.cs:353`). chamadores (il-index): `BotItemTaker::method_6` ×3
  - `method_8` (`BotItemTaker.cs:356`): `public bool method_8(Vector3 transformPosition)` — Valida navegabilidade até o item instanciando `NavMeshPath navMeshPath = new NavMeshPath();` (`BotItemTaker.cs:358`). chamadores (il-index): `BotItemTaker::RefreshClosestItems`
  - `method_9` (`BotItemTaker.cs:366`): `public void method_9(LootItem item)` — Transfere o item para o inventário obtendo `Item rootItem = item.ItemOwner.RootItem;` (`BotItemTaker.cs:368`). chamadores (il-index): `BotItemTaker::method_5`
  - `method_10` (`BotItemTaker.cs:397`): `public bool method_10(EquipmentSlot slot, LootItem item)` — Tenta alocar item em slot específico inspecionando `Item rootItem = item.ItemOwner.RootItem;` (`BotItemTaker.cs:399`). chamadores (il-index): `BotItemTaker::method_9` ×2
  - `method_11` (`BotItemTaker.cs:421`): `public bool method_11(LootItem thrownItem)` — Checa se item já foi descartado ou manipulado. chamadores (il-index): `BotItemTaker::RefreshClosestItems`
  - `method_12` (`BotItemTaker.cs:427`): `public void method_12(LootItem item)` — Inspeciona tipo de item médico checando `bool num = item.Item is MedsItemClass;` (`BotItemTaker.cs:433`). chamadores (il-index): `BotItemTaker::Activate` (ponteiro), `BotItemTaker::Dispose` (ponteiro)
  - `Dispose` (`BotItemTaker.cs:453`): `public void Dispose()` — Desinscreve eventos e limpa o mundo obtendo `GameWorld instance = Singleton<GameWorld>.Instance;` (`BotItemTaker.cs:455`). chamadores (il-index): `EFT.BotOwner::Dispose`
- **Para o Cortex:** Substituir pela integração leve com o LootingBots ou desativar em bots comuns.

### `Class264` (aninhada em `BotItemTaker`) — Transação de verificação de carregador

`BotItemTaker.cs`, 463 linhas. Declaração: `public class Class264` (`BotItemTaker.cs:15`), corpo até `:67`.

Closure de transação de inventário utilizada pelo `BotItemTaker` para verificar e transferir itens e carregadores.

- **Criação:** construtor chamado por (il-index): `BotItemTaker::method_1`
- **Fatos copiados do código (não editar):**
  - Laços: `foreach (MagazineItemClass item in GClass3380.GetAllItemsFromCollection(topLevelCollection).OfType<MagazineItemClass>())` (`BotItemTaker.cs:41`)
- **Estado:**
  - `possibleAction` (`BotItemTaker.cs:17`): `public IRaiseEvents possibleAction;` — Interface disparadora de eventos da ação de inventário.
  - `lootItemLastOwner` (`BotItemTaker.cs:19`): `public IPlayer lootItemLastOwner;` — Último jogador dono do item recolhido.
  - `owner` (`BotItemTaker.cs:21`): `public Player owner;` — Referência ao jogador que está executando a coleta.
  - `rootItem` (`BotItemTaker.cs:23`): `public Item rootItem;` — Item raiz sendo manipulado e transferido para o inventário.
  - `botItemTaker_0` (`BotItemTaker.cs:25`): `public BotItemTaker botItemTaker_0;` — Referência à instância externa de BotItemTaker.
  - `callback_0` (`BotItemTaker.cs:27`): `public Callback callback_0;` — Callback invocado ao término da transação de inventário.
- **Métodos:**
  - `method_0` (`BotItemTaker.cs:29`): `public void method_0()` — Conclui a coleta de um item: se o último dono do item não é o bot, confere os carregadores com `owner.InventoryController.StrictCheckMagazine(magazine, status: false);` (`BotItemTaker.cs:37`) e roda a transação de pegar o item (`BotItemTaker.cs:47`). chamadores (il-index): `BotItemTaker::method_1` (ponteiro)
  - `method_1` (`BotItemTaker.cs:58`): `public void method_1(IResult result)` — Finaliza transação atualizando visão via `owner.UpdateInteractionCast();` (`BotItemTaker.cs:62`). chamadores (il-index): `BotItemTaker/Class264::method_0` (ponteiro)
- **Para o Cortex:** Eliminado com a substituição do coletor vanilla.

### `Class265` (aninhada em `BotItemTaker`) — Remoção temporária de fila de descarte

`BotItemTaker.cs`, 463 linhas. Declaração: `public class Class265` (`BotItemTaker.cs:70`), corpo até `:87`.

Closure auxiliar de remoção temporária de itens da fila de descarte do `BotItemTaker`.

- **Criação:** construtor chamado por (il-index): `BotItemTaker::method_12`
- **Estado:**
  - `botItemTaker_0` (`BotItemTaker.cs:72`): `public BotItemTaker botItemTaker_0;` — Instância hospedeira de BotItemTaker.
  - `item` (`BotItemTaker.cs:74`): `public LootItem item;` — Item de loot manipulado pela closure.
- **Métodos:**
  - `method_0` (`BotItemTaker.cs:76`): `public void method_0()` — Remove item da fila preliminar com `botItemTaker_0.PreThrownItems.Remove(item);` (`BotItemTaker.cs:80`). chamadores (il-index): `BotItemTaker::method_12` (ponteiro)
- **Para o Cortex:** Eliminado com a substituição do coletor vanilla.

## `BotLeaveData` — Despawn e saída autônoma do mapa

`BotLeaveData.cs`, 176 linhas, herda de `GClass429`. Declaração: `public class BotLeaveData : GClass429` (`BotLeaveData.cs:7`), corpo até `:176`.

Controla o abandono de partida e saída autônoma do mapa por bots, calculando rotas seguras e disparando evento de despawn.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!CanLeaveByMyself || WannaLeave || BotOwner_0.Memory.HaveEnemy || Time.time - BotOwner_0.ActivateTime < MinLeaveTime)` (`BotLeaveData.cs:65`)
  - Laços: `foreach (KeyValuePair<IPlayer, EnemyInfo> enemyInfo in BotOwner_0.EnemiesController.EnemyInfos)` (`BotLeaveData.cs:69`), `foreach (KeyValuePair<IPlayer, BotSettingsClass> neutral in BotOwner_0.BotsGroup.Neutrals)` (`BotLeaveData.cs:76`), `while (true)` (`BotLeaveData.cs:84`)
- **Estado:**
  - `PointToLeave` (`BotLeaveData.cs:10`): `public Vector3 PointToLeave;` — Ponto espacial de saída ou extração por onde o bot abandonará a partida.
  - `GotoPeriod` (`BotLeaveData.cs:13`): `public GClass25 GotoPeriod;` — Temporizador com variação para controlar passos do movimento até o ponto de saída.
  - `CheckPeriod` (`BotLeaveData.cs:16`): `public GClass25 CheckPeriod;` — Temporizador que compassar a checagem periódica das condições de saída.
  - `CanLeave` (`BotLeaveData.cs:19`): `public bool CanLeave = true;` — Flag geral que habilita ou desabilita a saída do bot da raid.
  - `CanLeaveByMyself` (`BotLeaveData.cs:22`): `public bool CanLeaveByMyself;` — Permissão do bot para decidir de forma independente quando deve sair.
  - `DistToCanLeave` (`BotLeaveData.cs:25`): `public float DistToCanLeave = 300f;` — Distância mínima permitida em relação a inimigos para autorizar a saída.
  - `MinLeaveTime` (`BotLeaveData.cs:28`): `public float MinLeaveTime = 59940f;` — Tempo mínimo de permanência em raid antes de acionar a lógica de abandono.
  - `WannaLeave` (`BotLeaveData.cs:31`): `public bool WannaLeave { get; set; }` — Indica que a intenção de abandonar a partida foi confirmada.
  - `LeaveComplete` (`BotLeaveData.cs:34`): `public bool LeaveComplete { get; set; }` — Sinaliza que o processo de saída e despawn foi concluído com sucesso.
  - `OnLeave` (`BotLeaveData.cs:36`): `public event Action<BotOwner> OnLeave;` — Evento disparado quando o bot inicia ou executa o abandono do mapa.
- **Métodos:**
  - `BotLeaveData` (`BotLeaveData.cs:38`): `public BotLeaveData(BotOwner owner)` — Construtor que inicializa temporizadores de fuga associados ao BotOwner.
  - `Activate` (`BotLeaveData.cs:43`): `public void Activate(float leaveDist)` — Define a distância de segurança com o valor da zona, `DistToCanLeave = leaveDist;` (`BotLeaveData.cs:45`), cria os temporizadores de 5 s (`GotoPeriod`) e de 10 s (`CheckPeriod`) e decide se o bot pode sair sozinho (`CanLeaveByMyself`). chamadores (il-index): `EFT.BotOwner::method_10`
  - `DoLeaveExternal` (`BotLeaveData.cs:58`): `public void DoLeaveExternal()` — Força a ordem externa de abandono ativando a flag `method_1();` (`BotLeaveData.cs:60`). chamadores (il-index): `ZoneLeaveControllerClass::BotSpawned`, `ZoneLeaveControllerClass::ClearByTypeAll`, `ZoneLeaveControllerClass::ClearForPlaces`, `ZoneLeaveControllerClass::ClearZone`, `ZoneLeaveControllerClass::LeaveAll`
  - `CheckCanLeave` (`BotLeaveData.cs:63`): `public void CheckCanLeave()` — Avalia condições táticas de fuga inicializando `int num = 0;` (`BotLeaveData.cs:83`). chamadores (il-index): `BotLeaveData::Activate` (ponteiro)
  - `UpdateByNode` (`BotLeaveData.cs:103`): `public void UpdateByNode()` — Atualiza o temporizador da rota chamando `GotoPeriod.Update();` (`BotLeaveData.cs:107`). chamadores (il-index): `GClass243::UpdateNodeByBrain`
  - `UpdateFromLayer` (`BotLeaveData.cs:111`): `public void UpdateFromLayer()` — Atualiza temporizador de checagem a partir da camada decisória. chamadores (il-index): `Class103::ShallUseNow`
  - `BlockLeave` (`BotLeaveData.cs:116`): `public void BlockLeave()` — Interrompe ou proíbe a saída do mapa desmarcando `CanLeave = false;` (`BotLeaveData.cs:118`). chamadores (il-index): `BotsForceAttackEvent::BotEventActive`
  - `RemoveFromMap` (`BotLeaveData.cs:121`): `public void RemoveFromMap()` — Despowna a entidade e emite o evento via `this.OnLeave?.Invoke(BotOwner_0);` (`BotLeaveData.cs:123`). chamadores (il-index): `BotLeaveData::method_0`, `EFT.BotSpawner::method_11`, `GClass244::UpdateNodeByBrain`
  - `method_0` (`BotLeaveData.cs:131`): `public void method_0()` — Finaliza o ciclo de saída acionando `RemoveFromMap();` (`BotLeaveData.cs:135`). chamadores (il-index): `BotLeaveData::Activate` (ponteiro)
  - `method_1` (`BotLeaveData.cs:142`): `public void method_1()` — Seleciona ponto de saída no BotZone usando `BotZone botZone = BotOwner_0.BotsGroup.BotZone;` (`BotLeaveData.cs:148`). chamadores (il-index): `BotLeaveData::CheckCanLeave`, `BotLeaveData::DoLeaveExternal`
  - `Dispose` (`BotLeaveData.cs:165`): `public void Dispose()` — Limpa referências e descarta eventos do módulo de abandono. chamadores (il-index): `EFT.BotOwner::Dispose`
  - `method_2` (`BotLeaveData.cs:172`): `public Vector3 method_2(int i)` — Retorna a coordenada de extração por índice da lista de pontos. chamadores (il-index): `BotLeaveData::method_1` (ponteiro)
- **Para o Cortex:** Manter rotina simplificada de abandono de mapa para Scavs ou eventos especiais.

## `BotLootOpener` — Abertura e interação com contêineres

`BotLootOpener.cs`, 53 linhas, herda de `GClass429`. Declaração: `public class BotLootOpener : GClass429` (`BotLootOpener.cs:6`), corpo até `:53`.

Gerencia a aproximação e abertura mecânica de portas e contêineres de loot durante a patrulha.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (TraversingEnd < Time.time)` (`BotLootOpener.cs:45`), `TraversingEnd = Time.time + 2.5f;` (`BotLootOpener.cs:48`)
- **Estado:**
  - `DIR_SIDE_MAX_SQRT` (`BotLootOpener.cs:8`): `public const float DIR_SIDE_MAX_SQRT = 4f;` — Valor 4, que pelo nome é uma distância quadrática (2 m). Sem uso literal em `BotLootOpener.cs`; uso não localizado (❓)
  - `CHECK_RUN_DIST` (`BotLootOpener.cs:11`): `public const float CHECK_RUN_DIST = 27.039997f;` — Valor 27,04, equivalente a 5,2 m ao quadrado. Sem uso literal em `BotLootOpener.cs`; não sei o que checa (❓)
  - `MAX_DIST` (`BotLootOpener.cs:14`): `public const float MAX_DIST = 49f;` — Valor 49, equivalente a 7 m ao quadrado, pelo nome a distância máxima. Sem uso literal no arquivo (❓)
  - `OPEN_DIST` (`BotLootOpener.cs:17`): `public const float OPEN_DIST = 16f;` — Valor 16, equivalente a 4 m ao quadrado, pelo nome a distância para abrir o contêiner. Sem uso literal no arquivo (❓)
  - `CurLoot` (`BotLootOpener.cs:20`): `public LootableContainer CurLoot;` — Contêiner de loot atualmente focado para interação motora.
  - `NextPosibleDoorOpenTime` (`BotLootOpener.cs:23`): `public float NextPosibleDoorOpenTime;` — Timestamp que impede tentativas rápidas repetidas de abertura.
  - `TraversingEnd` (`BotLootOpener.cs:26`): `public float TraversingEnd;` — Timestamp planejado para o término da animação ou travessia de interação.
  - `DeltaTime` (`BotLootOpener.cs:29`): `public float DeltaTime = 12.2f;` — Intervalo padrão em segundos para reavaliação de portas ou caixas.
  - `SearchCloseDoorTime` (`BotLootOpener.cs:32`): `public float SearchCloseDoorTime;` — Horário agendado para procurar e fechar contêineres próximos.
  - `TraversingLink` (`BotLootOpener.cs:35`): `public bool TraversingLink;` — Indica se o bot está atualmente interagindo ou atravessando o link do objeto.
- **Métodos:**
  - `BotLootOpener` (`BotLootOpener.cs:37`): `public BotLootOpener(BotOwner owner)` — Construtor que inicializa o manipulador de portas e contêineres.
  - `Interact` (`BotLootOpener.cs:43`): `public void Interact(LootableContainer door, EInteractionType Etype)` — Interage com o contêiner sinalizando `TraversingLink = true;` (`BotLootOpener.cs:47`). chamadores (il-index): **nenhum**
- **Para o Cortex:** Simplificar interação com contêineres e portas em patrulha sem loops de espera.

## `BotLoyaltyData` — Lealdade e obediência a pedidos

`BotLoyaltyData.cs`, 49 linhas, herda de `GClass429`. Declaração: `public class BotLoyaltyData(BotOwner owner) : GClass429(owner)` (`BotLoyaltyData.cs:5`), corpo até `:49`.

Avalia pedidos de seguimento e ordens de jogadores baseando-se em probabilidades de lealdade e reputação.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `BotOwner_0.BotsGroup.OnAddNeutral += method_0;` (`BotLoyaltyData.cs:12`), `BotOwner_0.BotsGroup.OnAddNeutral -= method_0;` (`BotLoyaltyData.cs:47`)
  - Laços: `foreach (KeyValuePair<IPlayer, BotSettingsClass> neutral in BotOwner_0.BotsGroup.Neutrals)` (`BotLoyaltyData.cs:13`)
  - Alocações: `public Dictionary<IPlayer, bool> ShallApplyFollowRequestByLoyalty = new Dictionary<IPlayer, bool>();` (`BotLoyaltyData.cs:8`)
- **Estado:**
  - `ShallApplyFollowRequestByLoyalty` (`BotLoyaltyData.cs:8`): `public Dictionary<IPlayer, bool> ShallApplyFollowRequestByLoyalty = new Dictionary<IPlayer, bool>();` — Tabela com as decisões de aceitação de pedidos de seguimento calculadas por jogador.
- **Métodos:**
  - `Activate` (`BotLoyaltyData.cs:10`): `public void Activate()` — Inscreve listener de neutros via `BotOwner_0.BotsGroup.OnAddNeutral += method_0;` (`BotLoyaltyData.cs:12`). chamadores (il-index): `EFT.BotOwner::method_10`
  - `CanApply` (`BotLoyaltyData.cs:19`): `public bool CanApply(IPlayer person)` — Avalia obediência conferindo `if (BotOwner_0.Settings.FileSettings.Mind.REACT_ADD_DRUNK_ENEMY)` (`BotLoyaltyData.cs:21`). chamadores (il-index): `GClass592::CanStartExecute`
  - `method_0` (`BotLoyaltyData.cs:32`): `public void method_0(IPlayer neutral)` — Sorteia probabilidade de obediência via `bool value = GClass856.IsTrue100(neutral.Loyalty.ChanceApplyFollowRequest);` (`BotLoyaltyData.cs:36`). chamadores (il-index): `BotLoyaltyData::Activate` (ponteiro), `BotLoyaltyData::Activate`, `BotLoyaltyData::Dispose` (ponteiro)
  - `Dispose` (`BotLoyaltyData.cs:45`): `public void Dispose()` — Cancela a subscrição com `BotOwner_0.BotsGroup.OnAddNeutral -= method_0;` (`BotLoyaltyData.cs:47`). chamadores (il-index): `EFT.BotOwner::Dispose`
- **Para o Cortex:** Manter para validação de ordens de jogadores em bots neutros ou cooperativos.

## `BotMagazineChecker` — Verificação de munição no carregador

`BotMagazineChecker.cs`, 23 linhas, herda de `GClass429`. Declaração: `public class BotMagazineChecker : GClass429` (`BotMagazineChecker.cs:5`), corpo até `:23`.

Realiza inspeções visuais aleatórias no carregador da arma durante patrulhas pacíficas.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (BotOwner_0.Settings.FileSettings.Patrol.CAN_CHECK_MAGAZINE && NextPosibleCheckMagazine < Time.time)` (`BotMagazineChecker.cs:17`), `NextPosibleCheckMagazine = Time.time + GClass856.GreateRandom(BotOwner_0.Settings.FileSettings.Patrol.CHECK_MAGAZIN_PERIOD);` (`BotMagazineChecker.cs:19`)
- **Estado:**
  - `NextPosibleCheckMagazine` (`BotMagazineChecker.cs:8`): `public float NextPosibleCheckMagazine;` — Timestamp que define quando o bot poderá checar novamente o carregador da arma.
- **Métodos:**
  - `BotMagazineChecker` (`BotMagazineChecker.cs:10`): `public BotMagazineChecker(BotOwner owner)` — Construtor que inicializa a rotina de checagem de munição.
  - `ManualUpdate` (`BotMagazineChecker.cs:15`): `public void ManualUpdate()` — Agenda a próxima inspeção com `NextPosibleCheckMagazine = Time.time + GClass856.GreateRandom(BotOwner_0.Settings.FileSettings.Patrol.CHECK_MAGAZIN_PERIOD);` (`BotMagazineChecker.cs:19`). chamadores (il-index): `GClass510::Update`
- **Para o Cortex:** Integrar ao ciclo de recarga de arma do Cortex sem atualizações periódicas autônomas.

## `BotPeaceHardAim` — Mira rígida e foco pacífico

`BotPeaceHardAim.cs`, 133 linhas, herda de `GClass429`. Declaração: `public class BotPeaceHardAim : GClass429` (`BotPeaceHardAim.cs:5`), corpo até `:133`.

Mantém a arma do bot apontada continuamente para um jogador neutro ou companheiro durante interações pacíficas ou vigilância não-hostil. Ativa o estado de visada do `ShootController` sem abrir fogo e agenda a duração do contato através de temporizador aleatório. Desinscreve os delegates caso o alvo morra ou o bot entre em modo de combate ativo.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `AimEndTime = Time.time + GClass856.GreateRandom(7f);` (`BotPeaceHardAim.cs:49`), `if (AimEndTime < Time.time)` (`BotPeaceHardAim.cs:99`)
  - Inscrições em evento: `LookTo.OnIPlayerDeadOrUnspawn -= method_0;` (`BotPeaceHardAim.cs:41`), `LookTo.OnIPlayerDeadOrUnspawn += method_0;` (`BotPeaceHardAim.cs:46`), `LookTo.OnIPlayerDeadOrUnspawn -= method_0;` (`BotPeaceHardAim.cs:62`), `BotOwner_0.Memory.OnPeaceChange += method_1;` (`BotPeaceHardAim.cs:79`), `BotOwner_0.Memory.OnPeaceChange -= method_1;` (`BotPeaceHardAim.cs:126`), `LookTo.OnIPlayerDeadOrUnspawn -= method_0;` (`BotPeaceHardAim.cs:130`)
- **Estado:**
  - `AIM_SDIST_REPLY` (`BotPeaceHardAim.cs:8`): `public const float AIM_SDIST_REPLY = 400f;` — Distância limite ao quadrado (400m²) para aceitar solicitação de mira pacífica.
  - `STANDARD_AIM_PERIOD` (`BotPeaceHardAim.cs:11`): `public const float STANDARD_AIM_PERIOD = 7f;` — Duração padrão em segundos (7s) para sustentação da mira pacífica.
  - `STANDARD_AIM_REQUEST_CHANCE_100` (`BotPeaceHardAim.cs:14`): `public const float STANDARD_AIM_REQUEST_CHANCE_100 = 50f;` — Chance percentual (50%) de atender a um pedido de mira pacífica de companheiro.
  - `Doing` (`BotPeaceHardAim.cs:17`): `public bool Doing;` — Sinalizador booleano indicando se o bot está atualmente executando a mira pacífica.
  - `LookTo` (`BotPeaceHardAim.cs:20`): `public IPlayer LookTo;` — Referência ao jogador alvo para o qual a arma permanece apontada.
  - `AimEndTime` (`BotPeaceHardAim.cs:23`): `public float AimEndTime;` — Timestamp indicando o momento agendado para o término da mira pacífica.
- **Métodos:**
  - `BotPeaceHardAim` (`BotPeaceHardAim.cs:25`): `public BotPeaceHardAim(BotOwner owner)` — Construtor que vincula o subsistema ao BotOwner.
  - `StartAim` (`BotPeaceHardAim.cs:30`): `public void StartAim(GClass413 closest)` — Inicia a mira pacífica a partir de dados de interação de par. chamadores (il-index (sobrecargas com o mesmo nº de parâmetros somadas)): `BotFriendChecker::ManualUpdate`, `BotPeaceHardAim::StartAim`, `BotPeaceHardAim::TryAddRequest`
  - `StartAim` (`BotPeaceHardAim.cs:35`): `public void StartAim(IPlayer lookTo)` — Inicia a mira contínua cancelando subscrição anterior via `LookTo.OnIPlayerDeadOrUnspawn -= method_0;` (`BotPeaceHardAim.cs:41`). chamadores (il-index (sobrecargas com o mesmo nº de parâmetros somadas)): `BotFriendChecker::ManualUpdate`, `BotPeaceHardAim::StartAim`, `BotPeaceHardAim::TryAddRequest`
  - `HaveActions` (`BotPeaceHardAim.cs:53`): `public bool HaveActions()` — Informa se há ação de mira em andamento testando `return Doing;` (`BotPeaceHardAim.cs:55`). chamadores (il-index): `GClass133::method_13`, `GClass86::GetDecision`
  - `EndAim` (`BotPeaceHardAim.cs:58`): `public void EndAim()` — Encerra a mira desinscrevendo o evento com `LookTo.OnIPlayerDeadOrUnspawn -= method_0;` (`BotPeaceHardAim.cs:62`). chamadores (il-index): `BotPeaceHardAim::ManualUpdate`, `BotPeaceHardAim::method_0`, `BotPeaceHardAim::method_1`
  - `method_0` (`BotPeaceHardAim.cs:72`): `public void method_0(IPlayer obj)` — Callback acionado quando o alvo de mira morre ou desaparece do mapa. chamadores (il-index): `BotPeaceHardAim::Dispose` (ponteiro), `BotPeaceHardAim::EndAim` (ponteiro), `BotPeaceHardAim::StartAim` ×2 (ponteiro)
  - `Activate` (`BotPeaceHardAim.cs:77`): `public void Activate()` — Ativa o listener de alteração de paz via `BotOwner_0.Memory.OnPeaceChange += method_1;` (`BotPeaceHardAim.cs:79`). chamadores (il-index): `EFT.BotOwner::method_10`
  - `ManualUpdate` (`BotPeaceHardAim.cs:82`): `public void ManualUpdate()` — Executa a sustentação da mira acionando `BotOwner_0.WeaponManager.ShootController.SetAim(value: true);` (`BotPeaceHardAim.cs:88`). chamadores (il-index): `GClass267::UpdateNodeByBrain`
  - `TryAddRequest` (`BotPeaceHardAim.cs:106`): `public void TryAddRequest(IPlayer player)` — Avalia e aceita pedido de mira pacífica chamando `StartAim(player);` (`BotPeaceHardAim.cs:110`). chamadores (il-index): `BotReceiver::method_3`
  - `method_1` (`BotPeaceHardAim.cs:114`): `public void method_1(bool isPeace)` — Interrompe a mira pacífica caso o estado de paz termine conferindo `if (!isPeace)` (`BotPeaceHardAim.cs:116`). chamadores (il-index): `BotPeaceHardAim::Activate` (ponteiro), `BotPeaceHardAim::Dispose` (ponteiro)
  - `Dispose` (`BotPeaceHardAim.cs:122`): `public void Dispose()` — Limpa os eventos desinscrevendo `BotOwner_0.Memory.OnPeaceChange -= method_1;` (`BotPeaceHardAim.cs:126`). chamadores (il-index): `EFT.BotOwner::Dispose`
- **Para o Cortex:** Pode ser desativado ou unificado com o sistema de mira padrão do Cortex para economizar chamadas no `ShootController`.

## `BotPeaceLook` — Olhar e foco pacífico sem mira

`BotPeaceLook.cs`, 104 linhas, herda de `GClass429`. Declaração: `public class BotPeaceLook : GClass429` (`BotPeaceLook.cs:5`), corpo até `:104`.

Direciona a cabeça e a orientação corporal do bot para um alvo pacífico sem levantar a arma de fogo (`SetAim(false)`). Permite que o bot observe companheiros ou neutros que se aproximam sem assumir postura agressiva imediata. Cancela a observação e desinscreve listeners ao detectar hostilidades.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `AimEndTime = Time.time + GClass856.GreateRandom(3f);` (`BotPeaceLook.cs:41`), `if (AimEndTime < Time.time)` (`BotPeaceLook.cs:77`)
  - Inscrições em evento: `BotOwner_0.Memory.OnPeaceChange += method_0;` (`BotPeaceLook.cs:58`), `BotOwner_0.Memory.OnPeaceChange -= method_0;` (`BotPeaceLook.cs:102`)
- **Estado:**
  - `AIM_SDIST_REPLY` (`BotPeaceLook.cs:8`): `public const float AIM_SDIST_REPLY = 400f;` — Distância limite ao quadrado (400m²) para resposta a pedidos de observação pacífica.
  - `STANDARD_LOOK_PERIOD` (`BotPeaceLook.cs:11`): `public const float STANDARD_LOOK_PERIOD = 3f;` — Duração padrão em segundos (7s) para observação pacífica do alvo.
  - `STANDARD_AIM_REQUEST_CHANCE_100` (`BotPeaceLook.cs:14`): `public const float STANDARD_AIM_REQUEST_CHANCE_100 = 50f;` — Chance percentual (50%) de aceitar solicitação de observação de companheiro.
  - `Doing` (`BotPeaceLook.cs:17`): `public bool Doing;` — Sinalizador booleano indicando se o bot está focando ativamente o alvo pacífico.
  - `LookTo` (`BotPeaceLook.cs:20`): `public IPlayer LookTo;` — Jogador neutro ou companheiro para o qual a visão está direcionada.
  - `AimEndTime` (`BotPeaceLook.cs:23`): `public float AimEndTime;` — Timestamp indicando o término do período de observação pacífica.
- **Métodos:**
  - `BotPeaceLook` (`BotPeaceLook.cs:25`): `public BotPeaceLook(BotOwner owner)` — Construtor que registra o subsistema de observação pacífica no BotOwner.
  - `StartLook` (`BotPeaceLook.cs:30`): `public void StartLook(GClass413 closest)` — Inicia a observação pacífica a partir de dados de interação de par. chamadores (il-index (sobrecargas com o mesmo nº de parâmetros somadas)): `BotFriendChecker::ManualUpdate`, `BotPeaceLook::StartLook`, `BotPeaceLook::TryAddRequest`
  - `StartLook` (`BotPeaceLook.cs:35`): `public void StartLook(IPlayer lookTo)` — Inicia foco visual configurando `LookTo = lookTo;` (`BotPeaceLook.cs:39`). chamadores (il-index (sobrecargas com o mesmo nº de parâmetros somadas)): `BotFriendChecker::ManualUpdate`, `BotPeaceLook::StartLook`, `BotPeaceLook::TryAddRequest`
  - `HaveActions` (`BotPeaceLook.cs:45`): `public bool HaveActions()` — Retorna se há observação ativa verificando `return Doing;` (`BotPeaceLook.cs:47`). chamadores (il-index): `GClass133::method_13`, `GClass133::method_16`, `GClass86::GetDecision`
  - `EndAim` (`BotPeaceLook.cs:50`): `public void EndAim()` — Encerra a observação limpando referências e resetando o foco visual. chamadores (il-index): `BotPeaceLook::ManualUpdate`, `BotPeaceLook::method_0`
  - `Activate` (`BotPeaceLook.cs:56`): `public void Activate()` — Ativa o ouvinte de alteração de paz via `BotOwner_0.Memory.OnPeaceChange += method_0;` (`BotPeaceLook.cs:58`). chamadores (il-index): `EFT.BotOwner::method_10`
  - `ManualUpdate` (`BotPeaceLook.cs:61`): `public void ManualUpdate()` — Atualiza o olhar garantindo arma desapontada com `BotOwner_0.WeaponManager.ShootController.SetAim(value: false);` (`BotPeaceLook.cs:67`). chamadores (il-index): `GClass268::UpdateNodeByBrain`
  - `TryAddRequest` (`BotPeaceLook.cs:84`): `public void TryAddRequest(IPlayer player)` — Recebe pedido de observação pacífica chamando `StartLook(player);` (`BotPeaceLook.cs:88`). chamadores (il-index): **nenhum**
  - `method_0` (`BotPeaceLook.cs:92`): `public void method_0(bool isPeace)` — Cancela a observação pacífica se entrar em combate checando `if (!isPeace)` (`BotPeaceLook.cs:94`). chamadores (il-index): `BotPeaceLook::Activate` (ponteiro), `BotPeaceLook::Dispose` (ponteiro)
  - `Dispose` (`BotPeaceLook.cs:100`): `public void Dispose()` — Descarta o subsistema removendo listeners de mudança de estado de paz. chamadores (il-index): **nenhum**
- **Para o Cortex:** Deve ser absorvido pelo controlador central de `Steering` do Cortex, eliminando rotinas de atualização autônomas.

## `BotPeacefulActions` — Ações pacíficas e interações em par

`BotPeacefulActions.cs`, 236 linhas, herda de `GClass429`. Declaração: `public class BotPeacefulActions : GClass429` (`BotPeacefulActions.cs:7`), corpo até `:236`.

Orquestra animações sociais e interações cooperativas em par entre bots durante períodos de calmaria na patrulha. Sorteia gestos da lista configurada, alinha as posições dos envolvidos com pausa de marcha e sincroniza a conclusão dos movimentos. Garante a interrupção imediata das interações pacíficas em caso de combate ou morte do parceiro.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (NextGusture < Time.time)` (`BotPeacefulActions.cs:182`), `NextGusture = Time.time + 5f;` (`BotPeacefulActions.cs:184`)
  - Inscrições em evento: `ActiveData.OnPairDataStops -= method_1;` (`BotPeacefulActions.cs:214`), `ActiveData.OnPairDataStops += method_1;` (`BotPeacefulActions.cs:219`), `ActiveData.OnPairDataStops -= method_1;` (`BotPeacefulActions.cs:227`)
  - Alocações: `public List<EInteraction> List = new List<EInteraction>` (`BotPeacefulActions.cs:30`)
- **Estado:**
  - `STANDART_DELAY` (`BotPeacefulActions.cs:27`): `public const float STANDART_DELAY = 1f;` — Atraso padrão em segundos (1s) entre ações pacíficas consecutivas.
  - `List` (`BotPeacefulActions.cs:30`): `public List<EInteraction> List = new List<EInteraction>` — Lista de gestos e interações sociais permitidas para execução.
  - `NextGusture` (`BotPeacefulActions.cs:41`): `public float NextGusture;` — Timestamp que define o momento para o próximo gesto pacífico.
  - `ActiveData` (`BotPeacefulActions.cs:44`): `public GClass413 ActiveData;` — Dados da ação cooperativa sincronizada em execução pelo par.
  - `LastGesture` (`BotPeacefulActions.cs:47`): `public EInteraction LastGesture = EInteraction.FriendlyGesture;` — Último gesto social realizado pelo bot.
  - `ErrorInited` (`BotPeacefulActions.cs:50`): `public bool ErrorInited;` — Flag indicando se ocorreu erro na inicialização das interações.
  - `BotGlobalPatrolSettings_0` (`BotPeacefulActions.cs:52`): `public BotGlobalPatrolSettings BotGlobalPatrolSettings_0 => BotOwner_0.Settings.FileSettings.Patrol;` — Acesso às configurações globais de patrulha do bot.
  - `OnStartPeacefulMove` (`BotPeacefulActions.cs:54`): `public event Action<GClass413> OnStartPeacefulMove;` — Evento emitido quando o bot inicia um movimento em patrulha pacífica.
- **Métodos:**
  - `BotPeacefulActions` (`BotPeacefulActions.cs:56`): `public BotPeacefulActions(BotOwner owner)` — Construtor que inicializa a lista de gestos sociais e vincula ao BotOwner.
  - `StartDo` (`BotPeacefulActions.cs:61`): `public void StartDo(GClass413 pairData)` — Inicia a execução da ação emparelhada definindo escala `float num = 1f;` (`BotPeacefulActions.cs:63`). chamadores (il-index): `BotFriendChecker::ManualUpdate`
  - `SetActiveAction` (`BotPeacefulActions.cs:142`): `public void SetActiveAction(GClass413 pairData, EInteraction gestus, float delay = -1f)` — Vincula o callback da ação sincronizada instanciando `Class263 CS$<>8__locals10 = new Class263();` (`BotPeacefulActions.cs:144`). chamadores (il-index): `BotPeacefulActions::StartDo` ×2
  - `HaveActions` (`BotPeacefulActions.cs:163`): `public bool HaveActions()` — Verifica se há interação em andamento com `if (ActiveData != null && ActiveData.ActionType != EBotPairActionType.none)` (`BotPeacefulActions.cs:165`). chamadores (il-index): `GClass133::EndPeaceful`, `GClass133::method_13`, `GClass133::method_16`
  - `UpdateAction` (`BotPeacefulActions.cs:172`): `public void UpdateAction()` — Atualiza o estado da ação parando a marcha via `BotOwner_0.StopMove();` (`BotPeacefulActions.cs:178`). chamadores (il-index): `GClass266::UpdateNodeByBrain`
  - `RemovePlayer` (`BotPeacefulActions.cs:198`): `public void RemovePlayer(IPlayer gamePerson)` — Desengaja o parceiro da ação obtendo `IPlayer another = ActiveData.GetAnother(BotOwner_0);` (`BotPeacefulActions.cs:202`). chamadores (il-index): `BotMemoryClass::DeleteInfoAboutEnemy`
  - `method_0` (`BotPeacefulActions.cs:210`): `public void method_0(GClass413 data)` — Cancela subscrição do par chamando `ActiveData.OnPairDataStops -= method_1;` (`BotPeacefulActions.cs:214`). chamadores (il-index): `BotPeacefulActions/Class263::method_0`, `BotPeacefulActions::RemovePlayer`, `BotPeacefulActions::UpdateAction`
  - `method_1` (`BotPeacefulActions.cs:223`): `public void method_1(GClass413 obj)` — Trata a finalização do par desinscrevendo `ActiveData.OnPairDataStops -= method_1;` (`BotPeacefulActions.cs:227`). chamadores (il-index): `BotPeacefulActions::method_0` ×2 (ponteiro), `BotPeacefulActions::method_1` (ponteiro)
  - `Dispose` (`BotPeacefulActions.cs:232`): `public void Dispose()` — Descarta o subsistema limpando referências e cancelando ações em par. chamadores (il-index): `EFT.BotOwner::Dispose`
- **Para o Cortex:** Desativar em raids convencionais para economizar CPU; manter opcionalmente apenas para bots em estado idle ou patrulha pacífica.

### `Class263` (aninhada em `BotPeacefulActions`) — Closure de callback para gesto emparelhado

`BotPeacefulActions.cs`, 236 linhas. Declaração: `public class Class263` (`BotPeacefulActions.cs:10`), corpo até `:24`.

Closure interna gerada pelo compilador que encapsula a referência ao subsistema `BotPeacefulActions`, ao tipo de gesto e aos dados do par. Executa o callback de disparo do gesto motor e limpa as referências da ação.

- **Criação:** construtor chamado por (il-index): `BotPeacefulActions::SetActiveAction`
- **Estado:**
  - `botPeacefulActions_0` (`BotPeacefulActions.cs:12`): `public BotPeacefulActions botPeacefulActions_0;` — Referência ao controlador hospedeiro de ações pacíficas.
  - `gestus` (`BotPeacefulActions.cs:14`): `public EInteraction gestus;` — Gesto de interação a ser executado pelo bot na animação.
  - `pairData` (`BotPeacefulActions.cs:16`): `public GClass413 pairData;` — Dados de emparelhamento da interação pacífica.
- **Métodos:**
  - `method_0` (`BotPeacefulActions.cs:18`): `public void method_0()` — Executa o callback acionando o gesto motor do bot. chamadores (il-index): `BotPeacefulActions::SetActiveAction` (ponteiro), `BotPeacefulActions::SetActiveAction`
- **Para o Cortex:** Eliminado automaticamente com a substituição do `BotPeacefulActions` por máquina de estados do Cortex.

## `BotPersonalStats` — Estatísticas individuais de combate do bot

`BotPersonalStats.cs`, 394 linhas. Declaração: `public class BotPersonalStats` (`BotPersonalStats.cs:8`), corpo até `:394`.

Estatísticas por bot em duas metades. A **telemetria** (dano, abates, tempo em cobertura e em standby) só roda com `IsEnable`, e nada liga essa chave, então no jogo normal não registra nada. A **contagem de tiros por alvo** (`ShootToTarget`) roda sempre e alimenta a mira, que erra de propósito os primeiros tiros num alvo novo (`GetShootByTarget`, §6.3). Não toca `EftStats` nem `LastAggressor`. O `Init` guarda o dono e registra o objeto numa lista estática que nunca é esvaziada (§6.4).

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `LifeTime = Time.time - BornTime;` (`BotPersonalStats.cs:281`), `float num = Time.time - TimeComeToCover;` (`BotPersonalStats.cs:299`), `float num = Time.time - CurStandByTime;` (`BotPersonalStats.cs:351`), `LifeTime = Time.time - BornTime;` (`BotPersonalStats.cs:378`)
  - Inscrições em evento: `TotalDamage += damageInfo.Damage;` (`BotPersonalStats.cs:246`), `TotaTimeInCover += num;` (`BotPersonalStats.cs:300`), `StandByTimes[prevByType] += num;` (`BotPersonalStats.cs:352`)
  - Laços: `while (true)` (`BotPersonalStats.cs:101`), `foreach (BotStandByType value in Enum.GetValues(typeof(BotStandByType)))` (`BotPersonalStats.cs:159`)
  - Alocações: `public static float[] DISTANCES = new float[7] { 13f, 27f, 43f, 60f, 86f, 120f, 160f };` (`BotPersonalStats.cs:27`), `public Dictionary<string, GClass634> targetStats = new Dictionary<string, GClass634>();` (`BotPersonalStats.cs:63`), `public Dictionary<string, GClass634> HitsGain = new Dictionary<string, GClass634>();` (`BotPersonalStats.cs:65`), `public Dictionary<string, GClass627> Frags = new Dictionary<string, GClass627>();` (`BotPersonalStats.cs:67`), `public Dictionary<BotStandByType, float> StandByTimes = new Dictionary<BotStandByType, float>();` (`BotPersonalStats.cs:69`)
- **Estado:**
  - `DIST1` (`BotPersonalStats.cs:10`): `public const float DIST1 = 13f;` — Limite da primeira faixa de distância (13 m) das estatísticas; repete um dos valores de `DISTANCES` (`BotPersonalStats.cs:27`)
  - `DIST2` (`BotPersonalStats.cs:12`): `public const float DIST2 = 27f;` — Limite da segunda faixa de distância (27 m) das estatísticas; repete um dos valores de `DISTANCES` (`BotPersonalStats.cs:27`)
  - `DIST3` (`BotPersonalStats.cs:14`): `public const float DIST3 = 43f;` — Limite da terceira faixa de distância (43 m) das estatísticas; repete um dos valores de `DISTANCES` (`BotPersonalStats.cs:27`)
  - `DIST4` (`BotPersonalStats.cs:16`): `public const float DIST4 = 60f;` — Limite da quarta faixa de distância (60 m) das estatísticas; repete um dos valores de `DISTANCES` (`BotPersonalStats.cs:27`)
  - `DIST5` (`BotPersonalStats.cs:18`): `public const float DIST5 = 86f;` — Limite da quinta faixa de distância (86 m) das estatísticas; repete um dos valores de `DISTANCES` (`BotPersonalStats.cs:27`)
  - `DIST6` (`BotPersonalStats.cs:20`): `public const float DIST6 = 120f;` — Limite da sexta faixa de distância (120 m) das estatísticas; repete um dos valores de `DISTANCES` (`BotPersonalStats.cs:27`)
  - `DIST7` (`BotPersonalStats.cs:22`): `public const float DIST7 = 160f;` — Limite da sétima faixa de distância (160 m) das estatísticas; repete um dos valores de `DISTANCES` (`BotPersonalStats.cs:27`)
  - `NULL_ID` (`BotPersonalStats.cs:25`): `public const string NULL_ID = "Null_id";` — Chave de `targetStats` para tiros sem alvo: `targetStats.Add("Null_id", value);` (`BotPersonalStats.cs:224`)
  - `DISTANCES` (`BotPersonalStats.cs:27`): `public static float[] DISTANCES = new float[7] { 13f, 27f, 43f, 60f, 86f, 120f, 160f };` — Vetor com as sete faixas de distância em metros (13, 27, 43, 60, 86, 120, 160) que `GetIndex` usa para agrupar tiros e acertos
  - `STAT_INDEX` (`BotPersonalStats.cs:29`): `public static int STAT_INDEX = 1;` — Contador estático que numera os arquivos `.botStat`: `STAT_INDEX++;` (`BotPersonalStats.cs:364`). Só sobe quando a gravação roda, o que não acontece no jogo normal
  - `LifeTime` (`BotPersonalStats.cs:31`): `public float LifeTime;` — Tempo de vida do bot em segundos: `LifeTime = Time.time - BornTime;` (`BotPersonalStats.cs:281`). Só é gravado com `IsEnable`
  - `CoverPointsTaken` (`BotPersonalStats.cs:33`): `public int CoverPointsTaken;` — Quantas vezes o bot assumiu uma cobertura: `CoverPointsTaken++;` (`BotPersonalStats.cs:291`)
  - `IsDead` (`BotPersonalStats.cs:35`): `public bool IsDead;` — Marca que o bot morreu: `IsDead = true;` (`BotPersonalStats.cs:280`). Com ela, o `Dispose` não soma mais standby
  - `TotaTimeInCover` (`BotPersonalStats.cs:37`): `public float TotaTimeInCover;` — Soma, em segundos, do tempo passado em cobertura: `TotaTimeInCover += num;` (`BotPersonalStats.cs:300`)
  - `middleGrendaThrowDist` (`BotPersonalStats.cs:39`): `public float middleGrendaThrowDist;` — Média móvel da distância dos arremessos de granada, recalculada a cada arremesso (`BotPersonalStats.cs:267`)
  - `MiddleTimeInCover` (`BotPersonalStats.cs:41`): `public float MiddleTimeInCover;` — Média móvel da duração de cada permanência em cobertura (`BotPersonalStats.cs:301`)
  - `WeaponType` (`BotPersonalStats.cs:43`): `public string WeaponType;` — TemplateId da arma atual do bot: `WeaponType = weapon.TemplateId;` (`BotPersonalStats.cs:183`)
  - `Zone` (`BotPersonalStats.cs:45`): `public string Zone;` — Nome da zona de spawn do bot, recebido no `Init`: `this.Zone = Zone;` (`BotPersonalStats.cs:154`)
  - `MySide` (`BotPersonalStats.cs:47`): `public string MySide;` — Lado do bot em texto: `MySide = owner.Side.ToString();` (`BotPersonalStats.cs:157`)
  - `ProfileId` (`BotPersonalStats.cs:49`): `public string ProfileId;` — ID do perfil do bot: `ProfileId = owner.Profile.Id;` (`BotPersonalStats.cs:127`)
  - `Difficulty` (`BotPersonalStats.cs:51`): `public string Difficulty;` — Dificuldade do bot em texto, ou "not set" quando o perfil não tem configuração (`BotPersonalStats.cs:155`)
  - `TotalDamage` (`BotPersonalStats.cs:53`): `public float TotalDamage;` — Dano total que o bot causou: `TotalDamage += damageInfo.Damage;` (`BotPersonalStats.cs:246`). Só soma com `IsEnable`
  - `BornTime` (`BotPersonalStats.cs:55`): `public float BornTime;` — Momento (`Time.time`) em que o bot foi inicializado: `BornTime = Time.time;` (`BotPersonalStats.cs:158`)
  - `HaveGrenadesStart` (`BotPersonalStats.cs:57`): `public int HaveGrenadesStart;` — Quantas granadas o bot tinha ao ativar: `HaveGrenadesStart = owner.WeaponManager.Grenades.GetGrenadeCount();` (`BotPersonalStats.cs:124`)
  - `GrenadeTrowed` (`BotPersonalStats.cs:59`): `public int GrenadeTrowed;` — Quantas granadas o bot arremessou: `GrenadeTrowed++;` (`BotPersonalStats.cs:263`)
  - `KilledByGrenade` (`BotPersonalStats.cs:61`): `public int KilledByGrenade;` — Contador de mortes do bot por fragmento de granada: `KilledByGrenade++;` (`BotPersonalStats.cs:278`)
  - `targetStats` (`BotPersonalStats.cs:63`): `public Dictionary<string, GClass634> targetStats = new Dictionary<string, GClass634>();` — Estatística por alvo (chave: ProfileId do alvo, ou `Null_id`): total de tiros e tiros e acertos por faixa de distância (`GClass634`). É a parte funcional da classe, porque a mira lê o total de tiros (`BotAimingClass.cs:646`)
  - `HitsGain` (`BotPersonalStats.cs:65`): `public Dictionary<string, GClass634> HitsGain = new Dictionary<string, GClass634>();` — Dano que o bot recebeu, por atacante (chave: ProfileId) e por faixa de distância (`BotPersonalStats.cs:316`). Só é preenchido com `IsEnable`
  - `Frags` (`BotPersonalStats.cs:67`): `public Dictionary<string, GClass627> Frags = new Dictionary<string, GClass627>();` — Registro de abates por matador: `Frags.Add(killer, new GClass627(info));` (`BotPersonalStats.cs:233`). Nunca é preenchido, porque `KillTarget` não tem chamador
  - `StandByTimes` (`BotPersonalStats.cs:69`): `public Dictionary<BotStandByType, float> StandByTimes = new Dictionary<BotStandByType, float>();` — Tempo acumulado em cada estado de standby: `StandByTimes[prevByType] += num;` (`BotPersonalStats.cs:352`). O `Init` cria todos os estados com 0 (`BotPersonalStats.cs:159`)
  - `gainSightStats` (`BotPersonalStats.cs:71`): `public GClass631 gainSightStats = new GClass631();` — Estatística de ganho de visão (distância e visibilidade), alimentada por `AddGetVision` (`BotPersonalStats.cs:334`)
  - `AimingStats` (`BotPersonalStats.cs:73`): `public GClass625 AimingStats = new GClass625();` — Estatística de mira (distância e tempo), alimentada por `Aim` (`BotPersonalStats.cs:343`)
  - `TimeComeToCover` (`BotPersonalStats.cs:76`): `public float TimeComeToCover;` — Momento (`Time.time`) em que o bot assumiu a cobertura atual: `TimeComeToCover = Time.time;` (`BotPersonalStats.cs:290`)
  - `Owner` (`BotPersonalStats.cs:79`): `public BotOwner Owner;` — O `BotOwner` dono, guardado no `Init`: `Owner = owner;` (`BotPersonalStats.cs:125`). Nunca é zerado, o que prende o bot pela lista estática (§6.4)
  - `IsWritten` (`BotPersonalStats.cs:82`): `public bool IsWritten;` — Marca que o arquivo `.botStat` já foi gravado: `IsWritten = true;` (`BotPersonalStats.cs:361`)
  - `CurStandByTime` (`BotPersonalStats.cs:85`): `public float CurStandByTime;` — Momento (`Time.time`) em que o estado de standby atual começou: `CurStandByTime = Time.time;` (`BotPersonalStats.cs:353`)
  - `WildType` (`BotPersonalStats.cs:87`): `public string WildType;` — Papel do bot em texto (`settings.Role.ToString()`), ou "Unknown_Role_Profile.Info.Settings_is_null" (`BotPersonalStats.cs:143`, `BotPersonalStats.cs:150`)
  - `IsEnable_1` (`BotPersonalStats.cs:90`): `public bool IsEnable_1;` — Chave que liga o registro de estatísticas; no jogo normal fica sempre falsa, porque `GClass628.Enable` não tem chamador (§6.3)
  - `IsEnable` (`BotPersonalStats.cs:92`): `public bool IsEnable => IsEnable_1;` — Propriedade pública que expõe o estado ativo da coleta estatística.
  - `OnKillTarget` (`BotPersonalStats.cs:94`): `public event Action<string, DamageInfoStruct> OnKillTarget;` — Evento disparado só em `KillTarget`, que não tem chamador; os dois inscritos (`GClass170`, `GClass171`) nunca recebem nada dele
  - `OnHitTarget` (`BotPersonalStats.cs:96`): `public event Action<IPlayer, DamageInfoStruct, EBodyPart> OnHitTarget;` — Evento disparado em `HitTarget` antes da trava `IsEnable`, então funciona mesmo com a telemetria desligada (`BotPersonalStats.cs:239`)
- **Métodos:**
  - `GetIndex` (`BotPersonalStats.cs:98`): `public static int GetIndex(float d)` — Devolve a faixa de distância de `d` (0 a 6): percorre `DISTANCES` e para na primeira faixa que `d` não alcança, `if (!(d >= DISTANCES[num]))` (`BotPersonalStats.cs:105`). Acima de 160 m devolve a última: `return DISTANCES.Length - 1;` (`BotPersonalStats.cs:112`). chamadores (il-index): `GClass625::AddAim`, `GClass631::AddGainSIght`, `GClass634::AddDistHit`, `GClass634::AddDistShot`
  - `Init` (`BotPersonalStats.cs:117`): `public void Init(BotOwner owner, string Zone)` — Guarda o dono: `Owner = owner;` (`BotPersonalStats.cs:125`), e registra o objeto na lista estática: `GClass628.AddBot(this);` (`BotPersonalStats.cs:126`), que nunca é esvaziada (§6.4). A linha `IsEnable_1 = false;` (`BotPersonalStats.cs:121`) só vale quando `owner` é nulo. chamadores (il-index): `EFT.BotOwner::method_10`
  - `Enable` (`BotPersonalStats.cs:165`): `public void Enable(bool val = true)` — Liga ou desliga `IsEnable_1`: `IsEnable_1 = val;` (`BotPersonalStats.cs:172`). Com `val` verdadeiro e sem `Owner`, só registra erro. Só `GClass628.AddBot` o chama, passando `Bool_0`, que é sempre falso. chamadores (il-index): `GClass628::AddBot`
  - `SetWeapon` (`BotPersonalStats.cs:179`): `public void SetWeapon(Weapon weapon)` — Atualiza a arma atual registrando `WeaponType = weapon.TemplateId;` (`BotPersonalStats.cs:183`). chamadores (il-index): `BotPersonalStats::Enable`, `BotWeaponManager::method_4`
  - `GetShootByTarget` (`BotPersonalStats.cs:187`): `public int GetShootByTarget(EnemyInfo person)` — Devolve quantos tiros o bot já deu neste alvo, `return value.TotalShots;` (`BotPersonalStats.cs:191`), ou 0. Não depende de `IsEnable`. A mira usa isso para errar de propósito os primeiros tiros: `int shootByTarget = BotOwner_0.BotPersonalStats.GetShootByTarget(goalEnemy);` (`BotAimingClass.cs:646`). chamadores (il-index): `BotAimingClass::method_9`, `GClass605::method_9`
  - `ShootToTarget` (`BotPersonalStats.cs:196`): `public void ShootToTarget(EnemyInfo person, Vector3? pos = null)` — Conta o tiro por alvo, **sem depender de `IsEnable`**: `value.AddDistShot(magnitude);` (`BotPersonalStats.cs:204`) soma ao total de tiros do alvo na faixa de distância; tiros sem alvo vão para a chave `Null_id` (`BotPersonalStats.cs:224`). Também chama `Owner.Loyalty.MarkAsAggressor(person.Person);` (`BotPersonalStats.cs:212`), cujo corpo é vazio. chamadores (il-index): `ShootData::ShootDoneWeapon`
  - `KillTarget` (`BotPersonalStats.cs:228`): `public void KillTarget(string killer, DamageInfoStruct info)` — Dispara `OnKillTarget` e, com `IsEnable`, registra o abate: `Frags.Add(killer, new GClass627(info));` (`BotPersonalStats.cs:233`). Não tem chamador, então nada disso acontece. chamadores (il-index): **nenhum**
  - `HitTarget` (`BotPersonalStats.cs:237`): `public void HitTarget(IPlayer person, DamageInfoStruct damageInfo, EBodyPart bodyPart)` — Dispara `OnHitTarget` mesmo com a telemetria desligada: `this.OnHitTarget?.Invoke(person, damageInfo, bodyPart);` (`BotPersonalStats.cs:239`). O resto (somar `TotalDamage` e registrar o acerto em `targetStats`) só roda com `IsEnable`. chamadores (il-index): `EFT.Player::method_94`
  - `GrendateThrow` (`BotPersonalStats.cs:259`): `public void GrendateThrow(Vector3? trg)` — Registra lançamento de granada incrementando `GrenadeTrowed++;` (`BotPersonalStats.cs:263`). chamadores (il-index): `BotGrenadeController::DoThrow`
  - `Death` (`BotPersonalStats.cs:272`): `public void Death(EDamageType damageType)` — Com `IsEnable`, marca `IsDead = true;` (`BotPersonalStats.cs:280`), grava o `LifeTime` e conta `KilledByGrenade` quando o dano foi fragmento de granada (`BotPersonalStats.cs:276`). chamadores (il-index): `EFT.BotOwner::method_6`
  - `CoverTaken` (`BotPersonalStats.cs:286`): `public void CoverTaken()` — Registra momento de abrigo com `TimeComeToCover = Time.time;` (`BotPersonalStats.cs:290`). chamadores (il-index): `BotCurrentCoverInfoClass::ComeToCover`
  - `LeaveCover` (`BotPersonalStats.cs:295`): `public void LeaveCover()` — Calcula tempo em cobertura via `float num = Time.time - TimeComeToCover;` (`BotPersonalStats.cs:299`). chamadores (il-index): `BotMemoryClass::set_IsInCover`
  - `GetHit` (`BotPersonalStats.cs:305`): `public void GetHit(DamageInfoStruct damageInfo, EBodyPart bodyType)` — Registra dano sofrido capturando coordenada com `Vector3 position = damageInfo.Player.iPlayer.Transform.position;` (`BotPersonalStats.cs:313`). chamadores (il-index): `EFT.BotOwner::method_9`
  - `AddGetVision` (`BotPersonalStats.cs:330`): `public void AddGetVision(float distanceToEnemy, float visibilityK)` — Registra aquisição de visão chamando `gainSightStats.AddGainSIght(distanceToEnemy, visibilityK);` (`BotPersonalStats.cs:334`). chamadores (il-index): `EnemyInfo::SetVisible`
  - `Aim` (`BotPersonalStats.cs:338`): `public void Aim(Vector3 to, float time)` — Registra início de visada calculando vetor `float magnitude = (Owner.Transform.position - to).magnitude;` (`BotPersonalStats.cs:342`). chamadores (il-index): `BotAimingClass::set_Status`, `GClass605::set_Status`
  - `SetStandByState` (`BotPersonalStats.cs:347`): `public void SetStandByState(BotStandByType prevByType)` — Calcula tempo em standby medindo `float num = Time.time - CurStandByTime;` (`BotPersonalStats.cs:351`). chamadores (il-index): `BotPersonalStats::Death`, `BotPersonalStats::Dispose`, `BotStandBy::set_StandByType`
  - `method_0` (`BotPersonalStats.cs:357`): `public void method_0()` — Grava o objeto como JSON em `<Id><STAT_INDEX>.botStat`: `File.WriteAllText(path, contents);` (`BotPersonalStats.cs:365`), uma vez (`IsWritten`) e só com `IsEnable`. Não tem chamador. chamadores (il-index): **nenhum**
  - `Dispose` (`BotPersonalStats.cs:369`): `public void Dispose()` — Com `IsEnable` e o bot vivo, fecha o tempo de standby e calcula o `LifeTime = Time.time - BornTime;` (`BotPersonalStats.cs:378`). Não desinscreve nada nem zera `Owner`. Com a telemetria desligada, que é o normal, sai na primeira linha: `if (!IsEnable || IsDead)` (`BotPersonalStats.cs:371`). chamadores (il-index): `EFT.BotOwner::Dispose`
- **Para o Cortex:** Desabilitar completamente em produção para economizar ciclos de CPU e alocações de telemetria desnecessárias.

## `BotPlanDropItem` — Planejamento de descarte de item

`BotPlanDropItem.cs`, 139 linhas, herda de `GClass429`. Declaração: `public class BotPlanDropItem : GClass429` (`BotPlanDropItem.cs:8`), corpo até `:139`.

Coordena o planejamento e a localização espacial no chão para que o bot descarte itens específicos transportados em seu inventário. Avalia a disponibilidade de espaço navegável, posiciona o bot no local selecionado e invoca o `BotItemDropper` para realizar o drop. Garante a interrupção da movimentação durante a operação de descarregamento.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (NextPossibleDropTime < Time.time)` (`BotPlanDropItem.cs:83`), `if (Time.time - ComeTime < 3f)` (`BotPlanDropItem.cs:96`), `if (PeriodGo < Time.time)` (`BotPlanDropItem.cs:115`), `PeriodGo = Time.time + 5f;` (`BotPlanDropItem.cs:117`), `if (BotOwner_0.ExternalItemsController.HaveItemsToDrop() && Period < Time.time)` (`BotPlanDropItem.cs:125`), `Period = Time.time + 30f;` (`BotPlanDropItem.cs:127`), `NextPossibleDropTime = Time.time + 30f;` (`BotPlanDropItem.cs:136`)
- **Estado:**
  - `DROP_ITEM_PERIOD` (`BotPlanDropItem.cs:25`): `public const float DROP_ITEM_PERIOD = 30f;` — Pausa de 30 s depois de largar um item: `NextPossibleDropTime = Time.time + 30f;` (`BotPlanDropItem.cs:136`)
  - `FIND_ITEM_PERIOD` (`BotPlanDropItem.cs:28`): `public const float FIND_ITEM_PERIOD = 30f;` — Pausa de 30 s entre sorteios de item para largar: `Period = Time.time + 30f;` (`BotPlanDropItem.cs:127`). O 30 aparece nas duas pausas, então a atribuição é pelo nome
  - `Period` (`BotPlanDropItem.cs:31`): `public float Period;` — Marca de tempo até a qual o bot não sorteia outro item para largar: `Period = Time.time + 30f;` (`BotPlanDropItem.cs:127`)
  - `PeriodGo` (`BotPlanDropItem.cs:34`): `public float PeriodGo;` — Marca de tempo da próxima ordem de ir ao ponto de descarte, a cada 5 s: `PeriodGo = Time.time + 5f;` (`BotPlanDropItem.cs:117`)
  - `PointToDrop` (`BotPlanDropItem.cs:37`): `public Vector3 PointToDrop;` — Vetor tridimensional com as coordenadas onde o item será solto no piso.
  - `ItemToDrop` (`BotPlanDropItem.cs:41`): `public string ItemToDrop;` — Nome do item sorteado para largar, vindo de `GetRandomItemToDrop` (`BotPlanDropItem.cs:128`); fica nulo depois do descarte
  - `NextPossibleDropTime` (`BotPlanDropItem.cs:44`): `public float NextPossibleDropTime;` — Timestamp mínimo para permitir nova tentativa de drop planejado.
  - `HavePlace` (`BotPlanDropItem.cs:47`): `public bool HavePlace;` — Confirma se foi encontrado ponto válido e navegável no solo para o descarte.
  - `ComeTime` (`BotPlanDropItem.cs:50`): `public float ComeTime;` — Timestamp registrando a chegada física do bot ao local de descarregamento.
- **Métodos:**
  - `BotPlanDropItem` (`BotPlanDropItem.cs:52`): `public BotPlanDropItem(BotOwner owner)` — Construtor que vincula o planejamento de descarte ao BotOwner.
  - `Activate` (`BotPlanDropItem.cs:57`): `public void Activate()` — Escolhe o primeiro lugar do mapa com ponto de descarte, `x is AIPlaceWithPoint` (`BotPlanDropItem.cs:64`), e liga `HavePlace`; sem lugares na lista, deixa `HavePlace` falso. Como pega sempre o primeiro, todos os bots largam no mesmo ponto. chamadores (il-index): `EFT.BotOwner::method_10`
  - `WantDropItem` (`BotPlanDropItem.cs:73`): `public bool WantDropItem()` — Devolve verdadeiro quando há lugar e item sorteado (`if (ItemToDrop != null)` (`BotPlanDropItem.cs:79`)). Se ainda não há item e a pausa passou, tenta sortear um com `method_0` e devolve falso. chamadores (il-index): `GClass132::EndDropItem`, `GClass132::GetDecision`, `GClass132::ShallUseNow`
  - `ManualUpdate` (`BotPlanDropItem.cs:90`): `public void ManualUpdate()` — Leva o bot ao ponto de descarte e larga o item: com o item sorteado, anda até o ponto com `BotOwner_0.GoToPoint(PointToDrop);` (`BotPlanDropItem.cs:118`), reordenando a cada 5 s. A menos de 1 m do ponto, para com `BotOwner_0.StopMove();` (`BotPlanDropItem.cs:110`) e chama `method_1`. Fica parado por 3 s depois de chegar. chamadores (il-index): `GClass264::UpdateNodeByBrain`
  - `method_0` (`BotPlanDropItem.cs:123`): `public void method_0()` — Sorteia o item a largar quando `ExternalItemsController` tem itens e a pausa passou: `ItemToDrop = BotOwner_0.ExternalItemsController.GetRandomItemToDrop();` (`BotPlanDropItem.cs:128`). chamadores (il-index): `BotPlanDropItem::WantDropItem`
  - `method_1` (`BotPlanDropItem.cs:132`): `public void method_1()` — Entrega o item ao dropper e dispara o descarte: `BotOwner_0.ItemDropper.SetItemToDropNext(ItemToDrop);` (`BotPlanDropItem.cs:134`), `ItemToDrop` volta a nulo e a próxima pausa é de 30 s. chamadores (il-index): `BotPlanDropItem::ManualUpdate`
- **Para o Cortex:** Substituir por rotina direta no módulo de inventário do Cortex caso haja necessidade de doação de itens.

### `Class266` (aninhada em `BotPlanDropItem`) — Closure de execução de descarte planejado

`BotPlanDropItem.cs`, 139 linhas. Declaração: `public class Class266` (`BotPlanDropItem.cs:12`), corpo até `:22`.

Closure interna que retém a referência ao item selecionado para descarte e à instância de `BotPlanDropItem`. Dispara a rotina de descarte em tempo de execução.

- **Criação:** construtor chamado por (il-index): `BotPlanDropItem/Class266::.cctor`
- **Estado:**
  - `class266_0` (`BotPlanDropItem.cs:14`): `public static readonly Class266 class266_0 = new Class266();` — Instância única que o compilador gera como cache da lambda `x is AIPlaceWithPoint`
  - `func_0` (`BotPlanDropItem.cs:16`): `public static Func<AIPlaceInfo, bool> func_0;` — Cache do delegado da mesma lambda, gerado pelo compilador; não é um predicado escrito pelo jogo
- **Métodos:**
  - `method_0` (`BotPlanDropItem.cs:18`): `public bool method_0(AIPlaceInfo x)` — Corpo da lambda usada em `Activate`: devolve verdadeiro para lugares do tipo `AIPlaceWithPoint`. chamadores (il-index): `BotPlanDropItem::Activate` (ponteiro)
- **Para o Cortex:** Eliminada com a integração de inventário simplificada do Cortex.

## `BotPlayerFollowData` — Escolta de jogador e líder de grupo

`BotPlayerFollowData.cs`, 235 linhas, herda de `GClass429`. Declaração: `public class BotPlayerFollowData : GClass429` (`BotPlayerFollowData.cs:7`), corpo até `:235`.

Gerencia a escolta aproximada, formação tática e proteção de um jogador designado como líder do grupo ou companheiro. Calcula posições de seguimento com offset tridimensional, comanda sprint de aproximação quando defasado e adiciona automaticamente agressores do líder à lista de inimigos prioritários. Desinscreve todos os eventos ao perder ou remover o líder.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `float num = Time.time - LastPlayerConnectionTime;` (`BotPlayerFollowData.cs:58`), `if (!(NextRefreshGoTo > Time.time))` (`BotPlayerFollowData.cs:61`), `NextRefreshGoTo = Time.time + 4f;` (`BotPlayerFollowData.cs:63`), `if (!(NextRefreshGoTo > Time.time))` (`BotPlayerFollowData.cs:101`), `NextRefreshGoTo = Time.time + 4f;` (`BotPlayerFollowData.cs:103`), `if (!(Time.time - SetSprintTime > 4f))` (`BotPlayerFollowData.cs:192`)
  - Inscrições em evento: `BotOwner_0.Memory.OnAddEnemy += method_2;` (`BotPlayerFollowData.cs:129`), `Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(ToFollow.ProfileId).GetPlayer.BeingHitAction += method_3;` (`BotPlayerFollowData.cs:130`), `ToFollow.HealthController.DiedEvent += method_5;` (`BotPlayerFollowData.cs:131`), `BotOwner_0.BotsGroup.BotGame.BotsController.Bots.OnPlayerRemove += method_0;` (`BotPlayerFollowData.cs:132`), `BotOwner_0.Memory.OnAddEnemy -= method_2;` (`BotPlayerFollowData.cs:162`), `BotOwner_0.Memory.OnAddEnemy -= method_2;` (`BotPlayerFollowData.cs:172`), `Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(ToFollow.ProfileId).GetPlayer.BeingHitAction -= method_3;` (`BotPlayerFollowData.cs:225`), `ToFollow.HealthController.DiedEvent -= method_5;` (`BotPlayerFollowData.cs:226`)
  - Laços: `foreach (IPlayer item in players)` (`BotPlayerFollowData.cs:121`)
- **Estado:**
  - `Offset` (`BotPlayerFollowData.cs:10`): `public Vector3 Offset;` — Offset tridimensional mantido na formação relativa em torno do jogador.
  - `LastPlayerConnectionPlace` (`BotPlayerFollowData.cs:13`): `public Vector3 LastPlayerConnectionPlace;` — Última coordenada espacial registrada de contato com o líder seguido.
  - `LastPlayerConnectionTime` (`BotPlayerFollowData.cs:16`): `public float LastPlayerConnectionTime;` — Timestamp da última comunicação ou sincronização com o jogador líder.
  - `SetSprintTime` (`BotPlayerFollowData.cs:19`): `public float SetSprintTime;` — Horário de ativação da aceleração em corrida para alcançar o líder.
  - `NextRefreshGoTo` (`BotPlayerFollowData.cs:22`): `public float NextRefreshGoTo;` — Timestamp para atualização da rota de deslocamento em direção ao líder.
  - `ToFollow` (`BotPlayerFollowData.cs:25`): `public IPlayer ToFollow;` — Referência ao jogador humano ou bot líder sendo escoltado.
  - `SprintNow` (`BotPlayerFollowData.cs:28`): `public bool SprintNow;` — Flag indicando que o seguidor está atualmente correndo em sprint.
  - `SDIST_NOT_TO_FOLLOW` (`BotPlayerFollowData.cs:31`): `public float SDIST_NOT_TO_FOLLOW = 10000f;` — Distância limite ao quadrado (10000m² = 100m) acima da qual o bot desiste do seguimento imediato.
  - `SDIST_CHECK` (`BotPlayerFollowData.cs:34`): `public float SDIST_CHECK = 25f;` — Distância limite ao quadrado (25m²) para checagem rápida de aproximação.
  - `SDIST_SPRINT` (`BotPlayerFollowData.cs:37`): `public float SDIST_SPRINT = 25f;` — Distância ao quadrado (25m²) para autorizar sprint em direção ao líder.
  - `PERIOD_CHECK` (`BotPlayerFollowData.cs:40`): `public float PERIOD_CHECK = 5.5f;` — Intervalo de checagem periódica em segundos (5.5s) da escolta.
  - `HaveFound` (`BotPlayerFollowData.cs:43`): `public bool HaveFound { get; set; }` — Propriedade indicando que o líder foi encontrado.
  - `HaveToFollow` (`BotPlayerFollowData.cs:45`): `public bool HaveToFollow => ToFollow != null;` — Indica se o bot possui um líder ativo vinculado para escoltar.
  - `FollowGroupId` (`BotPlayerFollowData.cs:47`): `public string FollowGroupId => ToFollow.GroupId;` — Identificador de grupo de seguimento compartilhado com o líder.
- **Métodos:**
  - `BotPlayerFollowData` (`BotPlayerFollowData.cs:49`): `public BotPlayerFollowData(BotOwner owner)` — Construtor que inicializa a escolta associando ao BotOwner.
  - `UpdateFromNode` (`BotPlayerFollowData.cs:54`): `public void UpdateFromNode()` — Computa a posição tática no comboio calculando `Vector3 vector = ToFollow.Position + GClass855.NormalizeFastSelf(ToFollow.LookDirection) * 1f + Offset;` (`BotPlayerFollowData.cs:56`). chamadores (il-index): `GClass204::UpdateNodeByBrain`
  - `SetToFollow` (`BotPlayerFollowData.cs:109`): `public void SetToFollow(IPlayer player)` — Associa seguidor ao novo líder ativando `HaveFound = true;` (`BotPlayerFollowData.cs:115`). chamadores (il-index): `GClass72::method_13`
  - `IsEnoughtDist` (`BotPlayerFollowData.cs:136`): `public bool IsEnoughtDist()` — Valida se a distância atual ao líder é aceitável para escolta. chamadores (il-index): `GClass72::ShallUseNow`
  - `IsFollower` (`BotPlayerFollowData.cs:141`): `public bool IsFollower(IPlayer player)` — Verifica se é seguidor do jogador conferindo `if (!HaveToFollow)` (`BotPlayerFollowData.cs:143`). chamadores (il-index): `BotGroupWarnData::UpdateDistToScavsPlayersAndWarnIntruders`, `BotGroupWarnData::method_10`, `BotsGroup::HaveFollowTarget`
  - `method_0` (`BotPlayerFollowData.cs:150`): `public void method_0(Player person)` — Reage à remoção do líder invocando `method_1(person);` (`BotPlayerFollowData.cs:154`). chamadores (il-index): `BotPlayerFollowData::SetToFollow` (ponteiro)
  - `method_1` (`BotPlayerFollowData.cs:158`): `public void method_1(IPlayer person)` — Desinscreve o listener de inimigos com `BotOwner_0.Memory.OnAddEnemy -= method_2;` (`BotPlayerFollowData.cs:162`). chamadores (il-index): `BotPlayerFollowData::Dispose`, `BotPlayerFollowData::method_0`, `BotPlayerFollowData::method_5`
  - `method_2` (`BotPlayerFollowData.cs:168`): `public void method_2(IPlayer person)` — Cancela escuta de inimigos removendo `BotOwner_0.Memory.OnAddEnemy -= method_2;` (`BotPlayerFollowData.cs:172`). chamadores (il-index): `BotPlayerFollowData::SetToFollow` (ponteiro), `BotPlayerFollowData::method_1` (ponteiro), `BotPlayerFollowData::method_2` (ponteiro)
  - `method_3` (`BotPlayerFollowData.cs:178`): `public void method_3(DamageInfoStruct damageInfo, EBodyPart eBodyPart, float val)` — Hostiliza agressor que atingiu o líder adicionando inimigo via `BotOwner_0.BotsGroup.AddEnemy(damageInfo.Player.iPlayer, EBotEnemyCause.followGetHit);` (`BotPlayerFollowData.cs:182`). chamadores (il-index): `BotPlayerFollowData::SetToFollow` (ponteiro), `BotPlayerFollowData::method_6` (ponteiro)
  - `method_4` (`BotPlayerFollowData.cs:190`): `public void method_4()` — Controla sprint de aproximação registrando `SetSprintTime = Time.time;` (`BotPlayerFollowData.cs:200`). chamadores (il-index): `BotPlayerFollowData::UpdateFromNode`
  - `method_5` (`BotPlayerFollowData.cs:216`): `public void method_5(EDamageType obj)` — Callback de morte ou remoção do líder de esquadrão. chamadores (il-index): `BotPlayerFollowData::SetToFollow` (ponteiro), `BotPlayerFollowData::method_6` (ponteiro)
  - `method_6` (`BotPlayerFollowData.cs:221`): `public void method_6()` — Remove listeners de dano do líder com `Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(ToFollow.ProfileId).GetPlayer.BeingHitAction -= method_3;` (`BotPlayerFollowData.cs:225`). chamadores (il-index): `BotPlayerFollowData::method_1`, `BotPlayerFollowData::method_2`
  - `Dispose` (`BotPlayerFollowData.cs:231`): `public void Dispose()` — Limpa e encerra as subscrições do módulo de escolta de jogadores. chamadores (il-index): `EFT.BotOwner::Dispose`
- **Para o Cortex:** Componente crítico para cooperação e FIKA; manter a estrutura lógica mas substituir o recálculo contínuo por atualizações por evento.

## `BotPriorityAxeTarget` — Priorização de alvos desarmados ou corpo a corpo

`BotPriorityAxeTarget.cs`, 212 linhas, herda de `GClass429`. Declaração: `public class BotPriorityAxeTarget : GClass429` (`BotPriorityAxeTarget.cs:7`), corpo até `:212`.

Implementa a heurística tática para detectar, rastrear e interceptar inimigos que utilizam apenas armas brancas ou machados. Identifica o adversário desarmado mais próximo, calcula pontos de perseguição via NavMesh fora de zonas de perigo e orienta a aproximação agressiva. Evita que bots sejam surpreendidos em combate corpo a corpo.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!BotOwner_0.EnemiesController.CanPursueAxeman || !(NextCheckPeriod < Time.time))` (`BotPriorityAxeTarget.cs:96`), `NextCheckPeriod = Time.time + 2f;` (`BotPriorityAxeTarget.cs:100`), `PossibleRadiusLostTime = Time.time + 15f;` (`BotPriorityAxeTarget.cs:179`), `if (PossibleRadiusLostTime > Time.time)` (`BotPriorityAxeTarget.cs:181`), `if (NextGo < Time.time)` (`BotPriorityAxeTarget.cs:203`), `NextGo = Time.time + 2f;` (`BotPriorityAxeTarget.cs:205`)
  - Laços: `foreach (KeyValuePair<IPlayer, EnemyInfo> enemyInfo in BotOwner_0.EnemiesController.EnemyInfos)` (`BotPriorityAxeTarget.cs:103`), `foreach (KeyValuePair<IPlayer, EnemyInfo> enemyInfo2 in BotOwner_0.EnemiesController.EnemyInfos)` (`BotPriorityAxeTarget.cs:114`)
- **Estado:**
  - `CHECK_PERIOD` (`BotPriorityAxeTarget.cs:28`): `public const float CHECK_PERIOD = 2f;` — Intervalo periódico de 2 segundos para varredura de alvos de machado.
  - `Y_DELTA` (`BotPriorityAxeTarget.cs:31`): `public const float Y_DELTA = 1.5f;` — Diferença máxima de elevação vertical (1.5m) para considerar alvo vulnerável.
  - `NextCheckPeriod` (`BotPriorityAxeTarget.cs:34`): `public float NextCheckPeriod;` — Timestamp que controla a taxa de busca por novos alvos de machado.
  - `NextGo` (`BotPriorityAxeTarget.cs:37`): `public float NextGo;` — Horário planejado para avançar em direção ao alvo desarmado.
  - `RunDist` (`BotPriorityAxeTarget.cs:40`): `public float RunDist;` — Distância de perseguição linear ao alvo.
  - `RunSDist` (`BotPriorityAxeTarget.cs:43`): `public float RunSDist;` — Distância de perseguição ao quadrado ao alvo.
  - `ClosestPoint` (`BotPriorityAxeTarget.cs:46`): `public CustomNavigationPoint ClosestPoint;` — Ponto de navegação selecionado para emboscada ou aproximação do alvo.
  - `ClosestPerson` (`BotPriorityAxeTarget.cs:49`): `public EnemyInfo ClosestPerson;` — Inimigo mais próximo desarmado ou utilizando arma branca.
  - `AllPursuit_1` (`BotPriorityAxeTarget.cs:52`): `public bool AllPursuit_1;` — Flag interna indicando perseguição total ao alvo de machado.
  - `PrevDistPursuit` (`BotPriorityAxeTarget.cs:55`): `public float PrevDistPursuit;` — Distância registrada na última iteração de perseguição.
  - `PossibleRadiusLostTime` (`BotPriorityAxeTarget.cs:58`): `public float PossibleRadiusLostTime;` — Timestamp em que o alvo saiu do raio de perseguição.
  - `HavePointToGo` (`BotPriorityAxeTarget.cs:60`): `public bool HavePointToGo => ClosestPoint != null;` — Confirma se há ponto de navegação válido para deslocamento contra o alvo.
- **Métodos:**
  - `BotPriorityAxeTarget` (`BotPriorityAxeTarget.cs:87`): `public BotPriorityAxeTarget(BotOwner owner)` — Construtor que inicializa a estrutura de priorização corpo a corpo do BotOwner.
  - `FindTarget` (`BotPriorityAxeTarget.cs:94`): `public void FindTarget()` — Varre alvos vulneráveis atualizando `NextCheckPeriod = Time.time + 2f;` (`BotPriorityAxeTarget.cs:100`). chamadores (il-index): `Class105::ShallUseNow`, `GClass133::ShallUseNow`
  - `IsPointInsideDangerZone` (`BotPriorityAxeTarget.cs:156`): `public bool IsPointInsideDangerZone()` — Avalia zona de perigo checando `if (ClosestPoint != null && GClass369.IsPointInsideDangerZone(BotOwner_0, ClosestPoint.BasePosition))` (`BotPriorityAxeTarget.cs:158`). chamadores (il-index): **nenhum**
  - `ManualUpdate` (`BotPriorityAxeTarget.cs:165`): `public void ManualUpdate()` — Atualiza perseguição corpo a corpo durante o ciclo do nó. chamadores (il-index): `GClass246::UpdateNodeByBrain`
  - `IsInPossibleRadius` (`BotPriorityAxeTarget.cs:170`): `public bool IsInPossibleRadius()` — Verifica se o alvo está no raio retornando `bool result;` (`BotPriorityAxeTarget.cs:176`). chamadores (il-index): `Class105::GetDecision`, `Class105::ShallUseNow`, `GClass163::ShallUseNow`, `GClass46::ShallUseNow`
  - `method_0` (`BotPriorityAxeTarget.cs:188`): `public void method_0()` — Calcula distância ao ponto de aproximação com `float sqrMagnitude = (ClosestPoint.Position - BotOwner_0.Position).sqrMagnitude;` (`BotPriorityAxeTarget.cs:194`). chamadores (il-index): `BotPriorityAxeTarget::ManualUpdate`
- **Para o Cortex:** Incorporar a detecção de ameaça corpo a corpo na seleção de alvos do Cortex, eliminando as classes aninhadas e buscas de pontos.

### `Class250` (aninhada em `BotPriorityAxeTarget`) — Predicado de ordenação de pontos para alvo de machado

`BotPriorityAxeTarget.cs`, 212 linhas. Declaração: `public class Class250` (`BotPriorityAxeTarget.cs:10`), corpo até `:25`.

Estrutura auxiliar de ordenação que avalia pontos de navegação calculando a distância relativa até a posição do alvo desarmado. Utilizada pelo `BotPriorityAxeTarget` para escolher a melhor rota de aproximação.

- **Criação:** construtor chamado por (il-index): `BotPriorityAxeTarget::FindTarget`
- **Estado:**
  - `closestPerson` (`BotPriorityAxeTarget.cs:12`): `public EnemyInfo closestPerson;` — Inimigo vulnerável examinado na seleção de pontos de navegação.
- **Métodos:**
  - `method_0` (`BotPriorityAxeTarget.cs:14`): `public bool method_0(GroupPoint point)` — Calcula vetor até o ponto de cobertura via `Vector3 vector = point.Position - closestPerson.CurrPosition;` (`BotPriorityAxeTarget.cs:16`). chamadores (il-index): `BotPriorityAxeTarget::FindTarget` (ponteiro)
- **Para o Cortex:** Eliminado com a simplificação da seleção de alvos do Cortex.

## `BotRandomPlanItemDropper` — Descarte aleatório de itens médicos

`BotRandomPlanItemDropper.cs`, 100 linhas, herda de `GClass429`. Declaração: `public class BotRandomPlanItemDropper(BotOwner owner) : GClass429(owner)` (`BotRandomPlanItemDropper.cs:7`), corpo até `:100`.

Especialização de dropper utilizada por chefes (notadamente Sanitar) para soltar aleatoriamente remédios e suprimentos no chão durante rondas pacíficas. Conecta-se aos eventos de marcha pacífica do bot e sorteia itens médicos de bolsos ou coletes para presentear aliados. Desinscreve listeners de movimento ao ser descartado.

- **Criação:** construtor chamado por (il-index): `BotRandomPlanItemDropper::Create`, `GClass527::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - ActivateTime < 60f || NextTimePossible > Time.time)` (`BotRandomPlanItemDropper.cs:51`), `NextTimePossible = Time.time + 10f;` (`BotRandomPlanItemDropper.cs:55`)
  - Inscrições em evento: `BotOwner_0.PeacefulActions.OnStartPeacefulMove += method_0;` (`BotRandomPlanItemDropper.cs:37`), `BotOwner_0.PeacefulActions.OnStartPeacefulMove -= method_0;` (`BotRandomPlanItemDropper.cs:45`)
  - Laços: `foreach (Item cacheItems in CacheItemsList)` (`BotRandomPlanItemDropper.cs:74`), `foreach (Item item in allItems)` (`BotRandomPlanItemDropper.cs:80`)
  - Alocações: `public List<Item> CacheItemsList = new List<Item>();` (`BotRandomPlanItemDropper.cs:22`)
- **Estado:**
  - `ActivateTime` (`BotRandomPlanItemDropper.cs:10`): `public float ActivateTime;` — Horário em que o dropper foi ativado na partida.
  - `NextTimePossible` (`BotRandomPlanItemDropper.cs:13`): `public float NextTimePossible;` — Timestamp que impõe o intervalo mínimo para novos descartes aleatórios.
  - `NO_DROP_SEC_FROM_START` (`BotRandomPlanItemDropper.cs:16`): `public const float NO_DROP_SEC_FROM_START = 60f;` — Tempo inicial em segundos de raid antes de permitir drops aleatórios.
  - `CHANCE_TO_DROP` (`BotRandomPlanItemDropper.cs:19`): `public const float CHANCE_TO_DROP = 160f;` — Probabilidade percentual de descarregar suprimento durante a marcha.
  - `CacheItemsList` (`BotRandomPlanItemDropper.cs:22`): `public List<Item> CacheItemsList = new List<Item>();` — Buffer de cache para listagem de itens médicos descartáveis.
- **Métodos:**
  - `Create` (`BotRandomPlanItemDropper.cs:24`): `public static BotRandomPlanItemDropper Create(BotOwner owner)` — Fábrica que instancia dropper para chefes checando `if (owner.Profile.Info.Settings.Role == WildSpawnType.bossSanitar)` (`BotRandomPlanItemDropper.cs:26`). chamadores (il-index): `EFT.BotOwner::Create`
  - `Activate` (`BotRandomPlanItemDropper.cs:33`): `public void Activate()` — Inscreve listener de marcha pacífica chamando `BotOwner_0.PeacefulActions.OnStartPeacefulMove += method_0;` (`BotRandomPlanItemDropper.cs:37`). chamadores (il-index): `EFT.BotOwner::method_10`
  - `Dispose` (`BotRandomPlanItemDropper.cs:41`): `public void Dispose()` — Desinscreve ouvinte de marcha com `BotOwner_0.PeacefulActions.OnStartPeacefulMove -= method_0;` (`BotRandomPlanItemDropper.cs:45`). chamadores (il-index): `EFT.BotOwner::Dispose`
  - `method_0` (`BotRandomPlanItemDropper.cs:49`): `public void method_0(GClass413 obj)` — Agenda próxima tentativa marcando `NextTimePossible = Time.time + 10f;` (`BotRandomPlanItemDropper.cs:55`). chamadores (il-index): `BotRandomPlanItemDropper::Activate` (ponteiro), `BotRandomPlanItemDropper::Dispose` (ponteiro)
  - `FindItemToDropToBot` (`BotRandomPlanItemDropper.cs:67`): `public virtual Item FindItemToDropToBot()` — Busca suprimento médico no bolso acessando `Player getPlayer = BotOwner_0.GetPlayer;` (`BotRandomPlanItemDropper.cs:69`). chamadores (il-index): `BotRandomPlanItemDropper::method_0`
- **Para o Cortex:** Preservar apenas para o chefe Sanitar como comportamento customizado isolado.

## `DeadBodyData` — Dados de inspeção de corpo individual

`DeadBodyData.cs`, 76 linhas, herda de `GClass429`. Declaração: `public class DeadBodyData : GClass429` (`DeadBodyData.cs:6`), corpo até `:76`.

Estrutura de dados que armazena temporariamente o estado e as coordenadas do cadáver selecionado para aproximação e inspeção. Gerencia a aproximação física, sinaliza a chegada para o nó de decisão e suporta a realização de tiros de controle preventivos. Aborta o procedimento caso a arma do bot seja disparada.

- **Criação:** construtor chamado por (il-index): `EFT.BotOwner::Create`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `BotOwner_0.ShootData.OnTriggerPressed += method_0;` (`DeadBodyData.cs:20`)
  - Física e navegação: `if (Physics.Raycast(CachePos, Vector3.down, out var hitInfo, 5f))` (`DeadBodyData.cs:43`)
- **Estado:**
  - `TargetDeadBody` (`DeadBodyData.cs:8`): `public GClass386 TargetDeadBody;` — Instância de trabalho do cadáver atualmente examinado pelo bot.
  - `IsNear` (`DeadBodyData.cs:10`): `public bool IsNear;` — Sinalizador booleano indicando proximidade física do corpo.
  - `WillDoControlShoot` (`DeadBodyData.cs:12`): `public bool WillDoControlShoot;` — Indica se o bot efetuará um disparo preventivo de controle no corpo.
  - `CachePos` (`DeadBodyData.cs:15`): `public Vector3 CachePos;` — Posição em cache da coordenada do cadáver no cenário.
- **Métodos:**
  - `DeadBodyData` (`DeadBodyData.cs:17`): `public DeadBodyData(BotOwner owner)` — Construtor que vincula o exame de corpos e subscreve disparos.
  - `EndInspection` (`DeadBodyData.cs:23`): `public void EndInspection()` — Encerra o exame do cadáver liberando referências do alvo. chamadores (il-index): `DeadBodyData::method_0`, `GClass199::method_0`
  - `Come` (`DeadBodyData.cs:29`): `public void Come()` — Registra chegada física ao corpo ativando `IsNear = true;` (`DeadBodyData.cs:31`). chamadores (il-index): `GClass211::method_5`
  - `SetBody` (`DeadBodyData.cs:36`): `public void SetBody(GClass386 body)` — Atribui cadáver alvo resetando proximidade via `IsNear = false;` (`DeadBodyData.cs:40`). chamadores (il-index): `BotMemoryClass::BodyFound`
  - `GetPointToShoot` (`DeadBodyData.cs:50`): `public Vector3 GetPointToShoot()` — Calcula coordenadas de disparo de controle contra o cadáver. chamadores (il-index): `GClass190::UpdateNodeByBrain`
  - `HaveBodyToCheck` (`DeadBodyData.cs:55`): `public bool HaveBodyToCheck()` — Verifica se há cadáver válido registrado para inspeção. chamadores (il-index): `BotMemoryClass::CheckIsPeace`
  - `method_0` (`DeadBodyData.cs:60`): `public void method_0()` — Aborta a inspeção se a arma disparar acionando `EndInspection();` (`DeadBodyData.cs:64`). chamadores (il-index): `DeadBodyData::.ctor` (ponteiro)
  - `method_1` (`DeadBodyData.cs:69`): `public IEnumerator method_1()` — Rotina assíncrona aguardando o quadro com `yield return new WaitForEndOfFrame();` (`DeadBodyData.cs:71`). chamadores (il-index): `DeadBodyData::method_0`
- **Para o Cortex:** Substituir pelo sistema de looting leve do Cortex ou integração direta com o LootingBots.

## 4. Respostas às perguntas do briefing

Resposta do revisor às 6 perguntas do briefing, depois de conferir cada uma no código. Detalhe e provas na §6.

| # | Pergunta | Resposta | Nível | Onde |
|---|---|---|---|---|
| 1 | Frequência de `ManualUpdate`/`Update` | Todos entram por nó ou camada. `BotHealingBySomebody.ManualUpdate` e `BotFollower.Update` não têm chamador | ✅ | §6.1 |
| 2 | Eventos de outros objetos | `BotFollower.cs:171` não tem `-=`; `DeadBodyData.cs:20` é evento do próprio bot (sem problema); `BotPlayerFollowData` remove 3 dos 4 eventos e deixa `OnPlayerRemove`; `BotItemTaker` remove corretamente | ✅ | §6.2 |
| 3 | `BotPersonalStats` e o placar | Não toca `EftStats`, `LastAggressor`, abates nem quests. A telemetria é inerte, mas o contador de tiros por alvo alimenta a mira | ✅ | §6.3 |
| 4 | Estáticos | Achado novo: `GClass628.List_0`, alimentada pelo `BotPersonalStats.Init`, nunca esvaziada | ✅ | §6.4 |
| 5 | Loot vanilla | Custos reais descritos; a comparação com o LootingBots fica para o bloco dele | ✅ custos; ❓ comparação | §6.5 |
| 6 | Seguir o chefe e o jogador | O evento de morte do chefe não tem inscritos; sprint do seguidor de jogador oscila | ✅ fatos; 🔶 oscilação | §6.6 |

## 5. Divergências com os docs do repositório

Nenhuma detectada.

## 6. Achados candidatos e hipóteses

> Reescrita pelo revisor em 2026-10-29. A versão do Gemini tinha citações que não batem com o código e duas conclusões contrárias a ele (ver [Revisão 01 do N12](N12-subsistemas-paz-itens-grupo.review.md)). Níveis: ✅ provado (linha e il-index), 🔶 inferido, ❓ suposição.

### 6.1 Frequência dos `ManualUpdate` e `Update`
- ✅ Chamadores (il-index `callers`, lista completa de cada método):

```
BotDeadBodyWork::ManualUpdate       <- GClass202::UpdateNodeByBrain
BotItemTaker::ManualUpdate          <- GClass265::UpdateNodeByBrain, GClass292::UpdateNodeByBrain
BotPeaceLook::ManualUpdate          <- GClass268::UpdateNodeByBrain
BotEatDrinkData::ManualUpdate       <- GClass261::UpdateNodeByBrain
BotHealAnotherTarget::ManualUpdate  <- GClass196::UpdateNodeByBrain
BotMagazineChecker::ManualUpdate    <- GClass510::Update
BotPeaceHardAim::ManualUpdate       <- GClass267::UpdateNodeByBrain
BotPlanDropItem::ManualUpdate       <- GClass264::UpdateNodeByBrain
BotPriorityAxeTarget::ManualUpdate  <- GClass246::UpdateNodeByBrain
BotHealingBySomebody::ManualUpdate  <- (none)
BotFollower::Update                 <- (none)
```

- ✅ `BotFollower.Update` tem corpo vazio: `public virtual void Update(BotOwner bot)` (`BotFollower.cs:164`). Os dois métodos sem chamador são código sem uso.
- ✅ Um nó chama `UpdateNodeByBrain` todo frame enquanto a decisão dura (N10). Logo, `ManualUpdate` roda por frame só durante a decisão do nó; `BotMagazineChecker` roda dentro da patrulha `GClass510.Update`.
- 🔶 Fora dessas decisões esses subsistemas não são chamados. O custo fora delas é só memória.
- Erros do Gemini nesta pergunta: citou `GClass270` para `BotPlanDropItem` (é `GClass264`), `GClass201` para `BotPriorityAxeTarget` (é `GClass246`), um chamador "nó de espera médica" para `BotHealingBySomebody.ManualUpdate` e "nós de patrulha de escolta" para `BotFollower.Update` (nenhum dos dois existe). Também afirmou "zero CPU e sem qualquer impacto" sem medir; isso fica ❓.

### 6.2 Eventos de outros objetos
- ✅ **`BotFollower` → jogador do chefe, sem remoção.** `BossFindAction` inscreve o seguidor na morte do chefe: `Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(BossToFollow.Player().ProfileId).OnPlayerDead += method_3;` (`BotFollower.cs:171`). O `Dispose` (`BotFollower.cs:246`) descarta a patrulha e, se o chefe está vivo, volta o modo para `PatrolMode.simple` e chama `RemoveFollower`; não toca nessa inscrição. il-index:

```
event EFT.Player::OnPlayerDead
  added but never removed (by handler, ...): 1
    BotFollower::method_3(Player,IPlayer,DamageInfoStruct,EBodyPart)  (added in BotFollower::BossFindAction())
```

  🔶 O `Player` do chefe segura o `BotFollower` de cada seguidor (e, por ele, o `BotOwner`) enquanto o chefe existir, mesmo depois de o seguidor morrer. ❓ Duração real depende de quando o `Player` do chefe é destruído.
- ✅ **`OnBossDead` não tem inscritos.** O `method_3` só faz `this.OnBossDead?.Invoke(player);` (`BotFollower.cs:234`). il-index `events 'BotFollower::OnBossDead'`: `+= add: 0`, `-= remove: 0`. A morte do chefe, por esse caminho, não muda nada.
- ✅ **`DeadBodyData` não vaza.** A inscrição é no `ShootData` do **próprio bot**, no construtor: `BotOwner_0.ShootData.OnTriggerPressed += method_0;` (`DeadBodyData.cs:20`). O il-index marca "adicionado e nunca removido", mas `DeadBodyData` e `ShootData` são criados no mesmo `BotOwner.Create` (il-index `callers` dos dois construtores): emissor e ouvinte nascem e morrem juntos. 🔶 Sem efeito prático.
- ✅ **`BotPlayerFollowData` assina 4 eventos** (`BotPlayerFollowData.cs:129-132`): `Memory.OnAddEnemy`, `BeingHitAction` e `DiedEvent` do jogador seguido, e `Bots.OnPlayerRemove`. Remove 3: `OnAddEnemy` (`BotPlayerFollowData.cs:162`, `:172`), `BeingHitAction` e `DiedEvent` (`BotPlayerFollowData.cs:225-226`). **Não remove** `BotOwner_0.BotsGroup.BotGame.BotsController.Bots.OnPlayerRemove += method_0;` (`BotPlayerFollowData.cs:132`). il-index:

```
event BotsClass::OnPlayerRemove
  added but never removed (by handler, ...): 1
    BotPlayerFollowData::method_0(Player)  (added in BotPlayerFollowData::SetToFollow(IPlayer))
```

  ✅ Quem chama `SetToFollow` é o sinalizador de "IA, siga": `GClass72.cs:30` exige `ammoTemplate.ContainsType(FlareEventType.AIFollowEvent)` e `GClass72.cs:32` chama `SetToFollow`. 🔶 Raro. Cada novo seguimento, depois de terminar o anterior, soma mais uma inscrição na lista global. O `method_0` obsoleto não faz nada quando `HaveFound` é falso. ❓ Retenção por raid não medida.
- ✅ **`BotItemTaker` remove tudo.** Inscreve `GameWorld.OnThrowItem` e `OnTakeItem` com `Delegate.Combine` (`BotItemTaker.cs:155-156`) e remove no `Dispose`: `instance.OnThrowItem = (BotEventHandler.GDelegate15)Delegate.Remove(instance.OnThrowItem, new BotEventHandler.GDelegate15(method_12));` (`BotItemTaker.cs:459`), e o mesmo para `OnTakeItem` (`BotItemTaker.cs:460`). `Delegate.Remove` compara alvo e método, então o delegado novo remove o antigo. O `Dispose` é chamado em `ItemTaker?.Dispose();` (`BotOwner.cs:775`).
- ❓ Esse `ItemTaker?.Dispose()` está num único `try` com outras 20 chamadas (`BotOwner.cs:759-782`); se uma anterior lançar exceção, as seguintes não rodam. Não há prova de que isso aconteça.
- Erro do Gemini: o trecho colado para o `BotItemTaker` (`Action<Item, IPlayer>`, `method_1`) não existe; os delegados reais são os acima.

### 6.3 `BotPersonalStats` e o placar
- ✅ **Não toca placar nem quests.** A classe não menciona `EftStats` nem `LastAggressor` (busca por texto em `BotPersonalStats.cs`: nenhuma ocorrência). Guarda contadores próprios (`TotalDamage`, `KilledByGrenade`, `Frags`, `targetStats`…).
- ✅ **A telemetria fica desligada no jogo normal.** Os métodos que acumulam começam com `if (IsEnable)` ou `if (!IsEnable) return;` (por exemplo `BotPersonalStats.cs:240`, `:359`). A chave `IsEnable_1` só muda em `Enable` e em `Init` (quando `owner == null`). O `Enable` só é chamado por `GClass628.AddBot`, com `Bool_0`, e `GClass628.Enable(bool)`, a única coisa que muda `Bool_0`, não tem chamador em nenhuma DLL indexada. Logo `IsEnable` é sempre falso.
- ✅ O que ela faria se ligada: gravar um arquivo `.botStat` no disco por bot (`if (IsEnable && !IsWritten)` em `BotPersonalStats.cs:359`; `File.WriteAllText(path, contents);` em `BotPersonalStats.cs:365`). `method_0`, quem grava, não tem chamador.
- ✅ `KillTarget` (`BotPersonalStats.cs:228`) não tem chamador; os abates (`Frags`) nunca são registrados. O evento `OnKillTarget` tem 2 inscritos (`GClass170`, `GClass171`) que, portanto, nunca recebem nada dele.
- ✅ **Mas há uma parte funcional, que não depende de `IsEnable`.** `ShootToTarget` (`BotPersonalStats.cs:196`), chamado por `ShootData.ShootDoneWeapon`, soma o total de tiros por alvo: `value.AddDistShot(magnitude);` (`BotPersonalStats.cs:204`). A mira lê esse total: `int shootByTarget = BotOwner_0.BotPersonalStats.GetShootByTarget(goalEnemy);` (`BotAimingClass.cs:646`). Se `shootByTarget < num`, soma o desvio de tiro ruim `BAD_SHOOTS_OFFSET` (`BotAimingClass.cs:698`); o mesmo vale na mira do lança-granadas (`GClass605.cs:630`). Ou seja, os **primeiros tiros num alvo errados de propósito** dependem deste contador (já descrito no N04b).
- ✅ O `ShootToTarget` também chama `Owner.Loyalty.MarkAsAggressor(person.Person);` (`BotPersonalStats.cs:212`), mas o `MarkAsAggressor` tem corpo vazio (`PlayerLoyaltyData.cs:85`).
- 🔶 Para o Cortex: a telemetria pode ser descartada; o contador de tiros por alvo só se a mira própria do Cortex o substituir. Nada disso afeta placar, dogtag nem quest, e continua valendo a regra de não mexer em `LastAggressor` e `EftStats`.
- ✅ **O `Init` tem efeito colateral que importa:** ver §6.4.

### 6.4 Estáticos
- ✅ **`GClass628.List_0`, alimentada pelo `BotPersonalStats.Init`.** `BotPersonalStats.Init` guarda o dono e se registra: `Owner = owner;` (`BotPersonalStats.cs:125`) e `GClass628.AddBot(this);` (`BotPersonalStats.cs:126`). `Init` roda para todo bot (`BotPersonalStats.Init(this, BotsGroup.BotZone.name);`, `BotOwner.cs:967`). O `AddBot` faz `List_0.Add(stat);` (`GClass628.cs:48`) numa lista `public static List<BotPersonalStats> List_0 = new List<BotPersonalStats>();` (`GClass628.cs:9`). il-index `field 'GClass628::List_0'`:

```
  writes (stfld/stsfld): 1   GClass628::.cctor()
  reads  (ldfld/ldsfld): 2   GClass628::AddBot(BotPersonalStats), GClass628::smethod_0()
callers of GClass628::smethod_0()  (none)
```

  Não há `Clear` nem `Remove` em lugar nenhum. O `Dispose` do `BotPersonalStats` sai direto quando `IsEnable` é falso (`BotPersonalStats.cs:369-373`) e nunca zera `Owner`.
  🔶 Todo bot que ativa fica referenciado por uma estática pelo resto da vida do processo (uma lista, um objeto por bot, entre raids). 🔶 Cada `BotPersonalStats` segura o `BotOwner` (e o que `BotOwner.Dispose` não zerou) e seus próprios dicionários (`targetStats` cresce com os alvos em que o bot atirou, mesmo com a telemetria desligada). ❓ Quanto isso pesa por bot não foi medido (ideia: contar `GClass628.List_0.Count` depois de várias raids no headless).
- ✅ **Outros estáticos do bloco, inofensivos:** `BotDeadBodyWork.Class183.class183_0` e `BotPlanDropItem.Class266.class266_0` são o cache de lambda que o compilador gera; `BotPersonalStats.DISTANCES` é um vetor fixo e `STAT_INDEX` só sobe ao gravar o arquivo (não acontece); `BotFollower.Create`, `BotRandomPlanItemDropper.Create`, `BotPersonalStats.GetIndex(float d)` e `BotDeadBodyWork.LookToLoot` são métodos.
- Erro do Gemini: disse que o bloco não acumula nada estático, e descreveu `GetIndex(BotOwner owner)` como "índice baseado no ID do bot". A assinatura real é `GetIndex(float d)` e devolve a faixa de distância (`BotPersonalStats.cs:98-113`).

### 6.5 Looting vanilla
- ✅ **`BotDeadBodyWork.method_4`** (`BotDeadBodyWork.cs:482`) roda no máximo a cada 3 s: `NextCheckBody = Time.time + 3f;` (`BotDeadBodyWork.cs:488`). Escolhe o corpo mais próximo (`GClass369.GetNearEntity`, `BotDeadBodyWork.cs:492`) e o aceita se estiver fora de zona de perigo, na malha, **com caminho** (`BotPathFinderClass.FindPath`, `BotDeadBodyWork.cs:494`), livre e dentro de `DEAD_BODY_SEE_DIST`. Ou seja, no máximo um cálculo de caminho por checagem, e só se os testes anteriores passarem.
- ✅ O arquivo `BotDeadBodyWork.cs` não tem `Physics`, `Raycast` nem `Linecast` (busca por texto: 0). A afirmação do Gemini sobre "raycasts" é falsa.
- ✅ **`BotItemTaker.RefreshClosestItems`** (`BotItemTaker.cs:192`) **não varre o mapa**: percorre só `ThrownItems`, o conjunto de itens jogados no chão que o bot pode pegar (alimentado pelo handler de `OnThrowItem`, `method_12`, que passa por `PreThrownItems` e por uma tarefa adiada de 1 s). Roda no máximo a cada 2 s: `NextRefreshTime = Time.time + 2f;` (`BotItemTaker.cs:198`). Se o item escolhido não tem lugar no inventário, o bot o descarta e só tenta de novo em 60 s: `NextRefreshTime = Time.time + 60f;` (`BotItemTaker.cs:218`). Em outro ponto, quando o último dono do item é outro jogador, chama `owner.InventoryController.StrictCheckMagazine(magazine, status: false);` (`BotItemTaker.cs:241`).
- ✅ `BotLootOpener` tem `public float DeltaTime = 12.2f;` (`BotLootOpener.cs:29`). ❓ Não li o uso: "sleeps artificiais" do Gemini não está provado.
- ❓ "Extremamente rudimentar e custoso" e "substituir pelo LootingBots" são julgamentos sem medição. A comparação com o LootingBots fica para o bloco dele.

### 6.6 Seguir o chefe e o jogador
- ✅ **Chefe morto:** dentro de `BotFollower.cs` só o `method_3` usa a morte do chefe, e ele só dispara `OnBossDead`, que não tem inscritos (§6.2). ❓ Não li as outras classes do grupo (`BotBoss`, `AIBossPlayer`), que podem tratar os seguidores quando o chefe morre. A "agressividade vingativa" que o Gemini descreveu não aparece em `BotFollower.cs`. O `Dispose` (`BotFollower.cs:246`) trata o caso oposto: seguidor descartado com o chefe vivo, que volta para `PatrolMode.simple` e sai da lista do chefe.
- ✅ **`BotPlayerFollowData`:** sprint por distância quadrática `SDIST_SPRINT = 25f` (`BotPlayerFollowData.cs:37`, `:198`). Quando o jogador seguido acerta alguém, o bot adota o agressor como inimigo: `BotOwner_0.BotsGroup.AddEnemy(damageInfo.Player.iPlayer, EBotEnemyCause.followGetHit);` (`BotPlayerFollowData.cs:182`).
- 🔶 **Sprint oscilante.** O `UpdateFromNode` usa `BotOwner_0.Sprint(SprintNow);` (`BotPlayerFollowData.cs:94`). No `method_4` (`BotPlayerFollowData.cs:190-214`): sem sprint e longe, liga; em sprint e perto (`else if ((ToFollow.Position - BotOwner_0.Position).sqrMagnitude < SDIST_SPRINT)`, `BotPlayerFollowData.cs:204`), mantém ligado; em sprint e longe, desliga (`SprintNow = false;`, `BotPlayerFollowData.cs:212`). Com o jogador longe, o bot alterna 4 s de sprint e 4 s de caminhada (`BotPlayerFollowData.cs:192`). ❓ Não testado em jogo; só ocorre no seguimento por sinalizador.
