using System;
using System.Collections.Generic;

namespace TarkovRedLine.Handling.Core;

/// <summary>Primeira ocorrência de cada tipo de exceção sai completa; as seguintes, no máximo uma a cada 5 s, com a contagem.</summary>
internal static class ThrottledLog
{
    private const int IntervalMs = 5000;
    private static readonly HashSet<Type> _traced = new HashSet<Type>();
    private static int _lastTick;
    private static int _suppressed;

    internal static void Error(ItemLog log, string context, Exception ex)
    {
        if (_traced.Add(ex.GetType())) { log.Error($"{context}: {ex}"); return; }
        int now = Environment.TickCount;
        if (unchecked(now - _lastTick) < IntervalMs) { _suppressed++; return; }
        _lastTick = now;
        log.Error($"{context}: {ex.GetType().Name}: {ex.Message} (+{_suppressed} suprimidos)");
        _suppressed = 0;
    }
}
