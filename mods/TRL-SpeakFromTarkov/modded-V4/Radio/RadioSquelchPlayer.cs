using System;
using System.Threading;
using UnityEngine;

namespace TRL_SpeakFromTarkov.Radio
{
    /// <summary>
    /// Máquina de estados unificada do Walkie-Talkie R-12 via OnAudioFilterRead (v1.8.14):
    /// Sincroniza em uma única linha do tempo os delays de abertura/fechamento, os bips duplos
    /// de rádio PX (tom baixo ~1050Hz), o chiado Bandpass de portadora (com sidechain ducking)
    /// e a janela exata de transmissão de voz (IsRadioTxOpen).
    ///
    /// Fluxo unificado:
    ///   PTT Press -> [Open Blip Delay] -> Bip Duplo Abertura + Chiado ON -> (fim do bip) Voz TX ON
    ///   PTT Release -> [Close Blip Delay] -> Voz TX OFF + Bip Duplo Fechamento -> (fim do bip) Chiado OFF
    /// </summary>
    public class RadioSquelchPlayer : MonoBehaviour
    {
        private AudioSource? _source;
        private AudioClip? _dummyClip;
        private int _sampleRate = 48000;
        private float[] _openSamples = Array.Empty<float>();
        private float[] _closeSamples = Array.Empty<float>();
        private float[] _powerOnClickSamples = Array.Empty<float>();
        private float[] _powerOffClickSamples = Array.Empty<float>();
        private float[] _busyToneSamples = Array.Empty<float>();
        private float _openClipDurationSec = 0.135f;
        private float _closeClipDurationSec = 0.185f;

        // Estado lock-free entre main thread e audio thread (PA-05-01)
        private int _activeClipId = 0; // 0 = nenhum, 1 = open, 2 = close, 3 = powerOn, 4 = powerOff, 5 = busy
        private int _playbackIndex = 0;
        private volatile bool _carrierActive = false;
        private volatile bool _isRadioTxOpen = false;
        private volatile float _voiceLevel = 0f;
        private volatile float _squelchVolume = 0.35f;
        private volatile float _carrierStaticVolume = 0.25f;
        private volatile float _bpHpfAlpha = 0.935f;
        private volatile float _bpLpfAlpha = 0.25f;

        // Máquina de estados unificada na main thread
        private enum TxPhase
        {
            Idle,
            WaitingOpenDelay,
            PlayingOpenBlip,
            Transmitting,
            WaitingCloseDelay,
            PlayingCloseBlip
        }

        private TxPhase _phase = TxPhase.Idle;
        private float _phaseTimer = 0f;

        /// <summary>
        /// True somente após o término do bip duplo de abertura e até o início do bip duplo de fechamento.
        /// Garante que a transmissão de voz acompanhe exatamente os blips e o chiado.
        /// </summary>
        public bool IsRadioTxOpen => _isRadioTxOpen;

        // Estado DSP do chiado de portadora padrão indústria (Bandpass regulável + Sidechain Ducking)
        private uint _rngSeed = 0x9E3779B9u;
        private float _carrierFade = 0f;
        private float _duckGain = 1f;
        private float _bpHpfPrevIn = 0f;
        private float _bpHpfPrevOut = 0f;
        private float _bpLpf1 = 0f;
        private float _bpLpf2 = 0f;
        private int _crackleCountdown = 14000;
        private int _crackleRemaining = 0;
        private float _crackleGain = 0f;

        // Item 040 + 041: Reverb dinâmico de ambiente nos bips e chiados do R-12
        // Usa a mesma QueryCurrentRoomReverb (1 único reverb por vez + blend de proximidade 5.5m)
        private volatile float _reverbTargetWet = 0f;
        private volatile float _reverbTargetDecay = 0.60f;
        private volatile float _reverbTargetDamp = 0.30f;
        private float _reverbSmoothedWet = 0f;
        private int _reverbTailSamples = 0;
        private float[] _combBuf0 = null!, _combBuf1 = null!, _combBuf2 = null!, _combBuf3 = null!;
        private int _combIdx0, _combIdx1, _combIdx2, _combIdx3;
        private float _combFilt0, _combFilt1, _combFilt2, _combFilt3;
        private float[] _apBuf0 = null!, _apBuf1 = null!;
        private int _apIdx0, _apIdx1;
        private bool _reverbReady = false;

