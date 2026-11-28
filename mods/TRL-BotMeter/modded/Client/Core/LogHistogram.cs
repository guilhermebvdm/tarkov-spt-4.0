// Core/LogHistogram.cs
using System;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>
/// Histograma de tempos em buckets logarítmicos (base 1,2, de 1 µs a cerca de 2 s). Não aloca ao adicionar.
/// Os percentis são aproximados: erro relativo de até cerca de 10%. O máximo e a soma são exatos.
/// </summary>
internal sealed class LogHistogram
{
    public const int Buckets = 80;
    const double Base = 1.2;
    static readonly double InvLogBase = 1.0 / Math.Log(Base);

    readonly int[] _c = new int[Buckets];

    public int Count { get; private set; }
    public float Max { get; private set; }
    public double Sum { get; private set; }

    public void Add(float ms)
    {
        if (float.IsNaN(ms) || ms < 0f) ms = 0f;
        Count++;
        Sum += ms;
        if (ms > Max) Max = ms;

        double us = ms * 1000.0;
        int b = us <= 1.0 ? 0 : (int)(Math.Log(us) * InvLogBase) + 1;
        if (b >= Buckets) b = Buckets - 1;
        _c[b]++;
    }

    /// <summary>Percentil p (0 a 1) em milissegundos. Devolve 0 se vazio.</summary>
    public float Percentile(double p)
    {
        if (Count == 0) return 0f;
        int target = (int)Math.Ceiling(p * Count);
        if (target < 1) target = 1;
        int acc = 0;
        for (int b = 0; b < Buckets; b++)
        {
            acc += _c[b];
            if (acc >= target) return Math.Min(BucketMidMs(b), Max);
        }
        return Max;
    }

    static float BucketMidMs(int b) => b == 0 ? 0.0005f : (float)(Math.Pow(Base, b - 0.5) / 1000.0);

    public void Reset()
    {
        Array.Clear(_c, 0, Buckets);
        Count = 0;
        Max = 0f;
        Sum = 0.0;
    }
}
