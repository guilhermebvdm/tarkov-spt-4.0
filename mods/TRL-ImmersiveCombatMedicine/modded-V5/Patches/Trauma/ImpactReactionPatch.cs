using EFT;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 035 — entrada do golpe (3º Postfix de Player.ApplyDamageInfo, classe separada como o ConcussionHeadHitPatch). Portões baratos; nada alocado.
    /// O método é virtual; o único override relevante é o de ObservedPlayer (espelho FIKA de peers, selado): o patch na base cobre o jogador local e os bots do
    /// host, e IsYourPlayer/IsAI/BotOwner filtram (AP-02/AP-03).
    /// </summary>
    [HarmonyPatch(typeof(Player), "ApplyDamageInfo")] // ref: Player.cs:30463
    internal static class ImpactReactionPatch
    {
        [HarmonyPriority(Priority.VeryLow)]
        static void Postfix(Player __instance, ref DamageInfoStruct damageInfo, EBodyPart bodyPartType)
        {
            if (!ImpactReactionCfg.Enabled) return;                                                                    // 1) opção
            if (bodyPartType != EBodyPart.Head && bodyPartType != EBodyPart.Chest && bodyPartType != EBodyPart.Stomach) return; // 2) região (braço/perna: sem reação)
            if (__instance == null || __instance.HealthController == null || !__instance.HealthController.IsAlive) return; // golpe letal: sem reação
            try { ImpactReaction.OnHit(__instance, in damageInfo, bodyPartType); }
            catch (System.Exception ex) { ImpactReactionLog.Fail("OnHit", ex); }                                     // nunca propaga ao ApplyDamageInfo do jogo
        }
    }

    /// <summary>Log de falhas do item 035 com limite (um erro por segundo no máximo; nunca derruba o jogo).</summary>
    internal static class ImpactReactionLog
    {
        private static float _next;
        internal static void Fail(string where, System.Exception ex)
        {
            if (Time.time < _next) return;
            _next = Time.time + 1f;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Impacto] {where}: {ex.Message}");
        }
    }
}
