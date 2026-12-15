using HarmonyLib;
using EFT;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Item 028, fase 1: o bot desorientado não arremessa granada.
    /// ref: BotGrenadeController.cs:154 (DoThrow é não-virtual — AP-03 ok).</summary>
    [HarmonyPatch(typeof(BotGrenadeController), nameof(BotGrenadeController.DoThrow))]
    internal static class BotDazeGrenadePatch
    {
        [HarmonyPrefix]
        private static bool Prefix(BotGrenadeController __instance, ref bool __result)
        {
            try
            {
                if (TraumaBotDaze.ActiveCount == 0) return true;                     // caminho quente: 1 comparação
                // PA-01-08: BotOwner_0 é campo PÚBLICO herdado de GClass429 (BotData) — GClass429.cs:8; BotGrenadeController.cs:10
                BotOwner bo = __instance.BotOwner_0;
                if (bo != null && TraumaBotDaze.IsInIdlePhase(bo.ProfileId, UnityEngine.Time.time))
                {
                    __result = false;                                                // não arremessou
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Daze] GrenadePatch: {ex.Message}");
            }
            return true;                                                             // nunca engolir o original por exceção nossa
        }
    }
}
