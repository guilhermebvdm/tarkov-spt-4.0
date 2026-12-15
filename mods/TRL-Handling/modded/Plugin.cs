using System;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using TarkovRedLine.Handling.Core;
using TarkovRedLine.Handling.Features;
using TarkovRedLine.Handling.Patches;

namespace TarkovRedLine.Handling;

[BepInPlugin(Guid, Name, Version)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string Guid = "com.trl.handling";
    public const string Name = "TRL-Handling";
    public const string Version = "0.5.0";

    internal static Plugin Instance = null!;   // dono das corrotinas do mod (pedido de valores, H-034)
    internal static ManualLogSource Log = null!;
    internal static HandlingConfig Cfg = null!;
    internal static readonly List<Feature> Features = new List<Feature>();
    internal static bool IsHeadless;

    private void Awake()
    {
        Instance = this;
        Log = Logger;
        IsHeadless = BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.fika.headless"); // PA-01-06
        try
        {
#if DEBUG
            // PA-01-08: arquivo-sinal ao lado da DLL força a falha de config, para testar o critério "mod inerte".
            bool forceFail = File.Exists(Path.Combine(Path.GetDirectoryName(Info.Location)!, "fail-config.flag"));
#else
            const bool forceFail = false;
#endif
            Cfg = new HandlingConfig(Config, forceFail);   // primeiro: se falhar, nada liga (PL-01)
            ItemLog.Init(Config);                          // chaves de log por item (H-001, H-034; cada item novo acrescenta a sua)
        }
        catch (Exception ex)
        {
            Log.LogError("[TRL-Handling][H-001] Configuração falhou ao registrar; o mod está DESLIGADO neste boot. " + ex);
            enabled = false;
            return;
        }

        Features.Add(new CostOverlayFeature());
        Features.Add(new StancesFeature());            // H-002
        Features.Add(new ActiveMountBlockFeature());   // H-002 (PM-07); depois das posturas no Sync
        Features.Add(new PoseFeature());               // H-003; depois das posturas no Sync (precisa do dono)
        Features.Add(new CameraPositionFeature());     // H-003 (MOV-10)
        Features.Add(new AdsSpeedFeature());           // H-004 (MOV-07)
#if DEBUG
        Features.Add(new DevTestFeature());
#endif
        Cfg.AnyToggleChanged += SessionLifecycle.Sync;   // F12 no meio da sessão liga ou desliga na hora

        SessionPatches.EnableAll();   // só os patches de ciclo; cada um falha sozinho
        try { new ChangeSpeedPatch().Enable(); }   // H-002 R-01: exceção ao "só na sessão" (alvo pequeno); inerte fora dela
        catch (Exception ex) { ItemLog.Stances.Error("Patch de velocidade pela roda indisponível: " + ex.Message); }
        ItemLog.Base.Info($"{Version} carregado; 0 recursos ligados (fora da sessão).");
    }
}
