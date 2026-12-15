using System;
using System.Collections;
using System.IO;
using System.Reflection;
using EFT;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;
using TarkovRedLine.Mobility.Core;
using TarkovRedLine.Mobility.Patches;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace TarkovRedLine.Mobility.Features;

/// <summary>
/// Item 007 (C10-C12 of StancesAndMobility, redone): holding breath. One postfix on PlayerPhysicalClass.HoldBreath
/// (PlayerPhysicalClass.cs:1094; called on press and on release, and by the game when oxygen runs out) tells the
/// three features of the own character when breath starts and stops: nothing runs per frame for the drain or the
/// audio. The bar updates per frame only while it is shown (breath held).
/// </summary>
internal static class Breath
{
    internal static PlayerPhysicalClass? Own;
    internal static bool Holding;
    internal static event Action<bool>? Changed;
    internal static readonly SharedPatchSet Patch = new SharedPatchSet(new HoldBreathPatch(), new OxygenExpiredPatch());
    private static int _users;

    /// <summary>Every breath feature takes the patches and the own character through here.</summary>
    internal static void Join(PlayerPhysicalClass ph)
    {
        Patch.Acquire();
        _users++;
        Own = ph;
        Holding = ph.HoldingBreath;
    }

    internal static void Leave()
    {
        Patch.Release();
        if (--_users <= 0) { _users = 0; Own = null; Holding = false; }   // no stale character kept between raids
    }

    internal static void OnHoldBreath(PlayerPhysicalClass ph)
    {
        bool now = ph.HoldingBreath;
        if (now == Holding) return;
        Holding = now;
        Changed?.Invoke(now);
    }
}

/// <summary>C10: extra oxygen drain while breath is held, through the game's own consumption channel on Oxygen.</summary>
internal sealed class OxygenDrainFeature : Feature
{
    private float _extra = 5f;
    private PlayerPhysicalClass.GClass773? _consumption;
    private Action? _remove;
    private bool _holding;

    internal OxygenDrainFeature() : base(ItemLog.For("M-007", "Hold Breath"))
    {
        Plugin.Cfg.OxygenDrainAdjust.SettingChanged += (_, __) => { if (IsActive) Refresh(); };
    }

    internal override string Id => "Hold Breath Oxygen Drain";
    internal override bool ToggleOn => Plugin.Cfg.OxygenDrainOn.Value;

    private bool Refresh()
    {
        if (!EssentialValues.TryGet("breath.oxygen", out EssentialValue v)) return false;
        _extra = Mathf.Max(0f, v.Apply(Plugin.Cfg.OxygenDrainAdjust.Value));
        if (Log.On) Log.Debug($"Extra oxygen drain {_extra:F1}/s while holding breath.");
        return true;
    }

    protected override void OnEnable(MobilitySession session)
    {
        if (!Refresh()) throw new InvalidOperationException("server answer has no breath.oxygen (older TRL-Mobility-Server?)");
        if (session.LocalPlayer!.Physical is not PlayerPhysicalClass ph) throw new InvalidOperationException("own character has no PlayerPhysicalClass");
        Breath.Join(ph);
        _holding = true;
        // Delta is read by Oxygen.Process every frame the consumption is in the list (GClass774.cs:304-330). It reads
        // the game's own state, so it is 0 as soon as breath is not held, even before the release reaches us; a
        // positive delta would block the oxygen restoration (GClass774.cs:316-325).
        _consumption = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.HoldBreath)
        {
            PrimaryTarget = PlayerPhysicalClass.EConsumptionTarget.Oxygen,
            Delta = new GClass848<float>(() => Breath.Own != null && Breath.Own.HoldingBreath ? _extra : 0f)
        };
        Breath.Changed += OnChanged;
        if (Breath.Holding) OnChanged(true);
        Log.Info($"Own character: extra oxygen drain {_extra:F1}/s while holding breath.");
    }

    protected override void OnDisable()
    {
        Breath.Changed -= OnChanged;
        try { _remove?.Invoke(); } catch { /* player gone */ }
        _remove = null;
        _consumption = null;
        if (_holding) { Breath.Leave(); _holding = false; }
    }

    private void OnChanged(bool holding)
    {
        PlayerPhysicalClass? ph = Breath.Own;
        if (holding && _remove == null && ph?.Oxygen != null && _consumption != null)
            _remove = ph.Oxygen.AddConsumption(_consumption);
        else if (!holding && _remove != null)
        {
            _remove.Invoke();
            _remove = null;
        }
        if (Log.On) Log.Debug(holding ? "Breath held: extra drain on." : "Breath released: extra drain off.");
    }
}

/// <summary>
/// C11: breath-in on hold, breath-out on release, heartbeat loop while held. The BodyCamera's breathing
/// (BodyCamBreath) fades its own loop out while breath is held and has no breath-in, breath-out or heartbeat
/// (mods/BodyCamera/modded-V2/BodyCamBreath.cs:189, 233), so the two do not play the same sound (read, not heard).
/// The three OGG files are embedded in the DLL and written once to BepInEx/cache/TRL-Mobility to be decoded.
/// The audio object lives only while the feature is on (the old one was never destroyed).
/// </summary>
internal sealed class BreathAudioFeature : Feature
{
    private static AudioClip? _in, _out, _heart;
    private static bool _loading;
    private GameObject? _go;
    private AudioSource? _one, _loop;
    private bool _holding;

