using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;
using TarkovRedLine.Mobility.Core;
using TarkovRedLine.Mobility.Features;
using TarkovRedLine.Mobility.Patches;

namespace TarkovRedLine.Mobility;

[BepInPlugin(Guid, Name, Version)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string Guid = "com.trl.mobility";
    public const string Name = "TRL-Mobility";
    public const string Version = "0.2.0";

    internal static ManualLogSource Log = null!;
    internal static MobilityConfig Cfg = null!;
    internal static readonly List<Feature> Features = new List<Feature>();

    private void Awake()
    {
        Log = Logger;
        try
        {
            // Config first: if it fails, nothing is patched and the game stays vanilla.
            Cfg = new MobilityConfig(Config);
        }
        catch (Exception ex)
        {
            Log.LogError("[TRL-Mobility] Config failed to load; the mod is OFF for this boot. " + ex);
            enabled = false;
            return;
        }

        Features.Add(new DebugOverlayFeature());
        Features.Add(new DevTestFeature());
        Cfg.AnyToggleChanged += SessionLifecycle.Sync;

        SessionPatches.EnableAll();
        EssentialValues.Init();
        EssentialValues.RequestIfNeeded();   // async: never blocks the boot
        Log.LogInfo($"[TRL-Mobility] {Version} loaded; 0 features on (outside a session).");
    }
}
