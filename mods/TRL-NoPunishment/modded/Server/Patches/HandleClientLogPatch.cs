using System.Reflection;
using HarmonyLib;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Callbacks;

namespace TRLNoPunishment.Patches;

/// <summary>
/// Blocks <see cref="ClientLogCallbacks.HandleClientLog"/> so receiving "-1" on /singleplayer/log
/// cannot overwrite insurance return chances, bot caps, bot durability, or PMC loot/version weights.
/// </summary>
public class HandleClientLogPatch : AbstractPatch
{
    protected override MethodBase? GetTargetMethod()
    {
        // ref: spt-source/Libraries/SPTarkov.Server.Core/Callbacks/ClientLogCallbacks.cs:75
        return AccessTools.Method(typeof(ClientLogCallbacks), "HandleClientLog");
    }

    [PatchPrefix]
    private static bool Prefix()
    {
        return false;
    }
}

