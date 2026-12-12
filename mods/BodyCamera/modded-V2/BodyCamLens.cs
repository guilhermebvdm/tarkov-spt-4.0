using System;
using System.Collections;
using System.IO;
using BepInEx.Configuration;
using Comfort.Common;
using EFT;
using UnityEngine;

namespace BodyCamera
{
    internal static class BodyCamLens
    {
        internal static ConfigEntry<bool> CfgEnabled;
        internal static ConfigEntry<float> CfgFisheye;
        internal static ConfigEntry<float> CfgFisheyeV;
        internal static ConfigEntry<float> CfgRadialBlur;
        internal static ConfigEntry<float> CfgVignette;
        internal static ConfigEntry<float> CfgTint;
        internal static ConfigEntry<float> CfgEdge;
        internal static ConfigEntry<float> CfgProportion;
        internal static ConfigEntry<float> CfgMove;
        internal static ConfigEntry<float> CfgStepMove;
        internal static ConfigEntry<float> CfgDirt;
        internal static ConfigEntry<float> CfgDirtScale;
        internal static ConfigEntry<bool> CfgFlipFrame;
        internal static ConfigEntry<bool> CfgFlipOverlay;

        private const float FisheyeMax = 0.35f;
        private const float MoveScale = 0.0016f;
        private const float MoveMax = 0.09f;
        private const float MoveSmooth = 0.12f;

        private const float StepUp = 0.012f;
        private const float StepSide = 0.005f;
        private const float StepFreq = 3f;
        private const float StepDamping = 0.45f;

        private const float RimStart = -0.065f;

        private static readonly float[] RimOffset =
        {
            -0.045f, -0.030f, -0.015f, 0f, 0.015f, 0.030f
        };

        private static readonly Color[] RimColor =
        {
            new Color(0.86f, 0.81f, 0.72f),
            new Color(0.80f, 0.68f, 0.42f),
            new Color(0.74f, 0.44f, 0.15f),
            new Color(0.36f, 0.13f, 0.03f),
            new Color(0.08f, 0.02f, 0.00f),
            new Color(0.00f, 0.00f, 0.00f)
        };

        private static RenderTexture _frame;
        private static RenderTexture _overlay;

        // Item 002: one material with the bundle shader (BodyCamLensBundle) instead of the UI/Default and
        // Internal-Colored materials of 1.1.0. _matAlphaFix is kept for the F8 panel blur only.
        private static Material _matLens;
        private static Material _matAlphaFix;
        private static Texture2D _dirtRgb;
        private static Texture2D _vigRamp;
        private static bool _dirtFailed;
        private static bool _shadersFailed;

        private static int _overlayFrame = -1;

        private static RenderTexture _menu;
        private static int _menuFrame = -1;

        private static readonly RenderTexture[] _blur = new RenderTexture[6];
        private static int _blurFrame = -1;

        internal static Texture MenuBlur
        {
            get { return Time.frameCount - _blurFrame <= 2 ? _blur[5] : null; }
        }

        private static Quaternion _lastRot;
        private static bool _hasLastRot;
        private static Vector2 _turnVel;
        private static Vector2 _offset;
        private static Vector2 _turnOffset;
        private static Vector2 _stepOffset;
        private static Vector2 _stepVel;
        private static float _stepSide = 1f;