    internal BreathAudioFeature() : base(ItemLog.For("M-007", "Hold Breath")) { }

    internal override string Id => "Hold Breath Audio";
    internal override bool ToggleOn => Plugin.Cfg.MasterEnabled.Value && Plugin.Cfg.BreathAudioOn.Value;
    internal override bool IsMechanic => false;   // sound only: needs no server value (the master key is checked above)

    protected override void OnEnable(MobilitySession session)
    {
        if (session.LocalPlayer!.Physical is not PlayerPhysicalClass ph) throw new InvalidOperationException("own character has no PlayerPhysicalClass");
        Breath.Join(ph);
        _holding = true;
        _go = new GameObject("TRL-Mobility Breath Audio");
        _one = _go.AddComponent<AudioSource>();
        _one.spatialBlend = 0f;
        _one.playOnAwake = false;
        _loop = _go.AddComponent<AudioSource>();
        _loop.spatialBlend = 0f;
        _loop.playOnAwake = false;
        _loop.loop = true;
        if (_in == null && !_loading && Plugin.Instance != null) Plugin.Instance.StartCoroutine(Load(Log));
        Breath.Changed += OnChanged;
        Log.Info("Breath audio on.");
    }

    protected override void OnDisable()
    {
        Breath.Changed -= OnChanged;
        if (_go != null) UnityEngine.Object.Destroy(_go);
        _go = null; _one = null; _loop = null;
        if (_holding) { Breath.Leave(); _holding = false; }
    }

    private void OnChanged(bool holding)
    {
        if (_one == null || _loop == null) return;
        AudioClip? clip = holding ? _in : _out;
        if (clip != null)
        {
            _one.volume = holding ? Plugin.Cfg.BreathInVolume.Value : Plugin.Cfg.BreathOutVolume.Value;
            _one.PlayOneShot(clip);
        }
        if (holding && _heart != null)
        {
            _loop.clip = _heart;
            _loop.volume = Plugin.Cfg.HeartbeatVolume.Value;
            _loop.Play();
        }
        else if (!holding && _loop.isPlaying) _loop.Stop();
        if (Log.On) Log.Debug($"Breath {(holding ? "in" : "out")}; clips loaded: {_in != null}.");
    }

    private static IEnumerator Load(ItemLog log)
    {
        _loading = true;
        string dir = Path.Combine(BepInEx.Paths.CachePath, "TRL-Mobility");
        AudioClip? a = null, b = null, c = null;
        yield return LoadOne(dir, "breath_in.ogg", log, x => a = x);
        yield return LoadOne(dir, "breath_out.ogg", log, x => b = x);
        yield return LoadOne(dir, "heartbeat.ogg", log, x => c = x);
        _in = a; _out = b; _heart = c;
        _loading = false;
        log.Info($"Breath audio loaded: in {a != null}, out {b != null}, heartbeat {c != null}.");
    }

    private static IEnumerator LoadOne(string dir, string name, ItemLog log, Action<AudioClip?> done)
    {
        string path = Path.Combine(dir, name);
        try
        {
            Directory.CreateDirectory(dir);
            using Stream? s = Assembly.GetExecutingAssembly().GetManifestResourceStream("TRL.Mobility." + name);
            if (s == null) { log.Warn($"Embedded {name} missing."); done(null); yield break; }
            if (!File.Exists(path) || new FileInfo(path).Length != s.Length)
                using (FileStream f = File.Create(path)) s.CopyTo(f);
        }
        catch (Exception ex) { ThrottledLog.Error(log, "breath audio file", ex); done(null); yield break; }

        using UnityWebRequest uwr = UnityWebRequestMultimedia.GetAudioClip("file:///" + path.Replace("\\", "/"), AudioType.OGGVORBIS);
        ((DownloadHandlerAudioClip)uwr.downloadHandler).streamAudio = false;
        yield return uwr.SendWebRequest();
        if (!string.IsNullOrEmpty(uwr.error)) { log.Warn($"{name}: {uwr.error}"); done(null); yield break; }
        AudioClip clip = DownloadHandlerAudioClip.GetContent(uwr);
        if (clip == null || clip.samples == 0) { log.Warn($"{name}: empty clip."); done(null); yield break; }
        clip.name = name;
        clip.hideFlags = HideFlags.HideAndDontSave;
        done(clip);
    }
}

/// <summary>
/// C12 (decision D8): oxygen bar inside the game's own HUD, below the sprint stamina bar. The game's stance panel
/// (EFT.UI.BattleStancePanel) fills _sprintFillImage with Stamina.NormalValue every frame (BattleStancePanel.cs:133).
/// The bar is a copy of the sprint bar's own object (the parent of _sprintFillImage), placed right below it under
/// the same parent, shown only while breath is held. NOT verified in game: which object holds the sprint bar's
/// frame, and whether the copy lines up; the log lists the copied object, its parent and its size for the test.
/// </summary>
internal sealed class OxygenBarFeature : Feature
{
    private static readonly AccessTools.FieldRef<BattleStancePanel, Image> SprintFill = AccessTools.FieldRefAccess<BattleStancePanel, Image>("_sprintFillImage");
    private GameObject? _bar;
    private OxygenBarFill? _fill;
    private bool _holding;

