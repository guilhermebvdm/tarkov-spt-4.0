namespace Fika.Core.Networking.Packets.Backend;

/// <summary>
/// ref: item 029 — barreira de registro do handshake de entrada. Cliente → host: pergunta
/// (só <see cref="NetId"/>). Host → cliente: resposta com <see cref="IsRegistered"/>.
/// </summary>
public struct PlayerRegistrationPacket : INetSerializable
{
    public int NetId;
    public bool IsRegistered;

    /// <summary>
    /// Não serializado. False se o corpo veio truncado (AP-11) — o handler descarta o pacote.
    /// </summary>
    public bool Valid;

    public readonly void Serialize(NetDataWriter writer)
    {
        writer.Put(NetId);
        writer.Put(IsRegistered);
    }

    public void Deserialize(NetDataReader reader)
    {
        // `&` (não `&&`) pra sempre tentar ler os dois campos.
        Valid = reader.TryGetInt(out NetId) & reader.TryGetBool(out IsRegistered);
    }
}
