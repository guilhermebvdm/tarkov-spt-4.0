---
title: FIKA — F12a — Interface
mod: Fika.Core 2.3.9 (fork em uso: modded-V4 2.10.6)
date: 2026-11-18
authors: [Saraiva, Claude]
status: escrito pelo Claude (aguarda ok do usuário)
executor: Claude (formato enxuto, §8.1 do procedimento)
---

# FIKA — F12a — Interface

> Fonte: `mods/FIKA/original/Fika-Plugin/Fika.Core`. Lista: [`F12a-lista-arquivos.txt`](F12a-lista-arquivos.txt). Inventário: [`F12a-inventario-membros.md`](F12a-inventario-membros.md) (58 arquivos, 5505 linhas).
> Formato enxuto: descrição por tipo; os membros ficam só no apêndice.
> **Fork:** a partir deste bloco o fork é `modded-V4` 2.10.6. Em 2026-11-17 o `modded-V4-teste-sync` foi migrado inteiro para ele (README do FIKA). Os blocos F01 a F11 citam o nome antigo; o conteúdo é o mesmo.

## 1. Resumo em linguagem simples

- **Quase nada aqui toca os bots.** São telas: menu, procura de partida, carregamento, chat, administração da raid, envio de item e as placas de nome em cima dos jogadores.
- **Placa de nome e barra de vida só existem para humanos**, nunca para bots (`IsObservedAI`, `ObservedPlayer.cs:1538`). Não custa nada por bot.
- **Painel de depuração do FIKA** conta os bots vivos e mostra o número a cada 5 s. Serve de conferência rápida nos testes do Cortex.

## 2. Resposta à pergunta do bloco

**Algo aqui toca os bots, ou custa no host?** Não toca os bots. A placa de nome custa um raio por humano por segundo, no computador de quem vê, com a opção de oclusão ligada (§3).

## 3. Tipos

| Tipo | O que é | Para o Cortex |
|---|---|---|
| `FikaHealthBar`, `HealthBarEffect`, `PlayerPlateUI`, `WorldToScreen` | Placa de nome, vida e efeitos em cima de cada humano observado (`Create`, `FikaHealthBar.cs:57`). Criada só para quem não é bot (`CreateHealthBar`, `ObservedPlayer.cs:1544`). Atualiza a posição na tela a cada frame (`Update`, `FikaHealthBar.cs:76`) e, com oclusão ligada, testa um raio por segundo para esconder a placa atrás de parede (`Raycast`, `FikaHealthBar.cs:129`). | Nada. |
| `DebugUI` | Painel de depuração: jogadores vivos, bots vivos e convidados conectados, atualizado a cada 5 s (`AliveBotsText`, `DebugUI.cs:113`). Conta como bot a cópia marcada como IA no convidado (`IsObservedAI`, `DebugUI.cs:190`). | Conferência rápida do número de bots nos testes. |
| `RaidAdminUIScript`, `RaidAdminUI`, `AdminSettingsUIScript`, `AdminSettingsUI` | Administração: lista de convidados com ping e expulsão, e configurações do servidor. | Nada. |
| `FikaChatUIScript`, `FikaChatUI`, `ChatMessage` | Chat da raid. | Nada. |
| `MainMenuUIScript`, `MainMenuUI`, `MainMenuUIPlayer`, `MatchMakerUIScript`, `MatchMakerUI`, `ListPlayer`, `LobbyEntry`, `ELobbyStatus` | Menu, presença dos amigos e procura de partida. | Nada. |
| `LoadingScreenUI`, `LoadingScreenPlayer` | Tela de carregamento com o progresso de cada jogador (F07 §3). | Nada. |
| `SendItemUI`, `ItemContext_Patch`, `SendItemsPayload`, `AvailableReceiversRequest` | Enviar item a outro jogador pelo menu de contexto. | Nada. |
| `FreecamUI`, `IntUpDown`, `ButtonHandler`, `MultiSelect`, `FikaUIGlobals`, `EFikaPlayerPresence`, `EColor`, `LocaleUtils`, `FikaLocalization` | Peças de tela, cores, textos traduzidos e utilitários. | Nada. |
| Patches de tela (`UI/Patches`) | Ajustam telas do jogo para o coop: botões de pronto, troca de modo, conquistas, mercado, barra do menu, resultado da raid, telas de carregamento e de aceitar partida. | Nada. |

## 4. Fork em uso — `modded-V4` 2.10.6

Quatro arquivos mudam: menu principal, procura de partida (senha da partida, item 010 do FIKA), cores e entrada de lista de partida. Nada ligado a bots.

## 5. Defeitos

Nenhum ligado a bots ou ao custo no host.

## 6. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F12a-C1 | Placa de nome e barra de vida só para humanos. | Nenhum custo por bot. |
| F12a-C2 | O painel de depuração do FIKA mostra os bots vivos a cada 5 s. | Usar como conferência nos testes do Cortex. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `class`

