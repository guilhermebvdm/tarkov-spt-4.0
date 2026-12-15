using BepInEx.Configuration;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 033 — opções F12 da seção "17. Concussão (Gatilhos)" + cache. O Config.Bind e o cache vivem aqui (padrão de ConcussionVisualCfg);
    /// os valores são lidos por CACHE (atualizado só em SettingChanged filtrado por seção) — nada de ConfigEntry por quadro.
    /// A inscrição é feita UMA vez no Awake (o plugin vive a sessão inteira): sem vazamento por raid.
    /// </summary>
    internal static class ConcussionTriggerCfg
    {
        private const string Section = "17. Concussão (Gatilhos)";

        // cache (percentuais já em 0..1)
        internal static bool Enabled, GrenadeEnabled, WeakNeedsLos, HeadHitEnabled, FallEnabled, RealisticMeds, BotsEnabled, NativeAcoustic;
        internal static float StrongZone, MediumEnd, WeakReach, WallFactor, HeadMinDamage, MaxPerHit, HelmetReduction, FallMinDamage, CombineCap;
        internal static float AnalgesicPct, StimMaskPct, MorphinePct, StimReboundPct;

        private static ConfigEntry<bool> _enabled, _grenade, _weakLos, _headHit, _fall, _meds, _bots, _nativeAcoustic;
        private static ConfigEntry<float> _strong, _mediumEnd, _weakReach, _wall, _headMin, _maxHit, _helmet, _fallMin, _cap, _analg, _mask, _morph, _rebound;

        /// <summary>Chamado UMA vez no Awake, depois dos binds das outras seções.</summary>
        internal static void Init(ConfigFile c)
        {
            var advanced = new ConfigurationManagerAttributes { IsAdvanced = true };

            _enabled = c.Bind(Section, "Triggers Enabled", true,
                "Liga os gatilhos automáticos da concussão do ICM. Desligado = só a tecla de teste e o comportamento vanilla.");
            _grenade = c.Bind(Section, "Grenade Enabled", true,
                "Liga a concussão de explosão em 3 zonas (forte, média e fraca). Desligado = só a concussão nativa de granada.");
            _strong = c.Bind(Section, "Grenade Strong Zone Meters", 6f,
                new ConfigDescription("Distância mínima (metros) da zona forte, usada quando a explosão é fraca (a zona forte é no mínimo esta ou 1,33× o raio forte do explosivo).",
                    new AcceptableValueRange<float>(1f, 10f)));
            _mediumEnd = c.Bind(Section, "Grenade Medium End Intensity Percent", 45f,
                new ConfigDescription("Intensidade (%) ao fim da zona média (onde o jogo zera a concussão nativa).",
                    new AcceptableValueRange<float>(0f, 100f)));
            _weakReach = c.Bind(Section, "Grenade Weak Reach Factor", 2.5f,
                new ConfigDescription("Alcance da zona fraca como múltiplo do raio de concussão do explosivo (aproximação do alcance do servidor).",
                    new AcceptableValueRange<float>(1f, 5f), advanced));
            _weakLos = c.Bind(Section, "Grenade Weak Needs Line Of Sight", true,
                "A zona fraca exige linha de visão (parede zera).");
            _wall = c.Bind(Section, "Grenade Wall Factor", 0.5f,
                new ConfigDescription("Fator da intensidade nas zonas forte e média com parede no meio.",
                    new AcceptableValueRange<float>(0f, 1f), advanced));
            _headHit = c.Bind(Section, "Head Hit Enabled", true,
                "Tiro ou golpe na cabeça que você sobrevive gera concussão (e não se houver desmaio). Fragmentos de granada ficam por conta da zona da explosão.");
            _headMin = c.Bind(Section, "Head Hit Min Damage", 5f,
                new ConfigDescription("Dano total mínimo do golpe na cabeça para gerar concussão.",
                    new AcceptableValueRange<float>(0f, 50f)));
            _maxHit = c.Bind(Section, "Max Shock Per Hit", 0.8f,
                new ConfigDescription("Choque máximo gerado por um único golpe.",
                    new AcceptableValueRange<float>(0f, 1f)));
            _helmet = c.Bind(Section, "Helmet Reduction Percent", 25f,
                new ConfigDescription("Quanto um capacete com proteção reduz o choque de impacto na cabeça.",
                    new AcceptableValueRange<float>(0f, 80f)));
            _fall = c.Bind(Section, "Fall Enabled", true,
                "Queda grande gera concussão.");
            _fallMin = c.Bind(Section, "Fall Min Damage", 15f,
                new ConfigDescription("Dano de queda mínimo para gerar concussão.",
                    new AcceptableValueRange<float>(0f, 100f)));
            _cap = c.Bind(Section, "Combine Cap", 1f,
                new ConfigDescription("Teto do nível de choque combinado de várias fontes.",
                    new AcceptableValueRange<float>(0.5f, 1f), advanced));
            _meds = c.Bind(Section, "Realistic Meds Enabled", true,
                "Remédios atenuam a concussão em vez de removê-la na hora. Desligado = o jogo remove como no vanilla.");
            _analg = c.Bind(Section, "Analgesic Attenuation Percent", 28f,
                new ConfigDescription("Atenuação (%) de imagem e som por ibuprofeno e bálsamo; não muda o cambaleio.",
                    new AcceptableValueRange<float>(0f, 100f)));
            _mask = c.Bind(Section, "Stimulant Mask Percent", 60f,
                new ConfigDescription("Quanto (%) os estimulantes mascaram o choque enquanto fazem efeito.",
                    new AcceptableValueRange<float>(0f, 100f)));
            _morph = c.Bind(Section, "Morphine Attenuation Percent", 25f,
                new ConfigDescription("Atenuação (%) de imagem e som pela morfina; não cura e não muda o cambaleio.",
                    new AcceptableValueRange<float>(0f, 100f)));
            _rebound = c.Bind(Section, "Stimulant Rebound Percent", 40f,
                new ConfigDescription("Parte (%) do choque mascarado que volta ao fim do estimulante.",
                    new AcceptableValueRange<float>(0f, 100f)));
            _bots = c.Bind(Section, "Bots Triggers Enabled", true,
                "Bots recebem os mesmos gatilhos (desorientação e tropeço).");
            _nativeAcoustic = c.Bind(Section, "Native Sources Are Acoustic", true,
                new ConfigDescription("Fontes nativas sem tipo conhecido (mina, luz e som, zona de mapa) contam como acústicas para o headset. O efeito colateral de estimulante nunca conta.",
                    null, advanced));

            c.SettingChanged += (s, a) =>
            {
                if (a.ChangedSetting != null && a.ChangedSetting.Definition.Section == Section) Refresh();
            };
            ConcussionMaster.Changed += Refresh; // chave geral "Concussion Enabled"
            Refresh();
        }

        private static void Refresh()
        {
            Enabled = _enabled.Value && ConcussionMaster.On; GrenadeEnabled = _grenade.Value; WeakNeedsLos = _weakLos.Value; HeadHitEnabled = _headHit.Value;
            FallEnabled = _fall.Value; RealisticMeds = _meds.Value; BotsEnabled = _bots.Value; NativeAcoustic = _nativeAcoustic.Value;
            StrongZone = _strong.Value; MediumEnd = _mediumEnd.Value / 100f; WeakReach = _weakReach.Value; WallFactor = _wall.Value;
            HeadMinDamage = _headMin.Value; MaxPerHit = _maxHit.Value; HelmetReduction = _helmet.Value / 100f; FallMinDamage = _fallMin.Value;
            CombineCap = _cap.Value;
            AnalgesicPct = _analg.Value / 100f; StimMaskPct = _mask.Value / 100f; MorphinePct = _morph.Value / 100f; StimReboundPct = _rebound.Value / 100f;
        }
    }
}
