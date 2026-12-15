using System;
using UnityEngine;
using Concentus.Structs;
using Concentus.Enums;
using Comfort.Common;

namespace TRL_SpeakFromTarkov.Audio
{
    public class VoipProcessor : MonoBehaviour
    {
        public Action<byte[], float> OnOpusDataEncoded = null!;
        // PCM limpo (pós-RNNoise/VAD/NoiseGate/Limiter) disparado antes do Opus Encode, para alimentar
        // o caminho de teste "Unity" da voz própria (selfReverbSpeaker) sem encode/decode nem main thread.
        public Action<float[]>? OnProcessedPcmReady;

        private OpusEncoder encoder = null!;
        private int frameSize;
        
        // AUD-03-04: campos lidos/escritos pela thread de captura E pela main thread (HUDs,
        // VoipController, MenuVoipHUD) — volatile garante visibilidade cross-thread sem lock.
        // float/bool/enum(base int) são tipos permitidos pela especificação do C# para volatile.

        // VAD e Níveis — escritos pela thread de captura, lidos pela main thread (HUDs)
        private volatile float _rawLevel;
        public float RawLevel { get => _rawLevel; private set => _rawLevel = value; }

        private volatile float _displayLevel;
        public float DisplayLevel { get => _displayLevel; private set => _displayLevel = value; }

        private volatile float _peakLevel;
        public float PeakLevel { get => _peakLevel; private set => _peakLevel = value; }

        private byte[] opusBuffer = new byte[1275]; // Alocação única
        private float vadHoldTimer = 0f;
        private float pttHoldTimer = 0f;

        // Escritos pela MAIN THREAD (VoipController.cs, MenuVoipHUD.cs), lidos pela THREAD DE
        // CAPTURA dentro de UpdateTransmittingState() — direção inversa dos campos acima.
        private volatile bool _isMuted;
        public bool IsMuted { get => _isMuted; set => _isMuted = value; }

        private volatile bool _isPTTActive;
        public bool IsPTTActive { get => _isPTTActive; set => _isPTTActive = value; }

        private volatile bool _isRadioPTTActive;
        public bool IsRadioPTTActive { get => _isRadioPTTActive; set => _isRadioPTTActive = value; }

        private volatile bool _isTransmitting;
        public bool IsTransmitting { get => _isTransmitting; private set => _isTransmitting = value; }

        private volatile VoipMode _currentMode = VoipMode.VAD;
        public VoipMode CurrentMode { get => _currentMode; set => _currentMode = value; }

        public enum VoipMode { Open, PTT, VAD }
        
        public void Initialize(int sampleRate, int frameSize)
        {
            this.frameSize = frameSize;
            try
            {
#pragma warning disable CS0618
                encoder = new OpusEncoder(sampleRate, 1, OpusApplication.OPUS_APPLICATION_VOIP);
#pragma warning restore CS0618
                encoder.Bitrate = VoIPPlugin.OpusBitrate.Value;
                encoder.Complexity = VoIPPlugin.OpusComplexity.Value;
                encoder.UseVBR = true; // Bitrate Variável Seguro (sem DTX que quebra o Concentus C#)
                
                if (VoIPPlugin.OpusFEC.Value)
                {
                    encoder.UseInbandFEC = true;
                }
            }
            catch (Exception ex)
            {
                VoIPPlugin.Log.LogError($"[SFT] Erro OpusEncoder (sampleRate={sampleRate}): {ex.Message}");
            }
        }
        
        public AudioFilter? CapturerFilter { get; set; }

        public void ProcessAudio(float[] pcmSamples)
        {
            float rms = GetRMS(pcmSamples);
            RawLevel = rms * VoIPPlugin.MicGain.Value;
            
            if (IsMuted) RawLevel = 0f;
            
            // Decaimento suave do Peak (Corrige HUD travada)
            if (rms > PeakLevel) PeakLevel = rms;
            else PeakLevel = Mathf.Lerp(PeakLevel, 0f, 0.02f * 0.5f); // 0.02f em vez de Time.deltaTime (Thread Safe)
            
            // VU meter: ataque instantâneo, decaimento suave
            if (RawLevel >= DisplayLevel)
                DisplayLevel = RawLevel;                                    // sobe na hora
            else
                DisplayLevel = Mathf.Lerp(DisplayLevel, RawLevel, 0.15f);   // desce devagar
            
            UpdateTransmittingState();
            
            // Transmite quando IsTransmitting for ativado pelas regras do modo
            if (IsTransmitting)
            {
                float outputVolume = VoIPPlugin.OutputVolume.Value;
                if (outputVolume != 1.0f)
                {
                    for (int i = 0; i < pcmSamples.Length; i++)
                    {
                        pcmSamples[i] *= outputVolume;
                    }
                }
                Transmit(pcmSamples);
            }
        }

