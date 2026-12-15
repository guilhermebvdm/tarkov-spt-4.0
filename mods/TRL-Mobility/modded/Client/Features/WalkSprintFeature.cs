using System;
using System.Collections.Generic;
using BepInEx.Bootstrap;
using EFT;
using TarkovRedLine.Mobility.Core;
using TarkovRedLine.Mobility.Patches;

namespace TarkovRedLine.Mobility.Features;

/// <summary>
/// Item 003 (C3 of StancesAndMobility, redone): walk and sprint speed multipliers, per character.
/// From reading the game code, not measured yet (item 002 measures it in the final test):
/// - Walk: one more entry, with its own cause, in the game's own list of speed limits (MovementContext.SpeedLimits).
///   The game keeps the LOWEST value of the list (method_4, MovementContext.cs:1798-1812), so this never multiplies
///   with the weight limit (:1957), the armor limit (Player.cs:30283) or a stance limit: the strongest one wins
///   (user request, 2026-12-14 23:39). No patch for walking. It can only slow down, never go above the game's speed.
/// - Sprint: the sprint ramp aims at (Physical.SprintSpeed x SprintingSpeed + 1) x StateSprintSpeedLimit
///   (SprintAcceleration, :2544-2551, called every frame in the sprint state, SprintStateClass.cs:75).
///   StateSprintSpeedLimit is recomputed only when a speed limit changes (method_4, :1798-1806); a postfix there
///   multiplies it for the chosen characters, so nothing runs per frame for sprint. The old mod's postfix on
///   the SprintSpeed getter did not act (reanalysis finding 5); bots set SprintSpeed directly (BotMover.cs:843,
///   :922) but the ramp clamps it to the target in the same state (not verified in game).
/// </summary>
internal static class WalkSprint
{
    internal static float WalkMult = 1f;
    internal static float SprintMult = 1f;
    internal static MovementContext? Own;
    internal static Player? OwnPlayer;
    internal static readonly Dictionary<MovementContext, Player> Bots = new Dictionary<MovementContext, Player>();
    internal static ItemLog Log = null!;
    internal static int Slot;
    /// <summary>Own key in the game's speed-limit list (ICM uses 1000-1004 and StancesAndMobility 9001).</summary>
    internal const Player.ESpeedLimit WalkCause = (Player.ESpeedLimit)9101;

    internal static bool Applies(MovementContext mc) => ReferenceEquals(mc, Own) || (Bots.Count > 0 && Bots.ContainsKey(mc));

    internal static bool Refresh()
    {
        if (!EssentialValues.TryGet("walk.speed", out EssentialValue walk) || !EssentialValues.TryGet("sprint.speed", out EssentialValue sprint))
            return false;
        WalkMult = walk.Apply(Plugin.Cfg.WalkSpeedAdjust.Value);
        SprintMult = sprint.Apply(Plugin.Cfg.SprintSpeedAdjust.Value);
        if (Log.On) Log.Debug($"Walk x{WalkMult:F2} (base {walk.Base}), sprint x{SprintMult:F2} (base {sprint.Base}).");
        return true;
    }

    /// <summary>
    /// Writes (or takes away, when this character is not chosen any more) the walk limit and marks the limits for
    /// recompute (method_5, :1826), which also refreshes the sprint limit. The value is stored, so it is written again
    /// when the F12 adjustment changes and when the crouch run (item 004) starts and stops.
    /// </summary>
    internal static void ApplyWalkLimit(MovementContext? mc)
    {
        if (mc == null) return;
        try
        {
            mc.RemoveStateSpeedLimit(WalkCause);
            if (WalkMult < 1f && Applies(mc)) mc.AddStateSpeedLimit(WalkMult * mc.MaxSpeed, WalkCause);
            mc.method_5();
        }
        catch (Exception ex) { ThrottledLog.Error(Log, "walk limit", ex); }
    }

    /// <summary>
    /// After a crouch run (item 004), which raises MaxSpeed: limits the game computed during it stored the raised value.
    /// The weight limit (MovementContext.cs:1954-1959) and the armor limit (Player.cs:30281-30285) are stored as
    /// fraction x MaxSpeed, so they are computed again (review R-01). The weight lines are replayed here instead of
    /// calling WeightRelatedValuesUpdated, which would also recompute the weapon's WeaponFlipSpeed from the
    /// inertia adjusted by item 006.
    /// </summary>
    internal static void Recompute(MovementContext? mc, Player? p)
    {
        if (mc == null) return;
        try
        {
            if (p != null && p.Physical != null)
            {
                float walkSpeedLimit = p.Physical.WalkSpeedLimit;
                mc.RemoveStateSpeedLimit(Player.ESpeedLimit.Weight);
                if (walkSpeedLimit < 1f) mc.AddStateSpeedLimit(walkSpeedLimit * mc.MaxSpeed, Player.ESpeedLimit.Weight);
                mc.UpdateCharacterControllerSpeedLimit();
                p.RecalculateEquipmentParams();
            }
            ApplyWalkLimit(mc);
        }
        catch (Exception ex) { ThrottledLog.Error(Log, "speed limits recompute", ex); }
    }

