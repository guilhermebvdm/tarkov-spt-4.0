using System;
using System.Collections.Generic;

namespace TarkovRedLine.Mobility.Core;

/// <summary>First occurrence of each exception type is logged in full; later ones at most once every 5 s, with a count.</summary>
internal static class ThrottledLog
{
    private const int IntervalMs = 5000;
    private static readonly HashSet<Type> _traced = new HashSet<Type>();
    private static int _lastTick;
    private static int _suppressed;

    internal static void Error(string context, Exception ex)
    {
        if (_traced.Add(ex.GetType())) { Plugin.Log.LogError($"[TRL-Mobility] {context}: {ex}"); return; }
        int now = Environment.TickCount;
        if (unchecked(now - _lastTick) < IntervalMs) { _suppressed++; return; }
        _lastTick = now;
        Plugin.Log.LogError($"[TRL-Mobility] {context}: {ex.GetType().Name}: {ex.Message} (+{_suppressed} suppressed)");
        _suppressed = 0;
    }
}
