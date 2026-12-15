using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using EFT.UI.Health;
using HarmonyLib;
using TRLImmersiveCombatMedicine.Helpers;
using TRLImmersiveCombatMedicine.Trauma;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Item 038 — Painel Médico do Aliado integrado na coluna direita (Stash Panel) do InventoryScreen (SPT 4.0).
    /// Código 100% original do ICM usando o InventoryScreenHealthPanel NATIVO do Tarkov (silhueta + 7 BodyPartView):
    /// - Topo: Nome do aliado + status vital/desmaio + Monitor ECG animado ao vivo;
    /// - Centro: InventoryScreenHealthPanel nativo do EFT alimentado com o HealthController do ALIADO;
    /// - Sobre os 4 BodyPartView periféricos: badge clicável de torniquete (ico_tourniquet) + alertas de snapshot;
    ///   Clique direito no badge/membro abre menuzinho "Remover torniquete" (remove remotamente no paciente via FIKA);
    /// - Arrastar item médico do inventário do médico e soltar na coluna direita inicia o tratamento sem jogar no chão.
    /// </summary>
    internal sealed class AllyHealthInventoryColumn : MonoBehaviour
    {
        private const string HostObjectName = "TRL_AllyHealthColumn";
        private const float SnapshotPollInterval = 1.0f;
        private const float RemoveCooldownSeconds = 1.0f;

        private static readonly FieldInfo _fiSimpleStashPanel = AccessTools.Field(typeof(ItemsPanel), "_simpleStashPanel");
        private static readonly FieldInfo _fiComplexStashPanel = AccessTools.Field(typeof(ItemsPanel), "_complexStashPanel");
        private static readonly FieldInfo _fiHealthPanel = AccessTools.Field(typeof(ItemsPanel), "_healthPanel");

        private static readonly FieldInfo _fiBodyPartsDict = AccessTools.Field(typeof(InventoryScreenHealthPanel), "dictionary_0");
        private static readonly FieldInfo _fiParametersPanel = AccessTools.Field(typeof(InventoryScreenHealthPanel), "_parametersPanel");

        private static AllyHealthInventoryColumn _instance;
        private static ItemsPanel _boundItemsPanel;

        internal static bool IsVisible => _instance != null && _instance.gameObject.activeInHierarchy;

        private RectTransform _rootRect;
        private RectTransform _nativeHostRect;
        private GameObject _simpleStashObj;
        private GameObject _complexStashObj;
        private InventoryScreenHealthPanel _nativeHealthPanel;

        // Estado original do InventoryScreenHealthPanel para restauração exata ao fechar
        private bool _panelBorrowed;
        private Transform _origParent;
        private int _origSiblingIndex;
        private Vector2 _origAnchorMin;
        private Vector2 _origAnchorMax;
        private Vector2 _origPivot;
        private Vector2 _origOffsetMin;
        private Vector2 _origOffsetMax;
        private Vector3 _origLocalScale;
        private Vector2 _origPanelSize;
        private bool _origParamsActive;

        private Player _patient;
        private AllyMedicalSnapshotPacketV1 _lastSnapshot;
        private bool _hasSnapshot;
        private float _nextSnapshotTime;

        // Cabeçalho & ECG (padrão idêntico à V5: 360x35, complexo PQRST, scroll suave com fade)
        private Font _uiFont;
        private Text _headerNameText;
        private Text _headerStatusText;
        private Text _bpmText;
        private RawImage _ecgHeartImage;
        private static Texture2D _heartTexture;
        private RawImage _ecgImage;
        private Texture2D _ecgTexture;
        private Color32[] _ecgPixels;
        private float[] _ecgBuffer;
        private const int EcgWidth = 360;
        private const int EcgHeight = 35;
        private static readonly Color32 EcgBgColor = new Color32(4, 8, 12, 190);
        private static readonly float[] EcgWaveV5 = new float[]
        {
            0.52f, 0.55f, 0.58f, 0.60f, 0.58f, 0.55f, 0.52f,
            0.50f, 0.50f, 0.50f,
            0.47f, 0.43f,
            0.55f, 0.72f, 0.90f, 0.98f, 0.88f, 0.68f,
            0.38f, 0.28f, 0.32f, 0.40f,
            0.47f, 0.49f, 0.50f, 0.50f,
            0.52f, 0.55f, 0.59f, 0.62f, 0.63f, 0.62f, 0.59f, 0.55f, 0.52f, 0.50f
        };
        private int _ecgWritePos;
        private int _ecgWavePos;
        private bool _ecgPulseActive;
        private float _ecgTimer;
        private float _ecgBeatTimer;
        private float _ecgHpRatio = 1f;

        // Overlays leves acoplados aos BodyPartView nativos do InventoryScreenHealthPanel
        private sealed class NativeLimbOverlay
        {
            public EBodyPart Part;
            public GameObject BadgeRoot;
            public Image TourniquetBg;
            public GameObject TourniquetGroup;
            public Text TourniquetCountdownText;
            public Text SnapshotEffText;
        }

        private readonly Dictionary<EBodyPart, NativeLimbOverlay> _limbOverlays = new Dictionary<EBodyPart, NativeLimbOverlay>(7);
        private Sprite _sprTourniquet;

        // Menuzinho de clique direito ("Remover torniquete")
        private GameObject _contextBlocker;
        private GameObject _contextMenu;
        private RectTransform _contextMenuRect;
        private Text _contextButtonText;
        private EBodyPart _contextBodyPart = EBodyPart.Common;
        private readonly Dictionary<EBodyPart, float> _removeCooldownUntil = new Dictionary<EBodyPart, float>(4);

        // ============================================================
        // Ciclo de vida público
        // ============================================================

        internal static void ShowFor(ItemsPanel itemsPanel, Player patient)
        {
            if (itemsPanel == null || patient == null) return;

            var simpleStash = _fiSimpleStashPanel?.GetValue(itemsPanel) as Component;
            var complexStash = _fiComplexStashPanel?.GetValue(itemsPanel) as Component;
            var healthPanel = _fiHealthPanel?.GetValue(itemsPanel) as InventoryScreenHealthPanel;
            var stashParent = simpleStash != null ? simpleStash.transform.parent as RectTransform : null;
            if (stashParent == null || healthPanel == null) return;

            if (_instance == null || _boundItemsPanel != itemsPanel)
            {
                if (_instance != null)
                {
                    _instance.ReturnNativeHealthPanel();
                    Destroy(_instance.gameObject);
                    _instance = null;
                }

                var existing = stashParent.Find(HostObjectName);
                if (existing != null) Destroy(existing.gameObject);

                var go = new GameObject(HostObjectName, typeof(RectTransform));
                go.transform.SetParent(stashParent, false);
                var rt = (RectTransform)go.transform;
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = new Vector2(4f, 4f);
                rt.offsetMax = new Vector2(-4f, -4f);
                rt.localScale = Vector3.one;

                _instance = go.AddComponent<AllyHealthInventoryColumn>();
                _instance._rootRect = rt;
                _instance._simpleStashObj = simpleStash.gameObject;
                _instance._complexStashObj = complexStash != null ? complexStash.gameObject : null;
                _instance._nativeHealthPanel = healthPanel;
                _instance.BuildChromeUI();
                _boundItemsPanel = itemsPanel;
            }

            _instance.ActivateForPatient(patient);
        }

        internal static void Hide()
        {
            if (_instance == null) return;
            _instance.DeactivatePanel();
        }

        internal static bool TryHandleDroppedItem(Item item, PointerEventData eventData)
        {
            if (!IsVisible || item == null || eventData == null || _instance == null || _instance._patient == null)
            {
                return false;
            }

            if (!ItemDatabase.IsMedicalItem(item))
            {
                return false;
            }

            if (!RectTransformUtility.RectangleContainsScreenPoint(_instance._rootRect, eventData.position, eventData.pressEventCamera))
            {
                return false;
            }

            BandAidController.Instance?.StartHealFromInventory(item);
            return true;
        }

        // ============================================================
        // Empréstimo / Restauração do InventoryScreenHealthPanel nativo
        // ============================================================

        private void BorrowAndShowNativeHealthPanel(Player patient)
        {
            if (_nativeHealthPanel == null || _nativeHostRect == null || patient == null) return;

            var panelRt = (RectTransform)_nativeHealthPanel.transform;
            var paramsPanel = _fiParametersPanel?.GetValue(_nativeHealthPanel) as Component;
            if (!_panelBorrowed)
            {
                _origParent = panelRt.parent;
                _origSiblingIndex = panelRt.GetSiblingIndex();
                _origAnchorMin = panelRt.anchorMin;
                _origAnchorMax = panelRt.anchorMax;
                _origPivot = panelRt.pivot;
                _origOffsetMin = panelRt.offsetMin;
                _origOffsetMax = panelRt.offsetMax;
                _origLocalScale = panelRt.localScale;
                _origParamsActive = paramsPanel != null && paramsPanel.gameObject.activeSelf;

                // Captura o tamanho real de design ANTES de mover o painel
                Vector2 measured = panelRt.rect.size;
                if (measured.x < 300f || measured.y < 400f)
                {
                    var parentRt = panelRt.parent as RectTransform;
                    if (parentRt != null && parentRt.rect.width >= 300f && parentRt.rect.height >= 400f)
                        measured = parentRt.rect.size;
                    else
                        measured = new Vector2(640f, 840f);
                }
                _origPanelSize = measured;
                _panelBorrowed = true;
            }

            // Fecha qualquer exibição anterior (ex.: do próprio médico) antes de mostrar o aliado
            try { _nativeHealthPanel.Close(); } catch { }

            panelRt.SetParent(_nativeHostRect, false);
            panelRt.anchorMin = new Vector2(0.5f, 0.5f);
            panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = _origPanelSize;
            panelRt.anchoredPosition = Vector2.zero;

            var doctor = Singleton<GameWorld>.Instance?.MainPlayer;
            var hc = patient.HealthController;
            var inv = patient.Inventory ?? doctor?.Inventory;
            var skills = patient.Skills ?? doctor?.Skills;

            try
            {
                _nativeHealthPanel.Show(hc, inv, skills, null);
                _nativeHealthPanel.SetParametersVisibility(true);
                // Mantém energia/sede/temperatura visíveis embaixo do boneco (sem cortes)
                if (paramsPanel != null) paramsPanel.gameObject.SetActive(true);
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item038] Erro ao abrir InventoryScreenHealthPanel nativo para aliado: {ex.Message}");
            }

            FitNativeHealthPanelToHost();
            AttachOverlaysToNativeBodyParts();
        }

        private void FitNativeHealthPanelToHost()
        {
            if (!_panelBorrowed || _nativeHealthPanel == null || _nativeHostRect == null) return;

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_rootRect);

            var panelRt = (RectTransform)_nativeHealthPanel.transform;
            Vector2 hostSize = _nativeHostRect.rect.size;
            if (hostSize.x <= 50f || hostSize.y <= 50f) return;

            float designW = _origPanelSize.x > 300f ? _origPanelSize.x : 640f;
            float designH = _origPanelSize.y > 400f ? _origPanelSize.y : 840f;

            // Escala uniforme para caber 100% da cabeça aos pés + barra de energia/sede sem nenhum corte
            float scale = Mathf.Min(hostSize.x / designW, hostSize.y / designH) * 0.98f;
            scale = Mathf.Clamp(scale, 0.58f, 1.02f);

            panelRt.anchorMin = new Vector2(0.5f, 0.5f);
            panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = new Vector2(designW, designH);
            panelRt.localScale = new Vector3(scale, scale, 1f);
            panelRt.anchoredPosition = new Vector2(0f, 12f);
        }

        private void ReturnNativeHealthPanel()
        {
            ClearLimbOverlays();

            if (!_panelBorrowed || _nativeHealthPanel == null) return;
            _panelBorrowed = false;

            try { _nativeHealthPanel.Close(); } catch { }

            var paramsPanel = _fiParametersPanel?.GetValue(_nativeHealthPanel) as Component;
            if (paramsPanel != null) paramsPanel.gameObject.SetActive(_origParamsActive);

            if (_origParent != null)
            {
                var panelRt = (RectTransform)_nativeHealthPanel.transform;
                panelRt.SetParent(_origParent, false);
                panelRt.SetSiblingIndex(_origSiblingIndex);
                panelRt.anchorMin = _origAnchorMin;
                panelRt.anchorMax = _origAnchorMax;
                panelRt.pivot = _origPivot;
                panelRt.offsetMin = _origOffsetMin;
                panelRt.offsetMax = _origOffsetMax;
                panelRt.localScale = _origLocalScale;
            }
        }

        private void AttachOverlaysToNativeBodyParts()
        {
            ClearLimbOverlays();
            if (_nativeHealthPanel == null) return;

            var dict = _fiBodyPartsDict?.GetValue(_nativeHealthPanel) as Dictionary<EBodyPart, BodyPartView>;
            if (dict == null) return;

            foreach (var kv in dict)
            {
                var part = kv.Key;
                var bpView = kv.Value;
                if (bpView == null) continue;

                // Overlay compacto logo abaixo da fileira de ícones nativos (EffectsPanel) de cada BodyPartView
                var badgeRoot = new GameObject("TRL_AllyLimbOverlay_" + part, typeof(RectTransform));
                badgeRoot.transform.SetParent(bpView.transform, false);
                var rt = (RectTransform)badgeRoot.transform;
                rt.anchorMin = new Vector2(0f, 0f);
                rt.anchorMax = new Vector2(1f, 0f);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.anchoredPosition = new Vector2(0f, -26f);
                rt.sizeDelta = new Vector2(0f, 20f);

                var hlg = badgeRoot.AddComponent<HorizontalLayoutGroup>();
                hlg.spacing = 4f;
                hlg.childAlignment = TextAnchor.MiddleLeft;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = true;

                // Badge de Torniquete clicável com botão direito (braços/pernas):
                // Quadrado compacto (apenas margem do ícone centralizado) + contagem regressiva para isquemia ao lado
                GameObject tqGroup = null;
                Image tqBg = null;
                Text tqCountdownTxt = null;
                if (TourniquetManager.IsPeripheralLimb(part))
                {
                    tqGroup = new GameObject("TRL_TQBadge", typeof(RectTransform));
                    tqGroup.transform.SetParent(badgeRoot.transform, false);
                    var tqLe = tqGroup.AddComponent<LayoutElement>();
                    tqLe.minWidth = 22f;
                    tqLe.preferredWidth = 22f;
                    tqLe.minHeight = 22f;
                    tqLe.preferredHeight = 22f;

                    tqBg = tqGroup.AddComponent<Image>();
                    tqBg.color = new Color32(165, 30, 36, 240);

                    if (_sprTourniquet != null)
                    {
                        var icoGo = new GameObject("Icon", typeof(RectTransform));
                        icoGo.transform.SetParent(tqGroup.transform, false);
                        var icoRt = (RectTransform)icoGo.transform;
                        icoRt.anchorMin = new Vector2(0.5f, 0.5f);
                        icoRt.anchorMax = new Vector2(0.5f, 0.5f);
                        icoRt.pivot = new Vector2(0.5f, 0.5f);
                        icoRt.sizeDelta = new Vector2(16f, 16f);
                        icoRt.anchoredPosition = Vector2.zero;
                        var icoImg = icoGo.AddComponent<Image>();
                        icoImg.sprite = _sprTourniquet;
                        icoImg.preserveAspect = true;
                        icoImg.raycastTarget = false;
                    }

                    var catcher = tqGroup.AddComponent<AllyTourniquetClickCatcher>();
                    catcher.Init(this, part);

                    // Contagem regressiva até início da isquemia logo ao lado do quadrado do ícone
                    var cdGo = new GameObject("TRL_TQCountdown", typeof(RectTransform));
                    cdGo.transform.SetParent(badgeRoot.transform, false);
                    var cdLe = cdGo.AddComponent<LayoutElement>();
                    cdLe.minWidth = 34f;
                    cdLe.preferredWidth = 36f;
                    cdLe.minHeight = 20f;
                    cdLe.preferredHeight = 20f;
                    tqCountdownTxt = cdGo.AddComponent<Text>();
                    tqCountdownTxt.font = _uiFont;
                    tqCountdownTxt.text = string.Empty;
                    tqCountdownTxt.fontSize = 11;
                    tqCountdownTxt.fontStyle = FontStyle.Bold;
                    tqCountdownTxt.color = Color.white;
                    tqCountdownTxt.alignment = TextAnchor.MiddleLeft;
                    tqCountdownTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
                    tqCountdownTxt.raycastTarget = true;
                    var cdCatcher = cdGo.AddComponent<AllyTourniquetClickCatcher>();
                    cdCatcher.Init(this, part);
                    cdGo.SetActive(false);

                    // Também permite clique direito direto no BodyPartView quando o membro está garroteado
                    var bpCatcher = bpView.gameObject.GetComponent<AllyTourniquetClickCatcher>()
                        ?? bpView.gameObject.AddComponent<AllyTourniquetClickCatcher>();
                    bpCatcher.Init(this, part);

                    tqGroup.SetActive(false);
                }

                // Texto de efeitos sincronizados via snapshot (complementa ObservedHC: HEMORR / SANG / FRAT / NECROSE)
                var effGo = new GameObject("TRL_SnapshotEff", typeof(RectTransform));
                effGo.transform.SetParent(badgeRoot.transform, false);
                var effLe = effGo.AddComponent<LayoutElement>();
                effLe.flexibleWidth = 1f;
                var effTxt = effGo.AddComponent<Text>();
                effTxt.font = _uiFont;
                effTxt.supportRichText = true;
                effTxt.fontSize = 10;
                effTxt.fontStyle = FontStyle.Bold;
                effTxt.color = Color.white;
                effTxt.alignment = TextAnchor.MiddleLeft;
                effTxt.raycastTarget = false;
                effTxt.text = string.Empty;

                _limbOverlays[part] = new NativeLimbOverlay
                {
                    Part = part,
                    BadgeRoot = badgeRoot,
                    TourniquetGroup = tqGroup,
                    TourniquetBg = tqBg,
                    TourniquetCountdownText = tqCountdownTxt,
                    SnapshotEffText = effTxt
                };
            }
        }

        private void ClearLimbOverlays()
        {
            foreach (var kv in _limbOverlays)
            {
                if (kv.Value?.BadgeRoot != null)
                {
                    Destroy(kv.Value.BadgeRoot);
                }
            }
            _limbOverlays.Clear();
        }

        // ============================================================
        // Ativação / Desativação / Eventos de Rede
        // ============================================================

        private void ActivateForPatient(Player patient)
        {
            _patient = patient;
            _hasSnapshot = false;
            _nextSnapshotTime = 0f;
            CloseContextMenu();

            BandAidNetworkHandler.OnAllyMedicalSnapshot -= HandleSnapshot;
            BandAidNetworkHandler.OnAllyMedicalSnapshot += HandleSnapshot;

            if (_simpleStashObj != null) _simpleStashObj.SetActive(false);
            if (_complexStashObj != null) _complexStashObj.SetActive(false);

            gameObject.SetActive(true);
            transform.SetAsLastSibling();

            BorrowAndShowNativeHealthPanel(patient);
            RequestOrRefreshSnapshot(immediate: true);
            RefreshHeaderAndOverlays();
            StartCoroutine(EnsureFrontAndFitAfterAsyncShow());
        }

        private IEnumerator EnsureFrontAndFitAfterAsyncShow()
        {
            yield return null;
            if (!gameObject.activeSelf) yield break;
            if (_simpleStashObj != null) _simpleStashObj.SetActive(false);
            if (_complexStashObj != null) _complexStashObj.SetActive(false);
            transform.SetAsLastSibling();
            FitNativeHealthPanelToHost();
        }

        private void DeactivatePanel()
        {
            BandAidNetworkHandler.OnAllyMedicalSnapshot -= HandleSnapshot;
            CloseContextMenu();
            ReturnNativeHealthPanel();
            _patient = null;
            _hasSnapshot = false;
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            BandAidNetworkHandler.OnAllyMedicalSnapshot -= HandleSnapshot;
            ReturnNativeHealthPanel();
            if (_ecgTexture != null)
            {
                Destroy(_ecgTexture);
                _ecgTexture = null;
            }
            if (_instance == this)
            {
                _instance = null;
                _boundItemsPanel = null;
            }
        }

        private void HandleSnapshot(AllyMedicalSnapshotPacketV1 snapshot)
        {
            if (_patient == null || !string.Equals(snapshot.PatientProfileId, _patient.ProfileId, StringComparison.Ordinal))
            {
                return;
            }
            _lastSnapshot = snapshot;
            _hasSnapshot = true;
            RefreshHeaderAndOverlays();
        }

        private void Update()
        {
            if (!gameObject.activeSelf || _patient == null) return;

            if (Input.GetKeyDown(KeyCode.Escape) && _contextMenu != null && _contextMenu.activeSelf)
            {
                CloseContextMenu();
            }

            if (Time.unscaledTime >= _nextSnapshotTime)
            {
                RequestOrRefreshSnapshot(immediate: false);
            }

            RefreshHeaderAndOverlays();
            UpdateEcg(Time.unscaledDeltaTime);
        }

        private void RequestOrRefreshSnapshot(bool immediate)
        {
            _nextSnapshotTime = Time.unscaledTime + SnapshotPollInterval;
            if (_patient == null) return;

            var doctor = Singleton<GameWorld>.Instance?.MainPlayer;
            if (doctor == null) return;

            if (_patient.HealthController is ActiveHealthController localAhc)
            {
                byte heavy = 0, light = 0, frac = 0;
                var ahcType = typeof(ActiveHealthController);
                var flags = BindingFlags.NonPublic | BindingFlags.Public;
                var heavyT = ahcType.GetNestedType("HeavyBleeding", flags);
                var lightT = ahcType.GetNestedType("LightBleeding", flags);
                var fracT = ahcType.GetNestedType("Fracture", flags);
                for (int i = 0; i < 7; i++)
                {
                    var p = (EBodyPart)i;
                    byte bit = (byte)(1 << i);
                    if (HasEffectGeneric(localAhc, p, heavyT)) heavy |= bit;
                    if (HasEffectGeneric(localAhc, p, lightT)) light |= bit;
                    if (HasEffectGeneric(localAhc, p, fracT)) frac |= bit;
                }
                TourniquetManager.BuildMasksForPlayer(_patient.ProfileId, out byte tq, out byte treated, out byte nec);
                _lastSnapshot = new AllyMedicalSnapshotPacketV1
                {
                    DoctorProfileId = doctor.ProfileId,
                    PatientProfileId = _patient.ProfileId,
                    IsFainted = TraumaState.FaintedPlayerIds.Contains(_patient.ProfileId),
                    HeavyBleedMask = heavy,
                    LightBleedMask = light,
                    FractureMask = frac,
                    TourniquetMask = tq,
                    TourniquetTreatedMask = treated,
                    NecroticMask = nec,
                    TqRemLeftArm = TourniquetManager.GetSecondsUntilIschemia(_patient.ProfileId, EBodyPart.LeftArm),
                    TqRemRightArm = TourniquetManager.GetSecondsUntilIschemia(_patient.ProfileId, EBodyPart.RightArm),
                    TqRemLeftLeg = TourniquetManager.GetSecondsUntilIschemia(_patient.ProfileId, EBodyPart.LeftLeg),
                    TqRemRightLeg = TourniquetManager.GetSecondsUntilIschemia(_patient.ProfileId, EBodyPart.RightLeg),
                    Valid = true
                };
                _hasSnapshot = true;
            }
            else if (immediate || Time.unscaledTime > 0f)
            {
                BandAidNetworkHandler.SendAllyMedicalSnapshotRequest(doctor, _patient);
            }
        }

        private static bool HasEffectGeneric(ActiveHealthController ahc, EBodyPart part, Type effType)
        {
            if (ahc == null || effType == null) return false;
            try
            {
                var all = ahc.GetAllEffects(part);
                if (all == null) return false;
                foreach (var e in all)
                {
                    if (e != null && effType.IsInstanceOfType(e) && e.State != EEffectState.Removed)
                        return true;
                }
            }
            catch { }
            return false;
        }

        // ============================================================
        // Construção do Chrome (Header + ECG + Host do Painel Nativo + Rodapé)
        // ============================================================

        private void BuildChromeUI()
        {
            _uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            _sprTourniquet = ImageLoader.Load("ico_tourniquet");

            var bg = gameObject.AddComponent<Image>();
            bg.color = new Color32(10, 12, 14, 215);

            var rootVlg = gameObject.AddComponent<VerticalLayoutGroup>();
            rootVlg.padding = new RectOffset(8, 8, 8, 8);
            rootVlg.spacing = 6f;
            rootVlg.childControlWidth = true;
            rootVlg.childControlHeight = true;
            rootVlg.childForceExpandWidth = true;
            rootVlg.childForceExpandHeight = false;

            // --- 1. Cabeçalho compacto (Nome + Status) ---
            var headerGo = CreatePanel("Header", transform, new Color32(20, 24, 26, 235), 28f);
            var headerHlg = headerGo.AddComponent<HorizontalLayoutGroup>();
            headerHlg.padding = new RectOffset(10, 10, 2, 2);
            headerHlg.spacing = 8f;
            headerHlg.childAlignment = TextAnchor.MiddleLeft;
            headerHlg.childControlWidth = true;
            headerHlg.childControlHeight = true;
            headerHlg.childForceExpandWidth = true;
            headerHlg.childForceExpandHeight = true;

            _headerNameText = CreateText("PatientName", headerGo.transform, "ALIADO", 13, FontStyle.Bold, new Color32(230, 235, 228, 255), TextAnchor.MiddleLeft);
            _headerStatusText = CreateText("PatientStatus", headerGo.transform, "ESTÁVEL", 12, FontStyle.Bold, new Color32(85, 215, 130, 255), TextAnchor.MiddleRight);

            // --- 2. Monitor ECG (ordem: linha pulsante -> coração pulsando -> BPM) ---
            var ecgBox = CreatePanel("ECGBox", transform, new Color32(6, 10, 14, 230), 58f);
            var ecgHlg = ecgBox.AddComponent<HorizontalLayoutGroup>();
            ecgHlg.padding = new RectOffset(10, 12, 6, 6);
            ecgHlg.spacing = 8f;
            ecgHlg.childAlignment = TextAnchor.MiddleLeft;
            ecgHlg.childControlWidth = true;
            ecgHlg.childControlHeight = true;
            ecgHlg.childForceExpandWidth = false;
            ecgHlg.childForceExpandHeight = false;

            var ecgImgGo = new GameObject("ECGWave", typeof(RectTransform));
            ecgImgGo.transform.SetParent(ecgBox.transform, false);
            var ecgLe = ecgImgGo.AddComponent<LayoutElement>();
            ecgLe.flexibleWidth = 1f;
            ecgLe.minWidth = 180f;
            ecgLe.minHeight = 44f;
            ecgLe.preferredHeight = 46f;
            _ecgImage = ecgImgGo.AddComponent<RawImage>();
            InitEcgTexture();

            // Coraçãozinho pulsando (entre a linha pulsante e o número de BPM)
            var heartHolder = new GameObject("HeartHolder", typeof(RectTransform));
            heartHolder.transform.SetParent(ecgBox.transform, false);
            var heartHolderLe = heartHolder.AddComponent<LayoutElement>();
            heartHolderLe.minWidth = 24f;
            heartHolderLe.preferredWidth = 24f;
            heartHolderLe.minHeight = 24f;
            heartHolderLe.preferredHeight = 24f;
            heartHolderLe.flexibleWidth = 0f;

            var heartGo = new GameObject("ECGHeart", typeof(RectTransform));
            heartGo.transform.SetParent(heartHolder.transform, false);
            var heartRt = (RectTransform)heartGo.transform;
            heartRt.anchorMin = new Vector2(0.5f, 0.5f);
            heartRt.anchorMax = new Vector2(0.5f, 0.5f);
            heartRt.pivot = new Vector2(0.5f, 0.5f);
            heartRt.sizeDelta = new Vector2(18f, 18f);
            heartRt.anchoredPosition = Vector2.zero;
            _ecgHeartImage = heartGo.AddComponent<RawImage>();
            _ecgHeartImage.texture = GetHeartTexture();
            _ecgHeartImage.color = new Color32(65, 235, 115, 255);
            _ecgHeartImage.raycastTarget = false;

            var bpmGo = new GameObject("BPM", typeof(RectTransform));
            bpmGo.transform.SetParent(ecgBox.transform, false);
            var bpmLe = bpmGo.AddComponent<LayoutElement>();
            bpmLe.minWidth = 66f;
            bpmLe.preferredWidth = 70f;
            bpmLe.minHeight = 24f;
            bpmLe.preferredHeight = 24f;
            bpmLe.flexibleWidth = 0f;
            _bpmText = bpmGo.AddComponent<Text>();
            _bpmText.font = _uiFont;
            _bpmText.text = "72 BPM";
            _bpmText.fontSize = 13;
            _bpmText.fontStyle = FontStyle.Bold;
            _bpmText.color = new Color32(75, 230, 135, 255);
            _bpmText.alignment = TextAnchor.MiddleRight;
            _bpmText.raycastTarget = false;

            // --- 3. Host central do InventoryScreenHealthPanel NATIVO (boneco raio-X + 7 BodyPartView + energia/sede) ---
            var nativeHostGo = new GameObject("TRL_NativeHealthHost", typeof(RectTransform));
            nativeHostGo.transform.SetParent(transform, false);
            var hostLe = nativeHostGo.AddComponent<LayoutElement>();
            hostLe.flexibleHeight = 1f;
            hostLe.minHeight = 360f;
            nativeHostGo.AddComponent<RectMask2D>();
            _nativeHostRect = (RectTransform)nativeHostGo.transform;

            // --- 4. Rodapé compacto ---
            var footerGo = CreatePanel("FooterHint", transform, new Color32(18, 22, 24, 220), 26f);
            var footerTxt = CreateText("HintText", footerGo.transform,
                "Arraste / duplo clique / clique direito em itens médicos para curar  •  Clique direito em TQ para remover",
                10, FontStyle.Normal, new Color32(175, 188, 180, 255), TextAnchor.MiddleCenter);
            var fRt = footerTxt.rectTransform;
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = Vector2.one;
            fRt.offsetMin = new Vector2(6f, 2f);
            fRt.offsetMax = new Vector2(-6f, -2f);

            // --- 5. Menuzinho de Clique Direito ("Remover torniquete") ---
            BuildContextMenu();
        }

        private void BuildContextMenu()
        {
            _contextBlocker = new GameObject("TRL_ContextBlocker", typeof(RectTransform));
            _contextBlocker.transform.SetParent(transform, false);
            var bLe = _contextBlocker.AddComponent<LayoutElement>();
            bLe.ignoreLayout = true;
            var bRt = (RectTransform)_contextBlocker.transform;
            bRt.anchorMin = Vector2.zero;
            bRt.anchorMax = Vector2.one;
            bRt.offsetMin = Vector2.zero;
            bRt.offsetMax = Vector2.zero;
            var bImg = _contextBlocker.AddComponent<Image>();
            bImg.color = new Color(0f, 0f, 0f, 0.01f);
            var bBtn = _contextBlocker.AddComponent<Button>();
            bBtn.onClick.AddListener(CloseContextMenu);
            _contextBlocker.SetActive(false);

            _contextMenu = new GameObject("TRL_TourniquetContextMenu", typeof(RectTransform));
            _contextMenu.transform.SetParent(transform, false);
            var mLe = _contextMenu.AddComponent<LayoutElement>();
            mLe.ignoreLayout = true;
            _contextMenuRect = (RectTransform)_contextMenu.transform;
            _contextMenuRect.sizeDelta = new Vector2(260f, 30f);
            _contextMenuRect.pivot = new Vector2(0f, 1f);

            var mBg = _contextMenu.AddComponent<Image>();
            mBg.color = new Color32(20, 22, 24, 250);
            var mOutline = _contextMenu.AddComponent<Outline>();
            mOutline.effectColor = new Color32(180, 42, 42, 230);
            mOutline.effectDistance = new Vector2(1f, -1f);

            var btnGo = new GameObject("RemoveBtn", typeof(RectTransform));
            btnGo.transform.SetParent(_contextMenu.transform, false);
            var btnRt = (RectTransform)btnGo.transform;
            btnRt.anchorMin = Vector2.zero;
            btnRt.anchorMax = Vector2.one;
            btnRt.offsetMin = new Vector2(2f, 2f);
            btnRt.offsetMax = new Vector2(-2f, -2f);

            var btnImg = btnGo.AddComponent<Image>();
            btnImg.color = new Color32(125, 22, 28, 220);
            var btn = btnGo.AddComponent<Button>();
            var colors = btn.colors;
            colors.highlightedColor = new Color32(175, 34, 42, 245);
            colors.pressedColor = new Color32(95, 16, 20, 255);
            btn.colors = colors;
            btn.onClick.AddListener(OnClickRemoveTourniquet);

            _contextButtonText = CreateText("Label", btnGo.transform,
                MedicLocale.Get(MedicTextId.ContextRemoveTourniquet),
                12, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            _contextButtonText.horizontalOverflow = HorizontalWrapMode.Overflow;
            var lRt = _contextButtonText.rectTransform;
            lRt.anchorMin = Vector2.zero;
            lRt.anchorMax = Vector2.one;
            lRt.offsetMin = new Vector2(8f, 0f);
            lRt.offsetMax = new Vector2(-8f, 0f);

            _contextMenu.SetActive(false);
        }

        internal void OnRightClickLimb(EBodyPart part, PointerEventData eventData)
        {
            if (_patient == null || !_hasSnapshot) return;
            byte bit = (byte)(1 << (int)part);
            if ((_lastSnapshot.TourniquetMask & bit) == 0) return;

            _contextBodyPart = part;
            _contextButtonText.text = $"{MedicLocale.Get(MedicTextId.ContextRemoveTourniquet)} ({BandAidUI.PartLabel(part)})";

            _contextBlocker.SetActive(true);
            _contextBlocker.transform.SetAsLastSibling();
            _contextMenu.SetActive(true);
            _contextMenu.transform.SetAsLastSibling();

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_rootRect, eventData.position, eventData.pressEventCamera, out var localPt))
            {
                Rect r = _rootRect.rect;
                float clampedX = Mathf.Clamp(localPt.x, r.xMin + 6f, r.xMax - _contextMenuRect.sizeDelta.x - 6f);
                float clampedY = Mathf.Clamp(localPt.y, r.yMin + _contextMenuRect.sizeDelta.y + 6f, r.yMax - 6f);
                _contextMenuRect.anchoredPosition = new Vector2(clampedX, clampedY);
            }
        }

        private void CloseContextMenu()
        {
            if (_contextMenu != null) _contextMenu.SetActive(false);
            if (_contextBlocker != null) _contextBlocker.SetActive(false);
            _contextBodyPart = EBodyPart.Common;
        }

        private void OnClickRemoveTourniquet()
        {
            var part = _contextBodyPart;
            CloseContextMenu();

            if (_patient == null || part == EBodyPart.Common) return;
            var doctor = Singleton<GameWorld>.Instance?.MainPlayer;
            if (doctor == null) return;

            float maxDist = TRLImmersiveCombatMedicinePlugin.MedicInteractDistance.Value + 1.5f;
            if (Vector3.Distance(doctor.Position, _patient.Position) > maxDist)
            {
                NotificationManagerClass.DisplayMessageNotification(
                    MedicLocale.Get(MedicTextId.Aborted), ENotificationDurationType.Default, ENotificationIconType.Alert);
                return;
            }

            if (_removeCooldownUntil.TryGetValue(part, out float until) && Time.unscaledTime < until)
            {
                return;
            }
            _removeCooldownUntil[part] = Time.unscaledTime + RemoveCooldownSeconds;

            NotificationManagerClass.DisplayMessageNotification(
                MedicLocale.Get(MedicTextId.AllyTourniquetRemovalRequested, BandAidUI.PartLabel(part)),
                ENotificationDurationType.Default, ENotificationIconType.Quest);

            // Roda animação de remoção de torniquete no médico antes de concluir e devolver o item ao médico
            var targetPatient = _patient;
            Action completeRemoval = () =>
            {
                if (targetPatient == null || targetPatient.HealthController == null || !targetPatient.HealthController.IsAlive)
                    return;

                if (targetPatient.HealthController is ActiveHealthController)
                {
                    TourniquetManager.TryGetStateItemAndTemplate(targetPatient.ProfileId, part, out _, out var tqTpl);
                    if (TourniquetManager.Remove(targetPatient, part, evacuateToPatientInventory: false))
                    {
                        TourniquetAllyPocketHelper.TryMaterializeInNormalInventory(doctor, new MongoID(true).ToString(), tqTpl);
                    }
                    RequestOrRefreshSnapshot(immediate: true);
                }
                else
                {
                    BandAidNetworkHandler.SendAllyTourniquetRemoveRequest(doctor, targetPatient, part);
                }
            };

            if (BandAidController.Instance != null)
            {
                BandAidController.Instance.StartAllyTourniquetRemovalRoutine(doctor, targetPatient, part, completeRemoval);
            }
            else
            {
                completeRemoval();
            }
        }

        // ============================================================
        // Atualização de Cabeçalho, Overlays de Torniquete/Efeitos & ECG
        // ============================================================

        private void RefreshHeaderAndOverlays()
        {
            if (_patient == null || _patient.HealthController == null) return;
            var hc = _patient.HealthController;

            if (_headerNameText != null)
            {
                _headerNameText.text = (_patient.Profile?.Nickname ?? "ALIADO").ToUpperInvariant();
            }

            bool fainted = _hasSnapshot ? _lastSnapshot.IsFainted : TraumaState.FaintedPlayerIds.Contains(_patient.ProfileId);
            bool anyHeavy = _hasSnapshot && _lastSnapshot.HeavyBleedMask != 0;
            bool anyZero = false;
            float totalCurr = 0f, totalMax = 0f;
            bool blinkOn = Mathf.Repeat(Time.unscaledTime * 2.4f, 1f) < 0.55f;

            for (int i = 0; i < 7; i++)
            {
                var part = (EBodyPart)i;
                var hp = hc.GetBodyPartHealth(part);
                totalCurr += hp.Current;
                totalMax += hp.Maximum;
                if (hp.Current <= 0f) anyZero = true;

                if (_limbOverlays.TryGetValue(part, out var ov))
                {
                    byte bit = (byte)(1 << i);
                    bool hasHeavy = _hasSnapshot && (_lastSnapshot.HeavyBleedMask & bit) != 0;
                    bool hasLight = _hasSnapshot && (_lastSnapshot.LightBleedMask & bit) != 0;
                    bool hasFrac = _hasSnapshot && (_lastSnapshot.FractureMask & bit) != 0;
                    bool hasTq = _hasSnapshot && (_lastSnapshot.TourniquetMask & bit) != 0;
                    bool tqTreated = _hasSnapshot && (_lastSnapshot.TourniquetTreatedMask & bit) != 0;
                    bool isNecrotic = _hasSnapshot && (_lastSnapshot.NecroticMask & bit) != 0;

                    if (ov.TourniquetGroup != null)
                    {
                        if (ov.TourniquetGroup.activeSelf != hasTq)
                            ov.TourniquetGroup.SetActive(hasTq);
                        if (hasTq && ov.TourniquetBg != null)
                        {
                            ov.TourniquetBg.color = tqTreated
                                ? new Color32(45, 130, 72, 240)
                                : new Color32(165, 30, 36, 240);
                        }
                    }

                    if (ov.TourniquetCountdownText != null)
                    {
                        if (ov.TourniquetCountdownText.gameObject.activeSelf != hasTq)
                            ov.TourniquetCountdownText.gameObject.SetActive(hasTq);

                        if (hasTq)
                        {
                            ushort remSec = _lastSnapshot.GetTqRemainingSeconds(part);
                            if (remSec == ushort.MaxValue && _patient.HealthController is ActiveHealthController)
                                remSec = TourniquetManager.GetSecondsUntilIschemia(_patient.ProfileId, part);

                            if (remSec == 0)
                            {
                                ov.TourniquetCountdownText.text = "ISQ!";
                                ov.TourniquetCountdownText.color = blinkOn
                                    ? new Color32(255, 65, 65, 255)
                                    : new Color32(255, 180, 180, 255);
                            }
                            else if (remSec < ushort.MaxValue)
                            {
                                int mins = remSec / 60;
                                int secs = remSec % 60;
                                ov.TourniquetCountdownText.text = $"{mins:00}:{secs:00}";
                                if (tqTreated)
                                    ov.TourniquetCountdownText.color = new Color32(95, 230, 135, 255);
                                else if (remSec <= 30)
                                    ov.TourniquetCountdownText.color = new Color32(255, 195, 65, 255);
                                else
                                    ov.TourniquetCountdownText.color = new Color32(235, 240, 235, 255);
                            }
                            else
                            {
                                ov.TourniquetCountdownText.text = "--:--";
                                ov.TourniquetCountdownText.color = new Color32(200, 200, 200, 255);
                            }
                        }
                    }

                    if (ov.SnapshotEffText != null)
                    {
                        string effStr = string.Empty;
                        if (hasHeavy && (!hasTq || blinkOn)) effStr += "<color=#FF4545>HEMORR.</color> ";
                        if (hasLight && (!hasTq || blinkOn)) effStr += "<color=#FF9E3D>SANG.</color> ";
                        if (hasFrac) effStr += "<color=#FFE066>FRAT.</color> ";
                        if (isNecrotic) effStr += "<color=#C77DFF>NECROSE</color>";
                        ov.SnapshotEffText.text = effStr.TrimEnd();
                    }
                }
            }

            float globalRatio = totalMax > 0f ? totalCurr / totalMax : 1f;
            _ecgHpRatio = Mathf.Clamp01(globalRatio);
            bool isHealingNow = BandAidController.Instance != null && BandAidController.Instance.IsHealingInProgress;
            if (_headerStatusText != null)
            {
                if (isHealingNow)
                {
                    _headerStatusText.text = "TRATANDO...";
                    _headerStatusText.color = new Color32(90, 200, 255, 255);
                }
                else if (fainted)
                {
                    _headerStatusText.text = "DESMAIADO";
                    _headerStatusText.color = new Color32(235, 95, 210, 255);
                }
                else if (anyHeavy || anyZero || globalRatio < 0.45f)
                {
                    _headerStatusText.text = "CRÍTICO";
                    _headerStatusText.color = new Color32(240, 70, 70, 255);
                }
                else if (globalRatio < 0.85f)
                {
                    _headerStatusText.text = "FERIDO";
                    _headerStatusText.color = new Color32(240, 185, 65, 255);
                }
                else
                {
                    _headerStatusText.text = "ESTÁVEL";
                    _headerStatusText.color = new Color32(85, 215, 130, 255);
                }
            }

            int bpm = fainted ? 48 : Mathf.RoundToInt(Mathf.Lerp(145f, 68f, globalRatio) + (anyHeavy ? 18f : 0f));
            if (_bpmText != null)
            {
                _bpmText.text = $"{bpm} BPM";
                _bpmText.color = anyHeavy || globalRatio < 0.45f
                    ? new Color32(240, 80, 80, 255)
                    : new Color32(75, 230, 135, 255);
            }
        }

        private void InitEcgTexture()
        {
            _ecgTexture = new Texture2D(EcgWidth, EcgHeight, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            _ecgBuffer = new float[EcgWidth];
            for (int i = 0; i < EcgWidth; i++) _ecgBuffer[i] = 0.5f;
            _ecgPixels = new Color32[EcgWidth * EcgHeight];
            for (int i = 0; i < _ecgPixels.Length; i++) _ecgPixels[i] = EcgBgColor;
            _ecgTexture.SetPixels32(_ecgPixels);
            _ecgTexture.Apply(false);
            _ecgImage.texture = _ecgTexture;
        }

        private void UpdateEcg(float dt)
        {
            if (_ecgTexture == null || _ecgBuffer == null || _ecgPixels == null) return;

            // Lógica idêntica à versão V5 (BandAidUI.UpdateEcg)
            float bpm = Mathf.Lerp(200f, 100f, _ecgHpRatio);
            float beatInterval = 60f / bpm;
            float basePixelsPerSec = EcgWidth / 4f;
            float bpmFactor = bpm / 80f;
            float pixelsPerSec = basePixelsPerSec * Mathf.Lerp(0.8f, 1.4f, (bpmFactor - 0.8f) / 0.95f);

            _ecgTimer += dt * pixelsPerSec;
            _ecgBeatTimer += dt;

            int steps = Mathf.FloorToInt(_ecgTimer);
            if (steps <= 0) return;
            _ecgTimer -= steps;
            steps = Mathf.Min(steps, 5);

            for (int s = 0; s < steps; s++)
            {
                if (_ecgPulseActive)
                {
                    _ecgBuffer[_ecgWritePos] = EcgWaveV5[_ecgWavePos];
                    _ecgWavePos++;
                    if (_ecgWavePos >= EcgWaveV5.Length)
                    {
                        _ecgWavePos = 0;
                        _ecgPulseActive = false;
                        _ecgBeatTimer = 0f;
                    }
                }
                else
                {
                    _ecgBuffer[_ecgWritePos] = 0.5f;
                    if (_ecgBeatTimer >= beatInterval && _ecgHpRatio > 0f)
                    {
                        _ecgPulseActive = true;
                        _ecgWavePos = 0;
                    }
                }
                _ecgWritePos = (_ecgWritePos + 1) % EcgWidth;
            }

            RenderEcgTextureV5();

            // Coração pulsando sincronizado com o pico R do ECG (idêntico à V5)
            if (_ecgHeartImage != null)
            {
                int lastIdx = (_ecgWritePos + EcgWidth - 1) % EcgWidth;
                float currentVal = _ecgBuffer[lastIdx];
                float deviation = Mathf.Abs(currentVal - 0.5f) * 2f;
                float targetScale = 1f + deviation * 0.75f;
                _ecgHeartImage.transform.localScale = Vector3.Lerp(
                    _ecgHeartImage.transform.localScale,
                    new Vector3(targetScale, targetScale, 1f),
                    dt * 15f);
                _ecgHeartImage.color = _ecgHpRatio <= 0f
                    ? new Color(0.75f, 0.15f, 0.15f, 1f)
                    : (_ecgHpRatio < 0.35f
                        ? new Color(0.95f, 0.25f, 0.25f, 1f)
                        : (_ecgHpRatio < 0.65f ? new Color(0.95f, 0.72f, 0.22f, 1f) : new Color(0.25f, 0.92f, 0.45f, 1f)));
            }
        }

        private static Texture2D GetHeartTexture()
        {
            if (_heartTexture != null) return _heartTexture;
            const int size = 32, ss = 3;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                name = "ICM_AllyEcgHeart"
            };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int hit = 0;
                    for (int sy = 0; sy < ss; sy++)
                    {
                        for (int sx = 0; sx < ss; sx++)
                        {
                            float u = ((x + (sx + 0.5f) / ss) / size * 2f - 1f) * 1.25f;
                            float v = ((y + (sy + 0.5f) / ss) / size * 2f - 1f) * 1.25f + 0.15f;
                            float a = u * u + v * v - 1f;
                            if (a * a * a - u * u * v * v * v <= 0f) hit++;
                        }
                    }
                    px[y * size + x] = new Color32(255, 255, 255, (byte)(255 * hit / (ss * ss)));
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            _heartTexture = tex;
            return tex;
        }

        private void RenderEcgTextureV5()
        {
            Color32[] pixels = _ecgPixels;
            Color32 bg = EcgBgColor;

            Color lineColor = _ecgHpRatio <= 0f
                ? new Color(0.75f, 0.15f, 0.15f, 1f)
                : (_ecgHpRatio < 0.35f
                    ? new Color(0.95f, 0.25f, 0.25f, 1f)
                    : (_ecgHpRatio < 0.65f ? new Color(0.95f, 0.72f, 0.22f, 1f) : new Color(0.25f, 0.92f, 0.45f, 1f)));
            Color32 lineCol32 = lineColor;
            Color32 glowCol32 = new Color(lineColor.r * 0.3f, lineColor.g * 0.3f, lineColor.b * 0.3f, 0.35f);

            for (int i = 0; i < pixels.Length; i++) pixels[i] = bg;

            Color32 gridCol = new Color32(10, 18, 22, 45);
            for (int gridY = 0; gridY < EcgHeight; gridY += (EcgHeight / 4))
            {
                for (int x = 0; x < EcgWidth; x++)
                    pixels[gridY * EcgWidth + x] = gridCol;
            }

            for (int x = 0; x < EcgWidth; x++)
            {
                int bufIdx = (_ecgWritePos + x) % EcgWidth;
                float val = _ecgBuffer[bufIdx];
                int y = Mathf.Clamp(Mathf.RoundToInt(val * (EcgHeight - 1)), 0, EcgHeight - 1);

                pixels[y * EcgWidth + x] = lineCol32;
                if (y > 0) pixels[(y - 1) * EcgWidth + x] = glowCol32;
                if (y < EcgHeight - 1) pixels[(y + 1) * EcgWidth + x] = glowCol32;

                if (x > 0)
                {
                    int prevBufIdx = (_ecgWritePos + x - 1) % EcgWidth;
                    int prevY = Mathf.Clamp(Mathf.RoundToInt(_ecgBuffer[prevBufIdx] * (EcgHeight - 1)), 0, EcgHeight - 1);
                    int minY = Mathf.Min(y, prevY);
                    int maxY = Mathf.Max(y, prevY);
                    for (int fillY = minY; fillY <= maxY; fillY++)
                        pixels[fillY * EcgWidth + x] = lineCol32;
                }

                if (x < 15)
                {
                    float fade = x / 15f;
                    int idx = y * EcgWidth + x;
                    Color32 c = pixels[idx];
                    pixels[idx] = new Color32(
                        (byte)(c.r * fade), (byte)(c.g * fade), (byte)(c.b * fade), (byte)(c.a * fade));
                }
            }

            _ecgTexture.SetPixels32(pixels);
            _ecgTexture.Apply(false);
        }

        private static GameObject CreatePanel(string name, Transform parent, Color32 color, float height)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            le.flexibleHeight = 0f;
            var img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }

        private Text CreateText(string name, Transform parent, string content, int size, FontStyle style, Color32 color, TextAnchor align)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var txt = go.AddComponent<Text>();
            txt.font = _uiFont;
            txt.supportRichText = true;
            txt.text = content;
            txt.fontSize = size;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = align;
            txt.raycastTarget = false;
            return txt;
        }
    }

    internal sealed class AllyTourniquetClickCatcher : MonoBehaviour, IPointerClickHandler
    {
        private AllyHealthInventoryColumn _owner;
        private EBodyPart _part;

        internal void Init(AllyHealthInventoryColumn owner, EBodyPart part)
        {
            _owner = owner;
            _part = part;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData != null && eventData.button == PointerEventData.InputButton.Right)
            {
                _owner?.OnRightClickLimb(_part, eventData);
            }
        }
    }

    // ============================================================
    // Patches SPT 4.0 (ItemsPanel.Show, InventoryScreen.Close, ItemView.method_8)
    // ============================================================

    [HarmonyPatch(typeof(ItemsPanel), nameof(ItemsPanel.Show))]
    internal static class AllyHealthItemsPanelShowPatch
    {
        [HarmonyPrefix]
        static void Prefix(CompoundItem lootItem, bool inRaid)
        {
            // Sempre devolve o InventoryScreenHealthPanel nativo ANTES de ItemsPanel.Show rodar
            // (assim a aba SAÚDE do próprio jogador ou o loot funcionam 100% vanilla)
            AllyHealthInventoryColumn.Hide();
        }

        [HarmonyPostfix]
        static void Postfix(ItemsPanel __instance, CompoundItem lootItem, ItemsPanel.EItemsTab currentTab, bool inRaid)
        {
            if (!inRaid || lootItem != null || currentTab != ItemsPanel.EItemsTab.Gear || !BandAidController.IsInventoryMedicSessionActive)
            {
                AllyHealthInventoryColumn.Hide();
                return;
            }

            var patient = BandAidController.Instance?.TargetPatient;
            if (patient != null)
            {
                AllyHealthInventoryColumn.ShowFor(__instance, patient);
            }
        }
    }

    [HarmonyPatch(typeof(InventoryScreen), nameof(InventoryScreen.Close))]
    internal static class AllyHealthInventoryScreenClosePatch
    {
        [HarmonyPostfix]
        static void Postfix()
        {
            AllyHealthInventoryColumn.Hide();
            if (BandAidController.IsInventoryMedicSessionActive && !BandAidController.SuppressDeactivateOnInventoryClose)
            {
                BandAidController.Instance?.DeactivateMedicModeExternal();
            }
        }
    }

    /// <summary>
    /// REV-01-02 — Intercepta soltar item arrastado sobre o Painel Médico do Aliado:
    /// cancela o drag nativo (sem dropar no chão!) e inicia o tratamento no aliado.
    /// </summary>
    [HarmonyPatch(typeof(ItemView), "method_8", new[] { typeof(ItemContextClass), typeof(PointerEventData) })]
    internal static class AllyHealthDragDropInterceptPatch
    {
        [HarmonyPrefix]
        static bool Prefix(ItemContextClass dragItemContext, PointerEventData eventData)
        {
            if (dragItemContext?.Item == null || eventData == null) return true;
            if (!AllyHealthInventoryColumn.IsVisible) return true;

            if (AllyHealthInventoryColumn.TryHandleDroppedItem(dragItemContext.Item, eventData))
            {
                dragItemContext.DragCancelled();
                return false;
            }
            return true;
        }
    }

    /// <summary>
    /// Libera HasPartsToApply(item) para qualquer item médico enquanto o Painel Médico do Aliado estiver aberto,
    /// garantindo que duplo clique e clique direito -> "Aplicar no aliado" funcionem mesmo com o médico 100% saudável.
    /// </summary>
    [HarmonyPatch]
    internal static class AllyHealthHasPartsToApplyPatch
    {
        static bool Prepare() => TargetMethod() != null;

        static MethodBase TargetMethod()
        {
            var baseType = typeof(ActiveHealthController).BaseType;
            return baseType != null ? AccessTools.Method(baseType, "HasPartsToApply", new[] { typeof(Item) }) : null;
        }

        [HarmonyPostfix]
        static void Postfix(Item item, ref IResult __result)
        {
            if (!AllyHealthInventoryColumn.IsVisible) return;
            if (__result != null && __result.Succeed) return;
            if (!ItemDatabase.IsMedicalItem(item)) return;

            __result = SuccessfulResult.New;
        }
    }

    /// <summary>
    /// Redireciona 100% do DUPLO CLIQUE e do BOTÃO DIREITO -> "Usar" em qualquer item médico do inventário
    /// para o PACIENTE enquanto o Painel Médico do Aliado estiver aberto (nunca cura o médico por acidente).
    /// </summary>
    [HarmonyPatch(typeof(ContextInteractionsAbstractClass), nameof(ContextInteractionsAbstractClass.ExecuteInteractionInternal), new[] { typeof(EItemInfoButton) })]
    internal static class AllyHealthContextUseRedirectPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.High)]
        static bool Prefix(ContextInteractionsAbstractClass __instance, EItemInfoButton interaction)
        {
            if (!AllyHealthInventoryColumn.IsVisible) return true;
            if (interaction != EItemInfoButton.Use) return true;

            var item = __instance?.Item_0;
            if (!ItemDatabase.IsMedicalItem(item)) return true;

            // Se for torniquete já travado em uso no próprio médico, mantém o fluxo de remoção do Item 036
            if (TourniquetManager.IsItemInUse(item)) return true;

            BandAidController.Instance?.StartHealFromInventory(item);
            return false;
        }
    }

    /// <summary>
    /// Troca o rótulo do botão direito "Usar" por "Aplicar no aliado" em itens médicos enquanto o Painel Médico estiver aberto.
    /// </summary>
    [HarmonyPatch]
    internal static class AllyHealthContextUseCaptionPatch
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
            if (!AllyHealthInventoryColumn.IsVisible) return;
            if (interaction != EItemInfoButton.Use) return;

            if (contextInteractions is ContextInteractionsAbstractClass ctx && ctx.Item_0 != null
                && ItemDatabase.IsMedicalItem(ctx.Item_0)
                && !TourniquetManager.IsItemInUse(ctx.Item_0))
            {
                caption = TRLImmersiveCombatMedicine.Trauma.TraumaLocale.IsGamePortuguese()
                    ? "Aplicar no aliado"
                    : "Apply to ally";
            }
        }
    }

    /// <summary>
    /// Inibe qualquer tentativa de auto-cura da IA (vanilla/SAIN/ORBIT) em um bot enquanto ele
    /// estiver sob atendimento médico OU enquanto tiver um torniquete aplicado pelo médico:
    /// bloqueia tanto DoMedEffect quanto a IA puxar itens médicos nas mãos (SetInHands / BotFirstAidClass).
    /// </summary>
    [HarmonyPatch(typeof(ActiveHealthController), nameof(ActiveHealthController.DoMedEffect))]
    internal static class BotUnderMedicCareBlockSelfHealPatch
    {
        internal static bool ShouldBlockBotSelfHeal(Player player)
        {
            return player != null && player.IsAI
                && (BandAidController.IsBotUnderMedicCare(player) || TourniquetManager.HasAnyTourniquet(player.ProfileId));
        }

        [HarmonyPrefix]
        static bool Prefix(ActiveHealthController __instance, ref IEffect __result)
        {
            if (MedicalLogic.IsApplyingDoctorEffect) return true;
            var player = TourniquetManager.ResolvePlayerByHealthController(__instance);
            if (ShouldBlockBotSelfHeal(player))
            {
                __result = null;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch]
    internal static class BotUnderMedicCareBlockSetInHandsMedsPatch
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (var m in typeof(Player).GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (m.Name != nameof(Player.SetInHands)) continue;
                var ps = m.GetParameters();
                if (ps.Length >= 1 && ps[0].ParameterType == typeof(MedsItemClass))
                    yield return m;
            }
        }

        [HarmonyPrefix]
        static bool Prefix(Player __instance)
        {
            return !BotUnderMedicCareBlockSelfHealPatch.ShouldBlockBotSelfHeal(__instance);
        }
    }

    internal static class BotFirstAidOwnerHelper
    {
        private static readonly FieldInfo _fiBotOwner = FindBotOwnerField();

        private static FieldInfo FindBotOwnerField()
        {
            for (Type t = typeof(BotFirstAidClass); t != null; t = t.BaseType)
            {
                foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    if (f.FieldType == typeof(BotOwner)) return f;
                }
            }
            return null;
        }

        internal static Player GetPlayer(BotFirstAidClass fa)
        {
            if (fa == null || _fiBotOwner == null) return null;
            return (_fiBotOwner.GetValue(fa) as BotOwner)?.GetPlayer;
        }
    }

    [HarmonyPatch(typeof(BotFirstAidClass), nameof(BotFirstAidClass.ShallStartUse))]
    internal static class BotUnderMedicCareBlockFirstAidShallStartUsePatch
    {
        [HarmonyPrefix]
        static bool Prefix(BotFirstAidClass __instance, ref bool __result)
        {
            var player = BotFirstAidOwnerHelper.GetPlayer(__instance);
            if (BotUnderMedicCareBlockSelfHealPatch.ShouldBlockBotSelfHeal(player))
            {
                __result = false;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(BotFirstAidClass), nameof(BotFirstAidClass.TryApplyToCurrentPart))]
    internal static class BotUnderMedicCareBlockFirstAidTryApplyPatch
    {
        [HarmonyPrefix]
        static bool Prefix(BotFirstAidClass __instance)
        {
            var player = BotFirstAidOwnerHelper.GetPlayer(__instance);
            return !BotUnderMedicCareBlockSelfHealPatch.ShouldBlockBotSelfHeal(player);
        }
    }
}
