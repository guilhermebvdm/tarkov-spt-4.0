using System;
using UnityEngine;

namespace TRL_SpeakFromTarkov.Audio
{
    /// <summary>
    /// Item 043 (v1.22.0): Aplica o mesmo BunkerConvolutionReverb estéreo (com Tail Size e Tone do F12)
    /// ao áudio master do jogo (passos, tiros, explosões, portas, ambiente e voz 3D) anexado ao
    /// AudioListener ativo do BetterAudio.
    ///
    /// - 100% Zero-GC em OnAudioFilterRead.
    /// - Bypass de 0% CPU quando fora de salas ativas (IndoorBasement / IndoorIsolated / RoomSize > 5000),
    ///   no Menu ou quando desabilitado no F12.
    /// - Evita duplicação: quando este filtro está ativo, RemoteSpeaker zera seu reverb interno na voz 3D
    ///   dos outros jogadores (que passam secos até aqui e recebem 1x a mesma convolução estéreo).
    /// - O WasapiSelfReverbEngine sai direto pelo Windows WASAPI (fora da Unity) e nunca é duplicado.
    /// </summary>
    public sealed class GameWorldReverbFilter : MonoBehaviour
    {
        private static GameWorldReverbFilter? _activeInstance;

        public static bool IsEffectivelyActive =>
            _activeInstance != null
            && _activeInstance.isActiveAndEnabled
            && VoIPPlugin.EnableDynamicIndoorReverb != null && VoIPPlugin.EnableDynamicIndoorReverb.Value
            && VoIPPlugin.EnableGameWorldReverb != null && VoIPPlugin.EnableGameWorldReverb.Value
            && (VoIPPlugin.GameWorldReverbMix == null || VoIPPlugin.GameWorldReverbMix.Value > 0.001f);

        // v1.24.0: carimbo (Environment.TickCount) da última vez que o filtro recebeu áudio e gerou cauda audível.
        private static volatile int _lastProvenTick;
        private static volatile bool _everProven;
        public static bool IsProvenProcessing => _everProven && unchecked(Environment.TickCount - _lastProvenTick) < 20000;

        private BunkerConvolutionReverb? _convolver;
        private volatile float _targetWet = 0f;
        private volatile float _targetTailSize = 1.0f;
        private volatile float _targetTone = 0.0f;
        private float _smoothedWet = 0f;
        private float _lastSyncTime = -10f;

        // Diagnóstico temporário (v1.22.2): confirma se o listener recebe o áudio do jogo.
        // Escritos na thread de áudio, lidos na thread principal; só floats/ints, sem alocação.
        private volatile int _diagCallbacks;
        private volatile int _diagChannels;
        private volatile float _diagPeakIn;
        private volatile float _diagPeakConv;
        private volatile float _diagPeakOut;
        private float _lastDiagLogTime = -10f;

        private void Awake()
        {
            int sr = AudioSettings.outputSampleRate > 0 ? AudioSettings.outputSampleRate : 48000;
            _convolver = new BunkerConvolutionReverb(sr);
            _convolver.SetModes(spectralSmear: 0f, lateTailOnly: false, tailSize: 1.0f, tone: 0.0f);
            _activeInstance = this;
        }

        private void OnEnable()
        {
            _activeInstance = this;
        }

        private void OnDisable()
        {
            if (_activeInstance == this) _activeInstance = null;
            _targetWet = 0f;
        }

        private void OnDestroy()
        {
            if (_activeInstance == this) _activeInstance = null;
            _targetWet = 0f;
        }

