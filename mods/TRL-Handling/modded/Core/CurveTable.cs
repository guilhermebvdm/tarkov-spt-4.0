using System;
using UnityEngine;

namespace TarkovRedLine.Handling.Core;

/// <summary>Curvas de um tipo de transição (H-004): uma por canal.</summary>
internal sealed class CurveSet
{
    private const float MaxEnd = 3f;
    private static readonly string[] Names = { "side", "up", "forward", "muzzleUp", "muzzleRight", "rollCw" };

    private readonly MonotoneCurve[] _channels = new MonotoneCurve[6];
    internal readonly float End;   // fim do canal mais demorado

    internal CurveSet(string prefix)
    {
        for (int i = 0; i < 6; i++)
        {
            string name = prefix + "." + Names[i];
            if (!HandlingValues.TryGetCurve(name, out float[] keys))
                throw new InvalidOperationException("o servidor não enviou a curva '" + name + "' (confira se a parte de servidor é da mesma versão)");
            _channels[i] = new MonotoneCurve(name, keys);
            if (_channels[i].End > End) End = _channels[i].End;
        }
        if (End > MaxEnd) throw new InvalidOperationException("curvas '" + prefix + "' passam de 3 segundos");
    }

    /// <summary>Canais 0 a 5 têm curva própria; os cotovelos seguem a altura; o ponto de giro segue o cano.</summary>
    internal MonotoneCurve Of(int channel)
        => _channels[channel < 6 ? channel : channel < PoseChannel.Pivot ? PoseChannel.Up : PoseChannel.MuzzleUp];
}

/// <summary>
/// Curvas das transições, lidas do documento do servidor quando o motor liga: "curve.sN.in.*" (entrar na postura N) e
/// "curve.sN.out.*" (voltar à frente), em segundos; "curve.aim.*" (entrar na mira), em fração do tempo de mira.
/// Curva ausente ou com defeito: erro, e o motor não liga nesta sessão.
/// </summary>
internal sealed class CurveTable
{
    internal readonly CurveSet[] In = new CurveSet[4];    // índice = postura; 0 sem uso
    internal readonly CurveSet[] Out = new CurveSet[4];
    internal readonly CurveSet Aim;
    private readonly float _aimPhase;
    private readonly float _aimMin;
    private readonly float _aimMax;

    internal CurveTable()
    {
        for (int n = 1; n <= 3; n++)
        {
            In[n] = new CurveSet("curve.s" + n + ".in");
            Out[n] = new CurveSet("curve.s" + n + ".out");
        }
        Aim = new CurveSet("curve.aim");
        if (Mathf.Abs(Aim.End - 1f) > 1e-3f) throw new InvalidOperationException("as curvas 'curve.aim' não terminam no tempo 1");
        _aimPhase = PoseTable.Read("aim.endPhase");
        _aimMin = PoseTable.Read("aim.minSeconds");
        _aimMax = PoseTable.Read("aim.maxSeconds");
        if (!(_aimPhase > 0f && _aimMin >= 0.02f && _aimMax >= _aimMin))
            throw new InvalidOperationException("valores 'aim.*' inválidos");
    }

    /// <summary>
    /// Duração da entrada na mira. A câmera do jogo anda uma fração fixa do que falta a cada instante; a fase é
    /// taxa × tempo, e 2,3 corresponde a 90% do caminho (1 − e^(−2,3)). Dentro do mínimo e do máximo do servidor.
    /// </summary>
    internal float AimSeconds(float ratePerSecond)
    {
        float s = ratePerSecond > 0.01f ? _aimPhase / ratePerSecond : _aimMax;
        return s < _aimMin ? _aimMin : s > _aimMax ? _aimMax : s;
    }
}