        internal static void BindConfig()
        {
            CfgEnabled = ConfigMigration.Bind(
                Plugin.SecLens, "Lens Effects", true,
                "Lens look: fisheye, vignette, dirt. Raid only.",
                null, 100, null, null);

            CfgFisheye = ConfigMigration.Bind(
                Plugin.SecLens, "Fisheye Horizontal", 1.00f,
                "Vertical lines bow out, more to the top and bottom (0 = off).",
                new AcceptableValueRange<float>(0f, 2f), 90, Plugin.SecLens, "Fisheye Strength");

            CfgFisheyeV = ConfigMigration.Bind(
                Plugin.SecLens, "Fisheye Vertical", 0.00f,
                "Horizontal lines bow out, more to the left and right (0 = off).",
                new AcceptableValueRange<float>(0f, 2f), 89, null, null);

            CfgRadialBlur = ConfigMigration.Bind(
                Plugin.SecLens, "Radial Blur", 1.00f,
                "The picture smears around the centre towards the edges (0 = off).",
                new AcceptableValueRange<float>(0f, 1f), 88, null, null);

            CfgVignette = ConfigMigration.Bind(
                Plugin.SecLens, "Vignette Strength", 0.72f,
                "Size of the image circle: higher = black reaches further in.",
                new AcceptableValueRange<float>(0f, 1f), 80, null, null);

            CfgProportion = ConfigMigration.Bind(
                Plugin.SecLens, "Vignette Proportion", 0.65f,
                "Shape of the image circle: 0 = round, 1 = screen proportions (oval).",
                new AcceptableValueRange<float>(0f, 1f), 79, null, null);

            CfgTint = ConfigMigration.Bind(
                Plugin.SecLens, "Vignette Tint", 1.00f,
                "Orange rim at the edge of the image circle.",
                new AcceptableValueRange<float>(0f, 1f), 75, null, null);

            CfgEdge = ConfigMigration.Bind(
                Plugin.SecLens, "Vignette Edge Width", 0.25f,
                "Width of the soft edge of the image circle (1 = old).",
                new AcceptableValueRange<float>(0.1f, 1f), 74, null, null);

            CfgMove = ConfigMigration.Bind(
                Plugin.SecLens, "Vignette Movement", 1.00f,
                "Image circle slides on fast turns.",
                new AcceptableValueRange<float>(0f, 2f), 70, null, null);

            CfgStepMove = ConfigMigration.Bind(
                Plugin.SecLens, "Vignette Step Movement", 2.00f,
                "Image circle bounces on every footstep.",
                new AcceptableValueRange<float>(0f, 2f), 68, null, null);

            CfgDirt = ConfigMigration.Bind(
                Plugin.SecLens, "Lens Dirt", 0.04f,
                "Dust and smudges on the lens glass (0 = off).",
                new AcceptableValueRange<float>(0f, 1f), 62, null, null);

            CfgDirtScale = ConfigMigration.Bind(
                Plugin.SecLens, "Lens Dirt Scale", 1.05f,
                "Size of the dust and smudges (1 = picture fits the screen, higher = bigger).",
                new AcceptableValueRange<float>(0.5f, 3f), 61, null, null);
        }

        internal static void BindDebugConfig()
        {
            CfgFlipFrame = ConfigMigration.Bind(
                Plugin.SecDebug, "Lens Flip Picture", false,
                "Turn on only if the picture is upside down.",
                null, 50, "9. Debug", "Lens Flip Picture");

            CfgFlipOverlay = ConfigMigration.Bind(
                Plugin.SecDebug, "Lens Flip Overlay", false,
                "Turn on only if the overlay text is upside down.",
                null, 40, "9. Debug", "Lens Flip Overlay");

            // ref: AUD-01-10, D4 — test switch: forces an error in the camera patch after the restore.
            Plugin.ForceCameraError = ConfigMigration.Bind(
                Plugin.SecDebug, "Force Camera Error", false,
                "Test only: makes the camera patch fail every frame, to check the error log limit.",
                null, 30, "9. Debug", "Force Camera Error");
        }

        internal static bool IsActive()
        {
            if (_shadersFailed || CfgEnabled == null || !CfgEnabled.Value ||
                !Plugin.Running)
                return false;

            // Item 002: without the shader bundle the lens is off (one warning in the log).
            if (!BodyCamLensBundle.EnsureLoaded())
            {
                _shadersFailed = true;
                return false;
            }

            var world = Singleton<GameWorld>.Instance;

            if (world == null || Plugin.StartedWorld != world)
                return false;

            var player = world.MainPlayer;

            if (player == null || player.HealthController == null || !player.HealthController.IsAlive)
                return false;

            return !Cursor.visible || BodyCamMenu.Open;
        }

        internal static void BeginMenu()
        {
            Ensure(ref _menu, Screen.width, Screen.height);
            RenderTexture.active = _menu;
            GL.Clear(false, true, Color.clear);
            _menuFrame = Time.frameCount;
        }

        internal static RenderTexture BeginOverlay()
        {
            Ensure(ref _overlay, Screen.width, Screen.height);
            RenderTexture.active = _overlay;
            GL.Clear(false, true, Color.clear);
            _overlayFrame = Time.frameCount;
            return _overlay;
        }

        // G4 / PA-01-07: lens cost line every 30 s, only with Debug Logging.
        private static readonly System.Diagnostics.Stopwatch _lensWatch = new System.Diagnostics.Stopwatch();
        private static double _sumFrameMs, _sumLensMs;
        private static int _frames;
        private static float _windowStart = -1f;
        private const float TimingWindow = 30f;

