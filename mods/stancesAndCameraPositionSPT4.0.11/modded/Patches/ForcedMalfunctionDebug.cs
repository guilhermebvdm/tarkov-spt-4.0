using System;
using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;
using UnityEngine;

namespace CameraRotationMod.Patches
{
    /// <summary>
    /// DEBUG (teste do ciclo manual): tecla que liga/desliga "forçar pane em todo tiro do jogador local", para testar
    /// a pane adiada sem esperar o RNG. Tipo da pane e tecla configuráveis no F12 (Manual Chambering). Desliga sozinho
    /// no fim da raid. Não afeta bots nem outros jogadores.
    /// </summary>
    public static class ForcedMalfunctionDebug
    {
        public static bool Enabled = false;

        public static void Tick()
        {
            if (Plugin._DebugForceMalfKey == null) return;
            if (!Input.GetKeyDown(Plugin._DebugForceMalfKey.Value)) return;
            if (Singleton_MainPlayer() == null) return; // só em raid

            Enabled = !Enabled;
            string msg = Enabled
                ? "[TRL] Forçar pane: LIGADO (" + Plugin._DebugForceMalfType.Value + ") - todo tiro vai dar pane"
                : "[TRL] Forçar pane: DESLIGADO";
            Plugin.Logger.LogWarning("[ManualChamber][DEBUG] " + msg);
            try { NotificationManagerClass.DisplayMessageNotification(msg); } catch { }
        }

        private static Player Singleton_MainPlayer()
        {
            try { return Comfort.Common.Singleton<GameWorld>.Instance?.MainPlayer; } catch { return null; }
        }
    }

    public class ForceMalfunctionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.GetMalfunctionState));

        [PatchPostfix]
        private static void Postfix(Player.FirearmController __instance, ref Weapon.EMalfunctionState __result, ref Weapon.EMalfunctionSource malfunctionSource)
        {
            try
            {
                if (!ForcedMalfunctionDebug.Enabled) return;
                var player = HarmonyLib.Traverse.Create(__instance).Field<Player>("_player").Value;
                if (player == null || !player.IsYourPlayer) return;
                __result = Plugin._DebugForceMalfType.Value;
                malfunctionSource = Weapon.EMalfunctionSource.ConsoleCommand;
            }
            catch { }
        }
    }
}
