using System;
using System.Collections.Generic;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using HarmonyLib;
using TRLImmersiveCombatMedicine.Helpers;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Item 036 (Fase B rev2) — Imersão da cirurgia (CMS / Surv12) em janela específica:
    /// - 0s → 5.5s (tempo real, ajustável no F12): animação e som rodam na velocidade normal (1.0x);
    /// - Aos 5.5s reais: desacelera a animação e o áudio da cirurgia (pitch = multiplicador, ex.: 0.10x)
    ///   e dispara grito de agonia (OnAgony);
    /// - Após 3s REAIS em câmera lenta (t = 8.5s reais): restaura velocidade e áudio normais (1.0x) até concluir.
    /// MedEffect.WorkStateTime recebe apenas a compensação exata da janela lenta (+2.7s para 3s @ 0.10x).
    /// 100% gateado pelo True Bypass (TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive).
    /// </summary>
    internal static class SurgeryImmersionDriver
    {
        private enum SurgeryPhase
        {
            None = 0,
            NormalBeforeSlow = 1,
            InSlowWindow = 2,
            NormalAfterSlow = 3
        }

        private static readonly FieldInfo _fiFirearmsAnimator =
            AccessTools.Field(typeof(Player.MedsController), "firearmsAnimator_0")
            ?? AccessTools.Field(typeof(Player.MedsController), "_firearmsAnimator");

        private static readonly FieldInfo _fiClipsSource =
            AccessTools.Field(typeof(BaseSoundPlayer), "_clipsSource");

        private static readonly FieldInfo _fiIsClipReleased =
            AccessTools.Field(typeof(BaseSoundPlayer), "_isClipSourceReleased");

        private static readonly FieldInfo _fiClipReleaseTime =
            AccessTools.Field(typeof(BaseSoundPlayer), "_clipSourceReleaseTime");

        private static readonly FieldInfo _fiIsClipStartPlaying =
            AccessTools.Field(typeof(BaseSoundPlayer), "_isClipSourceStartPlaying");

        private const string Surv12TemplateId = "5d02797c86f774203f38e30a";

        private sealed class SurgeryAudioCue
        {
            public AudioClip Clip;
            public AudioClip ReversedClip;
            public float StartAnimSec;
            public float EndAnimSec;
            public float Volume;
            public int Rolloff;
            public int Priority;
            public bool Stereo;
        }

        private static readonly List<SurgeryAudioCue> _audioCues = new List<SurgeryAudioCue>(16);
        private static readonly Dictionary<AudioClip, AudioClip> _reversedClipCache = new Dictionary<AudioClip, AudioClip>();
        private static int _activeCueIndex = -1;
        private static int _lastScrubDir;
        private static float _deadReckonAnimSec;
        private static float _lastTickTime;
        private static bool _loggedReverseMethod;

        private static Player.MedsController _activeSurgeryController;
        private static FirearmsAnimator _activeAnimator;
        private static FirearmsAnimator _lastObservedAnimator;
        private static float _lastObservedSpeed;
        private static BaseSoundPlayer _activeSoundPlayer;
        private static SurgeryPhase _phase;
        private static float _surgeryStartTime;
        private static float _slowStartTime;
        private static float _baseUseMult = 1f;
        private static float _ccSurgeryFactor = 1f;
        private static float _expectedTotalDuration;
        private static bool _secondScreamDone;
        private static TRLImmersiveCombatMedicinePlugin.ESurgeryCriticalMode _modeAtStart;
        private static float _delayAtStart = 5.5f;
        private static bool _lastPingPongForward;

        internal static bool IsPingPongMode =>
            (TRLImmersiveCombatMedicinePlugin.ConfigSurgeryCriticalMode?.Value
                ?? TRLImmersiveCombatMedicinePlugin.ESurgeryCriticalMode.PingPong)
            == TRLImmersiveCombatMedicinePlugin.ESurgeryCriticalMode.PingPong;

        internal static float EffectiveSlowMultiplier
        {
            get
            {
                if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return 1f;
                float mult = TRLImmersiveCombatMedicinePlugin.ConfigSurgerySpeedMultiplier?.Value ?? 0.10f;
                return Mathf.Clamp(mult, 0.05f, 1.0f);
            }
        }

        internal static float GetCriticalDelaySeconds(Item item)
        {
            if (item != null && string.Equals(item.TemplateId, Surv12TemplateId, StringComparison.OrdinalIgnoreCase))
            {
                return Mathf.Clamp(TRLImmersiveCombatMedicinePlugin.ConfigSurgerySurv12DelaySeconds?.Value ?? 9.35f, 0f, 16f);
            }
            return Mathf.Clamp(TRLImmersiveCombatMedicinePlugin.ConfigSurgerySlowDelaySeconds?.Value ?? 5.5f, 0f, 12f);
        }

        internal static float EffectiveSlowWindowSeconds =>
            Mathf.Clamp(TRLImmersiveCombatMedicinePlugin.ConfigSurgerySlowWindowSeconds?.Value ?? 3f, 0.5f, 10f);

        internal static float EffectiveSlowAudioVolume =>
            Mathf.Clamp(TRLImmersiveCombatMedicinePlugin.ConfigSurgerySlowAudioVolume?.Value ?? 0.50f, 0.05f, 1.0f);

        internal static int EffectivePingPongCycles =>
            Mathf.Clamp(TRLImmersiveCombatMedicinePlugin.ConfigSurgeryPingPongCycles?.Value ?? 2, 1, 4);

        internal static float EffectivePingPongHalfSeconds =>
            Mathf.Clamp(TRLImmersiveCombatMedicinePlugin.ConfigSurgeryPingPongHalfSeconds?.Value ?? 0.70f, 0.25f, 1.50f);

        internal static float EffectivePingPongSpeed =>
            Mathf.Clamp(TRLImmersiveCombatMedicinePlugin.ConfigSurgeryPingPongSpeed?.Value ?? 0.90f, 0.30f, 1.50f);

        internal static float SlowWindowExtraWorkSeconds
        {
            get
            {
                if (IsPingPongMode)
                {
                    return 2f * EffectivePingPongCycles * EffectivePingPongHalfSeconds;
                }
                float mult = EffectiveSlowMultiplier;
                if (mult >= 0.99f) return 0f;
                return EffectiveSlowWindowSeconds * (1f - mult);
            }
        }

        internal static void Tick(float now, Player localPlayer)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive)
            {
                Reset();
                return;
            }

            if (localPlayer == null || localPlayer.IsAI || localPlayer.HealthController == null || !localPlayer.HealthController.IsAlive)
            {
                Reset();
                return;
            }

            var meds = localPlayer.HandsController as Player.MedsController;
            if (meds == null || meds.Item == null || !RealisticBleedingPatches.IsSurgeryItem(meds.Item) || MedicHealPatch.BandAidHealActive)
            {
                Reset();
                return;
            }

            if (!ReferenceEquals(_activeSurgeryController, meds))
            {
                ApplySoundPitch(_activeSoundPlayer, 1f, 1f, extendRelease: false);
                ClearPingPongAudioState();
                _activeSurgeryController = meds;
                _activeAnimator = _fiFirearmsAnimator?.GetValue(meds) as FirearmsAnimator;
                _activeSoundPlayer = meds.ControllerGameObject != null
                    ? meds.ControllerGameObject.GetComponent<BaseSoundPlayer>()
                    : null;
                _phase = SurgeryPhase.NormalBeforeSlow;
                _surgeryStartTime = now;
                _slowStartTime = 0f;
                _lastTickTime = now;
                _deadReckonAnimSec = 0f;
                _secondScreamDone = false;
                _modeAtStart = TRLImmersiveCombatMedicinePlugin.ConfigSurgeryCriticalMode?.Value
                    ?? TRLImmersiveCombatMedicinePlugin.ESurgeryCriticalMode.PingPong;
                _delayAtStart = GetCriticalDelaySeconds(meds.Item);
                _lastPingPongForward = true;

                float skillVal = localPlayer.Skills?.SurgerySpeed?.Value ?? 0f;
                _ccSurgeryFactor = Mathf.Clamp(CustomClassesBridge.AllyHealTimeMult(isSurgery: true), 0.1f, 2f);
                _baseUseMult = _ccSurgeryFactor < 0.99f
                    ? Mathf.Max(0.2f, (1f + skillVal) / _ccSurgeryFactor)
                    : Mathf.Max(0.2f, 1f + (skillVal / 100f));
                if (_activeAnimator != null && ReferenceEquals(_activeAnimator, _lastObservedAnimator) && _lastObservedSpeed > 0.2f)
                {
                    _baseUseMult = _lastObservedSpeed;
                }

                var stats = ItemDatabase.GetStats(meds.Item.TemplateId);
                float baseUseTime = stats != null && stats.UseTime > 0f ? stats.UseTime : 16f;
                float denom = _ccSurgeryFactor < 0.99f ? Mathf.Max(0.2f, 1f + skillVal) : _baseUseMult;
                _expectedTotalDuration = ((baseUseTime * _ccSurgeryFactor) / denom) + SlowWindowExtraWorkSeconds;
            }

            if (_activeAnimator == null)
            {
                _activeAnimator = _fiFirearmsAnimator?.GetValue(meds) as FirearmsAnimator;
            }
            if (_activeSoundPlayer == null && meds.ControllerGameObject != null)
            {
                _activeSoundPlayer = meds.ControllerGameObject.GetComponent<BaseSoundPlayer>();
            }

            bool pingPong = _modeAtStart == TRLImmersiveCombatMedicinePlugin.ESurgeryCriticalMode.PingPong;
            float slowMult = EffectiveSlowMultiplier;
            if (!pingPong && slowMult >= 0.99f) return;

            var animator = _activeAnimator;
            float delaySeconds = _delayAtStart / Mathf.Max(0.2f, _baseUseMult);
            float dt = _lastTickTime > 0f ? Mathf.Clamp(now - _lastTickTime, 0f, 0.25f) : 0f;
            _lastTickTime = now;

            if (_phase == SurgeryPhase.NormalBeforeSlow && (now - _surgeryStartTime) >= delaySeconds)
            {
                _phase = SurgeryPhase.InSlowWindow;
                _slowStartTime = now;

                if (pingPong)
                {
                    _lastPingPongForward = true;
                    float pSpeed = EffectivePingPongSpeed;
                    if (animator != null)
                    {
                        try { animator.SetUseTimeMultiplier(_baseUseMult * pSpeed); }
                        catch { }
                    }
                }
                else
                {
                    if (animator != null)
                    {
                        try { animator.SetUseTimeMultiplier(_baseUseMult * slowMult); }
                        catch { }
                    }
                    ApplySoundPitch(_activeSoundPlayer, Mathf.Clamp(_baseUseMult * slowMult, 0.05f, 1.0f), EffectiveSlowAudioVolume, extendRelease: true);
                }

                TryPlaySurgeryVoice(localPlayer, EPhraseTrigger.OnAgony);
            }
            else if (_phase == SurgeryPhase.InSlowWindow)
            {
                if (pingPong)
                {
                    float halfSec = EffectivePingPongHalfSeconds;
                    float totalPingPong = 2f * EffectivePingPongCycles * halfSec;
                    float elapsed = now - _slowStartTime;
                    if (elapsed >= totalPingPong)
                    {
                        _phase = SurgeryPhase.NormalAfterSlow;
                        if (animator != null)
                        {
                            try { animator.SetUseTimeMultiplier(_baseUseMult); }
                            catch { }
                        }
                    }
                    else
                    {
                        int leg = (int)(elapsed / halfSec);
                        bool forward = (leg % 2) == 0;
                        if (forward != _lastPingPongForward)
                        {
                            _lastPingPongForward = forward;
                            float pSpeed = EffectivePingPongSpeed;
                            if (animator != null)
                            {
                                try { animator.SetUseTimeMultiplier(_baseUseMult * (forward ? pSpeed : -pSpeed)); }
                                catch { }
                            }
                        }
                    }
                }
                else if ((now - _slowStartTime) >= EffectiveSlowWindowSeconds)
                {
                    _phase = SurgeryPhase.NormalAfterSlow;

                    if (animator != null)
                    {
                        try { animator.SetUseTimeMultiplier(_baseUseMult); }
                        catch { }
                    }
                    ApplySoundPitch(_activeSoundPlayer, 1f, 1f, extendRelease: false);
                }
            }
            else if (_phase == SurgeryPhase.NormalAfterSlow && !_secondScreamDone
                && _expectedTotalDuration >= 12f
                && (now - _surgeryStartTime) >= (_expectedTotalDuration * 0.72f))
            {
                _secondScreamDone = true;
                TryPlaySurgeryVoice(localPlayer, EPhraseTrigger.HurtHeavy);
            }

            if (pingPong)
            {
                float currentClipSpeed = _phase == SurgeryPhase.InSlowWindow
                    ? (_baseUseMult * (_lastPingPongForward ? EffectivePingPongSpeed : -EffectivePingPongSpeed))
                    : _baseUseMult;
                _deadReckonAnimSec = Mathf.Max(0f, _deadReckonAnimSec + dt * currentClipSpeed);
                SyncPingPongAudio(currentClipSpeed);
            }
        }

        private static void TryPlaySurgeryVoice(Player localPlayer, EPhraseTrigger trigger)
        {
            if (TRLImmersiveCombatMedicinePlugin.ConfigSurgeryPainVoiceEnabled == null
                || !TRLImmersiveCombatMedicinePlugin.ConfigSurgeryPainVoiceEnabled.Value)
            {
                return;
            }

            bool respectPk = TRLImmersiveCombatMedicinePlugin.ConfigSurgeryPainVoiceRespectPainkiller == null
                || TRLImmersiveCombatMedicinePlugin.ConfigSurgeryPainVoiceRespectPainkiller.Value;
            if (respectPk && localPlayer.HealthController.FindExistingEffect<GInterface349>(EBodyPart.Common) != null)
            {
                return;
            }

            try { localPlayer.Speaker?.Play(trigger, localPlayer.HealthStatus, true); }
            catch { }
        }

        internal static bool TryGetActiveSlowAudio(BaseSoundPlayer soundPlayer, out float pitch, out float volumeScale)
        {
            pitch = 1f;
            volumeScale = 1f;
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return false;
            if (_modeAtStart == TRLImmersiveCombatMedicinePlugin.ESurgeryCriticalMode.PingPong) return false;
            if (_phase != SurgeryPhase.InSlowWindow || soundPlayer == null) return false;
            if (!ReferenceEquals(soundPlayer, _activeSoundPlayer)) return false;

            float mult = EffectiveSlowMultiplier;
            if (mult >= 0.99f) return false;

            pitch = Mathf.Clamp(_baseUseMult * mult, 0.05f, 1.0f);
            volumeScale = EffectiveSlowAudioVolume;
            return true;
        }

        internal static void ExtendReleaseTimeForPitch(BaseSoundPlayer soundPlayer, AudioClip clip, float pitch)
        {
            if (soundPlayer == null || clip == null || _fiClipReleaseTime == null || pitch <= 0.01f || pitch >= 0.99f) return;
            try
            {
                double current = (double)_fiClipReleaseTime.GetValue(soundPlayer);
                double stretchedEnd = AudioSettings.dspTime + (double)(clip.length / pitch) + 1.0;
                if (stretchedEnd > current)
                {
                    _fiClipReleaseTime.SetValue(soundPlayer, stretchedEnd);
                }
            }
            catch { }
        }

        internal static void ApplySoundPitch(BaseSoundPlayer soundPlayer, float pitch, float volumeScale, bool extendRelease)
        {
            if (soundPlayer == null || _fiClipsSource == null) return;
            try
            {
                bool released = _fiIsClipReleased != null && (bool)_fiIsClipReleased.GetValue(soundPlayer);
                if (released) return;

                var src = _fiClipsSource.GetValue(soundPlayer) as BetterSource;
                if (src == null) return;

                float clampedPitch = Mathf.Clamp(pitch, 0.05f, 1.0f);
                float clampedVol = Mathf.Clamp(volumeScale, 0.05f, 1.0f);
                src.SetPitch(clampedPitch);
                src.FadeFactor = clampedVol;
                src.UpdateSourceVolume();

                if (extendRelease && _fiClipReleaseTime != null && clampedPitch < 0.99f)
                {
                    double nowDsp = AudioSettings.dspTime;
                    double curRel = (double)_fiClipReleaseTime.GetValue(soundPlayer);
                    double remaining = Math.Max(0.0, curRel - nowDsp);
                    if (remaining > 0.05)
                    {
                        double newRel = nowDsp + Math.Max(remaining, remaining / clampedPitch) + 1.0;
                        _fiClipReleaseTime.SetValue(soundPlayer, newRel);
                    }
                }
            }
            catch { }
        }

        internal static void NotifyObservedBaseSpeed(FirearmsAnimator anim, float speed)
        {
            if (anim == null || speed <= 0.2f || speed >= 10f) return;
            if (_phase != SurgeryPhase.None && _phase != SurgeryPhase.NormalBeforeSlow) return;

            _lastObservedAnimator = anim;
            _lastObservedSpeed = speed;
            if (_phase == SurgeryPhase.NormalBeforeSlow && ReferenceEquals(anim, _activeAnimator))
            {
                _baseUseMult = speed;
            }
        }

        internal static bool TryHandlePingPongAudioCue(BaseSoundPlayer soundPlayer, AudioClip clip, int rolloff, float volume, int priority, bool stereo)
        {
            if (soundPlayer == null || clip == null) return false;
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive || !IsPingPongMode) return false;

            if (!ReferenceEquals(soundPlayer, _activeSoundPlayer))
            {
                var main = Singleton<GameWorld>.Instance?.MainPlayer;
                if (main == null || main.IsAI || !(main.HandsController is Player.MedsController meds) || meds.Item == null || !RealisticBleedingPatches.IsSurgeryItem(meds.Item))
                    return false;

                var playerSound = meds.ControllerGameObject != null
                    ? meds.ControllerGameObject.GetComponent<BaseSoundPlayer>()
                    : null;
                if (!ReferenceEquals(soundPlayer, playerSound)) return false;

                if (!ReferenceEquals(_activeSurgeryController, meds))
                {
                    Tick(Time.time, main);
                }
                _activeSoundPlayer = soundPlayer;
            }

            if (_modeAtStart != TRLImmersiveCombatMedicinePlugin.ESurgeryCriticalMode.PingPong) return false;

            float animSec = GetCurrentClipTimeSeconds();
            for (int i = 0; i < _audioCues.Count; i++)
            {
                var existing = _audioCues[i];
                if (existing.Clip == clip && Mathf.Abs(existing.StartAnimSec - animSec) <= 0.45f)
                {
                    existing.Volume = volume;
                    existing.Rolloff = rolloff;
                    existing.Priority = priority;
                    existing.Stereo = stereo;
                    return true;
                }
            }

            var cue = new SurgeryAudioCue
            {
                Clip = clip,
                ReversedClip = GetOrBuildReversedClip(clip),
                StartAnimSec = animSec,
                EndAnimSec = animSec + clip.length,
                Volume = volume,
                Rolloff = rolloff,
                Priority = priority,
                Stereo = stereo
            };
            _audioCues.Add(cue);

            float currentClipSpeed = _phase == SurgeryPhase.InSlowWindow
                ? (_baseUseMult * (_lastPingPongForward ? EffectivePingPongSpeed : -EffectivePingPongSpeed))
                : _baseUseMult;
            SyncPingPongAudio(currentClipSpeed);
            return true;
        }

        private static float GetCurrentClipTimeSeconds()
        {
            var unityAnim = _activeSurgeryController != null && _activeSurgeryController.ControllerGameObject != null
                ? _activeSurgeryController.ControllerGameObject.GetComponentInChildren<Animator>()
                : null;
            if (unityAnim != null)
            {
                try
                {
                    AnimatorStateInfo st = unityAnim.GetCurrentAnimatorStateInfo(1);
                    if (st.length > 1.0f)
                    {
                        float t = Mathf.Clamp(st.normalizedTime, 0f, 1.5f) * st.length;
                        _deadReckonAnimSec = t;
                        return t;
                    }
                }
                catch { }
            }
            return _deadReckonAnimSec;
        }

        private static AudioClip GetOrBuildReversedClip(AudioClip src)
        {
            if (src == null) return null;
            if (_reversedClipCache.TryGetValue(src, out var cached)) return cached;

            try
            {
                int samples = src.samples;
                int channels = src.channels;
                if (samples <= 0 || channels <= 0)
                {
                    _reversedClipCache[src] = null;
                    return null;
                }

                float[] data = new float[samples * channels];
                if (!src.GetData(data, 0))
                {
                    _reversedClipCache[src] = null;
                    if (!_loggedReverseMethod)
                    {
                        _loggedReverseMethod = true;
                        TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo($"[Item036] Áudio reverso via GetData indisponível em '{src.name}' (loadType={src.loadType}); usando fallback pitch negativo.");
                    }
                    return null;
                }

                float[] rev = new float[data.Length];
                for (int i = 0; i < samples; i++)
                {
                    int srcBase = (samples - 1 - i) * channels;
                    int dstBase = i * channels;
                    for (int c = 0; c < channels; c++)
                    {
                        rev[dstBase + c] = data[srcBase + c];
                    }
                }

                var revClip = AudioClip.Create(src.name + "_rev", samples, channels, src.frequency, false);
                revClip.SetData(rev, 0);
                _reversedClipCache[src] = revClip;

                if (!_loggedReverseMethod)
                {
                    _loggedReverseMethod = true;
                    TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo($"[Item036] Áudio reverso PCM habilitado ({src.name}, {channels}ch, {src.frequency}Hz).");
                }
                return revClip;
            }
            catch
            {
                _reversedClipCache[src] = null;
                return null;
            }
        }

        private static void SyncPingPongAudio(float signedClipSpeed)
        {
            if (_activeSoundPlayer == null || _fiClipsSource == null || _audioCues.Count == 0) return;

            try
            {
                bool released = _fiIsClipReleased != null && (bool)_fiIsClipReleased.GetValue(_activeSoundPlayer);
                if (released) return;

                var src = _fiClipsSource.GetValue(_activeSoundPlayer) as BetterSource;
                if (src == null || src.source1 == null) return;

                if (_fiClipReleaseTime != null)
                {
                    double minRel = AudioSettings.dspTime + 5.0;
                    double curRel = (double)_fiClipReleaseTime.GetValue(_activeSoundPlayer);
                    if (minRel > curRel) _fiClipReleaseTime.SetValue(_activeSoundPlayer, minRel);
                }

                float animSec = GetCurrentClipTimeSeconds();
                int matchIdx = -1;
                for (int i = _audioCues.Count - 1; i >= 0; i--)
                {
                    var c = _audioCues[i];
                    if (animSec >= c.StartAnimSec - 0.03f && animSec <= c.EndAnimSec - 0.02f)
                    {
                        matchIdx = i;
                        break;
                    }
                }

                if (matchIdx < 0)
                {
                    if (_activeCueIndex >= 0 && src.source1.isPlaying)
                    {
                        src.source1.Stop();
                    }
                    _activeCueIndex = -1;
                    return;
                }

                var cue = _audioCues[matchIdx];
                int dir = signedClipSpeed < -0.01f ? -1 : 1;
                float absSpeed = Mathf.Clamp(Mathf.Abs(signedClipSpeed), 0.25f, 2.5f);
                float pitchMag = (_phase == SurgeryPhase.InSlowWindow) ? absSpeed : 1f;

                float localPos = Mathf.Clamp(animSec - cue.StartAnimSec, 0.01f, cue.Clip.length - 0.02f);
                bool useReversedClip = dir < 0 && cue.ReversedClip != null;
                AudioClip targetClip = useReversedClip ? cue.ReversedClip : cue.Clip;
                float targetTime = useReversedClip
                    ? Mathf.Clamp(cue.Clip.length - localPos, 0.01f, cue.ReversedClip.length - 0.02f)
                    : localPos;
                float targetPitch = (dir < 0 && !useReversedClip) ? -pitchMag : pitchMag;

                bool needRestart = (matchIdx != _activeCueIndex) || (dir != _lastScrubDir) || (src.source1.clip != targetClip) || !src.source1.isPlaying;
                bool needSeek = needRestart || Mathf.Abs(src.source1.time - targetTime) > 0.16f;

                if (needRestart)
                {
                    src.SetRolloff(cue.Rolloff);
                    src.SetPriority(cue.Priority);
                    src.Play(targetClip, null, 1f, cue.Volume, cue.Stereo, oneShot: false);
                    _fiIsClipStartPlaying?.SetValue(_activeSoundPlayer, true);
                }

                if (needSeek)
                {
                    src.source1.time = targetTime;
                }
                if (Mathf.Abs(src.source1.pitch - targetPitch) > 0.01f)
                {
                    src.source1.pitch = targetPitch;
                }

                _activeCueIndex = matchIdx;
                _lastScrubDir = dir;
            }
            catch { }
        }

        private static void ClearPingPongAudioState()
        {
            if (_activeSoundPlayer != null && _fiClipsSource != null && _activeCueIndex >= 0)
            {
                try
                {
                    bool released = _fiIsClipReleased != null && (bool)_fiIsClipReleased.GetValue(_activeSoundPlayer);
                    if (!released)
                    {
                        var src = _fiClipsSource.GetValue(_activeSoundPlayer) as BetterSource;
                        if (src?.source1 != null)
                        {
                            src.source1.pitch = 1f;
                        }
                    }
                }
                catch { }
            }
            _audioCues.Clear();
            _activeCueIndex = -1;
            _lastScrubDir = 0;
            _deadReckonAnimSec = 0f;
            _lastTickTime = 0f;
        }

        internal static void Reset()
        {
            ApplySoundPitch(_activeSoundPlayer, 1f, 1f, extendRelease: false);
            ClearPingPongAudioState();
            _activeSoundPlayer = null;
            _activeAnimator = null;
            _lastObservedAnimator = null;
            _lastObservedSpeed = 0f;
            _activeSurgeryController = null;
            _phase = SurgeryPhase.None;
            _surgeryStartTime = 0f;
            _slowStartTime = 0f;
            _baseUseMult = 1f;
            _ccSurgeryFactor = 1f;
            _expectedTotalDuration = 0f;
            _secondScreamDone = false;
            _delayAtStart = 5.5f;
            _lastPingPongForward = true;
        }
    }

    /// <summary>
    /// Garante que novos efeitos sonoros disparados pela animação durante a cirurgia:
    /// - No modo SlowMotion: acompanhem pitch e volume reduzido e não sejam cortados cedo;
    /// - No modo PingPong: façam scrubbing reverso/direto 1:1 com a posição temporal do clipe da cirurgia.
    /// </summary>
    [HarmonyPatch(typeof(BaseSoundPlayer), nameof(BaseSoundPlayer.PlayClipInternal))]
    internal static class SurgerySlowAudioSyncPatch
    {
        [HarmonyPrefix]
        static bool Prefix(BaseSoundPlayer __instance, AudioClip clip, int rolloff, float volume, int priority, bool stereo)
        {
            if (SurgeryImmersionDriver.TryHandlePingPongAudioCue(__instance, clip, rolloff, volume, priority, stereo))
            {
                return false;
            }
            if (SurgeryImmersionDriver.TryGetActiveSlowAudio(__instance, out float pitch, out float volumeScale))
            {
                SurgeryImmersionDriver.ApplySoundPitch(__instance, pitch, volumeScale, extendRelease: false);
            }
            return true;
        }

        [HarmonyPostfix]
        static void Postfix(BaseSoundPlayer __instance, AudioClip clip)
        {
            if (SurgeryImmersionDriver.TryGetActiveSlowAudio(__instance, out float pitch, out _))
            {
                SurgeryImmersionDriver.ExtendReleaseTimeForPitch(__instance, clip, pitch);
            }
        }
    }

    [HarmonyPatch(typeof(FirearmsAnimator), nameof(FirearmsAnimator.SetUseTimeMultiplier))]
    internal static class SurgeryAnimSpeedObserverPatch
    {
        [HarmonyPostfix]
        static void Postfix(FirearmsAnimator __instance, float speed)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
            SurgeryImmersionDriver.NotifyObservedBaseSpeed(__instance, speed);
        }
    }

    /// <summary>
    /// Compensa o WorkStateTime do MedEffect de cirurgia do MainPlayer somando apenas o overhead real
    /// da janela lenta (ex.: 3s @ 0.10x = +2.7s), mantendo término da animação e Residue 100% sincronizados.
    /// </summary>
    [HarmonyPatch(typeof(ActiveHealthController), nameof(ActiveHealthController.DoMedEffect))]
    internal static class SurgeryMedEffectDurationPatch
    {
        [HarmonyPostfix]
        static void Postfix(ActiveHealthController __instance, Item item, IEffect __result)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;
            if (MedicHealPatch.BandAidHealActive) return;
            if (!(__result is ActiveHealthController.GClass3008 medEff) || item == null || !RealisticBleedingPatches.IsSurgeryItem(item)) return;

            float extraSeconds = SurgeryImmersionDriver.SlowWindowExtraWorkSeconds;

            var player = TourniquetManager.ResolvePlayerByHealthController(__instance);
            if (player == null || !player.IsYourPlayer || player.IsAI) return;

            try
            {
                float current = medEff.WorkStateTime;
                if (current > 0f && !float.IsInfinity(current))
                {
                    // Bug fix CustomClasses: se a classe Médico acelerou a animação (ccFactor < 0.99f)
                    // mas o WorkStateTime ainda veio no valor vanilla, sincroniza WorkStateTime com a animação
                    // para o jogador não ficar preso esperando o tempo padrão terminar.
                    float ccFactor = Mathf.Clamp(CustomClassesBridge.AllyHealTimeMult(isSurgery: true), 0.25f, 1f);
                    var stats = ItemDatabase.GetStats(item.TemplateId);
                    float baseUseTime = stats != null && stats.UseTime > 0f ? stats.UseTime : 16f;
                    float target = current;
                    if (ccFactor < 0.99f && current >= (baseUseTime * 0.85f))
                    {
                        target = current * ccFactor;
                    }

                    if (extraSeconds > 0.01f)
                    {
                        target += extraSeconds;
                    }

                    if (Mathf.Abs(target - current) > 0.05f)
                    {
                        MedEffectDurationHelper.ApplyTargetWorkTime(medEff, target);
                    }
                }
            }
            catch { }
        }
    }
}
