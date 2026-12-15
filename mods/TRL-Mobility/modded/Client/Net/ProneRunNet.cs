using System;
using Comfort.Common;
using EFT;
using Fika.Core.Modding;
using Fika.Core.Modding.Events;
using Fika.Core.Networking;
using Fika.Core.Networking.LiteNetLib;
using Fika.Core.Networking.LiteNetLib.Utils;
using TarkovRedLine.Mobility.Core;

namespace TarkovRedLine.Mobility.Net;

/// <summary>
/// Item 005: sends the crawl playback speed of the own character to the other players, who apply it to that
/// character's copy. Touched only when FIKA is loaded (rule 7: no FIKA type is loaded without FIKA).
/// Everyone in the raid has TRL-Mobility (D10); a player without it would throw on this packet type
/// (NetPacketProcessor.cs:84-89), which is why the decision depends on D10.
/// - Registered on every network manager FIKA creates (one per menu, lobby, raid: compare by reference),
///   by FIKA's creation event and again at each session start, whatever the own toggles: receivers need it.
/// - Sent with broadcast: a client sends to the host, which relays to the others (FikaServer.cs:929-934).
/// - ReliableOrdered: a late "1.0" can never be overtaken by an older faster value (the old mod used
///   ReliableUnordered plus a keepalive).
/// </summary>
internal static class ProneRunNet
{
    private static IFikaNetworkManager? _registered;
    private static bool _subscribed;

    internal static void Init()
    {
        if (_subscribed) return;
        _subscribed = true;
        FikaEventDispatcher.SubscribeEvent<FikaNetworkManagerCreatedEvent>(ev => Register(ev.Manager));
    }

    internal static void EnsureRegistered()
    {
        if (Singleton<IFikaNetworkManager>.Instantiated) Register(Singleton<IFikaNetworkManager>.Instance);
        else _registered = null;   // no live manager: drop the reference to the destroyed one
    }

    private static void Register(IFikaNetworkManager manager)
    {
        if (manager == null || ReferenceEquals(manager, _registered)) return;
        try
        {
            manager.RegisterPacket<ProneRunSpeedPacket>(OnPacket);
            _registered = manager;
            ItemLog.Base.Info($"[M-005] Prone run packet registered on {manager.GetType().Name}.");
        }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "register prone run packet", ex); }
    }

    internal static void Send(string profileId, float playback)
    {
        // Never send through a manager FIKA already destroyed (review R-06): only through the live one.
        if (!Singleton<IFikaNetworkManager>.Instantiated) { _registered = null; return; }
        EnsureRegistered();
        if (!ReferenceEquals(_registered, Singleton<IFikaNetworkManager>.Instance)) return;
        if (_registered == null || string.IsNullOrEmpty(profileId)) return;
        var packet = new ProneRunSpeedPacket { ProfileId = profileId, Playback = playback };
        try { _registered.SendData(ref packet, DeliveryMethod.ReliableOrdered, true); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "send prone run packet", ex); }
    }

    private static void OnPacket(ProneRunSpeedPacket packet)
    {
        try
        {
            if (packet.Version != ProneRunSpeedPacket.CurrentVersion || string.IsNullOrEmpty(packet.ProfileId)) return;
            var players = _registered?.ObservedPlayers;
            if (players == null) return;
            for (int i = 0; i < players.Count; i++)
            {
                Player p = players[i];
                if (p == null || p.ProfileId != packet.ProfileId || p.MovementContext == null) continue;
                // A copy that is no longer prone never keeps a crawl speed (late packet).
                float value = p.MovementContext.IsInPronePose ? Clamp(packet.Playback) : 1f;
                p.MovementContext.PlayerAnimatorSetSprintToIdleSpeed(value);
                return;
            }
        }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "apply prone run packet", ex); }
    }

    private static float Clamp(float v) => float.IsNaN(v) || float.IsInfinity(v) ? 1f : Math.Max(0.1f, Math.Min(2f, v));
}

/// <summary>
/// Wire format: a length-prefixed envelope (the reader of the whole datagram must never go out of step, even
/// if one side reads less), with a version byte so a future layout is ignored instead of misread.
/// </summary>
internal struct ProneRunSpeedPacket : INetSerializable
{
    internal const byte CurrentVersion = 1;
    public byte Version;
    public string ProfileId;
    public float Playback;

    [ThreadStatic] private static NetDataWriter? _inner;

    public void Serialize(NetDataWriter writer)
    {
        NetDataWriter inner = _inner ??= new NetDataWriter(true, 48);
        inner.Reset();
        inner.Put(CurrentVersion);
        inner.Put(ProfileId ?? string.Empty);
        inner.Put(Playback);
        writer.PutBytesWithLength(inner.Data, 0, checked((ushort)inner.Length));
    }

    public void Deserialize(NetDataReader reader)
    {
        Version = 0;
        ProfileId = string.Empty;
        Playback = 1f;
        if (!reader.TryGetBytesWithLength(out byte[] payload) || payload == null) return;
        var inner = new NetDataReader(payload);
        if (!inner.TryGetByte(out Version) || Version != CurrentVersion) return;
        if (!inner.TryGetString(out ProfileId)) { Version = 0; return; }
        if (!inner.TryGetFloat(out Playback)) { Version = 0; return; }
    }
}
