using System;
using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace UIFixes;

public static class HideoutInitPatches
{
    public static void Enable()
    {
        new HideoutSetInventoryControllerPatch().Enable();
        new HideoutMethod13SafetyPatch().Enable();
    }

    public class HideoutSetInventoryControllerPatch : ModulePatch
    {
        private static Action _pendingDeferredHandler;
        private static bool _isExecutingDeferred;

        protected override MethodBase GetTargetMethod()
        {
            // ref: Assembly-CSharp/HideoutClass.cs:1000
            return AccessTools.Method(
                typeof(HideoutClass),
                nameof(HideoutClass.SetInventoryController)
            );
        }

        [PatchPrefix]
        public static bool Prefix(
            HideoutClass __instance,
            InventoryController inventoryController,
            HealthControllerClass healthController,
            LocalQuestControllerClass questController,
            AbstractAchievementControllerClass achievementsController,
            AbstractPrestigeControllerClass prestigeController,
            GClass3617 dialogController)
        {
            if (_isExecutingDeferred)
            {
                return true;
            }

            // ref: Assembly-CSharp/HideoutClass.cs:483 (Bool_1 = flag de inicialização concluída)
            // ref: Assembly-CSharp/HideoutClass.cs:858 (Bool_1 = true)
            // ref: Assembly-CSharp/HideoutClass.cs:1155 (AreaTemplate_0)
            if (__instance.AreaTemplate_0 == null || !__instance.Bool_1)
            {
                Plugin.Instance.Logger.LogInfo("[UIFixes] Hideout still initializing in background; deferring SetInventoryController until OnInited.");

                if (_pendingDeferredHandler != null)
                {
                    __instance.OnInited -= _pendingDeferredHandler;
                    _pendingDeferredHandler = null;
                }

                _pendingDeferredHandler = () =>
                {
                    try
                    {
                        __instance.OnInited -= _pendingDeferredHandler;
                        _pendingDeferredHandler = null;

                        _isExecutingDeferred = true;
                        __instance.SetInventoryController(
                            inventoryController,
                            healthController,
                            questController,
                            achievementsController,
                            prestigeController,
                            dialogController
                        );
                        Plugin.Instance.Logger.LogInfo("[UIFixes] Deferred SetInventoryController completed successfully.");
                    }
                    catch (Exception ex)
                    {
                        Plugin.Instance.Logger.LogError($"[UIFixes] Error during deferred SetInventoryController: {ex}");
                    }
                    finally
                    {
                        _isExecutingDeferred = false;
                    }
                };

                // ref: Assembly-CSharp/HideoutClass.cs:816 (public event Action OnInited)
                __instance.OnInited += _pendingDeferredHandler;
                return false;
            }

            return true;
        }
    }

    public class HideoutMethod13SafetyPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // ref: Assembly-CSharp/HideoutClass.cs:1145
            return AccessTools.Method(typeof(HideoutClass), nameof(HideoutClass.method_13));
        }

        [PatchPrefix]
        public static bool Prefix(HideoutClass __instance)
        {
            // ref: Assembly-CSharp/HideoutClass.cs:1155
            // Se method_13 for invocado sem AreaTemplate_0, aborta para não estourar AreaTemplate_0.Length
            if (__instance.AreaTemplate_0 == null)
            {
                return false;
            }

            return true;
        }
    }
}

