using System;
using System.Collections.Generic;
using System.Reflection;
using EFT;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Primitiva COMPARTILHADA de pose involuntária (003 agachar; 004 queda; 006 reusa). Agachar é
    /// one-shot SÓ-PARA-BAIXO sem lock (decisão 5); queda é prone forçado com readback + fallback agachado
    /// (P4 rec. (2) — spec 004 §1.4). Guards D7 3 eixos com adiamento + re-validação + cancelamento; fila
    /// generalizada por kind com entradas internas sem refund (PA-01-03) e pump idempotente por frame (PA-01-12).</summary>
    internal static class TraumaPose
    {
        /// <summary>Fila de adiados com DEDUP por (player, kind). No HIT de dedup a entrada existente é ATUALIZADA
        /// (PublishDeadline + RequiredLine) — não é no-op: senão o cancel não devolve o cooldown do RE-publish
        /// (review 2 do 003, achado 2). O cancel só devolve cooldown se o stamp corrente ainda for o
        /// PublishDeadline guardado (re-ancorado não é apagado — review 1, achado 6). Enqueue INTERNO é RECUSADO
        /// com entrada NÃO-interna pendente do mesmo (player, kind) — a pendente já entrega a queda; evita o
        /// dedup sobrescrever Internal/refund (PA-01-03).</summary>
        private static readonly List<DeferredCrouch> _deferred = new List<DeferredCrouch>();
        private static readonly List<BotRestore> _botRestores = new List<BotRestore>();

        /// <summary>PA-01-06: fallback agachado da queda com prone pendente — re-tentado SÓ com a FSM do 004 em
        /// BLOQUEIO, cadência ≥0.5s (CanProne é SphereCast físico — MovementContext.cs:1181-1230); valor = próximo
        /// instante permitido. Limpo via ClearPronePending na transição p/ Released e no Disengage.</summary>
        private static readonly Dictionary<Player, float> _pronePending = new Dictionary<Player, float>();
        private static readonly List<Player> _proneScratch = new List<Player>();
        /// <summary>Item 032 (PA-01-03): marca comum das quedas FORÇADAS (ExecuteFall, ExecuteProneOnce e StumbleDown) — o tropeção da concussão respeita o
        /// mesmo intervalo das quedas das pernas e nunca dispara duas quedas ao mesmo tempo. Limpo em CancelAll (fim de raid).</summary>
        private static readonly Dictionary<Player, float> _lastForcedFall = new Dictionary<Player, float>();
        private static readonly Dictionary<string, float> _crouchLockUntil = new Dictionary<string, float>();

        internal static void SetCrouchLock(Player p, float duration = 1.0f)
        {
            if (p == null || string.IsNullOrEmpty(p.ProfileId)) return;
            _crouchLockUntil[p.ProfileId] = Time.time + duration;
        }

        internal static bool IsCrouchLocked(Player p)
        {
            if (p == null || string.IsNullOrEmpty(p.ProfileId)) return false;
            if (_crouchLockUntil.TryGetValue(p.ProfileId, out float lockUntil))
            {
                if (Time.time < lockUntil) return true;
                _crouchLockUntil.Remove(p.ProfileId);
            }
            return false;
        }

        /// <summary>ref: item 020 — resíduo desta primitiva para a auditoria de fronteira de raid.</summary>
        internal static int ResidualCount => _deferred.Count + _botRestores.Count + _pronePending.Count + _crouchLockUntil.Count;

        private static int _lastPumpFrame = -1; // PA-01-12: pump idempotente por FRAME, agnóstico ao chamador (003 e 004 chamam)

        private struct DeferredCrouch
        {
            internal Player Player;
            internal TraumaOneShotKind Kind;   // dedup por (player, kind) — primitiva compartilhada (006 reusa)
            internal TraumaRegion Region;
            internal TraumaLine RequiredLine;  // re-validação na execução: mudou → cancela
            internal float PublishDeadline;    // p/ ReportOneShotCanceled(player, kind, publishDeadline)
            internal bool Internal;            // 004: re-queda da janela — SEM refund no cancel (não houve publish — PA-01-03)
            internal Action<Player, bool> OnExecuted; // 004: callback de execução (fall) — bool = caiu prone (false = fallback agachado)
        }

        private struct BotRestore
        {
            internal Player Player;
            internal float RestoreAt;
        }

        // tarkin-ladders soft-dependency (guard de escada — P4 rec. (3c); string de tipo de terceiro)
        private static bool _ladderResolved;
        private static Type _ladderType;

        // SAIN soft-dependency (dip em combate — P6 rec. (7); null-check + no-op, padrão AggroHelper)
        private static bool _sainResolved;
        private static Type _sainBotComponentType;
        private static PropertyInfo _sainMoverProp;
        private static PropertyInfo _sainPoseProp;
        private static MethodInfo _sainSetTargetPose;

        // ref: spec 006 §1.10 — ganha a região p/ distinguir o agachar do estômago ("stomach-crouch") do de
        // pernas ("crouch") nos logs da fila/primitiva, sem alterar um byte dos formatos de pernas/queda
        // (region=Legs devolve exatamente os mesmos tokens de antes — diff de log vazio p/ kind=fall e Legs).
        private static string KindWord(TraumaOneShotKind kind, TraumaRegion region) =>
            kind == TraumaOneShotKind.InvoluntaryFall ? "fall"
                : kind == TraumaOneShotKind.InvoluntaryProneOnce ? "prone-once"
                : region == TraumaRegion.Stomach ? "stomach-crouch" : "crouch";

        /// <summary>Guards D7 (3 eixos, TODOS adiam — nunca executam em contexto inválido).</summary>
        internal static bool CanForcePose(Player p, out string blockedBy)
        {
            var mc = p.MovementContext;
            // (a) vault/ar — ref: P4 rec. (3a); MovementContext.IsGrounded (:1089) + CurrentState.Name (:732)
            if (!mc.IsGrounded) { blockedBy = "airborne"; return false; }
            var cs = mc.CurrentState;
            if (cs != null)
            {
                EPlayerState st = cs.Name;
                if (st == EPlayerState.ClimbOver || st == EPlayerState.ClimbUp
                    || st == EPlayerState.VaultingFallDown || st == EPlayerState.VaultingLanding
                    || st == EPlayerState.Jump || st == EPlayerState.FallDown)
                {
                    blockedBy = st.ToString();
                    return false;
                }
            }
            // (b) BTR — ref: Player.cs:25413
            if (p.BtrState != EPlayerBtrState.Outside) { blockedBy = "btr"; return false; }
            // (c) escada — tarkin-ladders por reflection (vanilla não tem escada interativa; P4 correção D7)
            ResolveLadderType();
            if (_ladderType != null && p.GetComponent(_ladderType) != null) { blockedBy = "ladder"; return false; }
            blockedBy = null;
            return true;
        }

        /// <summary>Absorção D2 (spec 004 §1.8(a)) — chamada NO TOPO de TryInvoluntaryCrouch e BotCrouchDip (cobre
        /// 003/006 hoje): ciclo engajado (humano em qualquer fase OU bot em hold) → NÃO executa; refund
        /// do publish + log ABSORB — nunca descarte silencioso (funcional §4). Região SÓ p/ o log word (spec 006 §1.5).</summary>
        private static bool AbsorbIfCycleEngaged(Player p, TraumaOneShotKind kind, TraumaRegion region)
        {
            if (!TraumaFallCycleConsumer.IsCycleEngaged(p)) return false;
            if (TraumaEngine.TryGetOneShotDeadline(p, kind, out float d))
                TraumaEngine.ReportOneShotCanceled(p, kind, d);
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] {KindWord(kind, region)} ABSORB (fall-cycle) {p.ProfileId}");
            return true;
        }

        /// <summary>Agachar one-shot de HUMANO: pose já ≤ agachado/prone → NO-OP devolvendo o cooldown do publish
        /// (funcional §3 — "sem consumir cooldown"); guard falhou → ADIA; ok → SetPoseLevel(0f) sem force.</summary>
        internal static void TryInvoluntaryCrouch(Player p, TraumaRegion region, TraumaOneShotKind kind)
        {
            if (p == null || p.MovementContext == null)
            {
                // code-review 1 do 003, achado 4: contexto morto = one-shot nunca executará — refundar o
                // cooldown do publish (mesmo padrão do NOOP) antes de sair
                if (!(p is null) && TraumaEngine.TryGetOneShotDeadline(p, kind, out float dNull))
                    TraumaEngine.ReportOneShotCanceled(p, kind, dNull);
                return;
            }
            if (AbsorbIfCycleEngaged(p, kind, region)) return; // D2: ciclo de queda engajado absorve o agachar (spec 004 §1.8)
            var mc = p.MovementContext;
            if (mc.IsInPronePose || mc.PoseLevel <= 0.05f) // ref: MovementContext.cs:1016 — 0=agachado, 1=de pé
            {
                if (TraumaEngine.TryGetOneShotDeadline(p, kind, out float d0))
                    TraumaEngine.ReportOneShotCanceled(p, kind, d0);
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] {KindWord(kind, region)} NOOP (pose already low) {p.ProfileId}");
                return;
            }
            if (!CanForcePose(p, out string blockedBy))
            {
                Defer(p, region, kind, blockedBy, internalEntry: false, onExecuted: null);
                return;
            }
            if (!mc.SetPoseLevel(0f)) // ref: MovementContext.cs:2139 — sem force: animação vanilla; guard interno pode recusar
            {
                Defer(p, region, kind, "internal-guard", internalEntry: false, onExecuted: null);
                return;
            }
            SetCrouchLock(p, 1.0f);
            TraumaEngine.ReportOneShotExecuted(p, kind); // D7 — cooldown conta da EXECUÇÃO
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] {KindWord(kind, region)} EXECUTED {p.ProfileId}");
        }

        /// <summary>Derrubar forçado do ciclo 004 (P4 rec. (2)): guards D7 → prone com readback → fallback agachado.
        /// internalFall=true (re-queda da janela) NÃO refunda cooldown ao cancelar (não houve publish — PA-01-03).
        /// onExecuted(p, caiuProne) é chamado na execução (imediata ou do pump); adiamento NÃO chama.</summary>
        internal static void TryInvoluntaryFall(Player p, TraumaRegion region, TraumaOneShotKind kind,
            bool internalFall, Action<Player, bool> onExecuted)
        {
            if (p == null || p.MovementContext == null)
            {
                // contexto morto = one-shot nunca executará — refund do publish (padrão code-review 1 do 003, achado 4)
                if (!internalFall && !(p is null) && TraumaEngine.TryGetOneShotDeadline(p, kind, out float dNull))
                    TraumaEngine.ReportOneShotCanceled(p, kind, dNull);
                return;
            }
            if (!CanForcePose(p, out string blockedBy))
            {
                Defer(p, region, kind, blockedBy, internalFall, onExecuted); // D7 adia (fase FallPending no consumidor)
                return;
            }
            ExecuteFall(p, kind, internalFall, onExecuted);
        }

        /// <summary>Passos 2-5 do stub (spec 004 §5): já prone → callback sem tocar pose; senão prone force +
        /// readback obrigatório (setter recusa SILENCIOSO quando CanProne falha — MovementContext.cs:714-717,
        /// :1181-1230) → fallback agachado + PronePending. Cooldown re-ancorado na EXECUÇÃO (D7) quando não-interno.</summary>
        private static void ExecuteFall(Player p, TraumaOneShotKind kind, bool internalFall, Action<Player, bool> onExecuted)
        {
            var mc = p.MovementContext;
            NoteForcedFall(p); // item 032: marca comum das quedas forçadas
            if (mc.IsInPronePose)
            {
                // já no chão — paridade "já prone → só BLOQUEIO" (funcional item 5): sem tocar pose
                if (!internalFall) TraumaEngine.ReportOneShotExecuted(p, kind); // ref: TraumaEngine.cs:117
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] fall EXECUTED (already-prone) {p.ProfileId}");
                onExecuted?.Invoke(p, true);
                return;
            }
            mc.IsInPronePose = true;     // ref: MovementContext.cs:676
            if (!mc.IsInPronePose)       // READBACK: recusa silenciosa do CanProne (ladeira>30°/sem espaço/UsingMeds)
            {
                mc.SetPoseLevel(0f);     // fallback AGACHADO (funcional §1 — bloqueio vale p/ a pose corrente)
                MarkPronePending(p);     // re-tentativa de prone no pump (PA-01-06)
                if (!internalFall) TraumaEngine.ReportOneShotExecuted(p, kind);
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] fall FALLBACK-CROUCH {p.ProfileId}");
                onExecuted?.Invoke(p, false);
                return;
            }
            if (!internalFall) TraumaEngine.ReportOneShotExecuted(p, kind); // D7: cooldown conta da execução
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] fall EXECUTED {p.ProfileId}");
            PlayDive(p, "queda das pernas");
            onExecuted?.Invoke(p, true);
        }

        /// <summary>Queda em Prone ONE-SHOT (1 perna quebrada): sem entrar no ciclo de bloqueio/re-queda do 004.
        /// O jogador vai ao chão (ou fallback agachado se CanProne recusar), grita de dor, mas pode levantar livremente.</summary>
        internal static void TryInvoluntaryProneOnce(Player p, TraumaRegion region, TraumaOneShotKind kind)
        {
            if (p == null || p.MovementContext == null)
            {
                if (!(p is null) && TraumaEngine.TryGetOneShotDeadline(p, kind, out float dNull))
                    TraumaEngine.ReportOneShotCanceled(p, kind, dNull);
                return;
            }
            if (AbsorbIfCycleEngaged(p, kind, region)) return;
            if (!CanForcePose(p, out string blockedBy))
            {
                Defer(p, region, kind, blockedBy, internalEntry: false, onExecuted: null);
                return;
            }
            ExecuteProneOnce(p, kind, onExecuted: null);
        }

        private static void ExecuteProneOnce(Player p, TraumaOneShotKind kind, Action<Player, bool> onExecuted)
        {
            var mc = p.MovementContext;
            NoteForcedFall(p); // item 032: marca comum das quedas forçadas
            if (mc.IsInPronePose)
            {
                TraumaEngine.ReportOneShotExecuted(p, kind);
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] prone-once EXECUTED (already-prone) {p.ProfileId}");
                TraumaVoice.PlayStrong(p);
                onExecuted?.Invoke(p, true);
                return;
            }
            mc.IsInPronePose = true;
            if (!mc.IsInPronePose)
            {
                mc.SetPoseLevel(0f); // fallback agachado caso CanProne recuse silencioso
                TraumaEngine.ReportOneShotExecuted(p, kind);
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] prone-once FALLBACK-CROUCH {p.ProfileId}");
                TraumaVoice.PlayStrong(p);
                onExecuted?.Invoke(p, false);
                return;
            }
            TraumaEngine.ReportOneShotExecuted(p, kind);
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] prone-once EXECUTED {p.ProfileId}");
            PlayDive(p, "perna quebrada");
            TraumaVoice.PlayStrong(p);
            onExecuted?.Invoke(p, true);
        }

        // ------------------------------------------------------------------ item 032 — tropeção da concussão (SEM o motor de trauma)
        /// <summary>escada via tarkin-ladders (extraído de CanForcePose, mesmo corpo): usado também para suspender o cambaleio.</summary>
        internal static bool IsOnLadder(Player p)
        {
            ResolveLadderType();
            return _ladderType != null && p.GetComponent(_ladderType) != null;
        }

        // ------------------------------------------------------------------ mergulho ao deitar (jogar-se no chão)
        // No jogo o mergulho é o estado do animador "Run0_Prone" (clipe próprio): só se entra nele vindo do estado "Sprint" com Prone=true e Direct_Y>0,5
        // (player_anim_controller, camadas 0/4/7). O ICM corta o sprint do tropeço, então forçamos o estado — o mesmo que o jogo faz em
        // PlayerAnimator.SetProneStateForce (Animator.Play do estado "Prone") — logo DEPOIS de o prone ser aceito (readback de IsInPronePose).
        // v1.20.2: o estado está numa SUB-MÁQUINA — caminho completo "Base Layer.Transition_Prone.Run0_Prone" (hash 276301003 no controlador; confirmado pelo
        // string-table do player_anim_controller). O nome curto das versões 1.20.0/1.20.1 nunca casava e o Play ignora em silêncio.
        private const string DiveStatePath = "Base Layer.Transition_Prone.Run0_Prone";
        private const int DiveStateHashExpected = 276301003;
        private static readonly float[] DiveCheckTimes = { 0.03f, 0.08f, 0.15f, 0.3f, 1.0f };
        private static PropertyInfo _unityAnimProp;
        private static Type _unityAnimOwner;
        private static readonly int[] DiveLayers = { 0, 4, 7 }; // camadas do controlador que têm o estado Run0_Prone
        private static PropertyInfo _animProp;
        private static bool _diveWarned;

        /// <summary>Joga o personagem no chão com a animação de mergulho. Chamar só quando acabou de ficar prone (não já deitado). Melhor esforço, nunca lança.</summary>
        internal static void PlayDive(Player p, string why)
        {
            if (!TRLImmersiveCombatMedicinePlugin.ConfigDiveIntoProne.Value || p == null) return;
            try
            {
                MovementContext mc = p.MovementContext;
                if (mc == null || !mc.IsInPronePose) return;
                PlayerAnimator pa = mc.PlayerAnimator; // ref: MovementContext.cs:779
                if (pa == null) return;
                // IAnimator vive em AnimationSystem.Types (não referenciado): acesso por reflexão, resolvido uma vez
                if (_animProp == null) _animProp = AccessTools.Property(typeof(PlayerAnimator), "Animator"); // ref: PlayerAnimator.cs:312
                object anim = _animProp != null ? _animProp.GetValue(pa) : null;
                if (anim == null) return;
                if (_unityAnimProp == null || _unityAnimOwner != anim.GetType())
                {
                    _unityAnimOwner = anim.GetType();
                    _unityAnimProp = AccessTools.Property(_unityAnimOwner, "Animator"); // GClass1446.Animator => o UnityEngine.Animator real (GClass1446.cs:38)
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Mergulho] animador={_unityAnimOwner.FullName} Animator(Unity)={(_unityAnimProp != null ? "ok" : "AUSENTE")}");
                }
                UnityEngine.Animator ua = _unityAnimProp != null ? _unityAnimProp.GetValue(anim) as UnityEngine.Animator : null;
                if (ua == null) { WarnDiveOnce("UnityEngine.Animator não encontrado no animador"); return; }
                // v1.20.4: o Play direto não pega (1.20.0–1.20.3). Sprint falso: leva o animador pelo caminho natural Idle_Aim -> Sprint -> Run0_Prone.
                DiveSprintFake.Begin(p, anim, ua, why);
                if (_diveChecks.Count < 24)
                    foreach (float dt in DiveCheckTimes) _diveChecks.Add(new DiveCheck { P = p, At = Time.time + dt, Why = why });
            }
            catch (Exception ex) { WarnDiveOnce(ex.Message); }
        }

        // ref: CR-01-01 — o Play do animador é ADIADO (ForcePlayState, aplicado na próxima atualização) e ignora em silêncio um hash inexistente
        // (FastAnimatorProcessorClass.cs:917-924): o log "forçado" não prova que entrou. 0,3 s depois lemos prone + o estado da camada 0 e registramos.
        private struct DiveCheck { public Player P; public float At; public string Why; }
        private static readonly List<DiveCheck> _diveChecks = new List<DiveCheck>(4);
        private static MethodInfo _stateInfoMethod, _stateNameMethod;
        private static Type _stateInfoOwner;

        /// <summary>Todo quadro (Plugin.Update). Lista vazia = custo de uma comparação.</summary>
        internal static void TickDive(float now)
        {
            DiveSprintFake.Tick();
            if (_diveChecks.Count == 0) return;
            for (int i = _diveChecks.Count - 1; i >= 0; i--)
            {
                DiveCheck c = _diveChecks[i];
                if (now < c.At) continue;
                _diveChecks.RemoveAt(i);
                VerifyDive(c.P, c.Why);
            }
        }

        private static void VerifyDive(Player p, string why)
        {
            try
            {
                if (p == null || p.MovementContext == null) return;
                bool prone = p.MovementContext.IsInPronePose;
                string states = "n/d";
                object anim = _animProp != null && p.MovementContext.PlayerAnimator != null ? _animProp.GetValue(p.MovementContext.PlayerAnimator) : null;
                if (anim != null)
                {
                    if (_stateInfoMethod == null || _stateInfoOwner != anim.GetType())
                    {
                        _stateInfoOwner = anim.GetType();
                        _stateInfoMethod = AccessTools.Method(_stateInfoOwner, "GetCurrentAnimatorStateInfo", new[] { typeof(int) }); // ref: FastAnimatorProcessorClass.cs:698
                        _stateNameMethod = AccessTools.Method(_stateInfoOwner, "GetStateName");                                        // ref: FastAnimatorProcessorClass.cs:632
                    }
                    if (_stateInfoMethod != null)
                    {
                        var sb = new System.Text.StringBuilder(96);
                        for (int i = 0; i < 1; i++)
                        {
                            object info = _stateInfoMethod.Invoke(anim, new object[] { DiveLayers[i] });
                            string name = "?";
                            if (info != null && _stateNameMethod != null) { object[] a = { info }; name = _stateNameMethod.Invoke(anim, a) as string ?? "?"; }
                            if (i > 0) sb.Append(" | ");
                            sb.Append('C').Append(DiveLayers[i]).Append('=').Append(name);
                        }
                        states = sb.ToString();
                    }
                }
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                    $"[Mergulho] conferência ({why}): deitado={prone} mergulho={(states.Contains(DiveStateHashExpected.ToString()) ? "SIM" : "não")} estados[{states}]" +
                    (prone ? "" : " — O PERSONAGEM NÃO ESTÁ DEITADO (o mergulho foi desfeito)"));
            }
            catch (Exception ex) { WarnDiveOnce("conferência: " + ex.Message); }
        }

        private static void WarnDiveOnce(string why)
        {
            if (_diveWarned) return;
            _diveWarned = true;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Mergulho] indisponível ({why}); o personagem só deita, como antes.");
        }

        internal static void NoteForcedFall(Player p) { if (!(p is null)) _lastForcedFall[p] = Time.time; }

        internal static float LastForcedFallAt(Player p) => p != null && _lastForcedFall.TryGetValue(p, out float t) ? t : -999f;

        /// <summary>Há queda adiada ou prone pendente (fallback agachado) deste jogador.</summary>
        internal static bool HasPendingFall(Player p)
        {
            if (p is null) return false;
            if (_pronePending.ContainsKey(p)) return true;
            for (int i = 0; i < _deferred.Count; i++) if (ReferenceEquals(_deferred[i].Player, p)) return true;
            return false;
        }

        /// <summary>Tropeção do JOGADOR (032): mesma execução do ExecuteFall, sem ReportOneShotExecuted/cooldown/callback. Pode levantar depois (nenhuma trava).</summary>
        internal static void StumbleDown(Player p)
        {
            var mc = p?.MovementContext;
            if (mc == null) return;
            if (p.HandsController is IFirearmHandsController fh) fh.SetAim(false); // a mira sai, como no vanilla ao mudar a pose
            if (mc.IsInPronePose) return;
            NoteForcedFall(p);
            mc.IsInPronePose = true;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Movimento] tropeço {p.ProfileId}");
            if (!mc.IsInPronePose)
            {
                mc.SetPoseLevel(0f); // readback: o CanProne recusou ⇒ fallback agachado + nova tentativa de prone no pump
                MarkPronePending(p);
            }
            else PlayDive(p, "tropeço");
        }

        /// <summary>Tropeção do BOT (032): deita (BotLay/IsInPronePose — mesmo meio do BotProneDip); a retenção e a soltura são do ConcussionBotShock.</summary>
        internal static bool BotStumbleDown(Player bot)
        {
            BotOwner bo = bot?.AIData?.BotOwner;
            if (bo == null || bot.MovementContext == null || !CanForcePose(bot, out _)) return false;
            NoteForcedFall(bot);
            if (bo.BotLay != null) bo.BotLay.IsLay = true;
            else bot.MovementContext.IsInPronePose = true;
            PlayDive(bot, "tropeço de bot"); // ref: CR-01-04 — também no caminho BotLay; sem efeito se o DoProne do bot ainda não deitou (PlayDive confere IsInPronePose)
            return true;
        }

        internal static void BotProneDip(Player botPlayer)
        {
            if (botPlayer == null || botPlayer.AIData?.BotOwner == null || botPlayer.MovementContext == null) return;
            if (AbsorbIfCycleEngaged(botPlayer, TraumaOneShotKind.InvoluntaryProneOnce, TraumaRegion.Legs)) return;
            var bo = botPlayer.AIData.BotOwner;
            if (bo.BotLay != null)
            {
                bo.BotLay.IsLay = true;
            }
            else
            {
                botPlayer.MovementContext.IsInPronePose = true;
            }
            PlayDive(botPlayer, "queda de bot (perna)"); // ref: CR-01-04 — sem efeito se o bot ainda não deitou
            TraumaVoice.PlayStrong(botPlayer);
            TraumaEngine.ReportOneShotExecuted(botPlayer, TraumaOneShotKind.InvoluntaryProneOnce);
        }

        private static void Defer(Player p, TraumaRegion region, TraumaOneShotKind kind, string reason,
            bool internalEntry, Action<Player, bool> onExecuted)
        {
            float deadline = 0f;
            if (!internalEntry) TraumaEngine.TryGetOneShotDeadline(p, kind, out deadline);
            TraumaLine required = TraumaEngine.GetLine(p, region);
            for (int i = 0; i < _deferred.Count; i++)
            {
                DeferredCrouch e = _deferred[i];
                // spec 006 §1.5: e.Region == region entra na chave de dedup — fecha o corner da funcional §4
                // (um adiado de PERNAS que recebia por cima a intenção do ESTÔMAGO virava UMA entrada
                // re-alvejada; agora as duas coexistem, cada uma re-validando a PRÓPRIA linha no pump).
                if (ReferenceEquals(e.Player, p) && e.Kind == kind && e.Region == region)
                {
                    // PA-01-03: enqueue INTERNO recusado com entrada NÃO-interna pendente — a pendente já
                    // entrega a queda; sobrescrever mataria o refund do publish original
                    if (internalEntry && !e.Internal)
                    {
                        TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                            $"[Trauma2] {KindWord(kind, region)} DEFER-SKIP (non-internal pending) {p.ProfileId}");
                        return;
                    }
                    // review 2, achado 2: hit de dedup ATUALIZA a entrada (re-publish traz stamp/linha novos)
                    // code-review 2, achado 3 / spec 006 §1.5: e.Region = region agora é NO-OP inofensivo (a
                    // região já é parte da chave de match) — mantido p/ o caso re-publish da MESMA região
                    // atualizar PublishDeadline/RequiredLine junto.
                    e.PublishDeadline = deadline;
                    e.Region = region;
                    e.RequiredLine = required;
                    e.Internal = internalEntry;
                    e.OnExecuted = onExecuted ?? e.OnExecuted;
                    _deferred[i] = e;
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] {KindWord(kind, region)} DEFERRED ({reason}) {p.ProfileId}");
                    return;
                }
            }
            _deferred.Add(new DeferredCrouch
            {
                Player = p, Kind = kind, Region = region, RequiredLine = required,
                PublishDeadline = deadline, Internal = internalEntry, OnExecuted = onExecuted
            });
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] {KindWord(kind, region)} DEFERRED ({reason}) {p.ProfileId}");
        }

        /// <summary>Pump 1×/frame — IDEMPOTENTE por frame e agnóstico ao chamador (003 e 004 chamam — PA-01-12).
        /// Re-checa guards; contexto válido → RE-VALIDA o snapshot (GetLine == RequiredLine) — mudou (curado/
        /// analgésico) → CANCELA devolvendo cooldown do publish SÓ se não-interna. Dispatch por kind: crouch =
        /// SetPoseLevel(0f); fall = ExecuteFall (prone+readback+fallback). Também re-tenta o prone pendente do
        /// fallback agachado (PA-01-06).</summary>
        internal static void PumpDeferred()
        {
            if (Time.frameCount == _lastPumpFrame) return;
            _lastPumpFrame = Time.frameCount;

            for (int i = _deferred.Count - 1; i >= 0; i--)
            {
                DeferredCrouch e = _deferred[i];
                Player p = e.Player;
                if (p is null || p.MovementContext == null || TraumaEngine.GetLine(p, e.Region) != e.RequiredLine)
                {
                    _deferred.RemoveAt(i);
                    if (!e.Internal && !(p is null)) TraumaEngine.ReportOneShotCanceled(p, e.Kind, e.PublishDeadline);
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                        $"[Trauma2] {KindWord(e.Kind, e.Region)} CANCELED (state-changed) {(p is null ? "?" : p.ProfileId)}");
                    continue;
                }
                var mc = p.MovementContext;
                if (e.Kind == TraumaOneShotKind.InvoluntaryFall)
                {
                    if (!CanForcePose(p, out _)) continue;   // segue adiado (D7)
                    _deferred.RemoveAt(i);
                    ExecuteFall(p, e.Kind, e.Internal, e.OnExecuted); // já prone voluntário → executa como already-prone (BLOQUEIO)
                    continue;
                }
                if (e.Kind == TraumaOneShotKind.InvoluntaryProneOnce)
                {
                    if (!CanForcePose(p, out _)) continue;   // segue adiado (D7)
                    _deferred.RemoveAt(i);
                    ExecuteProneOnce(p, e.Kind, e.OnExecuted);
                    continue;
                }
                if (mc.IsInPronePose || mc.PoseLevel <= 0.05f)
                {
                    // agachou/deitou por conta própria enquanto adiado — intent satisfeita sem forçar (só-para-baixo)
                    _deferred.RemoveAt(i);
                    TraumaEngine.ReportOneShotCanceled(p, e.Kind, e.PublishDeadline);
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] {KindWord(e.Kind, e.Region)} NOOP (pose already low) {p.ProfileId}");
                    continue;
                }
                if (!CanForcePose(p, out _)) continue;   // segue adiado
                if (!mc.SetPoseLevel(0f)) continue;      // guard interno ainda recusa — segue adiado
                _deferred.RemoveAt(i);
                SetCrouchLock(p, 1.0f);
                TraumaEngine.ReportOneShotExecuted(p, e.Kind); // cooldown conta da execução (D7)
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] {KindWord(e.Kind, e.Region)} EXECUTED {p.ProfileId}");
            }

            PumpPronePending();
        }

        // ---- Prone pendente do fallback agachado (PA-01-06) ----

        internal static void MarkPronePending(Player p)
        {
            if (p is null) return;
            _pronePending[p] = Time.time + 0.5f; // cadência ≥0.5s a partir da ENTRADA (CanProne é SphereCast físico)
        }

        internal static void ClearPronePending(Player p)
        {
            if (p is null) return;
            _pronePending.Remove(p);
        }

        private static void PumpPronePending()
        {
            if (_pronePending.Count == 0) return;
            _proneScratch.Clear();
            foreach (KeyValuePair<Player, float> kv in _pronePending) _proneScratch.Add(kv.Key);
            for (int i = 0; i < _proneScratch.Count; i++)
            {
                Player p = _proneScratch[i];
                if (p is null || p == null || p.MovementContext == null) { _pronePending.Remove(p); continue; }
                var mc = p.MovementContext;
                if (mc.IsInPronePose) { _pronePending.Remove(p); continue; }             // prone alcançado por outro caminho
                if (!TraumaFallCycleConsumer.IsBlockedPhase(p)) continue;                 // re-tenta SÓ em BLOQUEIO (limpeza é do consumidor)
                if (Time.time < _pronePending[p]) continue;                               // cadência ≥0.5s
                _pronePending[p] = Time.time + 0.5f;
                // Reentry flag: os writes do próprio mod atravessam o prefix do CanStandAt durante o BLOQUEIO
                TraumaFallCycleConsumer.StandReentryFlag = true;
                try
                {
                    mc.IsInPronePose = true; // readback: CanProne ainda pode recusar (silencioso)
                }
                finally { TraumaFallCycleConsumer.StandReentryFlag = false; }
                if (mc.IsInPronePose)
                {
                    _pronePending.Remove(p);
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] fall prone RETRY ok {p.ProfileId}");
                    if (p.IsYourPlayer) PlayDive(p, "queda (nova tentativa)"); // ref: CR-01-04 — o tombo que deitou depois do fallback agachado também mergulha
                }
            }
            _proneScratch.Clear();
        }

        // ---- Cancelamentos ----

        /// <summary>Cancela todos os adiados (fim de raid / world-swap) devolvendo o cooldown do publish das
        /// entradas NÃO-internas. Dupla chamada 003+004 é idempotente (fila vazia na segunda).</summary>
        internal static void CancelAll(string reason)
        {
            _lastForcedFall.Clear(); // item 032
            _diveChecks.Clear();     // ref: CR-01-01
            DiveSprintFake.ResetAll();
            if (_deferred.Count == 0) { _pronePending.Clear(); return; }
            for (int i = 0; i < _deferred.Count; i++)
            {
                DeferredCrouch e = _deferred[i];
                if (!e.Internal && !(e.Player is null)) TraumaEngine.ReportOneShotCanceled(e.Player, e.Kind, e.PublishDeadline);
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                    $"[Trauma2] {KindWord(e.Kind, e.Region)} CANCELED ({reason}) {(e.Player is null ? "?" : e.Player.ProfileId)}");
            }
            _deferred.Clear();
            _pronePending.Clear();
            _crouchLockUntil.Clear();
        }

        /// <summary>PA-01-04 (estendido no 006 — spec 006 §2): cancela SÓ (kind, região) — toggle-off do 003 usa
        /// CancelKind(InvoluntaryCrouch, Legs) e do 006 usa CancelKind(InvoluntaryCrouch, Stomach); nenhum varre
        /// o outro nem as quedas do 004 (InvoluntaryFall, Legs). Refund só de entradas não-internas.</summary>
        internal static void CancelKind(TraumaOneShotKind kind, TraumaRegion region, string reason)
        {
            for (int i = _deferred.Count - 1; i >= 0; i--)
            {
                DeferredCrouch e = _deferred[i];
                if (e.Kind != kind || e.Region != region) continue;
                _deferred.RemoveAt(i);
                if (!e.Internal && !(e.Player is null)) TraumaEngine.ReportOneShotCanceled(e.Player, e.Kind, e.PublishDeadline);
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                    $"[Trauma2] {KindWord(e.Kind, e.Region)} CANCELED ({reason}) {(e.Player is null ? "?" : e.Player.ProfileId)}");
            }
        }

        /// <summary>Cancela as quedas adiadas DESTE jogador (toggle-off do 004 / cura / ENTRADA DA PAUSA — PA-02-03:
        /// queda pendente nunca executa com a FSM em Paused). Refund só se não-interna.</summary>
        internal static void CancelFallsFor(Player p, string reason)
        {
            if (p is null) return;
            for (int i = _deferred.Count - 1; i >= 0; i--)
            {
                DeferredCrouch e = _deferred[i];
                if (!ReferenceEquals(e.Player, p) || e.Kind != TraumaOneShotKind.InvoluntaryFall) continue;
                _deferred.RemoveAt(i);
                if (!e.Internal) TraumaEngine.ReportOneShotCanceled(p, e.Kind, e.PublishDeadline);
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] fall CANCELED ({reason}) {p.ProfileId}");
            }
        }

        /// <summary>Dip de BOT (P6 rec. (7)) — FIRE-AND-FORGET, nunca entra na fila de adiados (review 1, achado 4):
        /// devolução imediata de controle (decisão 16) com restauração própria fora de combate. `region` é NOVO e
        /// opcional (spec 006 §2 — default Legs mantém o call site do 003 intocado); usado só p/ o log word ABSORB
        /// (logs "bot dip ..." ficam com formato inalterado — spec 006 §1.10 abertura 4).</summary>
        internal static void BotCrouchDip(Player botPlayer, TraumaRegion region = TraumaRegion.Legs)
        {
            if (botPlayer == null || botPlayer.MovementContext == null)
            {
                // code-review 2, achado 2: contexto morto = dip nunca executará — refundar o cooldown do
                // publish (mesmo padrão do achado 4 da review 1 em TryInvoluntaryCrouch)
                if (!(botPlayer is null) && TraumaEngine.TryGetOneShotDeadline(botPlayer, TraumaOneShotKind.InvoluntaryCrouch, out float dNull))
                    TraumaEngine.ReportOneShotCanceled(botPlayer, TraumaOneShotKind.InvoluntaryCrouch, dNull);
                return;
            }
            if (AbsorbIfCycleEngaged(botPlayer, TraumaOneShotKind.InvoluntaryCrouch, region)) return; // D2: bot em hold do ciclo (spec 004 §1.8)
            BotOwner bo = botPlayer.AIData?.BotOwner;
            if (bo == null)
            {
                if (TraumaEngine.TryGetOneShotDeadline(botPlayer, TraumaOneShotKind.InvoluntaryCrouch, out float dBo))
                    TraumaEngine.ReportOneShotCanceled(botPlayer, TraumaOneShotKind.InvoluntaryCrouch, dBo);
                return;
            }
            var mcBot = botPlayer.MovementContext;
            if (mcBot.IsInPronePose || mcBot.PoseLevel <= 0.05f)
            {
                // code-review 1 do 003, achado 3: só-para-baixo vale p/ bot também — pose já baixa é NOOP,
                // devolve o cooldown do publish e NÃO agenda restore (não há dip a desfazer)
                if (TraumaEngine.TryGetOneShotDeadline(botPlayer, TraumaOneShotKind.InvoluntaryCrouch, out float d0))
                    TraumaEngine.ReportOneShotCanceled(botPlayer, TraumaOneShotKind.InvoluntaryCrouch, d0);
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Trauma2] bot dip NOOP (pose already low) {botPlayer.ProfileId}");
                return;
            }
            bool sain = TrySainSetTargetPose(botPlayer, 0f);      // em combate o SAIN dirige a pose — target via reflection
            bo.SetPose(0f);                                        // ref: BotOwner.cs:1120 — target de pose da IA vanilla
            botPlayer.MovementContext.SetPoseLevel(0f, true);      // dip imediato no dono (host/headless)
            float dip = Mathf.Max(1.0f, Mathf.Clamp(TRLImmersiveCombatMedicinePlugin.ConfigBotCrouchDipSeconds.Value, 0.3f, 1.5f));
            SetCrouchLock(botPlayer, dip);
            _botRestores.Add(new BotRestore { Player = botPlayer, RestoreAt = Time.time + dip });
            TraumaEngine.ReportOneShotExecuted(botPlayer, TraumaOneShotKind.InvoluntaryCrouch); // cooldown vale p/ bot
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Trauma2] bot dip {botPlayer.ProfileId} mode={(sain ? "sain" : "vanilla")}");
        }

        /// <summary>Restauração do dip (fora de combate; em combate SAIN reescreve antes). Pump pelo consumidor.</summary>
        internal static void PumpBotRestores()
        {
            for (int i = _botRestores.Count - 1; i >= 0; i--)
            {
                BotRestore r = _botRestores[i];
                if (Time.time < r.RestoreAt) continue;
                _botRestores.RemoveAt(i);
                RestoreBot(r.Player);
            }
        }

        /// <summary>Restaura imediatamente todos os dips pendentes (toggle-off).</summary>
        internal static void FlushBotRestores()
        {
            for (int i = _botRestores.Count - 1; i >= 0; i--) RestoreBot(_botRestores[i].Player);
            _botRestores.Clear();
        }

        internal static void ClearBotRestores()
        {
            _botRestores.Clear(); // mundo morto — sem restore (objetos destruídos)
        }

        private static void RestoreBot(Player p)
        {
            if (p is null || p == null || p.MovementContext == null) return; // gerenciado E fake-null
            if (p.HealthController == null || !p.HealthController.IsAlive) return;
            p.AIData?.BotOwner?.SetPose(1f); // devolução — SAIN/BotMover re-decidem em seguida (decisão 16)
            TrySainSetTargetPose(p, 1f);
        }

        private static void ResolveLadderType()
        {
            if (_ladderResolved) return;
            _ladderResolved = true;
            _ladderType = Type.GetType("tarkin.ladders.bep.PlayerLadderController, tarkin.ladders.bep"); // ref: P4 rec. (3c)
            if (_ladderType != null) return;
            // P4 risco 3: warn quando o mod está na load order e a string de tipo quebrou (update do tarkin-ladders).
            // code-review 1 do 003, achado 5: match restrito a "ladders" no GUID — o OR "tarkin" dava
            // falso-positivo com outros mods do mesmo autor.
            foreach (var kv in BepInEx.Bootstrap.Chainloader.PluginInfos)
            {
                string key = kv.Key ?? string.Empty;
                if (key.IndexOf("ladders", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning(
                        "[Trauma2] tarkin-ladders presente mas PlayerLadderController não resolveu — guard de escada INATIVO");
                    break;
                }
            }
        }

        private static bool TrySainSetTargetPose(Player p, float pose)
        {
            try
            {
                ResolveSain();
                if (_sainBotComponentType == null || _sainSetTargetPose == null) return false;
                Component comp = p.gameObject.GetComponent(_sainBotComponentType);
                if (comp == null) return false;
                object mover = _sainMoverProp?.GetValue(comp);
                object poseObj = mover != null ? _sainPoseProp?.GetValue(mover) : null;
                if (poseObj == null) return false;
                _sainSetTargetPose.Invoke(poseObj, new object[] { pose });
                return true;
            }
            catch
            {
                return false; // soft-dep: qualquer quebra de shape do SAIN vira no-op silencioso (padrão AggroHelper)
            }
        }

        private static void ResolveSain()
        {
            if (_sainResolved) return;
            _sainResolved = true;
            // ref: P6 rec. (7) — nomes estáveis no SAIN 4.4.3 instalado; major update → no-op (risco 7 do P6)
            _sainBotComponentType = AccessTools.TypeByName("SAIN.Components.BotComponent");
            if (_sainBotComponentType == null) return;
            _sainMoverProp = AccessTools.Property(_sainBotComponentType, "Mover");
            Type moverType = _sainMoverProp?.PropertyType;
            _sainPoseProp = moverType != null ? AccessTools.Property(moverType, "Pose") : null;
            Type poseType = _sainPoseProp?.PropertyType;
            _sainSetTargetPose = poseType != null ? AccessTools.Method(poseType, "SetTargetPose") : null;
        }
    }
}
