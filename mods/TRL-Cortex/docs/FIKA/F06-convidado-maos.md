---
title: FIKA — F06 — Convidado: classes do cliente e controladores de mão
mod: Fika.Core 2.3.9 (fork em uso: modded-V4-teste-sync 2.10.6)
date: 2026-11-07
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-08)
executor: Claude (formato profundo)
---

# FIKA — F06 — Convidado: classes do cliente e controladores de mão

> Fonte: `mods/FIKA/original/Fika-Plugin/Fika.Core`. Lista: [`F06-lista-arquivos.txt`](F06-lista-arquivos.txt). Inventário: [`F06-inventario-membros.md`](F06-inventario-membros.md) (25 arquivos, 3408 linhas).
> Fork: `modded-V4-teste-sync` 2.10.6 (§8).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **Os controladores de mão deste bloco não são só do convidado.** A arma do bot no host herda a arma do cliente, e a granada, a faca e o remédio do bot usam as versões do cliente. **É aqui que está tudo o que a mão de um bot manda pela rede.**
- **Cada tiro de cada bot vira um pacote confiável e em ordem para todos.** Mira, troca de modo de tiro, lanterna, laser, mira óptica, recarga e falha da arma também vão.
- **Granada de bot:** cada etapa vai por pacote (puxar o pino, lançar alto ou baixo, plantar arame). A animação de plantar arame chega ao convidado.
- **O convidado não decide o próprio inventário.** Ele pede ao host e só executa depois que o host autoriza. Numa disputa entre um bot e um convidado pelo mesmo item, quem decide é o host.
- **Explosão é diferente de bala.** ⚠️ Errata de 2026-11-08 (F10 §3): a explosão tem duas partes. Os estilhaços são tiros e seguem a regra da bala; a onda de choque, o atordoamento e a cegueira são calculados na máquina de quem é atingido.
- **Um defeito possível:** a recarga da arma do FIKA desiste em silêncio quando não pode recarregar. O jogo avisa a falha. Para o bot, isso pode deixá-lo esperando uma resposta que não vem.

## 2. Respostas às perguntas do bloco

1. **O que muda para o convidado, que não roda IA?** §5 e §6. Ele não tem cérebro de bot. Pede as próprias ações ao host e mostra as cópias.
2. **A chave usada por um bot existe no convidado?** ← Q05. Sim: o inventário do bot é replicado (F3-C4), e o convidado acha a chave no inventário da cópia (F05a §6).
3. **O que a mão de um bot manda pela rede?** ← F3-C8 e F4. §3 e §4.

## 3. A arma — `FikaClientFirearmController`

`FikaClientFirearmController` (`FikaClientFirearmController.cs:17`) é a arma do jogador local do FIKA. O bot usa a mesma base: `BotFirearmController` herda dela (F03), e o `FikaPlayer` cria esta arma ao trocar de mão (`FikaClientFirearmController`, `FikaPlayer.cs:2172`). `Create` (`FikaClientFirearmController.cs:24`) monta o pacote de arma com o número de rede do dono.

**O que a arma manda**, sempre confiável e em ordem:

| Ação | Onde |
|---|---|
| Tiro, com posição, direção, munição, durabilidade e superaquecimento | `ShotInfoPacket` (`FikaClientFirearmController.cs:298`) |
| Tiro seco e falha da arma | `DryShot` (`FikaClientFirearmController.cs:252`), `ShotMisfired` (`FikaClientFirearmController.cs:447`) |
| Mirar e soltar a mira, com o índice da mira | `ToggleAimPacket` (`FikaClientFirearmController.cs:224`) |
| Modo de tiro | `ChangeFireMode` (`FikaClientFirearmController.cs:196`) |
| Lanterna e laser | `SetLightsState` (`FikaClientFirearmController.cs:406`), `LightStatesPacket` (`FikaClientFirearmController.cs:411`) |
| Mira óptica | `SendScopeStates` (`FikaClientFirearmController.cs:435`) |
| Ombro esquerdo | `ChangeLeftStance` (`FikaClientFirearmController.cs:503`) |
| Bipé | `ToggleBipod` (`FikaClientFirearmController.cs:163`) |
| Recarga de carregador | `ReloadMagPacket` (`FikaClientFirearmController.cs:710`) |
| Abrir inventário com arma na mão | `SetInventoryOpened` (`FikaClientFirearmController.cs:495`) |

