---
title: FIKA — F12b — Câmera livre, voz, comandos de console, ping e depuração
mod: Fika.Core 2.3.9 (fork em uso: modded-V4 2.10.6)
date: 2026-11-18
authors: [Saraiva, Claude]
status: escrito pelo Claude (aguarda ok do usuário)
executor: Claude (formato enxuto, §8.1 do procedimento)
---

# FIKA — F12b — Câmera livre, voz, comandos de console, ping e depuração

> Fonte: `mods/FIKA/original/Fika-Plugin/Fika.Core`. Lista: [`F12b-lista-arquivos.txt`](F12b-lista-arquivos.txt). Inventário: [`F12b-inventario-membros.md`](F12b-inventario-membros.md) (29 arquivos, 4212 linhas).
> Formato enxuto: descrição por tipo; os membros ficam só no apêndice.
> Fork: `modded-V4` 2.10.6 (§4).

## 1. Resumo em linguagem simples

- **Quase nada aqui toca os bots.** Câmera de espectador, voz por microfone, comandos de console, marcação de ping e alguns patches de depuração.
- **A voz do FIKA não avisa os bots.** O microfone do FIKA não gera som para a audição dos bots. Quem faz isso é o TRL-SpeakFromTarkov (perguntas §25).
- **Comandos de bot só existem na versão de depuração** do FIKA: criar bot, apagar todos, trazer todos até você, e o modo deus. Na versão normal, só "debug", "openAdminUI" e "clear".
- **O modo deus do FIKA zera o fator de dano do jogador.** Confirma a decisão das perguntas §26: o fator de dano zero não pode servir de sinal para o bot parar de atirar.
- **Espectar bots** depende de uma opção do servidor.

## 2. Resposta à pergunta do bloco

**Algo aqui toca os bots, ou custa no host?** Só os comandos de depuração, que não existem na versão normal. Custo no host: nenhum ligado a bot.

## 3. Tipos

| Tipo | O que é | Para o Cortex |
|---|---|---|
| `FikaCommands` | Comandos de console. Os de bot e o modo deus só existem na versão de depuração (`Bring`, `FikaCommands.cs:24`): trazer todos os bots, criar bot por onda (`ActivateBotsByWave`, `FikaCommands.cs:448`), apagar todos (`DespawnBot`, `FikaCommands.cs:268`), modo deus pelo fator de dano (`SetDamageCoeff`, `FikaCommands.cs:200`), simular atraso de rede. Na versão normal ficam só três (`debug`, `FikaCommands.cs:506`). | O modo deus confirma as perguntas §26. "Simular atraso" serve de ferramenta para testar o Cortex com rede ruim, numa versão de depuração. |
| `FreeCamera`, `ECameraState`, `FreeCameraController` e os patches de tela preta, som de fim e morte | Câmera de espectador depois da morte ou da extração. Pula bots se o servidor não permitir espectá-los (`_allowSpectateBots`, `FreeCamera.PlayerList.cs:20`). | Com a opção ligada, o espectador vê o bot de perto; o comportamento do Cortex fica exposto ao exame. |
| `FikaVOIPController` e estados, `FikaVOIPClient`, `FikaVOIPServer`, `FikaVOIPPeer`, `FikaCommsNetwork` e os patches de microfone | Voz por microfone (Dissonance) pela rede do FIKA, com limite de ativação e bloqueio. Nada avisa a audição dos bots. | A voz de jogador só chega ao bot por mod como o TRL-SpeakFromTarkov (perguntas §25). |
| `PingFactory`, `FikaPing`, `EPingType` e os tipos de ping | Marcação de ping: jogador, porta, caixa, item, corpo e ponto (F07 §7). | Nada. O bot não vê pings. |
| `CommandPacket`, `ECommandType`, `SpawnItemPacket` | Pacotes dos comandos de depuração (convidado pede ao host). Só existem na versão de depuração. | Nada. |
| Patches de câmera e mira (`OpticRetrice_UpdateTransform_Patch`, `PlayerCameraController_LateUpdate_Transpiler`, `WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch`, `WeaponManagerClass_method_12_Patch`) | Ajustes da câmera e da luneta do jogador. | Nada. |
| Patches de depuração e teste (`LabsKeycardDebugPatch`, `TestHalloweenPatch`, `TestPatchRundans`, `GClass1640_method_0_Patch`, `TasksExtensions_HandleFinishedTask_Patches`) | Testes de evento e de cartão do Labs, e registro de erro de tarefa em segundo plano. | Nada. |

