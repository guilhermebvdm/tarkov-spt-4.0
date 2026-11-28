using System;
using System.Reflection;
using System.Text;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;
using UnityEngine;

namespace UIFixes;

// Temporary tracing to find WHY HandbookFilterPanel reaches PreInit without having run Awake.
// Logs only; changes no behavior.
public static class TraderFilterPanelTracePatches
{
    private const int MaxCloseReports = 10;
    private static int CloseReports = 0;

    public static void Enable()
    {
        new AwakeTracePatch().Enable();
        new CloseBeforeAwakeTracePatch().Enable();
    }

    public static bool IsInitialized(HandbookFilterPanel panel)
    {
        return Traverse.Create(panel).Field("handbookClass").GetValue() != null;
    }

    // Panel id plus the activeSelf flag of the panel and every parent ("-" means inactive).
    public static string Describe(HandbookFilterPanel panel)
    {
        var sb = new StringBuilder();
        sb.Append($"panel#{panel.GetInstanceID()} activeInHierarchy={panel.gameObject.activeInHierarchy} path=");
        for (Transform t = panel.transform; t != null; t = t.parent)
        {
            sb.Append($"{(t.gameObject.activeSelf ? "+" : "-")}{t.name} < ");
        }

        return sb.ToString();
    }

    public class AwakeTracePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(HandbookFilterPanel), nameof(HandbookFilterPanel.Awake));
        }

        [PatchFinalizer]
        public static Exception Finalizer(Exception __exception, HandbookFilterPanel __instance)
        {
            string result = __exception == null ? "ok" : $"THREW {__exception}";
            Logger.LogInfo($"[FilterPanelTrace] Awake {result} | initialized={IsInitialized(__instance)} | {Describe(__instance)}");
            return __exception;
        }
    }

    public class CloseBeforeAwakeTracePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(HandbookFilterPanel), nameof(HandbookFilterPanel.Close));
        }

        [PatchPrefix]
        public static void Prefix(HandbookFilterPanel __instance)
        {
            if (CloseReports >= MaxCloseReports || IsInitialized(__instance))
            {
                return;
            }

            CloseReports++;
            Logger.LogInfo($"[FilterPanelTrace] Close before Awake ({CloseReports}/{MaxCloseReports}) | {Describe(__instance)}\n{Environment.StackTrace}");
        }
    }
}
