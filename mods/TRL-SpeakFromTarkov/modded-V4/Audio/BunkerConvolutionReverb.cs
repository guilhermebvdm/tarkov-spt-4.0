using System;

namespace TRL_SpeakFromTarkov.Audio
{
    /// <summary>
    /// Item 041 — Tentativa 2 (v1.18.7): Reverb de Convolução Estéreo por FFT Particionada (Uniformly Partitioned Overlap-Add).
    ///
    /// Substitui os filtros Comb/Allpass matemáticos por uma Resposta de Impulso (IR) estéreo realista de
    /// bunker/túnel de concreto (~0.68 s @ 48 kHz) com:
    ///   - Reflexões iniciais assimétricas (paredes/teto/chão de concreto)
    ///   - Cauda difusa densa com RT60 dependente de frequência (graves ~0.65 s, médios ~0.40 s, agudos ~0.16 s)
    ///   - Fade-in suave inicial (0–20 ms) para eliminar ataques secos/metálicos
    ///
    /// 100% Zero-GC em runtime (todos os arrays pré-alocados no construtor), bloco de 256 samples (~5.3 ms @ 48 kHz).
    /// </summary>
    public sealed class BunkerConvolutionReverb
    {
        private const int BlockSize = 256;
        private const int FftSize = 512; // 2 * BlockSize
        private const int NumBins = FftSize / 2 + 1; // 257 bins reais (0..Nyquist)
        private const int NumPartitions = 192; // 192 * 256 = 49.152 samples (~1.02 s @ 48 kHz) para suportar caudas longas

        private readonly int _sampleRate;

        // Tabelas trigonométricas pré-calculadas para FFT radix-2
        private readonly float[] _cosTable = new float[FftSize / 2];
        private readonly float[] _sinTable = new float[FftSize / 2];
        private readonly int[] _bitRev = new int[FftSize];

        // Espectro das partições do IR Full (com early reflections 11-46ms) e Late-Tail Only (fade-in 65ms, zero early taps)
        private readonly float[][] _irFullLRe = new float[NumPartitions][];
        private readonly float[][] _irFullLIm = new float[NumPartitions][];
        private readonly float[][] _irFullRRe = new float[NumPartitions][];
        private readonly float[][] _irFullRIm = new float[NumPartitions][];

        private readonly float[][] _irLateLRe = new float[NumPartitions][];
        private readonly float[][] _irLateLIm = new float[NumPartitions][];
        private readonly float[][] _irLateRRe = new float[NumPartitions][];
        private readonly float[][] _irLateRIm = new float[NumPartitions][];

        // Mod 4: Spectral Phase Smear (aleatorização de fase na FFT + suavização de ataque da magnitude)
        private const int PhaseTableSize = 1024;
        private const int PhaseTableMask = PhaseTableSize - 1;
        private readonly float[] _phaseCos = new float[PhaseTableSize];
        private readonly float[] _phaseSin = new float[PhaseTableSize];
        private readonly float[] _smoothMag = new float[NumBins];
        private uint _phaseSeed = 0x9E3779B9u;
        private volatile float _spectralSmear = 0f;
        private volatile bool _lateTailOnly = true;

        // Controles em tempo real de Tamanho da Cauda (0.25..2.50) e Tom (-1.0 grave .. +1.0 agudo)
        private volatile float _targetTailSize = 1.0f;
        private volatile float _targetTone = 0.0f;
        private float _appliedTailSize = -1f;
        private float _appliedTone = -99f;
        private readonly float[] _partGain = new float[NumPartitions];
        private int _activePartitions = NumPartitions;
        private readonly float[] _toneBinGain = new float[NumBins];

        // Histórico circular das FFTs dos blocos de entrada (FDL - Frequency Delay Line)
        private readonly float[][] _fdlRe = new float[NumPartitions][];
        private readonly float[][] _fdlIm = new float[NumPartitions][];
        private int _fdlHead = 0;

        // Buffers de trabalho (zero-alloc)
        private readonly float[] _fftRe = new float[FftSize];
        private readonly float[] _fftIm = new float[FftSize];
        private readonly float[] _accLRe = new float[FftSize];
        private readonly float[] _accLIm = new float[FftSize];
        private readonly float[] _accRRe = new float[FftSize];
        private readonly float[] _accRIm = new float[FftSize];