## 4. Fork em uso — `modded-V4` 2.10.6

Só o controle da câmera livre muda. Nada ligado a bots.

## 5. Defeitos

Nenhum ligado a bots ou ao custo no host.

## 6. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F12b-C1 | A voz do FIKA não avisa a audição dos bots. | Voz de jogador para bot só por mod externo (perguntas §25). |
| F12b-C2 | O modo deus do FIKA é o fator de dano zero. | Confirma as perguntas §26. |
| F12b-C3 | Comandos de bot e "simular atraso" só existem na versão de depuração. | Ferramentas de teste do Cortex, se compilar o FIKA em depuração. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `class`

`AbstractPing` · `InteractablePing` · `PlayerPing` · `LootContainerPing` · `DoorPing` · `PointPing` · `DeadBodyPing` · `LootItemPing` · `DeathFade_Patch` · `FadeBlackScreen_Patch` · `StartBlackScreenShow_Patch` · `SetBlackImageAlpha_Patch` · `PlayEndGameSound_Patch` · `PlayUISound_Patch` · `TasksExtensions_HandleFinishedTask_Patch1` · `TasksExtensions_HandleFinishedTask_Patch2` · `BasicMicrophoneCapture_UpdateSubscribers_Transpiler` · `DissonanceComms_Start_Patch` · `Player_IDissonancePlayerType_Patch` · `VOIPState` · `AbstractOffState` · `AbstractOffState2` · `OffState` · `ReadyState` · `TalkingState` · `LimitedState` · `BlockedState` · `MicrophoneFailState` · `BannedState` · `LimitChecker` · `LocalPeer`

### `struct`

`TimeState` · `Struct510` · `RemotePeer`

### `interface`

`IPeer`

### `DeathFade_Patch`

`.GetMethod(nameof(DeathFade.DisableEffect))` · `GetTargetMethod` · `Prefix`

### `FadeBlackScreen_Patch`

`.GetMethod(nameof(PreloaderUI.FadeBlackScreen))` · `GetTargetMethod` · `Prefix`

### `StartBlackScreenShow_Patch`

`typeof(PreloaderUI).GetMethod(nameof(PreloaderUI.StartBlackScreenShow))` · `GetTargetMethod` · `Prefix` · `Postfix`

### `SetBlackImageAlpha_Patch`

`typeof(PreloaderUI).GetMethod(nameof(PreloaderUI.SetBlackImageAlpha))` · `GetTargetMethod` · `Prefix` · `Postfix`

### `PlayEndGameSound_Patch`

`.GetMethod(nameof(GUISounds.PlayEndGameSound), [typeof(EEndGameSoundType)])` · `GetTargetMethod` · `Prefix`

### `PlayUISound_Patch`

`.GetMethod(nameof(GUISounds.PlayUISound), [typeof(EUISoundType)])` · `GetTargetMethod` · `Prefix`

### `OpticRetrice_UpdateTransform_Patch`

`typeof(OpticRetrice).GetMethod(nameof(OpticRetrice.UpdateTransform))` · `GetTargetMethod` · `Prefix`

### `PlayerCameraController_LateUpdate_Transpiler`

`typeof(PlayerCameraController).GetMethod(nameof(PlayerCameraController.LateUpdate))` · `GetTargetMethod`

### `WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch`

`typeof(WeaponManagerClass).GetMethod(nameof(WeaponManagerClass.ValidateScopeSmoothZoomUpdate))` · `GetTargetMethod` · `Prefix`

### `WeaponManagerClass_method_12_Patch`

`typeof(WeaponManagerClass).GetMethod(nameof(WeaponManagerClass.method_12))` · `GetTargetMethod` · `Prefix`

### `GClass1640_method_0_Patch`

`.GetMethod(nameof(TransitControllerAbstractClass.method_0))` · `GetTargetMethod` · `Prefix`

