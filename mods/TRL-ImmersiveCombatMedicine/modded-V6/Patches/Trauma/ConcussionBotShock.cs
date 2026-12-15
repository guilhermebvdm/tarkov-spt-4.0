using System.Collections.Generic;
using Comfort.Common;
using EFT;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Itens 033/032 — concussão em BOT (só no host: BotOwner local). Bots não têm efeito nativo nem medidor: a gravidade e a duração vêm do pico do
    /// gatilho × o multiplicador de intensidade de bots já existente (028), e o "cambaleio" é o próprio jeito do bot desorientado do 028 (anda-e-para,
    /// sem sprint, mira pior que melhora). O TROPEÇO (item 032): um sorteio por concussão; o bot vai ao chão e fica RETIDO (padrão 2 s), depois é solto.
    /// Sem balanço de mãos nem atraso de arma em bots.
    /// </summary>
    internal static class ConcussionBotShock
    {
        private sealed class Hold
        {
            public Player Bot;
            public float ReleaseAt;
            public float NextReassert;
        }

        private static readonly Dictionary<string, Hold> _holds = new Dictionary<string, Hold>();
        private static readonly List<string> _scratch = new List<string>();

        internal static int ResidualCount => _holds.Count;
        /// <summary>Item 035: o bot está retido no chão pelo tropeço da concussão (uma reação/inércia por vez).</summary>
        internal static bool IsHeld(string id) => id != null && _holds.ContainsKey(id);

        internal static void Apply(Player bot, float peak, float duration, EShockKind kind)
        {
            if (bot == null || !bot.IsAI || bot.IsYourPlayer) return;     // AP-02
            BotOwner bo = bot.AIData?.BotOwner;
            if (bo == null) return;                                         // espelho Fika / sem IA local
            if (!ConcussionTriggerCfg.BotsEnabled) return;
            bool forceStumble = kind == EShockKind.Test;                    // a tecla de teste mostra o tropeço
            float f = Mathf.Clamp01(peak);
            TraumaBotDaze.Begin(bot, Time.time, f);                         // multiplica durações e gravidade (item 028)
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Choque] bot {bot.ProfileId} concussionado tipo={kind} pico={peak:0.00} dur={duration:0.#}s");

            // tropeço: 1 sorteio por concussão (não por 3 s), com a mesma gravidade que o multiplicador de bots dá ao 028
            if (!ConcussionMoveCfg.StumbleEnabled) return;
            if (kind == EShockKind.Impact && ImpactReactionCfg.Enabled && ImpactReactionCfg.BotsEnabled && ImpactReactionCfg.StumbleBlockSeconds > 0f) return; // item 035: golpe na cabeça de bot — o mergulho é o da reação
            float severity = f * TRLImmersiveCombatMedicinePlugin.ConfigBotDazeIntensity.Value;
            if (!forceStumble && severity < ConcussionMoveCfg.StumbleThreshold) return;
            if (!forceStumble && Random.value * 100f >= ConcussionMoveCfg.StumbleChance) return;
            if (_holds.ContainsKey(bot.ProfileId)) return;                  // já deitado por este item
            if (ImpactBotLayer.IsBusy(bot.ProfileId)) return;               // item 035: uma reação de inércia por vez
            if (!TraumaPose.BotStumbleDown(bot)) return;
            float now = Time.time;
            _holds[bot.ProfileId] = new Hold { Bot = bot, ReleaseAt = now + ConcussionMoveCfg.BotGroundHold, NextReassert = now + 0.25f };
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Movimento] bot {bot.ProfileId} tropeçou; retido {ConcussionMoveCfg.BotGroundHold:0.#}s");
        }

        /// <summary>Chamado no TOPO de ConcussionMove.Tick: poucos bots; renova a retenção, re-aplica o "deitado" se o SAIN levantou e solta no prazo.</summary>
        internal static void TickAll(float now)
        {
            if (_holds.Count == 0) return;
            _scratch.Clear();
            _scratch.AddRange(_holds.Keys);
            for (int i = 0; i < _scratch.Count; i++)
            {
                if (!_holds.TryGetValue(_scratch[i], out Hold h)) continue;
                Player bot = h.Bot;
                BotOwner bo = (bot is null) ? null : bot.AIData?.BotOwner;
                if (bot is null || bo == null || bot.HealthController == null || !bot.HealthController.IsAlive) { _holds.Remove(_scratch[i]); continue; }

                if (now >= h.ReleaseAt)
                {
                    Release(bot, bo);
                    _holds.Remove(_scratch[i]);
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Movimento] bot {bot.ProfileId} solto do chão");
                    continue;
                }
                bo.Mover?.MovementPause(0.5f);   // ref: BotMover.cs:392 — não anda enquanto retido
                bo.ShootData?.BlockFor(0.3f);    // ref: ShootData.cs:339
                if (now >= h.NextReassert)
                {
                    h.NextReassert = now + 0.25f;
                    if (bo.BotLay != null) { if (!bo.BotLay.IsLay) bo.BotLay.IsLay = true; }
                    else if (!bot.MovementContext.IsInPronePose) bot.MovementContext.IsInPronePose = true; // o SAIN pode ter levantado o bot: deita de novo
                }
            }
        }

        private static void Release(Player bot, BotOwner bo)
        {
            try
            {
                if (bo.BotLay != null) bo.BotLay.IsLay = false;
                else if (bot.MovementContext != null) bot.MovementContext.IsInPronePose = false;
            }
            catch { /* bot destruído no meio: melhor esforço */ }
        }

        /// <summary>Tecla de teste (avançada): aplica a concussão completa ao bot sob a mira (raycast de 100 m) ou, senão, ao IsAI mais próximo até 30 m.</summary>
        internal static void TestKey(Player me)
        {
            Player target = PickBotTarget(me);
            if (target == null) { TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Movimento] teste de bot: nenhum bot sob a mira nem até 30 m"); return; }
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Movimento] teste de bot: alvo {target.ProfileId}");
            Apply(target, 1f, 8f, EShockKind.Test);
        }

        /// <summary>Bot sob a mira (raycast de 100 m) ou, senão, o IsAI vivo mais próximo até 30 m. Usado pelas teclas de teste (032 e 035).</summary>
        internal static Player PickBotTarget(Player me)
        {
            GameWorld gw = Singleton<GameWorld>.Instance;
            if (gw == null || me == null) return null;
            Player target = null;
            try
            {
                Camera cam = CameraClass.Instance != null ? CameraClass.Instance.Camera : null;
                if (cam == null) cam = Camera.main;
                if (cam != null && Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, 100f, LayerMaskClass.HighPolyWithTerrainMask))
                {
                    IPlayerOwner owner = gw.GetAlivePlayerBridgeByCollider(hit.collider);
                    Player p = owner != null ? owner.iPlayer as Player : null;
                    if (p != null && p.IsAI && !p.IsYourPlayer && p.HealthController != null && p.HealthController.IsAlive) target = p;
                }
            }
            catch { target = null; }
            if (target == null)
            {
                float best = 30f * 30f;
                var list = gw.AllAlivePlayersList;
                for (int i = 0; i < list.Count; i++)
                {
                    Player p = list[i];
                    if (p == null || !p.IsAI || p.IsYourPlayer) continue;
                    float d = (p.Position - me.Position).sqrMagnitude;
                    if (d < best) { best = d; target = p; }
                }
            }
            return target;
        }

        internal static void ResetAll()
        {
            _holds.Clear(); // o estado dos bots (028) é desfeito por TraumaBotDaze.ResetAll; mundo morto: sem soltura
            _scratch.Clear();
        }
    }
}
