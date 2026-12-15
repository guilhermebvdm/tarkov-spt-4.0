using SPTarkov.Server.Core.Models.Spt.Mod;

namespace TarkovRedLine.Mobility.Server;

public record MobilityServerMetadata : AbstractModMetadata
{
    public override string ModGuid { get; init; } = "com.trl.mobility.server";
    public override string Name { get; init; } = "TRL-Mobility-Server";
    public override string Author { get; init; } = "Tarkov Red Line";
    public override List<string>? Contributors { get; init; }
    public override SemanticVersioning.Version Version { get; init; } = new("0.10.0");
    public override SemanticVersioning.Range SptVersion { get; init; } = new("~4.0.0");
    public override List<string>? Incompatibilities { get; init; }
    public override Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public override string? Url { get; init; }
    public override bool? IsBundleMod { get; init; }
    public override string License { get; init; } = "All rights reserved";
}
