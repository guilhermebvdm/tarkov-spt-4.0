using SPTarkov.Server.Core.Models.Spt.Mod;

namespace TRLImmersiveCombatMedicine.Server;

/// <summary>
/// Metadados do módulo servidor SPT 4.0 do TRL-ImmersiveCombatMedicine (Item 037).
/// 100% autocontido: registra os 4 grids dinâmicos de torniquete (tq_ally_1..4) nos templates de Bolsos (Pockets)
/// em memória no boot do servidor, garantindo compatibilidade na extração e no Stash.
/// </summary>
public record ModMetadata : AbstractModMetadata
{
    public override string ModGuid { get; init; } = "com.trl.immersivecombatmedicine.server";
    public override string Name { get; init; } = "TRL-ImmersiveCombatMedicine-Server";
    public override string Author { get; init; } = "TRL";
    public override List<string>? Contributors { get; init; } = [];
    public override SemanticVersioning.Version Version { get; init; } = new("1.30.41");
    public override SemanticVersioning.Range SptVersion { get; init; } = new("~4.0.0");
    public override List<string>? Incompatibilities { get; init; } = [];
    public override Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; } = [];
    public override string? Url { get; init; } = "";
    public override bool? IsBundleMod { get; init; } = true;
    public override string License { get; init; } = "MIT";
}
