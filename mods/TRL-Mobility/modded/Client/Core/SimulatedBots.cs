using EFT;

namespace TarkovRedLine.Mobility.Core;

/// <summary>Which characters are bots simulated by this machine (rule shared by every "Bots Too" key).</summary>
internal static class SimulatedBots
{
    /// <summary>
    /// A character this machine simulates that is not its own player: in solo SPT, on a FIKA host and on the
    /// headless, that is a bot. Human players of other machines are network copies (FIKA's ObservedMovementContext,
    /// Fika.Core/Main/Players/ObservedPlayer.cs:732-735) and are excluded. Player.IsAI is NOT used: when
    /// OnPersonAdd fires, AIData is not set yet (Player.cs:28697 registers inside Init; LocalPlayer.cs:95 sets AIData
    /// after; FikaBot.cs:74-86 same), so IsAI is still false for every new bot (item 009 review 02, PA-02-01).
    /// </summary>
    internal static bool IsHere(Player p) =>
        !p.IsYourPlayer && p.MovementContext != null && p.MovementContext.GetType().Name != "ObservedMovementContext";
}
