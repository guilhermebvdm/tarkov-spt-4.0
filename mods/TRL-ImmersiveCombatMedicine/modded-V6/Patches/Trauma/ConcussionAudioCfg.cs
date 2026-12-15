using BepInEx.Configuration;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 031 — opções F12 da seção "15. Concussão (Áudio)" + cache (padrão de ConcussionVisualCfg). A opção HeadsetReduction vive aqui
    /// e é lida pelo medidor de choque (033). O áudio em si (ConcussionAudio) chega na parte 031 da entrega conjunta.
    /// </summary>
    internal static class ConcussionAudioCfg
    {
        private const string Section = "15. Concussão (Áudio)";

        internal static bool Enabled, SuppressNative;
        internal static float RingVolume, Muffle, Distortion, Echo, WorldReduction, RingTail, HeadsetReduction, MuffleMinHz, EchoDelayMs;

        private static ConfigEntry<bool> _enabled, _suppress;
        private static ConfigEntry<float> _ring, _muffle, _dist, _echo, _world, _tail, _headset, _minHz, _delay;

        internal static void Init(ConfigFile c)
        {
            var advanced = new ConfigurationManagerAttributes { IsAdvanced = true };

            _enabled = c.Bind(Section, "Audio Enabled", true,
                "Liga o áudio da concussão. Desligado = o efeito fica só visual.");
            _ring = c.Bind(Section, "Ring Volume", 0.2f,
                new ConfigDescription("Volume do zunido. 0 = sem zunido.", new AcceptableValueRange<float>(0f, 1f)));
            _muffle = c.Bind(Section, "Muffle Intensity", 0.8f,
                new ConfigDescription("Intensidade do abafamento (ouvido tampado). 0 = sem abafamento.", new AcceptableValueRange<float>(0f, 1f)));
            _dist = c.Bind(Section, "Distortion Intensity", 1f,
                new ConfigDescription("Intensidade da distorção do som do mundo. 0 = sem distorção.", new AcceptableValueRange<float>(0f, 1f)));
            _echo = c.Bind(Section, "Echo Intensity", 0.7f,
                new ConfigDescription("Intensidade do eco curto. 0 = sem eco.", new AcceptableValueRange<float>(0f, 1f)));
            _world = c.Bind(Section, "World Volume Reduction", 0.35f,
                new ConfigDescription("Quanto o volume do mundo cai com choque máximo. 0 = inalterado.", new AcceptableValueRange<float>(0f, 0.7f)));
            _tail = c.Bind(Section, "Ring Tail Multiplier", 1.1f,
                new ConfigDescription("A duração total do zunido é a do efeito visual × este valor. 1 = acaba junto.", new AcceptableValueRange<float>(1f, 3f)));
            _headset = c.Bind(Section, "Headset Reduction", 0.4f,
                new ConfigDescription("Quanto um headset reduz o som do efeito em fontes acústicas (explosão, mina, luz e som). Nunca anula.", new AcceptableValueRange<float>(0f, 0.8f)));
            _suppress = c.Bind(Section, "Suppress Native Tinnitus", true,
                new ConfigDescription("Suprime o zunido nativo do jogo enquanto o do ICM está no ar. Desligado = os dois podem tocar.", null, advanced));
            _minHz = c.Bind(Section, "Muffle Min Frequency Hz", 800f,
                new ConfigDescription("Frequência de corte com abafamento máximo.", new AcceptableValueRange<float>(300f, 4000f), advanced));
            _delay = c.Bind(Section, "Echo Delay Ms", 150f,
                new ConfigDescription("Atraso do eco (milissegundos). Abaixo de ~100 ms o eco vira um som metálico em vez de eco.", new AcceptableValueRange<float>(30f, 300f), advanced));

            c.SettingChanged += (s, a) =>
            {
                if (a.ChangedSetting != null && a.ChangedSetting.Definition.Section == Section) Refresh();
            };
            ConcussionMaster.Changed += Refresh; // chave geral "Concussion Enabled"
            Refresh();
        }

        private static void Refresh()
        {
            Enabled = _enabled.Value && ConcussionMaster.On; SuppressNative = _suppress.Value;
            RingVolume = _ring.Value; Muffle = _muffle.Value; Distortion = _dist.Value; Echo = _echo.Value; WorldReduction = _world.Value;
            RingTail = _tail.Value; HeadsetReduction = _headset.Value; MuffleMinHz = _minHz.Value; EchoDelayMs = _delay.Value;
        }
    }
}
