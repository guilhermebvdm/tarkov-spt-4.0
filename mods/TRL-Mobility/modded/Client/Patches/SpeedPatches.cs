using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TarkovRedLine.Mobility.Core;
using TarkovRedLine.Mobility.Features;

namespace TarkovRedLine.Mobility.Patches;

/// <summary>
/// The single postfix on MovementContext.MaxSpeed (C3 verdict in the reanalysis) and the speed-limits postfix,
/// shared by items 003 (walk/sprint) and 004 (crouch run). Each is on while any feature holds it.
/// </summary>
internal static class SpeedPatches
{
    internal static readonly SharedPatchSet MaxSpeed = new SharedPatchSet(new MaxSpeedPatch());
    internal static readonly SharedPatchSet SpeedLimits = new SharedPatchSet(new SpeedLimitsPatch(), new JumpEndPatch());
    internal static readonly SharedPatchSet BotSprint = new SharedPatchSet(new BotSprintPatch());
}

/// <summary>Walk cap of every character: MovementContext.MaxSpeed (ref: Assembly-CSharp/EFT/MovementContext.cs:910).</summary>
internal sealed class MaxSpeedPatch : MobilityPatch
{
    public MaxSpeedPatch() : base(nameof(MaxSpeedPatch)) { }

    protected override MethodBase GetTargetMethod() => AccessTools.PropertyGetter(typeof(MovementContext), nameof(MovementContext.MaxSpeed));

    [PatchPostfix]
    private static void Postfix(MovementContext __instance, ref float __result)
    {
        // Every other character: one or two reference compares (+ one set lookup with Bots Too of item 003).
        if (ReferenceEquals(__instance, CrouchRun.Own)) __result *= CrouchRun.OnMaxSpeed(__instance);   // item 004
        if (WalkSprint.Applies(__instance)) __result *= WalkSprint.WalkMult;                              // item 003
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
        try { __instance.StateSprintSpeedLimit *= WalkSprint.SprintFactor(__instance); }
        catch (Exception ex) { ThrottledLog.Error(WalkSprint.Log, "sprint limit", ex); }
        finally { CostMeter.End(WalkSprint.Slot, t); }
    }
}

/// <summary>
/// Marks the speed limit left by a jump (ref: Assembly-CSharp/EFT/MovementContext.cs:1639-1652): the game stores it as
/// a fraction of MaxSpeed, which already has the walk multiplier, and method_4 copies it to the sprint limit. Without
/// the mark, sprinting out of a jump would get both multipliers (review R-21).
/// </summary>
internal sealed class JumpEndPatch : MobilityPatch
{
    public JumpEndPatch() : base(nameof(JumpEndPatch)) { }

    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(MovementContext), nameof(MovementContext.OnJumpEnd));

    [PatchPrefix]
    private static void Prefix(MovementContext __instance, out float __state)
    {
        __state = WalkSprint.Applies(__instance) && __instance.SpeedLimits.TryGetValue(Player.ESpeedLimit.Fall, out float before)
            ? before : float.MaxValue;
    }

    [PatchPostfix]
    private static void Postfix(MovementContext __instance, float __state)
    {
        // ChangeSpeedLimit keeps the lowest value (:3796): the jump's value is in force only if it lowered the limit.
        if (WalkSprint.Applies(__instance) && __instance.SpeedLimits.TryGetValue(Player.ESpeedLimit.Fall, out float now) && now < __state)
            WalkSprint.JumpFall[__instance] = now;
    }
}

/// <summary>
/// Bots: the AI writes the full sprint speed (2) straight to the animator on every update (ref:
/// Assembly-CSharp/BotMover.cs:846-922), so the sprint limit above may never show. Scaling that write gives the bot the
/// multiplier whichever of the two writes last in the frame (review R-23; not verified in game).
/// </summary>
internal sealed class BotSprintPatch : MobilityPatch
{
    public BotSprintPatch() : base(nameof(BotSprintPatch)) { }

    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(BotMover), nameof(BotMover.method_16));

    [PatchPostfix]
    private static void Postfix(BotMover __instance)
    {
        try
        {
            MovementContext? mc = __instance.Player?.MovementContext;
            if (mc == null || !WalkSprint.Bots.ContainsKey(mc)) return;
            float cap = BotMover.MaxSprintSpeed * WalkSprint.SprintMult;
            float v = mc.SprintSpeed;
            if (v != cap && (v == BotMover.MaxSprintSpeed || v > cap)) mc.SprintSpeed = cap;
        }
        catch (Exception ex) { ThrottledLog.Error(WalkSprint.Log, "bot sprint", ex); }
    }
}
