using System.Collections.Generic;
using System.Text;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Tipo da fonte de choque. Define a proteção (headset só em Acoustic/Relapse) e, no 034, a contagem do acúmulo.</summary>
    internal enum EShockKind { Other, Acoustic, Impact, Fall, Wake, Test, Aggravation, Pulse, Relapse, Flash, Rebound }

    /// <summary>
    /// Item 033 — medidor de choque ÚNICO do jogador local. Cada concussão nativa vira uma fonte (Adopt); os gatilhos do ICM passam pelo
    /// efeito nativo (ConcussionTriggers.ApplyNative) e carregam o tipo por TICKET (o evento de início do efeito chega ~0,1 s depois do DoContusion).
    /// Saídas: VisualLevel, HearingLevel (abafamento/distorção/volume; headset só em fonte acústica), RingLevel (zunido; ignora NoRing) e MoveLevel
    /// (sem atenuação de analgésico/morfina). Estado estático LIMPO por ResetAll (AP-01).
    /// </summary>
    internal static class ConcussionShockMeter
    {
        private sealed class Source
        {
            public EShockKind Kind;
            public float Peak, Start, Duration;
            public float Atten = 1f;      // remédios (analgésico/morfina): só imagem e som
            public bool Counts = true;    // 034: Wake/Pulse/Aggravation não contam no acúmulo
            public bool NoRing;           // 031/034: Relapse não tem zunido
            public IEffect Native;        // efeito nativo (ícone / ForceResidue); null nas fontes só nossas (teste, rebote)
            public float SoftStart = -1f; // fim suave pedido pela tecla de teste
        }

        /// <summary>Cauda do zunido (item 031): sobrevive à fonte. Duração = a da fonte × "Ring Tail Multiplier"; só fontes acústicas levam a redução do headset.</summary>
        private sealed class RingSrc
        {
            public float Peak, Start, Duration, SoftStart = -1f;
            public bool Acoustic, Test;
        }

        private struct Ticket { public EShockKind Kind; public float Strength, Work, ExpiresAt; }

        private static readonly List<Source> _sources = new List<Source>(8);
        private static readonly List<Ticket> _tickets = new List<Ticket>(4);
        private static readonly List<RingSrc> _ring = new List<RingSrc>(8);
        private static float _episodePeak, _lastLog, _heldAccum;
        private static float _leadStart = -1f, _leadDur, _leadLevel; // 027: concussão visual antes de escurecer (só imagem, fora das fontes)
        private const float LeadPeak = 0.9f;

        // saídas (atualizadas 1x por Tick)
        internal static float VisualLevel, HearingLevel, RingLevel, MoveLevel;
        /// <summary>O que o jogador SENTE (com máscara/atenuação), sem o acréscimo do esforço: limiar do desmaio por esforço (034).</summary>
        internal static float BaseLevel;
        /// <summary>Acréscimo do esforço (034): soma aos níveis visual, sonoro e de movimento (não ao zunido). Escrito por ConcussionEffort.</summary>
        internal static float Extra;

        internal static int LiveSourceCount => _sources.Count;
        /// <summary>Fontes que formam um EPISÓDIO de concussão (o rebote da adrenalina fica de fora).</summary>
        internal static int EpisodeSourceCount { get { int n = 0; for (int i = 0; i < _sources.Count; i++) if (_sources[i].Kind != EShockKind.Rebound) n++; return n; } }
        /// <summary>Item 027: há concussão visual de desmaio em curso (o protótipo a mostra mesmo com o jogador já "desmaiado", enquanto vivo).</summary>
        internal static bool FaintLeadActive => _leadStart >= 0f;

        /// <summary>Item 027: concussão visual de <paramref name="lead"/> s ANTES do escurecimento do FIKA + os ~2 s do escurecimento por cima. Só VisualLevel (sem som, sem movimento, sem zunido, fora do acúmulo/esforço).</summary>
        internal static void StartFaintLead(float lead)
        {
            _leadStart = Time.time;
            _leadDur = Mathf.Max(0.1f, lead) + 2f;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Blackout] concussão visual antes de escurecer: {lead:0.#}s (+2 s sob o escurecimento)");
        }

        internal static void CancelFaintLead() { _leadStart = -1f; _leadLevel = 0f; }
        /// <summary>Há fonte viva do tipo dado (027: confirma a concussão do despertar).</summary>
        internal static bool HasKind(EShockKind kind) { for (int i = 0; i < _sources.Count; i++) if (_sources[i].Kind == kind) return true; return false; }
        /// <summary>Há ticket do tipo dado ainda válido (o efeito nativo nasce ~0,1 s depois do DoContusion).</summary>
        internal static bool HasPendingTicket(EShockKind kind) { float now = Time.time; for (int i = 0; i < _tickets.Count; i++) if (_tickets[i].Kind == kind && _tickets[i].ExpiresAt >= now) return true; return false; }
        internal static int ResidualCount => _sources.Count + _tickets.Count + _ring.Count;
        internal static bool HasTestSource { get { for (int i = 0; i < _sources.Count; i++) if (_sources[i].Kind == EShockKind.Test) return true; return false; } }

        /// <summary>Maior Source.Peak do episódio ANTES de máscara/atenuação/multiplicadores (034). Zera ao ler.</summary>
        internal static float TakeEpisodePeak() { float p = _episodePeak; _episodePeak = 0f; return p; }

        // ------------------------------------------------------------------ tickets (tipo da fonte)
        internal static void PushTicket(EShockKind kind, float strength, float work)
            => _tickets.Add(new Ticket { Kind = kind, Strength = strength, Work = work, ExpiresAt = Time.time + 1f });

        private static EShockKind TakeKind(IEffect e)
        {
            float now = Time.time;
            for (int i = _tickets.Count - 1; i >= 0; i--) if (_tickets[i].ExpiresAt < now) _tickets.RemoveAt(i);
            for (int i = 0; i < _tickets.Count; i++)
            {
                Ticket t = _tickets[i];
                if (Mathf.Abs(t.Strength - e.Strength) < 0.001f && Mathf.Abs(t.Work - e.WorkStateTime) < 0.01f) // ref: ActiveHealthController.cs:189,277
                {
                    _tickets.RemoveAt(i);
                    return t.Kind;
                }
            }
            // sem ticket = fonte nativa (mina, luz e som, zona, outro mod): acústica por padrão. O efeito colateral de estimulante ganha ticket Other
            // no Prefix do DoContusion (o evento de início chega ~0,1 s depois da chamada, então não dá para usar flag de contexto)
            return ConcussionTriggerCfg.NativeAcoustic ? EShockKind.Acoustic : EShockKind.Other;
        }

        // ------------------------------------------------------------------ entrada de fontes
        /// <summary>Postfix de Player.OnHealthEffectAdded (evento de INÍCIO do efeito) — só jogador local. Idempotente (UnPauseEffect reemite o evento).</summary>
        internal static void Adopt(Player me, IEffect native)
        {
            for (int i = 0; i < _sources.Count; i++) if (ReferenceEquals(_sources[i].Native, native)) return;
            if (TraumaState.IsFainted || TraumaState.BlackoutTimers.ContainsKey(me.ProfileId) || PlayerGate.IsDowned(me))
            {
                ConcussionNative.ForceResidue(native); // desmaio/caído prevalece: encerra o efeito nativo e não cria fonte
                return;
            }
            float peak = Mathf.Clamp01(native.Strength);
            float dur = Mathf.Max(0.5f, native.WorkStateTime); // ref: ActiveHealthController.cs:277
            EShockKind kind = TakeKind(native);
            _episodePeak = Mathf.Max(_episodePeak, peak);
            ConcussionAccumulation.OnNewSource(kind, ref peak, ref dur); // 034: contador + multiplicadores; no 033 é no-op ×1
            float extend = dur - native.WorkStateTime;
            if (extend > 0.01f) ConcussionNative.AddWorkTime(native, extend); // o ícone acompanha a duração multiplicada
            _sources.Add(new Source
            {
                Kind = kind, Peak = peak, Start = Time.time, Duration = dur, Native = native,
                Counts = kind != EShockKind.Wake && kind != EShockKind.Pulse && kind != EShockKind.Aggravation,
                NoRing = kind == EShockKind.Relapse || kind == EShockKind.Wake
            });
            // 027 (decisão do usuário): acordar = a mesma concussão, MAS SEM zunido (som abafado/distorcido continua)
            if (kind != EShockKind.Relapse && kind != EShockKind.Wake) AddRing(peak, dur, kind == EShockKind.Acoustic || kind == EShockKind.Flash, test: false); // Relapse = sem zunido (034)
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Choque] fonte adotada tipo={kind} pico={peak:0.00} dur={dur:0.#}s fontes={_sources.Count}");
            if (ConcussionBlink.Wants(kind, peak)) ConcussionBlink.Begin(); // piscada no início (a fonte já existe: a visão de concussão está por baixo quando as pálpebras abrem)
        }

        /// <summary>Fonte só nossa (tecla de teste do 029/030): sem efeito nativo e sem ícone.</summary>
        internal static void AddTestSource(float peak, float duration)
        {
            _episodePeak = Mathf.Max(_episodePeak, peak);
            ConcussionAccumulation.OnNewSource(EShockKind.Test, ref peak, ref duration);
            _sources.Add(new Source { Kind = EShockKind.Test, Peak = Mathf.Clamp01(peak), Start = Time.time, Duration = Mathf.Max(0.5f, duration), Counts = true });
            AddRing(peak, duration, acoustic: false, test: true);
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Choque] fonte de teste pico={peak:0.00} dur={duration:0.#}s");
            if (ConcussionBlink.Wants(EShockKind.Test, peak)) ConcussionBlink.Begin();
        }

        private static void AddRing(float peak, float duration, bool acoustic, bool test)
        {
            _ring.Add(new RingSrc { Peak = Mathf.Clamp01(peak), Start = Time.time, Duration = Mathf.Max(0.5f, duration) * Mathf.Max(1f, ConcussionAudioCfg.RingTail), Acoustic = acoustic, Test = test });
        }

        /// <summary>Fonte sintética (rebote de estimulante): sem efeito nativo, não conta no acúmulo.</summary>
        internal static void AddSyntheticSource(EShockKind kind, float peak, float duration)
        {
            if (peak <= 0.01f) return;
            _sources.Add(new Source { Kind = kind, Peak = Mathf.Clamp01(peak), Start = Time.time, Duration = Mathf.Max(0.5f, duration), Counts = false });
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Choque] fonte sintética tipo={kind} pico={peak:0.00} dur={duration:0.#}s");
        }

        /// <summary>Rebote da adrenalina: fonte sintética com zunido; não passa pelo acúmulo nem pelo pico do episódio.</summary>
        internal static void AddRebound(float peak, float duration)
        {
            AddSyntheticSource(EShockKind.Rebound, peak, duration);
            AddRing(peak, duration, acoustic: false, test: false);
        }

        /// <summary>Tecla de teste de novo durante o efeito = sair com fade de ~1 s (nada termina de uma vez).</summary>
        internal static void SoftEndTests(float now)
        {
            for (int i = 0; i < _sources.Count; i++)
                if (_sources[i].Kind == EShockKind.Test && _sources[i].SoftStart < 0f) _sources[i].SoftStart = now;
            for (int i = 0; i < _ring.Count; i++)
                if (_ring[i].Test && _ring[i].SoftStart < 0f) _ring[i].SoftStart = now;
        }

        /// <summary>Remédio (analgésico/morfina): atenua imagem e som das fontes VIVAS (não compõe, vale o menor fator). Movimento não é afetado.</summary>
        internal static void AttenuateAll(float factor)
        {
            for (int i = 0; i < _sources.Count; i++) _sources[i].Atten = Mathf.Min(_sources[i].Atten, Mathf.Clamp01(factor));
        }

        /// <summary>EffectResidualEvent. Se o efeito nativo termina ANTES da fonte (extensão não valeu) e a remoção não é nossa nem de remédio vanilla, a fonte continua.</summary>
        internal static void Remove(IEffect native)
        {
            if (native == null) return;
            for (int i = _sources.Count - 1; i >= 0; i--)
            {
                Source s = _sources[i];
                if (!ReferenceEquals(s.Native, native)) continue;
                bool early = s.Start + s.Duration - Time.time > 1f;
                if (early && !ConcussionNative.RemovalByUs && !ConcussionMeds.VanillaRemoval)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning("[Choque] efeito nativo terminou antes da fonte; fonte mantida até o fim do tempo dela.");
                    s.Native = null;
                }
                else _sources.RemoveAt(i);
            }
        }

        // ------------------------------------------------------------------ Tick
        internal static void Tick(float now, Player me)
        {
            if (_sources.Count == 0 && _tickets.Count == 0 && _ring.Count == 0 && _leadStart < 0f) // a cauda do zunido mantém o Tick vivo depois que as fontes acabam
            {
                VisualLevel = HearingLevel = RingLevel = MoveLevel = BaseLevel = 0f;
                _leadLevel = 0f;
                return;
            }

            float v = 1f, h = 1f, r = 1f, m = 1f, u = 1f;
            bool headset = false;
            try { headset = me != null && me.Equipment.GetSlot(EquipmentSlot.Earpiece).ContainedItem is HeadphonesItemClass; } // ref: Player.cs:29012
            catch { headset = false; }
            float cut = headset ? ConcussionAudioCfg.HeadsetReduction : 0f; // 031: só fontes acústicas
            float mask = ConcussionMeds.MaskFactorNow(now);                  // estimulante: 1 − máscara

            StringBuilder log = null;
            bool doLog = now - _lastLog >= 1f;
            if (doLog) log = new StringBuilder(96);

            // v1.20.12: barra de esforço cheia = a contagem de duração da concussão fica REINICIADA (o jogador agitado continua concussionado); só quando a barra
            // deixa de estar cheia a contagem começa a cair. O ícone nativo é mantido somando o tempo segurado ao efeito nativo.
            bool hold = ConcussionEffort.BarFull;
            if (hold)
            {
                _heldAccum += Time.deltaTime;
                for (int i = 0; i < _sources.Count; i++) if (_sources[i].SoftStart < 0f) _sources[i].Start = now;
                for (int i = 0; i < _ring.Count; i++) if (_ring[i].SoftStart < 0f) _ring[i].Start = now;
                if (_heldAccum >= 1f) FlushHeld();
            }
            else if (_heldAccum > 0f) FlushHeld();

            for (int i = _sources.Count - 1; i >= 0; i--)
            {
                Source s = _sources[i];
                float t = now - s.Start;
                if (t >= s.Duration)
                {
                    ConcussionNative.ForceResidue(s.Native); // o nosso tempo manda: o ícone acompanha
                    _sources.RemoveAt(i);
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Choque] fonte encerrada tipo={s.Kind}");
                    continue;
                }
                float F = Mathf.Min(5f, s.Duration * 0.5f);
                float env = t <= s.Duration - F ? 1f : 1f - Mathf.SmoothStep(0f, 1f, (t - (s.Duration - F)) / F);
                if (s.SoftStart >= 0f)
                {
                    float soft = 1f - Mathf.SmoothStep(0f, 1f, (now - s.SoftStart) / 1f);
                    if (soft <= 0f) { _sources.RemoveAt(i); TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Choque] fonte de teste encerrada"); continue; }
                    env *= soft;
                }
                float raw = s.Peak * env;
                float p = raw * mask;
                bool acoustic = s.Kind == EShockKind.Acoustic || s.Kind == EShockKind.Relapse || s.Kind == EShockKind.Flash;
                float ac = acoustic ? 1f - cut : 1f;
                v *= 1f - p * s.Atten;
                h *= 1f - p * s.Atten * ac;
                m *= 1f - p;      // movimento: sem atenuação de analgésico/morfina
                u *= 1f - raw;    // sem máscara: base do rebote do estimulante
                if (doLog) log.Append(' ').Append(s.Kind).Append(':').Append(p.ToString("0.00")).Append("/resta=").Append((s.Duration - t).ToString("0")).Append('s');
            }

            // 027 — ponte do despertar: o efeito nativo (e a fonte Wake) só nasce ~0,1 s depois do DoContusion; nesse intervalo o ticket Wake
            // já vale como a concussão do despertar (sem ela haveria ~6 quadros de visão limpa ao acordar). Some sozinho quando a fonte é adotada
            // (o ticket é consumido) ou expira em 1 s (DoContusion ignorado).
            for (int i = 0; i < _tickets.Count; i++)
            {
                Ticket tk = _tickets[i];
                if (tk.Kind != EShockKind.Wake || tk.ExpiresAt < now) continue;
                float pw = Mathf.Clamp01(tk.Strength) * mask;
                v *= 1f - pw; h *= 1f - pw; m *= 1f - pw;
            }

            // zunido: lista própria (cauda ×Ring Tail), mesmo patamar-constante + dissipação dos últimos min(5 s, dur/2); headset só em fonte acústica
            for (int i = _ring.Count - 1; i >= 0; i--)
            {
                RingSrc q = _ring[i];
                float t = now - q.Start;
                if (t >= q.Duration) { _ring.RemoveAt(i); continue; }
                float F = Mathf.Min(5f, q.Duration * 0.5f);
                float env = t <= q.Duration - F ? 1f : 1f - Mathf.SmoothStep(0f, 1f, (t - (q.Duration - F)) / F);
                if (q.SoftStart >= 0f)
                {
                    float soft = 1f - Mathf.SmoothStep(0f, 1f, (now - q.SoftStart) / 1f);
                    if (soft <= 0f) { _ring.RemoveAt(i); continue; }
                    env *= soft;
                }
                r *= 1f - q.Peak * env * mask * (q.Acoustic ? 1f - cut : 1f);
            }

            float cap = ConcussionTriggerCfg.CombineCap;
            BaseLevel = Mathf.Max(1f - v, Mathf.Max(1f - h, 1f - m)); // maior dos canais, SEM Extra
            float x = Extra;                                          // 034: já vem 0 fora do episódio
            float lead = 0f; // 027: sobe em 0,3 s, segura, some nos últimos 0,6 s (a tela já está preta)
            if (_leadStart >= 0f)
            {
                float tl = now - _leadStart;
                if (tl >= _leadDur) _leadStart = -1f;
                else lead = LeadPeak * Mathf.Min(Mathf.SmoothStep(0f, 1f, tl / 0.3f), Mathf.SmoothStep(0f, 1f, (_leadDur - tl) / 0.6f));
            }
            _leadLevel = lead;
            VisualLevel = Mathf.Min(cap, (1f - v * (1f - lead)) + x);
            HearingLevel = Mathf.Min(cap, (1f - h) + x);
            MoveLevel = Mathf.Min(cap, (1f - m) + x);
            RingLevel = Mathf.Min(cap, 1f - r);                       // o zunido NÃO recebe o acréscimo do esforço

            ConcussionMeds.NoteUnmasked(now, 1f - u);                 // adrenalina viva: acompanha o pico escondido (o rebote sai em TickAdrenaline)

            if (doLog)
            {
                _lastLog = now;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                    $"[Choque] visual={VisualLevel:0.00} som={HearingLevel:0.00} zunido={RingLevel:0.00} mov={MoveLevel:0.00} fontes={_sources.Count}{log}");
            }
        }

        private static void FlushHeld()
        {
            float add = _heldAccum;
            _heldAccum = 0f;
            for (int i = 0; i < _sources.Count; i++) if (_sources[i].Native != null) ConcussionNative.AddWorkTime(_sources[i].Native, add);
        }

        // ------------------------------------------------------------------ fim
        /// <summary>Desmaio ou caído: encerra o choque na hora (o desmaio prevalece). Fontes e efeitos nativos limpos.</summary>
        internal static void OnFaintStarted()
        {
            ConcussionEffort.OnFaintStarted(); // 034: ANTES de limpar as fontes (ele precisa ver LiveSourceCount > 0)
            for (int i = 0; i < _sources.Count; i++) ConcussionNative.ForceResidue(_sources[i].Native);
            _sources.Clear();
            _tickets.Clear();
            _ring.Clear(); // o desmaio encerra também o zunido da concussão
            ConcussionMeds.ClearAdrenaline();
            VisualLevel = _leadLevel; // 027: a concussão visual do desmaio segue por baixo do escurecimento
            HearingLevel = RingLevel = MoveLevel = BaseLevel = 0f;
            _episodePeak = 0f;
        }

        /// <summary>Início E fim de raid (TraumaState.ResetAll) — idempotente.</summary>
        internal static void ResetAll()
        {
            _sources.Clear();
            _tickets.Clear();
            _ring.Clear();
            ConcussionMeds.ResetAll();
            VisualLevel = HearingLevel = RingLevel = MoveLevel = BaseLevel = 0f;
            Extra = 0f;
            _episodePeak = 0f;
            _lastLog = 0f;
            _heldAccum = 0f;
            _leadStart = -1f; _leadLevel = 0f;
        }
    }

    /// <summary>
    /// Ponte para o efeito nativo. IEffect não expõe ForceResidue/AddWorkTime: usamos o nested público ActiveHealthController.GClass3008
    /// (mesmo precedente de TraumaTremor.Owned) — ref: ActiveHealthController.cs:550 (ForceResidue, public virtual) e :636 (AddWorkTime).
    /// </summary>
    internal static class ConcussionNative
    {
        /// <summary>true só DENTRO do nosso ForceResidue (o evento residual é síncrono): o Remove() distingue o fim pedido por nós.</summary>
        internal static bool RemovalByUs;

        internal static void ForceResidue(IEffect e)
        {
            if (e == null) return;
            RemovalByUs = true;
            try { (e as ActiveHealthController.GClass3008)?.ForceResidue(); }
            finally { RemovalByUs = false; }
        }

        internal static void AddWorkTime(IEffect e, float extra)
        {
            (e as ActiveHealthController.GClass3008)?.AddWorkTime(extra, false);
        }
    }
}
