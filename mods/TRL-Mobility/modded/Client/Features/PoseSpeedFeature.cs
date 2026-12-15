using System;
using System.Collections.Generic;
using BepInEx.Bootstrap;
using EFT;
using TarkovRedLine.Mobility.Core;

namespace TarkovRedLine.Mobility.Features;

/// <summary>
/// Item 009 (C9 of StancesAndMobility, redone): speed of crouch/prone transitions and of Q/E lean, per character.
/// No patch and nothing per frame: each character's own values are changed once and restored on turn off.
/// - Crouch/prone: the game reads Physical.PoseLevelIncreaseSpeed / PoseLevelDecreaseSpeed of each character
///   (ref: Assembly-CSharp/EFT/MovementContext.cs:2227; built at BasePhysicalClass.cs:803-804 as a cached value
///   whose formula is the public field Func_0, GClass849-1.cs). The formula is wrapped to multiply the result.
///   Unlike the old mod, EFTHardSettings.POSE_CHANGING_SPEED (whole game) is not touched.
/// - Q/E lean: MovementContext.MaxTiltStep (25, MovementContext.cs:369, never rewritten by the game; reanalysis §5.5).
/// </summary>
internal static class PoseSpeed
{
    internal static float PoseMult = 1f;
    internal static float LeanMult = 1f;

    /// <summary>Final multipliers = server base x player's F12 adjustment, clamped by the server (rule 10).</summary>
    internal static bool Refresh(ItemLog log)
    {
        if (!EssentialValues.TryGet("pose.speed", out EssentialValue pose) || !EssentialValues.TryGet("lean.speed", out EssentialValue lean))
        {
            log.Warn("Server answer has no pose.speed/lean.speed; crouch and lean stay vanilla.");
            return false;
        }
        PoseMult = pose.Apply(Plugin.Cfg.PoseSpeedAdjust.Value);
        LeanMult = lean.Apply(Plugin.Cfg.LeanSpeedAdjust.Value);
        if (log.On) log.Debug($"Crouch/prone x{PoseMult:F2} (base {pose.Base}), lean Q/E x{LeanMult:F2} (base {lean.Base}).");
        return true;
    }

    /// <summary>What was changed on one character, to undo exactly that.</summary>
    internal sealed class Handle
    {
        internal readonly Player Player;
        private readonly GClass849<float>? _inc, _dec;
        private readonly Func<float>? _incOrig, _decOrig, _incWrap, _decWrap;
        private readonly MovementContext? _mc;
        private readonly float _tiltOrig;
        private readonly bool _pose, _lean;

        internal Handle(Player p, bool pose, bool lean)
        {
            Player = p;
            _pose = pose;
            _lean = lean;
            BasePhysicalClass? ph = p.Physical;   // ref: Assembly-CSharp/EFT/Player.cs:24428
            if (pose && ph != null && ph.PoseLevelIncreaseSpeed?.Func_0 != null && ph.PoseLevelDecreaseSpeed?.Func_0 != null)
            {
                _inc = ph.PoseLevelIncreaseSpeed;
                _dec = ph.PoseLevelDecreaseSpeed;
                Func<float> incOrig = _inc.Func_0, decOrig = _dec.Func_0;
                _incOrig = incOrig;
                _decOrig = decOrig;
                _incWrap = () => incOrig() * PoseMult;
                _decWrap = () => decOrig() * PoseMult;
                _inc.Func_0 = _incWrap;
                _dec.Func_0 = _decWrap;
                _inc.SetDirty();
                _dec.SetDirty();
            }
            _mc = p.MovementContext;
            if (lean && _mc != null)
            {
                _tiltOrig = _mc.MaxTiltStep;
                _mc.MaxTiltStep = _tiltOrig * LeanMult;
            }
        }

        /// <summary>After the F12 adjustment changed: the wrapped formula reads the new value on the next evaluation.</summary>
        internal void Reapply()
        {
            // Only while still ours: after death the game disposes the value (Func_0 = null) and a dirty read would throw.
            if (_inc != null && ReferenceEquals(_inc.Func_0, _incWrap)) _inc.SetDirty();
            if (_dec != null && ReferenceEquals(_dec.Func_0, _decWrap)) _dec.SetDirty();
            if (_lean && _mc != null) _mc.MaxTiltStep = _tiltOrig * LeanMult;
        }

        /// <summary>Undo only what is still ours: a disposed character (Func_0 null) is left alone.</summary>
        internal void Restore()
        {
            if (_inc != null && ReferenceEquals(_inc.Func_0, _incWrap)) { _inc.Func_0 = _incOrig; _inc.SetDirty(); }
            if (_dec != null && ReferenceEquals(_dec.Func_0, _decWrap)) { _dec.Func_0 = _decOrig; _dec.SetDirty(); }
            if (_lean && _mc != null) _mc.MaxTiltStep = _tiltOrig;
        }
    }
}

/// <summary>Own character: crouch/prone and Q/E lean, each with its own F12 key (rule 8).</summary>
internal sealed class PoseSpeedFeature : Feature
{
    internal static PoseSpeedFeature? Instance;
    private PoseSpeed.Handle? _handle;

    internal PoseSpeedFeature() : base(ItemLog.For("M-009", "Crouch & Lean")) { Instance = this; }

    internal override string Id => "Crouch & Lean Speed";
    internal override bool ToggleOn => Plugin.Cfg.FasterPose.Value || Plugin.Cfg.FasterLean.Value;

    private static readonly bool OldModLoaded = Chainloader.PluginInfos.ContainsKey("com.trl.stancesandmobility");

