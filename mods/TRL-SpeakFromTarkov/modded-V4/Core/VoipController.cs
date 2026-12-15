using BepInEx.Configuration;
using UnityEngine;
using TRL_SpeakFromTarkov.Audio;
using TRL_SpeakFromTarkov.Network;
using TRL_SpeakFromTarkov.Radio;
using TRL_SpeakFromTarkov.UI;
using System;
using System.Collections.Concurrent;
using Comfort.Common;
using EFT.UI;

namespace TRL_SpeakFromTarkov.Core
{
    public class VoipController : MonoBehaviour
    {
        public static VoipController Instance { get; private set; } = null!;
        
        public MicrophoneCapturer capturer { get; private set; } = null!;
        public VoipProcessor processor { get; private set; } = null!;
        public RemoteSpeaker echoSpeaker { get; private set; } = null!;
        // Item 040: speaker 100% local (wet-only) fallback para ouvir a cauda de reverb da própria voz em bunkers/subsolos
        // Item 041: motor WASAPI Shared Mode ultra-baixa latência (~20ms) exclusivo para o self-reverb local
        public RemoteSpeaker selfReverbSpeaker { get; private set; } = null!;
        private WasapiSelfReverbEngine? wasapiSelfReverb;
        private float _lastWasapiSyncTime = 0f;
        // Item 043: filtro de convolução anexado ao BetterAudio.AudioListener para aplicar o mesmo reverb em passos/tiros
        private GameWorldReverbFilter? _gameWorldReverbFilter;
        public BotVoiceBridge botVoiceBridge { get; private set; } = null!;
        private SftNetwork network = null!;
        private VoipHUD hud = null!;
        public InRaidVoipHUD inRaidHud { get; private set; } = null!;
        public WalkieTalkieHandController? radioHandController { get; private set; }
        public RadioSquelchPlayer? radioSquelch { get; private set; }
        private bool _wasRadioTxHeld = false;
        private bool _isRadioToggledInHand = false;
        private bool _pendingStowAfterRaise = false; // Item 038: fila de stow se 2º toque veio durante o saque
        private bool _capsWasDown = false;
        private bool _capsHoldTriggered = false;
        private float _capsPressStartTime = 0f;
        private const float RadioTapMaxDurationSec = 0.25f;
        private ConcurrentQueue<Action> mainThreadActions = new ConcurrentQueue<Action>();

        // AUD-03-11: guard one-shot pro poll de início de captura em Update() — substitui o
        // Postfix de EFT.Player.Init (removido, ver GameSessionPatcher.cs). Resetado em
        // ResetVoipCaptureStartedFlag() (chamado por GameWorldDisposePatch no fim da raid).
        private bool _voipCaptureStarted = false;

        public byte CurrentChannel { get; private set; } = 1;
        public MenuVoipHUD menuHud { get; private set; } = null!;

        public void SetCurrentChannel(byte channelId)
        {
            CurrentChannel = channelId;
            VoIPPlugin.Log.LogInfo($"[SFT] Canal de áudio alterado para: {channelId}");
        }
        
        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
            
            int sampleRate = VoIPPlugin.EffectiveSampleRate;
            if (sampleRate != VoIPPlugin.SampleRate.Value)
                VoIPPlugin.Log.LogWarning($"[SFT] 'Sample Rate' = {VoIPPlugin.SampleRate.Value} no .cfg não é aceito pelo Opus; usando 48000.");
            int frameSize = VoIPPlugin.FrameSize;
            
            bool isHeadless = Fika.Core.Main.Utils.FikaBackendUtils.IsHeadless;
            
            network = gameObject.AddComponent<SftNetwork>();
            network.Initialize(sampleRate, frameSize);

            // BotVoiceBridge não utiliza gráficos, UI nem microfone (apenas Physics.Linecast,
            // BotEventHandler e BotOwner). No servidor Headless, ele é o host autoritativo dos
            // bots e precisa existir para processar SftBotVoicePowerPacket enviados pelos clientes.
            botVoiceBridge = gameObject.AddComponent<BotVoiceBridge>();
            
            if (isHeadless)
            {
                VoIPPlugin.Log.LogInfo("[SFT] Servidor Headless detectado. Inicializando apenas SftNetwork + BotVoiceBridge (sem áudio local ou HUD).");
                return;
            }
            
            var capturerGo = new GameObject("SftMicrophoneCapturer");
            capturerGo.transform.SetParent(this.transform);
            capturer = capturerGo.AddComponent<MicrophoneCapturer>();
            capturer.Initialize(sampleRate, frameSize);
            
            processor = gameObject.AddComponent<VoipProcessor>();
            processor.Initialize(sampleRate, frameSize);
            // Carrega estado persistente de Mute do F12 (salvo entre raids e reinícios — v1.9.0)
            if (VoIPPlugin.IsMuted != null)
            {
                processor.IsMuted = VoIPPlugin.IsMuted.Value;
            }
            
            var echoGo = new GameObject("SftEchoSpeaker");
            echoGo.transform.SetParent(this.transform);
            echoSpeaker = echoGo.AddComponent<RemoteSpeaker>();
            echoSpeaker.Initialize(sampleRate, frameSize, 0f); // 2D Audio for Echo
            echoSpeaker.MeasureOutputLevel = true; // AUD-04-11.3: só o echoSpeaker alimenta a barra de saída do Debug HUD
            echoSpeaker.AllowIndoorReverbIn2D = true; // Item 040: permite testar o reverb de bunker/subsolo via Eco Local em raid

