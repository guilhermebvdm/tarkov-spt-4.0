using System;
using BepInEx.Configuration;

// Contrato de atributos do BepInEx.ConfigurationManager (match por NOME do tipo via
// reflection — a DLL instalada em plugins/spt/ConfigurationManager NÃO exporta o tipo,
// então a cópia local embutida é o mecanismo canônico; mesmo padrão de SAIN/ORBIT/
// DynamicMaps neste repo).
internal sealed class ConfigurationManagerAttributes
{
    /// <summary>Entrada só aparece no F12 com "Advanced settings" habilitado.</summary>
    public bool? IsAdvanced;

    /// <summary>Drawer IMGUI customizado no menu F12 (ex.: botões de debug).</summary>
    public Action<ConfigEntryBase> CustomDrawer;

    /// <summary>Esconde o botão Reset padrão à direita no F12.</summary>
    public bool? HideDefaultButton;

    /// <summary>Ordem de exibição dentro da categoria no F12.</summary>
    public int? Order;

    /// <summary>Se false, oculta a entrada no ConfigurationManager (F12).</summary>
    public bool? Browsable;
}