        internal static IEnumerator Loop()
        {
            var wait = new WaitForEndOfFrame();

            while (true)
            {
                yield return wait;

                bool timing = Plugin.DebugLogging != null && Plugin.DebugLogging.Value;

                if (timing)
                    _lensWatch.Restart();

                try
                {
                    OnEndOfFrame();
                }
                catch (Exception ex)
                {
                    BodyCamLogThrottle.Error("lens", "[BodyCamera] Lens error: " + ex);
                }

                if (timing)
                {
                    _lensWatch.Stop();
                    Measure(_lensWatch.Elapsed.TotalMilliseconds);
                }
                else
                {
                    _windowStart = -1f;
                }
            }
        }

        private static void Measure(double lensMs)
        {
            float now = Time.unscaledTime;

            if (_windowStart < 0f)
            {
                _windowStart = now;
                _sumFrameMs = 0;
                _sumLensMs = 0;
                _frames = 0;
            }

            _sumFrameMs += Time.unscaledDeltaTime * 1000.0;
            _sumLensMs += lensMs;
            _frames++;

            if (now - _windowStart < TimingWindow || _frames == 0)
                return;

            Plugin.Log.LogInfo(
                "[BodyCamera] Lens 30s: frame avg=" + (_sumFrameMs / _frames).ToString("0.00") +
                " ms, lens CPU avg=" + (_sumLensMs / _frames).ToString("0.000") +
                " ms, frames=" + _frames + ", lens on=" + IsActive() + ".");

            _windowStart = now;
            _sumFrameMs = 0;
            _sumLensMs = 0;
            _frames = 0;
        }

        private static void OnEndOfFrame()
        {
            TrackTurn();

            if (!IsActive())
                return;

            if (!EnsureMaterials())
                return;

            int w = Screen.width, h = Screen.height;

            if (w < 16 || h < 16)
                return;

            Ensure(ref _frame, w, h);

            RenderTexture prev = RenderTexture.active;

            ScreenCapture.CaptureScreenshotIntoRenderTexture(_frame);

            bool flip = SystemInfo.graphicsUVStartsAtTop ^ (CfgFlipFrame != null && CfgFlipFrame.Value);

            if (BodyCamMenu.Open)
            {
                FixFrameAlpha();
                UpdateMenuBlur(w, h, flip);
            }

            DrawOnePass(w, h, flip);

            RenderTexture.active = prev;
        }

        private static readonly int[] MenuBlurDiv = { 1, 2, 4, 8, 4, 2 }; // ref: AUD-01-18 (was a new array per frame)

        private static void UpdateMenuBlur(int w, int h, bool flip)
        {
            Rect r = BodyCamMenu.PanelPixels;

            if (r.width < 16f || r.height < 16f)
                return;

            int pw = Mathf.Max(8, (int)r.width / 2);
            int ph = Mathf.Max(8, (int)r.height / 2);
            for (int i = 0; i < _blur.Length; i++)
                Ensure(ref _blur[i], Mathf.Max(2, pw / MenuBlurDiv[i]), Mathf.Max(2, ph / MenuBlurDiv[i]));

            float sx = r.width / w, sy = r.height / h, ox = r.x / w;
            Vector2 scale = flip ? new Vector2(sx, -sy) : new Vector2(sx, sy);
            Vector2 offset = flip
                ? new Vector2(ox, (r.y + r.height) / h)
                : new Vector2(ox, 1f - (r.y + r.height) / h);

            Graphics.Blit(_frame, _blur[0], scale, offset);

            for (int i = 1; i < _blur.Length; i++)
                Graphics.Blit(_blur[i - 1], _blur[i]);

            _blurFrame = Time.frameCount;
        }

        private static void TrackTurn()
        {
            Camera cam = Camera.main;
            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0.0001f, 0.1f);

            if (cam == null)
            {
                _hasLastRot = false;
                return;
            }

            Quaternion rot = cam.transform.rotation;

            if (_hasLastRot)
            {
                Quaternion d = Quaternion.Inverse(_lastRot) * rot;
                Vector3 e = d.eulerAngles;
                float yaw = e.y > 180f ? e.y - 360f : e.y;
                float pitch = e.x > 180f ? e.x - 360f : e.x;

                Vector2 vel = new Vector2(yaw, pitch) / dt;

                if (vel.magnitude > 2000f)
                    vel = Vector2.zero;

                _turnVel = Vector2.Lerp(_turnVel, vel, 1f - Mathf.Exp(-dt / MoveSmooth));
            }

            _lastRot = rot;
            _hasLastRot = true;

            float move = CfgMove != null ? Mathf.Max(0f, CfgMove.Value) : 0f;

