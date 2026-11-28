using System;
using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;
using TRLImmersiveCombatMedicine.Contract;
using UnityEngine;
using UnityEngine.Audio;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 031 — áudio da concussão e DONO ÚNICO do volume. Camadas, todas no mesmo nível de choque do medidor (033):
    /// zunido (AudioSource própria com o clip do jogo, Player._tinnitus), abafamento (WorldLowpassFreq do mixer), volume do mundo (WorldVolume e GunsVolume),
    /// distorção e eco (filtros temporários no AudioListener). O abafamento e o volume do mundo vão pelo MIXER do jogo — não por AudioListener.volume —
    /// para NÃO reduzir a voz do SFT (grupos de voz separados do "World"); AudioListener.volume carrega só o fator do DESMAIO (SetFaintFactor).
    /// Os parâmetros do mixer são escritos de forma RELATIVA (base + delta) com detecção de escritor externo (troca de headset, tween do jogo ⇒ re-baseline).
    /// Componentes, fonte e filtros só existem durante o efeito (custo zero fora dele). Estado estático LIMPO por ResetAll (AP-01).
    /// </summary>
    internal static class ConcussionAudio
    {
        // fonte do zunido e filtros do ouvinte (só existem durante o efeito)
        private static GameObject _ringGo;
        private static AudioSource _ring;
        private static AudioDistortionFilter _dist;
        private static AudioEchoFilter _echo;
        private static AudioListener _listener;

        private static AudioClip _clip;
        private static FieldInfo _tinnitusField;

        private static float _faint = 1f, _curHear, _curRing, _idleSince = -1f, _lastLog, _startAt = -1f, _minWorld = 1f;
        private static float _hearEndAt, _ringEndAt, _fpsPre, _fpsSum, _worldFactor = 1f, _tHear;
        private static int _fpsFrames, _suppressedAtStart;
        private static bool _namesResolved, _log50;

        // PA-01-02: escrita RELATIVA com detecção de escritor externo (headset, tween do jogo)
        private sealed class Param
        {
            public string Name;
            public float Base, LastWritten;
            public bool Owned, Broken;
        }

        // literais = valores do contêiner de dados do jogo (fallback); ResolveParamNames() lê os nomes de BetterAudio.AudioMixerData por nome de campo
        private static readonly Param _world = new Param { Name = "WorldVolume" };
        private static readonly Param _low = new Param { Name = "WorldLowpassFreq" };
        private static readonly Param _guns = new Param { Name = "GunsVolume" };
        private static readonly Param _reverb = new Param { Name = "WorldReverbLevel" }; // v1.20.5: o eco pelo MIXER (a receita do próprio jogo no "hearing debuff")

        private const float FaintHearing = 0.85f, FaintRing = 0.4f; // nível do som embaralhado/zunido enquanto desmaiado ou caído (v1.24.5)

        internal static int ResidualCount =>
            (_ringGo != null ? 1 : 0) + (_dist != null ? 1 : 0) + (_echo != null ? 1 : 0) + (_world.Owned ? 1 : 0) + (_low.Owned ? 1 : 0) + (_guns.Owned ? 1 : 0) + (_reverb.Owned ? 1 : 0);

        // ------------------------------------------------------------------ dono único do volume do DESMAIO (AudioListener.volume)
        /// <summary>Só o fator do DESMAIO vai ao volume global. NÃO destrói nada (é chamado todo quadro quando o desmaio está desligado — PA-01-01).</summary>
        internal static void SetFaintFactor(float f)
        {
            _faint = Mathf.Clamp01(f);
            if (!Mathf.Approximately(AudioListener.volume, _faint)) AudioListener.volume = _faint;
        }

        // ------------------------------------------------------------------ Tick (Plugin.Update: Meter ▶ Effort ▶ Move ▶ Audio ▶ Prototype)
        internal static void Tick(float now, Player me)
        {
            // depende só do áudio e do mestre: a tecla de teste funciona com os gatilhos desligados (o "Triggers Enabled" só manda na SUPRESSÃO — 033)
            bool alive = me != null && me.HealthController != null && me.HealthController.IsAlive;
            bool down = alive && !PlayerGate.IsActive(me); // desmaiado ou caído: o som embaralhado continua (v1.24.5), só com o piso abaixo
            bool on = ConcussionAudioCfg.Enabled && TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value && me != null && (PlayerGate.IsActive(me) || down);
            float tHear = 0f, tRing = 0f;
            if (on)
            {
                EnsureClip(me);
                tHear = ConcussionShockMeter.HearingLevel;
                tRing = ConcussionShockMeter.RingLevel;
                if (down) { tHear = Mathf.Max(tHear, FaintHearing); tRing = Mathf.Max(tRing, FaintRing); } // sem buraco entre a concussão, o desmaio/caído e o despertar
            }
            _tHear = tHear;
            ConcussionPresentation.AudioLayerAvailable = ConcussionAudioCfg.Enabled && _clip != null && Singleton<BetterAudio>.Instantiated; // 033: PresentingAudio
            IcmAudioContract.HearingLevel = on ? tHear : 0f; // contrato do SFT (1x por quadro, thread principal)
            IcmAudioContract.IsFaintedOrDowned = me != null && !PlayerGate.IsActive(me);

            // suavização SEMPRE (inclusive a descida a zero): τ ≈ 0,15 s ⇒ 50% em ~0,1 s; sem congelar nem cortar de uma vez
            float k = 1f - Mathf.Exp(-Time.deltaTime / 0.15f);
            _curHear += (tHear - _curHear) * k;
            _curRing += (tRing - _curRing) * k;
            bool active = _curHear > 0.005f || _curRing > 0.005f;
            if (!active)
            {
                if (HasResources())
                {
                    if (_idleSince < 0f) _idleSince = now;
                    if (now - _idleSince >= 0.3f) Teardown("ocioso");
                }
                return;
            }
            _idleSince = -1f;
            if (_startAt < 0f) OnEffectStart(now);
            if (_curHear > 0.005f) _hearEndAt = now;
            if (_curRing > 0.005f) _ringEndAt = now;
            _fpsSum += Time.unscaledDeltaTime;
            _fpsFrames++;

            ApplyRing(_curRing);      // volume do zunido (contínuo, uma reprodução por vez)
            ApplyMixer(_curHear);     // World: lowpass + volume; Guns: volume
            ApplyListenerFilters(_curHear); // distorção + eco
            if (!_log50 && _tHear > 0.05f && _curHear >= 0.5f * _tHear)
            {
                _log50 = true;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[ConcussaoAudio] camadas a 50% do alvo em {(now - _startAt) * 1000f:0} ms");
            }
            if (now - _lastLog >= 1f) LogSecond(now);
        }

        // ------------------------------------------------------------------ camadas
        private static void ApplyRing(float ring)
        {
            float target = Mathf.Clamp01(ring * ConcussionAudioCfg.RingVolume);
            if (_ringGo == null)
            {
                if (target <= 0.005f || _clip == null) return;
                BetterAudio ba = Singleton<BetterAudio>.Instance;
                _ringGo = new GameObject("ICM_ConcussionRing");
                _ring = _ringGo.AddComponent<AudioSource>();
                _ring.clip = _clip;
                _ring.loop = true;                       // contínuo, sem emenda (o jogo usa o mesmo clip em laço)
                _ring.spatialBlend = 0f;                 // 2D
                _ring.bypassListenerEffects = true;      // não leva a distorção/eco
                _ring.playOnAwake = false;
                if (ba != null && ba.MasterMixerGroup != null) _ring.outputAudioMixerGroup = ba.MasterMixerGroup; // respeita os controles de volume do jogo
                _ring.volume = 0f;
                _ring.Play();
            }
            if (_ring != null) _ring.volume = target;
        }

        // delta (dB) aplicado SOBRE o valor que o jogo tem agora: detecta escrita externa e re-baseia (PA-01-02)
        // ref: CR-01-08 — sem delegate: o teto (cutoff do lowpass) vai como parâmetro; PositiveInfinity = sem teto (nada alocado por quadro)
        private static void Drive(AudioMixer mx, Param p, float delta, float ceiling)
        {
            if (p.Broken) return;
            if (!mx.GetFloat(p.Name, out float cur))
            {
                p.Broken = true;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[ConcussaoAudio] parâmetro '{p.Name}' não exposto; camada desligada");
                return;
            }
            if (!p.Owned || Mathf.Abs(cur - p.LastWritten) > 0.01f) { p.Base = cur; p.Owned = true; } // alguém escreveu (headset, tween): novo base
            float v = Mathf.Min(p.Base, ceiling) + delta;
            p.LastWritten = v;
            mx.SetFloat(p.Name, v);
        }

        // v1.20.5: piso do reverb do mixer (nível em mB, como o jogo usa: -10000 = desligado, ~0 = forte). Nunca abaixa o que o jogo já tem (max com a base).
        private static void DriveMax(AudioMixer mx, Param p, float floor)
        {
            if (p.Broken) return;
            if (!mx.GetFloat(p.Name, out float cur))
            {
                p.Broken = true;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[ConcussaoAudio] parâmetro '{p.Name}' não exposto; eco pelo mixer desligado");
                return;
            }
            if (!p.Owned || Mathf.Abs(cur - p.LastWritten) > 0.01f) { p.Base = cur; p.Owned = true; }
            float v = Mathf.Max(p.Base, floor);
            p.LastWritten = v;
            mx.SetFloat(p.Name, v);
        }

        private static void ApplyMixer(float hear)
        {
            BetterAudio ba = Singleton<BetterAudio>.Instance;
            AudioMixer mx = ba != null && ba.WorldMixer != null ? ba.WorldMixer.audioMixer : null; // mesmo mixer que EffectsController.cs:1111 usa
            if (mx == null) return;                                                                 // sem mixer/áudio: sem erro, o visual segue
            float vol = Mathf.Max(0.01f, 1f - ConcussionAudioCfg.WorldReduction * hear);           // fator linear (mínimo 0,65 no padrão)
            _worldFactor = vol;
            _minWorld = Mathf.Min(_minWorld, vol);
            float db = 20f * Mathf.Log10(vol);
            float nyq = AudioSettings.outputSampleRate * 0.5f;
            float t = Mathf.Clamp01(hear * ConcussionAudioCfg.Muffle);
            float freq = Mathf.Exp(Mathf.Lerp(Mathf.Log(nyq), Mathf.Log(Mathf.Max(100f, ConcussionAudioCfg.MuffleMinHz)), t)); // log-lerp
            Drive(mx, _world, db, float.PositiveInfinity);
            Drive(mx, _guns, db, float.PositiveInfinity);
            Drive(mx, _low, 0f, freq); // nunca ACIMA do corte que o jogo já aplica
            float ex = Mathf.Clamp01(hear * ConcussionAudioCfg.Echo); // eco = reverb do mixer (o filtro de eco do ouvinte pode ser ignorado pelo mixer)
            DriveMax(mx, _reverb, ex > 0.01f ? -3000f + 3000f * ex : float.NegativeInfinity);
        }

        private static void ApplyListenerFilters(float hear)
        {
            float dist = 0.6f * hear * ConcussionAudioCfg.Distortion;
            float wet = Mathf.Min(1f, hear * ConcussionAudioCfg.Echo); // v1.20.2: era 0,5× (eco de ~0,1 inaudível no teste real)
            bool wantDist = dist > 0.001f, wantEcho = wet > 0.001f;
            if (!wantDist && !wantEcho && _dist == null && _echo == null) return;
            if (_listener == null) _listener = FindListener();
            if (_listener == null) return;

            if (wantDist && _dist == null) _dist = _listener.gameObject.AddComponent<AudioDistortionFilter>();
            if (_dist != null) { _dist.distortionLevel = Mathf.Clamp01(dist); _dist.enabled = wantDist; }

            if (wantEcho && _echo == null) _echo = _listener.gameObject.AddComponent<AudioEchoFilter>();
            if (_echo != null)
            {
                _echo.delay = Mathf.Clamp(ConcussionAudioCfg.EchoDelayMs, 10f, 500f);
                _echo.decayRatio = 0.5f;
                _echo.wetMix = Mathf.Clamp01(wet);
                _echo.dryMix = 1f;
                _echo.enabled = wantEcho;
            }
        }

        /// <summary>O ouvinte HABILITADO e ativo (o EFT pode ter mais de um: menu/raid, câmera de espectador); re-resolvido a cada efeito.</summary>
        private static AudioListener FindListener()
        {
            try
            {
                AudioListener[] all = UnityEngine.Object.FindObjectsOfType<AudioListener>();
                for (int i = 0; i < all.Length; i++)
                    if (all[i] != null && all[i].enabled && all[i].gameObject.activeInHierarchy) return all[i];
            }
            catch { /* sem ouvinte: sem distorção/eco, o resto segue */ }
            return null;
        }

        private static void EnsureClip(Player me)
        {
            if (_clip != null) return;
            try
            {
                if (_tinnitusField == null) _tinnitusField = AccessTools.Field(typeof(Player), "_tinnitus"); // ref: Player.cs:24194
                _clip = _tinnitusField != null ? _tinnitusField.GetValue(me) as AudioClip : null;
            }
            catch { _clip = null; }
        }

        /// <summary>Lê os nomes dos parâmetros do mixer de BetterAudio.AudioMixerData por NOME DE CAMPO (o tipo é ofuscado); fallback = os literais.</summary>
        private static void ResolveParamNames()
        {
            if (_namesResolved) return;
            _namesResolved = true;
            try
            {
                BetterAudio ba = Singleton<BetterAudio>.Instance;
                object data = ba != null ? AccessTools.Property(typeof(BetterAudio), "AudioMixerData")?.GetValue(ba) : null; // ref: BetterAudio.cs:616
                if (data == null) return;
                Type t = data.GetType();
                _world.Name = AccessTools.Field(t, "WorldMixerVolume")?.GetValue(data) as string ?? _world.Name;
                _low.Name = AccessTools.Field(t, "WorldMixerLowpassFreq")?.GetValue(data) as string ?? _low.Name;
                _guns.Name = AccessTools.Field(t, "GunsMixerVolume")?.GetValue(data) as string ?? _guns.Name;
                _reverb.Name = AccessTools.Field(t, "WorldMixerReverbLevel")?.GetValue(data) as string ?? _reverb.Name; // ref: GClass1174.cs:34
            }
            catch { /* mantém os literais */ }
        }

        // ------------------------------------------------------------------ ciclo de vida do "efeito de áudio" (nível > 0,02 até o Teardown)
        private static bool HasResources() => ResidualCount > 0;

        private static string ReadParam(string name)
        {
            try
            {
                BetterAudio ba = Singleton<BetterAudio>.Instance;
                AudioMixer mx = ba != null && ba.WorldMixer != null ? ba.WorldMixer.audioMixer : null;
                return mx != null && mx.GetFloat(name, out float v) ? v.ToString("0") : "n/d";
            }
            catch { return "n/d"; }
        }

        private static void OnEffectStart(float now)
        {
            _startAt = now;
            _hearEndAt = _ringEndAt = now;
            _minWorld = 1f;
            _log50 = false;
            _fpsSum = 0f;
            _fpsFrames = 0;
            _fpsPre = ConcussionPrototype.WindowFps;
            _suppressedAtStart = ConcussionPresentation.SuppressedTinnitus;
            ResolveParamNames();
            _listener = FindListener();
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[ConcussaoAudio] inicio ouvinte={(_listener != null ? _listener.name : "nenhum")} clip={(_clip != null ? _clip.name : "nenhum")} " +
                $"params={_world.Name}/{_low.Name}/{_guns.Name}/{_reverb.Name} reverb-base={ReadParam(_reverb.Name)}");
        }

        private static void Teardown(string why)
        {
            // restaura o BASE MAIS RECENTE de cada parâmetro que possuímos (nunca valores fixos)
            try
            {
                BetterAudio ba = Singleton<BetterAudio>.Instantiated ? Singleton<BetterAudio>.Instance : null;
                AudioMixer mx = ba != null && ba.WorldMixer != null ? ba.WorldMixer.audioMixer : null;
                if (mx != null)
                {
                    if (_world.Owned) mx.SetFloat(_world.Name, _world.Base);
                    if (_low.Owned) mx.SetFloat(_low.Name, _low.Base);
                    if (_guns.Owned) mx.SetFloat(_guns.Name, _guns.Base);
                    if (_reverb.Owned) mx.SetFloat(_reverb.Name, _reverb.Base);
                }
            }
            catch { /* mixer destruído com a cena */ }
            _world.Owned = _low.Owned = _guns.Owned = _reverb.Owned = false;

            if (_startAt >= 0f)
            {
                double fpsDuring = _fpsSum > 0f ? _fpsFrames / _fpsSum : 0;
                float now = Time.time;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                    $"[ConcussaoAudio] resumo ({why}): duracao={now - _startAt:0.#}s fim-visual={_hearEndAt - _startAt:0.#}s fim-zunido={_ringEndAt - _startAt:0.#}s " +
                    $"mundo-minimo={_minWorld:0.00} suprimidos={ConcussionPresentation.SuppressedTinnitus - _suppressedAtStart} " +
                    $"fps-antes={(_fpsPre > 0f ? _fpsPre.ToString("0.#") : "n/d")} fps-durante={fpsDuring:0.#}");
            }
            _startAt = -1f;
            _minWorld = 1f;
            _worldFactor = 1f;
            _idleSince = -1f;

            if (_dist != null) UnityEngine.Object.Destroy(_dist);
            if (_echo != null) UnityEngine.Object.Destroy(_echo);
            _dist = null; _echo = null; _listener = null;
            if (_ringGo != null) UnityEngine.Object.Destroy(_ringGo);
            _ringGo = null; _ring = null;
        }

        private static void LogSecond(float now)
        {
            _lastLog = now;
            float zun = _curRing * ConcussionAudioCfg.RingVolume;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[ConcussaoAudio] zunido={zun:0.00} abafamento={_curHear * ConcussionAudioCfg.Muffle:0.00} distorcao={_curHear * ConcussionAudioCfg.Distortion:0.00} " +
                $"eco={_curHear * ConcussionAudioCfg.Echo:0.00} reverb={ReadParam(_reverb.Name)} mundo={_worldFactor:0.00} faint={_faint:0.00} produto={_faint * _worldFactor:0.00} " +
                $"suprimidos={ConcussionPresentation.SuppressedTinnitus} publicado={IcmAudioContract.HearingLevel:0.00}");
        }

        /// <summary>Início E fim de raid (TraumaState.ResetAll) — NUNCA em caminho por quadro. Restaura mixer, destrói fonte/filtros e devolve o volume global.</summary>
        internal static void ResetAll()
        {
            Teardown("reset");
            _faint = 1f;
            AudioListener.volume = 1f;
            _clip = null;
            _curHear = _curRing = 0f;
            _namesResolved = false;
            _world.Broken = _low.Broken = _guns.Broken = _reverb.Broken = false;
            ConcussionPresentation.SuppressedTinnitus = 0;
            IcmAudioContract.HearingLevel = 0f;
            IcmAudioContract.IsFaintedOrDowned = false;
        }
    }
}
