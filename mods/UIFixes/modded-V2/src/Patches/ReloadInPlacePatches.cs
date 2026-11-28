using System;
using System.Linq;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace UIFixes;

public static class ReloadInPlacePatches
{
    private static bool IsReloading = false;
    private static MagazineItemClass FoundMagazine = null;
    private static ItemAddress FoundAddress = null;

    public static void Enable()
    {
        // These patch ItemUiContext.ReloadWeapon, which is called from the context menu Reload
        new ReloadInPlacePatch().Enable();
        new ReloadInPlaceFindMagPatch().Enable();
        new ReloadInPlaceFindSpotPatch().Enable();
        new AlwaysSwapPatch().Enable();

        // This patches the firearmsController code when you hit R in raid with an external magazine class
        new SwapIfNoSpacePatch().Enable();
    }

    public class ReloadInPlacePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.ReloadWeapon));
        }

        [PatchPrefix]
        public static void Prefix()
        {
            IsReloading = Settings.SwapMags.Value;
        }

        [PatchPostfix]
        public static void Postfix()
        {
            IsReloading = false;
            FoundMagazine = null;
            FoundAddress = null;
        }
    }

    public class ReloadInPlaceFindMagPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.method_18));
        }

        [PatchPostfix]
        public static void Postfix(MagazineItemClass __result)
        {
            if (__result != null && IsReloading)
            {
                FoundMagazine = __result;
                FoundAddress = FoundMagazine.Parent;
            }
        }
    }

    public class ReloadInPlaceFindSpotPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            Type type = typeof(ItemUiContext).GetNestedTypes().Single(t => t.GetField("currentMagazine") != null); // ItemUiContext.Class2775
            return AccessTools.Method(type, "method_0");
        }

        [PatchPrefix]
        public static void Prefix(StashGridClass grid, ref GStruct154<RemoveOperation> __state)
        {
            if (!Settings.SwapMags.Value)
            {
                return;
            }

            if (grid.Contains(FoundMagazine))
            {
                __state = InteractionsHandlerClass.Remove(FoundMagazine, grid.ParentItem.Owner as TraderControllerClass, false);
            }
        }

        [PatchPostfix]
        public static void Postfix(GStruct154<RemoveOperation> __state)
        {
            if (!Settings.SwapMags.Value || __state.Value == null)
            {
                return;
            }

            if (__state.Succeeded)
            {
                __state.Value.RollBack();
            }
        }
    }

    public class AlwaysSwapPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            Type type = typeof(ItemUiContext).GetNestedTypes().Single(t => t.GetField("func_3") != null); // ItemUiContext.Class2755
            return AccessTools.Method(type, "method_5");
        }

        [PatchPostfix]
        public static void Postfix(GridItemAddress g, ref int __result)
        {
            if (!Settings.AlwaysSwapMags.Value)
            {
                return;
            }

            if (!g.Equals(FoundAddress))
            {
                // Addresses that aren't the found address get massive value increase so found address is sorted first
                __result += 1000;
            }
        }
    }

    public class SwapIfNoSpacePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            if (Plugin.FikaPresent())
            {
                Type type = Type.GetType("Fika.Core.Main.ClientClasses.HandsControllers.FikaClientFirearmController, Fika.Core");
                return AccessTools.Method(type, "ReloadMag");
            }

            return AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.ReloadMag));
        }

        // By default this method will do a series of removes and adds, but not swap, to reload.
        // If there's no space in the rig/pockets, find the spot that the new magazine is currently occupying
        // (including partial overlap in multi-cell pockets) and execute an atomic Swap.
        [PatchPrefix]
        public static bool Prefix(Player.FirearmController __instance, MagazineItemClass magazine, ref ItemAddress itemAddress, Callback callback, Player ____player)
        {
            // If itemAddress isn't null, it already found a place for the current mag, so let it run (unless always swap is enabled)
            if (!Settings.SwapMags.Value || (itemAddress != null && !Settings.AlwaysSwapMags.Value))
            {
                return true;
            }

            if (____player.IsAI)
            {
                return true;
            }

            if (__instance.Blindfire)
            {
                return false;
            }

            // Weapon doesn't currently have a magazine, let the default run (will load one)
            MagazineItemClass currentMagazine = __instance.Weapon.GetCurrentMagazine();
            if (currentMagazine == null)
            {
                return true;
            }

            InventoryController controller = __instance.Weapon.Owner as InventoryController;
            if (controller == null)
            {
                return true;
            }

            ItemAddress magAddress = magazine.Parent;

            // Null address means it couldn't find a spot. Try to remove magazine (temporarily) and find where the old mag fits
            var operation = InteractionsHandlerClass.Remove(magazine, controller, false);
            if (operation.Failed)
            {
                return true;
            }

            ItemAddress candidateAddress = controller.Inventory.Equipment.GetPrioritizedGridsForUnloadedObject(false)
                .Select(grid => grid.FindLocationForItem(currentMagazine))
                .Where(address => address != null)
                .OrderByDescending(address => Settings.AlwaysSwapMags.Value && address.Equals(magAddress)) // Prioritize swapping slot if desired
                .ThenBy(address => address.Grid.GridWidth * address.Grid.GridHeight)
                .FirstOrDefault();

            // ref: CR-01-01 — GetPrioritizedGridsForUnloadedObject(false) never considers the backpack, so if
            // the vest/pockets are full and the new magazine came from the backpack, the spot it just vacated
            // is invisible to the search above. Fallback: only runs when the search above already failed, so
            // it never changes the existing priority/behavior.
            if (candidateAddress == null && magAddress is GridItemAddress gridMagAddress)
            {
                candidateAddress = gridMagAddress.Grid.FindLocationForItem(currentMagazine);
            }

            // Put the magazine back
            operation.Value.RollBack();

            if (candidateAddress == null)
            {
                // Nowhere to put the old magazine at all. Let native run (will drop it on the ground).
                return true;
            }

            // ref: Fix 02 (item 001) & CR-01-02 — When candidateAddress overlaps with magAddress (either 100% same slot or
            // partial overlap in a "half-empty pocket", e.g., a 1x2 mag at (0,1) in a 1x3 pocket with (0,0) free, where
            // FindLocationForItem returns (0,0) != (0,1)), native ReloadMag (`GClass2006.Run`) always fails with
            // GridSpaceTakenError because it moves `currentMagazine` BEFORE removing `magazine`. Performing
            // `InteractionsHandlerClass.Swap` atomically covers both exact and partial overlap.
            if (LocationsOverlap(currentMagazine, candidateAddress, magazine, magAddress))
            {
                ____player.RemoveLeftHandItem(3f);
                ____player.MovementContext.PlayerAnimator.AnimatedInteractions.ForceStopInteractions();
                if (____player.MovementContext.PlayerAnimator.AnimatedInteractions.IsInteractionPlaying)
                {
                    return false;
                }

                if (!__instance.CanStartReload())
                {
                    callback?.Fail("Cant StartReload");
                    return false;
                }

                ItemAddress weaponMagSlotAddress = __instance.Weapon.GetMagazineSlot().CreateItemAddress();
                var swapResult = InteractionsHandlerClass.Swap(magazine, weaponMagSlotAddress, currentMagazine, candidateAddress, controller, true);
                controller.TryRunNetworkTransaction(swapResult, callback);

                return false;
            }

            // Found a genuinely non-overlapping free spot (e.g. in backpack or when AlwaysSwapMags ran with a free 2x2 pocket) —
            // safe for the native Move+Move sequence with full reload animation.
            itemAddress = candidateAddress;
            return true;
        }

        // ref: CR-01-02 — checks whether placing itemA at addressA intersects any grid cell occupied by itemB at addressB
        private static bool LocationsOverlap(Item itemA, ItemAddress addressA, Item itemB, ItemAddress addressB)
        {
            if (addressA is not GridItemAddress gridA || addressB is not GridItemAddress gridB)
            {
                return addressA != null && addressA.Equals(addressB);
            }

            if (gridA.Grid != gridB.Grid)
            {
                return false;
            }

            XYCellSizeStruct sizeA = itemA.CalculateRotatedSize(gridA.LocationInGrid.r);
            XYCellSizeStruct sizeB = itemB.CalculateRotatedSize(gridB.LocationInGrid.r);

            return gridA.LocationInGrid.x < gridB.LocationInGrid.x + sizeB.X &&
                   gridA.LocationInGrid.x + sizeA.X > gridB.LocationInGrid.x &&
                   gridA.LocationInGrid.y < gridB.LocationInGrid.y + sizeB.Y &&
                   gridA.LocationInGrid.y + sizeA.Y > gridB.LocationInGrid.y;
        }
    }
}