`AchievementView_Show_Patch` · `AchievementsScreen_Show_Patch` · `ChangeGameModeButton_Patch` · `CoopSettingsWindow_Show_Patch` · `DisableInsuranceReadyButton_Patch` · `DisableMatchSettingsReadyButton_Patch` · `DisableReadyButton_Patch` · `DisconnectButton_Patch` · `FikaVersionLabel_Patch` · `LoadingLootPatch` · `MapCachingPatch` · `MapLoadingPatch` · `MainMenuControllerClass_method_55_Patch` · `GClass3871_ShowAction_Patch` · `HideoutPlayerOwner_SetPointOfView_Patch` · `MenuScreen_Awake_Patch` · `MenuScreen_method_9_Patch` · `RagfairScreen_Show_Patch` · `MatchmakerAcceptScreen_Awake_Patch` · `MatchmakerAcceptScreen_Show_Patch` · `MatchmakerOfflineRaidScreen_Show_Patch` · `MatchmakerOfflineRaidScreen_Close_Patch` · `MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch` · `MenuTaskBar_Patch` · `PartyInfoPanel_Show_Patch` · `RaidSettingsWindow_Show_Patch` · `RaidSettingsWindow_method_8_Patch` · `SessionResultExitStatus_Show_Patch` · `TarkovApplication_method_16_Patch`

### `FikaUIGlobals`

`.GetMethod("Show")` · `_keyValuePairs` · `CreateOverlayText` · `ShowFikaMessage` · `GetHexByColor` · `ColorizeText` · `BoldText` · `FormattedTime`

### `AchievementView_Show_Patch`

`.GetMethod(nameof(AchievementView.Show))` · `GetTargetMethod` · `Postfix`

### `AchievementsScreen_Show_Patch`

`typeof(AchievementsScreen).GetMethod(nameof(AchievementsScreen.Show))` · `GetTargetMethod` · `Postfix`

### `ChangeGameModeButton_Patch`

`typeof(ChangeGameModeButton).GetMethod(nameof(ChangeGameModeButton.Show))` · `GetTargetMethod` · `PrefixChange`

### `CoopSettingsWindow_Show_Patch`

`typeof(CoopSettingsWindow).GetMethod(nameof(CoopSettingsWindow.Show))` · `GetTargetMethod` · `Postfix`

### `DisableInsuranceReadyButton_Patch`

`typeof(MatchmakerInsuranceScreen).GetMethod(nameof(MatchmakerInsuranceScreen.Awake))` · `GetTargetMethod` · `Postfix`

### `DisableMatchSettingsReadyButton_Patch`

`typeof(MatchmakerOfflineRaidScreen).GetMethod(nameof(MatchmakerOfflineRaidScreen.Awake))` · `GetTargetMethod` · `Postfix`

### `DisableReadyButton_Patch`

`typeof(MatchMakerSelectionLocationScreen).GetMethod(nameof(MatchMakerSelectionLocationScreen.Awake))` · `GetTargetMethod` · `Postfix`

### `DisconnectButton_Patch`

`typeof(MenuScreen).GetMethod(nameof(MenuScreen.method_11))` · `GetTargetMethod` · `Prefix`

### `FikaVersionLabel_Patch`

`typeof(VersionNumberClass).GetMethod(nameof(VersionNumberClass.Create),` · `_versionLabel` · `_versionNumberTraverse` · `_officialVersion` · `GetTargetMethod` · `PatchPostfix` · `UpdateVersionLabel`

### `ItemContext_Patch`

`.GetMethod(nameof(SimpleContextMenu.method_0))` · `_lastIndex` · `_uiFixesParent` · `GetTargetMethod` · `Prefix`

### `MainMenuControllerClass_method_55_Patch`

`.GetMethod(nameof(MainMenuControllerClass.method_55))` · `GetTargetMethod` · `Prefix`

### `GClass3871_ShowAction_Patch`

`.GetMethod(nameof(GClass3871.ShowAction))` · `GetTargetMethod` · `Postfix`

### `HideoutPlayerOwner_SetPointOfView_Patch`

`.GetMethod(nameof(HideoutPlayerOwner.SetPointOfView))` · `GetTargetMethod` · `Postfix`

### `MenuScreen_Awake_Patch`

`.GetMethod(nameof(MenuScreen.Awake))` · `GetTargetMethod` · `Postfix`

### `MenuScreen_method_9_Patch`

`.GetMethod(nameof(MenuScreen.method_9))` · `GetTargetMethod` · `Postfix`

### `RagfairScreen_Show_Patch`

`.GetMethod(nameof(RagfairScreen.Show))` · `GetTargetMethod` · `Postfix`

