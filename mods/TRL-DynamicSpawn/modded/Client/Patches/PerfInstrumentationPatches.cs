// PERF-INSTR AUD-018-04 — temporary, remove after validation (item 018).
// Cronometros de diagnostico (Prefix+Postfix, so leitura de tempo, nunca alteram __result/__args)
// medindo as duas fases que o motor do EFT ja separa internamente: "montar" (BotCreatorClass,
// metodo que monta a malha/equipamento e esconde o bot) e "revelar" (metodo que reativa
// renderers/colisao e liga a IA). Resolvidos por assinatura, nao pelo nome ofuscado (AP-09/AP-03 —
// csharp-mod-best-practices §3) porque o nome pode mudar entre builds do jogo.
// ref: BotCreatorClass.cs:151 (monta) e :193 (revela) — references/eft-decompiled/Assembly-CSharp/
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TRLDynamicSpawn.Components;
using TRLDynamicSpawn.Helpers;

namespace TRLDynamicSpawn.Patches
{
    public class PerfInstrBuildPhasePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // ref: BotCreatorClass.cs:151 — Task method_2(Profile, GClass682, Action<BotOwner>, bool, CancellationToken)
            return AccessTools.GetDeclaredMethods(typeof(BotCreatorClass))
                .FirstOrDefault(m =>
                {
                    var p = m.GetParameters();
                    return m.ReturnType == typeof(System.Threading.Tasks.Task)
                        && p.Length == 5
                        && p[0].ParameterType == typeof(Profile)
                        && p[2].ParameterType == typeof(Action<BotOwner>)
                        && p[3].ParameterType == typeof(bool)
                        && p[4].ParameterType == typeof(System.Threading.CancellationToken);
                });
            // Se não encontrar (ex: assinatura mudou numa atualização do jogo), retorna null e o
            // SPT.Reflection.Patching já trata isso sem derrubar o mod (degradação graciosa).
        }

        [PatchPrefix]
        private static void Prefix(out Stopwatch __state)
        {
            __state = null;
            try
            {
                if (Settings.enablePerfInstrumentation.Value) __state = Stopwatch.StartNew();
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn][PERF-INSTR] Prefix (build) error: {ex.Message}");
            }
        }

        [PatchPostfix]
        private static void Postfix(System.Threading.Tasks.Task __result, Stopwatch __state)
        {
            try
            {
                if (__state == null) return;
                // ref: 021 — method_2 é `async Task`; o Postfix do Harmony dispara no primeiro await que
                // não completa de forma síncrona (praticamente imediato aqui), não na conclusão real da
                // Task. Em host FIKA com peers, essa Task só completa depois de CreateBot/
                // WaitForPlayersToLoadBotProfile — aguardar __result via ContinueWith corrige a medição.
                if (__result == null)
                {
                    __state.Stop();
                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][PERF-INSTR] BUILD phase: {__state.ElapsedMilliseconds}ms (OurWave={DynamicSpawnManager.IsGeneratingDynamicWave})");
                    return;
                }
                // ref: CR-01-01 (021) — a flag volta a false assim que a chamada síncrona do mod termina; capturar
                // aqui (Postfix roda de forma síncrona na mesma chamada) e não na continuação.
                bool ourWave = DynamicSpawnManager.IsGeneratingDynamicWave;
                __result.ContinueWith(_ =>
                {
                    try
                    {
                        __state.Stop();
                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][PERF-INSTR] BUILD phase (completo, inclui espera de peer FIKA se host): {__state.ElapsedMilliseconds}ms (OurWave={ourWave})");
                    }
                    catch (Exception ex)
                    {
                        Plugin.LogSource.LogError($"[TRL-DynamicSpawn][PERF-INSTR] Postfix (build, continuation) error: {ex.Message}");
                    }
                }, System.Threading.Tasks.TaskScheduler.Default);
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn][PERF-INSTR] Postfix (build) error: {ex.Message}");
            }
        }
    }

    public class PerfInstrRevealPhasePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // ref: BotCreatorClass.cs:193 — void method_3(BotZone, BotOwner, Action<BotOwner>, Func<BotOwner, BotZone, BotsGroup>)
            return AccessTools.GetDeclaredMethods(typeof(BotCreatorClass))
                .FirstOrDefault(m =>
                {
                    var p = m.GetParameters();
                    return m.ReturnType == typeof(void)
                        && p.Length == 4
                        && p[0].ParameterType == typeof(BotZone)
                        && p[1].ParameterType == typeof(BotOwner)
                        && p[2].ParameterType == typeof(Action<BotOwner>);
                });
        }

        [PatchPrefix]
        private static void Prefix(out Stopwatch __state)
        {
            __state = null;
            try
            {
                if (Settings.enablePerfInstrumentation.Value) __state = Stopwatch.StartNew();
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn][PERF-INSTR] Prefix (reveal) error: {ex.Message}");
            }
        }

        [PatchPostfix]
        private static void Postfix(Stopwatch __state)
        {
            try
            {
                if (__state == null) return;
                __state.Stop();
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][PERF-INSTR] REVEAL phase: {__state.ElapsedMilliseconds}ms (OurWave={DynamicSpawnManager.IsGeneratingDynamicWave})");
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn][PERF-INSTR] Postfix (reveal) error: {ex.Message}");
            }
        }
    }
}
