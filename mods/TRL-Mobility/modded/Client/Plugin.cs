using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;
using TarkovRedLine.Mobility.Core;
using TarkovRedLine.Mobility.Features;
using TarkovRedLine.Mobility.Patches;

namespace TarkovRedLine.Mobility;

[BepInPlugin(Guid, Name, Version)]
[BepInDependency("com.fika.core", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("com.trl.stancesandmobility", BepInDependency.DependencyFlags.SoftDependency)]   // loads first, so the "old mod loaded" checks see it (review R-08)   // FIKA loads first, so the check in item 005 sees it
public sealed class Plugin : BaseUnityPlugin
{
    public const string Guid = "com.trl.mobility";
    public const string Name = "TRL-Mobility";
    public const string Version = "0.12.1";

    internal static ManualLogSource Log = null!;
    internal static MobilityConfig Cfg = null!;
    internal static readonly List<Feature> Features = new List<Feature>();
    internal static Plugin? Instance;

    private void Awake()
    {
        Log = Logger;
        try
        {
            // Config first: if it fails, nothing is patched and the game stays vanilla.
            Cfg = new MobilityConfig(Config);
            ItemLog.Init(Config);   // per-item log keys (M-001, M-010; each feature adds its own)
        }
        catch (Exception ex)
        {
            Log.LogError("[TRL-Mobility][M-001] Config failed to load; the mod is OFF for this boot. " + ex);
            enabled = false;
            return;
        }

        Features.Add(new DebugOverlayFeature());
        Features.Add(new DevTestFeature());
        Features.Add(new ProneHandsBusyFeature());
        Features.Add(new SpeedReadoutFeature());
        Features.Add(new PoseSpeedFeature());
        Features.Add(new BotPoseSpeedFeature());
        Features.Add(new WalkSprintFeature());
        Features.Add(new BotWalkSprintFeature());
        Features.Add(new CrouchRunFeature());
        Features.Add(new ProneRunFeature());
        Features.Add(new InertiaFeature());
        Features.Add(new BotInertiaFeature());
        Features.Add(new OxygenDrainFeature());
        Features.Add(new BreathAudioFeature());
        Features.Add(new OxygenBarFeature());
        EventHandler onInertia = (_, __) =>
        {
            if (InertiaFeature.Instance?.IsActive != true && BotInertiaFeature.Instance?.IsActive != true) return;
            Inertia.Refresh();
            Inertia.RecomputeAll();
        };
        Cfg.InertiaStrengthAdjust.SettingChanged += onInertia;
        Cfg.InertiaCapAdjust.SettingChanged += onInertia;
        if (ProneRun.FikaLoaded)
        {
            try { ProneRun.NetInit(); }
            catch (Exception ex) { Log.LogError($"[TRL-Mobility][M-005] FIKA packet setup failed: {ex}"); }
        }
        Cfg.AnyToggleChanged += SessionLifecycle.Sync;
        Cfg.PoseKeysChanged += OnPoseKeysChanged;
        Cfg.PoseAdjustChanged += OnPoseAdjustChanged;
        Cfg.WalkAdjustChanged += OnWalkAdjustChanged;

        SessionPatches.EnableAll();
        Instance = this;
        enabled = false;         // no Update until a server request is in flight
        RequestServerValues();   // async: never blocks the boot
        ItemLog.Base.Info($"{Version} loaded; 0 features on (outside a session).");
    }

    // Item 009: crouch/lean on/off decides what is wrapped on each character, so both features restart.
    private static void OnPoseKeysChanged()
    {
        MobilitySession? s = SessionLifecycle.Current;
        PoseSpeedFeature.Instance?.SetActive(false, s);
        BotPoseSpeedFeature.Instance?.SetActive(false, s);
        SessionLifecycle.Sync();
    }

    // Item 003: new multipliers; the walk, weight and armor limits are stored values, so they are computed again.
    private static void OnWalkAdjustChanged()
    {
        if (WalkSprintFeature.Instance?.IsActive != true && BotWalkSprintFeature.Instance?.IsActive != true) return;
        WalkSprint.Refresh();
        WalkSprint.RecomputeAll();
    }

    private static void OnPoseAdjustChanged()
    {
        PoseSpeedFeature.Instance?.Reapply();
        BotPoseSpeedFeature.Instance?.Reapply();
    }

    /// <summary>Main thread only. Update runs only while a request is in flight, then turns itself off.</summary>
    internal static void RequestServerValues()
    {
        if (EssentialValues.RequestIfNeeded() && Instance != null) Instance.enabled = true;
    }

    // Runs only while a server request is in flight (enabled by RequestServerValues): one bool read per frame
    // for that short time, then disabled. Applies the answer on the main thread, also in the middle of a session
    // (same as turning a mechanic on in F12).
    private void Update()
    {
        if (!EssentialValues.TakeCompleted()) return;
        enabled = false;
        if (EssentialValues.Ready) SessionLifecycle.Sync();
    }
}
