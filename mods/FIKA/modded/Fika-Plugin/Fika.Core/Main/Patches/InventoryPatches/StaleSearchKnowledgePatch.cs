using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace Fika.Core.Main.Patches.InventoryPatches;

/// <summary>
/// Corrige item 024: PlayerSearchControllerClass.IsItemKnown
/// (ref: Assembly-CSharp/PlayerSearchControllerClass.cs:49-68) só considera um item "conhecido" dentro
/// de um contêiner com busca (GInterface215, ex.: rig/mochila de um corpo compartilhado) se o
/// ItemAddress ATUAL do item bater exatamente com o endereço gravado em Dictionary_0 no momento em que
/// foi descoberto (SetItemAsKnown, ...cs:80-91 — Dictionary_0[item] = item.Parent).
/// Isso nunca foi um problema no jogo original (singleplayer): só o próprio jogador move itens que ele
/// conhece, e o próprio fluxo de Move dele reconfirma a descoberta. No FIKA, quando OUTRO jogador move
/// um item dentro de um corpo compartilhado, o endereço muda mas o Dictionary_0 do jogador PASSIVO
/// nunca é atualizado (nada no motor nativo previa esse cenário) — IsItemKnown passa a retornar false
/// pra um item que ele já tinha visto, e GridItemView (GridItemView.cs:244/984) renderiza como "não
/// buscado" (ícone genérico + fundo de busca, que não resolve nada porque o contêiner como um todo já
/// foi buscado — GClass2235.cs:56/83-90/100-103 é um HashSet diferente deste).
/// Este Postfix relaxa o critério: se o item já está em Dictionary_0 (foi descoberto alguma vez, em
/// QUALQUER endereço), conta como conhecido — preserva o fog-of-war real (item nunca visto continua
/// desconhecido) e corrige só o falso-negativo de endereço stale. Também corrige de graça
/// GClass2235.ContainsUnknownItems (GClass2235.cs:115-132) e o terceiro consumidor confirmado em
/// UIFixes/modded/src/Patches/FixGridPrepareItemsPatch.cs:24 (ambos chamam o mesmo método nativo).
/// </summary>
public class StaleSearchKnowledgePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        // ref: Assembly-CSharp/PlayerSearchControllerClass.cs:49 — override concreto desta classe, não
        // a virtual base (GClass2235/ISearchController). BotSearchControllerClass.cs:180-183 tem o
        // próprio override independente (sempre true) — não auditar, não intersecta este patch (AP-03).
        return AccessTools.Method(typeof(PlayerSearchControllerClass), nameof(PlayerSearchControllerClass.IsItemKnown));
    }

    [PatchPostfix]
    public static void Postfix(PlayerSearchControllerClass __instance, Item item, ref bool __result)
    {
        if (__result || item == null)
        {
            return;
        }

        // ref: Assembly-CSharp/PlayerSearchControllerClass.cs:11 — Dictionary_0 é público, chave por
        // referência de Item. Sem duplicação de instância de Item confirmada no caminho de Move
        // (GameWorld.FindItemWithWorldData, EFT/GameWorld.cs:2461-2478) — ContainsKey por referência é
        // seguro aqui.
        if (__instance.Dictionary_0.ContainsKey(item))
        {
            __result = true;
        }
    }
}
