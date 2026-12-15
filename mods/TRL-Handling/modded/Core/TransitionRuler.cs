using UnityEngine;

namespace TarkovRedLine.Handling.Core;

/// <summary>
/// Régua de transição (MOV-06): uma linha de log por transição terminada ou interrompida. Só com a chave de depuração
/// do H-004 ligada; desligada, não mede nada.
/// </summary>
internal sealed class TransitionRuler
{
    private static ItemLog Log => ItemLog.Curves;

    private string _label = "";
    private float _planned;
    private float _elapsed;
    private bool _interrupts;
    private float _peakTurn;      // graus por segundo
    private float _overMove;      // metros além do trecho entre partida e alvo
    private float _overAngle;     // graus
    private Vector2 _camStart, _camMin, _camMax, _camNow, _camTarget;

    internal bool Active { get; private set; }

    internal void Begin(string label, float planned, Vector3 camera)
    {
        _interrupts = Active;
        End(false);
        Active = true;
        _label = label;
        _planned = planned;
        _elapsed = _peakTurn = _overMove = _overAngle = 0f;
        _camStart = _camMin = _camMax = _camNow = _camTarget = camera;
    }

    internal void Sample(float dt, PoseMotion motion, Vector3 camera, Vector3 cameraTarget)
    {
        float[] from = motion.From, to = motion.To, cur = motion.Cur, vel = motion.Velocity;
        _elapsed += dt;
        for (int i = 0; i < 6; i++)
        {
            float lo = Mathf.Min(from[i], to[i]), hi = Mathf.Max(from[i], to[i]);
            float over = Mathf.Max(0f, Mathf.Max(lo - cur[i], cur[i] - hi));
            if (i < 3) _overMove = Mathf.Max(_overMove, over); else _overAngle = Mathf.Max(_overAngle, over);
        }
        _peakTurn = Mathf.Max(_peakTurn, new Vector3(vel[3], vel[4], vel[5]).magnitude);
        _camNow = camera;
        _camTarget = cameraTarget;   // para onde o jogo leva a câmera: o ponto final da mira, ou o normal
        _camMin = Vector2.Min(_camMin, _camNow);
        _camMax = Vector2.Max(_camMax, _camNow);
    }

    internal void End(bool finished)
    {
        if (!Active) return;
        Active = false;
        if (!Log.On) return;
        Vector2 lo = Vector2.Min(_camStart, _camTarget), hi = Vector2.Max(_camStart, _camTarget);
        Vector2 outside = Vector2.Max(lo - _camMin, _camMax - hi);
        Log.Debug($"Transição {_label}: {_elapsed:0.000} s de {_planned:0.000} s{(finished ? "" : ", interrompida")}{(_interrupts ? ", interrompeu outra" : "")}; "
            + $"giro máx. {_peakTurn:0} °/s; além do alvo {_overMove * 1000f:0.0} mm e {_overAngle:0.00}°; "
            + $"câmera de ({_camStart.x * 1000f:0}, {_camStart.y * 1000f:0}) a ({_camNow.x * 1000f:0}, {_camNow.y * 1000f:0}) mm, alvo ({_camTarget.x * 1000f:0}, {_camTarget.y * 1000f:0}) mm, "
            + $"fora da faixa {outside.x * 1000f:0.0} mm (lado) e {outside.y * 1000f:0.0} mm (altura).");
    }

    internal void Cancel() => Active = false;
}