**O tiro.** `InitiateShot` (`FikaClientFirearmController.cs:271`) manda o pacote, conta a estatística (`OnShot`, `FikaClientFirearmController.cs:303`) e só então dispara de verdade (`InitiateShot`, `FikaClientFirearmController.cs:305`).

**A recarga.** `ReloadMag` (`FikaClientFirearmController.cs:372`) só manda o pacote quando a recarga de fato começa (`ReloadMagHandler`, `FikaClientFirearmController.cs:698`).

**Esperar o host.** No convidado, com inventário estrito, a arma não recarrega nem atira enquanto espera resposta do host (`WaitingForCallback`, `FikaClientFirearmController.cs:100`; `CanPressTrigger`, `FikaClientFirearmController.cs:106`). No host e para o bot, vale só o jogo (`_isClient`, `FikaClientFirearmController.cs:98`).

**Operações trocadas.** `GetOperationFactoryDelegates` (`FikaClientFirearmController.cs:78`) troca recarga por munição, recarga de tambor e tiro por versões que mandam pacote. Ferrolho manual tem a dele (`DefaultFireOperation`, `FikaClientFirearmController.cs:635`).

**Responde às stances:** lanterna, laser, mira, mira óptica e ombro esquerdo do bot vão por pacote. Somados ao instantâneo (F05a §4), o convidado vê inclinar, postura, mira e luzes. A posição fina da arma é refeita na cópia.

**Para o Cortex — custo:** cada tiro de cada bot é um pacote confiável para cada convidado. Rajada longa de vários bots pesa na rede (F07 mede).

**⚠️ Possível defeito na recarga.** `ReloadMag` desiste em silêncio quando não pode recarregar ou está em fogo cego (`Blindfire`, `FikaClientFirearmController.cs:374`). O jogo (`ReloadMag`, `Player.cs:13924`) também ignora o fogo cego, mas avisa a falha quando não pode recarregar (`Fail`, `Player.cs:13942`). O FIKA também não chama `RemoveLeftHandItem` (`Player.cs:13932`). Para o bot, que herda isso, um pedido de recarga recusado nunca recebe resposta. Se o cérebro do bot espera essa resposta, ele pode ficar preso esperando. Não medi.

## 4. Granada, faca e as outras mãos

O `FikaPlayer` cria estas mãos ao trocar o que segura. O bot do FIKA só troca a arma de fogo por conta própria (`Proceed`, `FikaBot.cs:277`), então granada, faca e remédio de bot usam estas versões:

- faca: `FikaClientKnifeController`, `FikaPlayer.cs:2486`;
- faca rápida: `FikaClientQuickKnifeController`, `FikaPlayer.cs:2537`;
- granada: `FikaClientGrenadeController`, `FikaPlayer.cs:2588`;
- granada rápida: `FikaClientQuickGrenadeController`, `FikaPlayer.cs:2639`;
- remédio: `MedsController`, `FikaPlayer.cs:2379`, do jogo, com pacote do `FikaPlayer`.

**Granada.** `FikaClientGrenadeController` (`FikaClientGrenadeController.cs:14`) manda cada etapa (`HighThrow`, `FikaClientGrenadeController.cs:82`) e o lançamento com tempo, posição, rotação e força (`vmethod_2`, `FikaClientGrenadeController.cs:154`; `GrenadePacket`, `FikaClientGrenadeController.cs:157`). Plantar arame também vai (`PlantTripwire`, `FikaClientGrenadeController.cs:172`). Isso completa o F3-C6: a operação de inventário do arame do bot não vai, mas a animação vai.

**Faca.** `FikaClientKnifeController` (`FikaClientKnifeController.cs:17`) manda o golpe (`MakeKnifeKick`, `FikaClientKnifeController.cs:64`). O dano é de quem ataca (F05b §4).

**Outras:**

