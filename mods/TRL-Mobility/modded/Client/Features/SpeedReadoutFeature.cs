using System.Globalization;
using System.Text;
using BepInEx.Bootstrap;
using EFT;
using TarkovRedLine.Mobility.Core;
using UnityEngine;

namespace TarkovRedLine.Mobility.Features;

/// <summary>
/// Item 002: measures the real horizontal speed (m/s) of the own character and of the nearest other character,
/// plus the speed limits the game reports for each. Answers D5 (do walk/sprint multipliers reach bots?) before
/// item 003 is built. Diagnostic only: changes nothing in the game. Shown in the Debug Overlay, 4 times per second.
/// Real speed comes from position change between samples, so it is right for every character, including
/// FIKA bots whose movement is computed on the host or headless (the limits shown for them are this client's view).
/// </summary>
internal sealed class SpeedReadoutFeature : Feature
{
    internal static SpeedReadoutFeature? Active;
    private static readonly bool OldModLoaded = Chainloader.PluginInfos.ContainsKey("com.trl.stancesandmobility");

    private MobilitySession? _session;
    private Vector3 _myLast;
    private float _myLastT;
    private float _mySpeed, _myPeak;
    private Player? _other;
    private Vector3 _otherLast;
    private float _otherLastT;
    private float _otherSpeed, _otherPeak;
    private float _nextLog;
    private readonly StringBuilder _log = new StringBuilder(256);

    internal SpeedReadoutFeature() : base(ItemLog.For("M-002", "Speed Readout")) { }

    internal override string Id => "Speed Readout";
    internal override bool ToggleOn => Plugin.Cfg.SpeedReadout.Value && Plugin.Cfg.DebugOverlay.Value; // drawn by the overlay
    internal override bool IsMechanic => false;   // diagnostic: independent of the master key and of the server

    protected override void OnEnable(MobilitySession session)
    {
        _session = session;
        _myLastT = _otherLastT = -1f;
        _myPeak = _otherPeak = 0f;
        _other = null;
        Active = this;
        Log.Info($"Speed readout on; TRL-StancesAndMobility loaded: {(OldModLoaded ? "yes" : "no")}.");
    }

    protected override void OnDisable()
    {
        Active = null;
        _session = null;
        _other = null;
    }

    /// <summary>Called by the debug overlay 4 times per second, main thread.</summary>
    internal void Sample(StringBuilder sb)
    {
        long t0 = CostMeter.Begin();
        try
        {
            Player? me = _session?.LocalPlayer;
            if (me == null || _session == null) return;
            float now = Time.time;
            Measure(me.Position, now, ref _myLast, ref _myLastT, ref _mySpeed, ref _myPeak);

            Player? nearest = FindNearest(_session.World, me);
            if (!ReferenceEquals(nearest, _other)) { _other = nearest; _otherLastT = -1f; _otherPeak = 0f; _otherSpeed = 0f; }
            if (_other != null) Measure(_other.Position, now, ref _otherLast, ref _otherLastT, ref _otherSpeed, ref _otherPeak);

            sb.Append("Old mod (StancesAndMobility): ").Append(OldModLoaded ? "loaded" : "not loaded").Append('\n');
            Line(sb, "Me", me, _mySpeed, _myPeak);
            if (_other == null) sb.Append("Nearest: none\n");
            else Line(sb.Append("Nearest ").Append(_other.IsAI ? "(AI) " : "").Append(Vector3.Distance(me.Position, _other.Position).ToString("F0", CultureInfo.InvariantCulture)).Append(" m "), _other.Profile?.Nickname ?? "?", _other, _otherSpeed, _otherPeak);

            if (now >= _nextLog)
            {
                _nextLog = now + 2f;
                _log.Length = 0;
                Line(_log.Append("speed "), "Me", me, _mySpeed, _myPeak);
                if (_other != null) Line(_log.Append(" | nearest "), _other.Profile?.Nickname ?? "?", _other, _otherSpeed, _otherPeak);
                Log.Info(_log.ToString().Replace('\n', ' '));
            }
        }
        catch (System.Exception ex) { ThrottledLog.Error(Log, "speed readout", ex); }
        finally { CostMeter.End(CostSlot, t0); }
    }

    private static void Measure(Vector3 pos, float now, ref Vector3 last, ref float lastT, ref float speed, ref float peak)
    {
        if (lastT >= 0f && now > lastT)
        {
            Vector3 d = pos - last;
            d.y = 0f;                                   // horizontal speed only
            speed = d.magnitude / (now - lastT);
            if (speed > peak && speed < 20f) peak = speed;  // > 20 m/s = teleport/respawn, not movement
        }
        last = pos;
        lastT = now;
    }

    private static Player? FindNearest(GameWorld world, Player me)
    {
        Player? best = null;
        float bestSq = float.MaxValue;
        var list = world.AllAlivePlayersList;           // ref: Assembly-CSharp/EFT/GameWorld.cs:556
        for (int i = 0; i < list.Count; i++)
        {
            Player p = list[i];
            if (p == null || ReferenceEquals(p, me)) continue;
            float sq = (p.Position - me.Position).sqrMagnitude;
            if (sq < bestSq) { bestSq = sq; best = p; }
        }
        return best;
    }

    // ref: Assembly-CSharp/EFT/MovementContext.cs:910 (MaxSpeed), :781 (SprintSpeed), :1014 (CharacterMovementSpeed), :1167 (IsSprintEnabled)
    private static void Line(StringBuilder sb, string who, Player p, float speed, float peak)
    {
        MovementContext? mc = p.MovementContext;
        sb.Append(who).Append(": ").Append(speed.ToString("F2", CultureInfo.InvariantCulture)).Append(" m/s (peak ")
          .Append(peak.ToString("F2", CultureInfo.InvariantCulture)).Append(')');
        if (mc != null)
        {
            sb.Append(" sprint ").Append(mc.IsSprintEnabled ? "on" : "off")
              .Append(" | MaxSpeed ").Append(mc.MaxSpeed.ToString("F2", CultureInfo.InvariantCulture))
              .Append(" SprintSpeed ").Append(mc.SprintSpeed.ToString("F2", CultureInfo.InvariantCulture))
              .Append(" MoveSpeed ").Append(mc.CharacterMovementSpeed.ToString("F2", CultureInfo.InvariantCulture));
        }
        sb.Append('\n');
    }
}
