using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using EFT.Interactive;
using EFT.InventoryLogic;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Item 040 / Item 043 — Suporte completo da Bolsa de Sangue (67b100d00000000000000001):
    /// 1. Trava definitiva da animação de seringa (AnimationVariant = 1) nos 5 pontos exatos de sorteio/alternância:
    ///    - Item.GetRandomAnimationVariant() (sorteio inicial 1ª pessoa);
    ///    - Player.MedsController.smethod_10 e ObservedMedsControllerClass.method_6 (modo contínuo 1ª pessoa);
    ///    - Fika CoopObservedMedsController+ObservedMedsOperation.ObservedStart e HealthController_EffectRemovedEvent (3ª pessoa FIKA);
    ///    - Guard condicional no Animator ("USE TO OUT S" -> "OUT TO USE S") em modo contínuo da Salewa.
    /// 2. Substituição visual 3D completa em 1ª e 3ª pessoa (FIKA):
    ///    - Oculta TODOS os renderers (todos os LODs) do estojo/bandagem e desabilita TODOS os LODGroup do rootGo,
    ///      mantendo-os desligados em LateUpdate() contra reabilitação por LODGroup / PlayerBody.UpdatePlayerRenders;
    ///    - Preserva a seringa visível e restaura 100% os renderers e LODGroups no pooling para Salewa/AI-2 vanilla;
    ///    - Pula acoplamento visual no FIKA Headless mantendo física sólida de drop (TRL_BloodBag_PhysCollider em LootLayer).
    /// </summary>
    internal sealed class BloodBagLiveAnchorUpdater : MonoBehaviour
    {
        private static readonly int _hashUseToOutSyringe = Animator.StringToHash("Hands.USE TO OUT S");
        private static readonly int _hashUseToOutSyringeShort = Animator.StringToHash("USE TO OUT S");
        private static readonly int _hashOutToUseSyringe = Animator.StringToHash("Hands.OUT TO USE S");
        private static readonly int _hashOutToUseSyringeShort = Animator.StringToHash("OUT TO USE S");

        public GameObject OwnerRootGo;
        public Player.MedsController OwnerMeds;
        public FirearmsAnimator OwnerFirearmsAnim;
        public Animator OwnerUnityAnim;
        public List<Renderer> HiddenCaseRenderers;
        public List<LODGroup> DisabledLodGroups;
        public bool ForceSyringeVariant;
        public bool IsThirdPerson;
        public Vector3 BaseLocalPos;
        public Vector3 BaseLocalEuler;
        public float BaseScale = 1f;
        private float _lastContinuousFixTime;

        private void LateUpdate()
        {
            if (OwnerRootGo == null || !OwnerRootGo.activeInHierarchy)
            {
                if (gameObject.activeSelf) gameObject.SetActive(false);
                return;
            }

            // REV-043-03: reforça desativação de TODOS os LODs e LODGroups a cada frame (vence LODGroup / UpdatePlayerRenders em 3P)
            if (DisabledLodGroups != null)
            {
                for (int i = 0; i < DisabledLodGroups.Count; i++)
                {
                    var lod = DisabledLodGroups[i];
                    if (lod != null && lod.enabled) lod.enabled = false;
                }
            }

            if (HiddenCaseRenderers != null)
            {
                for (int i = 0; i < HiddenCaseRenderers.Count; i++)
                {
                    var r = HiddenCaseRenderers[i];
                    if (r != null && r.enabled) r.enabled = false;
                }
            }

            // REV-043-04: modo contínuo da Salewa — trava variante = 1 e evita transição "USE TO OUT S" -> bandagem
            if (ForceSyringeVariant && OwnerMeds != null)
            {
                if (OwnerMeds._animationVariant != 1)
                {
                    OwnerMeds._animationVariant = 1;
                    OwnerFirearmsAnim?.SetAnimationVariant(1);
                }

                if (OwnerUnityAnim != null && OwnerFirearmsAnim != null && !OwnerUnityAnim.IsInTransition(1)
                    && (Time.time - _lastContinuousFixTime) >= 0.25f)
                {
                    try
                    {
                        if (OwnerUnityAnim.GetBool(WeaponAnimationSpeedControllerClass.BOOL_NEXT_LIMB))
                        {
                            AnimatorStateInfo st = OwnerUnityAnim.GetCurrentAnimatorStateInfo(1);
                            if ((st.fullPathHash == _hashUseToOutSyringe || st.shortNameHash == _hashUseToOutSyringeShort)
                                && st.normalizedTime >= 0.50f)
                            {
                                int targetHash = OwnerUnityAnim.HasState(1, _hashOutToUseSyringe)
                                    ? _hashOutToUseSyringe
                                    : _hashOutToUseSyringeShort;
                                if (OwnerUnityAnim.HasState(1, targetHash))
                                {
                                    _lastContinuousFixTime = Time.time;
                                    OwnerFirearmsAnim.SetAnimationVariant(1);
                                    OwnerUnityAnim.CrossFadeInFixedTime(targetHash, 0.12f, 1, 0f);
                                    OwnerFirearmsAnim.SetActiveParam(active: true, resetLeftHand: false);
                                    OwnerFirearmsAnim.SetNextLimb(value: false);
                                }
                            }
                        }
                    }
                    catch { }
                }
            }

            if (IsThirdPerson)
            {
                // Em 3ª pessoa, usa exclusivamente o encaixe ancorado no osso do estojo (sem aplicar offsets calibrados de 1ª pessoa)
                transform.localPosition = BaseLocalPos;
                transform.localEulerAngles = BaseLocalEuler;
                transform.localScale = new Vector3(BaseScale, BaseScale, BaseScale);
            }
            else
            {
                float offX = TRLImmersiveCombatMedicinePlugin.ConfigBloodBagPosX?.Value ?? 0f;
                float offY = TRLImmersiveCombatMedicinePlugin.ConfigBloodBagPosY?.Value ?? 0f;
                float offZ = TRLImmersiveCombatMedicinePlugin.ConfigBloodBagPosZ?.Value ?? 0f;
                float rotX = TRLImmersiveCombatMedicinePlugin.ConfigBloodBagRotX?.Value ?? 0f;
                float rotY = TRLImmersiveCombatMedicinePlugin.ConfigBloodBagRotY?.Value ?? 0f;
                float rotZ = TRLImmersiveCombatMedicinePlugin.ConfigBloodBagRotZ?.Value ?? 0f;
                float scaleMult = TRLImmersiveCombatMedicinePlugin.ConfigBloodBagScale?.Value ?? 1f;

                transform.localPosition = BaseLocalPos + new Vector3(offX, offY, offZ);
                transform.localEulerAngles = BaseLocalEuler + new Vector3(rotX, rotY, rotZ);
                float finalScale = BaseScale * scaleMult;
                transform.localScale = new Vector3(finalScale, finalScale, finalScale);
            }
        }
    }

    internal static class BloodBagVisualCore
    {
        public const string BloodBagTpl = "67b100d00000000000000001";
        private const string VisualObjectName = "TRL_ICM_BloodBag_Visual";
        private const float TargetBagMaxDim = 0.20f;

        // Valores calibrados no jogo embutidos como padrão oficial (ajustáveis via sliders F12):
        internal static readonly Vector3 CalibratedPosOffset = new Vector3(-0.08169014f, -0.09859154f, 0.01267604f);
        internal static readonly Vector3 CalibratedRotOffset = new Vector3(-174.0845f, 38.87324f, -84.50705f);
        internal const float CalibratedScaleMult = 1.0f;

        private static readonly string[] SyringeKeywords =
        {
            "syringe", "shpric", "shpriz", "needle", "plunger", "ampul", "injector", "syr"
        };

        internal static readonly FieldInfo FiFirearmsAnimator =
            AccessTools.Field(typeof(Player.AbstractHandsController), "FirearmsAnimator");

        private static readonly FieldInfo _fiPlayer =
            AccessTools.Field(typeof(Player.ItemHandsController), "_player");

        private static bool _logged1PRenderers;
        private static bool _logged3PRenderers;
        private static Type _cachedFikaObservedMedsType;
        private static Type _cachedFikaObservedMedsOpType;

        internal static bool IsBloodBag(Item item)
        {
            return item != null && string.Equals(item.TemplateId.ToString(), BloodBagTpl, StringComparison.Ordinal);
        }

        /// <summary>
        /// REV-043-01: retorna true apenas quando a Bolsa de Sangue usa base com >1 variante (ex.: Salewa = 2),
        /// garantindo compatibilidade universal tanto com base Salewa quanto com base AI-2.
        /// </summary>
        internal static bool NeedsSyringeVariantLock(Item item)
        {
            if (!IsBloodBag(item)) return false;
            return item.TryGetItemComponent<AnimationVariantsComponent>(out var comp)
                && comp != null
                && comp.VariantsNumber > 1;
        }

        internal static Type ResolveFikaObservedMedsType()
        {
            if (_cachedFikaObservedMedsType != null) return _cachedFikaObservedMedsType;

            _cachedFikaObservedMedsType = AccessTools.TypeByName("Fika.Core.Coop.ObservedClasses.CoopObservedMedsController");
            if (_cachedFikaObservedMedsType != null) return _cachedFikaObservedMedsType;

            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (asm == null) continue;
                var name = asm.GetName().Name;
                if (string.IsNullOrEmpty(name) || !name.StartsWith("Fika", StringComparison.OrdinalIgnoreCase)) continue;
                var t = asm.GetType("Fika.Core.Coop.ObservedClasses.CoopObservedMedsController", false);
                if (t != null)
                {
                    _cachedFikaObservedMedsType = t;
                    return _cachedFikaObservedMedsType;
                }
            }
            return null;
        }

        internal static Type ResolveFikaObservedMedsOperationType()
        {
            if (_cachedFikaObservedMedsOpType != null) return _cachedFikaObservedMedsOpType;
            var outer = ResolveFikaObservedMedsType();
            if (outer == null) return null;
            _cachedFikaObservedMedsOpType = outer.GetNestedType("ObservedMedsOperation", BindingFlags.NonPublic | BindingFlags.Public);
            return _cachedFikaObservedMedsOpType;
        }

        private static bool IsSyringeRenderer(Renderer r)
        {
            if (r == null) return false;
            string goName = r.gameObject.name.ToLowerInvariant();
            for (int i = 0; i < SyringeKeywords.Length; i++)
            {
                if (goName.Contains(SyringeKeywords[i])) return true;
            }
            var mat = r.sharedMaterial;
            if (mat != null && !string.IsNullOrEmpty(mat.name))
            {
                string matName = mat.name.ToLowerInvariant();
                for (int i = 0; i < SyringeKeywords.Length; i++)
                {
                    if (matName.Contains(SyringeKeywords[i])) return true;
                }
            }
            return false;
        }

        private static bool IsInsideOurVisual(Transform t)
        {
            while (t != null)
            {
                if (string.Equals(t.name, VisualObjectName, StringComparison.Ordinal)) return true;
                t = t.parent;
            }
            return false;
        }

        internal static void OnSpawnPrefix(Player.MedsController meds)
        {
            try
            {
                if (meds == null || !NeedsSyringeVariantLock(meds.Item)) return;
                meds._animationVariant = 1;
                (FiFirearmsAnimator?.GetValue(meds) as FirearmsAnimator)?.SetAnimationVariant(1);
            }
            catch { }
        }

        internal static void OnSpawnPostfix(Player.MedsController meds, bool isObservedThirdPerson)
        {
            try
            {
                if (meds?.Item == null) return;

                bool isBloodBag = IsBloodBag(meds.Item);
                bool forceSyringe = NeedsSyringeVariantLock(meds.Item);

                if (forceSyringe)
                {
                    try
                    {
                        meds._animationVariant = 1;
                        (FiFirearmsAnimator?.GetValue(meds) as FirearmsAnimator)?.SetAnimationVariant(1);
                    }
                    catch { }
                }

                // FIKA Headless: sem GPU/renderização — pula acoplamento visual 3D (mantém física de drop intacta)
                if (Application.isBatchMode || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                    return;

                var rootGo = meds.ControllerGameObject;
                if (rootGo == null) return;

                Transform leftHandPalm = FindLeftPalmBone(meds, rootGo, isObservedThirdPerson);
                var existingSwap = (leftHandPalm != null ? leftHandPalm.GetComponentInChildren<BloodBagLiveAnchorUpdater>(true) : null)
                    ?? rootGo.GetComponentInChildren<BloodBagLiveAnchorUpdater>(true);
                var allRenderers = rootGo.GetComponentsInChildren<Renderer>(true);
                var allLods = rootGo.GetComponentsInChildren<LODGroup>(true);

                // Pooling seguro: restaura 100% dos renderers e LODGroups quando o prefab for reutilizado por Salewa/AI-2 vanilla
                if (!isBloodBag)
                {
                    if (existingSwap != null)
                    {
                        existingSwap.gameObject.SetActive(false);
                        if (existingSwap.DisabledLodGroups != null)
                        {
                            for (int i = 0; i < existingSwap.DisabledLodGroups.Count; i++)
                            {
                                var lod = existingSwap.DisabledLodGroups[i];
                                if (lod != null) lod.enabled = true;
                            }
                        }
                        if (existingSwap.HiddenCaseRenderers != null)
                        {
                            for (int i = 0; i < existingSwap.HiddenCaseRenderers.Count; i++)
                            {
                                var hr = existingSwap.HiddenCaseRenderers[i];
                                if (hr != null) hr.enabled = true;
                            }
                        }
                        foreach (var lod in allLods)
                        {
                            if (lod != null && !IsInsideOurVisual(lod.transform)) lod.enabled = true;
                        }
                        foreach (var r in allRenderers)
                        {
                            if (r == null || IsInsideOurVisual(r.transform)) continue;
                            r.enabled = true;
                        }
                    }
                    return;
                }

                // REV-043-03: desabilita TODOS os LODGroups do prefab base para impedir reativação de LODs da Salewa em 3P
                var disabledLodGroups = new List<LODGroup>();
                foreach (var lod in allLods)
                {
                    if (lod == null || IsInsideOurVisual(lod.transform)) continue;
                    lod.enabled = false;
                    disabledLodGroups.Add(lod);
                }

                // Oculta TODOS os renderers do estojo/bandagem (todos os LODs), preservando a seringa visível
                var hiddenCaseRenderers = new List<Renderer>();
                bool shouldLog = isObservedThirdPerson ? !_logged3PRenderers : !_logged1PRenderers;
                var diagParts = shouldLog ? new List<string>() : null;

                foreach (var r in allRenderers)
                {
                    if (r == null || IsInsideOurVisual(r.transform)) continue;
                    if (IsSyringeRenderer(r))
                    {
                        r.enabled = true;
                        diagParts?.Add($"{r.gameObject.name}[KEEP-SYRINGE]");
                    }
                    else
                    {
                        r.enabled = false;
                        hiddenCaseRenderers.Add(r);
                        diagParts?.Add($"{r.gameObject.name}[HIDE-CASE]");
                    }
                }

                if (diagParts != null)
                {
                    if (isObservedThirdPerson) _logged3PRenderers = true;
                    else _logged1PRenderers = true;
                    TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo(
                        $"[Item043] BloodBag {(isObservedThirdPerson ? "3P-FIKA" : "1P")} Swap: hiddenRenderers={hiddenCaseRenderers.Count}, disabledLODs={disabledLodGroups.Count} | {string.Join(", ", diagParts)}");
                }

                if (existingSwap != null)
                {
                    existingSwap.OwnerRootGo = rootGo;
                    existingSwap.OwnerMeds = meds;
                    existingSwap.OwnerFirearmsAnim = FiFirearmsAnimator?.GetValue(meds) as FirearmsAnimator;
                    existingSwap.OwnerUnityAnim = rootGo.GetComponentInChildren<Animator>();
                    existingSwap.HiddenCaseRenderers = hiddenCaseRenderers;
                    existingSwap.DisabledLodGroups = disabledLodGroups;
                    existingSwap.ForceSyringeVariant = forceSyringe;
                    existingSwap.IsThirdPerson = isObservedThirdPerson;
                    existingSwap.gameObject.SetActive(true);
                    return;
                }

                // Prefere um renderer do estojo (ex.: salewa_mesh) como referência de osso/escala
                Renderer primaryCaseRenderer = hiddenCaseRenderers.FirstOrDefault(r =>
                        r != null && (r.gameObject.name.IndexOf("salewa", StringComparison.OrdinalIgnoreCase) >= 0
                            || r.gameObject.name.IndexOf("ai2", StringComparison.OrdinalIgnoreCase) >= 0))
                    ?? (hiddenCaseRenderers.Count > 0 ? hiddenCaseRenderers[0] : (allRenderers.Length > 0 ? allRenderers[0] : null));

                Vector3 caseLocalCenter = Vector3.zero;
                Transform caseRootBone = primaryCaseRenderer != null ? primaryCaseRenderer.transform : rootGo.transform;

                if (primaryCaseRenderer is SkinnedMeshRenderer smr)
                {
                    caseLocalCenter = smr.localBounds.center;
                    if (smr.rootBone != null) caseRootBone = smr.rootBone;
                }
                else if (primaryCaseRenderer != null)
                {
                    var mf = primaryCaseRenderer.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null)
                    {
                        caseLocalCenter = mf.sharedMesh.bounds.center;
                    }
                }

                Transform anchorTransform = isObservedThirdPerson
                    ? caseRootBone
                    : (leftHandPalm != null ? leftHandPalm : caseRootBone);

                int targetLayer = primaryCaseRenderer != null ? primaryCaseRenderer.gameObject.layer : rootGo.layer;
                if (!Singleton<PoolManagerClass>.Instantiated) return;

                var pooledObj = Singleton<PoolManagerClass>.Instance.CreateItem(meds.Item, false);
                if (pooledObj == null) return;

                var visualObj = UnityEngine.Object.Instantiate(pooledObj);
                AssetPoolObject.ReturnToPool(pooledObj, true);

                visualObj.name = VisualObjectName;

                foreach (var apo in visualObj.GetComponentsInChildren<AssetPoolObject>(true))
                    UnityEngine.Object.Destroy(apo);
                foreach (var col in visualObj.GetComponentsInChildren<Collider>(true))
                    UnityEngine.Object.Destroy(col);
                foreach (var rb in visualObj.GetComponentsInChildren<Rigidbody>(true))
                    UnityEngine.Object.Destroy(rb);
                foreach (var lod in visualObj.GetComponentsInChildren<LODGroup>(true))
                    lod.enabled = false;

                SetActiveAndLayerRecursive(visualObj.transform, targetLayer);

                var bagRenderers = visualObj.GetComponentsInChildren<Renderer>(true);
                bool hasBagBounds = false;
                Bounds bagBounds = default;
                foreach (var br in bagRenderers)
                {
                    if (br == null) continue;
                    br.enabled = true;
                    br.forceRenderingOff = false;
                    if (br is SkinnedMeshRenderer bSmr) bSmr.updateWhenOffscreen = true;
                    if (!hasBagBounds) { bagBounds = br.bounds; hasBagBounds = true; }
                    else bagBounds.Encapsulate(br.bounds);
                }

                float autoScale = 1f;
                Vector3 bagLocalCenter = Vector3.zero;
                if (hasBagBounds)
                {
                    bagLocalCenter = visualObj.transform.InverseTransformPoint(bagBounds.center);
                    float bagMaxDim = Mathf.Max(bagBounds.size.x, Mathf.Max(bagBounds.size.y, bagBounds.size.z));
                    if (bagMaxDim > 0.001f)
                    {
                        autoScale = Mathf.Clamp(TargetBagMaxDim / bagMaxDim, 0.25f, 2.5f);
                    }
                }

                Vector3 baseLocalPos = isObservedThirdPerson
                    ? (caseLocalCenter - (bagLocalCenter * autoScale))
                    : (-(bagLocalCenter * autoScale) + CalibratedPosOffset);
                Vector3 baseLocalEuler = isObservedThirdPerson
                    ? Vector3.zero
                    : CalibratedRotOffset;
                float baseScale = isObservedThirdPerson
                    ? autoScale
                    : (autoScale * CalibratedScaleMult);

                visualObj.transform.SetParent(anchorTransform, false);
                visualObj.transform.localPosition = baseLocalPos;
                visualObj.transform.localEulerAngles = baseLocalEuler;
                visualObj.transform.localScale = new Vector3(baseScale, baseScale, baseScale);

                var updater = visualObj.GetComponent<BloodBagLiveAnchorUpdater>() ?? visualObj.AddComponent<BloodBagLiveAnchorUpdater>();
                updater.OwnerRootGo = rootGo;
                updater.OwnerMeds = meds;
                updater.OwnerFirearmsAnim = FiFirearmsAnimator?.GetValue(meds) as FirearmsAnimator;
                updater.OwnerUnityAnim = rootGo.GetComponentInChildren<Animator>();
                updater.HiddenCaseRenderers = hiddenCaseRenderers;
                updater.DisabledLodGroups = disabledLodGroups;
                updater.ForceSyringeVariant = forceSyringe;
                updater.IsThirdPerson = isObservedThirdPerson;
                updater.BaseLocalPos = baseLocalPos;
                updater.BaseLocalEuler = baseLocalEuler;
                updater.BaseScale = baseScale;
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item043] Erro no swap visual da Bolsa de Sangue: {ex.Message}");
            }
        }

        private static Transform FindLeftPalmBone(Player.MedsController meds, GameObject rootGo, bool preferThirdPersonBone)
        {
            if (preferThirdPersonBone)
            {
                try
                {
                    var player = _fiPlayer?.GetValue(meds) as Player;
                    if (player?.PlayerBones?.LeftPalm != null)
                        return player.PlayerBones.LeftPalm;
                }
                catch { }
            }

            try
            {
                var hierarchy = meds.HandsHierarchy;
                if (hierarchy != null && hierarchy.Self != null)
                {
                    var found = FindBoneByName(hierarchy.Self, "humanlpalm") ?? FindBoneByName(hierarchy.Self, "lpalm");
                    if (found != null) return found;
                }
            }
            catch { }

            if (rootGo != null)
            {
                var searchRoot = rootGo.transform.parent != null ? rootGo.transform.parent : rootGo.transform;
                var found = FindBoneByName(searchRoot, "humanlpalm") ?? FindBoneByName(searchRoot, "lpalm");
                if (found != null) return found;
            }

            try
            {
                var player = _fiPlayer?.GetValue(meds) as Player;
                if (player?.PlayerBones?.LeftPalm != null)
                    return player.PlayerBones.LeftPalm;
            }
            catch { }

            return null;
        }

        private static Transform FindBoneByName(Transform root, string lowerSubstring)
        {
            if (root == null) return null;
            if (root.name.ToLowerInvariant().Contains(lowerSubstring)) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                var res = FindBoneByName(root.GetChild(i), lowerSubstring);
                if (res != null) return res;
            }
            return null;
        }

        private static void SetActiveAndLayerRecursive(Transform t, int layer)
        {
            t.gameObject.SetActive(true);
            t.gameObject.layer = layer;
            for (int i = 0; i < t.childCount; i++)
                SetActiveAndLayerRecursive(t.GetChild(i), layer);
        }
    }

    // =========================================================================
    // ITEM 043 — OS 5 PONTOS DE TRAVA DE ANIMAÇÃO DE SERINGA (1P + FIKA 3P)
    // =========================================================================

    /// <summary>Ponto 1: Sorteio inicial em Item.GetRandomAnimationVariant() (método de extensão chamado em Player.cs:7248).</summary>
    [HarmonyPatch]
    internal static class BloodBagRandomVariantPatch
    {
        [HarmonyTargetMethod]
        static MethodBase TargetMethod()
        {
            var flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
            foreach (var t in typeof(Item).Assembly.GetTypes())
            {
                if (t == null || !t.IsClass) continue;
                var m = t.GetMethod("GetRandomAnimationVariant", flags);
                if (m != null && m.ReturnType == typeof(int))
                {
                    var ps = m.GetParameters();
                    if (ps.Length == 1 && ps[0].ParameterType == typeof(Item))
                    {
                        return m;
                    }
                }
            }
            return null;
        }

        [HarmonyPrefix]
        static bool Prefix(Item item, ref int __result)
        {
            if (BloodBagVisualCore.NeedsSyringeVariantLock(item))
            {
                __result = 1;
                return false;
            }
            return true;
        }
    }

    /// <summary>Ponto 2: Alternância em modo contínuo (Player.MedsController.smethod_10).</summary>
    [HarmonyPatch(typeof(Player.MedsController), "smethod_10")]
    internal static class BloodBagContinuousSmethod10LockPatch
    {
        [HarmonyPostfix]
        static void Postfix(Player.MedsController controller)
        {
            if (controller == null || !BloodBagVisualCore.NeedsSyringeVariantLock(controller.Item)) return;
            controller._animationVariant = 1;
            (BloodBagVisualCore.FiFirearmsAnimator?.GetValue(controller) as FirearmsAnimator)?.SetAnimationVariant(1);
        }
    }

    /// <summary>Ponto 3: Alternância entre membros (Player.MedsController.ObservedMedsControllerClass.method_6).</summary>
    [HarmonyPatch(typeof(Player.MedsController.ObservedMedsControllerClass), "method_6")]
    internal static class BloodBagContinuousMethod6LockPatch
    {
        private static readonly FieldInfo _fiInt0 =
            AccessTools.Field(typeof(Player.MedsController.ObservedMedsControllerClass), "int_0");

        [HarmonyPostfix]
        static void Postfix(Player.MedsController.ObservedMedsControllerClass __instance)
        {
            var meds = __instance?.MedsController_0;
            if (meds == null || !BloodBagVisualCore.NeedsSyringeVariantLock(meds.Item)) return;
            try { _fiInt0?.SetValue(__instance, 1); } catch { }
            meds._animationVariant = 1;
            (BloodBagVisualCore.FiFirearmsAnimator?.GetValue(meds) as FirearmsAnimator)?.SetAnimationVariant(1);
        }
    }

    /// <summary>
    /// Pontos 4 e 5 (FIKA 3ª pessoa): CoopObservedMedsController+ObservedMedsOperation.ObservedStart
    /// e HealthController_EffectRemovedEvent — corrige o bug onde o FIKA sorteava Random.Range(0, 2)
    /// e incrementava ++this.animation ignorando o AnimationVariant do pacote!
    /// </summary>
    [HarmonyPatch]
    internal static class BloodBagFikaObservedOperationVariantPatch
    {
        private static FieldInfo _fiObservedController;
        private static FieldInfo _fiAnimation;

        static bool Prepare() => TargetMethods().Any();

        static IEnumerable<MethodBase> TargetMethods()
        {
            var opType = BloodBagVisualCore.ResolveFikaObservedMedsOperationType();
            if (opType == null) yield break;

            _fiObservedController = AccessTools.Field(opType, "observedMedsController");
            _fiAnimation = AccessTools.Field(opType, "animation");

            var mStart = AccessTools.Method(opType, "ObservedStart");
            if (mStart != null) yield return mStart;

            var mRemoved = AccessTools.Method(opType, "HealthController_EffectRemovedEvent");
            if (mRemoved != null) yield return mRemoved;
        }

        [HarmonyPostfix]
        static void Postfix(object __instance)
        {
            try
            {
                if (__instance == null || _fiObservedController == null) return;
                var meds = _fiObservedController.GetValue(__instance) as Player.MedsController;
                if (meds == null || !BloodBagVisualCore.NeedsSyringeVariantLock(meds.Item)) return;

                _fiAnimation?.SetValue(__instance, 1);
                meds._animationVariant = 1;
                (BloodBagVisualCore.FiFirearmsAnimator?.GetValue(meds) as FirearmsAnimator)?.SetAnimationVariant(1);
            }
            catch { }
        }
    }

    // =========================================================================
    // FÍSICA DE DROP NO CHÃO (HOST, CONVIDADO E HEADLESS)
    // =========================================================================

    [HarmonyPatch(typeof(GameWorld), nameof(GameWorld.CreateLootWithRigidbody))]
    internal static class BloodBagLootPhysicsPatch
    {
        [HarmonyPrefix]
        static void Prefix(GameObject lootObject, Item item)
        {
            try
            {
                if (lootObject == null || !BloodBagVisualCore.IsBloodBag(item)) return;
                EnsurePhysicalLootChildCollider(lootObject);
            }
            catch { }
        }

        [HarmonyPostfix]
        static void Postfix(Item item, LootItem __result)
        {
            try
            {
                if (__result == null || !BloodBagVisualCore.IsBloodBag(item)) return;
                var rb = __result.RigidBody;
                if (rb != null)
                {
                    rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
                }
            }
            catch { }
        }

        private static void EnsurePhysicalLootChildCollider(GameObject lootObject)
        {
            var existing = lootObject.transform.Find("TRL_BloodBag_PhysCollider");
            if (existing != null)
            {
                existing.gameObject.layer = (int)LayerMaskClass.LootLayer;
                var exBox = existing.GetComponent<BoxCollider>();
                if (exBox != null) { exBox.enabled = true; exBox.isTrigger = false; }
                return;
            }

            var child = new GameObject("TRL_BloodBag_PhysCollider");
            child.layer = (int)LayerMaskClass.LootLayer;
            child.transform.SetParent(lootObject.transform, false);
            child.transform.localPosition = Vector3.zero;
            child.transform.localRotation = Quaternion.identity;
            child.transform.localScale = Vector3.one;

            var box = child.AddComponent<BoxCollider>();
            box.isTrigger = false;
            box.center = Vector3.zero;
            box.size = new Vector3(0.14f, 0.05f, 0.22f);
        }
    }

    // =========================================================================
    // SPAWN 1ª PESSOA E 3ª PESSOA (FIKA)
    // =========================================================================

    [HarmonyPatch(typeof(Player.MedsController), nameof(Player.MedsController.Spawn))]
    internal static class BloodBagFirstPersonSpawnPatch
    {
        [HarmonyPrefix]
        static void Prefix(Player.MedsController __instance) => BloodBagVisualCore.OnSpawnPrefix(__instance);

        [HarmonyPostfix]
        static void Postfix(Player.MedsController __instance) => BloodBagVisualCore.OnSpawnPostfix(__instance, isObservedThirdPerson: false);
    }

    [HarmonyPatch]
    internal static class BloodBagThirdPersonFikaSpawnPatch
    {
        static bool Prepare() => TargetMethod() != null;

        static MethodBase TargetMethod()
        {
            var t = BloodBagVisualCore.ResolveFikaObservedMedsType();
            var m = t != null ? AccessTools.Method(t, "Spawn") : null;
            if (m != null)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo("[Item043] Hook 3ª pessoa FIKA registrado em CoopObservedMedsController.Spawn.");
            }
            return m;
        }

        [HarmonyPrefix]
        static void Prefix(Player.MedsController __instance) => BloodBagVisualCore.OnSpawnPrefix(__instance);

        [HarmonyPostfix]
        static void Postfix(Player.MedsController __instance) => BloodBagVisualCore.OnSpawnPostfix(__instance, isObservedThirdPerson: true);
    }
}