            var selfRevGo = new GameObject("SftSelfReverbSpeaker");
            selfRevGo.transform.SetParent(this.transform);
            selfReverbSpeaker = selfRevGo.AddComponent<RemoteSpeaker>();
            selfReverbSpeaker.Initialize(sampleRate, frameSize, 0f, customJitterMs: 0); // 0ms jitter: PCM direto pós-RNNoise
            selfReverbSpeaker.AllowIndoorReverbIn2D = true;
            selfReverbSpeaker.WetOnlyReverb = true; // Apenas cauda reverberada (nunca reproduz a voz seca)
            selfReverbSpeaker.SetVolume(VoIPPlugin.OutputVolume != null ? VoIPPlugin.OutputVolume.Value : 1.0f);

            hud =gameObject.AddComponent<VoipHUD>();
            hud.Initialize();
            hud.Processor = processor;

            inRaidHud = gameObject.AddComponent<InRaidVoipHUD>();
            inRaidHud.Initialize();
            inRaidHud.Processor = processor;

            menuHud = gameObject.AddComponent<MenuVoipHUD>();

            radioHandController = gameObject.AddComponent<WalkieTalkieHandController>();
            var squelchGo = new GameObject("SftRadioSquelch");
            squelchGo.transform.SetParent(this.transform);
            radioSquelch = squelchGo.AddComponent<RadioSquelchPlayer>();
            radioSquelch.Initialize(sampleRate);
            
            // Wiring Events
            capturer.OnAudioDataCaptured += (samples) => {
                if (processor.CapturerFilter == null && capturer.Filter != null)
                {
                    processor.CapturerFilter = capturer.Filter;
                }
                processor.ProcessAudio(samples);
            };
            // Teste A/B da voz própria: o selfReverbSpeaker (Unity) só recebe PCM quando o motor WASAPI NÃO está
            // rodando (interruptor "Self-Voice WASAPI Low-Latency" desligado, ou falha do driver) — 1 reverb local por vez.
            processor.OnProcessedPcmReady += (pcmSamples) => {
                bool wasapiActive = wasapiSelfReverb != null && wasapiSelfReverb.IsRunning;
                if (!wasapiActive
                    && !processor.IsMuted
                    && CurrentChannel == 0
                    && (VoIPPlugin.EnableEcho == null || !VoIPPlugin.EnableEcho.Value)
                    && (VoIPPlugin.EnableSelfVoiceReverb == null || VoIPPlugin.EnableSelfVoiceReverb.Value)
                    && (VoIPPlugin.EnableDynamicIndoorReverb == null || VoIPPlugin.EnableDynamicIndoorReverb.Value)
                    && selfReverbSpeaker != null
                    && selfReverbSpeaker.HasActiveIndoorReverb)
                {
                    selfReverbSpeaker.EnqueuePcmDirect(pcmSamples, pcmSamples.Length);
                }
            };
            processor.OnOpusDataEncoded += (opusData, voiceLevel) => {
                // Roda na THREAD DE CAPTURA. Broadcast apenas ENFILEIRA; a transmissão acontece no
                // Update do SftNetwork (main thread), porque FikaClient/FikaServer serializam todos
                // os envios num único NetDataWriter de instância sem lock — enviar daqui corromperia
                // esse buffer compartilhado e colocaria um datagrama malformado na rede.
                bool isRadioTx = processor.IsRadioPTTActive && CurrentChannel == 0 && RadioEquipmentManager.LocalHasRadioCached;
                if (processor.IsRadioPTTActive && !isRadioTx)
                {
                    // Diagnóstico: PTT do rádio apertado, mas o pacote de rádio (canal 3) NÃO sai. Loga o motivo (1x a cada 5 s).
                    float tNow = Time.realtimeSinceStartup;
                    if (tNow - _lastRadioTxBlockedLog > 5f)
                    {
                        _lastRadioTxBlockedLog = tNow;
                        VoIPPlugin.Log.LogWarning($"[SFT][RadioTX] PTT do rádio ativo mas sem envio no canal 3: canalAtual={CurrentChannel} (precisa 0), rádioAoAlcanceDaMão={RadioEquipmentManager.LocalHasRadioCached}");
                    }
                }
                if (isRadioTx)
                {
                    // Dupla Transmissão: envia no Canal 3 (Rádio 2D/3D global) + Canal 0 (Proximidade 3D)
                    // para que aliados com rádio ouçam à distância e inimigos/bots próximos ouçam em 3D.
                    network.Broadcast(opusData, RadioEquipmentManager.RadioChannelId, voiceLevel);
                    network.Broadcast(opusData, 0, voiceLevel);

                    // Item 037: roteia localmente para qualquer R-12 LIGADO dropado no chão dentro do alcance
                    // (desacoplado do remetente — o aparelho em TX na mão fica mudo, os do chão tocam em 3D).
                    float vl = voiceLevel;
                    mainThreadActions.Enqueue(() =>
                    {
                        network?.FeedGroundRadios(opusData, vl, volumeScale: 1.0f, notifyBots: true);
                    });
                }
                else
                {
                    network.Broadcast(opusData, CurrentChannel, voiceLevel);
                }

                if (VoIPPlugin.EnableEcho != null && VoIPPlugin.EnableEcho.Value && !processor.IsMuted)
                {
                    bool echoAsRadio = isRadioTx;
                    mainThreadActions.Enqueue(() => {
                        float delay = VoIPPlugin.EchoDelay.Value;
                        if (delay <= 0.02f)
                        {
                            if (echoSpeaker != null)
                            {
                                echoSpeaker.SetRadioProfile(echoAsRadio);
                                if (echoAsRadio)
                                {
                                    echoSpeaker.SetRemoteRadioKeyed(true);
                                    _echoRadioKeyedUntil = Time.unscaledTime + 0.35f;
                                }
                                else
                                {
                                    echoSpeaker.SetRemoteRadioKeyed(false);
                                }
                                float echoVol = VoIPPlugin.EchoVolume.Value * (echoAsRadio && VoIPPlugin.RadioVolume != null ? VoIPPlugin.RadioVolume.Value : 1.0f);
                                echoSpeaker.SetVolume(echoVol);
                                echoSpeaker.EnqueuePacket(opusData);
                            }
                            else
                            {
                                VoIPPlugin.Log.LogError("[SFT-DEBUG] echoSpeaker é NULL!");
                            }
                        }
                        else
                        {
                            StartCoroutine(DelayEcho(opusData, delay, echoAsRadio));
                        }
                    });
                }
            };
            
