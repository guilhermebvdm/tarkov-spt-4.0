using System;
using TarkovRedLine.Mobility.Core;

namespace TarkovRedLine.Mobility.Features;

/// <summary>Empty mechanic used only to check the session cycle and failure isolation. No game effect.</summary>
internal sealed class DevTestFeature : Feature
{
    internal DevTestFeature() : base(ItemLog.Base) { }

    internal override string Id => "Dev Test Feature";
    internal override bool ToggleOn => Plugin.Cfg.DevTest.Value;
    internal override bool NeedsLocalPlayer => true;

    protected override void OnEnable(MobilitySession session)
    {
        if (Plugin.Cfg.DevTestFails.Value) throw new InvalidOperationException("test failure requested in F12");
        // Channel check of item 010: read one value and one curve from the server answer.
        if (EssentialValues.TryGet("devtest.sample", out EssentialValue v) && EssentialValues.TryGetCurve("devtest.curve", out double[][] c))
            Log.Info($"Dev test: devtest.sample = {v.Apply(v.Factory)} (base {v.Base}, {v.Mode}), devtest.curve has {c.Length} points.");
        else
            Log.Warn("Dev test: server answer has no devtest.sample/devtest.curve.");
    }
}
