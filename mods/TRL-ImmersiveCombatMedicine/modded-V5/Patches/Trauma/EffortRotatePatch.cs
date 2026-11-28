using EFT;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 034 — mede o giro COMANDADO da câmera (só mede; nunca altera). O mouse humano chega em Player.Rotate (Class1728.cs:48); bots giram por
    /// BotSteering (ignoreClamp: true em parte) e ficam de fora. Player.Rotate é virtual SEM override em Player (os overrides achados são de classes
    /// de ESTADO de movimento): patch na base é seguro (AP-03). Caminho quente = 1 bool estático.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.Rotate))] // ref: Player.cs:25861
    internal static class EffortRotatePatch
    {
        [HarmonyPostfix]
        static void Postfix(Player __instance, ref Vector2 deltaRotation, bool ignoreClamp)
        {
            if (!ConcussionEffort.Measuring || ignoreClamp) return;
            if (__instance == null || !__instance.IsYourPlayer || __instance.IsInventoryOpened) return; // AP-02; inventário aberto não conta
            ConcussionEffort.NoteRotate(Mathf.Abs(deltaRotation.x) + Mathf.Abs(deltaRotation.y)); // graus (unidade a confirmar em jogo pelo log de calibração)
        }
    }
}
