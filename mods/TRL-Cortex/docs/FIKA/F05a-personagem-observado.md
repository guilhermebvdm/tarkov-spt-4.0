---
title: FIKA — F05a — O que o outro computador vê: ObservedPlayer, ponte e estados de movimento
mod: Fika.Core 2.3.9 (fork em uso: modded-V4-teste-sync 2.10.6)
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (formato profundo)
---

# FIKA — F05a — O que o outro computador vê: ObservedPlayer, ponte e estados de movimento

> Fonte: `mods/FIKA/original/Fika-Plugin/Fika.Core`. Lista: [`F05a-lista-arquivos.txt`](F05a-lista-arquivos.txt). Inventário: [`F05a-inventario-membros.md`](F05a-inventario-membros.md) (15 arquivos, 3352 linhas).
> Fork: `modded-V4-teste-sync` 2.10.6 (§8).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **Cada computador vê os outros personagens por uma cópia**, o `ObservedPlayer`. No convidado, cada bot é uma cópia. No host, cada convidado é uma cópia. A cópia não pensa: só repete o que chega pela rede.
- **⚠️ Errata do F04:** quem decide se o tiro de um bot acertou um convidado é o **host**. O projétil do bot atinge a cópia do convidado no host, e o host manda o dano. No convidado, o tiro copiado do bot é só visual. Corrigi o F04.
- **O bot do host mira na cópia do convidado.** Essa cópia chega com atraso e é interpolada. A pontaria do bot vale contra onde o convidado *estava* há pouco.
- **O tiro do convidado em bot é decidido no convidado**, contra a cópia do bot, e chega ao host como pacote de dano.
- **O convidado recebe** posição, rotação, cabeça, direção, estado, inclinação, passo lateral, velocidade, deitado, altura da postura, estamina, fogo cego e arma encostada na parede. A posição da arma em si não vem pela rede: é recalculada na cópia.
- **Teleporte de bot no host** aparece no convidado como um deslize de um ponto ao outro em cerca de 50 ms, no padrão de 20 envios por segundo. Não há tratamento especial no original.
- **Porta aberta por bot** abre no convidado com a animação de mão, mesmo sem o aviso de início.

## 2. Respostas às perguntas do bloco

1. **Como o convidado desenha um bot que ele não controla?** §3 e §4.
2. **O que o convidado vê quando o bot é teleportado?** ← D01. §6.
3. **Inclinar, postura, lanterna, laser e posição da arma aparecem no convidado?** ← perguntas §1 (stances). §4. Lanterna e laser vêm por pacote próprio (F04 e F08). A posição da arma é recalculada, não enviada.
4. **Onde é decidido o dano entre bot e humano?** ← F4-C3, com errata. §5.

## 3. A cópia — `ObservedPlayer`

`ObservedPlayer` (`ObservedPlayer.cs:41`) herda o `FikaPlayer`. `CreateObservedPlayer` (`ObservedPlayer.cs:200`) monta:

- inventário de cópia (`ObservedInventoryController`, `ObservedPlayer.cs:224`) e vida de cópia (`ObservedHealthController`, `ObservedPlayer.cs:225`);
- quests só para humanos (`observedQuestController`, `ObservedPlayer.cs:232`) e voz só para humanos fora do headless (`VoipState`, `ObservedPlayer.cs:239`);
- dados de IA **sem a marca de IA** (`PlayerAIDataClass`, `ObservedPlayer.cs:252`). Isso importa no §5;
- o controle de ocultar fora da tela (`_cullingHandler`, `ObservedPlayer.cs:256`), desligado no headless e para perfis de jogador (`IsPlayerProfile`, `ObservedPlayer.cs:259`; `Disable`, `ObservedPlayer.cs:261`);
- o histórico de instantâneos (`Snapshotter`, `ObservedPlayer.cs:284`);
- a ocultação por câmera, fora do headless (`FollowerCullingObject`, `ObservedPlayer.cs:303`).