    internal OxygenBarFeature() : base(ItemLog.For("M-007", "Hold Breath")) { }

    internal override string Id => "Oxygen Bar";
    internal override bool ToggleOn => Plugin.Cfg.MasterEnabled.Value && Plugin.Cfg.OxygenBarOn.Value;
    internal override bool IsMechanic => false;   // display only (the master key is checked above)

    protected override void OnEnable(MobilitySession session)
    {
        if (session.LocalPlayer!.Physical is not PlayerPhysicalClass ph) throw new InvalidOperationException("own character has no PlayerPhysicalClass");
        BattleStancePanel? panel = UnityEngine.Object.FindObjectOfType<BattleStancePanel>(true);
        Image? sprint = panel != null ? SprintFill(panel) : null;
        if (sprint == null) throw new InvalidOperationException("game HUD stance panel or its sprint bar not found");
        Transform src = sprint.transform.parent != null ? sprint.transform.parent : sprint.transform;
        _bar = UnityEngine.Object.Instantiate(src.gameObject, src.parent, false);
        _bar.name = "TRL-Mobility Oxygen Bar";
        _bar.transform.SetSiblingIndex(src.GetSiblingIndex() + 1);
        if (_bar.transform is RectTransform r && src is RectTransform s)
            r.anchoredPosition = s.anchoredPosition - new Vector2(0f, s.rect.height + 2f);
        // The fill of the copy: the Image at the same path as the sprint fill inside the source object.
        Image? fill = null;
        if (src == sprint.transform) fill = _bar.GetComponent<Image>();
        else
        {
            Transform? t = _bar.transform.Find(sprint.transform.name);
            fill = t != null ? t.GetComponent<Image>() : null;
        }
        if (fill == null) { UnityEngine.Object.Destroy(_bar); _bar = null; throw new InvalidOperationException("copied bar has no fill image"); }
        _fill = _bar.AddComponent<OxygenBarFill>();
        _fill.Init(fill, ph);
        _bar.SetActive(ph.HoldingBreath);
        Breath.Join(ph);
        _holding = true;
        Breath.Changed += OnChanged;
        Log.Info($"Oxygen bar: copy of '{src.name}' under '{(src.parent != null ? src.parent.name : "-")}', size {(src is RectTransform rs ? rs.rect.size.ToString() : "?")}.");
    }

    protected override void OnDisable()
    {
        Breath.Changed -= OnChanged;
        if (_bar != null) UnityEngine.Object.Destroy(_bar);
        _bar = null; _fill = null;
        if (_holding) { Breath.Leave(); _holding = false; }
    }

    private void OnChanged(bool holding)
    {
        if (_bar != null) _bar.SetActive(holding);
    }
}

/// <summary>Updates the copied fill while the bar is shown (it is inactive, so it costs nothing, otherwise).</summary>
internal sealed class OxygenBarFill : MonoBehaviour
{
    private Image? _img;
    private PlayerPhysicalClass? _ph;

    internal void Init(Image img, PlayerPhysicalClass ph) { _img = img; _ph = ph; }

    private void Update()
    {
        if (_img == null || _ph?.Oxygen == null) return;
        _img.fillAmount = _ph.Oxygen.NormalValue;
    }
}

/// <summary>Breath held or released (ref: Assembly-CSharp/PlayerPhysicalClass.cs:1094).</summary>
internal sealed class HoldBreathPatch : MobilityPatch
{
    public HoldBreathPatch() : base(nameof(HoldBreathPatch)) { }
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(PlayerPhysicalClass), nameof(PlayerPhysicalClass.HoldBreath), new[] { typeof(bool) });

    [PatchPostfix]
    private static void Postfix(PlayerPhysicalClass __instance)
    {
        if (!ReferenceEquals(__instance, Breath.Own)) return;
        try { Breath.OnHoldBreath(__instance); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "hold breath", ex); }
    }
}

/// <summary>
/// Oxygen ran out: the game releases the breath WITHOUT calling HoldBreath, by switching the oxygen-requiring
/// consumptions off directly (PlayerPhysicalClass.method_13, :870-878, on Oxygen.OnExpired). Without this the
/// three features would think the breath is still held (heartbeat looping, bar shown).
/// </summary>
internal sealed class OxygenExpiredPatch : MobilityPatch
{
    public OxygenExpiredPatch() : base(nameof(OxygenExpiredPatch)) { }
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(PlayerPhysicalClass), "method_13", Type.EmptyTypes);

    [PatchPostfix]
    private static void Postfix(PlayerPhysicalClass __instance)
    {
        if (!ReferenceEquals(__instance, Breath.Own)) return;
        try { Breath.OnHoldBreath(__instance); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Base, "oxygen expired", ex); }
    }
}
