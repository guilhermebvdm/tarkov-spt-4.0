using System.Collections.Generic;
using BepInEx.Configuration;

namespace TarkovRedLine.Handling.Core;

/// <summary>
/// Log por item do backlog (reanálise §5.1 item 9; pedido do Guilherme, 14/12/2026 22:12): toda linha leva o item que
/// a escreveu, "[TRL-Handling][H-NNN]", para achar a parte quebrada filtrando um arquivo só (BepInEx/LogOutput.log).
/// Erros, avisos e as linhas de sessão saem sempre. Linhas de depuração só com a chave do item
/// ("Debug Log H-NNN (...)") ou "Debug Log (All)"; desligadas, o custo é ler o booleano <see cref="On"/>, e quem chama
/// monta a mensagem só dentro de <c>if (log.On)</c>.
/// </summary>
internal sealed class ItemLog
{
    internal const string Section = "9. Debug";

    private static readonly Dictionary<string, ItemLog> _byId = new Dictionary<string, ItemLog>();
    private static ConfigFile? _cfg;
    private static ConfigEntry<bool>? _all;

    internal static ItemLog Base = null!;     // H-001: plugin, sessão, recursos, cronômetro, recurso de teste
    internal static ItemLog Server = null!;   // H-034: valores da parte de servidor
    internal static ItemLog Stances = null!;  // H-002: dono da postura, teclas, travas
    internal static ItemLog Pose = null!;     // H-003: motor de pose, posição da câmera
    internal static ItemLog Curves = null!;   // H-004: curvas, câmera ao mirar, velocidade de mira, régua

    internal readonly string Id;
    private readonly string _tag;
    private readonly ConfigEntry<bool> _key;

    /// <summary>Depuração deste item ligada. Guardado em campo; atualizado quando o F12 muda.</summary>
    internal bool On { get; private set; }

    private ItemLog(string id, ConfigEntry<bool> key)
    {
        Id = id;
        _tag = "[TRL-Handling][" + id + "] ";
        _key = key;
    }

    internal static void Init(ConfigFile cfg)
    {
        _cfg = cfg;
        _all = cfg.Bind(Section, "Debug Log (All)", false,
            new ConfigDescription(
                "Liga as linhas de depuração de todos os itens no log (BepInEx/LogOutput.log). Erros e avisos saem sempre, mesmo desligada.",
                null, new ConfigurationManagerAttributes { IsAdvanced = true }));
        _all.SettingChanged += (_, __) => { foreach (ItemLog l in _byId.Values) l.Refresh(); };
        Base = For("H-001", "Base");
        Server = For("H-034", "Server Values");
        Stances = For("H-002", "Stance Owner");
        Pose = For("H-003", "Pose Engine");
        Curves = For("H-004", "Transition Curves");
    }

    /// <summary>Um log por item; o mesmo ID retorna o mesmo log. Registra a chave "Debug Log H-NNN (nome)".</summary>
    internal static ItemLog For(string id, string name)
    {
        if (_byId.TryGetValue(id, out ItemLog existing)) return existing;
        ConfigEntry<bool> key = _cfg!.Bind(Section, $"Debug Log {id} ({name})", false,
            new ConfigDescription(
                $"Liga as linhas de depuração do item {id} ({name}) no log. Cada linha começa com [TRL-Handling][{id}]. Erros e avisos do item saem sempre.",
                null, new ConfigurationManagerAttributes { IsAdvanced = true }));
        var log = new ItemLog(id, key);
        key.SettingChanged += (_, __) => log.Refresh();
        log.Refresh();
        _byId[id] = log;
        return log;
    }

    private void Refresh() => On = _key.Value || (_all != null && _all.Value);

    /// <summary>Só com <see cref="On"/>; montar a mensagem dentro do teste.</summary>
    internal void Debug(string message) { if (On) Plugin.Log.LogInfo(_tag + message); }
    /// <summary>Sempre: linhas de sessão e mudanças de estado que o teste precisa ver.</summary>
    internal void Info(string message) => Plugin.Log.LogInfo(_tag + message);
    internal void Warn(string message) => Plugin.Log.LogWarning(_tag + message);
    internal void Error(string message) => Plugin.Log.LogError(_tag + message);
}
