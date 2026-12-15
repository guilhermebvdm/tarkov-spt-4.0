using System;
using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TarkovRedLine.Mobility.Core;

namespace TarkovRedLine.Mobility.Patches;

/// <summary>The only patches on at all times: they fire on session start and end, never per frame.</summary>
internal static class SessionPatches
{
    internal static void EnableAll()
    {
        TryEnable(new RaidStartPatch());
        TryEnable(new WorldDestroyPatch());
        TryEnable(new HideoutShowPatch());
        TryEnable(new HideoutHidePatch());
        TryEnable(new HideoutUnloadPatch());
    }

    private static void TryEnable(ModulePatch p)
    {
        try { p.Enable(); }
        catch (Exception ex) { Plugin.Log.LogError($"[TRL-Mobility] Session patch {p.GetType().Name} unavailable: {ex.Message}"); }
    }

    /// <summary>
    /// Nested type of TarkovApplication that controls the hideout (GClass2301 in this build), found by its public methods.
    /// ref: Assembly-CSharp/EFT/TarkovApplication.cs:1308 (HideoutControllerAccess), :415 (UnloadHideout), :461 (HideHideout)
    /// </summary>
    internal static Type HideoutController()
    {
        foreach (Type t in typeof(TarkovApplication).GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
        {
            if (t.GetMethod("HideHideout", BindingFlags.Public | BindingFlags.Instance) != null
                && t.GetMethod("UnloadHideout", BindingFlags.Public | BindingFlags.Instance) != null)
                return t;
        }
        throw new MissingMemberException("TarkovApplication", "hideout controller");
    }
}

internal sealed class RaidStartPatch : ModulePatch
{
    // ref: Assembly-CSharp/EFT/GameWorld.cs:2584 (no override in Assembly-CSharp)
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnGameStarted));

    [PatchPostfix]
    private static void Postfix(GameWorld __instance)
    {
        try
        {
            if (__instance is NarrateGameWorld || __instance is HideoutGameWorld) return; // trader scenes and hideout
            SessionLifecycle.Begin(SessionKind.Raid, __instance);
        }
        catch (Exception ex) { ThrottledLog.Error("raid start", ex); }
    }
}

internal sealed class WorldDestroyPatch : ModulePatch
{
    // ref: Assembly-CSharp/EFT/GameWorld.cs:2111; overrides call base: ClientGameWorld.cs:219-223, ClientNetworkGameWorld.cs:61-65
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnDestroy));

    [PatchPrefix]
    private static void Prefix(GameWorld __instance)
    {
        try
        {
            MobilitySession? s = SessionLifecycle.Current;
            if (s != null && ReferenceEquals(s.World, __instance)) SessionLifecycle.End("world destroyed");
        }
        catch (Exception ex) { ThrottledLog.Error("world destroyed", ex); }
    }
}

internal sealed class HideoutShowPatch : ModulePatch
{
    // ref: Assembly-CSharp/EFT/TarkovApplication.cs:467 (method_10: recreates the GameWorld singleton and the player camera), called at :213
    protected override MethodBase GetTargetMethod() => AccessTools.Method(SessionPatches.HideoutController(), "method_10");

    [PatchPostfix]
    private static void Postfix()
    {
        try
        {
            GameWorld? world = Singleton<GameWorld>.Instance;   // set at TarkovApplication.cs:469
            if (world != null) SessionLifecycle.Begin(SessionKind.Hideout, world);
        }
        catch (Exception ex) { ThrottledLog.Error("hideout shown", ex); }
    }
}

internal sealed class HideoutHidePatch : ModulePatch
{
    // ref: Assembly-CSharp/EFT/TarkovApplication.cs:461
    protected override MethodBase GetTargetMethod() => AccessTools.Method(SessionPatches.HideoutController(), "HideHideout");

    [PatchPostfix]
    private static void Postfix()
    {
        try { if (SessionLifecycle.Current?.Kind == SessionKind.Hideout) SessionLifecycle.End("hideout hidden"); }
        catch (Exception ex) { ThrottledLog.Error("hideout hidden", ex); }
    }
}

internal sealed class HideoutUnloadPatch : ModulePatch
{
    // ref: Assembly-CSharp/EFT/TarkovApplication.cs:415 (async; the prefix runs synchronously before the first await)
    protected override MethodBase GetTargetMethod() => AccessTools.Method(SessionPatches.HideoutController(), "UnloadHideout");

    [PatchPrefix]
    private static void Prefix()
    {
        try { if (SessionLifecycle.Current?.Kind == SessionKind.Hideout) SessionLifecycle.End("hideout unloaded"); }
        catch (Exception ex) { ThrottledLog.Error("hideout unloaded", ex); }
    }
}
