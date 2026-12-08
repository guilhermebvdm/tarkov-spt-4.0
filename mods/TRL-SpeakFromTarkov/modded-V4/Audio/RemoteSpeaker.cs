using System;
using UnityEngine;
using Concentus.Structs;
using Comfort.Common;
using EFT;

namespace TRL_SpeakFromTarkov.Audio
{
    public class RemoteSpeaker : MonoBehaviour
    {
        private OpusDecoder decoder = null!;
        private AudioSource audioSource = null!;
        public float CurrentOutputLevel { get; private set; }
        public bool IsPlaying => audioSource != null && audioSource.isPlaying;
        public int PacketsEnqueued => packetsEnqueuedCount;
        public int FilterCalls => filterReadCallsCount;
        public bool IsBuffering => isBuffering;
        public int BufferAvailable => (streamBuffer != null && streamBuffer.Length > 0) ? (streamWritePos - streamReadPos + streamBuffer.Length) % streamBuffer.Length : 0;
        public int UnderrunCount { get; private set; }
        private int lastUnderrunCheckCount = -1;
        public string TargetProfileId { get; set; } = null!;
        private float lpfState = 0f;

        // ── Perfil DSP de Rádio / Walkie-Talkie (Audio Thread Safe / Zero-Alloc) ──
        private volatile bool _isRadioProfile = false;
        private volatile float _radioDistortion = 0.45f;
        private float _radioHpf1PrevIn = 0f, _radioHpf1PrevOut = 0f;
        private float _radioHpf2PrevIn = 0f, _radioHpf2PrevOut = 0f;
        private float _radioLpf1State = 0f, _radioLpf2State = 0f;
        private float _radioEnvFollower = 0f;
        private float _radioCompGain = 1f;
        private uint _radioNoiseSeed = 0x5F3759DFu;
        // Peaking Biquad ~1.35kHz @ 48kHz (ressonância metálica/plástica de alto-falante tático)
        private float _radioPeakX1 = 0f, _radioPeakX2 = 0f, _radioPeakY1 = 0f, _radioPeakY2 = 0f;
        // Decimation / sample-and-hold leve para crunch digital/analógico acoplado na voz
        private int _radioDecimCounter = 0;
        private float _radioDecimHeld = 0f;
        // Portadora de chiado Bandpass mixada diretamente na voz de rádio (Canal 3 -> outros jogadores)
        private volatile bool _radioCarrierMixEnabled = true;
        private volatile bool _remoteRadioKeyed = false;
        private volatile float _radioCarrierVolume = 0.25f;
        private volatile float _radioBpHpfAlpha = 0.941f;
        private volatile float _radioBpLpfAlpha = 0.231f;
        private float _radioBpHpfPrevIn = 0f, _radioBpHpfPrevOut = 0f;
        private float _radioBpLpf1 = 0f, _radioBpLpf2 = 0f;
        private float _radioCarrierFade = 0f;
        private float _radioCarrierDuck = 1f;
        private int _radioCrackleCountdown = 18000;
        private int _radioCrackleRemaining = 0;
        private float _radioCrackleGain = 0.08f;

        public void SetRadioCarrierMixEnabled(bool enabled)
        {
            _radioCarrierMixEnabled = enabled;
        }

        /// <summary>
        /// Sinaliza que o remetente está com o PTT do rádio pressionado no Canal 3, mantendo a estática
        /// de portadora ativa no receptor mesmo durante silêncio puro (pacotes DTX de 1-2 bytes ou buffering).
        /// </summary>
        public void SetRemoteRadioKeyed(bool keyed)
        {
            _remoteRadioKeyed = keyed;
            if (keyed && audioSource != null && !audioSource.isPlaying && audioSource.enabled && gameObject.activeInHierarchy)
            {
                audioSource.Play();
            }
        }

        public void SetRadioProfile(bool enabled)
        {
            _isRadioProfile = enabled;
            RefreshRadioDspConfig();
        }

