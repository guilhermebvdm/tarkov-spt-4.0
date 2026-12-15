using System.Collections;
using TarkovRedLine.Handling.Core;
using UnityEngine;

namespace TarkovRedLine.Handling.Features;

internal sealed class CostOverlayFeature : Feature
{
    private GameObject? _go;

    internal override string Id => "Cronômetro de custo";
    internal override bool ToggleOn => Plugin.Cfg.CostOverlay.Value && !Plugin.IsHeadless; // headless sem tela (PA-01-06)
    internal override bool IsMechanic => false;
    internal override bool NeedsLocalPlayer => false;
    internal override bool Measured => false;

    protected override void OnEnable(HandlingSession session)
    {
        CostMeter.Reset();                    // PA-01-16: nada de média velha ao religar
        _go = new GameObject("TRL-Handling.CostOverlay");
        UnityEngine.Object.DontDestroyOnLoad(_go);   // vida controlada por este recurso, não pela cena
        _go.AddComponent<CostOverlay>();
        CostMeter.Enabled = true;
    }

    protected override void OnDisable()
    {
        CostMeter.Enabled = false;
        if (_go != null) UnityEngine.Object.Destroy(_go);
        _go = null;
    }
}

internal sealed class CostOverlay : MonoBehaviour
{
    private static readonly WaitForEndOfFrame EndOfFrame = new WaitForEndOfFrame();
    private readonly System.Text.StringBuilder _sb = new System.Text.StringBuilder(256);
    private string _text = string.Empty;
    private float _nextText;

    private void Awake() => useGUILayout = false;

    private void OnEnable() => StartCoroutine(FrameCloser());

    // PA-01-16: fecha o quadro depois de todo Update/LateUpdate, para não dividir o trabalho de um quadro em dois.
    private IEnumerator FrameCloser()
    {
        while (true)
        {
            yield return EndOfFrame;
            CostMeter.CloseFrame();
            if (Time.unscaledTime < _nextText) continue;   // texto refeito 4 vezes por segundo, não por quadro
            _nextText = Time.unscaledTime + 0.25f;
            _sb.Length = 0;
            double total = 0;
            for (int i = 0; i < CostMeter.Count; i++)
            {
                total += CostMeter.AvgMs[i];
                _sb.Append(CostMeter.NameOf(i)).Append(": ").Append(CostMeter.AvgMs[i].ToString("F4"))
                   .Append(" ms (pico ").Append(CostMeter.PeakMs[i].ToString("F4")).Append(")\n");
            }
            _sb.Append("Total: ").Append(total.ToString("F4")).Append(" ms / meta ").Append(CostMeter.BudgetMs.ToString("F2")).Append(" ms");
            _text = _sb.ToString();
        }
    }

    private void OnGUI() => GUI.Label(new Rect(10, 10, 420, 200), _text);
}