- faca rápida: `FikaClientQuickKnifeController` (`FikaClientQuickKnifeController.cs:15`);
- granada rápida: `FikaClientQuickGrenadeController` (`FikaClientQuickGrenadeController.cs:12`);
- item de uso: `FikaClientUsableItemController` (`FikaClientUsableItemController.cs:9`);
- telêmetro: `FikaClientPortableRangeFinderController` (`FikaClientPortableRangeFinderController.cs:9`).

## 5. Inventário do convidado — `ClientInventoryController`

`ClientInventoryController` (`ClientInventoryController.cs:22`) é o inventário do jogador local no convidado. `vmethod_1` (`ClientInventoryController.cs:82`) leva a `RunClientOperation` (`ClientInventoryController.cs:114`), que segue estes passos:

1. Confere localmente (`vmethod_0`, `ClientInventoryController.cs:116`).
2. Registra a espera da resposta (`AddOperationCallback`, `ClientInventoryController.cs:164`).
3. Manda o pedido ao host (`InventoryPacket`, `ClientInventoryController.cs:166`).

Item de quest e busca em container ficam locais (`QuestItem`, `ClientInventoryController.cs:127`).

**Só executa com autorização.** `ClientInventoryOperationHandler` (`ClientInventoryOperationHandler.cs:9`) recebe a resposta em `ReceiveStatusFromServer` (`ClientInventoryOperationHandler.cs:41`):

- com "começou" (`Started`, `ClientInventoryOperationHandler.cs:46`), executa;
- com "falhou" (`Failed`, `ClientInventoryOperationHandler.cs:52`), desiste.

`HandleResult` (`ClientInventoryOperationHandler.cs:71`) só fecha quando as duas pontas terminam.

**Para o Cortex:** quando um bot e um convidado disputam o mesmo item, como ao saquear o mesmo corpo, o host decide. O bot roda no host, então a operação dele chega antes, e a do convidado é recusada. É justo, mas o convidado vê a recusa. O fork tenta limpar o resto visual (§8).

## 6. Mundo, vida e o resto do convidado

- **Mundo.** `FikaClientGameWorld` (`FikaClientGameWorld.cs:20`) é o mundo do convidado. Quando uma bala explosiva acerta algo, explode ali mesmo (`ShotDelegate`, `FikaClientGameWorld.cs:41`; `Explosion`, `FikaClientGameWorld.cs:64`). As granadas são as do cliente (`CreateGrenadeFactory`, `FikaClientGameWorld.cs:76`; `FikaClientGrenadeFactory`, `FikaClientGrenadeFactory.cs:5`). `FikaClientWorld` (`FikaClientWorld.cs:13`) sincroniza a lógica do mundo (F09).
- **Granadas do convidado.** `FikaClientGrenade` (`FikaClientGrenade.cs:5`) segue os pacotes do host e explode quando o pacote diz "terminou" (`ApplyNetPacket`, `FikaClientGrenade.cs:14`). O mesmo vale para fumaça (`FikaClientSmokeGrenade`, `FikaClientSmokeGrenade.cs:3`) e atordoamento (`FikaClientStunGrenade`, `FikaClientStunGrenade.cs:3`).
- **Dano de explosão.** A ponte do host só manda pacote de dano para mina e artilharia (F05a §5). Pelo código, a granada que explode no convidado aplica o dano ali, no jogador local. ⚠️ Errata de 2026-11-08: isso vale para a onda de choque. Os estilhaços são tiros e passam pela ponte da cópia como bala (F10 §3).
- **Vida.** `ClientHealthController` (`ClientHealthController.cs:14`) é a vida do jogador local, com o estado de caído (F04 §8).
- **Movimento.** `ClientMovementContext` (`ClientMovementContext.cs:7`) e a versão sem inércia (`NoInertiaMovementContext`, `NoInertiaMovementContext.cs:10`), escolhida pela opção do F04. Estamina: `FikaClientPhysical` (`FikaClientPhysical.cs:6`).
- **Quests:** `ClientQuestController` (`ClientQuestController.cs:16`) e a versão compartilhada (`ClientSharedQuestController`, `ClientSharedQuestController.cs:14`).
- **Outros:**
  - trânsito: `ClientTransitController` (`ClientTransitController.cs:14`);
  - evento de Natal: `ClientRunddansController` (`ClientRunddansController.cs:11`);
  - estatística: `ClientStatisticsManager` (`ClientStatisticsManager.cs:5`);
  - filtro de partes do corpo: `ClientViewFilter` (`ClientViewFilter.cs:7`).

