using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using TRL_SpeakFromTarkov.Audio;
using TRL_SpeakFromTarkov.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TRL_SpeakFromTarkov.UI
{
    /// <summary>
    /// Painel TRL unificado (Alt + P) em uGUI seguindo 1:1 o TRL Design System (TRL-Academy / Launcher4.0-v2).
    /// Focado exclusivamente em 2 abas:
    ///   0. MIXER DE JOGADORES (volume individual 0-200% e mute por jogador)
    ///   1. CALIBRADOR DE VOZ (assistente P10/P95 de Sussurro / Normal / Alto com barra VU ao vivo)
    /// Ajustes finos e atalhos permanecem no F12.
    /// ref: backlog/021-painel-configuracoes-trl-theme/
    /// </summary>
    public sealed class SftSettingsModalView : MonoBehaviour
    {
        private static SftSettingsModalView? _activeInstance;
        private static Font? _cachedUiFont;
        private static Font? _cachedMonoFont;

        public static bool IsOpen => _activeInstance != null && _activeInstance.gameObject != null && _activeInstance.gameObject.activeSelf;

        private static readonly string[] TabTitles =
        {
            "MIXER DE JOGADORES",
            "CALIBRADOR DE VOZ"
        };

        private enum CalibrationStep
        {
            Intro = 0,
            Whisper = 1,
            Normal = 2,
            Loud = 3,
            Summary = 4
        }

        private sealed class TabButtonRefs
        {
            public Image Background = null!;
            public Image BottomAccent = null!;
            public Text Label = null!;
        }

        private Font _uiFont = null!;
        private Font _monoFont = null!;
        private ScrollRect _scrollRect = null!;
        private RectTransform _contentRt = null!;
        private readonly List<TabButtonRefs> _tabButtons = new List<TabButtonRefs>(2);
        private int _selectedTab = -1;

        // Estado do Calibrador de Voz (P10/P95 idêntico ao VoiceCalibrationHUD)
        private CalibrationStep _calStep = CalibrationStep.Intro;
        private bool _isRecordingPhase;
        private readonly List<float> _samplesRecorded = new List<float>(256);
        private float _whisperMin = 0.003f, _whisperMax = 0.020f;
        private float _normalMin = 0.025f, _normalMax = 0.080f;
        private float _loudMax = 0.200f;
        private float _calWhisperToNormal = 0.022f;
        private float _calNormalToLoud = 0.085f;
        private float _calLoudMax = 0.150f;
        private bool _stepAnalyzed;

        // Referências ao vivo do VU Meter no Calibrador (atualizadas em Update, zero GC)
        private RectTransform? _vuFillRt;
        private Image? _vuFillImg;
        private Text? _vuReadoutText;
        private Text? _samplesCountText;

        private CursorLockMode _prevCursorLock;
        private bool _prevCursorVisible;
        private bool _savedCursorState;
        private bool _createdEventSystem;
        private GameObject? _ownEventSystemGo;

        public static void Toggle(int initialTab = 0)
        {
            if (IsOpen) CloseFromUser();
            else Show(initialTab);
        }

        public static void Show(int initialTab = 0)
        {
            try
            {
                if (Fika.Core.Main.Utils.FikaBackendUtils.IsHeadless) return;
            }
            catch { }

            if (IsOpen)
            {
                _activeInstance?.SelectTab(initialTab);
                return;
            }

            ForceCloseImmediate();

            var rootGo = new GameObject("TRL_SFT_SettingsModal");
            DontDestroyOnLoad(rootGo);
            var view = rootGo.AddComponent<SftSettingsModalView>();
            _activeInstance = view;
            view.BuildUi(initialTab);
        }

        public static void CloseFromUser()
        {
            ForceCloseImmediate();
        }

        public static void ForceCloseImmediate()
        {
            var inst = _activeInstance;
            _activeInstance = null;
            if (inst != null && inst.gameObject != null)
            {
                Destroy(inst.gameObject);
            }
        }

        private static void SetGameInputBlocked(bool blocked)
        {
            try
            {
                if (EFT.GamePlayerOwner.MyPlayer != null)
                {
                    EFT.GamePlayerOwner.IgnoreInputWithKeepResetLook = blocked;
                    EFT.GamePlayerOwner.IgnoreInputInNPCDialog = blocked;
                }
            }
            catch { }
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseFromUser();
                return;
            }

            // Atualiza VU meter e coleta amostras durante a gravação do Calibrador
            if (_selectedTab == 1 && _calStep >= CalibrationStep.Whisper && _calStep <= CalibrationStep.Loud)
            {
                var proc = VoipController.Instance?.processor;
                float level = proc != null ? proc.RawLevel : 0f;

                if (_isRecordingPhase && level > 0.002f)
                {
                    _samplesRecorded.Add(level);
                }

                if (_vuFillRt != null && _vuFillImg != null)
                {
                    float norm = Mathf.Clamp01(level / 0.15f);
                    _vuFillRt.anchorMax = new Vector2(norm, 1f);
                    _vuFillImg.color = norm > 0.70f ? TrlTheme.DangerStrong : (norm > 0.35f ? TrlTheme.Warning : TrlTheme.Success);
                }

                if (_vuReadoutText != null)
                {
                    _vuReadoutText.text = $"{level:F4} RMS";
                }

                if (_samplesCountText != null)
                {
                    _samplesCountText.text = _isRecordingPhase
                        ? $"GRAVANDO...  ({_samplesRecorded.Count} amostras capturadas)"
                        : (_stepAnalyzed ? $"ANÁLISE CONCLUÍDA  ({_samplesRecorded.Count} amostras)" : "PRONTO PARA GRAVAR");
                }
            }
        }

        void LateUpdate()
        {
            if (Singleton<GameWorld>.Instantiated)
            {
                if (Cursor.lockState != CursorLockMode.None) Cursor.lockState = CursorLockMode.None;
                if (!Cursor.visible) Cursor.visible = true;
            }
        }

        void OnDestroy()
        {
            // AUD-04-02: garante persistência imediata ao fechar o painel Alt+P
            PlayerVolumeMixerHUD.FlushPendingSave();

            if (_activeInstance == this)
                _activeInstance = null;

            SetGameInputBlocked(false);

            if (_savedCursorState)
            {
                _savedCursorState = false;
                if (Singleton<GameWorld>.Instantiated)
                {
                    Cursor.lockState = _prevCursorLock;
                    Cursor.visible = _prevCursorVisible;
                }
            }

            if (_createdEventSystem && _ownEventSystemGo != null)
            {
                Destroy(_ownEventSystemGo);
                _ownEventSystemGo = null;
            }
        }

        private void BuildUi(int initialTab)
        {
            if (VoIPPlugin.WhisperThreshold != null) _calWhisperToNormal = VoIPPlugin.WhisperThreshold.Value;
            if (VoIPPlugin.NormalThreshold != null) _calNormalToLoud = VoIPPlugin.NormalThreshold.Value;
            if (VoIPPlugin.LoudThreshold != null) _calLoudMax = VoIPPlugin.LoudThreshold.Value;

            _prevCursorLock = Cursor.lockState;
            _prevCursorVisible = Cursor.visible;
            _savedCursorState = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SetGameInputBlocked(true);

            if (EventSystem.current == null)
            {
                _ownEventSystemGo = new GameObject("TRL_SFT_EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                DontDestroyOnLoad(_ownEventSystemGo);
                _createdEventSystem = true;
            }

            _uiFont = ResolveUiFont();
            _monoFont = ResolveMonoFont(_uiFont);

            // 1. Canvas raiz (ScreenSpaceOverlay, ScaleWithScreenSize 1920x1080, match=0.5f)
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 25100;

            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            gameObject.AddComponent<GraphicRaycaster>();

            // 2. Backdrop modal escuro
            var backdropGo = CreateUiObject("Backdrop", transform);
            StretchFull(backdropGo.GetComponent<RectTransform>());
            var backdropImg = backdropGo.AddComponent<Image>();
            backdropImg.color = TrlTheme.BgOverlay;
            backdropImg.raycastTarget = true;

            // 3. Janela central (860 x 620) com borda metálica 1px (cantos retos R2)
            var borderGo = CreateUiObject("WindowBorder", backdropGo.transform);
            var borderRt = borderGo.GetComponent<RectTransform>();
            borderRt.anchorMin = new Vector2(0.5f, 0.5f);
            borderRt.anchorMax = new Vector2(0.5f, 0.5f);
            borderRt.pivot = new Vector2(0.5f, 0.5f);
            borderRt.anchoredPosition = Vector2.zero;
            borderRt.sizeDelta = new Vector2(860f, 620f);
            borderGo.AddComponent<Image>().color = TrlTheme.EdgeStrong;

            var panelGo = CreateUiObject("WindowPanel", borderGo.transform);
            var panelRt = panelGo.GetComponent<RectTransform>();
            panelRt.anchorMin = Vector2.zero;
            panelRt.anchorMax = Vector2.one;
            panelRt.offsetMin = new Vector2(1f, 1f);
            panelRt.offsetMax = new Vector2(-1f, -1f);
            panelGo.AddComponent<Image>().color = TrlTheme.BgApp;

            var rootVlg = panelGo.AddComponent<VerticalLayoutGroup>();
            rootVlg.childControlWidth = true;
            rootVlg.childControlHeight = true;
            rootVlg.childForceExpandWidth = true;
            rootVlg.childForceExpandHeight = false;
            rootVlg.spacing = 0f;

            // 4. Cabeçalho (68px) + Linha Laser Vermelha TRL (R1 — máximo 1 por janela)
            BuildHeader(panelGo.transform);
            TrlTheme.CreateLaserDivider(panelGo.transform, 2f);

            // 5. Barra de 2 Abas (40px fixo)
            BuildTabsBar(panelGo.transform);
            CreateDivider(panelGo.transform, TrlTheme.Edge, 1f);

            // 6. Área rolável com Scrollbar TRL
            BuildScrollArea(panelGo.transform);
            CreateDivider(panelGo.transform, TrlTheme.Edge, 1f);

            // 7. Rodapé fixo (52px)
            BuildFooter(panelGo.transform);

            SelectTab(Mathf.Clamp(initialTab, 0, TabTitles.Length - 1));
        }

        private void BuildHeader(Transform parent)
        {
            var headerGo = CreateUiObject("Header", parent);
            var le = headerGo.AddComponent<LayoutElement>();
            le.preferredHeight = 68f;
            le.minHeight = 68f;
            le.flexibleHeight = 0f;
            headerGo.AddComponent<Image>().color = TrlTheme.BgRaised;

            var innerGo = CreateUiObject("HeaderInner", headerGo.transform);
            StretchFull(innerGo.GetComponent<RectTransform>());
            var hlg = innerGo.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(22, 20, 12, 10);
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            var titleCol = CreateUiObject("TitleCol", innerGo.transform);
            titleCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
            var vlg = titleCol.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 3f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            CreateText(titleCol.transform, "TRL // SPEAK FROM TARKOV", 18, FontStyle.Bold, TrlTheme.AccentStrong, TextAnchor.MiddleLeft);
            CreateText(titleCol.transform, "MIXER DE VOZ & CALIBRADOR DE MICROFONE   •   v1.16.5", 11, FontStyle.Normal, TrlTheme.FgMuted, TextAnchor.MiddleLeft, useMono: true);

            var closeBtn = CreateButton(innerGo.transform, "×", 36f, 34f, TrlTheme.Surface3, TrlTheme.Fg, 18, CloseFromUser);
            closeBtn.GetComponent<LayoutElement>().flexibleWidth = 0f;
        }

        private void BuildTabsBar(Transform parent)
        {
            var barGo = CreateUiObject("TabsBar", parent);
            var le = barGo.AddComponent<LayoutElement>();
            le.preferredHeight = 40f;
            le.minHeight = 40f;
            le.flexibleHeight = 0f;
            barGo.AddComponent<Image>().color = TrlTheme.GroundDeep;

            var hlg = barGo.AddComponent<HorizontalLayoutGroup>();
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;
            hlg.spacing = 1f;

            _tabButtons.Clear();
            for (int i = 0; i < TabTitles.Length; i++)
            {
                int tabIndex = i;
                var tabGo = CreateUiObject($"Tab_{i}", barGo.transform);
                var bg = tabGo.AddComponent<Image>();
                bg.color = TrlTheme.GroundDeep;

                var btn = tabGo.AddComponent<Button>();
                btn.targetGraphic = bg;
                btn.onClick.AddListener(() => SelectTab(tabIndex));

                var lblGo = CreateUiObject("Label", tabGo.transform);
                StretchFull(lblGo.GetComponent<RectTransform>());
                var lbl = lblGo.AddComponent<Text>();
                lbl.font = _uiFont;
                lbl.fontSize = 12;
                lbl.fontStyle = FontStyle.Bold;
                lbl.alignment = TextAnchor.MiddleCenter;
                lbl.color = TrlTheme.FgMuted;
                lbl.text = TabTitles[i];
                lbl.raycastTarget = false;

                var accentGo = CreateUiObject("BottomAccent", tabGo.transform);
                var accentRt = accentGo.GetComponent<RectTransform>();
                accentRt.anchorMin = new Vector2(0f, 0f);
                accentRt.anchorMax = new Vector2(1f, 0f);
                accentRt.pivot = new Vector2(0.5f, 0f);
                accentRt.sizeDelta = new Vector2(0f, 2f);
                var accentImg = accentGo.AddComponent<Image>();
                accentImg.color = TrlTheme.Accent;
                accentImg.raycastTarget = false;
                accentImg.enabled = false;

                _tabButtons.Add(new TabButtonRefs
                {
                    Background = bg,
                    BottomAccent = accentImg,
                    Label = lbl
                });
            }
        }

        private void BuildScrollArea(Transform parent)
        {
            var scrollGo = CreateUiObject("ScrollArea", parent);
            var le = scrollGo.AddComponent<LayoutElement>();
            le.flexibleHeight = 1f;
            le.minHeight = 200f;

            _scrollRect = scrollGo.AddComponent<ScrollRect>();
            _scrollRect.horizontal = false;
            _scrollRect.vertical = true;
            _scrollRect.movementType = ScrollRect.MovementType.Clamped;
            _scrollRect.scrollSensitivity = 36f;

            var viewportGo = CreateUiObject("Viewport", scrollGo.transform);
            var viewportRt = viewportGo.GetComponent<RectTransform>();
            viewportRt.anchorMin = Vector2.zero;
            viewportRt.anchorMax = Vector2.one;
            viewportRt.offsetMin = Vector2.zero;
            viewportRt.offsetMax = new Vector2(-12f, 0f);
            viewportGo.AddComponent<Image>().color = TrlTheme.BgApp;
            var mask = viewportGo.AddComponent<Mask>();
            mask.showMaskGraphic = true;

            var contentGo = CreateUiObject("Content", viewportGo.transform);
            _contentRt = contentGo.GetComponent<RectTransform>();
            _contentRt.anchorMin = new Vector2(0f, 1f);
            _contentRt.anchorMax = new Vector2(1f, 1f);
            _contentRt.pivot = new Vector2(0.5f, 1f);
            _contentRt.anchoredPosition = Vector2.zero;
            _contentRt.sizeDelta = Vector2.zero;

            var vlg = contentGo.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(22, 18, 18, 22);
            vlg.spacing = 10f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = contentGo.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Scrollbar vertical estilizada no padrão TRL
            var sbGo = CreateUiObject("VerticalScrollbar", scrollGo.transform);
            var sbRt = sbGo.GetComponent<RectTransform>();
            sbRt.anchorMin = new Vector2(1f, 0f);
            sbRt.anchorMax = new Vector2(1f, 1f);
            sbRt.pivot = new Vector2(1f, 0.5f);
            sbRt.offsetMin = new Vector2(-10f, 4f);
            sbRt.offsetMax = new Vector2(-2f, -4f);
            sbGo.AddComponent<Image>().color = TrlTheme.GroundDeep;

            var slidingAreaGo = CreateUiObject("Sliding Area", sbGo.transform);
            StretchFull(slidingAreaGo.GetComponent<RectTransform>());

            var handleGo = CreateUiObject("Handle", slidingAreaGo.transform);
            var handleRt = handleGo.GetComponent<RectTransform>();
            StretchFull(handleRt);
            var handleImg = handleGo.AddComponent<Image>();
            handleImg.color = TrlTheme.AccentDim;

            var scrollbar = sbGo.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            scrollbar.handleRect = handleRt;
            scrollbar.targetGraphic = handleImg;
            var colors = scrollbar.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.25f, 1.25f, 1.25f, 1f);
            colors.pressedColor = new Color(1.4f, 1.4f, 1.4f, 1f);
            scrollbar.colors = colors;

            _scrollRect.viewport = viewportRt;
            _scrollRect.content = _contentRt;
            _scrollRect.verticalScrollbar = scrollbar;
            _scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            _scrollRect.verticalScrollbarSpacing = 2f;
        }

        private void BuildFooter(Transform parent)
        {
            var footerGo = CreateUiObject("Footer", parent);
            var le = footerGo.AddComponent<LayoutElement>();
            le.preferredHeight = 52f;
            le.minHeight = 52f;
            le.flexibleHeight = 0f;
            footerGo.AddComponent<Image>().color = TrlTheme.BgRaised;

            var hlg = footerGo.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(20, 20, 9, 9);
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            string openKey = VoIPPlugin.OpenSettingsKey != null ? VoIPPlugin.OpenSettingsKey.Value.ToString() : "Alt + P";
            var hint = CreateText(footerGo.transform, $"Ajustes avançados no [F12]   •   [{openKey}] ou [ESC] para fechar", 11, FontStyle.Normal, TrlTheme.FgMuted, TextAnchor.MiddleLeft, useMono: true);
            hint.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CreateButton(footerGo.transform, "FECHAR", 120f, 34f, TrlTheme.Accent, TrlTheme.FgOnAccent, 12, CloseFromUser);
        }

        private void SelectTab(int index)
        {
            if (index < 0 || index >= TabTitles.Length) return;
            _selectedTab = index;
            _isRecordingPhase = false;

            for (int i = 0; i < _tabButtons.Count; i++)
            {
                bool active = i == index;
                _tabButtons[i].Background.color = active ? TrlTheme.BgPanel : TrlTheme.GroundDeep;
                _tabButtons[i].Label.color = active ? TrlTheme.AccentStrong : TrlTheme.FgMuted;
                _tabButtons[i].BottomAccent.enabled = active;
            }

            RebuildTabContent(index);
            if (_scrollRect != null)
                _scrollRect.verticalNormalizedPosition = 1f;
        }

        private void RebuildTabContent(int index)
        {
            _vuFillRt = null;
            _vuFillImg = null;
            _vuReadoutText = null;
            _samplesCountText = null;

            for (int i = _contentRt.childCount - 1; i >= 0; i--)
            {
                Destroy(_contentRt.GetChild(i).gameObject);
            }

            if (index == 0) PopulateMixerTab();
            else PopulateCalibratorTab();
        }

        // ═══════════════════════════════════════════════════════════════
        // ABA 0: MIXER DE JOGADORES (VOLUME INDIVIDUAL 0% - 200% + MUTE)
        // ═══════════════════════════════════════════════════════════════
        private void PopulateMixerTab()
        {
            AddSectionHeader("REGULADOR DE VOLUME DAS VOZES DOS JOGADORES");

            // Item 024 (Decisão D2): exibe apenas jogadores ativos na sessão atual:
            // - Em raid: RegisteredPlayers humanos (inclui aliados mortos no Canal 2)
            // - No menu: membros conectados ao canal de voz atual (MenuVoipHUD)
            // O histórico salvo no JSON continua preservado sem poluir a lista.
            var players = new List<(string ProfileId, string Nickname, string StatusLabel, Color StatusColor)>();
            var seenIds = new HashSet<string>();
            bool inRaid = Singleton<GameWorld>.Instantiated;

            if (inRaid && Singleton<GameWorld>.Instance.RegisteredPlayers != null)
            {
                var mainId = Singleton<GameWorld>.Instance.MainPlayer?.ProfileId;
                foreach (var p in Singleton<GameWorld>.Instance.RegisteredPlayers)
                {
                    if (p == null || string.IsNullOrEmpty(p.ProfileId) || p.IsYourPlayer || p.ProfileId == mainId) continue;
                    if (p.IsAI) continue;
                    if (!seenIds.Add(p.ProfileId)) continue;

                    string nick = p.Profile?.Nickname ?? PlayerVolumeMixerHUD.GetSavedNickname(p.ProfileId) ?? p.ProfileId;
                    PlayerVolumeMixerHUD.RegisterNickname(p.ProfileId, nick);

                    bool isDead = p.HealthController != null && !p.HealthController.IsAlive;
                    string status = isDead ? "MORTO (CANAL 2)" : "EM RAID";
                    Color statusColor = isDead ? TrlTheme.Warning : TrlTheme.Success;
                    players.Add((p.ProfileId, nick, status, statusColor));
                }
            }
            else if (!inRaid && MenuVoipHUD.Instance != null)
            {
                var menuMembers = MenuVoipHUD.Instance.GetConnectedChannelMembers();
                foreach (var kvp in menuMembers)
                {
                    if (!seenIds.Add(kvp.Key)) continue;
                    PlayerVolumeMixerHUD.RegisterNickname(kvp.Key, kvp.Value);
                    players.Add((kvp.Key, kvp.Value, "CANAL DO MENU", TrlTheme.Accent));
                }
            }

            if (players.Count == 0)
            {
                string emptyMsg = inRaid
                    ? "Nenhum outro jogador humano nesta raid. O volume individual dos aliados aparece aqui automaticamente quando houver jogadores na partida."
                    : "Nenhum outro jogador conectado ao seu canal de voz no menu. Entre em um canal com aliados ou inicie uma raid coop para ajustar os volumes aqui.";
                AddInfoBanner(emptyMsg);
            }
            else
            {
                foreach (var entry in players)
                {
                    AddMixerPlayerRow(entry.ProfileId, entry.Nickname, entry.StatusLabel, entry.StatusColor);
                }

                AddActionRow("Resetar Todos os Jogadores", "Restaura o volume de todos os jogadores salvos para 100% e remove todos os mutes.", "RESETAR TODOS", () =>
                {
                    PlayerVolumeMixerHUD.ResetAllPlayersToDefault();
                    RebuildTabContent(0);
                });
            }
        }

        private void AddMixerPlayerRow(string profileId, string nickname, string statusLabel, Color statusColor)
        {
            var rowGo = CreateRowCard(56f);
            var hlg = rowGo.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(16, 16, 8, 8);
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            var nameCol = CreateUiObject("NameCol", rowGo.transform);
            nameCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
            var vlg = nameCol.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 2f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            CreateText(nameCol.transform, nickname, 13, FontStyle.Bold, TrlTheme.Fg, TextAnchor.MiddleLeft);
            CreateText(nameCol.transform, statusLabel, 10, FontStyle.Bold, statusColor, TextAnchor.MiddleLeft, useMono: true);

            bool muted = PlayerVolumeMixerHUD.IsPlayerMuted(profileId);
            float rawVol = PlayerVolumeMixerHUD.GetSavedRawVolume(profileId);

            var valTxt = CreateText(rowGo.transform, muted ? "MUTE" : $"{Mathf.RoundToInt(rawVol * 100f)}%", 12, FontStyle.Bold, muted ? TrlTheme.Danger : TrlTheme.AccentStrong, TextAnchor.MiddleRight, useMono: true);
            var valLe = valTxt.gameObject.AddComponent<LayoutElement>();
            valLe.preferredWidth = 58f;
            valLe.minWidth = 58f;

            var slider = CreateTrlSlider(rowGo.transform, 240f, 0f, 2f, rawVol, v =>
            {
                PlayerVolumeMixerHUD.SetPlayerVolume(profileId, v);
                if (!PlayerVolumeMixerHUD.IsPlayerMuted(profileId))
                {
                    valTxt.text = $"{Mathf.RoundToInt(v * 100f)}%";
                    valTxt.color = TrlTheme.AccentStrong;
                }
            });
            slider.gameObject.GetComponent<LayoutElement>().flexibleWidth = 0f;

            CreateButton(rowGo.transform, muted ? "MUTADO" : "MUTE", 88f, 32f, muted ? TrlTheme.DangerStrong : TrlTheme.Surface3, muted ? TrlTheme.FgOnDanger : TrlTheme.Fg, 11, () =>
            {
                PlayerVolumeMixerHUD.SetPlayerMuted(profileId, !muted);
                RebuildTabContent(0);
            });
        }

        // ═══════════════════════════════════════════════════════════════
        // ABA 1: CALIBRADOR DE VOZ (P10 / P95 — 3 FASES + VU AO VIVO)
        // ═══════════════════════════════════════════════════════════════
        private void PopulateCalibratorTab()
        {
            AddSectionHeader("ASSISTENTE DE CALIBRAÇÃO DE MICROFONE & VOZ");

            switch (_calStep)
            {
                case CalibrationStep.Intro:
                    BuildCalibrationIntro();
                    break;
                case CalibrationStep.Whisper:
                    BuildCalibrationRecordingStep(
                        "ETAPA 1 / 3  —  SUSSURRO (WHISPER)",
                        "Fale bem baixo, como se houvesse inimigos na sala ao lado.",
                        "\"Contato à esquerda... mantém silêncio no corredor.\"",
                        CalibrationStep.Normal);
                    break;
                case CalibrationStep.Normal:
                    BuildCalibrationRecordingStep(
                        "ETAPA 2 / 3  —  VOZ NORMAL (CONVERSA)",
                        "Fale no seu tom normal de conversa em esquadrão.",
                        "\"Tô cobrindo a escada, pode avançar para a extração.\"",
                        CalibrationStep.Loud);
                    break;
                case CalibrationStep.Loud:
                    BuildCalibrationRecordingStep(
                        "ETAPA 3 / 3  —  FALAR ALTO / GRITO (LOUD)",
                        "Fale alto como em um combate intenso para calibrar o teto da barra.",
                        "\"GRANADA! RECUA AGORA, DOIS PMCS NA PORTA!\"",
                        CalibrationStep.Summary);
                    break;
                case CalibrationStep.Summary:
                    BuildCalibrationSummary();
                    break;
            }
        }

        private void BuildCalibrationIntro()
        {
            AddInfoBanner("Use a calibração automática em 3 etapas ou refine manualmente os limiares RMS abaixo (ordem automática: VAD < Sussurro < Normal < Teto).");

            AddActionRow("Calibração Automática (3 Etapas)", "Mede Sussurro, Voz Normal e Alto em ~15 segundos e calcula os limiares P10/P95 automaticamente.", "INICIAR CALIBRAÇÃO", () =>
            {
                _calStep = CalibrationStep.Whisper;
                _isRecordingPhase = false;
                _stepAnalyzed = false;
                _samplesRecorded.Clear();
                RebuildTabContent(1);
            });

            BuildManualThresholdControls();
        }

        /// <summary>
        /// Item 024: seção de Ajuste Manual Fino na própria tela de Calibração (Alt+P),
        /// garantindo invariante estrita VAD &lt; Sussurro &lt; Normal &lt; Teto ao arrastar qualquer slider.
        /// </summary>
        private void BuildManualThresholdControls()
        {
            AddSectionHeader("AJUSTE MANUAL FINO (LIMIARES RMS)");

            const float MinStep = 0.002f;
            float vadVal = VoIPPlugin.VADThreshold != null ? VoIPPlugin.VADThreshold.Value : 0.005f;
            float whisperVal = VoIPPlugin.WhisperThreshold != null ? VoIPPlugin.WhisperThreshold.Value : 0.015f;
            float normalVal = VoIPPlugin.NormalThreshold != null ? VoIPPlugin.NormalThreshold.Value : 0.060f;
            float loudVal = VoIPPlugin.LoudThreshold != null ? VoIPPlugin.LoudThreshold.Value : 0.180f;

            // Normaliza ordem inicial caso o .cfg antigo tenha valores invertidos
            vadVal = Mathf.Clamp(vadVal, 0.001f, 0.150f);
            whisperVal = Mathf.Clamp(Mathf.Max(whisperVal, vadVal + MinStep), 0.003f, 0.300f);
            normalVal = Mathf.Clamp(Mathf.Max(normalVal, whisperVal + MinStep), 0.005f, 0.400f);
            loudVal = Mathf.Clamp(Mathf.Max(loudVal, normalVal + MinStep), 0.010f, 0.500f);

            Slider vadSlider = null!;
            Slider whisperSlider = null!;
            Slider normalSlider = null!;
            Slider loudSlider = null!;
            Text vadTxt = null!;
            Text whisperTxt = null!;
            Text normalTxt = null!;
            Text loudTxt = null!;

            void ApplyThresholds(float vad, float whisper, float normal, float loud)
            {
                vad = (float)Math.Round(Mathf.Clamp(vad, 0.001f, 0.150f), 3);
                whisper = (float)Math.Round(Mathf.Clamp(whisper, 0.003f, 0.300f), 3);
                normal = (float)Math.Round(Mathf.Clamp(normal, 0.005f, 0.400f), 3);
                loud = (float)Math.Round(Mathf.Clamp(loud, 0.010f, 0.500f), 3);

                if (VoIPPlugin.VADThreshold != null) VoIPPlugin.VADThreshold.Value = vad;
                if (VoIPPlugin.WhisperThreshold != null) VoIPPlugin.WhisperThreshold.Value = whisper;
                if (VoIPPlugin.NormalThreshold != null) VoIPPlugin.NormalThreshold.Value = normal;
                if (VoIPPlugin.LoudThreshold != null) VoIPPlugin.LoudThreshold.Value = loud;

                if (vadSlider != null) vadSlider.SetValueWithoutNotify(vad);
                if (whisperSlider != null) whisperSlider.SetValueWithoutNotify(whisper);
                if (normalSlider != null) normalSlider.SetValueWithoutNotify(normal);
                if (loudSlider != null) loudSlider.SetValueWithoutNotify(loud);

                if (vadTxt != null) vadTxt.text = $"{vad:F3} RMS";
                if (whisperTxt != null) whisperTxt.text = $"{whisper:F3} RMS";
                if (normalTxt != null) normalTxt.text = $"{normal:F3} RMS";
                if (loudTxt != null) loudTxt.text = $"{loud:F3} RMS";
            }

            (vadSlider, vadTxt) = AddManualThresholdRow(
                "Limiar VAD (Ativação do Mic)",
                "Volume mínimo para abrir o microfone no modo VAD.",
                0.001f, 0.150f, vadVal, v =>
                {
                    float w = Mathf.Max(whisperSlider.value, v + MinStep);
                    float n = Mathf.Max(normalSlider.value, w + MinStep);
                    float l = Mathf.Max(loudSlider.value, n + MinStep);
                    ApplyThresholds(v, w, n, l);
                });

            (whisperSlider, whisperTxt) = AddManualThresholdRow(
                "Sussurro → Normal (Traço 1)",
                "Abaixo deste valor sua voz é considerada sussurro (alcance reduzido).",
                0.003f, 0.300f, whisperVal, w =>
                {
                    float v = Mathf.Min(vadSlider.value, w - MinStep);
                    float n = Mathf.Max(normalSlider.value, w + MinStep);
                    float l = Mathf.Max(loudSlider.value, n + MinStep);
                    ApplyThresholds(v, w, n, l);
                });

            (normalSlider, normalTxt) = AddManualThresholdRow(
                "Normal → Alto (Traço 2)",
                "Acima deste valor sua voz entra em faixa alta / grito (maior alcance).",
                0.005f, 0.400f, normalVal, n =>
                {
                    float w = Mathf.Min(whisperSlider.value, n - MinStep);
                    float v = Mathf.Min(vadSlider.value, w - MinStep);
                    float l = Mathf.Max(loudSlider.value, n + MinStep);
                    ApplyThresholds(v, w, n, l);
                });

            (loudSlider, loudTxt) = AddManualThresholdRow(
                "Teto / Grito 100%",
                "Nível RMS máximo que preenche 100% da barra de voz na HUD.",
                0.010f, 0.500f, loudVal, l =>
                {
                    float n = Mathf.Min(normalSlider.value, l - MinStep);
                    float w = Mathf.Min(whisperSlider.value, n - MinStep);
                    float v = Mathf.Min(vadSlider.value, w - MinStep);
                    ApplyThresholds(v, w, n, l);
                });

            AddActionRow("Restaurar Padrões de Limiar", "Volta VAD (0.005), Sussurro (0.015), Normal (0.060) e Teto (0.180) para os padrões.", "RESTAURAR PADRÕES", () =>
            {
                ApplyThresholds(0.005f, 0.015f, 0.060f, 0.180f);
            });
        }

        private (Slider Slider, Text ValueText) AddManualThresholdRow(string label, string desc, float min, float max, float initialValue, Action<float> onChanged)
        {
            var rowGo = CreateRowCard(56f);
            var hlg = rowGo.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(16, 16, 8, 8);
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            var txtCol = CreateUiObject("TextCol", rowGo.transform);
            txtCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
            var vlg = txtCol.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 2f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            CreateText(txtCol.transform, label, 13, FontStyle.Bold, TrlTheme.Fg, TextAnchor.MiddleLeft);
            CreateText(txtCol.transform, desc, 11, FontStyle.Normal, TrlTheme.FgMuted, TextAnchor.MiddleLeft);

            var valTxt = CreateText(rowGo.transform, $"{initialValue:F3} RMS", 12, FontStyle.Bold, TrlTheme.AccentStrong, TextAnchor.MiddleRight, useMono: true);
            var valLe = valTxt.gameObject.AddComponent<LayoutElement>();
            valLe.preferredWidth = 86f;
            valLe.minWidth = 86f;

            var slider = CreateTrlSlider(rowGo.transform, 210f, min, max, initialValue, onChanged);
            slider.gameObject.GetComponent<LayoutElement>().flexibleWidth = 0f;

            return (slider, valTxt);
        }

        private void BuildCalibrationRecordingStep(string title, string instruction, string phrase, CalibrationStep nextStep)
        {
            var card = CreateRowCard(250f);
            var vlg = card.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 16, 16);
            vlg.spacing = 10f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            CreateText(card.transform, title, 14, FontStyle.Bold, TrlTheme.AccentStrong, TextAnchor.MiddleLeft);
            CreateText(card.transform, instruction, 12, FontStyle.Normal, TrlTheme.FgMuted, TextAnchor.MiddleLeft);

            // Caixa da frase sugerida
            var phraseBox = CreateUiObject("PhraseBox", card.transform);
            var pbLe = phraseBox.AddComponent<LayoutElement>();
            pbLe.preferredHeight = 46f;
            pbLe.minHeight = 46f;
            phraseBox.AddComponent<Image>().color = TrlTheme.GroundDeep;
            var pTxt = CreateText(phraseBox.transform, phrase, 13, FontStyle.Italic, TrlTheme.Accent, TextAnchor.MiddleCenter);
            StretchFull(pTxt.GetComponent<RectTransform>());

            // Barra VU ao vivo
            var vuRow = CreateUiObject("VuRow", card.transform);
            var vuLe = vuRow.AddComponent<LayoutElement>();
            vuLe.preferredHeight = 24f;
            var vuHlg = vuRow.AddComponent<HorizontalLayoutGroup>();
            vuHlg.spacing = 12f;
            vuHlg.childAlignment = TextAnchor.MiddleLeft;
            vuHlg.childControlWidth = true;
            vuHlg.childControlHeight = true;
            vuHlg.childForceExpandWidth = false;
            vuHlg.childForceExpandHeight = true;

            var vuBg = CreateUiObject("VuTrack", vuRow.transform);
            vuBg.AddComponent<LayoutElement>().flexibleWidth = 1f;
            vuBg.AddComponent<Image>().color = TrlTheme.GroundDeep;

            var vuFillGo = CreateUiObject("VuFill", vuBg.transform);
            _vuFillRt = vuFillGo.GetComponent<RectTransform>();
            _vuFillRt.anchorMin = Vector2.zero;
            _vuFillRt.anchorMax = new Vector2(0f, 1f);
            _vuFillRt.offsetMin = Vector2.zero;
            _vuFillRt.offsetMax = Vector2.zero;
            _vuFillImg = vuFillGo.AddComponent<Image>();
            _vuFillImg.color = TrlTheme.Success;

            _vuReadoutText = CreateText(vuRow.transform, "0.0000 RMS", 12, FontStyle.Bold, TrlTheme.AccentStrong, TextAnchor.MiddleRight, useMono: true);
            var vrLe = _vuReadoutText.gameObject.AddComponent<LayoutElement>();
            vrLe.preferredWidth = 100f;
            vrLe.minWidth = 100f;

            _samplesCountText = CreateText(card.transform, "PRONTO PARA GRAVAR", 11, FontStyle.Bold, TrlTheme.FgMuted, TextAnchor.MiddleLeft, useMono: true);

            // Linha de botões da etapa
            var btnRow = CreateUiObject("ButtonsRow", card.transform);
            var brLe = btnRow.AddComponent<LayoutElement>();
            brLe.preferredHeight = 36f;
            var brHlg = btnRow.AddComponent<HorizontalLayoutGroup>();
            brHlg.spacing = 10f;
            brHlg.childAlignment = TextAnchor.MiddleLeft;
            brHlg.childControlWidth = true;
            brHlg.childControlHeight = true;
            brHlg.childForceExpandWidth = false;
            brHlg.childForceExpandHeight = false;

            CreateButton(btnRow.transform,
                _isRecordingPhase ? "PARAR & ANALISAR" : "GRAVAR FASE",
                170f, 34f,
                _isRecordingPhase ? TrlTheme.DangerStrong : TrlTheme.Accent,
                _isRecordingPhase ? TrlTheme.FgOnDanger : TrlTheme.FgOnAccent,
                12, () =>
                {
                    if (!_isRecordingPhase)
                    {
                        _samplesRecorded.Clear();
                        _stepAnalyzed = false;
                        _isRecordingPhase = true;
                    }
                    else
                    {
                        _isRecordingPhase = false;
                        if (_samplesRecorded.Count >= 5)
                        {
                            ProcessStepResult(_calStep);
                            _stepAnalyzed = true;
                        }
                    }
                    RebuildTabContent(1);
                });

            // Item 024: botão de avanço sempre visível (cinza/desabilitado antes da análise → verde/clicável após concluir)
            var nextBtnGo = CreateButton(
                btnRow.transform,
                nextStep == CalibrationStep.Summary ? "VER RESUMO >>" : "PRÓXIMA ETAPA >>",
                160f, 34f,
                _stepAnalyzed ? TrlTheme.Success : TrlTheme.Surface3,
                _stepAnalyzed ? TrlTheme.FgOnAccent : TrlTheme.FgFaint,
                12, () =>
                {
                    if (!_stepAnalyzed) return;
                    _isRecordingPhase = false;
                    _stepAnalyzed = false;
                    _samplesRecorded.Clear();
                    _calStep = nextStep;
                    RebuildTabContent(1);
                });
            var nextBtn = nextBtnGo.GetComponent<Button>();
            if (nextBtn != null) nextBtn.interactable = _stepAnalyzed;

            CreateButton(btnRow.transform, "CANCELAR", 110f, 34f, TrlTheme.Surface3, TrlTheme.Fg, 11, () =>
            {
                _isRecordingPhase = false;
                _stepAnalyzed = false;
                _samplesRecorded.Clear();
                _calStep = CalibrationStep.Intro;
                RebuildTabContent(1);
            });
        }

        private void BuildCalibrationSummary()
        {
            AddInfoBanner("CALIBRAÇÃO CONCLUÍDA — confira os limiares P10/P95 calculados para sua voz e clique em SALVAR E APLICAR.");

            float vVad = (float)Math.Round(Mathf.Max(0.002f, _whisperMin), 3);

            var card = CreateRowCard(150f);
            var vlg = card.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(18, 18, 14, 14);
            vlg.spacing = 6f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            CreateText(card.transform, "RESULTADOS CALCULADOS", 11, FontStyle.Bold, TrlTheme.Success, TextAnchor.MiddleLeft, useMono: true);
            CreateText(card.transform, $"•  Limiar VAD sugerido:           {vVad:F3} RMS", 12, FontStyle.Normal, TrlTheme.Fg, TextAnchor.MiddleLeft, useMono: true);
            CreateText(card.transform, $"•  Traço 1 (Sussurro → Normal):   {_calWhisperToNormal:F3} RMS  (faixa [{_whisperMin:F3} - {_whisperMax:F3}])", 12, FontStyle.Normal, TrlTheme.Fg, TextAnchor.MiddleLeft, useMono: true);
            CreateText(card.transform, $"•  Traço 2 (Normal → Alto):       {_calNormalToLoud:F3} RMS  (faixa [{_normalMin:F3} - {_normalMax:F3}])", 12, FontStyle.Normal, TrlTheme.Fg, TextAnchor.MiddleLeft, useMono: true);
            CreateText(card.transform, $"•  Teto 100% da barra:            {_calLoudMax:F3} RMS", 12, FontStyle.Normal, TrlTheme.Fg, TextAnchor.MiddleLeft, useMono: true);

            var btnCard = CreateRowCard(52f);
            var hlg = btnCard.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(16, 16, 9, 9);
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            CreateButton(btnCard.transform, "SALVAR E APLICAR", 180f, 34f, TrlTheme.Accent, TrlTheme.FgOnAccent, 12, () =>
            {
                if (VoIPPlugin.WhisperThreshold != null) VoIPPlugin.WhisperThreshold.Value = (float)Math.Round(_calWhisperToNormal, 3);
                if (VoIPPlugin.NormalThreshold != null) VoIPPlugin.NormalThreshold.Value = (float)Math.Round(_calNormalToLoud, 3);
                if (VoIPPlugin.LoudThreshold != null) VoIPPlugin.LoudThreshold.Value = (float)Math.Round(_calLoudMax, 3);
                if (VoIPPlugin.VADThreshold != null) VoIPPlugin.VADThreshold.Value = vVad;
                _calStep = CalibrationStep.Intro;
                RebuildTabContent(1);
            });

            CreateButton(btnCard.transform, "RECALIBRAR", 130f, 34f, TrlTheme.Surface3, TrlTheme.Fg, 12, () =>
            {
                _calStep = CalibrationStep.Whisper;
                _isRecordingPhase = false;
                _stepAnalyzed = false;
                _samplesRecorded.Clear();
                RebuildTabContent(1);
            });
        }

        private void ProcessStepResult(CalibrationStep step)
        {
            if (_samplesRecorded.Count < 5) return;
            _samplesRecorded.Sort();

            int p10Idx = Mathf.Clamp((int)(_samplesRecorded.Count * 0.10f), 0, _samplesRecorded.Count - 1);
            int p95Idx = Mathf.Clamp((int)(_samplesRecorded.Count * 0.95f), 0, _samplesRecorded.Count - 1);
            float activeTrough = _samplesRecorded[p10Idx];
            float activePeak = _samplesRecorded[p95Idx];

            switch (step)
            {
                case CalibrationStep.Whisper:
                    _whisperMin = activeTrough;
                    _whisperMax = activePeak;
                    break;
                case CalibrationStep.Normal:
                    _normalMin = activeTrough;
                    _normalMax = activePeak;
                    break;
                case CalibrationStep.Loud:
                    _loudMax = activePeak;
                    _calWhisperToNormal = (float)Math.Round(_whisperMax, 3);
                    _calNormalToLoud = (float)Math.Round(_normalMax, 3);
                    _calLoudMax = (float)Math.Round(Mathf.Min(0.150f, Mathf.Max(_calNormalToLoud + 0.020f, _loudMax)), 3);
                    if (_calLoudMax < 0.150f) _calLoudMax = 0.150f;
                    break;
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // FACTORY HELPERS (TRL DESIGN SYSTEM — R2 CANTOS RETOS)
        // ═══════════════════════════════════════════════════════════════
        private void AddSectionHeader(string title)
        {
            var go = CreateUiObject($"Section_{title}", _contentRt);
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 28f;
            le.minHeight = 28f;
            le.flexibleHeight = 0f;

            var vlg = go.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(2, 2, 6, 2);
            vlg.spacing = 4f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            CreateText(go.transform, title, 11, FontStyle.Bold, TrlTheme.Accent, TextAnchor.MiddleLeft, useMono: true);
            CreateDivider(go.transform, TrlTheme.EdgeAccent, 1f);
        }

        private void AddInfoBanner(string message)
        {
            var card = CreateRowCard(48f, TrlTheme.Tan700);
            var hlg = card.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(14, 14, 6, 6);
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;
            CreateText(card.transform, message, 11, FontStyle.Bold, TrlTheme.AccentStrong, TextAnchor.MiddleLeft, useMono: true);
        }

        private void AddActionRow(string label, string desc, string buttonText, Action onClick)
        {
            var row = CreateRowCard(56f);
            var hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(16, 16, 8, 8);
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            var txtCol = CreateUiObject("TextCol", row.transform);
            txtCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
            var vlg = txtCol.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 2f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            CreateText(txtCol.transform, label, 13, FontStyle.Bold, TrlTheme.Fg, TextAnchor.MiddleLeft);
            CreateText(txtCol.transform, desc, 11, FontStyle.Normal, TrlTheme.FgMuted, TextAnchor.MiddleLeft);

            CreateButton(row.transform, buttonText, 165f, 34f, TrlTheme.Accent, TrlTheme.FgOnAccent, 11, onClick);
        }

        private Slider CreateTrlSlider(Transform parent, float width, float min, float max, float initialValue, Action<float> onChanged)
        {
            var sliderGo = CreateUiObject("TrlSlider", parent);
            var le = sliderGo.AddComponent<LayoutElement>();
            le.preferredWidth = width;
            le.minWidth = width;
            le.preferredHeight = 22f;

            var slider = sliderGo.AddComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.wholeNumbers = false;

            var bgGo = CreateUiObject("Background", sliderGo.transform);
            var bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = new Vector2(0f, 0.35f);
            bgRt.anchorMax = new Vector2(1f, 0.65f);
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            bgGo.AddComponent<Image>().color = TrlTheme.GroundDeep;

            var fillAreaGo = CreateUiObject("Fill Area", sliderGo.transform);
            var fillAreaRt = fillAreaGo.GetComponent<RectTransform>();
            fillAreaRt.anchorMin = new Vector2(0f, 0.35f);
            fillAreaRt.anchorMax = new Vector2(1f, 0.65f);
            fillAreaRt.offsetMin = Vector2.zero;
            fillAreaRt.offsetMax = Vector2.zero;

            var fillGo = CreateUiObject("Fill", fillAreaGo.transform);
            var fillRt = fillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            fillGo.AddComponent<Image>().color = TrlTheme.Accent;

            var handleAreaGo = CreateUiObject("Handle Slide Area", sliderGo.transform);
            var handleAreaRt = handleAreaGo.GetComponent<RectTransform>();
            handleAreaRt.anchorMin = Vector2.zero;
            handleAreaRt.anchorMax = Vector2.one;
            handleAreaRt.offsetMin = new Vector2(6f, 0f);
            handleAreaRt.offsetMax = new Vector2(-6f, 0f);

            var handleGo = CreateUiObject("Handle", handleAreaGo.transform);
            var handleRt = handleGo.GetComponent<RectTransform>();
            handleRt.sizeDelta = new Vector2(12f, 20f);
            var handleImg = handleGo.AddComponent<Image>();
            handleImg.color = TrlTheme.AccentStrong;

            slider.fillRect = fillRt;
            slider.handleRect = handleRt;
            slider.targetGraphic = handleImg;
            slider.SetValueWithoutNotify(Mathf.Clamp(initialValue, min, max));
            slider.onValueChanged.AddListener(v => onChanged(v));
            return slider;
        }

        private GameObject CreateRowCard(float height, Color? bgColor = null)
        {
            var go = CreateUiObject("RowCard", _contentRt);
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            le.flexibleHeight = 0f;
            go.AddComponent<Image>().color = bgColor ?? TrlTheme.BgPanel;
            return go;
        }

        private GameObject CreateButton(Transform parent, string text, float width, float height, Color bgColor, Color fgColor, int fontSize, Action onClick)
        {
            var go = CreateUiObject($"Btn_{text}", parent);
            var le = go.AddComponent<LayoutElement>();
            le.preferredWidth = width;
            le.minWidth = width;
            le.preferredHeight = height;
            le.minHeight = height;
            le.flexibleHeight = 0f;

            var img = go.AddComponent<Image>();
            img.color = bgColor;

            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onClick());

            var lbl = CreateText(go.transform, text, fontSize, FontStyle.Bold, fgColor, TextAnchor.MiddleCenter);
            StretchFull(lbl.GetComponent<RectTransform>());
            lbl.raycastTarget = false;
            return go;
        }

        private Text CreateText(Transform parent, string content, int size, FontStyle style, Color color, TextAnchor align, bool useMono = false)
        {
            var go = CreateUiObject("Text", parent);
            var txt = go.AddComponent<Text>();
            txt.font = useMono ? _monoFont : _uiFont;
            txt.fontSize = size;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = align;
            txt.text = content;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Truncate;
            txt.raycastTarget = false;
            return txt;
        }

        private static void CreateDivider(Transform parent, Color color, float height)
        {
            var go = CreateUiObject("Divider", parent);
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            le.flexibleHeight = 0f;
            var img = go.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
        }

        private static GameObject CreateUiObject(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static Font ResolveUiFont()
        {
            if (_cachedUiFont != null) return _cachedUiFont;
            try
            {
                _cachedUiFont = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Arial", "Helvetica" }, 14);
            }
            catch { }
            if (_cachedUiFont == null)
                _cachedUiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return _cachedUiFont!;
        }

        private static Font ResolveMonoFont(Font fallback)
        {
            if (_cachedMonoFont != null) return _cachedMonoFont;
            try
            {
                _cachedMonoFont = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Courier New", "Segoe UI" }, 12);
            }
            catch { }
            return _cachedMonoFont ?? fallback;
        }
    }
}
