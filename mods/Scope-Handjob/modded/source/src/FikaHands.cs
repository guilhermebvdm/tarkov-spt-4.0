using System;
using Comfort.Common;
using EFT;
using Fika.Core.Main.Components;
using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Modding;
using Fika.Core.Modding.Events;
using Fika.Core.Networking;
using Fika.Core.Networking.LiteNetLib;
using Fika.Core.Networking.LiteNetLib.Utils;

namespace ScopeHandjob
{
    /// <summary>Only loaded when Fika is installed (Plugin calls Init through a NoInlining method). Sends and receives the
    /// hand moves; RemoteHands draws them. Rules: docs/technical/fika-packet-desync-prevention-plan.md (AP-11).</summary>
    internal sealed class FikaHands : IHandSink
    {
        private static IFikaNetworkManager registered; // by instance: Fika makes a new manager every session (§4 rule 1)
        private static readonly FikaHands Instance = new FikaHands();
        private static float lastErrorLog = -999f;

        internal static void Init()
        {
            // Once, never per raid: SubscribeEvent cannot be undone (guide §4.1 caveat 2).
            FikaEventDispatcher.SubscribeEvent<FikaNetworkManagerCreatedEvent>(OnManagerCreated); // ref: Fika.Core/Modding/FikaEventDispatcher.cs:38
            HandNet.Sink = Instance;
        }

        private static void OnManagerCreated(FikaNetworkManagerCreatedEvent e)
        {
            try { EnsureRegistered(); }
            catch (Exception ex) { Plugin.Log.LogError(Plugin.LogTag + " net: register on event failed: " + ex); }
        }

        /// <summary>Plugin.Update and before every send.</summary>
        internal static void EnsureRegistered()
        {
            if (!Singleton<IFikaNetworkManager>.Instantiated) { registered = null; return; }
            IFikaNetworkManager now = Singleton<IFikaNetworkManager>.Instance;
            if (now == null || ReferenceEquals(now, registered)) return;
            now.RegisterPacket<HandEventPacketV1>(OnEvent); // ref: Fika.Core/Networking/IFikaNetworkManager.cs:129
            now.RegisterPacket<HandPosePacketV1>(OnPose);
            registered = now;
            Plugin.Log.LogInfo(Plugin.LogTag + " net: hand packets registered");
        }

        private static int MyNetId()
        {
            Player me = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance.MainPlayer : null;
            return me is FikaPlayer fp ? fp.NetId : 0; // ref: Fika.Core/Main/Players/FikaPlayer.cs:55
        }

        private static void Send<T>(ref T packet, DeliveryMethod how) where T : INetSerializable
        {
            EnsureRegistered();
            if (registered == null) return;
            // broadcast: a client's packet goes to the host, which relays it to every other peer (FikaServer.cs:931-936)
            registered.SendData(ref packet, how, true); // ref: Fika.Core/Networking/IFikaNetworkManager.cs:77
        }

        public void Start(ushort move, string sightItemId, string targetKey, bool viaRing, float letGoSeconds)
        {
            var p = new HandEventPacketV1 { NetId = MyNetId(), Move = move, Kind = HandEventPacketV1.Started, SightItemId = sightItemId, TargetKey = targetKey, ViaRing = viaRing, LetGoSeconds = letGoSeconds };
            if (p.NetId != 0) Send(ref p, DeliveryMethod.ReliableOrdered);
        }

        public void Pose(ushort move, in HandVisual v)
        {
            var p = new HandPosePacketV1 { NetId = MyNetId(), Move = move, Weight = v.Weight, Turn = v.Turn, Lift = v.Lift };
            if (p.NetId != 0) Send(ref p, DeliveryMethod.ReliableSequenced); // only the newest matters, and the last one arrives (LiteNetPeer.cs:412)
        }

        public void Shake(ushort move, byte moment, float strength)
        {
            var p = new HandEventPacketV1 { NetId = MyNetId(), Move = move, Kind = HandEventPacketV1.Shook, Moment = moment, Strength = strength };
            if (p.NetId != 0) Send(ref p, DeliveryMethod.ReliableOrdered);
        }

        public void End(ushort move)
        {
            var p = new HandEventPacketV1 { NetId = MyNetId(), Move = move, Kind = HandEventPacketV1.Ended };
            if (p.NetId != 0) Send(ref p, DeliveryMethod.ReliableOrdered);
        }

        // ------------------------------------------------------------------ receive (main thread, inside PollEvents)

        private static Player Resolve(int netId)
        {
            if (!CoopHandler.TryGetCoopHandler(out CoopHandler coop) || coop.Players == null) return null; // ref: Fika.Core/Main/Components/CoopHandler.cs:108
            return coop.Players.TryGetValue(netId, out FikaPlayer fp) && fp != null && !fp.IsYourPlayer && !fp.IsAI ? fp : null; // ref: CoopHandler.cs:46
        }

        private static bool Ignore => FikaBackendUtils.IsHeadless || !Singleton<GameWorld>.Instantiated; // ref: Fika.Core/Main/Utils/FikaBackendUtils.cs:59

