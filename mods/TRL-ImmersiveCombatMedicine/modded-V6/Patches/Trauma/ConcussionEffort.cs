using EFT;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 034 — esforço, agravante e sub-concussão do jogador local, por cima do medidor de choque (033).
    /// Barra de esforço (giro comandado acima da tolerância, sprint, pulo) → AGRAVANTE durante a concussão (acréscimo de choque + aviso + desmaio por
    /// esforço) e SUB-CONCUSSÃO depois (pulsos leves e esporádicos de visão dupla; esforço aumenta a frequência até a RECAÍDA). O giro da câmera nunca
    /// é alterado: só medido. Estado estático LIMPO por ResetAll (AP-01); tudo local (nenhum pacote).
    /// </summary>
    internal static class ConcussionEffort
    {
        // saídas (lidas por 030/031/032 e pelo medidor do 033)
        internal static float Extra, WarnLevel, PulseLevel, VertigoLevel; // VertigoLevel: tontura enquanto a barra sobe (1.24.6)
        internal static float NextPulseAt = -1f, PulseEndAt = -1f; // o 030 pré-anexa o view em volta do pulso
        internal static bool Measuring;                            // gate do Postfix de Rotate
        /// <summary>Barra cheia durante a concussão principal: o medidor segura (reinicia) a contagem de duração das fontes enquanto for true.</summary>
        internal static bool BarFull;

        private enum Phase { Idle, Main, Sub }
        private static Phase _phase;
        private static float _bar, _frameTurn, _turnSpeed, _lastRise;      // _turnSpeed = EMA de 0,5 s (graus/s)
        private static float _fullSince = -1f, _lastRelapse = -999f;
        private static bool _kick, _episode, _clearedByFaint, _wasDown, _warned;
        private static float _subStart, _subDur, _subPausedLeft = -1f, _lastLog;
        private static float _pulseDur, _pulseIntensity, _pulseStartAt;
        private static float _faintProtUntil;                              // 60 s depois de acordar (limitado a 1 h enquanto desmaiado)
        private static float _extraSmooth, _vertigo, _riseUntil;
        private static Vector2 _prevRot; private static bool _hasRot; private static float _rotAccum; // calibração: giro real por Player.Rotation

        /// <summary>Marcado pelo acúmulo (apagão da 3ª concussão); executado no Tick (guardas de desmaiado/caído/proteção).</summary>
        internal static bool PendingBlackout;

        internal static int ResidualCount => (_phase != Phase.Idle ? 1 : 0) + (_episode ? 1 : 0) + (_bar > 0f ? 1 : 0);

        internal static void NoteRotate(float degrees) { _frameTurn += degrees; _burstFrameDeg += degrees; }

        internal static void Tick(float now, Player me)
        {
            float dt = Time.deltaTime;
            if (!ConcussionEffortCfg.Enabled || !TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value || me == null || me.HealthController == null || !me.HealthController.IsAlive)
            {
                if (_phase != Phase.Idle || _bar > 0f || _episode) ResetState();
                Measuring = false;
                return;
            }

            SyncGroundedHook(me);
            ConcussionAccumulation.Tick(now); // timer de recuperação próprio (independe de a sub-concussão existir)
            PollTestKeys(now);
            ConcussionMeds.TickAdrenaline(now);

            // desmaiado OU caído (FIKA): o desmaio avisa direto (TraumaFaint.Start → Meter.OnFaintStarted → OnFaintStarted); aqui só a borda do caído e o despertar
            bool down = !PlayerGate.IsActive(me);
            if (down && !_wasDown) ConcussionShockMeter.OnFaintStarted(); // idempotente
            if (!down && _wasDown) _faintProtUntil = now + ConcussionEffortCfg.FaintProtectionSeconds;
            _wasDown = down;

            // episódio = há fontes vivas; o pico vem das fontes ANTES de máscara/atenuação
            bool live = ConcussionShockMeter.EpisodeSourceCount > 0;
            if (live && !_episode)
            {
                _episode = true;
                PauseSub(now);
                ConcussionAccumulation.CancelRecovery();
            }
            if (!live && _episode)
            {
                _episode = false;
                float peak = ConcussionShockMeter.TakeEpisodePeak();
                ConcussionAccumulation.ArmRecovery(now); // a recuperação não depende da sub-concussão
                if (_clearedByFaint) { _clearedByFaint = false; ResumeSub(now); }                                  // desmaio/caído limpou o choque: não começa sub nova
                else if (peak >= 0.3f && ConcussionEffortCfg.SubEnabled) StartSub(now, ConcussionAccumulation.SubSeconds());
                else ResumeSub(now);                                                                               // concussão fraca durante a sub: ela retoma
            }

            bool active = _episode || _phase == Phase.Sub;
            Measuring = active && !down;
            if (!active || down)
            {
                Extra = WarnLevel = PulseLevel = VertigoLevel = 0f; _frameTurn = 0f; _extraSmooth = 0f; _vertigo = 0f; _riseUntil = 0f;
                ConcussionShockMeter.Extra = 0f;
                BarFull = false;
                return;
            }

            // velocidade de giro (EMA de 0,5 s)
            float inst = dt > 0f ? _frameTurn / dt : 0f;
            _frameTurn = 0f;
            _turnSpeed += (inst - _turnSpeed) * (1f - Mathf.Exp(-dt / 0.5f));
            Vector2 rotNow = me.Rotation; // ref: Player.cs:24595 — só para o log de calibração da unidade do delta de Rotate
            if (_hasRot) _rotAccum += Mathf.Abs(Mathf.DeltaAngle(_prevRot.x, rotNow.x)) + Mathf.Abs(rotNow.y - _prevRot.y);
            _prevRot = rotNow; _hasRot = true;

            bool adrenaline = ConcussionMeds.AdrenalineActive(now); // v1.25.0: o esforço vira dívida; nada de aviso, desmaio, recaída ou pulso
            if (adrenaline) ConcussionMeds.NoteConcussion();
            UpdateBar(now, dt, me, adrenaline);
            BarFull = !adrenaline && ConcussionEffortCfg.HoldWhileFull && _episode && _bar >= 0.95f; // mesmo limiar de "cheia" do desmaio por esforço
            UpdateAggravation(dt);
            if (adrenaline) { Extra = WarnLevel = 0f; _extraSmooth = 0f; }
            UpdateVertigo(now, dt, adrenaline);
            ConcussionShockMeter.Extra = Extra;
            TryFaint(now, me, ConcussionShockMeter.BaseLevel);
            if (_phase == Phase.Sub) TickSub(now, me, adrenaline);
            else { PulseLevel = 0f; NextPulseAt = PulseEndAt = -1f; }
            LogSecond(now, me, adrenaline);
        }

        private static void UpdateBar(float now, float dt, Player me, bool adrenaline)
        {
            float barBefore = _bar;
            // 1.24.7 — giro em RAJADA: soma os graus girados numa janela curta; só passa do limiar um giro MUITO rápido (>= ~200°/s sustentado, ou um giro brusco)
            AddTurn(now, _burstFrameDeg);
            float winSum = WindowSum(now, ConcussionEffortCfg.BurstWindow);
            bool burst = winSum >= ConcussionEffortCfg.BurstThreshold;
            if (burst)
            {
                float add = _burstFrameDeg * ConcussionEffortCfg.EffortPerDegree * ConcussionEffortCfg.Sensitivity * ConcussionAccumulation.EffortMultiplier();
                _bar += add;
                if (_burstFrameDeg > 0f) _kick = true;
                _burstPeak = Mathf.Max(_burstPeak, winSum); _burstCounted += _burstFrameDeg; _burstAdded += add;
            }
            else if (!burst && _burstCounted > 0f) // fim de um giro rápido: UMA linha de calibração
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Esforco] giro rapido pico-janela={_burstPeak:0}° contado={_burstCounted:0}° esforco=+{_burstAdded:0.00} barra={Mathf.Clamp01(_bar):0.00}");
                _burstPeak = _burstCounted = _burstAdded = 0f;
            }
            _burstFrameDeg = 0f;

            float rise = 0f;
            {
                float wMul = 1f + (ConcussionEffortCfg.WeightEffortMax - 1f) * Mathf.Clamp01(me.Physical != null ? me.Physical.Overweight : 0f); // ref: BasePhysicalClass.cs:324
                if (ConcussionEffortCfg.SprintCounts && me.IsSprintEnabled) rise += 1f / Mathf.Max(0.1f, ConcussionEffortCfg.SecondsFillSprinting); // ref: Player.cs:24651
                rise *= ConcussionEffortCfg.Sensitivity * ConcussionAccumulation.EffortMultiplier() * wMul;
                if (_pendingFall > 0f && ConcussionEffortCfg.JumpCounts && _pendingFall >= ConcussionEffortCfg.LandingMinFall)
                {
                    float land = Mathf.Min(ConcussionEffortCfg.LandingMaxEffort, _pendingFall * ConcussionEffortCfg.EffortPerMeterFall) * wMul;
                    _bar += land; _kick = true;
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Esforco] pouso queda={_pendingFall:0.0}m esforco=+{land:0.00} barra={Mathf.Clamp01(_bar):0.00}");
                }
            }
            _pendingFall = 0f;
            bool resting = rise <= 0f && !burst && !me.IsSprintEnabled &&
                           (me.Velocity.sqrMagnitude < 0.09f || me.Pose == EPlayerPose.Duck || me.IsInPronePose); // ref: Player.cs:24613,24575,24609
            _lastRise = rise;
            if (rise > 0f) _bar += rise * dt;
            else if (resting) _bar -= dt / Mathf.Max(0.1f, ConcussionEffortCfg.RestSeconds);
            float gained = (_bar - barBefore) * (_bar > barBefore ? ConcussionMeds.EffortBoost(now) : 1f);
            if (adrenaline)
            {
                ConcussionMeds.AddDebt(gained);
                _bar = barBefore - dt / Mathf.Max(0.1f, ConcussionEffortCfg.RestSeconds);
                _kick = false; _lastRise = 0f;
            }
            else if (gained > 0f) _bar = barBefore + gained;
            _bar = Mathf.Clamp01(_bar);
            // ref: CR-01-06 — com flashbang viva a barra não conta "cheia": quando ela acaba o cronômetro recomeça do zero (sem desmaio logo depois)
            bool flashLive = ConcussionShockMeter.HasKind(EShockKind.Flash);
            _fullSince = (_bar >= 0.95f && !adrenaline && !flashLive) ? (_fullSince < 0f ? now : _fullSince) : -1f;
        }

        // janela deslizante de graus girados (buffer fixo, sem alocação)
        private const int WinCap = 64;
        private static readonly float[] _winT = new float[WinCap], _winD = new float[WinCap];
        private static int _winHead, _winCount;
        private static float _burstFrameDeg, _burstPeak, _burstCounted, _burstAdded;
        private static void AddTurn(float now, float deg)
        {
            if (deg <= 0f) return;
            _winT[_winHead] = now; _winD[_winHead] = deg; _winHead = (_winHead + 1) % WinCap; if (_winCount < WinCap) _winCount++;
        }
        private static float WindowSum(float now, float win)
        {
            float sum = 0f;
            for (int k = 0; k < _winCount; k++)
            {
                int idx = (_winHead - 1 - k + WinCap) % WinCap;
                if (now - _winT[idx] > win) break;
                sum += _winD[idx];
            }
            return sum;
        }

        // 1.24.7 — pouso: evento do jogo MovementContext.OnGrounded(alturaDaQueda, alturaDoPulo) (ref: MovementContext.cs:494,2577)
        private static MovementContext _subCtx;
        private static float _pendingFall;
        private static void OnGrounded(float fall, float jump) { if (Measuring && fall > _pendingFall) _pendingFall = fall; }
        private static void SyncGroundedHook(Player me)
        {
            MovementContext mc = me != null ? me.MovementContext : null;
            if (ReferenceEquals(mc, _subCtx)) return;
            if (_subCtx != null) _subCtx.OnGrounded -= OnGrounded;
            _subCtx = mc;
            if (_subCtx != null) _subCtx.OnGrounded += OnGrounded;
        }
        private static void DropGroundedHook() { if (_subCtx != null) _subCtx.OnGrounded -= OnGrounded; _subCtx = null; _pendingFall = 0f; }

        // 1.24.6 — vertigem: tontura visual só enquanto a barra SOBE (histerese de 0,6 s), crescendo com o valor da barra; barra estável/descendo = some
        private static void UpdateVertigo(float now, float dt, bool protectedByMed)
        {
            if (_lastRise > 0.0005f || _kick) _riseUntil = now + 0.6f;
            _kick = false;
            bool rising = ConcussionEffortCfg.VertigoEnabled && !protectedByMed && now < _riseUntil;
            float target = rising ? Mathf.Lerp(0.25f, 1f, _bar) : 0f;
            _vertigo = Mathf.MoveTowards(_vertigo, target, (target > _vertigo ? 0.8f : 0.5f) * dt);
            float wave = 0.7f + 0.3f * Mathf.Sin(now * 4.19f); // ~1,5 s por ciclo
            VertigoLevel = _vertigo * wave * ConcussionEffortCfg.VertigoPercent / 100f;
        }

        private static void UpdateAggravation(float dt)
        {
            float target = _episode ? _bar * ConcussionEffortCfg.AggravationMax : 0f; // agravo só com a concussão principal ativa
            float rate = target > _extraSmooth ? 1f : 0.5f;                            // sobe em ~1 s, desce em ~2 s
            _extraSmooth = Mathf.MoveTowards(_extraSmooth, target, rate * dt * Mathf.Max(0.01f, ConcussionEffortCfg.AggravationMax));
            Extra = _extraSmooth;
            float w = ConcussionEffortCfg.WarnFrom;
            WarnLevel = (_episode && w < 1f) ? Mathf.Clamp01((_bar - w) / (1f - w)) : 0f;
            if (WarnLevel > 0f && !_warned)
            {
                _warned = true;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Esforco] aviso: barra={_bar:0.00} vinheta/abafamento extra={WarnLevel:0.00}");
            }
            else if (WarnLevel <= 0f) _warned = false;
        }

        private static void TryFaint(float now, Player me, float baseLevel)
        {
            bool blocked = !TRLImmersiveCombatMedicinePlugin.ConfigBlackoutEnabled.Value || !PlayerGate.IsActive(me) || now < _faintProtUntil;
            if (blocked) { PendingBlackout = false; return; } // nenhum apagão antigo vaza
            bool byEffort = ConcussionEffortCfg.FaintEnabled && _episode && !ConcussionShockMeter.HasKind(EShockKind.Flash) // com flashbang vivo: só cegueira e concussão, nunca desmaio
                            && baseLevel >= ConcussionEffortCfg.FaintMinShock
                            && _fullSince >= 0f && now - _fullSince >= ConcussionEffortCfg.FaintFullSeconds;
            if (byEffort) { TraumaFaint.Start(me, "esforço"); return; }
            if (PendingBlackout) { PendingBlackout = false; TraumaFaint.Start(me, "apagão (3ª concussão)"); }
        }

        // ------------------------------------------------------------------ sub-concussão
        private static void StartSub(float now, float seconds)
        {
            _phase = Phase.Sub; _subStart = now; _subDur = Mathf.Max(1f, seconds); _subPausedLeft = -1f;
            ScheduleNextPulse(now, firstOne: true);
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Esforco] sub-concussão iniciada dur={_subDur:0}s contador={ConcussionAccumulation.Count}");
        }

        private static void PauseSub(float now)
        {
            if (_phase != Phase.Sub) return;
            _subPausedLeft = _subStart + _subDur - now;
            _phase = Phase.Idle;
            PulseLevel = 0f; NextPulseAt = PulseEndAt = -1f;
        }

        private static void ResumeSub(float now)
        {
            if (_subPausedLeft <= 0f) return;
            _subStart = now - (_subDur - _subPausedLeft);
            _phase = Phase.Sub; _subPausedLeft = -1f;
            ScheduleNextPulse(now, false);
        }

        private static void TickSub(float now, Player me, bool protectedByMed)
        {
            float elapsed = now - _subStart;
            if (elapsed >= _subDur) { Recovered(); return; } // a contagem NUNCA para (nem com remédio)
            float progress = elapsed / _subDur;
            if (protectedByMed) { PulseLevel = 0f; NextPulseAt = now + 0.5f; PulseEndAt = -1f; return; } // sem pulso e sem recaída; o relógio segue

            if (ConcussionEffortCfg.RelapseEnabled && _fullSince >= 0f && now - _fullSince >= ConcussionEffortCfg.RelapseFullSeconds
                && now - _lastRelapse >= ConcussionEffortCfg.RelapseMinInterval && !_episode)
            {
                _lastRelapse = now; _bar *= 0.5f; _fullSince = -1f;
                ConcussionTriggers.ApplyNative(me.ActiveHealthController, ConcussionEffortCfg.RelapseSeconds, ConcussionEffortCfg.RelapseShock, EShockKind.Relapse);
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Esforco] recaída");
                return;
            }

            if (now >= NextPulseAt && PulseEndAt <= now)
            {
                _pulseDur = Random.Range(ConcussionEffortCfg.PulseMin, Mathf.Max(ConcussionEffortCfg.PulseMin, ConcussionEffortCfg.PulseMax));
                _pulseIntensity = ConcussionEffortCfg.PulseMaxPercent / 100f * Mathf.Lerp(1f, 0.4f, progress);
                _pulseStartAt = now; PulseEndAt = now + _pulseDur;
                ScheduleNextPulse(PulseEndAt, false);
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Esforco] pulso dur={_pulseDur:0.0}s intensidade={_pulseIntensity:0.00}");
            }
            PulseLevel = now < PulseEndAt ? _pulseIntensity * PulseEnvelope(now) : 0f;
        }

        private static float PulseEnvelope(float now)
        {
            float f = Mathf.Max(0.05f, Mathf.Min(0.5f, _pulseDur / 3f));
            return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min((now - _pulseStartAt) / f, (PulseEndAt - now) / f)));
        }

        private static void ScheduleNextPulse(float from, bool firstOne)
        {
            float progress = _subDur > 0f ? Mathf.Clamp01((from - _subStart) / _subDur) : 0f;
            float mean = Mathf.Lerp(ConcussionEffortCfg.IntervalStart, ConcussionEffortCfg.IntervalEnd, progress);
            mean = Mathf.Lerp(mean, ConcussionEffortCfg.IntervalFullBar, _bar);
            NextPulseAt = from + mean * (firstOne ? Random.Range(0.3f, 1f) : Random.Range(0.6f, 1.4f));
        }

        private static void Recovered()
        {
            _phase = Phase.Idle; _bar = 0f; _fullSince = -1f; PulseLevel = 0f; NextPulseAt = PulseEndAt = -1f;
            ConcussionAccumulation.Recovered();
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Esforco] recuperado");
        }

        /// <summary>O timer de recuperação do acúmulo venceu.</summary>
        internal static void OnRecoveredByTimer()
        {
            if (_phase == Phase.Sub) Recovered();
            _bar = 0f;
        }

        /// <summary>Chamado por ConcussionShockMeter.OnFaintStarted ANTES de limpar as fontes (ele precisa ver LiveSourceCount > 0).</summary>
        internal static void OnFaintStarted()
        {
            _clearedByFaint = _episode || ConcussionShockMeter.EpisodeSourceCount > 0;
            _bar = 0f; _fullSince = -1f; PulseLevel = 0f; NextPulseAt = PulseEndAt = -1f;
            _faintProtUntil = Time.time + 3600f; // vira now+60 s no acordar; teto de segurança (nunca "infinito")
        }

        // ------------------------------------------------------------------ log e teclas de teste
        private static void LogSecond(float now, Player me, bool prot)
        {
            if (now - _lastLog < 1f) return;
            float span = Mathf.Max(0.01f, now - _lastLog);
            float rotReal = _rotAccum / span; _rotAccum = 0f;
            _lastLog = now;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Esforco] barra={_bar:0.00} giro={_turnSpeed:0}°/s (Rotation={rotReal:0}°/s) sprint={me.IsSprintEnabled} taxa={_lastRise:0.000}/s extra={Extra:0.00} aviso={WarnLevel:0.00} " +
                $"estado={(_episode ? "concussão" : _phase == Phase.Sub ? "sub" : "ocioso")}{(prot ? "+remédio" : "")} contador={ConcussionAccumulation.Count} " +
                $"prox-pulso={(NextPulseAt > 0f ? (NextPulseAt - now).ToString("0") + "s" : "-")}");
        }

        private static void PollTestKeys(float now)
        {
            if (GUIUtility.keyboardControl != 0) return; // F12 com foco num campo de texto: a tecla é digitação
            if (ConcussionEffortCfg.KeyFillBar.IsDown()) { _bar = 1f; _fullSince = now; }
            if (ConcussionEffortCfg.KeyStartSub.IsDown() && !_episode) StartSub(now, ConcussionAccumulation.SubSeconds());
        }

        private static void ResetState()
        {
            BarFull = false;
            _phase = Phase.Idle; _bar = _turnSpeed = _frameTurn = _lastRise = 0f; _fullSince = -1f;
            _episode = _clearedByFaint = _wasDown = _warned = false; DropGroundedHook(); _winCount = 0; _burstFrameDeg = _burstPeak = _burstCounted = _burstAdded = 0f; _kick = false; _subPausedLeft = -1f; _hasRot = false; _rotAccum = 0f;
            PendingBlackout = false; _faintProtUntil = 0f; _extraSmooth = 0f;
            Extra = WarnLevel = PulseLevel = VertigoLevel = 0f; _vertigo = 0f; NextPulseAt = PulseEndAt = -1f;
            ConcussionShockMeter.Extra = 0f;
            ConcussionAccumulation.ResetAll();
        }

        /// <summary>Início E fim de raid (TraumaState.ResetAll) — idempotente.</summary>
        internal static void ResetAll()
        {
            ResetState();
            Measuring = false;
            _lastRelapse = -999f;
        }
    }
}
