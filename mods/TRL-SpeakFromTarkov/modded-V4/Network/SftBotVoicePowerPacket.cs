using System;
using Fika.Core.Networking;
using Fika.Core.Networking.LiteNetLib.Utils;

namespace TRL_SpeakFromTarkov.Network
{
    /// <summary>
    /// Enviado por um CONVIDADO (nunca pelo host) pra avisar o host que atingiu o volume de fala
    /// necessário pra notificar os bots. O host resolve Player/posição pela própria referência
    /// autoritativa (GameWorld.GetAlivePlayerByProfileID) em vez de confiar em posição enviada
    /// pela rede — Power é o único dado sensível transportado, e é clampado no recebimento
    /// (ver SftNetwork.OnReceiveBotVoicePower) contra spoof/bug de cliente.
    /// </summary>
    public struct SftBotVoicePowerPacket : INetSerializable
    {
#pragma warning disable CS8618
        public string ProfileId;
        public float Power;
        public byte Trigger; // EPhraseTrigger, ver BotVoiceBridge.TriggerBotVoiceEvent

        [ThreadStatic] private static NetDataWriter? _innerWriter;
#pragma warning restore CS8618

        public void Serialize(NetDataWriter writer)
        {
            var inner = _innerWriter ??= new NetDataWriter(true, 128);
            inner.Reset();

            inner.Put(ProfileId ?? string.Empty);
            inner.Put(Power);
            inner.Put(Trigger);

            writer.PutBytesWithLength(inner.Data, 0, checked((ushort)inner.Length));
        }

        public void Deserialize(NetDataReader reader)
        {
            ProfileId = string.Empty;
            Power = 0f;
            Trigger = 0;

            if (!reader.TryGetBytesWithLength(out var payload) || payload == null) return;

            try
            {
                var inner = new NetDataReader(payload);
                if (!inner.TryGetString(out ProfileId)) return;
                if (!inner.TryGetFloat(out Power)) return;
                if (!inner.TryGetByte(out Trigger)) return;
            }
            catch (Exception ex)
            {
                ProfileId = string.Empty;
                SftNetwork.LogErrorThrottled("SftBotVoicePowerPacket.Deserialize", ex);
            }
        }
    }
}
