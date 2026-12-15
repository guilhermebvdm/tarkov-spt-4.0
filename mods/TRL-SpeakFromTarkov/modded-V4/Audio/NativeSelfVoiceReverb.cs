using System;
using System.Threading;
using Audio.SpatialSystem;
using Comfort.Common;
using UnityEngine;

namespace TRL_SpeakFromTarkov.Audio
{
    /// <summary>
    /// v1.26.0 — Ponte entre o motor WASAPI (captura de baixa latência) e a fonte nativa do jogo.
    /// Produtor: thread WASAPI (1 amostra mono por vez). Consumidor: OnAudioFilterRead da Unity.
    /// </summary>
    public static class NativeSelfReverbBridge
    {
        /// <summary>true enquanto a fonte nativa existe e funciona; o motor WASAPI deixa de tocar a própria cauda.</summary>
        public static volatile bool Enabled;

        private const int Cap = 16384;
        private const int Mask = Cap - 1;
        private static readonly float[] Ring = new float[Cap];
        private static long _written;
        public static long Pushed, Pulled, Underruns;

        public static void Push(float v)
        {
            long w = Volatile.Read(ref _written);
            Ring[(int)(w & Mask)] = v;
            Volatile.Write(ref _written, w + 1);
            Pushed++;
        }

        public static long Written => Volatile.Read(ref _written);
        public static float At(long index) => Ring[(int)(index & Mask)];
    }

    /// <summary>
    /// v1.26.0 — Protótipo "reverb nativo": a sua voz vira uma fonte do próprio áudio espacial do jogo (Meta XR Audio),
    /// posicionada na sua cabeça, com o som direto DESLIGADO e só o reverb da sala ligado — o mesmo truque do
    /// ReverbSimpleSource do Tarkov (fonte gêmea wet-only). Você só ouve a reverberação que o motor do jogo calcula.
    /// </summary>
    public sealed class NativeSelfVoiceReverb : MonoBehaviour
    {
        private AudioSource? _src;
        private MetaSpatialAudioSource? _meta;
        private Transform? _listener;
        private double _rd = -1;
        private int _outSr = 48000;
        private float _nextCfg;
        private float _nextLog;

        private void Awake()
        {
            try
            {
                _outSr = AudioSettings.outputSampleRate > 0 ? AudioSettings.outputSampleRate : 48000;

                _src = gameObject.AddComponent<AudioSource>();
                // Clip de silêncio em loop; a voz entra num OnAudioFilterRead (tempo real, 1 bloco por vez).
                // O espacializador do jogo roda ANTES dos filtros por padrão (spatializePostEffects=false), e então o
                // filtro sobrescrevia a saída espacializada com a voz seca (v1.26.0). Com spatializePostEffects=true o
                // espacializador passa a rodar DEPOIS do filtro e recebe a voz como entrada. (Um clip em streaming
                // foi tentado na v1.26.1: a Unity lê adiantado em blocos grandes e o áudio saía picotado.)
                _src.clip = AudioClip.Create("SftNativeSelf", _outSr, 1, _outSr, false);
                _src.spatializePostEffects = true;
                _src.loop = true;
                _src.playOnAwake = false;
                _src.spatialBlend = 1f;
                _src.spatialize = true;
                _src.dopplerLevel = 0f;
                _src.rolloffMode = AudioRolloffMode.Linear;
                _src.minDistance = 1f;
                _src.maxDistance = 60f;
                _src.volume = 1f;

                if (MonoBehaviourSingleton<BetterAudio>.Instantiated && MonoBehaviourSingleton<BetterAudio>.Instance.WorldMixer != null)
                    _src.outputAudioMixerGroup = MonoBehaviourSingleton<BetterAudio>.Instance.WorldMixer;

                _meta = gameObject.AddComponent<MetaSpatialAudioSource>();

                // Sequência de ativação do próprio jogo (ReverbSimpleSource.method_10): inicializa com o som direto
                // e depois deixa só o reverb.
                _meta.EnableSpatialization = true;
                _meta.EnableReverb = false;
                _meta.DirectSoundEnabled = true;
                _meta.UpdateParameters();
                _meta.EnableReverb = true;
                _meta.DirectSoundEnabled = false;
                ApplyConfig();

                _src.Play();
                NativeSelfReverbBridge.Enabled = true;
                VoIPPlugin.Log.LogInfo($"[SFT][NativeSelf] fonte nativa criada (Meta XR, direto desligado, reverb ligado, saída {_outSr} Hz, mixer {(_src.outputAudioMixerGroup != null ? _src.outputAudioMixerGroup.name : "nenhum")}).");
            }
            catch (Exception ex)
            {
                NativeSelfReverbBridge.Enabled = false;
                VoIPPlugin.Log.LogWarning("[SFT][NativeSelf] falhou ao criar a fonte nativa: " + ex);
                enabled = false;
            }
        }

