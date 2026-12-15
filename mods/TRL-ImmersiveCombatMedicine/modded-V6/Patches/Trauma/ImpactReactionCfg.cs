using BepInEx.Configuration;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 035 — opções F12 da seção "19. Reação ao Impacto" + cache. Lidas por CACHE (atualizado só em SettingChanged filtrado por seção);
    /// a inscrição é feita UMA vez no Awake. Valores provisórios para teste. A reação é independente da chave geral da concussão.
    /// </summary>

    internal static class ImpactReactionCfg
    {
        private const string Section = "19. Reação ao Impacto";

        internal static bool CameraPitchFlip;
        internal static bool Enabled, CameraEnabled, LeanEnabled, TurnEnabled, DiveEnabled, BotsEnabled, ExplosionsEnabled, CameraFlip, DiagLog;
        internal static int StepsMedium, BotMaxReacting, PelletsForMedium, PelletsForStrong;
        internal static float MaxTurnDegrees, TurnSpeed, CameraTiltDegrees, LeanRiseSeconds, CooldownSeconds, DiveCooldownSeconds, AimLockMaxSeconds;
        internal static float LateralStepSeconds, Intensity, CutMedium, CutStrong, BotRange, BotRangeSqr, SpringHz, SpringDamping, Variation, CameraPitchDegrees, StepBurstPercent, StumbleBlockSeconds, MoveLockoutSeconds;
        // teste (tecla + F12): simula um tiro recebido

        private static ConfigEntry<bool> _enabled, _camera, _lean, _turn, _dive, _bots, _expl, _flip, _diag;
        private static ConfigEntry<int> _stepsM, _botMax, _pelM, _pelS;
        private static ConfigEntry<float> _springHz, _springZeta, _variation, _camPitch, _burst, _stumbleBlock, _lockout;
        private static ConfigEntry<bool> _pitchFlip;
        private static ConfigEntry<float> _maxTurn, _turnSpeed, _camDeg, _rise, _cool, _diveCool, _lock, _stepSec, _intensity, _cutM, _cutS, _botRange;

        private static ConfigEntry<float> F(ConfigFile c, string name, float def, float min, float max, string tip, ConfigurationManagerAttributes attr = null)
            => c.Bind(Section, name, def, attr != null ? new ConfigDescription(tip, new AcceptableValueRange<float>(min, max), attr) : new ConfigDescription(tip, new AcceptableValueRange<float>(min, max)));
        private static ConfigEntry<int> I(ConfigFile c, string name, int def, int min, int max, string tip, ConfigurationManagerAttributes attr = null)
            => c.Bind(Section, name, def, attr != null ? new ConfigDescription(tip, new AcceptableValueRange<int>(min, max), attr) : new ConfigDescription(tip, new AcceptableValueRange<int>(min, max)));

        internal static void Init(ConfigFile c)
        {
            var adv = new ConfigurationManagerAttributes { IsAdvanced = true };

            _enabled = c.Bind(Section, "Impact Reaction Enabled", true, "Liga todo o sistema de reação ao impacto (tranco, lean, giro e mergulho). Desligado = o personagem não reage à direção do tiro.");
            _camera = c.Bind(Section, "Camera Tilt Enabled", true, "Inclinação rápida da câmera para o lado do empurrão.");
            _lean = c.Bind(Section, "Fast Lean Enabled", true, "Lean (inclinação do corpo) rápido junto com a câmera; volta quando a reação termina.");
            _turn = c.Bind(Section, "Body Turn Enabled", true, "Giro do corpo para a direção da inércia nos níveis médio e forte. Trava a mira durante a reação.");
            _dive = c.Bind(Section, "Dive Enabled", false, "Mergulho no chão logo depois do giro no nível forte. Desligado até validar em jogo.");
            _bots = c.Bind(Section, "Bots Enabled", true, "Os bots também reagem (passos, giro e mergulho; sem câmera nem lean).");
            _expl = c.Bind(Section, "Explosions Enabled", true, "Explosões empurram pelo nível da zona da concussão.");
            _stepsM = I(c, "Steps Medium", 2, 0, 4, "Passos curtos para a frente no nível médio, freando a inércia (depois do giro).");
            _maxTurn = F(c, "Max Turn Degrees", 90f, 30f, 90f, "Giro máximo do corpo (proporcional à força e ao ângulo do tiro).");
            _turnSpeed = F(c, "Turn Speed Degrees Per Second", 300f, 120f, 720f, "Velocidade do giro; define também a duração da volta do lean (o lean termina com o giro).");
            _camDeg = F(c, "Camera Tilt Degrees", 6f, 0f, 15f, "Inclinação máxima da câmera (roll) no tiro mais forte.");
            _rise = F(c, "Lean Rise Seconds", 0.12f, 0.05f, 0.3f, "Tempo para o lean chegar à inclinação máxima.");
            _cool = F(c, "Reaction Cooldown Seconds", 0.4f, 0.1f, 2f, "Pausa mínima entre reações do mesmo alvo.");
            _diveCool = F(c, "Dive Cooldown Seconds", 3f, 1f, 15f, "Pausa mínima entre mergulhos do mesmo alvo.");
            _lock = F(c, "Aim Lock Max Seconds", 2.5f, 1f, 5f, "Tempo máximo da trava de mira/movimento. Liberada antes se a reação acabar, o jogador morrer ou desmaiar.");
            _stepSec = F(c, "Lateral Step Seconds", 0.3f, 0.15f, 0.6f, "Duração de cada passo da reação (laterais no fraco, para a frente no médio).");
            _camPitch = F(c, "Camera Pitch Degrees", 5f, 0f, 15f, "Empurrão da câmera para cima (tiro de frente) ou para baixo (tiro de trás, na nuca) e volta. 0 = sem empurrão vertical.");
            _burst = F(c, "Step Burst Percent", 100f, 0f, 100f, "Passos de reação em 'arrancada': começam rápidos (até a velocidade máxima de andar) e vão freando, como quem segura a inércia. 0 = passos na velocidade normal.");
            _pitchFlip = c.Bind(Section, "Camera Pitch Flip", false, new ConfigDescription("Ferramenta de teste: inverte o sentido do empurrão vertical da câmera (cima/baixo) se estiver trocado.", null, adv));
            _lockout = F(c, "Movement Reaction Lockout Seconds", 3f, 0f, 15f, "Depois de uma reação que MEXE o corpo (giro, passos ou mergulho), os tiros seguintes neste tempo só dão susto de câmera e lean, sem mover o personagem. Rajada não empurra o personagem várias vezes. 0 = sem trava.");
            _stumbleBlock = F(c, "Stumble Block After Hit Seconds", 4f, 0f, 15f, "Depois de um tiro com reação (ou golpe na cabeça), o tropeço da concussão (cair para a frente) não sorteia por este tempo: o mergulho do tiro é só o da reação ao impacto, na direção do tiro. 0 = sem bloqueio.");
            _springHz = F(c, "Spring Frequency Hz", 3.2f, 1.5f, 8f, "Rapidez da mola do lean e da câmera: maior = reage e volta mais depressa; menor = movimento mais lento e pesado.");
            _springZeta = F(c, "Spring Damping Ratio", 0.42f, 0.15f, 1f, "Quanto a mola 'balança': baixo = passa do ponto e balança mais; 1 = chega suave, sem balançar.");
            _variation = F(c, "Reaction Variation Percent", 12f, 0f, 30f, "Variação aleatória pequena de força, rapidez e giro a cada reação (para não ficar sempre igual). 0 = sempre igual.");
            _intensity = F(c, "Reaction Intensity", 1f, 0f, 2f, "Multiplica a inclinação da câmera, o lean e o giro. 1 = padrão.", adv);
            _cutM = F(c, "Level Cut Medium", 1.2f, 0.6f, 3f, "Pontuação mínima para o nível médio (fraco = 0,5 fixo).", adv);
            _cutS = F(c, "Level Cut Strong", 2f, 0.8f, 4f, "Pontuação mínima para o nível forte.", adv);
            _botRange = F(c, "Bot Range Meters", 80f, 20f, 150f, "Só bots a esta distância do jogador reagem (os outros são ignorados).", adv);
            _botMax = I(c, "Bot Max Reacting", 4, 1, 10, "Quantos bots podem estar reagindo ao mesmo tempo.", adv);
            _pelM = I(c, "Pellets For Medium", 2, 1, 12, "Quantos chumbos do mesmo disparo precisam acertar (cabeça ou tronco) para o nível médio.", adv);
            _pelS = I(c, "Pellets For Strong", 4, 1, 12, "Quantos chumbos do mesmo disparo precisam acertar para o nível forte.", adv);
            _flip = c.Bind(Section, "Camera Tilt Flip", false, new ConfigDescription("Ferramenta de teste: inverte o lado da inclinação da câmera se ela inclinar para o lado errado.", null, adv));
            _diag = c.Bind(Section, "Impact Diagnostics Log", true, new ConfigDescription("Diagnóstico temporário: registra no log os primeiros golpes recebidos (direção, origem, disparo, munição) e o resumo de custo no fim da raid.", null, adv));


            c.SettingChanged += (s, a) =>
            {
                if (a.ChangedSetting != null && a.ChangedSetting.Definition.Section == Section) Refresh();
            };
            Refresh();
        }

        private static void Refresh()
        {
            Enabled = _enabled.Value; CameraEnabled = _camera.Value; LeanEnabled = _lean.Value; TurnEnabled = _turn.Value; DiveEnabled = _dive.Value;
            BotsEnabled = _bots.Value; ExplosionsEnabled = _expl.Value; CameraFlip = _flip.Value; DiagLog = _diag.Value;
            StepsMedium = _stepsM.Value; BotMaxReacting = _botMax.Value; PelletsForMedium = _pelM.Value; PelletsForStrong = _pelS.Value;
            MaxTurnDegrees = _maxTurn.Value; TurnSpeed = _turnSpeed.Value; CameraTiltDegrees = _camDeg.Value; LeanRiseSeconds = _rise.Value;
            CooldownSeconds = _cool.Value; DiveCooldownSeconds = _diveCool.Value; AimLockMaxSeconds = _lock.Value; LateralStepSeconds = _stepSec.Value;
            MoveLockoutSeconds = _lockout.Value; StumbleBlockSeconds = _stumbleBlock.Value; CameraPitchDegrees = _camPitch.Value; StepBurstPercent = _burst.Value; CameraPitchFlip = _pitchFlip.Value;
            SpringHz = _springHz.Value; SpringDamping = _springZeta.Value; Variation = _variation.Value / 100f;
            Intensity = _intensity.Value; CutMedium = _cutM.Value; CutStrong = _cutS.Value;
            BotRange = _botRange.Value; BotRangeSqr = BotRange * BotRange;
        }
    }
}
