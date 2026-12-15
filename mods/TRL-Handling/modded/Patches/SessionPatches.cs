using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TarkovRedLine.Handling.Core;

namespace TarkovRedLine.Handling.Patches;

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

    private static void TryEnable(HandlingPatch p)
    {
        try { p.Enable(); }
        catch (Exception ex) { ItemLog.Base.Error($"Patch de ciclo {p.GetType().Name} indisponível: {ex.Message}"); }
    }

    /// <summary>
    /// Controle do hideout: tipo aninhado de TarkovApplication (GClass2301 nesta build; HideoutController na
    /// tabela 4.1, consolidated-mappings.txt:4022). Resolvido pelos métodos públicos HideHideout e UnloadHideout.
    /// ref: Assembly-CSharp/EFT/TarkovApplication.cs:1308 (HideoutControllerAccess), :415, :461.
    /// </summary>
    internal static Type HideoutController()
    {
        foreach (Type t in typeof(TarkovApplication).GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
        {
            if (t.GetMethod("HideHideout", BindingFlags.Public | BindingFlags.Instance) != null
                && t.GetMethod("UnloadHideout", BindingFlags.Public | BindingFlags.Instance) != null)
                return t;
        }
        throw new MissingMemberException("TarkovApplication", "controle do hideout");
    }

    internal static void EndIfWorld(GameWorld world, string reason)
    {
        HandlingSession? s = SessionLifecycle.Current;
        if (s != null && ReferenceEquals(s.World, world)) SessionLifecycle.End(reason);
    }
}

internal sealed class RaidStartPatch : HandlingPatch
{
    public RaidStartPatch() : base(nameof(RaidStartPatch)) { }

    // ref: Assembly-CSharp/EFT/GameWorld.cs:2584 (sem override no Assembly nem no FIKA)
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnGameStarted));

    [PatchPostfix]
    private static void Postfix(GameWorld __instance)
    {
        try
        {
            if (__instance is NarrateGameWorld || __instance is HideoutGameWorld) return; // cenas de comerciante e hideout
            SessionLifecycle.Begin(SessionKind.Raid, __instance);
        }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "início da raid", ex); }
    }
}

/// <summary>
/// PA-01-04: fim principal. Na raid o Dispose roda antes do Destroy (TarkovApplication.cs:3076-3078 → GameWorld.cs:2179-2190
/// descarta os jogadores); no hideout só há Dispose (TarkovApplication.cs:309-313, :434).
/// Overrides do FIKA chamam a base: FikaClientGameWorld.cs:121-123, FikaHostGameWorld.cs:109-111.
/// </summary>
internal sealed class WorldDisposePatch : HandlingPatch
{
    public WorldDisposePatch() : base(nameof(WorldDisposePatch)) { }

    // ref: Assembly-CSharp/EFT/GameWorld.cs:2115
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(GameWorld), nameof(GameWorld.Dispose));

    [PatchPrefix]
    private static void Prefix(GameWorld __instance)
    {
        try { SessionPatches.EndIfWorld(__instance, "mundo descartado"); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "fim da sessão (descarte)", ex); }
    }
}

internal sealed class WorldDestroyPatch : HandlingPatch
{
    public WorldDestroyPatch() : base(nameof(WorldDestroyPatch)) { }

    // Reserva. ref: Assembly-CSharp/EFT/GameWorld.cs:2111; overrides chamam a base: ClientGameWorld.cs:219-223,
    // ClientNetworkGameWorld.cs:61-65.
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnDestroy));

    [PatchPrefix]
    private static void Prefix(GameWorld __instance)
    {
        try { SessionPatches.EndIfWorld(__instance, "mundo destruído"); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "fim da sessão (destruição)", ex); }
    }
}

internal sealed class HideoutShowPatch : HandlingPatch
{
    public HideoutShowPatch() : base(nameof(HideoutShowPatch)) { }

    // ref: Assembly-CSharp/EFT/TarkovApplication.cs:467 (method_10: recria o singleton do mundo e a câmera)
    protected override MethodBase GetTargetMethod() => AccessTools.Method(SessionPatches.HideoutController(), "method_10");

    [PatchPostfix]
    private static void Postfix(GameWorld ___GameWorld_0)   // PA-01-14: campo público GameWorld_0, TarkovApplication.cs:166
    {
        try { if (___GameWorld_0 != null) SessionLifecycle.Begin(SessionKind.Hideout, ___GameWorld_0); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "hideout aberto", ex); }
    }
}

internal sealed class HideoutHidePatch : HandlingPatch
{
    public HideoutHidePatch() : base(nameof(HideoutHidePatch)) { }

    // ref: Assembly-CSharp/EFT/TarkovApplication.cs:461
    protected override MethodBase GetTargetMethod() => AccessTools.Method(SessionPatches.HideoutController(), "HideHideout");

    [PatchPostfix]
    private static void Postfix()
    {
        try { if (SessionLifecycle.Current?.Kind == SessionKind.Hideout) SessionLifecycle.End("hideout fechado"); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "hideout fechado", ex); }
    }
}

internal sealed class HideoutUnloadPatch : HandlingPatch
{
    public HideoutUnloadPatch() : base(nameof(HideoutUnloadPatch)) { }

    // ref: Assembly-CSharp/EFT/TarkovApplication.cs:415 (async; prefix roda antes do primeiro await)
    protected override MethodBase GetTargetMethod() => AccessTools.Method(SessionPatches.HideoutController(), "UnloadHideout");

    [PatchPrefix]
    private static void Prefix()
    {
        try { if (SessionLifecycle.Current?.Kind == SessionKind.Hideout) SessionLifecycle.End("hideout descarregado"); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "hideout descarregado", ex); }
    }
}
