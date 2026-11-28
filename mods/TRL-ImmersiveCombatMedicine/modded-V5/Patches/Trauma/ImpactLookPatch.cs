using System;
using EFT;
using EFT.Animations;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 035 — soma a inclinação (roll) da câmera da reação ao impacto ao vetor da cabeça DEPOIS do Look, de forma ADITIVA e separada do patch da concussão
    /// (ConcussionLookPatch): o Look reaplica o vetor limpo a cada chamada (Player.cs:25950-25951), então somar aqui não acumula. Só o jogador local.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.Look))] // ref: Player.cs:25877 — virtual, sem override da assinatura (AP-03)
    internal static class ImpactLookPatch
    {
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]
        private static void Postfix(Player __instance)
        {
            if (ImpactPlayerDriver.RollNow == 0f && ImpactPlayerDriver.PitchNow == 0f) return; // caminho quente: dois floats estáticos
            try
            {
                if (__instance == null || !__instance.IsYourPlayer) return; // AP-02
                var headVec = ConcussionPrototype.HeadVec;                  // ref: ProceduralWeaponAnimation.cs:488 (_headRotationVec)
                ProceduralWeaponAnimation pwa = __instance.ProceduralWeaponAnimation;
                if (pwa == null || headVec == null) return;
                headVec(pwa) += new Vector3(ImpactPlayerDriver.PitchNow, 0f, ImpactPlayerDriver.RollNow); // x = pitch (+ = olha para baixo), z = roll
            }
            catch (Exception ex)
            {
                ImpactPlayerDriver.RollNow = 0f; ImpactPlayerDriver.PitchNow = 0f;
                ImpactReactionLog.Fail("Look.Postfix", ex);
            }
        }
    }
}
