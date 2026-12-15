using EFT;
using Fika.Core.Networking;
using Fika.Core.Networking.LiteNetLib.Utils;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Item 038 — Pedido leve de snapshot médico enviado pelo médico ao paciente enquanto
    /// o Painel Médico do Aliado está aberto na coluna direita do inventário.
    /// </summary>
    public struct AllyMedicalSnapshotRequestPacketV1 : INetSerializable
    {
        public string DoctorProfileId;
        public string PatientProfileId;
        internal bool Valid;

        public void Serialize(NetDataWriter writer)
        {
            var inner = PacketEnvelope.Open();
            inner.Put(DoctorProfileId ?? string.Empty);
            inner.Put(PatientProfileId ?? string.Empty);
            PacketEnvelope.Close(writer, inner);
        }

        public void Deserialize(NetDataReader reader)
        {
            DoctorProfileId = string.Empty;
            PatientProfileId = string.Empty;
            Valid = false;

            if (!PacketEnvelope.TryOpen(reader, out var inner)) return;
            if (!PacketEnvelope.TryReadString(inner, out DoctorProfileId)) return;
            if (!PacketEnvelope.TryReadString(inner, out PatientProfileId)) return;
            Valid = true;
        }
    }

    /// <summary>
    /// Item 038 — Snapshot compacto (~45 bytes) dos efeitos reais e torniquetes ativos do paciente.
    /// Cada bitmask usa bit (int)EBodyPart (0=Head..6=RightLeg).
    /// </summary>
    public struct AllyMedicalSnapshotPacketV1 : INetSerializable
    {
        public string DoctorProfileId;
        public string PatientProfileId;
        public bool IsFainted;
        public byte HeavyBleedMask;
        public byte LightBleedMask;
        public byte FractureMask;
        public byte TourniquetMask;
        public byte TourniquetTreatedMask;
        public byte NecroticMask;
        public ushort TqRemLeftArm;
        public ushort TqRemRightArm;
        public ushort TqRemLeftLeg;
        public ushort TqRemRightLeg;
        internal bool Valid;

        public ushort GetTqRemainingSeconds(EBodyPart part)
        {
            switch (part)
            {
                case EBodyPart.LeftArm: return TqRemLeftArm;
                case EBodyPart.RightArm: return TqRemRightArm;
                case EBodyPart.LeftLeg: return TqRemLeftLeg;
                case EBodyPart.RightLeg: return TqRemRightLeg;
                default: return ushort.MaxValue;
            }
        }

        public void Serialize(NetDataWriter writer)
        {
            var inner = PacketEnvelope.Open();
            inner.Put(DoctorProfileId ?? string.Empty);
            inner.Put(PatientProfileId ?? string.Empty);
            inner.Put(IsFainted);
            inner.Put(HeavyBleedMask);
            inner.Put(LightBleedMask);
            inner.Put(FractureMask);
            inner.Put(TourniquetMask);
            inner.Put(TourniquetTreatedMask);
            inner.Put(NecroticMask);
            inner.Put(TqRemLeftArm);
            inner.Put(TqRemRightArm);
            inner.Put(TqRemLeftLeg);
            inner.Put(TqRemRightLeg);
            PacketEnvelope.Close(writer, inner);
        }

        public void Deserialize(NetDataReader reader)
        {
            DoctorProfileId = string.Empty;
            PatientProfileId = string.Empty;
            IsFainted = false;
            HeavyBleedMask = 0;
            LightBleedMask = 0;
            FractureMask = 0;
            TourniquetMask = 0;
            TourniquetTreatedMask = 0;
            NecroticMask = 0;
            TqRemLeftArm = ushort.MaxValue;
            TqRemRightArm = ushort.MaxValue;
            TqRemLeftLeg = ushort.MaxValue;
            TqRemRightLeg = ushort.MaxValue;
            Valid = false;

            if (!PacketEnvelope.TryOpen(reader, out var inner)) return;
            if (!PacketEnvelope.TryReadString(inner, out DoctorProfileId)) return;
            if (!PacketEnvelope.TryReadString(inner, out PatientProfileId)) return;
            if (!inner.TryGetBool(out IsFainted)) return;
            if (!inner.TryGetByte(out HeavyBleedMask)) return;
            if (!inner.TryGetByte(out LightBleedMask)) return;
            if (!inner.TryGetByte(out FractureMask)) return;
            if (!inner.TryGetByte(out TourniquetMask)) return;
            if (!inner.TryGetByte(out TourniquetTreatedMask)) return;
            if (!inner.TryGetByte(out NecroticMask)) return;
            // Compatível com peers antigos: se os 4 ushorts estiverem presentes, lê; senão mantém MaxValue
            if (inner.AvailableBytes >= 8)
            {
                inner.TryGetUShort(out TqRemLeftArm);
                inner.TryGetUShort(out TqRemRightArm);
                inner.TryGetUShort(out TqRemLeftLeg);
                inner.TryGetUShort(out TqRemRightLeg);
            }
            Valid = true;
        }
    }

    /// <summary>
    /// Item 038 — Pedido do médico (via clique direito -> "Remover torniquete" no Painel Médico do Inventário)
    /// para que o próprio cliente do paciente execute TourniquetManager.Remove + evacuação de tq_ally_X
    /// com 100% de segurança no FIKA (funciona inclusive com aliado desmaiado).
    /// </summary>
    public struct AllyTourniquetRemoveRequestPacketV1 : INetSerializable
    {
        public string DoctorProfileId;
        public string PatientProfileId;
        public byte BodyPart;
        internal bool Valid;

        public void Serialize(NetDataWriter writer)
        {
            var inner = PacketEnvelope.Open();
            inner.Put(DoctorProfileId ?? string.Empty);
            inner.Put(PatientProfileId ?? string.Empty);
            inner.Put(BodyPart);
            PacketEnvelope.Close(writer, inner);
        }

        public void Deserialize(NetDataReader reader)
        {
            DoctorProfileId = string.Empty;
            PatientProfileId = string.Empty;
            BodyPart = (byte)EBodyPart.Common;
            Valid = false;

            if (!PacketEnvelope.TryOpen(reader, out var inner)) return;
            if (!PacketEnvelope.TryReadString(inner, out DoctorProfileId)) return;
            if (!PacketEnvelope.TryReadString(inner, out PatientProfileId)) return;
            if (!inner.TryGetByte(out BodyPart)) return;
            Valid = true;
        }
    }
}
