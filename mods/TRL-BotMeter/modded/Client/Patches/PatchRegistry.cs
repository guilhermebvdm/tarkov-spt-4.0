// Patches/PatchRegistry.cs
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx.Logging;
using EFT;
using HarmonyLib;
using TarkovRedLine.BotMeter.Core;

namespace TarkovRedLine.BotMeter.Patches;

/// <summary>
/// Registro dos patches de medição. Cada alvo é resolvido por tipo e nome; se faltar (mod ausente, outra versão),
/// o sistema fica de fora e entra em Missing, sem erro. Prefixo com prioridade First e finalizador com Last,
/// para medir o método por fora de qualquer outro patch (sem medição dupla nem perda).
/// </summary>
internal static class PatchRegistry
{
    const string HarmonyId = "com.trl.botmeter";
    static readonly Harmony H = new(HarmonyId);

    struct Entry
    {
        public string Label;
        public MethodBase Target;
        public bool Heavy;
    }

    static readonly List<Entry> Entries = new();
    public static readonly List<string> Missing = new();
    /// <summary>Rótulos dos ganchos de alta frequência removidos pelo modo leve (valem até reiniciar o jogo).</summary>
    public static readonly List<string> LightRemoved = new();
    public static int Applied => Entries.Count;

    /// <summary>Modo leve ativo neste processo. Vale para todas as raids seguintes, não só para a sessão que o ligou.</summary>
    public static bool LightMode { get; private set; }

    static MethodInfo Hook(string name) =>
        typeof(Hooks).GetMethod(name, BindingFlags.Public | BindingFlags.Static)
        ?? throw new MissingMethodException(typeof(Hooks).FullName, name);

    // ref: CR-01-03 — a resolução do alvo também fica dentro do try: uma sobrecarga ambígua num SAIN/BigBrain de outra
    // versão vira "patch_missing" daquele sistema, e não desliga o medidor inteiro.
    static void Measure(string label, Func<MethodBase?> resolve, string pre, string fin, bool heavy)
    {
        MethodBase? target;
        try { target = resolve(); }
        catch (Exception e) { Missing.Add(label + ": " + e.GetType().Name); return; }
        if (target == null) { Missing.Add(label); return; }
        Patch(label, target, pre, fin, heavy);
    }

    static void Patch(string label, MethodBase target, string pre, string fin, bool heavy)
    {
        try
        {
            H.Patch(target,
                prefix: new HarmonyMethod(Hook(pre)) { priority = Priority.First },
                finalizer: new HarmonyMethod(Hook(fin)) { priority = Priority.Last });
            Entries.Add(new Entry { Label = label, Target = target, Heavy = heavy });
        }
        catch (Exception e)
        {
            Missing.Add(label + ": " + e.GetType().Name);
        }
    }

    static IEnumerable<MethodBase> All(Type? t, params string[] names) =>
        t == null
            ? Enumerable.Empty<MethodBase>()
            : AccessTools.GetDeclaredMethods(t).Where(m => names.Contains(m.Name)).Cast<MethodBase>();

    static void MeasureAll(string label, Func<IEnumerable<MethodBase>> resolve, string pre, string fin, bool heavy)
    {
        MethodBase[] list;
        try { list = resolve().ToArray(); }
        catch (Exception e) { Missing.Add(label + ": " + e.GetType().Name); return; }
        if (list.Length == 0) { Missing.Add(label); return; }
        foreach (MethodBase m in list) Patch(label, m, pre, fin, heavy);
    }

