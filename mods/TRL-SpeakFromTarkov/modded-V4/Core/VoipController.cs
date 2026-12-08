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
        public BotVoiceBridge botVoiceBridge { get; private set; } = null!;
        private SftNetwork network = null!;
        private VoipHUD hud = null!;
        public InRaidVoipHUD inRaidHud { get; private set; } = null!;
        public VoiceCalibrationHUD calibrationHud { get; private set; } = null!;
        public PlayerVolumeMixerHUD playerMixerHud { get; private set; } = null!;
        public WalkieTalkieHandController? radioHandController { get; private set; }
        public RadioSquelchPlayer? radioSquelch { get; private set; }
        private bool _wasRadioTxHeld = false;
        private bool _isRadioToggledInHand = false;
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
            
            int sampleRate = VoIPPlugin.SampleRate.Value;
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
            processor.botVoiceBridge = botVoiceBridge;
            // Carrega estado persistente de Mute do F12 (salvo entre raids e reinícios — v1.9.0)
            if (VoIPPlugin.IsMuted != null)
            {
                processor.IsMuted = VoIPPlugin.IsMuted.Value;
            }
            
            var echoGo = new GameObject("SftEchoSpeaker");
            echoGo.transform.SetParent(this.transform);
            echoSpeaker = echoGo.AddComponent<RemoteSpeaker>();
            echoSpeaker.Initialize(sampleRate, frameSize, 0f); // 2D Audio for Echo
            echoSpeaker.SetRadioCarrierMixEnabled(true); // Libera estática Bandpass no eco para paridade com o que outros jogadores ouvem (v1.10.4)
            
            hud = gameObject.AddComponent<VoipHUD>();
            hud.Initialize();
            hud.Processor = processor;

            inRaidHud = gameObject.AddComponent<InRaidVoipHUD>();
            inRaidHud.Initialize();
            inRaidHud.Processor = processor;

            calibrationHud = gameObject.AddComponent<VoiceCalibrationHUD>();
            calibrationHud.Initialize();
            calibrationHud.Processor = processor;
            
            playerMixerHud = gameObject.AddComponent<PlayerVolumeMixerHUD>();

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
            processor.OnOpusDataEncoded += (opusData, voiceLevel) => {
                // Roda na THREAD DE CAPTURA. Broadcast apenas ENFILEIRA; a transmissão acontece no
                // Update do SftNetwork (main thread), porque FikaClient/FikaServer serializam todos
                // os envios num único NetDataWriter de instância sem lock — enviar daqui corromperia
                // esse buffer compartilhado e colocaria um datagrama malformado na rede.
                bool isRadioTx = processor.IsRadioPTTActive && CurrentChannel == 0 && RadioEquipmentManager.LocalHasRadioCached;
                if (isRadioTx)
                {
                    // Dupla Transmissão: envia no Canal 3 (Rádio 2D global) + Canal 0 (Proximidade 3D)
                    // para que aliados com rádio ouçam à distância e inimigos/bots próximos ouçam em 3D.
                    network.Broadcast(opusData, RadioEquipmentManager.RadioChannelId, voiceLevel);
                    network.Broadcast(opusData, 0, voiceLevel);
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
            
            VoIPPlugin.Log.LogInfo("[SFT] MenuUIScene carregado com sucesso. Agendando abertura limpa do microfone em 1.0s (pós-Vivox)...");
            StartCoroutine(DelayedStartVoipCaptureCo());
        }

        private System.Collections.IEnumerator DelayedStartVoipCaptureCo()
        {
            // Margem de segurança de 3.0s após a UI do menu carregar completamente
            yield return new WaitForSecondsRealtime(3.0f);

            // No Menu Principal, NÃO ativamos o microfone automaticamente!
            // O microfone permanece DESLIGADO até o jogador Criar ou Entrar em um Canal no MenuVoipHUD.
            VoIPPlugin.Log.LogInfo("[SFT] Menu principal do Tarkov 100% carregado. Microfone mantido DESLIGADO no menu até entrar em um canal.");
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
            if (!isMenuLoaded) return;

            if (capturer != null)
            {
                VoIPPlugin.Log.LogInfo($"[SFT] Mudança de microfone solicitada para: '{newDevice}'");
                capturer.StopCapture();
                capturer.StartCapture(newDevice);
            }
        }
        
        public void ToggleModState(bool isEnabled)
        {
            if (isEnabled)
            {
                VoIPPlugin.Log.LogInfo("[SFT] Mod de voz reativado no F12.");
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
            if (hud != null) hud.CurrentChannel = CurrentChannel;
            if (inRaidHud != null) inRaidHud.CurrentChannel = CurrentChannel;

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
                    Singleton<EFT.GameWorld>.Instance.GetType().Name.IndexOf("Hideout", StringComparison.OrdinalIgnoreCase) < 0 &&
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
                            _wasRadioTxHeld = true;
                            float openDelay = VoIPPlugin.RadioOpenBlipDelay != null ? VoIPPlugin.RadioOpenBlipDelay.Value : 0f;
                            radioSquelch?.BeginTransmission(openDelay);
                            radioHandController?.SetTransmittingPose(true);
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
                        _isRadioToggledInHand = !_isRadioToggledInHand;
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
                ResetRadioState();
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
            _capsWasDown = false;
            _capsHoldTriggered = false;
            RadioEquipmentManager.IsRadioPoweredOn = true;
            radioSquelch?.ResetState();
            radioHandController?.ForceReset();
            RadioEquipmentManager.ResetCache();
        }
        
        public void Cleanup()
        {
            capturer?.StopCapture();
            network?.StopSession();
        }
        
        void OnDestroy()
        {
            Cleanup();
        }
    }
}