### `MatchmakerAcceptScreen_Awake_Patch`

`.GetMethod(nameof(MatchMakerAcceptScreen.Awake))` · `GetTargetMethod` · `PatchPrefix`

### `MatchmakerAcceptScreen_Show_Patch`

`typeof(MatchMakerAcceptScreen).GetMethods(BindingFlags.Public \| BindingFlags.Instance)` · `GetTargetMethod` · `Prefix` · `Postfix`

### `MatchmakerOfflineRaidScreen_Close_Patch`

`.GetMethod(nameof(MatchmakerOfflineRaidScreen.Close))` · `GetTargetMethod` · `Prefix`

### `MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch`

`typeof(MatchmakerPlayerControllerClass).GetMethod(nameof(MatchmakerPlayerControllerClass.GetCoopBlockReason))` · `GetTargetMethod` · `Prefix`

### `MenuTaskBar_Patch`

`typeof(MenuTaskBar).GetMethod(nameof(MenuTaskBar.Awake))` · `_lastDownload` · `GetTargetMethod` · `Postfix`

### `PartyInfoPanel_Show_Patch`

`.GetMethod(nameof(PartyInfoPanel.Show))` · `GetTargetMethod` · `Prefix` · `Postfix`

### `RaidSettingsWindow_Show_Patch`

`.GetMethod(nameof(RaidSettingsWindow.Show))` · `GetTargetMethod` · `Prefix`

### `RaidSettingsWindow_method_8_Patch`

`.GetMethod(nameof(RaidSettingsWindow.method_8))` · `GetTargetMethod` · `Prefix`

### `SessionResultExitStatus_Show_Patch`

`typeof(SessionResultExitStatus).GetMethod(nameof(SessionResultExitStatus.Show), [typeof(Profile),` · `GetTargetMethod` · `PatchPostfix`

### `TarkovApplication_method_16_Patch`

`.GetMethod(nameof(TarkovApplication.method_16))` · `GetTargetMethod` · `Postfix`

### `FikaHealthBar`

`_ignoredTypes` · `_tweenLength` · `_currentPlayer` · `_camera` · `_mainPlayer` · `_playerPlate` · `_effectIcons` · `_effects` · `_counter` · `_updatePos` · `_canvasRect` · `_lastFinalAlpha` · `_plateRectTransform` · `_alphaGroup` · `_neckBone` · `_bodyParts` · `_destroyedLimbs` · `_showLimbs` · `_downed` · `_updateDowned` · `_downedTimer` · `_checkLayers` · `_playerLayer` · `UpdateDowned` · `ToggleRevive` · `CheckForOcclusion` · `UpdateScreenSpacePosition` · `ToggleHealthControllerEvents` · `ToggleNamePlate` · `ShowBrokenLimbs_SettingChanged` · `UseHealthNumber_SettingChanged` · `HealthController_EffectRemovedEvent` · `HealthController_EffectAddedEvent` · `ShowEffects_SettingChanged` · `HealthController_DiedEvent` · `HealthController_BodyPartRestoredEvent` · `HealthController_BodyPartDestroyedEvent` · `HealthController_HealthChangedEvent` · `UsePlateFactionSide_SettingChanged` · `HideHealthBar_SettingChanged` · `UseNamePlates_SettingChanged` · `AddEffect` · `RefreshLimbs` · `HandleLimb` · `AddAllActiveEffects` · `RemoveAllActiveEffects` · `UpdateHealth` · `UpdateHealthBarColor` · `UpdateColorImage` · `UpdateColorTextMeshProUGUI` · `ToggleDowned` · `SetPlayerPlateHealthVisibility` · `SetPlayerPlateFactionVisibility` · `OnDestroy`

### `HealthBarEffect`

`Amount` · `EffectType` · `EffectImage` · `TMPText` · `_effectObject` · `Init` · `Remove` · `IncreaseAmount` · `DecreaseAmount`

### `PlayerPlateUI`

`ScalarObjectScreen` · `playerNameScreen` · `healthBarBackgroundScreen` · `healthBarScreen` · `healthNumberBackgroundScreen` · `healthNumberScreen` · `downedStateBackgroundScreen` · `downedStateScreen` · `downedStateTimerScreen` · `usecPlateScreen` · `bearPlateScreen` · `EffectsBackground` · `EffectImageTemplate` · `AlphaGroup` · `Skeleton` · `Head` · `LeftArm` · `RightArm` · `LeftLeg` · `RightLeg` · `Chest` · `Stomach` · `SetNameText` · `SetHealthNumberText`

### `LocaleUtils`

