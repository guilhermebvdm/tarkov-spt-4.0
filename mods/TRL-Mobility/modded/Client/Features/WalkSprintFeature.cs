using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Bootstrap;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TarkovRedLine.Mobility.Core;
using TarkovRedLine.Mobility.Patches;

namespace TarkovRedLine.Mobility.Features;

/// <summary>
/// Item 003 (C3 of StancesAndMobility, redone): walk and sprint speed multipliers, per character.
/// From reading the game code, not measured yet (item 002 measures it in the final test):
/// - Walk: every walking speed is capped by MovementContext.MaxSpeed (SetCharacterMovementSpeed clamps to it,
///   MovementContext.cs:2375; the weight and armor limits are fractions of it, :1957 and Player.cs:30283).
///   One postfix on the MaxSpeed getter (:910) multiplies it, only for the chosen characters.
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
    internal static readonly HashSet<MovementContext> Bots = new HashSet<MovementContext>();
    internal static ItemLog Log = null!;
    internal static int Slot;

    internal static readonly SharedPatchSet Patches = new SharedPatchSet(new MaxSpeedPatch(), new SpeedLimitsPatch());

    internal static bool Applies(MovementContext mc) => ReferenceEquals(mc, Own) || (Bots.Count > 0 && Bots.Contains(mc));

    internal static bool Refresh()
    {
        if (!EssentialValues.TryGet("walk.speed", out EssentialValue walk) || !EssentialValues.TryGet("sprint.speed", out EssentialValue sprint))
            return false;
        WalkMult = walk.Apply(Plugin.Cfg.WalkSpeedAdjust.Value);
        SprintMult = sprint.Apply(Plugin.Cfg.SprintSpeedAdjust.Value);
        if (Log.On) Log.Debug($"Walk x{WalkMult:F2} (base {walk.Base}), sprint x{SprintMult:F2} (base {sprint.Base}).");
        return true;
    }

    /// <summary>Makes the game recompute the speed limits of one character (MovementContext.method_5, :1826).</summary>
    internal static void MarkDirty(MovementContext? mc)
    {
        try { mc?.method_5(); } catch { /* character gone */ }
    }

    internal static void MarkAllDirty()
    {
        MarkDirty(Own);
        foreach (MovementContext mc in Bots) MarkDirty(mc);
    }
}

/// <summary>Own character (rule 8).</summary>
internal sealed class WalkSprintFeature : Feature
{
    internal static WalkSprintFeature? Instance;
    private static readonly bool OldModLoaded = Chainloader.PluginInfos.ContainsKey("com.trl.stancesandmobility");
    private bool _holding;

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
        WalkSprint.Patches.Acquire();
        _holding = true;
        WalkSprint.Own = session.LocalPlayer!.MovementContext;
        WalkSprint.MarkDirty(WalkSprint.Own);
        Log.Info($"Own character: walk x{WalkSprint.WalkMult:F2}, sprint x{WalkSprint.SprintMult:F2}.");
    }

    protected override void OnDisable()
    {
        MovementContext? mc = WalkSprint.Own;
        WalkSprint.Own = null;
        WalkSprint.MarkDirty(mc);   // next recompute is vanilla
        if (_holding) { WalkSprint.Patches.Release(); _holding = false; }
    }
}

/// <summary>Bots simulated by this machine, by its "Bots Too" key (same design as item 009).</summary>
internal sealed class BotWalkSprintFeature : Feature
{
    internal static BotWalkSprintFeature? Instance;
    private GameWorld? _world;
    private bool _holding;

    internal BotWalkSprintFeature() : base(ItemLog.For("M-003", "Walk & Sprint")) { Instance = this; }

    internal override string Id => "Walk & Sprint Speed (Bots)";
    internal override bool ToggleOn => Plugin.Cfg.WalkSprintBotsToo.Value && Plugin.Cfg.WalkSprint.Value;
    internal override bool NeedsLocalPlayer => false;

    protected override void OnEnable(MobilitySession session)
    {
        if (!WalkSprint.Refresh()) throw new InvalidOperationException("server answer has no walk.speed/sprint.speed (older TRL-Mobility-Server?)");
        WalkSprint.Patches.Acquire();
        _holding = true;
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
        var gone = new List<MovementContext>(WalkSprint.Bots);
        WalkSprint.Bots.Clear();
        for (int i = 0; i < gone.Count; i++) WalkSprint.MarkDirty(gone[i]);
        if (_holding) { WalkSprint.Patches.Release(); _holding = false; }
    }

    private void OnPersonAdd(IPlayer person)
    {
        try { if (person is Player p) TryAdd(p); }
        catch (Exception ex) { ThrottledLog.Error(Log, "bot added", ex); }
    }

    private void TryAdd(Player p)
    {
        if (p == null || !SimulatedBots.IsHere(p)) return;
        if (WalkSprint.Bots.Add(p.MovementContext))
        {
            WalkSprint.MarkDirty(p.MovementContext);
            if (Log.On) Log.Debug($"Bot {p.Profile?.Nickname ?? "?"} gets the speeds.");
        }
    }
}

/// <summary>Walk: multiplies MovementContext.MaxSpeed (ref: Assembly-CSharp/EFT/MovementContext.cs:910).</summary>
internal sealed class MaxSpeedPatch : MobilityPatch
{
    public MaxSpeedPatch() : base(nameof(MaxSpeedPatch)) { }

    protected override MethodBase GetTargetMethod() => AccessTools.PropertyGetter(typeof(MovementContext), nameof(MovementContext.MaxSpeed));

    [PatchPostfix]
    private static void Postfix(MovementContext __instance, ref float __result)
    {
        if (!WalkSprint.Applies(__instance)) return;   // every other character: one compare (+ one set lookup with Bots Too)
        __result *= WalkSprint.WalkMult;
    }
}

/// <summary>
/// Sprint: multiplies StateSprintSpeedLimit after the game recomputes the speed limits
/// (ref: Assembly-CSharp/EFT/MovementContext.cs:1798-1806, method_4; runs only when a limit changes).
/// </summary>
internal sealed class SpeedLimitsPatch : MobilityPatch
{
    public SpeedLimitsPatch() : base(nameof(SpeedLimitsPatch)) { }

    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(MovementContext), "method_4", Type.EmptyTypes);

    [PatchPostfix]
    private static void Postfix(MovementContext __instance)
    {
        if (!WalkSprint.Applies(__instance)) return;
        long t = CostMeter.Begin();
        try { __instance.StateSprintSpeedLimit *= WalkSprint.SprintMult; }
        catch (Exception ex) { ThrottledLog.Error(WalkSprint.Log, "sprint limit", ex); }
        finally { CostMeter.End(WalkSprint.Slot, t); }
    }
}
