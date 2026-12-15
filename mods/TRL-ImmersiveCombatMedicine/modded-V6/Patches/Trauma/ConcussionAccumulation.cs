using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 034 — acúmulo de concussões (jogador local). Conta quantas concussões relevantes (intensidade-base ≥ 0,3) o jogador sofreu desde a última
    /// RECUPERAÇÃO (1..3, nunca passa de 3); a 2ª e a 3ª saem mais longas e mais fortes (multiplicadores do F12) e a 3ª pode causar um APAGÃO (desmaio).
    /// Chamado pelo Adopt do medidor (033) com o efeito nativo já em Started, então AddWorkTime estende de verdade o ícone. Estado LIMPO por ResetAll.
    /// </summary>
    internal static class ConcussionAccumulation
    {
        internal static int Count { get; private set; } // 0..3
        private static float _lastCountedAt = -999f, _recoveryAt = -1f;

        internal static void OnNewSource(EShockKind kind, ref float peak, ref float duration)
        {
            if (!ConcussionEffortCfg.AccumEnabled) return; // neutro: toda concussão vale como a 1ª
            if (kind == EShockKind.Wake) return;           // despertar: ×1 e não conta
            float now = Time.time;
            bool newlyCounted = false;
            bool counts = peak >= 0.3f && (kind != EShockKind.Relapse || ConcussionEffortCfg.RelapseCounts);
            if (counts && (Count == 0 || now - _lastCountedAt > ConcussionEffortCfg.AccumWindow))
            {
                Count = Mathf.Min(3, Count + 1);
                _lastCountedAt = now;
                newlyCounted = true;
            }
            if (Count < 2) return;
            bool third = Count >= 3;
            peak = Mathf.Min(1f, peak * (third ? ConcussionEffortCfg.IntensityMul3 : ConcussionEffortCfg.IntensityMul2));
            duration *= third ? ConcussionEffortCfg.DurationMul3 : ConcussionEffortCfg.DurationMul2;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Acumulo] concussão nº{Count} tipo={kind} multiplicadores: duração×{(third ? ConcussionEffortCfg.DurationMul3 : ConcussionEffortCfg.DurationMul2):0.##} intensidade×{(third ? ConcussionEffortCfg.IntensityMul3 : ConcussionEffortCfg.IntensityMul2):0.##}");

            // apagão: sorteio ÚNICO por concussão contada (somente na que acabou de virar a 3ª)
            if (newlyCounted && Count == 3 && kind != EShockKind.Flash && ConcussionEffortCfg.BlackoutThirdEnabled && peak >= ConcussionEffortCfg.BlackoutMinIntensity) // flashbang nunca causa apagão
            {
                bool hit = Random.value * 100f < ConcussionEffortCfg.BlackoutChance;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                    $"[Acumulo] 3ª concussão: sorteio de apagão {(hit ? "ACERTOU" : "errou")} (chance {ConcussionEffortCfg.BlackoutChance:0}%)");
                if (hit) ConcussionEffort.PendingBlackout = true; // executado no Tick (guardas de desmaiado/caído/proteção)
            }
        }

        // timer de recuperação PRÓPRIO — zera o contador mesmo se a sub-concussão não existir (desmaio, pico < 0,3, opção desligada)
        internal static void ArmRecovery(float now) { _recoveryAt = Count > 0 ? now + SubSeconds() : -1f; }
        internal static void CancelRecovery() { _recoveryAt = -1f; }

        internal static void Tick(float now)
        {
            if (_recoveryAt < 0f || now < _recoveryAt) return;
            _recoveryAt = -1f;
            Count = 0;
            _lastCountedAt = -999f;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Acumulo] recuperado: contador zerado");
            ConcussionEffort.OnRecoveredByTimer();
        }

        internal static float SubSeconds()
            => !ConcussionEffortCfg.AccumEnabled || Count <= 1 ? ConcussionEffortCfg.SubSeconds
             : (Count == 2 ? ConcussionEffortCfg.SubSeconds2 : ConcussionEffortCfg.SubSeconds3);

        internal static float EffortMultiplier()
            => !ConcussionEffortCfg.AccumEnabled || Count <= 1 ? 1f
             : (Count == 2 ? ConcussionEffortCfg.EffortMul2 : ConcussionEffortCfg.EffortMul3);

        internal static void Recovered() { Count = 0; _lastCountedAt = -999f; _recoveryAt = -1f; }
        internal static void ResetAll() { Count = 0; _lastCountedAt = -999f; _recoveryAt = -1f; }
    }
}
