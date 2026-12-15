using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Mergulho (jogar-se no chão) pelo CAMINHO NATURAL do controlador de animação — ideia do usuário: "enganar o jogo dizendo que está em sprint".
    /// O Animator.Play direto não pega (v1.20.0–1.20.3: o estado nunca mudava). No controlador (player_anim_controller) o mergulho só nasce assim:
    ///   Idle_Aim --(Sprint=true, Inert=true; 0,133 s)--> Sprint --(Prone=true, Direct_Y>0,5; 0,12 s)--> Run0_Prone.
    /// Então, por ~0,3 s, o ICM escreve esses parâmetros no animador do corpo ANTES de cada avaliação (Prefix no Update(dt) do animador):
    /// fase 1 = Sprint/Inert/Direct_Y ligados e Prone desligado (o animador vai ao estado Sprint); fase 2 (já em Sprint) = Prone ligado (dispara o mergulho).
    /// Ao fim (sucesso, tempo, ou personagem não mais deitado) os parâmetros voltam ao valor real (Prone = IsInPronePose). Só o animador do CORPO é
    /// tocado; a lógica de movimento, o sprint real e as mãos não mudam. Melhor esforço: qualquer falha restaura e deixa o jogo deitar normal.
    /// </summary>
    internal static class DiveSprintFake
    {
        private const int StateSprint = -244792566; // Base Layer.StateMachine_Sprint.Sprint (m_FullPathID do controlador)
        private const int StateDive = 276301003;    // Base Layer.Transition_Prone.Run0_Prone
        private const int StateIdleAim = -1527041989; // Base Layer.Stand.Idle_Aim  -> Sprint (Sprint=true, Inert=true)
        private const int StateMove = 886311417;       // Base Layer.StateMachine_Move.MOVE -> Sprint (Sprint=true, FootStep, Level>0,7)
        private const float MaxSeconds = 0.6f;

        private static readonly int PSprint = Animator.StringToHash("Sprint");
        private static readonly int PProne = Animator.StringToHash("Prone");
        private static readonly int PInert = Animator.StringToHash("Inert");
        private static readonly int PDirectY = Animator.StringToHash("Direct_Y");

        private static bool _active, _hooked, _paramsChecked, _paramsOk;
        private static Animator _ua;
        private static object _animObj;
        private static Player _p;
        private static string _why;
        private static float _start;
        private static int _prefixCalls, _lastState;
        private static bool _sSprint, _sInert;
        private static float _sDirY;
        private static bool _reachedSprint;

        internal static bool Active => _active;

        /// <summary>Liga o truque para este personagem. Uma vez por vez; ignora se já há um em curso.</summary>
        internal static void Begin(Player p, object animObj, Animator ua, string why)
        {
            if (_active || p == null || ua == null || animObj == null) return;
            if (!CheckParams(ua)) return;
            // só de pé parado/andando o controlador chega ao Sprint; de agachado/deitado/escada/pulo o jogo deita normal (nada é atrasado)
            int st0 = ua.GetCurrentAnimatorStateInfo(0).fullPathHash;
            if (st0 != StateIdleAim && st0 != StateMove)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Mergulho] {why}: estado inicial {st0} não leva ao sprint; deita normal");
                return;
            }
            Hook(animObj.GetType());
            _p = p; _animObj = animObj; _ua = ua; _why = why;
            _sSprint = ua.GetBool(PSprint); _sInert = ua.GetBool(PInert); _sDirY = ua.GetFloat(PDirectY);
            _start = Time.time;
            _prefixCalls = 0;
            _lastState = ua.GetCurrentAnimatorStateInfo(0).fullPathHash;
            _reachedSprint = false;
            _active = true;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Mergulho] {why}: sprint falso ligado (estado inicial={_lastState}; originais Sprint={_sSprint} Inert={_sInert} Direct_Y={_sDirY:0.00})");
            Apply(); // já escreve nesta chamada (se o Update do animador ainda não rodar neste quadro)
        }

        private static bool CheckParams(Animator ua)
        {
            if (_paramsChecked) return _paramsOk;
            _paramsChecked = true;
            bool s = false, pr = false, i = false, d = false;
            foreach (AnimatorControllerParameter ap in ua.parameters)
            {
                if (ap.nameHash == PSprint) s = true;
                else if (ap.nameHash == PProne) pr = true;
                else if (ap.nameHash == PInert) i = true;
                else if (ap.nameHash == PDirectY) d = true;
            }
            _paramsOk = s && pr && i && d;
            if (!_paramsOk)
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Mergulho] parâmetros do animador ausentes (Sprint={s} Prone={pr} Inert={i} Direct_Y={d}); mergulho indisponível");
            return _paramsOk;
        }

        private static void Hook(Type animatorType)
        {
            if (_hooked) return;
            _hooked = true;
            try
            {
                MethodInfo m = AccessTools.Method(animatorType, "Update", new[] { typeof(float) }); // ref: GClass1446.cs:474 (virtual; o override mais derivado)
                if (m == null) { TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning("[Mergulho] Update(float) do animador não encontrado; só o quadro do plugin escreve os parâmetros"); return; }
                var h = new Harmony("com.trl.immersivecombatmedicine.divefake");
                h.Patch(m, prefix: new HarmonyMethod(typeof(DiveSprintFake), nameof(UpdatePrefix)));
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Mergulho] gancho no Update do animador: {m.DeclaringType?.Name}");
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Mergulho] gancho do Update falhou: {ex.Message}");
            }
        }

        /// <summary>Roda ANTES de cada avaliação do animador (o jogo já escreveu os parâmetros deste quadro). Custo quando inativo: um bool.</summary>
        static void UpdatePrefix(object __instance)
        {
            if (!_active || !ReferenceEquals(__instance, _animObj)) return;
            _prefixCalls++;
            Apply();
        }

        /// <summary>Todo quadro (Plugin.Update): garante o fim por tempo mesmo se o Update do animador não for chamado.</summary>
        internal static void Tick() { if (_active) Apply(); }

        private static void Apply()
        {
            try
            {
                if (_ua == null || _p == null || _p.MovementContext == null) { End("animador/jogador sumiu"); return; }
                float t = Time.time - _start;
                int st = _ua.GetCurrentAnimatorStateInfo(0).fullPathHash;
                if (st != _lastState)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Mergulho] +{t * 1000f:0} ms estado {_lastState} -> {st}{(st == StateSprint ? " (SPRINT)" : st == StateDive ? " (MERGULHO)" : "")}");
                    _lastState = st;
                }
                if (st == StateDive) { End("ENTROU no mergulho"); return; }
                if (!_p.MovementContext.IsInPronePose) { End("o personagem não está mais deitado"); return; }
                if (t > MaxSeconds) { End(_reachedSprint ? "tempo esgotado depois do sprint" : "tempo esgotado sem chegar ao sprint"); return; }
                if (st == StateSprint) _reachedSprint = true;

                _ua.SetBool(PSprint, true);
                _ua.SetBool(PInert, true);
                _ua.SetFloat(PDirectY, 1f);
                _ua.SetBool(PProne, _reachedSprint); // fase 1: desligado (vai ao Sprint); fase 2: ligado (Sprint -> Run0_Prone)
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Mergulho] sprint falso: {ex.Message}");
                End("erro");
            }
        }

        private static void End(string reason)
        {
            if (!_active) return;
            _active = false;
            try
            {
                if (_ua != null)
                {
                    _ua.SetBool(PSprint, _sSprint);
                    _ua.SetBool(PInert, _sInert);
                    _ua.SetFloat(PDirectY, _sDirY);
                    _ua.SetBool(PProne, _p != null && _p.MovementContext != null && _p.MovementContext.IsInPronePose); // o valor REAL
                }
            }
            catch { /* animador destruído */ }
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Mergulho] sprint falso encerrado: {reason} ({(Time.time - _start) * 1000f:0} ms, Update do animador chamado {_prefixCalls}x, {_why})");
            _ua = null; _animObj = null; _p = null;
        }

        /// <summary>Fim de raid / reset: solta tudo.</summary>
        internal static void ResetAll() { if (_active) End("reset"); }
    }
}
