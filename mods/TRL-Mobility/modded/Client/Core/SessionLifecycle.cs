using System;
using System.Collections.Generic;
using EFT;

namespace TarkovRedLine.Mobility.Core;

internal static class SessionLifecycle
{
    internal static MobilitySession? Current { get; private set; }
    private static int _serial;
    private static GameWorld? _waitingWorld;
    private static bool _lastMaster = true;   // last "Enable Mod (Global)" value seen by Sync, for the log line   // world we subscribed OnPersonAdd on, while the local player does not exist yet

    internal static void Begin(SessionKind kind, GameWorld world)
    {
        if (Current != null)
        {
            if (ReferenceEquals(Current.World, world) && Current.Kind == kind) return; // same session: nothing to do
            End("new session without end of the previous one");                       // never two sessions
        }

        Current = new MobilitySession(kind, world, ++_serial);
        EssentialValues.RequestIfNeeded();   // retry while the server has not answered (async)
        bool hasPlayer = Current.TryResolvePlayer();
        Plugin.Log.LogInfo($"[TRL-Mobility] Session {Current.Serial} ({kind}) started; local player: {(hasPlayer ? Current.LocalPlayer!.ProfileId : "not yet")}.");
        Plugin.Log.LogInfo($"[TRL-Mobility] Essential values: {EssentialValues.State}.");
        if (!hasPlayer) WaitForPlayer(world);
        Sync();
    }

    internal static void End(string reason)
    {
        if (Current == null) return;   // idempotent: a second end signal does nothing
        int serial = Current.Serial;
        StopWaiting();
        Current = null;                // Sync below sees "no session" and turns everything off
        Sync();
        CostMeter.Reset();
        Plugin.Log.LogInfo($"[TRL-Mobility] Session {serial} ended ({reason}); 0 features on.");
    }

    /// <summary>Turns on or off only the difference. Called on start, end, player arrival and every F12 change.</summary>
    internal static void Sync()
    {
        MobilitySession? s = Current;
        List<Feature> features = Plugin.Features;
        bool values = EssentialValues.Ready;
        bool master = Plugin.Cfg.MasterEnabled.Value;
        int on = 0, mechanicsOn = 0;
        for (int i = 0; i < features.Count; i++)
        {
            Feature f = features[i];
            bool want = s != null
                        && f.ToggleOn
                        && (!f.IsMechanic || master)
                        && (!f.NeedsServerValues || values)
                        && (!f.NeedsLocalPlayer || s.TryResolvePlayer());
            f.SetActive(want, s);
            if (f.IsActive) { on++; if (f.IsMechanic) mechanicsOn++; }
        }
        if (master != _lastMaster)
        {
            _lastMaster = master;
            Plugin.Log.LogInfo(master
                ? $"[TRL-Mobility] Enable Mod (Global) ON: mechanics of your character follow their own keys ({mechanicsOn} on)."
                : "[TRL-Mobility] Enable Mod (Global) OFF: all mechanics of your character are off.");
        }
        if (s != null) Plugin.Log.LogInfo($"[TRL-Mobility] Features on: {on} ({mechanicsOn} mechanics).");
    }

    // ref: Assembly-CSharp/EFT/GameWorld.cs:991 (OnPersonAdd), invoked at :2305 after MainPlayer is set at :2277
    private static void WaitForPlayer(GameWorld world)
    {
        if (_waitingWorld != null) return;
        _waitingWorld = world;
        world.OnPersonAdd += OnPersonAdd;
    }

    private static void StopWaiting()
    {
        if (_waitingWorld == null) return;
        _waitingWorld.OnPersonAdd -= OnPersonAdd;
        _waitingWorld = null;
    }

    private static void OnPersonAdd(IPlayer person)
    {
        try
        {
            if (person == null || !person.IsYourPlayer) return;
            StopWaiting();
            MobilitySession? s = Current;
            if (s == null || !s.TryResolvePlayer()) return;
            Plugin.Log.LogInfo($"[TRL-Mobility] Session {s.Serial}: local player arrived ({s.LocalPlayer!.ProfileId}).");
            Sync();
        }
        catch (Exception ex) { ThrottledLog.Error("local player arrival", ex); }
    }
}
