using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
        if (double.IsNaN(playerAdjustment) || double.IsInfinity(playerAdjustment)) playerAdjustment = Factory; // hand-edited cfg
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
/// The fetch never blocks the main thread: it runs async at boot and again at session start while not Ready,
/// unless the server refused for good. SPT's HTTP client logs its own errors for each failed attempt.
/// </summary>
internal static class EssentialValues
{
    internal const int SupportedSchema = 1;
    internal const string Route = "/trl/mobility/essentials";

    private static volatile EssentialsPayload? _payload;
    private static int _fetching;              // 1 while a request is in flight
    private static volatile bool _completed;   // a request finished (any result); consumed on the main thread by Plugin.Update
    private static bool _definitive;           // the server answered "no" for good (route missing, other version): stop asking
    private static bool _warned;

    internal static bool Ready => _payload != null;
    internal static string State { get; private set; } = "not requested";

    /// <summary>Called by Plugin.Update on the main thread; true once per finished request.</summary>
    internal static bool TakeCompleted()
    {
        if (!_completed) return false;
        _completed = false;
        return true;
    }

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

    /// <summary>
    /// Starts a request if none is in flight, the values are not loaded and the server has not refused for good.
    /// Main thread only (Awake, session start): it turns on Plugin.Update until the request finishes.
    /// </summary>
    internal static bool RequestIfNeeded()
    {
        if (Ready || _definitive || Interlocked.Exchange(ref _fetching, 1) == 1) return false;
        _ = FetchAsync();
        return true;
    }

    private static async Task FetchAsync()
    {
        try
        {
            State = "requesting";
            if (ItemLog.Server.On) ItemLog.Server.Debug($"Request {Route} started.");
            long started = System.Diagnostics.Stopwatch.GetTimestamp();
            string json = await RequestHandler.GetJsonAsync(Route);
            if (ItemLog.Server.On)
                ItemLog.Server.Debug($"Answer in {(System.Diagnostics.Stopwatch.GetTimestamp() - started) * 1000.0 / System.Diagnostics.Stopwatch.Frequency:F0} ms, {json?.Length ?? 0} chars.");
            if (string.IsNullOrWhiteSpace(json)) { Fail("empty answer", definitive: false); return; }

            JObject root = JObject.Parse(json);   // schema first: a newer server may use fields this client cannot read
            int schema = root.Value<int?>("schema") ?? 0;
            if (schema != SupportedSchema)
            {
                Fail($"server answer format {schema}, client expects {SupportedSchema} (TRL-Mobility client and server versions differ)", definitive: true);
                return;
            }
            EssentialsPayload? p = root.ToObject<EssentialsPayload>();
            if (p == null || p.Values == null) { Fail("answer without values", definitive: true); return; }
            p.Curves ??= new Dictionary<string, double[][]>();
            DropInvalid(p);
            _payload = p;
            if (ItemLog.Server.On)
                foreach (KeyValuePair<string, EssentialValue> kv in p.Values)
                    ItemLog.Server.Debug($"Value {kv.Key}: base {kv.Value.Base}, {kv.Value.Mode}, factory {kv.Value.Factory}, adjust {kv.Value.AdjustMin}..{kv.Value.AdjustMax}.");
            State = $"loaded from server {p.Version} ({p.Values.Count} values, {p.Curves.Count} curves)";
            ItemLog.Server.Info($"Essential values {State}.");
        }
        catch (Exception ex)
        {
            // SPT's client throws "Http response status code: NotFound" when the route does not exist (server part missing).
            bool missing = ex.Message.IndexOf("NotFound", StringComparison.OrdinalIgnoreCase) >= 0;
            Fail(missing ? "TRL-Mobility-Server is not installed on the SPT server (route not found)" : $"{ex.GetType().Name}: {ex.Message}", definitive: missing);
        }
        finally
        {
            Interlocked.Exchange(ref _fetching, 0);
            _completed = true;
        }
    }

    private static void DropInvalid(EssentialsPayload p)
    {
        List<string>? bad = null;
        foreach (KeyValuePair<string, EssentialValue> kv in p.Values)
        {
            EssentialValue v = kv.Value;
            if (v == null || double.IsNaN(v.Base) || v.AdjustMin > v.AdjustMax) (bad ??= new List<string>()).Add(kv.Key);
        }
        if (bad == null) return;
        foreach (string k in bad) p.Values.Remove(k);
        ItemLog.Server.Warn($"Ignored invalid server values: {string.Join(", ", bad)}.");
    }

    private static void Fail(string reason, bool definitive)
    {
        if (definitive) _definitive = true;
        State = "no answer: " + reason;
        if (_warned) return;   // one warning per game run; retries at each session start stay silent
        _warned = true;
        ItemLog.Server.Warn($"Server values unavailable, mechanics stay off and the game stays vanilla: {reason}");
    }
}