        private void RefreshRadioDspConfig()
        {
            if (VoIPPlugin.RadioVoiceDistortion != null)
                _radioDistortion = VoIPPlugin.RadioVoiceDistortion.Value;
            if (VoIPPlugin.RadioCarrierStaticVolume != null)
                _radioCarrierVolume = VoIPPlugin.RadioCarrierStaticVolume.Value;

            int sr = sampleRate > 0 ? sampleRate : 48000;
            float lowHz = VoIPPlugin.RadioCarrierStaticLowCutHz != null ? VoIPPlugin.RadioCarrierStaticLowCutHz.Value : 480f;
            float highHz = VoIPPlugin.RadioCarrierStaticHighCutHz != null ? VoIPPlugin.RadioCarrierStaticHighCutHz.Value : 2300f;
            if (highHz < lowHz + 200f) highHz = lowHz + 200f;

            float dt = 1.0f / sr;
            float rcHpf = 1.0f / (2.0f * Mathf.PI * Mathf.Max(40f, lowHz));
            _radioBpHpfAlpha = rcHpf / (rcHpf + dt);
            float rcLpf = 1.0f / (2.0f * Mathf.PI * Mathf.Max(200f, highHz));
            _radioBpLpfAlpha = dt / (rcLpf + dt);
        }
        // Ganho de volume do mixer do HUD (0.0 = mudo, 1.0 = normal, 2.0 = dobro de amplitude)
        private float _volumeGain = 1.0f;
        // AUD-03-09: referência ao AudioClip runtime criado em Initialize(), destruído em OnDestroy.
        private AudioClip? _streamClip;

        public int GetRecentUnderruns()
        {
            int current = UnderrunCount;
            if (lastUnderrunCheckCount < 0)
            {
                lastUnderrunCheckCount = current;
                return 0;
            }
            int delta = current - lastUnderrunCheckCount;
            if (delta < 0) delta = 0;
            lastUnderrunCheckCount = current;
            return delta;
        }

        // AUD-03-12: packetQueue removido — nunca era usado (EnqueuePacket decodifica direto no
        // streamBuffer, ver comentário corrigido mais abaixo).
        private int packetsEnqueuedCount = 0;
        private int filterReadCallsCount = 0;
        private float lastSample = 0f;

        private int sampleRate;
        private int frameSize;
        private float[] opusDecodeBuffer = null!;

        private float currentDistanceTarget = 30f;
        private float smoothedDistance = 30f;
        private float _lastReanchorTry = 0f;

        // Oclusão Física Zero-GC
        private float _lastOcclusionCheckTime = 0f;
        private bool _isOccluded = false;
        private float _targetOcclusionFactor = 1.0f;
        private float _targetOcclusionAirDamping = 1.0f;
        private float _smoothedOcclusionFactor = 1.0f;
        private float _smoothedOcclusionAirDamping = 1.0f;

        // AUD-03-02: posição/direção do listener resolvidas 1x por frame em Update() (main thread).
        // OnAudioFilterRead (audio thread) só LÊ estes campos — nunca chama Camera.main/Singleton<GameWorld>.
        private Vector3 _cachedListenerPos = Vector3.zero;
        private Vector3 _cachedListenerRight = Vector3.right;
        private static readonly RaycastHit[] _occlusionHits = new RaycastHit[1];
        private static int _occlusionLayerMask = -1;

        private float[] streamBuffer = null!;
        private volatile int streamWritePos = 0;
        private volatile int streamReadPos  = 0;

        private bool isBuffering = true;
        
        // Jitter settings: initial buffering requires 150ms, recovery requires 40ms
        private int jitterInitialSamples;
        private int jitterRecoverySamples;
        private int currentJitterTarget;

        private float currentSpatialBlend = 1f;

