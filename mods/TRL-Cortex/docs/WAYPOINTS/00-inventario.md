# Inventário — Waypoints 1.8.2

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/references/SPT-Waypoints-1.8.2`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **15** · Linhas: **1340**
- Tipos: **18**
- Ocorrências de patch (atributos + alvos): **19**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **7**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `ConfigurationManagerAttributes.cs` | 149 | ConfigurationManagerAttributes | | |
| `WaypointsPlugin.cs` | 106 | WaypointsPlugin, PerfTimingPatch | | |
| `Components/BotZoneDebugComponent.cs` | 146 | BotZoneDebugComponent | | |
| `Components/NavMeshDebugComponent.cs` | 105 | NavMeshDebugComponent | | |
| `Helpers/DependencyChecker.cs` | 113 | DependencyChecker, ConfigurationManagerAttributes | | |
| `Helpers/GameObjectHelper.cs` | 18 | GameObjectHelper | | |
| `Helpers/Settings.cs` | 107 | Settings | | |
| `Patches/DebugPatch.cs` | 22 | DebugPatch | | |
| `Patches/DoorLinkPatch.cs` | 183 | DoorLinkPatch | | |
| `Patches/DoorLinkStateChangePatch.cs` | 35 | DoorLinkStateChangePatch | | |
| `Patches/ExfilDoorBlockerPatch.cs` | 57 | ExfilDoorBlockerPatch | | |
| `Patches/FindPathPatch.cs` | 33 | FindPathPatch | | |
| `Patches/SwitchDoorBlockerPatch.cs` | 55 | SwitchDoorBlockerPatch | | |
| `Patches/WaypointPatch.cs` | 93 | WaypointPatch | | |
| `VersionChecker/TarkovVersion.cs` | 118 | TarkovVersion, ConfigurationManagerAttributes | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `ConfigurationManagerAttributes.cs:28` | class | `ConfigurationManagerAttributes` | internal sealed |  | |
| `WaypointsPlugin.cs:19` | class | `WaypointsPlugin` | public | BaseUnityPlugin | |
| `WaypointsPlugin.cs:60` | class | `PerfTimingPatch` | public |  | |
| `Components/BotZoneDebugComponent.cs:12` | class | `BotZoneDebugComponent` | internal | MonoBehaviour, IDisposable | |
| `Components/NavMeshDebugComponent.cs:14` | class | `NavMeshDebugComponent` | internal | MonoBehaviour, IDisposable | |
| `Helpers/DependencyChecker.cs:10` | class | `DependencyChecker` | internal |  | |
| `Helpers/DependencyChecker.cs:93` | class | `ConfigurationManagerAttributes` | internal sealed |  | |
| `Helpers/GameObjectHelper.cs:5` | class | `GameObjectHelper` | public |  | |
| `Helpers/Settings.cs:8` | class | `Settings` | internal |  | |
| `Patches/DebugPatch.cs:8` | class | `DebugPatch` | public | ModulePatch | |
| `Patches/DoorLinkPatch.cs:12` | class | `DoorLinkPatch` | internal | ModulePatch | |
| `Patches/DoorLinkStateChangePatch.cs:8` | class | `DoorLinkStateChangePatch` | internal | ModulePatch | |
| `Patches/ExfilDoorBlockerPatch.cs:12` | class | `ExfilDoorBlockerPatch` | internal | ModulePatch | |
| `Patches/FindPathPatch.cs:8` | class | `FindPathPatch` | internal | ModulePatch | |
| `Patches/SwitchDoorBlockerPatch.cs:11` | class | `SwitchDoorBlockerPatch` | internal | ModulePatch | |
| `Patches/WaypointPatch.cs:13` | class | `WaypointPatch` | public | ModulePatch | |
| `VersionChecker/TarkovVersion.cs:16` | class | `TarkovVersion` | public | Attribute | |
| `VersionChecker/TarkovVersion.cs:98` | class | `ConfigurationManagerAttributes` | internal sealed |  | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `WaypointsPlugin.cs:84` | `PerfTimingPatch` | alvo | `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.method_10))` | |
| `WaypointsPlugin.cs:85` | `PerfTimingPatch` | alvo | `typeof(PerfTimingPatch).GetMethod("PatchPrefix"))` | |
| `WaypointsPlugin.cs:86` | `PerfTimingPatch` | alvo | `typeof(PerfTimingPatch).GetMethod("PatchPostfix"))` | |
| `WaypointsPlugin.cs:91` | `PerfTimingPatch` | atributo | `[PatchPrefix]` | |
| `WaypointsPlugin.cs:98` | `PerfTimingPatch` | atributo | `[PatchPostfix]` | |
| `Patches/DebugPatch.cs:12` | `DebugPatch` | alvo | `typeof(GameWorld).GetMethod(nameof(GameWorld.OnGameStarted))` | |
| `Patches/DebugPatch.cs:15` | `DebugPatch` | atributo | `[PatchPrefix]` | |
| `Patches/DoorLinkPatch.cs:16` | `DoorLinkPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.Init))` | |
| `Patches/DoorLinkPatch.cs:19` | `DoorLinkPatch` | atributo | `[PatchPostfix]` | |
| `Patches/DoorLinkStateChangePatch.cs:12` | `DoorLinkStateChangePatch` | alvo | `AccessTools.FirstMethod(typeof(NavMeshDoorLink), method =>` | |
| `Patches/DoorLinkStateChangePatch.cs:18` | `DoorLinkStateChangePatch` | atributo | `[PatchPrefix]` | |
| `Patches/ExfilDoorBlockerPatch.cs:16` | `ExfilDoorBlockerPatch` | alvo | `typeof(GameWorld).GetMethod(nameof(GameWorld.OnGameStarted))` | |
| `Patches/ExfilDoorBlockerPatch.cs:19` | `ExfilDoorBlockerPatch` | atributo | `[PatchPrefix]` | |
| `Patches/FindPathPatch.cs:12` | `FindPathPatch` | alvo | `typeof(BotPathFinderClass).GetMethod(nameof(BotPathFinderClass.FindPath))` | |
| `Patches/FindPathPatch.cs:15` | `FindPathPatch` | atributo | `[PatchPrefix]` | |
| `Patches/SwitchDoorBlockerPatch.cs:15` | `SwitchDoorBlockerPatch` | alvo | `typeof(GameWorld).GetMethod(nameof(GameWorld.OnGameStarted))` | |
| `Patches/SwitchDoorBlockerPatch.cs:18` | `SwitchDoorBlockerPatch` | atributo | `[PatchPrefix]` | |
| `Patches/WaypointPatch.cs:17` | `WaypointPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.Init))` | |
| `Patches/WaypointPatch.cs:23` | `WaypointPatch` | atributo | `[PatchPrefix]` | |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Helpers/DependencyChecker.cs:52` | `DependencyChecker` | `Config.Bind("", "MissingDeps", "", new ConfigDescription(` | |
| `Helpers/Settings.cs:24` | `Settings` | `EnableCustomNavmesh = Config.Bind(` | |
| `Helpers/Settings.cs:31` | `Settings` | `DebugEnabled = Config.Bind(` | |
| `Helpers/Settings.cs:38` | `Settings` | `ShowNavMesh = Config.Bind(` | |
| `Helpers/Settings.cs:45` | `Settings` | `NavMeshOffset = Config.Bind(` | |
| `Helpers/Settings.cs:55` | `Settings` | `ExportNavMesh = Config.Bind(` | |
| `VersionChecker/TarkovVersion.cs:58` | `TarkovVersion` | `Config.Bind("", "TarkovVersion", "", new ConfigDescription(` | |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `WaypointsPlugin.cs:17` | `[BepInPlugin("xyz.drakia.waypoints", "DrakiaXYZ-Waypoints", "1.8.2")]` | |
| `WaypointsPlugin.cs:18` | `[BepInDependency("com.SPT.core", "4.0.0")]` | |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `ConfigurationManagerAttributes.cs:33` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | |
| `ConfigurationManagerAttributes.cs:39` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | |
| `ConfigurationManagerAttributes.cs:45` | `ConfigurationManagerAttributes` | campo | `CustomHotkeyDrawer` | public | |
| `ConfigurationManagerAttributes.cs:85` | `ConfigurationManagerAttributes` | método | `CustomHotkeyDrawerFunc` | public | |
| `ConfigurationManagerAttributes.cs:90` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | |
| `ConfigurationManagerAttributes.cs:95` | `ConfigurationManagerAttributes` | campo | `Category` | public | |
| `ConfigurationManagerAttributes.cs:100` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | |
| `ConfigurationManagerAttributes.cs:105` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | |
| `ConfigurationManagerAttributes.cs:111` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | |
| `ConfigurationManagerAttributes.cs:117` | `ConfigurationManagerAttributes` | campo | `Description` | public | |
| `ConfigurationManagerAttributes.cs:122` | `ConfigurationManagerAttributes` | campo | `DispName` | public | |
| `ConfigurationManagerAttributes.cs:128` | `ConfigurationManagerAttributes` | campo | `Order` | public | |
| `ConfigurationManagerAttributes.cs:133` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | |
| `ConfigurationManagerAttributes.cs:138` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | |
| `ConfigurationManagerAttributes.cs:143` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | |
| `ConfigurationManagerAttributes.cs:148` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | |
| `WaypointsPlugin.cs:21` | `WaypointsPlugin` | campo | `PluginFolder` | public static | |
| `WaypointsPlugin.cs:22` | `WaypointsPlugin` | campo | `MeshFolder` | public static | |
| `WaypointsPlugin.cs:23` | `WaypointsPlugin` | campo | `PointsFolder` | public static | |
| `WaypointsPlugin.cs:24` | `WaypointsPlugin` | campo | `NavMeshFolder` | public static | |
| `WaypointsPlugin.cs:26` | `WaypointsPlugin` | método | `Awake` | public | |
| `WaypointsPlugin.cs:62` | `PerfTimingPatch` | campo | `Logger` | protected static | |
| `WaypointsPlugin.cs:64` | `PerfTimingPatch` | método | `Enable` | public | |
| `WaypointsPlugin.cs:92` | `PerfTimingPatch` | método | `PatchPrefix` | public static | |
| `WaypointsPlugin.cs:99` | `PerfTimingPatch` | método | `PatchPostfix` | public static | |
| `Components/BotZoneDebugComponent.cs:14` | `BotZoneDebugComponent` | campo | `gameObjects` | private static | |
| `Components/BotZoneDebugComponent.cs:16` | `BotZoneDebugComponent` | campo | `spawnPoints` | private | |
| `Components/BotZoneDebugComponent.cs:17` | `BotZoneDebugComponent` | campo | `botZones` | private | |
| `Components/BotZoneDebugComponent.cs:19` | `BotZoneDebugComponent` | método | `Awake` | public | |
| `Components/BotZoneDebugComponent.cs:31` | `BotZoneDebugComponent` | método | `Dispose` | public | |
| `Components/BotZoneDebugComponent.cs:40` | `BotZoneDebugComponent` | método | `createSpawnPointObjects` | private | |
| `Components/BotZoneDebugComponent.cs:59` | `BotZoneDebugComponent` | método | `createBotZoneObjects` | private | |
| `Components/BotZoneDebugComponent.cs:115` | `BotZoneDebugComponent` | método | `CachePoints` | private | |
| `Components/BotZoneDebugComponent.cs:128` | `BotZoneDebugComponent` | método | `Enable` | public static | |
| `Components/BotZoneDebugComponent.cs:137` | `BotZoneDebugComponent` | método | `Disable` | public static | |
| `Components/NavMeshDebugComponent.cs:16` | `NavMeshDebugComponent` | campo | `meshData` | private | |
| `Components/NavMeshDebugComponent.cs:17` | `NavMeshDebugComponent` | campo | `gameObjects` | private static | |
| `Components/NavMeshDebugComponent.cs:19` | `NavMeshDebugComponent` | método | `Dispose` | public | |
| `Components/NavMeshDebugComponent.cs:26` | `NavMeshDebugComponent` | método | `Awake` | public | |
| `Components/NavMeshDebugComponent.cs:87` | `NavMeshDebugComponent` | método | `Enable` | public static | |
| `Components/NavMeshDebugComponent.cs:96` | `NavMeshDebugComponent` | método | `Disable` | public static | |
| `Helpers/DependencyChecker.cs:21` | `DependencyChecker` | método | `ValidateDependencies` | public static | |
| `Helpers/DependencyChecker.cs:71` | `DependencyChecker` | método | `ErrorLabelDrawer` | static | |
| `Helpers/DependencyChecker.cs:95` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | |
| `Helpers/DependencyChecker.cs:96` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | |
| `Helpers/DependencyChecker.cs:97` | `ConfigurationManagerAttributes` | campo | `CustomHotkeyDrawer` | public | |
| `Helpers/DependencyChecker.cs:98` | `ConfigurationManagerAttributes` | método | `CustomHotkeyDrawerFunc` | public | |
| `Helpers/DependencyChecker.cs:99` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | |
| `Helpers/DependencyChecker.cs:100` | `ConfigurationManagerAttributes` | campo | `Category` | public | |
| `Helpers/DependencyChecker.cs:101` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | |
| `Helpers/DependencyChecker.cs:102` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | |
| `Helpers/DependencyChecker.cs:103` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | |
| `Helpers/DependencyChecker.cs:104` | `ConfigurationManagerAttributes` | campo | `Description` | public | |
| `Helpers/DependencyChecker.cs:105` | `ConfigurationManagerAttributes` | campo | `DispName` | public | |
| `Helpers/DependencyChecker.cs:106` | `ConfigurationManagerAttributes` | campo | `Order` | public | |
| `Helpers/DependencyChecker.cs:107` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | |
| `Helpers/DependencyChecker.cs:108` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | |
| `Helpers/DependencyChecker.cs:109` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | |
| `Helpers/DependencyChecker.cs:110` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | |
| `Helpers/GameObjectHelper.cs:7` | `GameObjectHelper` | método | `drawSphere` | public static | |
| `Helpers/Settings.cs:10` | `Settings` | campo | `GeneralSectionTitle` | private const | |
| `Helpers/Settings.cs:11` | `Settings` | campo | `DebugSectionTitle` | private const | |
| `Helpers/Settings.cs:12` | `Settings` | campo | `ExportSectionTitle` | private const | |
| `Helpers/Settings.cs:14` | `Settings` | campo | `EnableCustomNavmesh` | public static | |
| `Helpers/Settings.cs:16` | `Settings` | campo | `DebugEnabled` | public static | |
| `Helpers/Settings.cs:17` | `Settings` | campo | `ShowNavMesh` | public static | |
| `Helpers/Settings.cs:18` | `Settings` | campo | `NavMeshOffset` | public static | |
| `Helpers/Settings.cs:20` | `Settings` | campo | `ExportNavMesh` | public static | |
| `Helpers/Settings.cs:22` | `Settings` | método | `Init` | public static | |
| `Helpers/Settings.cs:62` | `Settings` | método | `DebugEnabled_SettingChanged` | private static | |
| `Helpers/Settings.cs:80` | `Settings` | método | `ShowNavMesh_SettingChanged` | private static | |
| `Helpers/Settings.cs:98` | `Settings` | método | `NavMeshOffset_SettingChanged` | private static | |
| `Patches/DebugPatch.cs:10` | `DebugPatch` | método | `GetTargetMethod` | protected override | |
| `Patches/DebugPatch.cs:16` | `DebugPatch` | método | `PatchPrefix` | public static | |
| `Patches/DoorLinkPatch.cs:14` | `DoorLinkPatch` | método | `GetTargetMethod` | protected override | |
| `Patches/DoorLinkPatch.cs:20` | `DoorLinkPatch` | método | `PatchPostfix` | public static | |
| `Patches/DoorLinkPatch.cs:97` | `DoorLinkPatch` | método | `AddToCells` | private static | |
| `Patches/DoorLinkPatch.cs:129` | `DoorLinkPatch` | método | `IsValidDoor` | private static | |
| `Patches/DoorLinkPatch.cs:154` | `DoorLinkPatch` | método | `GetCellX` | private static | |
| `Patches/DoorLinkPatch.cs:159` | `DoorLinkPatch` | método | `GetCellY` | private static | |
| `Patches/DoorLinkPatch.cs:164` | `DoorLinkPatch` | método | `GetCellZ` | private static | |
| `Patches/DoorLinkPatch.cs:169` | `DoorLinkPatch` | método | `IsOutsideCells` | private static | |
| `Patches/DoorLinkStateChangePatch.cs:10` | `DoorLinkStateChangePatch` | método | `GetTargetMethod` | protected override | |
| `Patches/DoorLinkStateChangePatch.cs:19` | `DoorLinkStateChangePatch` | método | `PatchPrefix` | public static | |
| `Patches/ExfilDoorBlockerPatch.cs:14` | `ExfilDoorBlockerPatch` | método | `GetTargetMethod` | protected override | |
| `Patches/ExfilDoorBlockerPatch.cs:20` | `ExfilDoorBlockerPatch` | método | `PatchPrefix` | public static | |
| `Patches/FindPathPatch.cs:10` | `FindPathPatch` | método | `GetTargetMethod` | protected override | |
| `Patches/FindPathPatch.cs:16` | `FindPathPatch` | método | `PatchPrefix` | public static | |
| `Patches/SwitchDoorBlockerPatch.cs:13` | `SwitchDoorBlockerPatch` | método | `GetTargetMethod` | protected override | |
| `Patches/SwitchDoorBlockerPatch.cs:19` | `SwitchDoorBlockerPatch` | método | `PatchPrefix` | public static | |
| `Patches/WaypointPatch.cs:15` | `WaypointPatch` | método | `GetTargetMethod` | protected override | |
| `Patches/WaypointPatch.cs:24` | `WaypointPatch` | método | `PatchPrefix` | private static | |
| `Patches/WaypointPatch.cs:39` | `WaypointPatch` | método | `InjectNavmesh` | private static | |
| `VersionChecker/TarkovVersion.cs:18` | `TarkovVersion` | campo | `version` | private | |
| `VersionChecker/TarkovVersion.cs:19` | `TarkovVersion` | construtor | `TarkovVersion` |  | |
| `VersionChecker/TarkovVersion.cs:20` | `TarkovVersion` | construtor | `TarkovVersion` |  | |
| `VersionChecker/TarkovVersion.cs:45` | `TarkovVersion` | método | `CheckEftVersion` | public static | |
| `VersionChecker/TarkovVersion.cs:76` | `TarkovVersion` | método | `ErrorLabelDrawer` | static | |
| `VersionChecker/TarkovVersion.cs:100` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | |
| `VersionChecker/TarkovVersion.cs:101` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | |
| `VersionChecker/TarkovVersion.cs:102` | `ConfigurationManagerAttributes` | campo | `CustomHotkeyDrawer` | public | |
| `VersionChecker/TarkovVersion.cs:103` | `ConfigurationManagerAttributes` | método | `CustomHotkeyDrawerFunc` | public | |
| `VersionChecker/TarkovVersion.cs:104` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | |
| `VersionChecker/TarkovVersion.cs:105` | `ConfigurationManagerAttributes` | campo | `Category` | public | |
| `VersionChecker/TarkovVersion.cs:106` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | |
| `VersionChecker/TarkovVersion.cs:107` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | |
| `VersionChecker/TarkovVersion.cs:108` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | |
| `VersionChecker/TarkovVersion.cs:109` | `ConfigurationManagerAttributes` | campo | `Description` | public | |
| `VersionChecker/TarkovVersion.cs:110` | `ConfigurationManagerAttributes` | campo | `DispName` | public | |
| `VersionChecker/TarkovVersion.cs:111` | `ConfigurationManagerAttributes` | campo | `Order` | public | |
| `VersionChecker/TarkovVersion.cs:112` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | |
| `VersionChecker/TarkovVersion.cs:113` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | |
| `VersionChecker/TarkovVersion.cs:114` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | |
| `VersionChecker/TarkovVersion.cs:115` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | |
