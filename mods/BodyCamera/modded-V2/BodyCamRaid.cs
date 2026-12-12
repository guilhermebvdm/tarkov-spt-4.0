using System;
using System.Reflection;
using EFT;
using SPT.Reflection.Patching;

namespace BodyCamera
{
    // ref: AUD-01-03, AUD-01-15, AUD-01-21, AUD-01-22 — releases everything BodyCam keeps from a raid.
    // Called from two places: GameWorld.OnDestroy (BodyCamWorldDestroyPatch) and the InRaid -> false transition
    // (Plugin.Update). The cleanup runs in full on every call (it is cheap); only the diagnostic line is limited
    // to once per raid. There is no hook on BaseLocalGame.Stop on purpose (PA-01-01): Stop starts a 1 s fade
    // (BaseLocalGame-1.cs:1038) during which the camera keeps running and would recreate the cleared state.
    internal static class BodyCamRaid
    {
        // PA-01-02: only the instance id, never the GameWorld itself (would keep the raid alive in the menu).
        private static int _loggedWorldId;

        internal static void RaidTeardown(GameWorld world)
        {
            try
            {
                BodyCamLateUpdatePatch.DeactivateAll();   // also restores Tarkov's camera pose once (AUD-01-25)
                BodyCamLateUpdatePatch.ClearStates();
                Plugin.StartedWorld = null;
                BodyCamLeftHand.Clear();
                BodyCamOverlay.ClearRaid();
                BodyCamLens.ReleaseTextures();
                BodyCamBeep.ResetAudio();
                BodyCamSounds.StopAll();
                BodyCamBreath.StopAll();
                BodyCamMagCheck.FromAmmoCheck = false;
                BodyCamRecoil.ClearLocalCache();
            }
            catch (Exception ex)
            {
                BodyCamLogThrottle.Error("teardown", "[BodyCamera] Raid teardown error: " + ex);
            }

            int id = world != null ? world.GetInstanceID() : 0;

            if (id != 0 && id == _loggedWorldId)
                return;

            _loggedWorldId = id;

            if (Plugin.DebugLogging != null && Plugin.DebugLogging.Value)
                Plugin.Log.LogInfo(Diagnostic());
        }

        internal static void OnRaidStart()
        {
            _loggedWorldId = 0;

            // Load the lens shader at raid start instead of on the first lens frame.
            if (BodyCamLens.CfgEnabled != null && BodyCamLens.CfgEnabled.Value)
                BodyCamLensBundle.EnsureLoaded();
        }

        internal static string Diagnostic()
        {
            int sounds = BodyCamSounds.PlayingCount() + BodyCamBreath.PlayingCount();

            return "[BodyCamera] Raid end: sources playing=" + sounds +
                   ", holds player=" + (BodyCamLeftHand.HoldsPlayer || Plugin.StartedWorld != null) +
                   ", camera states=" + BodyCamLateUpdatePatch.StateCount +
                   ", lens VRAM bytes=" + BodyCamLens.HeldBytes();
        }
    }

    internal sealed class BodyCamWorldDestroyPatch : ModulePatch
    {
        // ref: Assembly-CSharp/EFT/GameWorld.cs:2111 — overrides call base (ClientGameWorld.cs:219,
        // ClientNetworkGameWorld.cs:61); FIKA does not derive from GameWorld.
        protected override MethodBase GetTargetMethod()
        {
            return typeof(GameWorld).GetMethod("OnDestroy", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        }

        [PatchPostfix]
        private static void Postfix(GameWorld __instance)
        {
            BodyCamRaid.RaidTeardown(__instance);
        }
    }
}
