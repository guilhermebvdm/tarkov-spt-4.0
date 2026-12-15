using Comfort.Common;
using EFT;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 027 (parte da concussão ao acordar) — ao acordar do desmaio do ICM o jogador recebe UMA concussão do tipo Wake, que entra no medidor de
    /// choque (visão e som do ICM). Aplicada DEPOIS do ToggleDowned(false) (aí IsAlive/DamageCoeff já voltaram — o DoContusion ignora em silêncio antes
    /// disso) e confirmada pelo MEDIDOR (fonte Wake ou ticket pendente): no máximo 3 tentativas, só se não houver fonte/ticket Wake (nunca empilha).
    /// Estado estático LIMPO por ResetAll (AP-01).
    /// </summary>
    internal static class TraumaWakeConcussion
    {
        private const float Strength = 0.75f; // pico da concussão ao acordar (provisório)
        private static bool _pending;
        private static int _attempts;
        private static float _nextAttemptAt;

        internal static bool HasPending => _pending;

        /// <summary>Despertar forçado por desligar o desmaio no F12: acorda normal, sem concussão (consumido pelo Postfix de ToggleDowned).</summary>
        internal static bool SuppressNext;

        /// <summary>Fim do desmaio (WakeLocalPlayer), com o jogador já consciente.</summary>
        internal static void Begin(Player me)
        {
            if (!ConcussionMaster.On || !TRLImmersiveCombatMedicinePlugin.ConfigWakeConcussionEnabled.Value || me == null) return;
            // idempotente: o despertar do desmaio passa pelo WakeLocalPlayer E pelo Postfix de ToggleDowned (mesma chamada) — nunca duas concussões
            if (_pending || ConcussionShockMeter.HasKind(EShockKind.Wake) || ConcussionShockMeter.HasPendingTicket(EShockKind.Wake)) return;
            _pending = true;
            _attempts = 0;
            _nextAttemptAt = 0f;
            TryApply(me);
        }

        /// <summary>Todo quadro (Plugin.Update, antes do medidor): confirma pelo medidor ou tenta de novo (máx. 3).</summary>
        internal static void Tick(float now)
        {
            if (!_pending) return;
            Player me = Singleton<GameWorld>.Instance?.MainPlayer;
            if (me == null) { _pending = false; return; }
            if (ConcussionShockMeter.HasKind(EShockKind.Wake)) { _pending = false; TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Wake] concussão confirmada"); return; }
            if (ConcussionShockMeter.HasPendingTicket(EShockKind.Wake)) return;
            if (now < _nextAttemptAt) return;
            if (_attempts >= 3)
            {
                _pending = false;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogError("[Wake] concussão NÃO confirmada após 3 tentativas");
                return;
            }
            TryApply(me);
        }

        private static void TryApply(Player me)
        {
            var ahc = me.ActiveHealthController; // ref: Player.cs:25291
            if (ahc == null) return;
            float seconds = TRLImmersiveCombatMedicinePlugin.ConfigWakeConcussionSeconds.Value;
            ConcussionTriggers.ApplyNative(ahc, seconds, Strength, EShockKind.Wake); // UMA chamada; o medidor adota ~0,1 s depois (Wake: ×1, não conta no acúmulo)
            _attempts++;
            _nextAttemptAt = Time.time + 0.25f;
            if (_attempts == 1) TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Wake] concussão aplicada dur={seconds:0.#}s força={Strength:0.00}");
        }

        internal static void ResetAll() { _pending = false; _attempts = 0; _nextAttemptAt = 0f; SuppressNext = false; }
    }
}
