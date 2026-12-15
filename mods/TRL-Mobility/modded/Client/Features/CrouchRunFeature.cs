using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TarkovRedLine.Mobility.Core;
using TarkovRedLine.Mobility.Patches;
using UnityEngine;

namespace TarkovRedLine.Mobility.Features;

/// <summary>
/// Item 004 (C6 of StancesAndMobility, same logic, redone): holding sprint while crouched keeps the posture and
/// raises the walk cap instead of standing up. Own character only (it reacts to the player's own key).
/// - The game's RunStateClass.EnableSprint stands the character up (SetPoseLevel(1), RunStateClass.cs:401-416);
///   a prefix replays its "keep sprint" part without that, below the pose threshold.
/// - SprintStateClass overrides EnableSprint without calling base (SprintStateClass.cs:97-100): a postfix there
///   keeps the "sprint key held" state in step (bug of 2026-09-09 in the old mod).
/// - Speed: the shared MaxSpeed postfix (Patches/SpeedPatches.cs) asks OnMaxSpeed; per-frame effects (arms
///   lowered, optional stamina surcharge) advance once per frame there, only for the own character.
/// </summary>
internal static class CrouchRun
{
    internal static MovementContext? Own;
    internal static Player? OwnPlayer;
    internal static bool SprintKeyHeld;
    internal static float SpeedMult = 1.25f;
    internal static float PoseThreshold = 0.5f;
    internal static float Surcharge;
    internal static ItemLog Log = null!;
    internal static int Slot;

    private const float MovementEpsilonSqr = 0.0001f;
    private static bool _animatorSprintOn;
    private static Action? _removeSurcharge;
    private static int _lastFrame = -1;

    internal static bool Refresh()
    {
        if (!EssentialValues.TryGet("crouchrun.speed", out EssentialValue speed)
            || !EssentialValues.TryGet("crouchrun.pose", out EssentialValue pose)
            || !EssentialValues.TryGet("crouchrun.stamina", out EssentialValue stamina))
            return false;
        SpeedMult = speed.Apply(Plugin.Cfg.CrouchRunSpeedAdjust.Value);
        PoseThreshold = Mathf.Clamp01(pose.Apply(Plugin.Cfg.CrouchRunPoseAdjust.Value));
        Surcharge = Mathf.Max(0f, stamina.Apply(Plugin.Cfg.CrouchRunStaminaAdjust.Value));
        if (Log.On) Log.Debug($"Crouch run x{SpeedMult:F2}, below pose {PoseThreshold:F2}, stamina surcharge {Surcharge:F1}/s.");
        return true;
    }

    /// <summary>From the shared MaxSpeed postfix, own character only. Returns the multiplier for this read.</summary>
    internal static float OnMaxSpeed(MovementContext mc)
    {
        // IsSprintEnabled: the game drops sprint itself (moving sideways, PreSprintAcceleration :2529-2532) and the
        // boost must stop with it (review R-02).
        bool want = SprintKeyHeld && mc.IsSprintEnabled && mc.PoseLevel < PoseThreshold && !mc.IsInPronePose && mc.MovementDirection.sqrMagnitude > MovementEpsilonSqr;
        if (Time.frameCount != _lastFrame)   // effects advance once per frame, not per read of MaxSpeed
        {
            _lastFrame = Time.frameCount;
            long t = CostMeter.Begin();
            try { Advance(mc, want); }
            catch (Exception ex) { ThrottledLog.Error(Log, "crouch run frame", ex); }
            finally { CostMeter.End(Slot, t); }
        }
        return want ? SpeedMult : 1f;
    }

    private static void Advance(MovementContext mc, bool want)
    {
        if (want != _animatorSprintOn)
        {
            _animatorSprintOn = want;
            // Going prone: item 005 owns the same Animator flag from here, so it is not switched off (review R-04).
            if (want || !mc.IsInPronePose) mc.PlayerAnimatorEnableSprint(want);   // arms lowered / sprint swing (:3832)
            // Limits computed during the boost (weight, armor) stored the boosted MaxSpeed: compute them again (R-01).
            // At the start, the walk limit of item 003 goes up with MaxSpeed, or it would cancel the boost.
            if (want) WalkSprint.ApplyWalkLimit(mc);
            else WalkSprint.Recompute(mc, OwnPlayer);
            if (Log.On) Log.Debug(want ? "Crouch run started." : "Crouch run stopped.");
        }
        // Optional surcharge on top of the native sprint drain, through the game's own consumption channel
        // (GClass774.AddConsumption, GClass774.cs:281), same as the old mod.
        if (want && _removeSurcharge == null && Surcharge > 0f && OwnPlayer?.Physical?.Stamina != null)
        {
            var consumption = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.Sprint)
            {
                PrimaryTarget = PlayerPhysicalClass.EConsumptionTarget.Base,
                Delta = new GClass848<float>(() => Surcharge)
            };
            _removeSurcharge = OwnPlayer.Physical.Stamina.AddConsumption(consumption);
        }
        else if (!want && _removeSurcharge != null)
        {
            _removeSurcharge.Invoke();
            _removeSurcharge = null;
        }
    }

    /// <summary>Undo the per-frame effects. Must not depend on the player being alive.</summary>
    internal static void Reset()
    {
        bool wasOn = _animatorSprintOn;
        try { if (wasOn) Own?.PlayerAnimatorEnableSprint(false); } catch { /* player gone */ }
        try { _removeSurcharge?.Invoke(); } catch { /* player gone */ }
        _removeSurcharge = null;
        _animatorSprintOn = false;
        SprintKeyHeld = false;
        _lastFrame = -1;
        if (wasOn) WalkSprint.Recompute(Own, OwnPlayer);   // after the flag is off, MaxSpeed reads unboosted (R-01)
    }
}

