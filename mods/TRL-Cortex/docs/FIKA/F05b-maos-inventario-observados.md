---
title: FIKA — F05b — O que o outro computador vê: mãos, inventário e demais classes observadas
mod: Fika.Core 2.3.9 (fork em uso: modded-V4-teste-sync 2.10.6)
date: 2026-11-07
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-07)
executor: Claude (formato profundo)
---

# FIKA — F05b — O que o outro computador vê: mãos, inventário e demais classes observadas

> Fonte: `mods/FIKA/original/Fika-Plugin/Fika.Core`. Lista: [`F05b-lista-arquivos.txt`](F05b-lista-arquivos.txt). Inventário: [`F05b-inventario-membros.md`](F05b-inventario-membros.md) (17 arquivos, 2807 linhas).
> Fork: `modded-V4-teste-sync` 2.10.6 (§7).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **A arma da cópia é um boneco comandado por pacote.** Mira, recarga e tiro só acontecem quando chega o pacote certo. A cópia não decide nada.
- **O tiro da cópia sai da posição e na direção que o host mandou.** O FIKA cria uma bala só para o efeito, com rastro, som e buraco. Isso confirma a errata do F04: no convidado, o tiro do bot é visual.
- **Faca da cópia também é só efeito.** Quem decide o golpe é quem ataca.
- **Granada da cópia** nasce no convidado com a posição e a força do pacote. O que ela faz ao explodir fica para o F10.
- **O inventário da cópia aceita tudo o que chega**, sem conferir regra. Se o host mandar uma operação errada, a cópia aplica (ligação com o defeito 4a do item 034).
- **A vida da cópia** é só espelho do que o host manda. Remédio usado pela cópia não cura nada nela.
- **Nenhum defeito novo** neste bloco.

## 2. Respostas às perguntas do bloco

1. **Como o convidado desenha um bot que ele não controla?** Corpo no F05a. Arma e mãos aqui, §3 e §4.
2. **Teleporte (D01)?** F05a §6.
3. **Lanterna, laser e posição da arma?** F05a §4. A mira da cópia segue o pacote (§3).
4. **O tiro do bot é copiado como?** ← F4-C3, com errata. §3.

## 3. A arma da cópia — `ObservedFirearmController`

`ObservedFirearmController` (`ObservedFirearmController.cs:17`) é a arma de quem não é o jogador local. `Create` (`ObservedFirearmController.cs:131`) cria e liga ao personagem observado.

**Mira.** `SetAim` (`ObservedFirearmController.cs:148`) recebe o índice da mira e liga ou desliga (`SetObservedAim`, `ObservedFirearmController.cs:154`). A mira liga a animação procedural (`ProceduralWeaponAnimation`, `ObservedFirearmController.cs:67`). A direção da arma é a do cano do modelo (`CurrentFireport`, `ObservedFirearmController.cs:75`).

**Recarga.** `ReloadMag` (`ObservedFirearmController.cs:183`) e as outras recargas só repassam à operação atual da arma. Quem dispara são os pacotes de arma (F08). A cópia sempre aceita começar recarga (`CanStartReload`, `ObservedFirearmController.cs:138`).

**Operações trocadas.** `GetOperationFactoryDelegates` (`ObservedFirearmController.cs:79`) troca a operação parada e quatro operações que jogam cartucho pela janela de ejeção por versões da cópia (`ObservedIdleOperation`, `ObservedFirearmController.cs:825`; `ObservedThrowPatronOperation1`, `ObservedFirearmController.cs:833`).

**Tiro.** `HandleShotInfoPacket` (`ObservedFirearmController.cs:400`) separa os casos:

- tiro seco (`DryFire`, `ObservedFirearmController.cs:402`);
- falhas da arma (`Misfire`, `ObservedFirearmController.cs:408`);
- revólver (`HandleRevolverShot`, `ObservedFirearmController.cs:544`);
- tiro normal (`HandleObservedShot`, `ObservedFirearmController.cs:607`).

No tiro normal, a cópia:

