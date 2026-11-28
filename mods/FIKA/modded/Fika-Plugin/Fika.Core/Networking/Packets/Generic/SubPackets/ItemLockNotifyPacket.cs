using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Networking.Pooling;

namespace Fika.Core.Networking.Packets.Generic.SubPackets;

/// <summary>
/// Item 023, Fix 01 — broadcast otimista (não-autoritativo) de "estou usando este item" /
/// "terminei de usar este item", pra reduzir a chance de dois jogadores mexerem no mesmo item
/// compartilhado (ex.: carregador num corpo) ao mesmo tempo. Ver 023-...-06-fix-01.md §"Opção 1".
/// Item 023, Fix 03 — <see cref="TieBreakToken"/> adicionado pra resolver o empate residual quando
/// os dois jogadores começam antes de qualquer aviso chegar no outro — ver
/// <see cref="LocalLockAttemptTracker"/>.
/// </summary>
public sealed class ItemLockNotifyPacket : IPoolSubPacket
{
    public string ItemId;
    public bool Locked;
    public string LockerNickname;
    public uint TieBreakToken;

    private ItemLockNotifyPacket() { }

    public static ItemLockNotifyPacket CreateInstance()
    {
        return new ItemLockNotifyPacket();
    }

    public static ItemLockNotifyPacket FromValue(string itemId, bool locked, string lockerNickname, uint tieBreakToken)
    {
        var packet = GenericSubPacketPoolManager.Instance.GetPacket<ItemLockNotifyPacket>(EGenericSubPacketType.ItemLockNotify);
        packet.ItemId = itemId;
        packet.Locked = locked;
        packet.LockerNickname = lockerNickname;
        packet.TieBreakToken = tieBreakToken;
        return packet;
    }

    public void Execute(FikaPlayer player = null)
    {
        if (string.IsNullOrEmpty(ItemId))
        {
            return;
        }

        if (Locked)
        {
            RemoteItemLockRegistry.SetLocked(ItemId, LockerNickname);
            // ref: item 023, Fix 03 — se eu também tiver uma tentativa local pendente pro mesmo
            // item (começamos quase ao mesmo tempo), resolve o empate aqui.
            LocalLockAttemptTracker.ResolveIncoming(ItemId, TieBreakToken);
            // ref: item 023, Fix 04 — acende a trava nativa na MINHA cópia local do dono do item,
            // pra CheckItemAction bloquear mover/pegar/mexer enquanto o outro jogador usa.
            NativeItemLockBridge.Lock(ItemId);
        }
        else
        {
            RemoteItemLockRegistry.ClearLock(ItemId);
            NativeItemLockBridge.Unlock(ItemId);
        }
    }

    public void Serialize(NetDataWriter writer)
    {
        writer.Put(ItemId ?? string.Empty);
        writer.Put(Locked);
        writer.Put(LockerNickname ?? string.Empty);
        writer.Put(TieBreakToken);
    }

    public void Deserialize(NetDataReader reader)
    {
        ItemId = reader.TryGetString(out var itemId) ? itemId : null;
        Locked = reader.GetBool();
        LockerNickname = reader.TryGetString(out var nickname) ? nickname : null;
        TieBreakToken = reader.GetUInt();
    }

    public void Dispose()
    {
        ItemId = null;
        Locked = default;
        LockerNickname = null;
        TieBreakToken = default;
    }
}
