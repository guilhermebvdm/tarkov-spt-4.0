// Core/Window.cs
using System;
using TarkovRedLine.BotMeter.Output;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>Agregados de uma janela de tempo (1 s no começo da raid, 10 s depois). Reaproveitada, sem alocar.</summary>
internal sealed class Window
{
    public readonly LogHistogram Frame = new();
    public readonly LogHistogram Close = new();
    public readonly LogHistogram[] Self = new LogHistogram[Sys.Count];
    public readonly double[] InclMs = new double[Sys.Count];
    public readonly long[] Calls = new long[Sys.Count];
    public readonly int[] ActiveFrames = new int[Sys.Count];

    public double StartT;
    public char Phase = 'c';
    public int Frames, UnfocusedFrames, GcCollections;
    public double AllocSumKb, AllocMaxKb;

    public bool BotsAvailable;
    public int BotSamples;
    public readonly int[] BotMin = new int[3], BotMax = new int[3];
    public readonly long[] BotSum = new long[3];
    // Estado do censo, não agregado: vale o último conhecido (-1 até o primeiro censo), mesmo numa janela de 1 s sem censo (CR-01-02).
    public int Retained = -1, RetainedDead = -1, RetainedGone = -1;

    /// <summary>Jogadores remotos vivos (ObservedPlayer do FIKA), mínimo, soma e máximo das amostras de 1 s.</summary>
    public int RemoteSamples, RemoteMin, RemoteMax;
    public long RemoteSum;

    public Window()
    {
        for (int i = 0; i < Sys.Count; i++) Self[i] = new LogHistogram();
    }

    public void Reset(double startT, char phase)
    {
        StartT = startT;
        Phase = phase;
        Frame.Reset();
        Close.Reset();
        for (int i = 0; i < Sys.Count; i++) Self[i].Reset();
        Array.Clear(InclMs, 0, Sys.Count);
        Array.Clear(Calls, 0, Sys.Count);
        Array.Clear(ActiveFrames, 0, Sys.Count);
        Frames = UnfocusedFrames = GcCollections = 0;
        AllocSumKb = AllocMaxKb = 0;
        BotsAvailable = false;
        BotSamples = 0;
        for (int i = 0; i < 3; i++) { BotMin[i] = int.MaxValue; BotMax[i] = 0; BotSum[i] = 0; }
        RemoteSamples = 0;
        RemoteMin = int.MaxValue;
        RemoteMax = 0;
        RemoteSum = 0;
    }

    public void AddBots(in BotCounts c)
    {
        Retained = c.Retained;
        RetainedDead = c.RetainedDead;
        RetainedGone = c.RetainedGone;
        if (c.RemoteKnown)
        {
            RemoteSamples++;
            if (c.Remote < RemoteMin) RemoteMin = c.Remote;
            if (c.Remote > RemoteMax) RemoteMax = c.Remote;
            RemoteSum += c.Remote;
        }
        if (!c.Available) return;
        BotsAvailable = true;
        BotSamples++;
        Track(0, c.Awake);
        Track(1, c.Asleep);
        Track(2, c.Dead);
    }

    void Track(int i, int v)
    {
        if (v < BotMin[i]) BotMin[i] = v;
        if (v > BotMax[i]) BotMax[i] = v;
        BotSum[i] += v;
    }

    static void P4(LineBuilder b, LogHistogram h) =>
        b.Ch('[').Ms(h.Percentile(0.50)).Ch(',').Ms(h.Percentile(0.95)).Ch(',').Ms(h.Percentile(0.99)).Ch(',').Ms(h.Max).Ch(']');

    void Bots(LineBuilder b, string key, int i)
    {
        b.Raw(",\"").Raw(key).Raw("\":[");
        if (BotSamples == 0) b.Raw("0,0,0");
        else b.Int(BotMin[i]).Ch(',').Ms((double)BotSum[i] / BotSamples).Ch(',').Int(BotMax[i]);
        b.Ch(']');
    }