No headless, só os animadores de terceira pessoa e de braço ficam ligados (`EnabledAnimators`, `ObservedPlayer.cs:266`). Metade das cópias atualiza a busca de gatilhos em frames pares e metade em ímpares (`_frameSkip`, `ObservedPlayer.cs:291`).

**Ao entrar na raid**, `InitObservedPlayer` (`ObservedPlayer.cs:1508`):

- **Bot:** avisa o host que carregou (`LoadBot`, `ObservedPlayer.cs:1518`). É esse aviso que libera a criação do bot no host (F02). Também tira da cópia o salto de obstáculo próprio (`_vaultingComponent`, `ObservedPlayer.cs:1529`). O salto vem por pacote.
- **Humano:** põe no grupo "Fika" (`GroupId`, `ObservedPlayer.cs:1540`) e descarta a dogtag da cópia (`Discard`, `ObservedPlayer.cs:1571`).

**Visível.** `IsVisible` (`ObservedPlayer.cs:145`) é sempre verdadeiro no headless (`IsHeadless`, `ObservedPlayer.cs:149`). Fora dele, vale a ocultação por câmera (`_followerCullingObject`, `ObservedPlayer.cs:153`).

**Morte.** `OnDead` (`ObservedPlayer.cs:1133`) chama o `OnDead` do jogo e desliga a ocultação do corpo (`DisableCullingOnDead`, `ObservedPlayer.cs:1173`).

## 4. O que a cópia recebe e repete — `ManualStateUpdate`

`ManualStateUpdate` (`ObservedPlayer.cs:872`) pede ao histórico os dois instantâneos em volta do tempo atual (`GetInterpolationIndices`, `ObservedPlayer.cs:874`). São três casos:

- **Sem dado novo** (`Stale`, `ObservedPlayer.cs:876`): para o movimento e mantém a posição.
- **Interpolando** (`Interpolating`, `ObservedPlayer.cs:896`): mistura os dois instantâneos.
- **Extrapolando** (`Extrapolating`, `ObservedPlayer.cs:942`): projeta pela velocidade do último.

**O que vem no instantâneo:**

- posição, rotação e rotação da cabeça;
- direção de movimento, estado e passo lateral;
- inclinação (`Tilt`, `ObservedPlayer.cs:921`) e altura da postura (`PoseLevel`, `ObservedPlayer.cs:926`);
- velocidades, corrida, deitado e chão;
- estamina e fogo cego (`Blindfire`, `ObservedPlayer.cs:929`);
- arma encostada na parede (`WeaponOverlap`, `ObservedPlayer.cs:930`) e postura do lado esquerdo.

A cópia aplica tudo pelo caminho do jogo: `SetPoseLevel` (`ObservedPlayer.cs:1043`), `SetTilt` (`ObservedPlayer.cs:1058`), passo e corrida. No host, a cópia do convidado também move o corpo pelo jogo quando anda (`method_1`, `ObservedPlayer.cs:1021`; `_isServer`, `ObservedPlayer.cs:1019`). É o que dá passos e posição física para os bots ouvirem e verem.

**Fora da tela** (`IsVisible`, `ObservedPlayer.cs:967`), a cópia só atualiza posição e rotação. A animação para.

**Posição da arma, mira e lanterna.** O passo visual `ObservedVisualPass` (`ObservedPlayer.cs:1936`) recalcula a arma na cópia (`ProcessEffectors`, `ObservedPlayer.cs:1948`) e faz a cinemática do corpo (`ObservedFBBIKUpdate`, `ObservedPlayer.cs:1956`). Ele roda no fim do frame (`ObservedVisualPass`, `ObservedPlayer.cs:1611`). A posição da arma **não vem pela rede**. Assim, uma pose de arma feita por mod no computador de origem só aparece no outro se o mod também agir na cópia. Lanterna e laser vêm por pacote próprio (`SendWeaponLightPacket`, F04). A mira fica para o F05b.

**Resposta à pergunta das stances:** inclinar, passo lateral, postura, deitado e fogo cego aparecem no convidado. Lanterna e laser aparecem por pacote. A posição da arma é refeita na cópia.