        private readonly float[] _inBlock = new float[BlockSize];
        private readonly float[] _outBlockL = new float[BlockSize];
        private readonly float[] _outBlockR = new float[BlockSize];
        private readonly float[] _overlapL = new float[BlockSize];
        private readonly float[] _overlapR = new float[BlockSize];
        private int _sampleCursor = 0;

        public BunkerConvolutionReverb(int sampleRate = 48000)
        {
            _sampleRate = sampleRate > 0 ? sampleRate : 48000;
            InitFftTables();

            for (int i = 0; i < PhaseTableSize; i++)
            {
                double angle = 2.0 * Math.PI * i / PhaseTableSize;
                _phaseCos[i] = (float)Math.Cos(angle);
                _phaseSin[i] = (float)Math.Sin(angle);
            }

            for (int p = 0; p < NumPartitions; p++)
            {
                _irFullLRe[p] = new float[NumBins];
                _irFullLIm[p] = new float[NumBins];
                _irFullRRe[p] = new float[NumBins];
                _irFullRIm[p] = new float[NumBins];
                _irLateLRe[p] = new float[NumBins];
                _irLateLIm[p] = new float[NumBins];
                _irLateRRe[p] = new float[NumBins];
                _irLateRIm[p] = new float[NumBins];
                _fdlRe[p] = new float[NumBins];
                _fdlIm[p] = new float[NumBins];
                _partGain[p] = 1f;
            }
            for (int k = 0; k < NumBins; k++) _toneBinGain[k] = 1f;

            BuildBunkerImpulseResponse(_sampleRate, lateTailOnly: false, _irFullLRe, _irFullLIm, _irFullRRe, _irFullRIm);
            BuildBunkerImpulseResponse(_sampleRate, lateTailOnly: true,  _irLateLRe, _irLateLIm, _irLateRRe, _irLateRIm);
            RefreshTailAndToneTables(1.0f, 0.0f);
        }

        /// <summary>
        /// Configura em tempo real (thread-safe) os Módulos 4 e 5 do laboratório anti-DAF,
        /// além do tamanho da cauda [0.25..2.50] e do tom espectral [-1.0 grave .. +1.0 agudo].
        /// </summary>
        public void SetModes(float spectralSmear, bool lateTailOnly, float tailSize = 1.0f, float tone = 0.0f)
        {
            if (spectralSmear < 0f) spectralSmear = 0f;
            else if (spectralSmear > 1f) spectralSmear = 1f;
            if (tailSize < 0.25f) tailSize = 0.25f;
            else if (tailSize > 2.50f) tailSize = 2.50f;
            if (tone < -1.0f) tone = -1.0f;
            else if (tone > 1.0f) tone = 1.0f;

            _spectralSmear = spectralSmear;
            _lateTailOnly = lateTailOnly;
            _targetTailSize = tailSize;
            _targetTone = tone;
        }

        private void RefreshTailAndToneTables(float tailSize, float tone)
        {
            if (Math.Abs(tailSize - _appliedTailSize) > 0.001f)
            {
                _appliedTailSize = tailSize;
                // O IR base tem ~1.02s com decaimento longo; ajustamos um envelope exponencial por partição
                // para encurtar (< 1.0) ou alongar (> 1.0) a cauda sem reconstruir FFT.
                // Em tailSize = 1.0 -> extraDecay ≈ 2.2 (cauda natural ~0.50s)
                // Em tailSize = 0.25 -> extraDecay ≈ 14.0 (cauda curta ~0.14s)
                // Em tailSize = 2.50 -> extraDecay = 0.0 (cauda longa cheia ~1.02s)
                float extraDecay = tailSize >= 2.45f ? 0f : Math.Max(0f, (2.50f / tailSize - 1.0f) * 1.45f);
                float blockSec = (float)BlockSize / _sampleRate;

                double sumSq = 0.0;
                int lastActive = 1;
                for (int p = 0; p < NumPartitions; p++)
                {
                    float t = p * blockSec;
                    float g = extraDecay > 0.0001f ? (float)Math.Exp(-t * extraDecay) : 1.0f;
                    _partGain[p] = g;
                    sumSq += g * g;
                    if (g > 0.004f) lastActive = p + 1;
                }

                // Compensação suave de energia para o volume percebido não despencar em caudas curtas nem estourar em longas
                float rmsComp = (float)Math.Sqrt(48.0 / Math.Max(4.0, sumSq));
                if (rmsComp > 1.45f) rmsComp = 1.45f;
                else if (rmsComp < 0.72f) rmsComp = 0.72f;
                for (int p = 0; p < lastActive; p++)
                    _partGain[p] *= rmsComp;

                _activePartitions = lastActive;
            }

            if (Math.Abs(tone - _appliedTone) > 0.001f)
            {
                _appliedTone = tone;
                _toneBinGain[0] = 0f; // DC sempre 0
                if (Math.Abs(tone) < 0.005f)
                {
                    for (int k = 1; k < NumBins; k++) _toneBinGain[k] = 1.0f;
                }
                else
                {
                    // Tilt EQ fase-linear em torno de 750 Hz:
                    // tone = -1.0 -> reforça graves (+10 dB) e atenua agudos (-15 dB)
                    // tone = +1.0 -> atenua graves (-10 dB) e reforça agudos (+15 dB)
                    double binHz = (double)_sampleRate / FftSize;
                    for (int k = 1; k < NumBins; k++)
                    {
                        double freq = k * binHz;
                        double oct = Math.Log(freq / 750.0, 2.0);
                        if (oct < -2.0) oct = -2.0;
                        else if (oct > 2.5) oct = 2.5;
                        double db = tone * 5.5 * oct;
                        _toneBinGain[k] = (float)Math.Pow(10.0, db / 20.0);
                    }
                }
            }
        }

