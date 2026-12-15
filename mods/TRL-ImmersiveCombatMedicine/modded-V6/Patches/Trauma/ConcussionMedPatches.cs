using System;
using System.Reflection;
using EFT.HealthSystem;
using HarmonyLib;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 033 — gancho de USO de remédio: MedEffect.Residue (classe aninhada protegida; roda 1x por uso, inclusive estimulantes) —
    /// ref: ActiveHealthController.cs:1863. Roda MESMO sem concussão ativa (o Contusion.ForceResidue só roda se existir um efeito: method_16, :3626),
    /// por isso é daqui que a atenuação, a máscara e a PROTEÇÃO da sub-concussão (034) partem.
    /// </summary>
    [HarmonyPatch]
    internal static class MedResidueHook
    {
        internal static string CurrentTemplateId; // contexto para o ForceResidue; sempre limpo no Finalizer

        static MethodBase TargetMethod()
        {
            Type med = typeof(ActiveHealthController).GetNestedType("MedEffect", BindingFlags.NonPublic | BindingFlags.Public);
            return med != null ? AccessTools.DeclaredMethod(med, "Residue") : null;
        }

        [HarmonyPrefix]
        static void Prefix(object __instance)
        {
            CurrentTemplateId = null;
            if (!ConcussionTriggerCfg.Enabled) return;
            if (!ConcussionMeds.TryRead(__instance, out string tpl, out bool hasContusion, out float contusionSec, out float painSec) || !hasContusion) return;
            if (!ConcussionMeds.Known(tpl)) return; // remédio fora da tabela: o jogo remove a concussão como no vanilla
            CurrentTemplateId = tpl;
            ConcussionMeds.OnMedUsed(tpl, contusionSec, painSec);
        }

        [HarmonyFinalizer]
        static void Finalizer() { CurrentTemplateId = null; }
    }

    /// <summary>
    /// Contusion.ForceResidue (override local — ActiveHealthController.cs:1102): COM contexto de remédio da tabela e "Realistic Meds" ligado, a
    /// concussão NÃO é removida (a atenuação/máscara já foi aplicada em OnMedUsed). Desligado: vale o vanilla e a remoção é marcada para o
    /// medidor (a fonte acaba junto).
    /// </summary>
    [HarmonyPatch]
    internal static class ContusionForceResiduePatch
    {
        static MethodBase TargetMethod()
        {
            return ConcussionTypes.Contusion != null ? AccessTools.DeclaredMethod(ConcussionTypes.Contusion, "ForceResidue") : null;
        }

        [HarmonyPrefix]
        static bool Prefix()
        {
            if (MedResidueHook.CurrentTemplateId == null) return true;       // não é remédio da tabela: vanilla
            if (ConcussionTriggerCfg.RealisticMeds) return false;            // NÃO remove
            ConcussionMeds.VanillaRemoval = true;                            // vanilla remove: a fonte deve acabar com ele
            return true;
        }

        [HarmonyFinalizer]
        static void Finalizer() { ConcussionMeds.VanillaRemoval = false; }
    }
}