`_bossNames` · `IsBoss` · `RECEIVED_SHARED_QUEST_PROGRESS` · `RECEIVED_SHARED_ITEM_PICKUP` · `RECEIVED_SHARED_ITEM_PLANT` · `RECEIVE_PING` · `RECEIVE_PING_OBJECT` · `RANDOM_SPAWNPOINTS` · `METABOLISM_DISABLED` · `PLAYER_MIA` · `KILLED_BOSS` · `GROUP_MEMBER_SPAWNED` · `GROUP_MEMBER_EXTRACTED` · `GROUP_MEMBER_DIED_FROM` · `GROUP_MEMBER_DIED` · `CONNECTED_TO_SERVER` · `SERVER_STARTED` · `NO_VALID_IP` · `RECONNECT_REQUESTED` · `PEER_CONNECTED` · `PEER_DISCONNECTED` · `CONNECTING_TO_SESSION` · `MISSING_KEY_FOR_LOCATION` · `ITEM_BLACKLISTED` · `ITEM_CONTAINS_BLACKLISTED` · `SAVED_PROFILE` · `UNKNOWN_ERROR` · `HOST_CANNOT_EXTRACT` · `HOST_CANNOT_EXTRACT_MENU` · `HOST_WAIT_5_SECONDS` · `STARTING_RAID` · `LOST_CONNECTION` · `STARTING_RAID_ON_DEDICATED` · `UI_SENDITEM_HEADER` · `UI_SENDITEM_BUTTON` · `UI_MM_RAIDSHEADER` · `UI_MM_HOST_BUTTON` · `UI_MM_JOIN_BUTTON` · `UI_MM_SELECT_AMOUNT_HEADER` · `UI_MM_SESSION_SETTINGS_HEADER` · `UI_MM_SELECT_AMOUNT_DESCRIPTION` · `UI_MM_USE_DEDICATED_HOST` · `UI_MM_START_BUTTON` · `UI_MM_LOADING_HEADER` · `UI_MM_LOADING_DESCRIPTION` · `UI_MM_JOIN_AS_SPECTATOR` · `UI_MM_JOIN_AS_SPECTATOR_DESCRIPTION` · `UI_START_RAID` · `UI_START_RAID_DESCRIPTION` · `UI_CANNOT_JOIN_RAID_OTHER_MAP` · `UI_CANNOT_JOIN_RAID_OTHER_TIME` · `UI_CANNOT_JOIN_RAID_SCAV_AS_PMC` · `UI_CANNOT_JOIN_RAID_PMC_AS_SCAV` · `UI_HOST_STILL_LOADING` · `UI_RAID_IN_PROGRESS` · `UI_REJOIN_RAID` · `UI_CANNOT_REJOIN_RAID_DIED` · `UI_JOIN_RAID` · `UI_ERROR_CONNECTING` · `UI_UNABLE_TO_CONNECT` · `UI_PINGER_START_FAIL` · `UI_REFRESH_RAIDS` · `UI_DEDICATED_ERROR` · `UI_ERROR_FORCE_IP_HEADER` · `UI_ERROR_FORCE_IP` · `UI_ERROR_BIND_IP_HEADER` · `UI_ERROR_BIND_IP` · `UI_NO_DEDICATED_CLIENTS` · `UI_HOST_RAID_TOOLTIP` · `UI_WAIT_FOR_HOST_START_RAID` · `UI_WAIT_FOR_HOST_FINISH_INIT` · `UI_WAIT_FOR_OTHER_PLAYERS` · `UI_RETRIEVE_SPAWN_INFO` · `UI_RETRIEVE_LOOT` · `UI_WAIT_FOR_HOST_INIT` · `UI_RECONNECTING` · `UI_RETRIEVE_EXFIL_DATA` · `UI_RETRIEVE_INTERACTABLES` · `UI_INIT_COOP_GAME` · `UI_WAIT_FOR_PLAYER` · `UI_WAIT_FOR_PLAYERS` · `UI_TOS_LONG` · `UI_ALL_PLAYERS_JOINED` · `UI_WAITING_FOR_CONNECT` · `UI_ERROR_CONNECTING_TO_RAID` · `UI_FINISHING_RAID_INIT` · `UI_SYNC_THROWABLES` · `UI_SYNC_INTERACTABLES` · `UI_SYNC_LAMP_STATES` · `UI_SYNC_WINDOWS` · `UI_RECEIVE_OWN_PLAYERS` · `UI_FINISH_RECONNECT` · `FREECAM_ENABLED` · `FREECAM_DISABLED` · `UI_RAID_SETTINGS_DESCRIPTION` · `UI_COOP_GAME_MODE` · `UI_COOP_RAID_SETTINGS` · `UI_FIKA_ALWAYS_COOP` · `UI_UPNP_FAILED` · `UI_INIT_WEATHER` · `UI_SCAV_NOT_READY` · `UI_NOTIFICATION_STARTED_RAID` · `UI_NOTIFICATION_RECEIVED_ITEM` · `UI_NOTIFICATION_RECEIVED_ITEM_STACK` · `UI_NOTIFICATION_RECEIVED_MULTIPLE_ITEMS` · `UI_NOTIFICATION_RAIDSETTINGS_DISABLED` · `UI_EXTRACT_MESSAGE` · `UI_DOWNLOAD_PROFILE` · `UI_LOCALE_ERROR_HEADER` · `UI_LOCALE_ERROR_DESCRIPTION` · `UI_ERROR_HOST_EFT_MISMATCH` · `UI_ERROR_HOST_FIKA_MISMATCH` · `UI_PLAYER_CONNECTED` · `UI_PLAYER_DISCONNECTED` · `UI_DISABLED_BY_HOST` · `UI_ERROR_RAID_INIT` · `UI_HEADLESS_CONNECTED` · `UI_REVIVE_PLAYER` · `UI_REVIVING_PLAYER` · `UI_REVIVING_DOWNED` · `UI_REVIVING_BEING_REVIVED` · `UI_REVIVING_BEING_REVIVED_BY` · `UI_REVIVING_BLEEDING_OUT` · `UI_REVIVING_GIVE_UP` · `UI_REVIVING_GIVING_UP` · `UI_REVIVING_BEEN_DOWNED` · `UI_REVIVING_BEEN_REVIVED` · `UI_MMUI_ONLINE_PLAYERS` · `UI_MMUI_IN_MENU` · `UI_MMUI_IN_RAID` · `UI_MMUI_IN_STASH` · `UI_MMUI_IN_HIDEOUT` · `UI_MMUI_IN_FLEA` · `UI_MMUI_RAID_DETAILS` · `UI_MOD_VERIFY_FAIL` · `BEPINEX_H_ADVANCED` · `BEPINEX_H_COOP` · `BEPINEX_H_COOP_NAME_PLATES` · `BEPINEX_H_COOP_QUEST_SHARING` · `BEPINEX_H_COOP_PINGING` · `BEPINEX_H_COOP_DEBUG` · `BEPINEX_H_PERFORMANCE` · `BEPINEX_H_PERFORMANCE_BOTS` · `BEPINEX_H_NETWORK` · `BEPINEX_H_GAMEPLAY` · `BEPINEX_OFFICIAL_VERSION_T` · `BEPINEX_OFFICIAL_VERSION_D` · `BEPINEX_USE_HEADLESS_T` · `BEPINEX_USE_HEADLESS_D` · `BEPINEX_SHOW_FEED_T` · `BEPINEX_SHOW_FEED_D` · `BEPINEX_AUTO_EXTRACT_T` · `BEPINEX_AUTO_EXTRACT_D` · `BEPINEX_SHOW_EXTRACT_MESSAGE_T` · `BEPINEX_SHOW_EXTRACT_MESSAGE_D` · `BEPINEX_SHOW_PLAYER_LIST_T` · `BEPINEX_SHOW_PLAYER_LIST_D` · `BEPINEX_EXTRACT_KEY_T` · `BEPINEX_EXTRACT_KEY_D` · `BEPINEX_ENABLE_CHAT_T` · `BEPINEX_ENABLE_CHAT_D` · `BEPINEX_CHAT_KEY_T` · `BEPINEX_CHAT_KEY_D` · `BEPINEX_ENABLE_ONLINE_PLAYER_T` · `BEPINEX_ENABLE_ONLINE_PLAYER_D` · `BEPINEX_ONLINE_PLAYERS_SCALE_T` · `BEPINEX_ONLINE_PLAYERS_SCALE_D` · `BEPINEX_USE_NAME_PLATES_T` · `BEPINEX_USE_NAME_PLATES_D` · `BEPINEX_HIDE_HEALTH_BAR_T` · `BEPINEX_HIDE_HEALTH_BAR_D` · `BEPINEX_USE_PERCENT_T` · `BEPINEX_USE_PERCENT_D` · `BEPINEX_SHOW_EFFECTS_T` · `BEPINEX_SHOW_EFFECTS_D` · `BEPINEX_SHOW_FACTION_ICON_T` · `BEPINEX_SHOW_FACTION_ICON_D` · `BEPINEX_HIDE_IN_OPTIC_T` · `BEPINEX_HIDE_IN_OPTIC_D` · `BEPINEX_OPTIC_USE_ZOOM_T` · `BEPINEX_OPTIC_USE_ZOOM_D` · `BEPINEX_DEC_OPAC_PERI_T` · `BEPINEX_DEC_OPAC_PERI_D` · `BEPINEX_NAME_PLATE_SCALE_T` · `BEPINEX_NAME_PLATE_SCALE_D` · `BEPINEX_ADS_OPAC_T` · `BEPINEX_ADS_OPAC_D` · `BEPINEX_MAX_DISTANCE_T` · `BEPINEX_MAX_DISTANCE_D` · `BEPINEX_MIN_OPAC_T` · `BEPINEX_MIN_OPAC_D` · `BEPINEX_MIN_PLATE_SCALE_T` · `BEPINEX_MIN_PLATE_SCALE_D` · `BEPINEX_USE_OCCLUSION_T` · `BEPINEX_USE_OCCLUSION_D` · `BEPINEX_HEALTHCOLOR_FULL_T` · `BEPINEX_HEALTHCOLOR_FULL_D` · `BEPINEX_HEALTHCOLOR_LOW_T` · `BEPINEX_HEALTHCOLOR_LOW_D` · `BEPINEX_NAMEPLATECOLOR_T` · `BEPINEX_NAMEPLATECOLOR_D` · `BEPINEX_SHOWBROKENLIMBS_T` · `BEPINEX_SHOWBROKENLIMBS_D` · `BEPINEX_QUEST_TYPES_T` · `BEPINEX_QUEST_TYPES_D` · `BEPINEX_QS_NOTIFICATIONS_T` · `BEPINEX_QS_NOTIFICATIONS_D` · `BEPINEX_EASY_KILL_CONDITIONS_T` · `BEPINEX_EASY_KILL_CONDITIONS_D` · `BEPINEX_SHARED_KILL_XP_T` · `BEPINEX_SHARED_KILL_XP_D` · `BEPINEX_SHARED_BOSS_XP_T` · `BEPINEX_SHARED_BOSS_XP_D` · `BEPINEX_PING_SYSTEM_T` · `BEPINEX_PING_SYSTEM_D` · `BEPINEX_PING_BUTTON_T` · `BEPINEX_PING_BUTTON_D` · `BEPINEX_PING_COLOR_T` · `BEPINEX_PING_COLOR_D` · `BEPINEX_PING_SIZE_T` · `BEPINEX_PING_SIZE_D` · `BEPINEX_PING_TIME_T` · `BEPINEX_PING_TIME_D` · `BEPINEX_PING_ANIMATION_T` · `BEPINEX_PING_ANIMATION_D` · `BEPINEX_PING_OPTICS_T` · `BEPINEX_PING_OPTICS_D` · `BEPINEX_PING_OPTIC_ZOOM_T` · `BEPINEX_PING_OPTIC_ZOOM_D` · `BEPINEX_PING_SCALE_DISTANCE_T` · `BEPINEX_PING_SCALE_DISTANCE_D` · `BEPINEX_PING_MIN_OPAC_T` · `BEPINEX_PING_MIN_OPAC_D` · `BEPINEX_PING_RANGE_T` · `BEPINEX_PING_RANGE_D` · `BEPINEX_PING_SOUND_T` · `BEPINEX_PING_SOUND_D` · `BEPINEX_REVIVE_GIVE_UP_KEY_T` · `BEPINEX_REVIVE_GIVE_UP_KEY_D` · `BEPINEX_FREE_CAM_BUTTON_T` · `BEPINEX_FREE_CAM_BUTTON_D` · `BEPINEX_SPECTATE_BOTS_T` · `BEPINEX_SPECTATE_BOTS_D` · `BEPINEX_AZERTY_MODE_T` · `BEPINEX_AZERTY_MODE_D` · `BEPINEX_DRONE_MODE_T` · `BEPINEX_DRONE_MODE_D` · `BEPINEX_KEYBIND_OVERLAY_T` · `BEPINEX_KEYBIND_OVERLAY_D` · `BEPINEX_DYNAMIC_AI_T` · `BEPINEX_DYNAMIC_AI_D` · `BEPINEX_DYNAMIC_AI_RANGE_T` · `BEPINEX_DYNAMIC_AI_RANGE_D` · `BEPINEX_DYNAMIC_AI_RATE_T` · `BEPINEX_DYNAMIC_AI_RATE_D` · `BEPINEX_DYNAMIC_AI_NO_SNIPERS_T` · `BEPINEX_DYNAMIC_AI_NO_SNIPERS_D` · `BEPINEX_FIKA_GC_T` · `BEPINEX_FIKA_GC_D` · `BEPINEX_ENFORCED_SPAWN_LIMITS_T` · `BEPINEX_ENFORCED_SPAWN_LIMITS_D` · `BEPINEX_DESPAWN_FURTHEST_T` · `BEPINEX_DESPAWN_FURTHEST_D` · `BEPINEX_DESPAWN_ONLY_SCAVS_T` · `BEPINEX_DESPAWN_ONLY_SCAVS_D` · `BEPINEX_DESPAWN_MIN_DISTANCE_T` · `BEPINEX_DESPAWN_MIN_DISTANCE_D` · `BEPINEX_MAX_BOTS_T` · `BEPINEX_MAX_BOTS_D` · `BEPINEX_NATIVE_SOCKETS_T` · `BEPINEX_NATIVE_SOCKETS_D` · `BEPINEX_FORCE_IP_T` · `BEPINEX_FORCE_IP_D` · `BEPINEX_FORCE_BIND_IP_T` · `BEPINEX_FORCE_BIND_IP_D` · `BEPINEX_UDP_PORT_T` · `BEPINEX_UDP_PORT_D` · `BEPINEX_USE_UPNP_T` · `BEPINEX_USE_UPNP_D` · `BEPINEX_USE_NAT_PUNCH_T` · `BEPINEX_USE_NAT_PUNCH_D` · `BEPINEX_USE_FIKA_NAT_PUNCH_SERVER_T` · `BEPINEX_USE_FIKA_NAT_PUNCH_SERVER_D` · `BEPINEX_CONNECTION_TIMEOUT_T` · `BEPINEX_CONNECTION_TIMEOUT_D` · `BEPINEX_SEND_RATE_T` · `BEPINEX_SEND_RATE_D` · `BEPINEX_SMOOTHING_RATE_T` · `BEPINEX_SMOOTHING_RATE_D` · `BEPINEX_NET_MULTITHREAD_T` · `BEPINEX_NET_MULTITHREAD_D` · `BEPINEX_NET_VOIP_T` · `BEPINEX_NET_VOIP_D` · `BEPINEX_DISABLE_BOT_METABOLISM_T` · `BEPINEX_DISABLE_BOT_METABOLISM_D` · `BEPINEX_STRICT_INVENTORY_SYNC_T` · `BEPINEX_STRICT_INVENTORY_SYNC_D`