    internal static void RecomputeAll()
    {
        PruneDead();
        ApplyWalkLimit(Own);
        foreach (KeyValuePair<MovementContext, Player> kv in Bots) ApplyWalkLimit(kv.Key);
    }

    /// <summary>Drops bots that died or left (review R-07); called when the set grows past a size.</summary>
    internal static void PruneDead()
    {
        List<MovementContext>? dead = null;
        foreach (KeyValuePair<MovementContext, Player> kv in Bots)
            if (kv.Value == null || kv.Value.HealthController == null || !kv.Value.HealthController.IsAlive) (dead ??= new List<MovementContext>()).Add(kv.Key);
        if (dead != null) for (int i = 0; i < dead.Count; i++) Bots.Remove(dead[i]);
    }
}

/// <summary>Own character (rule 8).</summary>
internal sealed class WalkSprintFeature : Feature
{
    internal static WalkSprintFeature? Instance;
    private static readonly bool OldModLoaded = Chainloader.PluginInfos.ContainsKey("com.trl.stancesandmobility");
    private bool _holdLimits;

    internal WalkSprintFeature() : base(ItemLog.For("M-003", "Walk & Sprint"))
    {
        Instance = this;
        WalkSprint.Log = Log;
        WalkSprint.Slot = CostSlot;
    }

    internal override string Id => "Walk & Sprint Speed";
    internal override bool ToggleOn => Plugin.Cfg.WalkSprint.Value;

    protected override void OnEnable(MobilitySession session)
    {
        if (!WalkSprint.Refresh()) throw new InvalidOperationException("server answer has no walk.speed/sprint.speed (older TRL-Mobility-Server?)");
        if (OldModLoaded)
            Log.Warn("TRL-StancesAndMobility is loaded: its Walk and Sprint Speed Multipliers multiply with these; set both to 1.0 to use only TRL-Mobility.");
        SpeedPatches.SpeedLimits.Acquire(); _holdLimits = true;
        WalkSprint.OwnPlayer = session.LocalPlayer;
        WalkSprint.Own = session.LocalPlayer!.MovementContext;
        WalkSprint.ApplyWalkLimit(WalkSprint.Own);
        Log.Info($"Own character: walk x{WalkSprint.WalkMult:F2}, sprint x{WalkSprint.SprintMult:F2}.");
    }

    protected override void OnDisable()
    {
        MovementContext? mc = WalkSprint.Own;
        WalkSprint.Own = null;
        WalkSprint.OwnPlayer = null;
        WalkSprint.ApplyWalkLimit(mc);   // with Own cleared, the limit leaves the game's list
        if (_holdLimits) { SpeedPatches.SpeedLimits.Release(); _holdLimits = false; }
    }
}

/// <summary>Bots simulated by this machine, by its "Bots Too" key (same design as item 009).</summary>
internal sealed class BotWalkSprintFeature : Feature
{
    internal static BotWalkSprintFeature? Instance;
    private GameWorld? _world;
    private bool _holdLimits;

    internal BotWalkSprintFeature() : base(ItemLog.For("M-003", "Walk & Sprint")) { Instance = this; }

    internal override string Id => "Walk & Sprint Speed (Bots)";
    internal override bool ToggleOn => Plugin.Cfg.WalkSprintBotsToo.Value && Plugin.Cfg.WalkSprint.Value;
    internal override bool NeedsLocalPlayer => false;

    protected override void OnEnable(MobilitySession session)
    {
        if (!WalkSprint.Refresh()) throw new InvalidOperationException("server answer has no walk.speed/sprint.speed (older TRL-Mobility-Server?)");
        SpeedPatches.SpeedLimits.Acquire(); _holdLimits = true;
        _world = session.World;
        List<Player> list = _world.AllAlivePlayersList;
        for (int i = 0; i < list.Count; i++) TryAdd(list[i]);
        _world.OnPersonAdd += OnPersonAdd;
        Log.Info($"Bots simulated here: {WalkSprint.Bots.Count} now; new bots get the same speeds.");
    }

    protected override void OnDisable()
    {
        if (_world != null) _world.OnPersonAdd -= OnPersonAdd;
        _world = null;
        var gone = new List<KeyValuePair<MovementContext, Player>>(WalkSprint.Bots);
        WalkSprint.Bots.Clear();
        for (int i = 0; i < gone.Count; i++) WalkSprint.ApplyWalkLimit(gone[i].Key);
        if (_holdLimits) { SpeedPatches.SpeedLimits.Release(); _holdLimits = false; }
    }

    private void OnPersonAdd(IPlayer person)
    {
        try { if (person is Player p) TryAdd(p); }
        catch (Exception ex) { ThrottledLog.Error(Log, "bot added", ex); }
    }

    private void TryAdd(Player p)
    {
        if (p == null || !SimulatedBots.IsHere(p)) return;
        if (WalkSprint.Bots.ContainsKey(p.MovementContext)) return;
        if (WalkSprint.Bots.Count >= 64) WalkSprint.PruneDead();
        WalkSprint.Bots[p.MovementContext] = p;
        WalkSprint.ApplyWalkLimit(p.MovementContext);
        if (Log.On) Log.Debug($"Bot {p.Profile?.Nickname ?? "?"} gets the speeds.");
    }
}
