using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 030 — aplica o shader sobre a imagem viva por CommandBuffer, só enquanto o efeito está ativo e a renderização está estável.
    /// Tudo é criado em Begin e liberado em End (zero custo fora do efeito).
    /// </summary>
    internal sealed class ConcussionShaderView
    {
        private const float GraceSeconds = 0.4f; // PA-01-04: suspensão após mudança de renderização / mira com luneta
        private const float FadeInSeconds = 0.3f; // PA-01-04: reentrada suave ao religar o buffer

        private static readonly int TmpId = Shader.PropertyToID("_ICM_ConcTmp");
        private static readonly int POffset = Shader.PropertyToID("_Offset");
        private static readonly int PMix = Shader.PropertyToID("_DoubleMix");
        private static readonly int PWave = Shader.PropertyToID("_Wave");
        private static readonly int PPhase = Shader.PropertyToID("_WavePhase");
        private static readonly int PChroma = Shader.PropertyToID("_Chroma");
        private static readonly int PDesat = Shader.PropertyToID("_Desat");
        private static readonly int PVig = Shader.PropertyToID("_Vignette");
        private static readonly int PZoom = Shader.PropertyToID("_Zoom");
        private static readonly int PQuality = Shader.PropertyToID("_Quality");
        private static readonly int PFlip = Shader.PropertyToID("_FlipY");
        private static readonly int SrcId = Shader.PropertyToID("_ICM_Src");

        private Material _mat;
        private CommandBuffer _cb;
        private Camera _cam;
        private CameraEvent _event;
        private bool _attached, _zoomLogged, _sigInit, _lastAds;
        private float _graceUntil, _fadeInStart;
        private float _phX, _phY, _phW; // PA-01-02: fases INTEGRADAS (mudar a velocidade não dá salto)
        private int _sigPw, _sigPh, _sigTexId, _sigTexW, _sigTexH, _sigScrW, _sigScrH;
        private int _bufW, _bufH; // tamanho (da tela) com que o CommandBuffer foi montado
        private int _camRectW, _camRectH;
        private DeathFade _fxHeld; // v1.20.11: DeathFade mantido ligado enquanto o efeito de imagem está ativo
        private bool _useFx; // v1.20.10: caminho do efeito de imagem (gancho no DeathFade, antes do upscaler)
        private bool _srcCameraTarget; // v1.20.8: lê a imagem FINAL (CameraTarget) em vez da CurrentActive
        private int _vpX, _vpY, _vpW, _vpH; // viewport (retângulo real da câmera) com que o CommandBuffer foi montado

        internal bool IsActive => _mat != null;
        internal int Suspensions { get; private set; }
        internal int AllocatedCount => (_mat != null ? 1 : 0) + (_cb != null ? 1 : 0) + (_attached ? 1 : 0);

        internal bool Begin()
        {
            if (IsActive) return true;
            Shader sh = ConcussionShaderBundle.Shader;
            _cam = CameraClass.Instance != null ? CameraClass.Instance.Camera : null; // ref: CameraClass.cs:197,322
            if (sh == null || _cam == null) return false;

            // v1.20.8: com FSR/DLSS a imagem FINAL (tela cheia) já está no alvo da câmera quando o efeito roda, e a CurrentActive guarda só a imagem reduzida
            // (print real: o efeito aparecia num retângulo 1707x720 no canto, o resto da tela sem efeito). Auto: lê o CameraTarget e desenha na tela inteira.
            ERenderPath rp = TRLImmersiveCombatMedicinePlugin.ConfigConcussionRenderPath.Value;
            _useFx = (rp == ERenderPath.ImageEffect || (rp == ERenderPath.Auto && ConcussionVisualCfg.UpscalerOn)) && ConcussionImageEffect.Install();
            ECaptureSource src = TRLImmersiveCombatMedicinePlugin.ConfigConcussionSource.Value;
            _srcCameraTarget = src == ECaptureSource.CameraTarget; // Auto = CurrentActive (CameraTarget reproduziu o zoom para o canto inferior esquerdo com FSR — v1.20.8)
            _event = TRLImmersiveCombatMedicinePlugin.ConfigConcussionApplyPoint.Value == ECapturePoint.BeforeImageEffects
                ? CameraEvent.BeforeImageEffects
                : CameraEvent.AfterImageEffects;

            _mat = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
            _cb = null; // montado em Attach (tamanho da tela)
            _bufW = _bufH = 0;
            _attached = false;
            _sigInit = false;
            _zoomLogged = false;
            _graceUntil = 0f;
            _phX = _phY = _phW = 0f;
            Suspensions = 0;
            LogRenderDiagnostic(); // PA-01-04
            return true;
        }

        /// <summary>k = envelope × intensidade (× multiplicador em mira). Os parâmetros chegam ao shader já escalados.</summary>
        /// <param name="opticAds">mirando com luneta (óptica): só essa mira dispara a guarda (é quando mods como o SPT-Dynamic-External-Resolution trocam o modo do upscaler).</param>
        /// <param name="pulseK">item 034: pulso da sub-concussão — soma SÓ à visão dupla (fração do valor cheio) e tem envelope próprio (não passa pela entrada de 0,3 s).</param>
        /// <param name="warn">item 034: aviso de esforço — soma só à vinheta.</param>
        internal void Tick(float now, float k, float pulseK, float warn, bool opticAds)
        {
            if (_mat == null) return;
            if (_cam == null) { End(); return; } // câmera destruída

            // ---- GUARDA DE TRANSIÇÃO (PA-01-04): mods como SPT-Dynamic-External-Resolution trocam supersampling/DLSS/FSR ao entrar/sair
            // da mira com luneta; durante a troca o buffer sai da câmera (nada de GetTemporaryRT contra alvos em recriação) e volta depois.
            if (ConcussionVisualCfg.PauseOnRenderChange)
            {
                bool first = !_sigInit;
                bool sigChanged = ReadSignature(); // 1ª chamada só memoriza (devolve false)
                if (first) _lastAds = opticAds;
                bool adsEdge = opticAds != _lastAds;
                _lastAds = opticAds;
                if (sigChanged || adsEdge)
                {
                    _graceUntil = now + GraceSeconds;
                    Detach();
                    Suspensions++;
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                        $"[Concussao] visual suspenso {GraceSeconds:0.#} s ({(sigChanged ? "mudança de renderização" : "mira com luneta")})");
                }
                if (now < _graceUntil) return; // suspenso: envelope e balanço (029) seguem
            }
            if (!_attached) Attach(now);

            float dt = Time.deltaTime;
            float rate = 6.2831853f * Mathf.Lerp(0.2f, 2.0f, ConcussionVisualCfg.Speed); // rad/s (máx. 2 ciclos/s = limite de conforto)
            _phX += dt * rate;
            _phY += dt * rate * 0.73f;
            _phW += dt * 6.2831853f * Mathf.Lerp(0.15f, 1f, ConcussionVisualCfg.Speed);
            k *= Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((now - _fadeInStart) / FadeInSeconds)); // reentrada suave

            // irregular: 2 senoides por eixo, |valor| <= 1, frequências <= f
            float ox = 0.6f * Mathf.Sin(_phX) + 0.4f * Mathf.Sin(_phX * 0.61f + 1.3f);
            float oy = 0.6f * Mathf.Sin(_phY + 2.1f) + 0.4f * Mathf.Sin(_phY * 0.644f);
            float dist = ConcussionVisualCfg.DoubleVision ? 0.04f * ConcussionVisualCfg.Distance * (k + pulseK) : 0f; // pulso = fração da visão dupla cheia
            float wave = 0.006f * ConcussionVisualCfg.Wave * k;
            float chroma = 0.012f * ConcussionVisualCfg.Chroma * k;
            float D = Mathf.Min(0.2f, 0.5f * dist + wave + 0.71f * chroma); // cobre TODA amostra (spec §1)
            float zoom = ConcussionVisualCfg.EdgeZoom ? 1f / (1f - 2f * D) : 1f;

            _mat.SetVector(POffset, new Vector4(ox * dist, oy * dist, 0f, 0f));
            _mat.SetFloat(PMix, dist > 0f ? 0.5f : 0f);
            _mat.SetFloat(PWave, wave);
            _mat.SetFloat(PPhase, _phW);
            _mat.SetFloat(PChroma, chroma);
            _mat.SetFloat(PDesat, 0.85f * ConcussionVisualCfg.Desat * k);
            _mat.SetFloat(PVig, 0.9f * ConcussionVisualCfg.Vignette * Mathf.Min(1f, k + 0.5f * warn));
            _mat.SetFloat(PZoom, zoom);
            _mat.SetFloat(PQuality, ConcussionVisualCfg.LowQuality ? 0f : 1f);
            _mat.SetFloat(PFlip, (_useFx ? TRLImmersiveCombatMedicinePlugin.ConfigConcussionImageFlip.Value : ConcussionVisualCfg.FlipVertical) ? 1f : 0f);

            if (!_zoomLogged && k > 0.05f)
            {
                _zoomLogged = true;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Concussao] visual aplicado zoom={zoom:0.###} (D={D:0.####})");
            }
        }

        // v1.18.1: o Blit para CameraTarget desenhava no retângulo REDUZIDO da câmera (DLSS/FSR: ~67 %) e sem corrigir a orientação.
        // Agora: lê a imagem para uma RT do tamanho da TELA e desenha um triângulo de tela cheia com VIEWPORT explícito no alvo da câmera.
        private void BuildBuffer()
        {
            if (_cb != null) { _cb.Release(); _cb = null; }
            _bufW = Screen.width;
            _bufH = Screen.height;
            _cb = new CommandBuffer { name = "ICM_Concussion" };
            _cb.GetTemporaryRT(TmpId, _bufW, _bufH, 0, FilterMode.Bilinear, RenderTextureFormat.DefaultHDR);
            _cb.Blit(_srcCameraTarget ? BuiltinRenderTextureType.CameraTarget : BuiltinRenderTextureType.CurrentActive, TmpId); // 1º comando: lê a imagem (provado no 029)
            _cb.SetRenderTarget(BuiltinRenderTextureType.CameraTarget);
            // v1.20.5: com FSR/DLSS a câmera renderiza num retângulo REDUZIDO (log real: 1707x720 numa tela 2560x1080) e o upscaler só lê esse retângulo.
            // Desenhar na tela inteira empurrava a imagem para fora do retângulo lido = tela AMPLIADA durante o efeito. Agora o viewport é o pixelRect da câmera
            // (igual à tela sem upscaler). "Full Viewport" volta ao comportamento antigo.
            Rect pr = _cam.pixelRect;
            _vpX = Mathf.RoundToInt(pr.x); _vpY = Mathf.RoundToInt(pr.y); _vpW = Mathf.RoundToInt(pr.width); _vpH = Mathf.RoundToInt(pr.height);
            if (_srcCameraTarget || TRLImmersiveCombatMedicinePlugin.ConfigConcussionFullViewport.Value || _vpW <= 0 || _vpH <= 0) { _vpX = 0; _vpY = 0; _vpW = _bufW; _vpH = _bufH; }
            _cb.SetViewport(new Rect(_vpX, _vpY, _vpW, _vpH));
            _cb.SetGlobalTexture(SrcId, TmpId);
            _cb.DrawProcedural(Matrix4x4.identity, _mat, 0, MeshTopology.Triangles, 3);
            _cb.ReleaseTemporaryRT(TmpId);
        }

        private void Attach(float now)
        {
            if (_useFx)
            {
                ConcussionImageEffect.Mat = _mat;
                if (_fxHeld == null) { _fxHeld = _cam.GetComponent<DeathFade>(); DeathFadeHost.Acquire(_fxHeld); } // o DeathFade é desligado em jogo normal
                ConcussionImageEffect.Active = true;
                _attached = true;
                _fadeInStart = now;
                return;
            }
            Rect cur = _cam.pixelRect; // v1.20.5: remonta se o retângulo da câmera mudou (FSR ligado/desligado, mira)
            bool rectChanged = _cb != null && (Mathf.RoundToInt(cur.width) != _camRectW || Mathf.RoundToInt(cur.height) != _camRectH);
            if (_cb == null || rectChanged || _bufW != Screen.width || _bufH != Screen.height) { _camRectW = Mathf.RoundToInt(cur.width); _camRectH = Mathf.RoundToInt(cur.height); BuildBuffer(); }
            _cam.AddCommandBuffer(_event, _cb);
            _attached = true;
            _fadeInStart = now;
        }

        private void Detach()
        {
            if (_useFx)
            {
                ConcussionImageEffect.Active = false; // o gancho do DeathFade fica inativo (um bool)
                if (_fxHeld != null) { DeathFadeHost.Release(_fxHeld); _fxHeld = null; }
                _attached = false;
                return;
            }
            if (_attached && _cam != null && _cb != null)
            {
                try { _cam.RemoveCommandBuffer(_event, _cb); }
                catch { /* câmera pode já ter sido destruída */ }
            }
            _attached = false;
        }

        // assinatura de renderização: tamanho da câmera, alvo (referência e tamanho) e tamanho da tela
        private bool ReadSignature()
        {
            RenderTexture tt = _cam.targetTexture;
            int pw = _cam.pixelWidth, ph = _cam.pixelHeight;
            int tid = tt != null ? tt.GetInstanceID() : 0;
            int tw = tt != null ? tt.width : 0, th = tt != null ? tt.height : 0;
            bool changed = _sigInit && (pw != _sigPw || ph != _sigPh || tid != _sigTexId || tw != _sigTexW || th != _sigTexH
                                        || Screen.width != _sigScrW || Screen.height != _sigScrH);
            _sigPw = pw; _sigPh = ph; _sigTexId = tid; _sigTexW = tw; _sigTexH = th;
            _sigScrW = Screen.width; _sigScrH = Screen.height;
            _sigInit = true;
            return changed;
        }

        private void LogRenderDiagnostic()
        {
            RenderTexture tt = _cam.targetTexture;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Concussao] render: camera={_cam.pixelWidth}x{_cam.pixelHeight} pixelRect={_cam.pixelRect} rect={_cam.rect} " +
                $"targetTexture={(tt != null ? tt.width + "x" + tt.height : "nulo")} tela={Screen.width}x{Screen.height} " +
                $"upscaler={(ConcussionVisualCfg.UpscalerOn ? "ligado" : "desligado")} ponto={_event} flip={(ConcussionVisualCfg.FlipVertical ? "sim" : "nao")} " +
                $"guarda={(ConcussionVisualCfg.PauseOnRenderChange ? "ligada" : "desligada")} viewport-do-desenho={_vpW}x{_vpH} caminho={(_useFx ? "ImageEffect" : "CommandBuffer")} leitura={(_srcCameraTarget ? "CameraTarget" : "CurrentActive")}");
            var sb = new StringBuilder("[Concussao] componentes da camera (ordem de OnRenderImage): ");
            foreach (Behaviour b in _cam.GetComponents<Behaviour>())
                sb.Append(b.GetType().Name).Append(b.enabled ? "" : "(off)").Append(' ');
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(sb.ToString());
        }

        internal void End()
        {
            Detach();
            ConcussionImageEffect.Active = false; ConcussionImageEffect.Mat = null;
            if (_fxHeld != null) { DeathFadeHost.Release(_fxHeld); _fxHeld = null; }
            if (_cb != null) { _cb.Release(); _cb = null; }
            if (_mat != null) { Object.Destroy(_mat); _mat = null; }
            _cam = null;
        }
    }
}
