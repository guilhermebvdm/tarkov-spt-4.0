# Inventário — FIKA F12a

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **58** · Linhas: **5505**
- Tipos: **63**
- Ocorrências de patch (atributos + alvos): **65**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs` | 728 | FikaHealthBar, HealthBarEffect | | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs` | 45 | PlayerPlateUI | | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs` | 353 | LocaleUtils | | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs` | 122 | MultiSelect | | |
| `Fika-Plugin/Fika.Core/Main/Utils/WorldToScreen.cs` | 133 | WorldToScreen | | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUI.cs` | 13 | AdminSettingsUI | | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUIScript.cs` | 73 | AdminSettingsUIScript | | |
| `Fika-Plugin/Fika.Core/UI/Custom/ButtonHandler.cs` | 71 | ButtonHandler | | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs` | 240 | DebugUI | | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUI.cs` | 12 | FikaChatUI | | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs` | 265 | FikaChatUIScript, ChatMessage | | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs` | 18 | FreecamUI | | |
| `Fika-Plugin/Fika.Core/UI/Custom/IntUpDown.cs` | 32 | IntUpDown | | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs` | 180 | ListPlayer | | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenPlayer.cs` | 35 | LoadingScreenPlayer | | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs` | 134 | LoadingScreenUI | | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUI.cs` | 15 | MainMenuUI | | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIPlayer.cs` | 41 | MainMenuUIPlayer | | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs` | 424 | MainMenuUIScript | | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs` | 48 | MatchMakerUI | | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs` | 675 | MatchMakerUIScript | | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs` | 19 | RaidAdminUI | | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs` | 239 | RaidAdminUIScript | | |
| `Fika-Plugin/Fika.Core/UI/Custom/SendItemUI.cs` | 27 | SendItemUI | | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs` | 316 | FikaUIGlobals, EFikaPlayerPresence, EColor | | |
| `Fika-Plugin/Fika.Core/UI/Models/AvailableReceiversRequest.cs` | 10 | AvailableReceiversRequest | | |
| `Fika-Plugin/Fika.Core/UI/Models/FikaLocalization.cs` | 7 | FikaLocalization | | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs` | 49 | ELobbyStatus | | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementView_Show_Patch.cs` | 24 | AchievementView_Show_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementsScreen_Show_Patch.cs` | 23 | AchievementsScreen_Show_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/ChangeGameModeButton_Patch.cs` | 27 | ChangeGameModeButton_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/CoopSettingsWindow_Show_Patch.cs` | 25 | CoopSettingsWindow_Show_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableInsuranceReadyButton_Patch.cs` | 28 | DisableInsuranceReadyButton_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableMatchSettingsReadyButton_Patch.cs` | 28 | DisableMatchSettingsReadyButton_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableReadyButton_Patch.cs` | 28 | DisableReadyButton_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisconnectButton_Patch.cs` | 32 | DisconnectButton_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/FikaVersionLabel_Patch.cs` | 72 | FikaVersionLabel_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs` | 218 | ItemContext_Patch, SendItemsPayload | | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/LoadingLootPatch.cs` | 24 | LoadingLootPatch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapCachingPatch.cs` | 22 | MapCachingPatch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapLoadingPatch.cs` | 23 | MapLoadingPatch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuControllerClass_method_55_Patch.cs` | 23 | MainMenuControllerClass_method_55_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/GClass3871_ShowAction_Patch.cs` | 30 | GClass3871_ShowAction_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/HideoutPlayerOwner_SetPointOfView_Patch.cs` | 24 | HideoutPlayerOwner_SetPointOfView_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_Awake_Patch.cs` | 21 | MenuScreen_Awake_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_method_9_Patch.cs` | 24 | MenuScreen_method_9_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/RagfairScreen_Show_Patch.cs` | 24 | RagfairScreen_Show_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Awake_Patch.cs` | 34 | MatchmakerAcceptScreen_Awake_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Show_Patch.cs` | 37 | MatchmakerAcceptScreen_Show_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Awake_Patch.cs` | 34 | MatchmakerOfflineRaidScreen_Show_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Close_Patch.cs` | 24 | MatchmakerOfflineRaidScreen_Close_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch.cs` | 23 | MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/MenuTaskBar_Patch.cs` | 156 | MenuTaskBar_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/PartyInfoPanel_Show_Patch.cs` | 30 | PartyInfoPanel_Show_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_Show_Patch.cs` | 27 | RaidSettingsWindow_Show_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_method_8_Patch.cs` | 36 | RaidSettingsWindow_method_8_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/SessionResultExitStatus_Show_Patch.cs` | 33 | SessionResultExitStatus_Show_Patch | | |
| `Fika-Plugin/Fika.Core/UI/Patches/TarkovApplication_method_16_Patch.cs` | 27 | TarkovApplication_method_16_Patch | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:22` | class | `FikaHealthBar` | public sealed | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:668` | class | `HealthBarEffect` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:10` | class | `PlayerPlateUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:9` | class | `LocaleUtils` | public static |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:15` | class | `MultiSelect` | internal static |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/WorldToScreen.cs:9` | class | `WorldToScreen` | public static |  | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUI.cs:3` | class | `AdminSettingsUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUIScript.cs:9` | class | `AdminSettingsUIScript` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/ButtonHandler.cs:6` | class | `ButtonHandler` | public | MonoBehaviour, IPointerExitHandler, IPointerEnterHandler | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:10` | class | `DebugUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUI.cs:4` | class | `FikaChatUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:15` | class | `FikaChatUIScript` | public | InputNode | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:247` | record | `ChatMessage` | public |  | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs:3` | class | `FreecamUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/IntUpDown.cs:6` | class | `IntUpDown` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:9` | class | `ListPlayer` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenPlayer.cs:5` | class | `LoadingScreenPlayer` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:7` | class | `LoadingScreenUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUI.cs:5` | class | `MainMenuUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIPlayer.cs:6` | class | `MainMenuUIPlayer` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:21` | class | `MainMenuUIScript` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:6` | class | `MatchMakerUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:24` | class | `MatchMakerUIScript` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs:4` | class | `RaidAdminUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:12` | class | `RaidAdminUIScript` | public | InputNode | |
| `Fika-Plugin/Fika.Core/UI/Custom/SendItemUI.cs:6` | class | `SendItemUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:20` | class | `FikaUIGlobals` | public static |  | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:262` | enum | `EFikaPlayerPresence` | public |  | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:289` | enum | `EColor` | public |  | |
| `Fika-Plugin/Fika.Core/UI/Models/AvailableReceiversRequest.cs:6` | struct | `AvailableReceiversRequest` | public |  | |
| `Fika-Plugin/Fika.Core/UI/Models/FikaLocalization.cs:3` | class | `FikaLocalization` | public |  | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs:43` | enum | `ELobbyStatus` | public |  | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementView_Show_Patch.cs:11` | class | `AchievementView_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementsScreen_Show_Patch.cs:10` | class | `AchievementsScreen_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/ChangeGameModeButton_Patch.cs:10` | class | `ChangeGameModeButton_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/CoopSettingsWindow_Show_Patch.cs:9` | class | `CoopSettingsWindow_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableInsuranceReadyButton_Patch.cs:13` | class | `DisableInsuranceReadyButton_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableMatchSettingsReadyButton_Patch.cs:13` | class | `DisableMatchSettingsReadyButton_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableReadyButton_Patch.cs:13` | class | `DisableReadyButton_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisconnectButton_Patch.cs:10` | class | `DisconnectButton_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/FikaVersionLabel_Patch.cs:14` | class | `FikaVersionLabel_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:24` | class | `ItemContext_Patch` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:207` | class | `SendItemsPayload` | public sealed | GClass3472 | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/LoadingLootPatch.cs:8` | class | `LoadingLootPatch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapCachingPatch.cs:8` | class | `MapCachingPatch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapLoadingPatch.cs:9` | class | `MapLoadingPatch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuControllerClass_method_55_Patch.cs:9` | class | `MainMenuControllerClass_method_55_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/GClass3871_ShowAction_Patch.cs:11` | class | `GClass3871_ShowAction_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/HideoutPlayerOwner_SetPointOfView_Patch.cs:8` | class | `HideoutPlayerOwner_SetPointOfView_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_Awake_Patch.cs:8` | class | `MenuScreen_Awake_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_method_9_Patch.cs:8` | class | `MenuScreen_method_9_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/RagfairScreen_Show_Patch.cs:8` | class | `RagfairScreen_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Awake_Patch.cs:8` | class | `MatchmakerAcceptScreen_Awake_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Show_Patch.cs:12` | class | `MatchmakerAcceptScreen_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Awake_Patch.cs:10` | class | `MatchmakerOfflineRaidScreen_Show_Patch` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Close_Patch.cs:8` | class | `MatchmakerOfflineRaidScreen_Close_Patch` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch.cs:10` | class | `MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MenuTaskBar_Patch.cs:17` | class | `MenuTaskBar_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/PartyInfoPanel_Show_Patch.cs:8` | class | `PartyInfoPanel_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_Show_Patch.cs:8` | class | `RaidSettingsWindow_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_method_8_Patch.cs:12` | class | `RaidSettingsWindow_method_8_Patch` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/SessionResultExitStatus_Show_Patch.cs:11` | class | `SessionResultExitStatus_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/TarkovApplication_method_16_Patch.cs:11` | class | `TarkovApplication_method_16_Patch` | public | ModulePatch | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:112` | `MultiSelect` | alvo | `AccessTools.Method(_multiSelectType, "GetCount")` | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:113` | `MultiSelect` | alvo | `AccessTools.Method(_multiSelectType, "GetItems")` | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:114` | `MultiSelect` | alvo | `AccessTools.Method(_multiSelectType, "Apply")` | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:138` | `FikaUIGlobals` | alvo | `.GetMethod("Show")` | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementView_Show_Patch.cs:16` | `AchievementView_Show_Patch` | alvo | `.GetMethod(nameof(AchievementView.Show))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementView_Show_Patch.cs:19` | `AchievementView_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementsScreen_Show_Patch.cs:14` | `AchievementsScreen_Show_Patch` | alvo | `typeof(AchievementsScreen).GetMethod(nameof(AchievementsScreen.Show))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementsScreen_Show_Patch.cs:17` | `AchievementsScreen_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/ChangeGameModeButton_Patch.cs:14` | `ChangeGameModeButton_Patch` | alvo | `typeof(ChangeGameModeButton).GetMethod(nameof(ChangeGameModeButton.Show))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/ChangeGameModeButton_Patch.cs:17` | `ChangeGameModeButton_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/CoopSettingsWindow_Show_Patch.cs:13` | `CoopSettingsWindow_Show_Patch` | alvo | `typeof(CoopSettingsWindow).GetMethod(nameof(CoopSettingsWindow.Show))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/CoopSettingsWindow_Show_Patch.cs:16` | `CoopSettingsWindow_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableInsuranceReadyButton_Patch.cs:17` | `DisableInsuranceReadyButton_Patch` | alvo | `typeof(MatchmakerInsuranceScreen).GetMethod(nameof(MatchmakerInsuranceScreen.Awake))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableInsuranceReadyButton_Patch.cs:20` | `DisableInsuranceReadyButton_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableMatchSettingsReadyButton_Patch.cs:17` | `DisableMatchSettingsReadyButton_Patch` | alvo | `typeof(MatchmakerOfflineRaidScreen).GetMethod(nameof(MatchmakerOfflineRaidScreen.Awake))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableMatchSettingsReadyButton_Patch.cs:20` | `DisableMatchSettingsReadyButton_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableReadyButton_Patch.cs:17` | `DisableReadyButton_Patch` | alvo | `typeof(MatchMakerSelectionLocationScreen).GetMethod(nameof(MatchMakerSelectionLocationScreen.Awake))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableReadyButton_Patch.cs:20` | `DisableReadyButton_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisconnectButton_Patch.cs:14` | `DisconnectButton_Patch` | alvo | `typeof(MenuScreen).GetMethod(nameof(MenuScreen.method_11))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisconnectButton_Patch.cs:17` | `DisconnectButton_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/FikaVersionLabel_Patch.cs:22` | `FikaVersionLabel_Patch` | alvo | `typeof(VersionNumberClass).GetMethod(nameof(VersionNumberClass.Create),` | |
| `Fika-Plugin/Fika.Core/UI/Patches/FikaVersionLabel_Patch.cs:26` | `FikaVersionLabel_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:32` | `ItemContext_Patch` | alvo | `.GetMethod(nameof(SimpleContextMenu.method_0))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:36` | `ItemContext_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/LoadingLootPatch.cs:12` | `LoadingLootPatch` | alvo | `AccessTools.Method(typeof(CoopGame),` | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/LoadingLootPatch.cs:16` | `LoadingLootPatch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapCachingPatch.cs:12` | `MapCachingPatch` | alvo | `AccessTools.Method(typeof(Class1505),` | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapCachingPatch.cs:16` | `MapCachingPatch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapLoadingPatch.cs:13` | `MapLoadingPatch` | alvo | `AccessTools.Method(typeof(Class1505),` | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapLoadingPatch.cs:17` | `MapLoadingPatch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuControllerClass_method_55_Patch.cs:14` | `MainMenuControllerClass_method_55_Patch` | alvo | `.GetMethod(nameof(MainMenuControllerClass.method_55))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuControllerClass_method_55_Patch.cs:17` | `MainMenuControllerClass_method_55_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/GClass3871_ShowAction_Patch.cs:16` | `GClass3871_ShowAction_Patch` | alvo | `.GetMethod(nameof(GClass3871.ShowAction))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/GClass3871_ShowAction_Patch.cs:19` | `GClass3871_ShowAction_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/HideoutPlayerOwner_SetPointOfView_Patch.cs:13` | `HideoutPlayerOwner_SetPointOfView_Patch` | alvo | `.GetMethod(nameof(HideoutPlayerOwner.SetPointOfView))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/HideoutPlayerOwner_SetPointOfView_Patch.cs:16` | `HideoutPlayerOwner_SetPointOfView_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_Awake_Patch.cs:13` | `MenuScreen_Awake_Patch` | alvo | `.GetMethod(nameof(MenuScreen.Awake))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_Awake_Patch.cs:16` | `MenuScreen_Awake_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_method_9_Patch.cs:13` | `MenuScreen_method_9_Patch` | alvo | `.GetMethod(nameof(MenuScreen.method_9))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_method_9_Patch.cs:16` | `MenuScreen_method_9_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/RagfairScreen_Show_Patch.cs:13` | `RagfairScreen_Show_Patch` | alvo | `.GetMethod(nameof(RagfairScreen.Show))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/RagfairScreen_Show_Patch.cs:16` | `RagfairScreen_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Awake_Patch.cs:13` | `MatchmakerAcceptScreen_Awake_Patch` | alvo | `.GetMethod(nameof(MatchMakerAcceptScreen.Awake))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Awake_Patch.cs:16` | `MatchmakerAcceptScreen_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Show_Patch.cs:16` | `MatchmakerAcceptScreen_Show_Patch` | alvo | `typeof(MatchMakerAcceptScreen).GetMethods(BindingFlags.Public \| BindingFlags.Instance)` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Show_Patch.cs:20` | `MatchmakerAcceptScreen_Show_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Show_Patch.cs:31` | `MatchmakerAcceptScreen_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Awake_Patch.cs:19` | `MatchmakerOfflineRaidScreen_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Close_Patch.cs:13` | `MatchmakerOfflineRaidScreen_Close_Patch` | alvo | `.GetMethod(nameof(MatchmakerOfflineRaidScreen.Close))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Close_Patch.cs:16` | `MatchmakerOfflineRaidScreen_Close_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch.cs:14` | `MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch` | alvo | `typeof(MatchmakerPlayerControllerClass).GetMethod(nameof(MatchmakerPlayerControllerClass.GetCoopBlockReason))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch.cs:17` | `MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MenuTaskBar_Patch.cs:23` | `MenuTaskBar_Patch` | alvo | `typeof(MenuTaskBar).GetMethod(nameof(MenuTaskBar.Awake))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MenuTaskBar_Patch.cs:26` | `MenuTaskBar_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/PartyInfoPanel_Show_Patch.cs:13` | `PartyInfoPanel_Show_Patch` | alvo | `.GetMethod(nameof(PartyInfoPanel.Show))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/PartyInfoPanel_Show_Patch.cs:16` | `PartyInfoPanel_Show_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/PartyInfoPanel_Show_Patch.cs:25` | `PartyInfoPanel_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_Show_Patch.cs:13` | `RaidSettingsWindow_Show_Patch` | alvo | `.GetMethod(nameof(RaidSettingsWindow.Show))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_Show_Patch.cs:16` | `RaidSettingsWindow_Show_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_method_8_Patch.cs:17` | `RaidSettingsWindow_method_8_Patch` | alvo | `.GetMethod(nameof(RaidSettingsWindow.method_8))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_method_8_Patch.cs:20` | `RaidSettingsWindow_method_8_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/SessionResultExitStatus_Show_Patch.cs:15` | `SessionResultExitStatus_Show_Patch` | alvo | `typeof(SessionResultExitStatus).GetMethod(nameof(SessionResultExitStatus.Show), [typeof(Profile),` | |
| `Fika-Plugin/Fika.Core/UI/Patches/SessionResultExitStatus_Show_Patch.cs:24` | `SessionResultExitStatus_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/TarkovApplication_method_16_Patch.cs:16` | `TarkovApplication_method_16_Patch` | alvo | `.GetMethod(nameof(TarkovApplication.method_16))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/TarkovApplication_method_16_Patch.cs:19` | `TarkovApplication_method_16_Patch` | atributo | `[PatchPostfix]` | |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:29` | `FikaHealthBar` | campo | `_ignoredTypes` | private static readonly | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:31` | `FikaHealthBar` | campo | `_tweenLength` | private const | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:33` | `FikaHealthBar` | campo | `_currentPlayer` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:34` | `FikaHealthBar` | campo | `_camera` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:35` | `FikaHealthBar` | campo | `_mainPlayer` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:36` | `FikaHealthBar` | campo | `_playerPlate` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:37` | `FikaHealthBar` | campo | `_effectIcons` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:38` | `FikaHealthBar` | campo | `_effects` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:39` | `FikaHealthBar` | campo | `_counter` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:40` | `FikaHealthBar` | campo | `_updatePos` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:41` | `FikaHealthBar` | campo | `_canvasRect` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:42` | `FikaHealthBar` | campo | `_lastFinalAlpha` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:43` | `FikaHealthBar` | campo | `_plateRectTransform` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:44` | `FikaHealthBar` | campo | `_alphaGroup` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:45` | `FikaHealthBar` | campo | `_neckBone` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:46` | `FikaHealthBar` | campo | `_bodyParts` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:47` | `FikaHealthBar` | campo | `_destroyedLimbs` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:48` | `FikaHealthBar` | campo | `_showLimbs` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:50` | `FikaHealthBar` | campo | `_downed` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:51` | `FikaHealthBar` | campo | `_updateDowned` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:52` | `FikaHealthBar` | campo | `_downedTimer` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:54` | `FikaHealthBar` | campo | `_checkLayers` | private static readonly | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:55` | `FikaHealthBar` | campo | `_playerLayer` | private static readonly | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:57` | `FikaHealthBar` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:76` | `FikaHealthBar` | método | `Update` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:95` | `FikaHealthBar` | método | `UpdateDowned` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:109` | `FikaHealthBar` | método | `ToggleRevive` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:124` | `FikaHealthBar` | método | `CheckForOcclusion` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:148` | `FikaHealthBar` | método | `UpdateScreenSpacePosition` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:240` | `FikaHealthBar` | método | `CreateHealthBar` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:312` | `FikaHealthBar` | método | `ToggleHealthControllerEvents` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:350` | `FikaHealthBar` | método | `ToggleNamePlate` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:358` | `FikaHealthBar` | método | `ShowBrokenLimbs_SettingChanged` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:364` | `FikaHealthBar` | método | `UseHealthNumber_SettingChanged` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:369` | `FikaHealthBar` | método | `HealthController_EffectRemovedEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:387` | `FikaHealthBar` | método | `HealthController_EffectAddedEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:392` | `FikaHealthBar` | método | `ShowEffects_SettingChanged` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:408` | `FikaHealthBar` | método | `HealthController_DiedEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:413` | `FikaHealthBar` | método | `HealthController_BodyPartRestoredEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:422` | `FikaHealthBar` | método | `HealthController_BodyPartDestroyedEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:431` | `FikaHealthBar` | método | `HealthController_HealthChangedEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:436` | `FikaHealthBar` | método | `UsePlateFactionSide_SettingChanged` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:441` | `FikaHealthBar` | método | `HideHealthBar_SettingChanged` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:448` | `FikaHealthBar` | método | `UseNamePlates_SettingChanged` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:454` | `FikaHealthBar` | método | `AddEffect` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:488` | `FikaHealthBar` | método | `RefreshLimbs` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:520` | `FikaHealthBar` | método | `HandleLimb` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:528` | `FikaHealthBar` | método | `AddAllActiveEffects` | internal | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:536` | `FikaHealthBar` | método | `RemoveAllActiveEffects` | internal | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:548` | `FikaHealthBar` | método | `UpdateHealth` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:575` | `FikaHealthBar` | método | `UpdateHealthBarColor` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:583` | `FikaHealthBar` | método | `UpdateColorImage` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:593` | `FikaHealthBar` | método | `UpdateColorTextMeshProUGUI` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:603` | `FikaHealthBar` | método | `ToggleDowned` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:627` | `FikaHealthBar` | método | `SetPlayerPlateHealthVisibility` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:636` | `FikaHealthBar` | método | `SetPlayerPlateFactionVisibility` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:648` | `FikaHealthBar` | método | `OnDestroy` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:670` | `HealthBarEffect` | propriedade | `Amount` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:672` | `HealthBarEffect` | campo | `EffectType` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:673` | `HealthBarEffect` | campo | `EffectImage` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:674` | `HealthBarEffect` | campo | `TMPText` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:676` | `HealthBarEffect` | campo | `_effectObject` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:678` | `HealthBarEffect` | método | `Init` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:691` | `HealthBarEffect` | método | `Remove` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:698` | `HealthBarEffect` | método | `IncreaseAmount` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:709` | `HealthBarEffect` | método | `DecreaseAmount` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:12` | `PlayerPlateUI` | campo | `ScalarObjectScreen` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:13` | `PlayerPlateUI` | campo | `playerNameScreen` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:14` | `PlayerPlateUI` | campo | `healthBarBackgroundScreen` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:15` | `PlayerPlateUI` | campo | `healthBarScreen` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:16` | `PlayerPlateUI` | campo | `healthNumberBackgroundScreen` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:17` | `PlayerPlateUI` | campo | `healthNumberScreen` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:18` | `PlayerPlateUI` | campo | `downedStateBackgroundScreen` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:19` | `PlayerPlateUI` | campo | `downedStateScreen` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:20` | `PlayerPlateUI` | campo | `downedStateTimerScreen` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:21` | `PlayerPlateUI` | campo | `usecPlateScreen` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:22` | `PlayerPlateUI` | campo | `bearPlateScreen` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:23` | `PlayerPlateUI` | campo | `EffectsBackground` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:24` | `PlayerPlateUI` | campo | `EffectImageTemplate` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:25` | `PlayerPlateUI` | campo | `AlphaGroup` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:27` | `PlayerPlateUI` | campo | `Skeleton` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:28` | `PlayerPlateUI` | campo | `Head` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:29` | `PlayerPlateUI` | campo | `LeftArm` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:30` | `PlayerPlateUI` | campo | `RightArm` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:31` | `PlayerPlateUI` | campo | `LeftLeg` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:32` | `PlayerPlateUI` | campo | `RightLeg` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:33` | `PlayerPlateUI` | campo | `Chest` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:34` | `PlayerPlateUI` | campo | `Stomach` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:36` | `PlayerPlateUI` | método | `SetNameText` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:41` | `PlayerPlateUI` | método | `SetHealthNumberText` | public | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:11` | `LocaleUtils` | campo | `_bossNames` | private static readonly | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:37` | `LocaleUtils` | método | `IsBoss` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:42` | `LocaleUtils` | campo | `RECEIVED_SHARED_QUEST_PROGRESS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:43` | `LocaleUtils` | campo | `RECEIVED_SHARED_ITEM_PICKUP` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:44` | `LocaleUtils` | campo | `RECEIVED_SHARED_ITEM_PLANT` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:45` | `LocaleUtils` | campo | `RECEIVE_PING` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:46` | `LocaleUtils` | campo | `RECEIVE_PING_OBJECT` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:47` | `LocaleUtils` | campo | `RANDOM_SPAWNPOINTS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:48` | `LocaleUtils` | campo | `METABOLISM_DISABLED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:49` | `LocaleUtils` | campo | `PLAYER_MIA` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:50` | `LocaleUtils` | campo | `KILLED_BOSS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:51` | `LocaleUtils` | campo | `GROUP_MEMBER_SPAWNED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:52` | `LocaleUtils` | campo | `GROUP_MEMBER_EXTRACTED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:53` | `LocaleUtils` | campo | `GROUP_MEMBER_DIED_FROM` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:54` | `LocaleUtils` | campo | `GROUP_MEMBER_DIED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:55` | `LocaleUtils` | campo | `CONNECTED_TO_SERVER` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:56` | `LocaleUtils` | campo | `SERVER_STARTED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:57` | `LocaleUtils` | campo | `NO_VALID_IP` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:58` | `LocaleUtils` | campo | `RECONNECT_REQUESTED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:59` | `LocaleUtils` | campo | `PEER_CONNECTED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:60` | `LocaleUtils` | campo | `PEER_DISCONNECTED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:61` | `LocaleUtils` | campo | `CONNECTING_TO_SESSION` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:62` | `LocaleUtils` | campo | `MISSING_KEY_FOR_LOCATION` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:63` | `LocaleUtils` | campo | `ITEM_BLACKLISTED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:64` | `LocaleUtils` | campo | `ITEM_CONTAINS_BLACKLISTED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:65` | `LocaleUtils` | campo | `SAVED_PROFILE` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:66` | `LocaleUtils` | campo | `UNKNOWN_ERROR` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:67` | `LocaleUtils` | campo | `HOST_CANNOT_EXTRACT` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:68` | `LocaleUtils` | campo | `HOST_CANNOT_EXTRACT_MENU` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:69` | `LocaleUtils` | campo | `HOST_WAIT_5_SECONDS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:70` | `LocaleUtils` | campo | `STARTING_RAID` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:71` | `LocaleUtils` | campo | `LOST_CONNECTION` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:72` | `LocaleUtils` | campo | `STARTING_RAID_ON_DEDICATED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:73` | `LocaleUtils` | campo | `UI_SENDITEM_HEADER` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:74` | `LocaleUtils` | campo | `UI_SENDITEM_BUTTON` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:75` | `LocaleUtils` | campo | `UI_MM_RAIDSHEADER` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:76` | `LocaleUtils` | campo | `UI_MM_HOST_BUTTON` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:77` | `LocaleUtils` | campo | `UI_MM_JOIN_BUTTON` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:78` | `LocaleUtils` | campo | `UI_MM_SELECT_AMOUNT_HEADER` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:79` | `LocaleUtils` | campo | `UI_MM_SESSION_SETTINGS_HEADER` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:80` | `LocaleUtils` | campo | `UI_MM_SELECT_AMOUNT_DESCRIPTION` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:81` | `LocaleUtils` | campo | `UI_MM_USE_DEDICATED_HOST` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:82` | `LocaleUtils` | campo | `UI_MM_START_BUTTON` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:83` | `LocaleUtils` | campo | `UI_MM_LOADING_HEADER` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:84` | `LocaleUtils` | campo | `UI_MM_LOADING_DESCRIPTION` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:85` | `LocaleUtils` | campo | `UI_MM_JOIN_AS_SPECTATOR` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:86` | `LocaleUtils` | campo | `UI_MM_JOIN_AS_SPECTATOR_DESCRIPTION` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:87` | `LocaleUtils` | campo | `UI_START_RAID` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:88` | `LocaleUtils` | campo | `UI_START_RAID_DESCRIPTION` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:89` | `LocaleUtils` | campo | `UI_CANNOT_JOIN_RAID_OTHER_MAP` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:90` | `LocaleUtils` | campo | `UI_CANNOT_JOIN_RAID_OTHER_TIME` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:91` | `LocaleUtils` | campo | `UI_CANNOT_JOIN_RAID_SCAV_AS_PMC` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:92` | `LocaleUtils` | campo | `UI_CANNOT_JOIN_RAID_PMC_AS_SCAV` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:93` | `LocaleUtils` | campo | `UI_HOST_STILL_LOADING` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:94` | `LocaleUtils` | campo | `UI_RAID_IN_PROGRESS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:95` | `LocaleUtils` | campo | `UI_REJOIN_RAID` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:96` | `LocaleUtils` | campo | `UI_CANNOT_REJOIN_RAID_DIED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:97` | `LocaleUtils` | campo | `UI_JOIN_RAID` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:98` | `LocaleUtils` | campo | `UI_ERROR_CONNECTING` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:99` | `LocaleUtils` | campo | `UI_UNABLE_TO_CONNECT` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:100` | `LocaleUtils` | campo | `UI_PINGER_START_FAIL` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:101` | `LocaleUtils` | campo | `UI_REFRESH_RAIDS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:102` | `LocaleUtils` | campo | `UI_DEDICATED_ERROR` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:103` | `LocaleUtils` | campo | `UI_ERROR_FORCE_IP_HEADER` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:104` | `LocaleUtils` | campo | `UI_ERROR_FORCE_IP` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:105` | `LocaleUtils` | campo | `UI_ERROR_BIND_IP_HEADER` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:106` | `LocaleUtils` | campo | `UI_ERROR_BIND_IP` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:107` | `LocaleUtils` | campo | `UI_NO_DEDICATED_CLIENTS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:108` | `LocaleUtils` | campo | `UI_HOST_RAID_TOOLTIP` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:109` | `LocaleUtils` | campo | `UI_WAIT_FOR_HOST_START_RAID` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:110` | `LocaleUtils` | campo | `UI_WAIT_FOR_HOST_FINISH_INIT` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:111` | `LocaleUtils` | campo | `UI_WAIT_FOR_OTHER_PLAYERS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:112` | `LocaleUtils` | campo | `UI_RETRIEVE_SPAWN_INFO` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:113` | `LocaleUtils` | campo | `UI_RETRIEVE_LOOT` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:114` | `LocaleUtils` | campo | `UI_WAIT_FOR_HOST_INIT` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:115` | `LocaleUtils` | campo | `UI_RECONNECTING` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:116` | `LocaleUtils` | campo | `UI_RETRIEVE_EXFIL_DATA` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:117` | `LocaleUtils` | campo | `UI_RETRIEVE_INTERACTABLES` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:118` | `LocaleUtils` | campo | `UI_INIT_COOP_GAME` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:119` | `LocaleUtils` | campo | `UI_WAIT_FOR_PLAYER` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:120` | `LocaleUtils` | campo | `UI_WAIT_FOR_PLAYERS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:121` | `LocaleUtils` | campo | `UI_TOS_LONG` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:122` | `LocaleUtils` | campo | `UI_ALL_PLAYERS_JOINED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:123` | `LocaleUtils` | campo | `UI_WAITING_FOR_CONNECT` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:124` | `LocaleUtils` | campo | `UI_ERROR_CONNECTING_TO_RAID` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:125` | `LocaleUtils` | campo | `UI_FINISHING_RAID_INIT` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:126` | `LocaleUtils` | campo | `UI_SYNC_THROWABLES` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:127` | `LocaleUtils` | campo | `UI_SYNC_INTERACTABLES` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:128` | `LocaleUtils` | campo | `UI_SYNC_LAMP_STATES` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:129` | `LocaleUtils` | campo | `UI_SYNC_WINDOWS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:130` | `LocaleUtils` | campo | `UI_RECEIVE_OWN_PLAYERS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:131` | `LocaleUtils` | campo | `UI_FINISH_RECONNECT` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:132` | `LocaleUtils` | campo | `FREECAM_ENABLED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:133` | `LocaleUtils` | campo | `FREECAM_DISABLED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:134` | `LocaleUtils` | campo | `UI_RAID_SETTINGS_DESCRIPTION` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:135` | `LocaleUtils` | campo | `UI_COOP_GAME_MODE` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:136` | `LocaleUtils` | campo | `UI_COOP_RAID_SETTINGS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:137` | `LocaleUtils` | campo | `UI_FIKA_ALWAYS_COOP` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:138` | `LocaleUtils` | campo | `UI_UPNP_FAILED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:139` | `LocaleUtils` | campo | `UI_INIT_WEATHER` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:140` | `LocaleUtils` | campo | `UI_SCAV_NOT_READY` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:141` | `LocaleUtils` | campo | `UI_NOTIFICATION_STARTED_RAID` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:142` | `LocaleUtils` | campo | `UI_NOTIFICATION_RECEIVED_ITEM` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:143` | `LocaleUtils` | campo | `UI_NOTIFICATION_RECEIVED_ITEM_STACK` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:144` | `LocaleUtils` | campo | `UI_NOTIFICATION_RECEIVED_MULTIPLE_ITEMS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:145` | `LocaleUtils` | campo | `UI_NOTIFICATION_RAIDSETTINGS_DISABLED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:146` | `LocaleUtils` | campo | `UI_EXTRACT_MESSAGE` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:147` | `LocaleUtils` | campo | `UI_DOWNLOAD_PROFILE` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:148` | `LocaleUtils` | campo | `UI_LOCALE_ERROR_HEADER` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:149` | `LocaleUtils` | campo | `UI_LOCALE_ERROR_DESCRIPTION` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:150` | `LocaleUtils` | campo | `UI_ERROR_HOST_EFT_MISMATCH` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:151` | `LocaleUtils` | campo | `UI_ERROR_HOST_FIKA_MISMATCH` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:152` | `LocaleUtils` | campo | `UI_PLAYER_CONNECTED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:153` | `LocaleUtils` | campo | `UI_PLAYER_DISCONNECTED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:154` | `LocaleUtils` | campo | `UI_DISABLED_BY_HOST` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:155` | `LocaleUtils` | campo | `UI_ERROR_RAID_INIT` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:156` | `LocaleUtils` | campo | `UI_HEADLESS_CONNECTED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:157` | `LocaleUtils` | campo | `UI_REVIVE_PLAYER` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:158` | `LocaleUtils` | campo | `UI_REVIVING_PLAYER` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:159` | `LocaleUtils` | campo | `UI_REVIVING_DOWNED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:160` | `LocaleUtils` | campo | `UI_REVIVING_BEING_REVIVED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:161` | `LocaleUtils` | campo | `UI_REVIVING_BEING_REVIVED_BY` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:162` | `LocaleUtils` | campo | `UI_REVIVING_BLEEDING_OUT` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:163` | `LocaleUtils` | campo | `UI_REVIVING_GIVE_UP` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:164` | `LocaleUtils` | campo | `UI_REVIVING_GIVING_UP` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:165` | `LocaleUtils` | campo | `UI_REVIVING_BEEN_DOWNED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:166` | `LocaleUtils` | campo | `UI_REVIVING_BEEN_REVIVED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:169` | `LocaleUtils` | campo | `UI_MMUI_ONLINE_PLAYERS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:170` | `LocaleUtils` | campo | `UI_MMUI_IN_MENU` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:171` | `LocaleUtils` | campo | `UI_MMUI_IN_RAID` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:172` | `LocaleUtils` | campo | `UI_MMUI_IN_STASH` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:173` | `LocaleUtils` | campo | `UI_MMUI_IN_HIDEOUT` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:174` | `LocaleUtils` | campo | `UI_MMUI_IN_FLEA` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:175` | `LocaleUtils` | campo | `UI_MMUI_RAID_DETAILS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:176` | `LocaleUtils` | campo | `UI_MOD_VERIFY_FAIL` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:180` | `LocaleUtils` | campo | `BEPINEX_H_ADVANCED` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:181` | `LocaleUtils` | campo | `BEPINEX_H_COOP` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:182` | `LocaleUtils` | campo | `BEPINEX_H_COOP_NAME_PLATES` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:183` | `LocaleUtils` | campo | `BEPINEX_H_COOP_QUEST_SHARING` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:184` | `LocaleUtils` | campo | `BEPINEX_H_COOP_PINGING` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:185` | `LocaleUtils` | campo | `BEPINEX_H_COOP_DEBUG` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:186` | `LocaleUtils` | campo | `BEPINEX_H_PERFORMANCE` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:187` | `LocaleUtils` | campo | `BEPINEX_H_PERFORMANCE_BOTS` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:188` | `LocaleUtils` | campo | `BEPINEX_H_NETWORK` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:189` | `LocaleUtils` | campo | `BEPINEX_H_GAMEPLAY` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:191` | `LocaleUtils` | campo | `BEPINEX_OFFICIAL_VERSION_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:192` | `LocaleUtils` | campo | `BEPINEX_OFFICIAL_VERSION_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:194` | `LocaleUtils` | campo | `BEPINEX_USE_HEADLESS_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:195` | `LocaleUtils` | campo | `BEPINEX_USE_HEADLESS_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:196` | `LocaleUtils` | campo | `BEPINEX_SHOW_FEED_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:197` | `LocaleUtils` | campo | `BEPINEX_SHOW_FEED_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:198` | `LocaleUtils` | campo | `BEPINEX_AUTO_EXTRACT_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:199` | `LocaleUtils` | campo | `BEPINEX_AUTO_EXTRACT_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:200` | `LocaleUtils` | campo | `BEPINEX_SHOW_EXTRACT_MESSAGE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:201` | `LocaleUtils` | campo | `BEPINEX_SHOW_EXTRACT_MESSAGE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:202` | `LocaleUtils` | campo | `BEPINEX_SHOW_PLAYER_LIST_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:203` | `LocaleUtils` | campo | `BEPINEX_SHOW_PLAYER_LIST_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:204` | `LocaleUtils` | campo | `BEPINEX_EXTRACT_KEY_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:205` | `LocaleUtils` | campo | `BEPINEX_EXTRACT_KEY_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:206` | `LocaleUtils` | campo | `BEPINEX_ENABLE_CHAT_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:207` | `LocaleUtils` | campo | `BEPINEX_ENABLE_CHAT_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:208` | `LocaleUtils` | campo | `BEPINEX_CHAT_KEY_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:209` | `LocaleUtils` | campo | `BEPINEX_CHAT_KEY_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:210` | `LocaleUtils` | campo | `BEPINEX_ENABLE_ONLINE_PLAYER_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:211` | `LocaleUtils` | campo | `BEPINEX_ENABLE_ONLINE_PLAYER_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:212` | `LocaleUtils` | campo | `BEPINEX_ONLINE_PLAYERS_SCALE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:213` | `LocaleUtils` | campo | `BEPINEX_ONLINE_PLAYERS_SCALE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:215` | `LocaleUtils` | campo | `BEPINEX_USE_NAME_PLATES_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:216` | `LocaleUtils` | campo | `BEPINEX_USE_NAME_PLATES_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:217` | `LocaleUtils` | campo | `BEPINEX_HIDE_HEALTH_BAR_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:218` | `LocaleUtils` | campo | `BEPINEX_HIDE_HEALTH_BAR_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:219` | `LocaleUtils` | campo | `BEPINEX_USE_PERCENT_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:220` | `LocaleUtils` | campo | `BEPINEX_USE_PERCENT_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:221` | `LocaleUtils` | campo | `BEPINEX_SHOW_EFFECTS_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:222` | `LocaleUtils` | campo | `BEPINEX_SHOW_EFFECTS_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:223` | `LocaleUtils` | campo | `BEPINEX_SHOW_FACTION_ICON_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:224` | `LocaleUtils` | campo | `BEPINEX_SHOW_FACTION_ICON_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:225` | `LocaleUtils` | campo | `BEPINEX_HIDE_IN_OPTIC_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:226` | `LocaleUtils` | campo | `BEPINEX_HIDE_IN_OPTIC_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:227` | `LocaleUtils` | campo | `BEPINEX_OPTIC_USE_ZOOM_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:228` | `LocaleUtils` | campo | `BEPINEX_OPTIC_USE_ZOOM_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:229` | `LocaleUtils` | campo | `BEPINEX_DEC_OPAC_PERI_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:230` | `LocaleUtils` | campo | `BEPINEX_DEC_OPAC_PERI_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:231` | `LocaleUtils` | campo | `BEPINEX_NAME_PLATE_SCALE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:232` | `LocaleUtils` | campo | `BEPINEX_NAME_PLATE_SCALE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:233` | `LocaleUtils` | campo | `BEPINEX_ADS_OPAC_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:234` | `LocaleUtils` | campo | `BEPINEX_ADS_OPAC_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:235` | `LocaleUtils` | campo | `BEPINEX_MAX_DISTANCE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:236` | `LocaleUtils` | campo | `BEPINEX_MAX_DISTANCE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:237` | `LocaleUtils` | campo | `BEPINEX_MIN_OPAC_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:238` | `LocaleUtils` | campo | `BEPINEX_MIN_OPAC_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:239` | `LocaleUtils` | campo | `BEPINEX_MIN_PLATE_SCALE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:240` | `LocaleUtils` | campo | `BEPINEX_MIN_PLATE_SCALE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:241` | `LocaleUtils` | campo | `BEPINEX_USE_OCCLUSION_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:242` | `LocaleUtils` | campo | `BEPINEX_USE_OCCLUSION_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:243` | `LocaleUtils` | campo | `BEPINEX_HEALTHCOLOR_FULL_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:244` | `LocaleUtils` | campo | `BEPINEX_HEALTHCOLOR_FULL_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:245` | `LocaleUtils` | campo | `BEPINEX_HEALTHCOLOR_LOW_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:246` | `LocaleUtils` | campo | `BEPINEX_HEALTHCOLOR_LOW_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:247` | `LocaleUtils` | campo | `BEPINEX_NAMEPLATECOLOR_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:248` | `LocaleUtils` | campo | `BEPINEX_NAMEPLATECOLOR_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:249` | `LocaleUtils` | campo | `BEPINEX_SHOWBROKENLIMBS_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:250` | `LocaleUtils` | campo | `BEPINEX_SHOWBROKENLIMBS_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:252` | `LocaleUtils` | campo | `BEPINEX_QUEST_TYPES_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:253` | `LocaleUtils` | campo | `BEPINEX_QUEST_TYPES_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:254` | `LocaleUtils` | campo | `BEPINEX_QS_NOTIFICATIONS_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:255` | `LocaleUtils` | campo | `BEPINEX_QS_NOTIFICATIONS_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:256` | `LocaleUtils` | campo | `BEPINEX_EASY_KILL_CONDITIONS_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:257` | `LocaleUtils` | campo | `BEPINEX_EASY_KILL_CONDITIONS_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:258` | `LocaleUtils` | campo | `BEPINEX_SHARED_KILL_XP_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:259` | `LocaleUtils` | campo | `BEPINEX_SHARED_KILL_XP_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:260` | `LocaleUtils` | campo | `BEPINEX_SHARED_BOSS_XP_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:261` | `LocaleUtils` | campo | `BEPINEX_SHARED_BOSS_XP_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:263` | `LocaleUtils` | campo | `BEPINEX_PING_SYSTEM_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:264` | `LocaleUtils` | campo | `BEPINEX_PING_SYSTEM_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:265` | `LocaleUtils` | campo | `BEPINEX_PING_BUTTON_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:266` | `LocaleUtils` | campo | `BEPINEX_PING_BUTTON_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:267` | `LocaleUtils` | campo | `BEPINEX_PING_COLOR_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:268` | `LocaleUtils` | campo | `BEPINEX_PING_COLOR_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:269` | `LocaleUtils` | campo | `BEPINEX_PING_SIZE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:270` | `LocaleUtils` | campo | `BEPINEX_PING_SIZE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:271` | `LocaleUtils` | campo | `BEPINEX_PING_TIME_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:272` | `LocaleUtils` | campo | `BEPINEX_PING_TIME_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:273` | `LocaleUtils` | campo | `BEPINEX_PING_ANIMATION_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:274` | `LocaleUtils` | campo | `BEPINEX_PING_ANIMATION_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:275` | `LocaleUtils` | campo | `BEPINEX_PING_OPTICS_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:276` | `LocaleUtils` | campo | `BEPINEX_PING_OPTICS_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:277` | `LocaleUtils` | campo | `BEPINEX_PING_OPTIC_ZOOM_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:278` | `LocaleUtils` | campo | `BEPINEX_PING_OPTIC_ZOOM_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:279` | `LocaleUtils` | campo | `BEPINEX_PING_SCALE_DISTANCE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:280` | `LocaleUtils` | campo | `BEPINEX_PING_SCALE_DISTANCE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:281` | `LocaleUtils` | campo | `BEPINEX_PING_MIN_OPAC_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:282` | `LocaleUtils` | campo | `BEPINEX_PING_MIN_OPAC_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:283` | `LocaleUtils` | campo | `BEPINEX_PING_RANGE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:284` | `LocaleUtils` | campo | `BEPINEX_PING_RANGE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:285` | `LocaleUtils` | campo | `BEPINEX_PING_SOUND_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:286` | `LocaleUtils` | campo | `BEPINEX_PING_SOUND_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:288` | `LocaleUtils` | campo | `BEPINEX_REVIVE_GIVE_UP_KEY_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:289` | `LocaleUtils` | campo | `BEPINEX_REVIVE_GIVE_UP_KEY_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:291` | `LocaleUtils` | campo | `BEPINEX_FREE_CAM_BUTTON_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:292` | `LocaleUtils` | campo | `BEPINEX_FREE_CAM_BUTTON_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:293` | `LocaleUtils` | campo | `BEPINEX_SPECTATE_BOTS_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:294` | `LocaleUtils` | campo | `BEPINEX_SPECTATE_BOTS_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:295` | `LocaleUtils` | campo | `BEPINEX_AZERTY_MODE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:296` | `LocaleUtils` | campo | `BEPINEX_AZERTY_MODE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:297` | `LocaleUtils` | campo | `BEPINEX_DRONE_MODE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:298` | `LocaleUtils` | campo | `BEPINEX_DRONE_MODE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:299` | `LocaleUtils` | campo | `BEPINEX_KEYBIND_OVERLAY_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:300` | `LocaleUtils` | campo | `BEPINEX_KEYBIND_OVERLAY_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:302` | `LocaleUtils` | campo | `BEPINEX_DYNAMIC_AI_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:303` | `LocaleUtils` | campo | `BEPINEX_DYNAMIC_AI_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:304` | `LocaleUtils` | campo | `BEPINEX_DYNAMIC_AI_RANGE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:305` | `LocaleUtils` | campo | `BEPINEX_DYNAMIC_AI_RANGE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:306` | `LocaleUtils` | campo | `BEPINEX_DYNAMIC_AI_RATE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:307` | `LocaleUtils` | campo | `BEPINEX_DYNAMIC_AI_RATE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:308` | `LocaleUtils` | campo | `BEPINEX_DYNAMIC_AI_NO_SNIPERS_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:309` | `LocaleUtils` | campo | `BEPINEX_DYNAMIC_AI_NO_SNIPERS_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:310` | `LocaleUtils` | campo | `BEPINEX_FIKA_GC_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:311` | `LocaleUtils` | campo | `BEPINEX_FIKA_GC_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:313` | `LocaleUtils` | campo | `BEPINEX_ENFORCED_SPAWN_LIMITS_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:314` | `LocaleUtils` | campo | `BEPINEX_ENFORCED_SPAWN_LIMITS_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:315` | `LocaleUtils` | campo | `BEPINEX_DESPAWN_FURTHEST_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:316` | `LocaleUtils` | campo | `BEPINEX_DESPAWN_FURTHEST_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:317` | `LocaleUtils` | campo | `BEPINEX_DESPAWN_ONLY_SCAVS_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:318` | `LocaleUtils` | campo | `BEPINEX_DESPAWN_ONLY_SCAVS_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:319` | `LocaleUtils` | campo | `BEPINEX_DESPAWN_MIN_DISTANCE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:320` | `LocaleUtils` | campo | `BEPINEX_DESPAWN_MIN_DISTANCE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:321` | `LocaleUtils` | campo | `BEPINEX_MAX_BOTS_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:322` | `LocaleUtils` | campo | `BEPINEX_MAX_BOTS_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:324` | `LocaleUtils` | campo | `BEPINEX_NATIVE_SOCKETS_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:325` | `LocaleUtils` | campo | `BEPINEX_NATIVE_SOCKETS_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:326` | `LocaleUtils` | campo | `BEPINEX_FORCE_IP_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:327` | `LocaleUtils` | campo | `BEPINEX_FORCE_IP_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:328` | `LocaleUtils` | campo | `BEPINEX_FORCE_BIND_IP_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:329` | `LocaleUtils` | campo | `BEPINEX_FORCE_BIND_IP_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:330` | `LocaleUtils` | campo | `BEPINEX_UDP_PORT_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:331` | `LocaleUtils` | campo | `BEPINEX_UDP_PORT_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:332` | `LocaleUtils` | campo | `BEPINEX_USE_UPNP_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:333` | `LocaleUtils` | campo | `BEPINEX_USE_UPNP_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:334` | `LocaleUtils` | campo | `BEPINEX_USE_NAT_PUNCH_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:335` | `LocaleUtils` | campo | `BEPINEX_USE_NAT_PUNCH_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:336` | `LocaleUtils` | campo | `BEPINEX_USE_FIKA_NAT_PUNCH_SERVER_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:337` | `LocaleUtils` | campo | `BEPINEX_USE_FIKA_NAT_PUNCH_SERVER_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:338` | `LocaleUtils` | campo | `BEPINEX_CONNECTION_TIMEOUT_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:339` | `LocaleUtils` | campo | `BEPINEX_CONNECTION_TIMEOUT_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:340` | `LocaleUtils` | campo | `BEPINEX_SEND_RATE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:341` | `LocaleUtils` | campo | `BEPINEX_SEND_RATE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:342` | `LocaleUtils` | campo | `BEPINEX_SMOOTHING_RATE_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:343` | `LocaleUtils` | campo | `BEPINEX_SMOOTHING_RATE_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:344` | `LocaleUtils` | campo | `BEPINEX_NET_MULTITHREAD_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:345` | `LocaleUtils` | campo | `BEPINEX_NET_MULTITHREAD_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:346` | `LocaleUtils` | campo | `BEPINEX_NET_VOIP_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:347` | `LocaleUtils` | campo | `BEPINEX_NET_VOIP_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:349` | `LocaleUtils` | campo | `BEPINEX_DISABLE_BOT_METABOLISM_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:350` | `LocaleUtils` | campo | `BEPINEX_DISABLE_BOT_METABOLISM_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:351` | `LocaleUtils` | campo | `BEPINEX_STRICT_INVENTORY_SYNC_T` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:352` | `LocaleUtils` | campo | `BEPINEX_STRICT_INVENTORY_SYNC_D` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:17` | `MultiSelect` | campo | `_requiredVersion` | private static readonly | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:18` | `MultiSelect` | campo | `_emptyArray` | private static readonly | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:20` | `MultiSelect` | campo | `_uIFixesLoaded` | private static | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:22` | `MultiSelect` | campo | `_multiSelectType` | private static | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:23` | `MultiSelect` | campo | `_getCountMethod` | private static | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:24` | `MultiSelect` | campo | `_getItemsMethod` | private static | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:25` | `MultiSelect` | campo | `_applyMethod` | private static | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:65` | `MultiSelect` | método | `Apply` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:88` | `MultiSelect` | método | `Apply` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/WorldToScreen.cs:14` | `WorldToScreen` | método | `ProjectToCanvas` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/WorldToScreen.cs:57` | `WorldToScreen` | método | `IsZoomedOpticAiming` | private static | |
| `Fika-Plugin/Fika.Core/Main/Utils/WorldToScreen.cs:68` | `WorldToScreen` | método | `GetScopeZoomLevel` | private static | |
| `Fika-Plugin/Fika.Core/Main/Utils/WorldToScreen.cs:82` | `WorldToScreen` | método | `TargetOutOfSight` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/WorldToScreen.cs:97` | `WorldToScreen` | método | `OutOfRangeIndicatorPosition` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/WorldToScreen.cs:126` | `WorldToScreen` | método | `RotationOutOfSightTargetIndicator` | public static | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUI.cs:5` | `AdminSettingsUI` | campo | `FriendlyFireCheck` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUI.cs:6` | `AdminSettingsUI` | campo | `FreecamCheck` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUI.cs:7` | `AdminSettingsUI` | campo | `SpectateFreecamCheck` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUI.cs:8` | `AdminSettingsUI` | campo | `SharedQuestProgressionCheck` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUI.cs:9` | `AdminSettingsUI` | campo | `AverageLevelCheck` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUI.cs:11` | `AdminSettingsUI` | campo | `ApplyButton` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUI.cs:12` | `AdminSettingsUI` | campo | `CloseButton` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUIScript.cs:11` | `AdminSettingsUIScript` | campo | `_adminSettingsUI` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUIScript.cs:13` | `AdminSettingsUIScript` | método | `Start` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUIScript.cs:42` | `AdminSettingsUIScript` | método | `OnDestroy` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUIScript.cs:47` | `AdminSettingsUIScript` | método | `ApplySettings` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUIScript.cs:58` | `AdminSettingsUIScript` | método | `Create` | internal static | |
| `Fika-Plugin/Fika.Core/UI/Custom/ButtonHandler.cs:8` | `ButtonHandler` | campo | `_handleImage` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ButtonHandler.cs:9` | `ButtonHandler` | campo | `_handleText` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ButtonHandler.cs:10` | `ButtonHandler` | campo | `_fixedUpdateAwaiter` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ButtonHandler.cs:11` | `ButtonHandler` | campo | `_alphaModifier` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ButtonHandler.cs:18` | `ButtonHandler` | método | `Awake` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/ButtonHandler.cs:24` | `ButtonHandler` | método | `Start` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/ButtonHandler.cs:30` | `ButtonHandler` | método | `FadeButton` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ButtonHandler.cs:45` | `ButtonHandler` | método | `ShowButton` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ButtonHandler.cs:60` | `ButtonHandler` | método | `OnPointerEnter` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/ButtonHandler.cs:66` | `ButtonHandler` | método | `OnPointerExit` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:12` | `DebugUI` | campo | `AlivePlayersText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:13` | `DebugUI` | campo | `AliveBotsText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:14` | `DebugUI` | campo | `ClientsText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:15` | `DebugUI` | campo | `PingText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:16` | `DebugUI` | campo | `RTTText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:17` | `DebugUI` | campo | `ServerFPSText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:18` | `DebugUI` | campo | `Border` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:19` | `DebugUI` | campo | `Frame` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:21` | `DebugUI` | campo | `_serverHeight` | private const | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:22` | `DebugUI` | campo | `_clientHeight` | private const | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:24` | `DebugUI` | campo | `_server` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:25` | `DebugUI` | campo | `_coopHandler` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:26` | `DebugUI` | campo | `_frameCounter` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:27` | `DebugUI` | campo | `_isServer` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:28` | `DebugUI` | campo | `_alivePlayers` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:29` | `DebugUI` | campo | `_aliveBots` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:55` | `DebugUI` | campo | `DefaultColor` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:57` | `DebugUI` | método | `Awake` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:103` | `DebugUI` | método | `Update` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:132` | `DebugUI` | método | `GetServerFPSColor` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:147` | `DebugUI` | método | `GetRTTColor` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:162` | `DebugUI` | método | `GetPingColor` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:177` | `DebugUI` | método | `CheckAndAdd` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:197` | `DebugUI` | método | `OnEnable` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:202` | `DebugUI` | método | `OnDisable` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:217` | `DebugUI` | método | `AddPlayer` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:223` | `DebugUI` | método | `PlayerDied` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:229` | `DebugUI` | método | `AddBot` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:235` | `DebugUI` | método | `BotDied` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUI.cs:6` | `FikaChatUI` | campo | `ChatText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUI.cs:7` | `FikaChatUI` | campo | `MessageText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUI.cs:8` | `FikaChatUI` | campo | `InputField` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUI.cs:9` | `FikaChatUI` | campo | `ScrollView` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUI.cs:10` | `FikaChatUI` | campo | `SendButton` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUI.cs:11` | `FikaChatUI` | campo | `CloseButton` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:17` | `FikaChatUIScript` | propriedade | `IsActive` | public static | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:27` | `FikaChatUIScript` | campo | `_fikaChatUI` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:28` | `FikaChatUIScript` | campo | `_chatMessages` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:29` | `FikaChatUIScript` | campo | `_stringBuilder` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:30` | `FikaChatUIScript` | campo | `_nickname` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:31` | `FikaChatUIScript` | campo | `_isServer` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:32` | `FikaChatUIScript` | campo | `_shouldClose` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:33` | `FikaChatUIScript` | campo | `_closeTimer` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:34` | `FikaChatUIScript` | campo | `_closeThreshold` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:35` | `FikaChatUIScript` | campo | `_isActive` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:36` | `FikaChatUIScript` | campo | `_mainScreen` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:38` | `FikaChatUIScript` | método | `Update` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:51` | `FikaChatUIScript` | método | `Awake` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:72` | `FikaChatUIScript` | método | `Start` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:81` | `FikaChatUIScript` | método | `AddMessage` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:99` | `FikaChatUIScript` | método | `OnSubmit` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:116` | `FikaChatUIScript` | método | `OpenChat` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:130` | `FikaChatUIScript` | método | `CloseChat` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:144` | `FikaChatUIScript` | método | `OpenAndSelectInput` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:150` | `FikaChatUIScript` | método | `ToggleChat` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:169` | `FikaChatUIScript` | método | `SendMessage` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:174` | `FikaChatUIScript` | método | `SelectInput` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:181` | `FikaChatUIScript` | método | `OnDestroy` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:188` | `FikaChatUIScript` | método | `Create` | internal static | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:206` | `FikaChatUIScript` | método | `TranslateCommand` | public override | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:228` | `FikaChatUIScript` | método | `TranslateAxes` | public override | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:236` | `FikaChatUIScript` | método | `ShouldLockCursor` | public override | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:249` | `ChatMessage` | campo | `_sender` | private readonly | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:250` | `ChatMessage` | campo | `_message` | private readonly | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:252` | `ChatMessage` | construtor | `ChatMessage` |  | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs:5` | `FreecamUI` | campo | `OverlayGroup` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs:6` | `FreecamUI` | campo | `JumpText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs:7` | `FreecamUI` | campo | `SwapMode` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs:8` | `FreecamUI` | campo | `DetachText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs:9` | `FreecamUI` | campo | `TeleportText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs:10` | `FreecamUI` | campo | `VisionText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs:11` | `FreecamUI` | campo | `CullingText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs:12` | `FreecamUI` | campo | `InputText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs:13` | `FreecamUI` | campo | `TurboText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs:14` | `FreecamUI` | campo | `PlayerList` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs:15` | `FreecamUI` | campo | `ListOfPlayers` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs:17` | `FreecamUI` | campo | `ListPlayerPrefab` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/IntUpDown.cs:17` | `IntUpDown` | método | `IncreaseAmount` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/IntUpDown.cs:25` | `IntUpDown` | método | `DecreaseAmount` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:13` | `ListPlayer` | campo | `BackgroundBorder` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:16` | `ListPlayer` | campo | `Background` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:19` | `ListPlayer` | campo | `HPText` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:22` | `ListPlayer` | campo | `NameText` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:25` | `ListPlayer` | campo | `FactionText` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:28` | `ListPlayer` | campo | `HPBackground` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:31` | `ListPlayer` | campo | `NameBackground` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:34` | `ListPlayer` | campo | `FactionBackground` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:37` | `ListPlayer` | campo | `_tweenLength` | private const | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:39` | `ListPlayer` | propriedade | `Player` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:40` | `ListPlayer` | campo | `_lastHealth` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:46` | `ListPlayer` | método | `ManualUpdate` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:58` | `ListPlayer` | método | `Init` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:79` | `ListPlayer` | método | `GetPlayerRole` | private static | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:114` | `ListPlayer` | método | `GetRoleColor` | private static | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:164` | `ListPlayer` | método | `ToggleBackground` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:170` | `ListPlayer` | método | `UpdateHealth` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenPlayer.cs:7` | `LoadingScreenPlayer` | campo | `Nickname` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenPlayer.cs:8` | `LoadingScreenPlayer` | campo | `Percentage` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenPlayer.cs:9` | `LoadingScreenPlayer` | campo | `ProgressBar` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenPlayer.cs:19` | `LoadingScreenPlayer` | campo | `_division` | private const | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenPlayer.cs:20` | `LoadingScreenPlayer` | campo | `_tweenDuration` | private const | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenPlayer.cs:22` | `LoadingScreenPlayer` | campo | `_progress` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenPlayer.cs:24` | `LoadingScreenPlayer` | método | `SetNickname` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenPlayer.cs:29` | `LoadingScreenPlayer` | método | `SetProgress` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:9` | `LoadingScreenUI` | propriedade | `Instance` | public static | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:11` | `LoadingScreenUI` | campo | `LoadingPlayerPrefab` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:12` | `LoadingScreenUI` | campo | `Stack` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:14` | `LoadingScreenUI` | campo | `_loadingPlayers` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:16` | `LoadingScreenUI` | método | `Awake` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:21` | `LoadingScreenUI` | método | `ReInitAfterTransit` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:38` | `LoadingScreenUI` | método | `GetPlayersPacket` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:59` | `LoadingScreenUI` | método | `GetLatestStates` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:77` | `LoadingScreenUI` | método | `UpdateAndBroadcast` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:89` | `LoadingScreenUI` | método | `SetProgress` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:97` | `LoadingScreenUI` | método | `AddPlayer` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:111` | `LoadingScreenUI` | método | `DeletePlayer` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:120` | `LoadingScreenUI` | método | `OnDestroy` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:125` | `LoadingScreenUI` | método | `ClearData` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUI.cs:7` | `MainMenuUI` | campo | `RefreshButton` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUI.cs:8` | `MainMenuUI` | campo | `Label` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUI.cs:9` | `MainMenuUI` | campo | `PlayerTemplate` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUI.cs:11` | `MainMenuUI` | método | `UpdateLabel` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIPlayer.cs:8` | `MainMenuUIPlayer` | campo | `PlayerName` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIPlayer.cs:9` | `MainMenuUIPlayer` | campo | `PlayerLevel` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIPlayer.cs:10` | `MainMenuUIPlayer` | campo | `PlayerStatus` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIPlayer.cs:11` | `MainMenuUIPlayer` | campo | `StatusImage` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIPlayer.cs:12` | `MainMenuUIPlayer` | campo | `JoinButton` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIPlayer.cs:14` | `MainMenuUIPlayer` | método | `SetActivity` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIPlayer.cs:31` | `MainMenuUIPlayer` | método | `SetImageColor` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:51` | `MainMenuUIScript` | campo | `_instance` | private static | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:53` | `MainMenuUIScript` | campo | `_queryRoutine` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:54` | `MainMenuUIScript` | campo | `_mainMenuUI` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:55` | `MainMenuUIScript` | campo | `_playerTemplate` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:56` | `MainMenuUIScript` | campo | `_userInterface` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:57` | `MainMenuUIScript` | campo | `_players` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:58` | `MainMenuUIScript` | campo | `_lastRefresh` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:59` | `MainMenuUIScript` | campo | `_lastSet` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:60` | `MainMenuUIScript` | campo | `_transformToScale` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:61` | `MainMenuUIScript` | campo | `_backendSession` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:63` | `MainMenuUIScript` | campo | `_joinInProgress` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:64` | `MainMenuUIScript` | campo | `_joinInProgressLock` | private readonly | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:66` | `MainMenuUIScript` | campo | `_minSecondsToWait` | private const | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:88` | `MainMenuUIScript` | método | `Start` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:101` | `MainMenuUIScript` | método | `OnEnable` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:125` | `MainMenuUIScript` | método | `OnDisable` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:133` | `MainMenuUIScript` | método | `CreateMainMenuUI` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:157` | `MainMenuUIScript` | método | `ManualRefresh` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:166` | `MainMenuUIScript` | método | `QueryPlayers` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:178` | `MainMenuUIScript` | método | `ClearAndQueryPlayers` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:191` | `MainMenuUIScript` | método | `ConvertToTime` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:207` | `MainMenuUIScript` | método | `IsStaticTimeLocation` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:212` | `MainMenuUIScript` | método | `SetupPlayers` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:397` | `MainMenuUIScript` | método | `ScavBlocked` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:412` | `MainMenuUIScript` | método | `UpdatePresence` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:8` | `MatchMakerUI` | campo | `ServerBrowserPanel` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:9` | `MatchMakerUI` | campo | `RefreshButton` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:10` | `MatchMakerUI` | campo | `RaidGroupHostButton` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:11` | `MatchMakerUI` | campo | `RaidGroupDefaultToClone` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:12` | `MatchMakerUI` | campo | `DediSelection` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:13` | `MatchMakerUI` | campo | `StartButton` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:14` | `MatchMakerUI` | campo | `CloseButton` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:15` | `MatchMakerUI` | campo | `DedicatedToggle` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:16` | `MatchMakerUI` | campo | `LoadingScreen` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:17` | `MatchMakerUI` | campo | `LoadingImage` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:18` | `MatchMakerUI` | campo | `SpectatorToggle` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:20` | `MatchMakerUI` | campo | `RaidsText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:21` | `MatchMakerUI` | campo | `JoinText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:22` | `MatchMakerUI` | campo | `HostRaidText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:23` | `MatchMakerUI` | campo | `SelectAmountText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:24` | `MatchMakerUI` | campo | `UseDedicatedHostText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:25` | `MatchMakerUI` | campo | `StartText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:26` | `MatchMakerUI` | campo | `LoadingAnimationText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:27` | `MatchMakerUI` | campo | `LoadingScreenHeaderText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:28` | `MatchMakerUI` | campo | `LoadingScreenInfoText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:29` | `MatchMakerUI` | campo | `JoinAsSpectatorText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:30` | `MatchMakerUI` | campo | `HeadlessSelection` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:32` | `MatchMakerUI` | método | `Awake` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:26` | `MatchMakerUIScript` | campo | `_fikaMatchMakerUi` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:27` | `MatchMakerUIScript` | campo | `_matches` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:28` | `MatchMakerUIScript` | campo | `_matchesListObjects` | private readonly | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:29` | `MatchMakerUIScript` | campo | `_stopQuery` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:30` | `MatchMakerUIScript` | campo | `_newBackButton` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:31` | `MatchMakerUIScript` | campo | `_profileId` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:32` | `MatchMakerUIScript` | campo | `_lastRefreshed` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:33` | `MatchMakerUIScript` | campo | `_started` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:34` | `MatchMakerUIScript` | campo | `_serverQueryRoutine` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:35` | `MatchMakerUIScript` | campo | `_dotTimer` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:36` | `MatchMakerUIScript` | campo | `_dotCount` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:37` | `MatchMakerUIScript` | campo | `_mmGameObject` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:39` | `MatchMakerUIScript` | campo | `_dotInterval` | private const | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:41` | `MatchMakerUIScript` | campo | `AcceptButton` | internal | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:42` | `MatchMakerUIScript` | campo | `RaidSettings` | internal | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:43` | `MatchMakerUIScript` | campo | `BackButton` | internal | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:45` | `MatchMakerUIScript` | método | `OnEnable` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:57` | `MatchMakerUIScript` | método | `OnDisable` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:68` | `MatchMakerUIScript` | método | `Start` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:76` | `MatchMakerUIScript` | método | `Update` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:101` | `MatchMakerUIScript` | método | `DestroyThis` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:115` | `MatchMakerUIScript` | método | `OnDestroy` | protected | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:124` | `MatchMakerUIScript` | método | `CreateMatchMakerUI` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:365` | `MatchMakerUIScript` | método | `ToggleLoading` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:387` | `MatchMakerUIScript` | método | `AutoRefresh` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:396` | `MatchMakerUIScript` | método | `ManualRefresh` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:406` | `MatchMakerUIScript` | método | `JoinMatch` | public static async | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:464` | `MatchMakerUIScript` | método | `RefreshUI` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:663` | `MatchMakerUIScript` | método | `ServerQuery` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs:6` | `RaidAdminUI` | campo | `ClientSelection` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs:7` | `RaidAdminUI` | campo | `CloseButton` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs:9` | `RaidAdminUI` | campo | `InfoPane` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs:11` | `RaidAdminUI` | campo | `HeaderText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs:12` | `RaidAdminUI` | campo | `SentPacketsText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs:13` | `RaidAdminUI` | campo | `ReceivedPacketsText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs:14` | `RaidAdminUI` | campo | `SentDataText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs:15` | `RaidAdminUI` | campo | `ReceivedDataText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs:16` | `RaidAdminUI` | campo | `PacketLossText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs:17` | `RaidAdminUI` | campo | `PacketLossPercentText` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs:18` | `RaidAdminUI` | campo | `KickButton` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:14` | `RaidAdminUIScript` | campo | `_raidAdminUI` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:15` | `RaidAdminUIScript` | campo | `_server` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:16` | `RaidAdminUIScript` | campo | `_netManager` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:17` | `RaidAdminUIScript` | campo | `_currentPeer` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:18` | `RaidAdminUIScript` | campo | `_counter` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:19` | `RaidAdminUIScript` | campo | `_counterThreshold` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:20` | `RaidAdminUIScript` | campo | `_peers` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:22` | `RaidAdminUIScript` | método | `Awake` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:39` | `RaidAdminUIScript` | método | `Update` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:52` | `RaidAdminUIScript` | método | `OnDestroy` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:57` | `RaidAdminUIScript` | método | `UpdatePeerData` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:69` | `RaidAdminUIScript` | método | `FormatBytes` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:89` | `RaidAdminUIScript` | método | `OnKickButton` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:98` | `RaidAdminUIScript` | método | `OnClientSelection` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:119` | `RaidAdminUIScript` | método | `ResetInfoPane` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:130` | `RaidAdminUIScript` | método | `Show` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:137` | `RaidAdminUIScript` | método | `ShowRoutine` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:149` | `RaidAdminUIScript` | método | `RefreshOptions` | private | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:177` | `RaidAdminUIScript` | método | `Close` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:184` | `RaidAdminUIScript` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:207` | `RaidAdminUIScript` | método | `ShouldLockCursor` | public override | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:212` | `RaidAdminUIScript` | método | `TranslateAxes` | public override | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:217` | `RaidAdminUIScript` | método | `TranslateCommand` | public override | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:228` | `RaidAdminUIScript` | método | `Toggle` | internal | |
| `Fika-Plugin/Fika.Core/UI/Custom/SendItemUI.cs:8` | `SendItemUI` | campo | `CloseButton` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/SendItemUI.cs:9` | `SendItemUI` | campo | `SendButton` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/SendItemUI.cs:10` | `SendItemUI` | campo | `PlayersDropdown` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/SendItemUI.cs:11` | `SendItemUI` | campo | `PlayersFilter` | public | |
| `Fika-Plugin/Fika.Core/UI/Custom/SendItemUI.cs:19` | `SendItemUI` | método | `Awake` | protected | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:25` | `FikaUIGlobals` | campo | `_keyValuePairs` | private static readonly | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:40` | `FikaUIGlobals` | método | `CreateOverlayText` | public static | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:80` | `FikaUIGlobals` | método | `ShowFikaMessage` | public static | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:116` | `FikaUIGlobals` | método | `ShowFikaMessage` | public static | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:191` | `FikaUIGlobals` | método | `GetHexByColor` | private static | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:202` | `FikaUIGlobals` | método | `ColorizeText` | public static | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:212` | `FikaUIGlobals` | método | `BoldText` | public static | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:234` | `FikaUIGlobals` | método | `FormattedTime` | public static | |
| `Fika-Plugin/Fika.Core/UI/Models/AvailableReceiversRequest.cs:9` | `AvailableReceiversRequest` | campo | `Id` | public | |
| `Fika-Plugin/Fika.Core/UI/Models/FikaLocalization.cs:5` | `FikaLocalization` | propriedade | `TermsOfService` | public | |
| `Fika-Plugin/Fika.Core/UI/Models/FikaLocalization.cs:6` | `FikaLocalization` | propriedade | `TermsOfServiceAccepted` | public | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs:9` | `None` | método | `LobbyEntry` | public | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs:14` | `None` | campo | `ServerId` | public | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs:17` | `None` | campo | `HostUsername` | public | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs:20` | `None` | campo | `PlayerCount` | public | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs:23` | `None` | campo | `Status` | public | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs:26` | `None` | campo | `Location` | public | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs:29` | `None` | campo | `Side` | public | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs:32` | `None` | campo | `Time` | public | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs:35` | `None` | campo | `Players` | public | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs:38` | `None` | campo | `IsHeadless` | public | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs:41` | `None` | campo | `HeadlessRequesterNickname` | public | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementView_Show_Patch.cs:13` | `AchievementView_Show_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementView_Show_Patch.cs:20` | `AchievementView_Show_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementsScreen_Show_Patch.cs:12` | `AchievementsScreen_Show_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementsScreen_Show_Patch.cs:18` | `AchievementsScreen_Show_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/ChangeGameModeButton_Patch.cs:12` | `ChangeGameModeButton_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/ChangeGameModeButton_Patch.cs:18` | `ChangeGameModeButton_Patch` | método | `PrefixChange` | private static | |
| `Fika-Plugin/Fika.Core/UI/Patches/CoopSettingsWindow_Show_Patch.cs:11` | `CoopSettingsWindow_Show_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/CoopSettingsWindow_Show_Patch.cs:17` | `CoopSettingsWindow_Show_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableInsuranceReadyButton_Patch.cs:15` | `DisableInsuranceReadyButton_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableInsuranceReadyButton_Patch.cs:21` | `DisableInsuranceReadyButton_Patch` | método | `Postfix` | static | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableMatchSettingsReadyButton_Patch.cs:15` | `DisableMatchSettingsReadyButton_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableMatchSettingsReadyButton_Patch.cs:21` | `DisableMatchSettingsReadyButton_Patch` | método | `Postfix` | static | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableReadyButton_Patch.cs:15` | `DisableReadyButton_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableReadyButton_Patch.cs:21` | `DisableReadyButton_Patch` | método | `Postfix` | static | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisconnectButton_Patch.cs:12` | `DisconnectButton_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisconnectButton_Patch.cs:18` | `DisconnectButton_Patch` | método | `Prefix` | static | |
| `Fika-Plugin/Fika.Core/UI/Patches/FikaVersionLabel_Patch.cs:16` | `FikaVersionLabel_Patch` | campo | `_versionLabel` | private static | |
| `Fika-Plugin/Fika.Core/UI/Patches/FikaVersionLabel_Patch.cs:17` | `FikaVersionLabel_Patch` | campo | `_versionNumberTraverse` | private static | |
| `Fika-Plugin/Fika.Core/UI/Patches/FikaVersionLabel_Patch.cs:18` | `FikaVersionLabel_Patch` | campo | `_officialVersion` | private static | |
| `Fika-Plugin/Fika.Core/UI/Patches/FikaVersionLabel_Patch.cs:20` | `FikaVersionLabel_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/FikaVersionLabel_Patch.cs:27` | `FikaVersionLabel_Patch` | método | `PatchPostfix` | internal static | |
| `Fika-Plugin/Fika.Core/UI/Patches/FikaVersionLabel_Patch.cs:49` | `FikaVersionLabel_Patch` | método | `UpdateVersionLabel` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:26` | `ItemContext_Patch` | campo | `_lastIndex` | private static | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:27` | `ItemContext_Patch` | campo | `_uiFixesParent` | private static readonly | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:29` | `ItemContext_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:37` | `ItemContext_Patch` | método | `Prefix` | private static | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:210` | `SendItemsPayload` | campo | `Action` | public | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:213` | `SendItemsPayload` | campo | `ItemIds` | public | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:216` | `SendItemsPayload` | campo | `Target` | public | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/LoadingLootPatch.cs:10` | `LoadingLootPatch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/LoadingLootPatch.cs:17` | `LoadingLootPatch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapCachingPatch.cs:10` | `MapCachingPatch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapCachingPatch.cs:17` | `MapCachingPatch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapLoadingPatch.cs:11` | `MapLoadingPatch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapLoadingPatch.cs:18` | `MapLoadingPatch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuControllerClass_method_55_Patch.cs:11` | `MainMenuControllerClass_method_55_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuControllerClass_method_55_Patch.cs:18` | `MainMenuControllerClass_method_55_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/GClass3871_ShowAction_Patch.cs:13` | `GClass3871_ShowAction_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/GClass3871_ShowAction_Patch.cs:20` | `GClass3871_ShowAction_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/HideoutPlayerOwner_SetPointOfView_Patch.cs:10` | `HideoutPlayerOwner_SetPointOfView_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/HideoutPlayerOwner_SetPointOfView_Patch.cs:17` | `HideoutPlayerOwner_SetPointOfView_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_Awake_Patch.cs:10` | `MenuScreen_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_Awake_Patch.cs:17` | `MenuScreen_Awake_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_method_9_Patch.cs:10` | `MenuScreen_method_9_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_method_9_Patch.cs:17` | `MenuScreen_method_9_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/RagfairScreen_Show_Patch.cs:10` | `RagfairScreen_Show_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/RagfairScreen_Show_Patch.cs:17` | `RagfairScreen_Show_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Awake_Patch.cs:10` | `MatchmakerAcceptScreen_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Awake_Patch.cs:17` | `MatchmakerAcceptScreen_Awake_Patch` | método | `PatchPrefix` | private static | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Show_Patch.cs:14` | `MatchmakerAcceptScreen_Show_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Show_Patch.cs:21` | `MatchmakerAcceptScreen_Show_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Show_Patch.cs:32` | `MatchmakerAcceptScreen_Show_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Awake_Patch.cs:12` | `MatchmakerOfflineRaidScreen_Show_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Awake_Patch.cs:20` | `MatchmakerOfflineRaidScreen_Show_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Close_Patch.cs:10` | `MatchmakerOfflineRaidScreen_Close_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Close_Patch.cs:17` | `MatchmakerOfflineRaidScreen_Close_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch.cs:12` | `MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch.cs:18` | `MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/MenuTaskBar_Patch.cs:19` | `MenuTaskBar_Patch` | campo | `_lastDownload` | private static | |
| `Fika-Plugin/Fika.Core/UI/Patches/MenuTaskBar_Patch.cs:21` | `MenuTaskBar_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/MenuTaskBar_Patch.cs:27` | `MenuTaskBar_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/PartyInfoPanel_Show_Patch.cs:10` | `PartyInfoPanel_Show_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/PartyInfoPanel_Show_Patch.cs:17` | `PartyInfoPanel_Show_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/PartyInfoPanel_Show_Patch.cs:26` | `PartyInfoPanel_Show_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_Show_Patch.cs:10` | `RaidSettingsWindow_Show_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_Show_Patch.cs:17` | `RaidSettingsWindow_Show_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_method_8_Patch.cs:14` | `RaidSettingsWindow_method_8_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_method_8_Patch.cs:21` | `RaidSettingsWindow_method_8_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/UI/Patches/SessionResultExitStatus_Show_Patch.cs:13` | `SessionResultExitStatus_Show_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/SessionResultExitStatus_Show_Patch.cs:25` | `SessionResultExitStatus_Show_Patch` | método | `PatchPostfix` | static | |
| `Fika-Plugin/Fika.Core/UI/Patches/TarkovApplication_method_16_Patch.cs:13` | `TarkovApplication_method_16_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/UI/Patches/TarkovApplication_method_16_Patch.cs:20` | `TarkovApplication_method_16_Patch` | método | `Postfix` | internal static | |
