using BepInEx;
using System;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TRL_SpeakFromTarkov
{
    [BepInPlugin("trl.speakfromtarkov", "TRL-SpeakFromTarkov", "1.13.0")]
    [BepInDependency("com.fika.core", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("me.sol.sain", BepInDependency.DependencyFlags.SoftDependency)]
    public class VoIPPlugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log = null!;

        public static ConfigEntry<string> MicrophoneDevice { get; private set; } = null!;
        public static string[] MicrophoneNames { get; private set; } = null!;
        public static System.Collections.Generic.Dictionary<string, string> MicRealNames = new System.Collections.Generic.Dictionary<string, string>();
        public static ConfigEntry<bool> EnableMod { get; private set; } = null!;
        public static ConfigEntry<bool> IsMuted { get; private set; } = null!;
        public static ConfigEntry<string> TransmissionMode { get; private set; } = null!;
        public static readonly string[] TransmissionModeOptions = new string[]
        {
            "VAD (Voice Activity Detection)",
            "PTT (Push-to-Talk)",
            "Open (Always On)"
        };

        public static TRL_SpeakFromTarkov.Audio.VoipProcessor.VoipMode ParseVoipMode(string modeStr)
        {
            if (string.IsNullOrEmpty(modeStr)) return TRL_SpeakFromTarkov.Audio.VoipProcessor.VoipMode.VAD;
            if (modeStr.StartsWith("PTT", StringComparison.OrdinalIgnoreCase)) return TRL_SpeakFromTarkov.Audio.VoipProcessor.VoipMode.PTT;
            if (modeStr.StartsWith("Open", StringComparison.OrdinalIgnoreCase)) return TRL_SpeakFromTarkov.Audio.VoipProcessor.VoipMode.Open;
            return TRL_SpeakFromTarkov.Audio.VoipProcessor.VoipMode.VAD;
        }

        public static string GetVoipModeString(TRL_SpeakFromTarkov.Audio.VoipProcessor.VoipMode mode)
        {
            switch (mode)
            {
                case TRL_SpeakFromTarkov.Audio.VoipProcessor.VoipMode.PTT: return TransmissionModeOptions[1];
                case TRL_SpeakFromTarkov.Audio.VoipProcessor.VoipMode.Open: return TransmissionModeOptions[2];
                default: return TransmissionModeOptions[0];
            }
        }
        public static ConfigEntry<float> VADThreshold { get; private set; } = null!;
        public static ConfigEntry<bool> EnableEcho { get; private set; } = null!;
        public static ConfigEntry<float> EchoDelay { get; private set; } = null!;
        public static ConfigEntry<float> EchoVolume { get; private set; } = null!;
        public static ConfigEntry<float> MicGain { get; private set; } = null!;
        public static ConfigEntry<int> SampleRate { get; private set; } = null!;
        public static ConfigEntry<float> NetworkJitterBufferMs { get; private set; } = null!;
        
        // Studio Quality configs
        public static ConfigEntry<int> OpusBitrate { get; private set; } = null!;
        public static ConfigEntry<int> OpusComplexity { get; private set; } = null!;
        public static ConfigEntry<bool> OpusFEC { get; private set; } = null!;
        public static ConfigEntry<bool> EnableAGC { get; private set; } = null!;
        public static ConfigEntry<bool> EnableLimiter { get; private set; } = null!;
        public static ConfigEntry<float> LPFCutoff { get; private set; } = null!;
        public static ConfigEntry<float> MaxHearingDistance { get; private set; } = null!;
        public static ConfigEntry<float> OutputVolume { get; private set; } = null!;
        public static ConfigEntry<bool> EnableOcclusion { get; private set; } = null!;
        public static ConfigEntry<bool> EnableNativeReverb { get; private set; } = null!;

        // Bot Interaction
        public static ConfigEntry<bool> EnableBotInteraction { get; private set; } = null!;
        public static ConfigEntry<float> BotVoiceDebugVolume { get; private set; } = null!;

        // Walkie-Talkie (R-12 Radio)
        public static ConfigEntry<bool> EnableWalkieTalkie { get; private set; } = null!;
        public static ConfigEntry<KeyboardShortcut> RadioPushToTalkKey { get; private set; } = null!;
        public static ConfigEntry<KeyboardShortcut> RadioPowerToggleKey { get; private set; } = null!;
        public static ConfigEntry<bool> AllowRadioInPocketsOrRig { get; private set; } = null!;
        public static ConfigEntry<bool> RadioBlockAdsAndFire { get; private set; } = null!;
        public static ConfigEntry<float> RadioVolume { get; private set; } = null!;
        public static ConfigEntry<float> RadioVoiceDistortion { get; private set; } = null!;
        public static ConfigEntry<float> RadioSquelchVolume { get; private set; } = null!;
        public static ConfigEntry<float> RadioCarrierStaticVolume { get; private set; } = null!;
        public static ConfigEntry<float> RadioCarrierStaticLowCutHz { get; private set; } = null!;
        public static ConfigEntry<float> RadioCarrierStaticHighCutHz { get; private set; } = null!;
        public static ConfigEntry<float> RadioOpenBlipDelay { get; private set; } = null!;
        public static ConfigEntry<float> RadioCloseBlipDelay { get; private set; } = null!;
        public static ConfigEntry<bool> RadioCalibrateRaised { get; private set; } = null!;
        public static ConfigEntry<float> RadioHandPosX { get; private set; } = null!;
        public static ConfigEntry<float> RadioHandPosY { get; private set; } = null!;
        public static ConfigEntry<float> RadioHandPosZ { get; private set; } = null!;
        public static ConfigEntry<float> RadioHandRotX { get; private set; } = null!;
        public static ConfigEntry<float> RadioHandRotY { get; private set; } = null!;
        public static ConfigEntry<float> RadioHandRotZ { get; private set; } = null!;
        public static ConfigEntry<float> RadioHandScale { get; private set; } = null!;
        // Posição do braço/mão esquerda + articulação dos dedos (v1.8.6)
        public static ConfigEntry<float> RadioArmOffsetX { get; private set; } = null!;
        public static ConfigEntry<float> RadioArmOffsetY { get; private set; } = null!;
        public static ConfigEntry<float> RadioArmOffsetZ { get; private set; } = null!;
        public static ConfigEntry<float> RadioWristRotX { get; private set; } = null!;
        public static ConfigEntry<float> RadioWristRotY { get; private set; } = null!;
        public static ConfigEntry<float> RadioWristRotZ { get; private set; } = null!;
        // Pose de transmissão ativa (braço + pulso + dedo indicador + suavização orgânica — v1.9.2)
        public static ConfigEntry<float> RadioTxTalkOffsetX { get; private set; } = null!;
        public static ConfigEntry<float> RadioTxTalkOffsetY { get; private set; } = null!;
        public static ConfigEntry<float> RadioTxTalkOffsetZ { get; private set; } = null!;
        public static ConfigEntry<float> RadioTxWristRotX { get; private set; } = null!;
        public static ConfigEntry<float> RadioTxWristRotY { get; private set; } = null!;
        public static ConfigEntry<float> RadioTxWristRotZ { get; private set; } = null!;
        public static ConfigEntry<float> RadioTxIndexPress { get; private set; } = null!;
        public static ConfigEntry<float> RadioTxSmoothTime { get; private set; } = null!;
        public static ConfigEntry<float> RadioFingersCurl { get; private set; } = null!;
        public static ConfigEntry<float> RadioThumbCurl { get; private set; } = null!;
        public static ConfigEntry<float> RadioThumbSpread { get; private set; } = null!;
        // Eixos individuais X/Y/Z por dedo da mão esquerda (v1.8.12)
        public static ConfigEntry<float> RadioThumbRotX { get; private set; } = null!;
        public static ConfigEntry<float> RadioIndexRotX { get; private set; } = null!;
        public static ConfigEntry<float> RadioIndexRotY { get; private set; } = null!;
        public static ConfigEntry<float> RadioIndexRotZ { get; private set; } = null!;
        public static ConfigEntry<float> RadioMiddleRotX { get; private set; } = null!;
        public static ConfigEntry<float> RadioMiddleRotY { get; private set; } = null!;
        public static ConfigEntry<float> RadioMiddleRotZ { get; private set; } = null!;
        public static ConfigEntry<float> RadioRingRotX { get; private set; } = null!;
        public static ConfigEntry<float> RadioRingRotY { get; private set; } = null!;
        public static ConfigEntry<float> RadioRingRotZ { get; private set; } = null!;
        public static ConfigEntry<float> RadioPinkyRotX { get; private set; } = null!;
        public static ConfigEntry<float> RadioPinkyRotY { get; private set; } = null!;
        public static ConfigEntry<float> RadioPinkyRotZ { get; private set; } = null!;

        // CONFIGURAÇÃO IDEAL: KeyboardShortcut
        public static ConfigEntry<KeyboardShortcut> PushToTalkKey { get; private set; } = null!;
        public static ConfigEntry<KeyboardShortcut> ToggleModeKey { get; private set; } = null!;
        public static ConfigEntry<KeyboardShortcut> MuteKey { get; private set; } = null!;
        public static ConfigEntry<KeyboardShortcut> OpenSettingsKey { get; private set; } = null!;
        public static ConfigEntry<bool> EnableInRaidVoipHUD { get; private set; } = null!;
        public static ConfigEntry<TRL_SpeakFromTarkov.UI.HudVisibilityMode> HudVisibility { get; private set; } = null!;
        public static ConfigEntry<float> ShiftStancePanelX { get; private set; } = null!;
        public static ConfigEntry<float> InRaidHUDOffsetX { get; private set; } = null!;
        public static ConfigEntry<float> InRaidHUDOffsetY { get; private set; } = null!;
        public static ConfigEntry<bool> EnableDebugVoipHUD { get; private set; } = null!;

        // Calibração de Voz Personalizada (Wizard)
        public static ConfigEntry<float> WhisperThreshold { get; private set; } = null!;
        public static ConfigEntry<float> NormalThreshold { get; private set; } = null!;
        public static ConfigEntry<float> LoudThreshold { get; private set; } = null!;
        public static ConfigEntry<KeyboardShortcut> OpenCalibrationKey { get; private set; } = null!;

        public static ConfigEntry<bool> EnableDebugLogs { get; private set; } = null!;
        public static bool IsAudioDebugActive { get; set; } = false;

        public static ConfigEntry<float> VADDecayTime { get; private set; } = null!;
        public static ConfigEntry<float> MaxAudioLevel { get; private set; } = null!;

        // Filtros de áudio
        public static ConfigEntry<float> HPFCutoff          { get; private set; } = null!;
        public static ConfigEntry<float> NoiseGateThreshold { get; private set; } = null!;
        public static ConfigEntry<float> NoiseGateHoldMs    { get; private set; } = null!;

        public static ConfigEntry<bool> UseRNNoise          { get; private set; } = null!;
        public static ConfigEntry<float> RNNoiseVADThreshold { get; private set; } = null!;
        public static ConfigEntry<float> RNNoiseGateHoldMs    { get; private set; } = null!;
        public static ConfigEntry<int> RNNoiseLatency       { get; private set; } = null!;

        public static int FrameSize => (int)Math.Round(SampleRate.Value * 0.040);

        [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto, SetLastError = true)]
        private static extern IntPtr LoadLibrary(string libname);

        void Awake()
        {
            Log = base.Logger;
            // Versão vem do BepInPlugin (fonte canônica) — hardcodar aqui já fez o log mentir
            // sobre a build em campo, e a paridade de versão entre peers é diagnóstico crítico
            // de rede (o hash do pacote deriva do nome do tipo, não da versão).
            Log.LogInfo($"[SFT] Iniciando TRL-SpeakFromTarkov v{Info.Metadata.Version}...");

            bool isHeadless = Fika.Core.Main.Utils.FikaBackendUtils.IsHeadless;

            if (!isHeadless)
            {
                // Carrega explicitamente a rnnoise.dll da pasta do plugin (apenas em clientes com captura de áudio)
                try
                {
                    string assemblyFolder = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                    string dllPath = System.IO.Path.Combine(assemblyFolder, "rnnoise.dll");
                    if (System.IO.File.Exists(dllPath))
                    {
                        IntPtr hLib = LoadLibrary(dllPath);
                        if (hLib != IntPtr.Zero)
                            Log.LogInfo($"[SFT] rnnoise.dll carregada com sucesso via LoadLibrary: {dllPath}");
                        else
                            Log.LogWarning($"[SFT] Falha ao carregar rnnoise.dll via LoadLibrary (Erro: {System.Runtime.InteropServices.Marshal.GetLastWin32Error()}): {dllPath}");
                    }
                    else
                    {
                        Log.LogWarning($"[SFT] rnnoise.dll nao encontrada na pasta do plugin: {dllPath}");
                    }
                }
                catch (Exception ex)
                {
                    Log.LogError($"[SFT] Erro ao carregar rnnoise.dll: {ex.Message}");
                }

                if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
                    Application.RequestUserAuthorization(UserAuthorization.Microphone);

                var rawMics = Microphone.devices.Length > 0 ? Microphone.devices : new string[] { "Nenhum microfone detectado" };
                MicrophoneNames = new string[rawMics.Length];
                
                for (int i = 0; i < rawMics.Length; i++)
                {
                    string realName = rawMics[i];
                    string displayName = realName;
                    if (displayName.Length > 40)
                    {
                        displayName = displayName.Substring(0, 37) + "...";
                    }
                    
                    // Em caso de colisão de nomes truncados
                    int suffix = 1;
                    string originalDisplay = displayName;
                    while (MicRealNames.ContainsKey(displayName))
                    {
                        displayName = originalDisplay + " (" + suffix + ")";
                        suffix++;
                    }

                    MicRealNames[displayName] = realName;
                    MicrophoneNames[i] = displayName;
                }
            }
            else
            {
                // No servidor Headless não há microfone nem captura local; evita LoadLibrary(rnnoise.dll)
                // e chamadas desnecessárias à API de áudio da Unity em modo -nographics.
                MicrophoneNames = new string[] { "Headless (No Microphone)" };
                MicRealNames[MicrophoneNames[0]] = MicrophoneNames[0];
            }

            var micList = new AcceptableValueList<string>(MicrophoneNames);
            MicrophoneDevice = Config.Bind("General", "Microphone Device", MicrophoneNames[0], new ConfigDescription("Select the active microphone device.", micList));
            MicrophoneDevice.SettingChanged += (sender, args) =>
            {
                if (TRL_SpeakFromTarkov.Core.VoipController.Instance != null)
                {
                    TRL_SpeakFromTarkov.Core.VoipController.Instance.OnMicrophoneChanged(GetSelectedMicrophone());
                }
            };

            EnableMod = Config.Bind("General", "Voice Mod", true, "If disabled, completely turns off voice capture and playback (as if the mod was not installed).");
            EnableMod.SettingChanged += (sender, args) =>
            {
                if (TRL_SpeakFromTarkov.Core.VoipController.Instance != null)
                {
                    TRL_SpeakFromTarkov.Core.VoipController.Instance.ToggleModState(EnableMod.Value);
                }
            };
            IsMuted = Config.Bind("General", "Microphone Muted", false,
                "Persistent mute state toggled by Mute Key (Ctrl+M). Saved across raids and game restarts.");
            IsMuted.SettingChanged += (sender, args) =>
            {
                if (TRL_SpeakFromTarkov.Core.VoipController.Instance?.processor != null)
                {
                    TRL_SpeakFromTarkov.Core.VoipController.Instance.processor.IsMuted = IsMuted.Value;
                }
            };
            
            var modeList = new AcceptableValueList<string>(TransmissionModeOptions);
            TransmissionMode = Config.Bind("General", "Transmission Mode", TransmissionModeOptions[0],
                new ConfigDescription("Select voice transmission mode: VAD (Voice Activity Detection), PTT (Push-to-Talk) or Open (Always On).", modeList));
            TransmissionMode.SettingChanged += (sender, args) =>
            {
                if (TRL_SpeakFromTarkov.Core.VoipController.Instance != null && TRL_SpeakFromTarkov.Core.VoipController.Instance.processor != null)
                {
                    TRL_SpeakFromTarkov.Core.VoipController.Instance.processor.CurrentMode = ParseVoipMode(TransmissionMode.Value);
                }
            };
            MicGain = Config.Bind("General", "Microphone Gain", 1.0f,
                new ConfigDescription("Boosts raw audio input BEFORE filters and noise gate. Default: 1.0"));
            OutputVolume = Config.Bind("General", "Output Volume", 1.0f,
                new ConfigDescription("Adjusts final output volume heard by peers (does not affect filters). Default: 1.0",
                    new AcceptableValueRange<float>(0.1f, 5.0f)));
            SampleRate = Config.Bind("General", "Sample Rate", 48000);

            // Shortcuts & Controls
            PushToTalkKey = Config.Bind("Shortcuts & Controls", "Push To Talk Key", new KeyboardShortcut(KeyCode.V), "PTT shortcut key (e.g. V)");
            ToggleModeKey = Config.Bind("Shortcuts & Controls", "Toggle Mode Key", new KeyboardShortcut(KeyCode.P), "Toggle transmission mode shortcut key");
            MuteKey = Config.Bind("Shortcuts & Controls", "Mute Key", new KeyboardShortcut(KeyCode.M, KeyCode.LeftControl), "Mute microphone shortcut key");
            OpenSettingsKey = Config.Bind("Shortcuts & Controls", "Open Settings Panel Key", new KeyboardShortcut(KeyCode.P, KeyCode.LeftAlt), "Shortcut key to open/close the TRL SpeakFromTarkov Settings Panel (Default: Alt + P).");

            // UI / HUD Settings
            EnableInRaidVoipHUD = Config.Bind("UI / HUD Settings", "In-Raid VOIP HUD", true, "Displays thin vertical VOIP bar in-raid positioned to the left of the stance panel (BattleStancePanel).");
            HudVisibility = Config.Bind("UI / HUD Settings", "HUD Visibility", TRL_SpeakFromTarkov.UI.HudVisibilityMode.VoiceActivity,
                "Controls when the in-raid VOIP bar is displayed:\n• Hidden: Never visible\n• AlwaysVisible: Constantly visible during raid\n• SyncHUD: Synchronizes 1:1 with vanilla game HUD autohide\n• VoiceActivity: Automatically appears when voice is captured (RNNoise/VAD).");
            ShiftStancePanelX = Config.Bind("UI / HUD Settings", "Vanilla Stance Panel Offset X (Pixels)", 15f,
                new ConfigDescription("Shifts original EFT stance panel (stamina/pose) to the right on X axis to make room on screen edge. Default: 15px",
                    new AcceptableValueRange<float>(-50f, 150f)));
            InRaidHUDOffsetX = Config.Bind("UI / HUD Settings", "In-Raid HUD Offset X (Pixels)", 0f,
                new ConfigDescription("Horizontal offset for in-raid VOIP bar (X). Positive = Right, Negative = Left.",
                    new AcceptableValueRange<float>(-300f, 300f)));
            InRaidHUDOffsetY = Config.Bind("UI / HUD Settings", "In-Raid HUD Offset Y (Pixels)", 0f,
                new ConfigDescription("Vertical offset for in-raid VOIP bar (Y). Positive = Down, Negative = Up.",
                    new AcceptableValueRange<float>(-300f, 300f)));

            // Voice Calibration Wizard (English Interface & Manual F12 Sliders)
            OpenCalibrationKey = Config.Bind("Voice Calibration", "Open Calibration Wizard Shortcut", new KeyboardShortcut(KeyCode.F8), "Shortcut key to open the interactive Voice Calibration Wizard.");
            WhisperThreshold = Config.Bind("Voice Calibration", "Whisper Threshold (Notch 1)", 0.015f,
                new ConfigDescription("Calibrated RMS sensitivity threshold for Whisper (Level 1). Can be fine-tuned manually.",
                    new AcceptableValueRange<float>(0.001f, 0.300f)));
            NormalThreshold = Config.Bind("Voice Calibration", "Normal Voice Threshold (Notch 2)", 0.060f,
                new ConfigDescription("Calibrated RMS sensitivity threshold for Normal Voice (Level 2). Can be fine-tuned manually.",
                    new AcceptableValueRange<float>(0.002f, 0.400f)));
            LoudThreshold = Config.Bind("Voice Calibration", "Loud Voice Threshold (Max Ceiling)", 0.180f,
                new ConfigDescription("Calibrated RMS sensitivity threshold for Loud Voice / Shouting (Level 3). Can be fine-tuned manually.",
                    new AcceptableValueRange<float>(0.005f, 0.500f)));

            // Audio Filters & DSP
            UseRNNoise         = Config.Bind("Audio Filters & DSP", "RNNoise Suppressor", true,
                new ConfigDescription("Enables RNNoise neural network noise suppression. If disabled, uses classic filters (HPF+Gate). Default: true"));
            RNNoiseVADThreshold = Config.Bind("Audio Filters & DSP", "RNNoise VAD Threshold", 0.35f,
                new ConfigDescription("RNNoise voice detection probability threshold. Higher values require clearer speech.",
                    new AcceptableValueRange<float>(0.0f, 1.0f)));
            RNNoiseGateHoldMs  = Config.Bind("Audio Filters & DSP", "RNNoise Hold Time (ms)", 150f,
                new ConfigDescription("Time channel stays open after speech stops with RNNoise.",
                    new AcceptableValueRange<float>(50f, 500f)));
            RNNoiseLatency     = Config.Bind("Audio Filters & DSP", "RNNoise Queue Latency (Samples)", 960,
                new ConfigDescription("Initial queue latency size in samples (960 = 20ms aligned).",
                    new AcceptableValueRange<int>(1, 4096)));
            VADThreshold       = Config.Bind("Audio Filters & DSP", "VAD Sensitivity Threshold", 0.005f, "Sensitivity threshold for VAD voice activation.");
            VADDecayTime       = Config.Bind("Audio Filters & DSP", "VAD Decay Time (s)", 0.7f);
            MaxAudioLevel      = Config.Bind("Audio Filters & DSP", "Max Audio Level Ceiling", 0.015f);
            EnableAGC          = Config.Bind("Audio Filters & DSP", "AGC (Automatic Gain Control)", false,
                new ConfigDescription("Normalizes voice volume smoothly, boosting whispers and limiting shouts. Default: false"));
            EnableLimiter      = Config.Bind("Audio Filters & DSP", "Audio Limiter", true,
                new ConfigDescription("Prevents audio clipping and protects listeners' ears from extreme shouting. Default: true"));
            HPFCutoff          = Config.Bind("Audio Filters & DSP", "HPF Cutoff (Hz)", 80f,
                new ConfigDescription("High-pass filter cutoff frequency. Removes low-frequency rumble (keyboard, desk clicks). Default: 80Hz",
                    new AcceptableValueRange<float>(20f, 500f)));
            LPFCutoff          = Config.Bind("Audio Filters & DSP", "LPF Cutoff (Hz)", 8000f,
                new ConfigDescription("Low-pass filter cutoff frequency. Removes harsh static and high-pitched noise. Default: 8000Hz",
                    new AcceptableValueRange<float>(3000f, 20000f)));
            NoiseGateThreshold = Config.Bind("Audio Filters & DSP", "Noise Gate Threshold", 0.008f,
                new ConfigDescription("Minimum RMS sensitivity to open noise gate. Default: 0.008",
                    new AcceptableValueRange<float>(0.001f, 0.1f)));
            NoiseGateHoldMs    = Config.Bind("Audio Filters & DSP", "Noise Gate Hold (ms)", 150f,
                new ConfigDescription("Time in ms noise gate stays open after speech stops. Default: 150ms",
                    new AcceptableValueRange<float>(50f, 500f)));

            // Network & 3D Audio
            EnableBotInteraction = Config.Bind("Network & 3D Audio", "Bot Reactivity", true,
                new ConfigDescription("If enabled, AI bots listen to player voice in 3D world and react/respond verbally. Default: true"));
            MaxHearingDistance = Config.Bind("Network & 3D Audio", "Max VOIP Hearing Distance (Meters)", 30f,
                new ConfigDescription("Maximum distance in meters where voice can be heard in 3D world. Default: 30m",
                    new AcceptableValueRange<float>(5f, 200f)));
            NetworkJitterBufferMs = Config.Bind("Network & 3D Audio", "Initial Jitter Buffer (ms)", 150f,
                new ConfigDescription("Buffered audio time before playback. Increase if audio stutters (e.g. 200, 300). Default: 150ms",
                    new AcceptableValueRange<float>(50f, 1000f)));
            OpusBitrate = Config.Bind("Network & 3D Audio", "Opus Bitrate (kbps)", 24000,
                new ConfigDescription("Audio quality and compression rate. 12000 = Basic, 24000 = Standard/Discord, 64000 = Crystal Clear. Default: 24000",
                    new AcceptableValueRange<int>(8000, 64000)));
            OpusComplexity = Config.Bind("Network & 3D Audio", "Encoder Complexity", 5,
                new ConfigDescription("Encoder CPU usage (0 = Lowest, 10 = Best Quality). Default: 5",
                    new AcceptableValueRange<int>(0, 10)));
            OpusFEC = Config.Bind("Network & 3D Audio", "Forward Error Correction (FEC)", false,
                new ConfigDescription("Enables redundancy for lossy networks to reconstruct lost audio packets. Default: false"));
            EnableOcclusion = Config.Bind("Network & 3D Audio", "Physical Wall Occlusion", true,
                new ConfigDescription("Muffles and attenuates voice audio when blocked by walls, doors or terrain. Default: true"));
            // AUD-015: roteia a voz de outros jogadores pelo mixer de áudio nativo do jogo
            // (BetterAudio.ObservedPlayerSpeechMixer), habilitando o reverb ambiental por sala/
            // corredor que o jogo já aplica via AudioMixerSnapshot. Toggle novo porque o efeito
            // de roteamento não foi validado em todos os mapas/ambientes em teste real ainda.
            EnableNativeReverb = Config.Bind("Network & 3D Audio", "Enable Native Reverb", true,
                new ConfigDescription("Routes remote player voice through the game's native audio mixer, applying room/corridor reverb automatically. Disable if you notice unexpected volume behavior. Default: true"));

            // Walkie-Talkie (R-12 Radio)
            EnableWalkieTalkie = Config.Bind("Walkie-Talkie (R-12)", "Enable Walkie-Talkie", true,
                new ConfigDescription("Enables long-range tactical radio communication when carrying an R-12 Rugged Field Radio. Default: true"));
            RadioPushToTalkKey = Config.Bind("Walkie-Talkie (R-12)", "Radio Push-to-Talk Key", new KeyboardShortcut(KeyCode.CapsLock),
                new ConfigDescription("Tap to raise/stow the R-12 in your left hand; hold to transmit across the map. Default: CapsLock"));
            RadioPowerToggleKey = Config.Bind("Walkie-Talkie (R-12)", "Radio Power Toggle Key", new KeyboardShortcut(KeyCode.CapsLock, KeyCode.LeftControl),
                new ConfigDescription("Toggles the R-12 Walkie-Talkie power ON/OFF with mechanical click + half-animation. Default: Ctrl + CapsLock"));
            AllowRadioInPocketsOrRig = Config.Bind("Walkie-Talkie (R-12)", "Allow in Pockets / Rig", false,
                new ConfigDescription("If false (default), the R-12 must be equipped in a Special Slot. If true, also works in Pockets or Tactical Rig."));
            RadioBlockAdsAndFire = Config.Bind("Walkie-Talkie (R-12)", "Block ADS & Fire While Holding Radio", true,
                new ConfigDescription("When enabled (default), aiming (ADS) and firing your weapon are blocked while the R-12 Walkie-Talkie is equipped in your left hand."));
            RadioVolume = Config.Bind("Walkie-Talkie (R-12)", "Radio Volume", 1.0f,
                new ConfigDescription("Incoming Walkie-Talkie audio volume multiplier. Default: 1.0",
                    new AcceptableValueRange<float>(0.1f, 2.0f)));
            RadioVoiceDistortion = Config.Bind("Walkie-Talkie (R-12)", "Radio Voice Distortion", 0.50f,
                new ConfigDescription("Radio voice grit/distortion applied only to speech (zero background hiss when silent). Default: 0.50",
                    new AcceptableValueRange<float>(0.0f, 1.0f)));
            RadioSquelchVolume = Config.Bind("Walkie-Talkie (R-12)", "Radio Squelch Volume", 0.10f,
                new ConfigDescription("Volume of PTT open/close radio squelch blips. Default: 0.10",
                    new AcceptableValueRange<float>(0.0f, 1.0f)));
            RadioCarrierStaticVolume = Config.Bind("Walkie-Talkie (R-12)", "Radio Carrier Static Volume", 0.25f,
                new ConfigDescription("Volume of Bandpass-filtered carrier static (with voice sidechain ducking) while the radio is keyed. Default: 0.25",
                    new AcceptableValueRange<float>(0.0f, 1.0f)));
            RadioCarrierStaticLowCutHz = Config.Bind("Walkie-Talkie (R-12)", "Carrier Static Low Cut (Hz)", 480f,
                new ConfigDescription("High-pass cutoff frequency (Hz) for the radio carrier static Bandpass filter. Lower = deeper rumble. Default: 480Hz",
                    new AcceptableValueRange<float>(100f, 1500f)));
            RadioCarrierStaticHighCutHz = Config.Bind("Walkie-Talkie (R-12)", "Carrier Static High Cut (Hz)", 2300f,
                new ConfigDescription("Low-pass cutoff frequency (Hz) for the radio carrier static Bandpass filter. Lower = darker, higher = crisper hiss. Default: 2300Hz",
                    new AcceptableValueRange<float>(600f, 6000f)));
            RadioOpenBlipDelay = Config.Bind("Walkie-Talkie (R-12)", "Open Blip Delay (s)", 0.0f,
                new ConfigDescription("Optional extra delay (s) after starting TX hold to play the open double-blip. Default: 0.0 (immediate).",
                    new AcceptableValueRange<float>(0.0f, 1.5f)));
            RadioCloseBlipDelay = Config.Bind("Walkie-Talkie (R-12)", "Close Blip Delay (s)", 0.0f,
                new ConfigDescription("Optional extra delay (s) after releasing TX hold to play the close double-blip. Default: 0.0 (immediate).",
                    new AcceptableValueRange<float>(0.0f, 1.5f)));

            // Calibração do modelo 3D na mão esquerda (defaults calibrados do .cfg — v1.9.1)
            RadioCalibrateRaised = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Keep Radio Raised (Calibrate)", false,
                new ConfigDescription("Keeps the R-12 raised in your left hand so you can adjust Pos/Rot/Scale live in F12."));
            RadioHandPosX = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Hand Pos X", -0.13f,
                new ConfigDescription("Local X offset on LeftPalm.", new AcceptableValueRange<float>(-0.30f, 0.30f)));
            RadioHandPosY = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Hand Pos Y", -0.05f,
                new ConfigDescription("Local Y offset on LeftPalm.", new AcceptableValueRange<float>(-0.30f, 0.30f)));
            RadioHandPosZ = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Hand Pos Z", 0.06f,
                new ConfigDescription("Local Z offset on LeftPalm.", new AcceptableValueRange<float>(-0.30f, 0.30f)));
            RadioHandRotX = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Hand Rot X", 80f,
                new ConfigDescription("Local X rotation (degrees).", new AcceptableValueRange<float>(-180f, 180f)));
            RadioHandRotY = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Hand Rot Y", -125f,
                new ConfigDescription("Local Y rotation (degrees).", new AcceptableValueRange<float>(-180f, 180f)));
            RadioHandRotZ = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Hand Rot Z", -90f,
                new ConfigDescription("Local Z rotation (degrees).", new AcceptableValueRange<float>(-180f, 180f)));
            RadioHandScale = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Hand Scale", 1.0f,
                new ConfigDescription("Scale multiplier for the R-12 in hand.", new AcceptableValueRange<float>(0.2f, 2.5f)));

            // Posição da mão esquerda relativa à câmera + pose de transmissão (v1.9.1)
            RadioArmOffsetX = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Arm Offset Right (X)", -0.05f,
                new ConfigDescription("Shifts the entire left hand horizontally relative to the camera (meters).", new AcceptableValueRange<float>(-0.25f, 0.25f)));
            RadioArmOffsetY = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Arm Offset Up (Y)", 0.05f,
                new ConfigDescription("Shifts the entire left hand vertically relative to the camera (meters).", new AcceptableValueRange<float>(-0.25f, 0.25f)));
            RadioArmOffsetZ = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Arm Offset Camera (Z)", 0.0f,
                new ConfigDescription("Moves the entire left hand closer to (< 0) or further from (> 0) the camera (meters).", new AcceptableValueRange<float>(-0.30f, 0.30f)));
            RadioWristRotX = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Wrist Rot X", 0.0f,
                new ConfigDescription("Additive X rotation of the left wrist/palm (degrees).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioWristRotY = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Wrist Rot Y", 41f,
                new ConfigDescription("Additive Y rotation of the left wrist/palm (degrees).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioWristRotZ = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Wrist Rot Z", 46f,
                new ConfigDescription("Additive Z rotation of the left wrist/palm (degrees).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioTxTalkOffsetX = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "TX Talk Offset Right (X)", 0.05f,
                new ConfigDescription("Extra X offset applied while holding PTT to talk (+0.05 on press, returns on release).", new AcceptableValueRange<float>(-0.20f, 0.20f)));
            RadioTxTalkOffsetY = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "TX Talk Offset Up (Y)", -0.05f,
                new ConfigDescription("Extra Y offset applied while holding PTT to talk (-0.05 on press, returns on release).", new AcceptableValueRange<float>(-0.20f, 0.20f)));
            RadioTxTalkOffsetZ = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "TX Talk Offset Camera (Z)", 0.05f,
                new ConfigDescription("Extra Z camera offset applied while holding PTT to talk (+0.05 on press, returns on release).", new AcceptableValueRange<float>(-0.20f, 0.20f)));
            RadioTxWristRotX = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "TX Talk Offset Wrist Rot X", 0.0f,
                new ConfigDescription("Extra X wrist rotation (degrees) applied while holding PTT to talk, returns smoothly on release.", new AcceptableValueRange<float>(-90f, 90f)));
            RadioTxWristRotY = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "TX Talk Offset Wrist Rot Y", 0.0f,
                new ConfigDescription("Extra Y wrist rotation (degrees) applied while holding PTT to talk, returns smoothly on release.", new AcceptableValueRange<float>(-90f, 90f)));
            RadioTxWristRotZ = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "TX Talk Offset Wrist Rot Z", 0.0f,
                new ConfigDescription("Extra Z wrist rotation (degrees) applied while holding PTT to talk, returns smoothly on release.", new AcceptableValueRange<float>(-90f, 90f)));
            RadioTxIndexPress = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "TX Index Press (Deg)", -5.0f,
                new ConfigDescription("Extra curl delta applied to Index Curl (Z) while holding PTT (-5.0 on press, returns on release).", new AcceptableValueRange<float>(-45f, 45f)));
            RadioTxSmoothTime = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "TX Transition Smoothness (s)", 0.14f,
                new ConfigDescription("Organic spring-damped transition time (seconds) when pressing/releasing PTT. Higher = slower, heavier human arm movement. Default: 0.14s", new AcceptableValueRange<float>(0.03f, 0.40f)));
            RadioFingersCurl = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "00. All 4 Fingers Curl (Z)", -2.0f,
                new ConfigDescription("Global curl added to Index, Middle, Ring and Pinky fingers (degrees per phalanx).", new AcceptableValueRange<float>(-60f, 90f)));
            RadioThumbRotX = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "01. Thumb Rot X", 9.0f,
                new ConfigDescription("Left thumb X rotation (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioThumbSpread = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "01. Thumb Spread (Y)", 20.0f,
                new ConfigDescription("Left thumb Y spread/rotation (degrees).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioThumbCurl = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "01. Thumb Curl (Z)", 10.0f,
                new ConfigDescription("Left thumb Z curl onto the side PTT button (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));

            RadioIndexRotX = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "02. Index Rot X", 0.0f,
                new ConfigDescription("Left index finger X rotation (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioIndexRotY = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "02. Index Spread (Y)", -2.0f,
                new ConfigDescription("Left index finger Y spread (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioIndexRotZ = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "02. Index Curl (Z)", 22.0f,
                new ConfigDescription("Left index finger Z curl (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));

            RadioMiddleRotX = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "03. Middle Rot X", 10.0f,
                new ConfigDescription("Left middle finger X rotation (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioMiddleRotY = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "03. Middle Spread (Y)", 5.0f,
                new ConfigDescription("Left middle finger Y spread (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioMiddleRotZ = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "03. Middle Curl (Z)", 3.0f,
                new ConfigDescription("Left middle finger Z curl (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));

            RadioRingRotX = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "04. Ring Rot X", 0.0f,
                new ConfigDescription("Left ring finger X rotation (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioRingRotY = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "04. Ring Spread (Y)", 2.0f,
                new ConfigDescription("Left ring finger Y spread (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioRingRotZ = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "04. Ring Curl (Z)", 1.0f,
                new ConfigDescription("Left ring finger Z curl (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));

            RadioPinkyRotX = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "05. Pinky Rot X", 0.0f,
                new ConfigDescription("Left pinky finger X rotation (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioPinkyRotY = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "05. Pinky Spread (Y)", -3.0f,
                new ConfigDescription("Left pinky finger Y spread (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioPinkyRotZ = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "05. Pinky Curl (Z)", 4.0f,
                new ConfigDescription("Left pinky finger Z curl (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));

            // Debug (Unified Section)
            EnableEcho = Config.Bind("Debug", "Local Echo Loopback", false, "If enabled, plays back your own voice locally for microphone testing. Default: false");
            EchoDelay = Config.Bind("Debug", "Echo Delay (s)", 0.0f, "Echo loopback delay in seconds (0.0 = instant real-time feedback).");
            EchoVolume = Config.Bind("Debug", "Echo Volume", 1.0f, "Volume level of local echo loopback (0.0 to 1.0).");
            EnableDebugVoipHUD = Config.Bind("Debug", "Profiler / Debug HUD", false, "Displays extended diagnostic panel at the top of the screen. Default: false");
            EnableDebugLogs = Config.Bind("Debug", "Debug Logs", false, "If enabled, prints detailed packet enqueue logs to console. Default: false");
            BotVoiceDebugVolume = Config.Bind("Debug", "Bot Speech Debug Volume", 0.0f,
                new ConfigDescription("Local debug phrase playback volume (0.5 = 50%, 0.0 = Muted). Default: 0.0",
                    new AcceptableValueRange<float>(0.0f, 1.0f)));

            RNNoiseLatency.SettingChanged += (sender, args) =>
            {
                if (TRL_SpeakFromTarkov.Core.VoipController.Instance != null)
                {
                    TRL_SpeakFromTarkov.Core.VoipController.Instance.OnMicrophoneChanged(MicrophoneDevice.Value);
                }
            };

            this.gameObject.AddComponent<TRL_SpeakFromTarkov.Core.VoipController>();

            // Desativa o recurso Allow VOIP no BepInEx Config do FIKA para evitar logs de erro inofensivos do Dissonance
            try
            {
                if (BepInEx.Bootstrap.Chainloader.PluginInfos.TryGetValue("com.fika.core", out var fikaPlugin) && fikaPlugin != null && fikaPlugin.Instance != null)
                {
                    if (fikaPlugin.Instance.Config.TryGetEntry<bool>("Network", "Allow VOIP", out var allowVoipEntry)
                        && allowVoipEntry != null && allowVoipEntry.Value)
                    {
                        allowVoipEntry.Value = false;
                        Log.LogInfo("[SFT] Configuração 'Allow VOIP' do FIKA ajustada para FALSE automaticamente para desativar o VOIP nativo do FIKA.");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.LogWarning($"[SFT] Não foi possível ajustar 'Allow VOIP' no FIKA: {ex.Message}");
            }

            Log.LogInfo("[SFT] Forçando a desativação do Fika VOIP Client nativo via ModulePatch...");
            // AUD-03-15: FikaVoipSendPatch/FikaVoipReceivePatch removidos (código morto — ver GameSessionPatcher.cs)
            new GameSessionPatcher.FikaClientInitializeVoipPatch().Enable();
            new GameSessionPatcher.FikaServerInitializeVoipPatch().Enable();
            new GameSessionPatcher.FikaFixVoipAudioDevicePatch().Enable();
            new GameSessionPatcher.FikaObservedPlayerInitVoipPatch().Enable();
            new GameSessionPatcher.FikaPlayerInitVoipPatch().Enable();

            if (!isHeadless)
            {
                new GameSessionPatcher.BoundSlotViewRefreshSelectViewPatch().Enable();
                new GameSessionPatcher.QuickMumbleBotNotifyPatch().Enable(); // item 017
            }

            GameSessionPatcher.Init(isHeadless);
            if (!isHeadless)
            {
                SceneManager.sceneLoaded += OnSceneLoaded;
            }

            Log.LogInfo(isHeadless ? "[SFT] Mod carregado em modo Headless!" : "[SFT] Mod carregado!");
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (TRL_SpeakFromTarkov.Core.VoipController.Instance != null)
            {
                TRL_SpeakFromTarkov.Core.VoipController.Instance.enabled = true;
                
                // Abre o microfone só depois que o menu carregou (Vivox já terminou de inicializar)
                if (scene.name == "MenuUIScene")
                {
                    TRL_SpeakFromTarkov.Core.VoipController.Instance.OnMenuSceneLoaded();
                }
            }
        }

        public static string GetSelectedMicrophone()
        {
            string display = MicrophoneDevice.Value;
            if (display != null && MicRealNames.TryGetValue(display, out string realName))
                return realName;
            return display ?? string.Empty;
        }

        /// <summary>
        /// Redundância defensiva do registro de pacotes, exigida pelo guia canônico de rede FIKA
        /// (o Ensure deve estar no Update do próprio plugin). O SftNetwork já chama o mesmo método
        /// no Update dele e nasce no mesmo frame — AddComponent executa Awake sincronamente — então
        /// não há janela de frames entre os dois. O valor aqui é cobrir o caso de o SftNetwork ter
        /// sido destruído: o registro segue vivo na instância ativa do IFikaNetworkManager.
        /// </summary>
        void Update()
        {
            TRL_SpeakFromTarkov.Network.SftNetwork.EnsurePacketsRegistered();
        }

        void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        void OnApplicationQuit()
        {
            TRL_SpeakFromTarkov.Core.VoipController.Instance?.Cleanup();
            System.Threading.Thread.Sleep(500);
        }
    }
}