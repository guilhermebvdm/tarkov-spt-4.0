# Inventário — FIKA F04

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **35** · Linhas: **4757**
- Tipos: **50**
- Ocorrências de patch (atributos + alvos): **55**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **4**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs` | 172 | Bleedout | | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs` | 253 | ReviveInteractable | | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs` | 105 | HandsControllerFactory | | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs` | 213 | ClientPacketSender | | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/IPacketSender.cs` | 14 | IPacketSender | | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ObservedPacketSender.cs` | 28 | ObservedPacketSender | | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs` | 221 | ServerPacketSender | | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/FikaPlayer_OnItemAddedOrRemoved_Transpiler.cs` | 30 | FikaPlayer_OnItemAddedOrRemoved_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_CheckArmorHitByDirection_Transpiler.cs` | 26 | Player_CheckArmorHitByDirection_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_IsShotDeflectedByHeavyArmor_Transpiler.cs` | 28 | Player_IsShotDeflectedByHeavyArmor_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_ProceedDamageThroughArmor_Patch.cs` | 78 | Player_ProceedDamageThroughArmor_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_RecalculateEquipmentParams_Transpiler.cs` | 34 | Player_RecalculateEquipmentParams_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_TryGetArmorResistData_Transpiler.cs` | 28 | Player_TryGetArmorResistData_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_method_95_Transpiler.cs` | 30 | Player_method_95_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Bugfixes/PartyInfoPanel_method_3_Patch.cs` | 31 | PartyInfoPanel_method_3_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_PreviousRotation_Transpiler.cs` | 29 | MovementContext_PreviousRotation_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_RestorePreviousYaw_Transpiler.cs` | 34 | MovementContext_RestorePreviousYaw_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_Rotation_Transpiler.cs` | 29 | MovementContext_Rotation_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_11_Transpiler.cs` | 29 | MovementContext_method_11_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_9_Transpiler.cs` | 31 | MovementContext_method_9_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Muzzle/MuzzleManager_Play_Patch.cs` | 43 | MuzzleManager_Play_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs` | 60 | GetProfileAtEndOfRaidPatch_Override, FixSavageInventoryScreenPatch_Override | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs` | 168 | OfflineRaidSettingsMenuPatch_Override | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch.cs` | 21 | PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/ScavProfileLoad_Override.cs` | 22 | ScavProfileLoad_Override | | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/BodyPartCollider_SetUpPlayer_Patch.cs` | 44 | BodyPartCollider_SetUpPlayer_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_HasMarkOfUnknown_Patch.cs` | 39 | Player_HasMarkOfUnknown_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_Hide_Patch.cs` | 21 | Player_Hide_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_ManageAggressor_Patch.cs` | 31 | Player_ManageAggressor_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_OnDead_Patch.cs` | 30 | Player_OnDead_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SetDogtagInfo_Patch.cs` | 31 | Player_SetDogtagInfo_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SpawnInHands_Patch.cs` | 53 | Player_SpawnInHands_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/ClientHealthController_Kill_Patch.cs` | 29 | ClientHealthController_Kill_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/GetActionsClass_GetAvailableActions_Patch.cs` | 31 | GetActionsClass_GetAvailableActions_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs` | 2691 | FikaPlayer, KeyHandler, LootableContainerInteractionHandler, EmptyHandsControllerHandler, FirearmControllerHandler, UsableItemControllerHandler, PortableRangeFinderControllerHandler, QuickUseItemControllerHandler, MedsControllerHandler, FoodControllerHandler, KnifeControllerHandler, QuickKnifeControllerHandler, GrenadeControllerHandler, QuickGrenadeControllerHandler, ProceedCallbackHandler | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:11` | class | `Bleedout` | internal sealed | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:15` | class | `ReviveInteractable` | internal sealed | InteractableObject | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:16` | class | `HandsControllerFactory` | internal sealed |  | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:24` | class | `ClientPacketSender` | public | MonoBehaviour, IPacketSender | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/IPacketSender.cs:7` | interface | `IPacketSender` | public |  | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ObservedPacketSender.cs:8` | class | `ObservedPacketSender` | public sealed | MonoBehaviour, IPacketSender | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:24` | class | `ServerPacketSender` | public sealed | MonoBehaviour, IPacketSender | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/FikaPlayer_OnItemAddedOrRemoved_Transpiler.cs:14` | class | `FikaPlayer_OnItemAddedOrRemoved_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_CheckArmorHitByDirection_Transpiler.cs:13` | class | `Player_CheckArmorHitByDirection_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_IsShotDeflectedByHeavyArmor_Transpiler.cs:13` | class | `Player_IsShotDeflectedByHeavyArmor_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_ProceedDamageThroughArmor_Patch.cs:14` | class | `Player_ProceedDamageThroughArmor_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_RecalculateEquipmentParams_Transpiler.cs:14` | class | `Player_RecalculateEquipmentParams_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_TryGetArmorResistData_Transpiler.cs:13` | class | `Player_TryGetArmorResistData_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_method_95_Transpiler.cs:13` | class | `Player_method_95_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Bugfixes/PartyInfoPanel_method_3_Patch.cs:13` | class | `PartyInfoPanel_method_3_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_PreviousRotation_Transpiler.cs:12` | class | `MovementContext_PreviousRotation_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_RestorePreviousYaw_Transpiler.cs:12` | class | `MovementContext_RestorePreviousYaw_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_Rotation_Transpiler.cs:12` | class | `MovementContext_Rotation_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_11_Transpiler.cs:12` | class | `MovementContext_method_11_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_9_Transpiler.cs:12` | class | `MovementContext_method_9_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Muzzle/MuzzleManager_Play_Patch.cs:12` | class | `MuzzleManager_Play_Patch` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:12` | class | `GetProfileAtEndOfRaidPatch_Override` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:31` | class | `FixSavageInventoryScreenPatch_Override` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:12` | class | `OfflineRaidSettingsMenuPatch_Override` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch.cs:8` | class | `PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/ScavProfileLoad_Override.cs:7` | class | `ScavProfileLoad_Override` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/BodyPartCollider_SetUpPlayer_Patch.cs:11` | class | `BodyPartCollider_SetUpPlayer_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_HasMarkOfUnknown_Patch.cs:8` | class | `Player_HasMarkOfUnknown_Patch` |  | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_Hide_Patch.cs:7` | class | `Player_Hide_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_ManageAggressor_Patch.cs:13` | class | `Player_ManageAggressor_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_OnDead_Patch.cs:13` | class | `Player_OnDead_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SetDogtagInfo_Patch.cs:13` | class | `Player_SetDogtagInfo_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SpawnInHands_Patch.cs:15` | class | `Player_SpawnInHands_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/ClientHealthController_Kill_Patch.cs:9` | class | `ClientHealthController_Kill_Patch` | internal sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/GetActionsClass_GetAvailableActions_Patch.cs:10` | class | `GetActionsClass_GetAvailableActions_Patch` | internal sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:49` | class | `FikaPlayer` | public | LocalPlayer | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2082` | class | `KeyHandler` | public sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2093` | class | `LootableContainerInteractionHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2113` | class | `EmptyHandsControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2163` | class | `FirearmControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2215` | class | `UsableItemControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2266` | class | `PortableRangeFinderControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2317` | class | `QuickUseItemControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2368` | class | `MedsControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2422` | class | `FoodControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2477` | class | `KnifeControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2528` | class | `QuickKnifeControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2579` | class | `GrenadeControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2630` | class | `QuickGrenadeControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2681` | class | `ProceedCallbackHandler` | private sealed |  | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/FikaPlayer_OnItemAddedOrRemoved_Transpiler.cs:18` | `FikaPlayer_OnItemAddedOrRemoved_Transpiler` | alvo | `AccessTools.Method(typeof(FikaPlayer),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/FikaPlayer_OnItemAddedOrRemoved_Transpiler.cs:22` | `FikaPlayer_OnItemAddedOrRemoved_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_CheckArmorHitByDirection_Transpiler.cs:17` | `Player_CheckArmorHitByDirection_Transpiler` | alvo | `AccessTools.Method(typeof(Player),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_CheckArmorHitByDirection_Transpiler.cs:21` | `Player_CheckArmorHitByDirection_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_IsShotDeflectedByHeavyArmor_Transpiler.cs:17` | `Player_IsShotDeflectedByHeavyArmor_Transpiler` | alvo | `AccessTools.Method(typeof(Player),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_IsShotDeflectedByHeavyArmor_Transpiler.cs:21` | `Player_IsShotDeflectedByHeavyArmor_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_ProceedDamageThroughArmor_Patch.cs:18` | `Player_ProceedDamageThroughArmor_Patch` | alvo | `AccessTools.Method(typeof(Player),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_ProceedDamageThroughArmor_Patch.cs:22` | `Player_ProceedDamageThroughArmor_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_RecalculateEquipmentParams_Transpiler.cs:18` | `Player_RecalculateEquipmentParams_Transpiler` | alvo | `AccessTools.Method(typeof(Player),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_RecalculateEquipmentParams_Transpiler.cs:22` | `Player_RecalculateEquipmentParams_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_TryGetArmorResistData_Transpiler.cs:17` | `Player_TryGetArmorResistData_Transpiler` | alvo | `AccessTools.Method(typeof(Player),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_TryGetArmorResistData_Transpiler.cs:21` | `Player_TryGetArmorResistData_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_method_95_Transpiler.cs:17` | `Player_method_95_Transpiler` | alvo | `AccessTools.Method(typeof(Player),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_method_95_Transpiler.cs:21` | `Player_method_95_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Bugfixes/PartyInfoPanel_method_3_Patch.cs:17` | `PartyInfoPanel_method_3_Patch` | alvo | `typeof(PartyInfoPanel).GetMethod(nameof(PartyInfoPanel.method_3))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Bugfixes/PartyInfoPanel_method_3_Patch.cs:20` | `PartyInfoPanel_method_3_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_PreviousRotation_Transpiler.cs:21` | `MovementContext_PreviousRotation_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_RestorePreviousYaw_Transpiler.cs:17` | `MovementContext_RestorePreviousYaw_Transpiler` | alvo | `.GetMethod(nameof(MovementContext.RestorePreviousYaw))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_RestorePreviousYaw_Transpiler.cs:20` | `MovementContext_RestorePreviousYaw_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_Rotation_Transpiler.cs:21` | `MovementContext_Rotation_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_11_Transpiler.cs:17` | `MovementContext_method_11_Transpiler` | alvo | `.GetMethod(nameof(MovementContext.method_11))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_11_Transpiler.cs:20` | `MovementContext_method_11_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_9_Transpiler.cs:17` | `MovementContext_method_9_Transpiler` | alvo | `.GetMethod(nameof(MovementContext.method_9))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_9_Transpiler.cs:20` | `MovementContext_method_9_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Muzzle/MuzzleManager_Play_Patch.cs:17` | `MuzzleManager_Play_Patch` | alvo | `.GetMethod(nameof(MuzzleManager.Play))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Muzzle/MuzzleManager_Play_Patch.cs:20` | `MuzzleManager_Play_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:18` | `GetProfileAtEndOfRaidPatch_Override` | alvo | `AccessTools.Method(typeof(CoopGame), nameof(CoopGame.Stop))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:21` | `GetProfileAtEndOfRaidPatch_Override` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:35` | `FixSavageInventoryScreenPatch_Override` | alvo | `AccessTools.Method(typeof(PostRaidHealthScreenClass), nameof(PostRaidHealthScreenClass.method_2))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:38` | `FixSavageInventoryScreenPatch_Override` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:16` | `OfflineRaidSettingsMenuPatch_Override` | alvo | `AccessTools.Method(typeof(RaidSettingsWindow),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:23` | `OfflineRaidSettingsMenuPatch_Override` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch.cs:12` | `PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch` | alvo | `AccessTools.Method(typeof(PmcFoundInRaidEquipment),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch.cs:16` | `PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/ScavProfileLoad_Override.cs:11` | `ScavProfileLoad_Override` | alvo | `typeof(TarkovApplication).GetMethod(nameof(TarkovApplication.method_52))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/ScavProfileLoad_Override.cs:14` | `ScavProfileLoad_Override` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/BodyPartCollider_SetUpPlayer_Patch.cs:15` | `BodyPartCollider_SetUpPlayer_Patch` | alvo | `typeof(BodyPartCollider).GetMethod(nameof(BodyPartCollider.SetUpPlayer))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/BodyPartCollider_SetUpPlayer_Patch.cs:18` | `BodyPartCollider_SetUpPlayer_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_HasMarkOfUnknown_Patch.cs:12` | `Player_HasMarkOfUnknown_Patch` | alvo | `typeof(Player).GetMethod(nameof(Player.HasMarkOfUnknown))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_HasMarkOfUnknown_Patch.cs:15` | `Player_HasMarkOfUnknown_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_Hide_Patch.cs:12` | `Player_Hide_Patch` | alvo | `.GetMethod(nameof(LocalPlayer.Hide))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_Hide_Patch.cs:15` | `Player_Hide_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_ManageAggressor_Patch.cs:18` | `Player_ManageAggressor_Patch` | alvo | `.GetMethod(nameof(LocalPlayer.ManageAggressor))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_ManageAggressor_Patch.cs:21` | `Player_ManageAggressor_Patch` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_ManageAggressor_Patch.cs:28` | `Player_ManageAggressor_Patch` | alvo | `typeof(Player).GetMethod(nameof(Player.ManageAggressor)))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_OnDead_Patch.cs:18` | `Player_OnDead_Patch` | alvo | `.GetMethod(nameof(LocalPlayer.OnDead))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_OnDead_Patch.cs:21` | `Player_OnDead_Patch` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_OnDead_Patch.cs:27` | `Player_OnDead_Patch` | alvo | `typeof(Player).GetMethod(nameof(Player.OnDead)))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SetDogtagInfo_Patch.cs:17` | `Player_SetDogtagInfo_Patch` | alvo | `typeof(Player).GetMethod(nameof(Player.SetDogtagInfo))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SetDogtagInfo_Patch.cs:20` | `Player_SetDogtagInfo_Patch` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SpawnInHands_Patch.cs:19` | `Player_SpawnInHands_Patch` | alvo | `typeof(Player).GetMethod(nameof(Player.SpawnInHands))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SpawnInHands_Patch.cs:22` | `Player_SpawnInHands_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/ClientHealthController_Kill_Patch.cs:14` | `ClientHealthController_Kill_Patch` | alvo | `.GetMethod(nameof(ClientHealthController.Kill))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/ClientHealthController_Kill_Patch.cs:17` | `ClientHealthController_Kill_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/GetActionsClass_GetAvailableActions_Patch.cs:20` | `GetActionsClass_GetAvailableActions_Patch` | atributo | `[PatchPrefix]` | |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:69` | `OfflineRaidSettingsMenuPatch_Override` | `overloadCheckmark.GetComponent<UpdatableToggle>().Bind((value) => FikaBackendUtils.CustomRaidSettings.DisableOverload = value);` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:77` | `OfflineRaidSettingsMenuPatch_Override` | `legsStaminaCheckmark.GetComponent<UpdatableToggle>().Bind((value) => FikaBackendUtils.CustomRaidSettings.DisableLegStamina = value);` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:85` | `OfflineRaidSettingsMenuPatch_Override` | `armsStaminaCheckmark.GetComponent<UpdatableToggle>().Bind((value) => FikaBackendUtils.CustomRaidSettings.DisableArmStamina = value);` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:132` | `OfflineRaidSettingsMenuPatch_Override` | `____randomWeatherToggle.Bind(ToggleWeather);` | |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:13` | `Bleedout` | propriedade | `GameUI` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:14` | `Bleedout` | propriedade | `GiveUpKey` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:16` | `Bleedout` | campo | `_healthController` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:17` | `Bleedout` | campo | `_bleedoutTime` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:18` | `Bleedout` | campo | `_counter` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:19` | `Bleedout` | campo | `_shouldBleed` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:21` | `Bleedout` | campo | `_giveUpTimer` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:22` | `Bleedout` | campo | `_givingUp` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:23` | `Bleedout` | campo | `_giveUpText` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:25` | `Bleedout` | campo | `_giveUpTime` | private const | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:27` | `Bleedout` | método | `Init` | internal | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:41` | `Bleedout` | método | `OnPlayerDownedChange` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:49` | `Bleedout` | método | `OnPlayerDeath` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:64` | `Bleedout` | método | `OnDestroy` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:77` | `Bleedout` | método | `Update` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:104` | `Bleedout` | método | `AgonySFX` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:114` | `Bleedout` | método | `BleedOut` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:123` | `Bleedout` | método | `CheckForKeys` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:142` | `Bleedout` | método | `ShowRevive` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:151` | `Bleedout` | método | `HideRevive` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:157` | `Bleedout` | método | `ShowUI` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:168` | `Bleedout` | método | `HideUI` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:17` | `ReviveInteractable` | campo | `_playerLayer` | private static readonly | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:18` | `ReviveInteractable` | campo | `_ragdollLayer` | private static readonly | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:23` | `ReviveInteractable` | propriedade | `BeingRevived` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:25` | `ReviveInteractable` | propriedade | `ReviveTime` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:26` | `ReviveInteractable` | propriedade | `AllowLooting` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:28` | `ReviveInteractable` | campo | `_observedPlayer` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:29` | `ReviveInteractable` | campo | `_startReviveDelegate` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:30` | `ReviveInteractable` | campo | `_revivePlayerDelegate` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:31` | `ReviveInteractable` | campo | `_startSearchingDelegate` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:32` | `ReviveInteractable` | campo | `_finishLootingDelegate` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:33` | `ReviveInteractable` | campo | `_owner` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:34` | `ReviveInteractable` | campo | `_localPlayer` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:35` | `ReviveInteractable` | campo | `_ragdoll` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:37` | `ReviveInteractable` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:49` | `ReviveInteractable` | método | `OnDestroy` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:54` | `ReviveInteractable` | método | `Init` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:104` | `ReviveInteractable` | método | `AgonySFX` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:114` | `ReviveInteractable` | método | `RemoveRagdoll` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:150` | `ReviveInteractable` | método | `CheckCorpseIsStill` | private static | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:155` | `ReviveInteractable` | método | `GetActions` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:183` | `ReviveInteractable` | método | `StartSearching` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:189` | `ReviveInteractable` | método | `FinishLooting` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:200` | `ReviveInteractable` | método | `StartRevive` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:216` | `ReviveInteractable` | método | `RevivePlayer` | public | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:18` | `HandsControllerFactory` | campo | `Player` | public | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:19` | `HandsControllerFactory` | campo | `Item` | public | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:20` | `HandsControllerFactory` | campo | `KnifeComponent` | public | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:21` | `HandsControllerFactory` | campo | `MedsItem` | public | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:22` | `HandsControllerFactory` | campo | `FoodItem` | public | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:23` | `HandsControllerFactory` | campo | `BodyParts` | public | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:24` | `HandsControllerFactory` | campo | `Amount` | public | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:25` | `HandsControllerFactory` | campo | `AnimationVariant` | public | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:31` | `HandsControllerFactory` | método | `CreateObservedFirearmController` | public | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:46` | `HandsControllerFactory` | método | `CreateObservedGrenadeController` | public | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:61` | `HandsControllerFactory` | método | `CreateObservedQuickGrenadeController` | public | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:76` | `HandsControllerFactory` | método | `CreateObservedKnifeController` | public | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:91` | `HandsControllerFactory` | método | `CreateObservedMedsController` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:26` | `ClientPacketSender` | propriedade | `SendState` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:27` | `ClientPacketSender` | propriedade | `NetworkManager` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:29` | `ClientPacketSender` | campo | `_player` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:30` | `ClientPacketSender` | campo | `_animHash` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:51` | `ClientPacketSender` | campo | `_lastPingTime` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:52` | `ClientPacketSender` | campo | `_updateRate` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:53` | `ClientPacketSender` | campo | `_updateCount` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:54` | `ClientPacketSender` | campo | `_updatesPerTick` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:56` | `ClientPacketSender` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:70` | `ClientPacketSender` | método | `Init` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:80` | `ClientPacketSender` | método | `Update` | protected | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:95` | `ClientPacketSender` | método | `SendPlayerState` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:101` | `ClientPacketSender` | método | `LateUpdate` | protected | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:109` | `ClientPacketSender` | método | `SendPing` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:208` | `ClientPacketSender` | método | `DestroyThis` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/IPacketSender.cs:9` | `IPacketSender` | propriedade | `SendState` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/IPacketSender.cs:10` | `IPacketSender` | propriedade | `NetworkManager` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/IPacketSender.cs:12` | `IPacketSender` | método | `Init` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/IPacketSender.cs:13` | `IPacketSender` | método | `DestroyThis` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ObservedPacketSender.cs:10` | `ObservedPacketSender` | propriedade | `SendState` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ObservedPacketSender.cs:11` | `ObservedPacketSender` | propriedade | `NetworkManager` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ObservedPacketSender.cs:13` | `ObservedPacketSender` | método | `Awake` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ObservedPacketSender.cs:18` | `ObservedPacketSender` | método | `Init` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ObservedPacketSender.cs:23` | `ObservedPacketSender` | método | `DestroyThis` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:26` | `ServerPacketSender` | propriedade | `Enabled` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:27` | `ServerPacketSender` | propriedade | `SendState` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:28` | `ServerPacketSender` | propriedade | `NetworkManager` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:30` | `ServerPacketSender` | campo | `_player` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:31` | `ServerPacketSender` | campo | `_animHash` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:51` | `ServerPacketSender` | campo | `_lastPingTime` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:52` | `ServerPacketSender` | campo | `_updateRate` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:53` | `ServerPacketSender` | campo | `_updateCount` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:54` | `ServerPacketSender` | campo | `_updatesPerTick` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:56` | `ServerPacketSender` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:70` | `ServerPacketSender` | método | `Init` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:81` | `ServerPacketSender` | método | `SendPacket` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:91` | `ServerPacketSender` | método | `Update` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:106` | `ServerPacketSender` | método | `SendPlayerState` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:112` | `ServerPacketSender` | método | `LateUpdate` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:120` | `ServerPacketSender` | método | `SendPing` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:216` | `ServerPacketSender` | método | `DestroyThis` | public | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/FikaPlayer_OnItemAddedOrRemoved_Transpiler.cs:16` | `FikaPlayer_OnItemAddedOrRemoved_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/FikaPlayer_OnItemAddedOrRemoved_Transpiler.cs:23` | `FikaPlayer_OnItemAddedOrRemoved_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_CheckArmorHitByDirection_Transpiler.cs:15` | `Player_CheckArmorHitByDirection_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_CheckArmorHitByDirection_Transpiler.cs:22` | `Player_CheckArmorHitByDirection_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_IsShotDeflectedByHeavyArmor_Transpiler.cs:15` | `Player_IsShotDeflectedByHeavyArmor_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_IsShotDeflectedByHeavyArmor_Transpiler.cs:22` | `Player_IsShotDeflectedByHeavyArmor_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_ProceedDamageThroughArmor_Patch.cs:16` | `Player_ProceedDamageThroughArmor_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_ProceedDamageThroughArmor_Patch.cs:23` | `Player_ProceedDamageThroughArmor_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_RecalculateEquipmentParams_Transpiler.cs:16` | `Player_RecalculateEquipmentParams_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_RecalculateEquipmentParams_Transpiler.cs:23` | `Player_RecalculateEquipmentParams_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_TryGetArmorResistData_Transpiler.cs:15` | `Player_TryGetArmorResistData_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_TryGetArmorResistData_Transpiler.cs:22` | `Player_TryGetArmorResistData_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_method_95_Transpiler.cs:15` | `Player_method_95_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_method_95_Transpiler.cs:22` | `Player_method_95_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Bugfixes/PartyInfoPanel_method_3_Patch.cs:15` | `PartyInfoPanel_method_3_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Bugfixes/PartyInfoPanel_method_3_Patch.cs:21` | `PartyInfoPanel_method_3_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_PreviousRotation_Transpiler.cs:14` | `MovementContext_PreviousRotation_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_PreviousRotation_Transpiler.cs:22` | `MovementContext_PreviousRotation_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_RestorePreviousYaw_Transpiler.cs:14` | `MovementContext_RestorePreviousYaw_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_RestorePreviousYaw_Transpiler.cs:21` | `MovementContext_RestorePreviousYaw_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_Rotation_Transpiler.cs:14` | `MovementContext_Rotation_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_Rotation_Transpiler.cs:22` | `MovementContext_Rotation_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_11_Transpiler.cs:14` | `MovementContext_method_11_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_11_Transpiler.cs:21` | `MovementContext_method_11_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_9_Transpiler.cs:14` | `MovementContext_method_9_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_9_Transpiler.cs:21` | `MovementContext_method_9_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Muzzle/MuzzleManager_Play_Patch.cs:14` | `MuzzleManager_Play_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Muzzle/MuzzleManager_Play_Patch.cs:21` | `MuzzleManager_Play_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:14` | `GetProfileAtEndOfRaidPatch_Override` | propriedade | `ProfileDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:16` | `GetProfileAtEndOfRaidPatch_Override` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:22` | `GetProfileAtEndOfRaidPatch_Override` | método | `PatchPrefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:33` | `FixSavageInventoryScreenPatch_Override` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:39` | `FixSavageInventoryScreenPatch_Override` | método | `PatchPrefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:14` | `OfflineRaidSettingsMenuPatch_Override` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:20` | `OfflineRaidSettingsMenuPatch_Override` | campo | `_instance` | private static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:21` | `OfflineRaidSettingsMenuPatch_Override` | campo | `_weatherCanvasGroups` | private static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:24` | `OfflineRaidSettingsMenuPatch_Override` | método | `PatchPostfix` | private static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:147` | `OfflineRaidSettingsMenuPatch_Override` | método | `ToggleWeather` | private static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch.cs:10` | `PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch.cs:17` | `PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/ScavProfileLoad_Override.cs:9` | `ScavProfileLoad_Override` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/ScavProfileLoad_Override.cs:15` | `ScavProfileLoad_Override` | método | `PatchPrefix` | private static | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/BodyPartCollider_SetUpPlayer_Patch.cs:13` | `BodyPartCollider_SetUpPlayer_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/BodyPartCollider_SetUpPlayer_Patch.cs:19` | `BodyPartCollider_SetUpPlayer_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_HasMarkOfUnknown_Patch.cs:10` | `Player_HasMarkOfUnknown_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_HasMarkOfUnknown_Patch.cs:16` | `Player_HasMarkOfUnknown_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_Hide_Patch.cs:9` | `Player_Hide_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_Hide_Patch.cs:16` | `Player_Hide_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_ManageAggressor_Patch.cs:15` | `Player_ManageAggressor_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_ManageAggressor_Patch.cs:22` | `Player_ManageAggressor_Patch` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_OnDead_Patch.cs:15` | `Player_OnDead_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_OnDead_Patch.cs:22` | `Player_OnDead_Patch` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SetDogtagInfo_Patch.cs:15` | `Player_SetDogtagInfo_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SetDogtagInfo_Patch.cs:21` | `Player_SetDogtagInfo_Patch` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SpawnInHands_Patch.cs:17` | `Player_SpawnInHands_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SpawnInHands_Patch.cs:23` | `Player_SpawnInHands_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/ClientHealthController_Kill_Patch.cs:11` | `ClientHealthController_Kill_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/ClientHealthController_Kill_Patch.cs:18` | `ClientHealthController_Kill_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/GetActionsClass_GetAvailableActions_Patch.cs:12` | `GetActionsClass_GetAvailableActions_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/GetActionsClass_GetAvailableActions_Patch.cs:21` | `GetActionsClass_GetAvailableActions_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:52` | `FikaPlayer` | campo | `PacketSender` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:53` | `FikaPlayer` | campo | `ObservedOverlap` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:54` | `FikaPlayer` | campo | `CorpseSyncPacket` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:55` | `FikaPlayer` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:56` | `FikaPlayer` | campo | `IsObservedAI` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:57` | `FikaPlayer` | campo | `OperationCallbacks` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:58` | `FikaPlayer` | campo | `Snapshotter` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:59` | `FikaPlayer` | campo | `CommonPacket` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:60` | `FikaPlayer` | propriedade | `LeftStanceDisabled` | public virtual | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:61` | `FikaPlayer` | propriedade | `TalkDateTime` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:114` | `FikaPlayer` | campo | `_lastWeaponId` | protected | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:115` | `FikaPlayer` | campo | `_armorUnsubcribes` | protected | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:117` | `FikaPlayer` | propriedade | `LatestDamageInfo` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:119` | `FikaPlayer` | campo | `_hasSkilledScav` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:120` | `FikaPlayer` | campo | `_shouldSendSideEffect` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:121` | `FikaPlayer` | campo | `_voipHandler` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:122` | `FikaPlayer` | campo | `_voipController` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:123` | `FikaPlayer` | campo | `_bleedout` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:125` | `FikaPlayer` | campo | `_currentState` | protected | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:126` | `FikaPlayer` | campo | `_sign` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:127` | `FikaPlayer` | campo | `_turnSoundTimer` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:129` | `FikaPlayer` | campo | `OperationStationaryCallbackId` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:130` | `FikaPlayer` | campo | `_proceedCallbackId` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:131` | `FikaPlayer` | campo | `_proceedCallbacks` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:132` | `FikaPlayer` | campo | `_baseInventoryController` | protected | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:134` | `FikaPlayer` | campo | `_getCurrentSet` | private static | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:135` | `FikaPlayer` | campo | `_getLastStepTime` | private static | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:136` | `FikaPlayer` | campo | `_setLastStepTime` | private static | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:137` | `FikaPlayer` | campo | `_setPlayedAtLeastOneStep` | private static | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:138` | `FikaPlayer` | campo | `_getPlayedAtLeastOneStep` | private static | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:139` | `FikaPlayer` | campo | `_getSprintSurfaceCheck` | private static | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:140` | `FikaPlayer` | campo | `_getRunSurfaceCheck` | private static | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:141` | `FikaPlayer` | campo | `_getSpecificStepAudioController` | private static | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:147` | `FikaPlayer` | propriedade | `OnPlayerSpawned` | public static | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:151` | `FikaPlayer` | propriedade | `OnPlayerDestroyed` | public static | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:155` | `FikaPlayer` | propriedade | `OnPlayerDeath` | public static | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:159` | `FikaPlayer` | propriedade | `OnPlayerDownedChanged` | public static | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:161` | `FikaPlayer` | método | `Create` | public static async | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:274` | `FikaPlayer` | método | `GetNextAvailableId` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:283` | `FikaPlayer` | método | `CreateProceedCallback` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:294` | `FikaPlayer` | método | `HandleCallbackResponse` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:324` | `FikaPlayer` | método | `AssignGetCurrentSet` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:341` | `FikaPlayer` | método | `InitAudioController` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:347` | `FikaPlayer` | método | `SetupFikaAudio` | protected | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:366` | `FikaPlayer` | método | `MovementContext_OnStateChanged` | protected | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:435` | `FikaPlayer` | método | `ManualUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:460` | `FikaPlayer` | método | `TickSprintState` | protected | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:506` | `FikaPlayer` | método | `TickRunState` | protected | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:537` | `FikaPlayer` | método | `TickIdleState` | protected | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:559` | `FikaPlayer` | método | `SubscribeToArmorChangeEvent` | protected | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:575` | `FikaPlayer` | método | `RecalculateEquippedArmorComponents` | protected | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:582` | `FikaPlayer` | método | `AbuseNotification` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:590` | `FikaPlayer` | método | `UnlockAchievement` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:595` | `FikaPlayer` | método | `ToggleDowned` | public virtual | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:685` | `FikaPlayer` | método | `ToggleRevive` | public virtual | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:706` | `FikaPlayer` | método | `InitVoip` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:725` | `FikaPlayer` | método | `CreateNestedSource` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:731` | `FikaPlayer` | método | `CreatePhysical` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:736` | `FikaPlayer` | método | `CreateMovementContext` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:749` | `FikaPlayer` | método | `OnSkillLevelChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:754` | `FikaPlayer` | método | `SendVoiceMuffledState` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:760` | `FikaPlayer` | método | `OnWeaponMastered` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:767` | `FikaPlayer` | método | `ApplyDamageInfo` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:784` | `FikaPlayer` | método | `ApplyShot` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:803` | `FikaPlayer` | método | `SimulatedApplyShot` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:835` | `FikaPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:851` | `FikaPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:870` | `FikaPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:889` | `FikaPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:928` | `FikaPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:947` | `FikaPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:966` | `FikaPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:985` | `FikaPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1004` | `FikaPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1023` | `FikaPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1047` | `FikaPlayer` | método | `DropCurrentController` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1055` | `FikaPlayer` | método | `OnBeenKilledByAggressor` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1079` | `FikaPlayer` | método | `MouseLook` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1084` | `FikaPlayer` | método | `FindWeapon` | protected | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1116` | `FikaPlayer` | método | `FindKillerWeapon` | protected | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1141` | `FikaPlayer` | método | `HandleTeammateKill` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1195` | `FikaPlayer` | método | `HandleSharedExperience` | protected | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1224` | `FikaPlayer` | método | `ShowStringNotification` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1234` | `FikaPlayer` | método | `SetInventoryOpened` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1249` | `FikaPlayer` | método | `SendHeadlightsPacket` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1261` | `FikaPlayer` | método | `SendWeaponLightPacket` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1284` | `FikaPlayer` | método | `OnPhraseTold` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1296` | `FikaPlayer` | método | `CreateCorpse` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1313` | `FikaPlayer` | método | `OperateStationaryWeapon` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1334` | `FikaPlayer` | método | `CheckIfStationarySucceeded` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1350` | `FikaPlayer` | método | `vmethod_0` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1361` | `FikaPlayer` | método | `vmethod_1` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1374` | `FikaPlayer` | método | `vmethod_6` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1380` | `FikaPlayer` | método | `OnAnimatedInteraction` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1390` | `FikaPlayer` | método | `HealthControllerUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1395` | `FikaPlayer` | método | `UpdateTriggerColliderSearcher` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1400` | `FikaPlayer` | método | `OnMounting` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1426` | `FikaPlayer` | método | `vmethod_3` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1449` | `FikaPlayer` | método | `vmethod_4` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1473` | `FikaPlayer` | método | `vmethod_5` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1492` | `FikaPlayer` | método | `ApplyCorpseImpulse` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1497` | `FikaPlayer` | método | `SetupCorpseSyncPacket` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1559` | `FikaPlayer` | método | `OnDead` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1586` | `FikaPlayer` | método | `OnDestroy` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1597` | `FikaPlayer` | método | `GenerateDogtagDetails` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1649` | `FikaPlayer` | método | `LocalPlayerDied` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1660` | `FikaPlayer` | método | `TryInteractionCallback` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1670` | `FikaPlayer` | método | `vmethod_2` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1687` | `FikaPlayer` | método | `SetupMainPlayer` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1693` | `FikaPlayer` | método | `HandleHeadLightsPacket` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1715` | `FikaPlayer` | método | `HandleInventoryOpenedPacket` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1720` | `FikaPlayer` | método | `HandleDropPacket` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1726` | `FikaPlayer` | método | `HandleUsableItemPacket` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1747` | `FikaPlayer` | método | `ObservedStationaryInteract` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1770` | `FikaPlayer` | método | `DoObservedVault` | public virtual | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1775` | `FikaPlayer` | método | `PauseAllEffectsOnPlayer` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1780` | `FikaPlayer` | método | `UnpauseAllEffectsOnPlayer` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1785` | `FikaPlayer` | método | `HandleCallbackFromServer` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1802` | `FikaPlayer` | método | `ApplyExplosionDamageToArmor` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1828` | `FikaPlayer` | método | `OnArmorPointsChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1838` | `FikaPlayer` | método | `HandleDamagePacket` | public virtual | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1898` | `FikaPlayer` | método | `OnSideEffectApplied` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1915` | `FikaPlayer` | método | `HandleArmorDamagePacket` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1945` | `FikaPlayer` | método | `SetShotStatus` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1967` | `FikaPlayer` | método | `UpdateTick` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1973` | `FikaPlayer` | método | `CheckAndResetControllers` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:1982` | `FikaPlayer` | método | `Dispose` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2015` | `FikaPlayer` | método | `OnGameSessionEnd` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2024` | `FikaPlayer` | método | `OnVaulting` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2033` | `FikaPlayer` | método | `ReceiveTraderServicesData` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2065` | `FikaPlayer` | método | `FindQuestItem` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2084` | `KeyHandler` | campo | `UnlockResult` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2085` | `KeyHandler` | campo | `_player` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2087` | `KeyHandler` | método | `HandleKeyEvent` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2095` | `LootableContainerInteractionHandler` | campo | `_player` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2096` | `LootableContainerInteractionHandler` | campo | `Container` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2098` | `LootableContainerInteractionHandler` | método | `Handle` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2115` | `EmptyHandsControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2116` | `EmptyHandsControllerHandler` | campo | `_scheduled` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2117` | `EmptyHandsControllerHandler` | campo | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2118` | `EmptyHandsControllerHandler` | campo | `ConfirmCallback` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2120` | `EmptyHandsControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2125` | `EmptyHandsControllerHandler` | método | `HandleCallbackResponse` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2134` | `EmptyHandsControllerHandler` | método | `SendCallbackRequest` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2147` | `EmptyHandsControllerHandler` | método | `SendPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2154` | `EmptyHandsControllerHandler` | método | `HandleResult` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2165` | `FirearmControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2166` | `FirearmControllerHandler` | campo | `Weapon` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2167` | `FirearmControllerHandler` | campo | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2168` | `FirearmControllerHandler` | campo | `ConfirmCallback` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2170` | `FirearmControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2175` | `FirearmControllerHandler` | método | `HandleCallbackResponse` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2184` | `FirearmControllerHandler` | método | `SendCallbackRequest` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2198` | `FirearmControllerHandler` | método | `SendPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2206` | `FirearmControllerHandler` | método | `HandleResult` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2217` | `UsableItemControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2218` | `UsableItemControllerHandler` | campo | `_item` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2219` | `UsableItemControllerHandler` | campo | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2220` | `UsableItemControllerHandler` | campo | `ConfirmCallback` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2222` | `UsableItemControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2227` | `UsableItemControllerHandler` | método | `HandleCallbackResponse` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2236` | `UsableItemControllerHandler` | método | `SendCallbackRequest` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2250` | `UsableItemControllerHandler` | método | `SendPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2257` | `UsableItemControllerHandler` | método | `HandleResult` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2268` | `PortableRangeFinderControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2269` | `PortableRangeFinderControllerHandler` | campo | `_item` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2270` | `PortableRangeFinderControllerHandler` | campo | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2271` | `PortableRangeFinderControllerHandler` | campo | `ConfirmCallback` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2273` | `PortableRangeFinderControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2278` | `PortableRangeFinderControllerHandler` | método | `HandleCallbackResponse` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2287` | `PortableRangeFinderControllerHandler` | método | `SendCallbackRequest` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2301` | `PortableRangeFinderControllerHandler` | método | `SendPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2308` | `PortableRangeFinderControllerHandler` | método | `HandleResult` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2319` | `QuickUseItemControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2320` | `QuickUseItemControllerHandler` | campo | `_item` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2321` | `QuickUseItemControllerHandler` | campo | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2322` | `QuickUseItemControllerHandler` | campo | `ConfirmCallback` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2324` | `QuickUseItemControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2329` | `QuickUseItemControllerHandler` | método | `HandleCallbackResponse` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2338` | `QuickUseItemControllerHandler` | método | `SendCallbackRequest` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2352` | `QuickUseItemControllerHandler` | método | `SendPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2359` | `QuickUseItemControllerHandler` | método | `HandleResult` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2370` | `MedsControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2371` | `MedsControllerHandler` | campo | `_meds` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2372` | `MedsControllerHandler` | campo | `_bodyParts` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2373` | `MedsControllerHandler` | campo | `_animationVariant` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2374` | `MedsControllerHandler` | campo | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2375` | `MedsControllerHandler` | campo | `ConfirmCallback` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2377` | `MedsControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2382` | `MedsControllerHandler` | método | `HandleCallbackResponse` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2391` | `MedsControllerHandler` | método | `SendCallbackRequest` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2405` | `MedsControllerHandler` | método | `SendPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2413` | `MedsControllerHandler` | método | `HandleResult` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2424` | `FoodControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2425` | `FoodControllerHandler` | campo | `_foodDrink` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2426` | `FoodControllerHandler` | campo | `_amount` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2427` | `FoodControllerHandler` | campo | `_bodyParts` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2428` | `FoodControllerHandler` | campo | `_animationVariant` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2429` | `FoodControllerHandler` | campo | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2430` | `FoodControllerHandler` | campo | `ConfirmCallback` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2432` | `FoodControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2437` | `FoodControllerHandler` | método | `HandleCallbackResponse` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2446` | `FoodControllerHandler` | método | `SendCallbackRequest` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2460` | `FoodControllerHandler` | método | `SendPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2468` | `FoodControllerHandler` | método | `HandleResult` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2479` | `KnifeControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2480` | `KnifeControllerHandler` | campo | `Knife` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2481` | `KnifeControllerHandler` | campo | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2482` | `KnifeControllerHandler` | campo | `ConfirmCallback` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2484` | `KnifeControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2489` | `KnifeControllerHandler` | método | `HandleCallbackResponse` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2498` | `KnifeControllerHandler` | método | `SendCallbackRequest` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2512` | `KnifeControllerHandler` | método | `SendPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2519` | `KnifeControllerHandler` | método | `HandleResult` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2530` | `QuickKnifeControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2531` | `QuickKnifeControllerHandler` | campo | `Knife` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2532` | `QuickKnifeControllerHandler` | campo | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2533` | `QuickKnifeControllerHandler` | campo | `ConfirmCallback` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2535` | `QuickKnifeControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2540` | `QuickKnifeControllerHandler` | método | `HandleCallbackResponse` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2549` | `QuickKnifeControllerHandler` | método | `SendCallbackRequest` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2563` | `QuickKnifeControllerHandler` | método | `SendPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2570` | `QuickKnifeControllerHandler` | método | `HandleResult` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2581` | `GrenadeControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2582` | `GrenadeControllerHandler` | campo | `_throwWeap` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2583` | `GrenadeControllerHandler` | campo | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2584` | `GrenadeControllerHandler` | campo | `ConfirmCallback` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2586` | `GrenadeControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2591` | `GrenadeControllerHandler` | método | `HandleCallbackResponse` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2600` | `GrenadeControllerHandler` | método | `SendCallbackRequest` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2614` | `GrenadeControllerHandler` | método | `SendPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2621` | `GrenadeControllerHandler` | método | `HandleResult` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2632` | `QuickGrenadeControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2633` | `QuickGrenadeControllerHandler` | campo | `_throwWeap` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2634` | `QuickGrenadeControllerHandler` | campo | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2635` | `QuickGrenadeControllerHandler` | campo | `ConfirmCallback` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2637` | `QuickGrenadeControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2642` | `QuickGrenadeControllerHandler` | método | `HandleCallbackResponse` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2651` | `QuickGrenadeControllerHandler` | método | `SendCallbackRequest` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2665` | `QuickGrenadeControllerHandler` | método | `SendPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2672` | `QuickGrenadeControllerHandler` | método | `HandleResult` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2683` | `ProceedCallbackHandler` | campo | `_confirmAction` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2685` | `ProceedCallbackHandler` | método | `Handle` | public | |
