using System;
using BepInEx.Configuration;
using TarkovRedLine.Handling.Features;
using UnityEngine;

namespace TarkovRedLine.Handling.Core;

internal sealed class HandlingConfig
{
    internal readonly ConfigEntry<bool> MasterEnabled;
    internal readonly ConfigEntry<bool> CostOverlay;

    // H-002: posturas (seção "2. Stances")
    internal readonly ConfigEntry<bool> StancesEnabled;
    internal readonly ConfigEntry<bool> Stance0InCycle;
    internal readonly ConfigEntry<bool> Stance1InCycle;
    internal readonly ConfigEntry<bool> Stance2InCycle;
    internal readonly ConfigEntry<bool> Stance3InCycle;
    internal readonly ConfigEntry<KeyCode> StanceCycleHotkey;
    internal readonly ConfigEntry<KeyCode> Stance0Hotkey;
    internal readonly ConfigEntry<KeyCode> Stance1Hotkey;
    internal readonly ConfigEntry<KeyCode> Stance2Hotkey;
    internal readonly ConfigEntry<KeyCode> Stance3Hotkey;
    internal readonly ConfigEntry<bool> MouseWheelStance;
    internal readonly ConfigEntry<KeyCode> MouseWheelModifier;
    internal readonly ConfigEntry<ScrollMode> MouseWheelMode;
    internal readonly ConfigEntry<bool> StartInLowReady;
    internal readonly ConfigEntry<bool> BlockActiveMountInStance;

    // H-003: pose e câmera
    internal readonly ConfigEntry<bool> StraightenCantedSights;
    internal readonly ConfigEntry<bool> CameraPositionEnabled;
    internal readonly ConfigEntry<float> CameraSide;
    internal readonly ConfigEntry<float> CameraUp;
    internal readonly ConfigEntry<float> CameraForward;
    internal event Action? CameraOffsetChanged;

    // H-004: mira
    internal readonly ConfigEntry<int> AdsSpeedCompression;
    internal event Action? AdsSpeedChanged;
#if DEBUG
    internal readonly ConfigEntry<bool> DevTest;
    internal readonly ConfigEntry<bool> DevTestFails;
    internal readonly ConfigEntry<float> DevProbeOffset;
#endif
    internal event Action? AnyToggleChanged;