            // StartCapture NÃO é chamado aqui.
            // Vivox inicializa o microfone durante o carregamento do jogo e trava o dispositivo.
            // Aguardamos o menu carregar (OnMenuSceneLoaded) para tentar depois que o Vivox terminar.
            VoIPPlugin.Log.LogInfo("[SFT] VoipController iniciado. Aguardando menu para abrir microfone...");
        }
        
        private float _echoRadioKeyedUntil = 0f;
        private bool _echoRadioWasDelayed = false;

        private System.Collections.IEnumerator DelayEcho(byte[] data, float delay, bool asRadio)
        {
            yield return new WaitForSecondsRealtime(delay);
            if (echoSpeaker != null)
            {
                echoSpeaker.SetRadioProfile(asRadio);
                if (asRadio)
                {
                    // Paridade 100% com o receptor remoto: dispara estalo + bip duplo de abertura no início do eco
                    if (_echoRadioKeyedUntil <= 0f)
                    {
                        radioSquelch?.PlayOpen();
                    }
                    _echoRadioWasDelayed = true;
                    echoSpeaker.SetRemoteRadioKeyed(true);
                    _echoRadioKeyedUntil = Time.unscaledTime + 0.35f;
                }
                else
                {
                    echoSpeaker.SetRemoteRadioKeyed(false);
                }
                float echoVol = VoIPPlugin.EchoVolume.Value * (asRadio && VoIPPlugin.RadioVolume != null ? VoIPPlugin.RadioVolume.Value : 1.0f);
                echoSpeaker.SetVolume(echoVol);
                echoSpeaker.EnqueuePacket(data);
            }
            else
            {
                VoIPPlugin.Log.LogError("[SFT-DEBUG] DelayEcho: echoSpeaker é NULL!");
            }
        }
        
        private bool isMenuLoaded = false;

        // Chamado pelo VOIPPlugin quando a cena MenuUIScene carrega
        public void OnMenuSceneLoaded()
        {
            if (isMenuLoaded || capturer == null) return;
            isMenuLoaded = true;
            // No Menu Principal, o microfone permanece DESLIGADO até o jogador criar/entrar em um canal ou entrar em raid.
            VoIPPlugin.Log.LogInfo("[SFT] MenuUIScene carregado. Microfone mantido desligado até entrar em canal ou raid.");
        }

        public void EnableMenuCapture(bool enable)
        {
            if (Singleton<EFT.GameWorld>.Instantiated) return;

            if (enable)
            {
                if (capturer != null)
                {
                    string device = GetEftMicrophone();
                    capturer.StartCapture(device);
                    VoIPPlugin.Log.LogInfo("[SFT-MENU] Microfone ATIVADO para o canal do menu.");
                }
            }
            else
            {
                if (capturer != null && capturer.IsRecording)
                {
                    capturer.StopCapture();
                    VoIPPlugin.Log.LogInfo("[SFT-MENU] Microfone DESLIGADO ao sair do canal do menu.");
                }
            }
        }

        public void StartVoipCapture()
        {
            if (capturer == null || capturer.IsRecording) return;
            string device = GetEftMicrophone();
            capturer.StartCapture(device);
        }
        
        private string GetEftMicrophone()
        {
            try
            {
                var device = global::SoundSettingsControllerClass.DefaultMicrophone;
                if (!string.IsNullOrEmpty(device)) 
                {
                    return device;
                }
            }
            catch (Exception ex)
            {
                VoIPPlugin.Log.LogWarning($"[SFT] Não foi possível obter microfone do Tarkov ({ex.Message}). Usando fallback.");
            }
            return VoIPPlugin.GetSelectedMicrophone();
        }
        
        public void OnMicrophoneChanged(string newDevice)
        {
            if (!isMenuLoaded || capturer == null) return;

            // AUD-04-15 + CONF-04-01: não iniciar captura no menu ocioso (sem canal/raid ativa)
            bool wasRecording = capturer.IsRecording;
            if (!wasRecording) return;

            VoIPPlugin.Log.LogInfo($"[SFT] Mudança de microfone solicitada para: '{newDevice}'");
            capturer.StopCapture();
            capturer.StartCapture(newDevice);
        }

        /// <summary>
        /// AUD-04-15 + CONF-04-01: reinicia o microfone atualmente em uso (preservando o nome real do dispositivo
        /// do Tarkov em vez do texto truncado do F12) somente se a captura já estiver ativa.
        /// </summary>
        public void RestartCurrentMicrophoneIfRecording()
        {
            if (!isMenuLoaded || capturer == null || !capturer.IsRecording) return;

            string activeDevice = capturer.CurrentDevice ?? GetEftMicrophone();
            VoIPPlugin.Log.LogInfo($"[SFT] Reiniciando captura no dispositivo ativo '{activeDevice}' após ajuste de latência.");
            capturer.StopCapture();
            capturer.StartCapture(activeDevice);
        }
        