        public void Initialize(int sampleRate, int frameSize, float spatialBlend = 1f)
        {
            this.sampleRate = sampleRate;
            this.frameSize  = frameSize;
            this.currentSpatialBlend = spatialBlend;

            int jitterMs = spatialBlend == 0f ? 100 : 150;
            if (spatialBlend > 0f && VoIPPlugin.NetworkJitterBufferMs != null)
                jitterMs = (int)VoIPPlugin.NetworkJitterBufferMs.Value;

            jitterInitialSamples = (int)(sampleRate * (jitterMs / 1000f));
            jitterRecoverySamples = (int)(sampleRate * 0.050f); // 50ms
            currentJitterTarget   = jitterInitialSamples;

            this.opusDecodeBuffer = new float[frameSize];
            this.streamBuffer     = new float[sampleRate * 3]; // 3s de buffer

            try
            {
#pragma warning disable CS0618
                decoder = new OpusDecoder(sampleRate, 1);
#pragma warning restore CS0618
            }
            catch (Exception ex)
            {
                VoIPPlugin.Log.LogError($"[SFT] RemoteSpeaker Opus erro: {ex.Message}");
            }

            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = spatialBlend;
            audioSource.spatialize    = spatialBlend > 0f;
            audioSource.dopplerLevel  = 0f;
            audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
            audioSource.minDistance = 2f;
            
            // Ignora o Mixer/Listener do Tarkov para evitar que o jogo multe o VoIP
            audioSource.ignoreListenerVolume = true;
            audioSource.ignoreListenerPause = true;
            audioSource.bypassEffects = true;
            audioSource.bypassListenerEffects = true;
            // AUD-015: bypassReverbZones bypassa o AudioReverbZone CLÁSSICO do Unity — sistema
            // diferente do AudioMixer/AudioMixerSnapshot usado pelo roteamento abaixo (ver
            // BetterAudio.cs). Não remover esta linha: não conflita com o reverb nativo.
            audioSource.bypassReverbZones = true;

            // AUD-015: roteia pro grupo de mixer nativo do jogo — reverb ambiental por sala/
            // corredor já aplicado via AudioMixerSnapshot (ref: BetterAudio.cs:24,543,1003).
            // ATENÇÃO: a linha "ignoreListenerVolume/Pause" acima foi escrita de propósito pra
            // evitar que o jogo "multe"/silencie o VoIP em certos estados — se o roteamento pelo
            // mixer nativo reintroduzir esse problema (grupo pai mutado/ducked em algum estado do
            // jogo), desative EnableNativeReverb no F12 como mitigação imediata.
            bool enableNativeReverb = VoIPPlugin.EnableNativeReverb == null || VoIPPlugin.EnableNativeReverb.Value;
            if (enableNativeReverb && Singleton<BetterAudio>.Instantiated)
            {
                audioSource.outputAudioMixerGroup = Singleton<BetterAudio>.Instance.ObservedPlayerSpeechMixer;
            }


            float maxDist = 30f;
            if (VoIPPlugin.MaxHearingDistance != null)
                maxDist = VoIPPlugin.MaxHearingDistance.Value;
                
            audioSource.maxDistance = maxDist;
            currentDistanceTarget = maxDist;
            smoothedDistance = maxDist;
            audioSource.loop          = true;
            
            var clip = AudioClip.Create("SftStream", sampleRate, 1, sampleRate, false);
            _streamClip = clip; // AUD-03-09: guardado pra ser destruído em OnDestroy
            float[] dummyData = new float[sampleRate];
            for(int i = 0; i < dummyData.Length; i++) dummyData[i] = 0.001f;
            clip.SetData(dummyData, 0);

            audioSource.clip = clip;
            audioSource.Play();
        }

        public void SetVolume(float volume)
        {
            // Armazena o ganho bruto — pode ser > 1.0 para amplificação.
            // O audioSource.volume permanece em 1.0 e o ganho extra é aplicado
            // diretamente no OnAudioFilterRead via _volumeGain.
            _volumeGain = Mathf.Clamp(volume, 0.0f, 4.0f);
            if (audioSource != null)
            {
                // Mantém o AudioSource no nível máximo; o atenuador é o _volumeGain.
                audioSource.volume = _volumeGain > 0f ? 1.0f : 0.0f;
            }
        }

        public void EnqueuePacket(byte[] opusData, float voiceLevel = 0f)
        {
            // Em rádio (Canal 3), pacotes de silêncio puro Opus DTX podem ter 1-2 bytes;
            // não descartamos para manter o stream sincronizado mesmo quando o remetente segura PTT mudo.
            if (opusData == null || opusData.Length == 0) return;
            if (!_isRadioProfile && opusData.Length <= 2) return;

            packetsEnqueuedCount++;
            float maxBase = 30f;
            if (VoIPPlugin.MaxHearingDistance != null)
                maxBase = VoIPPlugin.MaxHearingDistance.Value;
                
            // Mapeia VoiceLevel (0 a 1) para um multiplicador de distância.
            // Whisper (~0.01) -> 0.65x (20m). Normal (~0.1) -> 1.0x (30m). Grito (>0.3) -> 2.0x (60m).
            float distanceMultiplier = Mathf.Clamp((voiceLevel * 10f), 0.65f, 2.0f);
            currentDistanceTarget = maxBase * distanceMultiplier;

            // AUD-03-12: decodificação síncrona no callback do NetPacketProcessor. Roda na MAIN
            // THREAD — PollEvents() só é chamado do Update() de FikaClient/FikaServer, não existe
            // "thread de rede" separada aqui (confirmado em
            // references/fika-plugin/Fika.Core/Networking/{FikaClient,FikaServer}.cs).
            if (decoder != null && opusDecodeBuffer != null && streamBuffer != null)
            {
                try
                {
#pragma warning disable CS0618
                    int len = decoder.Decode(opusData, 0, opusData.Length, opusDecodeBuffer, 0, frameSize, false);
#pragma warning restore CS0618

                    if (len > 0)
                    {
                        int currentWritePos = streamWritePos;
                        for (int i = 0; i < len; i++)
                        {
                            streamBuffer[(currentWritePos + i) % streamBuffer.Length] = opusDecodeBuffer[i];
                        }
                        streamWritePos = (currentWritePos + len) % streamBuffer.Length;
                    }
                }
                catch (Exception decEx)
                {
                    VoIPPlugin.Log.LogWarning($"[SFT] Ignorando frame Opus corrompido/inválido ({opusData.Length} bytes): {decEx.Message}");
                }
            }
        }

