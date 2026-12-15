using System;
using System.Collections.Generic;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using TRLImmersiveCombatMedicine.Helpers;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Item 036 (Fase A) — Patches Harmony para o novo sistema de sangramento, cirurgia em HeavyBleeding,
    /// bloqueio de cirurgia em membro necrosado, ícone piscando nativo no HUD e atalho nativo 4-0.
    ///
    /// Contrato de True Bypass: TODOS os patches dão early-return na 1ª linha quando
    /// !TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive.
    /// </summary>
    internal static class RealisticBleedingPatches
    {
        private static readonly Type _heavyBleedType = typeof(ActiveHealthController).GetNestedType("HeavyBleeding", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _lightBleedType = typeof(ActiveHealthController).GetNestedType("LightBleeding", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _bleedingBaseType = typeof(ActiveHealthController).GetNestedType("Bleeding", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _woundType = typeof(ActiveHealthController).GetNestedType("Wound", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _medEffectType = typeof(ActiveHealthController).GetNestedType("MedEffect", BindingFlags.NonPublic | BindingFlags.Public);

        private static readonly FieldInfo _fiEffectIconVariation = AccessTools.Field(typeof(EffectIcon), "gclass3056_0");
        private static readonly FieldInfo _fiEffectIconTooltip = AccessTools.Field(typeof(EffectIcon), "simpleTooltip_0");
        private static readonly FieldInfo _fiEffectIconBlinking = AccessTools.Field(typeof(EffectIcon), "bool_0");
        private static readonly FieldInfo _fiEffectIconCoroutine0 = AccessTools.Field(typeof(EffectIcon), "coroutine_0");
        private static readonly FieldInfo _fiEffectIconImage = AccessTools.Field(typeof(EffectIcon), "_icon");
        private static readonly FieldInfo _fiEffectsPanelList = AccessTools.Field(typeof(EffectsPanel), "gclass1628_0");
        private static readonly FieldInfo _fiEffectsPanelDirty = AccessTools.Field(typeof(EffectsPanel), "bool_0");
        private static readonly FieldInfo _fiCharHealthList = AccessTools.Field(typeof(CharacterHealthPanel), "gclass1628_0");
        private static readonly FieldInfo _fiCharHealthDirty = AccessTools.Field(typeof(CharacterHealthPanel), "bool_0");

        private static readonly EBodyPart[] PeripheralLimbs =
        {
            EBodyPart.LeftArm, EBodyPart.RightArm, EBodyPart.LeftLeg, EBodyPart.RightLeg
        };

        private static readonly EBodyPart[] AllBodyParts =
        {
            EBodyPart.Head, EBodyPart.Chest, EBodyPart.Stomach,
            EBodyPart.LeftArm, EBodyPart.RightArm, EBodyPart.LeftLeg, EBodyPart.RightLeg
        };

        internal static bool IsTourniquetItem(Item item)
        {
            if (item == null) return false;
            var stats = ItemDatabase.GetStats(item.TemplateId);
            return stats != null && stats.IsTourniquet;
        }

        internal static bool IsSurgeryItem(Item item)
        {
            if (item == null) return false;
            var stats = ItemDatabase.GetStats(item.TemplateId);
            return stats != null && stats.IsSurgery;
        }

        internal static bool IsHemostaticItem(Item item)
        {
            if (item == null) return false;
            var stats = ItemDatabase.GetStats(item.TemplateId);
            return stats != null && stats.StopsHeavyBleed && !stats.IsTourniquet && stats.HealAmount <= 0f && !stats.StopsAllBleeds;
        }

        internal static bool IsMedkitQualifyingForHeavyBleed(ActiveHealthController activeHc, Item item, EBodyPart targetPart)
        {
            if (activeHc == null || !(item is MedKitItemClass)) return false;
            var stats = ItemDatabase.GetStats(item.TemplateId);
            if (stats == null || !stats.StopsHeavyBleed) return false;

            var medKitComp = item.GetItemComponent<MedKitComponent>();
            if (medKitComp == null || medKitComp.HpResource < stats.HeavyBleedCost) return false;

            return HasEffectOfType(activeHc, targetPart, _heavyBleedType);
        }

        internal static bool HasEffectOfType(IHealthController hc, EBodyPart part, Type effectType)
        {
            if (hc == null || effectType == null) return false;
            foreach (var eff in hc.GetAllActiveEffects(part))
            {
                if (eff != null && effectType.IsInstanceOfType(eff))
                    return true;
            }
            return false;
        }

        internal static bool HasAnyEffectOfType(IHealthController hc, EBodyPart part, Type effectType)
        {
            if (hc == null || effectType == null) return false;
            foreach (var eff in hc.GetAllEffects(part))
            {
                if (eff != null && effectType.IsInstanceOfType(eff) && eff.State != EEffectState.Removed && eff.State != EEffectState.None)
                    return true;
            }
            return false;
        }

        internal static void RemoveHeavyBleeding(ActiveHealthController activeHc, EBodyPart part)
        {
            if (activeHc == null || _heavyBleedType == null) return;
            try
            {
                // 1. Executa encerramento vanilla (method_16 -> ForceResidue + method_46 HealerDone sync) e depois Remove definitivo
                var method16 = AccessTools.Method(typeof(ActiveHealthController), "method_16");
                if (method16 != null && method16.IsGenericMethodDefinition)
                {
                    var gen16 = method16.MakeGenericMethod(_heavyBleedType);
                    if (gen16.Invoke(activeHc, new object[] { part }) is ActiveHealthController.GClass3008 residuedHeavy)
                    {
                        activeHc.method_46(residuedHeavy);
                        residuedHeavy.ForceRemove();
                    }
                }

                // 2. Garante via method_15 + varredura direta que nenhum HeavyBleeding (Active ou Residued) sobreviva no membro
                var method15 = AccessTools.Method(typeof(ActiveHealthController), "method_15");
                if (method15 != null && method15.IsGenericMethodDefinition)
                {
                    var gen15 = method15.MakeGenericMethod(_heavyBleedType);
                    gen15.Invoke(activeHc, new object[] { part });
                }

                var all = activeHc.GetAllEffects(part);
                if (all != null)
                {
                    var toRemove = new List<ActiveHealthController.GClass3008>();
                    foreach (var eff in all)
                    {
                        if (eff != null && _heavyBleedType.IsInstanceOfType(eff) && eff is ActiveHealthController.GClass3008 g3008)
                        {
                            toRemove.Add(g3008);
                        }
                    }
                    for (int i = 0; i < toRemove.Count; i++)
                    {
                        toRemove[i].ForceRemove();
                    }
                }
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item036] Erro ao remover HeavyBleeding em {part}: {ex.Message}");
            }
        }

        internal static void ConvertHeavyBleedToLightAfterSurgery(ActiveHealthController activeHc, EBodyPart part)
        {
            if (activeHc == null) return;

            // 1. Sana completamente o HeavyBleeding (sem deixar resíduo nem ícone residual)
            RemoveHeavyBleeding(activeHc, part);

            if (!activeHc.IsAlive || activeHc.DamageCoeff <= 0f || _lightBleedType == null) return;

            try
            {
                // 2. Limpa qualquer Bleeding/Wound deixado por HeavyBleeding.Removed() (igual DoBleed<T>)
                var method15 = AccessTools.Method(typeof(ActiveHealthController), "method_15");
                if (method15 != null && method15.IsGenericMethodDefinition)
                {
                    if (_bleedingBaseType != null)
                        method15.MakeGenericMethod(_bleedingBaseType).Invoke(activeHc, new object[] { part });
                    if (_woundType != null)
                        method15.MakeGenericMethod(_woundType).Invoke(activeHc, new object[] { part });
                }

                // 3. Adiciona LightBleeding com delayTime = 0f para ativar imediatamente no mesmo frame (EEffectState.Started)
                var addEffectMi = Array.Find(
                    typeof(ActiveHealthController).GetMethods(BindingFlags.Instance | BindingFlags.Public),
                    m => m.Name == "AddEffect" && m.IsGenericMethodDefinition && m.GetParameters().Length == 6);

                if (addEffectMi != null && !HasAnyEffectOfType(activeHc, part, _lightBleedType))
                {
                    var genAdd = addEffectMi.MakeGenericMethod(_lightBleedType);
                    genAdd.Invoke(activeHc, new object[] { part, 0f, null, null, null, null });
                }
                else
                {
                    activeHc.DoBleed(isHeavy: false, part);
                }

                // 4. Segurança: se LightBleeding ainda ficou em EEffectState.Added por algum delay externo, força method_0 -> Started
                var all = activeHc.GetAllEffects(part);
                if (all != null)
                {
                    foreach (var eff in all)
                    {
                        if (eff != null && _lightBleedType.IsInstanceOfType(eff) && eff.State == EEffectState.Added
                            && eff is ActiveHealthController.GClass3008 g3008)
                        {
                            g3008.method_0();
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item036] Erro ao iniciar LightBleeding pós-cirurgia em {part}: {ex.Message}");
                activeHc.DoBleed(isHeavy: false, part);
            }

            ForceRefreshAllHealthPanels();
        }

        internal static void ForceRefreshAllHealthPanels()
        {
            try
            {
                var panels = UnityEngine.Object.FindObjectsOfType<EffectsPanel>();
                if (panels != null)
                {
                    for (int i = 0; i < panels.Length; i++)
                    {
                        var p = panels[i];
                        if (p == null || !p.gameObject.activeInHierarchy) continue;
                        if (_fiEffectsPanelList?.GetValue(p) == null) continue;
                        _fiEffectsPanelDirty?.SetValue(p, false);
                        p.method_0();
                    }
                }

                var huds = UnityEngine.Object.FindObjectsOfType<CharacterHealthPanel>();
                if (huds != null)
                {
                    for (int i = 0; i < huds.Length; i++)
                    {
                        var h = huds[i];
                        if (h == null || !h.gameObject.activeInHierarchy) continue;
                        if (_fiCharHealthList?.GetValue(h) == null) continue;
                        _fiCharHealthDirty?.SetValue(h, false);
                        h.method_1();
                    }
                }
            }
            catch { }
        }

        internal static string DescribeAllBleedings(IHealthController hc)
        {
            if (hc == null) return "hc=null";
            var list = new List<string>();
            foreach (var part in AllBodyParts)
            {
                foreach (var eff in hc.GetAllEffects(part))
                {
                    if (eff == null || eff.State == EEffectState.Removed || eff.State == EEffectState.None) continue;
                    bool isH = _heavyBleedType != null && _heavyBleedType.IsInstanceOfType(eff);
                    bool isL = _lightBleedType != null && _lightBleedType.IsInstanceOfType(eff);
                    if (isH || isL)
                    {
                        list.Add($"{part}:{(isH ? "Heavy" : "Light")}({eff.State})");
                    }
                }
            }
            return list.Count == 0 ? "nenhum" : string.Join(", ", list);
        }

        internal static bool ShouldEffectIconBlink(GClass3056 variation)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return false;
            if (variation == null || variation.Type == null) return false;

            bool isHeavy = variation.Type == typeof(GInterface340) || (_heavyBleedType != null && _heavyBleedType.IsAssignableFrom(variation.Type));
            bool isLight = variation.Type == typeof(GInterface339) || (_lightBleedType != null && _lightBleedType.IsAssignableFrom(variation.Type));
            if (!isHeavy && !isLight) return false;

            var main = Singleton<GameWorld>.Instance?.MainPlayer;
            if (main == null || main.IsAI) return false;

            // Tenta extrair o IEffect original da closure de variation.EffectState.Target (GClass3056.cs:21)
            if (variation.EffectState != null && variation.EffectState.Target != null)
            {
                var fiEff = AccessTools.Field(variation.EffectState.Target.GetType(), "effect");
                if (fiEff?.GetValue(variation.EffectState.Target) is IEffect eff)
                {
                    return TourniquetManager.HasTourniquet(main.ProfileId, eff.BodyPart);
                }
            }

            // Fallback: se o jogador tem qualquer torniquete ativo no membro com esse efeito
            foreach (var part in PeripheralLimbs)
            {
                if (!TourniquetManager.HasTourniquet(main.ProfileId, part)) continue;
                if (isHeavy && HasEffectOfType(main.HealthController, part, _heavyBleedType)) return true;
                if (isLight && HasEffectOfType(main.HealthController, part, _lightBleedType)) return true;
            }
            return false;
        }

        internal static void RefreshEffectIconBlinking(EffectIcon icon)
        {
            if (icon == null || !icon.gameObject.activeInHierarchy) return;
            try
            {
                var variation = _fiEffectIconVariation?.GetValue(icon) as GClass3056;
                if (variation == null) return;
                var tooltip = _fiEffectIconTooltip?.GetValue(icon) as SimpleTooltip;
                bool currentBlinking = _fiEffectIconBlinking != null && (bool)_fiEffectIconBlinking.GetValue(icon);
                bool desiredBlinking = ShouldEffectIconBlink(variation) || (variation.EffectState != null && variation.EffectState() == EEffectState.Residued);
                if (currentBlinking != desiredBlinking)
                {
                    icon.Show(variation, tooltip, desiredBlinking);
                }
            }
            catch { }
        }

        internal static void StopEffectIconBlinkingCoroutine(EffectIcon icon)
        {
            if (icon == null) return;
            try
            {
                if (_fiEffectIconCoroutine0?.GetValue(icon) is Coroutine c && c != null)
                {
                    StaticManager.KillCoroutine(c);
                    _fiEffectIconCoroutine0.SetValue(icon, null);
                }
                icon.StopAllCoroutines();
                if (_fiEffectIconImage?.GetValue(icon) is UnityEngine.UI.Image img && img != null)
                {
                    img.color = Color.white;
                }
            }
            catch { }
        }

        internal static bool IsPlayerInSurgeryOnPart(Player player, EBodyPart part)
        {
            if (player == null) return false;
            var meds = player.HandsController as Player.MedsController;
            if (meds == null || meds.Item == null) return false;
            return IsSurgeryItem(meds.Item);
        }

        /// <summary>Procura um torniquete físico livre (não aplicado) no inventário do jogador.</summary>
        internal static Item FindFreeTourniquetInInventory(Player player)
        {
            if (player?.InventoryController?.Inventory?.Equipment == null) return null;
            foreach (var item in player.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment))
            {
                if (item == null) continue;
                if (!IsTourniquetItem(item)) continue;
                if (TourniquetManager.IsItemInUse(item)) continue;
                return item;
            }
            return null;
        }

        /// <summary>Indica se algum braço ou perna ainda apresenta sangramento pesado sem torniquete aplicado.</summary>
        internal static bool HasUncoveredPeripheralHeavyBleed(Player player)
        {
            if (player?.HealthController == null || string.IsNullOrEmpty(player.ProfileId)) return false;
            foreach (var part in PeripheralLimbs)
            {
                if (!TourniquetManager.HasTourniquet(player.ProfileId, part)
                    && HasEffectOfType(player.HealthController, part, _heavyBleedType))
                {
                    return true;
                }
            }
            return false;
        }
    }

    /// <summary>
    /// Contenção de sangramento quando há torniquete ativo no membro + aceleração (~2x)
    /// durante cirurgia em braço/perna com HeavyBleeding sem torniquete.
    /// </summary>
    [HarmonyPatch]
    internal static class BleedingRegularUpdatePatch
    {
        private static readonly PropertyInfo _piBodyPart = AccessTools.Property(typeof(ActiveHealthController.GClass3008), "BodyPart");
        private static readonly PropertyInfo _piHealthController = AccessTools.Property(typeof(ActiveHealthController.GClass3008), "HealthController");
        private static readonly Type _heavyBleedType = typeof(ActiveHealthController).GetNestedType("HeavyBleeding", BindingFlags.NonPublic | BindingFlags.Public);

        static MethodBase TargetMethod()
        {
            var bleedingType = typeof(ActiveHealthController).GetNestedType("Bleeding", BindingFlags.NonPublic | BindingFlags.Public);
            return bleedingType != null ? AccessTools.DeclaredMethod(bleedingType, "RegularUpdate", new[] { typeof(float) }) : null;
        }

        [HarmonyPrefix]
        static bool Prefix(object __instance, ref float deltaTime)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return true;
            if (__instance == null || _piBodyPart == null || _piHealthController == null) return true;

            var hc = _piHealthController.GetValue(__instance) as IHealthController;
            var player = TourniquetManager.ResolvePlayerByHealthController(hc);
            if (player == null) return true;
            if (player.IsAI && !TourniquetManager.HasAnyTourniquet(player.ProfileId)) return true;

            var bodyPart = (EBodyPart)_piBodyPart.GetValue(__instance);

            // Se o membro tem torniquete ativo → pausa o dreno de HP e Energia (efeito e ícone permanecem ativos!)
            if (TourniquetManager.HasTourniquet(player.ProfileId, bodyPart))
            {
                return false;
            }

            // Se está operando braço/perna com HeavyBleeding SEM torniquete → acelera o sangramento
            if (_heavyBleedType != null && _heavyBleedType.IsInstanceOfType(__instance)
                && TourniquetManager.IsPeripheralLimb(bodyPart)
                && RealisticBleedingPatches.IsPlayerInSurgeryOnPart(player, bodyPart))
            {
                float mult = TRLImmersiveCombatMedicinePlugin.ConfigSurgeryNoTourniquetBleedMult?.Value ?? 2f;
                if (mult > 1f) deltaTime *= mult;
            }

            return true;
        }
    }

    /// <summary>
    /// Regras de elegibilidade em GClass3009&lt;GClass3008&gt;.method_7 (cobre CanApplyItem e TryGetBodyPartToApply):
    /// - Torniquete: só braços/pernas com HeavyBleeding ainda sem torniquete;
    /// - Cirurgia (CMS/Surv12): bloqueada em membro necrosado; liberada para HeavyBleeding mesmo sem membro zerado.
    /// </summary>
    [HarmonyPatch]
    internal static class CanApplyItemBleedingPatch
    {
        private static readonly Type _heavyBleedType = typeof(ActiveHealthController).GetNestedType("HeavyBleeding", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly EBodyPart[] PeripheralLimbs = { EBodyPart.LeftArm, EBodyPart.RightArm, EBodyPart.LeftLeg, EBodyPart.RightLeg };
        private static readonly EBodyPart[] AllBodyParts = { EBodyPart.Chest, EBodyPart.Stomach, EBodyPart.Head, EBodyPart.LeftArm, EBodyPart.RightArm, EBodyPart.LeftLeg, EBodyPart.RightLeg };

        static MethodBase TargetMethod()
        {
            var baseType = typeof(ActiveHealthController).BaseType;
            return baseType != null ? AccessTools.Method(baseType, "method_7") : null;
        }

        [HarmonyPrefix]
        static bool Prefix(object __instance, Item item, EBodyPart bodyPart, bool fastSearch, ref EBodyPart? damagedBodyPart, ref bool __result)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return true;
            if (item == null || !(__instance is ActiveHealthController activeHc)) return true;

            var player = TourniquetManager.ResolvePlayerByHealthController(activeHc);
            if (player == null) return true;
            if (player.IsAI && !TourniquetManager.HasAnyTourniquet(player.ProfileId)) return true;

            // 1. Torniquete físico: remoção animada pendente libera o membro alvo; caso contrário, só braços/pernas com HeavyBleeding ainda sem torniquete
            if (RealisticBleedingPatches.IsTourniquetItem(item))
            {
                if (TourniquetManager.TryGetPendingRemovalTarget(player.ProfileId, item, out var removeTarget))
                {
                    bool match = bodyPart == EBodyPart.Common || bodyPart == removeTarget;
                    damagedBodyPart = match ? (EBodyPart?)removeTarget : null;
                    __result = match;
                    return false;
                }

                if (TourniquetManager.IsItemInUse(item))
                {
                    damagedBodyPart = null;
                    __result = false;
                    return false;
                }

                if (bodyPart != EBodyPart.Common)
                {
                    bool ok = TourniquetManager.IsPeripheralLimb(bodyPart)
                        && !TourniquetManager.HasTourniquet(player.ProfileId, bodyPart)
                        && RealisticBleedingPatches.HasEffectOfType(activeHc, bodyPart, _heavyBleedType);
                    damagedBodyPart = ok ? (EBodyPart?)bodyPart : null;
                    __result = ok;
                    return false;
                }

                foreach (var limb in PeripheralLimbs)
                {
                    if (!TourniquetManager.HasTourniquet(player.ProfileId, limb)
                        && RealisticBleedingPatches.HasEffectOfType(activeHc, limb, _heavyBleedType))
                    {
                        damagedBodyPart = limb;
                        __result = true;
                        return false;
                    }
                }

                damagedBodyPart = null;
                __result = false;
                return false;
            }

            // 2. Cirurgia (CMS / Surv12): bloqueada em membro necrosado; liberada para HeavyBleeding mesmo HP > 0
            if (RealisticBleedingPatches.IsSurgeryItem(item))
            {
                if (bodyPart != EBodyPart.Common)
                {
                    if (TourniquetManager.IsNecrotic(player.ProfileId, bodyPart))
                    {
                        damagedBodyPart = null;
                        __result = false;
                        return false;
                    }

                    if (RealisticBleedingPatches.HasEffectOfType(activeHc, bodyPart, _heavyBleedType))
                    {
                        damagedBodyPart = bodyPart;
                        __result = true;
                        return false;
                    }
                }
                else
                {
                    // Se há algum membro zerado NÃO necrosado, deixa o vanilla escolher normalmente
                    foreach (var p in AllBodyParts)
                    {
                        if (TourniquetManager.IsNecrotic(player.ProfileId, p)) continue;
                        if (activeHc.IsBodyPartDestroyed(p) && p != EBodyPart.Head && p != EBodyPart.Chest)
                            return true;
                    }

                    // Caso contrário, se há HeavyBleeding em qualquer parte não necrosada, permite cirurgia!
                    foreach (var p in AllBodyParts)
                    {
                        if (TourniquetManager.IsNecrotic(player.ProfileId, p)) continue;
                        if (RealisticBleedingPatches.HasEffectOfType(activeHc, p, _heavyBleedType))
                        {
                            damagedBodyPart = p;
                            __result = true;
                            return false;
                        }
                    }

                    // Se todos os membros zerados são necrosados, bloqueia cirurgia!
                    bool anyDestroyedNecrotic = false;
                    foreach (var p in AllBodyParts)
                    {
                        if (activeHc.IsBodyPartDestroyed(p) && TourniquetManager.IsNecrotic(player.ProfileId, p))
                        {
                            anyDestroyedNecrotic = true;
                            break;
                        }
                    }
                    if (anyDestroyedNecrotic)
                    {
                        damagedBodyPart = null;
                        __result = false;
                        return false;
                    }
                }
            }

            return true;
        }
    }

    /// <summary>
    /// Intercepta ActiveHealthController.MedEffect.Residue() para:
    /// - Torniquete físico: aplica no TourniquetManager sem remover HeavyBleeding (contido/piscando) e sem consumir o item;
    /// - Medkit em HeavyBleeding de braço/perna: cobra o HeavyBleedCost do MedKit e aplica torniquete (fromMedkit: true);
    /// - Hemostático: marca ferida tratada após remoção limpa;
    /// - Cirurgia (CMS/Surv12): fecha HeavyBleeding e injeta LightBleeding residual + marca ferida tratada.
    /// </summary>
    [HarmonyPatch]
    internal static class MedEffectResidueBleedingPatch
    {
        private static readonly Type _medEffectType = typeof(ActiveHealthController).GetNestedType("MedEffect", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _heavyBleedType = typeof(ActiveHealthController).GetNestedType("HeavyBleeding", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _lightBleedType = typeof(ActiveHealthController).GetNestedType("LightBleeding", BindingFlags.NonPublic | BindingFlags.Public);

        private static readonly PropertyInfo _piMedItem = _medEffectType != null ? AccessTools.Property(_medEffectType, "MedItem") : null;
        private static readonly PropertyInfo _piBodyPart = typeof(ActiveHealthController.GClass3008).GetProperty("BodyPart");
        private static readonly PropertyInfo _piHc = typeof(ActiveHealthController.GClass3008).GetProperty("HealthController");
        private static readonly FieldInfo _fiBool2 = _medEffectType != null ? AccessTools.Field(_medEffectType, "Bool_2") : null;
        private static readonly FieldInfo _fiMedKit = _medEffectType != null ? AccessTools.Field(_medEffectType, "MedKitComponent_0") : null;

        internal struct ResidueState
        {
            public ActiveHealthController ActiveHc;
            public Player Player;
            public Item MedItem;
            public EBodyPart BodyPart;
            public bool HadHeavyBleed;
            public bool WasSurgery;
            public bool WasHemostatic;
            public bool WasMedkit;
            public bool SuppressingTourniquetHeavyRemoval;
        }

        internal static bool SuppressHeavyBleedRemovalForTourniquet;

        static MethodBase TargetMethod()
        {
            return _medEffectType != null ? AccessTools.DeclaredMethod(_medEffectType, "Residue") : null;
        }

        [HarmonyPrefix]
        static bool Prefix(object __instance, out ResidueState __state)
        {
            __state = default;
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return true;
            if (__instance == null || _piMedItem == null || _piBodyPart == null || _piHc == null) return true;

            var activeHc = _piHc.GetValue(__instance) as ActiveHealthController;
            var player = TourniquetManager.ResolvePlayerByHealthController(activeHc);
            if (player == null) return true;
            if (player.IsAI && !TourniquetManager.HasAnyTourniquet(player.ProfileId)) return true;

            var medItem = _piMedItem.GetValue(__instance) as Item;
            if (medItem == null) return true;

            bool cancelled = _fiBool2 != null && (bool)_fiBool2.GetValue(__instance);
            if (cancelled)
            {
                // Se cancelou a remoção animada, apenas limpa o pending sem remover o torniquete
                if (TourniquetManager.TryGetPendingRemovalTarget(player.ProfileId, medItem, out _))
                {
                    TourniquetManager.ClearPendingRemoval();
                }

                var cancelledPart = (EBodyPart)_piBodyPart.GetValue(__instance);
                if (RealisticBleedingPatches.IsHemostaticItem(medItem)
                    || (medItem is MedKitItemClass && RealisticBleedingPatches.HasEffectOfType(activeHc, cancelledPart, _heavyBleedType)))
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo(
                        $"[Item036] {medItem.ShortName.Localized()} cancelado em {cancelledPart}: sangramento pesado preservado (bleeds=[{RealisticBleedingPatches.DescribeAllBleedings(activeHc)}]).");
                }
                return true;
            }

            var bodyPart = (EBodyPart)_piBodyPart.GetValue(__instance);
            bool hasHeavy = RealisticBleedingPatches.HasEffectOfType(activeHc, bodyPart, _heavyBleedType);

            __state = new ResidueState
            {
                ActiveHc = activeHc,
                Player = player,
                MedItem = medItem,
                BodyPart = bodyPart,
                HadHeavyBleed = hasHeavy,
                WasSurgery = RealisticBleedingPatches.IsSurgeryItem(medItem),
                WasHemostatic = RealisticBleedingPatches.IsHemostaticItem(medItem),
                WasMedkit = medItem is MedKitItemClass
            };

            // 1. Torniquete físico: NÃO pula o Residue() vanilla! Assim ActiveEventAdded -= method_5 e
            //    RaiseEvent(new GEventArgs13(..., CommandStatus.Succeed)) rodam normalmente (evita círculo infinito
            //    de loading e trava "Mãos ocupadas" no inventário).
            //    Apenas suprimimos method_16<HeavyBleeding> e GClass3017.RemoveItem para manter o sangramento
            //    contido/piscando (ou removê-lo na conclusão da animação de remoção).
            if (RealisticBleedingPatches.IsTourniquetItem(medItem))
            {
                if (TourniquetManager.TryConsumePendingRemoval(player.ProfileId, medItem, out var remPart))
                {
                    TourniquetManager.Remove(player, remPart);
                }
                else if (hasHeavy && TourniquetManager.IsPeripheralLimb(bodyPart))
                {
                    TourniquetManager.Apply(player, bodyPart, medItem, fromRemoteAlly: false);
                }
                SuppressHeavyBleedRemovalForTourniquet = true;
                __state.SuppressingTourniquetHeavyRemoval = true;
                return true;
            }

            // 2. Medkits (IFAK/Salewa/AFAK/Grizzly): agem sempre como hemostático (Residue vanilla limpa HeavyBleeding e cobra HeavyBleedCost)
            return true;
        }

        [HarmonyFinalizer]
        static void Finalizer(ref ResidueState __state)
        {
            if (__state.SuppressingTourniquetHeavyRemoval)
            {
                SuppressHeavyBleedRemovalForTourniquet = false;
            }
        }

        [HarmonyPostfix]
        static void Postfix(ref ResidueState __state)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
            if (__state.ActiveHc == null || __state.Player == null || __state.MedItem == null) return;

            // 3. Hemostático ou Medkit concluiu em membro com HeavyBleeding → marca ferida tratada (limpo, sem LightBleeding)
            if ((__state.WasHemostatic || __state.WasMedkit) && __state.HadHeavyBleed
                && !RealisticBleedingPatches.HasEffectOfType(__state.ActiveHc, __state.BodyPart, _heavyBleedType))
            {
                TourniquetManager.MarkWoundTreated(__state.Player.ProfileId, __state.BodyPart);
                return;
            }

            // 4. Cirurgia (CMS/Surv12) concluiu em membro que tinha HeavyBleeding → sana HeavyBleeding + inicia LightBleeding imediato
            if (__state.WasSurgery && __state.HadHeavyBleed)
            {
                RealisticBleedingPatches.ConvertHeavyBleedToLightAfterSurgery(__state.ActiveHc, __state.BodyPart);
                TourniquetManager.MarkWoundTreated(__state.Player.ProfileId, __state.BodyPart);
                bool hasHeavyAfter = RealisticBleedingPatches.HasAnyEffectOfType(__state.ActiveHc, __state.BodyPart, _heavyBleedType);
                bool hasLightActive = RealisticBleedingPatches.HasEffectOfType(__state.ActiveHc, __state.BodyPart, _lightBleedType);
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo(
                    $"[Item036] Cirurgia concluída em {__state.BodyPart}: HeavyBleeding convertido para LightBleeding (hasHeavy={hasHeavyAfter}, hasLight={hasLightActive}, bleeds=[{RealisticBleedingPatches.DescribeAllBleedings(__state.ActiveHc)}]).");
                return;
            }

            // 5. Auditoria pós-uso de Bandagem / Torniquete para rastrear estado real de sangramentos no player
            if (RealisticBleedingPatches.IsTourniquetItem(__state.MedItem))
            {
                RealisticBleedingPatches.ForceRefreshAllHealthPanels();
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo(
                    $"[Item036] Pós-torniquete em {__state.BodyPart}: bleeds=[{RealisticBleedingPatches.DescribeAllBleedings(__state.ActiveHc)}].");
            }
            else
            {
                var stats = ItemDatabase.GetStats(__state.MedItem.TemplateId);
                if (stats != null && (stats.StopsLightBleed || stats.StopsHeavyBleed || stats.StopsAllBleeds || stats.IsSurgery))
                {
                    RealisticBleedingPatches.ForceRefreshAllHealthPanels();
                    TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo(
                        $"[Item036] Pós-item ({__state.MedItem.ShortName.Localized()}) em {__state.BodyPart}: bleeds=[{RealisticBleedingPatches.DescribeAllBleedings(__state.ActiveHc)}].");
                }
            }
        }
    }

    /// <summary>
    /// Impede GClass3008.ForceResidue() de curar HeavyBleeding durante o Residue() do torniquete.
    /// NÃO faz patch em method_16&lt;T&gt; genérico (no Mono, detours em método genérico de tipos de referência
    /// corrompem o Generic Sharing de method_16&lt;LightBleeding&gt;, quebrando Bandagem/Salewa!).
    /// </summary>
    [HarmonyPatch(typeof(ActiveHealthController.GClass3008), nameof(ActiveHealthController.GClass3008.ForceResidue))]
    internal static class TourniquetSuppressForceResiduePatch
    {
        private static readonly Type _heavyBleedType = typeof(ActiveHealthController).GetNestedType("HeavyBleeding", BindingFlags.NonPublic | BindingFlags.Public);

        [HarmonyPrefix]
        static bool Prefix(ActiveHealthController.GClass3008 __instance)
        {
            if (MedEffectResidueBleedingPatch.SuppressHeavyBleedRemovalForTourniquet
                && __instance != null
                && _heavyBleedType != null
                && _heavyBleedType.IsInstanceOfType(__instance))
            {
                return false;
            }
            return true;
        }
    }

    /// <summary>
    /// Evita envio de pacote HealerDone (method_46) para HeavyBleeding não curado quando um torniquete é aplicado.
    /// </summary>
    [HarmonyPatch(typeof(ActiveHealthController), nameof(ActiveHealthController.method_46))]
    internal static class TourniquetSuppressMethod46Patch
    {
        private static readonly Type _heavyBleedType = typeof(ActiveHealthController).GetNestedType("HeavyBleeding", BindingFlags.NonPublic | BindingFlags.Public);

        [HarmonyPrefix]
        static bool Prefix(ActiveHealthController.GClass3008 effect)
        {
            if (MedEffectResidueBleedingPatch.SuppressHeavyBleedRemovalForTourniquet
                && effect != null
                && _heavyBleedType != null
                && _heavyBleedType.IsInstanceOfType(effect))
            {
                return false;
            }
            return true;
        }
    }

    /// <summary>
    /// Impede GClass3017.RemoveItem de destruir o torniquete físico quando MedEffect.Residue() termina,
    /// preservando o evento GEventArgs13(Succeed) e o item travado no inventário/slot 4-0.
    /// </summary>
    [HarmonyPatch(typeof(GClass3017), nameof(GClass3017.RemoveItem))]
    internal static class TourniquetPreventDestroyPatch
    {
        [HarmonyPrefix]
        static bool Prefix(Item item, ref bool __result)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return true;
            if (item != null && RealisticBleedingPatches.IsTourniquetItem(item))
            {
                __result = false;
                return false;
            }
            return true;
        }
    }

    /// <summary>
    /// Ativa o parâmetro nativo `blinking` do EffectIcon para HeavyBleeding/LightBleeding contidos por torniquete,
    /// e garante parada imediata da coroutine de piscar quando blinking volta para false (após remover o torniquete).
    /// </summary>
    [HarmonyPatch(typeof(EffectIcon), nameof(EffectIcon.Show))]
    internal static class EffectIconBlinkingPatch
    {
        [HarmonyPrefix]
        static void Prefix(EffectIcon __instance, GClass3056 variation, ref bool blinking)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
            TourniquetManager.RegisterTrackedIcon(__instance);
            if (!blinking && RealisticBleedingPatches.ShouldEffectIconBlink(variation))
            {
                blinking = true;
            }
        }

        [HarmonyPostfix]
        static void Postfix(EffectIcon __instance, bool blinking)
        {
            if (!blinking)
            {
                RealisticBleedingPatches.StopEffectIconBlinkingCoroutine(__instance);
            }
        }
    }

    /// <summary>
    /// Trava o torniquete físico no inventário/slot 4-0 enquanto estiver aplicado no membro (preserva o bind).
    /// </summary>
    [HarmonyPatch(typeof(TraderControllerClass), nameof(TraderControllerClass.CheckItemAction))]
    internal static class TourniquetInventoryLockPatch
    {
        [HarmonyPostfix]
        static void Postfix(TraderControllerClass __instance, Item item, ref GStruct155 __result)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
            if (__result.Failed || item == null) return;

            if (TourniquetManager.IsItemInUse(item))
            {
                __result = new GClass1561(item, GClass3380.GetRootItem(__instance.ParentItem));
            }
        }
    }

    /// <summary>
    /// Atalho nativo 4-0:
    /// - Modo SmartTap (padrão):
    ///   1) Se houver sangramento pesado descoberto + torniquete livre (do slot ou reserva) -> aplica no novo membro;
    ///   2) Caso contrário, se houver torniquete ativo:
    ///      - Se já tratado ou sem outro sangramento pesado pendente -> 1 toque remove;
    ///      - Se não tratado E ainda há outro sangramento pesado sem reserva -> exige toque duplo (2x rápido) para evitar loop.
    /// - Modo HoldToRemove: toque curto aplica (ou puxa reserva) e segurar ~3s remove.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.SetQuickSlotItem))]
    internal static class TourniquetQuickSlotPatch
    {
        private const float ConflictDoubleTapWindowSeconds = 1.35f;
        private static EBoundItem _lastConflictSlot;
        private static float _lastConflictTapTime = -10f;

        internal static void ResetConflictState()
        {
            _lastConflictSlot = default;
            _lastConflictTapTime = -10f;
        }

        [HarmonyPrefix]
        static bool Prefix(Player __instance, EBoundItem quickSlot, Callback<IHandsController> callback)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return true;
            if (__instance == null || !__instance.IsYourPlayer || __instance.IsAI) return true;

            var boundItem = __instance.InventoryController?.Inventory?.FastAccess?.GetBoundItem(quickSlot);
            if (boundItem == null || !RealisticBleedingPatches.IsTourniquetItem(boundItem)) return true;

            bool smartTap = (TRLImmersiveCombatMedicinePlugin.ConfigTourniquetQuickSlotMode?.Value
                ?? TRLImmersiveCombatMedicinePlugin.ETourniquetQuickSlotMode.SmartTap)
                == TRLImmersiveCombatMedicinePlugin.ETourniquetQuickSlotMode.SmartTap;

            // Prioridade 1: se o item do slot está livre e aplicável, aplica normalmente (ou busca reserva livre se já em uso)
            if (!TourniquetManager.IsItemInUse(boundItem))
            {
                if (__instance.HealthController != null && __instance.HealthController.CanApplyItem(boundItem, EBodyPart.Common))
                {
                    ResetConflictState();
                    return true;
                }
            }
            else
            {
                var reserve = RealisticBleedingPatches.FindFreeTourniquetInInventory(__instance);
                if (reserve != null && __instance.HealthController != null && __instance.HealthController.CanApplyItem(reserve, EBodyPart.Common))
                {
                    ResetConflictState();
                    __instance.TryProceed(reserve, callback);
                    return false;
                }
            }

            if (!smartTap)
            {
                callback?.Invoke(null);
                return false;
            }

            // Prioridade 2 (SmartTap): nenhum torniquete livre aplicável → avaliar remoção inteligente do torniquete ativo
            if (TourniquetManager.TryPickBestRemovalTarget(__instance.ProfileId, out var bestPart, out bool bestTreated))
            {
                if (__instance.HandsController is Player.MedsController)
                {
                    callback?.Invoke(null);
                    return false;
                }

                bool hasConflict = !bestTreated && RealisticBleedingPatches.HasUncoveredPeripheralHeavyBleed(__instance);
                if (!hasConflict)
                {
                    ResetConflictState();
                    TourniquetManager.BeginAnimatedRemove(__instance, bestPart, callback);
                    return false;
                }

                float now = Time.time;
                if (_lastConflictTapTime > 0f && (now - _lastConflictTapTime) <= ConflictDoubleTapWindowSeconds && _lastConflictSlot == quickSlot)
                {
                    ResetConflictState();
                    TourniquetManager.BeginAnimatedRemove(__instance, bestPart, callback);
                    return false;
                }

                _lastConflictSlot = quickSlot;
                _lastConflictTapTime = now;
                NotificationManagerClass.DisplayMessageNotification(
                    MedicLocale.Get(MedicTextId.TourniquetConflictConfirm, MedicLocale.BodyPartLong(bestPart)),
                    ENotificationDurationType.Default, ENotificationIconType.Alert);
            }

            callback?.Invoke(null);
            return false;
        }
    }

    /// <summary>
    /// Detecta o "Segurar ~3s" nos atalhos nativos 4-0 quando o modo HoldToRemove estiver selecionado no F12.
    /// </summary>
    internal static class RealisticBleedingInput
    {
        private static readonly (KeyCode key, EBoundItem slot)[] FastSlots =
        {
            (KeyCode.Alpha4, EBoundItem.Item4),
            (KeyCode.Alpha5, EBoundItem.Item5),
            (KeyCode.Alpha6, EBoundItem.Item6),
            (KeyCode.Alpha7, EBoundItem.Item7),
            (KeyCode.Alpha8, EBoundItem.Item8),
            (KeyCode.Alpha9, EBoundItem.Item9),
            (KeyCode.Alpha0, EBoundItem.Item10),
        };

        private static KeyCode _holdingKey = KeyCode.None;
        private static float _holdStartTime = -1f;
        private static bool _holdTriggered;

        internal static void Tick(Player localPlayer)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive
                || (TRLImmersiveCombatMedicinePlugin.ConfigTourniquetQuickSlotMode?.Value
                    ?? TRLImmersiveCombatMedicinePlugin.ETourniquetQuickSlotMode.SmartTap)
                    != TRLImmersiveCombatMedicinePlugin.ETourniquetQuickSlotMode.HoldToRemove)
            {
                _holdingKey = KeyCode.None;
                _holdStartTime = -1f;
                _holdTriggered = false;
                return;
            }

            if (localPlayer == null || localPlayer.HealthController == null || !localPlayer.HealthController.IsAlive)
            {
                Reset();
                return;
            }

            if (!TourniquetManager.HasAnyTourniquet(localPlayer.ProfileId))
            {
                Reset();
                return;
            }

            var fastAccess = localPlayer.InventoryController?.Inventory?.FastAccess;
            if (fastAccess == null) return;

            float holdDuration = TRLImmersiveCombatMedicinePlugin.ConfigTourniquetHoldRemoveSeconds?.Value ?? 3f;

            if (_holdingKey != KeyCode.None)
            {
                if (!Input.GetKey(_holdingKey))
                {
                    Reset();
                    return;
                }

                if (!_holdTriggered && (Time.time - _holdStartTime) >= holdDuration)
                {
                    _holdTriggered = true;
                    if (TourniquetManager.TryPickBestRemovalTarget(localPlayer.ProfileId, out var part))
                    {
                        TourniquetManager.BeginAnimatedRemove(localPlayer, part);
                    }
                }
                return;
            }

            for (int i = 0; i < FastSlots.Length; i++)
            {
                var (key, slot) = FastSlots[i];
                if (!Input.GetKeyDown(key)) continue;

                var item = fastAccess.GetBoundItem(slot);
                if (item != null && RealisticBleedingPatches.IsTourniquetItem(item))
                {
                    _holdingKey = key;
                    _holdStartTime = Time.time;
                    _holdTriggered = false;
                    return;
                }
            }
        }

        internal static void Reset()
        {
            _holdingKey = KeyCode.None;
            _holdStartTime = -1f;
            _holdTriggered = false;
            TourniquetQuickSlotPatch.ResetConflictState();
        }
    }

    /// <summary>
    /// Item 036 — Libera IHealthController.HasPartsToApply(Item) para kits de cirurgia (CMS / Surv12)
    /// quando o jogador tem sangramento pesado (HeavyBleeding) em qualquer membro não necrótico.
    /// Corrige o duplo clique e o botão direito -> "Usar" em CMS/Surv12 para operar hemorragia grave!
    /// </summary>
    [HarmonyPatch]
    internal static class SurgeryHeavyBleedHasPartsToApplyPatch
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
            if (!RealisticBleedingPatches.IsSurgeryItem(item)) return;
            if (!(__instance is ActiveHealthController activeHc)) return;

            var player = TourniquetManager.ResolvePlayerByHealthController(activeHc);
            if (player == null || player.IsAI) return;

            if (MedicalLogic.ResolveSurgeryTarget(activeHc, player.ProfileId, isAi: false, out _, out _))
            {
                __result = SuccessfulResult.New;
            }
        }
    }
}