        private void Update()
        {
            float now = Time.unscaledTime;
            if (now - _lastSyncTime < 0.10f) return;
            _lastSyncTime = now;

            bool masterOn = VoIPPlugin.EnableDynamicIndoorReverb != null && VoIPPlugin.EnableDynamicIndoorReverb.Value;
            bool worldOn = VoIPPlugin.EnableGameWorldReverb != null && VoIPPlugin.EnableGameWorldReverb.Value;
            float mix = VoIPPlugin.GameWorldReverbMix != null ? Mathf.Clamp(VoIPPlugin.GameWorldReverbMix.Value, 0f, 1.5f) : 0.75f;

            if (!masterOn || !worldOn || mix <= 0.001f)
            {
                _targetWet = 0f;
                return;
            }

            RemoteSpeaker.QueryCurrentRoomReverb(out float wet, out _, out _, isRadio: false);
            _targetWet = Mathf.Clamp(wet * mix, 0f, 0.85f);
            _targetTailSize = VoIPPlugin.DynamicReverbTailSize != null ? Mathf.Clamp(VoIPPlugin.DynamicReverbTailSize.Value, 0.25f, 2.50f) : 1.0f;
            _targetTone = VoIPPlugin.DynamicReverbTone != null ? Mathf.Clamp(VoIPPlugin.DynamicReverbTone.Value, -1.0f, 1.0f) : 0.0f;

            if (_targetWet > 0.0005f && now - _lastDiagLogTime >= 3f)
            {
                _lastDiagLogTime = now;
                VoIPPlugin.Log.LogInfo(
                    $"[SFT][WorldFX diag] targetWet={_targetWet:F2} smoothedWet={_smoothedWet:F2} " +
                    $"callbacks={_diagCallbacks} channels={_diagChannels} " +
                    $"peakIn={_diagPeakIn:F3} peakConv={_diagPeakConv:F3} peakOut={_diagPeakOut:F3}");
                _diagPeakIn = 0f;
                _diagPeakConv = 0f;
                _diagPeakOut = 0f;
            }
        }

        private void OnAudioFilterRead(float[] data, int channels)
        {
            var convolver = _convolver;
            if (convolver == null || channels < 1 || data == null || data.Length == 0)
                return;

            _diagCallbacks++;
            _diagChannels = channels;

            float targetWet = _targetWet;
            if (targetWet <= 0.0005f && _smoothedWet <= 0.0005f)
            {
                if (_smoothedWet > 0f)
                {
                    _smoothedWet = 0f;
                    convolver.Reset();
                }
                return;
            }

            // IR completo (early reflections + cauda difusa) para tiros, passos e ambiente realista
            convolver.SetModes(spectralSmear: 0f, lateTailOnly: false, tailSize: _targetTailSize, tone: _targetTone);

            if (channels >= 2)
            {
                for (int i = 0; i < data.Length; i += channels)
                {
                    _smoothedWet += (targetWet - _smoothedWet) * 0.00018f;

                    float dryL = data[i];
                    float dryR = data[i + 1];
                    float monoIn = (dryL + dryR) * 0.5f;

                    convolver.ProcessSample(monoIn, out float convL, out float convR);

                    float outL = dryL + convL * _smoothedWet;
                    float outR = dryR + convR * _smoothedWet;

                    float aIn = monoIn < 0f ? -monoIn : monoIn;
                    float aConv = convL < 0f ? -convL : convL;
                    float aOut = outL < 0f ? -outL : outL;
                    if (aIn > _diagPeakIn) _diagPeakIn = aIn;
                    if (aConv > _diagPeakConv) _diagPeakConv = aConv;
                    if (aOut > _diagPeakOut) _diagPeakOut = aOut;
                    if (aIn > 0.002f && aConv * _smoothedWet > 0.0005f)
                    {
                        _lastProvenTick = Environment.TickCount;
                        _everProven = true;
                    }

                    // Soft-clip suave acima de ±0.90 para tiros altos/explosões não rasgarem
                    if (outL > 0.90f) outL = 0.90f + (outL - 0.90f) / (1.0f + (outL - 0.90f) * 10.0f) * 0.09f;
                    else if (outL < -0.90f) outL = -0.90f + (outL + 0.90f) / (1.0f - (outL + 0.90f) * 10.0f) * 0.09f;

                    if (outR > 0.90f) outR = 0.90f + (outR - 0.90f) / (1.0f + (outR - 0.90f) * 10.0f) * 0.09f;
                    else if (outR < -0.90f) outR = -0.90f + (outR + 0.90f) / (1.0f - (outR + 0.90f) * 10.0f) * 0.09f;

                    data[i] = outL;
                    data[i + 1] = outR;
                }
            }
            else
            {
                for (int i = 0; i < data.Length; i++)
                {
                    _smoothedWet += (targetWet - _smoothedWet) * 0.00018f;
                    float dry = data[i];
                    convolver.ProcessSample(dry, out float convL, out float convR);
                    float outS = dry + (convL + convR) * 0.5f * _smoothedWet;
                    if (outS > 0.98f) outS = 0.98f;
                    else if (outS < -0.98f) outS = -0.98f;
                    data[i] = outS;
                }
            }
        }
    }
}
