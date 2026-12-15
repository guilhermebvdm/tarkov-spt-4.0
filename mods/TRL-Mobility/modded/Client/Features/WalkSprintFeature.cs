using System;
using System.Collections.Generic;
using BepInEx.Bootstrap;
using EFT;
using TarkovRedLine.Mobility.Core;
using TarkovRedLine.Mobility.Patches;

namespace TarkovRedLine.Mobility.Features;

/// <summary>
/// Item 003 (C3 of StancesAndMobility, redone): walk and sprint speed multipliers, per character.
/// General speed x0.8 for walking and sprinting; the game's weight influence stays the game's own (user, 2026-12-14
/// 23:42): weight and armor limits are fractions of MaxSpeed, and the sprint target already counts the weight before
/// the multiplier, so heavy / light keeps the same ratio with the mod on and off. Limits the game sets as absolute
/// values (aiming, broken leg, swamp, barbed wire) are not multiplied, so in those states the speed is the game's (R-22).
/// From reading the game code, not measured yet (item 002 measures it in the final test):
/// - Walk: every walking speed is capped by MovementContext.MaxSpeed (SetCharacterMovementSpeed clamps to it,
///   MovementContext.cs:2375; the weight and armor limits are fractions of it, :1957 and Player.cs:30283).
///   One postfix on the MaxSpeed getter (:910) multiplies it, only for the chosen characters.
/// - Sprint: the sprint ramp aims at (Physical.SprintSpeed x SprintingSpeed + 1) x StateSprintSpeedLimit
///   (SprintAcceleration, :2544-2551, called every frame in the sprint state, SprintStateClass.cs:75).
///   StateSprintSpeedLimit is recomputed only when a speed limit changes (method_4, :1798-1806); a postfix there
///   multiplies it for the chosen characters, so nothing runs per frame for sprint. The old mod's postfix on
///   the SprintSpeed getter did not act (reanalysis finding 5). Bots also write SprintSpeed directly
///   (BotMover.cs:843, :922); BotSprintPatch scales that write.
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

    /// <summary>Speed limit left by the last jump of each character; see JumpEndPatch.</summary>
    internal static readonly Dictionary<MovementContext, float> JumpFall = new Dictionary<MovementContext, float>();

    internal static bool Applies(MovementContext mc) => ReferenceEquals(mc, Own) || (Bots.Count > 0 && Bots.ContainsKey(mc));

    /// <summary>Sprint multiplier on top of the limit the game just computed. A jump's limit already has the walk multiplier.</summary>
    internal static float SprintFactor(MovementContext mc) =>
        JumpFall.Count > 0 && JumpFall.TryGetValue(mc, out float jump)
        && mc.SpeedLimits.TryGetValue(Player.ESpeedLimit.Fall, out float fall) && fall == jump
            ? SprintMult / WalkMult : SprintMult;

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
    /// Makes the game recompute the speed limits of one character with the current multiplier (review R-01).
    /// The weight limit (MovementContext.cs:1954-1959) and the armor limit (Player.cs:30281-30285) are stored as
    /// fraction x MaxSpeed when they are computed, so they must be computed again whenever the multiplier changes;
    /// method_5 (:1826) then marks the sprint limit for recompute. The weight lines are replayed here instead of
    /// calling WeightRelatedValuesUpdated, which would also recompute the weapon's WeaponFlipSpeed from the
    /// inertia adjusted by item 006.
    /// </summary>
    internal static void Recompute(MovementContext? mc, Player? p)
    {
        if (mc == null || !Alive(p)) return;   // dead or gone: nothing to restore (review R-26)
        try
        {
            if (p!.Physical != null)
            {
                float walkSpeedLimit = p.Physical.WalkSpeedLimit;
                mc.RemoveStateSpeedLimit(Player.ESpeedLimit.Weight);
                if (walkSpeedLimit < 1f) mc.AddStateSpeedLimit(walkSpeedLimit * mc.MaxSpeed, Player.ESpeedLimit.Weight);
                mc.UpdateCharacterControllerSpeedLimit();
                p.RecalculateEquipmentParams();
            }
            mc.method_5();
        }
        catch (Exception ex) { ThrottledLog.Error(Log, "speed limits recompute", ex); }
    }

    private static bool Alive(Player? p) => p != null && p.HealthController != null && p.HealthController.IsAlive;

    internal static void RecomputeAll()
    {
        PruneDead();
        Recompute(Own, OwnPlayer);
        foreach (KeyValuePair<MovementContext, Player> kv in Bots) Recompute(kv.Key, kv.Value);
    }

    /// <summary>Drops bots that died or left (review R-07); called when the set grows past a size.</summary>
    internal static void PruneDead()
    {
        List<MovementContext>? dead = null;
        foreach (KeyValuePair<MovementContext, Player> kv in Bots)
            if (!Alive(kv.Value)) (dead ??= new List<MovementContext>()).Add(kv.Key);
        if (dead != null) for (int i = 0; i < dead.Count; i++) { Bots.Remove(dead[i]); JumpFall.Remove(dead[i]); }
    }
}

