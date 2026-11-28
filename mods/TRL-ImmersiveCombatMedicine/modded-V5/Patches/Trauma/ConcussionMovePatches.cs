using System;
using System.Reflection;
using EFT;
using EFT.Animations;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 032 — desvio lateral do jogador local. Player.Move é virtual e NENHUMA subclasse de Player o sobrescreve (os overrides achados são de classes
    /// de estado de movimento e do FIKA ObservedIdleStateClass/ObservedMountedState): patch na base + IsYourPlayer (AP-02/AP-03). O comando é DIGITAL
    /// (IdleStateClass.cs:92-98: Math.Sign por eixo; y = frente, x = lateral): o desvio é feito por PULSOS de strafe no tempo, nunca por fração; sem
    /// comando de andar, sem movimento; o giro do mouse (Rotate) nunca é tocado.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.Move))] // ref: Player.cs:25756
    internal static class ConcussionMovePatch
    {
        [HarmonyPrefix]
        static void Prefix(Player __instance, ref Vector2 direction)
        {
            if (!__instance.IsYourPlayer || ImpactPlayerDriver.InOwnCall) return;           // item 035/AP-07: as chamadas próprias do driver não entram aqui
            if (ImpactPlayerDriver.WantsStep(out Vector2 step))                              // item 035: passos do nível fraco somam ao comando do jogador
            {
                direction.x = Mathf.Clamp(direction.x + step.x, -1f, 1f);
                direction.y = Mathf.Clamp(direction.y + step.y, -1f, 1f);
                return;
            }
            if (!ConcussionMove.Active) return;
            bool idle = direction.sqrMagnitude < 0.0001f;
            if (idle && (!ConcussionMoveCfg.StaggerWithoutInput || ConcussionMove.Level < ConcussionMoveCfg.StaggerIdleMinLevel)) return; // sem comando: só se a opção estiver ligada e o choque for alto
            int s = ConcussionMove.StrafeSign(Time.time); // -1 / 0 / +1
            if (s != 0) direction.x = Mathf.Clamp(direction.x + s, -1f, 1f);
        }
    }

    /// <summary>
    /// Item 032 — balanço das mãos: embrulha a função de BreathEffector.StaminaLevel (a "stamina dos braços" que o jogo usa para o balanço) com
    /// Min(original, cap); NÃO toca a stamina real. O campo da função (GClass848<float>.Func_0, nome ofuscado) é resolvido por TIPO (Func<float>) uma só vez.
    /// O dono do Breath é checado na LEITURA (Breath.Physical é atribuído depois do Initialize — Player.cs:26669).
    /// </summary>
    [HarmonyPatch(typeof(BreathEffector), nameof(BreathEffector.Initialize))] // ref: BreathEffector.cs:133
    internal static class ConcussionHandsPatch
    {
        private static FieldInfo _funcField;

        [HarmonyPostfix]
        static void Postfix(BreathEffector __instance)
        {
            try
            {
                object lvl = __instance.StaminaLevel; // campo público (BreathEffector.cs:126)
                if (lvl == null) return;
                if (_funcField == null) _funcField = FindFuncField(lvl.GetType());
                if (_funcField == null) { ConcussionMove.HandsUnavailable("campo Func<float> do StaminaLevel não resolvido"); return; }
                var orig = _funcField.GetValue(lvl) as Func<float>;
                if (orig == null) return;
                BreathEffector breath = __instance;
                _funcField.SetValue(lvl, (Func<float>)(() =>
                {
                    float v = orig();
                    return ConcussionMove.IsLocalBreath(breath) ? Mathf.Min(v, ConcussionMove.HandsStaminaCap()) : v; // pior dos dois
                }));
            }
            catch (Exception ex)
            {
                ConcussionMove.HandsUnavailable(ex.Message);
            }
        }

        private static FieldInfo FindFuncField(Type t)
        {
            foreach (FieldInfo f in AccessTools.GetDeclaredFields(t)) if (f.FieldType == typeof(Func<float>)) return f;
            return null;
        }
    }

    /// <summary>
    /// Item 032 — peso/atraso da arma. O MotionEffector (ProceduralWeaponAnimation.MotionReact) é a inércia VANILLA: mede a velocidade de giro da câmera e
    /// a transforma em balanço da arma/mãos, na força de SwayFactors. Multiplicamos SwayFactors só durante o Process e RESTAURAMOS no Finalizer: não
    /// acumula, não briga com o UpdateSwayFactors do jogo, e a câmera/mouse não mudam (o caminho da arma já é separado da câmera).
    /// </summary>
    [HarmonyPatch(typeof(MotionEffector), nameof(MotionEffector.Process))] // ref: MotionEffector.cs:147
    internal static class ConcussionLagPatch
    {
        private static Vector3 _saved;
        private static bool _applied;

        [HarmonyPrefix]
        static void Prefix(MotionEffector __instance)
        {
            _applied = false;
            if (!ConcussionMove.LagActive || !ReferenceEquals(__instance, ConcussionMove.LocalMotion)) return; // só o MotionReact do jogador local
            _saved = __instance.SwayFactors;
            __instance.SwayFactors = _saved * ConcussionMove.LagMultiplier(); // 1 + LagMax × % × nível (× ADS%)
            _applied = true;
        }

        [HarmonyFinalizer]
        static void Finalizer(MotionEffector __instance) // sempre restaura (AP-07/08), mesmo com exceção
        {
            if (_applied) { __instance.SwayFactors = _saved; _applied = false; }
        }
    }
}
