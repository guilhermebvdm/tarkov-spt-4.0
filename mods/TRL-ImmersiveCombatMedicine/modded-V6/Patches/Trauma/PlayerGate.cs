using System;
using System.Reflection;
using EFT;
using HarmonyLib;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Itens 029-034 — guarda comum do jogador local: vivo, consciente (ICM) e não caído (FIKA).
    /// Extraída de ConcussionPrototype.CanRun (030) para o medidor, o esforço, o movimento e o áudio usarem o MESMO critério.
    /// FIKA é soft-dependency: Downed é propriedade pública de FikaPlayer, lida por reflexão cacheada.
    /// </summary>
    internal static class PlayerGate
    {
        private static readonly Type FikaPlayerType = AccessTools.TypeByName("Fika.Core.Main.Players.FikaPlayer");
        private static readonly PropertyInfo DownedProp = FikaPlayerType != null ? AccessTools.Property(FikaPlayerType, "Downed") : null;

        /// <summary>O jogador é um FikaPlayer (só ele ganha o escurecimento do caído). Por nome, sem amarrar o JIT ao tipo do FIKA.</summary>
        internal static bool IsFikaPlayer(Player p) => FikaPlayerType != null && p != null && FikaPlayerType.IsInstanceOfType(p);

        /// <summary>true = jogador vivo, não desmaiado e não caído.</summary>
        internal static bool IsActive(Player me)
        {
            if (me == null || me.HealthController == null || !me.HealthController.IsAlive) return false;
            if (TraumaState.IsFainted) return false;
            return !IsDowned(me);
        }

        internal static bool IsDowned(Player me)
        {
            try { return DownedProp != null && (bool)DownedProp.GetValue(me); }
            catch { return false; }
        }
    }
}
