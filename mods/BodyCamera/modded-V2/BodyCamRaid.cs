using System;
using System.Collections.Generic;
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

        private static readonly List<string> _held = new List<string>();

        internal static void RaidTeardown(GameWorld world)
        {
            // ref: CR-01-07 — one try per step, so a step that throws on a half-destroyed world
            // does not skip the steps after it.
            Step("camera", BodyCamLateUpdatePatch.DeactivateAll);   // also restores Tarkov's camera pose once (AUD-01-25)
            Step("states", BodyCamLateUpdatePatch.ClearStates);
            Step("world", () =>
            {
                Plugin.StartedWorld = null;
                Plugin.ClearRaidWorld();   // ref: CR-01-02
            });
            Step("left hand", BodyCamLeftHand.Clear);
            Step("overlay", BodyCamOverlay.ClearRaid);
            Step("lens", BodyCamLens.ReleaseTextures);
            Step("beep", BodyCamBeep.ResetAudio);
            Step("sounds", BodyCamSounds.StopAll);
            Step("breath", BodyCamBreath.StopAll);
            Step("ammo check", () => BodyCamMagCheck.FromAmmoCheck = false);
            Step("recoil", () =>
            {
                BodyCamRecoil.ClearLocalCache();
                BodyCamRecoil.ResetForRaid();   // ref: CR-01-02 — also clears BodyCamMagCheck (Reset)
            });
            Step("gun cam", BodyCamGunCam.ClearRaid);   // ref: CR-01-02
            Step("action look", BodyCamActionLook.Reset);   // item 003

            int id = world != null ? world.GetInstanceID() : 0;

            if (id != 0 && id == _loggedWorldId)
                return;

            _loggedWorldId = id;

            if (Plugin.DebugLogging != null && Plugin.DebugLogging.Value)
                Plugin.Log.LogInfo(Diagnostic());
        }

        private static void Step(string name, Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                BodyCamLogThrottle.Error("teardown " + name, "[BodyCamera] Raid teardown error (" + name + "): " + ex);
            }
        }

        internal static void OnRaidStart()
        {
            _loggedWorldId = 0;

            // Load the lens shader at raid start instead of on the first lens frame.
            if (BodyCamLens.CfgEnabled != null && BodyCamLens.CfgEnabled.Value)
                BodyCamLensBundle.EnsureLoaded();
        }

        // ref: CR-01-03 — built after the cleanup, so it reports what the cleanup failed to release.
        // Each class answers with plain reference checks (not Unity's ==), because a destroyed object
        // still held by a static field keeps its C# side alive.
        internal static string Diagnostic()
        {
            int sounds = BodyCamSounds.PlayingCount() + BodyCamBreath.PlayingCount();

            _held.Clear();
            if (Plugin.HoldsRaidObjects) _held.Add("Plugin");
            if (BodyCamLeftHand.HoldsPlayer) _held.Add("LeftHand");
            if (BodyCamGunCam.HoldsRaidObjects) _held.Add("GunCam");
            if (BodyCamMagCheck.HoldsRaidObjects) _held.Add("MagCheck");
            if (BodyCamRecoil.HoldsRaidObjects) _held.Add("Recoil");
            if (BodyCamSounds.HoldsRaidObjects) _held.Add("Sounds");
            if (BodyCamBreath.HoldsRaidObjects) _held.Add("Breath");
            if (BodyCamActionLook.HoldsRaidObjects) _held.Add("ActionLook");

            return "[BodyCamera] Raid end: sources playing=" + sounds +
                   ", holds=" + (_held.Count == 0 ? "none" : string.Join("+", _held)) +
                   ", camera states=" + BodyCamLateUpdatePatch.StateCount +
                   ", lens VRAM bytes=" + BodyCamLens.HeldBytes();
        }
    }

    internal sealed class BodyCamWorldDestroyPatch : ModulePatch
    {
        // ref: Assembly-CSharp/EFT/GameWorld.cs:2111 — overrides call base (ClientGameWorld.cs:219,
        // ClientNetworkGameWorld.cs:61). FIKA's game worlds derive from ClientLocalGameWorld and do not
        // override OnDestroy (ref: CR-01-11).
        protected override MethodBase GetTargetMethod()
        {
            return typeof(GameWorld).GetMethod("OnDestroy", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        }

        [PatchPostfix]
        private static void Postfix(GameWorld __instance)
        {
            // ref: CR-01-05 — the hideout and the narrate world are GameWorlds too; once a raid has started,
            // only the destruction of that raid's world ends it. Without a started raid the InRaid -> false
            // transition in Plugin.Update still runs the cleanup.
            if (!ReferenceEquals(Plugin.StartedWorld, null) && !ReferenceEquals(__instance, Plugin.StartedWorld))
                return;

            BodyCamRaid.RaidTeardown(__instance);
        }
    }
}
