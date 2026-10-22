using System.Reflection;
using EFT.HealthSystem;
using Fika.Core.Main.Components;
using SPT.Reflection.Patching;

namespace Fika.Core.Main.Patches.PlayerPatches;

/// <summary>
/// ref: item 026 Fix 02 — enquanto a proteção de spawn está ativa, escritas de terceiros em
/// <c>DamageCoeff</c> (ex.: GodMode do MegaMod) são só anotadas e adiadas; a proteção aplica a
/// última intenção ao terminar. SetDamageCoeff é público, não virtual e de definição única.
/// ref: Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs:3673
/// </summary>
public class ActiveHealthController_SetDamageCoeff_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ActiveHealthController).GetMethod(nameof(ActiveHealthController.SetDamageCoeff));
    }

    [PatchPrefix]
    public static bool Prefix(ActiveHealthController __instance, float value)
    {
        var protection = SpawnProtectionController.Current;
        if (protection == null)
        {
            return true;
        }

        return !protection.TryInterceptExternalWrite(__instance, value);
    }
}