    /// <summary>Uma linha JSON da janela. hookEstMs = custo estimado dos ganchos nesta janela.</summary>
    public void Write(LineBuilder b, double endT, double hookEstMs, bool light, int dropped, double[] offMs)
    {
        b.Raw("{\"k\":\"w\",\"t0\":").Ms(StartT).Raw(",\"t1\":").Ms(endT);
        b.Raw(",\"ph\":\"").Ch(Phase).Raw("\",\"n\":").Int(Frames).Raw(",\"unf\":").Int(UnfocusedFrames);
        b.Raw(",\"frame\":");
        P4(b, Frame);

        b.Raw(",\"bots\":{\"on\":").Int(BotsAvailable ? 1 : 0);
        Bots(b, "awake", 0);
        Bots(b, "asleep", 1);
        Bots(b, "dead", 2);
        b.Raw(",\"remote\":[");
        if (RemoteSamples == 0) b.Raw("0,0,0");
        else b.Int(RemoteMin).Ch(',').Ms((double)RemoteSum / RemoteSamples).Ch(',').Int(RemoteMax);
        b.Ch(']');
        b.Raw(",\"retained\":").Int(Retained).Raw(",\"retained_dead\":").Int(RetainedDead).Raw(",\"retained_gone\":").Int(RetainedGone).Ch('}');

        b.Raw(",\"gc\":{\"n\":").Int(GcCollections).Raw(",\"alloc_kb_avg\":")
         .Ms(Frames > 0 ? AllocSumKb / Frames : 0).Raw(",\"alloc_kb_max\":").Ms(AllocMaxKb).Ch('}');

        b.Raw(",\"sys\":{");
        bool first = true;
        for (int s = 0; s < Sys.Count; s++)
        {
            if (Calls[s] == 0 && offMs[s] <= 0) continue;
            if (!first) b.Ch(',');
            first = false;
            b.Ch('"').Raw(Sys.Names[s]).Raw("\":{\"n\":").Int(Calls[s]).Raw(",\"fr\":").Int(ActiveFrames[s])
             .Raw(",\"self\":");
            P4(b, Self[s]);
            b.Raw(",\"sum\":").Ms(Self[s].Sum).Raw(",\"incl\":").Ms(InclMs[s]).Raw(",\"off\":").Ms(offMs[s]).Ch('}');
        }
        b.Ch('}');

        b.Raw(",\"meter\":{\"close\":");
        P4(b, Close);
        b.Raw(",\"hook_est_ms\":").Ms(hookEstMs).Raw(",\"light\":").Int(light ? 1 : 0).Ch('}');
        b.Raw(",\"drop\":").Int(dropped).Ch('}').Nl();
    }
}

/// <summary>Caixa-preta: os últimos 5 s de detalhe por frame, em memória pré-alocada (1200 frames = 5 s a 240 FPS).</summary>
internal sealed class FrameRing
{
    const int Cap = 1200;
    readonly float[] _t = new float[Cap];
    readonly float[] _frame = new float[Cap];
    readonly float[] _sys = new float[Cap * Sys.Count];
    int _head, _count;

    public void Clear()
    {
        _head = _count = 0;
    }

    public void Push(float t, float frameMs)
    {
        int i = _head;
        _t[i] = t;
        _frame[i] = frameMs;
        int o = i * Sys.Count;
        for (int s = 0; s < Sys.Count; s++) _sys[o + s] = (float)Probe.TicksToMs(Probe.SelfTicks[s]);
        _head = (i + 1) % Cap;
        if (_count < Cap) _count++;
    }

    /// <summary>
    /// Escreve "d":[[t,frame,s0..sN],...]. O último segundo sai frame a frame; o resto é amostrado
    /// para caber em cerca de 120 linhas. Valores zero saem como "0".
    /// </summary>
    public void Dump(LineBuilder b, float now, float seconds)
    {
        int older = 0;
        for (int k = 0; k < _count; k++)
        {
            int i = (_head - _count + k + Cap) % Cap;
            if (_t[i] >= now - seconds && _t[i] < now - 1f) older++;
        }
        int step = Math.Max(1, (older + 119) / 120);

        b.Raw(",\"d\":[");
        bool first = true;
        int seen = 0;
        for (int k = 0; k < _count; k++)
        {
            int i = (_head - _count + k + Cap) % Cap;
            float t = _t[i];
            if (t < now - seconds) continue;
            if (t < now - 1f && (seen++ % step) != 0) continue;
            if (!first) b.Ch(',');
            first = false;
            b.Ch('[').Ms2(t).Ch(',').Ms2(_frame[i]);
            int o = i * Sys.Count;
            for (int s = 0; s < Sys.Count; s++) b.Ch(',').Ms2(_sys[o + s]);
            b.Ch(']');
        }
        b.Ch(']');
    }
}
