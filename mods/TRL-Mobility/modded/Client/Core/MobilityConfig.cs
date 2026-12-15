using System;
using BepInEx.Configuration;

namespace TarkovRedLine.Mobility.Core;

internal sealed class MobilityConfig
{
    internal const string GeneralSection = "1. General";
    internal const string PoseSection = "2. Crouch & Lean";
    internal const string ProneSection = "3. Prone";
    internal const string WalkSection = "4. Walk & Sprint";
    internal const string InertiaSection = "5. Inertia";
    internal const string BreathSection = "6. Hold Breath";
    internal const string DebugSection = "9. Debug";

    internal readonly ConfigEntry<bool> MasterEnabled;
    internal readonly ConfigEntry<bool> FasterPose;
    internal readonly ConfigEntry<float> PoseSpeedAdjust;
    internal readonly ConfigEntry<bool> FasterLean;
    internal readonly ConfigEntry<float> LeanSpeedAdjust;
    internal readonly ConfigEntry<bool> PoseBotsToo;
    internal readonly ConfigEntry<bool> ProneHandsBusyBlock;
    internal readonly ConfigEntry<bool> WalkSprint;
    internal readonly ConfigEntry<float> WalkSpeedAdjust;
    internal readonly ConfigEntry<float> SprintSpeedAdjust;
    internal readonly ConfigEntry<bool> WalkSprintBotsToo;
    internal readonly ConfigEntry<bool> CrouchRunOn;
    internal readonly ConfigEntry<float> CrouchRunSpeedAdjust;
    internal readonly ConfigEntry<float> CrouchRunPoseAdjust;
    internal readonly ConfigEntry<float> CrouchRunStaminaAdjust;
    internal readonly ConfigEntry<bool> ProneRunOn;
    internal readonly ConfigEntry<float> ProneRunSpeedAdjust;
    internal readonly ConfigEntry<float> ProneRunStaminaAdjust;
    internal readonly ConfigEntry<float> ProneRunFloorAdjust;
    internal readonly ConfigEntry<bool> InertiaOn;
    internal readonly ConfigEntry<float> InertiaStrengthAdjust;
    internal readonly ConfigEntry<float> InertiaCapAdjust;
    internal readonly ConfigEntry<bool> InertiaBotsToo;
    internal readonly ConfigEntry<bool> OxygenDrainOn;
    internal readonly ConfigEntry<float> OxygenDrainAdjust;
    internal readonly ConfigEntry<bool> BreathAudioOn;
    internal readonly ConfigEntry<float> BreathInVolume;
    internal readonly ConfigEntry<float> BreathOutVolume;
    internal readonly ConfigEntry<float> HeartbeatVolume;
    internal readonly ConfigEntry<bool> OxygenBarOn;
    internal readonly ConfigEntry<bool> DebugOverlay;
    internal readonly ConfigEntry<bool> SpeedReadout;
    internal readonly ConfigEntry<bool> DevTest;
    internal readonly ConfigEntry<bool> DevTestFails;

    internal event Action? AnyToggleChanged;

