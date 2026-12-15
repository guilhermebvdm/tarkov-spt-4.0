using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Item 040 — Layout Visual Proporcional (Blocos Quadrados/Retangulares) para as 5 Bolsas Médicas:
    /// - Por padrão, GeneratedGridsView empilha todos os GridViews em uma única linha horizontal.
    /// - Este patch agrupa os GridViews das nossas 5 bolsas em colunas verticais organizadas:
    ///     * IFAK    (2x2): [comp_1 (1x2)] | [comp_2 (1x1) / comp_3 (1x1)]
    ///     * AFAK    (3x2): [comp_1 (1x2)] | [comp_2 / comp_3] | [comp_4 / comp_5]
    ///     * CAR     (3x2): [comp_1 (2x1) / comp_2 (2x1)] | [comp_3 (1x1) / comp_4 (1x1)]
    ///     * Salewa  (4x2): [comp_1 (1x2)] | [comp_2 (1x2)] | [comp_3 (1x2)] | [comp_4 / comp_5]
    ///     * Grizzly (4x3): [comp_1 (1x3)] | [comp_2 (1x2) / comp_3 (1x1)] | [comp_4 (1x2) / comp_5 (1x1)] | [comp_6 / comp_7 / comp_8]
    /// </summary>
    internal static class MedkitContainerLayoutHelper
    {
        private const string ColPrefix = "TRL_MedCol_";

        private static readonly Dictionary<string, int[][]> ColumnLayouts = new Dictionary<string, int[][]>(StringComparer.OrdinalIgnoreCase)
        {
            ["67b100d00000000000000011"] = new[] { new[] { 0 }, new[] { 1, 2 } },                               // IFAK (2x2)
            ["67b100d00000000000000012"] = new[] { new[] { 0 }, new[] { 1, 2 }, new[] { 3, 4 } },              // AFAK (3x2)
            ["67b100d00000000000000013"] = new[] { new[] { 0, 1 }, new[] { 2, 3 } },                           // CAR (3x2)
            ["67b100d00000000000000014"] = new[] { new[] { 0 }, new[] { 1 }, new[] { 2 }, new[] { 3, 4 } },    // Salewa (4x2)
            ["67b100d00000000000000015"] = new[] { new[] { 0 }, new[] { 1, 2 }, new[] { 3, 4 }, new[] { 5, 6, 7 } } // Grizzly (4x3)
        };

        internal static void ApplyProportionalLayout(GeneratedGridsView view, CompoundItem compoundItem)
        {
            if (view == null || compoundItem == null) return;
            string tplId = compoundItem.TemplateId.ToString();
            if (!ColumnLayouts.TryGetValue(tplId, out var columns)) return;

            var gridViews = view.GridViews;
            if (gridViews == null || gridViews.Length == 0) return;

            int maxIndex = 0;
            foreach (var col in columns)
            {
                foreach (int idx in col)
                {
                    if (idx > maxIndex) maxIndex = idx;
                }
            }
            if (maxIndex >= gridViews.Length) return;

            var root = view.transform;

            // Remove colunas antigas caso o view tenha sido reutilizado
            for (int i = root.childCount - 1; i >= 0; i--)
            {
                var child = root.GetChild(i);
                if (child != null && child.name.StartsWith(ColPrefix, StringComparison.Ordinal))
                {
                    UnityEngine.Object.Destroy(child.gameObject);
                }
            }

            // Garante espaçamento limpo no HorizontalLayoutGroup da raiz
            var rootHlg = view.GetComponent<HorizontalLayoutGroup>();
            if (rootHlg != null)
            {
                rootHlg.spacing = 4f;
                rootHlg.childAlignment = TextAnchor.UpperLeft;
                rootHlg.childForceExpandWidth = false;
                rootHlg.childForceExpandHeight = false;
            }

            var createdColumns = new List<RectTransform>();

            for (int c = 0; c < columns.Length; c++)
            {
                var colIndices = columns[c];
                if (colIndices.Length == 1)
                {
                    var gv = gridViews[colIndices[0]];
                    if (gv != null)
                    {
                        gv.transform.SetParent(root, false);
                        gv.transform.SetAsLastSibling();
                    }
                    continue;
                }

                var colGo = new GameObject($"{ColPrefix}{c}", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
                colGo.transform.SetParent(root, false);
                colGo.transform.SetAsLastSibling();

                var vlg = colGo.GetComponent<VerticalLayoutGroup>();
                vlg.spacing = 4f;
                vlg.padding = new RectOffset(0, 0, 0, 0);
                vlg.childAlignment = TextAnchor.UpperLeft;
                vlg.childControlWidth = false;
                vlg.childControlHeight = false;
                vlg.childForceExpandWidth = false;
                vlg.childForceExpandHeight = false;

                var csf = colGo.GetComponent<ContentSizeFitter>();
                csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

                foreach (int idx in colIndices)
                {
                    var gv = gridViews[idx];
                    if (gv != null)
                    {
                        gv.transform.SetParent(colGo.transform, false);
                        gv.transform.SetAsLastSibling();
                    }
                }

                createdColumns.Add((RectTransform)colGo.transform);
            }

            // Reconstrói layout em cascata para a janela do container ajustar o tamanho na hora
            Canvas.ForceUpdateCanvases();
            foreach (var colRt in createdColumns)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(colRt);
            }
            if (root is RectTransform rootRt)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(rootRt);
                if (rootRt.parent is RectTransform parentRt)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(parentRt);
                }
            }
        }
    }

    [HarmonyPatch(typeof(GeneratedGridsView), nameof(GeneratedGridsView.Show),
        new[] { typeof(CompoundItem), typeof(ItemContextAbstractClass), typeof(TraderControllerClass), typeof(FilterPanel), typeof(ItemUiContext), typeof(bool) })]
    internal static class MedkitContainerGeneratedGridsLayoutPatch
    {
        [HarmonyPostfix]
        static void Postfix(GeneratedGridsView __instance, CompoundItem compoundItem)
        {
            try
            {
                MedkitContainerLayoutHelper.ApplyProportionalLayout(__instance, compoundItem);
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item040] Erro ao aplicar layout proporcional de container médico: {ex.Message}");
            }
        }
    }
}