        public void Initialize(int sampleRate = 48000)
        {
            _sampleRate = sampleRate > 0 ? sampleRate : 48000;
            _openSamples = CreatePxDoubleOpenSamples(_sampleRate);
            _closeSamples = CreatePxDoubleCloseSamples(_sampleRate);
            _powerOnClickSamples = CreatePowerClickSamples(_sampleRate, turningOn: true);
            _powerOffClickSamples = CreatePowerClickSamples(_sampleRate, turningOn: false);
            _busyToneSamples = CreateBusyToneSamples(_sampleRate);
            _openClipDurationSec = (float)_openSamples.Length / _sampleRate;
            _closeClipDurationSec = (float)_closeSamples.Length / _sampleRate;

            float srScale = _sampleRate / 48000f;
            _combBuf0 = new float[Mathf.Max(64, (int)(887  * srScale))];
            _combBuf1 = new float[Mathf.Max(64, (int)(1061 * srScale))];
            _combBuf2 = new float[Mathf.Max(64, (int)(1223 * srScale))];
            _combBuf3 = new float[Mathf.Max(64, (int)(1399 * srScale))];
            _apBuf0   = new float[Mathf.Max(32, (int)(149  * srScale))];
            _apBuf1   = new float[Mathf.Max(32, (int)(331  * srScale))];
            _reverbReady = true;

            _source = gameObject.AddComponent<AudioSource>();
            _source.spatialBlend = 0f;
            _source.spatialize = false;
            _source.dopplerLevel = 0f;
            _source.playOnAwake = false;
            _source.loop = true;
            _source.priority = 16;
            _source.volume = 1.0f;
            _source.ignoreListenerVolume = true;
            _source.ignoreListenerPause = true;
            _source.bypassEffects = true;
            _source.bypassListenerEffects = true;
            _source.bypassReverbZones = true;

            _dummyClip = AudioClip.Create("SftRadioSquelchStream", _sampleRate, 1, _sampleRate, false);
            _source.clip = _dummyClip;
            _source.Play();
        }

        void Update()
        {
            _squelchVolume = VoIPPlugin.RadioSquelchVolume != null ? VoIPPlugin.RadioSquelchVolume.Value : 0.35f;
            _carrierStaticVolume = VoIPPlugin.RadioCarrierStaticVolume != null ? VoIPPlugin.RadioCarrierStaticVolume.Value : 0.25f;

            // Atualiza coeficientes do Bandpass do chiado a partir dos sliders de frequência do F12
            float dt = 1f / _sampleRate;
            float lowHz = VoIPPlugin.RadioCarrierStaticLowCutHz != null ? VoIPPlugin.RadioCarrierStaticLowCutHz.Value : 480f;
            float highHz = VoIPPlugin.RadioCarrierStaticHighCutHz != null ? VoIPPlugin.RadioCarrierStaticHighCutHz.Value : 2300f;
            if (highHz < lowHz + 100f) highHz = lowHz + 100f;

            float rcHpf = 1f / (2f * Mathf.PI * lowHz);
            float rcLpf = 1f / (2f * Mathf.PI * highHz);
            _bpHpfAlpha = rcHpf / (rcHpf + dt);
            _bpLpfAlpha = dt / (rcLpf + dt);

            // Atualiza reverb dinâmico da sala atual (cacheado em O(1), 1 único reverb + blend de 5.5m)
            TRL_SpeakFromTarkov.Audio.RemoteSpeaker.QueryCurrentRoomReverb(out float wet, out float decay, out float damp, isRadio: true);
            _reverbTargetWet = wet;
            _reverbTargetDecay = decay;
            _reverbTargetDamp = damp;

            // Avança a máquina de estados unificada (Open Delay -> Bip Abertura -> Voz TX -> Close Delay -> Bip Fechamento -> Idle)
            if (_phaseTimer > 0f)
            {
                _phaseTimer -= Time.unscaledDeltaTime;
                if (_phaseTimer <= 0f)
                {
                    _phaseTimer = 0f;
                    AdvancePhaseOnTimer();
                }
            }
        }