**Estados de movimento da cópia.** O FIKA troca os estados do jogo por versões que não leem teclado nem movem o corpo por conta própria:

- `ObservedRunState` (`ObservedRunState.cs:7`) nunca acusa "sem entrada há tempo" (`HasNoInputForLongTime`, `ObservedRunState.cs:14`) e não move a posição (`UpdatePosition`, `ObservedRunState.cs:54`).
- `ObservedSprintState` (`ObservedSprintState.cs:7`), `ObservedIdleStateClass` (`ObservedIdleStateClass.cs:5`), `ObservedJumpState` (`ObservedJumpState.cs:5`), `ObservedProneMoveStateClass` (`ObservedProneMoveStateClass.cs:5`) e `ObservedTransit2ProneStateClass` (`ObservedTransit2ProneStateClass.cs:5`).
- Os de zumbi: `ObservedIdleZombieStateClass` (`ObservedIdleZombieStateClass.cs:5`) e `ObservedMoveZombieStateClass` (`ObservedMoveZombieStateClass.cs:5`).
- Arma fixa e arma apoiada: `ObservedStationaryState` (`ObservedStationaryState.cs:6`) e `ObservedMountedState` (`ObservedMountedState.cs:7`).

## 5. Quem decide o dano — pontes e marca de IA

**A marca de IA.** O `IsAI` do jogo vem dos dados de IA (`IsAI`, `Player.cs:25135`), e a ponte de jogador do jogo repete esse valor (`IsAI`, `GClass1710.cs:30`; criada em `GClass1710`, `GameWorld.cs:2292`). Só o bot do host se marca como IA (`IsAI`, `FikaBot.cs:85`). A cópia do bot no convidado não se marca (§3).

**Pontes.** Cada parte do corpo da cópia aponta para uma ponte (F04 §9):

- **No host,** `ObservedHostBridge` (`ObservedHostBridge.cs:8`). Seu `ApplyShot` (`ObservedHostBridge.cs:55`) aplica dano se o atirador for o jogador do host ou IA (`IsAI`, `ObservedHostBridge.cs:62`). Tiro de atirador de elite vai por `HandleSniperShot` (`ObservedHostBridge.cs:59`). Os outros tiros só geram reação (`ShotReactions`, `ObservedHostBridge.cs:67`). No `ApplyDamageInfo` (`ObservedHostBridge.cs:36`), mina e artilharia vão por `HandleExplosive` (`ObservedHostBridge.cs:45`).
- **No convidado,** `ObservedClientBridge` (`ObservedClientBridge.cs:8`). Seu `ApplyShot` (`ObservedClientBridge.cs:49`) só aplica se o atirador for o jogador local (`IsYourPlayer`, `ObservedClientBridge.cs:51`), por `ApplyClientShot` (`ObservedClientBridge.cs:53`).

**Os quatro casos:**

| Quem atira | Em quem | Onde é decidido | Como |
|---|---|---|---|
| Bot | Jogador do host | Host | `ApplyShot` do personagem local aceita IA (F04 §6). |
| Bot | Convidado | **Host** | O projétil atinge a cópia do convidado no host. `ApplyShot` (`ObservedPlayer.cs:604`) calcula e manda o dano (`DamagePacket`, `ObservedPlayer.cs:633`). |
| Convidado | Bot | **Convidado** | O projétil atinge a cópia do bot no convidado. `ApplyClientShot` (`ObservedPlayer.cs:671`) calcula e manda (`DamagePacket`, `ObservedPlayer.cs:706`). O host aplica (F04 §6). |
| Cópia do bot | Convidado | Ninguém | No convidado, a cópia do bot não é IA. O tiro é só visual. |

O pacote de dano só é aplicado no bot do host ou no próprio jogador (`Execute`, `DamagePacket.cs:78`; `HandleDamagePacket`, `DamagePacket.cs:82`).

