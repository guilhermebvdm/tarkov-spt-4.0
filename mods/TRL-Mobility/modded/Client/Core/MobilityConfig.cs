using System;
using BepInEx.Configuration;

namespace TarkovRedLine.Mobility.Core;

internal sealed class MobilityConfig
{
    internal const string GeneralSection = "1. General";
    internal const string ProneSection = "3. Prone";
    internal const string DebugSection = "9. Debug";

    internal readonly ConfigEntry<bool> MasterEnabled;
    internal readonly ConfigEntry<bool> ProneHandsBusyBlock;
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

        ProneHandsBusyBlock = cfg.Bind(ProneSection, "Block Movement While Hands Busy", true,
            new ConfigDescription(
                "Deitado (prone), o personagem não se move enquanto uma ação de mão acontece (checar carregador, checar câmara, examinar a arma). Em pé e agachado, nada muda. Vale só para o seu personagem.",
                null, new ConfigurationManagerAttributes { Order = 10 }));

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
        DebugOverlay.SettingChanged += OnToggleChanged;
        SpeedReadout.SettingChanged += OnToggleChanged;
        DevTest.SettingChanged += OnToggleChanged;
        DevTestFails.SettingChanged += OnToggleChanged;
    }

    private void OnToggleChanged(object sender, EventArgs e) => AnyToggleChanged?.Invoke();
}

/// <summary>Read by ConfigurationManager by type name (standard BepInEx pattern, no dependency).</summary>
internal sealed class ConfigurationManagerAttributes
{
    public int? Order;
    public bool? IsAdvanced;
}
