using EFT;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 033 — 2º Postfix de Player.ApplyDamageInfo (virtual; patch na base, como o do desmaio): fonte "golpe na cabeça". Fica em classe SEPARADA
    /// para não mexer nos return's do Postfix do desmaio (DamageTriggerPatch). O Harmony executa o Postfix mesmo com o Prefix devolvendo false
    /// (hit bloqueado em desmaiado): OnHeadHit tem a própria guarda e a janela de 0,05 s do LastFaintAt.
    /// </summary>
    [HarmonyPatch(typeof(Player), "ApplyDamageInfo")] // ref: Player.cs:30463
    internal static class ConcussionHeadHitPatch
    {
        [HarmonyPriority(Priority.VeryLow)]
        static void Postfix(Player __instance, ref DamageInfoStruct damageInfo, EBodyPart bodyPartType, float absorbed)
        {
            if (bodyPartType != EBodyPart.Head || __instance == null || __instance.HealthController == null || !__instance.HealthController.IsAlive) return;
            if (!TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value) return;
            if (TraumaState.LastFaintAt.TryGetValue(__instance.ProfileId, out float t) && Time.time - t < 0.05f) return; // o desmaio deste mesmo golpe prevalece
            ConcussionTriggers.OnHeadHit(__instance, damageInfo.Damage + absorbed, damageInfo.DamageType); // dano TOTAL = o que passou + o absorvido
        }
    }
}