**Na cópia, o jogo não é chamado.** O `ApplyDamageInfo` da cópia (`ObservedPlayer.cs:570`) só guarda o último golpe, sem avisar os bots. `ManageAggressor` (`ObservedPlayer.cs:488`) só cuida de habilidade e estatística. `HandleDamagePacket` (`ObservedPlayer.cs:1194`) aplica a vida da cópia. O aviso aos bots acontece no `FikaBot`, pelo pacote (F04).

**Para o Cortex:**

- O tiro do bot fere contra a cópia do convidado no host, que é interpolada e atrasada. Bot mirando num convidado que corre acerta onde ele estava.
- O ritmo de envio (F07) define esse atraso.

## 6. Teleporte e porta na cópia

**Teleporte (D01).** O histórico não detecta salto grande. Ao teleportar um bot no host, o instantâneo seguinte traz a posição nova, e a cópia interpola do ponto velho ao novo. No padrão, são 20 envios por segundo (`Medium`, `FikaGlobals.cs:431`). O convidado vê o bot deslizar até o destino em cerca de 50 ms, atravessando o que estiver no caminho.

O pacote que limpa o histórico (`ClearSnapshotterPacket`, `CoopGame.cs:442`; recebido em `OnClearSnapshotterPacketReceived`, `FikaClient.Callbacks.cs:39`) só é usado na reconexão.

**Porta aberta por bot (Q05 e ORBIT 90).** O convidado trata o pacote de porta em `Execute` (`WorldInteractionPacket.cs:40`):

- **No início**, para destrancar com chave (`Unlock`, `WorldInteractionPacket.cs:53`), procura a chave (`GetKeyHandler`, `WorldInteractionPacket.cs:55`) e chama `vmethod_0` (`WorldInteractionPacket.cs:86`). Sem número de chave, desiste (`ItemId`, `WorldInteractionPacket.cs:109`). A chave é validada pelo jogo (`UnlockOperation`, `WorldInteractionPacket.cs:133`).
- **Na execução**, monta uma interação simples do mesmo tipo (`InteractionResult`, `WorldInteractionPacket.cs:80`) e chama `vmethod_1` (`WorldInteractionPacket.cs:96`).

Na cópia, `vmethod_1` (`ObservedPlayer.cs:1757`) chama o estado atual (`ExecuteDoorInteraction`, `ObservedPlayer.cs:1761`):

- Se a cópia está andando ou parada, vale o estado comum do jogo (`ExecuteDoorInteraction`, `MovementState.cs:309`). Ele abre a porta (`Interact`, `MovementState.cs:319`) e toca a animação de mão (`SetInteractInHands`, `MovementState.cs:322`).
- Se ela está no estado de porta, porque recebeu o início, a porta abre no ponto da animação (`ExecuteInteraction`, `ObservedDoorInteractionState.cs:15`; `Interact`, `ObservedDoorInteractionState.cs:17`). A execução, nesse caso, é ignorada (`ExecuteDoorInteraction`, `ObservedDoorInteractionState.cs:20`).

Arrombar segue o resultado decidido no host (`NextBreachResult`, `ObservedBreachDoorState.cs:24`; `KickOpen`, `ObservedBreachDoorState.cs:26`).

**Resultado para o bot do jogo**, que só manda a execução: a porta abre no convidado com a animação de mão, sem a aproximação.

**Para o Cortex:**

- Se o Cortex destrancar com chave, mandando início e execução, a chave precisa existir no inventário da cópia do bot. Existe, porque o inventário é replicado (F3-C4).
- Se destrancar sem chave, por chance, o início falha no convidado e só a execução age.

Se uma porta trancada aceita "destrancar" sem chave no convidado fica para o F09.

## 7. Atualização por frame

- `ManualUpdate` (`ObservedPlayer.cs:1700`) atualiza a ocultação e os passos.
- `LateUpdate` (`ObservedPlayer.cs:1602`) roda o passo visual.
- `vmethod_0` (`ObservedPlayer.cs:1751`) só entra no estado de porta, sem enviar nada.
- `SetAggressorData` (`ObservedPlayer.cs:2252`) recebe o matador e a arma no fim.

