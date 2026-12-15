using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx.Bootstrap;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TarkovRedLine.Mobility.Core;
using TarkovRedLine.Mobility.Net;
using TarkovRedLine.Mobility.Patches;
using UnityEngine;

namespace TarkovRedLine.Mobility.Features;

/// <summary>
/// Item 005 (C7 of StancesAndMobility, redone): holding sprint while prone crawls faster. Own character only.
/// From the old mod's in-game findings (2026-09-09), kept here:
/// - The crawl is root motion: the distance per frame comes from the clip itself, so the walk cap and the
///   "Speed" blend value do not change it. What changes it is the Animator's playback speed, which the game
///   exposes as MovementContext.PlayerAnimatorSetSprintToIdleSpeed (MovementContext.cs:3837, no game caller).
///   It is GLOBAL to the character's Animator: every animation of the own character plays at that speed while
///   it is set, so it is set only while crawling and reset to 1 on every way out.
/// - ProneMoveStateClass.EnableSprint only sets a private flag and the idle prone state does not override it,
///   so the sprint key is tracked on Player.ToggleSprint / Player.EnableSprint(false) (Class1728.cs:99-103).
/// - The game drains no sprint stamina while prone: an own surcharge (default 8/s) and a cut at exhaustion
///   (PlayerPhysicalClass.Exhausted, PlayerPhysicalClass.cs:455) keep it from being free.
/// - Without the boost, the scroll-wheel speed (CharacterMovementSpeed / MaxSpeed) also drives the playback,
///   with a floor (default 0.4), so a slow crawl looks slow.
/// Others see the position move at the real speed (FIKA sends it); the playback speed is local, so it goes
/// to the others in an own packet (Net/ProneRunNet.cs; decision D4 with D10: everyone in the raid has the mod).
/// Changed from the old mod: the "Speed" blend value and CharacterMovementSpeed are no longer written while
/// boosting (the old mod proved they do not move the crawl, and writing them caused its bug no. 3).
/// </summary>
internal static class ProneRun
{
    internal static MovementContext? Own;
    internal static Player? OwnPlayer;
    internal static bool Held;
    internal static float SpeedMult = 1.25f;
    internal static float Surcharge = 8f;
    internal static float Floor = 0.4f;
    internal static ItemLog Log = null!;
    internal static int Slot;
    internal static readonly bool FikaLoaded = Chainloader.PluginInfos.ContainsKey("com.fika.core");

    private const float MovementEpsilonSqr = 0.0001f;
    private const float SendEpsilon = 0.03f;
    private static bool _exhaustedLatch;
    private static bool _animatorSprintOn;
    private static Action? _removeSurcharge;
    private static bool _overrideActive;
    private static float _playback = 1f;
    private static float _lastSent = 1f;

    internal static bool Refresh()
    {
        if (!EssentialValues.TryGet("pronerun.speed", out EssentialValue speed)
            || !EssentialValues.TryGet("pronerun.stamina", out EssentialValue stamina)
            || !EssentialValues.TryGet("pronerun.floor", out EssentialValue floor))
            return false;
        SpeedMult = Mathf.Max(0.1f, speed.Apply(Plugin.Cfg.ProneRunSpeedAdjust.Value));
        Surcharge = Mathf.Max(0f, stamina.Apply(Plugin.Cfg.ProneRunStaminaAdjust.Value));
        Floor = Mathf.Clamp(floor.Apply(Plugin.Cfg.ProneRunFloorAdjust.Value), 0.1f, 1f);
        if (Log.On) Log.Debug($"Prone run x{SpeedMult:F2}, stamina surcharge {Surcharge:F1}/s, slow-crawl floor {Floor:F2}.");
        return true;
    }

    /// <summary>Every frame of the moving-prone state of the own character (postfix of ManualAnimatorMoveUpdate).</summary>
    internal static void Frame(MovementContext mc, float deltaTime)
    {
        if (!mc.IsInPronePose || mc.MovementDirection.sqrMagnitude <= MovementEpsilonSqr)
        {
            SetBoostEffects(mc, false);
            if (_overrideActive) ResetPlayback(mc);
            return;
        }

        bool want = Held && StaminaOk(OwnPlayer?.Physical);
        SetBoostEffects(mc, want);

        if (want)
        {
            float rate = OwnPlayer?.Physical?.PreSprintAcceleration ?? 1f;   // same pace as the game's sprint start
            _playback = Mathf.MoveTowards(_playback, SpeedMult, rate * deltaTime);
        }
        else
        {
            // Scroll-wheel speed of the crawl, never above normal, with the floor. "Normal" is the walk limit of
            // item 003 when it is on, so the top of the scroll wheel still reads as 1.
            float baseline = mc.MaxSpeed * (WalkSprint.Applies(mc) ? Mathf.Min(1f, WalkSprint.WalkMult) : 1f);
            float ratio = baseline > 0.0001f ? Mathf.Min(1f, mc.CharacterMovementSpeed / baseline) : 1f;
            _playback = Mathf.Max(Floor, ratio);
        }

        _overrideActive = true;
        mc.PlayerAnimatorSetSprintToIdleSpeed(_playback);
        Send(_playback, false);
    }

