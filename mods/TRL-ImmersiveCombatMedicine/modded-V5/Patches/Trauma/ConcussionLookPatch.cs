using System;
using EFT;
using EFT.Animations;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 029 — soma o balanço de câmera da concussão própria ao vetor da cabeça DEPOIS do Look
    /// (e de qualquer outro Postfix de Look, ex.: TarkovIRL/ActionPOV). Escreve o campo direto: não passa por
    /// SetHeadRotation (Prefix de outros mods) nem toca Player.HeadRotation (que o FIKA transmite aos peers).
    /// O Look reaplica o vetor limpo a cada chamada (Player.cs:25950-25951), então somar aqui NÃO acumula.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.Look))] // ref: Player.cs:25877 — virtual, sem override da assinatura (AP-03)
    internal static class ConcussionLookPatch
    {
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)] // roda depois dos Postfix de Look de outros mods
        private static void Postfix(Player __instance)
        {
            if (!ConcussionPrototype.SwayActive) return; // caminho quente: bools estáticos (PA-01-09: inclui HeadVec != null)
            try
            {
                if (__instance == null || !__instance.IsYourPlayer) return; // AP-02: só o jogador local
                ProceduralWeaponAnimation pwa = __instance.ProceduralWeaponAnimation; // ref: Player.cs:25951
                var headVec = ConcussionPrototype.HeadVec; // ref: ProceduralWeaponAnimation.cs:488 (_headRotationVec)
                if (pwa == null || headVec == null) return;

                Vector3 sway = ConcussionPrototype.SwayAt(Time.time); // mirar NÃO reduz o efeito (decisão do usuário, 2026-11-11)
                if (sway == Vector3.zero) return;

                headVec(pwa) += sway;
                ConcussionPrototype.NoteSwayApplied(sway);
            }
            catch (Exception ex)
            {
                ConcussionPrototype.Fail("Look.Postfix", ex); // encerra o efeito e loga — nunca propaga ao Look do jogo
            }
        }
    }
}