## 8. Fork em uso — `modded-V4-teste-sync` 2.10.6

Um dos 15 arquivos muda no fork.

- **Teleporte forçado** (`ForceTeleport`, `ObservedPlayer.cs` do fork): põe a cópia no lugar certo e limpa o histórico. O pacote de limpeza passa a levar posição e rotação. No fork, também só é usado na reconexão.
- **Posição fora da tela:** com a cópia escondida, o fork também move o objeto (`ObservedPlayer.cs` do fork).
- ⚠️ O pacote `ClearSnapshotterPacket` mudou de formato no fork e manteve o nome. Pela regra AP-11, mudar formato exige renomear. Com todos na mesma versão não quebra. Com versões misturadas, quebra a fila de pacotes daquele frame.

## 9. O que o Cortex precisa saber

- **O bot mira na cópia atrasada do convidado.** Compensar com antecipação baseada na velocidade, ou aceitar o erro.
- **Dano de bot é sempre do host.** O que o convidado vê do tiro do bot é efeito visual.
- **Teleporte de bot aparece como deslize rápido.** Para sumir de verdade, o certo é desligar e religar fora da vista, ou mandar o pacote de limpeza com posição, como no fork.
- **Porta:** o bot que só manda a execução abre a porta no convidado com animação de mão.
- **A pose de arma não vai pela rede.** Gestos e posições especiais de arma do Cortex não aparecem no convidado sem trabalho na cópia.

## 10. Defeitos

Nada foi alterado.

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 1 | O histórico de instantâneos não detecta salto grande de posição. | `GetInterpolationIndices` em `ObservedPlayer.cs:874` | Teleporte vira deslize de cerca de 50 ms, atravessando paredes. |
| 2 | No fork, `ClearSnapshotterPacket` mudou de formato sem trocar de nome. | `ClearSnapshotterPacket.cs` do fork | Com versões misturadas, a fila de pacotes do frame quebra (AP-11). Com a mesma versão, sem efeito. |

## 11. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F5-C1 | No convidado, cada bot é uma cópia sem cérebro que repete os instantâneos do host. | **Regra do Cortex:** nada de lógica de IA na cópia. Só efeitos visuais, se preciso. |
| F5-C2 | Dano de bot é decidido no host, contra a cópia interpolada do convidado. O tiro copiado no convidado é visual. | Errata do F4-C3. **Regra do Cortex:** a pontaria contra humano considera o atraso da cópia. |
| F5-C3 | Dano de convidado em bot é decidido no convidado e chega por pacote. | Fecha o F3-C8 e o F4-C2. |
| F5-C4 | Inclinação, passo lateral, postura, deitado e fogo cego aparecem no convidado. A posição da arma é refeita na cópia. | Responde às perguntas §1 (stances). Pose especial de arma do Cortex precisa de trabalho na cópia. |
| F5-C5 | Teleporte de bot aparece como deslize de cerca de 50 ms. | Responde ao D01. **Regra do Cortex:** teleporte só fora da vista de humanos. |
| F5-C6 | Porta aberta por bot abre no convidado com animação de mão. Com chave, a chave precisa estar no inventário da cópia. | Responde à Q05 e ao ORBIT 90 em parte. Destrancar sem chave fica para o F09. |
| F5-C7 | No host, a cópia do convidado move o corpo pelo jogo, e os bots ouvem e veem isso. | Percepção de humano pelo bot funciona com a cópia. |
| F5-C8 | No headless, toda cópia conta como visível. | Levar ao F13. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `class`

`ObservedSlotViewHandler` · `RemoveHandsControllerHandler` · `CreateHandsControllerHandler` · `CreateFirearmControllerHandler` · `CreateGrenadeControllerHandler` · `CreateMedsControllerHandler` · `CreateKnifeControllerHandler` · `CreateQuickGrenadeControllerHandler` · `CreateQuickKnifeControllerHandler` · `CreateUsableItemControllerHandler` · `CreateQuickUseItemControllerHandler`

