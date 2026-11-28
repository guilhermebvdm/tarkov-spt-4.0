// Core/Probe.cs
using System;
using System.Diagnostics;
using System.Threading;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>Token devolvido por Enter e entregue a Exit. É struct: o Harmony guarda em variável local, sem alocação.</summary>
internal struct Tok
{
    public long T;
    public int Epoch;
    /// <summary>0 = ignorar, 1 = thread principal (empilhado), 2 = outra thread.</summary>
    public sbyte Kind;
}

internal struct LayerTok
{
    public Tok Tok;
    public int Sys;
}

/// <summary>
/// Cronômetro por sistema com tempo próprio (self) e inclusivo. Na thread principal usa uma pilha para que o tempo
/// de um sistema aninhado não seja contado duas vezes. Em outras threads só soma o tempo inclusivo, à parte.
/// </summary>
internal static class Probe
{
    const int MaxDepth = 64;

    static readonly long[] ChildTicks = new long[MaxDepth + 2];
    static int _depth;

    internal static int MainThreadId;
    internal static volatile bool Active;
    internal static int Epoch;

    internal static readonly long[] SelfTicks = new long[Sys.Count];
    internal static readonly long[] InclTicks = new long[Sys.Count];
    internal static readonly int[] Calls = new int[Sys.Count];
    internal static readonly long[] OffThreadTicks = new long[Sys.Count];

    /// <summary>
    /// Custo de um gancho completo (par Enter/Exit dentro do trampolim do Harmony), em nanossegundos, calibrado no Awake
    /// por PatchRegistry.CalibrateHooks. Enquanto não houver essa calibração, vale o custo do par puro (HookNsRaw).
    /// </summary>
    internal static double HookNs = 100;

    /// <summary>Custo do par Enter/Exit sem o Harmony (Calibrate).</summary>
    internal static double HookNsRaw = 100;

    public static Tok Enter()
    {
        if (!Active) return default;
        Tok tok;
        tok.T = Stopwatch.GetTimestamp();
        tok.Epoch = Epoch;
        if (Environment.CurrentManagedThreadId == MainThreadId)
        {
            if (_depth >= MaxDepth) return default;
            _depth++;
            ChildTicks[_depth] = 0;
            tok.Kind = 1;
        }
        else
        {
            tok.Kind = 2;
        }
        return tok;
    }

    public static void Exit(int sys, Tok tok)
    {
        if (tok.Kind == 0 || tok.Epoch != Epoch) return;
        long dt = Stopwatch.GetTimestamp() - tok.T;
        if (tok.Kind == 2)
        {
            Interlocked.Add(ref OffThreadTicks[sys], dt);
            return;
        }

        int d = _depth;
        if (d <= 0) return;
        long self = dt - ChildTicks[d];
        if (self < 0) self = 0;
        _depth = d - 1;
        ChildTicks[d - 1] += dt;

        SelfTicks[sys] += self;
        // ref: CR-01-04 — incl conta em dobro quando o mesmo sistema aninha nele mesmo (path); usar o sum (tempo próprio) como custo.
        InclTicks[sys] += dt;
        Calls[sys]++;
    }

    /// <summary>Zera os acumuladores do frame. Também recupera uma pilha desbalanceada.</summary>
    public static void ResetFrame()
    {
        _depth = 0;
        Array.Clear(SelfTicks, 0, Sys.Count);
        Array.Clear(InclTicks, 0, Sys.Count);
        Array.Clear(Calls, 0, Sys.Count);
    }

    public static void ResetAll()
    {
        ResetFrame();
        Array.Clear(OffThreadTicks, 0, Sys.Count);
    }

    public static double TicksToMs(long ticks) => ticks * 1000.0 / Stopwatch.Frequency;

    /// <summary>Mede o custo de um par Enter/Exit. Chamar no Awake, na thread principal.</summary>
    public static void Calibrate()
    {
        MainThreadId = Environment.CurrentManagedThreadId;
        bool was = Active;
        Active = true;
        Epoch++;
        const int N = 200_000;
        long t0 = Stopwatch.GetTimestamp();
        for (int i = 0; i < N; i++)
        {
            Tok tok = Enter();
            Exit(Sys.Brain, tok);
        }
        long dt = Stopwatch.GetTimestamp() - t0;
        HookNsRaw = HookNs = dt * 1e9 / Stopwatch.Frequency / N;
        Active = was;
        Epoch++;
        ResetAll();
    }
}