        /// <summary>
        /// Processa 1 sample de entrada mono e devolve o par estéreo (L, R) 100% wet da convolução.
        /// Executa a FFT particionada a cada 256 samples (~5.3 ms @ 48 kHz) com zero alocações.
        /// </summary>
        public void ProcessSample(float input, out float outL, out float outR)
        {
            _inBlock[_sampleCursor] = input;
            outL = _outBlockL[_sampleCursor];
            outR = _outBlockR[_sampleCursor];

            if (++_sampleCursor >= BlockSize)
            {
                _sampleCursor = 0;
                ConvolveBlock();
            }
        }

        public void Reset()
        {
            Array.Clear(_inBlock, 0, BlockSize);
            Array.Clear(_outBlockL, 0, BlockSize);
            Array.Clear(_outBlockR, 0, BlockSize);
            Array.Clear(_overlapL, 0, BlockSize);
            Array.Clear(_overlapR, 0, BlockSize);
            Array.Clear(_smoothMag, 0, NumBins);
            for (int p = 0; p < NumPartitions; p++)
            {
                Array.Clear(_fdlRe[p], 0, NumBins);
                Array.Clear(_fdlIm[p], 0, NumBins);
            }
            _sampleCursor = 0;
            _fdlHead = 0;
        }

        private void ConvolveBlock()
        {
            RefreshTailAndToneTables(_targetTailSize, _targetTone);

            // 1. FFT do novo bloco de entrada (zero-padded para 512 pontos)
            for (int i = 0; i < BlockSize; i++)
            {
                _fftRe[i] = _inBlock[i];
                _fftIm[i] = 0f;
            }
            for (int i = BlockSize; i < FftSize; i++)
            {
                _fftRe[i] = 0f;
                _fftIm[i] = 0f;
            }
            Fft(_fftRe, _fftIm, inverse: false);

            // Salva os bins 0..256 no slot atual da FDL (aplicando Mod 4: Spectral Phase Smear se ativo)
            float[] curRe = _fdlRe[_fdlHead];
            float[] curIm = _fdlIm[_fdlHead];
            float smear = _spectralSmear;
            if (smear > 0.001f)
            {
                // Ataque suave proporcional ao smear (elimina transientes consonantais mantendo o peso)
                // ~40-65 ms de ataque (bloco = 5.3 ms -> alpha ~0.18..0.28) e release natural ~0.48
                float attackAlpha = 0.55f - 0.37f * smear;
                const float releaseAlpha = 0.48f;
                float invSmear = 1.0f - smear;
                uint seed = _phaseSeed;

                curRe[0] = 0f; // Zera DC
                curIm[0] = 0f;
                for (int k = 1; k < NumBins; k++)
                {
                    float re = _fftRe[k];
                    float im = _fftIm[k];
                    float mag = (float)Math.Sqrt(re * re + im * im);

                    float prev = _smoothMag[k];
                    float alpha = mag > prev ? attackAlpha : releaseAlpha;
                    float smMag = prev + alpha * (mag - prev);
                    _smoothMag[k] = smMag;

                    seed ^= seed << 13;
                    seed ^= seed >> 17;
                    seed ^= seed << 5;
                    int pIdx = (int)(seed & PhaseTableMask);

                    float randRe = smMag * _phaseCos[pIdx];
                    float randIm = smMag * _phaseSin[pIdx];

                    curRe[k] = (re * invSmear + randRe * smear) * _toneBinGain[k];
                    curIm[k] = (im * invSmear + randIm * smear) * _toneBinGain[k];
                }
                _phaseSeed = seed;
            }
            else
            {
                curRe[0] = 0f;
                curIm[0] = 0f;
                for (int k = 1; k < NumBins; k++)
                {
                    float tg = _toneBinGain[k];
                    curRe[k] = _fftRe[k] * tg;
                    curIm[k] = _fftIm[k] * tg;
                }
            }

            // 2. Multiplicação complexa acumulada sobre as partições ativas do IR selecionado (Full vs Late-Tail Only)
            Array.Clear(_accLRe, 0, FftSize);
            Array.Clear(_accLIm, 0, FftSize);
            Array.Clear(_accRRe, 0, FftSize);
            Array.Clear(_accRIm, 0, FftSize);

            bool useLate = _lateTailOnly;
            float[][] irLRe = useLate ? _irLateLRe : _irFullLRe;
            float[][] irLIm = useLate ? _irLateLIm : _irFullLIm;
            float[][] irRRe = useLate ? _irLateRRe : _irFullRRe;
            float[][] irRIm = useLate ? _irLateRIm : _irFullRIm;

            int activeParts = _activePartitions;
            int fdlIdx = _fdlHead;
            for (int p = 0; p < activeParts; p++)
            {
                float pg = _partGain[p];
                float[] xRe = _fdlRe[fdlIdx];
                float[] xIm = _fdlIm[fdlIdx];
                float[] hLRe = irLRe[p];
                float[] hLIm = irLIm[p];
                float[] hRRe = irRRe[p];
                float[] hRIm = irRIm[p];

                for (int k = 0; k < NumBins; k++)
                {
                    float xr = xRe[k] * pg;
                    float xi = xIm[k] * pg;
                    _accLRe[k] += xr * hLRe[k] - xi * hLIm[k];
                    _accLIm[k] += xr * hLIm[k] + xi * hLRe[k];
                    _accRRe[k] += xr * hRRe[k] - xi * hRIm[k];
                    _accRIm[k] += xr * hRIm[k] + xi * hRRe[k];
                }

                if (--fdlIdx < 0) fdlIdx = NumPartitions - 1;
            }

            if (++_fdlHead >= NumPartitions) _fdlHead = 0;

            // Simetria Hermitiana para sinal real antes da IFFT
            for (int k = 1; k < FftSize / 2; k++)
            {
                int mirror = FftSize - k;
                _accLRe[mirror] = _accLRe[k];
                _accLIm[mirror] = -_accLIm[k];
                _accRRe[mirror] = _accRRe[k];
                _accRIm[mirror] = -_accRIm[k];
            }

            // 3. IFFT L e Overlap-Add
            Fft(_accLRe, _accLIm, inverse: true);
            for (int i = 0; i < BlockSize; i++)
            {
                _outBlockL[i] = _accLRe[i] + _overlapL[i];
                _overlapL[i] = _accLRe[i + BlockSize];
            }

            // 4. IFFT R e Overlap-Add
            Fft(_accRRe, _accRIm, inverse: true);
            for (int i = 0; i < BlockSize; i++)
            {
                _outBlockR[i] = _accRRe[i] + _overlapR[i];
                _overlapR[i] = _accRRe[i + BlockSize];
            }
        }

