using System;
using UnityEngine;
using Concentus.Structs;
using Comfort.Common;
using EFT;
using Audio.SpatialSystem;

namespace TRL_SpeakFromTarkov.Audio
{
    public class RemoteSpeaker : MonoBehaviour
    {
        private OpusDecoder decoder = null!;
        private AudioSource audioSource = null!;
        public float CurrentOutputLevel { get; private set; }
        // AUD-04-11.3: só calcula RMS de saída quando explicitamente habilitado (echoSpeaker para Debug HUD)
        public bool MeasureOutputLevel { get; set; } = false;
        // Item 040: permite que o Eco Local (2D) receba o reverb dinâmico do ambiente quando o jogador está em raid
        public bool AllowIndoorReverbIn2D { get; set; } = false;
        // Caminho de teste "Unity": quando true, reproduz APENAS a cauda de reverb do ambiente (wet-only, sem a voz seca),
        // usado pelo selfReverbSpeaker. A cadeia é a mesma do motor WASAPI (SelfVoiceTailChain) para o A/B comparar igual.
        private bool _wetOnlyReverb = false;
        private SelfVoiceTailChain? _wetChain;
        private volatile float _wetLpfAlpha = 0.105f;
        private volatile int _wetPreDelay = 2400;
        private volatile float _wetDuckDepth = 0.8f;
        private volatile float _wetDuckRelCoef = 0.0007f;
        private volatile float _wetTailSize = 1.0f;
        private volatile float _wetTone = 0.0f;
        private volatile float _wetSpeakThreshold = 0.008f;
        public bool WetOnlyReverb
        {
            get => _wetOnlyReverb;
            set
            {
                _wetOnlyReverb = value;
                if (value && _wetChain == null)
                    _wetChain = new SelfVoiceTailChain(sampleRate > 0 ? sampleRate : 48000);
            }
        }
        public bool HasActiveIndoorReverb => _reverbTargetWet > 0.0005f;

        // ── Item 040: Reverb Dinâmico por Sala Nativa (SpatialAudioSystem / Zero-GC Audio Thread) ──
        private volatile float _reverbTargetWet = 0f;
        private volatile float _reverbTargetDecay = 0.65f;
        private volatile float _reverbTargetDamp = 0.30f;
        private float _reverbSmoothedWet = 0f;
        private float[] _combBuf0 = null!, _combBuf1 = null!, _combBuf2 = null!, _combBuf3 = null!;
        private int _combIdx0, _combIdx1, _combIdx2, _combIdx3;
        private float _combFilt0, _combFilt1, _combFilt2, _combFilt3;
        private float[] _apBuf0 = null!, _apBuf1 = null!;
        private int _apIdx0, _apIdx1;
        private bool _reverbBuffersReady = false;
        public bool IsPlaying => audioSource != null && audioSource.isPlaying;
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

        private float _lastRadioLowHz = -1f;
        private float _lastRadioHighHz = -1f;
        private int _lastRadioSampleRate = -1;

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

            // Só recalcula coeficientes IIR quando frequência de corte ou sampleRate mudarem
            if (sr == _lastRadioSampleRate && lowHz == _lastRadioLowHz && highHz == _lastRadioHighHz)
                return;

            _lastRadioSampleRate = sr;
            _lastRadioLowHz = lowHz;
            _lastRadioHighHz = highHz;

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

        // AUD-03-12: packetQueue removido — nunca era usado (EnqueuePacket decodifica direto no
        // streamBuffer, ver comentário corrigido mais abaixo).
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

        // AUD-03-02 + AUD-04-11.1: posição/direção do listener e posição do speaker resolvidas 1x por frame
        // em Update() (main thread). OnAudioFilterRead (audio thread) só LÊ estes campos — nunca chama Unity API.
        private Vector3 _cachedListenerPos = Vector3.zero;
        private Vector3 _cachedListenerRight = Vector3.right;
        private Vector3 _cachedSpeakerPos = Vector3.zero;
        private const float DefaultMinDistance = 2.0f;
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