### `ObservedBreachDoorState`

`ManualAnimatorMoveUpdate`

### `ObservedDoorInteractionState`

`Enter`

### `ObservedJumpState`

`ApplyMovementAndRotation` · `Exit` · `ManualAnimatorMoveUpdate`

### `ObservedMountedState`

`_player` · `_playerMountingPointData` · `_mountingMovementSettings` · `_quaternion_0` · `_vector2_0` · `_vector3_0` · `_int_0` · `_bool_0` · `_bool_1` · `_float_4` · `_float_5` · `_float_6` · `_float_7` · `_float_8` · `_float_9` · `_float_10` · `_float_11` · `_float_12` · `BlindFire` · `ChangePose` · `ChangeSpeed` · `EnableBreath` · `EnableSprint` · `Enter` · `Exit` · `ManualAnimatorMoveUpdate` · `UpdateState` · `UpdateApproach` · `SetRotation` · `UpdateForward` · `Rotate` · `SetBlindFireAnim` · `SetStep` · `StartExiting` · `Vaulting`

### `ObservedMoveZombieStateClass`

`ManualAnimatorMoveUpdate` · `UpdateRotationAndPosition`

### `ObservedProneMoveStateClass`

`Rotate` · `ManualAnimatorMoveUpdate`

### `ObservedRunState`

`ManualAnimatorMoveUpdate` · `SetupDirection` · `EnableSprint`

### `ObservedSprintState`

`EnableSprint` · `ChangePose` · `ManualAnimatorMoveUpdate`

### `ObservedStationaryState`

`Enter` · `SetStationaryCallback`

### `ObservedTransit2ProneStateClass`

`ManualAnimatorMoveUpdate` · `ProcessAnimatorMovement`

### `ObservedClientBridge`

`_observedPlayer` · `CheckArmorHitByDirection` · `IsShotDeflectedByHeavyArmor` · `SetShotStatus` · `TryGetArmorResistData`

### `ObservedHostBridge`

`_observedPlayer` · `CheckArmorHitByDirection` · `IsShotDeflectedByHeavyArmor` · `SetShotStatus` · `TryGetArmorResistData`

### `ObservedPlayer`

