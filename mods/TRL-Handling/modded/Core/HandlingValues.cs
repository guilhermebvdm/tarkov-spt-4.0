using System;
using System.Collections.Generic;

namespace TarkovRedLine.Handling.Core;

internal readonly struct ScalarValue
{
    internal readonly float Base;
    internal readonly float Min;   // menor deslocamento que o jogador pode aplicar
    internal readonly float Max;   // maior deslocamento que o jogador pode aplicar

    internal ScalarValue(float b, float min, float max) { Base = b; Min = min; Max = max; }
}

/// <summary>
/// Fonte de valores (H-034, D-17): único ponto onde as mecânicas leem o documento enviado pela parte de servidor.
/// Só memória; nunca gravado em arquivo. Escrito uma vez por execução do jogo, na thread principal.
/// </summary>
internal static class HandlingValues
{
    internal const int ExpectedFormatVersion = 1;

    private static Dictionary<string, ScalarValue>? _scalars;
    private static Dictionary<string, float[]>? _curves;

    internal static bool IsLoaded => _scalars != null;
    internal static string ServerModVersion { get; private set; } = "?";

    internal static void Publish(Dictionary<string, ScalarValue> scalars, Dictionary<string, float[]> curves, string serverModVersion)
    {
        _curves = curves;
        ServerModVersion = serverModVersion;
        _scalars = scalars;   // por último: IsLoaded só fica true com tudo pronto
    }

    internal static bool TryGetScalar(string name, out ScalarValue value)
    {
        value = default;
        return _scalars != null && _scalars.TryGetValue(name, out value);
    }

    /// <summary>Ajuste fino: base + deslocamento limitado ao [Min, Max] do servidor. False sem a base: não aplicar nada.</summary>
    internal static bool TryResolve(string name, float offset, out float result)
    {
        result = 0f;
        if (!TryGetScalar(name, out ScalarValue v)) return false;
        float o = offset < v.Min ? v.Min : (offset > v.Max ? v.Max : offset);
        result = v.Base + o;
        return true;
    }

    /// <summary>Curva em pares achatados (tempo, valor, tempo, valor...), tempos crescentes. Vetor vazio se não existe.</summary>
    internal static bool TryGetCurve(string name, out float[] keys)
    {
        if (_curves != null && _curves.TryGetValue(name, out float[] k)) { keys = k; return true; }
        keys = Array.Empty<float>();
        return false;
    }
}