        private void AdvancePhaseOnTimer()
        {
            switch (_phase)
            {
                case TxPhase.WaitingOpenDelay:
                    StartOpenBlip();
                    break;

                case TxPhase.PlayingOpenBlip:
                    // Bip duplo de abertura terminou -> libera a transmissão de voz no rádio
                    _phase = TxPhase.Transmitting;
                    _carrierActive = true;
                    _isRadioTxOpen = true;
                    break;

                case TxPhase.WaitingCloseDelay:
                    StartCloseBlip();
                    break;

                case TxPhase.PlayingCloseBlip:
                    // Bip duplo de fechamento terminou -> encerra o chiado junto
                    _phase = TxPhase.Idle;
                    _carrierActive = false;
                    _isRadioTxOpen = false;
                    break;
            }
        }

        private void StartOpenBlip()
        {
            _phase = TxPhase.PlayingOpenBlip;
            _carrierActive = true;       // Chiado começa JUNTO com o bip de abertura
            _isRadioTxOpen = false;      // Voz só libera logo APÓS o bip terminar
            _phaseTimer = _openClipDurationSec;
            TriggerClipImmediate(1);
        }

        private void StartCloseBlip()
        {
            _phase = TxPhase.PlayingCloseBlip;
            _isRadioTxOpen = false;      // Encerra transmissão de voz ao iniciar o bip final
            _carrierActive = true;       // Mantém chiado até o fim do bip de fechamento
            _phaseTimer = _closeClipDurationSec;
            TriggerClipImmediate(2);
        }

        /// <summary>
        /// Chamado pelo VoipController quando o usuário pressiona o PTT do rádio.
        /// </summary>
        public void BeginTransmission(float openDelaySeconds)
        {
            // Se reapertou durante o delay de fechamento, continua transmitindo sem cortar
            if (_phase == TxPhase.WaitingCloseDelay)
            {
                _phase = TxPhase.Transmitting;
                _phaseTimer = 0f;
                _carrierActive = true;
                _isRadioTxOpen = true;
                return;
            }

            if (openDelaySeconds <= 0.005f)
            {
                StartOpenBlip();
            }
            else
            {
                _phase = TxPhase.WaitingOpenDelay;
                _phaseTimer = openDelaySeconds;
                _carrierActive = false;
                _isRadioTxOpen = false;
            }
        }

        /// <summary>
        /// Chamado pelo VoipController quando o usuário solta o PTT do rádio.
        /// </summary>
        public void EndTransmission(float closeDelaySeconds)
        {
            // Se soltou antes mesmo do Open Blip Delay disparar, cancela silenciosamente
            if (_phase == TxPhase.WaitingOpenDelay || _phase == TxPhase.Idle)
            {
                ResetState();
                return;
            }

            if (_phase == TxPhase.PlayingCloseBlip)
                return;

            if (closeDelaySeconds <= 0.005f)
            {
                StartCloseBlip();
            }
            else
            {
                _phase = TxPhase.WaitingCloseDelay;
                _phaseTimer = closeDelaySeconds;
                // Mantém o chiado/voz até o momento do bip de fechamento
            }
        }

        public void SetVoiceLevel(float voiceLevel)
        {
            _voiceLevel = voiceLevel;
        }

        /// <summary>
        /// Usado por SftNetwork para tocar blips de abertura/fechamento de aliados remotos no Canal 3.
        /// </summary>
        public void PlayOpen()
        {
            TriggerClipImmediate(1);
        }

        public void PlayClose()
        {
            TriggerClipImmediate(2);
        }

        /// <summary>
        /// Som de clique mecânico da chave de ligar/desligar o rádio (Ctrl + CapsLock).
        /// </summary>
        public void PlayPowerClick(bool turningOn)
        {
            TriggerClipImmediate(turningOn ? 3 : 4);
        }

        /// <summary>
        /// Item 032 (Half-Duplex / BCLO): bip duplo grave de canal ocupado quando outro operador já está transmitindo.
        /// </summary>
        public void PlayBusy()
        {
            TriggerClipImmediate(5);
        }

