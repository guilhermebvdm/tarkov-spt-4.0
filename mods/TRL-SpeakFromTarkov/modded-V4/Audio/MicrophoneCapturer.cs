using UnityEngine;
using System;
using System.Threading;

namespace TRL_SpeakFromTarkov.Audio
{
    public class MicrophoneCapturer : MonoBehaviour
    {
        public Action<float[]> OnAudioDataCaptured = null!;
        
        private string? deviceName;
        private int targetSampleRate;
        private int targetFrameSize;
        
        private int actualSampleRate;
        private int captureFrameSize;
        
        private AudioClip? micClip;
        private float[] captureBuffer = null!;
        private float[] outputBuffer = null!;
        
        // Ring Buffer (Thread Safe)
        private float[] ringBuffer = null!;
        private volatile int writePos;
        private volatile int readPos;
        private volatile int availableSamples;
        private readonly object bufferLock = new object();
        
        // Thread de processamento em background (imune ao FPS do jogo)
        private Thread captureThread = null!;
        private volatile bool isThreadRunning = false;
        
        // Controle de estado
        public bool IsRecording { get; private set; }
        public string? CurrentDevice => deviceName;
        public int ActualSampleRate => actualSampleRate;
        public bool IsResampling => actualSampleRate != targetSampleRate;
        private float restartCooldown = 0f;
        private int lastMicPosition = 0;
        // AUD-04-10.1: chunks de 4.096 floats (16 KB) lidos em laço — reduz cópia FMOD de 192 KB/frame para 16 KB/frame
        private const int MicPollChunkSize = 4096;
        private float[] micPollBuffer = new float[MicPollChunkSize];

        // AUD-04-10.2: cache dos parâmetros do F12 para só alocar NoiseGateConfig quando algo mudar
        private bool _hasNoiseGateConfig = false;
        private float _lastNgThreshold;
        private float _lastNgHoldMs;
        private bool _lastUseRnNoise;
        private bool _lastAgc;
        private bool _lastLimiter;
        private bool _lastIs2D;
        private float _lastLpfCutoff;
        
        // Filtros de áudio
        private AudioFilter audioFilter = null!;
        public AudioFilter? Filter => audioFilter;
        
        public void Initialize(int sampleRate, int frameSize)
        {
            this.targetSampleRate = sampleRate;
            this.targetFrameSize = frameSize;
            this.outputBuffer = new float[targetFrameSize];
        }
        
        public bool StartCapture(string device)
        {
            if (IsRecording)
            {
                StopCapture();
            }

            // Flush de segurança: Encerra qualquer captura pendente ou travada pelo Vivox/Unity no boot
            try
            {
                if (!string.IsNullOrEmpty(device) && Microphone.IsRecording(device))
                    Microphone.End(device);
                Microphone.End(null);
            }
            catch { }

            deviceName = device;
            actualSampleRate = AudioSettings.outputSampleRate;
            
            int[] fallbackRates = new int[] { 48000, 44100, 32000, 24000, 16000, 8000 };
            
            if (!string.IsNullOrEmpty(deviceName) && !deviceName.Contains("Nenhum"))
            {
                foreach (var rate in fallbackRates)
                {
                    micClip = Microphone.Start(deviceName, true, 1, rate);
                    if (micClip != null && micClip.samples > 0 && micClip.frequency > 0) break;
                    VoIPPlugin.Log.LogWarning($"[SFT] Falha ao iniciar '{deviceName}' em {rate}Hz. Tentando próxima...");
                    micClip = null;
                }
            }
            
            if (micClip == null || micClip.frequency == 0)
            {
                VoIPPlugin.Log.LogWarning("[SFT] Tentando dispositivo PADRÃO do SO...");
                deviceName = null;
                foreach (var rate in fallbackRates)
                {
                    micClip = Microphone.Start(null, true, 1, rate);
                    if (micClip != null && micClip.samples > 0 && micClip.frequency > 0) break;
                    micClip = null;
                }
            }
            
            if (micClip == null || micClip.frequency == 0)
            {
                VoIPPlugin.Log.LogError("[SFT] Erro fatal: Unity não detectou áudio válido em nenhuma frequência.");
                return false;
            }

            captureFrameSize = (int)Math.Round(actualSampleRate * 0.040);
            captureBuffer = new float[captureFrameSize];
            
            ringBuffer = new float[Math.Max(actualSampleRate * 2, 4096)];
            writePos = 0;
            readPos = 0;
            availableSamples = 0;
            
            int initialPos = Microphone.GetPosition(deviceName);
            lastMicPosition = initialPos >= 0 ? initialPos : 0;
            
            audioFilter = new AudioFilter(targetSampleRate, targetFrameSize, VoIPPlugin.HPFCutoff.Value);
            _hasNoiseGateConfig = false;
            UpdateNoiseGateConfigIfChanged();
            
            VoIPPlugin.Log.LogInfo($"[SFT] Captura DSP iniciada. DSP={actualSampleRate}Hz. RNNoise={VoIPPlugin.UseRNNoise.Value}.");
            IsRecording = true;
            
            // Inicia a Thread em Background
            isThreadRunning = true;
            captureThread = new Thread(CaptureLoop);
            captureThread.IsBackground = true;
            captureThread.Priority = System.Threading.ThreadPriority.AboveNormal;
            captureThread.Start();
            
            return true;
        }
        
