using System;
using UnityEngine;

namespace TarkovRedLine.Handling.Core;

/// <summary>
/// Movimento dos canais da pose (H-004): leva cada canal do valor visível ao alvo pela curva dele. Só números: não toca
/// em objeto da Unity nem no jogo, então é testável fora dele. Valor em função do tempo decorrido, igual em qualquer
/// FPS. Não aloca depois de construído.
/// </summary>
internal sealed class PoseMotion
{
    private const int N = PoseChannel.Count;
    private const float ResidualTime = 0.12f;  // a velocidade de uma transição interrompida some neste tempo

    // Um valor por canal (PoseChannel). O ponto de giro vai do osso da arma ao ponto, no espaço do osso.
    internal readonly float[] Cur = new float[N];        // diferença visível agora
    internal readonly float[] From = new float[N];
    internal readonly float[] To = new float[N];
    internal readonly float[] Velocity = new float[N];   // velocidade visível, por segundo
    private readonly float[] _residual = new float[N];   // velocidade herdada da transição interrompida
    private readonly float[] _residualEnd = new float[N];
    private readonly float[] _skip = new float[N];       // ponto da curva em que o canal entra, em segundos
    private readonly float[] _before = new float[N];     // valor da curva nesse ponto
    private CurveSet _set = null!;
    private float _scale = 1f;                           // segundos por unidade de tempo da curva
    private float _elapsed;

    internal bool Moving { get; private set; }
    internal float Seconds { get; private set; }

    internal void Reset()
    {
        Array.Clear(Cur, 0, N);
        Array.Clear(To, 0, N);
        Array.Clear(Velocity, 0, N);
        Moving = false;
    }

    internal void Start(CurveSet set, float scale, Vector3 move, Vector3 angles, Vector3 elbowL, Vector3 elbowR, Vector3 pivot)
    {
        _set = set;
        _scale = scale;
        Seconds = set.End * scale;
        // Quanto faltava para o alvo antigo, antes de trocá-lo: é o limite da velocidade herdada no sentido oposto.
        for (int i = 0; i < N; i++) _residual[i] = To[i] - Cur[i];
        Put(To, PoseChannel.Side, move);
        Put(To, PoseChannel.MuzzleUp, angles);
        Put(To, PoseChannel.ElbowL, elbowL);
        Put(To, PoseChannel.ElbowR, elbowR);
        Put(To, PoseChannel.Pivot, pivot);
        for (int i = 0; i < N; i++) StartChannel(i, _residual[i]);
        _elapsed = 0f;
        Moving = true;
    }

    /// <summary>
    /// Parte do valor e da velocidade visíveis. Canal que já vai para o alvo novo entra na curva no ponto em que ela tem
    /// a mesma velocidade; o que sobra de velocidade some em tempo fixo, limitado para o canal não sair do trecho entre
    /// o alvo antigo, o valor atual e o alvo novo. Nada se acumula entre transições.
    /// </summary>
    private void StartChannel(int i, float toOldTarget)
    {
        MonotoneCurve curve = _set.Of(i);
        float v = Moving ? Velocity[i] : 0f;
        float d = To[i] - Cur[i];
        bool running = Mathf.Abs(v) > 1e-3f;
        From[i] = Cur[i];
        float enter = running ? curve.Delay : 0f;   // sem descontar o atraso, o canal avançaria, voltaria e só então partiria
        float before = 0f;
        if (v * d > 0f)
        {
            float own = Enter(curve, v / d * _scale, ref enter, out before);
            v -= d * own / _scale;
            if (v * d < 0f) v = 0f;
        }
        _skip[i] = enter * _scale;
        _before[i] = before;
        float span = (curve.End - curve.Delay) * _scale;
        float end = Mathf.Min(ResidualTime, 0.75f * span);
        float past = v * toOldTarget > 0f ? Mathf.Abs(toOldTarget) : 0f;
        float limit = 6.75f * past / end;   // 27/4: o pico de q(1 − q)² é 4/27
        if (v * d > 0f) limit = Mathf.Max(3f * Mathf.Abs(d) / span, 6.75f * (past - Mathf.Abs(d)) / end);
        _residual[i] = running ? Mathf.Clamp(v, -limit, limit) : 0f;
        _residualEnd[i] = end;
    }

    /// <summary>
    /// Procura, até 60% da curva, onde ela anda na velocidade pedida (fração do que falta, por unidade de tempo).
    /// Retorna a velocidade dela nesse ponto: menor que a pedida se nunca a alcança.
    /// </summary>
    private static float Enter(MonotoneCurve curve, float wanted, ref float at, out float value)
    {
        float step = 0.01f * curve.End, last = 0.6f * curve.End;
        value = curve.Evaluate(at);
        float speed = 0f;
        while (at < last)
        {
            float next = curve.Evaluate(at + step);
            speed = (next - value) / (step * (1f - value));
            if (speed >= wanted) break;
            at += step;
            value = next;
        }
        return speed;
    }

    /// <summary>Anda dt segundos. Retorna true no passo em que a transição termina.</summary>
    internal bool Advance(float dt)
    {
        if (!Moving || dt <= 0f) return false;
        _elapsed += dt;
        bool done = _elapsed >= Seconds;
        for (int i = 0; i < N; i++)
        {
            float x = To[i];   // no fim, o valor exato: na mira e na Stance 0, diferença zero de verdade
            if (!done)
            {
                x = From[i] + (To[i] - From[i]) * (_set.Of(i).Evaluate((_elapsed + _skip[i]) / _scale) - _before[i]) / (1f - _before[i]);
                if (_residual[i] != 0f && _elapsed < _residualEnd[i])
                {
                    float left = 1f - _elapsed / _residualEnd[i];
                    x += _residual[i] * _elapsed * left * left;
                }
            }
            Velocity[i] = (x - Cur[i]) / dt;
            Cur[i] = x;
        }
        if (done) Moving = false;
        return done;
    }

    internal Vector3 Get(int channel) => new Vector3(Cur[channel], Cur[channel + 1], Cur[channel + 2]);

    internal void SetPivot(Vector3 pivot) => Put(Cur, PoseChannel.Pivot, pivot);

    private static void Put(float[] a, int i, Vector3 v) { a[i] = v.x; a[i + 1] = v.y; a[i + 2] = v.z; }
}
