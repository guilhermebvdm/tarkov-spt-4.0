using TarkovRedLine.Handling.Core;
using TarkovRedLine.Handling.Patches;

namespace TarkovRedLine.Handling.Features;

/// <summary>
/// H-002 (PM-07, item 015 antigo): nas Stances 1 a 3, sem mirar e fora do deitado, a tecla de apoiar a arma não apoia.
/// Mecânica própria (chave própria no F12), para o registro de uso das mecânicas (padrão TRL, R1).
/// </summary>
internal sealed class ActiveMountBlockFeature : Feature
{
    internal override string Id => "Bloqueio do apoio nas posturas";
    internal override bool ToggleOn => Plugin.Cfg.StancesEnabled.Value && Plugin.Cfg.BlockActiveMountInStance.Value;
    internal override ItemLog Log => ItemLog.Stances;
    internal override bool Measured => false;   // R-12: não tem trabalho por quadro para medir

    internal ActiveMountBlockFeature() { Patches.Add(new TryMountWeaponPatch()); }
}
