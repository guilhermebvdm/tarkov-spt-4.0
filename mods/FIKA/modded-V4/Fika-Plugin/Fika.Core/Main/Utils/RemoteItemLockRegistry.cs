using System.Collections.Concurrent;
using UnityEngine;

namespace Fika.Core.Main.Utils;

/// <summary>
/// Item 023, Fix 01 — registro local (não-autoritativo) de "itens em uso por outro jogador",
/// alimentado pelo broadcast otimista de <see cref="Networking.Packets.Generic.SubPackets.ItemLockNotifyPacket"/>.
/// Cada cliente mantém sua própria cópia; não há garantia forte contra dois jogadores começando
/// a mexer no mesmo item no mesmo instante exato (janela de latência de rede) — ver "Opção 1" em
/// 023-item-travado-permanente-corpo-compartilhado-06-fix-01.md.
/// Entradas expiram sozinhas (<see cref="ExpirySeconds"/>) em vez de depender de um hook de fim de
/// raid: a chave é o Id do item (MongoID, globalmente único), então uma entrada esquecida nunca
/// colide com um item de outra raid — crescimento ilimitado de baixíssimo risco aceito, mesmo
/// padrão já aceito no item 003 (PA-01-05).
/// </summary>
public static class RemoteItemLockRegistry
{
    // ref: item 023, Fix 04 — público pra NativeItemLockBridge usar a MESMA janela de expiração,
    // evitando que a trava nativa (sem expiração própria) fique presa pra sempre se o jogador que
    // travou desconectar/crashar sem mandar o aviso de "liberado".
    public const float ExpirySeconds = 20f;

    private sealed class LockEntry
    {
        public string LockerNickname;
        public float LockedAtRealtime;
    }

    private static readonly ConcurrentDictionary<string, LockEntry> _locks = new();

    /// <summary>
    /// Se o item estiver marcado como em uso (e a marca ainda não expirou), retorna o nickname de
    /// quem está usando. Entradas expiradas são tratadas como "livre" e removidas no próximo acesso.
    /// </summary>
    public static bool TryGetLocker(string itemId, out string lockerNickname)
    {
        lockerNickname = null;
        if (string.IsNullOrEmpty(itemId))
        {
            return false;
        }

        if (!_locks.TryGetValue(itemId, out var entry))
        {
            return false;
        }

        if (Time.realtimeSinceStartup - entry.LockedAtRealtime >= ExpirySeconds)
        {
            _locks.TryRemove(itemId, out _);
            return false;
        }

        lockerNickname = entry.LockerNickname;
        return true;
    }

    public static void SetLocked(string itemId, string lockerNickname)
    {
        if (string.IsNullOrEmpty(itemId))
        {
            return;
        }

        _locks[itemId] = new LockEntry
        {
            LockerNickname = lockerNickname,
            LockedAtRealtime = Time.realtimeSinceStartup
        };
    }

    public static void ClearLock(string itemId)
    {
        if (string.IsNullOrEmpty(itemId))
        {
            return;
        }

        _locks.TryRemove(itemId, out _);
    }
}