        public void ToggleModState(bool isEnabled)
        {
            if (isEnabled)
            {
                VoIPPlugin.Log.LogInfo("[SFT] Mod de voz reativado no F12.");
                selfReverbSpeaker?.SetVolume(VoIPPlugin.OutputVolume != null ? VoIPPlugin.OutputVolume.Value : 1.0f);
                if (isMenuLoaded && capturer != null && !capturer.IsRecording)
                {
                    if (Singleton<EFT.GameWorld>.Instantiated)
                    {
                        StartVoipCapture();
                    }
                }
            }
            else
            {
                VoIPPlugin.Log.LogInfo("[SFT] Mod de voz totalmente desativado no F12. Parando captura de mic...");
                if (capturer != null && capturer.IsRecording)
                {
                    capturer.StopCapture();
                }
                if (echoSpeaker != null)
                {
                    echoSpeaker.SetVolume(0f);
                }
                if (selfReverbSpeaker != null)
                {
                    selfReverbSpeaker.SetVolume(0f);
                }
                wasapiSelfReverb?.Stop();
            }
        }

        private float micRetryTimer = 0f;
        private const float MIC_RETRY_INTERVAL = 5f;
        
        void Update()
        {
            if (VoIPPlugin.EnableMod != null && !VoIPPlugin.EnableMod.Value) return;
            if (capturer == null || !isMenuLoaded) return;
            
            while (mainThreadActions.TryDequeue(out Action action))
            {
                action?.Invoke();
            }
            
            if (_echoRadioKeyedUntil > 0f && Time.unscaledTime >= _echoRadioKeyedUntil)
            {
                _echoRadioKeyedUntil = 0f;
                echoSpeaker?.SetRemoteRadioKeyed(false);
                if (_echoRadioWasDelayed)
                {
                    _echoRadioWasDelayed = false;
                    radioSquelch?.PlayClose();
                }
            }

            HandleKeys();
            PlayerVolumeMixerHUD.TickAutoSave();
            if (hud != null) hud.CurrentChannel = CurrentChannel;
            TickWasapiSelfReverb();

            // AUD-03-11: substitui o Postfix de EFT.Player.Init — dispara 1x por raid quando o
            // jogador local termina de fato a inicialização (MainPlayer só é preenchido em
            // RegisterPlayer/GameWorld.cs:2277 quando IsYourPlayer, depois do Init estar completo).
            if (!_voipCaptureStarted && Singleton<EFT.GameWorld>.Instantiated && Singleton<EFT.GameWorld>.Instance.MainPlayer != null)
            {
                _voipCaptureStarted = true;
                SetGameStateChannel(true);
                StartVoipCapture();
            }

            // Interação de Voz com Bots (Main Thread Safe + Janela de Amostragem 500ms)
            // Item 022 (AUD-22-02 + PA-22-02): convidados FIKA (IsClient == true) não têm IBotGame
            // local, mas precisam rodar ProcessVoiceFrame para enviar SftBotVoicePowerPacket ao host.
            // HideoutGameWorld é explicitamente excluído para evitar envios fora de raid.
            if (processor != null && botVoiceBridge != null)
            {
                if (CurrentChannel == 0 &&
                    Singleton<EFT.GameWorld>.Instantiated &&
                    Singleton<EFT.GameWorld>.Instance.MainPlayer != null &&
                    !(Singleton<EFT.GameWorld>.Instance is HideoutGameWorld) &&
                    (Singleton<IBotGame>.Instantiated || Fika.Core.Main.Utils.FikaBackendUtils.IsClient))
                {
                    botVoiceBridge.ProcessVoiceFrame(
                        Singleton<EFT.GameWorld>.Instance.MainPlayer,
                        processor.DisplayLevel,
                        processor.IsTransmitting
                    );
                }
            }
            
            // Retry automático se a captura abortou por clip inválido (freq=0) — apenas em raid
            if (!capturer.IsRecording && Singleton<EFT.GameWorld>.Instantiated)
            {
                micRetryTimer += Time.deltaTime;
                if (micRetryTimer >= MIC_RETRY_INTERVAL)
                {
                    micRetryTimer = 0f;
                    VoIPPlugin.Log.LogInfo("[SFT] Tentando reabrir microfone na raid...");
                    string device = GetEftMicrophone();
                    capturer.StartCapture(device);
                }
            }
            else
            {
                micRetryTimer = 0f;
            }
        }

