using System;
using System.Collections.Generic;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Seleciona deterministicamente a variante de animação (bandagem, seringa ou blister)
    /// dos medkits com múltiplas variantes (Salewa, IFAK, IFAK Sanitar, Car First Aid Kit e Grizzly)
    /// conforme o ferimento ou contexto real tratado no membro-alvo, substituindo o sorteio aleatório do vanilla.
    /// </summary>
    internal static class MedkitSemanticVariantDriver
    {
        private readonly struct MedkitVariantProfile
        {
            public readonly int BandageVariant;
            public readonly int SyringeVariant;
            public readonly int BlisterVariant;
            public readonly string Label;

            public MedkitVariantProfile(int bandageVariant, int syringeVariant, int blisterVariant, string label)
            {
                BandageVariant = bandageVariant;
                SyringeVariant = syringeVariant;
                BlisterVariant = blisterVariant;
                Label = label;
            }
        }

        // Mapeamento validado diretamente nos AnimatorControllers dos bundles em assets/content/weapons/usable_items:
        // - Salewa / IFAK: 0 = curativo/bandagem, 1 = seringa
        // - Car First Aid (automedkit): 0 = curativo/bandagem, 1 = seringa, 2 = blister/comprimidos
        // - Grizzly: 0 = seringa dupla, 1 = curativo/bandagem (índices invertidos no bundle)
        private static readonly Dictionary<string, MedkitVariantProfile> _profiles =
            new Dictionary<string, MedkitVariantProfile>(StringComparer.OrdinalIgnoreCase)
            {
                { "544fb45d4bdc2dee738b4568", new MedkitVariantProfile(0, 1, -1, "Salewa") },
                { "590c678286f77426c9660122", new MedkitVariantProfile(0, 1, -1, "IFAK") },
                { "5e99711486f7744bfc4af328", new MedkitVariantProfile(0, 1, -1, "IFAK-Sanitar") },
                { "590c661e86f7741e566b646a", new MedkitVariantProfile(0, 1, 2, "CarKit") },
                { "590c657e86f77412b013051d", new MedkitVariantProfile(1, 0, -1, "Grizzly") },
            };

        private static readonly Type _heavyBleedType = typeof(ActiveHealthController).GetNestedType("HeavyBleeding", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _lightBleedType = typeof(ActiveHealthController).GetNestedType("LightBleeding", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _fractureType = typeof(ActiveHealthController).GetNestedType("Fracture", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _painType = typeof(ActiveHealthController).GetNestedType("Pain", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _contusionType = typeof(ActiveHealthController).GetNestedType("Contusion", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _tremorType = typeof(ActiveHealthController).GetNestedType("Tremor", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _intoxicationType = typeof(ActiveHealthController).GetNestedType("Intoxication", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _radExposureType = typeof(ActiveHealthController).GetNestedType("RadExposure", BindingFlags.NonPublic | BindingFlags.Public);

        private static readonly FieldInfo _fiFirearmsAnimator =
            AccessTools.Field(typeof(Player.MedsController), "firearmsAnimator_0")
            ?? AccessTools.Field(typeof(Player.MedsController), "_firearmsAnimator");

        private static readonly FieldInfo _fiControllerPlayer =
            AccessTools.Field(typeof(Player.ItemHandsController), "_player");

        private static Player _lastResolvedPlayer;
        private static Item _lastResolvedItem;
        private static EBodyPart _lastResolvedBodyPart = EBodyPart.Common;
        private static float _lastResolvedTime;

        private static Player.MedsController _lastController;
        private static int _lastControllerVariant = -1;
        private static float _lastSalewaRecoveryTime;

        private const string SalewaTemplateId = "544fb45d4bdc2dee738b4568";
        private static readonly int _hashUseToOutSyringe = Animator.StringToHash("Hands.USE TO OUT S");
        private static readonly int _hashUseToOutSyringeShort = Animator.StringToHash("USE TO OUT S");
        private static readonly int _hashOutToUseSyringe = Animator.StringToHash("Hands.OUT TO USE S");
        private static readonly int _hashOutToUseSyringeShort = Animator.StringToHash("OUT TO USE S");

        internal static void RecordResolvedTarget(Player player, Item item, EBodyPart bodyPart)
        {
            if (player == null || item == null) return;
            _lastResolvedPlayer = player;
            _lastResolvedItem = item;
            _lastResolvedBodyPart = bodyPart;
            _lastResolvedTime = Time.time;
        }

        internal static EBodyPart ResolveTargetBodyPart(Player player, Item item, Queue<EBodyPart> queue)
        {
            if (_lastResolvedPlayer != null
                && ReferenceEquals(_lastResolvedPlayer, player)
                && ReferenceEquals(_lastResolvedItem, item)
                && (Time.time - _lastResolvedTime) <= 1.0f
                && _lastResolvedBodyPart != EBodyPart.Common)
            {
                return _lastResolvedBodyPart;
            }

            if (queue != null && queue.Count > 0)
            {
                return queue.Peek();
            }

            return EBodyPart.Common;
        }

        internal static bool TrySelectVariant(ActiveHealthController hc, Item item, EBodyPart targetPart, out int variant, out string kindLabel)
        {
            variant = 0;
            kindLabel = string.Empty;

            if (!TRLImmersiveCombatMedicinePlugin.IsSemanticMedkitVariantsActive) return false;
            if (hc == null || !(item is MedKitItemClass)) return false;
            if (!_profiles.TryGetValue(item.TemplateId, out var profile)) return false;

            // Se RealisticBleeding + troca de prefab para CALOK-B estão ativos em HeavyBleeding,
            // o prefab já foi substituído pelo hemostático (não interferir com AnimationVariant).
            if (TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive
                && TRLImmersiveCombatMedicinePlugin.ConfigMedkitSwapPrefabEnabled != null
                && TRLImmersiveCombatMedicinePlugin.ConfigMedkitSwapPrefabEnabled.Value
                && targetPart != EBodyPart.Common
                && RealisticBleedingPatches.IsMedkitQualifyingForHeavyBleed(hc, item, targetPart))
            {
                return false;
            }

            var medKit = item.GetItemComponent<MedKitComponent>();
            var healthEffects = item.GetItemComponent<HealthEffectsComponent>();
            float hpRes = medKit != null ? medKit.HpResource : 0f;

            // 1. Sangramento leve/pesado tratável ou fratura (Grizzly) -> Bandagem / Curativo
            if (targetPart != EBodyPart.Common && profile.BandageVariant >= 0)
            {
                if (CanTreatEffect(hc, healthEffects, hpRes, targetPart, _lightBleedType, EDamageEffectType.LightBleeding))
                {
                    variant = profile.BandageVariant;
                    kindLabel = "bandagem (sangramento leve)";
                    return true;
                }

                if (CanTreatEffect(hc, healthEffects, hpRes, targetPart, _heavyBleedType, EDamageEffectType.HeavyBleeding))
                {
                    variant = profile.BandageVariant;
                    kindLabel = "bandagem (sangramento pesado)";
                    return true;
                }

                if (CanTreatEffect(hc, healthEffects, hpRes, targetPart, _fractureType, EDamageEffectType.Fracture))
                {
                    variant = profile.BandageVariant;
                    kindLabel = "bandagem (fratura)";
                    return true;
                }
            }

            // 2. Comprimidos / Blister (exclusivo do Car First Aid Kit) quando há dor, contusão, tremor,
            //    intoxicação ou aplicação na cabeça/estômago sem sangramento ativo
            if (profile.BlisterVariant >= 0 && ShouldUseBlisterVariant(hc, targetPart))
            {
                variant = profile.BlisterVariant;
                kindLabel = "blister/comprimidos";
                return true;
            }

            // 3. Cura pura de HP (braços, pernas, tórax) -> Seringa
            if (profile.SyringeVariant >= 0)
            {
                variant = profile.SyringeVariant;
                kindLabel = "seringa";
                return true;
            }

            return false;
        }

        internal static void ApplyToController(Player.MedsController meds, int variant, string kindLabel)
        {
            if (meds == null) return;
            SetControllerVariant(meds, variant);

            _lastController = meds;
            _lastControllerVariant = variant;

            if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs != null
                && TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo(
                    $"[AnimSemantica] {meds.Item?.ShortName.Localized()} -> variant={variant} ({kindLabel}).");
            }
        }

        internal static void ApplyLockedVariantIfPresent(Player.MedsController meds)
        {
            if (meds != null && ReferenceEquals(meds, _lastController) && _lastControllerVariant >= 0)
            {
                SetControllerVariant(meds, _lastControllerVariant);
            }
        }

        private static void SetControllerVariant(Player.MedsController meds, int variant)
        {
            meds._animationVariant = variant;
            var anim = _fiFirearmsAnimator?.GetValue(meds) as FirearmsAnimator;
            anim?.SetAnimationVariant(variant);
        }

        internal static Player ResolveMedsOwner(Player.MedsController meds)
        {
            if (meds == null) return null;
            return _fiControllerPlayer?.GetValue(meds) as Player;
        }

        internal static void Tick(float now, Player localPlayer)
        {
            // Bug nativo do bundle do Salewa (item_meds_salewa_container.bundle):
            // No estado "USE TO OUT S" (seringa), ambas as transições NextLimb checam AnimationVariant == 0 em vez de 1.
            // Ao curar múltiplos membros seguidos com seringa, a animação chegava em WeapOut e guardava o Salewa após o 1º membro
            // enquanto os demais membros continuavam curando invisivelmente em segundo plano.
            if (TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled == null || !TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value) return;
            if (localPlayer == null || localPlayer.IsAI || MedicHealPatch.BandAidHealActive) return;
            if ((now - _lastSalewaRecoveryTime) < 0.25f) return;

            var meds = localPlayer.HandsController as Player.MedsController;
            if (meds == null || meds.Destroyed || meds.Item == null) return;
            bool isSalewaOrBloodBag = string.Equals(meds.Item.TemplateId, SalewaTemplateId, StringComparison.OrdinalIgnoreCase)
                || BloodBagVisualCore.IsBloodBag(meds.Item);
            if (!isSalewaOrBloodBag) return;
            if (meds._animationVariant != 1) return;

            var firearmsAnim = _fiFirearmsAnimator?.GetValue(meds) as FirearmsAnimator;
            var unityAnim = meds.ControllerGameObject != null
                ? meds.ControllerGameObject.GetComponentInChildren<Animator>()
                : null;
            if (firearmsAnim == null || unityAnim == null || unityAnim.IsInTransition(1)) return;

            if (!unityAnim.GetBool(WeaponAnimationSpeedControllerClass.BOOL_NEXT_LIMB)) return;

            AnimatorStateInfo st = unityAnim.GetCurrentAnimatorStateInfo(1);
            if ((st.fullPathHash != _hashUseToOutSyringe && st.shortNameHash != _hashUseToOutSyringeShort) || st.normalizedTime < 0.55f)
                return;

            int targetHash = unityAnim.HasState(1, _hashOutToUseSyringe)
                ? _hashOutToUseSyringe
                : _hashOutToUseSyringeShort;
            if (!unityAnim.HasState(1, targetHash)) return;

            _lastSalewaRecoveryTime = now;
            unityAnim.CrossFadeInFixedTime(targetHash, 0.12f, 1, 0f);
            firearmsAnim.SetActiveParam(active: true, resetLeftHand: false);
            firearmsAnim.SetNextLimb(value: false);

            if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs != null
                && TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo(
                    "[AnimSemantica] Salewa USE TO OUT S -> OUT TO USE S (continuação NextLimb da seringa).");
            }
        }

        internal static void Reset()
        {
            _lastResolvedPlayer = null;
            _lastResolvedItem = null;
            _lastResolvedBodyPart = EBodyPart.Common;
            _lastResolvedTime = 0f;
            _lastController = null;
            _lastControllerVariant = -1;
            _lastSalewaRecoveryTime = 0f;
        }

        private static bool CanTreatEffect(
            ActiveHealthController hc,
            HealthEffectsComponent healthEffects,
            float hpResource,
            EBodyPart part,
            Type effectType,
            EDamageEffectType damageType)
        {
            if (!RealisticBleedingPatches.HasEffectOfType(hc, part, effectType)) return false;
            if (healthEffects == null || healthEffects.DamageEffects == null) return false;
            if (!healthEffects.DamageEffects.TryGetValue(damageType, out var effectDesc)) return false;
            return hpResource >= effectDesc.Cost;
        }

        private static bool ShouldUseBlisterVariant(ActiveHealthController hc, EBodyPart targetPart)
        {
            if (targetPart == EBodyPart.Head || targetPart == EBodyPart.Stomach)
                return true;

            if (RealisticBleedingPatches.HasEffectOfType(hc, EBodyPart.Head, _painType)
                || RealisticBleedingPatches.HasEffectOfType(hc, EBodyPart.Head, _contusionType)
                || RealisticBleedingPatches.HasEffectOfType(hc, EBodyPart.Stomach, _intoxicationType)
                || RealisticBleedingPatches.HasEffectOfType(hc, EBodyPart.Stomach, _radExposureType))
            {
                return true;
            }

            if (targetPart != EBodyPart.Common
                && (RealisticBleedingPatches.HasEffectOfType(hc, targetPart, _painType)
                    || RealisticBleedingPatches.HasEffectOfType(hc, targetPart, _tremorType)))
            {
                return true;
            }

            return false;
        }
    }

    [HarmonyPatch(typeof(ActiveHealthController), nameof(ActiveHealthController.DoMedEffect))]
    internal static class MedkitSemanticTargetRecorderPatch
    {
        [HarmonyPostfix]
        static void Postfix(ActiveHealthController __instance, Item item, IEffect __result)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsSemanticMedkitVariantsActive) return;
            if (MedicHealPatch.BandAidHealActive) return;
            if (!(__result is ActiveHealthController.GClass3008 medEff) || item == null) return;

            var player = TourniquetManager.ResolvePlayerByHealthController(__instance);
            if (player == null || !player.IsYourPlayer || player.IsAI) return;

            MedkitSemanticVariantDriver.RecordResolvedTarget(player, item, medEff.BodyPart);
        }
    }

    [HarmonyPatch(typeof(Player.MedsController.ObservedMedsControllerClass), "method_6")]
    internal static class ObservedMedsSemanticVariantPatch
    {
        [HarmonyPostfix]
        static void Postfix(Player.MedsController.ObservedMedsControllerClass __instance)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsSemanticMedkitVariantsActive) return;
            if (MedicHealPatch.BandAidHealActive) return;

            var meds = __instance?.MedsController_0;
            if (meds == null || meds.Item == null) return;

            var player = MedkitSemanticVariantDriver.ResolveMedsOwner(meds);
            if (player == null || !player.IsYourPlayer || player.IsAI || player.ActiveHealthController == null) return;

            EBodyPart targetPart = MedkitSemanticVariantDriver.ResolveTargetBodyPart(player, meds.Item, __instance.Queue_0);
            if (MedkitSemanticVariantDriver.TrySelectVariant(player.ActiveHealthController, meds.Item, targetPart, out int variant, out string kindLabel))
            {
                MedkitSemanticVariantDriver.ApplyToController(meds, variant, kindLabel);
            }
        }
    }

    [HarmonyPatch(typeof(Player.MedsController), "smethod_10")]
    internal static class MedsControllerOutUseSemanticLockPatch
    {
        [HarmonyPostfix]
        static void Postfix(Player.MedsController controller)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsSemanticMedkitVariantsActive) return;
            if (MedicHealPatch.BandAidHealActive || controller == null) return;

            var player = MedkitSemanticVariantDriver.ResolveMedsOwner(controller);
            if (player == null || !player.IsYourPlayer || player.IsAI) return;

            MedkitSemanticVariantDriver.ApplyLockedVariantIfPresent(controller);
        }
    }
}
