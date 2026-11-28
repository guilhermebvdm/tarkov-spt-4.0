# Inventário — FIKA F02

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **24** · Linhas: **5307**
- Tipos: **28**
- Ocorrências de patch (atributos + alvos): **24**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs` | 699 | BaseGameController | | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs` | 538 | ClientGameController | | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs` | 1203 | CoopGame, SetupGamePlayerOwnerHandler, ExitManager, CancelExitManager | | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs` | 1113 | HostGameController | | |
| `Fika-Plugin/Fika.Core/Main/GameMode/IFikaGame.cs` | 24 | IFikaGame | | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs` | 227 | FikaHostGameWorld | | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGrenade.cs` | 14 | FikaHostGrenade | | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostSmokeGrenade.cs` | 12 | FikaHostSmokeGrenade | | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostStunGrenade.cs` | 12 | FikaHostStunGrenade | | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs` | 382 | FikaHostTransitController | | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs` | 152 | FikaHostWorld | | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostGrenadeFactory.cs` | 21 | HostGrenadeFactory | | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostRunddansController.cs` | 244 | HostRunddansController | | |
| `Fika-Plugin/Fika.Core/Main/Patches/AbstractGamePatches/AbstractGame_InRaid_Patch.cs` | 24 | AbstractGame_InRaid_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Cleanup/AnticheatMipMapChecker_Start_Patch.cs` | 21 | AnticheatMipMapChecker_Start_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_Create_Patch.cs` | 56 | GameWorld_Create_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_ThrowItem_Patch.cs` | 37 | GameWorld_ThrowItem_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_method_2_Patch.cs` | 32 | GameWorld_method_2_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/BaseLocalGame_method_14_Patch.cs` | 30 | BaseLocalGame_method_14_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/NonWaveSpawnScenario_Patch.cs` | 19 | NonWaveSpawnScenario_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs` | 312 | TarkovApplication_LocalGameCreator_Patch, ScreenUpdater | | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGamePreparer_Patch.cs` | 79 | TarkovApplication_LocalGamePreparer_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/WaveSpawnScenario_Patch.cs` | 19 | WaveSpawnScenario_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitController/TransitControllerAbstractClass_Exist_Patch.cs` | 37 | TransitControllerAbstractClass_Exist_Patch | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:39` | class | `BaseGameController` | public abstract |  | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:29` | class | `ClientGameController` | public |  | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:42` | class | `CoopGame` | public sealed | BaseLocalGame<EftGamePlayerOwner>, IFikaGame, IClientHearingTable | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:171` | class | `SetupGamePlayerOwnerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:1089` | class | `ExitManager` | private | Class1636 | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:1131` | class | `CancelExitManager` | private | Class1636 | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:39` | class | `HostGameController` | public | BaseGameController, IBotGame | |
| `Fika-Plugin/Fika.Core/Main/GameMode/IFikaGame.cs:9` | interface | `IFikaGame` | public |  | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:22` | class | `FikaHostGameWorld` | public | ClientLocalGameWorld | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGrenade.cs:5` | class | `FikaHostGrenade` | public | Grenade | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostSmokeGrenade.cs:3` | class | `FikaHostSmokeGrenade` | public | SmokeGrenade | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostStunGrenade.cs:3` | class | `FikaHostStunGrenade` | public | StunGrenade | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:16` | class | `FikaHostTransitController` | public | LocalGameTransitControllerClass | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:15` | class | `FikaHostWorld` | public | World | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostGrenadeFactory.cs:5` | class | `HostGrenadeFactory` | public | GrenadeFactoryClass | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostRunddansController.cs:9` | class | `HostRunddansController` | public |  | |
| `Fika-Plugin/Fika.Core/Main/Patches/AbstractGamePatches/AbstractGame_InRaid_Patch.cs:11` | class | `AbstractGame_InRaid_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Cleanup/AnticheatMipMapChecker_Start_Patch.cs:7` | class | `AnticheatMipMapChecker_Start_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_Create_Patch.cs:11` | class | `GameWorld_Create_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_ThrowItem_Patch.cs:11` | class | `GameWorld_ThrowItem_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_method_2_Patch.cs:9` | class | `GameWorld_method_2_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/BaseLocalGame_method_14_Patch.cs:12` | class | `BaseLocalGame_method_14_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/NonWaveSpawnScenario_Patch.cs:8` | class | `NonWaveSpawnScenario_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:28` | class | `TarkovApplication_LocalGameCreator_Patch` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:291` | class | `ScreenUpdater` | internal | IDisposable | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGamePreparer_Patch.cs:15` | class | `TarkovApplication_LocalGamePreparer_Patch` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/WaveSpawnScenario_Patch.cs:8` | class | `WaveSpawnScenario_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitController/TransitControllerAbstractClass_Exist_Patch.cs:9` | class | `TransitControllerAbstractClass_Exist_Patch` | public | ModulePatch | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Patches/AbstractGamePatches/AbstractGame_InRaid_Patch.cs:15` | `AbstractGame_InRaid_Patch` | alvo | `typeof(AbstractGame).GetProperty(nameof(AbstractGame.InRaid)).GetGetMethod()` | |
| `Fika-Plugin/Fika.Core/Main/Patches/AbstractGamePatches/AbstractGame_InRaid_Patch.cs:18` | `AbstractGame_InRaid_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Cleanup/AnticheatMipMapChecker_Start_Patch.cs:11` | `AnticheatMipMapChecker_Start_Patch` | alvo | `AccessTools.Method(typeof(AnticheatMipMapChecker),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Cleanup/AnticheatMipMapChecker_Start_Patch.cs:15` | `AnticheatMipMapChecker_Start_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_Create_Patch.cs:16` | `GameWorld_Create_Patch` | alvo | `.GetMethod(nameof(GameWorld.Create), BindingFlags.Static \| BindingFlags.Public)` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_Create_Patch.cs:20` | `GameWorld_Create_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_ThrowItem_Patch.cs:18` | `GameWorld_ThrowItem_Patch` | alvo | `typeof(GameWorld).GetMethods()` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_ThrowItem_Patch.cs:22` | `GameWorld_ThrowItem_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_method_2_Patch.cs:14` | `GameWorld_method_2_Patch` | alvo | `.GetMethod(nameof(GameWorld.method_2))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_method_2_Patch.cs:17` | `GameWorld_method_2_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/BaseLocalGame_method_14_Patch.cs:17` | `BaseLocalGame_method_14_Patch` | alvo | `.GetMethod(nameof(BaseLocalGame<EftGamePlayerOwner>.method_14))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/BaseLocalGame_method_14_Patch.cs:20` | `BaseLocalGame_method_14_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/NonWaveSpawnScenario_Patch.cs:10` | `NonWaveSpawnScenario_Patch` | alvo | `typeof(NonWavesSpawnScenario).GetMethod(nameof(NonWavesSpawnScenario.Run))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/NonWaveSpawnScenario_Patch.cs:12` | `NonWaveSpawnScenario_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/NonWaveSpawnScenario_Patch.cs:16` | `NonWaveSpawnScenario_Patch` | alvo | `typeof(NonWavesSpawnScenario).GetProperty(nameof(NonWavesSpawnScenario.Enabled)).SetValue(__instance, result)` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:33` | `TarkovApplication_LocalGameCreator_Patch` | alvo | `.GetMethod(nameof(TarkovApplication.method_49))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:36` | `TarkovApplication_LocalGameCreator_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGamePreparer_Patch.cs:19` | `TarkovApplication_LocalGamePreparer_Patch` | alvo | `typeof(TarkovApplication).GetMethod(nameof(TarkovApplication.method_41))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGamePreparer_Patch.cs:22` | `TarkovApplication_LocalGamePreparer_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/WaveSpawnScenario_Patch.cs:10` | `WaveSpawnScenario_Patch` | alvo | `typeof(WavesSpawnScenario).GetMethod(nameof(WavesSpawnScenario.Run))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/WaveSpawnScenario_Patch.cs:12` | `WaveSpawnScenario_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/WaveSpawnScenario_Patch.cs:16` | `WaveSpawnScenario_Patch` | alvo | `typeof(WavesSpawnScenario).GetProperty(nameof(WavesSpawnScenario.Enabled)).SetValue(__instance, result)` | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitController/TransitControllerAbstractClass_Exist_Patch.cs:14` | `TransitControllerAbstractClass_Exist_Patch` | alvo | `.GetMethod(nameof(TransitControllerAbstractClass.Exist))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitController/TransitControllerAbstractClass_Exist_Patch.cs:18` | `TransitControllerAbstractClass_Exist_Patch` | atributo | `[PatchPrefix]` | |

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
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:41` | `BaseGameController` | construtor | `BaseGameController` |  | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:53` | `BaseGameController` | propriedade | `Logger` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:63` | `BaseGameController` | campo | `_fikaGame` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:64` | `BaseGameController` | campo | `_abstractGame` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:66` | `BaseGameController` | propriedade | `IsServer` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:67` | `BaseGameController` | propriedade | `RaidStarted` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:68` | `BaseGameController` | propriedade | `TimeManager` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:84` | `BaseGameController` | propriedade | `WeatherReady` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:85` | `BaseGameController` | propriedade | `WeatherClasses` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:86` | `BaseGameController` | propriedade | `SeasonsSettings` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:87` | `BaseGameController` | propriedade | `ExfilManager` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:90` | `BaseGameController` | propriedade | `ThrownGrenades` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:91` | `BaseGameController` | propriedade | `RaidSettings` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:92` | `BaseGameController` | propriedade | `LootItems` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:93` | `BaseGameController` | propriedade | `Location` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:94` | `BaseGameController` | campo | `Bots` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:102` | `BaseGameController` | propriedade | `GameTime` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:103` | `BaseGameController` | propriedade | `SessionTime` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:111` | `BaseGameController` | campo | `_localTriggerZones` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:114` | `BaseGameController` | propriedade | `ClientSpawnPosition` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:115` | `BaseGameController` | propriedade | `ClientSpawnRotation` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:116` | `BaseGameController` | propriedade | `SpawnSystem` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:117` | `BaseGameController` | propriedade | `InfiltrationPoint` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:126` | `BaseGameController` | campo | `_halloweenEventManager` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:127` | `BaseGameController` | campo | `_debugUi` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:128` | `BaseGameController` | campo | `_season` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:130` | `BaseGameController` | campo | `_spawnPoints` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:131` | `BaseGameController` | campo | `_spawnPoint` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:132` | `BaseGameController` | campo | `_btrSpawn` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:133` | `BaseGameController` | campo | `_coopHandler` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:134` | `BaseGameController` | campo | `_localPlayer` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:135` | `BaseGameController` | campo | `_updateQueue` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:136` | `BaseGameController` | campo | `_gameWorld` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:137` | `BaseGameController` | campo | `_backendSession` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:138` | `BaseGameController` | campo | `_extractRoutine` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:140` | `BaseGameController` | método | `SetLocalPlayer` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:150` | `BaseGameController` | método | `WaitForHostToStart` | public virtual | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:161` | `BaseGameController` | método | `CreateStartButton` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:199` | `BaseGameController` | método | `WaitForHostInit` | public abstract | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:201` | `BaseGameController` | método | `GetSpawnPosition` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:206` | `BaseGameController` | método | `GetSpawnRotation` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:211` | `BaseGameController` | método | `CreateDebugComponent` | public virtual | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:219` | `BaseGameController` | método | `SetupCoopHandler` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:238` | `BaseGameController` | método | `CreateStashes` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:301` | `BaseGameController` | método | `WaitForOtherPlayersToLoad` | public abstract | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:306` | `BaseGameController` | método | `FinishRaidSetup` | public virtual | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:350` | `BaseGameController` | método | `GenerateWeathers` | public abstract | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:352` | `BaseGameController` | método | `CountdownScreen` | public virtual | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:385` | `BaseGameController` | método | `FixVOIPAudioDevice` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:425` | `BaseGameController` | método | `SyncTransitControllers` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:455` | `BaseGameController` | método | `ReceiveSpawnPoint` | public abstract | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:457` | `BaseGameController` | método | `CreateSpawnSystem` | public abstract | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:459` | `BaseGameController` | método | `InitShellingController` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:471` | `BaseGameController` | método | `InitHalloweenEvent` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:496` | `BaseGameController` | método | `InitBTRController` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:530` | `BaseGameController` | método | `OnBtrSpawn` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:545` | `BaseGameController` | método | `InitializeTransitSystem` | public virtual | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:576` | `BaseGameController` | método | `InitializeRunddans` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:601` | `BaseGameController` | método | `InitializeLoot` | public abstract | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:603` | `BaseGameController` | método | `SetupRaidCode` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:620` | `BaseGameController` | método | `SetupEventsAndExfils` | public abstract | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:622` | `BaseGameController` | método | `Extract` | public abstract | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:629` | `BaseGameController` | método | `ExtractRoutine` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:653` | `BaseGameController` | método | `ToggleDebug` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:661` | `BaseGameController` | método | `DestroyDebugComponent` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:671` | `BaseGameController` | método | `CleanUp` | public virtual | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:686` | `BaseGameController` | método | `StartBotSystemsAndCountdown` | public abstract | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:688` | `BaseGameController` | método | `SetClientTime` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:32` | `ClientGameController` | propriedade | `ExfiltrationReceived` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:33` | `ClientGameController` | propriedade | `HasReceivedLoot` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:34` | `ClientGameController` | propriedade | `InteractablesInitialized` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:36` | `ClientGameController` | método | `WaitForHostInit` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:52` | `ClientGameController` | método | `WaitForHostToStart` | public override async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:88` | `ClientGameController` | método | `WaitForOtherPlayersToLoad` | public override async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:132` | `ClientGameController` | método | `GenerateWeathers` | public override async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:147` | `ClientGameController` | método | `GetWeather` | private async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:167` | `ClientGameController` | método | `CountdownScreen` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:173` | `ClientGameController` | método | `ReceiveSpawnPoint` | public override async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:207` | `ClientGameController` | método | `CheckSpawnTogether` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:218` | `ClientGameController` | método | `CreateSpawnSystem` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:231` | `ClientGameController` | método | `WaitForHostToLoad` | public async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:247` | `ClientGameController` | método | `InitializeLoot` | public override async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:261` | `ClientGameController` | método | `RetrieveLootFromServer` | private async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:286` | `ClientGameController` | método | `InitExfils` | public async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:302` | `ClientGameController` | método | `InitInteractables` | public async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:319` | `ClientGameController` | método | `SetupEventsAndExfils` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:379` | `ClientGameController` | método | `Extract` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:500` | `ClientGameController` | método | `StartBotSystemsAndCountdown` | public override async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:44` | `CoopGame` | propriedade | `GameController` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:45` | `CoopGame` | propriedade | `ExitStatus` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:46` | `CoopGame` | propriedade | `ExitLocation` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:47` | `CoopGame` | propriedade | `ExtractedPlayers` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:74` | `CoopGame` | campo | `_logger` | private static | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:76` | `CoopGame` | campo | `_func_1` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:77` | `CoopGame` | campo | `_localPlayer` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:78` | `CoopGame` | campo | `_hasSaved` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:79` | `CoopGame` | campo | `_voipDistance` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:84` | `CoopGame` | método | `Create` | internal static | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:173` | `SetupGamePlayerOwnerHandler` | campo | `_inputTree` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:174` | `SetupGamePlayerOwnerHandler` | campo | `_insurance` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:175` | `SetupGamePlayerOwnerHandler` | campo | `_backEndSession` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:176` | `SetupGamePlayerOwnerHandler` | campo | `_gameUI` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:177` | `SetupGamePlayerOwnerHandler` | campo | `_game` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:178` | `SetupGamePlayerOwnerHandler` | campo | `_location` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:180` | `SetupGamePlayerOwnerHandler` | método | `HandleSetup` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:190` | `CoopGame` | método | `SetMatchmakerStatus` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:198` | `CoopGame` | método | `vmethod_2` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:203` | `CoopGame` | método | `vmethod_3` | public override async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:284` | `CoopGame` | método | `StopFromCancel` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:295` | `CoopGame` | método | `InitPlayer` | public async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:403` | `CoopGame` | método | `GetReconnectProfile` | private async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:425` | `CoopGame` | método | `Reconnect` | private async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:455` | `CoopGame` | método | `CreateLocalPlayer` | private async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:558` | `CoopGame` | método | `GenerateNewDogTagId` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:580` | `CoopGame` | método | `SetStatus` | private async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:593` | `CoopGame` | método | `vmethod_1` | public override async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:598` | `CoopGame` | método | `vmethod_5` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:604` | `CoopGame` | método | `Spawn` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:621` | `CoopGame` | método | `vmethod_6` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:627` | `CoopGame` | método | `FixedUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:637` | `CoopGame` | método | `UpdateExfilPointFromServer` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:648` | `CoopGame` | método | `Dispose` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:677` | `CoopGame` | método | `Extract` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:686` | `CoopGame` | método | `HealthController_DiedEvent` | private async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:718` | `CoopGame` | método | `Stop` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:841` | `CoopGame` | método | `SavePlayer` | private async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:890` | `CoopGame` | método | `GetOwnSentItems` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:943` | `CoopGame` | método | `StopFromCancel` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:998` | `CoopGame` | campo | `exitName` | const | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:999` | `CoopGame` | campo | `delay` | const | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:1037` | `CoopGame` | método | `ToggleDebug` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:1045` | `CoopGame` | método | `vmethod_7` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:1066` | `CoopGame` | método | `CleanUp` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:1091` | `ExitManager` | campo | `baseLocalGame_0` | public new | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:1093` | `ExitManager` | método | `ExitOverride` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:1133` | `CancelExitManager` | método | `ExitOverride` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:1153` | `CoopGame` | método | `IsHeard` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:1199` | `CoopGame` | método | `ReportAbuse` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:41` | `HostGameController` | construtor | `HostGameController` |  | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:69` | `HostGameController` | propriedade | `LootData` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:71` | `HostGameController` | campo | `_botStateManager` | protected readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:72` | `HostGameController` | campo | `_nonWavesSpawnScenario` | protected readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:73` | `HostGameController` | campo | `_botsController` | protected readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:74` | `HostGameController` | campo | `_wavesSpawnScenario` | protected readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:75` | `HostGameController` | campo | `_bossSpawnScenario` | protected readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:76` | `HostGameController` | campo | `_botQueue` | protected readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:77` | `HostGameController` | campo | `_server` | protected readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:78` | `HostGameController` | campo | `_gameDateTime` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:83` | `HostGameController` | campo | `_botTimeout` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:87` | `HostGameController` | campo | `_botTimeoutDelay` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:89` | `HostGameController` | campo | `_writer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:135` | `HostGameController` | campo | `UpdateByUnity` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:145` | `HostGameController` | método | `ReceiveSpawnPoint` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:150` | `HostGameController` | método | `BotDespawn` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:158` | `HostGameController` | método | `WaitForHostInit` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:195` | `HostGameController` | método | `CreateBot` | private async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:245` | `HostGameController` | campo | `nextOperationId` | const | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:291` | `HostGameController` | método | `IncreaseLoadedPlayers` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:308` | `HostGameController` | método | `WaitForPlayersToLoadBotProfile` | private async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:342` | `HostGameController` | método | `DespawnBot` | internal | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:364` | `HostGameController` | método | `SetupCustomWeather` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:387` | `HostGameController` | método | `StartBotSystemsAndCountdown` | public override async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:433` | `HostGameController` | método | `WaitForHostToStart` | public override async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:476` | `HostGameController` | método | `WaitForOtherPlayersToLoad` | public override async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:530` | `HostGameController` | método | `GenerateWeathers` | public override async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:547` | `HostGameController` | método | `CountdownScreen` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:556` | `HostGameController` | método | `CreateSpawnSystem` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:567` | `HostGameController` | método | `InitializeBotsSystem` | public async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:625` | `HostGameController` | método | `SetMaxBotsLimit` | protected | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:630` | `HostGameController` | método | `StartBotsSystem` | public async | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:658` | `HostGameController` | método | `SetupEventsAndExfils` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:765` | `HostGameController` | método | `Extract` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:883` | `HostGameController` | método | `ClearHostAI` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:891` | `HostGameController` | método | `CleanUp` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:917` | `HostGameController` | método | `InitializeLoot` | public override | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:933` | `HostGameController` | método | `GetHostLootItems` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:990` | `HostGameController` | método | `SerializeLootItem` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:1029` | `HostGameController` | método | `LootCompare` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:1034` | `HostGameController` | método | `StopBotsSystem` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:1069` | `HostGameController` | método | `SyncTraps` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:1096` | `HostGameController` | método | `IsBarbedWireTrap` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:1101` | `HostGameController` | método | `IsTrapDoorTrap` | private | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:1106` | `HostGameController` | método | `RemoveBot` | internal | |
| `Fika-Plugin/Fika.Core/Main/GameMode/IFikaGame.cs:11` | `IFikaGame` | propriedade | `ExtractedPlayers` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/IFikaGame.cs:17` | `IFikaGame` | método | `Stop` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/IFikaGame.cs:19` | `IFikaGame` | propriedade | `Season` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/IFikaGame.cs:21` | `IFikaGame` | propriedade | `SeasonsSettings` | public | |
| `Fika-Plugin/Fika.Core/Main/GameMode/IFikaGame.cs:23` | `IFikaGame` | propriedade | `GameController` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:32` | `FikaHostGameWorld` | propriedade | `FikaHostWorld` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:33` | `FikaHostGameWorld` | propriedade | `TurnablesDict` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:35` | `FikaHostGameWorld` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:52` | `FikaHostGameWorld` | método | `PlayerTick` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:70` | `FikaHostGameWorld` | método | `ChangeLampState` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:77` | `FikaHostGameWorld` | método | `AfterPlayerTick` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:82` | `FikaHostGameWorld` | método | `CreateGrenadeFactory` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:87` | `FikaHostGameWorld` | método | `InitLevel` | public override async | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:98` | `FikaHostGameWorld` | método | `OnMineExplode` | private | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:109` | `FikaHostGameWorld` | método | `Dispose` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:117` | `FikaHostGameWorld` | método | `InitAirdrop` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:133` | `FikaHostGameWorld` | método | `SyncObjectProcessorFactory` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:142` | `FikaHostGameWorld` | método | `PlantTripwire` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:182` | `FikaHostGameWorld` | método | `TriggerTripwire` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:205` | `FikaHostGameWorld` | método | `DeActivateTripwire` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:18` | `FikaHostTransitController` | construtor | `FikaHostTransitController` |  | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:32` | `FikaHostTransitController` | método | `PostConstruct` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:40` | `FikaHostTransitController` | campo | `_localRaidSettings` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:41` | `FikaHostTransitController` | campo | `_server` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:42` | `FikaHostTransitController` | campo | `_playersInTransitZone` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:43` | `FikaHostTransitController` | campo | `_transittedPlayers` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:45` | `FikaHostTransitController` | propriedade | `IsEvent` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:55` | `FikaHostTransitController` | método | `OnHostPlayerEnter` | private | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:109` | `FikaHostTransitController` | método | `OnHostPlayerExit` | private | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:143` | `FikaHostTransitController` | método | `Sizes` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:173` | `FikaHostTransitController` | método | `Timers` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:205` | `FikaHostTransitController` | método | `InactivePointNotification` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:228` | `FikaHostTransitController` | método | `InteractWithTransit` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:260` | `FikaHostTransitController` | método | `CheckForPlayers` | private | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:315` | `FikaHostTransitController` | método | `Transit` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:369` | `FikaHostTransitController` | método | `Dispose` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:376` | `FikaHostTransitController` | método | `Init` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:17` | `FikaHostWorld` | campo | `LootSyncPackets` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:18` | `FikaHostWorld` | campo | `WorldPacket` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:20` | `FikaHostWorld` | campo | `_server` | private | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:21` | `FikaHostWorld` | campo | `_gameWorld` | private | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:22` | `FikaHostWorld` | campo | `_grenadeData` | private | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:23` | `FikaHostWorld` | campo | `_hasCriticalData` | private | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:25` | `FikaHostWorld` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:44` | `FikaHostWorld` | método | `OnDestroy` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:50` | `FikaHostWorld` | método | `WindowBreaker_OnWindowHitAction` | private | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:56` | `FikaHostWorld` | método | `Update` | protected | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:61` | `FikaHostWorld` | método | `AddLootSyncStruct` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:77` | `FikaHostWorld` | método | `SetCritical` | internal | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:82` | `FikaHostWorld` | método | `FixedUpdate` | protected | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:116` | `FikaHostWorld` | método | `UpdateLootItems` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:132` | `FikaHostWorld` | método | `SubscribeToBorderZones` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:147` | `FikaHostWorld` | método | `OnBorderZoneShot` | private | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostGrenadeFactory.cs:7` | `HostGrenadeFactory` | método | `AddGrenade` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostGrenadeFactory.cs:12` | `HostGrenadeFactory` | método | `AddSmokeGrenade` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostGrenadeFactory.cs:17` | `HostGrenadeFactory` | método | `AddStunGrenade` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostRunddansController.cs:12` | `HostRunddansController` | método | `InteractWithEventObject` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostRunddansController.cs:61` | `HostRunddansController` | método | `ObservedInteractWithEventObject` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostRunddansController.cs:125` | `HostRunddansController` | método | `ObservedHeadlessInteractWithEventObject` | private | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostRunddansController.cs:182` | `HostRunddansController` | método | `OnTriggerStateChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostRunddansController.cs:205` | `HostRunddansController` | método | `NoRequiredItemNotification` | private | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostRunddansController.cs:225` | `HostRunddansController` | método | `NotInteractableNotification` | private | |
| `Fika-Plugin/Fika.Core/Main/Patches/AbstractGamePatches/AbstractGame_InRaid_Patch.cs:13` | `AbstractGame_InRaid_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/AbstractGamePatches/AbstractGame_InRaid_Patch.cs:19` | `AbstractGame_InRaid_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Cleanup/AnticheatMipMapChecker_Start_Patch.cs:9` | `AnticheatMipMapChecker_Start_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Cleanup/AnticheatMipMapChecker_Start_Patch.cs:16` | `AnticheatMipMapChecker_Start_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_Create_Patch.cs:13` | `GameWorld_Create_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_Create_Patch.cs:21` | `GameWorld_Create_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_Create_Patch.cs:42` | `GameWorld_Create_Patch` | método | `CreateHideoutWorld` | private static | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_ThrowItem_Patch.cs:13` | `GameWorld_ThrowItem_Patch` | campo | `_networkPhysics` | private static readonly | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_ThrowItem_Patch.cs:16` | `GameWorld_ThrowItem_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_ThrowItem_Patch.cs:23` | `GameWorld_ThrowItem_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_method_2_Patch.cs:11` | `GameWorld_method_2_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_method_2_Patch.cs:18` | `GameWorld_method_2_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/BaseLocalGame_method_14_Patch.cs:14` | `BaseLocalGame_method_14_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/BaseLocalGame_method_14_Patch.cs:21` | `BaseLocalGame_method_14_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/NonWaveSpawnScenario_Patch.cs:10` | `NonWaveSpawnScenario_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/NonWaveSpawnScenario_Patch.cs:13` | `NonWaveSpawnScenario_Patch` | método | `PatchPrefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:30` | `TarkovApplication_LocalGameCreator_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:37` | `TarkovApplication_LocalGameCreator_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:54` | `TarkovApplication_LocalGameCreator_Patch` | método | `CreateFikaGame` | public static async | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:230` | `TarkovApplication_LocalGameCreator_Patch` | método | `WaitForServerToReceiveLocation` | private static async | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:243` | `TarkovApplication_LocalGameCreator_Patch` | método | `GetRaidMinutes` | private static | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:248` | `TarkovApplication_LocalGameCreator_Patch` | método | `StartHandler` | private | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:251` | `TarkovApplication_LocalGameCreator_Patch` | campo | `_tarkovApplication` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:252` | `TarkovApplication_LocalGameCreator_Patch` | campo | `_pmcProfile` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:253` | `TarkovApplication_LocalGameCreator_Patch` | campo | `_scavProfile` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:254` | `TarkovApplication_LocalGameCreator_Patch` | campo | `_location` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:255` | `TarkovApplication_LocalGameCreator_Patch` | campo | `CoopGame` | public | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:257` | `TarkovApplication_LocalGameCreator_Patch` | método | `HandleStop` | public | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:262` | `TarkovApplication_LocalGameCreator_Patch` | método | `ReleaseSingleton` | public | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:269` | `TarkovApplication_LocalGameCreator_Patch` | método | `HandleJoinAsSpectator` | private static async | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:293` | `ScreenUpdater` | campo | `_matchmakerPlayerControllerClass` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:294` | `ScreenUpdater` | campo | `_coopGame` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:296` | `ScreenUpdater` | construtor | `ScreenUpdater` |  | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:303` | `ScreenUpdater` | método | `UpdateStatus` | private | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:308` | `ScreenUpdater` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGamePreparer_Patch.cs:17` | `TarkovApplication_LocalGamePreparer_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGamePreparer_Patch.cs:23` | `TarkovApplication_LocalGamePreparer_Patch` | método | `Prefix` | public static async | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGamePreparer_Patch.cs:70` | `TarkovApplication_LocalGamePreparer_Patch` | método | `IsSandboxHigh` | private static | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGamePreparer_Patch.cs:75` | `TarkovApplication_LocalGamePreparer_Patch` | método | `IsSandbox` | private static | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/WaveSpawnScenario_Patch.cs:10` | `WaveSpawnScenario_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/WaveSpawnScenario_Patch.cs:13` | `WaveSpawnScenario_Patch` | método | `PatchPrefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitController/TransitControllerAbstractClass_Exist_Patch.cs:11` | `TransitControllerAbstractClass_Exist_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitController/TransitControllerAbstractClass_Exist_Patch.cs:19` | `TransitControllerAbstractClass_Exist_Patch` | método | `Prefix` | public static | |
