using System.Collections.Generic;
using System.Diagnostics;

namespace TarkovRedLine.Handling.Core;

/// <summary>
/// Mede o custo por recurso sem alocar: o recurso chama Begin/End em volta do trabalho do quadro.
/// Só mede quando o cronômetro está ligado; desligado, Begin retorna 0 e End não faz nada.
/// </summary>
internal static class CostMeter
{
    internal const double BudgetMs = 0.05;   // D-12
    internal static bool Enabled;            // escrito pelo CostOverlayFeature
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
            System.Array.Resize(ref _frameTicks, slot * 2);
            System.Array.Resize(ref AvgMs, slot * 2);
            System.Array.Resize(ref PeakMs, slot * 2);
        }
        return slot;
    }

    internal static int Count => _owners.Count;
    internal static string NameOf(int slot) => _owners[slot].Id;

    internal static long Begin() => Enabled ? Stopwatch.GetTimestamp() : 0L;

    internal static void End(int slot, long started)
    {
        if (started == 0L) return;
        _frameTicks[slot] += Stopwatch.GetTimestamp() - started;
    }

    /// <summary>Fecha o quadro: média móvel e pico com decaimento. Chamado no fim do quadro pelo overlay.</summary>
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
