using System.Collections.Generic;
using EFT;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    internal enum EImpactLevel { None = 0, Weak = 1, Medium = 2, Strong = 3 }

    /// <summary>Registro por alvo (jogador local ou bot); reaproveitado; limpo no fim da raid.</summary>
    internal sealed class ImpactRecord
    {
        internal int FireIndex = -1, Shooter, Pellets;
        internal float Score, FirstAt, NextAllowedAt, NextDiveAt;
        internal bool Active; internal float LastHitAt = -999f, MoveLockUntil, LastReactAt = -999f; internal int Chain; // último golpe que contou (cabeça ou reação iniciada): bloqueia o tropeço do 032
    }

    /// <summary>
    /// Item 035 — núcleo da reação direcional ao impacto: nível (região × munição − blindagem), direção do empurrão, pausa por alvo, contagem de chumbos por disparo,
    /// teto de bots e log de custo. Chamado pelo Postfix de Player.ApplyDamageInfo (ImpactReactionPatch) e pela explosão (ConcussionExplosionPatch).
    /// Não aloca por golpe; o custo (Stopwatch) só vira log no fim da raid.
    /// </summary>
    internal static class ImpactReaction
    {
        private static readonly Dictionary<string, ImpactRecord> _records = new Dictionary<string, ImpactRecord>(16);
        internal static long Checked, Reacted; internal static double TotalMs;
        private static int _diagLocal, _diagBot;

        internal static void OnHit(Player p, in DamageInfoStruct di, EBodyPart part)
        {
            if (di.DamageType != EDamageType.Bullet) return; // faca, fragmento e explosão: o mapeamento é outro (explosão = zona do item 033)
            bool local = p.IsYourPlayer;
            if (local) { if (!PlayerGate.IsActive(p)) return; }
            else
            {
                if (!p.IsAI || !ImpactReactionCfg.BotsEnabled || p.AIData?.BotOwner == null) return;                  // AP-02: bot só com BotOwner local; espelho FIKA não reage
                if (ImpactBotLayer.Count >= ImpactReactionCfg.BotMaxReacting && !ImpactBotLayer.IsBusy(p.ProfileId)) return; // teto de bots reagindo
                if (ImpactPlayerDriver.LocalValid && (p.Position - ImpactPlayerDriver.LocalPosition).sqrMagnitude > ImpactReactionCfg.BotRangeSqr) return; // alvo longe
            }
            if (part == EBodyPart.Head && ImpactReactionCfg.StumbleBlockSeconds > 0f) NoteHit(p.ProfileId, Time.time);               // golpe na cabeça: o tropeço da concussão espera (decisão do usuário)
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); Checked++;
            AmmoTier tier = ImpactTiers.Of(di.SourceId);                                                              // UMA consulta por golpe
            if (tier.Kind == EAmmoKind.None) { TotalMs += Elapsed(t0); return; }
            int armor = ImpactTiers.ArmorClass(p, in di);
            int shooter = di.Player?.iPlayer?.ProfileId?.GetHashCode() ?? 0;                                           // o contador de multiprojétil é global do calculador: o atirador entra na chave
            // Direção do empurrão = direção da BALA. O FIKA reconstrói o golpe no cliente da vítima só com Direction/HitPoint (DamagePacket) — MasterOrigin e FireIndex
            // chegam ZERADOS; usar HitPoint − MasterOrigin virava "do ponto (0,0,0) do mapa até o impacto" (direção fixa no mundo, v1.22–1.24.1). Direction vale no host e no cliente.
            Vector3 v = di.Direction;
            if (v.sqrMagnitude < 1e-4f && di.MasterOrigin != Vector3.zero) v = di.HitPoint - di.MasterOrigin;          // reserva: só se a origem existe

            if (ImpactReactionCfg.DiagLog && (local ? _diagLocal < 4 : _diagBot < 4))                                  // PA-01-11 passo 0: diagnóstico temporário
            {
                if (local) _diagLocal++; else _diagBot++;
                PushFrame(v, p, out float dl, out float dg);
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                    $"[Impacto-diag] alvo={(local ? "local" : "bot")} tipo={p.GetType().Name} parte={part} dir={di.Direction} origem={di.MasterOrigin} ponto={di.HitPoint} disparo={di.FireIndex} " +
                    $"municao={di.SourceId} kind={tier.Kind} energia={tier.EnergyJ:0}J blindagem={armor} lateral={dl:0.00} longitudinal={dg:0.00}");
            }
            Core(p, local, part, tier.Kind, armor, di.FireIndex, shooter, v, Time.time);
            TotalMs += Elapsed(t0);
        }

        /// <summary>Caminho comum do golpe real e do simulado: pausa, chumbos do mesmo disparo, nível, início da reação. Devolve se a reação começou.</summary>
        private static bool Core(Player p, bool local, EBodyPart part, EAmmoKind kind, int armor, int fireIndex, int shooter, Vector3 v, float now)
        {
            string id = p.ProfileId;
            if (TraumaState.LastFaintAt.TryGetValue(id, out float lf) && now - lf < 0.1f) return false;               // o desmaio deste mesmo golpe prevalece
            if (!_records.TryGetValue(id, out ImpactRecord r)) _records[id] = r = new ImpactRecord();

            // chumbos do MESMO disparo: o primeiro dispara, os seguintes só elevam (sem espera)
            if (kind == EAmmoKind.Pellet && r.Active && r.FireIndex == fireIndex && r.Shooter == shooter && now - r.FirstAt < 0.15f)
            {
                r.Pellets++;
                r.Score = Mathf.Max(r.Score, Score(kind, part, armor, r.Pellets));
                EImpactLevel up = ToLevel(r.Score);
                if (local) ImpactPlayerDriver.Upgrade(up); else ImpactBotLayer.Upgrade(id, up);
                return false;
            }
            if (now < r.NextAllowedAt) return false;                                                                   // pausa por alvo
            float score = Score(kind, part, armor, 1);
            EImpactLevel lvl = ToLevel(score);
            if (lvl == EImpactLevel.None) return false;
            PushFrame(v, p, out float lateral, out float longitudinal);
            bool allowDive = now >= r.NextDiveAt;
            bool noMove = now < r.MoveLockUntil;                                                                       // uma arrancada por vez: tiros em sequência só dão susto de câmera
            int chain = now - r.LastReactAt < 1.5f ? r.Chain + 1 : 0;                                                  // tiros seguidos: cada um menor (o corpo se acostuma)
            float scale = (part == EBodyPart.Head ? 1f : 0.6f) / (1f + 0.6f * chain);                                  // peito = susto menor que cabeça
            bool started = local
                ? ImpactPlayerDriver.TryBegin(p, lvl, lateral, longitudinal, allowDive, now, scale, noMove)
                : ImpactBotLayer.TryBegin(p, lvl, lateral, longitudinal, allowDive, now, noMove);
            if (!started) return false;
            r.Chain = chain; r.LastReactAt = now;
            if (lvl >= EImpactLevel.Medium && !noMove && ImpactReactionCfg.MoveLockoutSeconds > 0f) r.MoveLockUntil = now + ImpactReactionCfg.MoveLockoutSeconds;
            r.LastHitAt = now;
            r.FireIndex = fireIndex; r.Shooter = shooter; r.Pellets = 1; r.Score = score; r.FirstAt = now; r.Active = true;
            r.NextAllowedAt = now + ImpactReactionCfg.CooldownSeconds;
            if (lvl == EImpactLevel.Strong && allowDive && ImpactReactionCfg.DiveEnabled) r.NextDiveAt = now + ImpactReactionCfg.DiveCooldownSeconds;
            Reacted++;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Impacto] {(local ? "jogador" : "bot " + id)} nivel={lvl} parte={part} kind={kind} blindagem={armor} pont={score:0.00} lateral={lateral:0.00} long={longitudinal:0.00}");
            return true;
        }

        private static void NoteHit(string id, float now)
        {
            if (!_records.TryGetValue(id, out ImpactRecord r)) _records[id] = r = new ImpactRecord();
            r.LastHitAt = now;
        }

        /// <summary>Item 032 × 035: houve tiro com reação (ou golpe na cabeça) neste alvo há pouco? O tropeço da concussão espera (o mergulho do tiro é o da reação).</summary>
        internal static bool HitRecently(string id, float now)
            => ImpactReactionCfg.Enabled && ImpactReactionCfg.StumbleBlockSeconds > 0f && id != null && _records.TryGetValue(id, out ImpactRecord r) && now - r.LastHitAt < ImpactReactionCfg.StumbleBlockSeconds;

        /// <summary>Explosão: o nível vem da zona da concussão (item 033) e o empurrão é para longe do ponto da explosão.</summary>
        internal static void OnExplosion(Player p, Vector3 explosionPos, EImpactLevel lvl)
        {
            if (!ImpactReactionCfg.Enabled || !ImpactReactionCfg.ExplosionsEnabled || lvl == EImpactLevel.None || p == null) return;
            bool local = p.IsYourPlayer;
            if (local) { if (!PlayerGate.IsActive(p)) return; }
            else if (!p.IsAI || !ImpactReactionCfg.BotsEnabled || p.AIData?.BotOwner == null) return;
            string id = p.ProfileId;
            float now = Time.time;
            if (TraumaState.LastFaintAt.TryGetValue(id, out float lf) && now - lf < 0.1f) return;
            if (!local && ImpactBotLayer.Count >= ImpactReactionCfg.BotMaxReacting && !ImpactBotLayer.IsBusy(id)) return;
            if (!_records.TryGetValue(id, out ImpactRecord r)) _records[id] = r = new ImpactRecord();
            if (now < r.NextAllowedAt) return;
            Vector3 v = p.Position - explosionPos;
            PushFrame(v, p, out float lateral, out float longitudinal);
            bool allowDive = now >= r.NextDiveAt;
            bool noMoveX = now < r.MoveLockUntil;
            bool started = local
                ? ImpactPlayerDriver.TryBegin(p, lvl, lateral, longitudinal, allowDive, now, 1f, noMoveX)
                : ImpactBotLayer.TryBegin(p, lvl, lateral, longitudinal, allowDive, now, noMoveX);
            if (!started) return;
            if (lvl >= EImpactLevel.Medium && !noMoveX && ImpactReactionCfg.MoveLockoutSeconds > 0f) r.MoveLockUntil = now + ImpactReactionCfg.MoveLockoutSeconds;
            r.Active = false; r.NextAllowedAt = now + ImpactReactionCfg.CooldownSeconds;
            if (lvl == EImpactLevel.Strong && allowDive && ImpactReactionCfg.DiveEnabled) r.NextDiveAt = now + ImpactReactionCfg.DiveCooldownSeconds;
            Reacted++;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Impacto] explosão {(local ? "jogador" : "bot " + id)} nivel={lvl} lateral={lateral:0.00} long={longitudinal:0.00}");
        }

        /// <summary>
        /// Direção do empurrão em relação à frente do alvo, só a componente horizontal. lateral &gt; 0 = o empurrão vai para a direita (o tiro veio da esquerda);
        /// longitudinal &lt; 0 = vai para trás (tiro de frente); &gt; 0 = vai para a frente (tiro de trás). O vetor v é o sentido do movimento da bala (origem → alvo).
        /// </summary>
        internal static void PushFrame(Vector3 v, Player p, out float lateral, out float longitudinal)
        {
            v.y = 0f;
            if (v.sqrMagnitude < 1e-4f) { lateral = longitudinal = 0f; return; }
            v.Normalize();
            Vector3 fwd = p.Transform.forward; fwd.y = 0f;
            if (fwd.sqrMagnitude < 1e-4f) { lateral = longitudinal = 0f; return; }
            fwd.Normalize();
            Vector3 right = new Vector3(fwd.z, 0f, -fwd.x);
            lateral = Vector3.Dot(v, right);
            longitudinal = Vector3.Dot(v, fwd);
        }

        /// <summary>Pontuação: base (região × munição) menos 0,25 × classe da blindagem que absorveu (piso 0,5 — "nunca zera"). Chumbos: o nível sobe com a contagem do mesmo disparo.</summary>
        private static float Score(EAmmoKind kind, EBodyPart part, int armorClass, int pellets)
        {
            float baseScore;
            switch (kind)
            {
                case EAmmoKind.Heavy:
                case EAmmoKind.Slug: baseScore = 3.0f; break;                                                          // aprovado: escopeta de qualquer munição e ≥ 3000 J = forte
                case EAmmoKind.Pellet:
                    baseScore = pellets >= ImpactReactionCfg.PelletsForStrong ? 3.0f : pellets >= ImpactReactionCfg.PelletsForMedium ? 1.5f : 0.8f; break; // um chumbo isolado nunca passa do fraco
                default: baseScore = part == EBodyPart.Head ? 1.5f : 0.8f; break;                                      // bala comum: cabeça = médio; tronco = fraco
            }
            return Mathf.Max(0.5f, baseScore - 0.25f * armorClass);
        }

        internal static EImpactLevel ToLevel(float s)
            => s >= ImpactReactionCfg.CutStrong ? EImpactLevel.Strong : s >= ImpactReactionCfg.CutMedium ? EImpactLevel.Medium : s >= 0.5f ? EImpactLevel.Weak : EImpactLevel.None;

        private static double Elapsed(long t0) => (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;

        /// <summary>Início E fim de raid (TraumaState.ResetAll) — idempotente (AP-01).</summary>
        internal static void ResetAll()
        {
            if (Checked > 0 && ImpactReactionCfg.DiagLog)
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Impacto] resumo: golpes checados={Checked} reações={Reacted} custo total={TotalMs:0.0} ms");
            _records.Clear(); Checked = Reacted = 0; TotalMs = 0; _diagLocal = _diagBot = 0;
            ImpactTiers.ResetAll();
            ImpactPlayerDriver.ResetAll();
            ImpactBotLayer.ResetAll();
        }
    }
}