        public void Initialize(int sampleRate, int frameSize, float spatialBlend = 1f, int customJitterMs = -1)
        {
            this.sampleRate = sampleRate;
            this.frameSize  = frameSize;
            this.currentSpatialBlend = spatialBlend;

            int jitterMs = customJitterMs >= 0 ? customJitterMs : (spatialBlend == 0f ? 100 : 150);
            if (customJitterMs < 0 && spatialBlend > 0f && VoIPPlugin.NetworkJitterBufferMs != null)
                jitterMs = (int)VoIPPlugin.NetworkJitterBufferMs.Value;

            jitterInitialSamples = (int)(sampleRate * (jitterMs / 1000f));
            jitterRecoverySamples = (int)(sampleRate * (customJitterMs >= 0 ? Mathf.Min(customJitterMs, 25) / 1000f : 0.050f));
            currentJitterTarget   = jitterInitialSamples;
            if (jitterInitialSamples == 0) isBuffering = false;

            this.opusDecodeBuffer = new float[frameSize];
            this.streamBuffer     = new float[sampleRate * 3]; // 3s de buffer

            // Item 040: pré-aloca buffers do reverb Schroeder compacto (4 Comb + 2 Allpass, zero-GC em runtime)
            // Tempos curtos (18.5ms–29ms) para colar o reverb imediatamente na voz sem atraso perceptível.
            float srScale = sampleRate / 48000f;
            _combBuf0 = new float[Mathf.Max(64, (int)(887  * srScale))];
            _combBuf1 = new float[Mathf.Max(64, (int)(1061 * srScale))];
            _combBuf2 = new float[Mathf.Max(64, (int)(1223 * srScale))];
            _combBuf3 = new float[Mathf.Max(64, (int)(1399 * srScale))];
            _apBuf0   = new float[Mathf.Max(32, (int)(149  * srScale))];
            _apBuf1   = new float[Mathf.Max(32, (int)(331  * srScale))];
            _reverbBuffersReady = true;

            try
            {
#pragma warning disable CS0618
                decoder = new OpusDecoder(sampleRate, 1);
#pragma warning restore CS0618
            }
            catch (Exception ex)
            {
                VoIPPlugin.Log.LogError($"[SFT] RemoteSpeaker Opus erro (sampleRate={sampleRate}): {ex.Message}");
            }

            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = spatialBlend;
            audioSource.spatialize    = spatialBlend > 0f;
            audioSource.dopplerLevel  = 0f;
            audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
            audioSource.minDistance = DefaultMinDistance;
            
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

        /// <summary>
        /// Escreve PCM cru diretamente no ring buffer circular (thread-safe, zero-alloc, sem Opus decode
        /// e sem passar pela main thread). Usado pelo selfReverbSpeaker (caminho de teste Unity).
        /// </summary>
        public void EnqueuePcmDirect(float[] pcmSamples, int count)
        {
            if (pcmSamples == null || count <= 0 || streamBuffer == null) return;

            int wPos = streamWritePos;
            int len = streamBuffer.Length;
            int n = count < pcmSamples.Length ? count : pcmSamples.Length;
            for (int i = 0; i < n; i++)
            {
                streamBuffer[wPos] = pcmSamples[i];
                wPos++;
                if (wPos >= len) wPos = 0;
            }
            streamWritePos = wPos;
        }

        public void EnqueuePacket(byte[] opusData, float voiceLevel = 0f)
        {
            // Em rádio (Canal 3), pacotes de silêncio puro Opus DTX podem ter 1-2 bytes;
            // não descartamos para manter o stream sincronizado mesmo quando o remetente segura PTT mudo.
            if (opusData == null || opusData.Length == 0) return;
            if (!_isRadioProfile && opusData.Length <= 2) return;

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

        // AUD-04-01: volatile pois é escrito na main thread (SetEmergency2DMode) e lido na audio thread (OnAudioFilterRead).
        private volatile bool isEmergency2DMode = false;
        // Item 031: controle de espacialização 3D e bypass de oclusão para o R-12 (Nível 1: próprio corpo; Nível 2: terceiros)
        private volatile bool _bypassOcclusion = false;
        private volatile float _customMinDistance = -1f;
        private volatile float _customMaxDistance = -1f;

        public void SetEmergency2DMode(bool active)
        {
            if (isEmergency2DMode == active && _customMaxDistance < 0f && !_bypassOcclusion) return;
            isEmergency2DMode = active;
            _bypassOcclusion = false;
            _customMinDistance = -1f;
            _customMaxDistance = -1f;

            if (audioSource != null)
            {
                audioSource.spatialBlend = active ? 0f : currentSpatialBlend;
                audioSource.spatialize = !active && (currentSpatialBlend > 0f);
                audioSource.minDistance = DefaultMinDistance;
            }
        }

        /// <summary>
        /// Item 031 (Nível 1 + Nível 2): configura o speaker do Canal 3 em 3D espacial (ancorado no
        /// próprio R-12 sem auto-oclusão, ou no R-12 de um aliado próximo com oclusão e curto alcance)
        /// ou em 2D (espectador morto / toggle F12 desligado).
        /// </summary>
        public void SetRadioSpatialProfile(bool spatial3D, bool bypassOcclusion, float minDist = 0.5f, float maxDist = 7.0f)
        {
            if (!spatial3D)
            {
                isEmergency2DMode = true;
                _bypassOcclusion = true;
                _customMinDistance = -1f;
                _customMaxDistance = -1f;
                if (audioSource != null)
                {
                    audioSource.spatialBlend = 0f;
                    audioSource.spatialize = false;
                }
                return;
            }

            isEmergency2DMode = false;
            _bypassOcclusion = bypassOcclusion;
            _customMinDistance = minDist;
            _customMaxDistance = maxDist;
            if (audioSource != null)
            {
                audioSource.spatialBlend = 0.85f;
                audioSource.spatialize = true;
                audioSource.minDistance = minDist;
                audioSource.maxDistance = maxDist;
            }
        }

        void Update()
        {
            try
            {
                // AUD-03-02 + AUD-04-11.1: único lugar (main thread) que resolve transform.position e
                // Camera.main/Singleton<GameWorld> pra oclusão E pra OnAudioFilterRead (audio thread).
                _cachedSpeakerPos = transform.position;
                var mainCam = Camera.main;
                if (mainCam != null)
                {
                    var camTransform = mainCam.transform;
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

                // Re-ancoragem Dinâmica (APENAS em modo 3D de proximidade / Canal 0 — nunca no rádio):
                // Canal 2 (mortos/espectador) fica em 2D e Canal 3 (rádio) é ancorado pelo SftNetwork no aparelho/cintura.
                if (!isEmergency2DMode && !_isRadioProfile && transform.parent == null && !string.IsNullOrEmpty(TargetProfileId) && Singleton<GameWorld>.Instantiated)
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

                    if (occlusionEnabled && currentSpatialBlend > 0f && !isEmergency2DMode && !_bypassOcclusion)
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

                    // Item 040: atualiza perfil de reverb dinâmico via SpatialAudioSystem nativo (O(1), zero raycasts)
                    UpdateDynamicIndoorReverb();
                }
            }
            catch (Exception ex)
            {
                VoIPPlugin.Log.LogError($"[SFT] Erro no Update de RemoteSpeaker: {ex.Message}");
            }
        }

        // Item 040 + 041 + 042: proteção anti-sobreposição de áreas de reverb + blend de proximidade (5.5m)
        // + filtros manuais por nome de sala (Excluded / Forced) + snapshot de debug para overlay em raid.
        private const float ProximityBlendRadius = 5.5f;
        private const float PortalBlendRadius = 4.0f;

        /// <summary>
        /// Vazamento 0..1 do reverb da sala vizinha até o jogador, pelo melhor portal da conexão:
        /// smoothstep da distância até o portal x abertura (1 - PortalClosureLevel; 0 = aberto, ~1 = fechado).
        /// </summary>
        private static float ComputePortalLeak(SpatialAudioRoom.RoomConnection? conn, Vector3 listenerPos, out string info)
        {
            info = string.Empty;
            var portals = conn?.connectingPortals;
            if (portals == null) return 0f;

            float best = 0f;
            for (int p = 0; p < portals.Length; p++)
            {
                BaseSpatialAudioPortal? portal = portals[p];
                if (portal == null) continue;

                float openness = 1.0f - portal.PortalClosureLevel;
                if (openness <= 0.02f) continue;
                if (openness > 1f) openness = 1f;

                Vector3 pos = portal.portalCollider != null
                    ? portal.portalCollider.bounds.ClosestPoint(listenerPos)
                    : portal.transform.position;
                float dist = Vector3.Distance(listenerPos, pos);
                if (dist >= PortalBlendRadius) continue;

                float t = 1.0f - (dist / PortalBlendRadius);
                float leak = t * t * (3.0f - 2.0f * t) * openness;
                if (leak > best)
                {
                    best = leak;
                    info = $" via {portal.portalType} '{portal.portalName}' ({dist:F1}m, aberto {openness * 100f:F0}%)";
                }
            }
            return best;
        }
        private static float _cachedRoomWet = 0f;
        private static float _cachedRoomDecay = 0.60f;
        private static float _cachedRoomDamp = 0.30f;
        private static float _lastRoomQueryTime = -10f;

        // Cache zero-GC das listas de filtros de nome do F12 (só re-parseia quando o texto muda)
        private static string _lastExcludedRaw = string.Empty;
        private static string[] _excludedTokens = Array.Empty<string>();
        private static string _lastForcedRaw = string.Empty;
        private static string[] _forcedTokens = Array.Empty<string>();

        public struct ReverbRoomDebugInfo
        {
            public bool Valid;
            public string RoomName;
            public string RoomType;
            public float RoomSize;
            public bool IsOutdoor;
            public float BsgReverbSend;
            public float FinalWet;
            public float FinalDecay;
            public string Status;
            public string BlendNeighborName;
        }

        public static ReverbRoomDebugInfo LastRoomDebugInfo { get; private set; }

        private static void SyncRoomNameFilters()
        {
            string excl = VoIPPlugin.ReverbExcludedRoomNames != null ? (VoIPPlugin.ReverbExcludedRoomNames.Value ?? string.Empty) : string.Empty;
            if (!string.Equals(excl, _lastExcludedRaw, StringComparison.Ordinal))
            {
                _lastExcludedRaw = excl;
                _excludedTokens = ParseCsvTokens(excl);
            }

            string forc = VoIPPlugin.ReverbForcedRoomNames != null ? (VoIPPlugin.ReverbForcedRoomNames.Value ?? string.Empty) : string.Empty;
            if (!string.Equals(forc, _lastForcedRaw, StringComparison.Ordinal))
            {
                _lastForcedRaw = forc;
                _forcedTokens = ParseCsvTokens(forc);
            }
        }

        private static string[] ParseCsvTokens(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return Array.Empty<string>();
            string[] parts = raw.Split(',');
            var list = new System.Collections.Generic.List<string>(parts.Length);
            for (int i = 0; i < parts.Length; i++)
            {
                string trimmed = parts[i].Trim();
                if (trimmed.Length > 0) list.Add(trimmed);
            }
            return list.Count > 0 ? list.ToArray() : Array.Empty<string>();
        }

        private static bool MatchesAnyToken(string? roomName, string[] tokens)
        {
            if (string.IsNullOrEmpty(roomName) || tokens.Length == 0) return false;
            for (int i = 0; i < tokens.Length; i++)
            {
                if (roomName!.IndexOf(tokens[i], StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// true enquanto o jogador controla o personagem em primeira pessoa no hideout (botão "Entrar").
        /// Fica false na visão isométrica. Atualizado pelo patch HideoutCameraController.SetActiveState.
        /// </summary>
        public static volatile bool HideoutFirstPerson;

        /// <summary>
        /// true somente dentro do Hideout (HideoutGameWorld), em primeira pessoa. No menu o GameWorld não existe, então retorna false.
        /// O Hideout não tem salas do SpatialAudioSystem, então recebe um perfil fixo de bunker (v1.27.0).
        /// </summary>
        public static bool IsInHideoutReverbZone
        {
            get
            {
                if (VoIPPlugin.EnableHideoutReverb == null || !VoIPPlugin.EnableHideoutReverb.Value) return false;
                if (!HideoutFirstPerson) return false;
                return Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance is HideoutGameWorld;
            }
        }

        private static void ComputeRoomReverbProfile(ISpatialAudioRoom room, float intensity, out float wet, out float decay, out float damp, out string statusTag, bool hideoutProfile = false)
        {
            wet = 0f;
            decay = 0.55f;
            damp = 0.30f;
            statusTag = "NO ROOM";

            if (!hideoutProfile && (room == null || !room.IsValid))
                return;

            string? roomName = hideoutProfile ? "Hideout" : room.Name;

            // Prioridade 1: Blacklist manual por nome vence sempre (mesmo em bunker/escadaria)
            if (MatchesAnyToken(roomName, _excludedTokens))
            {
                statusTag = "EXCLUDED";
                return;
            }

            // Prioridade 2: Whitelist manual por nome (força ativação mesmo em sala pequena/outdoor)
            bool isForced = MatchesAnyToken(roomName, _forcedTokens);

            if (!hideoutProfile && !isForced && room.IsOutdoor)
            {
                statusTag = "DRY (OUTDOOR)";
                return;
            }

            EAudioRoomTypeMask type = hideoutProfile ? EAudioRoomTypeMask.IndoorBasement : room.Type;
            float roomSize = hideoutProfile ? 0f : room.RoomSize;

            float baseWet = 0f;
            float baseDecay = 0.58f;
            float baseDamp = 0.32f;

            // Item 043: regra estrita — ativa APENAS em IndoorBasement, IndoorIsolated (por Type ou Name)
            // ou em qualquer outro ambiente indoor somente quando RoomSize > 5000. O restante fica seco.
            bool isBasement = (type & EAudioRoomTypeMask.IndoorBasement) != 0
                || (!string.IsNullOrEmpty(roomName) && roomName!.IndexOf("IndoorBasement", StringComparison.OrdinalIgnoreCase) >= 0);
            bool isIsolated = (type & EAudioRoomTypeMask.IndoorIsolated) != 0
                || (!string.IsNullOrEmpty(roomName) && roomName!.IndexOf("IndoorIsolated", StringComparison.OrdinalIgnoreCase) >= 0);

            if (isBasement)
            {
                baseWet = 0.40f;
                baseDecay = 0.72f;
                baseDamp = 0.28f;
            }
            else if (isIsolated)
            {
                baseWet = 0.34f;
                baseDecay = 0.66f;
                baseDamp = 0.28f;
            }
            else if (roomSize > 5000f)
            {
                baseWet = 0.28f;
                baseDecay = 0.64f;
                baseDamp = 0.30f;
            }

            if (isForced && baseWet < 0.28f)
            {
                baseWet = 0.28f;
                baseDecay = 0.62f;
                baseDamp = 0.30f;
            }

            if (baseWet <= 0f)
            {
                statusTag = "DRY (SMALL/TYPE)";
                return;
            }

            float sizeNorm = roomSize > 0f ? Mathf.Clamp01(roomSize / 400f) : 0.45f;
            float sizeWetScale = roomSize > 0f ? Mathf.Clamp(roomSize / 250f, 0.60f, 1.25f) : 1.0f;
            float bsgSendScale = 1.0f;
            if (!hideoutProfile && room.RoomAmbientData != null && room.RoomAmbientData.ReverbSendVolume > 0.01f)
            {
                bsgSendScale = Mathf.Lerp(0.75f, 1.0f, Mathf.Clamp01(room.RoomAmbientData.ReverbSendVolume));
            }

            wet = Mathf.Clamp(baseWet * sizeWetScale * bsgSendScale * intensity, 0f, 0.68f);

            // Escala decay (tamanho da cauda) e damp (tom grave/agudo) para o Schroeder de amigos 3D / R-12
            float tailSize = VoIPPlugin.DynamicReverbTailSize != null ? Mathf.Clamp(VoIPPlugin.DynamicReverbTailSize.Value, 0.25f, 2.50f) : 1.0f;
            float tone = VoIPPlugin.DynamicReverbTone != null ? Mathf.Clamp(VoIPPlugin.DynamicReverbTone.Value, -1.0f, 1.0f) : 0.0f;

            float rawDecay = Mathf.Clamp(baseDecay * Mathf.Lerp(0.88f, 1.06f, sizeNorm), 0.35f, 0.78f);
            if (tailSize < 1.0f)
                decay = Mathf.Lerp(0.22f, rawDecay, (tailSize - 0.25f) / 0.75f);
            else
                decay = Mathf.Lerp(rawDecay, 0.90f, (tailSize - 1.0f) / 1.50f);
            decay = Mathf.Clamp(decay, 0.20f, 0.91f);

            // tone < 0 => mais grave/escuro (damp alto absorve agudos); tone > 0 => mais agudo/brilhante (damp baixo)
            float rawDamp = Mathf.Clamp(baseDamp, 0.15f, 0.65f);
            if (tone < 0f)
                damp = Mathf.Lerp(rawDamp, 0.78f, -tone);
            else
                damp = Mathf.Lerp(rawDamp, 0.05f, tone);

            statusTag = isForced ? "FORCED" : "ACTIVE";
        }

        /// <summary>
        /// Atualiza o snapshot de debug da sala atual mesmo quando o reverb dinâmico estiver desligado
        /// ou nenhum speaker estiver ativo (chamado pelo VoipHUD apenas quando o overlay está ligado).
        /// </summary>
        public static void RefreshRoomDebugSnapshot()
        {
            QueryCurrentRoomReverb(out _, out _, out _, isRadio: false);
        }

        /// <summary>
        /// Consulta única e centralizada da sala acústica nativa do EFT (SpatialAudioSystem.ListenerCurrentRoom)
        /// com blend suave por proximidade (até 5.5m das salas vizinhas conectadas via roomConnections)
        /// e prioridade estrita do perfil mais intenso (Mathf.Max — sempre 1 único reverb ativo, zero empilhamento).
        /// Compartilhada entre RemoteSpeaker (rede) e WasapiSelfReverbEngine (local).
        /// </summary>
        public static void QueryCurrentRoomReverb(out float wet, out float decay, out float damp, bool isRadio = false)
        {
            bool enabled = VoIPPlugin.EnableDynamicIndoorReverb == null || VoIPPlugin.EnableDynamicIndoorReverb.Value;
            float intensity = VoIPPlugin.DynamicIndoorReverbIntensity != null ? VoIPPlugin.DynamicIndoorReverbIntensity.Value : 1.0f;

            bool inHideout = IsInHideoutReverbZone;
            if (!inHideout && (!SpatialAudioSystem.Initialized || !MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated))
            {
                _cachedRoomWet = 0f;
                wet = 0f;
                decay = 0.55f;
                damp = 0.30f;
                LastRoomDebugInfo = new ReverbRoomDebugInfo { Valid = false, Status = "OFFLINE / MENU" };
                return;
            }

            // Cache de janela (0.10s) para que todos os speakers (local WASAPI + amigos na rede)
            // recebam exatamente o mesmo perfil único sem divergir nem recomputar por speaker.
            float now = Time.unscaledTime;
            if (now - _lastRoomQueryTime >= 0.10f)
            {
                _lastRoomQueryTime = now;
                SyncRoomNameFilters();

                SpatialAudioSystem? sys = MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated ? MonoBehaviourSingleton<SpatialAudioSystem>.Instance : null;
                ISpatialAudioRoom? room = inHideout ? null : sys?.ListenerCurrentRoom;

                float effectiveIntensity = (enabled && intensity > 0.001f) ? intensity : 0f;

                // 1. Calcula o perfil da sala atual (0 se for área aberta, quarto pequeno ou excluída)
                ComputeRoomReverbProfile(room!, effectiveIntensity > 0f ? effectiveIntensity : 1.0f, out float bestWet, out float bestDecay, out float bestDamp, out string statusTag, hideoutProfile: inHideout);
                if (inHideout && bestWet > 0f) statusTag = "HIDEOUT";
                if (effectiveIntensity <= 0f)
                {
                    bestWet = 0f;
                    statusTag = "REVERB OFF";
                }

                string blendNeighbor = string.Empty;

                // 2. Blend por proximidade nas salas vizinhas conectadas (roomConnections, zero raycast):
                //    se o jogador estiver próximo (<= 5.5m) da entrada de um bunker/túnel/escadaria conectado,
                //    aplica fade suave e troca apenas se o candidato vizinho for MAIS INTENSO (nunca soma).
                //    Respeita blacklist da sala atual: se a sala atual foi explicitamente EXCLUDED, não faz blend.
                if (effectiveIntensity > 0f && statusTag != "EXCLUDED" && room is SpatialAudioRoom concreteRoom && concreteRoom.roomConnections != null && concreteRoom.roomConnections.Count > 0)
                {
                    Vector3 listenerPos = Vector3.zero;
                    bool hasPos = false;
                    if (sys?.Transform_0 != null)
                    {
                        listenerPos = sys.Transform_0.position;
                        hasPos = true;
                    }
                    else if (Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance.MainPlayer != null)
                    {
                        listenerPos = Singleton<GameWorld>.Instance.MainPlayer.Position;
                        hasPos = true;
                    }

                    if (hasPos)
                    {
                        var connections = concreteRoom.roomConnections;
                        for (int i = 0; i < connections.Count; i++)
                        {
                            SpatialAudioRoom? neighbor = connections[i]?.connectedRoom;
                            if (neighbor == null || !neighbor.IsValid)
                                continue;

                            ComputeRoomReverbProfile(neighbor, effectiveIntensity, out float nWet, out float nDecay, out float nDamp, out _);
                            if (nWet <= bestWet)
                                continue;

                            float prox;
                            string viaPortal = string.Empty;
                            bool portalsOnly = VoIPPlugin.ReverbBlendPortalsOnly == null || VoIPPlugin.ReverbBlendPortalsOnly.Value;
                            if (portalsOnly)
                            {
                                // v1.24.0: o reverb só "vaza" por portas, janelas e aberturas ligadas às duas salas (dado do EFT),
                                // com peso pela distância até o portal e por quão aberto ele está. Parede sem portal não vaza.
                                prox = ComputePortalLeak(connections[i], listenerPos, out viaPortal);
                                if (prox <= 0.001f)
                                    continue;
                            }
                            else
                            {
                                Vector3 closest = neighbor.Bounds.ClosestPoint(listenerPos);
                                float dist = Vector3.Distance(listenerPos, closest);
                                if (dist >= ProximityBlendRadius)
                                    continue;

                                // Smoothstep suave: 0% a 5.5m -> 100% na entrada da zona reverberante
                                float t = 1.0f - (dist / ProximityBlendRadius);
                                prox = t * t * (3.0f - 2.0f * t);
                            }
                            float candidateWet = nWet * prox;

                            if (candidateWet > bestWet)
                            {
                                bestWet = candidateWet;
                                bestDecay = nDecay;
                                bestDamp = nDamp;
                                blendNeighbor = (neighbor.Name ?? string.Empty) + viaPortal;
                                statusTag = "BLEND";
                            }
                        }
                    }
                }

                _cachedRoomWet = bestWet;
                _cachedRoomDecay = bestDecay;
                _cachedRoomDamp = bestDamp;

                if (VoIPPlugin.ShowReverbRoomDebugOverlay != null && VoIPPlugin.ShowReverbRoomDebugOverlay.Value)
                {
                    LastRoomDebugInfo = new ReverbRoomDebugInfo
                    {
                        Valid = inHideout || (room != null && room.IsValid),
                        RoomName = room != null && !string.IsNullOrEmpty(room.Name) ? room.Name : "(sem nome)",
                        RoomType = room != null ? room.Type.ToString() : "None",
                        RoomSize = room != null ? room.RoomSize : 0f,
                        IsOutdoor = room != null && room.IsOutdoor,
                        BsgReverbSend = room?.RoomAmbientData != null ? room.RoomAmbientData.ReverbSendVolume : 0f,
                        FinalWet = bestWet,
                        FinalDecay = bestDecay,
                        Status = statusTag,
                        BlendNeighborName = blendNeighbor
                    };
                }
            }

            if (!enabled || intensity <= 0.001f)
            {
                wet = 0f;
                decay = 0.55f;
                damp = 0.30f;
                return;
            }

            float radioScale = isRadio ? 0.65f : 1.0f;
            wet = _cachedRoomWet * radioScale;
            decay = _cachedRoomDecay;
            damp = _cachedRoomDamp;
        }

        private void UpdateDynamicIndoorReverb()
        {
            bool eligibleChannel = (!isEmergency2DMode && currentSpatialBlend > 0f) || AllowIndoorReverbIn2D;
            if (!eligibleChannel)
            {
                _reverbTargetWet = 0f;
                return;
            }

            // Item 043: só zera o Schroeder dos convidados quando o GameWorldReverbFilter PROVOU processar áudio
            // (recebeu sinal e gerou cauda nos últimos 20 s). Antes bastava a config estar ligada, e se o filtro
            // não recebia o áudio da Unity os convidados ficavam sem reverb nenhum (v1.24.0).
            if (!WetOnlyReverb && GameWorldReverbFilter.IsEffectivelyActive && GameWorldReverbFilter.IsProvenProcessing)
            {
                _reverbTargetWet = 0f;
                return;
            }

            QueryCurrentRoomReverb(out float wet, out float decay, out float damp, _isRadioProfile);
            _reverbTargetWet = wet;
            _reverbTargetDecay = decay;
            _reverbTargetDamp = damp;

            if (WetOnlyReverb)
            {
                SelfVoiceTailChain.PublishVocoderSettings();
                int sr = sampleRate > 0 ? sampleRate : 48000;
                _wetLpfAlpha = SelfVoiceTailChain.LowPassAlpha(VoIPPlugin.SelfVoiceReverbLowPassHz != null ? VoIPPlugin.SelfVoiceReverbLowPassHz.Value : 1200f, sr);
                _wetPreDelay = SelfVoiceTailChain.PreDelaySamples(VoIPPlugin.SelfVoiceTailPreDelayMs != null ? VoIPPlugin.SelfVoiceTailPreDelayMs.Value : 50f, sr);
                _wetDuckDepth = VoIPPlugin.SelfVoiceTailDuckDepth != null ? Mathf.Clamp01(VoIPPlugin.SelfVoiceTailDuckDepth.Value) : 0.8f;
                _wetDuckRelCoef = SelfVoiceTailChain.ReleaseCoef(VoIPPlugin.SelfVoiceTailReleaseMs != null ? VoIPPlugin.SelfVoiceTailReleaseMs.Value : 300f, sr);
                _wetTailSize = VoIPPlugin.DynamicReverbTailSize != null ? Mathf.Clamp(VoIPPlugin.DynamicReverbTailSize.Value, 0.25f, 2.50f) : 1.0f;
                _wetTone = VoIPPlugin.DynamicReverbTone != null ? Mathf.Clamp(VoIPPlugin.DynamicReverbTone.Value, -1.0f, 1.0f) : 0.0f;
                _wetSpeakThreshold = VoIPPlugin.VADThreshold != null ? Mathf.Clamp(VoIPPlugin.VADThreshold.Value, 0.001f, 0.25f) : 0.008f;
            }
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            int wPos = streamWritePos;
            int rPos = streamReadPos;
            int available = (wPos - rPos + streamBuffer.Length) % streamBuffer.Length;

            // FIX: Clock Drift (Overrun Prevention)
            // Se o relógio do Sender for levemente mais rápido que o do Receiver,
            // o buffer vai encher lentamente ao longo de minutos.
            // Para evitar delay absurdo ou estouro de buffer, nós dropamos pacotes velhos.
            int minAllowedDelay = frameSize * 4;
            int maxAllowedDelay = jitterInitialSamples * 2;
            if (maxAllowedDelay < minAllowedDelay) maxAllowedDelay = minAllowedDelay;
            if (available > maxAllowedDelay)
            {
                int keepSamples = jitterInitialSamples > 0 ? jitterInitialSamples : frameSize;
                rPos = (wPos - keepSamples + streamBuffer.Length) % streamBuffer.Length;
                available = keepSamples;
            }

            if (isBuffering)
            {
                if (available >= currentJitterTarget && available > 0)
                    isBuffering = false;
            }
            else
            {
                if (available == 0)
                {
                    if (jitterRecoverySamples > 0)
                    {
                        isBuffering = true;
                        currentJitterTarget = jitterRecoverySamples;
                    }
                }
            }

            bool shouldPlay = !isBuffering && available > 0;

            // ATENUAÇÃO 3D DE PROXIMIDADE E ABSORÇÃO ATMOSFÉRICA DO AR
            float distanceAttenuation = 1.0f;
            float airDampingAlpha = 1.0f; // 1.0 = Brilho total de perto, <0.4 = Agudos abafados pelo ar
            // AUD-04-01 + AUD-04-11.1: canais em modo 2D (Rádio Ch 3, Mortos/Espectador Ch 2, Menu)
            // nunca aplicam atenuação por distância nem panning 3D; além disso, leitura 100% cacheada (zero Unity API).
            bool is3D = !isEmergency2DMode && currentSpatialBlend > 0f;
            Vector3 listenerPos = is3D ? _cachedListenerPos : Vector3.zero;
            Vector3 speakerPos = _cachedSpeakerPos;

            if (is3D)
            {
                if (listenerPos != Vector3.zero)
                {
                    float dist = Vector3.Distance(listenerPos, speakerPos);
                    float minD = _customMinDistance > 0f ? _customMinDistance : DefaultMinDistance;
                    float maxD = _customMaxDistance > 0f ? _customMaxDistance : currentDistanceTarget; // Distância máxima configurável (ex: 30m ou 7m no rádio)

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

            if (is3D && listenerPos != Vector3.zero)
            {
                // AUD-03-02 + AUD-04-11.1: leitura pura de campos cacheados, zero chamada de API Unity nesta thread.
                Vector3 listenerRight = _cachedListenerRight;

                Vector3 dirToSpeaker = speakerPos - listenerPos;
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

            // AUD-04-11.2: hoisting das constantes de rádio para fora do loop de samples (~1024 iterações)
            bool isRadioProfile = _isRadioProfile;
            float radioDist = _radioDistortion;
            int radioDecimStep = 1 + (int)(radioDist * 3.0f);
            float radioLofiMix = 0.35f + radioDist * 0.65f;
            float radioDrive = 1.6f + (radioDist * radioDist * 12.5f) + (radioDist * 3.0f);
            float radioShapedDenom = 0.50f + radioDist * 1.0f;
            bool radioHasHighClip = radioDist > 0.25f;
            float radioClipCeil = 0.82f - (radioDist - 0.25f) * 0.48f;
            float radioGritMult = radioDist * 0.75f;
            float radioTargetCarrierFade = (_remoteRadioKeyed || shouldPlay) ? 1f : 0f;
            float radioCarrierVol = _radioCarrierVolume;
            float radioBpHpfAlpha = _radioBpHpfAlpha;
            float radioBpLpfAlpha = _radioBpLpfAlpha;

            SelfVoiceTailChain? wetChain = WetOnlyReverb ? _wetChain : null;
            float wetSpeakTh = _wetSpeakThreshold;
            if (wetChain != null)
                wetChain.Configure(_wetLpfAlpha, _wetPreDelay, _wetDuckDepth, _wetDuckRelCoef, _wetTailSize, _wetTone);

            for (int i = 0; i < data.Length; i += channels)
            {
                if (shouldPlay && rPos != wPos)
                {
                    lastSample = streamBuffer[rPos];
                    rPos = (rPos + 1) % streamBuffer.Length;
                }
                else
                {
                    // Decay suave (fade-out de 1ms) para evitar o estalo de descontinuidade DC (chiado)
                    lastSample *= 0.95f;
                }

                float outSample;
                if (isRadioProfile)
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
                    if (++_radioDecimCounter >= radioDecimStep)
                    {
                        _radioDecimCounter = 0;
                        _radioDecimHeld = res;
                    }
                    float lofi = res + (_radioDecimHeld - res) * radioLofiMix;

                    // 5. Overdrive + Hard/Soft Clipping assimétrico na própria voz + granulação multiplicativa na fala
                    float driven = lofi * radioDrive;
                    float absD = driven >= 0f ? driven : -driven;
                    float shaped = driven / (1.0f + absD * radioShapedDenom);
                    if (radioHasHighClip)
                    {
                        if (shaped > radioClipCeil) shaped = radioClipCeil + (shaped - radioClipCeil) * 0.10f;
                        else if (shaped < -radioClipCeil) shaped = -radioClipCeil + (shaped + radioClipCeil) * 0.10f;
                    }

                    // Noise gate + granulação RF modulada APENAS pela própria voz (sem ruído de fundo solto)
                    if (_radioEnvFollower > 0.010f && radioDist > 0.01f)
                    {
                        uint x = _radioNoiseSeed;
                        x ^= x << 13;
                        x ^= x >> 17;
                        x ^= x << 5;
                        _radioNoiseSeed = x;
                        float white = ((x & 0xFFFFu) / 32768.0f) - 1.0f;
                        // Modulação multiplicativa (AM/FM grit) acoplada à amplitude instantânea da fala
                        shaped += white * shaped * radioGritMult;
                    }
                    else if (_radioEnvFollower < 0.004f)
                    {
                        // Expander suave nas pausas (silêncio limpo entre frases)
                        shaped *= (_radioEnvFollower / 0.004f);
                    }

                    // 6. Chiado de portadora Bandpass mixado na voz recebida (Canal 3 -> outros jogadores)
                    float carrierMix = 0f;
                    _radioCarrierFade += (radioTargetCarrierFade - _radioCarrierFade) * 0.0018f; // ~12ms @ 48kHz
                    if (_radioCarrierFade > 0.0005f && radioCarrierVol > 0.001f)
                    {
                        uint nx = _radioNoiseSeed;
                        nx ^= nx << 13;
                        nx ^= nx >> 17;
                        nx ^= nx << 5;
                        _radioNoiseSeed = nx;
                        float whiteN = ((nx & 0xFFFFu) / 32768.0f) - 1.0f;

                        float hpfN = radioBpHpfAlpha * (_radioBpHpfPrevOut + whiteN - _radioBpHpfPrevIn);
                        _radioBpHpfPrevIn = whiteN;
                        _radioBpHpfPrevOut = hpfN;
                        _radioBpLpf1 += radioBpLpfAlpha * (hpfN - _radioBpLpf1);
                        _radioBpLpf2 += radioBpLpfAlpha * (_radioBpLpf1 - _radioBpLpf2);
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

                        carrierMix = (floorN + crackleN) * radioCarrierVol * _radioCarrierFade * _radioCarrierDuck;
                    }

                    // 7. Ganho pós-DSP normalizado (v1.14.3): compensa o empilhamento de ganho do compressor/EQ/overdrive
                    // mantendo a mesma proporção voz/portadora para que RadioVolume = 1.0 seja confortável sem estourar.
                    float radioOut = (shaped * 0.25f + carrierMix * 0.22f) * finalAttenuation;
                    if (radioOut > 0.98f) radioOut = 0.98f;
                    else if (radioOut < -0.98f) radioOut = -0.98f;
                    outSample = radioOut;
                }
                else
                {
                    float targetSample = lastSample * finalAttenuation;
                    if (targetSample > 0.98f) targetSample = 0.98f;
                    else if (targetSample < -0.98f) targetSample = -0.98f;

                    // Aplica o filtro de absorção do ar (Single-Pole Low-Pass Filter ultraleve)
                    lpfState = lpfState + airDampingAlpha * (targetSample - lpfState);
                    outSample = lpfState;
                }

                // Item 040: Reverb dinâmico de bunker/subsolo/concreto (Schroeder 4 Comb + 2 Allpass, zero-GC)
                // Bypass com custo 0 em área aberta, quartos pequenos, menu ou Canal 2 espectador.
                if (_reverbBuffersReady)
                {
                    float targetWet = _reverbTargetWet;
                    if (targetWet > 0.0005f || _reverbSmoothedWet > 0.0005f)
                    {
                        _reverbSmoothedWet += (targetWet - _reverbSmoothedWet) * 0.00018f;

                        if (wetChain != null)
                        {
                            // Mesma cadeia do motor WASAPI, sobre o PCM direto pós-RNNoise (caminho Unity)
                            float speaking = wetChain.TrackSpeaking(outSample, wetSpeakTh);
                            wetChain.Process(outSample, speaking, out float convL, out float convR);
                            float convMono = (convL + convR) * 0.5f * _reverbSmoothedWet * 1.15f;
                            if (convMono > 0.98f) convMono = 0.98f;
                            else if (convMono < -0.98f) convMono = -0.98f;
                            outSample = convMono;
                        }
                        else
                        {
                            float decay = _reverbTargetDecay;
                            float damp1 = _reverbTargetDamp;
                            float damp2 = 1.0f - damp1;
                            float revIn = outSample * 0.25f;

                            // 4 Comb filters paralelos com LPF de damping (voz 3D de amigos e rádio R-12)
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

                            // 2 Allpass filters em série para difusão natural das reflexões
                            float ap0Out = _apBuf0[_apIdx0];
                            float ap0Val = ap0Out - combSum;
                            _apBuf0[_apIdx0] = combSum + ap0Out * 0.5f;
                            if (++_apIdx0 >= _apBuf0.Length) _apIdx0 = 0;

                            float ap1Out = _apBuf1[_apIdx1];
                            float ap1Val = ap1Out - ap0Val;
                            _apBuf1[_apIdx1] = ap0Val + ap1Out * 0.5f;
                            if (++_apIdx1 >= _apBuf1.Length) _apIdx1 = 0;

                            float mixed = outSample + ap1Val * _reverbSmoothedWet;
                            if (mixed > 0.98f) mixed = 0.98f;
                            else if (mixed < -0.98f) mixed = -0.98f;
                            outSample = mixed;
                        }
                    }
                    else
                    {
                        if (_reverbSmoothedWet > 0f)
                        {
                            _reverbSmoothedWet = 0f;
                            wetChain?.Reset();
                        }
                        if (wetChain != null) outSample = 0f;
                    }
                }
                else if (wetChain != null)
                {
                    outSample = 0f;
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
            
            if (MeasureOutputLevel)
            {
                float sum = 0f;
                for (int i = 0; i < data.Length; i++)
                {
                    sum += data[i] * data[i];
                }
                CurrentOutputLevel = Mathf.Sqrt(sum / data.Length);
            }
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