    internal HandlingConfig(ConfigFile cfg, bool forceFail)
    {
        if (forceFail) cfg.Bind("9. Debug", "Broken=Key", false, "teste: o BepInEx recusa '=' no nome");

        MasterEnabled = cfg.Bind("1. General", "Enable Mod (Global)", true,
            "Chave geral. Desligada, nenhuma mecânica do TRL-Handling age no seu personagem; você continua vendo os outros jogadores usarem as mecânicas. Vale na hora, também no meio da raid.");
        CostOverlay = cfg.Bind("9. Debug", "Cost Overlay", false,
            new ConfigDescription("Mostra na tela o custo de cada recurso do mod em ms por quadro (média e pico) e o total contra a meta de 0,05 ms. Só aparece na raid e no hideout.",
                null, new ConfigurationManagerAttributes { IsAdvanced = true }));
        MasterEnabled.SettingChanged += OnChanged;

        const string S = "2. Stances";
        StancesEnabled = cfg.Bind(S, "Enable Stances", true, Desc(
            "Liga as posturas da arma (Stance 0 a 3) no seu personagem: teclas, roda do mouse e travas. Desligada, a arma fica na Stance 0 do jogo base e as teclas não fazem nada; você continua vendo os outros jogadores trocarem de postura.", 100));
        Stance0InCycle = cfg.Bind(S, "Stance 0 - Vanilla In Cycle", false, Desc(
            "A Stance 0 entra no ciclo da tecla de ciclo e da roda no modo Cycle.", 90));
        Stance1InCycle = cfg.Bind(S, "Stance 1 - High Ready In Cycle", true, Desc(
            "A Stance 1 (High Ready) entra no ciclo da tecla de ciclo e da roda no modo Cycle.", 89));
        Stance2InCycle = cfg.Bind(S, "Stance 2 - Low Ready In Cycle", true, Desc(
            "A Stance 2 (Low Ready) entra no ciclo da tecla de ciclo e da roda no modo Cycle.", 88));
        Stance3InCycle = cfg.Bind(S, "Stance 3 - Custom In Cycle", true, Desc(
            "A Stance 3 (Custom) entra no ciclo da tecla de ciclo e da roda no modo Cycle.", 87));
        StanceCycleHotkey = cfg.Bind(S, "Stance Cycle Hotkey", KeyCode.None, Desc(
            "Tecla que passa para a próxima postura do ciclo, pulando as que estão fora dele.", 80));
        Stance0Hotkey = cfg.Bind(S, "Stance 0 - Vanilla Hotkey", KeyCode.None, Desc(
            "Tecla que volta à Stance 0. Ignorada mirando, deitado ou sem arma de fogo nas mãos.", 79));
        Stance1Hotkey = cfg.Bind(S, "Stance 1 - High Ready Hotkey", KeyCode.None, Desc(
            "Tecla da Stance 1 (High Ready). Apertar já nela volta à Stance 0. Ignorada mirando, deitado ou sem arma de fogo nas mãos.", 78));
        Stance2Hotkey = cfg.Bind(S, "Stance 2 - Low Ready Hotkey", KeyCode.None, Desc(
            "Tecla da Stance 2 (Low Ready). Apertar já nela volta à Stance 0. Ignorada mirando, deitado ou sem arma de fogo nas mãos.", 77));
        Stance3Hotkey = cfg.Bind(S, "Stance 3 - Custom Hotkey", KeyCode.None, Desc(
            "Tecla da Stance 3 (Custom). Apertar já nela volta à Stance 0. Ignorada mirando, deitado ou sem arma de fogo nas mãos.", 76));
        MouseWheelStance = cfg.Bind(S, "Mouse Wheel Stance Change", true, Desc(
            "Segurar a tecla modificadora e girar a roda do mouse troca a postura. Enquanto a modificadora está segurada, a roda não muda a velocidade de andar.", 70));
        MouseWheelModifier = cfg.Bind(S, "Mouse Wheel Modifier Key", KeyCode.LeftAlt, Desc(
            "Tecla a segurar enquanto gira a roda do mouse para trocar a postura.", 69));
        MouseWheelMode = cfg.Bind(S, "Mouse Wheel Scroll Mode", ScrollMode.Linear, Desc(
            "Linear: eixo fixo Stance 1 (topo), Stance 0 (centro), Stance 2 (fundo); da Stance 3, para cima vai à 1 e para baixo à 2. Cycle: próxima ou anterior do ciclo.", 68));
        StartInLowReady = cfg.Bind(S, "Start In Low Ready", true, Desc(
            "Começa cada raid na Stance 2 (Low Ready), na primeira vez que as posturas ligam na raid. Não vale no hideout.", 60));
        BlockActiveMountInStance = cfg.Bind(S, "Block Active Mount In Stance", true, Desc(
            "Nas Stances 1 a 3, sem mirar e fora do deitado, a tecla de apoiar a arma numa superfície não apoia. Na Stance 0, mirando ou deitado, apoia normalmente. O bipé não é afetado.", 50));
        StraightenCantedSights = cfg.Bind(S, "Straighten Weapon On Canted Sights", false, Desc(
            "Ligada, ao mirar por uma mira lateral a arma fica reta, sem o tombamento do jogo. Desligada, a arma tomba como no jogo. Só age com Enable Stances ligada.", 40));

        const string C = "3. Camera";
        CameraPositionEnabled = cfg.Bind(C, "Enable Camera Position", true, Desc(
            "Usa a posição da câmera em primeira pessoa do TRL-Handling. Desligada, a câmera fica na posição do jogo. Não age enquanto você mira.", 100));
        CameraSide = cfg.Bind(C, "Camera Sideways Offset", 0f, Range(
            "Ajuste fino da câmera para o lado, em metros, somado à posição do mod. Positivo: direita.", 90));
        CameraUp = cfg.Bind(C, "Camera Up/Down Offset", 0f, Range(
            "Ajuste fino da altura da câmera, em metros, somado à posição do mod. Positivo: cima.", 89));
        CameraForward = cfg.Bind(C, "Camera Forward/Backward Offset", 0f, Range(
            "Ajuste fino da câmera para frente ou para trás, em metros, somado à posição do mod. Positivo: frente.", 88));
        CameraPositionEnabled.SettingChanged += OnChanged;
        CameraSide.SettingChanged += OnCameraOffset;
        CameraUp.SettingChanged += OnCameraOffset;
        CameraForward.SettingChanged += OnCameraOffset;

        AdsSpeedCompression = cfg.Bind("4. Aiming", "ADS Speed Compression (%)", 0, new ConfigDescription(
            "Aproxima a velocidade de mira de armas leves e pesadas: a leve mira mais devagar e a pesada mais rápido. 0 mantém a velocidade do jogo; 100 deixa todas iguais. Só no seu personagem.",
            new AcceptableValueRange<int>(0, 100), new ConfigurationManagerAttributes { Order = 100 }));
        // Primeiro liga ou desliga (o 0 desliga); depois quem está ligado recalcula.
        AdsSpeedCompression.SettingChanged += (_, __) => { AnyToggleChanged?.Invoke(); AdsSpeedChanged?.Invoke(); };

        StancesEnabled.SettingChanged += OnChanged;
        BlockActiveMountInStance.SettingChanged += OnChanged;
        CostOverlay.SettingChanged += OnChanged;
#if DEBUG
        DevTest = cfg.Bind("9. Debug", "Dev Test Resource", true, "Só na build de desenvolvimento: recurso de teste que liga e desliga sem efeito no jogo.");
        DevTestFails = cfg.Bind("9. Debug", "Dev Test Resource Fails", false, "Só na build de desenvolvimento: faz o recurso de teste falhar ao ligar.");
        DevTest.SettingChanged += OnChanged;
        DevTestFails.SettingChanged += OnChanged;
        DevProbeOffset = cfg.Bind("9. Debug", "Dev Probe Offset", 0f, new ConfigDescription(
            "Só na build de desenvolvimento: deslocamento aplicado ao valor de prova do servidor, para conferir o limite do ajuste fino. Depois de mudar, desligue e religue Dev Test Resource.",
            new AcceptableValueRange<float>(-2f, 2f)));
#endif
    }

    // Assinado uma vez por boot, em entradas que vivem o jogo todo: não acumula.
    private void OnChanged(object sender, EventArgs e) => AnyToggleChanged?.Invoke();

    private void OnCameraOffset(object sender, EventArgs e) => CameraOffsetChanged?.Invoke();

    private static ConfigDescription Range(string text, int order)
        => new ConfigDescription(text, new AcceptableValueRange<float>(-0.1f, 0.1f), new ConfigurationManagerAttributes { Order = order });

    private static ConfigDescription Desc(string text, int order)
        => new ConfigDescription(text, null, new ConfigurationManagerAttributes { Order = order });
}

// Classe mínima reconhecida pelo ConfigurationManager por nome (padrão do BepInEx; sem dependência).
internal sealed class ConfigurationManagerAttributes
{
    public bool? IsAdvanced;
    public int? Order;
}