            Vector2 target = new Vector2(-_turnVel.x, _turnVel.y) * MoveScale * move;
            target = Vector2.ClampMagnitude(target, MoveMax);
            _turnOffset = Vector2.Lerp(_turnOffset, target, 1f - Mathf.Exp(-dt / MoveSmooth));

            TickStep(dt);

            _offset = _turnOffset + _stepOffset;
        }

        internal static void OnFootstep()
        {
            float k = CfgStepMove != null ? Mathf.Max(0f, CfgStepMove.Value) : 0f;

            if (k < 0.0001f || !IsActive())
                return;

            _stepSide = -_stepSide;

            float impulse = ImpulseForPeak(StepFreq, StepDamping);
            _stepVel += new Vector2(_stepSide * StepSide, StepUp) * impulse * k;
        }

        private static void TickStep(float dt)
        {
            if (_stepOffset == Vector2.zero && _stepVel == Vector2.zero)
                return;

            float omega = 2f * Mathf.PI * StepFreq;
            float kk = omega * omega;
            float c = 2f * StepDamping * omega;

            int steps = Mathf.Clamp(Mathf.CeilToInt(dt / 0.004f), 1, 25);
            float h = dt / steps;

            for (int i = 0; i < steps; i++)
            {
                _stepVel += (-kk * _stepOffset - c * _stepVel) * h;
                _stepOffset += _stepVel * h;
            }

            if (float.IsNaN(_stepOffset.x) || float.IsNaN(_stepOffset.y) ||
                (_stepOffset.sqrMagnitude < 1e-10f && _stepVel.sqrMagnitude < 1e-8f))
            {
                _stepOffset = Vector2.zero;
                _stepVel = Vector2.zero;
            }

            _stepOffset = Vector2.ClampMagnitude(_stepOffset, MoveMax);
        }

        private static float ImpulseForPeak(float freq, float damping)
        {
            float z = Mathf.Clamp(damping, 0.05f, 0.95f);
            float omega = 2f * Mathf.PI * freq;
            float omegaD = omega * Mathf.Sqrt(1f - z * z);
            float tPeak = Mathf.Atan2(omegaD, z * omega) / omegaD;

            return omega * Mathf.Exp(z * omega * tPeak);
        }

        private const float LensZoomH = 0.5f / 0.55f;
        private const float LensDistH = 0.30f;
        private const float LensCubicH = 0.30f;

        private static float FisheyeH()
        {
            return CfgFisheye != null ? Mathf.Clamp(CfgFisheye.Value, 0f, 2f) : 0f;
        }

        private static float FisheyeV()
        {
            return CfgFisheyeV != null ? Mathf.Clamp(CfgFisheyeV.Value, 0f, 2f) : 0f;
        }

        // Same formula as the shader's LensSource; kept on the CPU for PictureToOverlay.
        private static Vector2 LensSource(Vector2 p, float kh, float kv)
        {
            if (kv > 0.0001f)
            {
                float x = p.x - 0.5f;
                float f = 1f + x * x * (LensDistH + LensCubicH * Mathf.Abs(x));
                float s = Mathf.LerpUnclamped(1f, LensZoomH * f, kv);
                p = new Vector2(0.5f + x * s, 0.5f + (p.y - 0.5f) * s);
            }

            if (kh > 0.0001f)
            {
                float y = p.y - 0.5f;
                float f = 1f + y * y * (LensDistH + LensCubicH * Mathf.Abs(y));
                float s = Mathf.LerpUnclamped(1f, LensZoomH * f, kh);
                p = new Vector2(0.5f + (p.x - 0.5f) * s, 0.5f + y * s);
            }

            return p;
        }

        // ---------------------------------------------------------------------------------------------
        // Radial blur taps (ref: AUD-01-01). Same angles and weights as BuildBlur in 1.1.0: m copies per side,
        // baseAngle = (0.1 + i * 0.5) * strength, weight = 1 - |i / quality|. The old code drew copy n with
        // alpha w_n / (w_0 + ... + w_n), which is the weighted mean the shader computes.
        // ---------------------------------------------------------------------------------------------
        private const int BlurCopiesPerSide = 6;
        private const float BlurFalloff = 1f + 4f * 0.6f;
        private static readonly Vector4[] _blurTaps = new Vector4[BlurCopiesPerSide * 2];
        private static int _tapCount;
        private static float _cachedBlur = -1f;

        private static float RadialBlurValue()
        {
            return CfgRadialBlur != null ? Mathf.Clamp01(CfgRadialBlur.Value) : 0f;
        }

