using System;
using System.Reflection;
using EFT;
using HarmonyLib;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 027 — despertar do jogador local por REVIVE (aliado ou queda real do FIKA). O desmaio do ICM acorda por WakeLocalPlayer (que já chama a
    /// concussão); o revive chega pelo MESMO método do FIKA, FikaPlayer.ToggleDowned(false) (RevivedPlayerPacket.cs:27, ClientHealthController.cs:171).
    /// ToggleDowned é virtual com UM override (ObservedPlayer, só peers remotos): patch na base + IsYourPlayer (AP-02/AP-03). O FIKA é soft dependency:
    /// o tipo é resolvido por nome e o patch nem é aplicado sem ele (Prepare).
    /// </summary>
    [HarmonyPatch]
    internal static class FikaDownedWakePatch
    {
        private const string TypeName = "Fika.Core.Main.Players.FikaPlayer";

        [HarmonyPrepare]
        static bool Prepare() => AccessTools.TypeByName(TypeName) != null;

        static MethodBase TargetMethod()
        {
            Type t = AccessTools.TypeByName(TypeName);
            return t != null ? AccessTools.Method(t, "ToggleDowned", new[] { typeof(bool) }) : null; // ref: FikaPlayer.cs:595
        }

        // v1.20.6: as pálpebras do desmaio são o DeathFade do jogo (a câmera). O DisableEffect() usa _disableTime (0,001 s = abre na HORA); durante o
        // ToggleDowned(false) do despertar o ICM troca esse tempo por "Wake Eyes Open Seconds", e devolve o valor original logo depois (o DisableEffect
        // copia o tempo na chamada). ref: DeathFade.cs:18-20,60-69 — campo serializado com nome real, não ofuscado.
        private static readonly FieldInfo DisableTimeField = AccessTools.Field(typeof(DeathFade), "_disableTime");
        private static readonly FieldInfo CloseEyesField = AccessTools.Field(typeof(DeathFade), "_closeEyesValue");
        private static DeathFade _restoreFade;
        private static float _restoreValue;

        [HarmonyPrefix]
        static void Prefix(Player __instance, bool downed, out bool __state)
        {
            __state = __instance != null && __instance.IsYourPlayer && PlayerGate.IsDowned(__instance); // "estava caído antes da chamada"
            _restoreFade = null;
            if (downed && __instance != null && __instance.IsYourPlayer) ConcussionBlink.Abort("desmaio", clear: false); // o FIKA vai ligar o DeathFade: devolve os tempos antes
            if (downed || !__state || DisableTimeField == null || TraumaWakeConcussion.SuppressNext) return; // desmaio desligado no F12: acorda normal (instantâneo)
            try
            {
                float seconds = TRLImmersiveCombatMedicinePlugin.ConfigWakeEyesSeconds.Value;
                if (seconds < 0.05f) return;
                DeathFade df = CameraClass.Instance != null && CameraClass.Instance.Camera != null ? CameraClass.Instance.Camera.GetComponent<DeathFade>() : null;
                if (df == null) return;
                _restoreValue = (float)DisableTimeField.GetValue(df);
                _restoreFade = df;
                DisableTimeField.SetValue(df, seconds);
            }
            catch (Exception ex) { _restoreFade = null; TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Wake] pálpebras: {ex.Message}"); }
        }

        [HarmonyPostfix]
        static void Postfix(Player __instance, bool downed, bool __state)
        {
            try
            {
                if (_restoreFade != null) // devolve o _disableTime original (o efeito de abrir já copiou o tempo)
                {
                    if (DisableTimeField != null) DisableTimeField.SetValue(_restoreFade, _restoreValue);
                    // o DisableEffect zerou o valor das pálpebras neste quadro; o Update do jogo o recalcula pela curva no próximo — segura as pálpebras fechadas até lá (sem quadro limpo)
                    if (CloseEyesField != null) CloseEyesField.SetValue(_restoreFade, 1f);
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Wake] pálpebras abrindo em {TRLImmersiveCombatMedicinePlugin.ConfigWakeEyesSeconds.Value:0.#}s");
                    _restoreFade = null;
                }
                if (downed || !__state || __instance == null || !__instance.IsYourPlayer) return; // só a borda caído → de pé do jogador local
                if (PlayerGate.IsDowned(__instance)) return;                                      // o FIKA recusou o ToggleDowned(false)
                if (TraumaWakeConcussion.SuppressNext) { TraumaWakeConcussion.SuppressNext = false; return; } // desmaio desligado no F12: acorda normal
                // revive DURANTE o desmaio do ICM: o ICM ainda manda (input travado, timer rodando); a concussão vem no despertar DELE.
                // (o BlackoutTimers só sai depois, em WakeLocalPlayer — que também passa por aqui e chama a concussão logo em seguida)
                if (TraumaState.IsFainted || TraumaState.BlackoutTimers.ContainsKey(__instance.ProfileId)) return;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Wake] reanimado (revive/queda real do FIKA): concussão do despertar");
                TraumaWakeConcussion.Begin(__instance);
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Wake] ToggleDowned Postfix: {ex.Message}");
            }
        }
    }
}