1. Cria uma munição nova, com número aleatório, do tipo informado (`CreateItem`, `ObservedFirearmController.cs:609`).
2. Dispara com a posição e a direção do pacote (`InitiateShot`, `ObservedFirearmController.cs:611`).
3. Copia durabilidade e superaquecimento (`SetMalfAndDurability`, `ObservedFirearmController.cs:615`; `Durability`, `ObservedFirearmController.cs:745`).
4. Toca o som (`FireBullet`, `ObservedFirearmController.cs:628`).
5. Tira uma bala do carregador da cópia (`magazine`, `ObservedFirearmController.cs:718`), para a câmara (`PopTo`, `ObservedFirearmController.cs:722`) ou para lugar nenhum (`PopToNowhere`, `ObservedFirearmController.cs:727`).

Foguete tem tratamento próprio (`HandleRocketShot`, `ObservedFirearmController.cs:386`).

**Esse tiro fere?** A bala da cópia viaja de verdade e bate nas coisas. Mas no convidado o atirador não é IA (F05a §5). O jogador local ignora a bala, e as cópias de outros personagens só fazem a reação. É efeito visual com física.

**Para o Cortex:**

- O tiro visto pelo convidado começa onde o host disse, não no cano do modelo da cópia. Com a pose da arma refeita na cópia (F05a §4), rastro e cano podem não bater.
- O carregador da cópia é descontado pelo próprio tiro, e não por operação de inventário.

**Morte com arma na mão.** `OnPlayerDead` (`ObservedFirearmController.cs:271`) solta o gatilho, adianta a operação atual e para o laço de tiro.

**Encostar na parede.** `WeaponOverlapping` (`ObservedFirearmController.cs:228`) aplica o valor que vem no instantâneo (F05a §4).

## 4. Outras mãos da cópia

- **Granada.** `ObservedGrenadeController` (`ObservedGrenadeController.cs:12`) não lança pelo caminho normal (`vmethod_2`, `ObservedGrenadeController.cs:70`). A granada nasce por `SpawnGrenade` (`ObservedGrenadeController.cs:83`), com tempo, posição, rotação e força do pacote. A cópia também planta arame (`ObservedTripwireState`, `ObservedGrenadeController.cs:89`). A granada da cópia é `FikaObservedGrenade` (`FikaObservedGrenade.cs:5`). O efeito no mundo fica para o F10.
- **Granada rápida** (`ObservedQuickGrenadeController`, `ObservedQuickGrenadeController.cs:11`): o comentário diz que só a IA usa.
- **Faca.** `ObservedKnifeController` (`ObservedKnifeController.cs:13`) e `ObservedQuickKnifeController` (`ObservedQuickKnifeController.cs:15`) tratam o golpe em `vmethod_0` (`ObservedKnifeController.cs:31`; `ObservedQuickKnifeController.cs:37`). Só tocam o efeito de impacto (`PlayKnifeHitEffect`, `ObservedKnifeController.cs:38`; `ObservedQuickKnifeController.cs:44`). O dano de faca é decidido em quem ataca e chega por pacote (F04 §6).
- **Remédio.** `ObservedMedsController` (`ObservedMedsController.cs:14`) só toca a animação (`ObservedMedsOperation`, `ObservedMedsController.cs:127`). A vida muda pelo espelho (§6).
- **Item de uso rápido** (`ObservedQuickUseItemController`, `ObservedQuickUseItemController.cs:9`) e **mãos vazias** (`ObservedEmptyHandsController`, `ObservedEmptyHandsController.cs:8`).

## 5. Inventário da cópia — `ObservedInventoryController`

`ObservedInventoryController` (`ObservedInventoryController.cs:15`) é o inventário de cada personagem observado. É ele que tem a marca `Interface18`, usada pelos patches do fork no F03.

- **Aceita toda operação.** `vmethod_0` (`ObservedInventoryController.cs:250`) sempre diz sim, e o inventário nunca fica bloqueado (`IsInventoryBlocked`, `ObservedInventoryController.cs:245`). Quem confere é a máquina dona.
- **Operação vinda de pacote.** `CreateOperationFromDescriptor` (`ObservedInventoryController.cs:317`) transforma o pacote em operação pelo caminho do jogo (`ToInventoryOperation`, `ObservedInventoryController.cs:320`).
- **Item na mão.** `InProcess` (`ObservedInventoryController.cs:260`) conta saque (`OnGrabLoot`, `ObservedInventoryController.cs:273`). `HandleInProcess` (`ObservedInventoryController.cs:276`) toca a operação na mão quando o item mexido está nela (`Execute`, `ObservedInventoryController.cs:294`). É assim que o convidado vê o bot trocar de carregador ou guardar a arma.
- **Trava por ação em andamento.** `CheckItemAction` (`ObservedInventoryController.cs:69`) recusa mexer em item que está numa ação em curso (`GClass1561`, `ObservedInventoryController.cs:115`).
- **Busca.** A cópia usa o controle de busca de IA (`AISearchControllerClass`, `ObservedInventoryController.cs:43`).
- **Jogar item** sempre deixa (`TryThrowItem`, `ObservedInventoryController.cs:63`).

