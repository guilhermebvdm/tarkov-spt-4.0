using EFT;

namespace TarkovRedLine.Mobility.Core;

internal enum SessionKind { Raid, Hideout }

/// <summary>Everything the mod keeps for one session (raid or hideout), dropped as a whole in SessionLifecycle.End.</summary>
internal sealed class MobilitySession
{
    internal readonly SessionKind Kind;
    internal readonly GameWorld World;
    internal readonly int Serial;
    internal Player? LocalPlayer { get; private set; }

    internal MobilitySession(SessionKind kind, GameWorld world, int serial)
    {
        Kind = kind;
        World = world;
        Serial = serial;
    }

    // ref: Assembly-CSharp/EFT/GameWorld.cs:572 (MainPlayer), :2277 (set in RegisterPlayer when IsYourPlayer)
    internal bool TryResolvePlayer()
    {
        if (LocalPlayer != null) return true;
        Player? p = World.MainPlayer;
        if (p == null || !p.IsYourPlayer) return false;
        LocalPlayer = p;
        return true;
    }
}