        private void HandleKeys()
        {
            if (IsShortcutDown(VoIPPlugin.ToggleModeKey.Value))
            {
                processor.CurrentMode = (VoipProcessor.VoipMode)(((int)processor.CurrentMode + 1) % 3);
                if (VoIPPlugin.TransmissionMode != null)
                {
                    VoIPPlugin.TransmissionMode.Value = VoIPPlugin.GetVoipModeString(processor.CurrentMode);
                }
            }

            if (IsShortcutDown(VoIPPlugin.MuteKey.Value))
            {
                processor.IsMuted = !processor.IsMuted;
                if (VoIPPlugin.IsMuted != null)
                {
                    VoIPPlugin.IsMuted.Value = processor.IsMuted;
                }
            }

            if (VoIPPlugin.OpenCalibrationKey != null && IsShortcutDown(VoIPPlugin.OpenCalibrationKey.Value))
            {
                UI.SftSettingsModalView.Toggle(initialTab: 1);
            }

            if (VoIPPlugin.OpenSettingsKey != null && IsShortcutDown(VoIPPlugin.OpenSettingsKey.Value))
            {
                UI.SftSettingsModalView.Toggle(initialTab: 0);
            }

            processor.IsPTTActive = IsShortcutHeld(VoIPPlugin.PushToTalkKey.Value);

            // Walkie-Talkie R-12 (v1.9.3):
            // - Ctrl + CapsLock: Ligar/Desligar rádio (meia-animação + clique mecânico no cancelamento)
            // - Toque rápido em CapsLock (< 0.25s): puxa / guarda o rádio na mão esquerda
            // - Segurar CapsLock (>= 0.25s): só transmite se o rádio JÁ estiver na mão; se guardado, nada acontece
            bool radioEnabled = VoIPPlugin.EnableWalkieTalkie == null || VoIPPlugin.EnableWalkieTalkie.Value;
            bool hasRadio = radioEnabled && CurrentChannel == 0 && RadioEquipmentManager.RefreshLocalRadioState();
            bool calibrateRaised = hasRadio
                && VoIPPlugin.RadioCalibrateRaised != null
                && VoIPPlugin.RadioCalibrateRaised.Value;
            bool isRadioInHand = _isRadioToggledInHand || calibrateRaised;

            if (!hasRadio)
            {
                if (_wasRadioTxHeld || _isRadioToggledInHand || _capsWasDown)
                {
                    _wasRadioTxHeld = false;
                    _isRadioToggledInHand = false;
                    _capsWasDown = false;
                    _capsHoldTriggered = false;
                    radioSquelch?.ResetState();
                    radioHandController?.SetTransmittingPose(false);
                    radioHandController?.SetRadioRaised(false);
                }
                processor.IsRadioPTTActive = false;
                return;
            }

            // Medida protetiva (Item 030): qualquer ação de mãos ou movimento incompatível em andamento
            // (comer, curar, ADS, sprint, abrir porta, subir escada Climbable Ladders, recarga, granada, loot, vaulting)
            // bloqueia sacar/transmitir no rádio e guarda imediatamente se já estiver na mão.
            // PA-30-01: só invoca CanUseWalkieTalkie (que checa PlayerLadderController) quando há interação ou rádio ativo.
            bool ctrlHeldNow = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            bool capsHeldRaw = !ctrlHeldNow
                && VoIPPlugin.RadioPushToTalkKey != null
                && IsShortcutHeld(VoIPPlugin.RadioPushToTalkKey.Value);
            bool needsHandsGuardCheck = _isRadioToggledInHand || _wasRadioTxHeld || capsHeldRaw || _capsWasDown;
            if (needsHandsGuardCheck && !calibrateRaised)
            {
                var mp = Singleton<EFT.GameWorld>.Instantiated ? Singleton<EFT.GameWorld>.Instance.MainPlayer : null;
                if (!Radio.WalkieTalkieHandController.CanUseWalkieTalkie(mp))
                {
                    if (_isRadioToggledInHand || _wasRadioTxHeld || _capsWasDown)
                    {
                        _isRadioToggledInHand = false;
                        _capsWasDown = false;
                        _capsHoldTriggered = false;
                        if (_wasRadioTxHeld)
                        {
                            _wasRadioTxHeld = false;
                            radioSquelch?.EndTransmission(0f);
                            radioHandController?.SetTransmittingPose(false);
                        }
                    }
                    radioSquelch?.SetVoiceLevel(processor.DisplayLevel);
                    processor.IsRadioPTTActive = false;
                    radioHandController?.SetRadioRaised(false);
                    return;
                }
            }

            // 1. Ctrl + CapsLock (Power Toggle) — checado antes do CapsLock puro (PA-07-01)
            bool powerShortcutDown = VoIPPlugin.RadioPowerToggleKey != null && IsShortcutDown(VoIPPlugin.RadioPowerToggleKey.Value);
            if (powerShortcutDown)
            {
                bool turningOn = !RadioEquipmentManager.IsRadioPoweredOn;
                RadioEquipmentManager.IsRadioPoweredOn = turningOn;

                if (!turningOn && _wasRadioTxHeld)
                {
                    _wasRadioTxHeld = false;
                    radioSquelch?.EndTransmission(0f);
                    radioHandController?.SetTransmittingPose(false);
                }

                // Se guardado, faz meia-animação e toca o clique mecânico no momento exato do cancelamento;
                // se já está na mão, toca o clique direto.
                radioHandController?.PlayHalfPowerToggleAnimation(() => radioSquelch?.PlayPowerClick(turningOn));

                // Consome o CapsLock deste frame para não disparar Tap/Hold junto
                _capsWasDown = false;
                _capsHoldTriggered = false;
            }
            else
            {
                // 2. CapsLock puro (ignora se Ctrl estiver segurado para não conflitar com Power Toggle)
                bool ctrlHeld = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
                bool capsHeldNow = !ctrlHeld
                    && VoIPPlugin.RadioPushToTalkKey != null
                    && IsShortcutHeld(VoIPPlugin.RadioPushToTalkKey.Value);

                if (capsHeldNow && !_capsWasDown)
                {
                    // Início do aperto
                    _capsWasDown = true;
                    _capsHoldTriggered = false;
                    _capsPressStartTime = Time.unscaledTime;
                }
                else if (capsHeldNow && _capsWasDown)
                {
                    // Segurando CapsLock: após RadioTapMaxDurationSec entra em modo transmissão (Hold),
                    // mas APENAS se o rádio já estiver equipado na mão (v1.9.3). Se guardado, ignora.
                    if (!_capsHoldTriggered && (Time.unscaledTime - _capsPressStartTime) >= RadioTapMaxDurationSec)
                    {
                        _capsHoldTriggered = true;
                        if (isRadioInHand && RadioEquipmentManager.IsRadioPoweredOn && !processor.IsMuted)
                        {
                            // Item 032 (Half-Duplex / BCLO): se outro operador está ocupando o Canal 3,
                            // bloqueia TX local e toca bip curto de canal ocupado até o canal liberar.
                            bool halfDuplex = VoIPPlugin.RadioHalfDuplex == null || VoIPPlugin.RadioHalfDuplex.Value;
                            if (halfDuplex && network != null && network.IsRadioChannelBusy)
                            {
                                radioSquelch?.PlayBusy();
                            }
                            else
                            {
                                _wasRadioTxHeld = true;
                                float openDelay = VoIPPlugin.RadioOpenBlipDelay != null ? VoIPPlugin.RadioOpenBlipDelay.Value : 0f;
                                radioSquelch?.BeginTransmission(openDelay);
                                radioHandController?.SetTransmittingPose(true);
                            }
                        }
                    }
                }
                else if (!capsHeldNow && _capsWasDown)
                {
                    // Soltou CapsLock
                    _capsWasDown = false;
                    if (!_capsHoldTriggered)
                    {
                        // Toque rápido (< 0.25s): alterna puxar/guardar o rádio na mão
                        // Item 038: se o jogador apertou para guardar no meio da transição de saque,
                        // enfileira o stow para quando o prop aparecer (evita mão vazia "pegando no ar").
                        if (_isRadioToggledInHand && radioHandController != null && radioHandController.IsInRaiseTransition)
                        {
                            _pendingStowAfterRaise = true;
                        }
                        else
                        {
                            _pendingStowAfterRaise = false;
                            _isRadioToggledInHand = !_isRadioToggledInHand;
                        }
                    }
                    else
                    {
                        // Soltou após segurar: encerra transmissão e volta da pose de fala
                        _capsHoldTriggered = false;
                        if (_wasRadioTxHeld)
                        {
                            _wasRadioTxHeld = false;
                            float closeDelay = VoIPPlugin.RadioCloseBlipDelay != null ? VoIPPlugin.RadioCloseBlipDelay.Value : 0f;
                            radioSquelch?.EndTransmission(closeDelay);
                            radioHandController?.SetTransmittingPose(false);
                        }
                    }
                }
            }

            // Item 038: executa o stow enfileirado assim que o saque inicial termina
            if (_pendingStowAfterRaise && _isRadioToggledInHand && (radioHandController == null || !radioHandController.IsInRaiseTransition))
            {
                _pendingStowAfterRaise = false;
                _isRadioToggledInHand = false;
            }

            // Ao acionar sprint com o rádio equipado na mão, guarda o rádio automaticamente (v1.10.2)
            if (_isRadioToggledInHand
                && Singleton<EFT.GameWorld>.Instantiated
                && Singleton<EFT.GameWorld>.Instance.MainPlayer?.MovementContext?.IsSprintEnabled == true)
            {
                _isRadioToggledInHand = false;
            }

            // Recalcula após possível toggle ou sprint no frame
            isRadioInHand = _isRadioToggledInHand || calibrateRaised;

            // Se guardou, mutou ou desligou o rádio durante a transmissão, encerra TX imediatamente
            if (_wasRadioTxHeld && (!isRadioInHand || processor.IsMuted || !RadioEquipmentManager.IsRadioPoweredOn))
            {
                _wasRadioTxHeld = false;
                radioSquelch?.EndTransmission(0f);
                radioHandController?.SetTransmittingPose(false);
            }

            // Sincronização unificada: voz transmite no rádio enquanto IsRadioTxOpen == true
            radioSquelch?.SetVoiceLevel(processor.DisplayLevel);
            processor.IsRadioPTTActive = radioSquelch != null && radioSquelch.IsRadioTxOpen && RadioEquipmentManager.IsRadioPoweredOn;

            // Mantém o rádio na mão apenas se puxado com 1 toque ou calibrando no F12
            radioHandController?.SetRadioRaised(isRadioInHand);

            // Item 031 (Nível 1): mantém os bips/chiado do RadioSquelchPlayer ancorados em 3D no próprio R-12
            // (mão esquerda se sacado, cintura Pelvis se guardado) ou 2D se desativado / fora de raid / morto.
            bool use3DSquelch = (VoIPPlugin.RadioSpatial3DAudio == null || VoIPPlugin.RadioSpatial3DAudio.Value)
                && CurrentChannel == 0
                && Singleton<EFT.GameWorld>.Instantiated
                && Singleton<EFT.GameWorld>.Instance.MainPlayer != null
                && Singleton<EFT.GameWorld>.Instance.MainPlayer.HealthController != null
                && Singleton<EFT.GameWorld>.Instance.MainPlayer.HealthController.IsAlive;
            Transform? squelchAnchor = use3DSquelch
                ? radioHandController?.GetLocalRadioAudioAnchor(Singleton<EFT.GameWorld>.Instance.MainPlayer)
                : null;
            radioSquelch?.UpdateSpatialAnchor(squelchAnchor, use3DSquelch, this.transform);
        }
        
