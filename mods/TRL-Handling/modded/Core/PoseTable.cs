using System;
using UnityEngine;

namespace TarkovRedLine.Handling.Core;

internal enum PivotKind { Stock = 0, RightHand = 1, Muzzle = 2 }

/// <summary>Pose-alvo de uma postura (H-003): eixos da câmera, metros e graus, já com os batentes aplicados.</summary>
internal readonly struct PoseTarget
{
    internal readonly Vector3 Move;     // x = lado (direita +), y = altura (cima +), z = frente (frente +)
    internal readonly Vector3 Angles;   // x = cano sobe (+), y = cano aponta (direita +), z = tomba (horário +)
    internal readonly Vector3 ElbowL;   // lado, altura, frente do corpo, com 65% da inclinação do olhar (conta do jogo)
    internal readonly Vector3 ElbowR;
    internal readonly PivotKind Pivot;
    internal readonly float Seconds;    // transição provisória para entrar nesta postura

    internal PoseTarget(Vector3 move, Vector3 angles, Vector3 elbowL, Vector3 elbowR, PivotKind pivot, float seconds)
    {
        Move = move; Angles = angles; ElbowL = elbowL; ElbowR = elbowR; Pivot = pivot; Seconds = seconds;
    }
}

/// <summary>
/// Poses das posturas, lidas do documento do servidor (H-034) quando o motor liga. Nomes dos valores:
/// "pose.sN.side|up|forward|muzzleUp|muzzleRight|rollCw|pivot|seconds", "pose.sN.elbowL|elbowR.side|up|forward"
/// (N = 1 a 3), "pose.s0.seconds" e "pose.aim.seconds". Valor ausente: erro, e o motor não liga nesta sessão.
/// </summary>
internal sealed class PoseTable
{
    internal const float MaxAngle = 60f;    // MOV-02: acima disso a câmera pode virar
    internal const float MaxMove = 0.5f;
    private const float MaxElbow = 0.5f;
    private const float MinSeconds = 0.02f;
    private const float MaxSeconds = 3f;

    internal readonly PoseTarget[] Stances = new PoseTarget[4];   // índice = postura; 0 = jogo base
    internal readonly float AimSeconds;

    internal PoseTable()
    {
        Stances[0] = new PoseTarget(Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, PivotKind.Stock, Seconds("pose.s0.seconds"));
        for (int n = 1; n <= 3; n++)
        {
            string p = "pose.s" + n + ".";
            int pivot = Mathf.RoundToInt(Read(p + "pivot"));
            if (pivot < 0 || pivot > 2) throw new InvalidOperationException("valor '" + p + "pivot' fora de 0 a 2");
            Stances[n] = new PoseTarget(
                Axes(p, "side", "up", "forward", MaxMove),
                Axes(p, "muzzleUp", "muzzleRight", "rollCw", MaxAngle),
                Axes(p + "elbowL.", "side", "up", "forward", MaxElbow),
                Axes(p + "elbowR.", "side", "up", "forward", MaxElbow),
                (PivotKind)pivot,
                Seconds(p + "seconds"));
        }
        AimSeconds = Seconds("pose.aim.seconds");
    }

    private static Vector3 Axes(string prefix, string x, string y, string z, float limit)
        => new Vector3(
            Mathf.Clamp(Read(prefix + x), -limit, limit),
            Mathf.Clamp(Read(prefix + y), -limit, limit),
            Mathf.Clamp(Read(prefix + z), -limit, limit));

    private static float Seconds(string name) => Mathf.Clamp(Read(name), MinSeconds, MaxSeconds);

    private static float Read(string name)
        => HandlingValues.TryResolve(name, 0f, out float v)
            ? v
            : throw new InvalidOperationException("o servidor não enviou o valor '" + name + "' (confira se a parte de servidor é da mesma versão)");
}