        public void StopCapture()
        {
            isThreadRunning = false;
            if (captureThread != null && captureThread.IsAlive)
            {
                captureThread.Join(500);
            }
            
            if (IsRecording)
            {
                if (Microphone.IsRecording(deviceName))
                    Microphone.End(deviceName);
            }
            // AUD-04-03.1: libera referência ao AudioClip de captura encerrado
            micClip = null;
            IsRecording = false;
            audioFilter?.Dispose();
            audioFilter = null!;
        }
        
        // O loop de extração agora roda numa Thread própria (imune aos FPS do Tarkov)
        private void CaptureLoop()
        {
            while (isThreadRunning)
            {
                bool hasFrame = false;
                
                lock (bufferLock)
                {
                    if (availableSamples >= captureFrameSize)
                    {
                        for (int i = 0; i < captureFrameSize; i++)
                        {
                            captureBuffer[i] = ringBuffer[readPos];
                            readPos = (readPos + 1) % ringBuffer.Length;
                        }
                        availableSamples -= captureFrameSize;
                        hasFrame = true;
                    }
                }
                
                if (hasFrame)
                {
                    ProcessFrame(captureBuffer);
                }
                else
                {
                    // Evita fritar a CPU enquanto aguarda os próximos samples do DSP
                    Thread.Sleep(2);
                }
            }
        }
        
        void Update()
        {
            if (!IsRecording || micClip == null) return;
            
            if (micClip.frequency == 0 || micClip.samples == 0)
            {
                VoIPPlugin.Log.LogWarning($"[SFT] Clip ficou temporariamente inválido (freq={micClip.frequency}). Reiniciando captura...");
                StopCapture();
                StartCapture(deviceName ?? string.Empty);
                return;
            }
            
            if (!Microphone.IsRecording(deviceName))
            {
                restartCooldown += Time.deltaTime;
                if (restartCooldown >= 2.0f)
                {
                    restartCooldown = 0f;
                    VoIPPlugin.Log.LogWarning("[SFT] Microphone parou. Reiniciando captura...");
                    StopCapture();
                    StartCapture(deviceName!);
                    return;
                }
            }
            else
            {
                restartCooldown = 0f;
            }
            
            // ── LEITURA DIRETA DO MICROFONE (SEM ATROPELAMENTO DE AUDIOSOURCE) ──
            PollMicrophoneData();
            
            if (audioFilter != null)
            {
                // AUD-03-05 + AUD-04-10.2: monta e troca o snapshot imutável apenas quando algum
                // parâmetro do F12 ou canal realmente mudar (zero alocação por frame em regime estável).
                UpdateNoiseGateConfigIfChanged();
            }
        }

