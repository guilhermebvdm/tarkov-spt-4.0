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
        // 1.24.11 — mede o giro REAL (Player.Rotation antes/depois), em graus, igual para qualquer sensibilidade/DPI. O giro que a reação ao tiro (035)
        // escreve direto em Player.Rotation não passa por Rotate e fica de fora.
        [HarmonyPrefix]
        static void Prefix(Player __instance, bool ignoreClamp, out Vector2? __state)
        {
            __state = null;
            if (!ConcussionEffort.Measuring || ignoreClamp) return;
            if (__instance == null || !__instance.IsYourPlayer || __instance.IsInventoryOpened) return; // AP-02; inventário aberto não conta
            __state = __instance.Rotation; // ref: Player.cs:24595
        }

        [HarmonyPostfix]
        static void Postfix(Player __instance, Vector2? __state)
        {
            if (!__state.HasValue) return;
            Vector2 before = __state.Value, after = __instance.Rotation;
            ConcussionEffort.NoteRotate(Mathf.Abs(Mathf.DeltaAngle(before.x, after.x)) + Mathf.Abs(after.y - before.y));
        }
    }
}