    public static void ApplyAll(ManualLogSource log)
    {
        // Ciclo de vida. GameWorld.OnDestroy é virtual: os dois overrides conhecidos chamam a base
        // (ClientGameWorld.cs:222, ClientNetworkGameWorld.cs:64) e as classes do FIKA não o sobrescrevem; patch na base cobre tudo.
        // ref: Assembly-CSharp/EFT/GameWorld.cs:2584 (OnGameStarted) e :2111 (OnDestroy)
        try
        {
            H.Patch(AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnGameStarted)),
                postfix: new HarmonyMethod(Hook(nameof(Hooks.PostGameStarted))) { priority = Priority.Last });
            H.Patch(AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnDestroy)),
                prefix: new HarmonyMethod(Hook(nameof(Hooks.PreWorldDestroy))) { priority = Priority.First });
        }
        catch (Exception e)
        {
            log.LogError("lifecycle patches failed: " + e);
            throw;
        }

        // Cérebro vanilla de todos os bots, uma chamada por frame. ref: Assembly-CSharp/BotsClass.cs:272
        Measure("brain", () => AccessTools.Method(typeof(BotsClass), nameof(BotsClass.UpdateByUnity)), nameof(Hooks.PreBrain), nameof(Hooks.FinBrain), false);

        // Criação do bot e do cérebro. ref: Assembly-CSharp/EFT/BotOwner.cs:454 e StandartBotBrain.cs:40
        Measure("spawn_bot", () => AccessTools.Method(typeof(BotOwner), nameof(BotOwner.Create)), nameof(Hooks.PreSpawnBot), nameof(Hooks.FinSpawnBot), false);
        Measure("spawn_brain", () => AccessTools.Method(typeof(StandartBotBrain), nameof(StandartBotBrain.Activate)), nameof(Hooks.PreSpawnBrain), nameof(Hooks.FinSpawnBrain), false);

        // Alta frequência: saem primeiro no modo leve.
        // ref: Assembly-CSharp/BotMover.cs:555 (SetPlayerToNavMesh, que chama o grude de 4 SamplePosition, :631)
        Measure("mover", () => AccessTools.Method(typeof(BotMover), nameof(BotMover.SetPlayerToNavMesh)), nameof(Hooks.PreMover), nameof(Hooks.FinMover), true);
        // ref: Assembly-CSharp/BotPathFinderClass.cs:501 e :537 (GoToPosition), :458 (FindPath), :90 e :180 (CalculatePathFull)
        MeasureAll("path", () => All(typeof(BotPathFinderClass), "GoToPosition", "FindPath", "CalculatePathFull"), nameof(Hooks.PrePath), nameof(Hooks.FinPath), true);
        // ref: Assembly-CSharp/EnemyInfo.cs:491
        Measure("vision", () => AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.CheckLookEnemy)), nameof(Hooks.PreVision), nameof(Hooks.FinVision), true);
        // ref: Assembly-CSharp/BotEventHandler.cs:1277 (PlaySound entrega o som a todos os bots)
        Measure("hearing", () => AccessTools.Method(typeof(BotEventHandler), nameof(BotEventHandler.PlaySound)), nameof(Hooks.PreHearing), nameof(Hooks.FinHearing), true);
        // ref: Assembly-CSharp/CoverPointMaster.cs:94
        Measure("cover", () => AccessTools.Method(typeof(CoverPointMaster), nameof(CoverPointMaster.GetCoverPointMain)), nameof(Hooks.PreCover), nameof(Hooks.FinCover), true);

        // BigBrain (dependência fraca). ref: BigBrain Internal/CustomLayerWrapper.cs:30,60,65 e CustomLogicWrapper.cs:18
        Type? layer = AccessTools.TypeByName("DrakiaXYZ.BigBrain.Internal.CustomLayerWrapper");
        MeasureAll("layers", () => All(layer, "GetDecision", "ShallUseNow", "ShallEndCurrentDecision"), nameof(Hooks.PreLayer), nameof(Hooks.FinLayer), true);
        Type? logic = AccessTools.TypeByName("DrakiaXYZ.BigBrain.Internal.CustomLogicWrapper");
        MeasureAll("logics", () => All(logic, "UpdateNodeByBrain"), nameof(Hooks.PreLogic), nameof(Hooks.FinLogic), true);

        // SAIN (dependência fraca). ref: mods/SAIN/modded-multithread/SAIN: Components/BotComponent.cs:605,
        // Classes/Bot/EnemyControllers/SAINEnemyController.cs:65, Components/CoverFinderComponent.cs:38
        Measure("sain_bot", () => Declared("SAIN.Components.BotComponent", "LateUpdate"), nameof(Hooks.PreSainBot), nameof(Hooks.FinSainBot), false);
        Measure("sain_enemy", () => Declared("SAIN.SAINComponent.Classes.EnemyClasses.SAINEnemyController", "LateUpdate"), nameof(Hooks.PreSainEnemy), nameof(Hooks.FinSainEnemy), false);
        Measure("sain_cover", () => Declared("SAIN.Components.CoverFinder.CoverFinderComponent", "Update"), nameof(Hooks.PreSainCover), nameof(Hooks.FinSainCover), false);

        // Jogadores remotos do FIKA (no cliente são os bots que ele só vê). Classe sealed; cada método tem uma declaração.
        // Alta frequência (um par por jogador remoto por frame): sai no modo leve.
        // ref: Fika.Core/Main/Players/ObservedPlayer.cs:1722 (ManualUpdate) e :1624 (LateUpdate), modded-V4-teste-sync
        Type? observed = AccessTools.TypeByName("Fika.Core.Main.Players.ObservedPlayer");
        MeasureAll("fika_remote", () => All(observed, "ManualUpdate", "LateUpdate"), nameof(Hooks.PreFikaRemote), nameof(Hooks.FinFikaRemote), true);

        // Rede do FIKA (0.1.4): poll do servidor/cliente e envio em lote do estado dos bots (só o host tem o BotStateManager).
        // Uma chamada por frame ou por tick de envio: não são ganchos pesados. ref: CR/0.1.4 — alvos privados, resolvidos por nome.
        MeasureAll("fika_net", () => new[] { Declared("Fika.Core.Networking.FikaServer", "Update"), Declared("Fika.Core.Networking.FikaClient", "Update") }
            .Where(m => m != null).Cast<MethodBase>(), nameof(Hooks.PreFikaNet), nameof(Hooks.FinFikaNet), false);
        Measure("fika_send", () => Declared("Fika.Core.Main.Components.BotStateManager", "SendBatchStates"), nameof(Hooks.PreFikaSend), nameof(Hooks.FinFikaSend), false);

        log.LogInfo($"patches: {Applied} applied, {Missing.Count} missing" + (Missing.Count > 0 ? " (" + string.Join(", ", Missing.Distinct()) + ")" : ""));
    }

    static MethodBase? Declared(string typeName, string method)
    {
        Type? t = AccessTools.TypeByName(typeName);
        return t == null ? null : AccessTools.DeclaredMethod(t, method);
    }

    /// <summary>Modo leve: tira os ganchos de alta frequência quando o custo do próprio medidor passa da meta.</summary>
    public static void EnterLightMode()
    {
        if (LightMode) return;
        LightMode = true;
        foreach (Entry e in Entries.Where(x => x.Heavy).ToArray())
        {
            try { H.Unpatch(e.Target, HarmonyPatchType.All, HarmonyId); }
            catch (Exception) { /* já removido */ }
            if (!LightRemoved.Contains(e.Label)) LightRemoved.Add(e.Label);
        }
        BotMeterPlugin.Log.LogInfo("meter cost above target for 3 windows: high-frequency hooks removed (light mode) until the game restarts.");
    }

    // ---- Calibração do custo real de um gancho ----

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int CalibTarget(int x) => x + 1;

    /// <summary>
    /// Mede o custo de um gancho completo, com o trampolim do Harmony e o Mono do Unity: chama um método vazio da própria
    /// TRL-BotMeter N vezes sem patch e N vezes com o mesmo par Prefix/Finalizer dos ganchos reais (instância Harmony
    /// separada, desfeita no fim) e guarda a diferença em Probe.HookNs. Falhando, vale o custo do par puro (Probe.HookNsRaw).
    /// Chamar no Awake, na thread principal, depois de Probe.Calibrate.
    /// </summary>
    public static void CalibrateHooks()
    {
        var h = new Harmony(HarmonyId + ".calib");
        try
        {
            const int N = 200_000;
            MethodInfo target = AccessTools.Method(typeof(PatchRegistry), nameof(CalibTarget));
            int sink = 0;
            for (int i = 0; i < 20_000; i++) sink += CalibTarget(i); // aquece o JIT

            long t0 = Stopwatch.GetTimestamp();
            for (int i = 0; i < N; i++) sink += CalibTarget(i);
            long plain = Stopwatch.GetTimestamp() - t0;

            h.Patch(target,
                prefix: new HarmonyMethod(Hook(nameof(Hooks.PreBrain))),
                finalizer: new HarmonyMethod(Hook(nameof(Hooks.FinBrain))));
            bool was = Probe.Active;
            Probe.Active = true;
            Probe.Epoch++;
            for (int i = 0; i < 20_000; i++) sink += CalibTarget(i); // gera o método dinâmico do Harmony

            t0 = Stopwatch.GetTimestamp();
            for (int i = 0; i < N; i++) sink += CalibTarget(i);
            long patched = Stopwatch.GetTimestamp() - t0;
            Probe.Active = was;
            Probe.Epoch++;
            Probe.ResetAll();

            double ns = (patched - plain) * 1e9 / Stopwatch.Frequency / N;
            if (sink != int.MinValue && ns > 0) Probe.HookNs = Math.Max(ns, Probe.HookNsRaw);
        }
        catch (Exception e)
        {
            BotMeterPlugin.Log.LogWarning("hook calibration failed, using the raw pair cost: " + e.Message);
        }
        finally
        {
            try { h.UnpatchSelf(); } catch (Exception) { /* nada a desfazer */ }
        }
    }
}
