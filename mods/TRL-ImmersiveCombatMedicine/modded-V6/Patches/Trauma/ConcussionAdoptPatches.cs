using System;
using System.Collections.Generic;
using System.Reflection;
using EFT;
using EFT.HealthSystem;
using HarmonyLib;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Item 033 — a concussão é reconhecida pelo tipo aninhado NOMEADO (ActiveHealthController.Contusion), nunca por GInterfaceNNN (rótulo/alias que muda — AP-09).</summary>
    internal static class ConcussionTypes
    {
        internal static readonly Type Contusion = AccessTools.Inner(typeof(ActiveHealthController), "Contusion"); // ref: ActiveHealthController.cs:1097 (protected nested)
        internal static bool IsContusion(IEffect e) => e != null && Contusion != null && Contusion.IsInstanceOfType(e);
    }

    /// <summary>
    /// Adoção: Player.OnHealthEffectAdded é ligado ao EffectStartedEvent (INÍCIO do efeito, ~0,1 s depois do DoContusion — Player.cs:28660).
    /// virtual com UM override (ObservedPlayer, jogador remoto — FIKA): patch na base + IsYourPlayer (AP-02/AP-03).
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.OnHealthEffectAdded))] // ref: Player.cs:28939
    internal static class AdoptContusionPatch
    {
        [HarmonyPostfix]
        static void Postfix(Player __instance, IEffect effect)
        {
            if (!ConcussionTriggerCfg.Enabled || __instance == null || !__instance.IsYourPlayer || !ConcussionTypes.IsContusion(effect)) return;
            ConcussionShockMeter.Adopt(__instance, effect);
        }
    }

    /// <summary>OnHealthEffectRemoved é ligado ao EffectResidualEvent (Player.cs:28661) e o jogo também o chama com null (Player.cs:26676).</summary>
    [HarmonyPatch(typeof(Player), nameof(Player.OnHealthEffectRemoved))] // ref: Player.cs:29022
    internal static class RemoveContusionPatch
    {
        [HarmonyPostfix]
        static void Postfix(Player __instance, IEffect effect)
        {
            if (__instance != null && __instance.IsYourPlayer && ConcussionTypes.IsContusion(effect)) ConcussionShockMeter.Remove(effect);
        }
    }

    /// <summary>
    /// Supressão do visual nativo da concussão. Alvos = o AddEffect de cada consumidor do EffectsController, resolvidos pelo NOME do tipo do
    /// componente no construtor (nunca por ClassNNN; MotionBlur nem está nas referências): CC_Wiggle, MotionBlur, CC_DoubleVision.
    /// </summary>
    [HarmonyPatch]
    internal static class SuppressNativeContusionVisual
    {
        private static readonly HashSet<string> Components = new HashSet<string> { "CC_Wiggle", "MotionBlur", "CC_DoubleVision" };

        static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (Type nested in typeof(EffectsController).GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
            {
                foreach (ConstructorInfo ctor in nested.GetConstructors())
                {
                    ParameterInfo[] p = ctor.GetParameters();
                    if (p.Length >= 2 && Components.Contains(p[1].ParameterType.Name))
                    {
                        MethodInfo m = AccessTools.DeclaredMethod(nested, "AddEffect"); // ref: EffectsController.cs:794,803 (override de cada consumidor)
                        if (m != null) yield return m;
                        break;
                    }
                }
            }
        }

        [HarmonyPrefix]
        static bool Prefix(IEffect effect) => !(ConcussionPresentation.Visual && ConcussionTypes.IsContusion(effect)); // false = pula o visual nativo
    }

    /// <summary>Supressão do zunido nativo (Player.method_88 → BetterAudio.StartTinnitusEffect, Player.cs:29013). Só com o áudio próprio pronto (031).</summary>
    [HarmonyPatch(typeof(BetterAudio), nameof(BetterAudio.StartTinnitusEffect))] // ref: BetterAudio.cs:1281
    internal static class SuppressNativeTinnitus
    {
        [HarmonyPrefix]
        static bool Prefix()
        {
            if (!ConcussionPresentation.Audio) return true;
            ConcussionPresentation.SuppressedTinnitus++;
            return false;
        }
    }

    /// <summary>
    /// DoContusion (ActiveHealthController.cs:4174): (1) cancela a chamada NATIVA da explosão enquanto a nossa janela está aberta (a nossa passa por
    /// ApplyNative com OursBypass); (2) marca o chamador efeito-colateral-de-estimulante (tipo Other).
    /// </summary>
    [HarmonyPatch(typeof(ActiveHealthController), nameof(ActiveHealthController.DoContusion))]
    internal static class DoContusionGuard
    {
        [HarmonyPrefix]
        static bool Prefix(float applyTime, float strength)
        {
            // efeito colateral de estimulante (chamador = Stimulator): ticket Other, para o headset não contar (o efeito nasce ~0,1 s depois)
            if (!ConcussionTriggers.OursBypass && ConcussionTriggerCfg.Enabled && ConcussionTriggers.CallerIsStimulator())
                ConcussionShockMeter.PushTicket(EShockKind.Other, strength, applyTime);
            return !ConcussionExplosionPatch.InVanillaExplosion || ConcussionTriggers.OursBypass;
        }
    }

    /// <summary>BluntContusion (ActiveHealthController.cs:4182): a regra de cabeça do ICM substitui a nativa do jogador LOCAL (a nativa exige absorvido ≥ 10).</summary>
    [HarmonyPatch(typeof(ActiveHealthController), nameof(ActiveHealthController.BluntContusion))]
    internal static class BluntContusionGuard
    {
        [HarmonyPrefix]
        static bool Prefix(ActiveHealthController __instance)
            => !(ConcussionTriggerCfg.Enabled && ConcussionTriggerCfg.HeadHitEnabled && ConcussionTriggers.IsLocalAhc(__instance));
    }
}
