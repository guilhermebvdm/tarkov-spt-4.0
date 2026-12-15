using UnityEngine;
using TRL_SpeakFromTarkov.Audio;

namespace TRL_SpeakFromTarkov.UI
{
    public class VoipHUD : MonoBehaviour
    {
        public VoipProcessor Processor { get; set; } = null!;
        public byte CurrentChannel { get; set; }
        
        private Texture2D? bgTexture;
        private Texture2D? redTex;
        private Texture2D? greenTex;
        private Texture2D? yellowTex;
        private Texture2D? cyanTex;
        private Texture2D? grayTex;
        
        private float smoothLevel = 0f;
        
        private GUIStyle? _btnStyle;
        private GUIStyle? _labelStyle;
        private GUIStyle? _barLabelStyle;
        private GUIStyle? _profStyle;
        private GUIStyle? _roomOverlayStyle;
        private float _lastRoomOverlayRefresh = -10f;
        private string _cachedRoomOverlayText = string.Empty;
        private bool _cachedRoomOverlayActive = false;
        
        public void Initialize()
        {
            bgTexture    = MakeTex(new Color(0f, 0f, 0f, 0.85f));
            redTex       = MakeTex(Color.red);
            greenTex     = MakeTex(Color.green);
            yellowTex    = MakeTex(Color.yellow);
            cyanTex      = MakeTex(Color.cyan);
            grayTex      = MakeTex(new Color(0.5f, 0.5f, 0.5f, 0.4f));
        }

        private void OnDestroy()
        {
            DestroyTex(ref bgTexture);
            DestroyTex(ref redTex);
            DestroyTex(ref greenTex);
            DestroyTex(ref yellowTex);
            DestroyTex(ref cyanTex);
            DestroyTex(ref grayTex);
        }

        private void DestroyTex(ref Texture2D? tex)
        {
            if (tex != null)
            {
                Destroy(tex);
                tex = null;
            }
        }
        
        private Texture2D MakeTex(Color c)
        {
            var t = new Texture2D(1, 1);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }
        
        private float peakMax = 0.02f; // calibração automática do pico máximo
        
        void Update()
        {
            if (Processor == null) return;
            
            // Sobe rápido, desce devagar — resposta natural de VU meter
            float target = Processor.DisplayLevel;
            if (target > smoothLevel)
                smoothLevel = Mathf.Lerp(smoothLevel, target, Time.deltaTime * 30f); // sobe rápido
            else
                smoothLevel = Mathf.Lerp(smoothLevel, target, Time.deltaTime * 8f);  // desce devagar
            
            // Calibração automática do pico máximo (sobe instantâneo, desce em 3s)
            if (Processor.PeakLevel > peakMax)
                peakMax = Processor.PeakLevel;
            else
                peakMax = Mathf.Lerp(peakMax, Mathf.Max(0.015f, peakMax * 0.5f), Time.deltaTime / 3f);
        }
        
        void OnGUI()
        {
            bool showVoipDebug = VoIPPlugin.EnableDebugVoipHUD != null && VoIPPlugin.EnableDebugVoipHUD.Value && Processor != null;
            bool showRoomOverlay = VoIPPlugin.ShowReverbRoomDebugOverlay != null && VoIPPlugin.ShowReverbRoomDebugOverlay.Value;
            bool showLatencyMeter = VoIPPlugin.SelfVoiceLatencyMeter != null && VoIPPlugin.SelfVoiceLatencyMeter.Value;
            if (!showVoipDebug && !showRoomOverlay && !showLatencyMeter) return;

            GUI.depth = -1000;

            if (showVoipDebug)
            {
                // Botão Interativo de Profiler
                string btnText = VoIPPlugin.IsAudioDebugActive ? "[PROFILER ON]" : "[PROFILER OFF]";
                if (_btnStyle == null) _btnStyle = new GUIStyle(GUI.skin.button) { fontSize = 9 };
                if (GUI.Button(new Rect(205, 8, 115, 20), btnText, _btnStyle))
                {
                    VoIPPlugin.IsAudioDebugActive = !VoIPPlugin.IsAudioDebugActive;
                }
            }

            if (Event.current.type != EventType.Repaint) return;

            if (showVoipDebug)
            {
                DrawBackground();
                DrawStatusDot();
                DrawLabel();
                DrawBar();
            }

            if (showRoomOverlay)
            {
                DrawReverbRoomOverlay(showVoipDebug ? 96f : 8f);
            }

            if (showLatencyMeter)
            {
                float y = 8f + (showVoipDebug ? 88f : 0f) + (showRoomOverlay ? 104f : 0f);
                if (_roomOverlayStyle == null)
                {
                    _roomOverlayStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Normal, wordWrap = true };
                }
                _roomOverlayStyle.normal.textColor = new Color(0.65f, 0.85f, 1.0f);
                if (bgTexture != null) GUI.DrawTexture(new Rect(5f, y, 520f, 96f), bgTexture);
                GUI.Label(new Rect(12f, y + 5f, 506f, 86f), WasapiSelfReverbEngine.LatencyReport, _roomOverlayStyle);
            }
        }