        private static void BuildBlurTaps()
        {
            float b = RadialBlurValue();

            if (Mathf.Abs(b - _cachedBlur) < 0.0001f)
                return;

            _cachedBlur = b;
            _tapCount = 0;

            if (b <= 0.0001f)
                return;

            float strength = 0.02f * b;
            float quality = Mathf.Clamp(Mathf.Lerp(5f, 100f, strength * 50f) / BlurFalloff, 5f, 300f);
            int q = Mathf.Max(1, Mathf.CeilToInt(quality));
            int m = Mathf.Min(BlurCopiesPerSide, q);

            for (int c = 0; c < m; c++)
            {
                float i = m > 1 ? c * (q - 1f) / (m - 1f) : 0f;
                float baseAngle = (0.1f + i * 0.5f) * strength;
                float weight = 1f - Mathf.Abs(i / quality);

                for (int sign = -1; sign <= 1; sign += 2)
                    _blurTaps[_tapCount++] = new Vector4(sign * baseAngle, weight, 0f, 0f);
            }
        }

        // ---------------------------------------------------------------------------------------------
        // HUD overlay curve.
        // ---------------------------------------------------------------------------------------------
        private static float OverlayK()
        {
            var cfg = BodyCamOverlay.CfgCurve;
            return cfg != null ? FisheyeMax * Mathf.Clamp01(cfg.Value) : 0f;
        }

        private static Vector2 Barrel(Vector2 p, float k, float aspect)
        {
            float rc = Mathf.Sqrt(0.25f * aspect * aspect + 0.25f);
            Vector2 q = new Vector2((p.x - 0.5f) * aspect, p.y - 0.5f);
            float r = q.magnitude / rc;
            float sc = 1f - k * (1f - r * r);
            return new Vector2(0.5f + q.x * sc / aspect, 0.5f + q.y * sc);
        }

        internal static Vector2 PictureToOverlay(Vector2 gui)
        {
            if (!IsActive())
                return gui;

            float w = Screen.width, h = Screen.height;

            if (w < 16f || h < 16f)
                return gui;

            float aspect = w / h;
            float kp = FisheyeH();
            float kpv = FisheyeV();
            float ko = OverlayK();
            Vector2 m = new Vector2(gui.x / w, gui.y / h);

            Vector2 p = m;

            if (kp > 0.0001f || kpv > 0.0001f)
                for (int i = 0; i < 10; i++)
                    p += m - LensSource(p, kp, kpv);

            Vector2 o = ko > 0.0001f ? Barrel(p, ko, aspect) : p;
            return new Vector2(o.x * w, o.y * h);
        }

