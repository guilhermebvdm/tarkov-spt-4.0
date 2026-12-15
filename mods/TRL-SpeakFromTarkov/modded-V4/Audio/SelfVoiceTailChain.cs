using System;

namespace TRL_SpeakFromTarkov.Audio
{
    /// <summary>
    /// v1.23.0 — Cadeia "cauda que floresce" da voz própria, compartilhada pelos dois caminhos de teste
    /// (WASAPI 2D do Windows e selfReverbSpeaker no áudio 3D da Unity), para o A/B comparar a mesma coisa.
    ///
    /// Entrada (já com portão aplicado) → LPF 2 polos → pré-atraso → convolução só com cauda tardia →
    /// ganho da cauda abafado enquanto você fala (duck) e liberado depois que você para (release).
    /// Zero alocação em runtime. Cada instância pertence a uma única thread de áudio.
    /// </summary>
    public sealed class SelfVoiceTailChain
    {
        private const int PreDelayBufLen = 8192; // potência de 2; comporta até ~170 ms @ 48 kHz

        private readonly BunkerConvolutionReverb _convolver;
        private readonly float[] _preDelayBuf = new float[PreDelayBufLen];
        private int _write;
        private float _lp1, _lp2, _duck;

        private float _lpAlpha = 0.105f;
        private int _preDelay = 2400;
        private float _duckDepth = 0.8f;
        private float _duckRelCoef = 0.0007f;

        // Detector de fala (usado só quando quem chama não tem portão próprio)
        private float _env, _speak;
        private int _hold;

        // v1.24.0 — Cauda vocoder: a convolução não recebe a sua voz, e sim ruído colorido que segue só o
        // espectro LENTO da voz (sem o ritmo das sílabas), para a cauda manter o timbre sem soar como outra pessoa.
        public static volatile bool VocoderEnabled = true;
        public static volatile int VocoderBands = 12;
        public static volatile float VocoderSmoothMs = 150f;

        /// <summary>Chamar da thread principal; lê o F12 e publica para as threads de áudio.</summary>
        public static void PublishVocoderSettings()
        {
            VocoderEnabled = VoIPPlugin.SelfVoiceVocoderTail == null || VoIPPlugin.SelfVoiceVocoderTail.Value;
            int b = VoIPPlugin.SelfVoiceVocoderBands != null ? VoIPPlugin.SelfVoiceVocoderBands.Value : 12;
            VocoderBands = b < 4 ? 4 : (b > MaxBands ? MaxBands : b);
            float ms = VoIPPlugin.SelfVoiceVocoderSmoothMs != null ? VoIPPlugin.SelfVoiceVocoderSmoothMs.Value : 150f;
            VocoderSmoothMs = ms < 30f ? 30f : (ms > 600f ? 600f : ms);
        }

        private const int MaxBands = 24;
        private const float BandMinHz = 120f;
        private const float BandMaxHz = 3000f;
        private readonly int _sr;
        private readonly float[] _vB0 = new float[MaxBands];
        private readonly float[] _vA1 = new float[MaxBands];
        private readonly float[] _vA2 = new float[MaxBands];
        private readonly float[] _vNoiseGain = new float[MaxBands];
        private readonly float[] _anZ1 = new float[MaxBands];
        private readonly float[] _anZ2 = new float[MaxBands];
        private readonly float[] _syZ1 = new float[MaxBands];
        private readonly float[] _syZ2 = new float[MaxBands];
        private readonly float[] _vEnv = new float[MaxBands];
        private int _vBandsBuilt;
        private float _vSmoothBuilt;
        private float _vAtkCoef = 0.0001f;
        private float _vRelCoef = 0.00004f;
        private uint _noiseSeed = 0x9E3779B9u;
        private bool _flip;

        public SelfVoiceTailChain(int sampleRate)
        {
            _sr = sampleRate > 0 ? sampleRate : 48000;
            _convolver = new BunkerConvolutionReverb(sampleRate);
        }

        private void RebuildVocoder(int bands, float smoothMs)
        {
            double r = Math.Pow(BandMaxHz / BandMinHz, 1.0 / (bands - 1));
            double q = 1.0 / (2.0 * Math.Sinh(0.5 * Math.Log(r)));
            for (int i = 0; i < bands; i++)
            {
                double f0 = BandMinHz * Math.Pow(r, i);
                double w0 = 2.0 * Math.PI * f0 / _sr;
                double alpha = Math.Sin(w0) / (2.0 * q);
                double a0 = 1.0 + alpha;
                _vB0[i] = (float)(alpha / a0);
                _vA1[i] = (float)(-2.0 * Math.Cos(w0) / a0);
                _vA2[i] = (float)((1.0 - alpha) / a0);
                // Ganho que iguala a energia do ruído filtrado à da faixa da voz (ruído uniforme rms 0.577; envelope = média |x| ~ 0.83 rms)
                double enbw = (Math.PI / 2.0) * f0 / q;
                double noiseRms = 0.577 * Math.Sqrt(enbw / (_sr * 0.5));
                _vNoiseGain[i] = (float)(0.63 / noiseRms);
            }
            _vAtkCoef = 1.0f - (float)Math.Exp(-1.0 / (_sr * smoothMs * 0.001));
            _vRelCoef = 1.0f - (float)Math.Exp(-1.0 / (_sr * smoothMs * 2.5 * 0.001));
            _vBandsBuilt = bands;
            _vSmoothBuilt = smoothMs;
        }

