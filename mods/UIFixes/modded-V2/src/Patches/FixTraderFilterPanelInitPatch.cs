using System;
using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace UIFixes;

// Fixes the "black trader window" bug, seen after a raid.
// TradingGridView.Show calls HandbookFilterPanel.PreInit before the panel's Show, and PreInit needs
// handbookClass, which only Awake sets. If Awake has not run yet, RegisterItem throws, Show is never
// reached and the trader grid stays black. Running Awake here is safe: it returns early once the
// filter tabs exist, so a later call by Unity or by Show does nothing.
public class FixTraderFilterPanelInitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(typeof(HandbookFilterPanel), nameof(HandbookFilterPanel.PreInit));
    }

    [PatchPrefix]
    public static void Prefix(HandbookFilterPanel __instance)
    {
        if (Traverse.Create(__instance).Field("handbookClass").GetValue() != null)
        {
            return;
        }

        try
        {
            Logger.LogInfo($"[FilterPanelTrace] PreInit before Awake | {TraderFilterPanelTracePatches.Describe(__instance)}");
            __instance.Awake();
            Logger.LogWarning("[FixTraderFilterPanelInit] filter panel was not initialized before PreInit; ran Awake");
        }
        catch (Exception e)
        {
            Logger.LogError($"[FixTraderFilterPanelInit] Awake failed: {e}");
        }
    }
}