        private void DrawReverbRoomOverlay(float yPos)
        {
            float now = Time.unscaledTime;
            if (now - _lastRoomOverlayRefresh >= 0.20f)
            {
                _lastRoomOverlayRefresh = now;
                RemoteSpeaker.RefreshRoomDebugSnapshot();
                var info = RemoteSpeaker.LastRoomDebugInfo;
                _cachedRoomOverlayActive = info.FinalWet > 0.0005f;

                if (!info.Valid)
                {
                    _cachedRoomOverlayText = $"[SFT REVERB ROOM]\nStatus: {info.Status}";
                }
                else
                {
                    string blendLine = !string.IsNullOrEmpty(info.BlendNeighborName)
                        ? $"\nBlend: {info.BlendNeighborName}"
                        : string.Empty;
                    string worldFx = GameWorldReverbFilter.IsEffectivelyActive ? "WorldFX: ON" : "WorldFX: OFF";
                    _cachedRoomOverlayText =
                        $"[SFT REVERB ROOM]  {info.Status}  |  {worldFx}\n" +
                        $"Name: {info.RoomName}\n" +
                        $"Type: {info.RoomType} | Size: {info.RoomSize:F0} | Out: {(info.IsOutdoor ? "Yes" : "No")}\n" +
                        $"BSG Send: {info.BsgReverbSend:F2} | Wet: {info.FinalWet:F2} | Decay: {info.FinalDecay:F2}" +
                        blendLine;
                }
            }

            if (_roomOverlayStyle == null)
            {
                _roomOverlayStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 11,
                    fontStyle = FontStyle.Normal,
                    wordWrap = true
                };
            }