        private float Vocode(float x)
        {
            int bands = _vBandsBuilt;
            _flip = !_flip;
            x += _flip ? 1e-15f : -1e-15f; // evita números denormais nos filtros em silêncio

            uint n = _noiseSeed;
            n ^= n << 13; n ^= n >> 17; n ^= n << 5;
            _noiseSeed = n;
            float noise = (int)n * (1.0f / 2147483648.0f);

            float sum = 0f;
            for (int i = 0; i < bands; i++)
            {
                float b0 = _vB0[i], a1 = _vA1[i], a2 = _vA2[i];

                float y = b0 * x + _anZ1[i];
                _anZ1[i] = -a1 * y + _anZ2[i];
                _anZ2[i] = -b0 * x - a2 * y;

                float a = y < 0f ? -y : y;
                float e = _vEnv[i];
                e += (a - e) * (a > e ? _vAtkCoef : _vRelCoef);
                _vEnv[i] = e;

                float s = b0 * noise + _syZ1[i];
                _syZ1[i] = -a1 * s + _syZ2[i];
                _syZ2[i] = -b0 * noise - a2 * s;

                sum += s * e * _vNoiseGain[i];
            }
            return sum;
        }

        public static float LowPassAlpha(float hz, int sampleRate)
        {
            if (hz < 200f) hz = 200f; else if (hz > 4000f) hz = 4000f;
            float dt = 1.0f / sampleRate;
            float rc = 1.0f / (2.0f * (float)Math.PI * hz);
            return dt / (rc + dt);
        }

        public static float ReleaseCoef(float ms, int sampleRate)
        {
            if (ms < 20f) ms = 20f; else if (ms > 2000f) ms = 2000f;
            return 1.0f - (float)Math.Exp(-1.0 / (sampleRate * ms * 0.001));
        }

        public static int PreDelaySamples(float ms, int sampleRate)
        {
            int n = (int)(ms * 0.001f * sampleRate);
            if (n < 0) n = 0; else if (n > PreDelayBufLen - 1) n = PreDelayBufLen - 1;
            return n;
        }

        /// <summary>Chamar uma vez por bloco de áudio, fora do laço de samples.</summary>
        public void Configure(float lpAlpha, int preDelaySamples, float duckDepth, float duckRelCoef, float tailSize, float tone)
        {
            _lpAlpha = lpAlpha;
            _preDelay = preDelaySamples < 0 ? 0 : (preDelaySamples > PreDelayBufLen - 1 ? PreDelayBufLen - 1 : preDelaySamples);
            _duckDepth = duckDepth < 0f ? 0f : (duckDepth > 1f ? 1f : duckDepth);
            _duckRelCoef = duckRelCoef;
            _convolver.SetModes(0f, true, tailSize, tone); // só cauda tardia, sem borrão de fase

            if (VocoderEnabled)
            {
                int bands = VocoderBands;
                float smooth = VocoderSmoothMs;
                if (bands != _vBandsBuilt || smooth != _vSmoothBuilt) RebuildVocoder(bands, smooth);
            }
        }

        /// <summary>
        /// Estima 0..1 se você está falando, a partir do próprio sinal (envelope + 200 ms de retenção).
        /// </summary>
        public float TrackSpeaking(float x, float threshold)
        {
            float a = x < 0f ? -x : x;
            _env += (a - _env) * (a > _env ? 0.08f : 0.002f);
            if (_env >= threshold)
            {
                _hold = 9600;
                _speak += (1.0f - _speak) * 0.05f;
            }
            else if (_hold > 0)
            {
                _hold--;
                _speak += (1.0f - _speak) * 0.02f;
            }
            else
            {
                _speak -= _speak * 0.004f;
            }
            return _speak;
        }

        /// <summary>Processa 1 sample mono; devolve a cauda estéreo 100% wet já com o ganho de duck.</summary>
        public void Process(float x, float speaking, out float outL, out float outR)
        {
            if (VocoderEnabled && _vBandsBuilt > 0) x = Vocode(x);
            _lp1 += _lpAlpha * (x - _lp1);
            _lp2 += _lpAlpha * (_lp1 - _lp2);

            _preDelayBuf[_write] = _lp2;
            int rd = _write - _preDelay;
            if (rd < 0) rd += PreDelayBufLen;
            float delayed = _preDelayBuf[rd];
            _write = (_write + 1) & (PreDelayBufLen - 1);

            _convolver.ProcessSample(delayed, out float cl, out float cr);

            _duck += (speaking - _duck) * (speaking > _duck ? 0.02f : _duckRelCoef);
            float g = 1.0f - _duckDepth * _duck;
            outL = cl * g;
            outR = cr * g;
        }

        public void Reset()
        {
            _lp1 = _lp2 = _duck = 0f;
            _write = 0;
            _env = _speak = 0f;
            _hold = 0;
            Array.Clear(_preDelayBuf, 0, PreDelayBufLen);
            Array.Clear(_anZ1, 0, MaxBands); Array.Clear(_anZ2, 0, MaxBands);
            Array.Clear(_syZ1, 0, MaxBands); Array.Clear(_syZ2, 0, MaxBands);
            Array.Clear(_vEnv, 0, MaxBands);
            _convolver.Reset();
        }
    }
}
