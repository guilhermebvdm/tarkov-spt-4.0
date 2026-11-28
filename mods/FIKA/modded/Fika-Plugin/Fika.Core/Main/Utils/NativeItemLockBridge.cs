using System.Collections.Concurrent;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

namespace Fika.Core.Main.Utils;

/// <summary>
/// Item 023, Fix 04 — estende a trava nativa do próprio jogo (`TraderControllerClass.method_19`/
/// `List_0`, o mesmo mecanismo cuja duplicação órfã o fix original do item 023 corrigiu) pro
/// carregador INTEIRO, durante toda a sessão de carregar/descarregar — não só pra munição
/// individual por uma janela curtíssima, como o motor nativo já fazia por conta própria.
/// Vantagem sobre o aviso otimista por si só (Fix 01/02/03): a trava nativa é consultada por
/// <c>Item.CheckAction</c>/<c>TraderControllerClass.CheckItemAction</c> antes de QUALQUER
/// interação com o item — mover no grid, pegar/lootar, mesclar, etc. — não só carregar/
/// descarregar. Ligando essa trava nos dois lados (localmente ao começar, e ao RECEBER o aviso
/// de rede do Fix 01), o próprio motor passa a rejeitar automaticamente qualquer uma dessas ações
/// enquanto o carregador estiver em uso por outro jogador, sem precisarmos patchear cada tipo de
/// ação manualmente.
/// `method_19` é chamado DIRETAMENTE (não via `RaiseLoadMagazineEvent`/`RaiseUnloadMagazineEvent`)
/// de propósito: esses wrappers também notificam assinantes de UI/outros sistemas
/// (`SafeOnLoadMagazineInvoke` etc.) que reagiriam como se uma operação real estivesse
/// acontecendo. Chamar `method_19` puro só faz a contabilidade da trava, sem nenhum efeito
/// colateral visual.
/// Diferente da trava nativa por bala (que nasce e morre junto com uma operação REAL replicada),
/// esta trava não tem nenhuma garantia nativa de expiração — por isso reusa a MESMA janela de
/// <see cref="RemoteItemLockRegistry.ExpirySeconds"/>: se o jogador que travou desconectar/crashar
/// sem mandar o aviso de "liberado", o outro lado não fica preso pra sempre (mesmo problema que o
/// item 023 original corrigiu, por um caminho novo — não podíamos reintroduzi-lo aqui).
/// </summary>
public static class NativeItemLockBridge
{
    private sealed class LockEntry
    {
        public float LockedAtRealtime;
    }

    private static readonly ConcurrentDictionary<string, LockEntry> _activeLocks = new();

    /// <summary>
    /// Acende a trava nativa pro item (normalmente um carregador) na cópia LOCAL do dono dele
    /// (ex.: o controller de um corpo compartilhado). Idempotente por natureza: se já houver uma
    /// entrada ativa pro mesmo item, o Prefix do item 023 (`InventoryLockLifecyclePatch`) suprime
    /// o `Begin` duplicado — não precisamos checar isso aqui.
    /// </summary>
    public static void Lock(string itemId)
    {
        SweepExpired();

        if (!TryResolveOwner(itemId, out var item, out var owner))
        {
            return;
        }

        var args = new GEventArgs7(item, null, 0, 0f, CommandStatus.Begin, owner);
        owner.method_19(args);
        _activeLocks[itemId] = new LockEntry { LockedAtRealtime = Time.realtimeSinceStartup };
    }

    /// <summary>
    /// Apaga a trava nativa pro item na cópia LOCAL do dono. Seguro de chamar mesmo se
    /// <see cref="Lock"/> nunca tiver sido chamado pra este item (ex.: o dono não era um
    /// `TraderControllerClass` quando tentamos travar) — `method_19` só loga um erro sem
    /// correspondência, não lança.
    /// </summary>
    public static void Unlock(string itemId)
    {
        SweepExpired();

        if (string.IsNullOrEmpty(itemId) || !_activeLocks.TryRemove(itemId, out _))
        {
            return;
        }

        if (!TryResolveOwner(itemId, out var item, out var owner))
        {
            return;
        }

        var args = new GEventArgs7(item, null, 0, 0f, CommandStatus.Succeed, owner);
        owner.method_19(args);
    }

    private static bool TryResolveOwner(string itemId, out Item item, out TraderControllerClass owner)
    {
        item = null;
        owner = null;

        if (string.IsNullOrEmpty(itemId) || !Singleton<GameWorld>.Instantiated)
        {
            return false;
        }

        var findResult = Singleton<GameWorld>.Instance.FindItemById(itemId);
        if (findResult.Failed)
        {
            return false;
        }

        item = findResult.Value;
        owner = item.Parent?.GetOwner() as TraderControllerClass;
        return owner != null;
    }

    /// <summary>
    /// Expiração preguiçosa (mesmo padrão de <see cref="RemoteItemLockRegistry"/>): só é checada
    /// quando outra trava é acendida/apagada, não por um timer próprio. Suficiente pra evitar uma
    /// trava órfã permanente num jogo onde o jogador conecta/desconecta de verdade (sempre vai
    /// haver alguma ação futura em algum item travado, em algum momento da raid).
    /// </summary>
    private static void SweepExpired()
    {
        var now = Time.realtimeSinceStartup;
        foreach (var kvp in _activeLocks)
        {
            if (now - kvp.Value.LockedAtRealtime < RemoteItemLockRegistry.ExpirySeconds)
            {
                continue;
            }

            if (_activeLocks.TryRemove(kvp.Key, out _) && TryResolveOwner(kvp.Key, out var item, out var owner))
            {
                owner.method_19(new GEventArgs7(item, null, 0, 0f, CommandStatus.Succeed, owner));
            }
        }
    }
}
