using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Comfort.Common;
using EFT.InventoryLogic;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Item 040 — Rotação do ícone 3D do Estojo Médico CAR (67b100d00000000000000013, 1x2):
    /// - O prefab nativo do CAR foi modelado para 2x1 (horizontal). Como o Estojo CAR é 1x2 (vertical),
    ///   giramos o modelo 3D em -90° no eixo Z da câmera ortográfica de ícones durante GClass904.PoseModelByPivot,
    ///   deixando o próprio CenterByBounds centralizar e dar zoom máximo nos 2 slots verticais.
    /// - Preserva o CAR vanilla (2x1, cameraAspect ~ 2.0f) 100% intacto filtrando por cameraAspect < 0.75f.
    /// - Força 1 regeneração de cache na sessão em GetItemIcon para sobrescrever o ícone antigo em disco.
    /// </summary>
    internal static class CarContainerIconHelper
    {
        internal const string CarContainerTpl = "67b100d00000000000000013";
        internal const string VanillaCarTpl = "590c661e86f7741e566b646a";
        internal const float CarIconRotationZ = 90f;

        private static string _cachedCarPrefabName;
        private static bool _carIconRegeneratedThisSession;

        internal static bool ShouldForceRegenerate(Item item)
        {
            if (item == null || _carIconRegeneratedThisSession) return false;
            if (!string.Equals(item.TemplateId.ToString(), CarContainerTpl, StringComparison.OrdinalIgnoreCase))
                return false;

            _carIconRegeneratedThisSession = true;
            return true;
        }

        internal static bool IsCarContainerVerticalRender(GameObject model, float cameraAspect)
        {
            if (model == null) return false;
            // Estojo CAR é 1x2 (aspect ~ 0.5f); CAR vanilla é 2x1 (aspect ~ 2.0f)
            if (cameraAspect >= 0.75f) return false;

            string targetName = ResolveCarPrefabName();
            if (string.IsNullOrEmpty(targetName)) return false;

            return model.name.IndexOf(targetName, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string ResolveCarPrefabName()
        {
            if (!string.IsNullOrEmpty(_cachedCarPrefabName))
                return _cachedCarPrefabName;

            try
            {
                if (Singleton<ItemFactoryClass>.Instantiated
                    && Singleton<ItemFactoryClass>.Instance.ItemTemplates.TryGetValue(VanillaCarTpl, out var tpl)
                    && tpl?.Prefab != null
                    && !string.IsNullOrEmpty(tpl.Prefab.path))
                {
                    _cachedCarPrefabName = Path.GetFileNameWithoutExtension(tpl.Prefab.path);
                    return _cachedCarPrefabName;
                }
            }
            catch
            {
                // fallback abaixo
            }

            return "car_first_aid";
        }
        private static Type _iconCreatorType;

        internal static Type ResolveItemIconCreatorType()
        {
            if (_iconCreatorType != null) return _iconCreatorType;

            var asm = typeof(PreviewPivot).Assembly;
            foreach (var t in asm.GetTypes())
            {
                if (t == null || !t.IsClass || t.IsAbstract) continue;
                var m1 = t.GetMethod("GetItemIcon", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                var m2 = t.GetMethod("PoseModelByPivot", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                if (m1 != null && m2 != null)
                {
                    _iconCreatorType = t;
                    return _iconCreatorType;
                }
            }
            return null;
        }
    }

    [HarmonyPatch]
    internal static class CarContainerIconForceRegenPatch
    {
        [HarmonyTargetMethod]
        static MethodBase TargetMethod()
        {
            var t = CarContainerIconHelper.ResolveItemIconCreatorType();
            return t?.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .FirstOrDefault(m => m.Name == "GetItemIcon"
                    && m.GetParameters().Any(p => p.ParameterType == typeof(Item))
                    && m.GetParameters().Any(p => p.Name == "forcedGeneration"));
        }

        [HarmonyPrefix]
        static void Prefix(Item item, ref bool forcedGeneration)
        {
            if (CarContainerIconHelper.ShouldForceRegenerate(item))
            {
                forcedGeneration = true;
            }
        }
    }

    [HarmonyPatch]
    internal static class CarContainerIconRotatePatch
    {
        [HarmonyTargetMethod]
        static MethodBase TargetMethod()
        {
            var t = CarContainerIconHelper.ResolveItemIconCreatorType();
            return t?.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .FirstOrDefault(m => m.Name == "PoseModelByPivot"
                    && m.GetParameters().Length >= 4
                    && m.GetParameters()[0].ParameterType == typeof(GameObject));
        }

        [HarmonyPrefix]
        static void Prefix(
            GameObject model,
            float cameraAspect,
            PreviewPivot.IconSettings settings,
            out Quaternion? __state)
        {
            __state = null;
            if (settings == null) return;
            if (!CarContainerIconHelper.IsCarContainerVerticalRender(model, cameraAspect)) return;

            __state = settings.rotation;
            // Gira -90° no plano da câmera ortográfica (eixo Z) antes de CenterByBounds calcular o enquadramento
            settings.rotation = Quaternion.Euler(0f, 0f, CarContainerIconHelper.CarIconRotationZ) * settings.rotation;
        }

        [HarmonyPostfix]
        static void Postfix(
            PreviewPivot.IconSettings settings,
            Quaternion? __state)
        {
            if (settings == null || !__state.HasValue) return;

            // Restaura a rotação original no IconSettings para não acumular rotação em prefabs reutilizados do pool
            settings.rotation = __state.Value;
        }
    }
}
