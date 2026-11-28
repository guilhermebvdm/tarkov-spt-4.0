// Core/BotCensus.cs
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>Contagem de bots por estado, uma vez por segundo (não por frame). Não aloca.</summary>
internal static class BotCensus
{
    // Jogador remoto do FIKA, resolvido por nome (sem referência de compilação). Ausente fora do FIKA.
    // ref: Fika.Core/Main/Players/ObservedPlayer.cs:42 (modded-V4-teste-sync, Fika.Core 2.10.5)
    static readonly Type? _observed = AccessTools.TypeByName("Fika.Core.Main.Players.ObservedPlayer");

    // O campo do conjunto de bots é ofuscado (HashSet_0): resolvido pelo tipo, nunca pelo nome (AP-09).
    // ref: Assembly-CSharp/BotsClass.cs:36
    static readonly AccessTools.FieldRef<BotsClass, HashSet<BotOwner>>? _set = ResolveSet();

    // A lista estática vive numa classe ofuscada: resolvida pelo tipo do campo (List<BotPersonalStats>).
    // ref: Assembly-CSharp/GClass628.cs:9 (BotsGlobalStaistics, rótulo 4.1)
    static readonly List<BotPersonalStats>? _retained = ResolveRetained();

    static AccessTools.FieldRef<BotsClass, HashSet<BotOwner>>? ResolveSet()
    {
        try
        {
            FieldInfo? f = typeof(BotsClass)
                .GetFields(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(x => x.FieldType == typeof(HashSet<BotOwner>));
            return f == null ? null : AccessTools.FieldRefAccess<BotsClass, HashSet<BotOwner>>(f);
        }
        catch (Exception)
        {
            return null;
        }
    }

    static List<BotPersonalStats>? ResolveRetained()
    {
        long t0 = Stopwatch.GetTimestamp();
        List<BotPersonalStats>? found = null;
        try
        {
            // ref: CR-01-02 — GetTypesFromAssembly devolve os tipos carregáveis mesmo se GetTypes() lançar ReflectionTypeLoadException
            foreach (Type t in AccessTools.GetTypesFromAssembly(typeof(BotPersonalStats).Assembly))
            {
                FieldInfo? f = t
                    .GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                    .FirstOrDefault(x => x.FieldType == typeof(List<BotPersonalStats>));
                if (f != null)
                {
                    found = f.GetValue(null) as List<BotPersonalStats>;
                    break;
                }
            }
        }
        catch (Exception e)
        {
            BotMeterPlugin.Log.LogWarning("retained list lookup failed: " + e.Message);
        }
        double ms = (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
        BotMeterPlugin.Log.LogInfo("retained list: " + (found != null ? "found" : "not found (fields read as -1)") + " (" + ms.ToString("F0") + " ms)");
        return found;
    }

    public static BotCounts Sample()
    {
        BotCounts c = default;

        if (_retained != null)
        {
            c.Retained = _retained.Count;
            foreach (BotPersonalStats s in _retained)
            {
                // ref: CR-01-01 — BotOwner é MonoBehaviour: "== null" também vale para objeto destruído (entrada zumbi
                // de uma raid anterior); sem isso essas entradas ficariam fora de retained_dead.
                BotOwner? o = s.Owner;
                if (o == null) c.RetainedGone++;
                else if (o.IsDead) c.RetainedDead++;
            }
        }
        else
        {
            // ref: CR-01-02 — lista não achada nesta versão do jogo: -1, para não parecer lista vazia
            c.Retained = c.RetainedDead = c.RetainedGone = -1;
        }

        // Jogadores remotos vivos. ref: Assembly-CSharp/EFT/GameWorld.cs:556 (AllAlivePlayersList)
        GameWorld? gw = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance : null;
        if (_observed != null && gw != null)
        {
            c.RemoteKnown = true;
            List<Player> all = gw.AllAlivePlayersList;
            for (int i = 0; i < all.Count; i++)
            {
                if (_observed.IsInstanceOfType(all[i])) c.Remote++;
            }
        }

        // ref: Assembly-CSharp/AILootPointsCluster.cs:253 — Singleton<IBotGame>.Instance?.BotsController
        // No cliente do FIKA não há BotsController: os bots são jogadores remotos.
        BotsClass? bots = Singleton<IBotGame>.Instance?.BotsController?.Bots;
        if (bots == null || _set == null) return c;

        c.Available = true;
        foreach (BotOwner b in _set(bots))
        {
            if (b.IsDead) c.Dead++;
            // ref: Assembly-CSharp/BotStandBy.cs:30 e BotStandByType.cs:1-7 — paused = IA suspensa
            else if (b.StandBy != null && b.StandBy.StandByType == BotStandByType.paused) c.Asleep++;
            else c.Awake++;
        }
        return c;
    }
}
