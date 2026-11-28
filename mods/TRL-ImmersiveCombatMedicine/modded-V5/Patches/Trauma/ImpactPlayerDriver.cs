using EFT;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 035 — reação ao impacto do JOGADOR LOCAL (Tick no Plugin.Update). v1.22.2: as ações rodam JUNTAS (não mais uma depois da outra) e o lean/câmera/giro
    /// seguem uma MOLA amortecida (passam um pouco do ponto e assentam) em vez de linha reta:
    ///   t=0       tiro: lean + câmera disparam juntos (mola), ADS desfeito;
    ///   t≈0,08 s  decisão (já com os chumbos do mesmo disparo): o mergulho começa AGORA (o animador ainda está em pé/andando — é só desse estado que o jogo aceita o
    ///             mergulho, v1.22.1 girava antes e deitava normal) e o giro roda DURANTE o mergulho; no médio o giro leva a 2 passos que começam no meio dele.
    /// Mãos do ICM/escada/etc.: só câmera e lean (_cameraOnly). O giro escreve o yaw absoluto em Player.Rotation (não depende do mouse). Mira/movimento ficam
    /// travados por MovementContext.IsAxesIgnored (mesmo flag do FIKA/BTR), com teto de tempo. Uma reação por vez.
    /// </summary>
    internal static class ImpactPlayerDriver
    {
        private const float Anticipation = 0.08f; // tempo até decidir o plano (junta os chumbos do mesmo disparo)

        private static bool _on, _decided, _cameraOnly, _allowDive;
        private static EImpactLevel _level;
        private static float _lateral, _longitudinal, _t0, _hardEnd, _lockUntil, _releaseAt;

        // mola do lean + câmera (-1..1; pode passar de ±1 com o balanço)
        private static float _k, _kv, _kTarget, _kOmega, _kZeta;
        // mola do empurrão vertical da câmera (-1 = para cima, +1 = para baixo)
        private static float _p, _pv, _pTarget;
        // arrancada dos passos (velocidade máxima que vai freando)
        private static bool _burstOn; private static float _speed0, _burstTo;

        // giro (mola no yaw absoluto)
        private static bool _turnOn;
        private static float _yaw, _yawVel, _yawTarget, _turnOmega, _turnDeg, _turnEndBy;

        // passos
        private static bool _stepsOn, _stepsPending, _stepsLocked;
        private static float _stepsStart, _stepsEnd; private static int _stepsCount; private static Vector2 _stepsVec;

        // mergulho
        private static bool _diveWanted, _diveBack, _diveStarted;
        private static float _backEnd, _diveEnd;

        private static bool _axesOwned, _inOwnCall;

        internal static Vector3 LocalPosition;   // lido pelo portão de bots
        internal static bool LocalValid;         // false até o 1º Tick com o jogador local
        internal static float RollNow, PitchNow; // lidos pelo ImpactLookPatch
        internal static bool Active => _on;
        internal static bool InOwnCall => _inOwnCall;

        // ------------------------------------------------------------------ início
        internal static bool TryBegin(Player p, EImpactLevel lvl, float lateral, float longitudinal, bool allowDive, float now, float scale, bool noMove)
        {
            if (_on) return false;                                                                                     // uma reação por vez
            string id = p.ProfileId;
            if (TraumaState.IsFainted || TraumaState.BlackoutTimers.ContainsKey(id) || PlayerGate.IsDowned(p)) return false; // desmaiado/caído não reage
            if (now - TraumaPose.LastForcedFallAt(p) < 2.5f || TraumaPose.HasPendingFall(p)) return false;            // tropeço/queda do 032 em andamento: uma por vez
            MovementContext mc = p.MovementContext;
            if (mc == null) return false;

            _cameraOnly = !ImpactSafe(p) || p.IsInPronePose || noMove;                                                           // mãos do ICM, escada, vault, BTR, já deitado: só câmera e lean
            if (p.HandsController is IFirearmHandsController fh) fh.SetAim(false);                                      // ADS desfeito ANTES de agir (decisão do usuário)

            float var = ImpactReactionCfg.Variation;
            float lf = lvl == EImpactLevel.Strong ? 1f : lvl == EImpactLevel.Medium ? 0.8f : 0.55f;
            float k = Mathf.Clamp(lateral * 1.5f * lf * scale * ImpactReactionCfg.Intensity * (1f + Random.Range(-var, var)), -1f, 1f); // scale: região (peito = menor) e tiros em sequência (cada vez menor)
            if (p.IsInPronePose) k *= 0.5f;
            _level = lvl; _lateral = lateral; _longitudinal = longitudinal; _allowDive = allowDive;
            _decided = false; _releaseAt = -1f;
            _k = 0f; _kv = 0f; _kTarget = k;
            _p = 0f; _pv = 0f;
            _pTarget = Mathf.Clamp(longitudinal * 1.4f * lf * scale * ImpactReactionCfg.Intensity * (1f + Random.Range(-var, var)), -1f, 1f); // de frente = câmera sobe; de trás (nuca) = câmera desce
            _kOmega = 6.2831853f * ImpactReactionCfg.SpringHz * (1f + Random.Range(-var, var));
            _kZeta = Mathf.Clamp(ImpactReactionCfg.SpringDamping * (1f + Random.Range(-var, var) * 0.5f), 0.1f, 1f);
            _turnOn = false; _stepsOn = false; _stepsPending = false; _stepsLocked = false; _diveWanted = false; _diveBack = false; _diveStarted = false;
            _t0 = now; _hardEnd = now + 8f;
            _on = true;
            LocalValid = true; LocalPosition = p.Position;
            return true;
        }

        /// <summary>Chumbos do mesmo disparo elevam a reação em curso, só antes da decisão do plano (primeiros ~0,08 s).</summary>
        internal static void Upgrade(EImpactLevel lvl)
        {
            if (_on && !_decided && lvl > _level) _level = lvl;
        }

        // ------------------------------------------------------------------ por quadro
        internal static void Tick(float now, Player me)
        {
            if (me != null) { LocalPosition = me.Position; LocalValid = true; }
            if (!_on) return;
            if (me == null || me.MovementContext == null || !PlayerGate.IsActive(me) || TraumaState.BlackoutTimers.ContainsKey(me.ProfileId)) { Abort(me, "estado do personagem"); return; }
            MovementContext mc = me.MovementContext;
            if (!_cameraOnly && !ImpactSafe(me)) { Abort(me, "estado de movimento"); return; }
            if (now >= _hardEnd) { Abort(me, "tempo limite"); return; }
            if (_axesOwned)
            {
                if (now >= _lockUntil) { Abort(me, "teto da trava"); return; }
                if (me.HandsController is IFirearmHandsController fh) fh.SetAim(false);                                // enquanto a trava dura, nada de ADS
            }

            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (!_decided && now - _t0 >= Anticipation) Decide(now, me, mc);
            if (_releaseAt >= 0f && now >= _releaseAt) { _kTarget = 0f; _pTarget = 0f; }                                                 // a mola volta ao reto (e balança um pouco ao assentar)

            Spring(ref _k, ref _kv, _kTarget, _kOmega, _kZeta, dt);
            Spring(ref _p, ref _pv, _pTarget, _kOmega * 0.9f, Mathf.Min(1f, _kZeta + 0.08f), dt);
            ApplyLeanAndRoll(me, mc);

            bool moveThisFrame = false;
            if (_turnOn) UpdateTurn(now, me, dt);
            if (_diveBack)
            {
                CallMove(me, new Vector2(0f, -1f)); moveThisFrame = true;                                              // corpo recua para abrir espaço (sem plano B)
                if (mc.CanProne) { CallMove(me, Vector2.zero); StartDive(now, me, mc); }
                else if (now >= _backEnd)
                {
                    _diveBack = false; _diveWanted = false;
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Impacto] sem espaço para deitar; só girou");
                }
            }
            if (_stepsPending && !_stepsOn && (!_turnOn || Mathf.Abs(_yawTarget - _yaw) <= _turnDeg * 0.55f))           // os passos começam no MEIO do giro
                BeginSteps(now, mc);
            if (_stepsOn)
            {
                if (now >= _stepsEnd)
                {
                    _stepsOn = false; EndBurst(mc);
                    if (_level == EImpactLevel.Weak && _releaseAt < 0f) _releaseAt = now;                              // fraco: lean/câmera voltam quando os passos terminam
                }
                else
                {
                    UpdateBurst(mc, now);
                    if (_stepsLocked) { CallMove(me, _stepsVec); moveThisFrame = true; }
                }                              // trava ligada: o jogo não chama Move; nós chamamos
            }
            if (_axesOwned && !moveThisFrame) CallMove(me, Vector2.zero);                                              // sem comando residual enquanto travado

            if (_decided && IsFinished(now)) End(me);
        }

        private static bool IsFinished(float now)
            => !_turnOn && !_diveBack && !_stepsOn && !_stepsPending && (!_diveWanted || (_diveStarted && now >= _diveEnd))
               && _kTarget == 0f && Mathf.Abs(_k) < 0.03f && Mathf.Abs(_kv) < 0.2f && Mathf.Abs(_p) < 0.03f && Mathf.Abs(_pv) < 0.2f;

        // ------------------------------------------------------------------ plano (uma vez, ~0,08 s depois do tiro)
        private static void Decide(float now, Player me, MovementContext mc)
        {
            _decided = true;
            bool behind = _longitudinal > 0f && Mathf.Abs(_lateral) <= 0.5f;                                           // tiro de trás (empurra para a frente)
            float var = ImpactReactionCfg.Variation;
            float turnDeg = Mathf.Clamp(ImpactReactionCfg.MaxTurnDegrees * Mathf.Abs(_lateral) * ImpactReactionCfg.Intensity * (1f + Random.Range(-var, var)), 0f, 90f);
            bool turn = !_cameraOnly && ImpactReactionCfg.TurnEnabled && _level >= EImpactLevel.Medium && !behind && turnDeg >= 10f; // giros < 10° são suprimidos
            bool dive = !_cameraOnly && _level == EImpactLevel.Strong && _allowDive && ImpactReactionCfg.DiveEnabled && (turn || behind);

            if (_cameraOnly) { _releaseAt = now + 0.1f; return; }

            // 1) mergulho PRIMEIRO: o animador ainda está em pé/andando (única origem aceita pelo mergulho)
            if (dive)
            {
                if (!TraumaPose.CanForcePose(me, out string why)) { TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Impacto] mergulho descartado ({why})"); dive = false; }
                else
                {
                    LockAxes(mc, now);
                    _diveWanted = true;
                    if (mc.CanProne) StartDive(now, me, mc);                                                           // ref: MovementContext.cs:1181
                    else { _diveBack = true; _backEnd = now + 1f; }
                }
            }

            // 2) giro junto (mola no yaw absoluto)
            if (turn)
            {
                _yaw = me.Rotation.x; _yawVel = 0f; _turnDeg = turnDeg;
                _yawTarget = _yaw + Mathf.Sign(_lateral) * turnDeg;                                                    // o corpo gira para o lado da inércia
                _turnOmega = Mathf.Clamp(ImpactReactionCfg.TurnSpeed / 18f, 8f, 40f) * (1f + Random.Range(-var, var));
                _turnEndBy = now + 1.5f;
                LockAxes(mc, now);
                _turnOn = true;
            }

            // 3) passos
            if (!dive)
            {
                _stepsCount = _level == EImpactLevel.Weak ? 0 : ImpactReactionCfg.StepsMedium;                       // fraco = só câmera e lean (decisão do usuário: uma pistola no peito não faz andar)
                if (_stepsCount > 0)
                {
                    if (turn) _stepsVec = new Vector2(0f, 1f);                                                         // depois do giro a inércia é "para a frente": freando
                    else
                    {
                        _stepsVec = new Vector2(Mathf.Abs(_lateral) > 0.35f ? Mathf.Sign(_lateral) : 0f, Mathf.Abs(_longitudinal) > 0.35f ? Mathf.Sign(_longitudinal) : 0f);
                        if (_stepsVec == Vector2.zero) _stepsVec = Mathf.Abs(_lateral) >= Mathf.Abs(_longitudinal) ? new Vector2(Mathf.Sign(_lateral == 0f ? 1f : _lateral), 0f) : new Vector2(0f, Mathf.Sign(_longitudinal));
                    }
                    _stepsLocked = _level >= EImpactLevel.Medium;
                    if (_stepsLocked) LockAxes(mc, now);
                    _stepsPending = true;                                                                              // começa já (sem giro) ou no meio do giro
                }
            }

            // lean/câmera: fraco volta quando os passos terminam; médio/forte voltam logo (a mola balança ao assentar), já retos antes do corpo deitar
            if (!(_level == EImpactLevel.Weak && _stepsPending)) _releaseAt = now + (dive ? 0.06f : 0.12f);
        }

        private static void BeginSteps(float now, MovementContext mc)
        {
            _stepsPending = false; _stepsOn = true;
            _stepsStart = now;
            _stepsEnd = now + _stepsCount * ImpactReactionCfg.LateralStepSeconds;
            float pct = ImpactReactionCfg.StepBurstPercent / 100f * (_level == EImpactLevel.Weak ? 0.4f : 1f);
            if (pct > 0.01f)                                                                                           // arrancada: começa rápido e vai freando (segurar a inércia)
            {
                _speed0 = mc.CharacterMovementSpeed;
                _burstTo = Mathf.Lerp(_speed0, mc.MaxSpeed, pct);                                                      // ref: MovementContext.cs:910 (MaxSpeed), :2373 (SetCharacterMovementSpeed)
                _burstOn = true;
            }
        }

        private static void UpdateBurst(MovementContext mc, float now)
        {
            if (!_burstOn) return;
            float u = Mathf.Clamp01((now - _stepsStart) / Mathf.Max(0.05f, _stepsEnd - _stepsStart));
            mc.SetCharacterMovementSpeed(Mathf.Lerp(_burstTo, _speed0, u * u));                                        // desacelera (ease-in): a maior parte da força no começo
        }

        private static void EndBurst(MovementContext mc)
        {
            if (!_burstOn) return;
            _burstOn = false;
            if (mc != null) mc.SetCharacterMovementSpeed(_speed0);                                                     // devolve a velocidade que o jogador tinha
        }

        private static void StartDive(float now, Player me, MovementContext mc)
        {
            _diveBack = false;
            TraumaPose.NoteForcedFall(me);
            mc.IsInPronePose = true;
            if (mc.IsInPronePose) { TraumaPose.PlayDive(me, "impacto"); TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Impacto] mergulho"); }
            else TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Impacto] mergulho recusado pelo jogo (CanProne)");
            if (ImpactReactionCfg.LeanEnabled) mc.SetTilt(0f);                                                         // deitado não há lean
            _diveStarted = true; _diveEnd = now + 1.0f;                                                                // mantém a trava até o fim da animação de mergulho
        }

        private static void UpdateTurn(float now, Player me, float dt)
        {
            Spring(ref _yaw, ref _yawVel, _yawTarget, _turnOmega, 0.7f, dt);                                           // mola no yaw: acelera, freia e assenta com leve sobra
            me.Rotation = new Vector2(_yaw, me.Rotation.y);                                                            // ref: Player.cs:24595 — yaw absoluto, independe do mouse
            if ((Mathf.Abs(_yawTarget - _yaw) < 1f && Mathf.Abs(_yawVel) < 25f) || now >= _turnEndBy)
            {
                me.Rotation = new Vector2(_yawTarget, me.Rotation.y);
                _turnOn = false;
            }
        }

        // ------------------------------------------------------------------ peças
        /// <summary>Mola amortecida (ω = frequência angular, ζ = amortecimento): passos pequenos para ficar estável mesmo com quadro lento.</summary>
        private static void Spring(ref float x, ref float v, float target, float omega, float zeta, float dt)
        {
            if (dt <= 0f) return;
            int n = Mathf.Clamp(Mathf.CeilToInt(dt / 0.008f), 1, 8);
            float h = dt / n;
            for (int i = 0; i < n; i++)
            {
                float a = omega * omega * (target - x) - 2f * zeta * omega * v;
                v += a * h;
                x += v * h;
            }
        }

        private static void ApplyLeanAndRoll(Player me, MovementContext mc)
        {
            PitchNow = ImpactReactionCfg.CameraEnabled ? _p * ImpactReactionCfg.CameraPitchDegrees * (ImpactReactionCfg.CameraPitchFlip ? -1f : 1f) : 0f;
            RollNow = ImpactReactionCfg.CameraEnabled ? _k * ImpactReactionCfg.CameraTiltDegrees * (ImpactReactionCfg.CameraFlip ? 1f : -1f) : 0f;
            if (!ImpactReactionCfg.LeanEnabled || me.IsInPronePose) return;
            float tilt = Mathf.Clamp(_k * 5f, -5f, 5f);                                                                // MovementContext.Tilt é -5..5 (MovementContext.cs:2352)
            mc.SetTilt(tilt);                                                                                          // alvo (+ = direita: MovementState.cs:261)
            mc.SmoothedTilt = tilt;                                                                                    // suavizado escrito por nós (a mola já suaviza) — MovementContext.cs:826
        }

        private static void LockAxes(MovementContext mc, float now)
        {
            if (_axesOwned) return;
            mc.IsAxesIgnored = true;                                                                                   // ref: Class1728.cs:42 (pula Move/Rotate/SlowLean)
            _axesOwned = true;
            _lockUntil = now + ImpactReactionCfg.AimLockMaxSeconds;
        }

        private static void CallMove(Player me, Vector2 v)
        {
            _inOwnCall = true;
            try { me.Move(v); }                                                                                        // ref: Player.cs:25756 — AP-07: o Prefix do 032 sai com InOwnCall
            finally { _inOwnCall = false; }
        }

        /// <summary>Passos laterais do nível fraco: soma ao comando do jogador (chamado pelo Prefix de Player.Move).</summary>
        internal static bool WantsStep(out Vector2 v)
        {
            if (_on && _stepsOn && !_stepsLocked && Time.time < _stepsEnd) { v = _stepsVec; return true; }
            v = Vector2.zero; return false;
        }

        private static bool ImpactSafe(Player p)
            => !TraumaPose.IsOnLadder(p) && !ConcussionMove.IsSuspendedFor(p) && !HealSequenceActive(p);

        /// <summary>Cura própria/de aliado (UsingMeds — o BandAidController também liga no médico) ou sem arma nas mãos (item/cirurgia): sem giro, passos nem mergulho (PA-01-09).</summary>
        private static bool HealSequenceActive(Player p)
            => p.MovementContext.PhysicalConditionIs(EPhysicalCondition.UsingMeds) || Medical.MedicHealPatch.IsRedirectingHeal || !(p.HandsController is IFirearmHandsController);

        // ------------------------------------------------------------------ fim
        private static void End(Player me)
        {
            if (me != null && me.MovementContext != null)
            {
                MovementContext mc = me.MovementContext;
                EndBurst(mc);
                if (_axesOwned) CallMove(me, Vector2.zero);
                if (ImpactReactionCfg.LeanEnabled && !me.IsInPronePose) mc.SetTilt(0f);                                // o suavizador do jogo termina a volta
                ReleaseAxes(me, mc);
            }
            ClearState();
        }

        private static void Abort(Player me, string why)
        {
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Impacto] reação do jogador encerrada ({why})");
            End(me);
        }

        private static void ReleaseAxes(Player me, MovementContext mc)
        {
            if (!_axesOwned) return;
            _axesOwned = false;
            if (!TraumaState.IsFainted && !PlayerGate.IsDowned(me)) mc.IsAxesIgnored = false;                         // o FIKA também usa o flag (caído)
        }

        private static void ClearState()
        {
            _on = false; _decided = false; RollNow = 0f; PitchNow = 0f; _p = _pv = _pTarget = 0f; _burstOn = false; _k = _kv = _kTarget = 0f; _turnOn = false; _stepsOn = false; _stepsPending = false; _stepsLocked = false;
            _diveWanted = false; _diveBack = false; _diveStarted = false;
        }

        /// <summary>Início E fim de raid — idempotente (AP-01). Não toca no jogador (pode já estar destruído).</summary>
        internal static void ResetAll()
        {
            ClearState();
            _axesOwned = false; _cameraOnly = false; _inOwnCall = false;
            LocalPosition = Vector3.zero; LocalValid = false;
        }
    }
}
