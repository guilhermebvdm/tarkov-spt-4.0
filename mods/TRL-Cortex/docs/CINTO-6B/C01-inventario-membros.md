# Inventário — BeltSlot 2.0.4, PackNStrap 2.0.4 e UseItemsFromAnywhere 1.3.2 — C01

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/gemini-investigacao`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **14** · Linhas: **840**
- Tipos: **15**
- Ocorrências de patch (atributos + alvos): **21**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `packnstrap-src/PackNStrap/PackNStrap.cs` | 58 | PackNStra| C01 | C01 §doc |
| `packnstrap-src/PackNStrap.Core.Items/CustomBeltItemClass.cs` | 197 | CustomBeltItemClass, _003Cget_ItemInteractionButtons_003Ed__| C01 | C01 §doc |
| `packnstrap-src/PackNStrap.Helpers/Common.cs` | 57 | Commo| C01 | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/FindSlotForPickupPatch.cs` | 45 | FindSlotForPickupPatc| C01 | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/GetPrioritizedGridsForUnloadedObjectPatch.cs` | 45 | GetPrioritizedGridsForUnloadedObjectPatc| C01 | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/RegisterCustomItemTypesPatch.cs` | 36 | RegisterCustomItemTypesPatc| C01 | C01 §doc |
| `beltslot-src/BeltSlot.Patches/GetPrioritizedContainersPatch.cs` | 88 | GetPrioritizedContainersPatc| C01 | C01 §doc |
| `beltslot-src/BeltSlot.Patches/GetPrioritizedContainersPackNStrapPatch.cs` | 101 | GetPrioritizedContainersPackNStrapPatc| C01 | C01 §doc |
| `beltslot-src/BeltSlot.Patches/InventoryControllerPatch.cs` | 35 | InventoryControllerPatc| C01 | C01 §doc |
| `beltslot-src/BeltSlot.Patches/ItemViewPatch.cs` | 26 | ItemViewPatc| C01 | C01 §doc |
| `useitems-src/UseItemsAnywhere/Plugin.cs` | 40 | Plugi| C01 | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/ContainerSlotsPatch.cs` | 33 | ContainerSlotsPatc| C01 | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/IsAtReachablePlace.cs` | 21 | IsAtReachablePlac| C01 | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/GetThrowablePriorityGrenadesListPatch.cs` | 58 | GetThrowablePriorityGrenadesListPatc| C01 | C01 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `packnstrap-src/PackNStrap/PackNStrap.cs:17` | class | `PackNStrap` | internal | BaseUnityPlugin | C01 §doc |
| `packnstrap-src/PackNStrap.Core.Items/CustomBeltItemClass.cs:11` | class | `CustomBeltItemClass` | public | SearchableItemItemClass | C01 §doc |
| `packnstrap-src/PackNStrap.Core.Items/CustomBeltItemClass.cs:14` | class | `_003Cget_ItemInteractionButtons_003Ed__2` | private sealed | IEnumerable<EItemInfoButton>, IEnumerable, IEnumerator<EItemInfoButton>, IDisposable, IEnumerator | C01 §doc |
| `packnstrap-src/PackNStrap.Helpers/Common.cs:9` | class | `Common` | public abstract |  | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/FindSlotForPickupPatch.cs:11` | class | `FindSlotForPickupPatch` | internal | ModulePatch | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/GetPrioritizedGridsForUnloadedObjectPatch.cs:13` | class | `GetPrioritizedGridsForUnloadedObjectPatch` | internal | ModulePatch | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/RegisterCustomItemTypesPatch.cs:8` | class | `RegisterCustomItemTypesPatch` | internal | ModulePatch | C01 §doc |
| `beltslot-src/BeltSlot.Patches/GetPrioritizedContainersPatch.cs:10` | class | `GetPrioritizedContainersPatch` | public | ModulePatch | C01 §doc |
| `beltslot-src/BeltSlot.Patches/GetPrioritizedContainersPackNStrapPatch.cs:11` | class | `GetPrioritizedContainersPackNStrapPatch` | public | ModulePatch | C01 §doc |
| `beltslot-src/BeltSlot.Patches/InventoryControllerPatch.cs:8` | class | `InventoryControllerPatch` | public | ModulePatch | C01 §doc |
| `beltslot-src/BeltSlot.Patches/ItemViewPatch.cs:8` | class | `ItemViewPatch` | public | ModulePatch | C01 §doc |
| `useitems-src/UseItemsAnywhere/Plugin.cs:15` | class | `Plugin` | public | BaseUnityPlugin | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/ContainerSlotsPatch.cs:9` | class | `ContainerSlotsPatch` | public | ModulePatch | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/IsAtReachablePlace.cs:9` | class | `IsAtReachablePlace` | public | ModulePatch | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/GetThrowablePriorityGrenadesListPatch.cs:11` | class | `GetThrowablePriorityGrenadesListPatch` | internal | ModulePatch | C01 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `packnstrap-src/PackNStrap.Patches/FindSlotForPickupPatch.cs:15` | `FindSlotForPickupPatch` | alvo | `AccessTools.Method(typeof(GClass3373), "FindSlotToPickUp", new Type[2]` | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/FindSlotForPickupPatch.cs:22` | `FindSlotForPickupPatch` | atributo | `[PatchPostfix]` | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/GetPrioritizedGridsForUnloadedObjectPatch.cs:17` | `GetPrioritizedGridsForUnloadedObjectPatch` | alvo | `AccessTools.Method(typeof(GClass3372), "GetPrioritizedGridsForUnloadedObject")` | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/GetPrioritizedGridsForUnloadedObjectPatch.cs:20` | `GetPrioritizedGridsForUnloadedObjectPatch` | atributo | `[PatchPrefix]` | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/RegisterCustomItemTypesPatch.cs:12` | `RegisterCustomItemTypesPatch` | alvo | `AccessTools.Method(typeof(GClass3381), "Init")` | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/RegisterCustomItemTypesPatch.cs:15` | `RegisterCustomItemTypesPatch` | atributo | `[PatchPostfix]` | C01 §doc |
| `beltslot-src/BeltSlot.Patches/GetPrioritizedContainersPatch.cs:14` | `GetPrioritizedContainersPatch` | alvo | `AccessTools.Method(typeof(GClass3372), "GetPrioritizedContainersForLoot")` | C01 §doc |
| `beltslot-src/BeltSlot.Patches/GetPrioritizedContainersPatch.cs:17` | `GetPrioritizedContainersPatch` | atributo | `[PatchPrefix]` | C01 §doc |
| `beltslot-src/BeltSlot.Patches/GetPrioritizedContainersPackNStrapPatch.cs:15` | `GetPrioritizedContainersPackNStrapPatch` | alvo | `AccessTools.Method(typeof(GClass3372), "GetPrioritizedContainersForLoot")` | C01 §doc |
| `beltslot-src/BeltSlot.Patches/GetPrioritizedContainersPackNStrapPatch.cs:18` | `GetPrioritizedContainersPackNStrapPatch` | atributo | `[PatchPrefix]` | C01 §doc |
| `beltslot-src/BeltSlot.Patches/InventoryControllerPatch.cs:12` | `InventoryControllerPatch` | alvo | `AccessTools.Method(typeof(InventoryController), "ReplaceInventory")` | C01 §doc |
| `beltslot-src/BeltSlot.Patches/InventoryControllerPatch.cs:15` | `InventoryControllerPatch` | atributo | `[PatchPrefix]` | C01 §doc |
| `beltslot-src/BeltSlot.Patches/ItemViewPatch.cs:12` | `ItemViewPatch` | alvo | `AccessTools.Method(typeof(ItemView), "Update")` | C01 §doc |
| `beltslot-src/BeltSlot.Patches/ItemViewPatch.cs:15` | `ItemViewPatch` | atributo | `[PatchPostfix]` | C01 §doc |
| `useitems-src/UseItemsAnywhere/Plugin.cs:29` | `Plugin` | alvo | `AccessTools.Field(typeof(Inventory), "FastAccessSlots")` | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/ContainerSlotsPatch.cs:13` | `ContainerSlotsPatch` | alvo | `AccessTools.PropertyGetter(typeof(InventoryEquipment), "ContainerSlots")` | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/ContainerSlotsPatch.cs:16` | `ContainerSlotsPatch` | atributo | `[PatchPrefix]` | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/IsAtReachablePlace.cs:13` | `IsAtReachablePlace` | alvo | `AccessTools.Method(typeof(InventoryController), "IsAtReachablePlace", (Type[])null, (Type[])null)` | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/IsAtReachablePlace.cs:16` | `IsAtReachablePlace` | atributo | `[PatchPostfix]` | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/GetThrowablePriorityGrenadesListPatch.cs:15` | `GetThrowablePriorityGrenadesListPatch` | alvo | `AccessTools.Method(typeof(GClass3373), "GetThrowablePriorityGrenadesList", (Type[])null, (Type[])null)` | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/GetThrowablePriorityGrenadesListPatch.cs:18` | `GetThrowablePriorityGrenadesListPatch` | atributo | `[PatchPrefix]` | C01 §doc |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `packnstrap-src/PackNStrap/PackNStrap.cs:15` | `[BepInDependency("com.cj.useFromAnywhere", "1.3.2")]` | C01 §doc |
| `packnstrap-src/PackNStrap/PackNStrap.cs:16` | `[BepInPlugin("com.wtt.packnstrap", "WTT-PackNStrap", "2.0.4")]` | C01 §doc |
| `useitems-src/UseItemsAnywhere/Plugin.cs:13` | `[BepInPlugin("com.cj.useFromAnywhere", "Use items anywhere", "1.3.2")]` | C01 §doc |
| `useitems-src/UseItemsAnywhere/Plugin.cs:14` | `[BepInDependency("com.SPT.custom", "4.0.0")]` | C01 §doc |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `packnstrap-src/PackNStrap/PackNStrap.cs:19` | `PackNStrap` | campo | `Instance` | public static | C01 §doc |
| `packnstrap-src/PackNStrap/PackNStrap.cs:21` | `PackNStrap` | campo | `_gameWorld` | private static | C01 §doc |
| `packnstrap-src/PackNStrap/PackNStrap.cs:23` | `PackNStrap` | campo | `Player` | public static | C01 §doc |
| `packnstrap-src/PackNStrap/PackNStrap.cs:25` | `PackNStrap` | campo | `PlayerNickname` | public static | C01 §doc |
| `packnstrap-src/PackNStrap/PackNStrap.cs:27` | `PackNStrap` | campo | `_gameUI` | private static | C01 §doc |
| `packnstrap-src/PackNStrap/PackNStrap.cs:29` | `PackNStrap` | campo | `_playerProfile` | private static | C01 §doc |
| `packnstrap-src/PackNStrap/PackNStrap.cs:31` | `PackNStrap` | campo | `BackEndSession` | public static | C01 §doc |
| `packnstrap-src/PackNStrap/PackNStrap.cs:33` | `PackNStrap` | campo | `PluginPath` | public static readonly | C01 §doc |
| `packnstrap-src/PackNStrap/PackNStrap.cs:35` | `PackNStrap` | método | `Awake` | internal | C01 §doc |
| `packnstrap-src/PackNStrap/PackNStrap.cs:46` | `PackNStrap` | método | `Update` | internal | C01 §doc |
| `packnstrap-src/PackNStrap.Core.Items/CustomBeltItemClass.cs:16` | `_003Cget_ItemInteractionButtons_003Ed__2` | campo | `_003C_003E1__state` | private | C01 §doc |
| `packnstrap-src/PackNStrap.Core.Items/CustomBeltItemClass.cs:18` | `_003Cget_ItemInteractionButtons_003Ed__2` | campo | `_003C_003E2__current` | private | C01 §doc |
| `packnstrap-src/PackNStrap.Core.Items/CustomBeltItemClass.cs:20` | `_003Cget_ItemInteractionButtons_003Ed__2` | campo | `_003C_003El__initialThreadId` | private | C01 §doc |
| `packnstrap-src/PackNStrap.Core.Items/CustomBeltItemClass.cs:22` | `_003Cget_ItemInteractionButtons_003Ed__2` | campo | `_003C_003E4__this` | public | C01 §doc |
| `packnstrap-src/PackNStrap.Core.Items/CustomBeltItemClass.cs:24` | `_003Cget_ItemInteractionButtons_003Ed__2` | campo | `_003C_003E7__wrap1` | private | C01 §doc |
| `packnstrap-src/PackNStrap.Core.Items/CustomBeltItemClass.cs:45` | `_003Cget_ItemInteractionButtons_003Ed__2` | construtor | `_003Cget_ItemInteractionButtons_003Ed__2` |  | C01 §doc |
| `packnstrap-src/PackNStrap.Core.Items/CustomBeltItemClass.cs:69` | `_003Cget_ItemInteractionButtons_003Ed__2` | método | `MoveNext` | private | C01 §doc |
| `packnstrap-src/PackNStrap.Core.Items/CustomBeltItemClass.cs:131` | `_003Cget_ItemInteractionButtons_003Ed__2` | método | `_003C_003Em__Finally1` | private | C01 §doc |
| `packnstrap-src/PackNStrap.Core.Items/CustomBeltItemClass.cs:173` | `CustomBeltItemClass` | campo | `Tag` | public readonly | C01 §doc |
| `packnstrap-src/PackNStrap.Core.Items/CustomBeltItemClass.cs:188` | `CustomBeltItemClass` | construtor | `CustomBeltItemClass` |  | C01 §doc |
| `packnstrap-src/PackNStrap.Helpers/Common.cs:11` | `Common` | método | `GetMagDumpPouches` | public static | C01 §doc |
| `packnstrap-src/PackNStrap.Helpers/Common.cs:48` | `Common` | método | `CanAcceptItems` | public static | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/FindSlotForPickupPatch.cs:13` | `FindSlotForPickupPatch` | método | `GetTargetMethod` | protected override | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/FindSlotForPickupPatch.cs:23` | `FindSlotForPickupPatch` | método | `Postfix` | public static | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/GetPrioritizedGridsForUnloadedObjectPatch.cs:15` | `GetPrioritizedGridsForUnloadedObjectPatch` | método | `GetTargetMethod` | protected override | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/GetPrioritizedGridsForUnloadedObjectPatch.cs:21` | `GetPrioritizedGridsForUnloadedObjectPatch` | método | `PatchPrefix` | public static | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/RegisterCustomItemTypesPatch.cs:10` | `RegisterCustomItemTypesPatch` | método | `GetTargetMethod` | protected override | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/RegisterCustomItemTypesPatch.cs:16` | `RegisterCustomItemTypesPatch` | método | `PatchPostfix` | public static | C01 §doc |
| `packnstrap-src/PackNStrap.Patches/RegisterCustomItemTypesPatch.cs:21` | `RegisterCustomItemTypesPatch` | método | `RegisterCustomTypes` | private static | C01 §doc |
| `beltslot-src/BeltSlot.Patches/GetPrioritizedContainersPatch.cs:12` | `GetPrioritizedContainersPatch` | método | `GetTargetMethod` | protected override | C01 §doc |
| `beltslot-src/BeltSlot.Patches/GetPrioritizedContainersPatch.cs:18` | `GetPrioritizedContainersPatch` | método | `Prefix` | public static | C01 §doc |
| `beltslot-src/BeltSlot.Patches/GetPrioritizedContainersPackNStrapPatch.cs:13` | `GetPrioritizedContainersPackNStrapPatch` | método | `GetTargetMethod` | protected override | C01 §doc |
| `beltslot-src/BeltSlot.Patches/GetPrioritizedContainersPackNStrapPatch.cs:19` | `GetPrioritizedContainersPackNStrapPatch` | método | `Prefix` | public static | C01 §doc |
| `beltslot-src/BeltSlot.Patches/InventoryControllerPatch.cs:10` | `InventoryControllerPatch` | método | `GetTargetMethod` | protected override | C01 §doc |
| `beltslot-src/BeltSlot.Patches/InventoryControllerPatch.cs:16` | `InventoryControllerPatch` | método | `Prefix` | public static | C01 §doc |
| `beltslot-src/BeltSlot.Patches/ItemViewPatch.cs:10` | `ItemViewPatch` | método | `GetTargetMethod` | protected override | C01 §doc |
| `beltslot-src/BeltSlot.Patches/ItemViewPatch.cs:16` | `ItemViewPatch` | método | `Postfix` | private static | C01 §doc |
| `useitems-src/UseItemsAnywhere/Plugin.cs:17` | `Plugin` | campo | `TarkovVersion` | public const | C01 §doc |
| `useitems-src/UseItemsAnywhere/Plugin.cs:19` | `Plugin` | campo | `ExtendedFastAccessSlots` | private static readonly | C01 §doc |
| `useitems-src/UseItemsAnywhere/Plugin.cs:21` | `Plugin` | método | `Awake` | internal | C01 §doc |
| `useitems-src/UseItemsAnywhere/Plugin.cs:34` | `Plugin` | construtor | `Plugin` |  | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/ContainerSlotsPatch.cs:11` | `ContainerSlotsPatch` | método | `GetTargetMethod` | protected override | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/ContainerSlotsPatch.cs:17` | `ContainerSlotsPatch` | método | `PatchPrefix` | public static | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/IsAtReachablePlace.cs:11` | `IsAtReachablePlace` | método | `GetTargetMethod` | protected override | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/IsAtReachablePlace.cs:17` | `IsAtReachablePlace` | método | `Postfix` | private static | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/GetThrowablePriorityGrenadesListPatch.cs:13` | `GetThrowablePriorityGrenadesListPatch` | método | `GetTargetMethod` | protected override | C01 §doc |
| `useitems-src/UseItemsAnywhere.Patches/GetThrowablePriorityGrenadesListPatch.cs:19` | `GetThrowablePriorityGrenadesListPatch` | método | `PatchPrefix` | public static | C01 §doc |