        private static void OnEvent(HandEventPacketV1 p)
        {
            try
            {
                if (!p.Valid || Ignore) return;
                Player who = Resolve(p.NetId);
                if (who == null) return;
                switch (p.Kind)
                {
                    case HandEventPacketV1.Started: RemoteHands.Start(who, p.Move, p.SightItemId, p.TargetKey, p.ViaRing, p.LetGoSeconds); break;
                    case HandEventPacketV1.Shook: RemoteHands.Shake(who, p.Move, p.Moment, p.Strength); break;
                    case HandEventPacketV1.Ended: RemoteHands.End(who, p.Move); break;
                }
            }
            catch (Exception ex) { Throttled("event", ex); }
        }

        private static void OnPose(HandPosePacketV1 p)
        {
            try
            {
                if (!p.Valid || Ignore) return;
                Player who = Resolve(p.NetId);
                if (who != null) RemoteHands.Pose(who, p.Move, new HandVisual { Weight = p.Weight, Turn = p.Turn, Lift = p.Lift });
            }
            catch (Exception ex) { Throttled("pose", ex); }
        }

        private static void Throttled(string what, Exception ex)
        {
            if (UnityEngine.Time.realtimeSinceStartup - lastErrorLog < 10f) return;
            lastErrorLog = UnityEngine.Time.realtimeSinceStartup;
            Plugin.Log.LogError(Plugin.LogTag + " net: " + what + " packet failed (next errors muted 10 s): " + ex);
        }
    }

    /// <summary>Start / shake / end of a hand move. Envelope + TryGet + Valid (guide §5.1).</summary>
    public struct HandEventPacketV1 : INetSerializable
    {
        internal const byte Started = 1, Shook = 2, Ended = 3;
        public int NetId;
        public ushort Move;
        public byte Kind;
        public string SightItemId, TargetKey; // Started
        public bool ViaRing;                   // found by the zoom ring path (else the mode key's)
        public float LetGoSeconds;             // longest the hand may stay still with nothing sent
        public byte Moment;                    // Shook
        public float Strength;
        internal bool Valid;                   // not serialised

        [ThreadStatic] private static NetDataWriter inner;

        public void Serialize(NetDataWriter writer)
        {
            NetDataWriter w = inner ??= new NetDataWriter(true, 128);
            w.Reset();
            w.Put(NetId); w.Put(Move); w.Put(Kind);
            if (Kind == Started) { w.Put(SightItemId ?? string.Empty); w.Put(TargetKey ?? string.Empty); w.Put(ViaRing); w.Put(LetGoSeconds); }
            else if (Kind == Shook) { w.Put(Moment); w.Put(Strength); }
            writer.PutBytesWithLength(w.Data, 0, checked((ushort)w.Length));
        }

        public void Deserialize(NetDataReader reader)
        {
            NetId = 0; Move = 0; Kind = 0; SightItemId = TargetKey = string.Empty; ViaRing = false; LetGoSeconds = 0f; Moment = 0; Strength = 0f;
            Valid = false;
            if (!reader.TryGetBytesWithLength(out byte[] payload) || payload == null) return; // ref: NetDataReader.cs:978
            var r = new NetDataReader(payload);
            if (!r.TryGetInt(out NetId) || !r.TryGetUShort(out Move) || !r.TryGetByte(out Kind)) return;
            if (Kind == Started)
            {
                if (!r.TryGetString(out string sight) || sight == null || !r.TryGetString(out string key) || key == null) return;
                if (!r.TryGetBool(out ViaRing) || !r.TryGetFloat(out LetGoSeconds)) return;
                SightItemId = sight; TargetKey = key;
            }
            else if (Kind == Shook)
            {
                if (!r.TryGetByte(out Moment) || !r.TryGetFloat(out Strength)) return;
            }
            else if (Kind != Ended) return;
            Valid = true;
        }
    }

    /// <summary>The hand's numbers while it moves, at most 20 a second, newest wins.</summary>
    public struct HandPosePacketV1 : INetSerializable
    {
        public int NetId;
        public ushort Move;
        public float Weight, Turn, Lift;
        internal bool Valid;

        [ThreadStatic] private static NetDataWriter inner;

        public void Serialize(NetDataWriter writer)
        {
            NetDataWriter w = inner ??= new NetDataWriter(true, 32);
            w.Reset();
            w.Put(NetId); w.Put(Move); w.Put(Weight); w.Put(Turn); w.Put(Lift);
            writer.PutBytesWithLength(w.Data, 0, checked((ushort)w.Length));
        }

        public void Deserialize(NetDataReader reader)
        {
            NetId = 0; Move = 0; Weight = Turn = Lift = 0f;
            Valid = false;
            if (!reader.TryGetBytesWithLength(out byte[] payload) || payload == null) return;
            var r = new NetDataReader(payload);
            if (!r.TryGetInt(out NetId) || !r.TryGetUShort(out Move) || !r.TryGetFloat(out Weight) || !r.TryGetFloat(out Turn) || !r.TryGetFloat(out Lift)) return;
            Valid = true;
        }
    }
}
