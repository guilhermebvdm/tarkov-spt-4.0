// © 2026 Lacyway All Rights Reserved

using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Networking;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace Fika.Core.Main.Patches.InventoryPatches;

/// <summary>
/// ref: item 018 (teste, fork modded-V4-teste-018) — mesmo propósito de
/// MoveOperationOrphanSyncPatch, mas pra SplitDescriptorClass.ToInventoryOperation. Patch
/// SEPARADO do SplitOperationDescriptorPatch já existente (CloneId desync, Prefix) — este aqui
/// é só Postfix, nunca intercepta nem reescreve __result, convive sem conflito com o Prefix
/// existente (Harmony aceita múltiplos patches independentes no mesmo alvo).
/// </summary>
public class SplitOperationOrphanSyncPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SplitDescriptorClass), nameof(SplitDescriptorClass.ToInventoryOperation));
    }

    [PatchPostfix]
    public static void Postfix(SplitDescriptorClass __instance, IPlayer player, GStruct152<BaseInventoryOperationClass> __result)
    {
        if (!FikaBackendUtils.IsServer || __result.Failed || player.InventoryController is not Interface18)
        {
            return;
        }

        var fromAddress = Player.ToItemAddress(__instance.From);
        var toAddress = Player.ToItemAddress(__instance.To);
        if (fromAddress.Failed || toAddress.Failed)
        {
            return;
        }

        var fromResolution = InventoryPatchDiagnostics.ResolveOwner(fromAddress.Value);
        var toResolution = InventoryPatchDiagnostics.ResolveOwner(toAddress.Value);
        if ((!fromResolution.IsOrphaned || fromResolution.IsCorpse) && (!toResolution.IsOrphaned || toResolution.IsCorpse))
        {
            return;
        }

        var excludePeer = (player is FikaPlayer fikaPlayer) ? Singleton<FikaServer>.Instance.GetPeerById(fikaPlayer.NetId) : null;

        if (fromResolution.IsOrphaned && !fromResolution.IsCorpse)
        {
            Singleton<FikaServer>.Instance.BroadcastOrphanedContainerSync(fromResolution.RootItem, excludePeer);
        }

        if (toResolution.IsOrphaned && !toResolution.IsCorpse && (!fromResolution.IsOrphaned || fromResolution.RootItem.Id != toResolution.RootItem.Id))
        {
            Singleton<FikaServer>.Instance.BroadcastOrphanedContainerSync(toResolution.RootItem, excludePeer);
        }
    }
}
