using System.Collections.Generic;
using DrakiaXYZ.BigBrain.Brains; // só as classes de camada/lógica no fim do arquivo usam tipos BigBrain (regra do TraumaBotFall)
using EFT;
using UnityEngine;
using UnityEngine.AI;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 035 — reação ao impacto de BOT (host: só onde o BotOwner vive). O ICM prevalece sobre a IA (decisão do usuário): enquanto a reação dura, a camada
    /// BigBrain de prioridade 91 (acima da do desmaio, 90, e do SAIN, ≤ 80) fica ativa e esta classe dirige o bot: giro (BotSteering.LookToDirection), passos
    /// (BotMover.GoToPoint curto) e mergulho (o mesmo do tropeço 032: TraumaPose.BotStumbleDown + BotLay). v1.22.2: tudo JUNTO (o mergulho começa logo e o giro
    /// roda durante ele; os passos do médio começam no meio do giro). Uma reação por bot; sem câmera nem lean.
    /// Regra do arquivo: NENHUM método desta classe estática referencia tipos BigBrain.
    /// </summary>
    internal static class ImpactBotLayer
    {
        private sealed class Entry
        {
            public Player Bot; public BotOwner Bo; public EImpactLevel Lvl;
            public float BeginAt, EndAt, TurnTarget, TurnDeg, TurnEndBy, HoldEnd, StepsEnd, NextReassert;
            public Vector3 Facing; public Vector2 StepVec; public int StepsCount;
            public bool TurnOn, DiveWanted, DiveDone, Laid, StepsPending, StepsStarted;
        }

        private static readonly Dictionary<string, Entry> _entries = new Dictionary<string, Entry>(8);
        private static readonly List<string> _scratch = new List<string>(8);
        internal static bool Registered; // setado no RegisterLayerCore (BigBrain presente e registro ok)

        internal static int Count => _entries.Count;
        internal static bool IsBusy(string id) => id != null && _entries.ContainsKey(id);
        /// <summary>A camada só assume enquanto há reação e o bot NÃO está segurado pelo desmaio/queda (a de prioridade 90 prevalece nesses casos).</summary>
        internal static bool IsActive(string id)
            => id != null && _entries.ContainsKey(id) && !TraumaBotFall.IsHeld(id) && !TraumaState.BlackoutTimers.ContainsKey(id) && !ConcussionBotShock.IsHeld(id);

        internal static bool TryBegin(Player bot, EImpactLevel lvl, float lateral, float longitudinal, bool allowDive, float now, bool noMove)
        {
            if (!Registered || bot == null || !ImpactReactionCfg.BotsEnabled) return false;
            if (noMove || lvl == EImpactLevel.Weak) return false;                                                      // bot não tem câmera/lean: fraco e tiro em sequência (trava de movimento) não fazem nada
            string id = bot.ProfileId;
            BotOwner bo = bot.AIData?.BotOwner;
            if (bo == null || id == null || _entries.ContainsKey(id)) return false;                                   // uma reação por vez
            if (TraumaBotFall.IsHeld(id) || TraumaState.BlackoutTimers.ContainsKey(id) || ConcussionBotShock.IsHeld(id)) return false;
            if (!TraumaBotFall.HasLayerFor(bot)) return false;                                                         // sem camada para este brain (boss etc.): sem reação
            if (bo.BotLay != null && bo.BotLay.IsLay) return false;                                                    // já deitado
            var e = new Entry { Bot = bot, Bo = bo, Lvl = lvl, BeginAt = now, EndAt = now + 8f };
            Vector3 fwd = bot.Transform.forward; fwd.y = 0f; e.Facing = fwd.sqrMagnitude > 1e-4f ? fwd.normalized : Vector3.forward;
            bool behind = longitudinal > 0f && Mathf.Abs(lateral) <= 0.5f;
            float var = ImpactReactionCfg.Variation;
            float turnDeg = Mathf.Clamp(ImpactReactionCfg.MaxTurnDegrees * Mathf.Abs(lateral) * ImpactReactionCfg.Intensity * (1f + Random.Range(-var, var)), 0f, 90f);
            bool turn = ImpactReactionCfg.TurnEnabled && lvl >= EImpactLevel.Medium && !behind && turnDeg >= 10f;
            e.DiveWanted = lvl == EImpactLevel.Strong && allowDive && ImpactReactionCfg.DiveEnabled && (turn || behind);
            if (turn)
            {
                e.TurnOn = true; e.TurnDeg = turnDeg; e.TurnTarget = bot.Rotation.x + Mathf.Sign(lateral) * turnDeg;
                e.TurnEndBy = now + turnDeg / Mathf.Max(1f, ImpactReactionCfg.TurnSpeed) + 0.7f;
            }
            if (!e.DiveWanted)
            {
                e.StepsCount = ImpactReactionCfg.StepsMedium;
                if (e.StepsCount > 0)
                {
                    if (turn) e.StepVec = new Vector2(0f, 1f);                                                         // depois do giro: "para a frente", freando
                    else
                    {
                        e.StepVec = new Vector2(Mathf.Abs(lateral) > 0.35f ? Mathf.Sign(lateral) : 0f, Mathf.Abs(longitudinal) > 0.35f ? Mathf.Sign(longitudinal) : 0f);
                        if (e.StepVec == Vector2.zero) e.StepVec = Mathf.Abs(lateral) >= Mathf.Abs(longitudinal) ? new Vector2(Mathf.Sign(lateral == 0f ? 1f : lateral), 0f) : new Vector2(0f, Mathf.Sign(longitudinal));
                    }
                    e.StepsPending = true;
                }
            }
            _entries[id] = e;
            return true;
        }

        /// <summary>Chumbos do mesmo disparo: só sobem o nível guardado (o plano do bot já foi traçado no 1º chumbo).</summary>
        internal static void Upgrade(string id, EImpactLevel lvl)
        {
            if (id != null && _entries.TryGetValue(id, out Entry e) && lvl > e.Lvl) e.Lvl = lvl;
        }

        /// <summary>Chamado pela lógica da camada a cada tick de IA enquanto ela está ativa. Tudo junto: o mergulho começa logo e o giro roda durante ele.</summary>
        internal static void Drive(BotOwner bo)
        {
            if (bo == null || !_entries.TryGetValue(bo.ProfileId, out Entry e)) return;
            float now = Time.time;
            Player bot = e.Bot;
            if (bot == null || bot.HealthController == null || !bot.HealthController.IsAlive) { _entries.Remove(bo.ProfileId); return; }
            try
            {
                bo.ShootData?.BlockFor(0.3f);                                                                          // ref: ShootData.cs:339 — sem tiro durante a reação
                float err = 0f;
                if (e.TurnOn)
                {
                    err = Mathf.Abs(Mathf.DeltaAngle(bot.Rotation.x, e.TurnTarget));
                    bo.Steering.LookToDirection(Quaternion.Euler(0f, e.TurnTarget, 0f) * Vector3.forward, ImpactReactionCfg.TurnSpeed); // ref: BotSteering.cs:118
                    if (err < 8f || now >= e.TurnEndBy) { e.TurnOn = false; e.Facing = Quaternion.Euler(0f, e.TurnTarget, 0f) * Vector3.forward; }
                }
                else if (!e.Laid) bo.Steering.LookToDirection(e.Facing, ImpactReactionCfg.TurnSpeed);                  // mantém o corpo virado durante os passos

                if (!e.StepsStarted && !e.Laid) bo.Mover?.MovementPause(0.2f);                                          // ref: BotMover.cs:392 — parado até os passos/mergulho

                // mergulho: começa logo (o animador ainda está em pé), o giro continua durante ele
                if (e.DiveWanted && !e.DiveDone && now - e.BeginAt >= 0.08f)
                {
                    e.DiveDone = true;
                    bo.Mover?.Stop();                                                                                  // ref: BotMover.cs:406
                    if (TraumaPose.BotStumbleDown(bot))                                                                // CanForcePose + BotLay.IsLay + PlayDive (mesmo caminho do tropeço 032)
                    {
                        e.Laid = true; e.HoldEnd = now + ConcussionMoveCfg.BotGroundHold; e.NextReassert = now + 0.25f;
                        TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Impacto] bot {bo.ProfileId} mergulhou; retido {ConcussionMoveCfg.BotGroundHold:0.#}s");
                    }
                    else e.DiveWanted = false;
                }
                if (e.Laid)
                {
                    bo.Mover?.MovementPause(0.5f);
                    if (now >= e.NextReassert)
                    {
                        e.NextReassert = now + 0.25f;
                        if (bo.BotLay != null && !bo.BotLay.IsLay) bo.BotLay.IsLay = true;
                    }
                }

                // passos: no meio do giro (ou já, sem giro)
                if (e.StepsPending && !e.StepsStarted && (!e.TurnOn || err <= e.TurnDeg * 0.55f))
                {
                    e.StepsStarted = true;
                    Vector3 face = e.TurnOn ? Quaternion.Euler(0f, e.TurnTarget, 0f) * Vector3.forward : e.Facing;
                    Vector3 right = new Vector3(face.z, 0f, -face.x);
                    Vector3 dir = face * e.StepVec.y + right * e.StepVec.x;
                    if (dir.sqrMagnitude > 1e-4f)
                    {
                        Vector3 dest = bot.Position + dir.normalized * (0.45f * e.StepsCount);
                        if (NavMesh.SamplePosition(dest, out NavMeshHit hit, 1.0f, NavMesh.AllAreas))
                        {
                            bo.Mover.Sprint(false);
                            bo.Mover.GoToPoint(hit.position, false, 0.25f, false, false, false, true);                  // ref: BotMover.cs:496
                        }
                    }
                    e.StepsEnd = now + e.StepsCount * ImpactReactionCfg.LateralStepSeconds;
                }
                if (e.StepsStarted && e.StepsPending && now >= e.StepsEnd) { e.StepsPending = false; bo.Mover.Stop(); }

                bool diving = e.DiveWanted && (!e.DiveDone || now < e.HoldEnd);
                if (!e.TurnOn && !diving && !e.StepsPending) Finish(e);
            }
            catch (System.Exception ex)
            {
                ImpactReactionLog.Fail("bot.Drive", ex);
                Finish(e);
            }
        }

        private static void Finish(Entry e)
        {
            if (e.Bo != null)
            {
                try { if (e.Laid && e.Bo.BotLay != null) e.Bo.BotLay.IsLay = false; }                                   // levanta, como o ConcussionBotShock.Release
                catch { /* bot destruído no meio: melhor esforço */ }
            }
            if (e.Bot != null) _entries.Remove(e.Bot.ProfileId);
        }

        /// <summary>Stop() da camada: se foi preemptada (desmaio) com a reação ainda viva, encerra sem deixar o bot preso.</summary>
        internal static void OnStop(BotOwner bo)
        {
            if (bo != null && _entries.TryGetValue(bo.ProfileId, out Entry e) && (TraumaBotFall.IsHeld(bo.ProfileId) || TraumaState.BlackoutTimers.ContainsKey(bo.ProfileId))) _entries.Remove(bo.ProfileId);
        }

        /// <summary>Todo quadro (Plugin.Update): poucos bots; limpa entradas mortas ou vencidas (camada nunca ativada/preemptada).</summary>
        internal static void Sweep(float now)
        {
            if (_entries.Count == 0) return;
            _scratch.Clear();
            foreach (KeyValuePair<string, Entry> kv in _entries) _scratch.Add(kv.Key);
            for (int i = 0; i < _scratch.Count; i++)
            {
                if (!_entries.TryGetValue(_scratch[i], out Entry e)) continue;
                if (e.Bot == null || e.Bot.HealthController == null || !e.Bot.HealthController.IsAlive) { _entries.Remove(_scratch[i]); continue; }
                if (now >= e.EndAt) Finish(e);
            }
        }

        internal static void ResetAll() { _entries.Clear(); _scratch.Clear(); }
    }

    /// <summary>Camada BigBrain de prioridade 91 (acima do desmaio/queda, 90, e do SAIN, ≤ 80), registrada junto de TraumaDownedLayer (TraumaBotFall.RegisterLayerCore).</summary>
    internal class TraumaImpactLayer : CustomLayer
    {
        public TraumaImpactLayer(BotOwner botOwner, int priority) : base(botOwner, priority) { }
        public override string GetName() => "TraumaImpact";
        public override bool IsActive() => ImpactBotLayer.IsActive(BotOwner != null ? BotOwner.ProfileId : null);
        public override Action GetNextAction() => new Action(typeof(ImpactBotLogic), "TraumaImpact");
        public override bool IsCurrentActionEnding() => false;

        public override void Start()
        {
            try
            {
                BotOwner.ShootData?.EndShoot();
                BotOwner.AimingManager?.CurrentAiming?.LoseTarget();
                TraumaBotFall.TrySainClearActiveLayer(BotOwner); // estado stale do SAIN, como na camada do desmaio
            }
            catch (System.Exception ex) { ImpactReactionLog.Fail("TraumaImpactLayer.Start", ex); }
        }

        public override void Stop()
        {
            try { ImpactBotLayer.OnStop(BotOwner); }
            catch (System.Exception ex) { ImpactReactionLog.Fail("TraumaImpactLayer.Stop", ex); }
        }
    }

    internal class ImpactBotLogic : CustomLogic
    {
        public ImpactBotLogic(BotOwner botOwner) : base(botOwner) { }
        public override void Update(CustomLayer.ActionData data) => ImpactBotLayer.Drive(BotOwner);
    }
}
