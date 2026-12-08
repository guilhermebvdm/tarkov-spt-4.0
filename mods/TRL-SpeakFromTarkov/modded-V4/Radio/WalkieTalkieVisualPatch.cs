using System;
using System.Reflection;
using EFT;
using EFT.UI.WeaponModding;
using HarmonyLib;
using SPT.Reflection.Patching;
using UnityEngine;

namespace TRL_SpeakFromTarkov.Radio
{
    /// <summary>
    /// Injeta o componente PreviewPivot no prefab do R-12 Walkie-Talkie ao sair do PoolManagerClass
    /// (cobrindo ícone 2D via CreateCleanLootPrefabAsync, tela de Inspecionar via CreateCleanLootPrefab
    /// e instâncias via CreateFromPool). Usa PreviewPivot.Icon.rotation = (0, 180, 0) para abrir de frente
    /// tanto no ícone quanto no Inspecionar sem alterar a hierarquia de filhos no pool.
    /// ref: 006-walkie-talkie-radio-hideout-02-spec-tech.md (PA-01-02, PA-01-03)
    /// </summary>
    internal class WalkieTalkiePreviewPivotPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // Resolução por assinatura única (ResourceKey, PoolManagerClass.PoolsCategory) -> GameObject
            // (PoolManagerClass.cs:866, método ofuscado method_2 — imune a renomeação, AP-03).
            foreach (var m in typeof(PoolManagerClass).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                if (m.ReturnType != typeof(GameObject)) continue;
                var p = m.GetParameters();
                if (p.Length == 2
                    && p[0].ParameterType == typeof(ResourceKey)
                    && p[1].ParameterType == typeof(PoolManagerClass.PoolsCategory))
                {
                    return m;
                }
            }

            throw new MissingMethodException(
                "Não foi possível localizar PoolManagerClass.<method>(ResourceKey, PoolsCategory) -> GameObject.");
        }

        [PatchPostfix]
        static void Postfix(ResourceKey resourceKey, ref GameObject __result)
        {
            try
            {
                if (__result == null || resourceKey == null || string.IsNullOrEmpty(resourceKey.path))
                    return;

                if (!string.Equals(resourceKey.path, RadioEquipmentManager.WalkieTalkieBundlePath, StringComparison.OrdinalIgnoreCase))
                    return;

                // PA-01-03: saída rápida zero-alloc quando o objeto é reutilizado do pool
                if (__result.TryGetComponent<PreviewPivot>(out _))
                    return;

                EnsurePreviewPivot(__result);
            }
            catch (Exception ex)
            {
                Network.SftNetwork.LogErrorThrottled("Erro no WalkieTalkiePreviewPivotPatch", ex);
            }
        }

        internal static void EnsurePreviewPivot(GameObject go)
        {
            if (go == null || go.TryGetComponent<PreviewPivot>(out _)) return;

            var pivot = go.AddComponent<PreviewPivot>();
            pivot.pivotPosition = Vector3.zero;
            pivot.pivotRotation = Quaternion.identity;
            pivot.scale = Vector3.one;
            pivot.SpawnPosition = Vector3.zero;
            pivot.Icon = new PreviewPivot.IconSettings
            {
                position = Vector3.zero,
                hasOffset = false,
                // Orienta 180° de frente + 15° lateral (Y=195) + 15° diagonal (Z=+15), 0° vertical (X=0)
                rotation = Quaternion.Euler(0f, 195f, 15f),
                boundsScale = 0.92f,
                perspective = 15f,
                orthographic = false,
                orthographicSize = 10f
            };

            // PA-01-02: centraliza pivotPosition pelo bounds geométrico do modelo (PreviewPivot.cs:48-51)
            bool wasActive = go.activeSelf;
            if (!wasActive) go.SetActive(true);
            try
            {
                var bounds = WeaponPreview.GetBounds(go);
                if (bounds.size != Vector3.zero)
                {
                    pivot.pivotPosition = go.transform.InverseTransformPoint(bounds.center);
                }
            }
            finally
            {
                if (!wasActive) go.SetActive(false);
            }
        }
    }
}