        private bool IsShortcutHeld(KeyboardShortcut shortcut)
        {
            if (shortcut.MainKey == KeyCode.None) return false;
            if (!Input.GetKey(shortcut.MainKey)) return false;

            // Checa apenas os modificadores explicitamente configurados no atalho,
            // sem rejeitar Shift/Ctrl/Alt extras pressionados durante corrida ou agachamento.
            foreach (var mod in shortcut.Modifiers)
            {
                if (!Input.GetKey(mod)) return false;
            }
            return true;
        }

        private bool IsShortcutDown(KeyboardShortcut shortcut)
        {
            if (shortcut.MainKey == KeyCode.None) return false;
            return shortcut.IsDown();
        }

        // AUD-03-11: chamado por GameWorldDisposePatch no fim da raid, pra que a próxima raid
        // volte a disparar StartVoipCapture()/SetGameStateChannel(true) no Update().
        public void ResetVoipCaptureStartedFlag() => _voipCaptureStarted = false;

        public void SetGameStateChannel(bool inRaid)
        {
            CurrentChannel = inRaid ? (byte)0 : (byte)1;

            if (!inRaid)
            {
                wasapiSelfReverb?.Stop();
                ResetRadioState();

                // AUD-04-05.1: fecha o painel Alt+P se estava aberto ao sair da raid
                UI.SftSettingsModalView.ForceCloseImmediate();

                // AUD-04-04: para a captura de microfone ao sair da raid se não houver canal de menu conectado.
                // Não usa EnableMenuCapture(false) porque GameWorld.Instantiated ainda é true no Prefix de GameWorld.Dispose.
                bool inMenuChannel = UI.MenuVoipHUD.Instance != null && UI.MenuVoipHUD.Instance.ConnectedChannelId.HasValue;
                if (!inMenuChannel && capturer != null && capturer.IsRecording)
                {
                    capturer.StopCapture();
                    VoIPPlugin.Log.LogInfo("[SFT] Captura de microfone encerrada ao sair da raid.");
                }
            }
            
            if (inRaid && !network.IsSessionActive)
            {
                network.InitFikaSession();
            }
            else if (!inRaid && (network.IsSessionActive || Fika.Core.Main.Utils.FikaBackendUtils.IsHeadless))
            {
                // No Headless, InitFikaSession() não é chamado (IsSessionActive fica false),
                // mas StopSession() ainda precisa rodar no fim da raid (GameWorldDisposePatch)
                // para limpar _profileIdToPeer e não reter NetPeers desconectados entre raids.
                network.StopSession();
            }
        }
        