        /// <summary>
        /// Item 031 (Nível 1): ancora os bips e chiado do R-12 em 3D no aparelho (mão esquerda ou cintura Pelvis)
        /// ou retorna para 2D quando desativado no F12 / espectador morto.
        /// </summary>
        public void UpdateSpatialAnchor(Transform? anchor, bool spatial3D, Transform fallbackParent)
        {
            if (_source == null) return;

            if (spatial3D && anchor != null)
            {
                if (transform.parent != anchor)
                {
                    transform.SetParent(anchor, false);
                    transform.localPosition = Vector3.zero;
                }
                if (_source.spatialBlend < 0.80f)
                {
                    _source.spatialBlend = 0.85f;
                    _source.spatialize = true;
                    _source.minDistance = 0.5f;
                    _source.maxDistance = 6f;
                }
            }
            else
            {
                if (fallbackParent != null && transform.parent != fallbackParent)
                {
                    transform.SetParent(fallbackParent, false);
                    transform.localPosition = Vector3.zero;
                }
                if (_source.spatialBlend > 0.01f)
                {
                    _source.spatialBlend = 0f;
                    _source.spatialize = false;
                }
            }
        }

        public void ResetState()
        {
            _phase = TxPhase.Idle;
            _phaseTimer = 0f;
            _carrierActive = false;
            _isRadioTxOpen = false;
            _voiceLevel = 0f;
            Interlocked.Exchange(ref _activeClipId, 0);
            Interlocked.Exchange(ref _playbackIndex, 0);
        }

