using BepInEx.Configuration;
using Comfort.Common;
using HarmonyLib;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Item 030 — em que ponto da renderização o efeito é aplicado ("Apply Point"; válvula de segurança de teste).</summary>
    public enum ECapturePoint
    {
        BeforeImageEffects = 0,
        AfterImageEffects = 1,
    }

    /// <summary>v1.20.9 — por onde o efeito é desenhado. Auto = efeito de imagem da câmera (como o DeathFade) com FSR/DLSS, CommandBuffer sem upscaler.</summary>
    public enum ERenderPath
    {
        Auto = 0,
        CommandBuffer = 1,
        ImageEffect = 2,
    }

    /// <summary>v1.20.8 — de onde o efeito LÊ a imagem. Auto = imagem final da tela quando há FSR/DLSS, a imagem atual da câmera sem upscaler.</summary>
    public enum ECaptureSource
    {
        Auto = 0,
        CurrentActive = 1,
        CameraTarget = 2,
    }

    /// <summary>Item 030 — qualidade do shader (baixa = menos leituras da imagem por pixel).</summary>
    public enum EConcussionQuality
    {
        High = 0,
        Low = 1,
    }

    /// <summary>
    /// Item 030 — cache dos valores visuais. Atualizado só pelo evento SettingChanged (o Tick não lê ConfigEntry por quadro).
    /// A inscrição é feita UMA vez no Awake (o plugin vive a sessão inteira): sem vazamento por raid.
    /// </summary>
    internal static class ConcussionVisualCfg
    {
        internal static bool DoubleVision, EdgeZoom, LowQuality;
        internal static float Distance, Speed, Wave, Vignette, Desat, Chroma, Intensity;
        internal static bool Wanted; // há camada visual > 0 e intensidade > 0
        internal static bool PauseOnRenderChange, DisableWithUpscaler, FlipVertical;
        internal static bool UpscalerOn; // lido no início de cada efeito (RefreshUpscaler)
        internal static bool BlockedByUpscaler => DisableWithUpscaler && UpscalerOn;

        private const string Section = "14. Concussão (Protótipo)";

        /// <summary>Chamado UMA vez no Awake, depois dos Config.Bind. Um único assinante do SettingChanged do ConfigFile (filtra a seção 14).</summary>
        internal static void Init(ConfigFile config)
        {
            config.SettingChanged += (s, a) =>
            {
                if (a.ChangedSetting != null && a.ChangedSetting.Definition.Section == Section) Refresh();
            };
            ConcussionMaster.Changed += Refresh; // chave geral "Concussion Enabled"
            Refresh();
        }

        private static void Refresh()
        {
            DoubleVision = TRLImmersiveCombatMedicinePlugin.ConfigConcussionDoubleVisionEnabled.Value;
            Distance = TRLImmersiveCombatMedicinePlugin.ConfigConcussionDoubleVisionDistance.Value;
            Speed = TRLImmersiveCombatMedicinePlugin.ConfigConcussionOscillationSpeed.Value;
            EdgeZoom = TRLImmersiveCombatMedicinePlugin.ConfigConcussionEdgeZoom.Value;
            Wave = TRLImmersiveCombatMedicinePlugin.ConfigConcussionWave.Value;
            Vignette = TRLImmersiveCombatMedicinePlugin.ConfigConcussionVignette.Value;
            Desat = TRLImmersiveCombatMedicinePlugin.ConfigConcussionDesaturation.Value;
            Chroma = TRLImmersiveCombatMedicinePlugin.ConfigConcussionChromatic.Value;
            LowQuality = TRLImmersiveCombatMedicinePlugin.ConfigConcussionQuality.Value == EConcussionQuality.Low;
            Intensity = TRLImmersiveCombatMedicinePlugin.ConfigConcussionIntensity.Value;
            PauseOnRenderChange = TRLImmersiveCombatMedicinePlugin.ConfigConcussionPauseOnRenderChange.Value;
            DisableWithUpscaler = TRLImmersiveCombatMedicinePlugin.ConfigConcussionDisableWithUpscaler.Value;
            FlipVertical = TRLImmersiveCombatMedicinePlugin.ConfigConcussionFlipVertical.Value;
            Wanted = ConcussionMaster.On && Intensity > 0f && ((DoubleVision && Distance > 0f) || Wave > 0f || Vignette > 0f || Desat > 0f || Chroma > 0f);
        }

        /// <summary>
        /// PA-01-04: DLSS/FSR ligados? Mesmo caminho do SPT-Dynamic-External-Resolution (SharedGameSettingsClass.Graphics → Settings),
        /// flags tipadas em GraphicsSettingsClass (ref: GraphicsSettingsClass.cs:206-210). Qualquer falha = false (desconhecido não bloqueia).
        /// </summary>
        internal static void RefreshUpscaler()
        {
            UpscalerOn = false;
            try
            {
                var sgs = Singleton<SharedGameSettingsClass>.Instance; // ref: SharedGameSettingsClass.cs:163 (campo Graphics)
                object gfx = sgs != null ? AccessTools.Field(typeof(SharedGameSettingsClass), "Graphics")?.GetValue(sgs) : null;
                object st = gfx != null ? AccessTools.Field(gfx.GetType(), "Settings")?.GetValue(gfx) : null;
                if (st is GraphicsSettingsClass g) UpscalerOn = g.DLSSEnabled || g.FSR2Enabled || g.FSR3Enabled;
            }
            catch
            {
                UpscalerOn = false;
            }
        }
    }
}
