using System.Linq;
using System.Reflection;
using EFT.InventoryLogic;
using Fika.Core.Main.Utils;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace Fika.Core.Main.Patches.InventoryPatches;

/// <summary>
/// Corrige item 023: TraderControllerClass.method_19 (ref: Assembly-CSharp/TraderControllerClass.cs:1822)
/// adiciona uma entrada em List_0 sempre que recebe um evento com Status == Begin, sem checar se já
/// existe uma entrada igual (mesmo tipo + mesma instância de item) pendente. Quando isso acontece (ex.:
/// a ação de um jogador é aplicada duas vezes ao ser replicada na máquina de um segundo jogador — causa
/// exata ainda não confirmada, ver 023-...-02-spec-tech.md §1.1/§1.3), a segunda entrada nunca é
/// removida: a remoção (mesmo método, ramo de status != Begin) só tira a PRIMEIRA entrada que bater
/// tipo+item e retorna — a lista fica com uma trava "órfã" presa pro resto da raid, bloqueando qualquer
/// item composto (ex.: carregador) que contenha o item travado via CheckItemAction.
/// Este Prefix torna o registro idempotente por (tipo, item): um Begin duplicado é simplesmente
/// ignorado, então basta UM sinal de conclusão pra liberar a trava, não importa quantos Begins
/// idênticos cheguem antes dele.
/// Logs [INVESTIGAÇÃO-UNLOAD] gated por FikaPlugin.Instance.Settings.LogInventoryLockLifecycle
/// (default false — ver 023-item-travado-permanente-corpo-compartilhado-06-fix-06.md). Esses logs
/// disparavam sem gate em TODO evento de trava, replicado pra cada jogador — causou stuttering real
/// em raid (8.603 linhas numa única sessão). O aviso "SEM CORRESPONDÊNCIA" ainda aparece
/// ocasionalmente em raids reais (sinal de que o Fix 05 deste item não está 100% validado) — ligar o
/// toggle no F12 pra investigar antes de considerar o item totalmente encerrado.
/// </summary>
public class InventoryLockLifecyclePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        // ref: Assembly-CSharp/TraderControllerClass.cs:1822 — método não-virtual, sem overrides
        // confirmados em todo o Assembly nem nos forks deste repo (ver 02-spec-tech §9 check 3).
        return AccessTools.Method(typeof(TraderControllerClass), "method_19");
    }

    [PatchPrefix]
    public static bool Prefix(TraderControllerClass __instance, GEventArgs1 args)
    {
        if (args == null)
        {
            return true;
        }

        var controllerTag = $"{__instance?.GetType().Name}#{__instance?.GetHashCode()}";

        if (args.Status == CommandStatus.Begin)
        {
            // ref: item 023 — idempotência por (tipo, item): se já existe uma entrada igual
            // pendente, não adiciona outra. List_0 é a propriedade pública nativa
            // (TraderControllerClass.cs:465), backed por List_1 (TraderControllerClass.cs:362).
            // Só deduplica quando args.Item não é nulo (PA-01-02 da review técnica): dois eventos
            // do mesmo tipo com Item == null não são necessariamente a mesma coisa, e suprimir um
            // Begin legítimo por engano reintroduziria o problema que CheckItemAction existe pra
            // evitar.
            var duplicate = args.Item != null && __instance.List_0.Any(e => e.GetType() == args.GetType() && e.Item == args.Item);
            if (duplicate)
            {
                if (FikaPlugin.Instance.Settings.LogInventoryLockLifecycle.Value)
                {
                    FikaGlobals.LogWarning($"[INVESTIGAÇÃO-UNLOAD] method_19 BEGIN duplicado SUPRIMIDO tipo={args.GetType().Name} " +
                        $"item={args.Item?.Id} ({args.Item?.GetType().Name}) controller={controllerTag} ownerId={args.OwnerId}");
                }
                return false; // pula method_15 — não adiciona a entrada duplicada
            }

            if (FikaPlugin.Instance.Settings.LogInventoryLockLifecycle.Value)
            {
                FikaGlobals.LogWarning($"[INVESTIGAÇÃO-UNLOAD] method_19 BEGIN tipo={args.GetType().Name} item={args.Item?.Id} " +
                    $"({args.Item?.GetType().Name}) controller={controllerTag} ownerId={args.OwnerId}");
            }
            return true;
        }

        var hasMatch = __instance.List_0.Any(e => e.GetType() == args.GetType() && e.Item == args.Item);
        if (FikaPlugin.Instance.Settings.LogInventoryLockLifecycle.Value)
        {
            if (!hasMatch)
            {
                FikaGlobals.LogWarning($"[INVESTIGAÇÃO-UNLOAD] method_19 {args.Status} SEM CORRESPONDÊNCIA (trava ficaria presa sem o fix!) " +
                    $"tipo={args.GetType().Name} item={args.Item?.Id} ({args.Item?.GetType().Name}) controller={controllerTag} " +
                    $"ownerId={args.OwnerId} List_0.Count={__instance.List_0.Count}");
            }
            else
            {
                FikaGlobals.LogWarning($"[INVESTIGAÇÃO-UNLOAD] method_19 {args.Status} removendo normalmente tipo={args.GetType().Name} " +
                    $"item={args.Item?.Id} controller={controllerTag}");
            }
        }

        return true;
    }
}
