using System;
using System.Reflection;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using HarmonyLib;
using TRLImmersiveCombatMedicine.Helpers;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Item 036 (Fase C/D rev2) —
    /// 1. Troca de UsableHandsPrefab em Medkits (IFAK/Salewa/AFAK/Grizzly) ao tratar HeavyBleeding:
    ///    - Sempre usa prefab/animação de hemostático CALOK-B (em qualquer parte do corpo, sem aplicar torniquete);
    ///    - Curas de HP / sangramento leve / fratura mantêm prefab, velocidade e animação originais.
    /// 2. Hemostático composto (seringa completa → animação visual de bandagem + grito de dor OnAgony):
    ///    - A seringa roda primeiro no tempo normal dela (~3.0s @ 1.0x, configurável via Velocidade da Seringa Hemostática);
    ///    - SOMENTE após o término da seringa (~3.0s / speed), troca in-place o prefab no mesmo MedsController para
    ///      Aseptic Bandage (544fb25a4bdc2dfb738b4567) usando UpdateBonesOnWeaponChange + SetActiveParam(true),
    ///      tocando visualmente a bandagem (~3.0s) e disparando EPhraseTrigger.OnAgony.
    ///    - WorkStateTime total = tempo da seringa + duração da bandagem (~6.0s), sem desacelerar a seringa inteira.
    ///    - 1 único MedsController, zero Process&lt;&gt; extra, zero item fake no inventário (100% compatível com FIKA).
    /// 3. 100% gateado pelo True Bypass (TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive).
    /// </summary>
    internal static class HemostaticImmersionDriver
    {
        private const string CalokTemplateId = "5e8488fa988a8701445df1e4";
        private const string BandageTemplateId = "544fb25a4bdc2dfb738b4567";
        private const float BaseSyringeSeconds = 3.0f;

        private static ResourceKey _calokPrefabCached;
        private static ResourceKey _bandagePrefabCached;
        private static bool _prefabsResolved;

        private static readonly FieldInfo _fiControllerObject =
            AccessTools.Field(typeof(Player.ItemHandsController), "_controllerObject");

        private static readonly FieldInfo _fiHandsHierarchy =
            AccessTools.Field(typeof(Player.ItemHandsController), "_handsHierarchy");

        private static readonly FieldInfo _fiObjectInHandsAnimator =
            AccessTools.Field(typeof(Player.ItemHandsController), "_objectInHandsAnimator");

        private static readonly FieldInfo _fiAnimEventsEmitter =
            AccessTools.Field(typeof(Player.ItemHandsController), "AnimationEventsEmitter");

        private static readonly FieldInfo _fiFirearmsAnimator =
            AccessTools.Field(typeof(Player.MedsController), "firearmsAnimator_0")
            ?? AccessTools.Field(typeof(Player.MedsController), "_firearmsAnimator");

        private static Player.MedsController _activeHemoController;
        private static Item _compoundMedkitItem;
        private static float _hemoStartTime;
        private static float _syringePhaseSeconds = BaseSyringeSeconds;
        private static float _syringeSpeedAtStart = 1f;
        private static bool _syringeSpeedApplied;
        private static bool _bandageStageStarted;
        private static bool _medEffectNotified;
        private static bool _cancelRequested;

        internal static float EffectiveSyringeSpeedMultiplier
        {
            get
            {
                if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return 1f;
                float mult = TRLImmersiveCombatMedicinePlugin.ConfigHemostaticSpeedMultiplier?.Value ?? 1.0f;
                return Mathf.Clamp(mult, 0.40f, 1.25f);
            }
        }

        internal static float EffectiveBandageSeconds =>
            Mathf.Clamp(TRLImmersiveCombatMedicinePlugin.ConfigHemostaticBandageSeconds?.Value ?? 3.0f, 1.5f, 6.0f);

        private static float CombatMedicRapidCareFactor =>
            Mathf.Clamp(CustomClassesBridge.AllyHealTimeMult(isSurgery: false), 0.25f, 2f);

        internal static float EffectiveSyringeAnimatorSpeed =>
            EffectiveSyringeSpeedMultiplier / CombatMedicRapidCareFactor;

        internal static float ExpectedSyringePhaseSeconds =>
            (BaseSyringeSeconds / Mathf.Max(0.25f, EffectiveSyringeSpeedMultiplier)) * CombatMedicRapidCareFactor;

        internal static float EffectiveBandageStageSeconds =>
            EffectiveBandageSeconds * CombatMedicRapidCareFactor;

        internal static float ExpectedTotalCompoundWorkSeconds => ExpectedSyringePhaseSeconds + EffectiveBandageStageSeconds;

        internal static ResourceKey GetCalokUsePrefab()
        {
            EnsurePrefabsResolved();
            return _calokPrefabCached;
        }

        internal static ResourceKey GetBandageUsePrefab()
        {
            EnsurePrefabsResolved();
            return _bandagePrefabCached;
        }

        internal static bool HasBandageUsePrefab()
        {
            var key = GetBandageUsePrefab();
            return key != null && !string.IsNullOrEmpty(key.path);
        }

        internal static void AppendPreloadKeys(ref ResourceKey[] resources)
        {
            if (resources == null) return;
            EnsurePrefabsResolved();

            bool needBandage = _bandagePrefabCached != null && !string.IsNullOrEmpty(_bandagePrefabCached.path);
            bool needCalok = _calokPrefabCached != null && !string.IsNullOrEmpty(_calokPrefabCached.path);
            if (!needBandage && !needCalok) return;

            bool hasBandage = !needBandage;
            bool hasCalok = !needCalok;
            for (int i = 0; i < resources.Length; i++)
            {
                string path = resources[i]?.path;
                if (string.IsNullOrEmpty(path)) continue;
                if (!hasBandage && string.Equals(path, _bandagePrefabCached.path, StringComparison.OrdinalIgnoreCase)) hasBandage = true;
                if (!hasCalok && string.Equals(path, _calokPrefabCached.path, StringComparison.OrdinalIgnoreCase)) hasCalok = true;
            }

            int extra = (hasBandage ? 0 : 1) + (hasCalok ? 0 : 1);
            if (extra == 0) return;

            var expanded = new ResourceKey[resources.Length + extra];
            Array.Copy(resources, expanded, resources.Length);
            int idx = resources.Length;
            if (!hasBandage) expanded[idx++] = _bandagePrefabCached;
            if (!hasCalok) expanded[idx] = _calokPrefabCached;
            resources = expanded;
        }

        internal static void EnsureRaidPoolsPrewarmed()
        {
            try
            {
                if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
                var pool = Singleton<PoolManagerClass>.Instance;
                if (pool == null || !pool.IsPoolReady(PoolManagerClass.PoolsCategory.Raid)) return;

                var raidPools = pool.method_0(PoolManagerClass.PoolsCategory.Raid);
                if (raidPools?.PoolsDictionary == null) return;

                var empty = Array.Empty<ResourceKey>();
                AppendPreloadKeys(ref empty);
                if (empty.Length == 0) return;

                var missing = new System.Collections.Generic.List<ResourceKey>(empty.Length);
                foreach (var key in empty)
                {
                    if (key != null && !string.IsNullOrEmpty(key.path) && !raidPools.PoolsDictionary.ContainsKey(key))
                    {
                        missing.Add(key);
                    }
                }
                if (missing.Count == 0) return;

                _ = pool.LoadBundlesAndCreatePools(
                    PoolManagerClass.PoolsCategory.Raid,
                    PoolManagerClass.AssemblyType.Online,
                    missing,
                    JobPriorityClass.General);
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo($"[Item036] Pré-carregamento assíncrono disparado para {missing.Count} prefab(s) no pool da raid.");
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item036] Falha no pré-carregamento dos pools de bandagem/hemostático: {ex.Message}");
            }
        }

        private static void EnsurePrefabsResolved()
        {
            if (_prefabsResolved) return;
            var factory = Singleton<ItemFactoryClass>.Instance;
            if (factory?.ItemTemplates == null) return;

            _calokPrefabCached = ResolveUsePrefab(factory, CalokTemplateId);
            _bandagePrefabCached = ResolveUsePrefab(factory, BandageTemplateId);
            _prefabsResolved = true;
        }

        private static ResourceKey ResolveUsePrefab(ItemFactoryClass factory, string tplId)
        {
            try
            {
                if (factory.ItemTemplates.TryGetValue(tplId, out ItemTemplate tpl) && tpl != null)
                {
                    var prop = AccessTools.Property(tpl.GetType(), "UsePrefab");
                    if (prop != null) return prop.GetValue(tpl) as ResourceKey;
                    var field = AccessTools.Field(tpl.GetType(), "UsePrefab");
                    if (field != null) return field.GetValue(tpl) as ResourceKey;
                }
            }
            catch { }
            return null;
        }

        internal static void MarkCompoundMedkitItem(Item medkitItem)
        {
            _compoundMedkitItem = medkitItem;
        }

        internal static bool IsCompoundItemActive(Item item)
        {
            if (item == null) return false;
            return RealisticBleedingPatches.IsHemostaticItem(item)
                || (_compoundMedkitItem != null && ReferenceEquals(item, _compoundMedkitItem));
        }

        internal static void NotifyMedEffectStarted(float syringeSeconds)
        {
            _hemoStartTime = Time.time;
            _syringeSpeedAtStart = EffectiveSyringeAnimatorSpeed;
            _syringePhaseSeconds = Mathf.Max(0.5f, syringeSeconds);
            _syringeSpeedApplied = false;
            _medEffectNotified = true;
            _cancelRequested = false;
        }

        internal static void NotifyCancelRequested(Player.MedsController meds)
        {
            if (meds == null) return;
            if (ReferenceEquals(_activeHemoController, meds) || IsCompoundItemActive(meds.Item))
            {
                _cancelRequested = true;
            }
        }

        internal static void ApplySyringeAnimatorSpeedIfActive(Player.MedsController meds)
        {
            if (meds == null || meds.Item == null || _bandageStageStarted) return;
            if (!IsCompoundItemActive(meds.Item)) return;

            float mult = _medEffectNotified ? _syringeSpeedAtStart : EffectiveSyringeAnimatorSpeed;
            var anim = _fiFirearmsAnimator?.GetValue(meds) as FirearmsAnimator;
            if (anim != null)
            {
                try
                {
                    anim.SetUseTimeMultiplier(mult);
                    _syringeSpeedApplied = true;
                }
                catch { }
            }
        }

        internal static void Tick(float now, Player localPlayer)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive)
            {
                Reset();
                return;
            }

            if (localPlayer == null || localPlayer.IsAI || localPlayer.HealthController == null || !localPlayer.HealthController.IsAlive)
            {
                Reset();
                return;
            }

            var meds = localPlayer.HandsController as Player.MedsController;
            if (meds == null)
            {
                if (_activeHemoController != null)
                {
                    Reset();
                }
                return;
            }

            if (meds.Item == null || MedicHealPatch.BandAidHealActive || !IsCompoundItemActive(meds.Item))
            {
                Reset();
                return;
            }

            if (!HasBandageUsePrefab()) return;

            if (!ReferenceEquals(_activeHemoController, meds))
            {
                _activeHemoController = meds;
                if (!_medEffectNotified)
                {
                    _hemoStartTime = now;
                    _syringeSpeedAtStart = EffectiveSyringeAnimatorSpeed;
                    _syringePhaseSeconds = ExpectedSyringePhaseSeconds;
                }
                _syringeSpeedApplied = false;
                _bandageStageStarted = false;
                _cancelRequested = meds.Destroyed;
            }

            if (_cancelRequested || meds.Destroyed) return;

            if (!_syringeSpeedApplied)
            {
                _syringeSpeedApplied = true;
                var anim = _fiFirearmsAnimator?.GetValue(meds) as FirearmsAnimator;
                if (anim != null)
                {
                    try { anim.SetUseTimeMultiplier(_syringeSpeedAtStart); }
                    catch { }
                }
            }

            if (_bandageStageStarted) return;

            // Somente APÓS o término completo da seringa (~3.0s / speed), chama visualmente a bandagem + grito de dor
            if ((now - _hemoStartTime) >= _syringePhaseSeconds)
            {
                _bandageStageStarted = true;
                TrySwapMedsPrefabToBandage(localPlayer, meds);
                TryPlayPackingPainVoice(localPlayer);
            }
        }

        internal static void ApplyRemoteBandageSwap(Player observedPlayer, float bandageSpeed)
        {
            if (observedPlayer == null || observedPlayer.IsYourPlayer) return;
            if (!(observedPlayer.HandsController is Player.MedsController meds) || meds.Destroyed) return;
            TrySwapMedsPrefabToBandage(observedPlayer, meds, speedOverride: bandageSpeed, broadcastToNetwork: false);
        }

        private static void TrySwapMedsPrefabToBandage(Player player, Player.MedsController meds, float? speedOverride = null, bool broadcastToNetwork = true)
        {
            try
            {
                if (_fiControllerObject == null || _fiFirearmsAnimator == null)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning("[Item036] Swap seringa->bandagem abortado: reflexão de MedsController indisponível.");
                    return;
                }
                var pool = Singleton<PoolManagerClass>.Instance;
                var bandageKey = GetBandageUsePrefab();
                if (pool == null || bandageKey == null || string.IsNullOrEmpty(bandageKey.path))
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning("[Item036] Swap seringa->bandagem abortado: PoolManager ou UsePrefab da bandagem ausente.");
                    return;
                }

                var oldObj = _fiControllerObject.GetValue(meds) as GameObject;
                var oldAnim = _fiFirearmsAnimator.GetValue(meds) as FirearmsAnimator;
                if (oldObj == null)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning("[Item036] Swap seringa->bandagem abortado: _controllerObject atual nulo.");
                    return;
                }

                GameObject newObj = pool.method_2(bandageKey, PoolManagerClass.PoolsCategory.Raid);
                if (newObj == null)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item036] Swap seringa->bandagem abortado: prefab '{bandageKey.path}' retornou nulo do pool.");
                    return;
                }

                var usable = newObj.GetComponent<UsableHandsPrefab>();
                if (usable == null)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning("[Item036] Swap seringa->bandagem abortado: UsableHandsPrefab ausente no prefab de bandagem.");
                    AssetPoolObject.ReturnToPool(newObj);
                    return;
                }

                // Desvincula animador/prefab antigo da seringa e devolve ao pool ANTES do Init no player
                if (oldAnim != null)
                {
                    try { oldAnim.RemoveEventsConsumer(meds); } catch { }
                }

                AssetPoolObject.ReturnToPool(oldObj);

                // Init() cria FirearmsAnimator (firearmsAnimator_0) + AnimationEventsEmitter em WeaponPrefab.method_2
                usable.Init(player, true);
                usable.ObjectInHands = new GClass2086();

                WeaponPrefab weaponPrefab = usable;
                if (weaponPrefab.FirearmsAnimator == null)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning("[Item036] Swap seringa->bandagem abortado: FirearmsAnimator nulo após UsableHandsPrefab.Init.");
                    AssetPoolObject.ReturnToPool(newObj);
                    return;
                }

                newObj.transform.SetPositionAndRotation(player.PlayerBones.Ribcage.Original.position, player.HandsRotation);
                newObj.SetActive(true);

                _fiControllerObject.SetValue(meds, newObj);
                _fiHandsHierarchy?.SetValue(meds, weaponPrefab.Hierarchy);
                _fiObjectInHandsAnimator?.SetValue(meds, weaponPrefab.FirearmsAnimator);
                _fiAnimEventsEmitter?.SetValue(meds, weaponPrefab.AnimationEventsEmitter);
                meds.WeaponRoot = player.PlayerBones.WeaponRoot.Original;

                player.UpdateBonesOnWeaponChange(weaponPrefab.Hierarchy);

                if (player.ProceduralWeaponAnimation != null)
                {
                    player.ProceduralWeaponAnimation.ClearPreviousWeapon();
                    player.ProceduralWeaponAnimation.InitTransforms(weaponPrefab.Hierarchy);
                    weaponPrefab.ObjectInHands.AfterGetFromPoolInit(player.ProceduralWeaponAnimation, null, player.IsYourPlayer);
                }

                var newAnim = weaponPrefab.FirearmsAnimator;
                _fiFirearmsAnimator.SetValue(meds, newAnim);
                newAnim.AddEventsConsumer(meds);
                newAnim.SkipTime(0.0001f);
                player.HandsAnimator = newAnim;

                var sound = newObj.GetComponent<BaseSoundPlayer>();
                if (sound != null)
                {
                    sound.Init(meds, player.PlayerBones.WeaponRoot, player);
                }

                float bandageSpeed = speedOverride.HasValue
                    ? Mathf.Clamp(speedOverride.Value, 0.35f, 2.5f)
                    : Mathf.Clamp(2.0f / Mathf.Max(0.5f, EffectiveBandageStageSeconds), 0.35f, 2.5f);
                newAnim.SetAnimationSpeed(1f);
                newAnim.SetPointOfViewOnSpawn(player.PointOfView);
                newAnim.SetUseTimeMultiplier(bandageSpeed);
                newAnim.SetAnimationVariant(0);
                newAnim.SetActiveParam(active: true, resetLeftHand: false);

                if (broadcastToNetwork && player.IsYourPlayer && !string.IsNullOrEmpty(player.ProfileId))
                {
                    BandAidNetworkHandler.SendHemostaticBandageAnimPacket(player.ProfileId, bandageSpeed);
                }

                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo($"[Item036] Swap seringa -> bandagem aplicado ({meds.Item?.ShortName.Localized()}, 3P={!player.IsYourPlayer}).");
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item036] Fallback no swap seringa->bandagem do hemostático: {ex.Message}");
            }
        }

        private static void TryPlayPackingPainVoice(Player localPlayer)
        {
            if (TRLImmersiveCombatMedicinePlugin.ConfigHemostaticPainVoiceEnabled == null
                || !TRLImmersiveCombatMedicinePlugin.ConfigHemostaticPainVoiceEnabled.Value)
            {
                return;
            }

            bool respectPk = TRLImmersiveCombatMedicinePlugin.ConfigSurgeryPainVoiceRespectPainkiller == null
                || TRLImmersiveCombatMedicinePlugin.ConfigSurgeryPainVoiceRespectPainkiller.Value;
            if (respectPk && localPlayer.HealthController.FindExistingEffect<GInterface349>(EBodyPart.Common) != null)
            {
                return;
            }

            try { localPlayer.Speaker?.Play(EPhraseTrigger.OnAgony, localPlayer.HealthStatus, true); }
            catch { }
        }

        internal static void Reset()
        {
            _activeHemoController = null;
            _compoundMedkitItem = null;
            _hemoStartTime = 0f;
            _syringePhaseSeconds = BaseSyringeSeconds;
            _syringeSpeedAtStart = 1f;
            _syringeSpeedApplied = false;
            _bandageStageStarted = false;
            _medEffectNotified = false;
            _cancelRequested = false;
        }
    }

    internal static class MedEffectDurationHelper
    {
        /// <summary>
        /// Estende o tempo de trabalho do MedEffect usando AddWorkTime para manter WorkStateTime
        /// e Float_12 sincronizados mesmo quando DelayTime == 0 (MedicalStartDelay == 0).
        /// </summary>
        internal static void ApplyTargetWorkTime(ActiveHealthController.GClass3008 eff, float targetWorkSeconds)
        {
            if (eff == null || targetWorkSeconds <= 0f || float.IsInfinity(targetWorkSeconds)) return;
            float current = eff.WorkStateTime;
            if (targetWorkSeconds <= current + 0.01f) return;

            if (eff.State == EEffectState.Started)
            {
                eff.AddWorkTime(targetWorkSeconds - current, reset: false);
            }
            else if (eff.State == EEffectState.Added)
            {
                eff.AddWorkTime(targetWorkSeconds, reset: false);
            }
        }
    }

    /// <summary>
    /// Garante pré-carregamento dos prefabs de bandagem estéril e CALOK-B nos pools da Raid,
    /// permitindo que a animação visual da bandagem toque mesmo se o jogador não carregar o item físico.
    /// </summary>
    [HarmonyPatch(typeof(PoolManagerClass), nameof(PoolManagerClass.RegisterLoadBundlesAndCreatePools))]
    internal static class BleedingPoolPreloadPatch
    {
        [HarmonyPrefix]
        static void Prefix(PoolManagerClass.PoolsCategory poolsCategory, ref ResourceKey[] resources)
        {
            if (poolsCategory != PoolManagerClass.PoolsCategory.Raid || resources == null) return;
            HemostaticImmersionDriver.AppendPreloadKeys(ref resources);
        }
    }

    /// <summary>
    /// Mantém a velocidade configurada da etapa da seringa quando o vanilla aplica +0.2x em membros quase cheios.
    /// </summary>
    [HarmonyPatch(typeof(Player.MedsController.ObservedMedsControllerClass), "method_5")]
    internal static class ObservedMedsCompoundSpeedPatch
    {
        [HarmonyPostfix]
        static void Postfix(Player.MedsController.ObservedMedsControllerClass __instance)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
            if (MedicHealPatch.BandAidHealActive) return;

            var meds = __instance?.MedsController_0;
            if (meds == null) return;

            var main = Singleton<GameWorld>.Instance?.MainPlayer;
            if (main == null || main.IsAI || !ReferenceEquals(main.HandsController, meds)) return;

            HemostaticImmersionDriver.ApplySyringeAnimatorSpeedIfActive(meds);
        }
    }

    /// <summary>
    /// Impede transição tardia da seringa para bandagem durante os 600ms de cancelamento
    /// (MedsController.Remove / HideWeapon). O MedEffect já permanece ativo até o final da
    /// bandagem e é cancelado pelo fluxo nativo (Bool_2 = true), preservando HeavyBleeding.
    /// </summary>
    [HarmonyPatch(typeof(Player.MedsController), nameof(Player.MedsController.Remove))]
    internal static class ObservedMedsCancelRemovePatch
    {
        [HarmonyPrefix]
        static void Prefix(Player.MedsController __instance)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
            HemostaticImmersionDriver.NotifyCancelRequested(__instance);
        }
    }

    [HarmonyPatch(typeof(Player.MedsController.ObservedMedsControllerClass), "HideWeapon")]
    internal static class ObservedMedsCancelHidePatch
    {
        [HarmonyPrefix]
        static void Prefix(Player.MedsController.ObservedMedsControllerClass __instance)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
            HemostaticImmersionDriver.NotifyCancelRequested(__instance?.MedsController_0);
        }
    }

    /// <summary>
    /// Troca o UsableHandsPrefab em PoolManagerClass.CreateItemUsablePrefabAsync quando um Medkit
    /// do MainPlayer vai tratar HeavyBleeding:
    /// - Sempre usa prefab do CALOK-B em qualquer parte do corpo (sem aplicar torniquete).
    /// Fallback silencioso para o prefab original do Medkit se o bundle não estiver disponível no pool.
    /// </summary>
    [HarmonyPatch(typeof(PoolManagerClass), nameof(PoolManagerClass.CreateItemUsablePrefabAsync))]
    internal static class MedkitHeavyBleedPrefabSwapPatch
    {
        [HarmonyPrefix]
        static bool Prefix(PoolManagerClass __instance, Item item, IPlayer player, ref Task<GameObject> __result)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return true;
            if (MedicHealPatch.BandAidHealActive) return true;

            if (item == null || !(item is MedKitItemClass)) return true;
            if (!(player is Player p) || !p.IsYourPlayer || p.IsAI) return true;

            var activeHc = p.ActiveHealthController;
            if (activeHc == null) return true;

            if (!activeHc.TryGetBodyPartToApply(item, EBodyPart.Common, out var targetPart) || !targetPart.HasValue)
                return true;

            if (!RealisticBleedingPatches.IsMedkitQualifyingForHeavyBleed(activeHc, item, targetPart.Value))
                return true;

            HemostaticImmersionDriver.MarkCompoundMedkitItem(item);

            if (TRLImmersiveCombatMedicinePlugin.ConfigMedkitSwapPrefabEnabled == null
                || !TRLImmersiveCombatMedicinePlugin.ConfigMedkitSwapPrefabEnabled.Value) return true;

            var altKey = HemostaticImmersionDriver.GetCalokUsePrefab();
            if (altKey == null || string.IsNullOrEmpty(altKey.path)) return true;

            try
            {
                GameObject go = __instance.method_2(altKey, PoolManagerClass.PoolsCategory.Raid);
                if (go == null) return true;

                UsableHandsPrefab comp = go.GetComponent<UsableHandsPrefab>();
                if (comp == null) return true;

                comp.Init(player, player != null);
                comp.ObjectInHands = new GClass2086();
                __result = Task.FromResult(go);
                return false;
            }
            catch
            {
                return true;
            }
        }
    }

    /// <summary>
    /// Define o WorkStateTime do MedEffect do Hemostático (CALOK-B) — e do Medkit quando estiver
    /// tratando HeavyBleeding — para: (duração normal da seringa / speed) + (duração da etapa visual da bandagem),
    /// mantendo a seringa em velocidade normal antes do swap e sincronizando Float_12 via AddWorkTime.
    /// </summary>
    [HarmonyPatch(typeof(ActiveHealthController), nameof(ActiveHealthController.DoMedEffect))]
    internal static class HemostaticMedEffectDurationPatch
    {
        [HarmonyPostfix]
        static void Postfix(ActiveHealthController __instance, Item item, IEffect __result)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
            if (MedicHealPatch.BandAidHealActive) return;
            if (!(__result is ActiveHealthController.GClass3008 medEff) || item == null) return;
            if (!HemostaticImmersionDriver.HasBandageUsePrefab()) return;

            var player = TourniquetManager.ResolvePlayerByHealthController(__instance);
            if (player == null || !player.IsYourPlayer || player.IsAI) return;

            bool isHemo = RealisticBleedingPatches.IsHemostaticItem(item);
            bool isHeavyMedkit = false;
            if (!isHemo && item is MedKitItemClass)
            {
                isHeavyMedkit = RealisticBleedingPatches.IsMedkitQualifyingForHeavyBleed(__instance, item, medEff.BodyPart);
                HemostaticImmersionDriver.MarkCompoundMedkitItem(isHeavyMedkit ? item : null);
            }

            if (!isHemo && !isHeavyMedkit) return;

            try
            {
                float syringeSeconds = HemostaticImmersionDriver.ExpectedSyringePhaseSeconds;
                float totalCompoundSeconds = syringeSeconds + HemostaticImmersionDriver.EffectiveBandageStageSeconds;
                float targetWork = Mathf.Max(medEff.WorkStateTime, totalCompoundSeconds - Mathf.Max(0f, medEff.DelayTime));
                MedEffectDurationHelper.ApplyTargetWorkTime(medEff, targetWork);
                HemostaticImmersionDriver.NotifyMedEffectStarted(syringeSeconds);
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item036] Falha ao ajustar WorkStateTime do hemostático: {ex.Message}");
            }
        }
    }
}