    internal MobilityConfig(ConfigFile cfg)
    {
        MasterEnabled = cfg.Bind(GeneralSection, "Enable Mod (Global)", true,
            new ConfigDescription(
                "Chave geral. Desligada, nenhuma mecânica do TRL-Mobility age no seu personagem; você continua vendo os outros jogadores usarem as mecânicas. Vale na hora, também no meio da raid.",
                null, new ConfigurationManagerAttributes { Order = 100 }));

        FasterPose = cfg.Bind(PoseSection, "Faster Crouch & Prone", true,
            new ConfigDescription(
                "Muda a velocidade de agachar, levantar e deitar do seu personagem. A velocidade base vem da parte de servidor; o ajuste abaixo multiplica a base. Vale só para o seu personagem; os outros jogadores veem a troca de postura na velocidade normal do jogo deles.",
                null, new ConfigurationManagerAttributes { Order = 50 }));
        PoseSpeedAdjust = cfg.Bind(PoseSection, "Crouch & Prone Speed Adjust", 1f,
            new ConfigDescription(
                "Multiplica a velocidade base de agachar e deitar enviada pelo servidor. 1 = a base. O servidor limita o resultado.",
                new AcceptableValueRange<float>(0.25f, 4f), new ConfigurationManagerAttributes { Order = 49 }));
        FasterLean = cfg.Bind(PoseSection, "Faster Lean (Q/E)", true,
            new ConfigDescription(
                "Muda a velocidade de inclinar o corpo com Q/E do seu personagem. A velocidade base vem da parte de servidor; o ajuste abaixo multiplica a base. Vale só para o seu personagem.",
                null, new ConfigurationManagerAttributes { Order = 40 }));
        LeanSpeedAdjust = cfg.Bind(PoseSection, "Lean Speed Adjust", 1f,
            new ConfigDescription(
                "Multiplica a velocidade base de inclinar (Q/E) enviada pelo servidor. 1 = a base. O servidor limita o resultado.",
                new AcceptableValueRange<float>(0.25f, 5f), new ConfigurationManagerAttributes { Order = 39 }));
        PoseBotsToo = cfg.Bind(PoseSection, "Bots Too (Host/Headless)", true,
            new ConfigDescription(
                "Só tem efeito na máquina que simula os bots (jogo solo, anfitrião do FIKA sem headless, ou o headless). Ligada, os bots dessa máquina agacham, deitam e inclinam com as mesmas velocidades acima. Nunca muda o personagem de outro jogador; no convidado, não faz nada.",
                null, new ConfigurationManagerAttributes { Order = 30 }));

        ProneHandsBusyBlock = cfg.Bind(ProneSection, "Block Movement While Hands Busy", true,
            new ConfigDescription(
                "Deitado (prone), o personagem não se move enquanto uma ação de mão acontece (checar carregador, checar câmara, examinar a arma). Em pé e agachado, nada muda. Vale só para o seu personagem.",
                null, new ConfigurationManagerAttributes { Order = 10 }));

        WalkSprint = cfg.Bind(WalkSection, "Walk & Sprint Speed", true,
            new ConfigDescription(
                "Reduz a velocidade geral de andar e de correr do seu personagem para 80% da do jogo (valores da parte de servidor; os ajustes abaixo multiplicam a base). O peso e o colete continuam reduzindo como no jogo, por cima disso. Desligada, velocidade normal do jogo. Vale só para o seu personagem.",
                null, new ConfigurationManagerAttributes { Order = 50 }));
        WalkSpeedAdjust = cfg.Bind(WalkSection, "Walk Speed Adjust", 1f,
            new ConfigDescription(
                "Multiplica a velocidade base de andar enviada pelo servidor. 1 = a base (80% do jogo); 1,25 = a do jogo; 1,75 = o máximo que o jogo aceita. O servidor limita o resultado.",
                new AcceptableValueRange<float>(0.125f, 1.75f), new ConfigurationManagerAttributes { Order = 49 }));
        SprintSpeedAdjust = cfg.Bind(WalkSection, "Sprint Speed Adjust", 1f,
            new ConfigDescription(
                "Multiplica a velocidade base de correr enviada pelo servidor. 1 = a base (80% do jogo); 1,25 = a do jogo. O servidor limita o resultado.",
                new AcceptableValueRange<float>(0.125f, 2.5f), new ConfigurationManagerAttributes { Order = 48 }));
        WalkSprintBotsToo = cfg.Bind(WalkSection, "Bots Too (Host/Headless)", true,
            new ConfigDescription(
                "Só tem efeito na máquina que simula os bots (jogo solo, anfitrião do FIKA sem headless, ou o headless). Ligada, os bots dessa máquina andam e correm com as mesmas velocidades acima. Só age com \"Walk & Sprint Speed\" ligada. Nunca muda o personagem de outro jogador; no convidado, não faz nada.",
                null, new ConfigurationManagerAttributes { Order = 30 }));

        CrouchRunOn = cfg.Bind(WalkSection, "Crouch Run", true,
            new ConfigDescription(
                "Segurar a tecla de correr agachado mantém o personagem agachado e aumenta a velocidade, em vez de levantá-lo. Gasta a stamina de corrida do jogo. Desligada, segurar correr agachado levanta o personagem, como no jogo. Vale só para o seu personagem.",
                null, new ConfigurationManagerAttributes { Order = 20 }));
        CrouchRunSpeedAdjust = cfg.Bind(WalkSection, "Crouch Run Speed Adjust", 1f,
            new ConfigDescription(
                "Multiplica a velocidade base de correr agachado enviada pelo servidor (×1,25). 1 = a base. O servidor limita o resultado.",
                new AcceptableValueRange<float>(0.5f, 2f), new ConfigurationManagerAttributes { Order = 19 }));
        CrouchRunPoseAdjust = cfg.Bind(WalkSection, "Crouch Run Pose Threshold Adjust", 0f,
            new ConfigDescription(
                "Soma ao nível de postura base (0,5) abaixo do qual o correr agachado age. Acima dele, a tecla de correr levanta e corre normal, como no jogo. O servidor limita o resultado.",
                new AcceptableValueRange<float>(-0.5f, 0.5f), new ConfigurationManagerAttributes { Order = 18 }));
        CrouchRunStaminaAdjust = cfg.Bind(WalkSection, "Crouch Run Stamina Surcharge", 0f,
            new ConfigDescription(
                "Gasto extra de stamina por segundo ao correr agachado, somado ao gasto normal de corrida. 0 = só o gasto do jogo. O servidor limita o resultado.",
                new AcceptableValueRange<float>(0f, 30f), new ConfigurationManagerAttributes { Order = 17 }));

        ProneRunOn = cfg.Bind(WalkSection, "Prone Run", true,
            new ConfigDescription(
                "Segurar a tecla de correr deitado faz o personagem rastejar mais rápido, gastando stamina (o jogo não gasta stamina rastejando). Acaba a stamina, volta ao rastejo normal. Com a chave ligada, a rodinha do mouse também deixa o rastejo mais lento. Desligada, rastejo normal do jogo. Vale só para o seu personagem; os outros jogadores veem as pernas no ritmo certo.",
                null, new ConfigurationManagerAttributes { Order = 10 }));
        ProneRunSpeedAdjust = cfg.Bind(WalkSection, "Prone Run Speed Adjust", 1f,
            new ConfigDescription(
                "Multiplica a velocidade base de rastejar rápido enviada pelo servidor (×1,25). 1 = a base. O servidor limita o resultado.",
                new AcceptableValueRange<float>(0.5f, 2f), new ConfigurationManagerAttributes { Order = 9 }));
        ProneRunStaminaAdjust = cfg.Bind(WalkSection, "Prone Run Stamina Adjust", 0f,
            new ConfigDescription(
                "Soma ao gasto base de stamina por segundo ao rastejar rápido (8). 0 = a base. O servidor limita o resultado.",
                new AcceptableValueRange<float>(-8f, 22f), new ConfigurationManagerAttributes { Order = 8 }));
        ProneRunFloorAdjust = cfg.Bind(WalkSection, "Prone Slow Crawl Floor Adjust", 0f,
            new ConfigDescription(
                "Com a chave ligada, a rodinha do mouse também deixa o rastejo normal mais lento. Isto soma ao limite mínimo base dessa lentidão (0,4 = 40% do normal). 0 = a base. O servidor limita o resultado.",
                new AcceptableValueRange<float>(-0.3f, 0.6f), new ConfigurationManagerAttributes { Order = 7 }));

        // Item 006. On by default, light (user, 2026-12-14 23:34 and 23:39).
        InertiaOn = cfg.Bind(InertiaSection, "Body Inertia", true,
            new ConfigDescription(
                "Deixa o corpo do seu personagem um pouco mais pesado: arrancada, freada, troca de direção, inclinar e pular ficam mais lentos. O jogo já conta o peso que você carrega, então o acréscimo diminui com a carga e some quando você já está muito pesado. Desligada, inércia normal do jogo. A velocidade de virar a arma fica a do jogo. Se \"Use Inertia\" estiver desligado no FIKA, não faz nada.",
                null, new ConfigurationManagerAttributes { Order = 50 }));
        InertiaStrengthAdjust = cfg.Bind(InertiaSection, "Inertia Strength Adjust", 0f,
            new ConfigDescription(
                "Soma à força base enviada pelo servidor (0,3). A força leva a inércia do jogo em direção ao teto: 0 = a do jogo, 1 = direto no teto.",
                new AcceptableValueRange<float>(-0.3f, 0.7f), new ConfigurationManagerAttributes { Order = 49 }));
        InertiaCapAdjust = cfg.Bind(InertiaSection, "Inertia Cap Adjust", 0f,
            new ConfigDescription(
                "Soma ao teto base enviado pelo servidor (0,7). Acima do teto, vale a inércia do jogo. Teto mais alto deixa a arrancada da corrida mais demorada; o limite é 0,9 porque em 1 a corrida não acelera.",
                new AcceptableValueRange<float>(-0.6f, 0.2f), new ConfigurationManagerAttributes { Order = 48 }));
        InertiaBotsToo = cfg.Bind(InertiaSection, "Bots Too (Host/Headless)", false,
            new ConfigDescription(
                "Só tem efeito na máquina que simula os bots (jogo solo, anfitrião do FIKA sem headless, ou o headless). Ligada, os bots dessa máquina recebem a mesma inércia. Só age com \"Body Inertia\" ligada. Nunca muda o personagem de outro jogador; no convidado, não faz nada.",
                null, new ConfigurationManagerAttributes { Order = 30 }));

        OxygenDrainOn = cfg.Bind(BreathSection, "Oxygen Drain", true,
            new ConfigDescription(
                "Prender a respiração gasta oxigênio mais rápido (base: 5 por segundo a mais que o jogo, como no StancesAndMobility). Vale só para o seu personagem.",
                null, new ConfigurationManagerAttributes { Order = 50 }));
        OxygenDrainAdjust = cfg.Bind(BreathSection, "Oxygen Drain Adjust", 0f,
            new ConfigDescription(
                "Soma ao gasto extra base enviado pelo servidor (5 por segundo). 0 = a base. O servidor limita o resultado.",
                new AcceptableValueRange<float>(-5f, 45f), new ConfigurationManagerAttributes { Order = 49 }));
        BreathAudioOn = cfg.Bind(BreathSection, "Breath Audio", true,
            new ConfigDescription(
                "Som de inspirar ao prender a respiração, de expirar ao soltar e batimento do coração enquanto está presa. Só o som, no seu jogo.",
                null, new ConfigurationManagerAttributes { Order = 40 }));
        BreathInVolume = cfg.Bind(BreathSection, "Breath In Volume", 0.05f,
            new ConfigDescription("Volume do som de inspirar.", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { Order = 39 }));
        BreathOutVolume = cfg.Bind(BreathSection, "Breath Out Volume", 0.05f,
            new ConfigDescription("Volume do som de expirar.", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { Order = 38 }));
        HeartbeatVolume = cfg.Bind(BreathSection, "Heartbeat Volume", 0.05f,
            new ConfigDescription("Volume do batimento do coração.", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { Order = 37 }));
        OxygenBarOn = cfg.Bind(BreathSection, "Oxygen Bar", false,
            new ConfigDescription(
                "Mostra uma barra de oxigênio no HUD do jogo, logo abaixo da barra de stamina de corrida, enquanto a respiração está presa. Desligada por padrão, como no StancesAndMobility.",
                null, new ConfigurationManagerAttributes { Order = 30 }));

        DebugOverlay = cfg.Bind(DebugSection, "Debug Overlay", false,
            new ConfigDescription(
                "Mostra na tela o custo de cada recurso do TRL-Mobility em ms por quadro (média e pico) e o total contra a meta de 0,05 ms. Só aparece na raid e no hideout. Desligado, a tela não existe e nada é medido.",
                null, new ConfigurationManagerAttributes { Order = 30 }));

        SpeedReadout = cfg.Bind(DebugSection, "Speed Readout", false,
            new ConfigDescription(
                "Mostra no Debug Overlay a velocidade real (m/s) do seu personagem e do personagem mais próximo, e os limites de velocidade que o jogo informa para cada um. Também grava uma linha no log a cada 2 segundos. Só mede; não muda nada no jogo. Precisa do Debug Overlay ligado.",
                null, new ConfigurationManagerAttributes { Order = 25 }));

        DevTest = cfg.Bind(DebugSection, "Dev Test Feature", false,
            new ConfigDescription(
                "Teste de desenvolvimento: recurso vazio que liga e desliga sem efeito no jogo, para conferir o ciclo de raid e hideout no log.",
                null, new ConfigurationManagerAttributes { Order = 20, IsAdvanced = true }));

        DevTestFails = cfg.Bind(DebugSection, "Dev Test Feature Fails", false,
            new ConfigDescription(
                "Teste de desenvolvimento: faz o recurso de teste falhar ao ligar, para conferir que a falha fica isolada e gera um único aviso no log.",
                null, new ConfigurationManagerAttributes { Order = 10, IsAdvanced = true }));

        MasterEnabled.SettingChanged += OnToggleChanged;
        ProneHandsBusyBlock.SettingChanged += OnToggleChanged;
        WalkSprint.SettingChanged += OnToggleChanged;
        WalkSprintBotsToo.SettingChanged += OnToggleChanged;
        CrouchRunOn.SettingChanged += OnToggleChanged;
        ProneRunOn.SettingChanged += OnToggleChanged;
        InertiaOn.SettingChanged += OnToggleChanged;
        InertiaBotsToo.SettingChanged += OnToggleChanged;
        OxygenDrainOn.SettingChanged += OnToggleChanged;
        BreathAudioOn.SettingChanged += OnToggleChanged;
        OxygenBarOn.SettingChanged += OnToggleChanged;
        WalkSpeedAdjust.SettingChanged += OnWalkAdjustChanged;
        SprintSpeedAdjust.SettingChanged += OnWalkAdjustChanged;
        FasterPose.SettingChanged += OnPoseKeyChanged;
        FasterLean.SettingChanged += OnPoseKeyChanged;
        PoseBotsToo.SettingChanged += OnToggleChanged;
        PoseSpeedAdjust.SettingChanged += OnPoseAdjustChanged;
        LeanSpeedAdjust.SettingChanged += OnPoseAdjustChanged;
        DebugOverlay.SettingChanged += OnToggleChanged;
        SpeedReadout.SettingChanged += OnToggleChanged;
        DevTest.SettingChanged += OnToggleChanged;
        DevTestFails.SettingChanged += OnToggleChanged;
    }

    private void OnToggleChanged(object sender, EventArgs e) => AnyToggleChanged?.Invoke();

    // Item 009: which of crouch/lean is changed is decided when a character is wrapped, so a change of either key
    // restarts both features (off, then Sync turns them on again with the new choice).
    private void OnPoseKeyChanged(object sender, EventArgs e) => PoseKeysChanged?.Invoke();
    private void OnPoseAdjustChanged(object sender, EventArgs e) => PoseAdjustChanged?.Invoke();
    internal event Action? PoseKeysChanged;
    internal event Action? PoseAdjustChanged;
    private void OnWalkAdjustChanged(object sender, EventArgs e) => WalkAdjustChanged?.Invoke();
    internal event Action? WalkAdjustChanged;
}

/// <summary>Read by ConfigurationManager by type name (standard BepInEx pattern, no dependency).</summary>
internal sealed class ConfigurationManagerAttributes
{
    public int? Order;
    public bool? IsAdvanced;
}
