using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Item 036 (Fase D) — UX de inventário do torniquete aplicado ("Em uso"):
    /// - Background vermelho sólido em ColorPanel (GridItemView e barra 4-0), sem piscar e sem alterar opacidade (alpha = 1f);
    /// - Duplo clique no torniquete travado remove o torniquete diretamente (livre continua aplicando normalmente);
    /// - Clique direito (menu de contexto) substitui o rótulo "Usar" por "Remover torniquete" e executa a remoção.
    ///
    /// 100% gateado por True Bypass (TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive).
    /// </summary>
    internal static class TourniquetInventoryUIHelper
    {
        // Vermelho sólido dedicado apenas ao ColorPanel de fundo (sem alterar MainImage nem piscar)
        internal static readonly Color ActiveTourniquetBackgroundColor = new Color32(180, 26, 26, 225);

        private static readonly FieldInfo _fiColorPanel = AccessTools.Field(typeof(ItemView), "ColorPanel");
        private static readonly FieldInfo _fiMainImage = AccessTools.Field(typeof(ItemView), "MainImage");
        private static readonly FieldInfo _fiCanvasGroup = AccessTools.Field(typeof(ItemView), "CanvasGroup");

        internal static void ApplyVisualState(ItemView view)
        {
            if (view == null || view.Item == null) return;
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
            if (!TourniquetManager.IsItemInUse(view.Item)) return;

            var colorPanel = _fiColorPanel?.GetValue(view) as Image;
            if (colorPanel != null)
            {
                colorPanel.color = ActiveTourniquetBackgroundColor;
            }

            var mainImage = _fiMainImage?.GetValue(view) as Image;
            if (mainImage != null)
            {
                mainImage.color = Color.white;
            }

            EnforceOpaqueCanvasGroup(view);
        }

        internal static void EnforceOpaqueCanvasGroup(ItemView view)
        {
            if (view == null || view.Item == null) return;
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
            if (!TourniquetManager.IsItemInUse(view.Item)) return;
            if (view.IsFilteredOut != null && view.IsFilteredOut.Value) return;

            var cg = _fiCanvasGroup?.GetValue(view) as CanvasGroup;
            if (cg != null && cg.alpha < 0.99f)
            {
                cg.alpha = 1f;
            }
        }
    }

    [HarmonyPatch(typeof(ItemView), nameof(ItemView.Init))]
    internal static class TourniquetItemViewInitPatch
    {
        [HarmonyPostfix]
        static void Postfix(ItemView __instance)
        {
            if (__instance == null || __instance.Item == null) return;
            if (RealisticBleedingPatches.IsTourniquetItem(__instance.Item))
            {
                TourniquetManager.RegisterTrackedItemView(__instance);
                TourniquetInventoryUIHelper.ApplyVisualState(__instance);
            }
        }
    }

    [HarmonyPatch(typeof(ItemView), nameof(ItemView.Kill))]
    internal static class TourniquetItemViewKillPatch
    {
        [HarmonyPostfix]
        static void Postfix(ItemView __instance)
        {
            if (__instance != null)
            {
                TourniquetManager.UnregisterTrackedItemView(__instance);
            }
        }
    }

    [HarmonyPatch(typeof(ItemView), nameof(ItemView.UpdateColor))]
    internal static class TourniquetItemViewColorPatch
    {
        [HarmonyPostfix]
        static void Postfix(ItemView __instance)
        {
            TourniquetInventoryUIHelper.ApplyVisualState(__instance);
        }
    }

    [HarmonyPatch(typeof(ItemView), nameof(ItemView.UpdateRemoveError))]
    internal static class TourniquetItemViewRemoveErrorPatch
    {
        [HarmonyPostfix]
        static void Postfix(ItemView __instance)
        {
            TourniquetInventoryUIHelper.EnforceOpaqueCanvasGroup(__instance);
        }
    }

    /// <summary>
    /// Garante que o binding reativo ItemView.Transparency -> CanvasGroup.alpha (Class3354.method_2)
    /// não reduza a opacidade para 0.6f devido a RemoveError enquanto o torniquete estiver aplicado.
    /// </summary>
    [HarmonyPatch]
    internal static class TourniquetItemViewTransparencyBindPatch
    {
        private static readonly System.Type _innerType = AccessTools.Inner(typeof(ItemView), "Class3354");
        private static readonly FieldInfo _fiItemView = _innerType != null ? AccessTools.Field(_innerType, "itemView_0") : null;

        static bool Prepare() => TargetMethod() != null;

        static MethodBase TargetMethod()
        {
            return _innerType != null ? AccessTools.DeclaredMethod(_innerType, "method_2", new[] { typeof(float) }) : null;
        }

        [HarmonyPrefix]
        static void Prefix(object __instance, ref float transparency)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
            if (__instance == null || _fiItemView == null) return;

            var view = _fiItemView.GetValue(__instance) as ItemView;
            if (view == null || view.Item == null) return;
            if (!TourniquetManager.IsItemInUse(view.Item)) return;
            if (view.IsFilteredOut != null && view.IsFilteredOut.Value) return;

            transparency = 1f;
        }
    }

    /// <summary>
    /// Libera IHealthController.HasPartsToApply(item) APENAS para o torniquete em uso no MainPlayer em raid,
    /// permitindo que tanto o menu direito ("Remover torniquete") quanto o duplo clique cheguem a ExecuteInteractionInternal.
    /// CanApplyItem (method_7) continua retornando false para impedir re-aplicação ou consumo via atalho.
    /// </summary>
    [HarmonyPatch]
    internal static class TourniquetHasPartsToApplyPatch
    {
        static bool Prepare() => TargetMethod() != null;

        static MethodBase TargetMethod()
        {
            var baseType = typeof(ActiveHealthController).BaseType;
            return baseType != null ? AccessTools.Method(baseType, "HasPartsToApply", new[] { typeof(Item) }) : null;
        }

        [HarmonyPostfix]
        static void Postfix(object __instance, Item item, ref IResult __result)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
            if (__result != null && __result.Succeed) return;
            if (item == null || !RealisticBleedingPatches.IsTourniquetItem(item)) return;
            if (!TourniquetManager.IsItemInUse(item)) return;

            var player = TourniquetManager.ResolvePlayerByHealthController(__instance as IHealthController);
            if (player == null || !player.IsYourPlayer || player.IsAI) return;
            if (player.HealthController == null || !player.HealthController.IsAlive) return;

            if (TourniquetManager.TryGetAppliedBodyPartByItem(player.ProfileId, item, out _))
            {
                __result = SuccessfulResult.New;
            }
        }
    }

    /// <summary>
    /// Intercepta EItemInfoButton.Use (acionado tanto pelo duplo clique quanto pelo clique no menu direito)
    /// quando o torniquete já está aplicado no membro → executa TourniquetManager.Remove() diretamente.
    /// Torniquete livre segue o fluxo normal do vanilla para aplicar.
    /// </summary>
    [HarmonyPatch(typeof(ContextInteractionsAbstractClass), nameof(ContextInteractionsAbstractClass.ExecuteInteractionInternal), new[] { typeof(EItemInfoButton) })]
    internal static class TourniquetContextExecutePatch
    {
        [HarmonyPrefix]
        static bool Prefix(ContextInteractionsAbstractClass __instance, EItemInfoButton interaction)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return true;
            if (interaction != EItemInfoButton.Use) return true;

            var item = __instance?.Item_0;
            if (item == null || !RealisticBleedingPatches.IsTourniquetItem(item)) return true;

            var main = Singleton<GameWorld>.Instance?.MainPlayer;
            if (main == null || main.IsAI || main.HealthController == null || !main.HealthController.IsAlive) return true;

            if (TourniquetManager.TryGetAppliedBodyPartByItem(main.ProfileId, item, out var appliedPart))
            {
                TourniquetManager.BeginAnimatedRemove(main, appliedPart);
                return false;
            }

            return true;
        }
    }

    /// <summary>
    /// Troca o texto do botão "Usar" para "Remover torniquete" (localized via MedicLocale)
    /// no menu de contexto de um torniquete atualmente em uso.
    /// </summary>
    [HarmonyPatch]
    internal static class TourniquetContextCaptionPatch
    {
        static bool Prepare() => TargetMethod() != null;

        static MethodBase TargetMethod()
        {
            var m = AccessTools.Method(typeof(InteractionButtonsContainer), "method_2");
            return m != null ? m.MakeGenericMethod(typeof(EItemInfoButton)) : null;
        }

        [HarmonyPrefix]
        static void Prefix(EItemInfoButton interaction, ItemInfoInteractionsAbstractClass<EItemInfoButton> contextInteractions, ref string caption)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
            if (interaction != EItemInfoButton.Use) return;

            if (contextInteractions is ContextInteractionsAbstractClass ctx && ctx.Item_0 != null
                && RealisticBleedingPatches.IsTourniquetItem(ctx.Item_0)
                && TourniquetManager.IsItemInUse(ctx.Item_0))
            {
                caption = MedicLocale.Get(MedicTextId.ContextRemoveTourniquet);
            }
        }
    }
}
