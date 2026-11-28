using BepInEx;
using BepInEx.Logging;
using Comfort.Common;
using EFT;
using HarmonyLib;
using TRLDynamicSpawn.Helpers;
using TRLDynamicSpawn.Patches;

namespace TRLDynamicSpawn
{
    [
        BepInPlugin("TRLDynamicSpawn.settings", "TRLDynamicSpawn", "3.8.0"),
        BepInDependency("com.fika.core", BepInDependency.DependencyFlags.SoftDependency)
    ]
    public class Plugin : BaseUnityPlugin
    {
        public static Plugin Instance;
        public static ManualLogSource LogSource;

        private void Awake()
        {
            Instance = this;
            LogSource = Logger;

            Settings.Init(Config);

            // ref: 021 — torna autoexplicativa uma parada de log de PERF-INSTR: se o usuário desligar a
            // propriedade em runtime via F12, essa linha aparece ANTES da instrumentação parar de logar.
            Settings.enablePerfInstrumentation.SettingChanged += (sender, args) =>
            {
                LogSource.LogInfo($"[TRL-DynamicSpawn][PERF-INSTR] 'Enable Perf Instrumentation' alternado para {Settings.enablePerfInstrumentation.Value} via painel F12.");
            };

            new NoTeleportPatch().Enable();
            new SniperPatch().Enable();
            new RefreshLocation().Enable();
            new SetMaxBotCountPatch().Enable();
            new BotSpawnLoggerPatch().Enable();
            new DisableVanillaWavesPatch().Enable();
            new DisableVanillaBossWavesPatch().Enable();

            // ref: 024 / PA-01-06 — isenção do teto de bots para ondas de bots especiais e snipers vanilla. Alvo ausente
            // (jogo atualizado) faria Enable() lançar no Awake e abortar o mod: checar antes.
            if (SpecialWaveCapExemptPatch.Target != null)
                new SpecialWaveCapExemptPatch().Enable();
            else
                LogSource.LogWarning("[TRL-DynamicSpawn] BossSpawnerClass.Spawn não encontrado — isenção de teto das ondas especiais desativada.");
            if (SniperCapExemptPatch.Target != null)
                new SniperCapExemptPatch().Enable();
            else
                LogSource.LogWarning("[TRL-DynamicSpawn] BotSpawner.TryToSpawnInZoneInner não encontrado — isenção de teto dos snipers desativada.");

            // ref: 031 — grupo fechado (todos os grupos do mod) e grupos de PMC mistos; checa os alvos antes (padrão do 024)
            if (ModGroupAssignPatch.Target != null && ForceNewGroupLookupPatch.Target != null)
            {
                new ModGroupAssignPatch().Enable();
                new ForceNewGroupLookupPatch().Enable();
            }
            else
                LogSource.LogWarning("[TRL-DynamicSpawn] GetGroupAndSetEnemies/TryGetValue não encontrados — grupos fechados desativados.");

            new DynamicSpawnManagerPatch().Enable();
            new TryToSpawnInZoneAndDelayPatch().Enable();
            new ChooseProfilePatch().Enable();
            new ZryachiyAggressivenessPatch().Enable();
            new ZryachiyActivatePatch().Enable();
            new CorpseDeathPatch().Enable();

            // Raid lifecycle hooks (backlog 009/010 — ref: AUD-01-01, AUD-01-02, AUD-01-06)
            new RaidStartPatch().Enable();
            new GameWorldOnDestroyPatch().Enable();
            new LocalGameStopPatch().Enable();
            if (CoopGameStopPatch.TargetType != null)   // Fika soft dependency — null target would throw PatchException (PA-02-03)
            {
                new CoopGameStopPatch().Enable();
            }

            // ref: 022 — pausa ondas novas durante join de peer; mesmo soft-dependency guard acima
            // ref: CR-01-04 (022) — checa também os métodos alvo: Enable() com alvo null lançaria no Awake
            if (PeerConnectedPausePatch.TargetType != null
                && AccessTools.Method(PeerConnectedPausePatch.TargetType, "OnPeerConnected") != null
                && AccessTools.Method(PeerDisconnectedPausePatch.TargetType, "OnPeerDisconnected") != null)
            {
                new PeerConnectedPausePatch().Enable();
                new PeerDisconnectedPausePatch().Enable();
            }

            // Vanilla continuous scav spawner refused before profile creation (backlog 010 — ref: AUD-01-08)
            new ActivateBotsWithoutWavePatch().Enable();

            // PERF-INSTR AUD-018-04 — temporary, remove after validation (item 018)
            new PerfInstrBuildPhasePatch().Enable();
            new PerfInstrRevealPhasePatch().Enable();

            // Enable Despawn Manager, Map Overlay & Corpse Cleanup Components
            TRLDynamicSpawn.Components.BotDespawnManager.Enable();
            TRLDynamicSpawn.Components.TRLMapBubbleOverlay.Enable();
            TRLDynamicSpawn.Components.CorpseCleanupManager.Enable();
            TRLDynamicSpawn.Components.SpawnPointReviewerManager.Enable(); // ref: 015-spawn-point-reviewer-debug
        }

        private void Update()
        {
        }
    };
}
