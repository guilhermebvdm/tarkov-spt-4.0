using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using Fika.Core.Main.Utils;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace Fika.Core.Main.Patches.InventoryPatches;

/// <summary>
/// INVESTIGAÇÃO-TEMP (carregador travado pra sempre pra um segundo jogador num corpo
/// compartilhado) — log sem gate de #if DEBUG, de propósito: builds Release não compilam blocos
/// DEBUG, e é exatamente nesse build que a raid real acontece. Patcheia o método BASE
/// (TraderControllerClass.CheckItemAction, não-virtual na prática de despacho por reflexão —
/// Harmony intercepta a implementação real que RODA para cada instância, incluindo
/// BotInventoryController e qualquer subclasse que caia na base por não sobrescrever o método),
/// então cobre casos que o log já existente em ObservedInventoryController.CheckItemAction (que só
/// cobre esse ÚNICO override) não alcança. Convive sem conflito com o patch equivalente do UIFixes
/// (FikaActiveWeaponMagSwapPatch, mods/UIFixes/modded/src/Patches/SwapPatches.cs) — Harmony aceita
/// múltiplos Postfix no mesmo alvo; este aqui só loga, nunca muda __result.
/// Log gated por FikaPlugin.Instance.Settings.LogInventoryLockLifecycle (default false — ver
/// 023-item-travado-permanente-corpo-compartilhado-06-fix-06.md). Remover junto com os outros logs
/// [INVESTIGAÇÃO-UNLOAD] quando a causa raiz for confirmada ou descartada (ver
/// mods/FIKA/memory/sessions.md, pendência P-14.1).
/// </summary>
public class CheckItemActionDiagnosticsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TraderControllerClass), nameof(TraderControllerClass.CheckItemAction));
    }

    [PatchPostfix]
    public static void Postfix(TraderControllerClass __instance, Item item, ItemAddress location, ref GStruct155 __result)
    {
        if (!__result.Failed || !FikaPlugin.Instance.Settings.LogInventoryLockLifecycle.Value)
        {
            return;
        }

        FikaGlobals.LogWarning($"[INVESTIGAÇÃO-UNLOAD] TraderControllerClass.CheckItemAction (base) bloqueou {item?.Id} ({item?.GetType().Name}) - " +
            $"erro={__result.Error?.GetType().Name} controller={__instance?.GetType().Name}#{__instance?.GetHashCode()} " +
            $"location={location?.Container?.ID}");
    }
}
