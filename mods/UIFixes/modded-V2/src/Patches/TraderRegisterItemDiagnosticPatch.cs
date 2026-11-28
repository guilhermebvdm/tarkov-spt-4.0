using System;
using System.Reflection;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace UIFixes;

// Diagnostic only. Does not change behavior: the original exception is rethrown unchanged.
// When HandbookFilterPanel.RegisterItem throws (the sporadic "black trader window" bug),
// logs which of its inputs was null at that moment, so the cause can be identified.
public class TraderRegisterItemDiagnosticPatch : ModulePatch
{
    private const string BarterCategoryId = "5b47574386f77428ca22b33e";
    private const int MaxReports = 5;
    private static int Reports = 0;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(typeof(HandbookFilterPanel), nameof(HandbookFilterPanel.RegisterItem));
    }

    [PatchFinalizer]
    public static Exception Finalizer(Exception __exception, HandbookFilterPanel __instance, Item item)
    {
        if (__exception == null || Reports >= MaxReports)
        {
            return __exception;
        }

        Reports++;

        try
        {
            var traverse = Traverse.Create(__instance);
            var cachedHandbook = traverse.Field("handbookClass").GetValue<HandbookClass>();
            var assortment = traverse.Field("traderAssortmentControllerClass").GetValue<TraderAssortmentControllerClass>();
            var currentHandbook = Singleton<HandbookClass>.Instantiated ? Singleton<HandbookClass>.Instance : null;
            var filterTabs = traverse.Field("_filterTabs").GetValue<object[]>();

            string itemInfo = item == null ? "NULL" : $"{item.TemplateId} ({item.LocalizedShortName()})";

            string barterNode = "n/a";
            string itemNode = "n/a";
            if (cachedHandbook?.StructuredItems != null)
            {
                barterNode = cachedHandbook[BarterCategoryId] == null ? "NULL" : "ok";
                if (item != null)
                {
                    var node = cachedHandbook[item.TemplateId];
                    itemNode = node == null ? "NULL (item not in handbook)" : "ok";
                }
            }

            string scheme = "n/a";
            if (assortment != null && item != null)
            {
                try
                {
                    var s = assortment.GetSchemeForItem(item) ?? assortment.GetSchemeForClone(item);
                    scheme = s == null ? "NULL" : "ok";
                }
                catch (Exception e)
                {
                    scheme = "threw " + e.GetType().Name;
                }
            }

            Logger.LogError(
                $"[TraderRegisterItemDiagnostic] RegisterItem threw {__exception.GetType().Name} ({Reports}/{MaxReports}) | " +
                $"panel.handbookClass={(cachedHandbook == null ? "NULL" : "set")} | " +
                $"handbookClass.StructuredItems={(cachedHandbook?.StructuredItems == null ? "NULL" : "set")} | " +
                $"Singleton<HandbookClass>={(currentHandbook == null ? "NULL" : "set")} | " +
                $"cached==current={ReferenceEquals(cachedHandbook, currentHandbook)} | " +
                $"panel.traderAssortmentControllerClass={(assortment == null ? "NULL" : "set")} | " +
                $"panel._filterTabs.Length={(filterTabs == null ? "NULL" : filterTabs.Length.ToString())} | " +
                $"item={itemInfo} | barterCategoryNode={barterNode} | itemHandbookNode={itemNode} | scheme={scheme}");
        }
        catch (Exception e)
        {
            Logger.LogError($"[TraderRegisterItemDiagnostic] diagnostic itself failed: {e.Message}");
        }

        return __exception;
    }
}