        private void TriggerClipImmediate(int clipId)
        {
            if (_source != null && !_source.isPlaying)
            {
                _source.Play();
            }
            Interlocked.Exchange(ref _playbackIndex, 0);
            Interlocked.Exchange(ref _activeClipId, clipId);
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            int clipId = Volatile.Read(ref _activeClipId);
            bool carrier = _carrierActive;
            float targetWet = _reverbTargetWet;
            bool hasInput = clipId != 0 || carrier || _carrierFade > 0.0001f;

            if (hasInput && targetWet > 0.0005f)
            {
                // Mantém ~0.85s de cauda de reverb após o fim do último bip/chiado no bunker
                _reverbTailSamples = (int)(_sampleRate * 0.85f);
            }

            if (!hasInput && (_reverbTailSamples <= 0 || targetWet <= 0.0005f))
                return;

            float[]? clipBuf = clipId switch
            {
                1 => _openSamples,
                2 => _closeSamples,
                3 => _powerOnClickSamples,
                4 => _powerOffClickSamples,
                5 => _busyToneSamples,
                _ => null
            };
            int clipLen = clipBuf != null ? clipBuf.Length : 0;
            int idx = clipId != 0 ? Volatile.Read(ref _playbackIndex) : 0;

            float blipVol = _squelchVolume;
            float staticVol = _carrierStaticVolume;

            for (int i = 0; i < data.Length; i += channels)
            {
                float mix = 0f;

                if (clipBuf != null && idx < clipLen)
                {
                    mix += clipBuf[idx++] * blipVol;
                    if (idx >= clipLen)
                    {
                        Interlocked.CompareExchange(ref _activeClipId, 0, clipId);
                        clipBuf = null;
                    }
                }

                float targetFade = carrier ? 1f : 0f;
                _carrierFade += (targetFade - _carrierFade) * 0.0018f; // ~12ms fade suave @ 48kHz

                if (_carrierFade > 0.0005f && staticVol > 0.001f)
                {
                    uint x = _rngSeed;
                    x ^= x << 13;
                    x ^= x >> 17;
                    x ^= x << 5;
                    _rngSeed = x;
                    float white = ((x & 0xFFFFu) / 32768.0f) - 1.0f;

                    float hpfAlpha = _bpHpfAlpha;
                    float lpfAlpha = _bpLpfAlpha;
                    float hpf = hpfAlpha * (_bpHpfPrevOut + white - _bpHpfPrevIn);
                    _bpHpfPrevIn = white;
                    _bpHpfPrevOut = hpf;
                    _bpLpf1 += lpfAlpha * (hpf - _bpLpf1);
                    _bpLpf2 += lpfAlpha * (_bpLpf1 - _bpLpf2);
                    float bandNoise = _bpLpf2;

                    float targetDuck = _voiceLevel > 0.015f ? 0.45f : 1.0f;
                    _duckGain += (targetDuck - _duckGain) * 0.0008f;

                    float carrierFloor = bandNoise * 0.085f;

                    float crackle = 0f;
                    if (_crackleRemaining > 0)
                    {
                        _crackleRemaining--;
                        crackle = bandNoise * _crackleGain;
                    }
                    else if (--_crackleCountdown <= 0)
                    {
                        _crackleRemaining = 320 + (int)(x % 640u);
                        _crackleCountdown = 14000 + (int)((x >> 8) % 38000u);
                        _crackleGain = 0.05f + (((x >> 16) & 0xFFu) / 255f) * 0.08f;
                    }

                    mix += (carrierFloor + crackle) * staticVol * _carrierFade * _duckGain;
                }

                if (mix > 0.95f) mix = 0.95f;
                else if (mix < -0.95f) mix = -0.95f;

                if (_reverbReady && (targetWet > 0.0005f || _reverbSmoothedWet > 0.0005f))
                {
                    _reverbSmoothedWet += (targetWet - _reverbSmoothedWet) * 0.00018f;
                    float decay = _reverbTargetDecay;
                    float damp1 = _reverbTargetDamp;
                    float damp2 = 1.0f - damp1;
                    float revIn = mix * 0.25f;

                    float c0 = _combBuf0[_combIdx0];
                    _combFilt0 = c0 * damp2 + _combFilt0 * damp1;
                    if (_combFilt0 > -1e-15f && _combFilt0 < 1e-15f) _combFilt0 = 0f;
                    _combBuf0[_combIdx0] = revIn + _combFilt0 * decay;
                    if (++_combIdx0 >= _combBuf0.Length) _combIdx0 = 0;

                    float c1 = _combBuf1[_combIdx1];
                    _combFilt1 = c1 * damp2 + _combFilt1 * damp1;
                    if (_combFilt1 > -1e-15f && _combFilt1 < 1e-15f) _combFilt1 = 0f;
                    _combBuf1[_combIdx1] = revIn + _combFilt1 * decay;
                    if (++_combIdx1 >= _combBuf1.Length) _combIdx1 = 0;

                    float c2 = _combBuf2[_combIdx2];
                    _combFilt2 = c2 * damp2 + _combFilt2 * damp1;
                    if (_combFilt2 > -1e-15f && _combFilt2 < 1e-15f) _combFilt2 = 0f;
                    _combBuf2[_combIdx2] = revIn + _combFilt2 * decay;
                    if (++_combIdx2 >= _combBuf2.Length) _combIdx2 = 0;

                    float c3 = _combBuf3[_combIdx3];
                    _combFilt3 = c3 * damp2 + _combFilt3 * damp1;
                    if (_combFilt3 > -1e-15f && _combFilt3 < 1e-15f) _combFilt3 = 0f;
                    _combBuf3[_combIdx3] = revIn + _combFilt3 * decay;
                    if (++_combIdx3 >= _combBuf3.Length) _combIdx3 = 0;

                    float combSum = c0 + c1 + c2 + c3;

                    float ap0Out = _apBuf0[_apIdx0];
                    float ap0Val = ap0Out - combSum;
                    _apBuf0[_apIdx0] = combSum + ap0Out * 0.5f;
                    if (++_apIdx0 >= _apBuf0.Length) _apIdx0 = 0;

                    float ap1Out = _apBuf1[_apIdx1];
                    float ap1Val = ap1Out - ap0Val;
                    _apBuf1[_apIdx1] = ap0Val + ap1Out * 0.5f;
                    if (++_apIdx1 >= _apBuf1.Length) _apIdx1 = 0;

                    mix += ap1Val * _reverbSmoothedWet;
                    if (mix > 0.95f) mix = 0.95f;
                    else if (mix < -0.95f) mix = -0.95f;

                    if (!hasInput && _reverbTailSamples > 0)
                        _reverbTailSamples--;
                }
                else
                {
                    _reverbSmoothedWet = 0f;
                    _reverbTailSamples = 0;
                }

                for (int c = 0; c < channels; c++)
                {
                    data[i + c] += mix;
                }
            }

            if (clipId != 0)
            {
                Volatile.Write(ref _playbackIndex, idx);
            }
        }

