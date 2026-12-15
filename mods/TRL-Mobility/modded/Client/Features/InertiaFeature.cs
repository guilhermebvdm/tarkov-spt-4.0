using System;
using System.Collections.Generic;
using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TarkovRedLine.Mobility.Core;
using TarkovRedLine.Mobility.Patches;
using UnityEngine;

namespace TarkovRedLine.Mobility.Features;

/// <summary>
/// Item 006 (C5 of StancesAndMobility, redone): heavier body inertia, weapon untouched.
/// The old patch targeted BasePhysicalClass.OnWeightUpdated, which the player's and the bots' PlayerPhysicalClass
/// override without calling base (PlayerPhysicalClass.cs:951): it never reached them (reanalysis finding 1).
/// How the game uses inertia (read in the code, not measured):
/// - PlayerPhysicalClass.OnWeightUpdated (:951-990) computes Physical.Inertia from the weight, then the body values
///   SprintAcceleration, PreSprintAcceleration, MoveSideInertia, MoveDiagonalInertia, and raises
///   WeightRelatedValuesUpdated (method_3, BasePhysicalClass.cs:900) BEFORE returning;
/// - MovementContext.WeightRelatedValuesUpdated (MovementContext.cs:1931-1942), on that event, computes the weapon's
///   WeaponFlipSpeed and the body's TiltInertia, WalkInertia, SprintBrakeInertia;
/// - the rest of the body readers read Physical.Inertia when they run (MovementContext.Inertia getter :648, sprint
///   turn curve :2548, prone and jump in RunStateClass/JumpLandingStateClass).
/// So a postfix on PlayerPhysicalClass.OnWeightUpdated runs after the weapon value was computed with the game's
/// inertia: it writes the adjusted inertia and recomputes only the body values. The global curve
/// EFTHardSettings.MovementAccelerationRange is left to the game (every character rewrites it on its own weight
/// change; reanalysis §5.3 risk b). No getter patch, so the inlining risk of §5.3 (a) does not apply.
/// Adjusted = max(I, I + strength x (cap - I)), I = the game's inertia, which already counts the weight: light, smaller
/// as the weight goes up, and nothing once the game itself is past the cap (user request, 2026-12-14 23:39).
/// The cap stays below 1 because the game's sprint acceleration is 1 - inertia (SprintAccelerationLimits 1..0,
/// MovementContext.SprintAcceleration :2546): at 1 the sprint never gets past its starting speed.
/// A character on FIKA's NoInertiaMovementContext ("Use Inertia" off in FIKA) is left alone (§5.3 risk c).
/// </summary>
internal static class Inertia
{
    internal static float Strength;
    internal static float Cap;
    internal static PlayerPhysicalClass? Own;
    internal static readonly HashSet<PlayerPhysicalClass> Bots = new HashSet<PlayerPhysicalClass>();
    internal static ItemLog Log = null!;
    internal static int Slot;
    internal static readonly SharedPatchSet Patch = new SharedPatchSet(new InertiaWeightPatch());

    internal static bool Applies(PlayerPhysicalClass ph) => ReferenceEquals(ph, Own) || (Bots.Count > 0 && Bots.Contains(ph));

    internal static bool Refresh()
    {
        if (!EssentialValues.TryGet("inertia.strength", out EssentialValue v) || !EssentialValues.TryGet("inertia.cap", out EssentialValue cap)) return false;
        Strength = Mathf.Clamp01(v.Apply(Plugin.Cfg.InertiaStrengthAdjust.Value));
        Cap = Mathf.Clamp(cap.Apply(Plugin.Cfg.InertiaCapAdjust.Value), 0f, 0.9f);
        if (Log.On) Log.Debug($"Inertia strength {Strength:F2} (base {v.Base}), cap {Cap:F2} (base {cap.Base}).");
        return true;
    }

    /// <summary>Makes the game recompute the weight values (with the postfix on, the adjusted ones; off, the game's).</summary>
    internal static void Recompute(PlayerPhysicalClass? ph)
    {
        if (ph == null || !Alive(ph)) return;   // a dead character already dropped its weight values: the call would throw (review R-13)
        try { ph.OnWeightUpdated(); }
        catch (Exception ex) { ThrottledLog.Error(Log, "inertia recompute", ex); }
    }

    internal static bool Alive(PlayerPhysicalClass ph)
    {
        Player? p = ph.Player_0;
        return p != null && p.HealthController != null && p.HealthController.IsAlive;
    }

    internal static void PruneDead() => Bots.RemoveWhere(x => !Alive(x));

    /// <summary>Own last: each weight update rewrites the game's one global acceleration curve (review R-15).</summary>
    internal static void RecomputeAll()
    {
        PruneDead();
        foreach (PlayerPhysicalClass ph in Bots) Recompute(ph);
        Recompute(Own);
    }

    internal static void Apply(PlayerPhysicalClass ph)
    {
        Player? p = ph.Player_0;
        MovementContext? mc = p != null ? p.MovementContext : null;
        if (mc == null || mc.GetType().Name == "NoInertiaMovementContext") return;
        float native = ph.Inertia;
        float adj = Mathf.Max(native, native + Strength * (Cap - native));
        if (Mathf.Approximately(adj, native)) return;
        var s = Singleton<BackendConfigSettingsClass>.Instance.Inertia;
        ph.Inertia = adj;
        ph.SprintAcceleration = GClass2298.InverseLerp(s.SprintAccelerationLimits, adj);
        ph.PreSprintAcceleration = GClass2298.Evaluate(s.PreSprintAccelerationLimits, adj);
        ph.MoveSideInertia = GClass2298.Evaluate(s.SideTime, adj);
        ph.MoveDiagonalInertia = GClass2298.Evaluate(s.DiagonalTime, adj);
        mc.TiltInertia = EFTHardSettings.Instance.InertiaTiltCurve.Evaluate(adj);
        mc.WalkInertia = GClass2298.Evaluate(s.WalkInertia, adj);
        mc.SprintBrakeInertia = GClass2298.Evaluate(s.SprintBrakeInertia, adj);
        if (Log.On) Log.Debug($"{(ReferenceEquals(ph, Own) ? "Own character" : "Bot " + (p!.Profile?.Nickname ?? "?"))}: inertia {native:F2} -> {adj:F2}.");
    }
}

