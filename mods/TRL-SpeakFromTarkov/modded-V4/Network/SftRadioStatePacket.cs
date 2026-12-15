using System;
using Fika.Core.Networking;
using Fika.Core.Networking.LiteNetLib.Utils;

namespace TRL_SpeakFromTarkov.Network
{
    /// <summary>
    /// Pacote leve de sincronização do estado visual do Walkie-Talkie R-12 em 3ª pessoa via FIKA.
    /// Segue o mesmo padrão isolado com PutBytesWithLength de SftBotVoicePowerPacket para blindar
    /// o NetDataReader compartilhado contra desync de stream entre versões.
    /// State: 0 = Guardado (Stowed), 1 = Equipado na mão (Raised), 2 = Transmitindo (TX junto ao rosto).
    /// </summary>
    public struct SftRadioStatePacket : INetSerializable
    {
        public const byte StateStowed = 0;
        public const byte StateRaised = 1;
        public const byte StateTransmitting = 2;
        public const byte StatePoweredOnStowed = 3;

#pragma warning disable CS8618
        public string ProfileId;
        public byte State;

        [ThreadStatic] private static NetDataWriter? _innerWriter;
#pragma warning restore CS8618

        public void Serialize(NetDataWriter writer)
        {
            var inner = _innerWriter ??= new NetDataWriter(true, 96);
            inner.Reset();

            inner.Put(ProfileId ?? string.Empty);
            inner.Put(State);

            writer.PutBytesWithLength(inner.Data, 0, checked((ushort)inner.Length));
        }

        public void Deserialize(NetDataReader reader)
        {
            ProfileId = string.Empty;
            State = StateStowed;

            if (!reader.TryGetBytesWithLength(out var payload) || payload == null) return;

            try
            {
                var inner = new NetDataReader(payload);
                if (!inner.TryGetString(out ProfileId)) return;
                if (!inner.TryGetByte(out State)) return;
                if (State > StatePoweredOnStowed) State = StateStowed;
            }
            catch (Exception ex)
            {
                ProfileId = string.Empty;
                State = StateStowed;
                SftNetwork.LogErrorThrottled("SftRadioStatePacket.Deserialize", ex);
            }
        }
    }
}