## 7. O que o Cortex precisa saber

- **Tudo o que a mão do bot faz já vai pela rede.** Tiro, mira, luz, recarga, granada e faca. O Cortex não precisa mandar nada disso por conta própria.
- **Tiro é pacote confiável por disparo.** Rajadas longas de muitos bots custam rede.
- **Pedido de recarga recusado pode ficar sem resposta.** O Cortex não deve esperar essa resposta sem prazo.
- **Disputa de item com convidado:** o host decide, e o bot tende a ganhar.
- **Explosão:** estilhaço segue a regra da bala; onda de choque, atordoamento e cegueira, na máquina de quem é atingido (errata, F10 §3). A posição da granada segue o host.

## 8. Fork em uso — `modded-V4-teste-sync` 2.10.6

Quatro dos 25 arquivos mudam no fork.

- **Item fantasma no chão** (item 032): quando o host recusa a coleta porque o item já não existe lá, ou quando a coleta dá certo, o convidado destrói o modelo do item que ficou no chão (`ClientInventoryOperationHandler.cs` do fork).
- **Proteção contra nulo** no mundo do convidado e na sincronização de objetos (`FikaClientGameWorld.cs` e `FikaClientWorld.cs` do fork).

Pela regra de 2026-11-07, o Cortex não conta com essas correções.

## 9. Defeitos

Nada foi alterado.

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 1 | `ReloadMag` desiste sem avisar a falha quando não pode recarregar. O jogo avisa. Também falta `RemoveLeftHandItem`. | `Blindfire` em `FikaClientFirearmController.cs:374`; `Fail` em `Player.cs:13942` | Quem pediu a recarga fica sem resposta. Para o bot, que herda a arma, pode prender a espera da recarga. Sem prova de sintoma. |

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F6-C1 | A arma, a granada e a faca do bot usam os controladores do cliente, que mandam tudo por pacote. | **Regra do Cortex:** agir pelas mãos do jogo. O FIKA replica sem trabalho extra. |
| F6-C2 | Lanterna, laser, mira, mira óptica e ombro esquerdo do bot chegam ao convidado. | Completa a resposta das stances (F5-C4). |
| F6-C3 | Cada tiro de cada bot é um pacote confiável para cada convidado. | Levar ao F07 para medir o custo. |
| F6-C4 | Pedido de recarga recusado fica sem resposta. | **Regra do Cortex:** recarga com prazo próprio, sem esperar a resposta para sempre. Defeito no item 034. |
| F6-C5 | A animação de plantar arame do bot chega ao convidado. A operação de inventário, não. | Completa o F3-C6. O objeto do arame fica para o F10. |
| F6-C6 | O convidado só executa o próprio inventário depois de o host autorizar. | Disputa de item entre bot e convidado é decidida no host. |
| F6-C7 | Dano de explosão é calculado na máquina de quem é atingido. ⚠️ Errata de 2026-11-08: vale para onda de choque, atordoamento e cegueira; estilhaço segue a regra da bala (F10-C1). | Ver F10 §3. |
| F6-C8 | A chave usada por bot existe no convidado. | Responde à Q05, junto com o F5-C6. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `struct`

`ServerOperationStatus`

### `class`

`CylinderReloadOperation` · `AmmoPackReloadInternalOneChamberOperation` · `AmmoPackReloadInternalBoltOpenOperation` · `ReloadCylinderMagazineHandler` · `ReloadBarrelsHandler` · `ReloadWithAmmoHandler`

### `ClientHealthController`

`ReviveEnabled` · `Downed` · `BleedoutTime` · `ShouldBleedOut` · `_maxRevives` · `_headshotKills` · `_grenadesKills` · `_revives` · `_bledOut` · `_fikaPlayer` · `EnableMetabolism` · `CanBeRevivedByOtherPlayer` · `CheckIfDamageShouldInstantKill` · `SendNetworkSyncPacket` · `Revive` · `BleedOut` · `TryProcessDownedState` · `RemoveAllBleedEffects` · `RestoreBodyPartNoEvents`

