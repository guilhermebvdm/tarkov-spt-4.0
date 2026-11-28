using System;
using System.Reflection;
using BepInEx.Configuration;
using EFT;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// v1.24.0 — PÁLPEBRAS PRÓPRIAS da concussão (substitui o uso do shader do DeathFade, da v1.23.x): duas pálpebras (cima e baixo) desenhadas por um shader
    /// do ICM (Hidden/ICM/Lids, no mesmo bundle do shader da concussão), com cobertura LINEAR em % da altura da tela, bordas suaves, formato de olho
    /// ("amêndoa": cobrem mais nos cantos) e SEM escurecer a imagem fora das faixas das pálpebras. As duas oscilam (sobem e descem, cada uma no seu ritmo) com a
    /// amplitude acompanhando a força da concussão; o fim é gradual (o envelope só desce devagar). O desenho vai pendurado no MESMO ponto do efeito de imagem
    /// da concussão (Postfix no desenho do DeathFade, antes do upscaler FSR/DLSS), por cima dele; o DeathFade só é mantido ligado (DeathFadeHost) e não fecha nada.
    /// Local, sem rede. Estado LIMPO por ResetAll (AP-01).
    /// </summary>
    internal static class ConcussionLids
    {
        private const string Section = "20. Concussão (Pálpebras)";
        private static readonly int PTop = Shader.PropertyToID("_Top");
        private static readonly int PBottom = Shader.PropertyToID("_Bottom");
        private static readonly int PSoft = Shader.PropertyToID("_Soft");
        private static readonly int PCurve = Shader.PropertyToID("_Curve");
        private static readonly int PColor = Shader.PropertyToID("_LidColor");
        private static readonly int PFlip = Shader.PropertyToID("_FlipY");

        // v1.24.1 — valores FIXADOS (os que o usuário calibrou no F12); só o liga/desliga continua no F12.
        private const float MaxCover = 0.50f;   // altura da tela coberta pelas duas pálpebras juntas, no centro, no pico
        private const float TopShare = 0.60f;   // parte da cobertura que é da pálpebra de cima
        private const float SoftEdge = 0.15f;   // suavidade da borda (fração da altura da tela)
        private const float ShapeCurve = 0.6f;  // formato de olho (mais cobertura nos cantos)
        private const float Darkness = 0.92f;   // opacidade das pálpebras
        private const float OscHz = 0.45f;      // balanço (média, vezes por segundo)
        private const float OscDepth = 0.60f;   // profundidade do balanço

        private static ConfigEntry<bool> _enabled;
        private static bool _on;

        private static Material _mat;
        private static DeathFade _df;
        private static bool _installed, _installTried, _held, _unavailableWarned, _drawWarned;
        private static float _env, _top, _bottom, _ph1, _ph2, _ph3, _nextLog;

        internal static bool Active => _top > 0.001f || _bottom > 0.001f;

        internal static void Init(ConfigFile c)
        {
            _enabled = c.Bind(Section, "Eyelids Enabled", true, "Durante a concussão as pálpebras ficam meio fechadas (a de cima desce um pouco, a de baixo sobe um pouco) e oscilam, diminuindo junto com a concussão.");
            c.SettingChanged += (s, a) => { if (a.ChangedSetting != null && a.ChangedSetting.Definition.Section == Section) _on = _enabled.Value; };
            _on = _enabled.Value;
        }

        /// <summary>Todo quadro (Plugin.Update, depois do medidor): envelope, balanço, material e DeathFade ligado.</summary>
        internal static void Tick(float now, Player me)
        {
            float level = 0f;
            bool gate = _on && me != null && PlayerGate.IsActive(me) && ConcussionMaster.On;
            if (gate) level = Mathf.Clamp01(ConcussionShockMeter.VisualLevel);
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            // envelope: sobe depressa, DESCE devagar (o fim é gradual mesmo se a concussão cair de repente)
            _env = Mathf.MoveTowards(_env, level, dt * (level > _env ? 2.5f : 0.35f));

            float topT = 0f, botT = 0f;
            if (_env > 0.01f)
            {
                // dois senos lentos e incomensuráveis por pálpebra: balanço orgânico, cada pálpebra no seu ritmo (nunca um metrônomo)
                float wT = 0.62f * Mathf.Sin(6.2831853f * OscHz * now + _ph1) + 0.38f * Mathf.Sin(6.2831853f * OscHz * 0.43f * now + _ph2);
                float wB = 0.62f * Mathf.Sin(6.2831853f * OscHz * 1.13f * now + _ph2) + 0.38f * Mathf.Sin(6.2831853f * OscHz * 0.37f * now + _ph3);
                float oT = 1f - OscDepth * (0.5f - 0.5f * wT);                   // 1 = no pico; (1 − depth) = no vale
                float oB = 1f - OscDepth * (0.5f - 0.5f * wB);
                float e = Mathf.SmoothStep(0f, 1f, _env);                       // a cobertura cai de forma suave (sem degrau) quando a concussão passa
                topT = MaxCover * TopShare * e * Mathf.Clamp01(oT);
                botT = MaxCover * (1f - TopShare) * e * Mathf.Clamp01(oB);
            }
            // as pálpebras têm peso: seguem o alvo em ~0,12 s
            float k = 1f - Mathf.Exp(-dt * 14f);
            _top = Mathf.Lerp(_top, topT, k); _bottom = Mathf.Lerp(_bottom, botT, k);
            if (topT <= 0f && _top < 0.0005f) _top = 0f;
            if (botT <= 0f && _bottom < 0.0005f) _bottom = 0f;

            bool want = Active;
            if (want && !_held) Acquire();
            else if (!want && _held) Release();
            if (_held && _mat != null)
            {
                _mat.SetFloat(PTop, _top); _mat.SetFloat(PBottom, _bottom); _mat.SetFloat(PSoft, SoftEdge); _mat.SetFloat(PCurve, ShapeCurve);
                _mat.SetColor(PColor, new Color(0.012f, 0.008f, 0.008f, Darkness));
                _mat.SetFloat(PFlip, TRLImmersiveCombatMedicinePlugin.ConfigConcussionImageFlip.Value ? 1f : 0f);
                if (now >= _nextLog)
                {
                    _nextLog = now + 1f;
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Palpebras] cima={_top * 100f:0.0}% baixo={_bottom * 100f:0.0}% envelope={_env:0.00} nivel-visual={level:0.00}");
                }
            }
        }

        private static void Acquire()
        {
            try
            {
                if (!ConcussionShaderBundle.EnsureLoaded() || ConcussionShaderBundle.LidsShader == null)
                {
                    if (!_unavailableWarned)
                    {
                        _unavailableWarned = true;
                        TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning("[Palpebras] shader das pálpebras indisponível (bundle antigo ou ausente): copie o icm_concussion.bundle novo para a pasta do plugin. A concussão segue sem pálpebras.");
                    }
                    _top = _bottom = 0f;
                    return;
                }
                if (!Install()) { _top = _bottom = 0f; return; }
                Camera cam = CameraClass.Instance != null ? CameraClass.Instance.Camera : null;
                DeathFade df = cam != null ? cam.GetComponent<DeathFade>() : null;
                if (df == null) return;
                if (_mat == null) _mat = new Material(ConcussionShaderBundle.LidsShader) { hideFlags = HideFlags.HideAndDontSave };
                _df = df;
                DeathFadeHost.Acquire(df);                                       // o DeathFade só precisa estar LIGADO (ele roda o gancho de desenho); não fecha nada
                _held = true;
                _ph1 = UnityEngine.Random.value * 6.28f; _ph2 = UnityEngine.Random.value * 6.28f; _ph3 = UnityEngine.Random.value * 6.28f;
            }
            catch (Exception ex) { TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Palpebras] {ex.Message}"); }
        }

        private static void Release()
        {
            _held = false;
            try { DeathFadeHost.Release(_df); } catch { /* câmera destruída */ }
            _df = null;
        }

        /// <summary>Instala o gancho uma vez (o mesmo método de desenho do DeathFade que o efeito de imagem usa), rodando DEPOIS dele (as pálpebras por cima).</summary>
        private static bool Install()
        {
            if (_installTried) return _installed;
            _installTried = true;
            try
            {
                MethodInfo draw = null;
                foreach (MethodInfo m in AccessTools.GetDeclaredMethods(typeof(DeathFade)))
                {
                    if (m.Name == "OnRenderImage") continue;
                    ParameterInfo[] p = m.GetParameters();
                    if (p.Length == 2 && p[0].ParameterType == typeof(RenderTexture) && p[1].ParameterType == typeof(RenderTexture)) { draw = m; break; }
                }
                if (draw == null) { TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning("[Palpebras] método de desenho do DeathFade não encontrado; indisponível"); return false; }
                var h = new Harmony("com.trl.immersivecombatmedicine.lids");
                h.Patch(draw, postfix: new HarmonyMethod(typeof(ConcussionLids), nameof(Postfix)) { priority = Priority.Last });
                _installed = true;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Palpebras] gancho de desenho próprio instalado ({draw.Name}); shader das pálpebras do ICM");
            }
            catch (Exception ex) { TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Palpebras] gancho falhou: {ex.Message}"); }
            return _installed;
        }

        /// <summary>Roda depois que o DeathFade (e o efeito de imagem da concussão) desenharam no destino. Parado: dois floats.</summary>
        static void Postfix(RenderTexture destination)
        {
            if (_mat == null || destination == null || (_top < 0.0005f && _bottom < 0.0005f)) return;
            try
            {
                Graphics.SetRenderTarget(destination);                           // viewport = o destino inteiro, na resolução deste estágio
                _mat.SetPass(0);
                Graphics.DrawProceduralNow(MeshTopology.Triangles, 3);
            }
            catch (Exception ex)
            {
                if (!_drawWarned) { _drawWarned = true; TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Palpebras] desenho: {ex.Message}"); }
            }
        }

        /// <summary>Início E fim de raid — idempotente (AP-01). O material é da sessão (HideAndDontSave): fica para a próxima raid.</summary>
        internal static void ResetAll()
        {
            _env = _top = _bottom = 0f;
            if (_held) Release();
            _df = null;
        }
    }
}
