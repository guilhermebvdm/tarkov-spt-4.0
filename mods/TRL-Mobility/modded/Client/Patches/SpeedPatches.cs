using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TarkovRedLine.Mobility.Core;
using TarkovRedLine.Mobility.Features;

namespace TarkovRedLine.Mobility.Patches;

/// <summary>
/// The postfix on MovementContext.MaxSpeed (item 004, crouch run) and the speed-limits postfix (item 003, sprint).
/// Walking (item 003) has no patch: it is an entry in the game's speed-limit list (WalkSprint.ApplyWalkLimit).
/// Each is on while any feature holds it.
/// </summary>
internal static class SpeedPatches
{
    internal static readonly SharedPatchSet MaxSpeed = new SharedPatchSet(new MaxSpeedPatch());
    internal static readonly SharedPatchSet SpeedLimits = new SharedPatchSet(new SpeedLimitsPatch());
}

/// <summary>Walk cap: MovementContext.MaxSpeed, raised for the own character during a crouch run (ref: Assembly-CSharp/EFT/MovementContext.cs:910).</summary>
internal sealed class MaxSpeedPatch : MobilityPatch
{
    public MaxSpeedPatch() : base(nameof(MaxSpeedPatch)) { }

    protected override MethodBase GetTargetMethod() => AccessTools.PropertyGetter(typeof(MovementContext), nameof(MovementContext.MaxSpeed));

    [PatchPostfix]
    private static void Postfix(MovementContext __instance, ref float __result)
    {
        if (ReferenceEquals(__instance, CrouchRun.Own)) __result *= CrouchRun.OnMaxSpeed(__instance);   // item 004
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
