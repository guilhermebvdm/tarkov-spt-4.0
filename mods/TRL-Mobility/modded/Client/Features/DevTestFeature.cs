using System;
using TarkovRedLine.Mobility.Core;

namespace TarkovRedLine.Mobility.Features;

/// <summary>Empty mechanic used only to check the session cycle and failure isolation. No game effect.</summary>
internal sealed class DevTestFeature : Feature
{
    internal override string Id => "Dev Test Feature";
    internal override bool ToggleOn => Plugin.Cfg.DevTest.Value;
    internal override bool NeedsLocalPlayer => true;

    protected override void OnEnable(MobilitySession session)
    {
        if (Plugin.Cfg.DevTestFails.Value) throw new InvalidOperationException("test failure requested in F12");
    }
}