    protected override void OnEnable(MobilitySession session)
    {
        // No values: fail (one warning, feature stays off) instead of reporting "On" with no effect.
        if (!PoseSpeed.Refresh(Log)) throw new InvalidOperationException("server answer has no pose.speed/lean.speed (older TRL-Mobility-Server?)");
        if (OldModLoaded)
            Log.Warn("TRL-StancesAndMobility is loaded: its Crouch Speed Multiplier (whole game) multiplies with this one; set it to 1.0 to use only TRL-Mobility.");
        Player p = session.LocalPlayer!;
        _handle = new PoseSpeed.Handle(p, Plugin.Cfg.FasterPose.Value, Plugin.Cfg.FasterLean.Value);
        Log.Info($"Own character: crouch/prone {(Plugin.Cfg.FasterPose.Value ? "x" + PoseSpeed.PoseMult.ToString("F2") : "vanilla")}, lean {(Plugin.Cfg.FasterLean.Value ? "x" + PoseSpeed.LeanMult.ToString("F2") : "vanilla")}.");
    }

    protected override void OnDisable()
    {
        _handle?.Restore();
        _handle = null;
    }

    /// <summary>F12 change while on. A change of the two on/off keys is handled by restarting the feature.</summary>
    internal void Reapply()
    {
        if (_handle == null) return;
        PoseSpeed.Refresh(Log);
        _handle.Reapply();
    }
}

/// <summary>
/// Bots simulated by this machine (solo SPT, FIKA host without headless, or the headless): same speeds, by this
/// machine's "Bots Too" key. Other clients' bots are not simulated here and are not touched (their MovementContext
/// is FIKA's ObservedMovementContext). Never applies to a human player's character.
/// </summary>
internal sealed class BotPoseSpeedFeature : Feature
{
    internal static BotPoseSpeedFeature? Instance;
    private readonly List<PoseSpeed.Handle> _handles = new List<PoseSpeed.Handle>();
    private readonly HashSet<Player> _wrapped = new HashSet<Player>();   // never wrap a character twice
    private GameWorld? _world;

    internal BotPoseSpeedFeature() : base(ItemLog.For("M-009", "Crouch & Lean")) { Instance = this; }

    internal override string Id => "Crouch & Lean Speed (Bots)";
    internal override bool ToggleOn => Plugin.Cfg.PoseBotsToo.Value && (Plugin.Cfg.FasterPose.Value || Plugin.Cfg.FasterLean.Value);
    internal override bool NeedsLocalPlayer => false;   // the headless has no character of its own

    protected override void OnEnable(MobilitySession session)
    {
        if (!PoseSpeed.Refresh(Log)) throw new InvalidOperationException("server answer has no pose.speed/lean.speed (older TRL-Mobility-Server?)");
        _world = session.World;
        List<Player> list = _world.AllAlivePlayersList;   // ref: Assembly-CSharp/EFT/GameWorld.cs:556
        for (int i = 0; i < list.Count; i++) TryAdd(list[i]);
        _world.OnPersonAdd += OnPersonAdd;                 // ref: GameWorld.cs:991, bots spawned later
        Log.Info($"Bots simulated here: {_handles.Count} now; new bots get the same speeds.");
    }

    protected override void OnDisable()
    {
        if (_world != null) _world.OnPersonAdd -= OnPersonAdd;
        _world = null;
        for (int i = 0; i < _handles.Count; i++)
        {
            try { _handles[i].Restore(); } catch { /* a bot destroyed mid-way: nothing left to restore */ }
        }
        if (_handles.Count > 0 && Log.On) Log.Debug($"Restored {_handles.Count} bots.");
        _handles.Clear();
        _wrapped.Clear();
    }

    private void OnPersonAdd(IPlayer person)
    {
        try { if (person is Player p) TryAdd(p); }
        catch (Exception ex) { ThrottledLog.Error(Log, "bot added", ex); }
    }

    private void TryAdd(Player p)
    {
        if (p == null || !IsSimulatedBotHere(p) || !_wrapped.Add(p)) return;
        if (_handles.Count >= 64)
            _handles.RemoveAll(h =>
            {
                bool gone = h.Player == null || h.Player.HealthController == null || !h.Player.HealthController.IsAlive;
                if (gone && h.Player != null) _wrapped.Remove(h.Player);
                return gone;
            });
        _handles.Add(new PoseSpeed.Handle(p, Plugin.Cfg.FasterPose.Value, Plugin.Cfg.FasterLean.Value));
        if (Log.On) Log.Debug($"Bot {p.Profile?.Nickname ?? "?"} gets the speeds.");
    }

    /// <summary>
    /// A character this machine simulates that is not its own player: in solo SPT, on a FIKA host and on the
    /// headless, that is a bot. Human players of other machines are network copies (FIKA's ObservedMovementContext,
    /// Fika.Core/Main/Players/ObservedPlayer.cs:732-735) and are excluded. Player.IsAI is NOT used: when
    /// OnPersonAdd fires, AIData is not set yet (Player.cs:28697 registers inside Init; LocalPlayer.cs:95 sets AIData
    /// after; FikaBot.cs:74-86 same), so IsAI is still false for every new bot (review 01, R-01).
    /// </summary>
    private static bool IsSimulatedBotHere(Player p) =>
        !p.IsYourPlayer && p.MovementContext != null && p.MovementContext.GetType().Name != "ObservedMovementContext";

    internal void Reapply()
    {
        if (!IsActive) return;
        PoseSpeed.Refresh(Log);
        for (int i = 0; i < _handles.Count; i++) _handles[i].Reapply();
    }
}