        public void SetPlayerStatus(bool isSpectator) 
        {
            CurrentChannel = isSpectator ? (byte)2 : CurrentChannel;
            if (isSpectator)
            {
                // Reset forçado ao morrer: o rádio fica no cadáver e para de transmitir imediatamente
                ResetRadioState();
            }
        }

        private void ResetRadioState()
        {
            if (processor != null) processor.IsRadioPTTActive = false;
            _wasRadioTxHeld = false;
            _isRadioToggledInHand = false;
            _pendingStowAfterRaise = false;
            _capsWasDown = false;
            _capsHoldTriggered = false;
            RadioEquipmentManager.IsRadioPoweredOn = true;
            radioSquelch?.ResetState();
            radioHandController?.ForceReset();
            RadioEquipmentManager.ResetCache();
        }
        
        private static float _lastRadioTxBlockedLog = -100f;

        private void TickWasapiSelfReverb()
        {
            if (Time.unscaledTime - _lastWasapiSyncTime < 0.12f) return;
            _lastWasapiSyncTime = Time.unscaledTime;

            SyncGameWorldReverbAttachment();
            SelfVoiceTailChain.PublishVocoderSettings();

            bool inHideout = RemoteSpeaker.IsInHideoutReverbZone;
            bool wantWasapi = (CurrentChannel == 0 || inHideout)
                && (global::Audio.SpatialSystem.SpatialAudioSystem.Initialized || inHideout)
                && (VoIPPlugin.EnableDynamicIndoorReverb == null || VoIPPlugin.EnableDynamicIndoorReverb.Value)
                && (VoIPPlugin.EnableSelfVoiceReverb == null || VoIPPlugin.EnableSelfVoiceReverb.Value)
                && (VoIPPlugin.EnableWasapiSelfReverb == null || VoIPPlugin.EnableWasapiSelfReverb.Value);

            SyncNativeSelfReverb(wantWasapi && VoIPPlugin.SelfVoiceNativeReverb != null && VoIPPlugin.SelfVoiceNativeReverb.Value);

            if (!wantWasapi)
            {
                if (wasapiSelfReverb != null && wasapiSelfReverb.IsRunning)
                {
                    wasapiSelfReverb.Stop();
                }
                return;
            }

            if (wasapiSelfReverb == null)
            {
                wasapiSelfReverb = new WasapiSelfReverbEngine();
            }

            if (!wasapiSelfReverb.IsRunning && !wasapiSelfReverb.HasFailed)
            {
                wasapiSelfReverb.Start();
            }

            if (wasapiSelfReverb.IsRunning)
            {
                bool echoOn = VoIPPlugin.EnableEcho != null && VoIPPlugin.EnableEcho.Value;
                bool muted = processor != null && processor.IsMuted;
                bool pttBlocked = processor != null
                    && processor.CurrentMode == VoipProcessor.VoipMode.PTT
                    && !processor.IsPTTActive
                    && !processor.IsRadioPTTActive;

                // Trava de exclusividade: se Eco Local estiver ligado, zera o WASAPI para nunca duplicar reverb
                if (echoOn || muted)
                {
                    wasapiSelfReverb.UpdateParameters(0f, 0f, 0.01f, 1200f, 1.0f, 0.0f, 50f, 0.8f, 300f, allowInput: false);
                    return;
                }

                RemoteSpeaker.QueryCurrentRoomReverb(out float wet, out _, out _, isRadio: false);
                float outVol = VoIPPlugin.OutputVolume != null ? VoIPPlugin.OutputVolume.Value : 1.0f;
                float gateTh = VoIPPlugin.VADThreshold != null ? VoIPPlugin.VADThreshold.Value : 0.008f;
                float lpHz = VoIPPlugin.SelfVoiceReverbLowPassHz != null ? VoIPPlugin.SelfVoiceReverbLowPassHz.Value : 1200f;
                float preDelayMs = VoIPPlugin.SelfVoiceTailPreDelayMs != null ? VoIPPlugin.SelfVoiceTailPreDelayMs.Value : 50f;
                float duckDepth = VoIPPlugin.SelfVoiceTailDuckDepth != null ? VoIPPlugin.SelfVoiceTailDuckDepth.Value : 0.8f;
                float releaseMs = VoIPPlugin.SelfVoiceTailReleaseMs != null ? VoIPPlugin.SelfVoiceTailReleaseMs.Value : 300f;
                float tailSize = VoIPPlugin.DynamicReverbTailSize != null ? VoIPPlugin.DynamicReverbTailSize.Value : 1.0f;
                float tone = VoIPPlugin.DynamicReverbTone != null ? VoIPPlugin.DynamicReverbTone.Value : 0.0f;
                float dryMonitor = VoIPPlugin.SelfVoiceDryMonitor != null ? VoIPPlugin.SelfVoiceDryMonitor.Value : 0f;
                bool meterOn = VoIPPlugin.SelfVoiceLatencyMeter != null && VoIPPlugin.SelfVoiceLatencyMeter.Value;
                float tailDb = VoIPPlugin.SelfVoiceTailLevelDb != null ? VoIPPlugin.SelfVoiceTailLevelDb.Value : 0f;
                WasapiSelfReverbEngine.TailLevel = (float)Math.Pow(10.0, tailDb / 20.0);
                wasapiSelfReverb.UpdateParameters(
                    wet, outVol, gateTh, lpHz, tailSize, tone,
                    preDelayMs, duckDepth, releaseMs,
                    allowInput: !pttBlocked && wet > 0.0005f,
                    dryMonitor: dryMonitor,
                    meterOn: meterOn);

                if (VoIPPlugin.SelfVoiceLatencyTest != null && VoIPPlugin.SelfVoiceLatencyTest.Value)
                {
                    wasapiSelfReverb.RequestLatencyTest();
                    VoIPPlugin.SelfVoiceLatencyTest.Value = false;
                }
            }
        }

