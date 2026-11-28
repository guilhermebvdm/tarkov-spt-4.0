// Context/FikaBridge.cs
using System;
using HarmonyLib;

namespace TarkovRedLine.BotMeter.Context;

/// <summary>
/// Leitura do estado do FIKA por reflexão (dependência fraca: sem o FIKA, o modo é "offline").
/// ref: FikaBackendUtils (Fika.Core/Main/Utils/FikaBackendUtils.cs:59-166, fork modded-V4-teste-sync, Fika.Core 2.10.5).
/// </summary>
internal static class FikaBridge
{
    static readonly Type? _t = AccessTools.TypeByName("Fika.Core.Main.Utils.FikaBackendUtils");
    static readonly Func<bool>? _isServer = Bool("IsServer");
    static readonly Func<bool>? _isClient = Bool("IsClient");
    static readonly Func<bool>? _isHeadless = Bool("IsHeadless");
    static readonly Func<bool>? _isReconnect = Bool("IsReconnect");
    static readonly Func<bool>? _isInvasion = Bool("IsInvasion");

    public static bool Present => _t != null;

    static Func<bool>? Bool(string name)
    {
        if (_t == null) return null;
        try
        {
            var getter = AccessTools.Property(_t, name)?.GetGetMethod(true);
            if (getter != null) return (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), getter);

            var field = AccessTools.Field(_t, name);
            if (field != null && field.FieldType == typeof(bool)) return () => (bool)field.GetValue(null)!;
        }
        catch (Exception)
        {
            // membro ausente nesta versão do FIKA: o campo correspondente fica como desconhecido
        }
        return null;
    }

    static bool Read(Func<bool>? f)
    {
        try { return f != null && f(); }
        catch (Exception) { return false; }
    }

    /// <summary>"offline", "host", "headless" ou "client".</summary>
    public static string Mode()
    {
        if (!Present) return "offline";
        if (Read(_isHeadless)) return "headless";
        if (Read(_isServer)) return "host";
        if (Read(_isClient)) return "client";
        return "offline";
    }

    /// <summary>Como esta máquina entrou na raid: "none", "invasion" (raid em andamento) ou "reconnect".</summary>
    public static string JoinKind()
    {
        if (Read(_isReconnect)) return "reconnect";
        if (Read(_isInvasion)) return "invasion";
        return "none";
    }

    /// <summary>Guid da sessão da raid (igual para host e convidados, não identifica ninguém). Vazio fora do FIKA.</summary>
    public static string RaidId()
    {
        if (_t == null) return "";
        try
        {
            object? v = AccessTools.Property(_t, "ServerGuid")?.GetValue(null);
            return v is Guid g && g != Guid.Empty ? g.ToString("N") : "";
        }
        catch (Exception)
        {
            return "";
        }
    }
}