### `ClientInventoryController`

`FikaPlayer` · `_player` · `_clientInventoryOperationHandlerPool` · `PlayerSearchController` · `GetTraderServicesDataFromServer` · `CallMalfunctionRepaired` · `ExecuteStationaryOperation` · `HandleOperation` · `GetHandler` · `ReturnHandler` · `HasCultistAmulet` · `vmethod_2` · `ClearPool`

### `ServerOperationStatus`

`Error`

### `ClientInventoryOperationHandler`

`OperationResult` · `ServerStatus` · `ExecuteResultDelegate` · `HandleResultDelegate` · `ServerStatusDelegate` · `CreateInstance` · `ExecuteResult` · `Dispose`

### `ClientMovementContext`

`_doGravity` · `ApplyGravity` · `SetGravity`

### `ClientQuestController`

`_player` · `_canSendAndReceive` · `_sendQuestSync` · `LateInit` · `ToggleSend` · `InventoryController_AddItemEvent` · `Dispose` · `Player_OnSpecialPlaceVisited` · `Profile_OnItemZoneDropped` · `OnConditionValueChanged` · `FinishQuest` · `HandoverItem` · `ReceiveReconnectQuestSync` · `LootReconnectQuestItem` · `QuestConditionValueChanged`

### `ClientRunddansController`

`HandleWeather` · `DestroyItem`

### `None`

`_lastFromNetwork` · `_acceptedTypes` · `_lootedTemplateIds` · `_isItemBeingDropped` · `LateInit` · `Dispose` · `Shared_Profile_OnItemZoneDropped` · `OnConditionValueChanged` · `ContainsAcceptedType` · `AddNetworkId` · `AddLootedTemplateId` · `CheckForTemplateId` · `ToggleQuestSharing` · `SendQuestPacket` · `ReceiveQuestPacket` · `ReceiveQuestItemPacket` · `ReceiveQuestDropItemPacket` · `IsQuestActive` · `HasQuestForItem` · `ValidateQuestType`

### `ClientStatisticsManager`

`ShowStatNotification`

### `ClientTransitController`

`ReEnablePoints` · `OnInitEvent` · `InteractPacket` · `_localRaidSettings` · `OnClientPlayerEnter` · `OnClientPlayerExit` · `Dispose` · `HandleClientExtract` · `UpdateTimers`

### `FikaClientGameWorld`

`TurnableDict` · `PlayerTick` · `AfterPlayerTick` · `InitAirdrop` · `SyncObjectProcessorFactory` · `Dispose` · `TriggerTripwire` · `DeActivateTripwire` · `CreateReconnectQuestItem`

### `FikaClientGrenade`

`_smoothSpeed` · `_packet` · `_hasPacket` · `_interpolationRoutine` · `SmoothingCoroutine`

### `FikaClientGrenadeFactory`

`AddGrenade` · `AddSmokeGrenade` · `AddStunGrenade`

### `FikaClientSmokeGrenade`

`_smoothSpeed`

### `FikaClientStunGrenade`

`_smoothSpeed`

### `FikaClientWorld`

`LootSyncPackets` · `SyncObjectPackets` · `WorldPacket` · `_clientGameWorld` · `_client` · `_hasCriticalData` · `Update` · `AddLootSyncStruct` · `SetCritical` · `LateUpdate` · `UpdateLootItems` · `SubscribeToBorderZones`

### `FikaClientFirearmController`

`_fikaPlayer` · `_packet` · `_isGrenadeLauncher` · `SendLightStates` · `CompassStateHandler` · `SendCompassState` · `Destroy` · `SetWeaponOverlapValue` · `WeaponOverlapping` · `OnPlayerDead` · `CanStartReload` · `Weapon1` · `Weapon2` · `Weapon3` · `CheckChamber` · `CheckAmmo` · `ChangeAimingMode` · `SetAim` · `AimingChanged` · `CheckFireMode` · `ExamineWeapon` · `QuickReloadMag` · `ReloadBarrels` · `ReloadCylinderMagazine` · `ReloadGrenadeLauncher` · `ReloadWithAmmo` · `SetScopeMode` · `OpticCalibrationSwitchUp` · `OpticCalibrationSwitchDown` · `ToggleLauncher` · `Loot` · `SendStartOneShotFire` · `CreateFlareShot` · `CreateRocketShot` · `SendAbortReloadPacket` · `RollCylinder` · `SendEndReloadPacket` · `SendBoltActionReloadPacket`

