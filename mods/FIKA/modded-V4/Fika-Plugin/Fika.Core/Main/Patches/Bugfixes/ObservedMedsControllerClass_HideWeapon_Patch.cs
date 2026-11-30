using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace Fika.Core.Main.Patches.Bugfixes;

/// <summary>
/// Previne que o fim atrasado de MedsController.Drop (Task.Delay(600) em method_2) execute
/// ObservedMedsControllerClass.HideWeapon sobre um jogador já morto definitivamente (Corpse != null),
/// o que causava UnityException ("Transform child out of bounds") em PoolManagerClass.CreateItem
/// e disparava um ProceedPacket fantasma para outros peers via Process.Begin().
///
/// Usa exclusivamente Player.Corpse != null (atribuído somente em Player.OnDead) — nunca IsAlive —
/// preservando 100% jogadores vivos e jogadores em coma/downed do Fika (que ainda serão revividos).
/// </summary>
[IgnoreAutoPatch]
public class ObservedMedsControllerClass_HideWeapon_Patch : ModulePatch
{
    private static readonly Type _observedMedsOpType =
        AccessTools.Inner(typeof(Player.MedsController), "ObservedMedsControllerClass");

    private static readonly FieldInfo _fiMedsController =
        _observedMedsOpType != null
            ? AccessTools.Field(_observedMedsOpType, "MedsController_0")
              ?? AccessTools.Field(_observedMedsOpType, "medsController_0")
            : null;

    private static readonly FieldInfo _fiPlayer =
        AccessTools.Field(typeof(Player.ItemHandsController), "_player");

    private static readonly FieldInfo _fiCorpse =
        AccessTools.Field(typeof(Player), "Corpse");

    private static readonly PropertyInfo _piCorpse =
        AccessTools.Property(typeof(Player), "Corpse");

    protected override MethodBase GetTargetMethod()
    {
        if (_observedMedsOpType == null)
        {
            return null;
        }

        return AccessTools.Method(_observedMedsOpType, "HideWeapon", [typeof(Action)]);
    }

    [PatchPrefix]
    public static bool Prefix(object __instance)
    {
        if (__instance == null || _fiMedsController == null || _fiPlayer == null)
        {
            return true;
        }

        var medsController = _fiMedsController.GetValue(__instance);
        if (medsController == null)
        {
            return true;
        }

        if (_fiPlayer.GetValue(medsController) is Player player)
        {
            var corpse = _fiCorpse != null
                ? _fiCorpse.GetValue(player)
                : _piCorpse?.GetValue(player);

            if (corpse != null)
            {
                return false;
            }
        }

        return true;
    }
}
