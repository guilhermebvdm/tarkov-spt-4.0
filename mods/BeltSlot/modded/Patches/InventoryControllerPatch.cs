using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace BeltSlot.Patches
{
    // ref: CR-02-04 - Patch experimental herdado do upstream; mantido deliberadamente inativo (não registrado em Awake)
    // para preservar a execução canônica de ReplaceInventory no EFT 0.16.9 / SPT 4.0 evitando o antipattern AP-04.
    public class InventoryControllerPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InventoryController), nameof(InventoryController.ReplaceInventory));
        }

        [PatchPrefix]
        public static bool Prefix(InventoryController __instance, Inventory newInventory)
        {
            if (__instance.Inventory != null)
            {
                __instance.RemoveItemEvent -= __instance.Inventory.UpdateTotalWeight;
                __instance.AddItemEvent -= __instance.Inventory.UpdateTotalWeight;
                __instance.RefreshItemEvent -= __instance.Inventory.UpdateTotalWeight;
                __instance.Inventory = null;
            }
            __instance.Inventory = newInventory;
            __instance.RemoveItemEvent += __instance.Inventory.UpdateTotalWeight;
            __instance.AddItemEvent += __instance.Inventory.UpdateTotalWeight;
            __instance.RefreshItemEvent += __instance.Inventory.UpdateTotalWeight;
            if (__instance.Inventory.Stash != null && __instance.Inventory.Stash.CurrentAddress == null)
            {
                __instance.Inventory.Stash.CurrentAddress = __instance.CreateItemAddress();
            }
            return false;
        }
    }
}
