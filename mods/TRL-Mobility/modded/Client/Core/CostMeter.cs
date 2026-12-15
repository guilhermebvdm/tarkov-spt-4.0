using System.Collections.Generic;
using System.Diagnostics;

namespace TarkovRedLine.Mobility.Core;

/// <summary>
/// Per-feature cost without allocation. A feature wraps its per-frame work in Begin/End.
/// Measures only while the debug overlay is on; off, Begin returns 0 and End does nothing.
/// </summary>
internal static class CostMeter
{
    internal const double BudgetMs = 0.05;   // reanalysis D6
    internal static bool Enabled;            // written by DebugOverlayFeature
    private static readonly List<Feature> _owners = new List<Feature>();
    private static long[] _frameTicks = new long[8];
    internal static double[] AvgMs = new double[8];
    internal static double[] PeakMs = new double[8];

    internal static int Register(Feature f)
    {
        _owners.Add(f);
        int slot = _owners.Count - 1;
        if (slot >= _frameTicks.Length)
        {
            int size = _frameTicks.Length * 2;
            System.Array.Resize(ref _frameTicks, size);
            System.Array.Resize(ref AvgMs, size);
            System.Array.Resize(ref PeakMs, size);
        }
        return slot;
    }

    internal static int Count => _owners.Count;
    internal static Feature OwnerOf(int slot) => _owners[slot];

    internal static long Begin() => Enabled ? Stopwatch.GetTimestamp() : 0L;

    internal static void End(int slot, long started)
    {
        if (started == 0L) return;
        _frameTicks[slot] += Stopwatch.GetTimestamp() - started;
    }

    /// <summary>Closes the frame: exponential moving average and decaying peak. Called once per frame by the overlay.</summary>
    internal static void CloseFrame()
    {
        double toMs = 1000.0 / Stopwatch.Frequency;
        for (int i = 0; i < _owners.Count; i++)
        {
            double ms = _frameTicks[i] * toMs;
            _frameTicks[i] = 0L;
            AvgMs[i] += (ms - AvgMs[i]) * 0.05;
            PeakMs[i] = ms > PeakMs[i] ? ms : PeakMs[i] * 0.995;
        }
    }

    internal static void Reset()
    {
        for (int i = 0; i < _frameTicks.Length; i++) { _frameTicks[i] = 0L; AvgMs[i] = 0; PeakMs[i] = 0; }
    }
}
