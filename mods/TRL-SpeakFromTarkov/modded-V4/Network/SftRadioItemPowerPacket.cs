using System;
using Fika.Core.Networking;
using Fika.Core.Networking.LiteNetLib.Utils;

namespace TRL_SpeakFromTarkov.Network
{
    /// <summary>
    /// Item 035: sincroniza o estado Ligado/Desligado (Ctrl + CapsLock) vinculado ao ItemId único
    /// de cada instância física do Walkie-Talkie R-12. Permite que o estado persista quando o rádio
    /// é dropado no chão (LootItem.ItemId) e seja herdado quando outro jogador o looteia.
    /// </summary>
    public struct SftRadioItemPowerPacket : INetSerializable
    {
#pragma warning disable CS8618
        public string ItemId;
        public bool IsOn;

        [ThreadStatic] private static NetDataWriter? _innerWriter;
#pragma warning restore CS8618

        public void Serialize(NetDataWriter writer)
        {
            var inner = _innerWriter ??= new NetDataWriter(true, 96);
            inner.Reset();

            inner.Put(ItemId ?? string.Empty);
            inner.Put(IsOn);

            writer.PutBytesWithLength(inner.Data, 0, checked((ushort)inner.Length));
        }

        public void Deserialize(NetDataReader reader)
        {
            ItemId = string.Empty;
            IsOn = true;

            if (!reader.TryGetBytesWithLength(out var payload) || payload == null) return;

            try
            {
                var inner = new NetDataReader(payload);
                if (!inner.TryGetString(out ItemId)) return;
                if (!inner.TryGetBool(out IsOn)) return;
            }
            catch (Exception ex)
            {
                ItemId = string.Empty;
                IsOn = true;
                SftNetwork.LogErrorThrottled("SftRadioItemPowerPacket.Deserialize", ex);
            }
        }
    }
}