### `MultiSelect`

`_requiredVersion` · `_emptyArray` · `_uIFixesLoaded` · `_multiSelectType` · `_getCountMethod` · `_getItemsMethod` · `_applyMethod` · `Apply`

### `WorldToScreen`

`ProjectToCanvas` · `IsZoomedOpticAiming` · `GetScopeZoomLevel` · `TargetOutOfSight` · `OutOfRangeIndicatorPosition` · `RotationOutOfSightTargetIndicator`

### `AdminSettingsUI`

`FriendlyFireCheck` · `FreecamCheck` · `SpectateFreecamCheck` · `SharedQuestProgressionCheck` · `AverageLevelCheck` · `ApplyButton` · `CloseButton`

### `AdminSettingsUIScript`

`_adminSettingsUI` · `Start` · `OnDestroy` · `ApplySettings`

### `ButtonHandler`

`_handleImage` · `_handleText` · `_fixedUpdateAwaiter` · `_alphaModifier` · `Awake` · `Start` · `FadeButton` · `ShowButton` · `OnPointerEnter` · `OnPointerExit`

### `DebugUI`

`AlivePlayersText` · `ClientsText` · `PingText` · `RTTText` · `ServerFPSText` · `Border` · `Frame` · `_serverHeight` · `_clientHeight` · `_server` · `_coopHandler` · `_frameCounter` · `_isServer` · `_alivePlayers` · `_aliveBots` · `DefaultColor` · `Awake` · `GetServerFPSColor` · `GetRTTColor` · `GetPingColor` · `CheckAndAdd` · `OnEnable` · `OnDisable` · `AddPlayer` · `PlayerDied` · `AddBot` · `BotDied`

