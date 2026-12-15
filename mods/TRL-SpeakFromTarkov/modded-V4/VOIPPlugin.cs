using BepInEx;
using System;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TRL_SpeakFromTarkov
{
    [BepInPlugin("trl.speakfromtarkov", "TRL-SpeakFromTarkov", "1.27.2")]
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
        // Item 040: Reverb / Eco Dinâmico via SpatialAudioSystem nativo (bunkers, subsolos, escadarias, galpões)
        public static ConfigEntry<bool> EnableDynamicIndoorReverb { get; private set; } = null!;
        public static ConfigEntry<float> DynamicIndoorReverbIntensity { get; private set; } = null!;
        public static ConfigEntry<float> DynamicReverbTailSize { get; private set; } = null!;
        public static ConfigEntry<float> DynamicReverbTone { get; private set; } = null!;
        // Item 043 (v1.22.0): Aplica o mesmo reverb de convolução no áudio global do jogo (passos, tiros, ambiente)
        public static ConfigEntry<bool> EnableGameWorldReverb { get; private set; } = null!;
        public static ConfigEntry<bool> EnableHideoutReverb { get; private set; } = null!;
        public static ConfigEntry<float> GameWorldReverbMix { get; private set; } = null!;
        public static ConfigEntry<bool> EnableSelfVoiceReverb { get; private set; } = null!;
        // Item 041: motor isolado WASAPI Shared Mode (~20ms) para Self-Voice Reverb sem atraso
        public static ConfigEntry<bool> EnableWasapiSelfReverb { get; private set; } = null!;
        public static ConfigEntry<float> SelfVoiceReverbLowPassHz { get; private set; } = null!;
        // v1.23.0: cauda que floresce (pré-atraso + abafamento enquanto você fala + liberação)
        public static ConfigEntry<float> SelfVoiceTailPreDelayMs { get; private set; } = null!;
        public static ConfigEntry<float> SelfVoiceTailDuckDepth { get; private set; } = null!;
        public static ConfigEntry<float> SelfVoiceTailLevelDb { get; private set; } = null!;
        public static ConfigEntry<float> SelfVoiceTailReleaseMs { get; private set; } = null!;
        // v1.24.0: cauda vocoder (ruído colorido pelo espectro lento da voz; sem sílabas reconhecíveis)
        // v1.25.0: retorno de baixa latência (monitor) + medidor
        public static ConfigEntry<bool> EnableWasapiMinLatency { get; private set; } = null!;
        public static ConfigEntry<float> SelfVoiceDryMonitor { get; private set; } = null!;
        public static ConfigEntry<bool> SelfVoiceLatencyMeter { get; private set; } = null!;
        public static ConfigEntry<bool> SelfVoiceLatencyTest { get; private set; } = null!;
        // v1.26.0: protótipo de reverb nativo (Meta XR Audio do jogo, só reverb, som direto desligado)
        public static ConfigEntry<bool> SelfVoiceNativeReverb { get; private set; } = null!;
        public static ConfigEntry<float> SelfVoiceNativeSendDb { get; private set; } = null!;
        public static ConfigEntry<float> SelfVoiceNativeReach { get; private set; } = null!;
        public static ConfigEntry<string> SelfVoiceCaptureDeviceFilter { get; private set; } = null!;
        public static ConfigEntry<string> SelfVoiceRenderDeviceFilter { get; private set; } = null!;
        public static ConfigEntry<bool> SelfVoiceVocoderTail { get; private set; } = null!;
        public static ConfigEntry<int> SelfVoiceVocoderBands { get; private set; } = null!;
        public static ConfigEntry<float> SelfVoiceVocoderSmoothMs { get; private set; } = null!;
        // Item 042 (v1.20.0): Overlay de debug de sala em raid + filtros manuais por nome de área
        public static ConfigEntry<bool> ReverbBlendPortalsOnly { get; private set; } = null!;
        public static ConfigEntry<bool> ShowReverbRoomDebugOverlay { get; private set; } = null!;
        public static ConfigEntry<string> ReverbExcludedRoomNames { get; private set; } = null!;
        public static ConfigEntry<string> ReverbForcedRoomNames { get; private set; } = null!;

        // Bot Interaction
        public static ConfigEntry<bool> EnableBotInteraction { get; private set; } = null!;
        public static ConfigEntry<float> BotVoiceDebugVolume { get; private set; } = null!;

        // Walkie-Talkie (R-12 Radio)
        public static ConfigEntry<bool> EnableWalkieTalkie { get; private set; } = null!;
        public static ConfigEntry<KeyboardShortcut> RadioPushToTalkKey { get; private set; } = null!;
        public static ConfigEntry<KeyboardShortcut> RadioPowerToggleKey { get; private set; } = null!;
        public static ConfigEntry<bool> AllowRadioInPocketsOrRig { get; private set; } = null!;
        public static ConfigEntry<bool> RadioBlockAdsAndFire { get; private set; } = null!;
        public static ConfigEntry<bool> RadioBlockLeftHandCommands { get; private set; } = null!;
        public static ConfigEntry<float> RadioVolume { get; private set; } = null!;
        public static ConfigEntry<float> RadioVoiceDistortion { get; private set; } = null!;
        public static ConfigEntry<float> RadioSquelchVolume { get; private set; } = null!;
        public static ConfigEntry<float> RadioCarrierStaticVolume { get; private set; } = null!;
        public static ConfigEntry<float> RadioCarrierStaticLowCutHz { get; private set; } = null!;
        public static ConfigEntry<float> RadioCarrierStaticHighCutHz { get; private set; } = null!;
        public static ConfigEntry<float> RadioOpenBlipDelay { get; private set; } = null!;
        public static ConfigEntry<float> RadioCloseBlipDelay { get; private set; } = null!;
        // Itens 031, 032, 033: Half-Duplex, Áudio 3D Espacial do R-12 e Balanço Procedural de Braço
        public static ConfigEntry<bool> RadioHalfDuplex { get; private set; } = null!;
        public static ConfigEntry<bool> RadioSpatial3DAudio { get; private set; } = null!;
        public static ConfigEntry<bool> RadioNearbyOthersAudible { get; private set; } = null!;
        public static ConfigEntry<float> RadioNearbyAudibleDistance { get; private set; } = null!;
        public static ConfigEntry<float> RadioArmSwayIntensity { get; private set; } = null!;
        // Item 034: Calibração exclusiva de 3ª pessoa (ObservedPlayer) — zero impacto na 1ª pessoa
        public static ConfigEntry<float> Radio3PTxForwardOffset { get; private set; } = null!;
        public static ConfigEntry<float> Radio3PTxUpOffset { get; private set; } = null!;
        public static ConfigEntry<float> Radio3PTxRightOffset { get; private set; } = null!;
        public static ConfigEntry<float> Radio3PTxWristRotX { get; private set; } = null!;
        public static ConfigEntry<float> Radio3PTxWristRotY { get; private set; } = null!;
        public static ConfigEntry<float> Radio3PTxWristRotZ { get; private set; } = null!;
        public static ConfigEntry<float> Radio3PPropPosX { get; private set; } = null!;
        public static ConfigEntry<float> Radio3PPropPosY { get; private set; } = null!;
        public static ConfigEntry<float> Radio3PPropPosZ { get; private set; } = null!;
        public static ConfigEntry<float> Radio3PPropRotX { get; private set; } = null!;
        public static ConfigEntry<float> Radio3PPropRotY { get; private set; } = null!;
        public static ConfigEntry<float> Radio3PPropRotZ { get; private set; } = null!;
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

        public static bool IsAudioDebugActive { get; set; } = false;

        public static ConfigEntry<float> VADDecayTime { get; private set; } = null!;

        // Filtros de áudio
        public static ConfigEntry<float> HPFCutoff          { get; private set; } = null!;
        public static ConfigEntry<float> NoiseGateThreshold { get; private set; } = null!;
        public static ConfigEntry<float> NoiseGateHoldMs    { get; private set; } = null!;

        public static ConfigEntry<bool> UseRNNoise          { get; private set; } = null!;
        public static ConfigEntry<int> RNNoiseLatency       { get; private set; } = null!;

        /// <summary>Taxa que o Opus aceita (8/12/16/24/48 kHz); qualquer outro valor do .cfg cai para 48000.</summary>
        public static int EffectiveSampleRate
        {
            get
            {
                int v = SampleRate.Value;
                return v == 8000 || v == 12000 || v == 16000 || v == 24000 || v == 48000 ? v : 48000;
            }
        }

        public static int FrameSize => (int)Math.Round(EffectiveSampleRate * 0.040);

        [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto, SetLastError = true)]
        private static extern IntPtr LoadLibrary(string libname);

        // ── v1.27.2: migração de preset de configuração ──────────────────────────────────────────────
        // Trocar o padrão no código NÃO muda um .cfg que já existe (o BepInEx só usa o padrão quando a linha
        // falta). Cada versão do preset lista as opções cujo padrão mudou; na primeira abertura com um número
        // maior que o gravado no .cfg, essas opções (e só elas) voltam ao padrão atual. Nunca entram: microfone,
        // saída, mute e a calibração de voz de cada pessoa. Para a próxima mudança de padrão: some 1 em
        // ConfigPresetVersion e acrescente um bloco ao switch de ApplyConfigPresetMigration.
        private const int ConfigPresetVersion = 1;

        private sealed class ConfigurationManagerAttributes
        {
            public bool? Browsable;
        }

        private static ConfigEntry<int> _configPresetApplied = null!;

        private static readonly (string Section, string Key)[] PresetV1Keys =
        {
            ("General", "Transmission Mode"),
            ("UI / HUD Settings", "HUD Visibility"),
            ("Voice Calibration", "Open Calibration Wizard Shortcut"),
            ("Audio Filters & DSP", "Noise Gate Threshold"),
            ("Network & 3D Audio", "Dynamic Reverb Tone (Dark <-> Bright)"),
            ("Network & 3D Audio", "Game Audio Reverb Mix"),
            ("Network & 3D Audio", "Self-Voice Tail Duck Depth"),
            ("Network & 3D Audio", "Self-Voice Tail Level (dB)"),
            ("Network & 3D Audio", "Self-Voice Vocoder Tail"),
            ("Walkie-Talkie (R-12)", "Nearby Radio Audible Distance (m)"),
            ("Debug", "Echo Delay (s)"),
        };

        private void ApplyConfigPresetMigration()
        {
            try
            {
                _configPresetApplied = Config.Bind("Internal", "Config Preset Version", 0,
                    new ConfigDescription("Internal marker: last default-settings preset applied to this file. Do not edit.",
                        null, new ConfigurationManagerAttributes { Browsable = false }));

                int applied = _configPresetApplied.Value;
                if (applied >= ConfigPresetVersion) return;

                int changed = 0;
                for (int v = applied + 1; v <= ConfigPresetVersion; v++)
                {
                    (string Section, string Key)[] keys;
                    switch (v)
                    {
                        case 1: keys = PresetV1Keys; break;
                        default: continue;
                    }

                    foreach (var (section, key) in keys)
                    {
                        if (!TryFindEntry(section, key, out ConfigEntryBase? entry) || entry == null) continue;

                        object oldValue = entry.BoxedValue;
                        object newValue = entry.DefaultValue;
                        if (Equals(oldValue, newValue)) continue;

                        entry.BoxedValue = newValue;
                        changed++;
                        Log.LogInfo($"[SFT] Preset de configuração v{v}: '{key}' {oldValue} -> {newValue}");
                    }
                }

                _configPresetApplied.Value = ConfigPresetVersion;
                Log.LogInfo($"[SFT] Preset de configuração v{ConfigPresetVersion} aplicado ({changed} opção(ões) alterada(s)).");
            }
            catch (Exception ex)
            {
                Log.LogWarning("[SFT] Falha ao aplicar o preset de configuração: " + ex.Message);
            }
        }

        private bool TryFindEntry(string section, string key, out ConfigEntryBase? entry)
        {
            foreach (var def in Config.Keys)
            {
                if (def.Section == section && def.Key == key)
                {
                    entry = Config[def];
                    return true;
                }
            }
            entry = null;
            return false;
        }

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
            TransmissionMode = Config.Bind("General", "Transmission Mode", TransmissionModeOptions[2],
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
            HudVisibility = Config.Bind("UI / HUD Settings", "HUD Visibility", TRL_SpeakFromTarkov.UI.HudVisibilityMode.AlwaysVisible,
                "Controls when the in-raid VOIP bar is displayed:\n• Hidden: Never visible\n• AlwaysVisible: Constantly visible during raid\n• SyncHUD: Synchronizes 1:1 with vanilla game HUD autohide\n• VoiceActivity: Automatically appears when voice is captured (RNNoise/VAD).");
            ShiftStancePanelX = Config.Bind("UI / HUD Settings", "Vanilla Stance Panel Offset X (Pixels)", 15f,
                new ConfigDescription("Shifts original EFT stance panel (stamina/pose) to the right on X axis to make room on screen edge. Default: 15px",
                    new AcceptableValueRange<float>(-50f, 150f)));
            InRaidHUDOffsetX = Config.Bind("UI / HUD Settings", "In-Raid HUD Offset X (Pixels)", 14f,
                new ConfigDescription("Horizontal offset for in-raid VOIP bar (X). Positive = Right, Negative = Left.",
                    new AcceptableValueRange<float>(-300f, 300f)));
            InRaidHUDOffsetY = Config.Bind("UI / HUD Settings", "In-Raid HUD Offset Y (Pixels)", 34f,
                new ConfigDescription("Vertical offset for in-raid VOIP bar (Y). Positive = Down, Negative = Up.",
                    new AcceptableValueRange<float>(-300f, 300f)));

            // Voice Calibration Wizard (English Interface & Manual F12 Sliders)
            OpenCalibrationKey = Config.Bind("Voice Calibration", "Open Calibration Wizard Shortcut", new KeyboardShortcut(KeyCode.KeypadDivide), "Shortcut key to open the interactive Voice Calibration Wizard.");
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
            RNNoiseLatency     = Config.Bind("Audio Filters & DSP", "RNNoise Queue Latency (Samples)", 960,
                new ConfigDescription("Initial queue latency size in samples (960 = 20ms aligned).",
                    new AcceptableValueRange<int>(1, 4096)));
            VADThreshold       = Config.Bind("Audio Filters & DSP", "VAD Sensitivity Threshold", 0.005f, "Sensitivity threshold for VAD voice activation.");
            VADDecayTime       = Config.Bind("Audio Filters & DSP", "VAD Decay Time (s)", 0.7f);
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
            NoiseGateThreshold = Config.Bind("Audio Filters & DSP", "Noise Gate Threshold", 0.015f,
                new ConfigDescription("Minimum RMS sensitivity to open noise gate. Default: 0.015",
                    new AcceptableValueRange<float>(0.001f, 0.1f)));
            NoiseGateHoldMs    = Config.Bind("Audio Filters & DSP", "Noise Gate Hold (ms)", 150f,
                new ConfigDescription("Time in ms noise gate stays open after speech stops. Default: 150ms",
                    new AcceptableValueRange<float>(50f, 500f)));

            // Network & 3D Audio
            EnableBotInteraction = Config.Bind("Network & 3D Audio", "Bot Reactivity", true,
                new ConfigDescription("If enabled, AI bots listen to player voice in 3D world and react/respond verbally. Default: true"));
            MaxHearingDistance = Config.Bind("Network & 3D Audio", "Max VOIP Hearing Distance (Meters)", 60f,
                new ConfigDescription("Maximum distance in meters where voice can be heard in 3D world. Default: 60m",
                    new AcceptableValueRange<float>(5f, 200f)));
            NetworkJitterBufferMs = Config.Bind("Network & 3D Audio", "Initial Jitter Buffer (ms)", 150f,
                new ConfigDescription("Buffered audio time before playback. Increase if audio stutters (e.g. 200, 300). Default: 150ms",
                    new AcceptableValueRange<float>(50f, 1000f)));
            OpusBitrate = Config.Bind("Network & 3D Audio", "Opus Bitrate (kbps)", 24000,
                new ConfigDescription("Audio quality and compression rate. 12000 = Basic, 24000 = Standard/Discord, 64000 = Crystal Clear. Default: 24000",
                    new AcceptableValueRange<int>(8000, 64000)));
            OpusComplexity = Config.Bind("Network & 3D Audio", "Encoder Complexity", 2,
                new ConfigDescription("Encoder CPU usage (0 = Lowest, 10 = Best Quality). Default: 2",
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
            EnableDynamicIndoorReverb = Config.Bind("Network & 3D Audio", "Dynamic Indoor Reverb (Bunkers)", true,
                new ConfigDescription("Applies real-time echo/reverb in bunkers, basements, stairwells, concrete halls and metal warehouses using EFT's native SpatialAudioSystem rooms (zero raycasts). Default: true"));
            DynamicIndoorReverbIntensity = Config.Bind("Network & 3D Audio", "Dynamic Reverb Intensity", 1.0f,
                new ConfigDescription("Strength multiplier for dynamic bunker/basement/hallway reverb (0.0 = off, 1.0 = balanced, 2.0 = heavy echo). Default: 1.0",
                    new AcceptableValueRange<float>(0.0f, 2.0f)));
            DynamicReverbTailSize = Config.Bind("Network & 3D Audio", "Dynamic Reverb Tail Size", 1.0f,
                new ConfigDescription("Controls the reverb tail length / decay time for both local self-voice reverb and 3D voices (0.25 = short tight room, 1.0 = balanced bunker, 2.5 = long cavernous tail). Default: 1.0",
                    new AcceptableValueRange<float>(0.25f, 2.50f)));
            DynamicReverbTone = Config.Bind("Network & 3D Audio", "Dynamic Reverb Tone (Dark <-> Bright)", 0.8f,
                new ConfigDescription("Tilt EQ / damping tone of the reverb tail (-1.0 = deep bassy/dark, 0.0 = neutral concrete, +1.0 = bright/trebly). Default: 0.8",
                    new AcceptableValueRange<float>(-1.0f, 1.0f)));
            EnableHideoutReverb = Config.Bind("Network & 3D Audio", "Apply Reverb in Hideout", true,
                new ConfigDescription("Applies a fixed bunker reverb profile (own voice tail, friends' voices, game audio) only while you control your character in first person inside the Hideout (after pressing Enter). Off in the isometric view, in menus and outside the Hideout. Default: true"));
            EnableGameWorldReverb = Config.Bind("Network & 3D Audio", "Apply Reverb to Game Audio (Shots/Steps)", true,
                new ConfigDescription("Applies the same bunker convolution reverb to game audio (gunshots, footsteps, environment) on the active AudioListener in IndoorBasement / IndoorIsolated / Size > 5000 rooms. Automatically disables duplicate Schroeder reverb on remote 3D voices. Default: true"));
            GameWorldReverbMix = Config.Bind("Network & 3D Audio", "Game Audio Reverb Mix", 1.2f,
                new ConfigDescription("Wet mix multiplier for game audio (gunshots/footsteps) reverb relative to Dynamic Reverb Intensity (0.0 = off, 0.75 = balanced, 1.5 = heavy). Default: 1.2",
                    new AcceptableValueRange<float>(0.0f, 1.5f)));
            EnableSelfVoiceReverb = Config.Bind("Network & 3D Audio", "Self-Voice Bunker Reverb (Wet Only)", true,
                new ConfigDescription("Lets you hear only the room/bunker echo tail on your own voice locally (no dry voice echo, never transmitted over the network). Default: true"));
            EnableWasapiSelfReverb = Config.Bind("Network & 3D Audio", "Self-Voice WASAPI Low-Latency", true,
                new ConfigDescription("A/B test of your own voice reverb path. ON = native Windows WASAPI 2D (~20ms latency, bypasses Unity audio). OFF = Unity audio path (spatial/mixer, ~100ms latency from UnityEngine.Microphone). Both use the same tail chain (pre-delay, duck, release). Automatic fallback to the Unity path if the driver refuses WASAPI. Default: true"));
            SelfVoiceReverbLowPassHz = Config.Bind("Network & 3D Audio", "Self-Voice Reverb Low-Pass (Hz)", 1200f,
                new ConfigDescription("2-pole low-pass cutoff (Hz) before bunker convolution to shape room warmth/weight (200 = sub-heavy, 1200 = natural concrete warmth, 4000 = open). Default: 1200",
                    new AcceptableValueRange<float>(200f, 4000f)));
            SelfVoiceTailPreDelayMs = Config.Bind("Network & 3D Audio", "Self-Voice Tail Pre-Delay (ms)", 50f,
                new ConfigDescription("Delay before your own reverb tail starts, so it never sounds like an echo of the word you just said (0 = immediate, 50 = natural room, 120 = large hall). Default: 50",
                    new AcceptableValueRange<float>(0f, 120f)));
            SelfVoiceTailDuckDepth = Config.Bind("Network & 3D Audio", "Self-Voice Tail Duck Depth", 0f,
                new ConfigDescription("How much your own reverb tail is muted WHILE you speak; the tail blooms after you stop (0.0 = always audible, 0.8 = mostly silent while talking, 1.0 = fully silent while talking). Default: 0",
                    new AcceptableValueRange<float>(0.0f, 1.0f)));
            SelfVoiceTailReleaseMs = Config.Bind("Network & 3D Audio", "Self-Voice Tail Release (ms)", 300f,
                new ConfigDescription("Time the tail takes to rise back to full level after you stop speaking (50 = abrupt, 300 = natural bloom, 1000 = very slow). Default: 300",
                    new AcceptableValueRange<float>(50f, 1000f)));
            SelfVoiceTailLevelDb = Config.Bind("Network & 3D Audio", "Self-Voice Tail Level (dB)", 12f,
                new ConfigDescription("Extra volume of the reverb tail of your own voice (WASAPI path), on top of Dynamic Reverb Intensity. 0 = previous level; +9 dB is about 2.8x louder. The output is hard-limited, so very high values distort. Default: 12",
                    new AcceptableValueRange<float>(-12f, 24f)));
            ReverbBlendPortalsOnly = Config.Bind("Network & 3D Audio", "Reverb Blend Through Portals Only", true,
                new ConfigDescription("The smooth reverb fade next to a reverberant room only leaks through doors, windows and openings (scaled by distance and how open they are), never through plain walls. False = old behaviour (distance to the room box, 5.5 m). Default: true"));
            EnableWasapiMinLatency = Config.Bind("Network & 3D Audio", "Self-Voice WASAPI Min Latency", true,
                new ConfigDescription("Asks Windows for the SMALLEST shared-mode engine period (IAudioClient3, ~3-10 ms per side) instead of the classic ~10 ms period. Falls back automatically if the driver or the Windows mixer format (must be 48 kHz) refuses. Applies when the WASAPI engine starts (reload the raid). Default: true"));
            SelfVoiceDryMonitor = Config.Bind("Network & 3D Audio", "Self-Voice Dry Monitor", 0f,
                new ConfigDescription("Singer-style monitor: plays your own (gated) voice at minimum latency together with the room tail, only inside reverberant rooms. Only fuses with your real voice if the total latency is very low (see the latency meter). 0 = off. Default: 0",
                    new AcceptableValueRange<float>(0f, 1.5f)));
            SelfVoiceLatencyMeter = Config.Bind("Network & 3D Audio", "Self-Voice Latency Meter", false,
                new ConfigDescription("Shows the WASAPI latency meter overlay (period, mic-to-DSP, DSP cost, output queue, drops) and keeps the engine running outside reverb rooms so it can be measured. Default: false"));
            SelfVoiceLatencyTest = Config.Bind("Network & 3D Audio", "Self-Voice Latency Test (set true)", false,
                new ConfigDescription("Set to true to run the real loopback test: 8 short clicks are played through your headphones and timed when the microphone hears them (hold a headphone cup against the mic). Result appears in the meter overlay and in the BepInEx log. Resets to false by itself. Default: false"));
            SelfVoiceNativeReverb = Config.Bind("Network & 3D Audio", "Self-Voice Native Reverb (Game Engine)", false,
                new ConfigDescription("EXPERIMENT. Your voice becomes a source of the game's own spatial audio (Meta XR) at your head with the direct sound OFF and only the room reverb ON, like the game's wet-only twin sources. The WASAPI engine only captures; it stops playing its own tail. Needs the WASAPI engine running. Default: false"));
            SelfVoiceNativeSendDb = Config.Bind("Network & 3D Audio", "Self-Voice Native Reverb Send (dB)", 0f,
                new ConfigDescription("Reverb send level of the native self-voice source (raise it if you hear nothing). Default: 0",
                    new AcceptableValueRange<float>(-40f, 24f)));
            SelfVoiceNativeReach = Config.Bind("Network & 3D Audio", "Self-Voice Native Reverb Reach", 0.5f,
                new ConfigDescription("Reverb reach of the native self-voice source (0 = tight, 1 = far). Default: 0.5",
                    new AcceptableValueRange<float>(0f, 1f)));
            string[] capNames = TRL_SpeakFromTarkov.Audio.WasapiSelfReverbEngine.ListDeviceNames(true);
            string[] renNames = TRL_SpeakFromTarkov.Audio.WasapiSelfReverbEngine.ListDeviceNames(false);
            SelfVoiceCaptureDeviceFilter = Config.Bind("Network & 3D Audio", "Self-Voice Capture Device", TRL_SpeakFromTarkov.Audio.WasapiSelfReverbEngine.DefaultDeviceLabel,
                new ConfigDescription("Microphone the WASAPI self-voice engine opens. Pick your PHYSICAL microphone to bypass a virtual device (e.g. SteelSeries Sonar) without uninstalling it. The list is read when the game starts (replug = restart the game); the choice applies when the engine starts (reload the raid). Default: Windows default",
                    new AcceptableValueList<string>(capNames)));
            SelfVoiceRenderDeviceFilter = Config.Bind("Network & 3D Audio", "Self-Voice Output Device", TRL_SpeakFromTarkov.Audio.WasapiSelfReverbEngine.DefaultDeviceLabel,
                new ConfigDescription("Output (headphones) the WASAPI self-voice engine plays on. Pick the physical headphones to bypass a virtual output. The game's own audio still plays on the Windows default output. The list is read when the game starts; the choice applies when the engine starts (reload the raid). Default: Windows default",
                    new AcceptableValueList<string>(renNames)));
            SelfVoiceVocoderTail = Config.Bind("Network & 3D Audio", "Self-Voice Vocoder Tail", false,
                new ConfigDescription("Feeds the reverb tail with noise shaped by the slow spectrum of your voice instead of your voice itself: keeps the timbre, removes the syllable rhythm so you stop recognizing it as someone repeating you (anti-DAF). Default: false"));
            SelfVoiceVocoderBands = Config.Bind("Network & 3D Audio", "Self-Voice Vocoder Bands", 12,
                new ConfigDescription("Number of frequency bands used to copy your voice color into the tail (fewer = vaguer, more = closer to your timbre). Default: 12",
                    new AcceptableValueRange<int>(4, 24)));
            SelfVoiceVocoderSmoothMs = Config.Bind("Network & 3D Audio", "Self-Voice Vocoder Smoothing (ms)", 150f,
                new ConfigDescription("How slowly the tail follows your voice level (30 = still follows syllables, 150 = phrase-level swell, 600 = very vague wash). Default: 150",
                    new AcceptableValueRange<float>(30f, 600f)));
            ShowReverbRoomDebugOverlay = Config.Bind("Network & 3D Audio", "Show Reverb Room Debug Overlay", false,
                new ConfigDescription("Displays a compact in-raid overlay with the current SpatialAudioSystem room Name, Type, Size, BSG ReverbSend and active Wet/Decay so you can decide which areas to filter. Default: false"));
            ReverbExcludedRoomNames = Config.Bind("Network & 3D Audio", "Reverb Excluded Room Names", "",
                new ConfigDescription("Comma-separated room name keywords (case-insensitive substring match) that ALWAYS disable reverb (e.g. 'dorm,office,toilet'). Takes priority over everything."));
            ReverbForcedRoomNames = Config.Bind("Network & 3D Audio", "Reverb Forced Room Names", "",
                new ConfigDescription("Comma-separated room name keywords (case-insensitive substring match) that FORCE reverb ON even in small/other rooms (e.g. 'bunker,tunnel,parking')."));

            // Walkie-Talkie (R-12 Radio)
            EnableWalkieTalkie = Config.Bind("Walkie-Talkie (R-12)", "Enable Walkie-Talkie", true,
                new ConfigDescription("Enables long-range tactical radio communication when carrying an R-12 Rugged Field Radio. Default: true"));
            RadioPushToTalkKey = Config.Bind("Walkie-Talkie (R-12)", "Radio Push-to-Talk Key", new KeyboardShortcut(KeyCode.CapsLock),
                new ConfigDescription("Tap to raise/stow the R-12 in your left hand; hold to transmit across the map. Default: CapsLock"));
            RadioPowerToggleKey = Config.Bind("Walkie-Talkie (R-12)", "Radio Power Toggle Key", new KeyboardShortcut(KeyCode.CapsLock, KeyCode.LeftControl),
                new ConfigDescription("Toggles the R-12 Walkie-Talkie power ON/OFF with mechanical click + half-animation. Default: Ctrl + CapsLock"));
            AllowRadioInPocketsOrRig = Config.Bind("Walkie-Talkie (R-12)", "Allow in Pockets / Rig", true,
                new ConfigDescription("If false, the R-12 must be equipped in a Special Slot. If true (default), also works in Pockets, Tactical Rig or the Belt (PackNStrap). A radio carried anywhere else (e.g. backpack) still RECEIVES if powered on, but cannot transmit."));
            RadioBlockAdsAndFire = Config.Bind("Walkie-Talkie (R-12)", "Block ADS & Fire While Holding Radio", true,
                new ConfigDescription("When enabled (default), aiming (ADS) and firing your weapon are blocked while the R-12 Walkie-Talkie is equipped in your left hand."));
            RadioBlockLeftHandCommands = Config.Bind("Walkie-Talkie (R-12)", "Block Left-Hand Weapon Commands While Holding Radio", true,
                new ConfigDescription("When enabled (default), the weapon commands that animate the left hand (check magazine, check chamber, unload chamber/magazine, reload, toggle tactical devices, inspect weapon) are ignored while the R-12 is in your left hand."));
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
            RadioOpenBlipDelay = Config.Bind("Walkie-Talkie (R-12)", "Open Blip Delay (s)", 0.2f,
                new ConfigDescription("Optional extra delay (s) after starting TX hold to play the open double-blip. Default: 0.2.",
                    new AcceptableValueRange<float>(0.0f, 1.5f)));
            RadioCloseBlipDelay = Config.Bind("Walkie-Talkie (R-12)", "Close Blip Delay (s)", 0.2f,
                new ConfigDescription("Optional extra delay (s) after releasing TX hold to play the close double-blip. Default: 0.2.",
                    new AcceptableValueRange<float>(0.0f, 1.5f)));
            RadioHalfDuplex = Config.Bind("Walkie-Talkie (R-12)", "Radio Half-Duplex (Busy Lockout)", true,
                new ConfigDescription("Simulates real single-channel walkie-talkie behavior: blocks TX with a busy tone when another operator is transmitting, and mutes RX while you hold PTT. Default: true"));
            RadioSpatial3DAudio = Config.Bind("Walkie-Talkie (R-12)", "3D Spatial Radio Audio", true,
                new ConfigDescription("Anchors incoming radio voice and squelch blips in 3D to your R-12 (left hand when raised, waist/pelvis when stowed) instead of flat 2D. Default: true"));
            RadioNearbyOthersAudible = Config.Bind("Walkie-Talkie (R-12)", "Nearby Radio Audible (3D Others)", true,
                new ConfigDescription("Allows nearby players without a radio (within short range) to hear incoming radio transmissions coming from a teammate's R-12 in 3D. Default: true"));
            RadioNearbyAudibleDistance = Config.Bind("Walkie-Talkie (R-12)", "Nearby Radio Audible Distance (m)", 30.0f,
                new ConfigDescription("Maximum distance (meters) at which nearby players and bots can hear another teammate's or dropped R-12 speaker in 3D. Default: 30.0m",
                    new AcceptableValueRange<float>(2.0f, 30.0f)));
            RadioArmSwayIntensity = Config.Bind("Walkie-Talkie (R-12)", "Radio Arm Walk Bob & Sway", 1.0f,
                new ConfigDescription("Procedural 3D walk bob, idle breathing and FPS-independent camera inertia applied to the left hand while holding the R-12 (0.0 = disabled, 1.0 = default, up to 3.0). Default: 1.0",
                    new AcceptableValueRange<float>(0.0f, 3.0f)));

            // Item 034: Calibração exclusiva da 3ª pessoa (ObservedPlayer) — nunca afeta a 1ª pessoa (calibrado v1.15.1)
            Radio3PTxForwardOffset = Config.Bind("Walkie-Talkie (R-12) — 3P Hand Calibration", "3P TX Forward Offset", 0.32f,
                new ConfigDescription("3rd-person only: distance in front of the observed player's head during TX (meters).", new AcceptableValueRange<float>(-0.20f, 0.40f)));
            Radio3PTxUpOffset = Config.Bind("Walkie-Talkie (R-12) — 3P Hand Calibration", "3P TX Up Offset", -0.20f,
                new ConfigDescription("3rd-person only: vertical offset relative to the observed player's head during TX (meters, negative = chin/mouth).", new AcceptableValueRange<float>(-0.35f, 0.25f)));
            Radio3PTxRightOffset = Config.Bind("Walkie-Talkie (R-12) — 3P Hand Calibration", "3P TX Right Offset", -0.08f,
                new ConfigDescription("3rd-person only: horizontal offset relative to the observed player's head during TX (meters, negative = left side).", new AcceptableValueRange<float>(-0.30f, 0.30f)));
            Radio3PTxWristRotX = Config.Bind("Walkie-Talkie (R-12) — 3P Hand Calibration", "3P TX Wrist Rot X", 0f,
                new ConfigDescription("3rd-person only: additive X wrist rotation during TX (degrees).", new AcceptableValueRange<float>(-180f, 180f)));
            Radio3PTxWristRotY = Config.Bind("Walkie-Talkie (R-12) — 3P Hand Calibration", "3P TX Wrist Rot Y", -36f,
                new ConfigDescription("3rd-person only: additive Y wrist rotation during TX (degrees).", new AcceptableValueRange<float>(-180f, 180f)));
            Radio3PTxWristRotZ = Config.Bind("Walkie-Talkie (R-12) — 3P Hand Calibration", "3P TX Wrist Rot Z", 70f,
                new ConfigDescription("3rd-person only: additive Z wrist rotation during TX (degrees).", new AcceptableValueRange<float>(-180f, 180f)));
            Radio3PPropPosX = Config.Bind("Walkie-Talkie (R-12) — 3P Hand Calibration", "3P Prop Pos X", -0.13f,
                new ConfigDescription("3rd-person only: local X offset of the R-12 prop on ObservedPlayer LeftPalm.", new AcceptableValueRange<float>(-0.30f, 0.30f)));
            Radio3PPropPosY = Config.Bind("Walkie-Talkie (R-12) — 3P Hand Calibration", "3P Prop Pos Y", -0.05f,
                new ConfigDescription("3rd-person only: local Y offset of the R-12 prop on ObservedPlayer LeftPalm.", new AcceptableValueRange<float>(-0.30f, 0.30f)));
            Radio3PPropPosZ = Config.Bind("Walkie-Talkie (R-12) — 3P Hand Calibration", "3P Prop Pos Z", 0.06f,
                new ConfigDescription("3rd-person only: local Z offset of the R-12 prop on ObservedPlayer LeftPalm.", new AcceptableValueRange<float>(-0.30f, 0.30f)));
            Radio3PPropRotX = Config.Bind("Walkie-Talkie (R-12) — 3P Hand Calibration", "3P Prop Rot X", 80f,
                new ConfigDescription("3rd-person only: local X rotation of the R-12 prop on ObservedPlayer LeftPalm (degrees).", new AcceptableValueRange<float>(-180f, 180f)));
            Radio3PPropRotY = Config.Bind("Walkie-Talkie (R-12) — 3P Hand Calibration", "3P Prop Rot Y", -125f,
                new ConfigDescription("3rd-person only: local Y rotation of the R-12 prop on ObservedPlayer LeftPalm (degrees).", new AcceptableValueRange<float>(-180f, 180f)));
            Radio3PPropRotZ = Config.Bind("Walkie-Talkie (R-12) — 3P Hand Calibration", "3P Prop Rot Z", -90f,
                new ConfigDescription("3rd-person only: local Z rotation of the R-12 prop on ObservedPlayer LeftPalm (degrees).", new AcceptableValueRange<float>(-180f, 180f)));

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

            // Posição da mão esquerda relativa à câmera + pose de transmissão (calibrado — v1.14.3)
            RadioArmOffsetX = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Arm Offset Right (X)", -0.05f,
                new ConfigDescription("Shifts the entire left hand horizontally relative to the camera (meters).", new AcceptableValueRange<float>(-0.25f, 0.25f)));
            RadioArmOffsetY = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Arm Offset Up (Y)", 0.02f,
                new ConfigDescription("Shifts the entire left hand vertically relative to the camera (meters).", new AcceptableValueRange<float>(-0.25f, 0.25f)));
            RadioArmOffsetZ = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Arm Offset Camera (Z)", -0.10f,
                new ConfigDescription("Moves the entire left hand closer to (< 0) or further from (> 0) the camera (meters).", new AcceptableValueRange<float>(-0.30f, 0.30f)));
            RadioWristRotX = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Wrist Rot X", 30f,
                new ConfigDescription("Additive X rotation of the left wrist/palm (degrees).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioWristRotY = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Wrist Rot Y", 40f,
                new ConfigDescription("Additive Y rotation of the left wrist/palm (degrees).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioWristRotZ = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "Wrist Rot Z", 45f,
                new ConfigDescription("Additive Z rotation of the left wrist/palm (degrees).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioTxTalkOffsetX = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "TX Talk Offset Right (X)", 0.20f,
                new ConfigDescription("Extra X offset applied while holding PTT to talk (+0.20 on press, returns on release).", new AcceptableValueRange<float>(-0.20f, 0.20f)));
            RadioTxTalkOffsetY = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "TX Talk Offset Up (Y)", 0.01f,
                new ConfigDescription("Extra Y offset applied while holding PTT to talk (+0.01 on press, returns on release).", new AcceptableValueRange<float>(-0.20f, 0.20f)));
            RadioTxTalkOffsetZ = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "TX Talk Offset Camera (Z)", 0.14f,
                new ConfigDescription("Extra Z camera offset applied while holding PTT to talk (+0.14 on press, returns on release).", new AcceptableValueRange<float>(-0.20f, 0.20f)));
            RadioTxWristRotX = Config.Bind("Walkie-Talkie (R-12) — Hand Calibration", "TX Talk Offset Wrist Rot X", -60.0f,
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

            RadioPinkyRotX = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "05. Pinky Rot X", 5.0f,
                new ConfigDescription("Left pinky finger X rotation (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioPinkyRotY = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "05. Pinky Spread (Y)", 3.0f,
                new ConfigDescription("Left pinky finger Y spread (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));
            RadioPinkyRotZ = Config.Bind("Walkie-Talkie (R-12) — Finger Calibration", "05. Pinky Curl (Z)", 2.0f,
                new ConfigDescription("Left pinky finger Z curl (degrees per phalanx).", new AcceptableValueRange<float>(-90f, 90f)));

            // Debug (Unified Section)
            EnableEcho = Config.Bind("Debug", "Local Echo Loopback", false, "If enabled, plays back your own voice locally for microphone testing. Default: false");
            EchoDelay = Config.Bind("Debug", "Echo Delay (s)", 2.0f, "Echo loopback delay in seconds (0.0 = instant real-time feedback).");
            EchoVolume = Config.Bind("Debug", "Echo Volume", 1.0f, "Volume level of local echo loopback (0.0 to 1.0).");
            EnableDebugVoipHUD = Config.Bind("Debug", "Profiler / Debug HUD", false, "Displays extended diagnostic panel at the top of the screen. Default: false");
            BotVoiceDebugVolume = Config.Bind("Debug", "Bot Speech Debug Volume", 0.0f,
                new ConfigDescription("Local debug phrase playback volume (0.5 = 50%, 0.0 = Muted). Default: 0.0",
                    new AcceptableValueRange<float>(0.0f, 1.0f)));

            RNNoiseLatency.SettingChanged += (sender, args) =>
            {
                // AUD-04-15 + CONF-04-01: reinicia o microfone real em uso (e somente se estiver gravando)
                if (TRL_SpeakFromTarkov.Core.VoipController.Instance != null)
                {
                    TRL_SpeakFromTarkov.Core.VoipController.Instance.RestartCurrentMicrophoneIfRecording();
                }
            };

            ApplyConfigPresetMigration();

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
                // Alt+F4 / sair: garante o encerramento do áudio mesmo se OnApplicationQuit não chegar a rodar.
                Application.quitting += () => ShutdownAudio("Application.quitting");
                AppDomain.CurrentDomain.ProcessExit += (_, __) => ShutdownAudio("ProcessExit");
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

        private static bool _audioShutdownDone;

        /// <summary>
        /// Encerra o áudio do VOIP uma única vez, por qualquer caminho de saída (Alt+F4, botão sair, fim do processo).
        /// Para o motor WASAPI, a captura, a fonte nativa e o filtro do mundo antes de o jogo desmontar o áudio.
        /// </summary>
        internal static void ShutdownAudio(string origem)
        {
            if (_audioShutdownDone) return;
            _audioShutdownDone = true;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            try { Log.LogInfo($"[SFT] Encerrando o áudio do VOIP ({origem})..."); } catch { }
            try { TRL_SpeakFromTarkov.Core.VoipController.Instance?.Cleanup(); }
            catch (Exception ex) { try { Log.LogWarning("[SFT] Falha ao encerrar o VOIP: " + ex.Message); } catch { } }
            try { Log.LogInfo($"[SFT] Áudio do VOIP encerrado em {sw.ElapsedMilliseconds} ms."); } catch { }
        }

        void OnApplicationQuit()
        {
            ShutdownAudio("OnApplicationQuit");
        }
    }
}