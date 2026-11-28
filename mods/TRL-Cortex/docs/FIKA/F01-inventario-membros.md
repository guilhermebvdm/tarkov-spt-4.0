# Inventário — FIKA F01

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **22** · Linhas: **2901**
- Tipos: **27**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **3**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Bundles/InternalBundleLoader.cs` | 132 | InternalBundleLoader, EFikaSprite, EFikaAsset | | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs` | 149 | ConfigurationManagerAttributes | | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs` | 916 | FikaConfig | | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs` | 395 | FikaPlugin, EPingSound, EQuestSharingTypes, ELoadPriority | | |
| `Fika-Plugin/Fika.Core/GlobalUsings.cs` | 5 | — | | |
| `Fika-Plugin/Fika.Core/Main/Custom/ThrottledMono.cs` | 50 | ThrottledMono | | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs` | 337 | EClientType, FikaBackendUtils, FikaCustomRaidSettings | | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs` | 568 | FikaGlobals | | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs` | 171 | FikaModHandler | | |
| `Fika-Plugin/Fika.Core/Modding/Events/AbstractGameCreatedEvent.cs` | 8 | AbstractGameCreatedEvent | | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaEvent.cs` | 5 | FikaEvent | | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaGameCreatedEvent.cs` | 8 | FikaGameCreatedEvent | | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaGameEndedEvent.cs` | 10 | FikaGameEndedEvent | | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaNetworkManagerCreatedEvent.cs` | 8 | FikaNetworkManagerCreatedEvent | | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaNetworkManagerDestroyedEvent.cs` | 8 | FikaNetworkManagerDestroyedEvent | | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaRaidStartedEvent.cs` | 6 | FikaRaidStartedEvent | | |
| `Fika-Plugin/Fika.Core/Modding/Events/GameWorldStartedEvent.cs` | 8 | GameWorldStartedEvent | | |
| `Fika-Plugin/Fika.Core/Modding/Events/PeerConnectedEvent.cs` | 9 | PeerConnectedEvent | | |
| `Fika-Plugin/Fika.Core/Modding/Events/PeerDisconnectedEvent.cs` | 9 | PeerDisconnectedEvent | | |
| `Fika-Plugin/Fika.Core/Modding/FikaEventDispatcher.cs` | 64 | FikaEventDispatcher | | |
| `Fika-Plugin/Fika.Core/TaskExtensions.cs` | 24 | TaskExtensions | | |
| `Fika-Plugin/Properties/AssemblyInfo.cs` | 11 | — | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Bundles/InternalBundleLoader.cs:17` | class | `InternalBundleLoader` | internal |  | |
| `Fika-Plugin/Fika.Core/Bundles/InternalBundleLoader.cs:108` | enum | `EFikaSprite` | public |  | |
| `Fika-Plugin/Fika.Core/Bundles/InternalBundleLoader.cs:118` | enum | `EFikaAsset` | public |  | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:28` | class | `ConfigurationManagerAttributes` | internal sealed |  | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:21` | class | `FikaConfig` | public sealed |  | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:46` | class | `FikaPlugin` | public | BaseUnityPlugin | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:363` | enum | `EPingSound` | public |  | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:378` | enum | `EQuestSharingTypes` | public |  | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:389` | enum | `ELoadPriority` | public |  | |
| `Fika-Plugin/Fika.Core/Main/Custom/ThrottledMono.cs:7` | class | `ThrottledMono` | public abstract | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:18` | enum | `EClientType` | public |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:25` | class | `FikaBackendUtils` | public static |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:311` | class | `FikaCustomRaidSettings` | public |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:24` | class | `FikaGlobals` | public static |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs:23` | class | `FikaModHandler` | public |  | |
| `Fika-Plugin/Fika.Core/Modding/Events/AbstractGameCreatedEvent.cs:5` | class | `AbstractGameCreatedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaEvent.cs:3` | class | `FikaEvent` | public abstract |  | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaGameCreatedEvent.cs:5` | class | `FikaGameCreatedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaGameEndedEvent.cs:5` | class | `FikaGameEndedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaNetworkManagerCreatedEvent.cs:5` | class | `FikaNetworkManagerCreatedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaNetworkManagerDestroyedEvent.cs:5` | class | `FikaNetworkManagerDestroyedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaRaidStartedEvent.cs:3` | class | `FikaRaidStartedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/GameWorldStartedEvent.cs:5` | class | `GameWorldStartedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/PeerConnectedEvent.cs:5` | class | `PeerConnectedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/PeerDisconnectedEvent.cs:5` | class | `PeerDisconnectedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/FikaEventDispatcher.cs:9` | class | `FikaEventDispatcher` | public static |  | |
| `Fika-Plugin/Fika.Core/TaskExtensions.cs:6` | class | `TaskExtensions` | public static |  | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Fika-Plugin/Fika.Core/FikaConfig.cs:142` | `FikaConfig` | `return _config.Bind(section, key, defValue, configDescription);` | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:150` | `FikaConfig` | `return _config.Bind(section, fallback, defValue, configDescription);` | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:162` | `FikaConfig` | `LastVersion = _config.Bind("Hidden", "Last Version", "0",` | |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:40` | `[BepInPlugin("com.fika.core", "Fika.Core", FikaVersion)]` | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:41` | `[BepInProcess("EscapeFromTarkov.exe")]` | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:42` | `[BepInDependency("com.SPT.custom", BepInDependency.DependencyFlags.HardDependency)]` | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:43` | `[BepInDependency("com.SPT.singleplayer", BepInDependency.DependencyFlags.HardDependency)]` | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:44` | `[BepInDependency("com.SPT.core", BepInDependency.DependencyFlags.HardDependency)]` | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:45` | `[BepInDependency("com.SPT.debugging", BepInDependency.DependencyFlags.HardDependency)]` | |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Bundles/InternalBundleLoader.cs:19` | `InternalBundleLoader` | propriedade | `Instance` | public static | |
| `Fika-Plugin/Fika.Core/Bundles/InternalBundleLoader.cs:21` | `InternalBundleLoader` | campo | `_masterBundle` | private | |
| `Fika-Plugin/Fika.Core/Bundles/InternalBundleLoader.cs:23` | `InternalBundleLoader` | construtor | `InternalBundleLoader` |  | |
| `Fika-Plugin/Fika.Core/Bundles/InternalBundleLoader.cs:29` | `InternalBundleLoader` | método | `LoadBundles` | public async | |
| `Fika-Plugin/Fika.Core/Bundles/InternalBundleLoader.cs:66` | `InternalBundleLoader` | método | `GetFikaAsset` | internal | |
| `Fika-Plugin/Fika.Core/Bundles/InternalBundleLoader.cs:94` | `InternalBundleLoader` | método | `GetFikaSprites` | internal | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:33` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:39` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:45` | `ConfigurationManagerAttributes` | campo | `CustomHotkeyDrawer` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:85` | `ConfigurationManagerAttributes` | método | `CustomHotkeyDrawerFunc` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:90` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:95` | `ConfigurationManagerAttributes` | campo | `Category` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:100` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:105` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:111` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:117` | `ConfigurationManagerAttributes` | campo | `Description` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:122` | `ConfigurationManagerAttributes` | campo | `DispName` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:128` | `ConfigurationManagerAttributes` | campo | `Order` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:133` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:138` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:143` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:148` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:23` | `FikaConfig` | campo | `_config` | private readonly | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:28` | `FikaConfig` | propriedade | `LastVersion` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:31` | `FikaConfig` | propriedade | `OfficialVersion` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:32` | `FikaConfig` | propriedade | `DevMode` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:33` | `FikaConfig` | propriedade | `NoAI` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:34` | `FikaConfig` | propriedade | `NoLoot` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:35` | `FikaConfig` | propriedade | `LoadPriority` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:36` | `FikaConfig` | propriedade | `MaxBundleLock` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:39` | `FikaConfig` | propriedade | `UseHeadlessIfAvailable` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:40` | `FikaConfig` | propriedade | `ShowNotifications` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:41` | `FikaConfig` | propriedade | `AutoExtract` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:42` | `FikaConfig` | propriedade | `ShowExtractMessage` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:43` | `FikaConfig` | propriedade | `ExtractKey` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:44` | `FikaConfig` | propriedade | `ShowPlayerList` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:45` | `FikaConfig` | propriedade | `EnableChat` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:46` | `FikaConfig` | propriedade | `ChatKey` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:47` | `FikaConfig` | propriedade | `EnableOnlinePlayers` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:48` | `FikaConfig` | propriedade | `OnlinePlayersScale` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:51` | `FikaConfig` | propriedade | `UseNamePlates` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:52` | `FikaConfig` | propriedade | `HideHealthBar` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:53` | `FikaConfig` | propriedade | `UseHealthNumber` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:54` | `FikaConfig` | propriedade | `UsePlateFactionSide` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:55` | `FikaConfig` | propriedade | `HideNamePlateInOptic` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:56` | `FikaConfig` | propriedade | `NamePlateUseOpticZoom` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:57` | `FikaConfig` | propriedade | `DecreaseOpacityNotLookingAt` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:58` | `FikaConfig` | propriedade | `NamePlateScale` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:59` | `FikaConfig` | propriedade | `OpacityInADS` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:60` | `FikaConfig` | propriedade | `MaxDistanceToShow` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:61` | `FikaConfig` | propriedade | `MinimumOpacity` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:62` | `FikaConfig` | propriedade | `ShowEffects` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:63` | `FikaConfig` | propriedade | `UseOcclusion` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:64` | `FikaConfig` | propriedade | `FullHealthColor` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:65` | `FikaConfig` | propriedade | `LowHealthColor` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:66` | `FikaConfig` | propriedade | `NamePlateTextColor` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:67` | `FikaConfig` | propriedade | `ShowBrokenLimbs` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:70` | `FikaConfig` | propriedade | `QuestTypesToShareAndReceive` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:71` | `FikaConfig` | propriedade | `QuestSharingNotifications` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:72` | `FikaConfig` | propriedade | `EasyKillConditions` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:73` | `FikaConfig` | propriedade | `SharedKillExperience` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:74` | `FikaConfig` | propriedade | `SharedBossExperience` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:77` | `FikaConfig` | propriedade | `UsePingSystem` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:78` | `FikaConfig` | propriedade | `PingButton` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:79` | `FikaConfig` | propriedade | `PingColor` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:80` | `FikaConfig` | propriedade | `PingSize` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:81` | `FikaConfig` | propriedade | `PingTime` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:82` | `FikaConfig` | propriedade | `PlayPingAnimation` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:83` | `FikaConfig` | propriedade | `ShowPingDuringOptics` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:84` | `FikaConfig` | propriedade | `PingUseOpticZoom` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:85` | `FikaConfig` | propriedade | `PingScaleWithDistance` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:86` | `FikaConfig` | propriedade | `PingMinimumOpacity` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:87` | `FikaConfig` | propriedade | `ShowPingRange` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:88` | `FikaConfig` | propriedade | `PingSound` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:91` | `FikaConfig` | propriedade | `GiveUpKey` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:94` | `FikaConfig` | propriedade | `FreeCamButton` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:95` | `FikaConfig` | propriedade | `AZERTYMode` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:96` | `FikaConfig` | propriedade | `DroneMode` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:97` | `FikaConfig` | propriedade | `KeybindOverlay` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:100` | `FikaConfig` | propriedade | `ForceIP` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:101` | `FikaConfig` | propriedade | `ForceBindIP` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:102` | `FikaConfig` | propriedade | `UDPPort` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:103` | `FikaConfig` | propriedade | `UseUPnP` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:104` | `FikaConfig` | propriedade | `UseNATPunching` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:105` | `FikaConfig` | propriedade | `ConnectionTimeout` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:106` | `FikaConfig` | propriedade | `SendRate` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:107` | `FikaConfig` | propriedade | `UseFikaNATPunchServer` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:108` | `FikaConfig` | propriedade | `AllowVOIP` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:111` | `FikaConfig` | propriedade | `DisableBotMetabolism` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:112` | `FikaConfig` | propriedade | `StrictInventorySync` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:116` | `FikaConfig` | propriedade | `UseBTR` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:117` | `FikaConfig` | propriedade | `FriendlyFire` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:118` | `FikaConfig` | propriedade | `DynamicVExfils` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:119` | `FikaConfig` | propriedade | `AllowFreeCam` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:120` | `FikaConfig` | propriedade | `AllowSpectateFreeCam` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:121` | `FikaConfig` | propriedade | `AllowItemSending` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:122` | `FikaConfig` | propriedade | `BlacklistedItems` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:123` | `FikaConfig` | propriedade | `ForceSaveOnDeath` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:124` | `FikaConfig` | propriedade | `UseInertia` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:125` | `FikaConfig` | propriedade | `SharedQuestProgression` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:126` | `FikaConfig` | propriedade | `CanEditRaidSettings` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:127` | `FikaConfig` | propriedade | `EnableTransits` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:128` | `FikaConfig` | propriedade | `AnyoneCanStartRaid` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:129` | `FikaConfig` | propriedade | `AllowNamePlates` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:130` | `FikaConfig` | propriedade | `RandomLabyrinthSpawns` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:131` | `FikaConfig` | propriedade | `PMCFoundInRaid` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:132` | `FikaConfig` | propriedade | `AllowSpectateBots` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:133` | `FikaConfig` | propriedade | `InstantLoad` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:134` | `FikaConfig` | propriedade | `FastLoad` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:135` | `FikaConfig` | propriedade | `ReviveConfig` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:138` | `FikaConfig` | método | `SetupSetting` | private | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:154` | `FikaConfig` | método | `SetupConfig` | public | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:179` | `FikaConfig` | campo | `advancedDefaultHeader` | const | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:242` | `FikaConfig` | campo | `coopDefaultHeader` | const | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:337` | `FikaConfig` | campo | `coopDefaultNamePlatesHeader` | const | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:501` | `FikaConfig` | campo | `coopDefaultQuestSharingHeader` | const | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:557` | `FikaConfig` | campo | `coopDefaultPingingHeader` | const | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:675` | `FikaConfig` | campo | `coopDefaultRevivalHeader` | const | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:689` | `FikaConfig` | campo | `coopDefaultDebugHeader` | const | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:730` | `FikaConfig` | campo | `networkDefaultHeader` | const | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:852` | `FikaConfig` | método | `SetupConfigEventHandlers` | private | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:857` | `FikaConfig` | método | `OfficialVersion_SettingChanged` | private | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:862` | `FikaConfig` | método | `CleanConfigString` | private | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:883` | `FikaConfig` | método | `GetClientConfig` | internal | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:48` | `FikaPlugin` | campo | `FikaVersion` | public const | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:49` | `FikaPlugin` | campo | `FikaNATPunchMasterServer` | public const | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:50` | `FikaPlugin` | campo | `FikaNATPunchMasterPort` | public const | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:52` | `FikaPlugin` | propriedade | `Instance` | public static | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:53` | `FikaPlugin` | propriedade | `EFTVersionMajor` | public static | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:61` | `FikaPlugin` | propriedade | `LocalesLoaded` | public | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:62` | `FikaPlugin` | propriedade | `BotDifficulties` | public | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:63` | `FikaPlugin` | campo | `ModHandler` | public | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:64` | `FikaPlugin` | propriedade | `LocalIPs` | public | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:65` | `FikaPlugin` | propriedade | `WanIP` | public | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:66` | `FikaPlugin` | propriedade | `Settings` | public | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:67` | `FikaPlugin` | propriedade | `GameUi` | public | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:69` | `FikaPlugin` | propriedade | `Crc32` | internal static | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:70` | `FikaPlugin` | propriedade | `BundleLoaderPlugin` | internal | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:71` | `FikaPlugin` | propriedade | `NotificationManager` | internal | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:74` | `FikaPlugin` | campo | `_requiredServerVersion` | private static readonly | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:76` | `FikaPlugin` | campo | `_patchManager` | private | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:77` | `FikaPlugin` | campo | `_tarkovApp` | private | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:79` | `FikaPlugin` | propriedade | `HeadlessRequesterWebSocket` | public static | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:81` | `FikaPlugin` | campo | `RespectedPlayersList` | public static | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:98` | `FikaPlugin` | campo | `DevelopersList` | public static | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:111` | `FikaPlugin` | campo | `NatPunchServerEnable` | public | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:112` | `FikaPlugin` | campo | `NatPunchServerIP` | public | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:113` | `FikaPlugin` | campo | `NatPunchServerPort` | public | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:114` | `FikaPlugin` | campo | `NatPunchServerNatIntroduceAmount` | public | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:117` | `FikaPlugin` | método | `Awake` | protected | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:157` | `FikaPlugin` | método | `Start` | protected | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:166` | `FikaPlugin` | método | `GetTarkovApp` | private async | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:177` | `FikaPlugin` | método | `EnableModulePatches` | private | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:183` | `FikaPlugin` | método | `VerifyServerVersion` | private | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:206` | `FikaPlugin` | método | `ShowServerCheckFailMessage` | private | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:220` | `FikaPlugin` | método | `RunChecks` | private async | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:245` | `FikaPlugin` | método | `GetClientConfig` | private | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:250` | `FikaPlugin` | método | `GetNatPunchServerConfig` | private | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:268` | `FikaPlugin` | método | `WaitForLocales` | public async | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:285` | `FikaPlugin` | método | `GetLocalAddresses` | internal | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:352` | `FikaPlugin` | método | `DisableSPTPatches` | private | |
| `Fika-Plugin/Fika.Core/Main/Custom/ThrottledMono.cs:13` | `ThrottledMono` | propriedade | `UpdateRate` | public abstract | |
| `Fika-Plugin/Fika.Core/Main/Custom/ThrottledMono.cs:15` | `ThrottledMono` | campo | `_secondsPerTick` | private | |
| `Fika-Plugin/Fika.Core/Main/Custom/ThrottledMono.cs:16` | `ThrottledMono` | campo | `_tickTimer` | private | |
| `Fika-Plugin/Fika.Core/Main/Custom/ThrottledMono.cs:26` | `ThrottledMono` | método | `Awake` | protected virtual | |
| `Fika-Plugin/Fika.Core/Main/Custom/ThrottledMono.cs:35` | `ThrottledMono` | método | `Update` | private | |
| `Fika-Plugin/Fika.Core/Main/Custom/ThrottledMono.cs:49` | `ThrottledMono` | método | `Tick` | public abstract | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:46` | `FikaBackendUtils` | propriedade | `PMCName` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:50` | `FikaBackendUtils` | propriedade | `IsScav` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:51` | `FikaBackendUtils` | propriedade | `ClientType` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:59` | `FikaBackendUtils` | propriedade | `IsHeadless` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:63` | `FikaBackendUtils` | propriedade | `IsReconnect` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:67` | `FikaBackendUtils` | propriedade | `IsHeadlessGame` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:71` | `FikaBackendUtils` | propriedade | `IsHeadlessRequester` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:75` | `FikaBackendUtils` | propriedade | `IsTransit` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:79` | `FikaBackendUtils` | propriedade | `IsSpectator` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:83` | `FikaBackendUtils` | propriedade | `IsHostNatPunch` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:84` | `FikaBackendUtils` | propriedade | `RemoteEndPoint` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:85` | `FikaBackendUtils` | propriedade | `LocalPort` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:86` | `FikaBackendUtils` | propriedade | `HostLocationId` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:87` | `FikaBackendUtils` | propriedade | `CachedRaidSettings` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:88` | `FikaBackendUtils` | propriedade | `GroupPlayers` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:89` | `FikaBackendUtils` | propriedade | `CustomRaidSettings` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:91` | `FikaBackendUtils` | campo | `RequestFikaWorld` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:92` | `FikaBackendUtils` | campo | `ReconnectPosition` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:93` | `FikaBackendUtils` | campo | `ReconnectRotation` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:95` | `FikaBackendUtils` | propriedade | `MatchMakerAcceptScreenInstance` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:96` | `FikaBackendUtils` | propriedade | `PlayersRaidReadyPanel` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:97` | `FikaBackendUtils` | propriedade | `MatchMakerGroupPreview` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:99` | `FikaBackendUtils` | campo | `_profile` | private static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:101` | `FikaBackendUtils` | método | `CleanUpVariables` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:154` | `FikaBackendUtils` | propriedade | `GroupId` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:155` | `FikaBackendUtils` | propriedade | `RaidCode` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:159` | `FikaBackendUtils` | propriedade | `ServerGuid` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:178` | `FikaBackendUtils` | campo | `_transitData` | private static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:180` | `FikaBackendUtils` | método | `ResetTransitData` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:185` | `FikaBackendUtils` | método | `JoinMatch` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:216` | `FikaBackendUtils` | método | `CreateMatch` | public static async | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:234` | `FikaBackendUtils` | método | `GenerateRaidCode` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:248` | `FikaBackendUtils` | método | `AddPartyMembers` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:314` | `FikaCustomRaidSettings` | propriedade | `UseCustomWeather` | public | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:317` | `FikaCustomRaidSettings` | propriedade | `DisableOverload` | public | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:320` | `FikaCustomRaidSettings` | propriedade | `DisableLegStamina` | public | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:323` | `FikaCustomRaidSettings` | propriedade | `DisableArmStamina` | public | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:325` | `FikaCustomRaidSettings` | método | `ToString` | public override | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:330` | `FikaCustomRaidSettings` | método | `Reset` | public | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:26` | `FikaGlobals` | campo | `TransitTraderId` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:27` | `FikaGlobals` | campo | `TransitTraderName` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:28` | `FikaGlobals` | campo | `DefaultTransitId` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:29` | `FikaGlobals` | campo | `FikaGroupId` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:31` | `FikaGlobals` | campo | `PingMask` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:36` | `FikaGlobals` | propriedade | `EmptyCallbackDelegate` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:40` | `FikaGlobals` | propriedade | `EmptyActionDelegate` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:42` | `FikaGlobals` | campo | `PingRange` | public const | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:44` | `FikaGlobals` | campo | `_logger` | private static readonly | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:46` | `FikaGlobals` | campo | `BlockedInteractions` | internal static readonly | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:53` | `FikaGlobals` | campo | `WeaponSlots` | internal static readonly | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:82` | `FikaGlobals` | campo | `_inputTree` | private static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:115` | `FikaGlobals` | campo | `_voipHandler` | private static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:117` | `FikaGlobals` | método | `GetOtherPlayerSensitivity` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:122` | `FikaGlobals` | método | `GetLocalPlayerSensitivity` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:127` | `FikaGlobals` | método | `GetLocalPlayerAimingSensitivity` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:132` | `FikaGlobals` | método | `GetApplicationTime` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:137` | `FikaGlobals` | método | `LampControllerNetIdNot0` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:142` | `FikaGlobals` | método | `LampControllerGetNetId` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:147` | `FikaGlobals` | método | `WindowBreakerAvailableToSync` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:152` | `FikaGlobals` | método | `GetLootItemPositionItem` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:157` | `FikaGlobals` | método | `GetBodyPartFromCollider` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:162` | `FikaGlobals` | método | `FormatFileSize` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:164` | `FikaGlobals` | campo | `unit` | const | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:171` | `FikaGlobals` | método | `SpawnItemInWorld` | internal static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:176` | `FikaGlobals` | método | `SpawnItemRoutine` | private static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:208` | `FikaGlobals` | método | `SetProfileNickname` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:218` | `FikaGlobals` | método | `IsPlayerProfile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:227` | `FikaGlobals` | método | `GetSession` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:243` | `FikaGlobals` | método | `GetProfile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:265` | `FikaGlobals` | método | `GetLiteProfile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:282` | `FikaGlobals` | método | `GetFirearmLightStates` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:292` | `FikaGlobals` | método | `GetContainedItem` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:302` | `FikaGlobals` | método | `GetFirearmLightStatesFromComponent` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:317` | `FikaGlobals` | método | `IsGroupMember` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:326` | `FikaGlobals` | método | `ClearDelegates` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:345` | `FikaGlobals` | método | `ClearDelegates` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:365` | `FikaGlobals` | método | `ClearDelegates` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:381` | `FikaGlobals` | método | `LogInfo` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:391` | `FikaGlobals` | método | `LogWarning` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:401` | `FikaGlobals` | método | `LogError` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:411` | `FikaGlobals` | método | `LogError` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:416` | `FikaGlobals` | método | `LogFatal` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:426` | `FikaGlobals` | método | `ToNumber` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:437` | `FikaGlobals` | método | `EmptyAction` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:442` | `FikaGlobals` | método | `EmptyCallback` | private static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:452` | `FikaGlobals` | método | `ToLoadPriorty` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:469` | `FikaGlobals` | método | `MigrateLabels` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:490` | `FikaGlobals` | método | `AreModifiersPressed` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:511` | `FikaGlobals` | método | `CreateGetter` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:538` | `FikaGlobals` | método | `CreateSetter` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:564` | `FikaGlobals` | método | `IsMisfire` | public static | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs:25` | `FikaModHandler` | campo | `_logger` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs:27` | `FikaModHandler` | campo | `QuestingBotsLoaded` | public | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs:28` | `FikaModHandler` | campo | `SAINLoaded` | public | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs:29` | `FikaModHandler` | campo | `UIFixesLoaded` | public | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs:31` | `FikaModHandler` | propriedade | `SPTCoreVersion` | public | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs:33` | `FikaModHandler` | construtor | `FikaModHandler` |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs:39` | `FikaModHandler` | método | `VerifyMods` | public async | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs:107` | `FikaModHandler` | método | `HandleModSpecificPatches` | private | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs:119` | `FikaModHandler` | método | `InformInstallationError` | private async | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs:129` | `FikaModHandler` | método | `ShowModErrorMessage` | private | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs:131` | `FikaModHandler` | campo | `message` | const | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs:150` | `FikaModHandler` | método | `CheckSpecialMods` | private | |
| `Fika-Plugin/Fika.Core/Modding/Events/AbstractGameCreatedEvent.cs:7` | `AbstractGameCreatedEvent` | propriedade | `Game` | public | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaGameCreatedEvent.cs:7` | `FikaGameCreatedEvent` | propriedade | `Game` | public | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaGameEndedEvent.cs:7` | `FikaGameEndedEvent` | propriedade | `IsServer` | public | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaGameEndedEvent.cs:8` | `FikaGameEndedEvent` | propriedade | `ExitStatus` | public | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaGameEndedEvent.cs:9` | `FikaGameEndedEvent` | propriedade | `ExitName` | public | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaNetworkManagerCreatedEvent.cs:7` | `FikaNetworkManagerCreatedEvent` | propriedade | `Manager` | public | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaNetworkManagerDestroyedEvent.cs:7` | `FikaNetworkManagerDestroyedEvent` | propriedade | `Manager` | public | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaRaidStartedEvent.cs:5` | `FikaRaidStartedEvent` | campo | `IsServer` | public | |
| `Fika-Plugin/Fika.Core/Modding/Events/GameWorldStartedEvent.cs:7` | `GameWorldStartedEvent` | propriedade | `GameWorld` | public | |
| `Fika-Plugin/Fika.Core/Modding/Events/PeerConnectedEvent.cs:7` | `PeerConnectedEvent` | propriedade | `Peer` | public | |
| `Fika-Plugin/Fika.Core/Modding/Events/PeerConnectedEvent.cs:8` | `PeerConnectedEvent` | propriedade | `NetworkManager` | public | |
| `Fika-Plugin/Fika.Core/Modding/Events/PeerDisconnectedEvent.cs:7` | `PeerDisconnectedEvent` | propriedade | `Peer` | public | |
| `Fika-Plugin/Fika.Core/Modding/Events/PeerDisconnectedEvent.cs:8` | `PeerDisconnectedEvent` | propriedade | `NetworkManager` | public | |
| `Fika-Plugin/Fika.Core/Modding/FikaEventDispatcher.cs:15` | `FikaEventDispatcher` | método | `FikaEventHandler` | public | |
| `Fika-Plugin/Fika.Core/Modding/FikaEventDispatcher.cs:21` | `FikaEventDispatcher` | campo | `OnFikaEvent` | public static | |
| `Fika-Plugin/Fika.Core/Modding/FikaEventDispatcher.cs:28` | `FikaEventDispatcher` | método | `DispatchEvent` | public static | |
| `Fika-Plugin/Fika.Core/Modding/FikaEventDispatcher.cs:38` | `FikaEventDispatcher` | método | `SubscribeEvent` | public static | |
| `Fika-Plugin/Fika.Core/Modding/FikaEventDispatcher.cs:54` | `FikaEventDispatcher` | método | `UnsubscribeEvent` | public static | |
| `Fika-Plugin/Fika.Core/TaskExtensions.cs:13` | `TaskExtensions` | método | `Forget` | public static async | |