**Para o Cortex:** a cópia faz tudo o que o host mandar. A conferência tem que ser feita no host, antes de mandar. Esse é o defeito 4a do item 034, em que a operação de bot é enviada antes de ser conferida.

## 6. Vida, movimento e o resto da cópia

- **Vida.** `ObservedHealthController` (`ObservedHealthController.cs:12`) herda a vida de rede do jogo. Usar item não faz nada (`ApplyItem`, `ObservedHealthController.cs:23`). `Store` (`ObservedHealthController.cs:56`) guarda o estado para a reconexão. No host, a vida que os bots leem de um convidado é esse espelho.
- **Movimento.** `ObservedMovementContext` (`ObservedMovementContext.cs:11`):
  - deixa fazer tudo (`CanInteract`, `ObservedMovementContext.cs:48`);
  - aplica o movimento direto (`DirectApplyMotion`, `ObservedMovementContext.cs:63`), sem gravidade (`ApplyGravity`, `ObservedMovementContext.cs:99`);
  - escolhe os estados da cópia (`GetNewState`, `ObservedMovementContext.cs:237`), listados no F05a §4.
- **Quests** só de humanos: `ObservedQuestController` (`ObservedQuestController.cs:12`), com `UpdateQuestStatusForClient` (`ObservedQuestController.cs:31`) e `HandleInraidQuestPacket` (`ObservedQuestController.cs:163`).
- **Estatística vazia** (`ObservedStatisticsManager`, `ObservedStatisticsManager.cs:13`).
- **Filtro de partes do corpo** (`ObservedViewFilter`, `ObservedViewFilter.cs:7`).
- **Estado guardado** (`ObservedState`, `ObservedState.cs:3`).
- **Ocultação do corpo** (`ObservedCorpseCulling`, `ObservedCorpseCulling.cs:8`).

## 7. Fork em uso — `modded-V4-teste-sync` 2.10.6

Três dos 17 arquivos mudam no fork.

- **Inventário da cópia** (`ObservedInventoryController.cs` do fork):
  - aceita colisões legítimas de troca de mão do mesmo jogador, como cura seguida de troca de carregador (itens 003, 004 e 006);
  - marca operação de carregador presa por mais de alguns segundos (item 030);
  - tem logs de investigação ligados por opção.
- **Remédio** (`ObservedMedsController.cs` do fork): ganha um gancho público de velocidade da animação (`ObservedMedsSpeedHook`, item 005), usado pelo ICM. É API nova do fork: outros mods podem depender dela.
- **Movimento** (`ObservedMovementContext.cs` do fork): evita divisão por zero quando o tempo do frame é quase zero.

## 8. O que o Cortex precisa saber

- **A cópia não decide nada.** Tudo o que o Cortex quiser que o convidado veja tem que virar ação real do bot no host, que o FIKA já envia, ou pacote próprio.
- **Tiro do bot no convidado é efeito.** O que fere é decidido no host.
- **Validar no host antes de mandar.** A cópia aplica qualquer operação de inventário.
- **Gancho de velocidade de remédio do fork** existe para quem quiser animar mais rápido. O Cortex não precisa dele.

## 9. Defeitos

Nenhum defeito novo neste bloco. O inventário da cópia aceitar tudo é escolha de projeto. O risco que isso traz já está no defeito 4a do item 034 (F03).

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F5b-C1 | Arma, mira, recarga e tiro da cópia só acontecem por pacote. | **Regra do Cortex:** comportamento visível no convidado tem que sair de ação real no host. |
| F5b-C2 | O tiro da cópia sai da posição e direção do host, com bala só de efeito. | Confirma a errata do F4-C3 e o F5-C2. |
| F5b-C3 | Faca da cópia é só efeito. O dano vem de quem ataca. | Bot com faca: o dano é decidido no host, contra a cópia do convidado. |
| F5b-C4 | Granada da cópia nasce com os dados do pacote. | Levar ao F10: o que a explosão faz em cada máquina. |
| F5b-C5 | O inventário da cópia aceita toda operação. | **Regra do Cortex:** simular a operação no host antes de pedir (reforça F3-C4). |
| F5b-C6 | Remédio na cópia é só animação. A vida vem do espelho. | Bot que se cura: o convidado vê a animação e depois a vida mudar. |
| F5b-C7 | O fork expõe `ObservedMedsSpeedHook`, uma API pública nova. | Compatibilidade: tratar como API que outros mods podem usar. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `class`