    private static bool StaminaOk(BasePhysicalClass? physical)
    {
        if (physical == null) return !_exhaustedLatch;
        bool exhausted;
        try { exhausted = physical.Exhausted; }   // reads Stamina/Oxygen; not ready during player creation
        catch { return !_exhaustedLatch; }
        _exhaustedLatch = exhausted;
        return !exhausted;
    }

    private static void SetBoostEffects(MovementContext mc, bool want)
    {
        if (want != _animatorSprintOn)
        {
            _animatorSprintOn = want;
            mc.PlayerAnimatorEnableSprint(want);
            if (Log.On) Log.Debug(want ? "Prone run started." : "Prone run stopped.");
        }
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

    private static void ResetPlayback(MovementContext mc)
    {
        _overrideActive = false;
        _playback = 1f;
        mc.PlayerAnimatorSetSprintToIdleSpeed(1f);
        Send(1f, true);
    }

    private static void Send(float playback, bool force)
    {
        if (!FikaLoaded || OwnPlayer == null) return;
        if (!force && Mathf.Abs(playback - _lastSent) <= SendEpsilon) return;
        _lastSent = playback;
        SendNet(OwnPlayer.ProfileId, playback);
    }

    // The only methods that name a FIKA type (through ProneRunNet). Never inlined, and called only when FIKA is
    // loaded, so the methods above compile without Fika.Core.dll (rule 7).
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void SendNet(string profileId, float playback) => ProneRunNet.Send(profileId, playback);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void NetInit() => ProneRunNet.Init();

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void NetEnsureRegistered() => ProneRunNet.EnsureRegistered();

    /// <summary>Way out of the moving-prone state (getting up, stopping, any next state): nothing escapes it.</summary>
    internal static void OnExit(MovementContext mc)
    {
        SetBoostEffects(mc, false);
        ResetPlayback(mc);
        Held = false;   // the next prone run needs a new key press (old mod's bug of 2026-09-09)
    }

    /// <summary>Undo everything. Must not depend on the player being alive.</summary>
    internal static void Reset()
    {
        MovementContext? mc = Own;
        try { if (mc != null && _animatorSprintOn) mc.PlayerAnimatorEnableSprint(false); } catch { /* player gone */ }
        try { if (mc != null && _overrideActive) mc.PlayerAnimatorSetSprintToIdleSpeed(1f); } catch { /* player gone */ }
        try { if (_overrideActive) Send(1f, true); } catch { /* network gone */ }
        try { _removeSurcharge?.Invoke(); } catch { /* player gone */ }
        _removeSurcharge = null;
        _animatorSprintOn = false;
        _overrideActive = false;
        _playback = 1f;
        _lastSent = 1f;
        _exhaustedLatch = false;
        Held = false;
    }
}

internal sealed class ProneRunFeature : Feature
{
    internal ProneRunFeature() : base(ItemLog.For("M-005", "Prone Run"))
    {
        ProneRun.Log = Log;
        ProneRun.Slot = CostSlot;
        Patches.Add(new ProneRunToggleSprintPatch());
        Patches.Add(new ProneRunEnableSprintPatch());
        Patches.Add(new ProneRunMovePatch());
        Patches.Add(new ProneRunExitPatch());
        EventHandler onAdjust = (_, __) => { if (IsActive) ProneRun.Refresh(); };
        Plugin.Cfg.ProneRunSpeedAdjust.SettingChanged += onAdjust;
        Plugin.Cfg.ProneRunStaminaAdjust.SettingChanged += onAdjust;
        Plugin.Cfg.ProneRunFloorAdjust.SettingChanged += onAdjust;
    }

    internal override string Id => "Prone Run";
    internal override bool ToggleOn => Plugin.Cfg.ProneRunOn.Value;

