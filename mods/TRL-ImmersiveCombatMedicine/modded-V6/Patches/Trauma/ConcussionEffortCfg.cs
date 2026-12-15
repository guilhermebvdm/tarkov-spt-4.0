using BepInEx.Configuration;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 034 — opções F12 da seção "18. Concussão (Esforço)" (51 entradas) + cache. Lidas por CACHE (atualizado só em SettingChanged filtrado por
    /// seção); a inscrição é feita UMA vez no Awake. Valores provisórios para teste.
    /// </summary>
    internal static class ConcussionEffortCfg
    {
        private const string Section = "18. Concussão (Esforço)";

        // cache
        internal static bool HoldWhileFull, Enabled, SprintCounts, JumpCounts, FaintEnabled, SubEnabled, VertigoEnabled, RelapseEnabled, MedsProtect, AccumEnabled, RelapseCounts, BlackoutThirdEnabled;
        internal static float Sensitivity, SecondsFillSprinting, EffortPerMeterFall, LandingMinFall, LandingMaxEffort, WeightEffortMax, BurstWindow, BurstThreshold, EffortPerDegree, RestSeconds, AggravationMax, WarnFrom;
        internal static float FaintMinShock, FaintFullSeconds, FaintProtectionSeconds, SubSeconds, PulseMin, PulseMax, PulseMaxPercent, VertigoPercent;
        internal static float IntervalStart, IntervalEnd, IntervalFullBar, RelapseFullSeconds, RelapseShock, RelapseSeconds, RelapseMinInterval;
        internal static float AccumWindow, DurationMul2, DurationMul3, IntensityMul2, IntensityMul3, SubSeconds2, SubSeconds3, EffortMul2, EffortMul3;
        internal static float BlackoutChance, BlackoutMinIntensity;
        internal static KeyboardShortcut KeyFillBar, KeyStartSub;

        private static ConfigEntry<bool> _vertEn, _holdFull, _enabled, _sprint, _jump, _faintEn, _subEn, _relEn, _meds, _accum, _relCounts, _blkEn;
        private static ConfigEntry<float> _vertPct, _sens, _fillSprint, _perMeter, _landMin, _landMax, _weightMax, _burstWin, _burstThr, _perDeg, _rest, _aggMax, _warn, _faintMin, _faintFull, _faintProt, _subSec;
        private static ConfigEntry<float> _pMin, _pMax, _pInt, _iStart, _iEnd, _iFull, _relFull, _relShock, _relSec, _relMin;
        private static ConfigEntry<float> _window, _dm2, _dm3, _im2, _im3, _ss2, _ss3, _em2, _em3, _blkChance, _blkMin;
        private static ConfigEntry<KeyboardShortcut> _keyFill, _keySub;

        private static ConfigEntry<float> F(ConfigFile c, string name, float def, float min, float max, string tip, ConfigurationManagerAttributes attr = null)
            => c.Bind(Section, name, def, attr == null
                ? new ConfigDescription(tip, new AcceptableValueRange<float>(min, max))
                : new ConfigDescription(tip, new AcceptableValueRange<float>(min, max), attr));

        internal static void Init(ConfigFile c)
        {
            var adv = new ConfigurationManagerAttributes { IsAdvanced = true };

            _enabled = c.Bind(Section, "Effort Enabled", true, "Liga o esforço, o agravante e a sub-concussão. Desligado = só a concussão do 033.");
            _sens = F(c, "Effort Sensitivity", 1f, 0f, 2f, "Quão rápido o esforço enche a barra. 0 = a barra nunca sobe.");
            _burstWin = F(c, "Turn Burst Window Seconds", 0.15f, 0.05f, 0.5f, "Janela curta em que os graus girados são somados para detectar um giro MUITO rápido.");
            _burstThr = F(c, "Turn Burst Threshold Degrees", 60f, 10f, 120f, "Graus girados dentro da janela a partir dos quais o giro conta como esforço (abaixo disso, tranquilo).");
            _perDeg = F(c, "Effort Per Degree", 0.003f, 0f, 0.01f, "Quanto cada grau girado em rajada soma na barra (estalo de 90° ≈ 0,09; de 180° ≈ 0,36).");
            _sprint = c.Bind(Section, "Sprint Counts As Effort", true, "Correr conta como esforço.");
            _jump = c.Bind(Section, "Jump Counts As Effort", true, "O pouso de pulo ou queda conta como esforço (proporcional à altura da queda).");
            _holdFull = c.Bind(Section, "Hold Concussion While Bar Full", true,
                "Enquanto a barra de esforço estiver cheia, a contagem de duração da concussão fica reiniciada (a concussão não acaba); só quando a barra deixa de estar cheia a contagem começa a cair.");
            _fillSprint = F(c, "Seconds To Fill Sprinting", 25f, 5f, 120f, "Tempo para encher a barra só correndo.");
            _perMeter = F(c, "Effort Per Meter Fallen", 0.17f, 0f, 0.5f, "Esforço somado no pouso por metro de queda (1 m ≈ 0,17; 3 m ≈ 0,5).");
            _landMin = F(c, "Landing Min Fall Meters", 0.5f, 0f, 2f, "Queda menor que isso (pulinho) não conta.");
            _landMax = F(c, "Landing Max Effort", 0.6f, 0.1f, 1f, "Teto do esforço de um único pouso.");
            _weightMax = F(c, "Weight Effort Multiplier Max", 1.5f, 1f, 3f, "Multiplicador do esforço de sprint e pouso com sobrepeso máximo (peso leve = ×1).");
            _rest = F(c, "Rest Seconds To Empty", 8f, 5f, 120f, "Tempo de repouso para esvaziar a barra cheia.");
            _aggMax = F(c, "Aggravation Max Shock", 0.5f, 0f, 0.5f, "Acréscimo máximo de choque pelo esforço. 0 = sem agravante.");
            _warn = F(c, "Warning From Bar", 0.7f, 0f, 1f, "A partir de quanto da barra o aviso (visão estreita e som abafado) começa. 1 = sem aviso.");
            _faintEn = c.Bind(Section, "Aggravation Faint Enabled", true, "Esforço demais com choque alto pode fazer desmaiar.");
            _faintMin = F(c, "Aggravation Faint Min Shock", 0.6f, 0f, 1f, "Choque mínimo para desmaiar por esforço. 1 = nunca.");
            _faintFull = F(c, "Aggravation Faint Full Seconds", 15f, 1f, 15f, "Tempo com a barra cheia para desmaiar.");
            _faintProt = F(c, "Faint Protection Seconds", 60f, 10f, 300f, "Proteção contra novo desmaio por esforço (e apagão) depois de acordar.");
            _vertEn = c.Bind(Section, "Vertigo Enabled", true, "Tontura visual leve enquanto a barra de esforço SOBE (avisa que o esforço está demais). Sai quando a barra estabiliza ou desce.");
            _vertPct = F(c, "Vertigo Max Intensity Percent", 20f, 0f, 60f, "Intensidade da vertigem com a barra cheia (% da visão dupla da concussão). Cresce com o valor da barra.");
            _subEn = c.Bind(Section, "Subconcussion Enabled", true, "Liga a sub-concussão (pulsos e recaída) depois da concussão.");
            _subSec = F(c, "Subconcussion Seconds", 120f, 30f, 900f, "Duração da sub-concussão (1ª concussão).");
            _pMin = F(c, "Pulse Min Seconds", 1f, 0.5f, 5f, "Duração mínima de um pulso de visão dupla.");
            _pMax = F(c, "Pulse Max Seconds", 5f, 1f, 10f, "Duração máxima de um pulso (≥ mínima).");
            _pInt = F(c, "Pulse Max Intensity Percent", 20f, 0f, 60f, "Intensidade máxima do pulso (% da visão dupla da concussão).");
            _iStart = F(c, "Pulse Interval Start Seconds", 40f, 5f, 300f, "Intervalo médio entre pulsos no início, em repouso.");
            _iEnd = F(c, "Pulse Interval End Seconds", 120f, 5f, 600f, "Intervalo médio entre pulsos no fim, em repouso.");
            _iFull = F(c, "Pulse Interval Full Bar Seconds", 10f, 3f, 60f, "Intervalo médio com a barra cheia.");
            _relEn = c.Bind(Section, "Relapse Enabled", true, "Esforço na sub-concussão pode causar uma nova concussão.");
            _relFull = F(c, "Relapse Full Bar Seconds", 12f, 1f, 30f, "Tempo com a barra cheia para a recaída.");
            _relShock = F(c, "Relapse Shock", 0.5f, 0.1f, 1f, "Choque-base da recaída (antes dos multiplicadores).");
            _relSec = F(c, "Relapse Seconds", 8f, 3f, 30f, "Duração-base da recaída.");
            _relMin = F(c, "Relapse Min Interval Seconds", 120f, 10f, 300f, "Intervalo mínimo entre recaídas.");
            _meds = c.Bind(Section, "Meds Protect Subconcussion", true, "Remédios protegem da sub-concussão enquanto fazem efeito.");
            _accum = c.Bind(Section, "Accumulation Enabled", true, "Concussões seguidas ficam mais fortes (2ª e 3ª). Desligado = toda concussão vale como a 1ª.");
            _window = F(c, "Accumulation Window Seconds", 15f, 0f, 60f, "Concussões dentro dessa janela contam como uma.", adv);
            _relCounts = c.Bind(Section, "Relapse Counts In Accumulation", true, "A recaída conta como concussão no acúmulo.");
            _dm2 = F(c, "Duration Multiplier 2nd", 2f, 1f, 4f, "Multiplicador de duração da 2ª concussão.");
            _dm3 = F(c, "Duration Multiplier 3rd Plus", 2f, 1f, 4f, "Multiplicador de duração da 3ª concussão em diante.");
            _im2 = F(c, "Intensity Multiplier 2nd", 1.4f, 1f, 3f, "Multiplicador de intensidade da 2ª concussão (teto 1).");
            _im3 = F(c, "Intensity Multiplier 3rd Plus", 1.7f, 1f, 3f, "Multiplicador de intensidade da 3ª concussão em diante (teto 1).");
            _ss2 = F(c, "Subconcussion Seconds 2nd", 180f, 30f, 1200f, "Duração da sub-concussão após a 2ª concussão.");
            _ss3 = F(c, "Subconcussion Seconds 3rd Plus", 240f, 30f, 1200f, "Duração da sub-concussão após a 3ª concussão.");
            _em2 = F(c, "Effort Multiplier 2nd", 1.25f, 1f, 3f, "Quão mais rápido a barra sobe com a 2ª concussão.");
            _em3 = F(c, "Effort Multiplier 3rd Plus", 1.5f, 1f, 3f, "Quão mais rápido a barra sobe com a 3ª concussão em diante.");
            _blkEn = c.Bind(Section, "Blackout On Third Enabled", true, "A 3ª concussão forte pode causar apagão (desmaio).");
            _blkChance = F(c, "Blackout On Third Chance Percent", 35f, 0f, 100f, "Chance de apagão na 3ª concussão.");
            _blkMin = F(c, "Blackout On Third Min Intensity", 0.5f, 0f, 1f, "Intensidade mínima da 3ª concussão para o apagão.");
            _keyFill = c.Bind(Section, "Test Key Fill Effort Bar", KeyboardShortcut.Empty,
                new ConfigDescription("Tecla de teste: enche a barra de esforço.", null, adv));
            _keySub = c.Bind(Section, "Test Key Start Subconcussion", KeyboardShortcut.Empty,
                new ConfigDescription("Tecla de teste: inicia a sub-concussão agora.", null, adv));

            c.SettingChanged += (s, a) =>
            {
                if (a.ChangedSetting != null && a.ChangedSetting.Definition.Section == Section) Refresh();
            };
            ConcussionMaster.Changed += Refresh; // chave geral "Concussion Enabled"
            Refresh();
        }

        private static void Refresh()
        {
            HoldWhileFull = _holdFull.Value; Enabled = _enabled.Value && ConcussionMaster.On; SprintCounts = _sprint.Value; JumpCounts = _jump.Value; FaintEnabled = _faintEn.Value; SubEnabled = _subEn.Value; VertigoEnabled = _vertEn.Value; VertigoPercent = _vertPct.Value;
            RelapseEnabled = _relEn.Value; MedsProtect = _meds.Value; AccumEnabled = _accum.Value; RelapseCounts = _relCounts.Value; BlackoutThirdEnabled = _blkEn.Value;
            Sensitivity = _sens.Value; SecondsFillSprinting = _fillSprint.Value;
            BurstWindow = _burstWin.Value; BurstThreshold = _burstThr.Value; EffortPerDegree = _perDeg.Value;
            EffortPerMeterFall = _perMeter.Value; LandingMinFall = _landMin.Value; LandingMaxEffort = _landMax.Value; WeightEffortMax = _weightMax.Value; RestSeconds = _rest.Value; AggravationMax = _aggMax.Value; WarnFrom = _warn.Value;
            FaintMinShock = _faintMin.Value; FaintFullSeconds = _faintFull.Value; FaintProtectionSeconds = _faintProt.Value; SubSeconds = _subSec.Value;
            PulseMin = _pMin.Value; PulseMax = _pMax.Value; PulseMaxPercent = _pInt.Value;
            IntervalStart = _iStart.Value; IntervalEnd = _iEnd.Value; IntervalFullBar = _iFull.Value;
            RelapseFullSeconds = _relFull.Value; RelapseShock = _relShock.Value; RelapseSeconds = _relSec.Value; RelapseMinInterval = _relMin.Value;
            AccumWindow = _window.Value; DurationMul2 = _dm2.Value; DurationMul3 = _dm3.Value; IntensityMul2 = _im2.Value; IntensityMul3 = _im3.Value;
            SubSeconds2 = _ss2.Value; SubSeconds3 = _ss3.Value; EffortMul2 = _em2.Value; EffortMul3 = _em3.Value;
            BlackoutChance = _blkChance.Value; BlackoutMinIntensity = _blkMin.Value;
            KeyFillBar = _keyFill.Value; KeyStartSub = _keySub.Value;
        }
    }
}
