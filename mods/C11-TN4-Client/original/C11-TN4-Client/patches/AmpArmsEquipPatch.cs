using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;
using C11_TN4_Client.amp_arms;
using UnityEngine;

namespace C11_TN4_Client.Patches
{
    internal class AmpArmsEquipPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(PlayerBody.EquipmentSlotClass).GetMethod(
                "method_4",
                BindingFlags.Public | BindingFlags.Instance
            );
        }

        [PatchPostfix]
        private static void PatchPostfix(PlayerBody.EquipmentSlotClass __instance,
            PlayerBody playerBody, GameObject model)
        {
            if (__instance.EquipmentSlot != EquipmentSlot.Headwear) return;

            var containedItem = __instance.ContainedItem?.Value;
            if (containedItem == null) return;
            
            string helmetTemplateId = containedItem.TemplateId;
            if (!C11Plugin.HelmetConfigs.TryGetValue(helmetTemplateId, out var cfg)) return;

            var helmet = containedItem as CompoundItem;
            if (helmet == null) return;

            // Ensure we don't attach duplicate watchers
            var manager = model.GetComponent<HelmetMountManager>();
            if (manager == null) 
            {
                manager = model.AddComponent<HelmetMountManager>();
            }
            
            manager.Init(helmet, cfg);
            C11Plugin.DebugLog($"[AmpArmsEquipPatch] Attached dynamic Mount Manager to {helmetTemplateId}");
        }
    }
}