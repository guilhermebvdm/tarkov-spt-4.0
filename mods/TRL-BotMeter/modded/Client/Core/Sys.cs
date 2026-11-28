// Core/Sys.cs
using System;
using System.Collections.Generic;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>Sistemas medidos. A ordem define o índice nos vetores do Probe e das janelas.</summary>
internal static class Sys
{
    public const int Brain = 0, Mover = 1, Path = 2, Vision = 3, Hearing = 4, Cover = 5,
        SpawnBot = 6, SpawnBrain = 7, SainBot = 8, SainEnemy = 9, SainCover = 10,
        LayerA = 11, LayerB = 12, LayerC = 13, LayerOther = 14, FikaRemote = 15,
        FikaNet = 16, FikaSend = 17, Count = 18; // ref: 0.1.4 — rede do FIKA, no fim para não mudar os índices existentes

    public static readonly string[] Names =
    {
        "brain", "mover", "path", "vision", "hearing", "cover",
        "spawn_bot", "spawn_brain", "sain_bot", "sain_enemy", "sain_cover",
        "layer_a", "layer_b", "layer_c", "layer_other", "fika_remote",
        "fika_net", "fika_send"
    };

    // Dono (assembly) das camadas do BigBrain, por ordem de aparição: A, B, C. O resto vira "layer_other".
    static readonly string?[] _owners = new string?[3];
    static readonly Dictionary<Type, int> _slotByType = new();

    /// <summary>Slot de uma camada ou lógica do BigBrain, pelo assembly do tipo concreto. Só roda na thread principal.</summary>
    public static int LayerSlot(object? layer)
    {
        if (layer == null) return LayerOther;
        Type t = layer.GetType();
        if (_slotByType.TryGetValue(t, out int cached)) return cached;

        string owner = t.Assembly.GetName().Name ?? "?";
        int slot = LayerOther;
        for (int i = 0; i < _owners.Length; i++)
        {
            if (_owners[i] == owner) { slot = LayerA + i; break; }
            if (_owners[i] == null) { _owners[i] = owner; slot = LayerA + i; break; }
        }
        _slotByType[t] = slot;
        return slot;
    }

    /// <summary>Assembly dono de um slot de camada (ou "other"), para as linhas "own" do arquivo.</summary>
    public static string OwnerOf(int slot) =>
        slot >= LayerA && slot <= LayerC ? (_owners[slot - LayerA] ?? "") : "other";

    /// <summary>Chamado no início de cada sessão: as linhas "own" são por arquivo, então o mapa recomeça.</summary>
    public static void ResetOwners()
    {
        for (int i = 0; i < _owners.Length; i++) _owners[i] = null;
        _slotByType.Clear();
    }
}
