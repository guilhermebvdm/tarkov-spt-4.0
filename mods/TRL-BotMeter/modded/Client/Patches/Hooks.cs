// Patches/Hooks.cs
using System;
using EFT;
using TarkovRedLine.BotMeter.Core;

namespace TarkovRedLine.BotMeter.Patches;

/// <summary>
/// Ganchos do Harmony. Todos só observam: o prefixo devolve void (o original sempre roda) e o fechamento fica no
/// finalizador, que também roda quando o original lança exceção, mantendo a pilha do Probe balanceada.
/// O parâmetro precisa se chamar __state para o Harmony injetá-lo.
/// Os pares simples (Pre/Fin de um sistema) não têm try/catch de propósito: só chamam Probe.Enter/Exit, que não têm
/// caminho de exceção, e o caminho quente fica sem custo extra. Os ganchos que fazem mais do que isso (camadas do
/// BigBrain e ciclo de vida) são protegidos: uma exceção num prefixo cancelaria o método do jogo.
/// </summary>
internal static class Hooks
{
    public static void PreBrain(out Tok __state) => __state = Probe.Enter();
    public static void FinBrain(Tok __state) => Probe.Exit(Sys.Brain, __state);

    public static void PreMover(out Tok __state) => __state = Probe.Enter();
    public static void FinMover(Tok __state) => Probe.Exit(Sys.Mover, __state);

    public static void PrePath(out Tok __state) => __state = Probe.Enter();
    public static void FinPath(Tok __state) => Probe.Exit(Sys.Path, __state);

    public static void PreVision(out Tok __state) => __state = Probe.Enter();
    public static void FinVision(Tok __state) => Probe.Exit(Sys.Vision, __state);

    public static void PreHearing(out Tok __state) => __state = Probe.Enter();
    public static void FinHearing(Tok __state) => Probe.Exit(Sys.Hearing, __state);

    public static void PreCover(out Tok __state) => __state = Probe.Enter();
    public static void FinCover(Tok __state) => Probe.Exit(Sys.Cover, __state);

    public static void PreSpawnBot(out Tok __state) => __state = Probe.Enter();
    public static void FinSpawnBot(Tok __state) => Probe.Exit(Sys.SpawnBot, __state);

    public static void PreSpawnBrain(out Tok __state) => __state = Probe.Enter();
    public static void FinSpawnBrain(Tok __state) => Probe.Exit(Sys.SpawnBrain, __state);

    public static void PreSainBot(out Tok __state) => __state = Probe.Enter();
    public static void FinSainBot(Tok __state) => Probe.Exit(Sys.SainBot, __state);

    public static void PreSainEnemy(out Tok __state) => __state = Probe.Enter();
    public static void FinSainEnemy(Tok __state) => Probe.Exit(Sys.SainEnemy, __state);

    public static void PreSainCover(out Tok __state) => __state = Probe.Enter();
    public static void FinSainCover(Tok __state) => Probe.Exit(Sys.SainCover, __state);

    // Jogadores remotos do FIKA (cliente): ObservedPlayer.ManualUpdate e LateUpdate.
    // ref: Fika.Core/Main/Players/ObservedPlayer.cs:1722 e :1624
    public static void PreFikaRemote(out Tok __state) => __state = Probe.Enter();
    public static void FinFikaRemote(Tok __state) => Probe.Exit(Sys.FikaRemote, __state);

    // Rede do FIKA (0.1.4). fika_net = FikaServer.Update / FikaClient.Update: PollEvents (recebe pacotes e roda os
    // callbacks) mais a atualização de estado dos jogadores remotos. fika_send = BotStateManager.SendBatchStates (host):
    // serializa o estado de todos os bots e entrega ao FikaServer. Uma chamada por frame / por tick de envio: baratos.
    // ref: Fika.Core/Networking/FikaServer.cs:558, FikaClient.cs:332, Main/Components/BotStateManager.cs:81 (modded-V4-teste-sync)
    public static void PreFikaNet(out Tok __state) => __state = Probe.Enter();
    public static void FinFikaNet(Tok __state) => Probe.Exit(Sys.FikaNet, __state);

    public static void PreFikaSend(out Tok __state) => __state = Probe.Enter();
    public static void FinFikaSend(Tok __state) => Probe.Exit(Sys.FikaSend, __state);

    // BigBrain: o dono do código é o assembly do tipo concreto da camada ou da lógica.
    // ref: BigBrain Internal/CustomLayerWrapper.cs:20 (campo customLayer) e Internal/CustomLogicWrapper.cs:11 (customLogic)
    public static void PreLayer(object ___customLayer, out LayerTok __state)
    {
        __state = default;
        try
        {
            __state.Tok = Probe.Enter();
            __state.Sys = __state.Tok.Kind == 1 ? Sys.LayerSlot(___customLayer) : Sys.LayerOther;
        }
        catch (Exception e)
        {
            Fail("layer", e);
            __state = default;
        }
    }

    public static void FinLayer(LayerTok __state) => Probe.Exit(__state.Sys, __state.Tok);

    public static void PreLogic(object ___customLogic, out LayerTok __state)
    {
        __state = default;
        try
        {
            __state.Tok = Probe.Enter();
            __state.Sys = __state.Tok.Kind == 1 ? Sys.LayerSlot(___customLogic) : Sys.LayerOther;
        }
        catch (Exception e)
        {
            Fail("logic", e);
            __state = default;
        }
    }

    public static void FinLogic(LayerTok __state) => Probe.Exit(__state.Sys, __state.Tok);

    // Ciclo de vida da raid.
    public static void PostGameStarted(GameWorld __instance)
    {
        try { Session.NoteGameStarted(__instance); }
        catch (Exception e) { Fail("game_started", e); }
    }

    public static void PreWorldDestroy()
    {
        try { Session.Current?.End("destroy"); }
        catch (Exception e) { Fail("world_destroy", e); }
    }

    /// <summary>Falha inesperada num gancho com lógica: desliga o medidor (até reiniciar o jogo) e registra uma vez.</summary>
    static void Fail(string where, Exception e)
    {
        if (MeterConfig.SelfDisabled) return;
        MeterConfig.SelfDisabled = true;
        Probe.Active = false;
        BotMeterPlugin.Log.LogWarning("hook '" + where + "' failed, meter disabled: " + e.Message);
    }
}
