using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SPT.Common.Http;

namespace TarkovRedLine.Mobility.Core;

internal enum AdjustMode { Multiplier, Offset }

// Fields below are filled by Newtonsoft from the server answer (CS0649 does not see that).
#pragma warning disable CS0649

/// <summary>One essential value as sent by the server (reanalysis D13).</summary>
internal sealed class EssentialValue
{
    [JsonProperty("base")] public double Base;
    [JsonProperty("mode")] public AdjustMode Mode;
    [JsonProperty("factory")] public double Factory;
    [JsonProperty("adjustMin")] public double AdjustMin;
    [JsonProperty("adjustMax")] public double AdjustMax;

    /// <summary>Final value = base with the player's adjustment, the adjustment clamped to the server limits.</summary>
    internal float Apply(double playerAdjustment)
    {
        double adj = playerAdjustment < AdjustMin ? AdjustMin : (playerAdjustment > AdjustMax ? AdjustMax : playerAdjustment);
        return (float)(Mode == AdjustMode.Multiplier ? Base * adj : Base + adj);
    }
}

internal sealed class EssentialsPayload
{
    [JsonProperty("schema")] public int Schema;
    [JsonProperty("mod")] public string Mod = "";
    [JsonProperty("version")] public string Version = "";
    [JsonProperty("values")] public Dictionary<string, EssentialValue> Values = new Dictionary<string, EssentialValue>();
    [JsonProperty("curves")] public Dictionary<string, double[][]> Curves = new Dictionary<string, double[][]>();
}

#pragma warning restore CS0649

/// <summary>
/// The single source of essential values for every mechanic (reanalysis rule 10, D13). Filled only by the
/// server's answer; without it, Ready stays false and no mechanic turns on (the game stays vanilla).
/// The fetch never blocks the main thread: it runs async at boot and again at session start while not Ready.
/// </summary>
internal static class EssentialValues
{
    internal const int SupportedSchema = 1;
    internal const string Route = "/trl/mobility/essentials";

    private static volatile EssentialsPayload? _payload;
    private static int _fetching;              // 1 while a request is in flight
    private static int _mainThreadId;
    private static bool _warned;

    internal static bool Ready => _payload != null;
    internal static string State { get; private set; } = "not requested";

    internal static void Init() => _mainThreadId = Thread.CurrentThread.ManagedThreadId;

    internal static bool TryGet(string key, out EssentialValue value)
    {
        value = null!;
        EssentialsPayload? p = _payload;
        return p != null && p.Values.TryGetValue(key, out value);
    }

    internal static bool TryGetCurve(string key, out double[][] points)
    {
        points = null!;
        EssentialsPayload? p = _payload;
        return p != null && p.Curves.TryGetValue(key, out points);
    }

    /// <summary>Starts a request if none is in flight and the values are not loaded yet.</summary>
    internal static void RequestIfNeeded()
    {
        if (Ready || Interlocked.Exchange(ref _fetching, 1) == 1) return;
        _ = FetchAsync();
    }

    private static async Task FetchAsync()
    {
        try
        {
            State = "requesting";
            string json = await RequestHandler.GetJsonAsync(Route);
            EssentialsPayload? p = string.IsNullOrWhiteSpace(json) ? null : JsonConvert.DeserializeObject<EssentialsPayload>(json);
            if (p == null || p.Values == null)
            {
                Fail("empty answer (is TRL-Mobility-Server installed on the SPT server?)");
                return;
            }
            if (p.Schema != SupportedSchema)
            {
                Fail($"server schema {p.Schema}, client expects {SupportedSchema} (server and client versions differ)");
                return;
            }
            p.Curves ??= new Dictionary<string, double[][]>();
            _payload = p;
            State = $"loaded from server {p.Version} ({p.Values.Count} values, {p.Curves.Count} curves)";
            Plugin.Log.LogInfo($"[TRL-Mobility] Essential values {State}.");
            // Sync touches Harmony and Unity objects: only on the main thread. If the answer arrives on another
            // thread (no Unity synchronization context), mechanics turn on at the next session start or F12 change.
            if (Thread.CurrentThread.ManagedThreadId == _mainThreadId) SessionLifecycle.Sync();
        }
        catch (Exception ex)
        {
            Fail($"{ex.GetType().Name}: {ex.Message}");
        }
        finally
        {
            Interlocked.Exchange(ref _fetching, 0);
        }
    }

    private static void Fail(string reason)
    {
        State = "no answer: " + reason;
        if (_warned) return;   // one warning per game run; retries at each session start stay silent
        _warned = true;
        Plugin.Log.LogWarning($"[TRL-Mobility] Server values unavailable, mechanics stay off and the game stays vanilla: {reason}");
    }
}