        /// <summary>
        /// Sintetiza um Impulse Response (IR) estéreo realista de bunker/túnel de concreto (~0.51 s):
        ///   - Envelope suave de entrada (0–18 ms) sem pico seco no sample 0
        ///   - Decaimento multi-banda (graves sustentam ~0.50 s, médios ~0.34 s, agudos ~0.13 s)
        ///   - Reflexões iniciais assimétricas de paredes/teto/chão para profundidade espacial real
        /// </summary>
        private void BuildBunkerImpulseResponse(
            int sr,
            bool lateTailOnly,
            float[][] dstLRe,
            float[][] dstLIm,
            float[][] dstRRe,
            float[][] dstRIm)
        {
            int totalLen = NumPartitions * BlockSize;
            float[] irL = new float[totalLen];
            float[] irR = new float[totalLen];

            uint seedL = 0x13579BDFu;
            uint seedR = 0x2468ACE1u;

            // Estados de filtros multi-banda para moldar RT60 por frequência (concreto absorve agudos mais rápido)
            float lpLowL = 0f, lpMidL = 0f, lpHiL = 0f;
            float lpLowR = 0f, lpMidR = 0f, lpHiR = 0f;

            float alphaLow = 1f - (float)Math.Exp(-2.0 * Math.PI * 320.0 / sr);
            float alphaMid = 1f - (float)Math.Exp(-2.0 * Math.PI * 1400.0 / sr);
            float alphaHi  = 1f - (float)Math.Exp(-2.0 * Math.PI * 4200.0 / sr);

            // Mod 5: Late-Tail Only usa fade-in macio de 65 ms e zero early taps (elimina zona crítica de DAF 15-50ms)
            // Decaimento base alongado (~1.02 s) para que o slider Tail Size [0.25..2.50] tenha amplitude real
            int fadeInLen = (int)(sr * (lateTailOnly ? 0.065f : 0.018f));
            float lowDecay = lateTailOnly ? 2.4f : 2.8f;
            float midDecay = lateTailOnly ? 4.2f : 4.8f;
            float hiDecay  = lateTailOnly ? 9.5f : 11.0f;

            for (int i = 0; i < totalLen; i++)
            {
                float t = (float)i / sr;
                float fadeIn = i < fadeInLen ? (float)i / fadeInLen : 1f;
                fadeIn = fadeIn * fadeIn; // curva quadrática macia

                // Decaimento exponencial separado por banda (RT60 concreto)
                float envLow = (float)Math.Exp(-t * lowDecay) * fadeIn;
                float envMid = (float)Math.Exp(-t * midDecay) * fadeIn;
                float envHi  = (float)Math.Exp(-t * hiDecay)  * fadeIn;

                // Fade-out suave nos últimos 30 ms para evitar truncamento no fim do IR
                float rem = (float)(totalLen - 1 - i) / (sr * 0.030f);
                float fadeOut = rem < 1f ? Math.Max(0f, rem) : 1f;

                float nL = NextGaussianApprox(ref seedL);
                float nR = NextGaussianApprox(ref seedR);

                lpLowL += alphaLow * (nL - lpLowL);
                lpMidL += alphaMid * (nL - lpMidL);
                lpHiL  += alphaHi  * (nL - lpHiL);

                lpLowR += alphaLow * (nR - lpLowR);
                lpMidR += alphaMid * (nR - lpMidR);
                lpHiR  += alphaHi  * (nR - lpHiR);

                float bandLowL = lpLowL;
                float bandMidL = lpMidL - lpLowL;
                float bandHiL  = lpHiL  - lpMidL;

                float bandLowR = lpLowR;
                float bandMidR = lpMidR - lpLowR;
                float bandHiR  = lpHiR  - lpMidR;

                irL[i] = (bandLowL * envLow * 0.55f + bandMidL * envMid * 0.70f + bandHiL * envHi * 0.45f) * fadeOut;
                irR[i] = (bandLowR * envLow * 0.55f + bandMidR * envMid * 0.70f + bandHiR * envHi * 0.45f) * fadeOut;
            }

            if (!lateTailOnly)
            {
                // Early reflections discretas de paredes de concreto (apenas no modo IR Full)
                AddEarlyTap(irL, (int)(sr * 0.011f),  0.18f);
                AddEarlyTap(irR, (int)(sr * 0.013f), -0.17f);
                AddEarlyTap(irL, (int)(sr * 0.019f), -0.14f);
                AddEarlyTap(irR, (int)(sr * 0.022f),  0.15f);
                AddEarlyTap(irL, (int)(sr * 0.029f),  0.12f);
                AddEarlyTap(irR, (int)(sr * 0.033f), -0.11f);
                AddEarlyTap(irL, (int)(sr * 0.041f), -0.09f);
                AddEarlyTap(irR, (int)(sr * 0.046f),  0.09f);
            }

            // Normalização de energia (RMS) idêntica para ambos os IRs (ref: RT-02-04)
            double sumSq = 0.0;
            for (int i = 0; i < totalLen; i++)
                sumSq += irL[i] * irL[i] + irR[i] * irR[i];
            float norm = sumSq > 1e-9 ? (float)(0.85 / Math.Sqrt(sumSq * 0.5)) : 1f;
            for (int i = 0; i < totalLen; i++)
            {
                irL[i] *= norm;
                irR[i] *= norm;
            }

            // Pré-calcula a FFT de cada partição do IR
            for (int p = 0; p < NumPartitions; p++)
            {
                int baseIdx = p * BlockSize;

                // Canal L
                for (int i = 0; i < BlockSize; i++) { _fftRe[i] = irL[baseIdx + i]; _fftIm[i] = 0f; }
                for (int i = BlockSize; i < FftSize; i++) { _fftRe[i] = 0f; _fftIm[i] = 0f; }
                Fft(_fftRe, _fftIm, inverse: false);
                for (int k = 0; k < NumBins; k++) { dstLRe[p][k] = _fftRe[k]; dstLIm[p][k] = _fftIm[k]; }

                // Canal R
                for (int i = 0; i < BlockSize; i++) { _fftRe[i] = irR[baseIdx + i]; _fftIm[i] = 0f; }
                for (int i = BlockSize; i < FftSize; i++) { _fftRe[i] = 0f; _fftIm[i] = 0f; }
                Fft(_fftRe, _fftIm, inverse: false);
                for (int k = 0; k < NumBins; k++) { dstRRe[p][k] = _fftRe[k]; dstRIm[p][k] = _fftIm[k]; }
            }
        }