### `LabsKeycardDebugPatch`

`.GetMethod(nameof(MainMenuControllerClass.method_53))` · `GetTargetMethod`

### `TestHalloweenPatch`

`.GetMethod(nameof(HalloweenEventVisual.Initialize))` · `GetTargetMethod` · `Prefix`

### `BasicMicrophoneCapture_UpdateSubscribers_Transpiler`

`.GetMethod(nameof(BasicMicrophoneCapture.UpdateSubscribers))` · `GetTargetMethod`

### `FikaCommands`

`BringReplicated` · `SimulateLag` · `SetDowned` · `Heal` · `KillMe` · `DestroyLimb` · `God` · `Extract` · `DespawnAllAI` · `StopTimer` · `GoToBTR` · `SpawnNPC` · `SpawnAirdrop` · `OpenAdminUI` · `Clear` · `CheckForGame` · `LogInfo` · `LogWarning` · `LogError`

### `FikaPing`

`Awake`

### `PingFactory`

`ReceivePing` · `GetPingSound` · `FromPingType`

### `AbstractPing`

`sprites` · `_image` · `_hitPoint` · `_canvasRect` · `_rangeText` · `_displayRange` · `_pingColor` · `_mainPlayer` · `AbstractPing` · `Awake` · `edgePadding` · `Initialize`

### `InteractablePing`

`Initialize`

### `PlayerPing`

`Initialize`

### `LootContainerPing`

`Initialize`

### `DoorPing`

`Initialize`

### `PointPing`

`Initialize`

### `DeadBodyPing`

`Initialize`

### `LootItemPing`

`Initialize`

### `FreeCamera`

`_hidePlayerList` · `_lastSpectatingPlayer` · `_playersTracker` · `OnPlayerSpawned` · `IsPlayerHuman` · `OnPlayerDestroyed` · `OnPlayerDeath` · `UpdatePlayerList` · `IsActive` · `Extracted` · `_lookSensitivity` · `_minFov` · `_isSpectator` · `_currentPlayer` · `_lastKnownPlayerPosition` · `_isFollowing` · `_leftMode` · `_disableInput` · `_showOverlay` · `_nightVision` · `_thermalVision` · `_freeCameraController` · `_yaw` · `_pitch` · `_originalFov` · `_nightVisionActive` · `_thermalVisionActive` · `_freecamUI` · `_coopHandler` · `_players` · `_forwardKey` · `_backKey` · `_leftKey` · `_rightKey` · `_relUpKey` · `_relDownKey` · `_detachKey` · `_upKey` · `_downKey` · `Awake` · `Start` · `ForceAddPlayers` · `KeybindOverlay_SettingChanged` · `SetCurrentPlayer` · `DetachCamera` · `SwitchSpectateMode` · `CycleSpectatePlayers` · `ClearAndAddPlayers` · `mouseScrollAxis` · `mouseAxisX` · `mouseAxisY` · `TogglePlayerList` · `GetNormalizedVector3` · `SetLeftShoulderMode` · `ToggleVision` · `JumpToPlayer` · `AttachToPlayer` · `CheckAndAssignPlayer` · `AttachToMap` · `Attach3rdPerson` · `SetActive` · `SetCameraPosition` · `NormalizeAngle` · `CheckAndResetFov` · `OnDestroy`

### `FreeCameraController`

`CameraMain` · `_playerUI` · `_cameraParent` · `_isSpectator` · `_freeCamScript` · `_uiHidden` · `_effectsCleared` · `_gamePlayerOwner` · `_lastKnownPosition` · `_coopHandler` · `_extractText` · `_extracted` · `_deathFade` · `_deathFadeEnabled` · `_allCullingObjects` · `_previouslyActiveBakeGroups` · `_hasEnabledCulling` · `Awake` · `Start` · `MainPlayer_DiedEvent` · `DeathRoutine` · `ClearEffects` · `ShowExtractMessage` · `ToggleCamera` · `ToggleSpectateCamera` · `ToggleUI` · `SetPlayerToFreecamMode` · `SetPlayerToFirstPersonMode` · `DisableAllCullingObjects` · `EnableAllCullingObjects` · `GetLocalPlayerFromWorld` · `OnDestroy`

