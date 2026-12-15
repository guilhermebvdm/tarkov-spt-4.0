using System;
using System.Collections.Generic;

namespace TarkovRedLine.Handling.Core;

/// <summary>
/// Limite de repetição de erros, por (item, contexto, tipo de exceção) (H-002 R-08): a primeira ocorrência sai completa;
/// as seguintes, no máximo uma a cada 5 s, com a contagem. Só monta a chave quando há erro.
/// </summary>
internal static class ThrottledLog
{
    private const int IntervalMs = 5000;

    private sealed class Entry { internal int LastTick; internal int Suppressed; }
    private static readonly Dictionary<string, Entry> _entries = new Dictionary<string, Entry>();

    internal static void Error(ItemLog log, string context, Exception ex)
    {
        string key = log.Id + "|" + context + "|" + ex.GetType().FullName;
        int now = Environment.TickCount;
        if (!_entries.TryGetValue(key, out Entry e))
        {
            _entries[key] = new Entry { LastTick = now };
            log.Error($"{context}: {ex}");
            return;
        }
        if (unchecked(now - e.LastTick) < IntervalMs) { e.Suppressed++; return; }
        e.LastTick = now;
        log.Error($"{context}: {ex.GetType().Name}: {ex.Message} (+{e.Suppressed} suprimidos)");
        e.Suppressed = 0;
    }
}