        /// <summary>
        /// Bip DUPLO de abertura PX (~135ms): estalo seco + "bip-bip" curto no mesmo tom baixo (~1050Hz saturado).
        /// </summary>
        private static float[] CreatePxDoubleOpenSamples(int sampleRate)
        {
            int length = (int)(sampleRate * 0.135f);
            float[] samples = new float[length];
            var rng = new System.Random(2201);

            float hpf = 0f, prevIn = 0f, lpf1 = 0f, lpf2 = 0f;
            for (int i = 0; i < length; i++)
            {
                float t = (float)i / sampleRate;
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);

                hpf = 0.920f * (hpf + noise - prevIn);
                prevIn = noise;
                lpf1 += 0.23f * (hpf - lpf1);
                lpf2 += 0.25f * (lpf1 - lpf2);

                // Estalo mecânico inicial (0..10ms)
                float thump = t < 0.010f
                    ? (Mathf.Sin(2f * Mathf.PI * 190f * t) * 0.65f + lpf2 * 0.80f) * (1f - t / 0.010f)
                    : 0f;

                // Bip-bip duplo no mesmo tom baixo PX (~1050Hz): 1º (10..48ms), pausa (48..66ms), 2º (66..104ms)
                float beep = 0f;
                if (t >= 0.010f && t < 0.048f)
                {
                    float u = (t - 0.010f) / 0.038f;
                    float env = u < 0.10f ? (u / 0.10f) : (u > 0.85f ? (1f - u) / 0.15f : 1f);
                    float raw = Mathf.Sin(2f * Mathf.PI * 1050f * t) * 1.8f;
                    float sat = raw / (1f + Mathf.Abs(raw) * 0.7f);
                    beep = (sat * 0.60f + lpf2 * 0.12f) * env;
                }
                else if (t >= 0.066f && t < 0.104f)
                {
                    float u = (t - 0.066f) / 0.038f;
                    float env = u < 0.10f ? (u / 0.10f) : (u > 0.85f ? (1f - u) / 0.15f : 1f);
                    float raw = Mathf.Sin(2f * Mathf.PI * 1050f * t) * 1.8f;
                    float sat = raw / (1f + Mathf.Abs(raw) * 0.7f);
                    beep = (sat * 0.62f + lpf2 * 0.12f) * env;
                }

                // Breve abertura de squelch (100..132ms)
                float openTail = 0f;
                if (t >= 0.100f && t < 0.132f)
                {
                    float u = (t - 0.100f) / 0.032f;
                    openTail = lpf2 * 0.50f * (1f - u);
                }

                samples[i] = Mathf.Clamp(thump + beep + openTail, -0.92f, 0.92f);
            }
            return samples;
        }