### `FikaChatUI`

`ChatText` · `MessageText` · `InputField` · `ScrollView` · `SendButton` · `CloseButton`

### `FikaChatUIScript`

`IsActive` · `_fikaChatUI` · `_chatMessages` · `_stringBuilder` · `_nickname` · `_isServer` · `_shouldClose` · `_closeTimer` · `_closeThreshold` · `_isActive` · `_mainScreen` · `Awake` · `Start` · `AddMessage` · `OnSubmit` · `OpenChat` · `CloseChat` · `OpenAndSelectInput` · `ToggleChat` · `SendMessage` · `SelectInput` · `OnDestroy` · `TranslateCommand` · `TranslateAxes` · `ShouldLockCursor`

### `ChatMessage`

`_sender` · `_message`

### `FreecamUI`

`OverlayGroup` · `JumpText` · `SwapMode` · `DetachText` · `TeleportText` · `VisionText` · `CullingText` · `InputText` · `TurboText` · `PlayerList` · `ListOfPlayers` · `ListPlayerPrefab`

### `IntUpDown`

`IncreaseAmount` · `DecreaseAmount`

### `ListPlayer`

`BackgroundBorder` · `Background` · `HPText` · `NameText` · `FactionText` · `HPBackground` · `NameBackground` · `FactionBackground` · `_tweenLength` · `_lastHealth` · `ManualUpdate` · `Init` · `GetPlayerRole` · `GetRoleColor` · `ToggleBackground` · `UpdateHealth`

