using EFT;

namespace Fika.Core.Networking.Packets.World;

/// <summary>
/// Dois usos (ref: item 018 do backlog, mods/FIKA/backlog/018-container-orfao-dropado-sem-refresh/):
/// IsRequest=true (peer -> host): "meu container X está divergente, manda o estado real" (sem Data).
/// IsRequest=false (host -> peer(s)): estado atual completo do container, proativo (após uma
/// operação de Move/Split bem-sucedida num container órfão) ou em resposta a um pedido. Reusa
/// PutItemDescriptor/GetItemDescriptor (FikaSerializationExtensions.cs, item 019, exception-safe).
///
/// ref: porte de teste (fork modded-V4-teste-018) do código final do item 018 em
/// modded-V2-instavel, com os achados de code-review 01 (CR-01-02 — TryGetBytesWithLength)
/// já incorporados.
/// </summary>
public struct OrphanedContainerSyncPacket : INetSerializable
{
    public bool IsRequest;
    public MongoID RootItemId;
    public byte[] Data;

    public readonly void Serialize(NetDataWriter writer)
    {
        writer.Put(IsRequest);
        writer.PutMongoID(RootItemId);
        if (!IsRequest)
        {
            writer.PutBytesWithLength(Data);
        }
    }

    public void Deserialize(NetDataReader reader)
    {
        IsRequest = reader.GetBool();
        RootItemId = reader.GetMongoID();
        if (!IsRequest)
        {
            // ref: CR-01-02 — TryGetBytesWithLength em vez de GetBytesWithLength: payload
            // truncado/malformado não pode lançar aqui (o try/catch do callback de recepção
            // não protege Deserialize — ver docs/technical/fika-packet-desync-prevention-plan.md).
            Data = reader.TryGetBytesWithLength(out var data) ? data : null;
        }
    }
}