        /// <summary>
        /// Bip DUPLO de encerramento PX (~185ms): "bip-bip" curto no mesmo tom baixo (~1050Hz saturado)
        /// seguido de squelch tail ("kshhh-tk!") que encerra a portadora.
        /// </summary>
        private static float[] CreatePxDoubleCloseSamples(int sampleRate)
        {
            int length = (int)(sampleRate * 0.185f);
            float[] samples = new float[length];
            var rng = new System.Random(2202);

            float hpf = 0f, prevIn = 0f, lpf1 = 0f, lpf2 = 0f;
            for (int i = 0; i < length; i++)
            {
                float t = (float)i / sampleRate;
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);

                hpf = 0.920f * (hpf + noise - prevIn);
                prevIn = noise;
                lpf1 += 0.23f * (hpf - lpf1);
                lpf2 += 0.25f * (lpf1 - lpf2);

                // Bip-bip duplo no mesmo tom baixo PX (~1050Hz): 1º (4..42ms), pausa (42..60ms), 2º (60..98ms)
                float roger = 0f;
                if (t >= 0.004f && t < 0.042f)
                {
                    float u = (t - 0.004f) / 0.038f;
                    float env = u < 0.10f ? (u / 0.10f) : (u > 0.85f ? (1f - u) / 0.15f : 1f);
                    float raw = Mathf.Sin(2f * Mathf.PI * 1050f * t) * 1.8f;
                    float sat = raw / (1f + Mathf.Abs(raw) * 0.7f);
                    roger = (sat * 0.62f + lpf2 * 0.14f) * env;
                }
                else if (t >= 0.060f && t < 0.098f)
                {
                    float u = (t - 0.060f) / 0.038f;
                    float env = u < 0.10f ? (u / 0.10f) : (u > 0.85f ? (1f - u) / 0.15f : 1f);
                    float raw = Mathf.Sin(2f * Mathf.PI * 1050f * t) * 1.8f;
                    float sat = raw / (1f + Mathf.Abs(raw) * 0.7f);
                    roger = (sat * 0.62f + lpf2 * 0.14f) * env;
                }

                // Squelch tail de fechamento ("kshhh-tk!") (95..175ms)
                float tail = 0f;
                if (t >= 0.095f && t < 0.175f)
                {
                    float u = (t - 0.095f) / 0.080f;
                    float env = u < 0.12f ? (u / 0.12f) : (u > 0.88f ? (1f - u) / 0.12f : 1f - u * 0.25f);
                    tail = lpf2 * 0.90f * env;
                }

                // Clique seco do relé de corte (170..180ms)
                float cutClick = 0f;
                if (t >= 0.170f && t < 0.180f)
                {
                    float u = (t - 0.170f) / 0.010f;
                    cutClick = Mathf.Sin(2f * Mathf.PI * 220f * t) * 0.45f * (1f - u);
                }

                samples[i] = Mathf.Clamp(roger + tail + cutClick, -0.92f, 0.92f);
            }
            return samples;
        }

        /// <summary>
        /// Clique mecânico de chave seletora/energia do rádio PX (~55ms).
        /// Se turningOn = true, adiciona um micro-pulso sutil de energização após o clique.
        /// </summary>
        private static float[] CreatePowerClickSamples(int sampleRate, bool turningOn)
        {
            int length = (int)(sampleRate * (turningOn ? 0.085f : 0.055f));
            float[] samples = new float[length];
            var rng = new System.Random(turningOn ? 3301 : 3302);

            float hpf = 0f, prevIn = 0f, lpf = 0f;
            for (int i = 0; i < length; i++)
            {
                float t = (float)i / sampleRate;
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                hpf = 0.88f * (hpf + noise - prevIn);
                prevIn = noise;
                lpf += 0.35f * (hpf - lpf);

                // Estalo mecânico duplo de chave rotativa/botão plástico-metálico (0..18ms)
                float click1 = t < 0.008f
                    ? (Mathf.Sin(2f * Mathf.PI * 1650f * t) * 0.45f + lpf * 0.85f) * (1f - t / 0.008f)
                    : 0f;
                float click2 = (t >= 0.011f && t < 0.024f)
                    ? (Mathf.Sin(2f * Mathf.PI * 920f * t) * 0.55f + lpf * 0.70f) * (1f - (t - 0.011f) / 0.013f)
                    : 0f;

                // Micro-pulso curto de energização se ligando (34..68ms)
                float boot = 0f;
                if (turningOn && t >= 0.034f && t < 0.068f)
                {
                    float u = (t - 0.034f) / 0.034f;
                    float env = Mathf.Sin(Mathf.PI * u);
                    boot = Mathf.Sin(2f * Mathf.PI * 1150f * t) * 0.32f * env;
                }

                samples[i] = Mathf.Clamp(click1 + click2 + boot, -0.92f, 0.92f);
            }
            return samples;
        }

        /// <summary>
        /// Item 032 (BCLO): bip duplo grave (~540Hz) curto de "canal ocupado" (~190ms).
        /// </summary>
        private static float[] CreateBusyToneSamples(int sampleRate)
        {
            int length = (int)(sampleRate * 0.190f);
            float[] samples = new float[length];
            for (int i = 0; i < length; i++)
            {
                float t = (float)i / sampleRate;
                float env = 0f;
                if (t < 0.065f)
                    env = Mathf.Sin(Mathf.PI * (t / 0.065f));
                else if (t >= 0.105f && t < 0.175f)
                    env = Mathf.Sin(Mathf.PI * ((t - 0.105f) / 0.070f));

                float tone = Mathf.Sin(2f * Mathf.PI * 540f * t) * 0.55f
                           + Mathf.Sin(2f * Mathf.PI * 810f * t) * 0.15f;
                samples[i] = Mathf.Clamp(tone * env, -0.85f, 0.85f);
            }
            return samples;
        }

        void OnDestroy()
        {
            ResetState();
            if (_dummyClip != null)
            {
                Destroy(_dummyClip);
                _dummyClip = null;
            }
        }
    }
}