### `LoadingScreenPlayer`

`Nickname` · `Percentage` · `ProgressBar` · `_division` · `_tweenDuration` · `_progress` · `SetNickname` · `SetProgress`

### `LoadingScreenUI`

`Instance` · `LoadingPlayerPrefab` · `Stack` · `_loadingPlayers` · `Awake` · `ReInitAfterTransit` · `GetPlayersPacket` · `GetLatestStates` · `UpdateAndBroadcast` · `SetProgress` · `AddPlayer` · `DeletePlayer` · `OnDestroy` · `ClearData`

### `MainMenuUI`

`RefreshButton` · `Label` · `PlayerTemplate` · `UpdateLabel`

### `MainMenuUIPlayer`

`PlayerName` · `PlayerLevel` · `PlayerStatus` · `StatusImage` · `JoinButton` · `SetActivity` · `SetImageColor`

### `MainMenuUIScript`

`_instance` · `_queryRoutine` · `_mainMenuUI` · `_playerTemplate` · `_userInterface` · `_players` · `_lastRefresh` · `_lastSet` · `_transformToScale` · `_backendSession` · `_joinInProgress` · `_joinInProgressLock` · `_minSecondsToWait` · `Start` · `OnEnable` · `OnDisable` · `CreateMainMenuUI` · `ManualRefresh` · `QueryPlayers` · `ClearAndQueryPlayers` · `ConvertToTime` · `IsStaticTimeLocation` · `SetupPlayers` · `ScavBlocked` · `UpdatePresence`

