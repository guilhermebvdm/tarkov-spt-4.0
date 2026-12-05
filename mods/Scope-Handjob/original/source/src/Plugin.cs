using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace ScopeHandjob
{
    [BepInPlugin(Guid, Name, Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        // Public release "Scope Handjob": left hand only, no pose editor / tuning tools, the poses built in.
        public const string Guid = "scopehandjob.spt416";
        public const string Name = "Scope Handjob";
        public const string Version = "1.3.0";
        internal const string LogTag = "[ScopeHandjob]";

        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            Settings.Bind(Config);
            Settings.HardcoreMode.SettingChanged += (_, __) => HandDriver.OnZoomKeyStrokesChanged(); // ring scale on / off
            try
            {
                Patches.Install(new Harmony(Guid));
                Log.LogInfo(LogTag + " " + Version + " ready, " + PoseStore.Count + " scope poses");
            }
            catch (Exception error)
            {
                Log.LogError(LogTag + " not active, a game method could not be hooked: " + error.Message);
            }
        }

        private void Start() // every plugin has loaded by now
        {
            Patches.InstallOverrides(); // e.g. Fika's SetScopeMode override, which sends the change to the other players
            Patches.InstallInteractionHolds(); // doors / switches / loot wait for the hand (EFT.Player and e.g. Fika's FikaPlayer)
            Settings.FindPipDisabler();
            Settings.FindDevBuild();
        }

        private void Update()
        {
            StanceSupport.Tick();
            ScopeScreens.Tick();
            HandDriver.TickHeldCommands(); // reload / check / door commands held until the hand was back
            HandDriver.TickQueue(); // left-hand queue shared with the other Handjob mods
            HandDriver.TickReleaseKey(); // Release Hand From Ring Key (double tap)
        }
    }
}
