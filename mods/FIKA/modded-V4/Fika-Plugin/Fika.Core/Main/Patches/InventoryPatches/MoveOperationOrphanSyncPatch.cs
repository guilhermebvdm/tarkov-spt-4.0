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
/// ref: item 018 (teste, fork modda-V4-teste-018) — Postfix (não Prefix) em
/// MoveDescriptorClass.ToInventoryOperation: observa o resultado de uma operação de Move já
/// processada pelo motor nativo (comportamento de rejeição/aceitação do jogo intocado — ao
/// contrário do porte completo do 012, este patch NUNCA intercepta nem reescreve __result) e,
/// se bem-sucedida e envolvendo um container órfão (dropado, sem dono conectado), transmite o
/// estado atualizado pra outros peers que já conheciam esse container. Corpo (bot/jogador
/// morto) é excluído — ver InventoryPatchDiagnostics.OwnerResolution.IsCorpse (018-06-fix-01).
/// Ver mods/FIKA/backlog/018-container-orfao-dropado-sem-refresh/ e
/// 028.../002-loop-nullreference-squad-loot (irmão no ORBIT, mesma sessão de investigação).
/// </summary>
public class MoveOperationOrphanSyncPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MoveDescriptorClass), nameof(MoveDescriptorClass.ToInventoryOperation));
    }

    [PatchPostfix]
    public static void Postfix(MoveDescriptorClass __instance, IPlayer player, GStruct152<BaseInventoryOperationClass> __result)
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
            return; // caminho comum: nenhum dos dois lados é um container órfão não-corpo
        }

        var excludePeer = (player is FikaPlayer fikaPlayer) ? Singleton<FikaServer>.Instance.GetPeerById(fikaPlayer.NetId) : null;

        if (fromResolution.IsOrphaned && !fromResolution.IsCorpse)
        {
            Singleton<FikaServer>.Instance.BroadcastOrphanedContainerSync(fromResolution.RootItem, excludePeer);
        }

        // ref: CR-02-01 — item também pode ter sido inserido num container órfão (destino), não
        // só removido de um (origem, acima). Evita broadcast duplicado quando origem e destino
        // são o mesmo container órfão (reorganizar itens dentro da mesma bolsa dropada).
        if (toResolution.IsOrphaned && !toResolution.IsCorpse && (!fromResolution.IsOrphaned || fromResolution.RootItem.Id != toResolution.RootItem.Id))
        {
            Singleton<FikaServer>.Instance.BroadcastOrphanedContainerSync(toResolution.RootItem, excludePeer);
        }
    }
}