        private void ApplyConfig()
        {
            if (_meta == null || _src == null) return;
            float sendDb = VoIPPlugin.SelfVoiceNativeSendDb != null ? VoIPPlugin.SelfVoiceNativeSendDb.Value : 0f;
            float reach = VoIPPlugin.SelfVoiceNativeReach != null ? VoIPPlugin.SelfVoiceNativeReach.Value : 0.5f;
            _meta.ReverbSendDB = sendDb;
            _meta.ReverbReach = reach;
            _meta.DirectSoundEnabled = false;
            _meta.EnableReverb = true;
            _meta.UpdateParameters();
            _src.volume = VoIPPlugin.OutputVolume != null ? Mathf.Clamp(VoIPPlugin.OutputVolume.Value, 0f, 2.5f) : 1f;
        }

        private void LateUpdate()
        {
            if (_meta == null) return;

            if (_listener == null)
            {
                var sys = MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated ? MonoBehaviourSingleton<SpatialAudioSystem>.Instance : null;
                _listener = sys != null && sys.Transform_0 != null ? sys.Transform_0 : (Camera.main != null ? Camera.main.transform : null);
            }
            if (_listener != null)
                transform.position = _listener.position + _listener.forward * 0.3f;

            _meta.ManualUpdate();

            float now = Time.unscaledTime;
            if (now >= _nextCfg)
            {
                _nextCfg = now + 0.5f;
                ApplyConfig();
            }
            if (now >= _nextLog)
            {
                _nextLog = now + 5f;
                if (NativeSelfReverbBridge.Pushed > 0 || NativeSelfReverbBridge.Pulled > 0)
                    VoIPPlugin.Log.LogInfo($"[SFT][NativeSelf] empurrado={NativeSelfReverbBridge.Pushed} consumido={NativeSelfReverbBridge.Pulled} vazios={NativeSelfReverbBridge.Underruns} fonteTocando={(_src != null && _src.isPlaying)}");
                LogDiagnostics();
            }
        }

        private int _diagCount;

        // Diagnóstico (lido por mim no log): o espacializador está ligado à fonte? Os valores foram aceitos? Qual o nível do reverb do mixer?
        private void LogDiagnostics()
        {
            if (_src == null || _meta == null || _diagCount++ >= 6) return;
            try
            {
                string plugin = AudioSettings.GetSpatializerPluginName();
                bool p0 = _src.GetSpatializerFloat(0, out float v0);
                bool p1 = _src.GetSpatializerFloat(1, out float v1);
                string worldRev = "?";
                if (MonoBehaviourSingleton<BetterAudio>.Instantiated && MonoBehaviourSingleton<BetterAudio>.Instance.WorldMixer != null
                    && MonoBehaviourSingleton<BetterAudio>.Instance.WorldMixer.audioMixer.GetFloat("WorldReverbLevel", out float lvl))
                    worldRev = lvl.ToString("F1");
                VoIPPlugin.Log.LogInfo(
                    $"[SFT][NativeSelf][diag] plugin='{plugin}' spatialize={_src.spatialize} postEffects={_src.spatializePostEffects} blend={_src.spatialBlend:F1} " +
                    $"param0={(p0 ? v0.ToString("F2") : "SEM-PLUGIN")} param1={(p1 ? v1.ToString("F2") : "SEM-PLUGIN")} " +
                    $"meta[spat={_meta.EnableSpatialization} reverb={_meta.EnableReverb} direto={_meta.DirectSoundEnabled} sendDb={_meta.ReverbSendDB:F1} reach={_meta.ReverbReach:F2}] " +
                    $"mixerWorldReverbLevel={worldRev} dist={(_listener != null ? Vector3.Distance(_listener.position, transform.position) : -1f):F2}m vol={_src.volume:F2}");
            }
            catch (Exception ex)
            {
                VoIPPlugin.Log.LogWarning("[SFT][NativeSelf][diag] falhou: " + ex.Message);
            }
        }

        private void OnAudioFilterRead(float[] data, int channels)
        {
            if (channels < 1) return;
            int frames = data.Length / channels;
            double ratio = 48000.0 / _outSr; // taxa do motor WASAPI / taxa de saída da Unity
            long w = NativeSelfReverbBridge.Written;

            // Mantém a fila curta: se acumulou mais de ~3 blocos, pula para perto do fim
            double maxBacklog = frames * ratio * 3.0 + 256.0;
            if (_rd < 0 || w - _rd > maxBacklog)
                _rd = Math.Max(0, w - frames * ratio * 1.5);

            for (int i = 0; i < frames; i++)
            {
                float s = 0f;
                long i0 = (long)_rd;
                if (i0 + 1 < w)
                {
                    float f = (float)(_rd - i0);
                    s = NativeSelfReverbBridge.At(i0) * (1f - f) + NativeSelfReverbBridge.At(i0 + 1) * f;
                    _rd += ratio;
                    NativeSelfReverbBridge.Pulled++;
                }
                else
                {
                    NativeSelfReverbBridge.Underruns++;
                }

                int o = i * channels;
                for (int c = 0; c < channels; c++) data[o + c] = s;
            }
        }

        private void OnDestroy()
        {
            NativeSelfReverbBridge.Enabled = false;
        }
    }
}
