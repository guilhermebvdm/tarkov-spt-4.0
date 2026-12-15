using EFT;
using EFT.Animations;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 032 — movimento da concussão do jogador local, dirigido por UM número: ConcussionShockMeter.MoveLevel (033; já inclui o agravante do 034,
    /// a dissipação dos últimos 5 s e a combinação de fontes; analgésico/morfina NÃO o reduzem). Quatro peças independentes:
    /// (1) andar bêbado: pulsos de strafe + variação de velocidade; (2) sprint cortado; (3) tropeção (queda sem prender); (4) mãos (StaminaLevel dos braços)
    /// e (5) peso/atraso da arma (SwayFactors do MotionEffector). O mouse e a câmera nunca são alterados. Estado estático LIMPO por ResetAll (AP-01).
    /// </summary>
    internal static class ConcussionMove
    {
        private const Player.ESpeedLimit PreferredCause = (Player.ESpeedLimit)1003; // 1000/1001/1002 já usados (pernas/ciclo de queda/bot desorientado)
        private const Player.ESpeedLimit FallbackCause = (Player.ESpeedLimit)1004;  // se outro dono já usar a 1003
        private static Player.ESpeedLimit _cause = PreferredCause;

        internal static bool Active, LagActive, SprintCut; // lidos nos caminhos quentes dos patches
        internal static MotionEffector LocalMotion;         // = local.ProceduralWeaponAnimation.MotionReact
        internal static MovementContext LocalMc => _mc;     // usado pelo CanSprintPatch
        internal static float Level => _level;              // item 035: nível do cambaleio (sem comando)
        /// <summary>Item 035: escada, arma fixa, vault, BTR — o jogador não deve ser girado/derrubado nesses estados.</summary>
        internal static bool IsSuspendedFor(Player me) => me != null && me.MovementContext != null && Suspended(me);

        private static Player _me;
        private static MovementContext _mc;
        private static ProceduralWeaponAnimation _pwa;
        private static float _impactUntil; // item 035: o andar bêbado e o teto de velocidade ficam suspensos durante a reação ao impacto (+0,4 s)
        private static float _level, _poseFactor, _capNextAt, _nextRollAt, _lastLogAt, _ph1, _ph2, _fracOn, _lastCap;
        private static bool _capApplied, _handsBroken;

        internal static void Tick(float now, Player me)
        {
            ConcussionBotShock.TickAll(now); // bots em retenção são soltos mesmo com o jogador desmaiado/desligado

            if (!ConcussionMoveCfg.Enabled || !TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value || me == null || !PlayerGate.IsActive(me))
            {
                if (Active || LagActive || SprintCut || _capApplied || _me != null) ResetState();
                return;
            }
            Bind(me); // re-resolve se o Player/PWA/MovementContext mudou (nova raid, troca de PWA)

            float shock = ConcussionShockMeter.MoveLevel; // 033 (inclui o agravante do 034 e a dissipação dos últimos 5 s)
            bool suspended = Suspended(me);
            _level = suspended ? 0f : shock;
            _poseFactor = me.IsInPronePose ? 0f : Mathf.Lerp(ConcussionMoveCfg.CrouchFactor, 1f, Mathf.Clamp01(me.PoseLevel)); // ref: Player.cs:24609,24591
            if (ImpactPlayerDriver.Active) _impactUntil = now + 0.4f;
            Active = ConcussionMoveCfg.StaggerEnabled && now >= _impactUntil && _level * _poseFactor > 0.001f; // 035: sem desvio lateral durante a inércia (os passos/giro/mergulho são da reação)
            LagActive = ConcussionMoveCfg.LagEnabled && _level > 0.001f && LocalMotion != null;

            // sprint: histerese de 0,03; na borda de subida corta o sprint em curso
            bool cut = ConcussionMoveCfg.SprintCutEnabled
                       && _level >= (SprintCut ? ConcussionMoveCfg.SprintThreshold - 0.03f : ConcussionMoveCfg.SprintThreshold);
            if (cut && !SprintCut)
            {
                _mc?.EnableSprint(false);
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Movimento] sprint bloqueado (nivel={_level:0.00})");
            }
            if (!cut && SprintCut) TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Movimento] sprint liberado");
            SprintCut = cut;

            UpdateSpeedCap(now);
            TryStumble(now, me);
            if (ConcussionMoveCfg.KeyBotTest.IsDown() && GUIUtility.keyboardControl == 0) ConcussionBotShock.TestKey(me); // item 035: a mesma tecla vale para o tiro simulado (que tem precedência)
            if (_level > 0f && now - _lastLogAt >= 1f) LogSecond(now, me);
        }

        // ---- strafe digital: o comando de andar é DIGITAL (IdleStateClass.cs:92-98: Math.Sign por eixo) ⇒ pulsos de strafe no tempo ----
        // W(t) = soma de duas senoides ≤ 0,5 Hz (≤ ~1 troca de sinal por segundo); o strafe liga quando |W| ≥ θ, com θ = sin((1 − f)·π/2), f = A/0,7.
        internal static int StrafeSign(float t)
        {
            float f1 = Mathf.Lerp(0.1f, 0.5f, ConcussionMoveCfg.WaveSpeed), f2 = f1 * 0.37f;
            float w = 0.6f * Mathf.Sin(6.2831853f * f1 * t + _ph1) + 0.4f * Mathf.Sin(6.2831853f * f2 * t + _ph2);
            float A = ConcussionMoveCfg.MaxLateral * _level * _poseFactor; // máx. 0,30
            float f = Mathf.Clamp01(A / 0.7f);                              // fração do tempo com strafe (diagonal a 45° ⇒ lateral médio ≈ A)
            float theta = Mathf.Sin((1f - f) * 1.5707963f);
            bool on = f > 0f && Mathf.Abs(w) >= theta;
            _fracOn += ((on ? 1f : 0f) - _fracOn) * 0.02f;                  // média móvel para o log
            return on ? (w > 0f ? 1 : -1) : 0;
        }

        internal static float HandsStaminaCap()
            => !ConcussionMoveCfg.HandsEnabled || _handsBroken
                ? 1f
                : Mathf.Lerp(1f, 0.05f, Mathf.Clamp01(_level * ConcussionMoveCfg.HandsPercent / 100f)); // 0,05 = EnergyLowerLimit (BreathEffector.cs:83)

        internal static float LagMultiplier()
        {
            float p = ConcussionMoveCfg.LagPercent / 100f;
            // mirar: o MULTIPLICADOR adicional é igual ao do quadril (a força absoluta em ADS segue menor: o jogo já a reduz)
            if (_me != null && _me.HandsController != null && _me.HandsController.IsAiming) p *= ConcussionMoveCfg.LagAdsPercent / 100f;
            return 1f + 3f * p * _level; // LagMax = 3 (constante provisória a calibrar)
        }

        internal static bool IsLocalBreath(BreathEffector b) => _me != null && b != null && ReferenceEquals(b.Physical, _me.Physical);

        /// <summary>Escada, arma fixa, vault, BTR: o efeito é suspenso e volta depois (o EFT 0.16.x não tem estado de nado).</summary>
        private static bool Suspended(Player me)
        {
            EPlayerState st = me.CurrentStateName; // ref: Player.cs:25173
            return st == EPlayerState.ClimbOver || st == EPlayerState.ClimbUp || st == EPlayerState.VaultingFallDown || st == EPlayerState.VaultingLanding
                   || st == EPlayerState.Stationary || me.MovementContext.IsStationaryWeaponInHands
                   || me.BtrState != EPlayerBtrState.Outside || TraumaPose.IsOnLadder(me);
        }

        private static void TryStumble(float now, Player me)
        {
            if (!ConcussionMoveCfg.StumbleEnabled || _level < ConcussionMoveCfg.StumbleThreshold || now < _nextRollAt) return;
            if (ImpactPlayerDriver.Active || ImpactReaction.HitRecently(me.ProfileId, now)) return; // item 035: o mergulho depois de um tiro é o da reação (não consome o sorteio)
            _nextRollAt = now + 3f;
            if (TraumaFallCycleConsumer.IsCycleEngaged(me) || TraumaPose.HasPendingFall(me))
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Movimento] tropeção ABSORB (ciclo 004/queda pendente)");
                return;
            }
            if (now - TraumaPose.LastForcedFallAt(me) < ConcussionMoveCfg.StumbleMinInterval) return; // intervalo COMUM com as quedas das pernas
            bool roll = Random.value * 100f < ConcussionMoveCfg.StumbleChance;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Movimento] sorteio de tropeção nivel={_level:0.00} chance={ConcussionMoveCfg.StumbleChance:0}% => {(roll ? "SIM" : "não")}");
            if (!roll) return;
            if (!TraumaPose.CanForcePose(me, out string blockedBy))
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Movimento] tropeção descartado ({blockedBy})");
                return;
            }
            TraumaPose.StumbleDown(me); // prone + readback + fallback; marca a queda forçada; SEM trava, SEM motor de trauma
        }

        // teto de velocidade (variação): cap = MaxSpeed × (1 − Var × nível × pose × (0,5 + 0,5·onda2)); Remove+Add a ≤ 10 Hz e só se mudou
        private static void UpdateSpeedCap(float now)
        {
            if (_mc == null) return;
            if (now < _impactUntil) { RemoveCap(); _capNextAt = 0f; return; } // 035: o teto de velocidade do cambaleio não corta a arrancada dos passos
            if (now < _capNextAt) return;
            _capNextAt = now + 0.1f;
            float w2 = 0.5f + 0.5f * Mathf.Sin(6.2831853f * 0.35f * now + _ph2 + 1.7f);
            float reduce = ConcussionMoveCfg.MaxSpeedVar * _level * _poseFactor * (0.5f + 0.5f * w2);
            if (reduce <= 0.003f) { RemoveCap(); return; }
            if (!_capApplied && _mc.SpeedLimits.ContainsKey(_cause))
            {
                // outro dono já usa a causa: usa a de reserva (aviso único por efeito)
                if (_cause == PreferredCause && !_mc.SpeedLimits.ContainsKey(FallbackCause))
                {
                    _cause = FallbackCause;
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning("[Movimento] causa de velocidade 1003 já usada por outro dono; usando 1004.");
                }
                else if (_mc.SpeedLimits.ContainsKey(_cause)) return;
            }
            float cap = Mathf.Clamp01(1f - reduce) * _mc.MaxSpeed; // ref: MovementContext.cs:910
            if (_capApplied && Mathf.Abs(cap - _lastCap) < 0.01f * _mc.MaxSpeed) return;
            _mc.RemoveStateSpeedLimit(_cause);  // Add é no-op com causa existente (MovementContext.cs:1672-1679)
            _mc.AddStateSpeedLimit(cap, _cause); // ref: MovementContext.cs:1672 (min-composição com os outros limites)
            _lastCap = cap;
            _capApplied = true;
        }

        private static void RemoveCap()
        {
            if (_capApplied && _mc != null) _mc.RemoveStateSpeedLimit(_cause); // ref: MovementContext.cs:1790
            _capApplied = false;
        }

        /// <summary>Barato, a cada Tick: re-resolve as referências se o Player, o PWA ou o MovementContext mudou.</summary>
        private static void Bind(Player me)
        {
            if (ReferenceEquals(me, _me) && ReferenceEquals(me.ProceduralWeaponAnimation, _pwa) && ReferenceEquals(me.MovementContext, _mc)) return;
            if (_capApplied && _mc != null && !ReferenceEquals(me.MovementContext, _mc)) RemoveCap(); // o contexto velho morreu: não deixa limite para trás
            _me = me;
            _pwa = me.ProceduralWeaponAnimation;
            _mc = me.MovementContext;
            LocalMotion = _pwa != null ? _pwa.MotionReact : null;
            _ph1 = Random.value * 6.28f;
            _ph2 = Random.value * 6.28f;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Movimento] ligado ao jogador {me.ProfileId} (pwa={_pwa != null} motion={LocalMotion != null})");
        }

        internal static void HandsUnavailable(string why)
        {
            _handsBroken = true;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Movimento] balanço das mãos indisponível: {why}");
        }

        private static void LogSecond(float now, Player me)
        {
            _lastLogAt = now;
            float real = -1f, eff = -1f;
            try { real = me.Physical.HandsStamina.NormalValue; eff = me.ProceduralWeaponAnimation.Breath.StaminaLevel.Value; } catch { /* log de calibração: melhor esforço */ }
            float rotVel = LocalMotion != null ? LocalMotion.RotationVelocity.magnitude : 0f;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Movimento] nivel={_level:0.00} pose={_poseFactor:0.00} fracao-strafe={_fracOn:0.00} lateral-medio={(_fracOn * 0.71f * 100f):0}% " +
                $"teto={(_capApplied ? "sim" : "não")} sprint-cut={SprintCut} mao-real={real:0.00} mao-efetiva={eff:0.00} lag-mult={LagMultiplier():0.00} rot-vel={rotVel:0}°/s");
        }

        private static void ResetState()
        {
            Active = LagActive = SprintCut = false;
            RemoveCap();
            LocalMotion = null;
            _me = null; _mc = null; _pwa = null;
            _fracOn = 0f; _lastCap = 0f; _level = 0f;
        }

        /// <summary>Início E fim de raid (TraumaState.ResetAll) — idempotente.</summary>
        internal static void ResetAll()
        {
            ResetState();
            ConcussionBotShock.ResetAll();
            _handsBroken = false;
            _cause = PreferredCause;
            _nextRollAt = 0f;
        }
    }
}