### `MatchMakerUI`

`ServerBrowserPanel` · `RefreshButton` · `RaidGroupHostButton` · `RaidGroupDefaultToClone` · `DediSelection` · `StartButton` · `CloseButton` · `DedicatedToggle` · `LoadingImage` · `SpectatorToggle` · `RaidsText` · `JoinText` · `HostRaidText` · `SelectAmountText` · `UseDedicatedHostText` · `StartText` · `LoadingAnimationText` · `LoadingScreenHeaderText` · `LoadingScreenInfoText` · `JoinAsSpectatorText` · `HeadlessSelection` · `Awake`

### `MatchMakerUIScript`

`_fikaMatchMakerUi` · `_matches` · `_matchesListObjects` · `_stopQuery` · `_newBackButton` · `_profileId` · `_lastRefreshed` · `_started` · `_serverQueryRoutine` · `_dotTimer` · `_dotCount` · `_mmGameObject` · `_dotInterval` · `AcceptButton` · `RaidSettings` · `BackButton` · `OnEnable` · `OnDisable` · `Start` · `DestroyThis` · `OnDestroy` · `CreateMatchMakerUI` · `ToggleLoading` · `AutoRefresh` · `ManualRefresh` · `JoinMatch` · `RefreshUI` · `ServerQuery`

### `RaidAdminUI`

`ClientSelection` · `CloseButton` · `InfoPane` · `HeaderText` · `SentPacketsText` · `ReceivedPacketsText` · `SentDataText` · `ReceivedDataText` · `PacketLossText` · `PacketLossPercentText` · `KickButton`

### `RaidAdminUIScript`

`_raidAdminUI` · `_server` · `_netManager` · `_currentPeer` · `_counter` · `_counterThreshold` · `_peers` · `Awake` · `OnDestroy` · `UpdatePeerData` · `FormatBytes` · `OnKickButton` · `OnClientSelection` · `ResetInfoPane` · `Show` · `ShowRoutine` · `RefreshOptions` · `Close` · `ShouldLockCursor` · `TranslateAxes` · `TranslateCommand` · `Toggle`

### `SendItemUI`

`CloseButton` · `SendButton` · `PlayersDropdown` · `PlayersFilter` · `Awake`

### `AvailableReceiversRequest`

`Id`

### `FikaLocalization`

`TermsOfService` · `TermsOfServiceAccepted`

### `None`

`ServerId` · `HostUsername` · `PlayerCount` · `Location` · `Side` · `Time` · `Players` · `IsHeadless` · `HeadlessRequesterNickname`

### `SendItemsPayload`

`Action` · `ItemIds` · `Target`

### `LoadingLootPatch`

`GetTargetMethod` · `Postfix`

### `MapCachingPatch`

`GetTargetMethod` · `Postfix`

### `MapLoadingPatch`

`GetTargetMethod` · `Postfix`

### `MatchmakerOfflineRaidScreen_Show_Patch`

`GetTargetMethod` · `Postfix`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `FikaHealthBar`

`Create` · `CreateHealthBar`

### `AdminSettingsUIScript`

`Create`

### `DebugUI`

`AliveBotsText` · `Update`

### `FikaChatUIScript`

`Update` · `Create`

### `MatchMakerUIScript`

`Update`

### `RaidAdminUIScript`

`Create`

### `None`

`LobbyEntry` · `Status`
