// BotMeterPlugin.cs
using System;
using System.Diagnostics;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using TarkovRedLine.BotMeter.Core;
using TarkovRedLine.BotMeter.Patches;
using UnityEngine;

namespace TarkovRedLine.BotMeter;

[BepInPlugin(Guid, Name, Version)]
[BepInDependency("xyz.drakia.bigbrain", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("me.sol.sain", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("com.fika.core", BepInDependency.DependencyFlags.SoftDependency)]
public class BotMeterPlugin : BaseUnityPlugin
{
    public const string Guid = "com.trl.botmeter";
    public const string Name = "TRL-BotMeter";
    public const string Version = "0.1.4";

    /// <summary>Build do EFT para o qual os pontos de medição foram verificados (0.16.9.40087).</summary>
    public const int SupportedEftBuild = 40087;

    internal static ManualLogSource Log = null!;
    internal static int EftBuild;

    void Awake()
    {
        Log = Logger;
        try
        {
            MeterConfig.Bind(Config);

            // Mesmo critério do BigBrain: FilePrivatePart do executável. O Assembly-CSharp.dll vem com versão 0.0.0.0.
            // ref: spt-bigbrain VersionChecker/TarkovVersion.cs
            EftBuild = FileVersionInfo.GetVersionInfo(BepInEx.Paths.ExecutablePath).FilePrivatePart;
            if (EftBuild != SupportedEftBuild)
            {
                Log.LogWarning($"EFT build {EftBuild} is not the supported build {SupportedEftBuild}; meter disabled.");
                MeterConfig.SelfDisabled = true;
                return;
            }

            string dir = Path.Combine(Path.GetDirectoryName(Info.Location) ?? ".", "metrics");
            FrameLoop.MetricsDir = dir;

            Probe.Calibrate();
            PatchRegistry.CalibrateHooks();
            Log.LogInfo($"hook cost: {Probe.HookNs:F0} ns per hook (pair alone: {Probe.HookNsRaw:F0} ns)");
            PatchRegistry.ApplyAll(Log);

            // ref: 0.1.3 — um GameObject próprio com DontDestroyOnLoad era destruído logo após o fim do Chainloader
            // (log do teste em jogo da 0.1.2: "frame loop disabled/destroyed" antes de qualquer LateUpdate). O objeto do
            // próprio plugin é o que o BepInEx protege (HideAndDontSave) e sobrevive, como os demais plugins mostram.
            gameObject.AddComponent<FrameLoop>();

            string rel = dir.StartsWith(BepInEx.Paths.GameRootPath, StringComparison.OrdinalIgnoreCase)
                ? dir.Substring(BepInEx.Paths.GameRootPath.Length).TrimStart('\\', '/')
                : "metrics";
            // ref: CR-01-05 — duas linhas, como pede a spec funcional (status; o que grava e que nada é enviado)
            Log.LogInfo($"{Name} {Version} {(MeterConfig.Enabled.Value ? "ON" : "OFF")}; files in '{rel}'");
            Log.LogInfo("Records only timings, counts and technical context (no player name or ID); sends nothing.");
        }
        catch (Exception e)
        {
            MeterConfig.SelfDisabled = true;
            Log.LogError("init failed, meter disabled: " + e);
        }
    }
}
