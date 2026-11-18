using System.Reflection;
using HarmonyLib;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Services;
using SPTarkov.Server.Core.Utils;

namespace TRLNoPunishment.Patches;

/// <summary>
/// Intercepts <see cref="InsuranceController.RollForDelete"/> to log the configured return chance,
/// the rolled value (0..99), and the outcome (Keep/Delete) at Info level.
/// </summary>
public class RollForDeletePatch : AbstractPatch
{
    private static ISptLogger<NoPunishmentMod>? _logger;
    private static DatabaseService? _databaseService;
    private static RandomUtil? _randomUtil;
    private static ItemHelper? _itemHelper;
    private static ConfigServer? _configServer;

    public static void Configure(
        ISptLogger<NoPunishmentMod> logger,
        DatabaseService databaseService,
        RandomUtil randomUtil,
        ItemHelper itemHelper,
        ConfigServer configServer
    )
    {
        _logger = logger;
        _databaseService = databaseService;
        _randomUtil = randomUtil;
        _itemHelper = itemHelper;
        _configServer = configServer;
    }

    protected override MethodBase? GetTargetMethod()
    {
        // ref: spt-source/Libraries/SPTarkov.Server.Core/Controllers/InsuranceController.cs:690
        return AccessTools.Method(typeof(InsuranceController), "RollForDelete");
    }

    [PatchPrefix]
    private static bool Prefix(MongoId traderId, Item? insuredItem, ref bool? __result)
    {
        if (_databaseService is null || _randomUtil is null || _itemHelper is null || _configServer is null || _logger is null)
        {
            return true;
        }

        // ref: spt-source/Libraries/SPTarkov.Server.Core/Controllers/InsuranceController.cs:692-715
        var trader = _databaseService.GetTrader(traderId);
        if (trader is null)
        {
            __result = null;
            return false;
        }

        var insuranceConfig = _configServer.GetConfig<InsuranceConfig>();
        if (!insuranceConfig.ReturnChancePercent.TryGetValue(traderId, out var traderReturnChance))
        {
            _logger.Warning($"[NoPunishment] RollForDelete: trader {traderId} not found in ReturnChancePercent.");
            __result = null;
            return false;
        }

        const int maxRoll = 9999;
        const int conversionFactor = 100;

        var returnChance = _randomUtil.GetInt(0, maxRoll) / conversionFactor;
        var roll = returnChance >= traderReturnChance;

        var itemName = insuredItem is not null ? _itemHelper.GetItemName(insuredItem.Template) : "(null)";
        var status = roll ? "Delete" : "Keep";
        _logger.Info(
            $"[NoPunishment] Roll item={itemName} trader={traderId} chanceAplicada={traderReturnChance}% sorteio={returnChance} resultado={status}"
        );

        __result = roll;
        return false;
    }
}

