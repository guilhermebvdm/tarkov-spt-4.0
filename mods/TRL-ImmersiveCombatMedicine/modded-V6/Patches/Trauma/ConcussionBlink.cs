using System;
using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Piscada no INÍCIO da concussão (o susto / a pancada), usando as PÁLPEBRAS que o jogo já tem — o DeathFade da câmera, o mesmo que o FIKA liga ao
    /// cair. Nada novo é desenhado: o ICM só encurta, por um instante, os tempos do DeathFade (_closeEyesDelay 1,8 s → 0; _closeEyesTime 0,1 s → "Blink
    /// Close Seconds"; _disableTime 0,001 s → "Blink Open Seconds"), chama EnableEffect(), segura um instante e chama DisableEffect(); depois devolve os
    /// valores originais. Quando as pálpebras abrem a concussão visual (030) já está por baixo (a fonte é adotada ANTES da piscada).
    /// Só impactos (acústica, golpe, queda e a tecla de teste); nunca flashbang (o jogo já faz o branco), despertar, recaída, pulso ou estimulante.
    /// Pausa mínima de 3 s entre piscadas (sem strobe). Cede ao desmaio: se o FIKA vai derrubar o jogador, a piscada é abortada ANTES dele ligar o
    /// DeathFade. Local, sem rede. Estado LIMPO por ResetAll (AP-01).
    /// </summary>
    internal static class ConcussionBlink
    {
        private static readonly FieldInfo FDelay = AccessTools.Field(typeof(DeathFade), "_closeEyesDelay");   // ref: DeathFade.cs:18
        private static readonly FieldInfo FClose = AccessTools.Field(typeof(DeathFade), "_closeEyesTime");    // ref: DeathFade.cs:15
        private static readonly FieldInfo FDisable = AccessTools.Field(typeof(DeathFade), "_disableTime");    // ref: DeathFade.cs:21
        private static readonly FieldInfo FValue = AccessTools.Field(typeof(DeathFade), "_closeEyesValue");   // ref: DeathFade.cs:36

        private const float HoldSeconds = 0.03f;  // fechado por um instante (o bastante para o susto ser visto)
        private const float Cooldown = 3f;

        private enum Phase { Idle, Closing, Opening }
        private static Phase _phase;
        private static DeathFade _df;
        private static float _origDelay, _origClose, _origDisable;
        private static bool _held; // segura o DeathFade ligado (DeathFadeHost)
        private static float _switchAt, _endAt, _lastBlinkAt = -999f;

        internal static bool Active => _phase != Phase.Idle;

        /// <summary>Impacto com força suficiente (flashbang, despertar, recaída, pulso e estimulante nunca piscam).</summary>
        internal static bool Wants(EShockKind kind, float peak)
        {
            if (!ConcussionMaster.On || !TRLImmersiveCombatMedicinePlugin.ConfigBlinkEnabled.Value || !TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value) return false;
            if (kind != EShockKind.Acoustic && kind != EShockKind.Impact && kind != EShockKind.Fall && kind != EShockKind.Test) return false;
            return peak >= TRLImmersiveCombatMedicinePlugin.ConfigBlinkMinStrength.Value;
        }

        internal static void Begin()
        {
            if (_phase != Phase.Idle || FDelay == null || FClose == null || FDisable == null) return;
            float now = Time.time;
            if (now - _lastBlinkAt < Cooldown) return;
            try
            {
                Player me = Singleton<GameWorld>.Instance != null ? Singleton<GameWorld>.Instance.MainPlayer : null;
                if (me == null || !PlayerGate.IsActive(me) || ConcussionShockMeter.FaintLeadActive || TraumaState.DownedPendingAt >= 0f) return;
                Camera cam = CameraClass.Instance != null ? CameraClass.Instance.Camera : null;
                DeathFade df = cam != null ? cam.GetComponent<DeathFade>() : null;
                if (df == null) return;

                float close = TRLImmersiveCombatMedicinePlugin.ConfigBlinkCloseSeconds.Value;
                _df = df;
                _origDelay = (float)FDelay.GetValue(df);
                _origClose = (float)FClose.GetValue(df);
                FDelay.SetValue(df, 0f);      // fecha já (o jogo espera 1,8 s no desmaio)
                FClose.SetValue(df, close);   // tempo de fechar
                DeathFadeHost.Acquire(df);
                _held = true;
                df.EnableEffect();            // copia _closeEyesTime na chamada
                FClose.SetValue(df, _origClose);
                _phase = Phase.Closing;
                _switchAt = now + close + HoldSeconds;
                _lastBlinkAt = now;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Piscada] pálpebras fecham em {close:0.##}s e abrem em {TRLImmersiveCombatMedicinePlugin.ConfigBlinkOpenSeconds.Value:0.##}s");
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Piscada] {ex.Message}");
                Abort("erro", clear: true);
            }
        }

        /// <summary>Todo quadro (Plugin.Update). Fora da piscada: uma comparação.</summary>
        internal static void Tick(float now)
        {
            if (_phase == Phase.Idle) return;
            if (_df == null) { _phase = Phase.Idle; return; } // câmera destruída
            try
            {
                if (_phase == Phase.Closing && now >= _switchAt)
                {
                    float open = TRLImmersiveCombatMedicinePlugin.ConfigBlinkOpenSeconds.Value;
                    _origDisable = (float)FDisable.GetValue(_df);
                    FDisable.SetValue(_df, open);   // tempo de abrir (copiado na chamada)
                    _df.DisableEffect();
                    FDisable.SetValue(_df, _origDisable);
                    FDelay.SetValue(_df, _origDelay);
                    if (FValue != null) FValue.SetValue(_df, 1f); // o DisableEffect zerou neste quadro: segura fechado até o Update do jogo recalcular (sem quadro limpo)
                    _phase = Phase.Opening;
                    _endAt = now + open + 0.15f;
                }
                else if (_phase == Phase.Opening && now >= _endAt)
                {
                    if (_held) { _held = false; DeathFadeHost.Release(_df); }
                    _phase = Phase.Idle;
                    _df = null;
                }
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Piscada] {ex.Message}");
                Abort("erro", clear: true);
            }
        }

        /// <summary>Devolve tudo ao jogo. clear=true limpa as pálpebras na hora; false (desmaio chegando) deixa o FIKA assumir o DeathFade.</summary>
        internal static void Abort(string why, bool clear)
        {
            if (_phase == Phase.Idle) return;
            DeathFade df = _df;
            _phase = Phase.Idle;
            _df = null;
            try
            {
                if (df == null) return;
                if (FDelay != null) FDelay.SetValue(df, _origDelay);
                if (FClose != null) FClose.SetValue(df, _origClose);
                if (clear) df.DisableEffect(); // com o _disableTime original (0,001 s): abre na hora
                if (_held) { _held = false; DeathFadeHost.Release(df); }
            }
            catch { /* câmera destruída */ }
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Piscada] abortada ({why})");
        }

        /// <summary>Início E fim de raid (TraumaState.ResetAll) — idempotente.</summary>
        internal static void ResetAll()
        {
            Abort("reset", clear: true);
            _lastBlinkAt = -999f;
        }
    }
}