        private void UpdateTransmittingState()
        {
            if (IsMuted)
            {
                IsTransmitting = false;
                return;
            }

            // Walkie-Talkie PTT sempre libera a transmissão enquanto segurado (independente do modo VAD/PTT local)
            if (IsRadioPTTActive)
            {
                IsTransmitting = true;
                return;
            }

            float vadThreshold = VoIPPlugin.VADThreshold != null ? VoIPPlugin.VADThreshold.Value : 0.004f;

            switch (CurrentMode)
            {
                case VoipMode.PTT:
                    // PTT: Liberdade total se a tecla estiver pressionada + Hangover Time (200ms) ao soltar
                    if (IsPTTActive)
                    {
                        pttHoldTimer = 0.20f;
                        IsTransmitting = true;
                    }
                    else if (pttHoldTimer > 0f)
                    {
                        pttHoldTimer -= 0.02f;
                        IsTransmitting = true;
                    }
                    else
                    {
                        IsTransmitting = false;
                    }
                    break;

                case VoipMode.VAD:
                    // VAD: Sincronizado 100% com a calibração do usuário
                    if (RawLevel >= vadThreshold)
                    {
                        vadHoldTimer = VoIPPlugin.VADDecayTime != null ? VoIPPlugin.VADDecayTime.Value : 0.5f;
                    }
                        
                    if (vadHoldTimer > 0f)
                    {
                        vadHoldTimer -= 0.02f;
                        IsTransmitting = true;
                    }
                    else
                    {
                        IsTransmitting = false;
                    }
                    break;

                case VoipMode.Open:
                    // OPEN: Filtro inteligente RNNoise se ativo no F12, ou fallback seguro para o limiar VAD
                    var filter = CapturerFilter;
                    if (VoIPPlugin.UseRNNoise != null && VoIPPlugin.UseRNNoise.Value && filter != null)
                    {
                        IsTransmitting = filter.LastVadProbability >= 0.30f || RawLevel >= vadThreshold;
                    }
                    else
                    {
                        IsTransmitting = RawLevel >= vadThreshold;
                    }
                    break;

                default:
                    IsTransmitting = false;
                    break;
            }
        }
        
        private void Transmit(float[] samples)
        {
            if (encoder == null) return;
            
            // Grampo de proteção contra estouro de amplitude (evita chiado de clipping digital no Opus)
            for (int i = 0; i < samples.Length; i++)
            {
                if (samples[i] > 0.95f) samples[i] = 0.95f;
                else if (samples[i] < -0.95f) samples[i] = -0.95f;
            }
            
            try
            {
#pragma warning disable CS0618
                OnProcessedPcmReady?.Invoke(samples);
                int len = encoder.Encode(samples, 0, frameSize, opusBuffer, 0, opusBuffer.Length);
#pragma warning restore CS0618

                if (len > 0)
                {
                    byte[] finalData = new byte[len];
                    Array.Copy(opusBuffer, finalData, len);
                    OnOpusDataEncoded?.Invoke(finalData, DisplayLevel);
                }
            }
            catch (Exception ex)
            {
                VoIPPlugin.Log.LogError($"[SFT] Opus Encode falhou (frameSize={frameSize}, samples={samples.Length}): {ex.GetType().Name}");
            }
        }
        
        private float GetRMS(float[] samples)
        {
            float sum = 0f;
            for (int i = 0; i < samples.Length; i++) 
                sum += samples[i] * samples[i];
            return Mathf.Sqrt(sum / samples.Length);
        }
        
        void OnDestroy()
        {
            encoder = null!;
        }
    }
}