        private static void AddEarlyTap(float[] buf, int idx, float amp)
        {
            // Tap suavizado em 5 samples (evita clique seco, soa como parede de concreto)
            if (idx < 2 || idx + 2 >= buf.Length) return;
            buf[idx - 2] += amp * 0.15f;
            buf[idx - 1] += amp * 0.55f;
            buf[idx]     += amp * 1.00f;
            buf[idx + 1] += amp * 0.55f;
            buf[idx + 2] += amp * 0.15f;
        }

        private static float NextGaussianApprox(ref uint seed)
        {
            // Soma de 3 uniformes (Teorema do Limite Central) -> distribuição suave sem picos ásperos
            float sum = 0f;
            for (int k = 0; k < 3; k++)
            {
                seed ^= seed << 13;
                seed ^= seed >> 17;
                seed ^= seed << 5;
                sum += ((seed & 0xFFFFu) / 32768.0f) - 1.0f;
            }
            return sum * 0.577f;
        }

        private void InitFftTables()
        {
            int bits = 9; // log2(512)
            for (int i = 0; i < FftSize; i++)
            {
                int r = 0, x = i;
                for (int b = 0; b < bits; b++)
                {
                    r = (r << 1) | (x & 1);
                    x >>= 1;
                }
                _bitRev[i] = r;
            }

            for (int i = 0; i < FftSize / 2; i++)
            {
                double angle = -2.0 * Math.PI * i / FftSize;
                _cosTable[i] = (float)Math.Cos(angle);
                _sinTable[i] = (float)Math.Sin(angle);
            }
        }

