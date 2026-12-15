using EFT;
using Fika.Core.Networking;
using Fika.Core.Networking.LiteNetLib.Utils;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Item 037 (REV-01-01) — Sincronização de criação física de torniquete aplicado por aliado
    /// no primeiro grid oculto livre dos Bolsos (tq_ally_1..4) do paciente.
    ///
    /// Transmitido pelo paciente (e retransmitido pelo Host para TODOS os peers) para que
    /// Host (ObservedInventoryController), Paciente (Client/HostInventoryController) e Observadores
    /// instanciem o MESMO Item com o MESMO MongoID no MESMO endereço tq_ally_X (0,0).
    /// Assim, futuras movimentações do paciente (MoveOperationClass para mochila, ThrowItem, Bind 4-0)
    /// validam normalmente no Host sem "Item not found" nem ResyncInventoryIdPacket.
    /// </summary>
    public struct AllyTourniquetTransferPacketV1 : INetSerializable
    {
        public string DoctorProfileId;
        public string PatientProfileId;
        public string NewItemId;
        public string ItemTemplateId;
        public string TargetGridId;
        public byte BodyPart;

        /// <summary>NÃO serializado. Falso quando o corpo veio truncado.</summary>
        internal bool Valid;

        public void Serialize(NetDataWriter writer)
        {
            var inner = PacketEnvelope.Open();
            inner.Put(DoctorProfileId ?? string.Empty);
            inner.Put(PatientProfileId ?? string.Empty);
            inner.Put(NewItemId ?? string.Empty);
            inner.Put(ItemTemplateId ?? string.Empty);
            inner.Put(TargetGridId ?? string.Empty);
            inner.Put(BodyPart);
            PacketEnvelope.Close(writer, inner);
        }

        public void Deserialize(NetDataReader reader)
        {
            DoctorProfileId = string.Empty;
            PatientProfileId = string.Empty;
            NewItemId = string.Empty;
            ItemTemplateId = string.Empty;
            TargetGridId = string.Empty;
            BodyPart = (byte)EBodyPart.Common;
            Valid = false;

            if (!PacketEnvelope.TryOpen(reader, out var inner)) return;

            if (!PacketEnvelope.TryReadString(inner, out DoctorProfileId)) return;
            if (!PacketEnvelope.TryReadString(inner, out PatientProfileId)) return;
            if (!PacketEnvelope.TryReadString(inner, out NewItemId)) return;
            if (!PacketEnvelope.TryReadString(inner, out ItemTemplateId)) return;
            if (!PacketEnvelope.TryReadString(inner, out TargetGridId)) return;
            if (!inner.TryGetByte(out BodyPart)) return;

            Valid = true;
        }
    }

    /// <summary>
    /// Item 037/038 — Devolução do torniquete removido pelo MÉDICO para o inventário de QUEM TIROU (o médico).
    /// Transmitido pelo paciente (e retransmitido pelo Host para TODOS os peers) para que Host, Médico e Observadores
    /// materializem o mesmo Item (mesmo MongoID) no inventário normal do médico (Pockets -> Vest -> Backpack).
    /// </summary>
    public struct AllyTourniquetReturnToDoctorPacketV1 : INetSerializable
    {
        public string DoctorProfileId;
        public string PatientProfileId;
        public string NewItemId;
        public string ItemTemplateId;
        public byte BodyPart;
        internal bool Valid;

        public void Serialize(NetDataWriter writer)
        {
            var inner = PacketEnvelope.Open();
            inner.Put(DoctorProfileId ?? string.Empty);
            inner.Put(PatientProfileId ?? string.Empty);
            inner.Put(NewItemId ?? string.Empty);
            inner.Put(ItemTemplateId ?? string.Empty);
            inner.Put(BodyPart);
            PacketEnvelope.Close(writer, inner);
        }

        public void Deserialize(NetDataReader reader)
        {
            DoctorProfileId = string.Empty;
            PatientProfileId = string.Empty;
            NewItemId = string.Empty;
            ItemTemplateId = string.Empty;
            BodyPart = (byte)EBodyPart.Common;
            Valid = false;

            if (!PacketEnvelope.TryOpen(reader, out var inner)) return;
            if (!PacketEnvelope.TryReadString(inner, out DoctorProfileId)) return;
            if (!PacketEnvelope.TryReadString(inner, out PatientProfileId)) return;
            if (!PacketEnvelope.TryReadString(inner, out NewItemId)) return;
            if (!PacketEnvelope.TryReadString(inner, out ItemTemplateId)) return;
            if (!inner.TryGetByte(out BodyPart)) return;

            Valid = true;
        }
    }

    /// <summary>
    /// Item 040 — Sincronização lockstep FIKA da conversão instantânea de um medkit vanilla looteado por
    /// jogador humano no respectivo Medkit-Container (mesmo MongoID, mesmo slot e mesmo SpawnedInSession).
    /// </summary>
    public struct MedkitLootConvertPacketV1 : INetSerializable
    {
        public string PlayerProfileId;
        public string NewItemId;
        public string ContainerTemplateId;
        public string ParentContainerItemId;
        public string GridName;
        public byte LocX;
        public byte LocY;
        public byte Rotation;
        public bool SpawnedInSession;
        internal bool Valid;

        public void Serialize(NetDataWriter writer)
        {
            var inner = PacketEnvelope.Open();
            inner.Put(PlayerProfileId ?? string.Empty);
            inner.Put(NewItemId ?? string.Empty);
            inner.Put(ContainerTemplateId ?? string.Empty);
            inner.Put(ParentContainerItemId ?? string.Empty);
            inner.Put(GridName ?? string.Empty);
            inner.Put(LocX);
            inner.Put(LocY);
            inner.Put(Rotation);
            inner.Put(SpawnedInSession);
            PacketEnvelope.Close(writer, inner);
        }

        public void Deserialize(NetDataReader reader)
        {
            PlayerProfileId = string.Empty;
            NewItemId = string.Empty;
            ContainerTemplateId = string.Empty;
            ParentContainerItemId = string.Empty;
            GridName = string.Empty;
            LocX = 0;
            LocY = 0;
            Rotation = 0;
            SpawnedInSession = false;
            Valid = false;

            if (!PacketEnvelope.TryOpen(reader, out var inner)) return;
            if (!PacketEnvelope.TryReadString(inner, out PlayerProfileId)) return;
            if (!PacketEnvelope.TryReadString(inner, out NewItemId)) return;
            if (!PacketEnvelope.TryReadString(inner, out ContainerTemplateId)) return;
            if (!PacketEnvelope.TryReadString(inner, out ParentContainerItemId)) return;
            if (!PacketEnvelope.TryReadString(inner, out GridName)) return;
            if (!inner.TryGetByte(out LocX)) return;
            if (!inner.TryGetByte(out LocY)) return;
            if (!inner.TryGetByte(out Rotation)) return;
            if (!inner.TryGetBool(out SpawnedInSession)) return;

            Valid = true;
        }
    }

    /// <summary>
    /// Item 036 (Sync FIKA modded-V4) — Sincroniza a animação adicional de bandagem (estágio 2)
    /// após o uso de hemostático (CALOK-B / medkit com hemostático) para todos os peers em 3ª pessoa.
    /// </summary>
    public struct HemostaticBandageAnimPacketV1 : INetSerializable
    {
        public string PlayerProfileId;
        public float BandageSpeed;
        internal bool Valid;

        public void Serialize(NetDataWriter writer)
        {
            var inner = PacketEnvelope.Open();
            inner.Put(PlayerProfileId ?? string.Empty);
            inner.Put(BandageSpeed);
            PacketEnvelope.Close(writer, inner);
        }

        public void Deserialize(NetDataReader reader)
        {
            PlayerProfileId = string.Empty;
            BandageSpeed = 1f;
            Valid = false;

            if (!PacketEnvelope.TryOpen(reader, out var inner)) return;
            if (!PacketEnvelope.TryReadString(inner, out PlayerProfileId)) return;
            if (!inner.TryGetFloat(out BandageSpeed)) return;

            Valid = true;
        }
    }
}
