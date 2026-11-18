using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Services;
using SPTarkov.Server.Core.Utils;
using TRLNoPunishment.Patches;

namespace TRLNoPunishment;

public record ModMetadata : AbstractModMetadata
{
    public override string ModGuid { get; init; } = "com.trl.nopunishment";
    public override string Name { get; init; } = "TRL No Punishment";
    public override string Author { get; init; } = "TRL";
    public override List<string>? Contributors { get; init; }
    public override SemanticVersioning.Version Version { get; init; } = new("1.0.0");
    public override SemanticVersioning.Range SptVersion { get; init; } = new("~4.0.11");
    public override List<string>? Incompatibilities { get; init; }
    public override Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public override string? Url { get; init; }
    public override bool? IsBundleMod { get; init; }
    public override string License { get; init; } = "MIT";
}

/// <summary>
/// Blocks SPT ClientLog punishment overrides, logs insurance rolls,
/// and monitors effective insurance config for changes without altering server/SVM values.
/// </summary>
[Injectable(InjectionType.Singleton)]
public class NoPunishmentMod(
    ISptLogger<NoPunishmentMod> logger,
    ConfigServer configServer,
    DatabaseService databaseService,
    RandomUtil randomUtil,
    ItemHelper itemHelper
) : IOnLoad, IOnUpdate
{
    private string _lastSnapshot = string.Empty;
    private readonly HandleClientLogPatch _handleClientLogPatch = new();
    private readonly RollForDeletePatch _rollForDeletePatch = new();

    public Task OnLoad()
    {
        try
        {
            _handleClientLogPatch.Enable();
            logger.Info("[NoPunishment] HandleClientLogPatch enabled (ClientLogCallbacks.HandleClientLog blocked).");
        }
        catch (Exception ex)
        {
            logger.Error($"[NoPunishment] Failed to enable HandleClientLogPatch: {ex.Message}", ex);
        }

        try
        {
            RollForDeletePatch.Configure(logger, databaseService, randomUtil, itemHelper, configServer);
            _rollForDeletePatch.Enable();
            logger.Info("[NoPunishment] RollForDeletePatch enabled (insurance rolls will be logged).");
        }
        catch (Exception ex)
        {
            logger.Error($"[NoPunishment] Failed to enable RollForDeletePatch: {ex.Message}", ex);
        }

        Report("startup");
        return Task.CompletedTask;
    }

    public Task<bool> OnUpdate(long secondsSinceLastRun)
    {
        Report("changed");
        return Task.FromResult(true);
    }

    private void Report(string reason)
    {
        var cfg = configServer.GetConfig<InsuranceConfig>();
        var chances = string.Join(", ", cfg.ReturnChancePercent.Select(kv => $"{kv.Key}={kv.Value}%"));
        var snapshot =
            $"returnChance[{chances}] returnTimeOverride={cfg.ReturnTimeOverrideSeconds}s " +
            $"chanceNoAttachmentsTaken={cfg.ChanceNoAttachmentsTakenPercent}% " +
            $"minAttachmentPrice={cfg.MinAttachmentRoublePriceToBeTaken} simulateItemsBeingTaken={cfg.SimulateItemsBeingTaken}";

        if (snapshot == _lastSnapshot)
        {
            return;
        }

        if (reason == "changed" && _lastSnapshot != string.Empty)
        {
            logger.Warning($"[NoPunishment] insurance config CHANGED: {snapshot}");
        }
        else
        {
            logger.Info($"[NoPunishment] insurance config ({reason}): {snapshot}");
        }

        _lastSnapshot = snapshot;
    }
}