        private void UpdateNoiseGateConfigIfChanged()
        {
            if (audioFilter == null) return;

            float ngThreshold = VoIPPlugin.NoiseGateThreshold.Value;
            float ngHoldMs = VoIPPlugin.NoiseGateHoldMs.Value;
            bool useRnNoise = VoIPPlugin.UseRNNoise.Value;
            bool agc = VoIPPlugin.EnableAGC.Value;
            bool limiter = VoIPPlugin.EnableLimiter.Value;
            bool is2D = Core.VoipController.Instance != null && Core.VoipController.Instance.CurrentChannel != 0;
            float lpfCutoff = VoIPPlugin.LPFCutoff.Value;

            if (_hasNoiseGateConfig
                && _lastNgThreshold == ngThreshold
                && _lastNgHoldMs == ngHoldMs
                && _lastUseRnNoise == useRnNoise
                && _lastAgc == agc
                && _lastLimiter == limiter
                && _lastIs2D == is2D
                && _lastLpfCutoff == lpfCutoff)
            {
                return;
            }

            _hasNoiseGateConfig = true;
            _lastNgThreshold = ngThreshold;
            _lastNgHoldMs = ngHoldMs;
            _lastUseRnNoise = useRnNoise;
            _lastAgc = agc;
            _lastLimiter = limiter;
            _lastIs2D = is2D;
            _lastLpfCutoff = lpfCutoff;

            audioFilter.UpdateConfig(new AudioFilter.NoiseGateConfig(
                ngThreshold,
                ngHoldMs / 1000f,
                useRnNoise,
                agc,
                limiter,
                is2D,
                lpfCutoff,
                targetSampleRate));
        }

        private void PollMicrophoneData()
        {
            if (micClip == null) return;

            int currentPos = Microphone.GetPosition(deviceName);
            if (currentPos < 0 || currentPos == lastMicPosition) return;

            int clipSamples = micClip.samples;
            if (clipSamples <= 0) return;

            if (currentPos > lastMicPosition)
            {
                ReadClipRangeToRingBuffer(lastMicPosition, currentPos - lastMicPosition);
            }
            else
            {
                int tailCount = clipSamples - lastMicPosition;
                if (tailCount > 0)
                {
                    ReadClipRangeToRingBuffer(lastMicPosition, tailCount);
                }
                if (currentPos > 0)
                {
                    ReadClipRangeToRingBuffer(0, currentPos);
                }
            }

            lastMicPosition = currentPos;
        }

        /// <summary>
        /// AUD-04-10.1: lê do AudioClip em blocos de até 4.096 floats (16 KB) em laço,
        /// garantindo zero perda de samples mesmo após hitches de FPS > 85ms.
        /// </summary>
        private void ReadClipRangeToRingBuffer(int startOffset, int totalCount)
        {
            if (micClip == null || totalCount <= 0) return;

            int offset = startOffset;
            int remaining = totalCount;

            while (remaining > 0)
            {
                int chunk = remaining > MicPollChunkSize ? MicPollChunkSize : remaining;
                micClip.GetData(micPollBuffer, offset);

                lock (bufferLock)
                {
                    if (ringBuffer != null)
                    {
                        int rbLen = ringBuffer.Length;
                        for (int i = 0; i < chunk; i++)
                        {
                            ringBuffer[writePos] = micPollBuffer[i];
                            writePos = (writePos + 1) % rbLen;
                        }
                        availableSamples += chunk;
                    }
                }

                offset += chunk;
                remaining -= chunk;
            }
        }
        
        private void ProcessFrame(float[] frameData)
        {
            if (actualSampleRate == targetSampleRate)
                Array.Copy(frameData, outputBuffer, targetFrameSize);
            else
                Resample(frameData, outputBuffer);
            
            audioFilter?.Apply(outputBuffer);
            
            OnAudioDataCaptured?.Invoke(outputBuffer);
        }

        private void Resample(float[] input, float[] output)
        {
            float ratio = (float)input.Length / output.Length;
            for (int i = 0; i < output.Length; i++)
            {
                float inputIndex = i * ratio;
                int index1 = (int)inputIndex;
                int index2 = Math.Min(index1 + 1, input.Length - 1);
                int index0 = Math.Max(index1 - 1, 0);
                int index3 = Math.Min(index1 + 2, input.Length - 1);
                
                float y0 = input[index0];
                float y1 = input[index1];
                float y2 = input[index2];
                float y3 = input[index3];
                
                float mu = inputIndex - index1;
                float mu2 = mu * mu;
                float a0 = -0.5f * y0 + 1.5f * y1 - 1.5f * y2 + 0.5f * y3;
                float a1 = y0 - 2.5f * y1 + 2f * y2 - 0.5f * y3;
                float a2 = -0.5f * y0 + 0.5f * y2;
                float a3 = y1;
                
                output[i] = (a0 * mu * mu2) + (a1 * mu2) + (a2 * mu) + a3;
            }
        }

        void OnDestroy()
        {
            StopCapture();
            audioFilter?.Dispose();
        }
    }
}