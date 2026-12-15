using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Item 028 — bot acorda desorientado (fase 1: não reage e cambaleia; fase 2: mira péssima que melhora aos poucos).
    /// Só opera em bots deste processo (BotOwner != null: host/headless); humano e espelho Fika nunca entram (AP-02).
    /// Disparado por MainLoopPatch (despertar do bot) e conduzido pelo mesmo LateUpdate só enquanto houver entradas.</summary>
    internal static class TraumaBotDaze
    {
        // Causa própria de cap de velocidade (padrão 1000/1001 do 003/004; consumidores novos 1002+)
        internal const Player.ESpeedLimit DazeCause = (Player.ESpeedLimit)1002;

        private const float BlockPeriod = 0.3f;        // renovado a cada tick (BlockFor é "até agora+period")
        private const float RecoveryStep = 0.5f;       // passo da melhora de precisão (>=20 passos em 10 s => sem degrau)

        // Pior nível (TODO calibrar em jogo contra o AC "<=10% de acerto a 10 m" — valores iniciais, teste 3 da spec 028)
        private const float WorstPrecicing = 0.25f;      // BotLastBlindEffectModifierClass.PrecicingSpeedCoef
        private const float WorstAccuraty = 0.20f;       // AccuratySpeedCoef (SAIN lê em AimTimePatch.CalcAimTime)
        private const float WorstScatter = 5.0f;         // ScatteringCoef (SAIN também usa ScatteringCoef via Apply)
        private const float WorstPriorityScatter = 3.0f; // PriorityScatteringCoef
        private const float WorstTriggerDelay = 1.5f;    // TriggerDownDelay

        private sealed class Entry
        {
            internal Player Bot;
            internal string Id;
            internal Vector3 StartPos;      // PA-01-04: mede o deslocamento da fase 1
            internal float IdleEnd;         // fim da fase 1
            internal float RecoveryStart;   // = IdleEnd
            internal float RecoveryEnd;
            internal float Severity;        // expoente aplicado ao pior nível: min(intensity, 1)
            internal float NextStep;
            internal float NextStagger;
            internal bool IdleLogged;
            internal bool CapApplied;
            internal bool ModifApplied;
            internal BotLastBlindEffectModifierClass Modif; // UM objeto por entrada, reaproveitado a cada passo
        }

        private static readonly Dictionary<string, Entry> _entries = new Dictionary<string, Entry>();
        private static readonly List<string> _scratch = new List<string>(); // ResetAll itera sobre CÓPIA das chaves

        internal static int ActiveCount => _entries.Count;
        internal static int ResidualCount => _entries.Count; // item 020 (audit de resíduo)

        internal static bool IsInIdlePhase(string profileId, float now) =>
            profileId != null && _entries.TryGetValue(profileId, out Entry e) && now < e.IdleEnd;

        internal static void Begin(Player bot, float now) => Begin(bot, now, 1f);

        /// <summary>factor (0..1, item 033): escala a gravidade e as durações pelo pico da concussão (granada longe = bot pouco afetado).</summary>
        internal static void Begin(Player bot, float now, float factor)
        {
            try
            {
                if (bot == null || !bot.IsAI || bot.IsYourPlayer) return;            // AP-02
                BotOwner bo = bot.AIData?.BotOwner;
                if (bo == null) return;                                              // espelho Fika / sem IA local
                if (!TRLImmersiveCombatMedicinePlugin.ConfigBotDazeEnabled.Value) return;
                float m = TRLImmersiveCombatMedicinePlugin.ConfigBotDazeIntensity.Value * Mathf.Clamp01(factor);
                if (m <= 0f) return;                                                 // estado neutro: acorda como hoje

                string id = bot.ProfileId;
                if (_entries.TryGetValue(id, out Entry old)) End(old, "re-faint");   // AP-08: ciclo novo nunca herda estado

                float idle = Draw(TRLImmersiveCombatMedicinePlugin.ConfigBotDazeIdleMin.Value,
                                  TRLImmersiveCombatMedicinePlugin.ConfigBotDazeIdleMax.Value) * m;
                float rec = Draw(TRLImmersiveCombatMedicinePlugin.ConfigBotDazeRecMin.Value,
                                 TRLImmersiveCombatMedicinePlugin.ConfigBotDazeRecMax.Value) * m;
                var e = new Entry
                {
                    Bot = bot,
                    Id = id,
                    StartPos = bot.Position,
                    IdleEnd = now + idle,
                    RecoveryStart = now + idle,
                    RecoveryEnd = now + idle + rec,
                    Severity = Mathf.Min(m, 1f),
                    NextStep = now + idle,
                    NextStagger = now,
                    Modif = new BotLastBlindEffectModifierClass()                    // ref: BotLastBlindEffectModifierClass.cs
                };
                _entries[id] = e;
                bot.OnPlayerDeadOrUnspawn += OnBotGone;                              // ref: Player.cs:25510 (+= / -= simétrico)
                ApplySpeedCap(e);
                SuppressIdle(bo, e, now);                                            // PA-01-02: bloqueio JÁ no frame do despertar
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                    $"[Daze] bot {id} desorientado idle={idle:0.#}s recuperacao={rec:0.#}s intensidade={m:0.##}");
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Daze] Begin: {ex.Message}");
            }
        }

        internal static void Tick(Player bot, float now)
        {
            try
            {
                if (!_entries.TryGetValue(bot.ProfileId, out Entry e) || !ReferenceEquals(e.Bot, bot)) return; // AP-08
                BotOwner bo = bot.AIData?.BotOwner;
                if (bo == null) { End(e, "sem BotOwner"); return; }

                if (now < e.IdleEnd) { SuppressIdle(bo, e, now); return; }

                if (!e.IdleLogged)                                                   // PA-01-04: evidência para o teste "<= 3 m"
                {
                    e.IdleLogged = true;
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                        $"[Daze] bot {e.Id} fim da fase 1 deslocamento={(bot.Position - e.StartPos).magnitude:0.##}m");
                }
                if (e.CapApplied) RemoveSpeedCap(e);                                 // fase 2: velocidade normal
                if (now >= e.RecoveryEnd) { End(e, "recuperado"); return; }
                if (now < e.NextStep) return;

                e.NextStep = now + RecoveryStep;
                float s = Mathf.Clamp01((now - e.RecoveryStart) / Mathf.Max(0.01f, e.RecoveryEnd - e.RecoveryStart));
                float f = (1f - s) * e.Severity;                                     // 1->0 ao longo da recuperação (log-linear)
                var settings = bo.Settings?.Current;                                 // PA-01-01: sem nomear o tipo ofuscado (conceito: BotCurrentSettings)
                if (settings == null) { End(e, "sem Settings.Current"); return; }
                if (e.ModifApplied) settings.Dismiss(e.Modif);                       // ref: GClass615.cs:133
                Set(e.Modif, f);
                settings.Apply(e.Modif);                                             // ref: GClass615.cs:107 (sem timer: duração -1)
                e.ModifApplied = true;
            }
            catch (Exception ex)
            {
                // ref: CR-01-03 — encerra a entrada deste bot (restaura valores): no máx. 1 linha de erro, nunca 60×/s
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Daze] Tick: {ex.Message}");
                try
                {
                    if (bot != null && _entries.TryGetValue(bot.ProfileId, out Entry bad)) End(bad, "erro no Tick");
                }
                catch (Exception ex2)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Daze] Tick/End: {ex2.Message}");
                }
            }
        }

        /// <summary>Supressão da fase 1 — chamada no Begin (frame do despertar) e em TODO Tick (PA-01-02/03).</summary>
        private static void SuppressIdle(BotOwner bo, Entry e, float now)
        {
            bo.ShootData?.BlockFor(BlockPeriod);                                     // ref: ShootData.cs:339
            bo.Mover?.SprintPause(BlockPeriod);                                      // ref: BotMover.cs:412
            bo.AimingManager?.CurrentAiming?.LoseTarget();                           // ref: BotAimingClass.cs:377 — todo tick (poucos bots; custo desprezível)
            if (now >= e.NextStagger && !ImpactBotLayer.IsBusy(e.Id))                // anda-e-para irregular (item 035: não durante a reação ao impacto)
            {
                bo.Mover?.MovementPause(UnityEngine.Random.Range(0.3f, 0.8f));       // ref: BotMover.cs:392
                e.NextStagger = now + UnityEngine.Random.Range(0.8f, 1.8f);
            }
        }

        // Pior nível ^ f  (f=0 => 1.0 neutro). Escala log-linear => passos ~constantes em %.
        private static void Set(BotLastBlindEffectModifierClass m, float f)
        {
            m.PrecicingSpeedCoef = Mathf.Pow(WorstPrecicing, f);
            m.AccuratySpeedCoef = Mathf.Pow(WorstAccuraty, f);
            m.ScatteringCoef = Mathf.Pow(WorstScatter, f);
            m.PriorityScatteringCoef = Mathf.Pow(WorstPriorityScatter, f);
            m.TriggerDownDelay = Mathf.Pow(WorstTriggerDelay, f);
            // demais campos ficam 1f (neutros)
        }

        /// <summary>IDEMPOTENTE (PA-01-09): Tick, morte e ResetAll podem chamar; a 2ª chamada não encontra nada a desfazer.</summary>
        private static void End(Entry e, string why)
        {
            if (e == null) return;
            if (_entries.TryGetValue(e.Id, out Entry cur) && ReferenceEquals(cur, e)) _entries.Remove(e.Id); // nunca remove entrada NOVA do mesmo id
            try
            {
                var s = e.Bot?.AIData?.BotOwner?.Settings?.Current;
                if (e.ModifApplied && s != null) s.Dismiss(e.Modif);                 // ref: GClass615.cs:133
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Daze] Dismiss {e.Id}: {ex.Message}");
            }
            e.ModifApplied = false;
            if (e.CapApplied) RemoveSpeedCap(e);
            try { if (!(e.Bot is null)) e.Bot.OnPlayerDeadOrUnspawn -= OnBotGone; } catch { /* bot destruído */ }
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Daze] bot {e.Id} fim ({why}) — valores restaurados");
        }

        private static void OnBotGone(Player p)
        {
            try
            {
                if (p is null) return;
                if (_entries.TryGetValue(p.ProfileId, out Entry e)) End(e, "bot morto/despawn");
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Daze] OnBotGone: {ex.Message}");
            }
        }

        /// <summary>Início e fim de raid (TraumaState.ResetAll). Itera sobre CÓPIA das chaves porque End remove do dicionário.</summary>
        internal static void ResetAll()
        {
            if (_entries.Count == 0) return;
            _scratch.Clear();
            _scratch.AddRange(_entries.Keys);
            for (int i = 0; i < _scratch.Count; i++)
            {
                if (_entries.TryGetValue(_scratch[i], out Entry e)) End(e, "reset");
            }
            _scratch.Clear();
            _entries.Clear();
        }

        private static void ApplySpeedCap(Entry e)
        {
            MovementContext mc = e.Bot != null ? e.Bot.MovementContext : null;      // fake-null da Unity coberto por ==
            if (mc == null) return;
            float pct = TRLImmersiveCombatMedicinePlugin.ConfigBotDazeStaggerPercent.Value;
            float cap = Mathf.Clamp01(pct / 100f) * mc.MaxSpeed;                     // ref: MovementContext.cs:910 (baseline composto)
            mc.RemoveStateSpeedLimit(DazeCause);                                     // Add é no-op com causa existente (MovementContext.cs:1672-1679)
            mc.AddStateSpeedLimit(cap, DazeCause);                                   // ref: MovementContext.cs:1672 (min-composição)
            mc.EnableSprint(false);                                                  // corta sprint em curso (padrão TraumaSpeedCap.cs:45)
            e.CapApplied = true;
        }

        private static void RemoveSpeedCap(Entry e)
        {
            MovementContext mc = e.Bot != null ? e.Bot.MovementContext : null;
            if (mc != null) mc.RemoveStateSpeedLimit(DazeCause);                     // ref: MovementContext.cs:1790
            e.CapApplied = false;
        }

        private static float Draw(float a, float b) => UnityEngine.Random.Range(Mathf.Min(a, b), Mathf.Max(a, b));
    }
}
