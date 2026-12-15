using System;
using BepInEx.Configuration;

namespace TarkovRedLine.Handling.Core;

internal sealed class HandlingConfig
{
    internal readonly ConfigEntry<bool> MasterEnabled;
    internal readonly ConfigEntry<bool> CostOverlay;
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
}

// Classe mínima reconhecida pelo ConfigurationManager por nome (padrão do BepInEx; sem dependência).
internal sealed class ConfigurationManagerAttributes
{
    public bool? IsAdvanced;
}
