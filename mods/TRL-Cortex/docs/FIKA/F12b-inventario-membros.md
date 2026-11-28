# Inventário — FIKA F12b

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **29** · Linhas: **4212**
- Tipos: **60**
- Ocorrências de patch (atributos + alvos): **38**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs` | 584 | FikaCommands | | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaPing.cs` | 20 | FikaPing | | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs` | 289 | PingFactory, EPingType, AbstractPing, InteractablePing, PlayerPing, LootContainerPing, DoorPing, PointPing, DeadBodyPing, LootItemPing | | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.PlayerList.cs` | 98 | FreeCamera | | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs` | 818 | FreeCamera, ECameraState | | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs` | 629 | FreeCameraController | | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/DeathFade_Patch.cs` | 25 | DeathFade_Patch | | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs` | 66 | FadeBlackScreen_Patch, StartBlackScreenShow_Patch, SetBlackImageAlpha_Patch | | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayEndGameSound_Patch.cs` | 27 | PlayEndGameSound_Patch | | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayUISound_Patch.cs` | 30 | PlayUISound_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/OpticRetrice_UpdateTransform_Patch.cs` | 19 | OpticRetrice_UpdateTransform_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/PlayerCameraController_LateUpdate_Transpiler.cs` | 30 | PlayerCameraController_LateUpdate_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch.cs` | 22 | WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_method_12_Patch.cs` | 29 | WeaponManagerClass_method_12_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/GClass1615_method_0_Patch.cs` | 26 | GClass1640_method_0_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/LabsKeycardDebugPatch.cs` | 27 | LabsKeycardDebugPatch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/TestHalloweenPatch.cs` | 40 | TestHalloweenPatch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs` | 49 | TasksExtensions_HandleFinishedTask_Patches, TasksExtensions_HandleFinishedTask_Patch1, TasksExtensions_HandleFinishedTask_Patch2 | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Testing/TestPatchRundans.cs` | 37 | TestPatchRundans | | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/BasicMicrophoneCapture_UpdateSubscribers_Transpiler.cs` | 32 | BasicMicrophoneCapture_UpdateSubscribers_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/DissonanceComms_Start_Patch.cs` | 23 | DissonanceComms_Start_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/Player_IDissonancePlayerType_Patch.cs` | 23 | Player_IDissonancePlayerType_Patch | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/CommandPacket.cs` | 68 | CommandPacket, ECommandType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/SpawnItemPacket.cs` | 21 | SpawnItemPacket | | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaCommsNetwork.cs` | 111 | FikaCommsNetwork | | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPClient.cs` | 49 | FikaVOIPClient | | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs` | 858 | FikaVOIPController, VOIPState, AbstractOffState, AbstractOffState2, OffState, ReadyState, TalkingState, LimitedState, BlockedState, MicrophoneFailState, BannedState, LimitChecker, TimeState, Struct510 | | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs` | 67 | FikaVOIPPeer, IPeer, LocalPeer, RemotePeer | | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPServer.cs` | 95 | FikaVOIPServer | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:19` | class | `FikaCommands` | public |  | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaPing.cs:7` | class | `FikaPing` | internal | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:16` | class | `PingFactory` | public static |  | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:18` | enum | `EPingType` | public | byte | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:90` | class | `AbstractPing` | public abstract | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:226` | class | `InteractablePing` | public | AbstractPing | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:235` | class | `PlayerPing` | public | AbstractPing | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:244` | class | `LootContainerPing` | public | AbstractPing | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:253` | class | `DoorPing` | public | AbstractPing | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:262` | class | `PointPing` | public | AbstractPing | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:271` | class | `DeadBodyPing` | public | AbstractPing | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:281` | class | `LootItemPing` | public | AbstractPing | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.PlayerList.cs:7` | class | `FreeCamera` | public partial |  | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:21` | class | `FreeCamera` | public partial | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:813` | enum | `ECameraState` | private |  | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:24` | class | `FreeCameraController` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/DeathFade_Patch.cs:6` | class | `DeathFade_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:10` | class | `FadeBlackScreen_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:26` | class | `StartBlackScreenShow_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:47` | class | `SetBlackImageAlpha_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayEndGameSound_Patch.cs:8` | class | `PlayEndGameSound_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayUISound_Patch.cs:8` | class | `PlayUISound_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/OpticRetrice_UpdateTransform_Patch.cs:7` | class | `OpticRetrice_UpdateTransform_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/PlayerCameraController_LateUpdate_Transpiler.cs:13` | class | `PlayerCameraController_LateUpdate_Transpiler` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch.cs:6` | class | `WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_method_12_Patch.cs:7` | class | `WeaponManagerClass_method_12_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/GClass1615_method_0_Patch.cs:10` | class | `GClass1640_method_0_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/LabsKeycardDebugPatch.cs:13` | class | `LabsKeycardDebugPatch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/TestHalloweenPatch.cs:9` | class | `TestHalloweenPatch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:8` | class | `TasksExtensions_HandleFinishedTask_Patches` | public static |  | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:11` | class | `TasksExtensions_HandleFinishedTask_Patch1` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:31` | class | `TasksExtensions_HandleFinishedTask_Patch2` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Testing/TestPatchRundans.cs:10` | class | `TestPatchRundans` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/BasicMicrophoneCapture_UpdateSubscribers_Transpiler.cs:13` | class | `BasicMicrophoneCapture_UpdateSubscribers_Transpiler` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/DissonanceComms_Start_Patch.cs:8` | class | `DissonanceComms_Start_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/Player_IDissonancePlayerType_Patch.cs:9` | class | `Player_IDissonancePlayerType_Patch` |  | ModulePatch | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/CommandPacket.cs:3` | class | `CommandPacket` | public sealed | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/CommandPacket.cs:61` | enum | `ECommandType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/SpawnItemPacket.cs:5` | struct | `SpawnItemPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaCommsNetwork.cs:12` | class | `FikaCommsNetwork` | public | BaseCommsNetwork<FikaVOIPServer, FikaVOIPClient, FikaVOIPPeer, Unit, Unit> | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPClient.cs:7` | class | `FikaVOIPClient` | public | BaseClient<FikaVOIPServer, FikaVOIPClient, FikaVOIPPeer>(network) | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:12` | class | `FikaVOIPController` |  | IPlayerVoipController, IDisposable | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:136` | class | `VOIPState` | public abstract |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:196` | class | `AbstractOffState` | public abstract | VOIPState | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:205` | class | `AbstractOffState2` | public abstract | AbstractOffState | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:226` | class | `OffState` | public | VOIPState | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:261` | class | `ReadyState` | public | AbstractOffState | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:304` | class | `TalkingState` | public | VOIPState | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:364` | class | `LimitedState` | public | AbstractOffState2 | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:381` | class | `BlockedState` | public | AbstractOffState2 | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:398` | class | `MicrophoneFailState` | public | AbstractOffState2 | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:427` | class | `BannedState` | public | AbstractOffState2 | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:653` | class | `LimitChecker` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:734` | struct | `TimeState` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:749` | struct | `Struct510` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:6` | struct | `FikaVOIPPeer` | public readonly | IEquatable<FikaVOIPPeer> | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:41` | interface | `IPeer` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:47` | class | `LocalPeer` | public | IPeer | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:57` | struct | `RemotePeer` | public | IPeer | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPServer.cs:9` | class | `FikaVOIPServer` | public | BaseServer<FikaVOIPServer, FikaVOIPClient, FikaVOIPPeer> | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/DeathFade_Patch.cs:11` | `DeathFade_Patch` | alvo | `.GetMethod(nameof(DeathFade.DisableEffect))` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/DeathFade_Patch.cs:14` | `DeathFade_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:15` | `FadeBlackScreen_Patch` | alvo | `.GetMethod(nameof(PreloaderUI.FadeBlackScreen))` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:18` | `FadeBlackScreen_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:30` | `StartBlackScreenShow_Patch` | alvo | `typeof(PreloaderUI).GetMethod(nameof(PreloaderUI.StartBlackScreenShow))` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:33` | `StartBlackScreenShow_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:39` | `StartBlackScreenShow_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:51` | `SetBlackImageAlpha_Patch` | alvo | `typeof(PreloaderUI).GetMethod(nameof(PreloaderUI.SetBlackImageAlpha))` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:54` | `SetBlackImageAlpha_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:60` | `SetBlackImageAlpha_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayEndGameSound_Patch.cs:13` | `PlayEndGameSound_Patch` | alvo | `.GetMethod(nameof(GUISounds.PlayEndGameSound), [typeof(EEndGameSoundType)])` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayEndGameSound_Patch.cs:16` | `PlayEndGameSound_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayUISound_Patch.cs:13` | `PlayUISound_Patch` | alvo | `.GetMethod(nameof(GUISounds.PlayUISound), [typeof(EUISoundType)])` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayUISound_Patch.cs:16` | `PlayUISound_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/OpticRetrice_UpdateTransform_Patch.cs:11` | `OpticRetrice_UpdateTransform_Patch` | alvo | `typeof(OpticRetrice).GetMethod(nameof(OpticRetrice.UpdateTransform))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/OpticRetrice_UpdateTransform_Patch.cs:14` | `OpticRetrice_UpdateTransform_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/PlayerCameraController_LateUpdate_Transpiler.cs:17` | `PlayerCameraController_LateUpdate_Transpiler` | alvo | `typeof(PlayerCameraController).GetMethod(nameof(PlayerCameraController.LateUpdate))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/PlayerCameraController_LateUpdate_Transpiler.cs:20` | `PlayerCameraController_LateUpdate_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch.cs:10` | `WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch` | alvo | `typeof(WeaponManagerClass).GetMethod(nameof(WeaponManagerClass.ValidateScopeSmoothZoomUpdate))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch.cs:13` | `WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_method_12_Patch.cs:11` | `WeaponManagerClass_method_12_Patch` | alvo | `typeof(WeaponManagerClass).GetMethod(nameof(WeaponManagerClass.method_12))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_method_12_Patch.cs:14` | `WeaponManagerClass_method_12_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/GClass1615_method_0_Patch.cs:15` | `GClass1640_method_0_Patch` | alvo | `.GetMethod(nameof(TransitControllerAbstractClass.method_0))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/GClass1615_method_0_Patch.cs:18` | `GClass1640_method_0_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/LabsKeycardDebugPatch.cs:18` | `LabsKeycardDebugPatch` | alvo | `.GetMethod(nameof(MainMenuControllerClass.method_53))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/LabsKeycardDebugPatch.cs:21` | `LabsKeycardDebugPatch` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/TestHalloweenPatch.cs:14` | `TestHalloweenPatch` | alvo | `.GetMethod(nameof(HalloweenEventVisual.Initialize))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/TestHalloweenPatch.cs:17` | `TestHalloweenPatch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:15` | `TasksExtensions_HandleFinishedTask_Patch1` | alvo | `AccessTools.Method(typeof(TasksExtensions), nameof(TasksExtensions.HandleFinishedTask), [typeof(Task)])` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:18` | `TasksExtensions_HandleFinishedTask_Patch1` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:35` | `TasksExtensions_HandleFinishedTask_Patch2` | alvo | `AccessTools.Method(typeof(TasksExtensions), nameof(TasksExtensions.HandleFinishedTask), [typeof(Task), typeof(object)])` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:38` | `TasksExtensions_HandleFinishedTask_Patch2` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Testing/TestPatchRundans.cs:14` | `TestPatchRundans` | alvo | `AccessTools.Method(typeof(RunddansControllerClass),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Testing/TestPatchRundans.cs:18` | `TestPatchRundans` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/BasicMicrophoneCapture_UpdateSubscribers_Transpiler.cs:18` | `BasicMicrophoneCapture_UpdateSubscribers_Transpiler` | alvo | `.GetMethod(nameof(BasicMicrophoneCapture.UpdateSubscribers))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/BasicMicrophoneCapture_UpdateSubscribers_Transpiler.cs:21` | `BasicMicrophoneCapture_UpdateSubscribers_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/DissonanceComms_Start_Patch.cs:18` | `DissonanceComms_Start_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/Player_IDissonancePlayerType_Patch.cs:17` | `Player_IDissonancePlayerType_Patch` | atributo | `[PatchPrefix]` | |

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
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:24` | `FikaCommands` | método | `Bring` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:69` | `FikaCommands` | método | `BringReplicated` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:111` | `FikaCommands` | método | `SimulateLag` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:138` | `FikaCommands` | método | `SetDowned` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:150` | `FikaCommands` | método | `Heal` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:162` | `FikaCommands` | método | `KillMe` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:174` | `FikaCommands` | método | `DestroyLimb` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:190` | `FikaCommands` | método | `God` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:217` | `FikaCommands` | método | `Extract` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:244` | `FikaCommands` | método | `DespawnAllAI` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:278` | `FikaCommands` | método | `StopTimer` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:303` | `FikaCommands` | método | `GoToBTR` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:338` | `FikaCommands` | método | `SpawnItem` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:387` | `FikaCommands` | método | `SpawnNPC` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:453` | `FikaCommands` | método | `SpawnAirdrop` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:507` | `FikaCommands` | método | `Debug` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:526` | `FikaCommands` | método | `OpenAdminUI` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:544` | `FikaCommands` | método | `Clear` | public static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:549` | `FikaCommands` | método | `CheckForGame` | private static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:567` | `FikaCommands` | método | `LogInfo` | private static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:573` | `FikaCommands` | método | `LogWarning` | private static | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:579` | `FikaCommands` | método | `LogError` | private static | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaPing.cs:11` | `FikaPing` | método | `Awake` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaPing.cs:16` | `FikaPing` | método | `Update` | private | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:29` | `PingFactory` | método | `ReceivePing` | public static | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:57` | `PingFactory` | método | `GetPingSound` | public static | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:75` | `PingFactory` | método | `FromPingType` | public static | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:93` | `AbstractPing` | campo | `sprites` | internal static readonly | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:95` | `AbstractPing` | campo | `_image` | protected | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:96` | `AbstractPing` | campo | `_hitPoint` | protected | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:97` | `AbstractPing` | campo | `_canvasRect` | private | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:98` | `AbstractPing` | campo | `_rangeText` | private | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:99` | `AbstractPing` | campo | `_displayRange` | private | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:100` | `AbstractPing` | campo | `_pingColor` | private | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:101` | `AbstractPing` | campo | `_mainPlayer` | private | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:103` | `AbstractPing` | construtor | `AbstractPing` |  | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:108` | `AbstractPing` | método | `Awake` | protected | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:126` | `AbstractPing` | método | `Update` | protected | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:140` | `AbstractPing` | campo | `edgePadding` | const | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:205` | `AbstractPing` | método | `Initialize` | public virtual | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:228` | `InteractablePing` | método | `Initialize` | public override | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:237` | `PlayerPing` | método | `Initialize` | public override | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:246` | `LootContainerPing` | método | `Initialize` | public override | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:255` | `DoorPing` | método | `Initialize` | public override | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:264` | `PointPing` | método | `Initialize` | public override | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:273` | `DeadBodyPing` | método | `Initialize` | public override | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:283` | `LootItemPing` | método | `Initialize` | public override | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.PlayerList.cs:9` | `FreeCamera` | campo | `_hidePlayerList` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.PlayerList.cs:10` | `FreeCamera` | campo | `_lastSpectatingPlayer` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.PlayerList.cs:11` | `FreeCamera` | campo | `_playersTracker` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.PlayerList.cs:15` | `FreeCamera` | método | `OnPlayerSpawned` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.PlayerList.cs:46` | `FreeCamera` | método | `IsPlayerHuman` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.PlayerList.cs:51` | `FreeCamera` | método | `OnPlayerDestroyed` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.PlayerList.cs:71` | `FreeCamera` | método | `OnPlayerDeath` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.PlayerList.cs:91` | `FreeCamera` | método | `UpdatePlayerList` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:23` | `FreeCamera` | propriedade | `IsActive` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:24` | `FreeCamera` | propriedade | `Extracted` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:26` | `FreeCamera` | campo | `_lookSensitivity` | private const | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:27` | `FreeCamera` | campo | `_minFov` | private const | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:29` | `FreeCamera` | campo | `_isSpectator` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:30` | `FreeCamera` | campo | `_allowSpectateBots` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:32` | `FreeCamera` | campo | `_currentPlayer` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:33` | `FreeCamera` | campo | `_lastKnownPlayerPosition` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:34` | `FreeCamera` | campo | `_isFollowing` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:35` | `FreeCamera` | campo | `_leftMode` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:36` | `FreeCamera` | campo | `_disableInput` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:37` | `FreeCamera` | campo | `_showOverlay` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:38` | `FreeCamera` | campo | `_nightVision` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:39` | `FreeCamera` | campo | `_thermalVision` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:40` | `FreeCamera` | campo | `_freeCameraController` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:41` | `FreeCamera` | campo | `_yaw` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:42` | `FreeCamera` | campo | `_pitch` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:43` | `FreeCamera` | campo | `_originalFov` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:44` | `FreeCamera` | campo | `_nightVisionActive` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:45` | `FreeCamera` | campo | `_thermalVisionActive` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:46` | `FreeCamera` | campo | `_freecamUI` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:47` | `FreeCamera` | campo | `_coopHandler` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:48` | `FreeCamera` | campo | `_players` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:50` | `FreeCamera` | campo | `_forwardKey` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:51` | `FreeCamera` | campo | `_backKey` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:52` | `FreeCamera` | campo | `_leftKey` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:53` | `FreeCamera` | campo | `_rightKey` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:54` | `FreeCamera` | campo | `_relUpKey` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:55` | `FreeCamera` | campo | `_relDownKey` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:56` | `FreeCamera` | campo | `_detachKey` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:57` | `FreeCamera` | campo | `_upKey` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:58` | `FreeCamera` | campo | `_downKey` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:60` | `FreeCamera` | método | `Awake` | protected | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:92` | `FreeCamera` | método | `Start` | protected | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:128` | `FreeCamera` | método | `ForceAddPlayers` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:139` | `FreeCamera` | método | `KeybindOverlay_SettingChanged` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:148` | `FreeCamera` | método | `SetCurrentPlayer` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:165` | `FreeCamera` | método | `DetachCamera` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:180` | `FreeCamera` | método | `SwitchSpectateMode` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:209` | `FreeCamera` | método | `CycleSpectatePlayers` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:284` | `FreeCamera` | método | `ClearAndAddPlayers` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:293` | `FreeCamera` | método | `Update` | protected | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:498` | `FreeCamera` | campo | `mouseScrollAxis` | const | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:510` | `FreeCamera` | campo | `mouseAxisX` | const | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:511` | `FreeCamera` | campo | `mouseAxisY` | const | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:526` | `FreeCamera` | método | `TogglePlayerList` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:532` | `FreeCamera` | método | `GetNormalizedVector3` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:539` | `FreeCamera` | método | `SetLeftShoulderMode` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:569` | `FreeCamera` | método | `ToggleVision` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:592` | `FreeCamera` | método | `JumpToPlayer` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:604` | `FreeCamera` | método | `AttachToPlayer` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:626` | `FreeCamera` | método | `CheckAndAssignPlayer` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:636` | `FreeCamera` | método | `AttachToMap` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:647` | `FreeCamera` | método | `Attach3rdPerson` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:665` | `FreeCamera` | método | `SetActive` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:762` | `FreeCamera` | método | `SetCameraPosition` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:780` | `FreeCamera` | método | `NormalizeAngle` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:790` | `FreeCamera` | método | `CheckAndResetFov` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:798` | `FreeCamera` | método | `OnDestroy` | protected | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:46` | `FreeCameraController` | propriedade | `CameraMain` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:75` | `FreeCameraController` | campo | `_playerUI` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:76` | `FreeCameraController` | campo | `_cameraParent` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:77` | `FreeCameraController` | campo | `_isSpectator` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:78` | `FreeCameraController` | campo | `_freeCamScript` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:79` | `FreeCameraController` | campo | `_uiHidden` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:80` | `FreeCameraController` | campo | `_effectsCleared` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:81` | `FreeCameraController` | campo | `_gamePlayerOwner` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:82` | `FreeCameraController` | campo | `_lastKnownPosition` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:83` | `FreeCameraController` | campo | `_coopHandler` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:84` | `FreeCameraController` | campo | `_extractText` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:85` | `FreeCameraController` | campo | `_extracted` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:86` | `FreeCameraController` | campo | `_deathFade` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:87` | `FreeCameraController` | campo | `_deathFadeEnabled` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:88` | `FreeCameraController` | campo | `_allCullingObjects` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:89` | `FreeCameraController` | campo | `_previouslyActiveBakeGroups` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:90` | `FreeCameraController` | campo | `_hasEnabledCulling` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:92` | `FreeCameraController` | método | `Awake` | protected | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:100` | `FreeCameraController` | método | `Start` | protected | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:137` | `FreeCameraController` | método | `MainPlayer_DiedEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:150` | `FreeCameraController` | método | `Update` | protected | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:246` | `FreeCameraController` | método | `DeathRoutine` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:307` | `FreeCameraController` | método | `ClearEffects` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:366` | `FreeCameraController` | método | `ShowExtractMessage` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:383` | `FreeCameraController` | método | `ToggleCamera` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:401` | `FreeCameraController` | método | `ToggleSpectateCamera` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:454` | `FreeCameraController` | método | `ToggleUI` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:475` | `FreeCameraController` | método | `SetPlayerToFreecamMode` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:495` | `FreeCameraController` | método | `SetPlayerToFirstPersonMode` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:510` | `FreeCameraController` | método | `DisableAllCullingObjects` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:552` | `FreeCameraController` | método | `EnableAllCullingObjects` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:600` | `FreeCameraController` | método | `GetLocalPlayerFromWorld` | private | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:613` | `FreeCameraController` | método | `OnDestroy` | public | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/DeathFade_Patch.cs:8` | `DeathFade_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/DeathFade_Patch.cs:15` | `DeathFade_Patch` | método | `Prefix` | private static | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:12` | `FadeBlackScreen_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:19` | `FadeBlackScreen_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:28` | `StartBlackScreenShow_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:34` | `StartBlackScreenShow_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:40` | `StartBlackScreenShow_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:49` | `SetBlackImageAlpha_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:55` | `SetBlackImageAlpha_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:61` | `SetBlackImageAlpha_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayEndGameSound_Patch.cs:10` | `PlayEndGameSound_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayEndGameSound_Patch.cs:17` | `PlayEndGameSound_Patch` | método | `Prefix` | private static | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayUISound_Patch.cs:10` | `PlayUISound_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayUISound_Patch.cs:17` | `PlayUISound_Patch` | método | `Prefix` | private static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/OpticRetrice_UpdateTransform_Patch.cs:9` | `OpticRetrice_UpdateTransform_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/OpticRetrice_UpdateTransform_Patch.cs:15` | `OpticRetrice_UpdateTransform_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/PlayerCameraController_LateUpdate_Transpiler.cs:15` | `PlayerCameraController_LateUpdate_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/PlayerCameraController_LateUpdate_Transpiler.cs:21` | `PlayerCameraController_LateUpdate_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch.cs:8` | `WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch.cs:14` | `WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_method_12_Patch.cs:9` | `WeaponManagerClass_method_12_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_method_12_Patch.cs:15` | `WeaponManagerClass_method_12_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/GClass1615_method_0_Patch.cs:12` | `GClass1640_method_0_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/GClass1615_method_0_Patch.cs:19` | `GClass1640_method_0_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/LabsKeycardDebugPatch.cs:15` | `LabsKeycardDebugPatch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/LabsKeycardDebugPatch.cs:22` | `LabsKeycardDebugPatch` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/TestHalloweenPatch.cs:11` | `TestHalloweenPatch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/TestHalloweenPatch.cs:18` | `TestHalloweenPatch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:13` | `TasksExtensions_HandleFinishedTask_Patch1` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:19` | `TasksExtensions_HandleFinishedTask_Patch1` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:33` | `TasksExtensions_HandleFinishedTask_Patch2` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:39` | `TasksExtensions_HandleFinishedTask_Patch2` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Testing/TestPatchRundans.cs:12` | `TestPatchRundans` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Testing/TestPatchRundans.cs:19` | `TestPatchRundans` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/BasicMicrophoneCapture_UpdateSubscribers_Transpiler.cs:15` | `BasicMicrophoneCapture_UpdateSubscribers_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/BasicMicrophoneCapture_UpdateSubscribers_Transpiler.cs:22` | `BasicMicrophoneCapture_UpdateSubscribers_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/DissonanceComms_Start_Patch.cs:10` | `DissonanceComms_Start_Patch` | campo | `IsReady` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/DissonanceComms_Start_Patch.cs:12` | `DissonanceComms_Start_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/DissonanceComms_Start_Patch.cs:19` | `DissonanceComms_Start_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/Player_IDissonancePlayerType_Patch.cs:11` | `Player_IDissonancePlayerType_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/Player_IDissonancePlayerType_Patch.cs:18` | `Player_IDissonancePlayerType_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/CommandPacket.cs:5` | `CommandPacket` | construtor | `CommandPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/CommandPacket.cs:9` | `CommandPacket` | construtor | `CommandPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/CommandPacket.cs:14` | `CommandPacket` | campo | `CommandType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/CommandPacket.cs:16` | `CommandPacket` | campo | `SpawnType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/CommandPacket.cs:17` | `CommandPacket` | campo | `SpawnAmount` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/CommandPacket.cs:19` | `CommandPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/CommandPacket.cs:21` | `CommandPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/CommandPacket.cs:41` | `CommandPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/SpawnItemPacket.cs:7` | `SpawnItemPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/SpawnItemPacket.cs:8` | `SpawnItemPacket` | campo | `Item` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/SpawnItemPacket.cs:10` | `SpawnItemPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/SpawnItemPacket.cs:16` | `SpawnItemPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaCommsNetwork.cs:14` | `FikaCommsNetwork` | campo | `_loopbackBuffers` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaCommsNetwork.cs:15` | `FikaCommsNetwork` | campo | `_loopbackQueue` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaCommsNetwork.cs:17` | `FikaCommsNetwork` | método | `CreateClient` | protected override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaCommsNetwork.cs:31` | `FikaCommsNetwork` | método | `CreateServer` | protected override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaCommsNetwork.cs:38` | `FikaCommsNetwork` | método | `PreprocessPacketToClient` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaCommsNetwork.cs:60` | `FikaCommsNetwork` | método | `PreprocessPacketToServer` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaCommsNetwork.cs:75` | `FikaCommsNetwork` | método | `Update` | protected override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPClient.cs:9` | `FikaVOIPClient` | campo | `_commsNet` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPClient.cs:11` | `FikaVOIPClient` | método | `Connect` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPClient.cs:16` | `FikaVOIPClient` | método | `ReadMessages` | protected override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPClient.cs:21` | `FikaVOIPClient` | método | `SendVoiceData` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPClient.cs:30` | `FikaVOIPClient` | método | `SendReliable` | protected override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPClient.cs:40` | `FikaVOIPClient` | método | `SendUnreliable` | protected override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:14` | `FikaVOIPController` | campo | `_hearingDetectionTime` | private static readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:16` | `FikaVOIPController` | construtor | `FikaVOIPController` |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:87` | `FikaVOIPController` | método | `ChangeDevice` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:109` | `FikaVOIPController` | método | `SetDefaultMicrophone` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:121` | `FikaVOIPController` | método | `ToggleVOIP` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:138` | `VOIPState` | propriedade | `Status` | public abstract | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:139` | `VOIPState` | propriedade | `Controller` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:164` | `VOIPState` | propriedade | `TimeSpan_0` | public abstract | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:166` | `VOIPState` | método | `vmethod_0` | public virtual | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:171` | `VOIPState` | método | `ToggleTalk` | public virtual | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:176` | `VOIPState` | método | `StopTalk` | public virtual | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:181` | `VOIPState` | método | `vmethod_3` | public virtual | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:185` | `VOIPState` | método | `vmethod_4` | public virtual | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:190` | `VOIPState` | método | `Update` | public virtual | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:198` | `AbstractOffState` | método | `vmethod_0` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:215` | `AbstractOffState2` | método | `Update` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:223` | `AbstractOffState2` | campo | `struct510` | protected | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:244` | `OffState` | método | `vmethod_3` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:255` | `OffState` | método | `Update` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:279` | `ReadyState` | método | `vmethod_0` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:289` | `ReadyState` | método | `ToggleTalk` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:298` | `ReadyState` | método | `method_0` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:322` | `TalkingState` | método | `vmethod_0` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:335` | `TalkingState` | método | `ToggleTalk` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:340` | `TalkingState` | método | `StopTalk` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:346` | `TalkingState` | método | `Update` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:354` | `TalkingState` | método | `method_0` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:361` | `TalkingState` | campo | `struct510` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:374` | `LimitedState` | método | `vmethod_0` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:391` | `BlockedState` | método | `vmethod_0` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:408` | `MicrophoneFailState` | método | `vmethod_0` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:421` | `MicrophoneFailState` | método | `Update` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:429` | `BannedState` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:445` | `BannedState` | método | `vmethod_0` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:470` | `FikaVOIPController` | método | `method_8` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:510` | `FikaVOIPController` | campo | `_checker` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:511` | `FikaVOIPController` | campo | `_enabled` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:512` | `FikaVOIPController` | campo | `_forceMute` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:514` | `FikaVOIPController` | campo | `_nullable_0` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:516` | `FikaVOIPController` | propriedade | `LocalPlayer` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:517` | `FikaVOIPController` | propriedade | `SoundSettings` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:527` | `FikaVOIPController` | propriedade | `BlockingTime` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:528` | `FikaVOIPController` | propriedade | `SpeakingSecondsInterval` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:529` | `FikaVOIPController` | propriedade | `SpeakingSecondsLimit` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:530` | `FikaVOIPController` | propriedade | `SpeakDelayBetweenLimit` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:532` | `FikaVOIPController` | propriedade | `Status` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:533` | `FikaVOIPController` | propriedade | `HasInteraction` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:534` | `FikaVOIPController` | propriedade | `TalkDetected` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:542` | `FikaVOIPController` | campo | `AbuseNotification` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:544` | `FikaVOIPController` | campo | `_offState` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:545` | `FikaVOIPController` | campo | `_readyState` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:546` | `FikaVOIPController` | campo | `_talkingState` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:547` | `FikaVOIPController` | campo | `_limitedState` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:548` | `FikaVOIPController` | campo | `_blockedState` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:549` | `FikaVOIPController` | campo | `_bannedState` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:550` | `FikaVOIPController` | campo | `_currentState` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:551` | `FikaVOIPController` | campo | `_compositeDisposableClass` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:553` | `FikaVOIPController` | método | `method_2` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:558` | `FikaVOIPController` | método | `method_3` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:583` | `FikaVOIPController` | método | `method_4` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:615` | `FikaVOIPController` | método | `method_10` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:627` | `FikaVOIPController` | método | `method_11` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:633` | `FikaVOIPController` | método | `method_9` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:639` | `FikaVOIPController` | método | `method_12` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:655` | `LimitChecker` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:667` | `LimitChecker` | campo | `_activationsInterval` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:668` | `LimitChecker` | campo | `_timeStates` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:669` | `LimitChecker` | campo | `_activationsLimit` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:670` | `LimitChecker` | campo | `_interval` | private | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:672` | `LimitChecker` | método | `InsertTimeState` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:693` | `LimitChecker` | método | `method_1` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:719` | `LimitChecker` | método | `method_2` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:744` | `TimeState` | campo | `From` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:745` | `TimeState` | campo | `To` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:751` | `Struct510` | construtor | `Struct510` |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:757` | `Struct510` | construtor | `Struct510` |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:763` | `Struct510` | construtor | `Struct510` |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:778` | `Struct510` | campo | `Created` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:779` | `Struct510` | campo | `DateTime_1` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:795` | `FikaVOIPController` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:804` | `FikaVOIPController` | método | `Update` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:814` | `FikaVOIPController` | método | `method_1` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:823` | `FikaVOIPController` | método | `ForceMuteVoIP` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:839` | `FikaVOIPController` | método | `ReportAbuse` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:844` | `FikaVOIPController` | método | `StopTalk` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:849` | `FikaVOIPController` | método | `ToggleTalk` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:854` | `FikaVOIPController` | método | `ReceiveAbuseNotification` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:8` | `FikaVOIPPeer` | campo | `Peer` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:10` | `FikaVOIPPeer` | método | `GetHashCode` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:15` | `FikaVOIPPeer` | método | `ToString` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:20` | `FikaVOIPPeer` | método | `Equals` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:25` | `FikaVOIPPeer` | método | `Equals` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:43` | `IPeer` | propriedade | `IsLocal` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:49` | `LocalPeer` | propriedade | `IsLocal` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:51` | `LocalPeer` | método | `SendData` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:59` | `RemotePeer` | propriedade | `IsLocal` | public | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:61` | `RemotePeer` | propriedade | `Peer` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:63` | `RemotePeer` | método | `SendData` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPServer.cs:11` | `FikaVOIPServer` | campo | `_peers` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPServer.cs:12` | `FikaVOIPServer` | campo | `_fikaComms` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPServer.cs:14` | `FikaVOIPServer` | método | `AddClient` | protected override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPServer.cs:28` | `FikaVOIPServer` | método | `Update` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPServer.cs:43` | `FikaVOIPServer` | método | `ReadMessages` | protected override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPServer.cs:48` | `FikaVOIPServer` | método | `SendReliable` | protected override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPServer.cs:59` | `FikaVOIPServer` | método | `SendUnreliable` | protected override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPServer.cs:70` | `FikaVOIPServer` | método | `SendReliable` | public override | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPServer.cs:83` | `FikaVOIPServer` | método | `SendUnreliable` | public override | |