internal sealed class InertiaFeature : Feature
{
    internal static InertiaFeature? Instance;
    private bool _holding;

    internal InertiaFeature() : base(ItemLog.For("M-006", "Inertia"))
    {
        Instance = this;
        Inertia.Log = Log;
        Inertia.Slot = CostSlot;
    }

    internal override string Id => "Body Inertia";
    internal override bool ToggleOn => Plugin.Cfg.InertiaOn.Value;

    protected override void OnEnable(MobilitySession session)
    {
        if (!Inertia.Refresh()) throw new InvalidOperationException("server answer has no inertia.strength/inertia.cap (older TRL-Mobility-Server?)");
        if (session.LocalPlayer!.Physical is not PlayerPhysicalClass ph) throw new InvalidOperationException("own character has no PlayerPhysicalClass");
        Inertia.Patch.Acquire();
        _holding = true;
        Inertia.Own = ph;
        Inertia.Recompute(ph);
        if (session.LocalPlayer.MovementContext?.GetType().Name == "NoInertiaMovementContext")
            Log.Info("FIKA \"Use Inertia\" is off for this character: the game's no-inertia mode wins, nothing changed.");
        else
            Log.Info($"Own character: inertia strength {Inertia.Strength:F2}, cap {Inertia.Cap:F2}.");
    }

    protected override void OnDisable()
    {
        PlayerPhysicalClass? ph = Inertia.Own;
        Inertia.Own = null;
        Inertia.Recompute(ph);   // with Own cleared, the postfix leaves it alone: the game's values come back
        if (_holding) { Inertia.Patch.Release(); _holding = false; }
    }
}

/// <summary>Bots simulated by this machine, by its "Bots Too" key (same design as items 003 and 009).</summary>
internal sealed class BotInertiaFeature : Feature
{
    internal static BotInertiaFeature? Instance;
    private GameWorld? _world;
    private MobilitySession? _session;
    private bool _holding;

    internal BotInertiaFeature() : base(ItemLog.For("M-006", "Inertia")) { Instance = this; }

    internal override string Id => "Body Inertia (Bots)";
    internal override bool ToggleOn => Plugin.Cfg.InertiaBotsToo.Value && Plugin.Cfg.InertiaOn.Value;
    internal override bool NeedsLocalPlayer => false;

    protected override void OnEnable(MobilitySession session)
    {
        if (!Inertia.Refresh()) throw new InvalidOperationException("server answer has no inertia.strength/inertia.cap (older TRL-Mobility-Server?)");
        Inertia.Patch.Acquire();
        _holding = true;
        _session = session;
        _world = session.World;
        List<Player> list = _world.AllAlivePlayersList;
        for (int i = 0; i < list.Count; i++) TryAdd(list[i]);
        Inertia.Recompute(session.LocalPlayer?.Physical as PlayerPhysicalClass);   // own last (review R-15)
        _world.OnPersonAdd += OnPersonAdd;
        Log.Info($"Bots simulated here: {Inertia.Bots.Count} now; new bots get the same inertia.");
    }

    protected override void OnDisable()
    {
        if (_world != null) _world.OnPersonAdd -= OnPersonAdd;
        _world = null;
        var gone = new List<PlayerPhysicalClass>(Inertia.Bots);
        Inertia.Bots.Clear();
        for (int i = 0; i < gone.Count; i++) Inertia.Recompute(gone[i]);
        Inertia.Recompute(_session?.LocalPlayer?.Physical as PlayerPhysicalClass);   // own last (review R-15)
        _session = null;
        if (_holding) { Inertia.Patch.Release(); _holding = false; }
    }

    private void OnPersonAdd(IPlayer person)
    {
        try { if (person is Player p) TryAdd(p); }
        catch (Exception ex) { ThrottledLog.Error(Log, "bot added", ex); }
    }

    private void TryAdd(Player p)
    {
        if (p == null || !SimulatedBots.IsHere(p) || p.Physical is not PlayerPhysicalClass ph) return;
        if (Inertia.Bots.Contains(ph)) return;
        if (Inertia.Bots.Count >= 64) Inertia.PruneDead();
        Inertia.Bots.Add(ph);
        Inertia.Recompute(ph);
    }
}

/// <summary>Body inertia after the game's weight update (ref: Assembly-CSharp/PlayerPhysicalClass.cs:951).</summary>
internal sealed class InertiaWeightPatch : MobilityPatch
{
    public InertiaWeightPatch() : base(nameof(InertiaWeightPatch)) { }

    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(PlayerPhysicalClass), nameof(PlayerPhysicalClass.OnWeightUpdated));

    [PatchPostfix]
    private static void Postfix(PlayerPhysicalClass __instance)
    {
        if (!Inertia.Applies(__instance)) return;   // runs on inventory changes only, not per frame
        long t = CostMeter.Begin();
        try { Inertia.Apply(__instance); }
        catch (Exception ex) { ThrottledLog.Error(Inertia.Log, "inertia apply", ex); }
        finally { CostMeter.End(Inertia.Slot, t); }
    }
}