        private void Fft(float[] re, float[] im, bool inverse)
        {
            for (int i = 0; i < FftSize; i++)
            {
                int j = _bitRev[i];
                if (j > i)
                {
                    float tr = re[i]; re[i] = re[j]; re[j] = tr;
                    float ti = im[i]; im[i] = im[j]; im[j] = ti;
                }
            }

            for (int size = 2; size <= FftSize; size <<= 1)
            {
                int half = size >> 1;
                int step = FftSize / size;
                for (int i = 0; i < FftSize; i += size)
                {
                    int tableIdx = 0;
                    for (int j = i; j < i + half; j++)
                    {
                        float wr = _cosTable[tableIdx];
                        float wi = inverse ? -_sinTable[tableIdx] : _sinTable[tableIdx];
                        tableIdx += step;

                        int m = j + half;
                        float tr = wr * re[m] - wi * im[m];
                        float ti = wr * im[m] + wi * re[m];

                        re[m] = re[j] - tr;
                        im[m] = im[j] - ti;
                        re[j] += tr;
                        im[j] += ti;
                    }
                }
            }

            if (inverse)
            {
                const float invN = 1.0f / FftSize;
                for (int i = 0; i < FftSize; i++)
                {
                    re[i] *= invN;
                    im[i] *= invN;
                }
            }
        }
    }
}