        private bool isEmergency2DMode = false;

        public void SetEmergency2DMode(bool active)
        {
            if (isEmergency2DMode == active) return;
            isEmergency2DMode = active;

            if (audioSource != null)
            {
                audioSource.spatialBlend = active ? 0f : currentSpatialBlend;
                audioSource.spatialize = !active && (currentSpatialBlend > 0f);
            }
        }

        void Update()
        {
            try
            {
                // AUD-03-02: único lugar (main thread) que resolve Camera.main/Singleton<GameWorld>
                // pra oclusão E pra OnAudioFilterRead (audio thread) — antes cada um lia de novo.
                if (Camera.main != null)
                {
                    var camTransform = Camera.main.transform;
                    _cachedListenerPos = camTransform.position;
                    _cachedListenerRight = camTransform.right;
                }
                else if (Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance.MainPlayer != null)
                {
                    var mp = Singleton<GameWorld>.Instance.MainPlayer;
                    _cachedListenerPos = mp.Position + Vector3.up * 1.6f;
                    _cachedListenerRight = mp.Transform != null ? mp.Transform.Original.right : Vector3.right;
                }

                if (_isRadioProfile)
                {
                    RefreshRadioDspConfig();
                }

                if (audioSource != null)
                {
                    if (float.IsNaN(currentDistanceTarget) || float.IsInfinity(currentDistanceTarget) || currentDistanceTarget <= 0f)
                    {
                        currentDistanceTarget = 30f;
                    }

                    if (float.IsNaN(smoothedDistance) || float.IsInfinity(smoothedDistance) || smoothedDistance <= 0f)
                    {
                        smoothedDistance = currentDistanceTarget;
                    }

                    smoothedDistance = Mathf.Lerp(smoothedDistance, currentDistanceTarget, Time.deltaTime * 5f);
                    smoothedDistance = Mathf.Clamp(smoothedDistance, 1f, 150f);
                    audioSource.maxDistance = smoothedDistance;

                    // Força o Play caso o jogo tenha pausado ou o AudioSource tenha falhado no Awake
                    if (!audioSource.isPlaying && audioSource.enabled && gameObject.activeInHierarchy)
                    {
                        audioSource.Play();
                    }
                }

                // Re-ancoragem Dinâmica (APENAS em modo 3D / jogadores vivos no Canal 0):
                // Canal 2 (mortos/espectador) e Canal 3 (rádio) ficam em 2D global sem ancoragem a bonecos/cadáveres.
                if (!isEmergency2DMode && transform.parent == null && !string.IsNullOrEmpty(TargetProfileId) && Singleton<GameWorld>.Instantiated)
                {
                    if (Time.time - _lastReanchorTry >= 2.0f)
                    {
                        _lastReanchorTry = Time.time;
                        var gameWorld = Singleton<GameWorld>.Instance;
                        Player player = gameWorld.GetAlivePlayerByProfileID(TargetProfileId);
                        if (player == null && gameWorld.AllAlivePlayersList != null)
                        {
                            var allAlive = gameWorld.AllAlivePlayersList;
                            for (int i = 0; i < allAlive.Count; i++)
                            {
                                var p = allAlive[i];
                                if (p != null && (p.ProfileId == TargetProfileId || (p.Profile != null && p.Profile.Id == TargetProfileId)))
                                {
                                    player = p;
                                    break;
                                }
                            }
                        }

                        if (player != null)
                        {
                            Transform targetBone = player.PlayerBones != null && player.PlayerBones.Head != null
                                ? player.PlayerBones.Head.Original
                                : player.Transform.Original;
                            transform.SetParent(targetBone, false);
                            transform.localPosition = targetBone == player.Transform.Original ? Vector3.up * 1.6f : Vector3.zero;
                        }
                    }
                }

                // ── OCLUSÃO FÍSICA POR GEOMETRIA & PORTAS (200ms = 5Hz Zero-GC) ──
                if (Time.time - _lastOcclusionCheckTime >= 0.20f)
                {
                    _lastOcclusionCheckTime = Time.time;
                    bool occlusionEnabled = VoIPPlugin.EnableOcclusion == null || VoIPPlugin.EnableOcclusion.Value;

                    if (occlusionEnabled && currentSpatialBlend > 0f && !isEmergency2DMode)
                    {
                        if (_occlusionLayerMask == -1)
                        {
                            try
                            {
                                // AUD-03-03: DoorLayer é índice de layer cru (LayerMaskClass.cs:82,125), não
                                // bitmask — precisa do shift "1 <<". InteractiveMask já vem deslocado
                                // (LayerMaskClass.cs:58,132), diferente de InteractiveLayer (índice cru).
                                _occlusionLayerMask = LayerMaskClass.HighPolyWithTerrainMask
                                    | (1 << LayerMaskClass.DoorLayer)
                                    | LayerMaskClass.InteractiveMask;
                            }
                            catch
                            {
                                _occlusionLayerMask = LayerMask.GetMask("HighPolyWithRaycast", "Terrain", "LowPoly", "Interactive", "Doors", "Default");
                            }
                        }

                        Vector3 targetHeadPos = transform.position;
                        Vector3 listenerPos = _cachedListenerPos; // era Camera.main.transform.position lido de novo aqui

                        if (listenerPos != Vector3.zero && Vector3.Distance(listenerPos, targetHeadPos) > 1.2f)
                        {
                            _isOccluded = Physics.Linecast(listenerPos, targetHeadPos, out RaycastHit hit, _occlusionLayerMask, QueryTriggerInteraction.Ignore);
                        }
                        else
                        {
                            _isOccluded = false;
                        }
                    }
                    else
                    {
                        _isOccluded = false;
                    }

                    _targetOcclusionFactor = _isOccluded ? 0.50f : 1.0f;
                    _targetOcclusionAirDamping = _isOccluded ? 0.25f : 1.0f;
                }
            }
            catch (Exception ex)
            {
                VoIPPlugin.Log.LogError($"[SFT] Erro no Update de RemoteSpeaker: {ex.Message}");
            }
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            filterReadCallsCount++;
            int wPos = streamWritePos;
            int rPos = streamReadPos;
            int available = (wPos - rPos + streamBuffer.Length) % streamBuffer.Length;

            // FIX: Clock Drift (Overrun Prevention)
            // Se o relógio do Sender for levemente mais rápido que o do Receiver,
            // o buffer vai encher lentamente ao longo de minutos.
            // Para evitar delay absurdo ou estouro de buffer, nós dropamos pacotes velhos.
            int maxAllowedDelay = jitterInitialSamples * 2; // Pelo menos 2x o Jitter inicial
            if (available > maxAllowedDelay)
            {
                // Avança o ponteiro de leitura para manter apenas o equivalente ao Jitter Inicial
                rPos = (wPos - jitterInitialSamples + streamBuffer.Length) % streamBuffer.Length;
                available = jitterInitialSamples;
            }

            if (isBuffering)
            {
                if (available >= currentJitterTarget)
                    isBuffering = false;
            }
            else
            {
                if (available == 0)
                {
                    isBuffering = true;
                    // Switch to recovery target for future underruns to minimize gap
                    currentJitterTarget = jitterRecoverySamples;
                }
            }

            bool shouldPlay = !isBuffering;

            // ATENUAÇÃO 3D DE PROXIMIDADE E ABSORÇÃO ATMOSFÉRICA DO AR
            float distanceAttenuation = 1.0f;
            float airDampingAlpha = 1.0f; // 1.0 = Brilho total de perto, <0.4 = Agudos abafados pelo ar
            // AUD-03-02: OnAudioFilterRead roda na audio thread do Unity — Camera.main/Singleton<GameWorld>
            // não são seguros de chamar aqui. _cachedListenerPos já foi resolvido no Update() (main thread).
            Vector3 listenerPos = currentSpatialBlend > 0f ? _cachedListenerPos : Vector3.zero;

            if (currentSpatialBlend > 0f)
            {
                if (listenerPos != Vector3.zero)
                {
                    float dist = Vector3.Distance(listenerPos, transform.position);
                    float minD = audioSource != null ? audioSource.minDistance : 1.5f;
                    float maxD = currentDistanceTarget; // Distância máxima configurável (ex: 30m)

                    if (dist <= minD)
                    {
                        distanceAttenuation = 1.0f;
                        airDampingAlpha = 1.0f;
                    }
                    else if (dist >= maxD)
                    {
                        distanceAttenuation = 0.0f; // Silêncio absoluto se estiver a mais de 30m (ex: 600m)!
                        airDampingAlpha = 0.15f;
                    }
                    else
                    {
                        // 1. Curva Acústica Suave (-3dB por dobra de distância em escala humana):
                        // 1.5m -> 100% | 5m -> ~85% | 10m -> ~68% | 20m -> ~38% | 30m -> 0%
                        float normD = (dist - minD) / (maxD - minD);
                        distanceAttenuation = Mathf.Pow(1.0f - normD, 1.2f);

                        // 2. Absorção Atmosférica do Ar Nítida (preserva o brilho e agudos a média distância):
                        airDampingAlpha = Mathf.Lerp(1.0f, 0.60f, normD);
                    }
                }
            }

            // ── INTERPOLAÇÃO DA OCLUSÃO FÍSICA POR PAREDES & PORTAS ──
            _smoothedOcclusionFactor = Mathf.Lerp(_smoothedOcclusionFactor, _targetOcclusionFactor, 0.05f);
            _smoothedOcclusionAirDamping = Mathf.Lerp(_smoothedOcclusionAirDamping, _targetOcclusionAirDamping, 0.05f);

            distanceAttenuation *= _smoothedOcclusionFactor;
            airDampingAlpha *= _smoothedOcclusionAirDamping;

            // _volumeGain: 0.0 = mudo, 1.0 = normal, 2.0 = +6dB (dobro de amplitude)
            float volumeMult = _volumeGain;
            if (float.IsNaN(distanceAttenuation) || float.IsInfinity(distanceAttenuation)) distanceAttenuation = 1.0f;
            if (float.IsNaN(volumeMult) || float.IsInfinity(volumeMult)) volumeMult = 1.0f;

            float finalAttenuation = distanceAttenuation * volumeMult;

            // ── CÁLCULO DE PANNING 3D ESTÉREO (DIREÇÃO ESQUERDA / DIREITA) ──
            float panLeftGain = 1.0f;
            float panRightGain = 1.0f;

            if (currentSpatialBlend > 0f && listenerPos != Vector3.zero)
            {
                // AUD-03-02: idem acima — leitura pura de campo, zero chamada de API Unity nesta thread.
                Vector3 listenerRight = _cachedListenerRight;

                Vector3 dirToSpeaker = transform.position - listenerPos;
                dirToSpeaker.y = 0; // Panning horizontal plano XZ
                if (dirToSpeaker.sqrMagnitude > 0.01f)
                {
                    dirToSpeaker.Normalize();
                    float pan = Vector3.Dot(dirToSpeaker, listenerRight); // -1.0 (Esquerda) até +1.0 (Direita)
                    pan = Mathf.Clamp(pan, -1.0f, 1.0f);

                    // Lei de Panning Potência Constante (-3dB Pan Law):
                    float angle = (pan + 1.0f) * Mathf.PI * 0.25f; // [0, PI/2]
                    panLeftGain  = Mathf.Cos(angle);
                    panRightGain = Mathf.Sin(angle);
                }
            }

            if (float.IsNaN(panLeftGain) || float.IsInfinity(panLeftGain)) panLeftGain = 1.0f;
            if (float.IsNaN(panRightGain) || float.IsInfinity(panRightGain)) panRightGain = 1.0f;

            for (int i = 0; i < data.Length; i += channels)
            {
                if (shouldPlay && rPos != wPos)
                {
                    lastSample = streamBuffer[rPos];
                    rPos = (rPos + 1) % streamBuffer.Length;
                }
                else
                {
                    if (shouldPlay && rPos == wPos) UnderrunCount++;
                    // Decay suave (fade-out de 1ms) para evitar o estalo de descontinuidade DC (chiado)
                    lastSample *= 0.95f;
                }

                float targetSample = lastSample * finalAttenuation;
                if (targetSample > 0.98f) targetSample = 0.98f;
                else if (targetSample < -0.98f) targetSample = -0.98f;

                float outSample;
                if (_isRadioProfile)
                {
                    // Cadeia DSP de Walkie-Talkie padrão da indústria (FMOD/Wwise, zero-alloc, pré-volume PA-02-02):
                    // 1. Bandpass estreito (~380Hz - 2.8kHz) -> 2. Compressor rápido (5:1) ->
                    // 3. Pico ressonante 1.35kHz (alto-falante pequeno) -> 4. Decimation + Overdrive assimétrico na voz ->
                    // 5. Granulação/modulação acoplada à fala (zero ruído solto de fundo) -> 6. Ganho pós-DSP (RadioVolume)
                    float rawVoice = lastSample;
                    if (rawVoice > 0.98f) rawVoice = 0.98f;
                    else if (rawVoice < -0.98f) rawVoice = -0.98f;

                    // 1. Bandpass 2-estágios (~380Hz - 2.8kHz @ 48kHz)
                    float hpf1 = 0.950f * (_radioHpf1PrevOut + rawVoice - _radioHpf1PrevIn);
                    _radioHpf1PrevIn = rawVoice;
                    _radioHpf1PrevOut = hpf1;

                    float hpf2 = 0.950f * (_radioHpf2PrevOut + hpf1 - _radioHpf2PrevIn);
                    _radioHpf2PrevIn = hpf1;
                    _radioHpf2PrevOut = hpf2;

                    _radioLpf1State = _radioLpf1State + 0.28f * (hpf2 - _radioLpf1State);
                    _radioLpf2State = _radioLpf2State + 0.30f * (_radioLpf1State - _radioLpf2State);
                    float bandVoice = _radioLpf2State;

                    // 2. Compressor dinâmico rápido (~5:1, threshold 0.08): achata sussurro e grito no mesmo nível denso
                    float absV = bandVoice >= 0f ? bandVoice : -bandVoice;
                    _radioEnvFollower = absV > _radioEnvFollower
                        ? (_radioEnvFollower + 0.06f * (absV - _radioEnvFollower))
                        : (_radioEnvFollower + 0.0025f * (absV - _radioEnvFollower));

                    float targetGain = 1.65f;
                    if (_radioEnvFollower > 0.08f)
                    {
                        float over = _radioEnvFollower / 0.08f;
                        // Redução ~5:1 mantendo presença forte
                        targetGain = 1.65f / (1f + (over - 1f) * 0.80f);
                    }
                    _radioCompGain += 0.03f * (targetGain - _radioCompGain);
                    float compressed = bandVoice * _radioCompGain;

                    // 3. Peaking EQ Biquad em ~1.35kHz (Q=2.2, +6.5dB @ 48kHz): timbre metálico/enlatado de rádio portátil
                    const float b0 = 1.0574f, b1 = -1.8946f, b2 = 0.8673f;
                    const float a1 = -1.8946f, a2 = 0.9247f;
                    float res = b0 * compressed + b1 * _radioPeakX1 + b2 * _radioPeakX2
                                - a1 * _radioPeakY1 - a2 * _radioPeakY2;
                    _radioPeakX2 = _radioPeakX1;
                    _radioPeakX1 = compressed;
                    _radioPeakY2 = _radioPeakY1;
                    _radioPeakY1 = res;

                    // 4. Lo-Fi Decimation (sample-and-hold escalado com dist: 1x em 0% -> até 4x/~12kHz em 100%)
                    float dist = _radioDistortion;
                    int decimStep = 1 + (int)(dist * 3.0f);
                    if (++_radioDecimCounter >= decimStep)
                    {
                        _radioDecimCounter = 0;
                        _radioDecimHeld = res;
                    }
                    float lofi = res + (_radioDecimHeld - res) * (0.35f + dist * 0.65f);

                    // 5. Overdrive + Hard/Soft Clipping assimétrico na própria voz + granulação multiplicativa na fala
                    float drive = 1.6f + (dist * dist * 12.5f) + (dist * 3.0f);
                    float driven = lofi * drive;
                    float absD = driven >= 0f ? driven : -driven;
                    float shaped = driven / (1.0f + absD * (0.50f + dist * 1.0f));
                    if (dist > 0.25f)
                    {
                        float clipCeil = 0.82f - (dist - 0.25f) * 0.48f; // até ~0.46 em 100% (rasgado real nas sílabas)
                        if (shaped > clipCeil) shaped = clipCeil + (shaped - clipCeil) * 0.10f;
                        else if (shaped < -clipCeil) shaped = -clipCeil + (shaped + clipCeil) * 0.10f;
                    }

                    // Noise gate + granulação RF modulada APENAS pela própria voz (sem ruído de fundo solto)
                    if (_radioEnvFollower > 0.010f && dist > 0.01f)
                    {
                        uint x = _radioNoiseSeed;
                        x ^= x << 13;
                        x ^= x >> 17;
                        x ^= x << 5;
                        _radioNoiseSeed = x;
                        float white = ((x & 0xFFFFu) / 32768.0f) - 1.0f;
                        // Modulação multiplicativa (AM/FM grit) acoplada à amplitude instantânea da fala
                        shaped += white * shaped * (dist * 0.75f);
                    }
                    else if (_radioEnvFollower < 0.004f)
                    {
                        // Expander suave nas pausas (silêncio limpo entre frases)
                        shaped *= (_radioEnvFollower / 0.004f);
                    }

                    // 6. Chiado de portadora Bandpass mixado na voz recebida (Canal 3 -> outros jogadores)
                    // Ativo sempre que _remoteRadioKeyed == true (mesmo em silêncio puro sem falar nada)
                    // ou enquanto shouldPlay == true, com Sidechain Ducking dinâmico sobre a voz real do remetente.
                    float carrierMix = 0f;
                    float targetCarrierFade = (_radioCarrierMixEnabled && (_remoteRadioKeyed || shouldPlay)) ? 1f : 0f;
                    _radioCarrierFade += (targetCarrierFade - _radioCarrierFade) * 0.0018f; // ~12ms @ 48kHz
                    float cVol = _radioCarrierVolume;
                    if (_radioCarrierFade > 0.0005f && cVol > 0.001f)
                    {
                        uint nx = _radioNoiseSeed;
                        nx ^= nx << 13;
                        nx ^= nx >> 17;
                        nx ^= nx << 5;
                        _radioNoiseSeed = nx;
                        float whiteN = ((nx & 0xFFFFu) / 32768.0f) - 1.0f;

                        float hpfN = _radioBpHpfAlpha * (_radioBpHpfPrevOut + whiteN - _radioBpHpfPrevIn);
                        _radioBpHpfPrevIn = whiteN;
                        _radioBpHpfPrevOut = hpfN;
                        _radioBpLpf1 += _radioBpLpfAlpha * (hpfN - _radioBpLpf1);
                        _radioBpLpf2 += _radioBpLpfAlpha * (_radioBpLpf1 - _radioBpLpf2);
                        float bandNoise = _radioBpLpf2;

                        float targetDuck = _radioEnvFollower > 0.015f ? 0.50f : 1.0f;
                        _radioCarrierDuck += (targetDuck - _radioCarrierDuck) * 0.0008f;

                        float floorN = bandNoise * 0.14f;
                        float crackleN = 0f;
                        if (_radioCrackleRemaining > 0)
                        {
                            _radioCrackleRemaining--;
                            crackleN = bandNoise * _radioCrackleGain;
                        }
                        else if (--_radioCrackleCountdown <= 0)
                        {
                            _radioCrackleRemaining = 320 + (int)(nx % 640u);
                            _radioCrackleCountdown = 14000 + (int)((nx >> 8) % 38000u);
                            _radioCrackleGain = 0.06f + (((nx >> 16) & 0xFFu) / 255f) * 0.09f;
                        }

                        carrierMix = (floorN + crackleN) * cVol * _radioCarrierFade * _radioCarrierDuck;
                    }

                    // 7. Ganho pós-DSP (RadioVolume * PlayerVolume) + clamp final de segurança
                    float radioOut = (shaped * 1.20f + carrierMix) * finalAttenuation;
                    if (radioOut > 0.98f) radioOut = 0.98f;
                    else if (radioOut < -0.98f) radioOut = -0.98f;
                    outSample = radioOut;
                }
                else
                {
                    // Aplica o filtro de absorção do ar (Single-Pole Low-Pass Filter ultraleve)
                    lpfState = lpfState + airDampingAlpha * (targetSample - lpfState);
                    outSample = lpfState;
                }

                if (channels >= 2)
                {
                    data[i + 0] = outSample * panLeftGain;  // Orelha Esquerda
                    data[i + 1] = outSample * panRightGain; // Orelha Direita
                    for (int c = 2; c < channels; c++)
                        data[i + c] = outSample;
                }
                else
                {
                    data[i] = outSample;
                }
            }

            streamReadPos = rPos;
            
            float sum = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                sum += data[i] * data[i];
            }
            CurrentOutputLevel = Mathf.Sqrt(sum / data.Length);
        }

        void OnDestroy()
        {
            decoder = null!;
            if (_streamClip != null) // AUD-03-09: sem isso, o AudioClip runtime nunca é liberado
            {
                Destroy(_streamClip);
                _streamClip = null;
            }
        }
    }
}