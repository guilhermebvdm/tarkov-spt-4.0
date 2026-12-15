using System.Globalization;
using System.Text;
using TarkovRedLine.Mobility.Core;
using UnityEngine;

namespace TarkovRedLine.Mobility.Features;

/// <summary>The single debug screen: per-feature cost in ms per frame. Exists only while on and in a session.</summary>
internal sealed class DebugOverlayFeature : Feature
{
    private GameObject? _go;

    internal DebugOverlayFeature() : base(ItemLog.Base) { }

    internal override string Id => "Debug Overlay";
    internal override bool ToggleOn => Plugin.Cfg.DebugOverlay.Value && !Application.isBatchMode; // headless has no screen
    internal override bool IsMechanic => false;        // independent of "Enable Mod (Global)"
    internal override bool NeedsLocalPlayer => false;

    protected override void OnEnable(MobilitySession session)
    {
        _go = new GameObject("TRL-Mobility.DebugOverlay");
        Object.DontDestroyOnLoad(_go);                 // lifetime owned by this feature, not by the scene
        _go.AddComponent<DebugOverlay>();
        CostMeter.Reset();
        CostMeter.Enabled = true;
        Log.Debug("Debug overlay created.");
    }

    protected override void OnDisable()
    {
        CostMeter.Enabled = false;
        if (_go != null)
        {
            Object.Destroy(_go);
            Log.Debug("Debug overlay removed.");
        }
        _go = null;
    }
}

internal sealed class DebugOverlay : MonoBehaviour
{
    private readonly StringBuilder _sb = new StringBuilder(512);
    private string _text = string.Empty;
    private float _nextText;
    private GUIStyle? _style;

    private void Awake() => useGUILayout = false;   // no layout pass per frame

    private void LateUpdate()
    {
        CostMeter.CloseFrame();
        if (Time.unscaledTime < _nextText) return;   // text rebuilt 4 times per second, not per frame
        _nextText = Time.unscaledTime + 0.25f;
        _sb.Length = 0;
        _sb.Append("TRL-Mobility ").Append(Plugin.Version).Append('\n');
        _sb.Append("Server values: ").Append(EssentialValues.State).Append('\n');
        double total = 0;
        for (int i = 0; i < CostMeter.Count; i++)
        {
            Feature f = CostMeter.OwnerOf(i);
            if (f is DebugOverlayFeature) continue;      // the overlay's own drawing cost is not part of the total
            if (f.IsMechanic) total += CostMeter.AvgMs[i];   // the budget is for mechanics; diagnostics are listed only
            _sb.Append(f.Id).Append(f.IsActive ? "" : " (off)").Append(": ")
               .Append(CostMeter.AvgMs[i].ToString("F4", CultureInfo.InvariantCulture)).Append(" ms (peak ")
               .Append(CostMeter.PeakMs[i].ToString("F4", CultureInfo.InvariantCulture)).Append(")\n");
        }
        SpeedReadoutFeature.Active?.Sample(_sb);
        _sb.Append("Total: ").Append(total.ToString("F4", CultureInfo.InvariantCulture)).Append(" ms / budget ")
           .Append(CostMeter.BudgetMs.ToString("F2", CultureInfo.InvariantCulture)).Append(" ms");
        _text = _sb.ToString();
    }

    private void OnGUI()
    {
        _style ??= new GUIStyle(GUI.skin.label) { fontSize = 14 };
        GUI.Label(new Rect(10, 10, 900, 400), _text, _style);
    }
}