### `CylinderReloadOperation`

`SetTriggerPressed` · `SwitchToIdle` · `coopClientFirearmController`

### `AmmoPackReloadInternalOneChamberOperation`

`SetTriggerPressed` · `SwitchToIdle` · `_coopClientFirearmController`

### `AmmoPackReloadInternalBoltOpenOperation`

`SetTriggerPressed` · `SwitchToIdle` · `_coopClientFirearmController`

### `DefaultFireOperation`

`SetTriggerPressed` · `QuickReloadMag` · `ReloadWithAmmo` · `ReloadCylinderMagazine` · `SendBoltActionReloadPacket` · `Reset` · `_coopClientFirearmController` · `_hasSent`

### `ReloadMagHandler`

`_fikaPlayer` · `_coopClientFirearmController` · `_gridItemAddress` · `_magazine` · `Process`

### `ReloadCylinderMagazineHandler`

`_fikaPlayer` · `_coopClientFirearmController` · `QuickReload` · `_ammoIds` · `ShellsIndexes` · `_cylinderMagazine` · `Process`

### `ReloadBarrelsHandler`

`_fikaPlayer` · `_coopClientFirearmController` · `_placeToPutContainedAmmoMagazine` · `_ammoPack` · `Process`

### `ReloadWithAmmoHandler`

`_fikaPlayer` · `_coopClientFirearmController` · `_ammoIds` · `Process`

### `FikaClientGrenadeController`

`_fikaPlayer` · `_packet` · `Destroy` · `CompassStateHandler` · `SendCompassState` · `CanThrow` · `ExamineWeapon` · `LowThrow` · `PullRingForHighThrow` · `PullRingForLowThrow` · `ActualDrop`

### `FikaClientKnifeController`

`_fikaPlayer` · `_packet` · `Destroy` · `CompassStateHandler` · `SendCompassState` · `ExamineWeapon` · `MakeAlternativeKick` · `BrakeCombo`

### `FikaClientPortableRangeFinderController`

`_fikaPlayer` · `CompassStateHandler` · `ExamineWeapon` · `SetAim`

### `FikaClientQuickGrenadeController`

`_fikaPlayer` · `_packet` · `Destroy`

### `FikaClientQuickKnifeController`

`_fikaPlayer`

### `FikaClientUsableItemController`

`_fikaPlayer` · `CompassStateHandler` · `ExamineWeapon` · `SetAim`

### `NoInertiaMovementContext`

`WeightRelatedValuesUpdated`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `ClientInventoryOperationHandler`

`InventoryController` · `Callback` · `Set` · `ReceiveStatusFromServer`

### `ClientMovementContext`

`Create` · `Init`

### `ClientQuestController`

`_isClient`

### `None`

`ClientSharedQuestController`

### `FikaClientGameWorld`

`FikaClientWorld` · `ShotDelegate` · `CreateGrenadeFactory` · `vmethod_1` · `PlantTripwire`

### `FikaClientGrenade`

`ApplyNetPacket`

### `FikaClientSmokeGrenade`

`ApplyNetPacket`

### `FikaClientStunGrenade`

`ApplyNetPacket`

### `FikaClientWorld`

`Create`

### `DefaultFireOperation`

`Start` · `SetInventoryOpened`

### `FikaClientGrenadeController`

`_isClient` · `Create` · `vmethod_2` · `PlantTripwire` · `ChangeFireMode`

### `FikaClientKnifeController`

`Create` · `MakeKnifeKick` · `vmethod_0`

### `FikaClientPortableRangeFinderController`

`Create`

### `FikaClientQuickGrenadeController`

`Create` · `vmethod_2`

### `FikaClientQuickKnifeController`

`Create` · `vmethod_0`

### `FikaClientUsableItemController`

`Create`

### `NoInertiaMovementContext`

`Create` · `Init`
