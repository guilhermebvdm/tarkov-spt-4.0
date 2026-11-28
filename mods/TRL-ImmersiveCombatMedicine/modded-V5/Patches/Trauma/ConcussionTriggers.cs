using System;
using System.Diagnostics;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 033 — gatilhos automáticos da concussão. Todos passam pelo efeito NATIVO (DoContusion) por um helper único (ApplyNative), que empilha o
    /// ticket do tipo ANTES da chamada: o ícone existe e os remédios funcionam do mesmo jeito.
    /// </summary>
    internal static class ConcussionTriggers
    {
        /// <summary>true só DENTRO do nosso DoContusion: o Prefix do DoContusion deixa passar a chamada nossa e cancela a nativa da explosão.</summary>
        internal static bool OursBypass;
        internal static void ApplyNative(ActiveHealthController ahc, float duration, float strength, EShockKind kind)
        {
            if (ahc == null) return;
            ConcussionShockMeter.PushTicket(kind, strength, duration);
            OursBypass = true;
            try { ahc.DoContusion(duration, strength); } // ignora se !IsAlive/DamageCoeff<=0 (vanilla): o ticket vence sozinho em 1 s
            finally { OursBypass = false; }
        }

        /// <summary>Chamada rara (DoContusion): olha a pilha por Stimulator (efeito colateral de estimulante, ActiveHealthController.cs:2279/2941).</summary>
        internal static bool CallerIsStimulator()
        {
            try
            {
                var st = new StackTrace(2, false);
                int n = Math.Min(st.FrameCount, 6);
                for (int i = 0; i < n; i++)
                    if (st.GetFrame(i)?.GetMethod()?.DeclaringType?.Name == "Stimulator") return true;
            }
            catch { /* melhor esforço */ }
            return false;
        }

        internal static bool IsLocalAhc(ActiveHealthController a)
            => a != null && ReferenceEquals(a, Singleton<GameWorld>.Instance?.MainPlayer?.ActiveHealthController);

        // ------------------------------------------------------------------ tiro/golpe na cabeça (chamado pelo 2º Postfix de ApplyDamageInfo)
        internal static void OnHeadHit(Player p, float total, EDamageType type)
        {
            if (!ConcussionTriggerCfg.Enabled || !ConcussionTriggerCfg.HeadHitEnabled || total < ConcussionTriggerCfg.HeadMinDamage) return;
            // explosão e fragmento de granada: a concussão vem da zona da explosão (não conta duas vezes)
            if (type == EDamageType.Explosion || type == EDamageType.GrenadeFragment || type == EDamageType.Landmine) return;
            // ref: CR-01-07 — mesmo critério da explosão e da queda (desmaiado AGORA); FaintedPlayerIds inclui os 5 s de graça depois de acordar
            if (TraumaState.BlackoutTimers.ContainsKey(p.ProfileId) || (p.IsYourPlayer && (TraumaState.IsFainted || PlayerGate.IsDowned(p)))) return; // desmaio prevalece
            float peak = Mathf.Min(ConcussionTriggerCfg.MaxPerHit, 0.25f + 0.5f * Mathf.Min(1f, total / 50f)); // provisório
            if (HasProtectiveHelmet(p)) peak *= 1f - ConcussionTriggerCfg.HelmetReduction;
            if (peak <= 0.02f) return;
            float dur = Mathf.Lerp(3f, 12f, Mathf.Clamp01(peak / 0.8f));
            if (p.IsYourPlayer) ApplyNative(p.ActiveHealthController, dur, peak, EShockKind.Impact);
            else if (p.IsAI && ConcussionTriggerCfg.BotsEnabled) ConcussionBotShock.Apply(p, peak, dur, EShockKind.Impact);
        }

        /// <summary>Capacete "com proteção balística": item do slot de cabeça que tem ArmorComponent (bonés e chapéus sem proteção não contam).</summary>
        internal static bool HasProtectiveHelmet(Player p)
        {
            try
            {
                Item head = p.Equipment.GetSlot(EquipmentSlot.Headwear).ContainedItem; // ref: Player.cs:26064
                return head != null && head.GetItemComponent<ArmorComponent>() != null;
            }
            catch { return false; }
        }

        // ------------------------------------------------------------------ queda grande (ApplyDamageEvent do jogador local)
        private static IHealthController _boundHc;

        /// <summary>Barato, a cada Tick: liga ao controlador de saúde do jogador local (re-liga se o controlador mudar).</summary>
        internal static void Bind(Player me)
        {
            IHealthController hc = me != null ? me.HealthController : null;
            if (hc == null) { Unbind(); return; }
            if (ReferenceEquals(hc, _boundHc)) return;
            Unbind();
            _boundHc = hc;
            _boundHc.ApplyDamageEvent += OnDamage; // ref: IHealthController.cs:48 — desinscrito em Unbind (ResetAll)
        }

        internal static void Unbind()
        {
            if (_boundHc != null) _boundHc.ApplyDamageEvent -= OnDamage;
            _boundHc = null;
            _lastFallAt = -999f; // ref: CR-01-03
        }

        private static float _lastFallAt = -999f; // ref: CR-01-03

        private static void OnDamage(EBodyPart part, float damage, DamageInfoStruct info)
        {
            if (info.DamageType != EDamageType.Fall || !ConcussionTriggerCfg.Enabled || !ConcussionTriggerCfg.FallEnabled || damage < ConcussionTriggerCfg.FallMinDamage) return;
            Player me = Singleton<GameWorld>.Instance?.MainPlayer;
            if (me == null || TraumaState.IsFainted || PlayerGate.IsDowned(me)) return;
            // ref: CR-01-03 — o evento sai POR PARTE do corpo (Player.cs:28340): uma queda = uma concussão (ignora as demais partes do mesmo instante)
            if (Time.time - _lastFallAt < 0.25f) return;
            _lastFallAt = Time.time;
            float peak = Mathf.Min(ConcussionTriggerCfg.MaxPerHit, 0.2f + 0.6f * Mathf.Min(1f, damage / 60f)); // provisório
            float dur = Mathf.Lerp(3f, 10f, Mathf.Clamp01(peak / 0.8f));
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Choque] queda dano={damage:0.#} -> pico={peak:0.00} dur={dur:0.#}s");
            ApplyNative(me.ActiveHealthController, dur, peak, EShockKind.Fall);
        }
    }
}
