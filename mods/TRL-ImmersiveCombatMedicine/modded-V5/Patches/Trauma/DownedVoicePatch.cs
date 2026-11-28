using Comfort.Common;
using EFT;
using HarmonyLib;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 027 (decisão do usuário, 2026-11-12) — desmaiado ou caído NÃO fala NADA, jogador e bots, qualquer fala (dor, respiração, grito do FIKA,
    /// fala de dor do jogo base). O SilenceVoicePatch (Player.Say) já cobre o desmaio do ICM, mas o grito do FIKA (FikaPlayer.ToggleDowned e Bleedout a
    /// cada 10 s) chama Speaker.Play DIRETO, sem passar por Say. O Prefix fica em PhraseSpeakerClass.Play (não virtual, sem overrides — AP-03 N/A):
    /// com o som nem tocando, OnPhraseTold não dispara e nada vai para a rede. Morto NÃO é silenciado (grito de morte preservado).
    /// </summary>
    [HarmonyPatch(typeof(PhraseSpeakerClass), nameof(PhraseSpeakerClass.Play))] // ref: PhraseSpeakerClass.cs:176
    internal static class DownedVoicePatch
    {
        [HarmonyPrefix]
        static bool Prefix(PhraseSpeakerClass __instance)
        {
            if (!TRLImmersiveCombatMedicinePlugin.ConfigSilenceDownedVoice.Value || !TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value) return true;
            GameWorld gw = Singleton<GameWorld>.Instance;
            if (gw == null) return true;

            Player me = gw.MainPlayer;
            if (me != null && ReferenceEquals(me.Speaker, __instance)) // ref: Player.cs:24347
            {
                bool alive = me.HealthController != null && me.HealthController.IsAlive;
                return !(alive && (TraumaState.IsFainted || TraumaState.BlackoutTimers.ContainsKey(me.ProfileId) || PlayerGate.IsDowned(me)));
            }

            // bots (e qualquer outro desmaiado local): só quando há alguém desmaiado — fora disso, uma comparação de contador
            if (TraumaState.BlackoutTimers.Count == 0) return true;
            foreach (string id in TraumaState.BlackoutTimers.Keys)
            {
                Player p = gw.GetAlivePlayerByProfileID(id); // ref: GameWorld.cs:1238
                if (p != null && !ReferenceEquals(p, me) && ReferenceEquals(p.Speaker, __instance)) return false;
            }
            return true;
        }
    }
}
