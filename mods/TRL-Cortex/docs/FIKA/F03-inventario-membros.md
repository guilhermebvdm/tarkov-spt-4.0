# Inventário — FIKA F03

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **17** · Linhas: **2604**
- Tipos: **23**
- Ocorrências de patch (atributos + alvos): **4**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs` | 539 | BaseInventoryController, CustomAmmoLoader, CustomAmmoUnloader | | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotFirearmController.cs` | 27 | BotFirearmController | | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotHealthController.cs` | 59 | BotHealthController | | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs` | 123 | BotInventoryController | | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryOperationHandlerBase.cs` | 50 | BotInventoryOperationHandler | | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotPlayerBridge.cs` | 81 | BotPlayerBridge | | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs` | 141 | BotStateManager | | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs` | 611 | CoopHandler, EQuitState, SpawnObject | | |
| `Fika-Plugin/Fika.Core/Main/Custom/BotDifficulties.cs` | 54 | BotDifficulties, RoleData | | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs` | 205 | HostInventoryController | | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryOperationHandler.cs` | 47 | HostInventoryOperationHandler | | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs` | 81 | BotPacketSender | | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/AIPlaceLogicPartisan_Dispose_Patch.cs` | 28 | AIPlaceLogicPartisan_Dispose_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/BotReload_method_1_Patch.cs` | 24 | BotReload_method_1_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs` | 423 | FikaBot, BotFirearmControllerHandler | | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs` | 78 | InventoryOperationHandler | | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BotInventoryOperationHandlerPool.cs` | 33 | BotInventoryOperationHandlerPool | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:16` | class | `BaseInventoryController` | public | Player.PlayerOwnerInventoryController | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:164` | class | `CustomAmmoLoader` | private sealed | Interface19 | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:333` | class | `CustomAmmoUnloader` | private sealed | Interface19 | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotFirearmController.cs:7` | class | `BotFirearmController` | public sealed | FikaClientFirearmController | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotHealthController.cs:11` | class | `BotHealthController` | public sealed |  | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:19` | class | `BotInventoryController` | public sealed | BaseInventoryController | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryOperationHandlerBase.cs:9` | class | `BotInventoryOperationHandler` | public sealed | IDisposable | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotPlayerBridge.cs:8` | class | `BotPlayerBridge` | public sealed | BodyPartCollider.IPlayerBridge | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:13` | class | `BotStateManager` | public sealed | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:24` | class | `CoopHandler` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:589` | enum | `EQuitState` | public |  | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:596` | class | `SpawnObject` | public sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Custom/BotDifficulties.cs:9` | class | `BotDifficulties` | public sealed | Dictionary<string, BotDifficulties.RoleData> | |
| `Fika-Plugin/Fika.Core/Main/Custom/BotDifficulties.cs:50` | class | `RoleData` | public | Dictionary<string, BotSettingsComponents> | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:21` | class | `HostInventoryController` | public sealed | BaseInventoryController | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryOperationHandler.cs:7` | class | `HostInventoryOperationHandler` | public sealed | IDisposable | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs:12` | class | `BotPacketSender` | public sealed | MonoBehaviour, IPacketSender | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/AIPlaceLogicPartisan_Dispose_Patch.cs:10` | class | `AIPlaceLogicPartisan_Dispose_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/BotReload_method_1_Patch.cs:11` | class | `BotReload_method_1_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:29` | class | `FikaBot` | public sealed | FikaPlayer | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:395` | class | `BotFirearmControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs:15` | class | `InventoryOperationHandler` | public sealed | IDisposable | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BotInventoryOperationHandlerPool.cs:6` | class | `BotInventoryOperationHandlerPool` | internal sealed |  | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Patches/AI/AIPlaceLogicPartisan_Dispose_Patch.cs:15` | `AIPlaceLogicPartisan_Dispose_Patch` | alvo | `.GetMethod(nameof(AIPlaceLogicPartisan.Dispose))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/AIPlaceLogicPartisan_Dispose_Patch.cs:18` | `AIPlaceLogicPartisan_Dispose_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/BotReload_method_1_Patch.cs:16` | `BotReload_method_1_Patch` | alvo | `.GetMethod(nameof(BotReload.method_1))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/BotReload_method_1_Patch.cs:19` | `BotReload_method_1_Patch` | atributo | `[PatchPostfix]` | |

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
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:21` | `BaseInventoryController` | propriedade | `StrictSync` | public | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:23` | `BaseInventoryController` | campo | `_instantLoad` | protected readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:24` | `BaseInventoryController` | campo | `_fastLoad` | protected readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:26` | `BaseInventoryController` | construtor | `BaseInventoryController` |  | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:33` | `BaseInventoryController` | método | `vmethod_2` | public override | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:38` | `BaseInventoryController` | método | `LoadMagazine` | public override | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:62` | `BaseInventoryController` | método | `QuickLoadMagazine` | private async | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:100` | `BaseInventoryController` | método | `UnloadMagazine` | public override | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:115` | `BaseInventoryController` | método | `QuickUnloadMagazine` | private async | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:141` | `BaseInventoryController` | método | `GetLoadPerTick` | private static | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:162` | `BaseInventoryController` | propriedade | `PlayerSearchController` | public override | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:166` | `CustomAmmoLoader` | campo | `_inventoryController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:167` | `CustomAmmoLoader` | campo | `_magazine` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:168` | `CustomAmmoLoader` | campo | `_sourceAmmo` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:169` | `CustomAmmoLoader` | campo | `_totalLoadCount` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:170` | `CustomAmmoLoader` | campo | `_isElite` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:171` | `CustomAmmoLoader` | campo | `_baseLoadSpeed` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:172` | `CustomAmmoLoader` | campo | `_loadPerTick` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:174` | `CustomAmmoLoader` | campo | `_magazineOwner` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:175` | `CustomAmmoLoader` | campo | `_ammoOwner` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:177` | `CustomAmmoLoader` | campo | `_cts` | private | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:178` | `CustomAmmoLoader` | campo | `_currentLoadSpeed` | private | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:180` | `CustomAmmoLoader` | propriedade | `IsCancelled` | public | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:182` | `CustomAmmoLoader` | construtor | `CustomAmmoLoader` |  | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:198` | `CustomAmmoLoader` | método | `Start` | public async | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:212` | `CustomAmmoLoader` | método | `Proceed` | public | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:224` | `CustomAmmoLoader` | método | `ResetToken` | public | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:236` | `CustomAmmoLoader` | método | `TryProceedForItem` | public | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:244` | `CustomAmmoLoader` | método | `RaiseEvents` | public | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:262` | `CustomAmmoLoader` | método | `DoLoadLoopAsync` | public async | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:314` | `CustomAmmoLoader` | método | `RefreshIcons` | public | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:323` | `CustomAmmoLoader` | método | `PlayLoadSound` | public | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:335` | `CustomAmmoUnloader` | campo | `_inventoryController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:336` | `CustomAmmoUnloader` | campo | `_magazine` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:337` | `CustomAmmoUnloader` | campo | `_unloadPerTick` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:338` | `CustomAmmoUnloader` | campo | `_baseUnloadSpeed` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:339` | `CustomAmmoUnloader` | campo | `_isElite` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:340` | `CustomAmmoUnloader` | campo | `_totalAmmoCount` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:342` | `CustomAmmoUnloader` | campo | `_currentUnloadSpeed` | private | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:343` | `CustomAmmoUnloader` | campo | `_remainingAmmoCount` | private | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:344` | `CustomAmmoUnloader` | campo | `_cts` | private | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:345` | `CustomAmmoUnloader` | campo | `_currentAmmoItem` | private | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:346` | `CustomAmmoUnloader` | campo | `_targetItem` | private | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:348` | `CustomAmmoUnloader` | construtor | `CustomAmmoUnloader` |  | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:361` | `CustomAmmoUnloader` | método | `Start` | public async | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:381` | `CustomAmmoUnloader` | método | `Cancel` | public | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:393` | `CustomAmmoUnloader` | método | `Proceed` | public | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:404` | `CustomAmmoUnloader` | método | `TryProceedForItem` | public | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:412` | `CustomAmmoUnloader` | método | `PlayUnloadSound` | private | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:421` | `CustomAmmoUnloader` | método | `DoUnloadLoopAsync` | private async | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:518` | `CustomAmmoUnloader` | método | `RaiseUnloadEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:533` | `CustomAmmoUnloader` | método | `GetDelayTask` | private | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotFirearmController.cs:17` | `BotFirearmController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotHealthController.cs:14` | `BotHealthController` | campo | `_fikaBot` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotHealthController.cs:23` | `BotHealthController` | método | `ShouldSend` | private | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotHealthController.cs:42` | `BotHealthController` | método | `SendNetworkSyncPacket` | public override | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:28` | `BotInventoryController` | campo | `_fikaBot` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:29` | `BotInventoryController` | campo | `_botInventoryOperationHandlerPool` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:31` | `BotInventoryController` | construtor | `BotInventoryController` |  | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:40` | `BotInventoryController` | propriedade | `PlayerSearchController` | public override | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:42` | `BotInventoryController` | método | `CallMalfunctionRepaired` | public override | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:51` | `BotInventoryController` | método | `GetHandler` | public | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:60` | `BotInventoryController` | método | `ReturnHandler` | public | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:65` | `BotInventoryController` | método | `vmethod_1` | public override | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:78` | `BotInventoryController` | método | `PlantTripwire` | public override | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:90` | `BotInventoryController` | método | `HandleOperation` | private async | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:99` | `BotInventoryController` | método | `RunBotOperation` | private | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:119` | `BotInventoryController` | método | `vmethod_2` | public override | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryOperationHandlerBase.cs:11` | `BotInventoryOperationHandler` | campo | `_inventoryController` | private | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryOperationHandlerBase.cs:12` | `BotInventoryOperationHandler` | campo | `Operation` | public | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryOperationHandlerBase.cs:13` | `BotInventoryOperationHandler` | campo | `Callback` | public | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryOperationHandlerBase.cs:15` | `BotInventoryOperationHandler` | campo | `HandleResultDelegate` | public | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryOperationHandlerBase.cs:17` | `BotInventoryOperationHandler` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryOperationHandlerBase.cs:22` | `BotInventoryOperationHandler` | construtor | `BotInventoryOperationHandler` |  | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryOperationHandlerBase.cs:27` | `BotInventoryOperationHandler` | método | `Set` | public | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryOperationHandlerBase.cs:34` | `BotInventoryOperationHandler` | método | `HandleResult` | public | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryOperationHandlerBase.cs:44` | `BotInventoryOperationHandler` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotPlayerBridge.cs:10` | `BotPlayerBridge` | campo | `_bot` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotPlayerBridge.cs:36` | `BotPlayerBridge` | método | `ApplyDamageInfo` | public | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotPlayerBridge.cs:41` | `BotPlayerBridge` | método | `ApplyShot` | public | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotPlayerBridge.cs:62` | `BotPlayerBridge` | método | `CheckArmorHitByDirection` | public | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotPlayerBridge.cs:67` | `BotPlayerBridge` | método | `IsShotDeflectedByHeavyArmor` | public | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotPlayerBridge.cs:72` | `BotPlayerBridge` | método | `SetShotStatus` | public | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotPlayerBridge.cs:77` | `BotPlayerBridge` | método | `TryGetArmorResistData` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:15` | `BotStateManager` | campo | `_bots` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:16` | `BotStateManager` | campo | `_controller` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:17` | `BotStateManager` | campo | `_botsController` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:18` | `BotStateManager` | campo | `_server` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:19` | `BotStateManager` | campo | `_writer` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:21` | `BotStateManager` | campo | `_updateCount` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:22` | `BotStateManager` | campo | `_updatesPerTick` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:23` | `BotStateManager` | campo | `_writtenPackets` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:24` | `BotStateManager` | campo | `_headerWritten` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:25` | `BotStateManager` | campo | `_stateSize` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:27` | `BotStateManager` | método | `Start` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:33` | `BotStateManager` | método | `OnPlayerDeath` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:41` | `BotStateManager` | método | `AddBot` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:51` | `BotStateManager` | método | `RemoveBot` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:56` | `BotStateManager` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:68` | `BotStateManager` | método | `Update` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:81` | `BotStateManager` | método | `SendBatchStates` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:104` | `BotStateManager` | método | `CheckAndWriteHeader` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:114` | `BotStateManager` | método | `SendAndReset` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:125` | `BotStateManager` | método | `OnDestroy` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:132` | `BotStateManager` | método | `AssignBotsController` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:137` | `BotStateManager` | método | `UnassignBotsController` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:30` | `CoopHandler` | propriedade | `LocalGameInstance` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:34` | `CoopHandler` | propriedade | `ServerId` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:38` | `CoopHandler` | propriedade | `MyPlayer` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:42` | `CoopHandler` | propriedade | `ShouldSync` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:46` | `CoopHandler` | propriedade | `Players` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:50` | `CoopHandler` | propriedade | `HumanPlayers` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:64` | `CoopHandler` | propriedade | `ExtractedPlayers` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:94` | `CoopHandler` | campo | `_logger` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:98` | `CoopHandler` | campo | `_queuedPlayers` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:102` | `CoopHandler` | campo | `_spawnQueue` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:103` | `CoopHandler` | campo | `_isClient` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:104` | `CoopHandler` | campo | `_charSyncCounter` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:105` | `CoopHandler` | campo | `_requestQuitGame` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:108` | `CoopHandler` | método | `TryGetCoopHandler` | public static | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:121` | `CoopHandler` | método | `GetServerId` | public static | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:132` | `CoopHandler` | método | `CleanUpForTransit` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:152` | `CoopHandler` | método | `AreAllHumanPlayersDead` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:173` | `CoopHandler` | método | `Awake` | protected | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:186` | `CoopHandler` | método | `Update` | protected | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:220` | `CoopHandler` | método | `SyncPlayersWithClients` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:226` | `CoopHandler` | método | `OnDestroy` | protected | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:232` | `CoopHandler` | método | `ReInitInteractables` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:240` | `CoopHandler` | método | `ProcessQuitting` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:298` | `CoopHandler` | método | `SpawnPlayer` | private async | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:373` | `CoopHandler` | método | `QueueProfile` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:416` | `CoopHandler` | método | `SpawnObservedPlayer` | private async | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:534` | `CoopHandler` | método | `AddClientToBotEnemies` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:575` | `CoopHandler` | método | `CheckIds` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:598` | `SpawnObject` | campo | `Profile` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:599` | `SpawnObject` | campo | `Position` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:600` | `SpawnObject` | campo | `IsAlive` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:601` | `SpawnObject` | campo | `IsAI` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:602` | `SpawnObject` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:603` | `SpawnObject` | campo | `CurrentId` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:604` | `SpawnObject` | campo | `FirstOperationId` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:605` | `SpawnObject` | campo | `ControllerType` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:606` | `SpawnObject` | campo | `ItemId` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:607` | `SpawnObject` | campo | `IsStationary` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:608` | `SpawnObject` | campo | `HealthBytes` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:609` | `SpawnObject` | campo | `IsZombie` | public | |
| `Fika-Plugin/Fika.Core/Main/Custom/BotDifficulties.cs:21` | `BotDifficulties` | campo | `_coreSettings` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Custom/BotDifficulties.cs:23` | `BotDifficulties` | construtor | `BotDifficulties` |  | |
| `Fika-Plugin/Fika.Core/Main/Custom/BotDifficulties.cs:33` | `BotDifficulties` | método | `GetComponent` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:23` | `HostInventoryController` | propriedade | `FikaPlayer` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:32` | `HostInventoryController` | campo | `_player` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:33` | `HostInventoryController` | campo | `_hostInventoryOperationHandlerPool` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:35` | `HostInventoryController` | construtor | `HostInventoryController` |  | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:44` | `HostInventoryController` | propriedade | `PlayerSearchController` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:46` | `HostInventoryController` | método | `GetTraderServicesDataFromServer` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:66` | `HostInventoryController` | método | `CallMalfunctionRepaired` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:74` | `HostInventoryController` | método | `vmethod_1` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:79` | `HostInventoryController` | método | `HandleOperation` | private async | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:92` | `HostInventoryController` | método | `GetHandler` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:101` | `HostInventoryController` | método | `ReturnHandler` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:106` | `HostInventoryController` | método | `RunHostOperation` | private | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:181` | `HostInventoryController` | método | `HasCultistAmulet` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:196` | `HostInventoryController` | método | `vmethod_2` | public override | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:201` | `HostInventoryController` | método | `ClearPool` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryOperationHandler.cs:9` | `HostInventoryOperationHandler` | campo | `InventoryController` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryOperationHandler.cs:10` | `HostInventoryOperationHandler` | campo | `Operation` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryOperationHandler.cs:11` | `HostInventoryOperationHandler` | campo | `Callback` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryOperationHandler.cs:13` | `HostInventoryOperationHandler` | campo | `HandleResultDelegate` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryOperationHandler.cs:15` | `HostInventoryOperationHandler` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryOperationHandler.cs:20` | `HostInventoryOperationHandler` | construtor | `HostInventoryOperationHandler` |  | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryOperationHandler.cs:25` | `HostInventoryOperationHandler` | método | `Set` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryOperationHandler.cs:32` | `HostInventoryOperationHandler` | método | `HandleResult` | public | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryOperationHandler.cs:41` | `HostInventoryOperationHandler` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs:14` | `BotPacketSender` | propriedade | `SendState` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs:15` | `BotPacketSender` | propriedade | `NetworkManager` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs:17` | `BotPacketSender` | campo | `_player` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs:18` | `BotPacketSender` | campo | `_sendPackets` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs:19` | `BotPacketSender` | campo | `_animHash` | private | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs:28` | `BotPacketSender` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs:38` | `BotPacketSender` | método | `Init` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs:43` | `BotPacketSender` | método | `OnEnable` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs:48` | `BotPacketSender` | método | `OnDisable` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs:53` | `BotPacketSender` | método | `SendPlayerState` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs:64` | `BotPacketSender` | método | `WriteState` | public | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs:76` | `BotPacketSender` | método | `DestroyThis` | public | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/AIPlaceLogicPartisan_Dispose_Patch.cs:12` | `AIPlaceLogicPartisan_Dispose_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/AIPlaceLogicPartisan_Dispose_Patch.cs:19` | `AIPlaceLogicPartisan_Dispose_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/BotReload_method_1_Patch.cs:13` | `BotReload_method_1_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/BotReload_method_1_Patch.cs:20` | `BotReload_method_1_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:44` | `FikaBot` | campo | `_isHeadless` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:46` | `FikaBot` | propriedade | `BotPacketSender` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:48` | `FikaBot` | método | `CreateBot` | public static async | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:108` | `FikaBot` | método | `InitVoip` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:113` | `FikaBot` | método | `OnVaulting` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:118` | `FikaBot` | método | `OnSkillLevelChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:123` | `FikaBot` | método | `OnWeaponMastered` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:128` | `FikaBot` | método | `ConnectSkillManager` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:133` | `FikaBot` | método | `InitAudioController` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:141` | `FikaBot` | método | `CreateSpeechSource` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:149` | `FikaBot` | método | `UpdateMuffledState` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:157` | `FikaBot` | método | `OnPhraseTold` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:174` | `FikaBot` | método | `OnBeenKilledByAggressor` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:211` | `FikaBot` | método | `ApplyShot` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:247` | `FikaBot` | método | `ApplyDamageInfo` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:256` | `FikaBot` | método | `ApplyExplosionDamageToArmor` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:277` | `FikaBot` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:293` | `FikaBot` | método | `OnDead` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:320` | `FikaBot` | método | `ShowHelloNotification` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:325` | `FikaBot` | método | `OnEnable` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:342` | `FikaBot` | método | `OnDisable` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:359` | `FikaBot` | método | `OnDestroy` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:387` | `FikaBot` | método | `SendHandsInteractionStateChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:397` | `BotFirearmControllerHandler` | campo | `_fikaBot` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:398` | `BotFirearmControllerHandler` | campo | `Weapon` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:399` | `BotFirearmControllerHandler` | campo | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:400` | `BotFirearmControllerHandler` | campo | `ConfirmCallback` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:402` | `BotFirearmControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:407` | `BotFirearmControllerHandler` | método | `SendPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:415` | `BotFirearmControllerHandler` | método | `HandleResult` | internal | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs:17` | `InventoryOperationHandler` | método | `Set` | public | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs:26` | `InventoryOperationHandler` | construtor | `InventoryOperationHandler` |  | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs:31` | `InventoryOperationHandler` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs:36` | `InventoryOperationHandler` | campo | `HandleResultDelegate` | public | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs:37` | `InventoryOperationHandler` | campo | `OperationResult` | public | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs:39` | `InventoryOperationHandler` | campo | `_operationId` | private | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs:40` | `InventoryOperationHandler` | campo | `_netId` | private | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs:41` | `InventoryOperationHandler` | campo | `_peer` | private | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs:42` | `InventoryOperationHandler` | campo | `_server` | private | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs:44` | `InventoryOperationHandler` | método | `HandleResult` | public | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs:70` | `InventoryOperationHandler` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BotInventoryOperationHandlerPool.cs:9` | `BotInventoryOperationHandlerPool` | propriedade | `Instance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BotInventoryOperationHandlerPool.cs:14` | `BotInventoryOperationHandlerPool` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BotInventoryOperationHandlerPool.cs:22` | `BotInventoryOperationHandlerPool` | método | `Clear` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BotInventoryOperationHandlerPool.cs:28` | `BotInventoryOperationHandlerPool` | método | `ReturnHandler` | public | |