        // ---------------------------------------------------------------------------------------------
        // Lens dirt: one RGBA texture whose R, G, B are the three Alpha8 channels of 1.1.0.
        // PA-01-13: linear, so the shader reads the raw value like the old Alpha8 did.
        // ---------------------------------------------------------------------------------------------
        private static bool EnsureDirt()
        {
            if (_dirtRgb != null)
                return true;

            if (_dirtFailed)
                return false;

            try
            {
                var asm = typeof(BodyCamLens).Assembly;
                byte[] png = null;

                foreach (string name in asm.GetManifestResourceNames())
                {
                    if (!name.EndsWith("LensDirt.png", StringComparison.OrdinalIgnoreCase))
                        continue;

                    using (Stream s = asm.GetManifestResourceStream(name))
                    using (var ms = new MemoryStream())
                    {
                        s.CopyTo(ms);
                        png = ms.ToArray();
                    }

                    break;
                }

                if (png == null)
                    throw new InvalidOperationException("resource LensDirt.png not found");

                var src = new Texture2D(2, 2, TextureFormat.RGBA32, false);

                if (!src.LoadImage(png))
                    throw new InvalidOperationException("LensDirt.png could not be decoded");

                int w = src.width, h = src.height;
                Color32[] px = src.GetPixels32();
                UnityEngine.Object.Destroy(src);

                for (int i = 0; i < px.Length; i++)
                    px[i].a = 255;

                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false, true)
                {
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Mirror,
                    hideFlags = HideFlags.HideAndDontSave,
                    name = "BodyCamDirt"
                };

                tex.SetPixels32(px);
                tex.Apply(false, true);

                _dirtRgb = tex;
                Plugin.Log.LogInfo("[BodyCamera] Lens dirt ready (" + w + "x" + h + ").");
                return true;
            }
            catch (Exception ex)
            {
                _dirtFailed = true;
                Plugin.Log.LogWarning("[BodyCamera] Lens dirt disabled: " + ex.Message);
                return false;
            }
        }

        // ---------------------------------------------------------------------------------------------
        // Vignette ramp (PA-01-04). Same control points and monotone Hermite as BuildVignette in 1.1.0, sampled
        // in 256 px over x[0]..x[n-1] only (the colored rim). Inside x[0] the shader leaves the picture alone;
        // from x[n-1] to 3.0 it fades linearly to black, as the old extra ring did.
        // ---------------------------------------------------------------------------------------------
        private const int RampWidth = 256;
        private static readonly Color[] _rampPixels = new Color[RampWidth];
        private static float _vigTint = -1f;
        private static float _vigEdge = -1f;
        private static float _vigX0;
        private static float _vigXLast;

        private static void BuildVignetteRamp(float tint, float edge)
        {
            if (_vigRamp != null && Mathf.Abs(_vigTint - tint) < 0.0005f && Mathf.Abs(_vigEdge - edge) < 0.0005f)
                return;

            _vigTint = tint;
            _vigEdge = edge;

            int n = RimOffset.Length + 1;
            float[] x = new float[n];
            Color[] y = new Color[n];

            // Offsets relative to R: the ramp shape does not depend on R, only its position does.
            x[0] = RimStart * edge;
            y[0] = Color.white;

            for (int i = 0; i < RimOffset.Length; i++)
            {
                x[i + 1] = RimOffset[i] * edge;
                y[i + 1] = Tinted(RimColor[i], tint);
            }

            float[] mr = Slopes(x, y, 0);
            float[] mg = Slopes(x, y, 1);
            float[] mb = Slopes(x, y, 2);

            _vigX0 = x[0];
            _vigXLast = x[n - 1];

            for (int i = 0; i < RampWidth; i++)
            {
                float r = Mathf.Lerp(x[0], x[n - 1], i / (float)(RampWidth - 1));
                int seg = 0;

                while (seg < n - 2 && r > x[seg + 1])
                    seg++;

                float h = x[seg + 1] - x[seg];
                float t = Mathf.Clamp01((r - x[seg]) / h);

                _rampPixels[i] = new Color(
                    Hermite(y[seg].r, y[seg + 1].r, mr[seg] * h, mr[seg + 1] * h, t),
                    Hermite(y[seg].g, y[seg + 1].g, mg[seg] * h, mg[seg + 1] * h, t),
                    Hermite(y[seg].b, y[seg + 1].b, mb[seg] * h, mb[seg + 1] * h, t),
                    1f);
            }

            if (_vigRamp == null)
            {
                _vigRamp = new Texture2D(RampWidth, 1, TextureFormat.RGBA32, false, true)
                {
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp,
                    hideFlags = HideFlags.HideAndDontSave,
                    name = "BodyCamVignetteRamp"
                };
            }

            _vigRamp.SetPixels(_rampPixels);
            _vigRamp.Apply(false, false);
        }

        private static float[] Slopes(float[] x, Color[] y, int ch)
        {
            int n = x.Length;
            float[] d = new float[n - 1];
            float[] m = new float[n];

            for (int i = 0; i < n - 1; i++)
                d[i] = (y[i + 1][ch] - y[i][ch]) / (x[i + 1] - x[i]);

            for (int i = 1; i < n - 1; i++)
            {
                if (d[i - 1] * d[i] <= 0f)
                {
                    m[i] = 0f;
                }
                else
                {
                    float w1 = 2f * (x[i + 1] - x[i]) + (x[i] - x[i - 1]);
                    float w2 = (x[i + 1] - x[i]) + 2f * (x[i] - x[i - 1]);
                    m[i] = (w1 + w2) / (w1 / d[i - 1] + w2 / d[i]);
                }
            }

            m[0] = 0f;
            m[n - 1] = 0f;
            return m;
        }

        private static float Hermite(float p0, float p1, float m0, float m1, float t)
        {
            float t2 = t * t, t3 = t2 * t;
            return Mathf.Clamp01(
                (2f * t3 - 3f * t2 + 1f) * p0 +
                (t3 - 2f * t2 + t) * m0 +
                (-2f * t3 + 3f * t2) * p1 +
                (t3 - t2) * m1);
        }

        private static float _vigSx = 1f;
        private static float _vigSy = 1f;

        private static void SetProportion(float aspect)
        {
            float p = CfgProportion != null ? Mathf.Clamp01(CfgProportion.Value) : 0f;
            float hw = 0.5f * aspect, hh = 0.5f;
            float d = Mathf.Sqrt(hw * hw + hh * hh);
            _vigSx = Mathf.Lerp(1f, hw * 1.41421356f / d, p);
            _vigSy = Mathf.Lerp(1f, hh * 1.41421356f / d, p);
        }

        private static Color Tinted(Color c, float tint)
        {
            float g = (c.r + c.g + c.b) / 3f;
            Color n = new Color(g, g, g);
            Color o = Color.Lerp(n, c, tint);
            o.a = 1f;
            return o;
        }

        // ---------------------------------------------------------------------------------------------
        // The one draw (ref: AUD-01-01). Replaces the alpha fix, the 32x18 grid copies, the 3 dirt passes,
        // the 41 vignette rings, the overlay grid and the menu quad of 1.1.0.
        // ---------------------------------------------------------------------------------------------
        private static readonly int IdMainTex = Shader.PropertyToID("_MainTex");
        private static readonly int IdLens = Shader.PropertyToID("_Lens");
        private static readonly int IdLensConst = Shader.PropertyToID("_LensConst");
        private static readonly int IdBlurTaps = Shader.PropertyToID("_BlurTaps");
        private static readonly int IdTapCount = Shader.PropertyToID("_TapCount");
        private static readonly int IdDirt = Shader.PropertyToID("_Dirt");
        private static readonly int IdDirtParams = Shader.PropertyToID("_DirtParams");
        private static readonly int IdVigRamp = Shader.PropertyToID("_VigRamp");
        private static readonly int IdVig = Shader.PropertyToID("_Vig");
        private static readonly int IdVigRange = Shader.PropertyToID("_VigRange");
        private static readonly int IdOverlay = Shader.PropertyToID("_Overlay");
        private static readonly int IdOverlayParams = Shader.PropertyToID("_OverlayParams");
        private static readonly int IdMenu = Shader.PropertyToID("_Menu");
        private static readonly int IdMenuOn = Shader.PropertyToID("_MenuOn");

        private static void DrawOnePass(int w, int h, bool flip)
        {
            float aspect = (float)w / h;

            _matLens.SetTexture(IdMainTex, _frame);
            _matLens.SetVector(IdLens, new Vector4(FisheyeH(), FisheyeV(), aspect, flip ? 1f : 0f));
            _matLens.SetVector(IdLensConst, new Vector4(LensDistH, LensCubicH, LensZoomH, BlurFalloff));

            BuildBlurTaps();
            _matLens.SetVectorArray(IdBlurTaps, _blurTaps);
            _matLens.SetFloat(IdTapCount, _tapCount);

            float dirt = CfgDirt != null ? Mathf.Clamp01(CfgDirt.Value) : 0f;

            if (dirt > 0.001f && EnsureDirt())
            {
                float scale = CfgDirtScale != null ? Mathf.Clamp(CfgDirtScale.Value, 0.5f, 3f) : 1f;
                _matLens.SetTexture(IdDirt, _dirtRgb);
                _matLens.SetVector(IdDirtParams, new Vector4(dirt, scale, 0f, 0f));
            }
            else
            {
                _matLens.SetVector(IdDirtParams, Vector4.zero);
            }

            float vig = CfgVignette != null ? Mathf.Clamp01(CfgVignette.Value) : 0f;
            bool vigOn = vig > 0.001f && !BodyCamGunCam.Active;   // no vignette with the barrel camera (1.1.0 :294)

            if (vigOn)
            {
                float R = Mathf.Lerp(1.08f, 0.86f, vig);
                float edge = CfgEdge != null ? Mathf.Clamp(CfgEdge.Value, 0.1f, 1f) : 1f;
                float tint = CfgTint != null ? Mathf.Clamp01(CfgTint.Value) : 0f;

                SetProportion(aspect);
                BuildVignetteRamp(tint, edge);

                _matLens.SetTexture(IdVigRamp, _vigRamp);
                _matLens.SetVector(IdVig, new Vector4(0.5f + _offset.x / aspect, 0.5f + _offset.y, _vigSx, _vigSy));
                _matLens.SetVector(IdVigRange, new Vector4(R + _vigX0, R + _vigXLast, 3f, 1f));
            }
            else
            {
                _matLens.SetVector(IdVigRange, Vector4.zero);
            }

            // PA-01-05: explicit on/off flags; an invalid texture never enters the math.
            bool overlayOn = _overlayFrame == Time.frameCount && _overlay != null;
            bool menuOn = _menuFrame == Time.frameCount && _menu != null;
            bool flipOverlay = CfgFlipOverlay != null && CfgFlipOverlay.Value;

            _matLens.SetTexture(IdOverlay, overlayOn ? (Texture)_overlay : Texture2D.blackTexture);
            _matLens.SetVector(IdOverlayParams, new Vector4(OverlayK(), flipOverlay ? 1f : 0f, overlayOn ? 1f : 0f, 0f));
            _matLens.SetTexture(IdMenu, menuOn ? (Texture)_menu : Texture2D.blackTexture);
            _matLens.SetFloat(IdMenuOn, menuOn ? 1f : 0f);

            RenderTexture.active = null;   // same target as 1.1.0: the final picture
            GL.PushMatrix();
            GL.LoadOrtho();
            _matLens.SetPass(0);
            GL.Begin(GL.QUADS);
            GL.TexCoord2(0f, 0f); GL.Vertex3(0f, 0f, 0f);
            GL.TexCoord2(0f, 1f); GL.Vertex3(0f, 1f, 0f);
            GL.TexCoord2(1f, 1f); GL.Vertex3(1f, 1f, 0f);
            GL.TexCoord2(1f, 0f); GL.Vertex3(1f, 0f, 0f);
            GL.End();
            GL.PopMatrix();
        }

        // The F8 panel blur reads the captured frame, so its alpha must be 1 there (GUI.DrawTexture blends with
        // it, BodyCamMenu.cs:666). The one-pass shader writes alpha 1 to the screen itself, so this quad only
        // runs while the menu is open.
        private static void FixFrameAlpha()
        {
            if (_matAlphaFix == null)
                return;

            RenderTexture.active = _frame;
            GL.PushMatrix();
            GL.LoadOrtho();
            _matAlphaFix.SetPass(0);
            GL.Begin(GL.QUADS);
            GL.Color(new Color(0f, 0f, 0f, 1f));
            GL.Vertex3(0f, 0f, 0f);
            GL.Vertex3(0f, 1f, 0f);
            GL.Vertex3(1f, 1f, 0f);
            GL.Vertex3(1f, 0f, 0f);
            GL.End();
            GL.PopMatrix();
        }

        // ---------------------------------------------------------------------------------------------
        // Render textures and materials.
        // ---------------------------------------------------------------------------------------------
        private static void Ensure(ref RenderTexture rt, int w, int h)
        {
            if (rt != null && rt.width == w && rt.height == h && rt.IsCreated())
                return;

            Free(ref rt);

            rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                useMipMap = false,
                name = "BodyCamLens"
            };

            rt.Create();
        }

        private static void Free(ref RenderTexture rt)
        {
            if (rt == null)
                return;

            if (RenderTexture.active == rt)
                RenderTexture.active = null;

            rt.Release();
            UnityEngine.Object.Destroy(rt);
            rt = null;
        }

        // ref: AUD-01-03 — raid teardown frees the screen-sized textures; they are rebuilt at the next use.
        internal static void ReleaseTextures()
        {
            Free(ref _frame);
            Free(ref _overlay);
            Free(ref _menu);

            for (int i = 0; i < _blur.Length; i++)
                Free(ref _blur[i]);

            _overlayFrame = -1;
            _menuFrame = -1;
            _blurFrame = -1;
            _hasLastRot = false;
            _turnVel = Vector2.zero;
            _turnOffset = Vector2.zero;
            _stepOffset = Vector2.zero;
            _stepVel = Vector2.zero;
            _offset = Vector2.zero;
        }

        internal static long HeldBytes()
        {
            long sum = Bytes(_frame) + Bytes(_overlay) + Bytes(_menu);

            for (int i = 0; i < _blur.Length; i++)
                sum += Bytes(_blur[i]);

            return sum;
        }

        private static long Bytes(RenderTexture rt)
        {
            return rt != null ? (long)rt.width * rt.height * 4 : 0;
        }

        private static bool EnsureMaterials()
        {
            if (_matLens != null)
                return true;

            if (!BodyCamLensBundle.EnsureLoaded())
            {
                _shadersFailed = true;
                return false;
            }

            _matLens = new Material(BodyCamLensBundle.Shader) { hideFlags = HideFlags.HideAndDontSave };

            Shader colored = Shader.Find("Hidden/Internal-Colored");

            if (colored != null)
            {
                _matAlphaFix = new Material(colored) { hideFlags = HideFlags.HideAndDontSave };
                _matAlphaFix.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                _matAlphaFix.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
                _matAlphaFix.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
                _matAlphaFix.SetInt("_ZWrite", 0);
                _matAlphaFix.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
            }
            else
            {
                Plugin.Log.LogWarning("[BodyCamera] Hidden/Internal-Colored not found: the F8 panel blur may look transparent.");
            }

            Plugin.Log.LogInfo("[BodyCamera] Lens effects ready (one pass).");
            return true;
        }
    }
}
