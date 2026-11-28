# Inventário — Waypoints W02

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/references/SPT-Waypoints-1.8.2`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **7** · Linhas: **603**
- Tipos: **7**
- Ocorrências de patch (atributos + alvos): **10**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Patches/DoorLinkPatch.cs` | 183 | DoorLinkPatc| W02 | W02 §doc |
| `Patches/DoorLinkStateChangePatch.cs` | 35 | DoorLinkStateChangePatc| W02 | W02 §doc |
| `Patches/ExfilDoorBlockerPatch.cs` | 57 | ExfilDoorBlockerPatc| W02 | W02 §doc |
| `Patches/SwitchDoorBlockerPatch.cs` | 55 | SwitchDoorBlockerPatc| W02 | W02 §doc |
| `Patches/DebugPatch.cs` | 22 | DebugPatc| W02 | W02 §doc |
| `Components/BotZoneDebugComponent.cs` | 146 | BotZoneDebugComponen| W02 | W02 §doc |
| `Components/NavMeshDebugComponent.cs` | 105 | NavMeshDebugComponen| W02 | W02 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Patches/DoorLinkPatch.cs:12` | class | `DoorLinkPatch` | internal | ModulePatch | W02 §doc |
| `Patches/DoorLinkStateChangePatch.cs:8` | class | `DoorLinkStateChangePatch` | internal | ModulePatch | W02 §doc |
| `Patches/ExfilDoorBlockerPatch.cs:12` | class | `ExfilDoorBlockerPatch` | internal | ModulePatch | W02 §doc |
| `Patches/SwitchDoorBlockerPatch.cs:11` | class | `SwitchDoorBlockerPatch` | internal | ModulePatch | W02 §doc |
| `Patches/DebugPatch.cs:8` | class | `DebugPatch` | public | ModulePatch | W02 §doc |
| `Components/BotZoneDebugComponent.cs:12` | class | `BotZoneDebugComponent` | internal | MonoBehaviour, IDisposable | W02 §doc |
| `Components/NavMeshDebugComponent.cs:14` | class | `NavMeshDebugComponent` | internal | MonoBehaviour, IDisposable | W02 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Patches/DoorLinkPatch.cs:16` | `DoorLinkPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.Init))` | W02 §doc |
| `Patches/DoorLinkPatch.cs:19` | `DoorLinkPatch` | atributo | `[PatchPostfix]` | W02 §doc |
| `Patches/DoorLinkStateChangePatch.cs:12` | `DoorLinkStateChangePatch` | alvo | `AccessTools.FirstMethod(typeof(NavMeshDoorLink), method =>` | W02 §doc |
| `Patches/DoorLinkStateChangePatch.cs:18` | `DoorLinkStateChangePatch` | atributo | `[PatchPrefix]` | W02 §doc |
| `Patches/ExfilDoorBlockerPatch.cs:16` | `ExfilDoorBlockerPatch` | alvo | `typeof(GameWorld).GetMethod(nameof(GameWorld.OnGameStarted))` | W02 §doc |
| `Patches/ExfilDoorBlockerPatch.cs:19` | `ExfilDoorBlockerPatch` | atributo | `[PatchPrefix]` | W02 §doc |
| `Patches/SwitchDoorBlockerPatch.cs:15` | `SwitchDoorBlockerPatch` | alvo | `typeof(GameWorld).GetMethod(nameof(GameWorld.OnGameStarted))` | W02 §doc |
| `Patches/SwitchDoorBlockerPatch.cs:18` | `SwitchDoorBlockerPatch` | atributo | `[PatchPrefix]` | W02 §doc |
| `Patches/DebugPatch.cs:12` | `DebugPatch` | alvo | `typeof(GameWorld).GetMethod(nameof(GameWorld.OnGameStarted))` | W02 §doc |
| `Patches/DebugPatch.cs:15` | `DebugPatch` | atributo | `[PatchPrefix]` | W02 §doc |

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
| `Patches/DoorLinkPatch.cs:14` | `DoorLinkPatch` | método | `GetTargetMethod` | protected override | W02 §doc |
| `Patches/DoorLinkPatch.cs:20` | `DoorLinkPatch` | método | `PatchPostfix` | public static | W02 §doc |
| `Patches/DoorLinkPatch.cs:97` | `DoorLinkPatch` | método | `AddToCells` | private static | W02 §doc |
| `Patches/DoorLinkPatch.cs:129` | `DoorLinkPatch` | método | `IsValidDoor` | private static | W02 §doc |
| `Patches/DoorLinkPatch.cs:154` | `DoorLinkPatch` | método | `GetCellX` | private static | W02 §doc |
| `Patches/DoorLinkPatch.cs:159` | `DoorLinkPatch` | método | `GetCellY` | private static | W02 §doc |
| `Patches/DoorLinkPatch.cs:164` | `DoorLinkPatch` | método | `GetCellZ` | private static | W02 §doc |
| `Patches/DoorLinkPatch.cs:169` | `DoorLinkPatch` | método | `IsOutsideCells` | private static | W02 §doc |
| `Patches/DoorLinkStateChangePatch.cs:10` | `DoorLinkStateChangePatch` | método | `GetTargetMethod` | protected override | W02 §doc |
| `Patches/DoorLinkStateChangePatch.cs:19` | `DoorLinkStateChangePatch` | método | `PatchPrefix` | public static | W02 §doc |
| `Patches/ExfilDoorBlockerPatch.cs:14` | `ExfilDoorBlockerPatch` | método | `GetTargetMethod` | protected override | W02 §doc |
| `Patches/ExfilDoorBlockerPatch.cs:20` | `ExfilDoorBlockerPatch` | método | `PatchPrefix` | public static | W02 §doc |
| `Patches/SwitchDoorBlockerPatch.cs:13` | `SwitchDoorBlockerPatch` | método | `GetTargetMethod` | protected override | W02 §doc |
| `Patches/SwitchDoorBlockerPatch.cs:19` | `SwitchDoorBlockerPatch` | método | `PatchPrefix` | public static | W02 §doc |
| `Patches/DebugPatch.cs:10` | `DebugPatch` | método | `GetTargetMethod` | protected override | W02 §doc |
| `Patches/DebugPatch.cs:16` | `DebugPatch` | método | `PatchPrefix` | public static | W02 §doc |
| `Components/BotZoneDebugComponent.cs:14` | `BotZoneDebugComponent` | campo | `gameObjects` | private static | W02 §doc |
| `Components/BotZoneDebugComponent.cs:16` | `BotZoneDebugComponent` | campo | `spawnPoints` | private | W02 §doc |
| `Components/BotZoneDebugComponent.cs:17` | `BotZoneDebugComponent` | campo | `botZones` | private | W02 §doc |
| `Components/BotZoneDebugComponent.cs:19` | `BotZoneDebugComponent` | método | `Awake` | public | W02 §doc |
| `Components/BotZoneDebugComponent.cs:31` | `BotZoneDebugComponent` | método | `Dispose` | public | W02 §doc |
| `Components/BotZoneDebugComponent.cs:40` | `BotZoneDebugComponent` | método | `createSpawnPointObjects` | private | W02 §doc |
| `Components/BotZoneDebugComponent.cs:59` | `BotZoneDebugComponent` | método | `createBotZoneObjects` | private | W02 §doc |
| `Components/BotZoneDebugComponent.cs:115` | `BotZoneDebugComponent` | método | `CachePoints` | private | W02 §doc |
| `Components/BotZoneDebugComponent.cs:128` | `BotZoneDebugComponent` | método | `Enable` | public static | W02 §doc |
| `Components/BotZoneDebugComponent.cs:137` | `BotZoneDebugComponent` | método | `Disable` | public static | W02 §doc |
| `Components/NavMeshDebugComponent.cs:16` | `NavMeshDebugComponent` | campo | `meshData` | private | W02 §doc |
| `Components/NavMeshDebugComponent.cs:17` | `NavMeshDebugComponent` | campo | `gameObjects` | private static | W02 §doc |
| `Components/NavMeshDebugComponent.cs:19` | `NavMeshDebugComponent` | método | `Dispose` | public | W02 §doc |
| `Components/NavMeshDebugComponent.cs:26` | `NavMeshDebugComponent` | método | `Awake` | public | W02 §doc |
| `Components/NavMeshDebugComponent.cs:87` | `NavMeshDebugComponent` | método | `Enable` | public static | W02 §doc |
| `Components/NavMeshDebugComponent.cs:96` | `NavMeshDebugComponent` | método | `Disable` | public static | W02 §doc |
