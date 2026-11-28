using System;
using System.Reflection;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using SPT.Reflection.Patching;

#pragma warning disable VSTHRD100
#pragma warning disable VSTHRD003
// ReSharper disable AsyncVoidMethod

namespace ContinuousLoadAmmo.Patches;

public class LoadMagazineStartPatch : ModulePatch
{
    public static event Action OnLoadingEnd;

    protected override MethodBase GetTargetMethod()
    {
        return typeof(Player.PlayerInventoryController.Class1204).GetMethod(nameof(Player.PlayerInventoryController.Class1204.Start));
    }

    [PatchPostfix]
    protected static async void Postfix(Player.PlayerInventoryController.Class1204 __instance, Task<IResult> __result)
    {
        try
        {
            if (__result != null)
            {
                await __result;
            }
        }
        catch (Exception ex)
        {
            ContinuousLoadAmmo.LogSource?.LogWarning($"ContinuousLoadAmmo: LoadMagazineStartPatch Task falhou/cancelou: {ex.Message}");
        }
        finally
        {
            OnLoadingEnd?.Invoke();
        }
    }
}
