using BepInEx.Configuration;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 032 — opções F12 da seção "16. Concussão (Movimento)" (19 entradas) + cache. Lidas por CACHE (atualizado só em SettingChanged filtrado
    /// por seção); a inscrição é feita UMA vez no Awake. Valores provisórios para teste.
    /// </summary>
    internal static class ConcussionMoveCfg
    {
        private const string Section = "16. Concussão (Movimento)";

        internal static bool Enabled, StaggerEnabled, SprintCutEnabled, StumbleEnabled, HandsEnabled, LagEnabled, StaggerWithoutInput;
        internal static float MaxLateral, MaxSpeedVar, WaveSpeed, SprintThreshold, StumbleThreshold, StumbleChance, StumbleMinInterval, BotGroundHold;
        internal static float CrouchFactor, HandsPercent, LagPercent, LagAdsPercent, StaggerIdleMinLevel;
        internal static KeyboardShortcut KeyBotTest;

        private static ConfigEntry<bool> _enabled, _stagger, _sprintCut, _stumble, _hands, _lag, _staggerIdle;
        private static ConfigEntry<float> _lat, _var, _wave, _sprintTh, _stumbleTh, _stumbleCh, _stumbleMin, _botHold, _crouch, _handsPct, _lagPct, _lagAds, _staggerIdleMin;
        private static ConfigEntry<KeyboardShortcut> _keyBot;

        private static ConfigEntry<float> F(ConfigFile c, string name, float def, float min, float max, string tip)
            => c.Bind(Section, name, def, new ConfigDescription(tip, new AcceptableValueRange<float>(min, max)));

        internal static void Init(ConfigFile c)
        {
            var adv = new ConfigurationManagerAttributes { IsAdvanced = true };

            _enabled = c.Bind(Section, "Movement Enabled", true, "Liga o movimento da concussão (cambaleio, sprint, tropeção, mãos e arma). Desligado = só imagem e som.");
            _stagger = c.Bind(Section, "Stagger Enabled", true, "Liga o andar bêbado (desvio lateral e variação de velocidade).");
            _lat = F(c, "Stagger Max Lateral Percent", 30f, 0f, 60f, "Desvio lateral médio máximo do andar (% do passo), feito por empurrões de lado intermitentes.");
            _var = F(c, "Stagger Max Speed Variation Percent", 15f, 0f, 40f, "Variação máxima de velocidade (%).");
            _wave = F(c, "Stagger Wave Speed", 0.5f, 0f, 1f, "Velocidade das ondas do cambaleio (máx. ~1 variação por segundo).");
            _staggerIdle = c.Bind(Section, "Stagger Without Input", true, "O andar bêbado da concussão também move o personagem parado, sem comando de andar.");
            _staggerIdleMin = F(c, "Stagger Idle Min Level", 0.5f, 0f, 1f, "Nível de choque mínimo para o cambaleio agir sem comando.");
            _sprintCut = c.Bind(Section, "Sprint Cut Enabled", true, "Bloqueia o sprint com choque acima do limiar.");
            _sprintTh = F(c, "Sprint Cut Threshold", 0.35f, 0f, 1f, "Choque a partir do qual o sprint é bloqueado. 1 = nunca.");
            _stumble = c.Bind(Section, "Stumble Enabled", true, "Choque grave pode derrubar o personagem (sem prendê-lo).");
            _stumbleTh = F(c, "Stumble Threshold", 0.8f, 0f, 1f, "Choque a partir do qual pode haver tropeção. 1 = nunca.");
            _stumbleCh = F(c, "Stumble Chance Percent", 35f, 0f, 100f, "Chance de tropeçar a cada 3 s acima do limiar.");
            _stumbleMin = F(c, "Stumble Min Interval Seconds", 20f, 5f, 120f, "Intervalo mínimo entre tropeções.");
            _botHold = F(c, "Bot Ground Hold Seconds", 2f, 0.5f, 10f, "Tempo que o bot fica no chão depois de tropeçar.");
            _crouch = F(c, "Crouch Factor", 0.4f, 0f, 1f, "Quanto do cambaleio resta agachado (deitado = 0).");
            _hands = c.Bind(Section, "Hands Sway Enabled", true, "Mãos e arma balançam como braços sem stamina (não gasta a stamina real).");
            _handsPct = F(c, "Hands Sway Percent", 70f, 0f, 100f, "Intensidade máxima do balanço das mãos (100 = braços sem stamina).");
            _lag = c.Bind(Section, "Weapon Lag Enabled", true, "A arma e as mãos ficam para trás ao girar a câmera (peso). A câmera não muda.");
            _lagPct = F(c, "Weapon Lag Percent", 40f, 0f, 100f, "Intensidade do atraso da arma. 0 = sem atraso.");
            _lagAds = F(c, "Weapon Lag Ads Percent", 100f, 0f, 100f, "Atraso ao mirar (ADS) em % do valor do quadril. 0 = sem atraso em ADS.");
            _keyBot = c.Bind(Section, "Test Key Concuss Nearest Bot", new KeyboardShortcut(UnityEngine.KeyCode.Equals),
                new ConfigDescription("Tecla de teste: aplica a concussão completa ao bot sob a mira (ou o mais próximo até 30 m).", null, adv));

            c.SettingChanged += (s, a) =>
            {
                if (a.ChangedSetting != null && a.ChangedSetting.Definition.Section == Section) Refresh();
            };
            ConcussionMaster.Changed += Refresh; // chave geral "Concussion Enabled"
            Refresh();
        }

        private static void Refresh()
        {
            Enabled = _enabled.Value && ConcussionMaster.On; StaggerEnabled = _stagger.Value; SprintCutEnabled = _sprintCut.Value; StumbleEnabled = _stumble.Value;
            HandsEnabled = _hands.Value; LagEnabled = _lag.Value; StaggerWithoutInput = _staggerIdle.Value; StaggerIdleMinLevel = _staggerIdleMin.Value;
            MaxLateral = _lat.Value / 100f; MaxSpeedVar = _var.Value / 100f; WaveSpeed = _wave.Value;
            SprintThreshold = _sprintTh.Value; StumbleThreshold = _stumbleTh.Value; StumbleChance = _stumbleCh.Value; StumbleMinInterval = _stumbleMin.Value;
            BotGroundHold = _botHold.Value; CrouchFactor = _crouch.Value; HandsPercent = _handsPct.Value; LagPercent = _lagPct.Value; LagAdsPercent = _lagAds.Value;
            KeyBotTest = _keyBot.Value;
        }
    }
}