`ObservedThrowPatronOperation2` · `ObservedThrowPatronOperation3` · `ObservedThrowPatronOperation4` · `ObservedQuickKnifeOperation` · `ObservedQuickUseItemControllerOperation` · `EffectHandler` · `StationaryHandler` · `QuestInformation` · `ZoneDropInformation`

### `ObservedEmptyHandsController`

`_observedPlayer` · `CanChangeCompassState` · `OnCanUsePropChanged` · `SetCompassState` · `CompassStateHandler`

### `ObservedFirearmController`

`IsRevolver` · `_observedPlayer` · `_triggerPressed` · `_needsReset` · `_lastFireTime` · `_overlapCounter` · `_hasFired` · `_weaponPrefab` · `_weaponManager` · `_underBarrelManager` · `_boltActionReload` · `_isThrowingPatron` · `_stationaryWeapon` · `ThrowPatron1` · `ThrowPatron2` · `ThrowPatron3` · `ThrowPatron4` · `Idle1` · `IsInInteractionStrictCheck` · `ManualUpdate` · `QuickReloadMag` · `ReloadGrenadeLauncher` · `ReloadCylinderMagazine` · `ReloadWithAmmo` · `ReloadBarrels` · `ObservedOverlapView` · `IEventsConsumerOnShellEject` · `CompassStateHandler` · `BreakFiringLoop` · `SetScopeMode` · `AdjustShotVectors` · `CanChangeCompassState` · `CanRemove` · `OnCanUsePropChanged` · `SetCompassState` · `ToggleBipod` · `HandleObservedDryShot` · `HandleBarrelOnlyShot` · `HandleObservedBoltAction` · `FindAmmoByIds` · `HandleShellEvent`

### `ObservedIdleOperation`

`ProcessRemoveOneOffWeapon`

### `ObservedThrowPatronOperation1`

`_observedController`

### `ObservedThrowPatronOperation2`

`_observedController`

### `ObservedThrowPatronOperation3`

`_observedController`

### `ObservedThrowPatronOperation4`

`_observedController`

### `ObservedGrenadeController`

`_observedPlayer` · `Grenade1` · `CanChangeCompassState` · `CanRemove` · `OnCanUsePropChanged` · `SetCompassState` · `CompassStateHandler`

### `ObservedTripwireState`

`_fikaPlayer` · `OnIdleStartAction` · `OnEnd` · `HandleFireInput` · `HandleAltFireInput` · `PlantTripwire`

### `ObservedKnifeController`

`_observedPlayer` · `CompassStateHandler`

### `ObservedMedsController`

`_fikaPlayer` · `_animation` · `_onOutUseAction` · `Destroy` · `Drop` · `DropController` · `GetObservedMedsOperation` · `CanChangeCompassState` · `OnCanUsePropChanged` · `SetCompassState` · `FastForwardCurrentState` · `IEventsConsumerOnWeapOut`

### `ObservedMedsOperation`

`_observedMedsController` · `_animation` · `_destroyRequested` · `ObservedStart` · `ObservedMedsController_OnOutUseEvent` · `HealthController_EffectRemovedEvent` · `HideObservedWeapon` · `HideObservedWeaponComplete` · `FastForwardObserved` · `RequestDestroy`

### `ObservedQuickGrenadeController`

`CanChangeCompassState` · `CanRemove` · `OnCanUsePropChanged` · `SetCompassState`

### `ObservedQuickKnifeController`

`CreateObservedQuickKnifeOperation`

### `ObservedQuickKnifeOperation`

`HideWeapon`

### `ObservedQuickUseItemController`

`CreateObservedQuickUseItemControllerOperation`

### `ObservedQuickUseItemControllerOperation`

`OnUseAction`

### `ObservedCorpseCulling`

