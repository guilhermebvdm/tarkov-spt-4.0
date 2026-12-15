using System;
using System.Collections.Generic;
using BepInEx.Configuration;

namespace TarkovRedLine.Mobility.Core;

/// <summary>
/// Per-item log (Guilherme, 2026-12-14 22:12; same design as TRL-Handling): every line carries the backlog item that
/// wrote it, "[TRL-Mobility][M-NNN]", so a broken part is found by filtering one file (BepInEx LogOutput.log).
/// Errors, warnings and the session lines always go out. Debug lines go out only with the item's own F12 key
/// ("Debug Log M-NNN (...)") or "Debug Log (All)"; off, the cost is reading the cached bool <see cref="On"/>,
/// and callers build the message only inside <c>if (log.On)</c>.
/// </summary>
internal sealed class ItemLog
{
    private static readonly Dictionary<string, ItemLog> _byId = new Dictionary<string, ItemLog>();
    private static ConfigEntry<bool>? _all;
    private static ConfigFile? _cfg;

    internal static ItemLog Base = null!;      // M-001: plugin, session cycle, features on/off, overlay, dev test
    internal static ItemLog Server = null!;    // M-010: server values

    internal readonly string Id;
    internal readonly string Tag;
    private readonly ConfigEntry<bool> _key;

    /// <summary>Debug lines of this item are on. Cached; refreshed when F12 changes.</summary>
    internal bool On { get; private set; }

    private ItemLog(string id, ConfigEntry<bool> key)
    {
        Id = id;
        Tag = "[TRL-Mobility][" + id + "] ";
        _key = key;
    }

    internal static void Init(ConfigFile cfg)
    {
        _cfg = cfg;
        _all = cfg.Bind(MobilityConfig.DebugSection, "Debug Log (All)", false,
            new ConfigDescription(
                "Liga as linhas de depuração de todos os itens no log (BepInEx/LogOutput.log). Erros e avisos saem sempre, mesmo desligada.",
                null, new ConfigurationManagerAttributes { Order = 5, IsAdvanced = true }));
        _all.SettingChanged += (_, __) => RefreshAll();
        Base = For("M-001", "Base");
        Server = For("M-010", "Server Values");
    }

    /// <summary>One log per backlog item; the same id returns the same log. Binds "Debug Log M-NNN (name)".</summary>
    internal static ItemLog For(string id, string name)
    {
        if (_byId.TryGetValue(id, out ItemLog existing)) return existing;
        ConfigEntry<bool> key = _cfg!.Bind(MobilityConfig.DebugSection, $"Debug Log {id} ({name})", false,
            new ConfigDescription(
                $"Liga as linhas de depuração do item {id} ({name}) no log. Cada linha começa com [TRL-Mobility][{id}]. Erros e avisos do item saem sempre.",
                null, new ConfigurationManagerAttributes { Order = 4, IsAdvanced = true }));
        var log = new ItemLog(id, key);
        key.SettingChanged += (_, __) => log.Refresh();
        log.Refresh();
        _byId[id] = log;
        return log;
    }

    private static void RefreshAll()
    {
        foreach (ItemLog l in _byId.Values) l.Refresh();
    }

    private void Refresh() => On = _key.Value || (_all != null && _all.Value);

    /// <summary>Only when <see cref="On"/>; build the message inside the check.</summary>
    internal void Debug(string message) { if (On) Plugin.Log.LogInfo(Tag + message); }
    /// <summary>Always: session lines and state changes the tester needs.</summary>
    internal void Info(string message) => Plugin.Log.LogInfo(Tag + message);
    internal void Warn(string message) => Plugin.Log.LogWarning(Tag + message);
    internal void Error(string message) => Plugin.Log.LogError(Tag + message);
}
