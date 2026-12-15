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
        // H-034: valor de prova do servidor com o ajuste fino limitado (T-034-05).
        float offset = Plugin.Cfg.DevProbeOffset.Value;
        if (HandlingValues.TryGetScalar("debug.probe", out ScalarValue s) && HandlingValues.TryResolve("debug.probe", offset, out float v))
            ItemLog.Server.Info($"Valor de prova: base {s.Base}, deslocamento pedido {offset}, limites [{s.Min}, {s.Max}], resultado {v}.");
        else
            ItemLog.Server.Warn("Valor de prova 'debug.probe' ausente no documento do servidor.");
    }
}
#endif
