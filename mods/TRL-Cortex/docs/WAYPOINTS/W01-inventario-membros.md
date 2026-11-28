# Inventário — Waypoints W01

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/references/SPT-Waypoints-1.8.2`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **8** · Linhas: **737**
- Tipos: **11**
- Ocorrências de patch (atributos + alvos): **9**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **7**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `WaypointsPlugin.cs` | 106 | WaypointsPlugin, PerfTimingPatc| W01 | W01 §doc |
| `Patches/WaypointPatch.cs` | 93 | WaypointPatc| W01 | W01 §doc |
| `Patches/FindPathPatch.cs` | 33 | FindPathPatc| W01 | W01 §doc |
| `Helpers/Settings.cs` | 107 | Setting| W01 | W01 §doc |
| `Helpers/DependencyChecker.cs` | 113 | DependencyChecker, ConfigurationManagerAttribute| W01 | W01 §doc |
| `Helpers/GameObjectHelper.cs` | 18 | GameObjectHelpe| W01 | W01 §doc |
| `VersionChecker/TarkovVersion.cs` | 118 | TarkovVersion, ConfigurationManagerAttribute| W01 | W01 §doc |
| `ConfigurationManagerAttributes.cs` | 149 | ConfigurationManagerAttribute| W01 | W01 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `WaypointsPlugin.cs:19` | class | `WaypointsPlugin` | public | BaseUnityPlugin | W01 §doc |
| `WaypointsPlugin.cs:60` | class | `PerfTimingPatch` | public |  | W01 §doc |
| `Patches/WaypointPatch.cs:13` | class | `WaypointPatch` | public | ModulePatch | W01 §doc |
| `Patches/FindPathPatch.cs:8` | class | `FindPathPatch` | internal | ModulePatch | W01 §doc |
| `Helpers/Settings.cs:8` | class | `Settings` | internal |  | W01 §doc |
| `Helpers/DependencyChecker.cs:10` | class | `DependencyChecker` | internal |  | W01 §doc |
| `Helpers/DependencyChecker.cs:93` | class | `ConfigurationManagerAttributes` | internal sealed |  | W01 §doc |
| `Helpers/GameObjectHelper.cs:5` | class | `GameObjectHelper` | public |  | W01 §doc |
| `VersionChecker/TarkovVersion.cs:16` | class | `TarkovVersion` | public | Attribute | W01 §doc |
| `VersionChecker/TarkovVersion.cs:98` | class | `ConfigurationManagerAttributes` | internal sealed |  | W01 §doc |
| `ConfigurationManagerAttributes.cs:28` | class | `ConfigurationManagerAttributes` | internal sealed |  | W01 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `WaypointsPlugin.cs:84` | `PerfTimingPatch` | alvo | `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.method_10))` | W01 §doc |
| `WaypointsPlugin.cs:85` | `PerfTimingPatch` | alvo | `typeof(PerfTimingPatch).GetMethod("PatchPrefix"))` | W01 §doc |
| `WaypointsPlugin.cs:86` | `PerfTimingPatch` | alvo | `typeof(PerfTimingPatch).GetMethod("PatchPostfix"))` | W01 §doc |
| `WaypointsPlugin.cs:91` | `PerfTimingPatch` | atributo | `[PatchPrefix]` | W01 §doc |
| `WaypointsPlugin.cs:98` | `PerfTimingPatch` | atributo | `[PatchPostfix]` | W01 §doc |
| `Patches/WaypointPatch.cs:17` | `WaypointPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.Init))` | W01 §doc |
| `Patches/WaypointPatch.cs:23` | `WaypointPatch` | atributo | `[PatchPrefix]` | W01 §doc |
| `Patches/FindPathPatch.cs:12` | `FindPathPatch` | alvo | `typeof(BotPathFinderClass).GetMethod(nameof(BotPathFinderClass.FindPath))` | W01 §doc |
| `Patches/FindPathPatch.cs:15` | `FindPathPatch` | atributo | `[PatchPrefix]` | W01 §doc |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Helpers/Settings.cs:24` | `Settings` | `EnableCustomNavmesh = Config.Bind(` | W01 §doc |
| `Helpers/Settings.cs:31` | `Settings` | `DebugEnabled = Config.Bind(` | W01 §doc |
| `Helpers/Settings.cs:38` | `Settings` | `ShowNavMesh = Config.Bind(` | W01 §doc |
| `Helpers/Settings.cs:45` | `Settings` | `NavMeshOffset = Config.Bind(` | W01 §doc |
| `Helpers/Settings.cs:55` | `Settings` | `ExportNavMesh = Config.Bind(` | W01 §doc |
| `Helpers/DependencyChecker.cs:52` | `DependencyChecker` | `Config.Bind("", "MissingDeps", "", new ConfigDescription(` | W01 §doc |
| `VersionChecker/TarkovVersion.cs:58` | `TarkovVersion` | `Config.Bind("", "TarkovVersion", "", new ConfigDescription(` | W01 §doc |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `WaypointsPlugin.cs:17` | `[BepInPlugin("xyz.drakia.waypoints", "DrakiaXYZ-Waypoints", "1.8.2")]` | W01 §doc |
| `WaypointsPlugin.cs:18` | `[BepInDependency("com.SPT.core", "4.0.0")]` | W01 §doc |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `WaypointsPlugin.cs:21` | `WaypointsPlugin` | campo | `PluginFolder` | public static | W01 §doc |
| `WaypointsPlugin.cs:22` | `WaypointsPlugin` | campo | `MeshFolder` | public static | W01 §doc |
| `WaypointsPlugin.cs:23` | `WaypointsPlugin` | campo | `PointsFolder` | public static | W01 §doc |
| `WaypointsPlugin.cs:24` | `WaypointsPlugin` | campo | `NavMeshFolder` | public static | W01 §doc |
| `WaypointsPlugin.cs:26` | `WaypointsPlugin` | método | `Awake` | public | W01 §doc |
| `WaypointsPlugin.cs:62` | `PerfTimingPatch` | campo | `Logger` | protected static | W01 §doc |
| `WaypointsPlugin.cs:64` | `PerfTimingPatch` | método | `Enable` | public | W01 §doc |
| `WaypointsPlugin.cs:92` | `PerfTimingPatch` | método | `PatchPrefix` | public static | W01 §doc |
| `WaypointsPlugin.cs:99` | `PerfTimingPatch` | método | `PatchPostfix` | public static | W01 §doc |
| `Patches/WaypointPatch.cs:15` | `WaypointPatch` | método | `GetTargetMethod` | protected override | W01 §doc |
| `Patches/WaypointPatch.cs:24` | `WaypointPatch` | método | `PatchPrefix` | private static | W01 §doc |
| `Patches/WaypointPatch.cs:39` | `WaypointPatch` | método | `InjectNavmesh` | private static | W01 §doc |
| `Patches/FindPathPatch.cs:10` | `FindPathPatch` | método | `GetTargetMethod` | protected override | W01 §doc |
| `Patches/FindPathPatch.cs:16` | `FindPathPatch` | método | `PatchPrefix` | public static | W01 §doc |
| `Helpers/Settings.cs:10` | `Settings` | campo | `GeneralSectionTitle` | private const | W01 §doc |
| `Helpers/Settings.cs:11` | `Settings` | campo | `DebugSectionTitle` | private const | W01 §doc |
| `Helpers/Settings.cs:12` | `Settings` | campo | `ExportSectionTitle` | private const | W01 §doc |
| `Helpers/Settings.cs:14` | `Settings` | campo | `EnableCustomNavmesh` | public static | W01 §doc |
| `Helpers/Settings.cs:16` | `Settings` | campo | `DebugEnabled` | public static | W01 §doc |
| `Helpers/Settings.cs:17` | `Settings` | campo | `ShowNavMesh` | public static | W01 §doc |
| `Helpers/Settings.cs:18` | `Settings` | campo | `NavMeshOffset` | public static | W01 §doc |
| `Helpers/Settings.cs:20` | `Settings` | campo | `ExportNavMesh` | public static | W01 §doc |
| `Helpers/Settings.cs:22` | `Settings` | método | `Init` | public static | W01 §doc |
| `Helpers/Settings.cs:62` | `Settings` | método | `DebugEnabled_SettingChanged` | private static | W01 §doc |
| `Helpers/Settings.cs:80` | `Settings` | método | `ShowNavMesh_SettingChanged` | private static | W01 §doc |
| `Helpers/Settings.cs:98` | `Settings` | método | `NavMeshOffset_SettingChanged` | private static | W01 §doc |
| `Helpers/DependencyChecker.cs:21` | `DependencyChecker` | método | `ValidateDependencies` | public static | W01 §doc |
| `Helpers/DependencyChecker.cs:71` | `DependencyChecker` | método | `ErrorLabelDrawer` | static | W01 §doc |
| `Helpers/DependencyChecker.cs:95` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:96` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:97` | `ConfigurationManagerAttributes` | campo | `CustomHotkeyDrawer` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:98` | `ConfigurationManagerAttributes` | método | `CustomHotkeyDrawerFunc` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:99` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:100` | `ConfigurationManagerAttributes` | campo | `Category` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:101` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:102` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:103` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:104` | `ConfigurationManagerAttributes` | campo | `Description` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:105` | `ConfigurationManagerAttributes` | campo | `DispName` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:106` | `ConfigurationManagerAttributes` | campo | `Order` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:107` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:108` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:109` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | W01 §doc |
| `Helpers/DependencyChecker.cs:110` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | W01 §doc |
| `Helpers/GameObjectHelper.cs:7` | `GameObjectHelper` | método | `drawSphere` | public static | W01 §doc |
| `VersionChecker/TarkovVersion.cs:18` | `TarkovVersion` | campo | `version` | private | W01 §doc |
| `VersionChecker/TarkovVersion.cs:19` | `TarkovVersion` | construtor | `TarkovVersion` |  | W01 §doc |
| `VersionChecker/TarkovVersion.cs:20` | `TarkovVersion` | construtor | `TarkovVersion` |  | W01 §doc |
| `VersionChecker/TarkovVersion.cs:45` | `TarkovVersion` | método | `CheckEftVersion` | public static | W01 §doc |
| `VersionChecker/TarkovVersion.cs:76` | `TarkovVersion` | método | `ErrorLabelDrawer` | static | W01 §doc |
| `VersionChecker/TarkovVersion.cs:100` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:101` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:102` | `ConfigurationManagerAttributes` | campo | `CustomHotkeyDrawer` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:103` | `ConfigurationManagerAttributes` | método | `CustomHotkeyDrawerFunc` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:104` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:105` | `ConfigurationManagerAttributes` | campo | `Category` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:106` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:107` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:108` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:109` | `ConfigurationManagerAttributes` | campo | `Description` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:110` | `ConfigurationManagerAttributes` | campo | `DispName` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:111` | `ConfigurationManagerAttributes` | campo | `Order` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:112` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:113` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:114` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | W01 §doc |
| `VersionChecker/TarkovVersion.cs:115` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:33` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:39` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:45` | `ConfigurationManagerAttributes` | campo | `CustomHotkeyDrawer` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:85` | `ConfigurationManagerAttributes` | método | `CustomHotkeyDrawerFunc` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:90` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:95` | `ConfigurationManagerAttributes` | campo | `Category` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:100` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:105` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:111` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:117` | `ConfigurationManagerAttributes` | campo | `Description` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:122` | `ConfigurationManagerAttributes` | campo | `DispName` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:128` | `ConfigurationManagerAttributes` | campo | `Order` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:133` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:138` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:143` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | W01 §doc |
| `ConfigurationManagerAttributes.cs:148` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | W01 §doc |