`IsVisible` · `_observedPlayer` · `_observedCorpse` · `_renderers` · `_gClass999` · `_ragdollDone` · `_localVisible` · `ManualUpdate` · `ChangeVisibility` · `ChangeRendererState` · `Dispose`

### `ObservedHealthController`

`CancelApplyingItem` · `PauseAllEffects`

### `EffectHandler`

`_healthController` · `PausedEffects` · `PausedEffectsInfo` · `UnpauseEffects`

### `ObservedInventoryController`

`_setInHandsCallbackField` · `_searchController` · `_fikaPlayer` · `AddDiscardLimits` · `GetItemsOverDiscardLimit` · `HasDiscardLimit` · `CheckOverLimit` · `IsLimitedAtAddress` · `StrictCheckMagazine` · `OnAmmoLoadedCall` · `OnAmmoUnloadedCall` · `OnMagazineCheckCall` · `vmethod_2` · `GetTraderServicesDataFromServer` · `SetNewID`

### `ObservedMovementContext`

`StateLocksInventory` · `ApplyApproachMotion` · `Flash` · `LimitMotionXZ` · `LimitProneMotion` · `CanRoll` · `CanStandAt` · `HasGround` · `HeadBump` · `OnControllerColliderHit` · `OverlapOrHasNoGround` · `ProjectMotionToSurface` · `IsAbleToRotateProne` · `SetCharacterMovementSpeed` · `SmoothPitchLimitations` · `ProcessSpeedLimits` · `ManualUpdate` · `UpdateGroundCollision` · `CheckFlying` · `WeightRelatedValuesUpdated` · `SmoothPoseLevel` · `SetStationaryWeapon` · `DropStationary` · `Rotate` · `SimpleRotate` · `ObservedStartExitingMountedState`

### `StationaryHandler`

`_context` · `callback` · `HandleSwap`

### `ObservedQuestController`

`_quests` · `_zoneDrops` · `_visitedPlaces` · `_lootedQuestItems` · `Run` · `UpdateClientZoneDrop` · `TryGetReconnectQuestSyncPackets` · `ManageConditional` · `Dispose`

### `QuestInformation`

`ConditionId` · `Value`

### `ZoneDropInformation`

`ItemId` · `ZoneId`

### `ObservedState`

`Position` · `Rotation` · `HeadRotation` · `MovementDirection` · `Tilt` · `Step` · `MovementSpeed` · `SprintSpeed` · `IsProne` · `PoseLevel` · `IsSprinting` · `Stamina` · `Blindfire` · `LeftStanceDisabled` · `IsGrounded` · `IsMoving` · `Velocity`

### `ObservedStatisticsManager`

`OnUniqueLoot` · `AddDoorExperience` · `BeginStatisticsSession` · `EndStatisticsSession` · `OnEnemyDamage` · `OnEnemyKill` · `OnGroupMemberConnected` · `OnInteractWithLootContainer` · `OnShot`

### `ObservedViewFilter`

`Default`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `ObservedEmptyHandsController`

`Create`

### `ObservedThrowPatronOperation1`

`Start`

### `ObservedThrowPatronOperation2`

`Start`

### `ObservedThrowPatronOperation3`

`Start`

### `ObservedThrowPatronOperation4`

`Start`

### `ObservedGrenadeController`

`Create` · `GetOperationFactoryDelegates` · `vmethod_2` · `SpawnGrenade`

### `ObservedTripwireState`

`Execute`

### `ObservedKnifeController`

`Create` · `vmethod_0`

### `ObservedMedsController`

`Create` · `GetOperationFactoryDelegates` · `Spawn` · `OnPlayerDead`

### `ObservedQuickGrenadeController`

`Create` · `vmethod_2` · `SpawnGrenade`

### `ObservedQuickKnifeController`

`GetOperationFactoryDelegates` · `vmethod_0`

### `ObservedQuickUseItemController`

`GetOperationFactoryDelegates`

### `ObservedHealthController`

`ApplyItem` · `Store`

### `ObservedMovementContext`

`DirectApplyMotion` · `ApplyGravity` · `GetNewState` · `Create` · `Init`

### `ObservedQuestController`

`UpdateQuestStatusForClient` · `HandleInraidQuestPacket`

### `ObservedState`

`WeaponOverlap`

### `ObservedStatisticsManager`

`Init` · `OnGrabLoot`