        private NativeSelfVoiceReverb? _nativeSelfReverb;

        private void SyncNativeSelfReverb(bool want)
        {
            if (want)
            {
                if (_nativeSelfReverb == null)
                {
                    var go = new GameObject("SftNativeSelfReverb");
                    DontDestroyOnLoad(go);
                    _nativeSelfReverb = go.AddComponent<NativeSelfVoiceReverb>();
                }
            }
            else if (_nativeSelfReverb != null)
            {
                Destroy(_nativeSelfReverb.gameObject);
                _nativeSelfReverb = null;
                NativeSelfReverbBridge.Enabled = false;
            }
        }

        private void SyncGameWorldReverbAttachment()
        {
            bool wantWorld = (global::Audio.SpatialSystem.SpatialAudioSystem.Initialized || RemoteSpeaker.IsInHideoutReverbZone)
                && (VoIPPlugin.EnableDynamicIndoorReverb == null || VoIPPlugin.EnableDynamicIndoorReverb.Value)
                && (VoIPPlugin.EnableGameWorldReverb == null || VoIPPlugin.EnableGameWorldReverb.Value);

            if (!wantWorld)
            {
                if (_gameWorldReverbFilter != null)
                {
                    Destroy(_gameWorldReverbFilter);
                    _gameWorldReverbFilter = null;
                }
                return;
            }

            // BetterAudio.AudioListener fica null no EFT 0.16.9; o AudioListener real vive em
            // Singleton<AudioListenerConsistencyManager>.Instance (BetterAudio.cs:1146), com fallback
            // para BetterAudio.ListenerTransform e FindObjectOfType<AudioListener>().
            AudioListener? listener = null;
            if (Singleton<EFT.AudioListenerConsistencyManager>.Instantiated && Singleton<EFT.AudioListenerConsistencyManager>.Instance != null)
            {
                listener = Singleton<EFT.AudioListenerConsistencyManager>.Instance.GetComponent<AudioListener>();
            }
            if (listener == null && MonoBehaviourSingleton<BetterAudio>.Instantiated && MonoBehaviourSingleton<BetterAudio>.Instance.ListenerTransform != null)
            {
                listener = MonoBehaviourSingleton<BetterAudio>.Instance.ListenerTransform.GetComponent<AudioListener>();
            }
            if (listener == null && MonoBehaviourSingleton<BetterAudio>.Instantiated)
            {
                listener = MonoBehaviourSingleton<BetterAudio>.Instance.AudioListener;
            }
            if (listener == null)
            {
                listener = UnityEngine.Object.FindObjectOfType<AudioListener>();
            }
            if (listener == null || !listener.isActiveAndEnabled) return;

            if (_gameWorldReverbFilter == null || _gameWorldReverbFilter.gameObject != listener.gameObject)
            {
                if (_gameWorldReverbFilter != null)
                {
                    Destroy(_gameWorldReverbFilter);
                    _gameWorldReverbFilter = null;
                }

                var existing = listener.gameObject.GetComponent<GameWorldReverbFilter>();
                _gameWorldReverbFilter = existing != null ? existing : listener.gameObject.AddComponent<GameWorldReverbFilter>();
                VoIPPlugin.Log.LogInfo($"[SFT] GameWorldReverbFilter anexado ao AudioListener '{listener.gameObject.name}'.");
            }
        }

        public void Cleanup()
        {
            PlayerVolumeMixerHUD.FlushPendingSave();
            if (_gameWorldReverbFilter != null)
            {
                Destroy(_gameWorldReverbFilter);
                _gameWorldReverbFilter = null;
            }
            SyncNativeSelfReverb(false);
            wasapiSelfReverb?.Dispose();
            wasapiSelfReverb = null;
            capturer?.StopCapture();
            network?.StopSession();
        }
        
        void OnDestroy()
        {
            Cleanup();
        }
    }
}