### `TasksExtensions_HandleFinishedTask_Patch1`

`GetTargetMethod` · `Prefix`

### `TasksExtensions_HandleFinishedTask_Patch2`

`GetTargetMethod` · `Prefix`

### `TestPatchRundans`

`GetTargetMethod` · `Prefix`

### `DissonanceComms_Start_Patch`

`IsReady` · `GetTargetMethod` · `Prefix`

### `Player_IDissonancePlayerType_Patch`

`GetTargetMethod` · `Prefix`

### `CommandPacket`

`SpawnType` · `SpawnAmount` · `NetId` · `Deserialize` · `Serialize`

### `SpawnItemPacket`

`NetId` · `Deserialize` · `Serialize`

### `FikaCommsNetwork`

`_loopbackBuffers` · `_loopbackQueue` · `CreateClient` · `CreateServer` · `PreprocessPacketToClient` · `PreprocessPacketToServer`

### `FikaVOIPClient`

`_commsNet` · `Connect` · `ReadMessages` · `SendVoiceData` · `SendReliable` · `SendUnreliable`

### `FikaVOIPController`

`_hearingDetectionTime` · `ChangeDevice` · `SetDefaultMicrophone` · `ToggleVOIP` · `method_8` · `_checker` · `_enabled` · `_forceMute` · `_nullable_0` · `LocalPlayer` · `SoundSettings` · `BlockingTime` · `SpeakingSecondsInterval` · `SpeakingSecondsLimit` · `SpeakDelayBetweenLimit` · `Status` · `HasInteraction` · `TalkDetected` · `AbuseNotification` · `_offState` · `_readyState` · `_talkingState` · `_limitedState` · `_blockedState` · `_bannedState` · `_currentState` · `_compositeDisposableClass` · `method_2` · `method_3` · `method_4` · `method_10` · `method_11` · `method_9` · `Dispose` · `ForceMuteVoIP` · `ReportAbuse` · `StopTalk` · `ToggleTalk` · `ReceiveAbuseNotification`

### `VOIPState`

`Status` · `TimeSpan_0` · `vmethod_0` · `ToggleTalk` · `StopTalk` · `vmethod_3` · `vmethod_4`

### `AbstractOffState`

`vmethod_0`

### `AbstractOffState2`

`struct510`

### `OffState`

`vmethod_3`

### `ReadyState`

`vmethod_0` · `ToggleTalk`

### `TalkingState`

`vmethod_0` · `ToggleTalk` · `StopTalk` · `struct510`

### `LimitedState`

`vmethod_0`

### `BlockedState`

`vmethod_0`

### `MicrophoneFailState`

`vmethod_0`

### `BannedState`

`Create` · `vmethod_0`

### `LimitChecker`

`Create` · `_activationsInterval` · `_timeStates` · `_activationsLimit` · `_interval` · `InsertTimeState` · `method_2`

### `TimeState`

`To`

### `Struct510`

`Struct510` · `Created` · `DateTime_1`

### `FikaVOIPPeer`

`GetHashCode` · `ToString` · `Equals`

### `IPeer`

`IsLocal`

### `LocalPeer`

`IsLocal` · `SendData`

### `RemotePeer`

`IsLocal` · `SendData`

### `FikaVOIPServer`

`_peers` · `_fikaComms` · `AddClient` · `ReadMessages` · `SendReliable` · `SendUnreliable`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `FikaCommands`

`SpawnItem` · `Debug`

### `FikaPing`

`Update`

### `AbstractPing`

`Update`

### `FreeCamera`

`_allowSpectateBots`

### `FreeCameraController`

`Update`

### `LabsKeycardDebugPatch`

`Transpile`

### `CommandPacket`

`CommandType`

### `FikaCommsNetwork`

`Update`

### `VOIPState`

`Controller` · `Update`

### `AbstractOffState2`

`Update`

### `OffState`

`Update`

### `TalkingState`

`Update`

### `MicrophoneFailState`

`Update`

### `FikaVOIPController`

`method_12` · `Update`

### `LimitChecker`

`method_1`

### `TimeState`

`From`

### `FikaVOIPServer`

`Update`