    protected override void OnEnable(MobilitySession session)
    {
        if (!ProneRun.Refresh()) throw new InvalidOperationException("server answer has no pronerun.* values (older TRL-Mobility-Server?)");
        ProneRun.Reset();
        ProneRun.OwnPlayer = session.LocalPlayer;
        ProneRun.Own = session.LocalPlayer!.MovementContext;
        _dead = session.LocalPlayer;
        _dead.OnPlayerDeadOrUnspawn += OnDead;   // death mid-crawl: playback back to 1 (review R-09)
        Log.Info($"Own character: prone run x{ProneRun.SpeedMult:F2}{(ProneRun.FikaLoaded ? ", playback speed sent to the other players" : "")}.");
    }

    protected override void OnDisable()
    {
        if (_dead != null) { _dead.OnPlayerDeadOrUnspawn -= OnDead; _dead = null; }
        ProneRun.Reset();
        ProneRun.Own = null;
        ProneRun.OwnPlayer = null;
    }

    private Player? _dead;

    private void OnDead(Player p)
    {
        try { ProneRun.Reset(); }
        catch (Exception ex) { ThrottledLog.Error(Log, "prone run on death", ex); }
    }
}

/// <summary>Sprint key pressed (hold or toggle mode): ref Assembly-CSharp/EFT/Player.cs:26008, Class1728.cs:99-100.</summary>
internal sealed class ProneRunToggleSprintPatch : MobilityPatch
{
    public ProneRunToggleSprintPatch() : base(nameof(ProneRunToggleSprintPatch)) { }
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(Player), nameof(Player.ToggleSprint));

    [PatchPrefix]
    private static void Prefix(Player __instance)
    {
        if (!ReferenceEquals(__instance, ProneRun.OwnPlayer)) return;
        // Only a press while prone counts; any press out of prone clears it, so a sprint toggled while standing
        // never starts the crawl boost later by itself (review R-03).
        ProneRun.Held = __instance.MovementContext != null && __instance.MovementContext.IsInPronePose && !ProneRun.Held;
    }
}

/// <summary>Sprint key released (hold mode): ref Assembly-CSharp/EFT/Player.cs:26000, Class1728.cs:102-103.</summary>
internal sealed class ProneRunEnableSprintPatch : MobilityPatch
{
    public ProneRunEnableSprintPatch() : base(nameof(ProneRunEnableSprintPatch)) { }
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(Player), nameof(Player.EnableSprint), new[] { typeof(bool) });

    [PatchPostfix]
    private static void Postfix(Player __instance, bool enable)
    {
        if (!enable && ReferenceEquals(__instance, ProneRun.OwnPlayer)) ProneRun.Held = false;
    }
}

/// <summary>Every frame of the moving-prone state: ref Assembly-CSharp/ProneMoveStateClass.cs:88.</summary>
internal sealed class ProneRunMovePatch : MobilityPatch
{
    public ProneRunMovePatch() : base(nameof(ProneRunMovePatch)) { }
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(ProneMoveStateClass), nameof(ProneMoveStateClass.ManualAnimatorMoveUpdate), new[] { typeof(float) });

    [PatchPostfix]
    private static void Postfix(ProneMoveStateClass __instance, float deltaTime)
    {
        MovementContext mc = __instance.MovementContext;
        if (!ReferenceEquals(mc, ProneRun.Own)) return;   // every other character: one compare
        long t = CostMeter.Begin();
        try { ProneRun.Frame(mc, deltaTime); }
        catch (Exception ex) { ThrottledLog.Error(ProneRun.Log, "prone run frame", ex); }
        finally { CostMeter.End(ProneRun.Slot, t); }
    }
}

/// <summary>Leaving the moving-prone state, to any state: ref Assembly-CSharp/ProneMoveStateClass.cs:56.</summary>
internal sealed class ProneRunExitPatch : MobilityPatch
{
    public ProneRunExitPatch() : base(nameof(ProneRunExitPatch)) { }
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(ProneMoveStateClass), nameof(ProneMoveStateClass.Exit), new[] { typeof(bool) });

    [PatchPostfix]
    private static void Postfix(ProneMoveStateClass __instance)
    {
        MovementContext mc = __instance.MovementContext;
        if (!ReferenceEquals(mc, ProneRun.Own)) return;
        try { ProneRun.OnExit(mc); }
        catch (Exception ex) { ThrottledLog.Error(ProneRun.Log, "prone run exit", ex); }
    }
}
