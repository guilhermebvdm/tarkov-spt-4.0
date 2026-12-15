using System.Collections.Generic;
using EFT;

namespace TarkovRedLine.Handling.Core;

internal static class SessionLifecycle
{
    internal static HandlingSession? Current { get; private set; }
    private static int _serial;

    internal static void Begin(SessionKind kind, GameWorld world)
    {
        if (Current != null)
        {
            if (ReferenceEquals(Current.World, world) && Current.Kind == kind) return; // mesma sessão: nada a fazer
            End("nova sessão sem fim da anterior");                                   // nunca duas sessões
        }
        Current = new HandlingSession(kind, world, ++_serial);
        bool hasPlayer = Current.TryResolvePlayer();
        Plugin.Log.LogInfo($"[TRL-Handling] Sessão {Current.Serial} ({kind}) começou; jogador local: {(hasPlayer ? Current.LocalPlayer!.ProfileId : "nenhum (headless)")}.");
        Sync();
    }

    internal static void End(string reason)
    {
        if (Current == null) return;                 // idempotente: fim duplo não faz nada
        int serial = Current.Serial;
        Current = null;                              // Sync abaixo vê "sem sessão" e desliga tudo
        Sync();
        List<Feature> features = Plugin.Features;
        for (int i = 0; i < features.Count; i++) features[i].ClearSessionFailure(); // PA-01-10
        CostMeter.Reset();
        Plugin.Log.LogInfo($"[TRL-Handling] Sessão {serial} terminou ({reason}); 0 recursos ligados.");
    }

    /// <summary>Liga ou desliga só a diferença. Chamado no início, no fim e em toda mudança do F12.</summary>
    internal static void Sync()
    {
        HandlingSession? s = Current;
        List<Feature> features = Plugin.Features;
        int on = 0;
        for (int i = 0; i < features.Count; i++)
        {
            Feature f = features[i];
            bool want = s != null
                        && f.AllowedIn(s.Kind)
                        && f.ToggleOn
                        && (!f.IsMechanic || Plugin.Cfg.MasterEnabled.Value)
                        && (!f.NeedsLocalPlayer || s.TryResolvePlayer());
            f.SetActive(want, s);
            if (f.IsActive) on++;
        }
        if (s != null) Plugin.Log.LogInfo($"[TRL-Handling] Recursos ligados: {on}.");
    }
}
