using EFT;

namespace TarkovRedLine.Handling.Core;

internal enum SessionKind { Raid, Hideout }

/// <summary>Estado da sessão num lugar só (ST-05); descartado inteiro em SessionLifecycle.End.</summary>
internal sealed class HandlingSession
{
    internal readonly SessionKind Kind;
    internal readonly GameWorld World;
    internal readonly int Serial;            // contador de sessões, para o log
    internal Player? LocalPlayer { get; private set; }
    internal bool StartPostureDone;          // H-002: a postura inicial já foi aplicada nesta raid

    internal HandlingSession(SessionKind kind, GameWorld world, int serial)
    {
        Kind = kind;
        World = world;
        Serial = serial;
    }

    /// <summary>
    /// ref: Assembly-CSharp/EFT/GameWorld.cs:572 (MainPlayer), :2275-2277 (gravado quando IsYourPlayer).
    /// O jogador local já existe quando a sessão começa (PA-01-05): solo, TarkovApplication.cs:3061-3066;
    /// FIKA, CoopGame.cs:350 antes de TarkovApplication_LocalGameCreator_Patch.cs:220; hideout, antes de
    /// TarkovApplication.cs:213. No headless não há jogador local (HeadlessGame.cs:271-330): retorna false.
    /// </summary>
    internal bool TryResolvePlayer()
    {
        if (LocalPlayer != null) return true;
        Player? p = World.MainPlayer;
        if (p == null || !p.IsYourPlayer) return false;
        LocalPlayer = p;
        return true;
    }

    /// <summary>PA-01-15: recursos de mecânica não agem no personagem morto (no FIKA a raid continua para assistir).</summary>
    internal bool IsLocalAlive => LocalPlayer != null && LocalPlayer.HealthController != null && LocalPlayer.HealthController.IsAlive;
}