internal sealed class CrouchRunFeature : Feature
{
    private bool _holding;

    internal CrouchRunFeature() : base(ItemLog.For("M-004", "Crouch Run"))
    {
        CrouchRun.Log = Log;
        CrouchRun.Slot = CostSlot;
        Patches.Add(new CrouchRunEnableSprintPatch());
        Patches.Add(new SprintStateEnableSprintSyncPatch());
        EventHandler onAdjust = (_, __) => { if (IsActive) CrouchRun.Refresh(); };
        Plugin.Cfg.CrouchRunSpeedAdjust.SettingChanged += onAdjust;
        Plugin.Cfg.CrouchRunPoseAdjust.SettingChanged += onAdjust;
        Plugin.Cfg.CrouchRunStaminaAdjust.SettingChanged += onAdjust;
    }

    internal override string Id => "Crouch Run";
    internal override bool ToggleOn => Plugin.Cfg.CrouchRunOn.Value;

    protected override void OnEnable(MobilitySession session)
    {
        if (!CrouchRun.Refresh()) throw new InvalidOperationException("server answer has no crouchrun.* values (older TRL-Mobility-Server?)");
        CrouchRun.Reset();
        CrouchRun.OwnPlayer = session.LocalPlayer;
        CrouchRun.Own = session.LocalPlayer!.MovementContext;
        SpeedPatches.MaxSpeed.Acquire();
        _holding = true;
        Log.Info($"Own character: crouch run x{CrouchRun.SpeedMult:F2} below pose {CrouchRun.PoseThreshold:F2}.");
    }

    protected override void OnDisable()
    {
        CrouchRun.Reset();
        CrouchRun.Own = null;
        CrouchRun.OwnPlayer = null;
        if (_holding) { SpeedPatches.MaxSpeed.Release(); _holding = false; }
    }
}

/// <summary>Keeps the posture when sprint is pressed crouched (ref: Assembly-CSharp/RunStateClass.cs:401-416).</summary>
internal sealed class CrouchRunEnableSprintPatch : MobilityPatch
{
    public CrouchRunEnableSprintPatch() : base(nameof(CrouchRunEnableSprintPatch)) { }

    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(RunStateClass), nameof(RunStateClass.EnableSprint));

    [PatchPrefix]
    private static bool Prefix(RunStateClass __instance, bool enabled)
    {
        MovementContext mc = __instance.MovementContext;
        if (!ReferenceEquals(mc, CrouchRun.Own)) return true;   // every other character: vanilla
        try
        {
            if (!enabled) { CrouchRun.SprintKeyHeld = false; return true; }   // key released: original runs
            // Near standing (at or above the threshold) or prone: vanilla sprint (stands up). Prone is item 005.
            if (mc.PoseLevel >= CrouchRun.PoseThreshold || mc.IsInPronePose) { CrouchRun.SprintKeyHeld = false; return true; }
            if (mc.MovementDirection.y <= 0.1f) return true;             // same condition as the original
            if (!mc.CanSprint) { CrouchRun.SprintKeyHeld = false; return true; }
            // The original's "keep sprint" part, WITHOUT SetPoseLevel(1f):
            mc.EnableSprint(true);
            CrouchRun.SprintKeyHeld = mc.IsSprintEnabled;
            if (!CrouchRun.SprintKeyHeld) { mc.EnableSprint(enable: false); mc.ResetSpeedAfterSprint(); }
            return false;
        }
        catch (Exception ex)
        {
            ThrottledLog.Error(CrouchRun.Log, "crouch run sprint key", ex);
            CrouchRun.SprintKeyHeld = false;
            return true;
        }
    }
}

/// <summary>
/// SprintStateClass overrides EnableSprint without calling base (ref: Assembly-CSharp/SprintStateClass.cs:97-100),
/// so releasing sprint while standing never reaches the prefix above: re-sync the held state after it.
/// </summary>
internal sealed class SprintStateEnableSprintSyncPatch : MobilityPatch
{
    public SprintStateEnableSprintSyncPatch() : base(nameof(SprintStateEnableSprintSyncPatch)) { }

    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(SprintStateClass), nameof(SprintStateClass.EnableSprint), new[] { typeof(bool), typeof(bool) });

    [PatchPostfix]
    private static void Postfix(SprintStateClass __instance, bool enabled)
    {
        MovementContext mc = __instance.MovementContext;
        if (!ReferenceEquals(mc, CrouchRun.Own)) return;
        CrouchRun.SprintKeyHeld = enabled && mc.IsSprintEnabled;
    }
}