/// <summary>Own character (rule 8).</summary>
internal sealed class WalkSprintFeature : Feature
{
    internal static WalkSprintFeature? Instance;
    private static readonly bool OldModLoaded = Chainloader.PluginInfos.ContainsKey("com.trl.stancesandmobility");
    private bool _holdMax, _holdLimits;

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
            Log.Warn("TRL-StancesAndMobility is loaded: its Walk/Sprint Speed Multipliers multiply with these; set them to 1.0 to use only TRL-Mobility.");
        SpeedPatches.MaxSpeed.Acquire(); _holdMax = true;          // one flag per set (review R-05)
        SpeedPatches.SpeedLimits.Acquire(); _holdLimits = true;
        WalkSprint.OwnPlayer = session.LocalPlayer;
        WalkSprint.Own = session.LocalPlayer!.MovementContext;
        WalkSprint.Recompute(WalkSprint.Own, WalkSprint.OwnPlayer);
        Log.Info($"Own character: walk x{WalkSprint.WalkMult:F2}, sprint x{WalkSprint.SprintMult:F2}.");
    }

    protected override void OnDisable()
    {
        MovementContext? mc = WalkSprint.Own;
        Player? p = WalkSprint.OwnPlayer;
        WalkSprint.Own = null;
        WalkSprint.OwnPlayer = null;
        if (mc != null) WalkSprint.JumpFall.Remove(mc);
        WalkSprint.Recompute(mc, p);   // with Own cleared, the limits come back to the game's
        if (_holdMax) { SpeedPatches.MaxSpeed.Release(); _holdMax = false; }
        if (_holdLimits) { SpeedPatches.SpeedLimits.Release(); _holdLimits = false; }
    }
}

/// <summary>Bots simulated by this machine, by its "Bots Too" key (same design as item 009).</summary>
internal sealed class BotWalkSprintFeature : Feature
{
    internal static BotWalkSprintFeature? Instance;
    private GameWorld? _world;
    private bool _holdMax, _holdLimits, _holdSprint;

    internal BotWalkSprintFeature() : base(ItemLog.For("M-003", "Walk & Sprint")) { Instance = this; }

    internal override string Id => "Walk & Sprint Speed (Bots)";
    internal override bool ToggleOn => Plugin.Cfg.WalkSprintBotsToo.Value && Plugin.Cfg.WalkSprint.Value;
    internal override bool NeedsLocalPlayer => false;

    protected override void OnEnable(MobilitySession session)
    {
        if (!WalkSprint.Refresh()) throw new InvalidOperationException("server answer has no walk.speed/sprint.speed (older TRL-Mobility-Server?)");
        SpeedPatches.MaxSpeed.Acquire(); _holdMax = true;          // one flag per set (review R-05)
        SpeedPatches.SpeedLimits.Acquire(); _holdLimits = true;
        SpeedPatches.BotSprint.Acquire(); _holdSprint = true;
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
        for (int i = 0; i < gone.Count; i++) { WalkSprint.JumpFall.Remove(gone[i].Key); WalkSprint.Recompute(gone[i].Key, gone[i].Value); }
        if (_holdSprint) { SpeedPatches.BotSprint.Release(); _holdSprint = false; }
        if (_holdMax) { SpeedPatches.MaxSpeed.Release(); _holdMax = false; }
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
        {
            WalkSprint.Recompute(p.MovementContext, p);
            if (Log.On) Log.Debug($"Bot {p.Profile?.Nickname ?? "?"} gets the speeds.");
        }
    }
}