`ShouldOverlap` · `VoipEftSource` · `TurnOffFbbikAt` · `CurrentPlayerState` · `_lastDistance` · `_rightHand` · `_leftHand` · `_observedLimbs` · `_observedMarkers` · `_shouldCullController` · `_observedSlotViewHandlers` · `_observedCorpseCulling` · `_compassLoaded` · `_observedVaultingParameters` · `_leftStancedDisabled` · `_healthBar` · `_waitForStartRoutine` · `_isServer` · `_voiceBroadcastTrigger` · `_soundSettings` · `_reviveInteractable` · `_voipAssigned` · `_isZombie` · `_movementDeadZoneSqr` · `_velocityDeadZoneSqr` · `GetCullingTransform` · `DisposeObservers` · `InitVoip` · `SourceBindingCreated` · `SetupVoiceBroadcastTrigger` · `ChangeVoipDeviceSensitivity` · `CreatePhysical` · `Say` · `PlayGroundedSound` · `OnSkillLevelChanged` · `OnWeaponMastered` · `StartInflictSelfDamageCoroutine` · `AddStateSpeedLimit` · `UpdateSpeedLimit` · `UpdateSpeedLimitByHealth` · `UpdatePhones` · `FaceshieldMarkOperation` · `ShotReactions` · `ManageAggressor` · `UpdateArmsCondition` · `ShouldVocalizeDeath` · `SendHeadlightsPacket` · `ApplyHitDebuff` · `HandleExplosive` · `ApplyDamageInfo` · `HandleSniperShot` · `ApplyShot` · `OnItemAddedOrRemoved` · `ApplyExplosionDamageToArmor` · `ApplyClientShot` · `OnMounting` · `ApplyCorpseImpulse` · `CreateMovementContext` · `OnHealthEffectAdded` · `OnHealthEffectRemoved` · `ConnectSkillManager` · `Proceed` · `OnFovUpdatedEvent` · `ShowHelloNotification` · `HealthControllerUpdate` · `OnPhraseTold` · `MouseLook` · `CheckSurface` · `ManualStateUpdate` · `InteractionRaycast` · `CreateCorpse` · `CreateNestedSource` · `CreateSpeechSource` · `vmethod_3` · `HandleDamagePacket` · `OnBeenKilledByAggressor` · `ExternalInteraction` · `ToggleDowned` · `ToggleRevive` · `ClearReviveInteractable` · `CreateObservedCompass` · `bundlePath` · `SetInventory` · `RefreshSlotViews` · `DoObservedVault` · `CreateHealthBar` · `LateUpdate` · `UpdateMuffledState` · `SendVoiceMuffledState` · `SetMuffledState` · `LandingAdjustments` · `CreateCompass` · `OnAnimatedInteraction` · `PauseAllEffectsOnPlayer` · `UnpauseAllEffectsOnPlayer` · `OnVaulting` · `SetControllerInsteadRemovedOne` · `ManualUpdate` · `InitAudioController` · `UpdateSoundRolloff` · `UpdateVoiceSoundRolloff` · `vmethod_0` · `vmethod_1` · `UpdateGrenadeAnimatorDuePoV` · `FixedUpdateTick` · `OnDestroy` · `SendHandsInteractionStateChanged` · `HandleProceedPacket` · `ObservedVisualPass` · `num2` · `CreateHandsController` · `SpawnHandsController` · `CreateEmptyHandsController` · `ReturnEmptyHandsController` · `ProceedEmptyHandsController` · `CreateFirearmController` · `CreateGrenadeController` · `CreateMedsController` · `CreateKnifeController` · `CreateQuickGrenadeController` · `CreateQuickKnifeController` · `CreateUsableItemController` · `CreateQuickUseItemController` · `SetAggressorData` · `ObservedFBBIKUpdate`

### `ObservedSlotViewHandler`

`_slot` · `_observedPlayer` · `_slotType` · `ObservedSlotViewHandler` · `Dispose` · `HandleItemMove` · `ClearSlotView`

### `RemoveHandsControllerHandler`

`_fikaPlayer` · `_callback`

### `CreateHandsControllerHandler`

`SetInHandsOperation` · `DisposeHandler`

### `CreateFirearmControllerHandler`

`_fikaPlayer` · `item` · `ReturnController`

### `CreateGrenadeControllerHandler`

`_fikaPlayer` · `ReturnController`

### `CreateMedsControllerHandler`

`_fikaPlayer` · `_bodyParts` · `_amount` · `_animationVariant` · `ReturnController`

### `CreateKnifeControllerHandler`

`_fikaPlayer` · `Knife` · `ReturnController`

### `CreateQuickGrenadeControllerHandler`

`_fikaPlayer` · `ReturnController`

### `CreateQuickKnifeControllerHandler`

`_fikaPlayer` · `Knife` · `ReturnController`

### `CreateUsableItemControllerHandler`

`_fikaPlayer` · `ReturnController`

### `CreateQuickUseItemControllerHandler`

`_fikaPlayer` · `ReturnController`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `ObservedBreachDoorState`

`ExecuteDoorInteraction`

### `ObservedDoorInteractionState`

`ExecuteInteraction` · `ExecuteDoorInteraction`

### `ObservedMountedState`

`Jump` · `SetPose` · `Prone` · `SetTilt`

### `ObservedRunState`

`HasNoInputForLongTime` · `UpdatePosition`

### `ObservedSprintState`

`UpdatePosition`

### `ObservedClientBridge`

`ApplyDamageInfo` · `ApplyShot`

### `ObservedHostBridge`

`ApplyDamageInfo` · `ApplyShot`

### `CreateGrenadeControllerHandler`

`Item`

### `CreateMedsControllerHandler`

`Item`

### `CreateQuickGrenadeControllerHandler`

`tem`