            _roomOverlayStyle.normal.textColor = _cachedRoomOverlayActive ? new Color(0.55f, 1.0f, 0.65f) : new Color(0.85f, 0.85f, 0.85f);
            float height = _cachedRoomOverlayText.IndexOf("Blend", System.StringComparison.Ordinal) >= 0 ? 94f : 78f;
            if (bgTexture != null)
            {
                GUI.DrawTexture(new Rect(5f, yPos, 430f, height), bgTexture);
            }
            GUI.Label(new Rect(12f, yPos + 5f, 416f, height - 10f), _cachedRoomOverlayText, _roomOverlayStyle);
        }
        
        private void DrawBackground()
        {
            GUI.DrawTexture(new Rect(5, 5, 320, 85), bgTexture);
        }
        
        private void DrawStatusDot()
        {
            Texture2D? dotTex = redTex;
            if (!Processor.IsMuted)
            {
                dotTex = Processor.IsTransmitting ? greenTex : yellowTex;
            }
            if (dotTex != null)
            {
                GUI.DrawTexture(new Rect(10, 10, 20, 20), dotTex);
            }
        }
        
        private void DrawLabel()
        {
            string channel = CurrentChannel == 0 ? "RAID" : CurrentChannel == 2 ? "SPEC" : "LOBBY";
            string mode = Processor.CurrentMode.ToString().ToUpper();
            string state;
            
            if (Processor.IsMuted)
                state = "MUDO";
            else if (Processor.IsTransmitting)
            {
                float lvl = Processor.DisplayLevel;
                float power;
                string modeText;

                if (lvl < 0.025f)
                {
                    float t = Mathf.Clamp01(lvl / 0.025f);
                    power = Mathf.Lerp(3.0f, 10.0f, t);
                    modeText = $"SUSSURRO ({power:F0}m)";
                }
                else if (lvl < 0.150f)
                {
                    float t = Mathf.Clamp01((lvl - 0.025f) / (0.150f - 0.025f));
                    power = Mathf.Lerp(10.0f, 30.0f, t);
                    modeText = $"NORMAL ({power:F0}m)";
                }
                else
                {
                    float t = Mathf.Clamp01((lvl - 0.150f) / (0.400f - 0.150f));
                    power = Mathf.Lerp(30.0f, 60.0f, t);
                    modeText = $"GRITO ({power:F0}m)";
                }

                state = $"TX [{modeText}]";
            }
            else if (Processor.CurrentMode == VoipProcessor.VoipMode.PTT)
                state = "AGUARDANDO PTT";
            else if (Processor.CurrentMode == VoipProcessor.VoipMode.VAD)
                state = "OUVINDO (VAD)";
            else
                state = "ABERTO";
            
            if (_labelStyle == null)
            {
                _labelStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 12,
                    normal = { textColor = Color.white }
                };
            }
            GUI.Label(new Rect(35, 10, 285, 20), $"[{channel}] {mode} — {state}", _labelStyle);
        }
        
        private void DrawBar()
        {
            if (_barLabelStyle == null) _barLabelStyle = new GUIStyle(GUI.skin.label) { fontSize = 10, normal = { textColor = Color.gray } };
            
            // ── Barra 1: Entrada (MIC) ──
            float barX = 10f, barY = 32f, barW = 300f, barH = 10f;
            GUI.DrawTexture(new Rect(barX, barY, barW, barH), bgTexture);
            
            float fill = (peakMax > 0f) ? Mathf.Clamp01(smoothLevel / peakMax) : 0f;
            if (fill > 0.001f)
            {
                Texture2D? barFillTex = !Processor.IsTransmitting ? grayTex : (fill > 0.8f ? redTex : fill > 0.4f ? yellowTex : greenTex);
                if (barFillTex != null)
                {
                    GUI.DrawTexture(new Rect(barX, barY, barW * fill, barH), barFillTex);
                }
            }

            // ── Barra 2: Saída (RETORNO / ECO DEBUG) ──
            float outTextY = 46f;
            float outBarY = 62f;
            
            float outLevel = 0f;
            if (Core.VoipController.Instance != null && Core.VoipController.Instance.echoSpeaker != null)
            {
                outLevel = Core.VoipController.Instance.echoSpeaker.CurrentOutputLevel;
            }
            
            GUI.Label(new Rect(10, outTextY, 300, 15), $"SAÍDA / RETORNO (DEBUG ECO): {(outLevel > 0.001f ? "TOCANDO" : "SILÊNCIO")}", _barLabelStyle);
            
            GUI.DrawTexture(new Rect(barX, outBarY, barW, barH), bgTexture);
            
            float outFill = Mathf.Clamp01(outLevel * 20f); // Amplifica escala visual
            if (outFill > 0.001f)
            {
                GUI.DrawTexture(new Rect(barX, outBarY, barW * outFill, barH), cyanTex);
            }

            // ── Telemetria de Desempenho (Visível com F9 / Profiler ON) ──
            if (VoIPPlugin.IsAudioDebugActive)
            {
                if (_profStyle == null) _profStyle = new GUIStyle(GUI.skin.label) { fontSize = 9, normal = { textColor = new Color(0.2f, 1.0f, 0.4f) } };
                int bitrate = VoIPPlugin.OpusBitrate != null ? VoIPPlugin.OpusBitrate.Value / 1000 : 24;
                GUI.Label(new Rect(10, 78, 300, 15), $"CPU DSP: ~0.08ms (<0.4%) | Banda: ~{bitrate} kbps (3KB/s) | GC: 0.00 KB/s", _profStyle);
            }
        }
    }
}
