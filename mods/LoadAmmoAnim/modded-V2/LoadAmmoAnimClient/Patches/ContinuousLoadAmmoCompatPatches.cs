using BepInEx.Bootstrap;
using Comfort.Common;
using EFT;
using HarmonyLib;
using Manimal.LoadAmmoAnim.CustomEFTData;
using Manimal.LoadAmmoAnim.Diagnostics;
using SPT.Reflection.Patching;
using System;
using System.Linq;
using System.Reflection;

namespace Manimal.LoadAmmoAnim.Patches
{
    // compat shim for ContinuousLoadAmmo (com.ozen.continuousloadammo).
    // CLA listens for OnHandsControllerChanged and cancels its loading session whenever
    // the hands controller swaps to anything other than empty hands. our Proceed swaps
    // to LoadAmmoBundleController which trips that listeneri b these patches keep CLA
    // from killing our session and prevent it from yanking our bundle mid-load.
    internal static class ContinuousLoadAmmoCompat
    {
        private const string ClaGuid = "com.ozen.continuousloadammo";

        public static bool IsInstalled =>
            Chainloader.PluginInfos.ContainsKey(ClaGuid);

        public static void EnablePatches()
        {
            Plugin.LogSource.LogInfo("[LoadAmmoAnim] ContinuousLoadAmmo detectado, habilitando patches de compatibilidade.");
            new ClaSetEmptyHandsPatch().Enable();
            new ClaStopOnHandsChangePatch().Enable();
            new ClaTrySetLastEquippedWeaponPatch().Enable();
        }
    }

    // CLA calls SetEmptyHands(null) to put the gun away before its loading anim starts.
    // while were actively loading we block it so it cant race our Proceed.
    public class ClaSetEmptyHandsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player), "SetEmptyHands",
                new[] { typeof(Callback<GInterface198>) });

        [PatchPrefix]
        public static bool Prefix(Player __instance)
        {
            if (!__instance.IsYourPlayer) return true;
            var session = LoadAmmoAnimState.TryGet(__instance);
            if (session != null && session.IsLoading)
            {
                // diagnostics only: shows how long the session has been alive (stuck-session detector).
                HandsDiag.LogSetEmptyHandsBloqueado(__instance, session);
                return false;
            }
            return true;
        }
    }

    // suppresses CLA's StopLoadingOnHandsChange while our anim is active, but only for the
    // swaps we cause ourselves (our bundle controller, or the weapon coming back). without
    // this, it fires every time we Proceed into our bundle controller and kills the session
    // after bullet 1. any other controller (eating, healing, grenade...) is a foreign hands
    // action: let CLA cancel the load so the action runs cleanly and the anim aborts with it.
    public class ClaStopOnHandsChangePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // CLA lives in a different assembly, so we look it up at runtime instead
            // of taking a hard reference to it.
            var claType = AccessTools.TypeByName("ContinuousLoadAmmo.Controllers.LoadAmmoController");

            if (claType == null)
            {
                Plugin.LogSource?.LogWarning("[LoadAmmoAnim] CLA compat: could not find LoadAmmoController type.");
                return null;
            }

            var method = AccessTools.Method(claType, "StopLoadingOnHandsChange");

            if (method == null)
                Plugin.LogSource?.LogWarning("[LoadAmmoAnim] CLA compat: could not find StopLoadingOnHandsChange method.");

            return method;
        }

        [PatchPrefix]
        public static bool Prefix(Player.AbstractHandsController newHands)
        {
            // CLA only manages the local player. block when our local anim is active.
            var player = Singleton<GameWorld>.Instance?.MainPlayer;
            if (player == null) return true;
            var session = LoadAmmoAnimState.TryGet(player);
            if (session == null || !session.IsOurAnimation) return true;

            return !(newHands is LoadAmmoBundleController || newHands is Player.FirearmController);
        }
    }

    // CLA calls TrySetLastEquippedWeapon when its session is wrapping up. thats our
    // cue to tear our anim down so we dont fight CLA for the weapon equip.
    public class ClaTrySetLastEquippedWeaponPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player), "TrySetLastEquippedWeapon",
                new[] { typeof(bool), typeof(Callback) });

        [PatchPrefix]
        public static void Prefix(Player __instance)
        {
            if (!__instance.IsYourPlayer) return;
            var session = LoadAmmoAnimState.TryGet(__instance);
            if (session == null || !session.IsOurAnimation) return;

            session.IsOurAnimation = false;
            HandsDiag.Begin(__instance, "interrompido", "teardown-a-pedido-do-CLA"); // diagnostics only, single line
            LoadAmmoAnimDriver.StopAnimationInstantly(__instance);
        }
    }
}
