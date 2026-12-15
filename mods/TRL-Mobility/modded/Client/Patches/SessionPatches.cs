using System;
using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TarkovRedLine.Mobility.Core;

namespace TarkovRedLine.Mobility.Patches;

/// <summary>
/// Base of every TRL-Mobility patch. SPT's ModulePatch uses the short class name as the Harmony id and
/// Disable() unpatches everything under that id on the target, so two mods with a patch class of the same
/// name would turn off each other's patch. The id gets the mod GUID as prefix.
/// </summary>
internal abstract class MobilityPatch : ModulePatch
{
    protected MobilityPatch(string name) : base(Plugin.Guid + "." + name) { }
}

/// <summary>The only patches on at all times: they fire on session start and end, never per frame.</summary>
internal static class SessionPatches
{
    internal static void EnableAll()
    {
        TryEnable(new RaidStartPatch());
        TryEnable(new WorldDisposePatch());
        TryEnable(new WorldDestroyPatch());
        TryEnable(new HideoutShowPatch());
        TryEnable(new HideoutHidePatch());
        TryEnable(new HideoutUnloadPatch());
    }

    private static void TryEnable(ModulePatch p)
    {
        try { p.Enable(); }
        catch (Exception ex) { ItemLog.Base.Error($"Session patch {p.GetType().Name} unavailable: {ex.Message}"); }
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

internal sealed class RaidStartPatch : MobilityPatch
{
    public RaidStartPatch() : base(nameof(RaidStartPatch)) { }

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
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "raid start", ex); }
    }
}

internal sealed class WorldDisposePatch : MobilityPatch
{
    public WorldDisposePatch() : base(nameof(WorldDisposePatch)) { }

    // ref: Assembly-CSharp/EFT/GameWorld.cs:2115. Raid end: the world is registered for disposal before the delegate that destroys its GameObject
    // (TarkovApplication.cs:2734-2740; disposal order not verified in game), so players should still exist here. Overrides call base: ClientGameWorld.cs:324-328,
    // FIKA FikaClientGameWorld.cs:121-123 and FikaHostGameWorld.cs:109-111. Also called when loading is cancelled (:2744, :2750).
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(GameWorld), nameof(GameWorld.Dispose));

    [PatchPrefix]
    private static void Prefix(GameWorld __instance)
    {
        try
        {
            MobilitySession? s = SessionLifecycle.Current;
            if (s != null && ReferenceEquals(s.World, __instance)) SessionLifecycle.End("world disposed");
        }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "world disposed", ex); }
    }
}

internal sealed class WorldDestroyPatch : MobilityPatch
{
    public WorldDestroyPatch() : base(nameof(WorldDestroyPatch)) { }

    // Backup end signal (End is idempotent). ref: Assembly-CSharp/EFT/GameWorld.cs:2111; overrides call base: ClientGameWorld.cs:219-223, ClientNetworkGameWorld.cs:61-65
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnDestroy));

    [PatchPrefix]
    private static void Prefix(GameWorld __instance)
    {
        try
        {
            MobilitySession? s = SessionLifecycle.Current;
            if (s != null && ReferenceEquals(s.World, __instance)) SessionLifecycle.End("world destroyed");
        }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "world destroyed", ex); }
    }
}

internal sealed class HideoutShowPatch : MobilityPatch
{
    public HideoutShowPatch() : base(nameof(HideoutShowPatch)) { }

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
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "hideout shown", ex); }
    }
}

internal sealed class HideoutHidePatch : MobilityPatch
{
    public HideoutHidePatch() : base(nameof(HideoutHidePatch)) { }

    // ref: Assembly-CSharp/EFT/TarkovApplication.cs:461-465. Prefix, not postfix: HideHideout calls ApplyChanges() first,
    // and an exception there would skip a postfix and leave the hideout session open.
    protected override MethodBase GetTargetMethod() => AccessTools.Method(SessionPatches.HideoutController(), "HideHideout");

    [PatchPrefix]
    private static void Prefix()
    {
        try { if (SessionLifecycle.Current?.Kind == SessionKind.Hideout) SessionLifecycle.End("hideout hidden"); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "hideout hidden", ex); }
    }
}

internal sealed class HideoutUnloadPatch : MobilityPatch
{
    public HideoutUnloadPatch() : base(nameof(HideoutUnloadPatch)) { }

    // ref: Assembly-CSharp/EFT/TarkovApplication.cs:415 (async; the prefix runs synchronously before the first await)
    protected override MethodBase GetTargetMethod() => AccessTools.Method(SessionPatches.HideoutController(), "UnloadHideout");

    [PatchPrefix]
    private static void Prefix()
    {
        try { if (SessionLifecycle.Current?.Kind == SessionKind.Hideout) SessionLifecycle.End("hideout unloaded"); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "hideout unloaded", ex); }
    }
}
