using System;

namespace TarkovRedLine.Handling.Core;

/// <summary>
/// Curva de um canal (H-004): quanto do caminho já foi andado (0 a 1) ao longo do tempo. Passa por todos os pontos sem
/// ultrapassar nenhum: tangente interna pela média harmônica ponderada das inclinações vizinhas, zero onde a curva para
/// ou muda de sentido, zero nas pontas. Tangentes calculadas ao carregar; Evaluate não aloca.
/// </summary>
internal sealed class MonotoneCurve
{
    private readonly float[] _t;
    private readonly float[] _v;
    private readonly float[] _m;

    internal readonly float Delay;   // até aqui a curva fica em 0
    internal readonly float End;     // tempo do último ponto

    /// <summary>Pares (tempo, valor). Lança se a curva não vai de 0 (no tempo 0) a 1.</summary>
    internal MonotoneCurve(string name, float[] keys)
    {
        int n = keys.Length / 2;
        if (n < 2 || keys.Length % 2 != 0) throw new InvalidOperationException($"curva '{name}' sem pares (tempo, valor)");
        _t = new float[n];
        _v = new float[n];
        _m = new float[n];
        for (int i = 0; i < n; i++)
        {
            _t[i] = keys[2 * i];
            _v[i] = keys[2 * i + 1];
            if (!(_v[i] >= 0f && _v[i] <= 1f)) throw new InvalidOperationException($"curva '{name}' com valor fora de 0 a 1");
            if (i > 0 && !(_t[i] > _t[i - 1])) throw new InvalidOperationException($"curva '{name}' com tempos fora de ordem");
        }
        if (_t[0] != 0f || _v[0] != 0f || _v[n - 1] != 1f)
            throw new InvalidOperationException($"curva '{name}' não vai de 0 (no tempo 0) a 1");
        End = _t[n - 1];
        for (int i = 1; i < n && _v[i] == 0f; i++) Delay = _t[i];

        for (int i = 1; i < n - 1; i++)
        {
            float h0 = _t[i] - _t[i - 1], h1 = _t[i + 1] - _t[i];
            float d0 = (_v[i] - _v[i - 1]) / h0, d1 = (_v[i + 1] - _v[i]) / h1;
            if (d0 * d1 <= 0f) continue;
            float w0 = 2f * h1 + h0, w1 = h1 + 2f * h0;
            _m[i] = (w0 + w1) / (w0 / d0 + w1 / d1);
        }
    }

    internal float Evaluate(float t)
    {
        if (t <= 0f) return 0f;
        if (t >= End) return 1f;
        int i = 1;
        while (_t[i] < t) i++;
        float h = _t[i] - _t[i - 1];
        float u = (t - _t[i - 1]) / h;
        float w = 1f - u;
        return _v[i - 1] * (1f + 2f * u) * w * w + _v[i] * (3f - 2f * u) * u * u
             + h * (_m[i - 1] * u * w * w - _m[i] * u * u * w);
    }
}
