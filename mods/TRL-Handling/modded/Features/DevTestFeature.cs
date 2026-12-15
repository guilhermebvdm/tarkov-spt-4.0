#if DEBUG
using System;
using TarkovRedLine.Handling.Core;

namespace TarkovRedLine.Handling.Features;

internal sealed class DevTestFeature : Feature
{
    internal override string Id => "Recurso de teste";
    internal override bool ToggleOn => Plugin.Cfg.DevTest.Value;
    internal override bool NeedsLocalPlayer => false;   // liga também no headless, para conferir o ciclo lá

    protected override void OnEnable(HandlingSession session)
    {
        if (Plugin.Cfg.DevTestFails.Value) throw new InvalidOperationException("falha de teste pedida no F12");
    }
}
#endif
