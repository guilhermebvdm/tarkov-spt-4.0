using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TRLDynamicSpawn.Helpers;

namespace TRLDynamicSpawn.Patches
{
    /// <summary>
    /// ref: 024 — onda nativa de papel especial (Raider, Rogue, Bloodhound, boss...) não espera vaga no teto de bots.
    /// O Spawn confere o teto só quando !wave.IgnoreMaxBots (BossSpawnerClass.cs:260-263); com o mapa cheio de PMCs a onda
    /// ficava na fila de atraso do jogo para sempre. BossSpawnerClass = BotBossSpawn no 4.1 (consolidated-mappings.txt) —
    /// rótulo, não pinado (AP-09). Seita (cultista) fica de fora: o jogo abre espaço para ela (BossSpawnerClass.cs:264-277).
    /// </summary>
    public class SpecialWaveCapExemptPatch : ModulePatch
    {
        public static readonly MethodBase Target = AccessTools.Method(typeof(BossSpawnerClass), "Spawn",
            new[] { typeof(BossLocationSpawn), typeof(BotSpawnParams), typeof(BotCreationDataClass) });

        protected override MethodBase GetTargetMethod()
        {
            // ref: Assembly-CSharp/BossSpawnerClass.cs:251 — public async Task Spawn(BossLocationSpawn, BotSpawnParams, BotCreationDataClass = null)
            return Target;
        }

        [PatchPrefix]
        private static void Prefix(BossLocationSpawn wave)
        {
            try
            {
                if (wave == null) return;
                if (FikaHelper.IsClient()) return;                       // convidado FIKA: não roda spawn do mod
                var role = wave.BossType;                                // ref: BossLocationSpawn.cs:82/150
                if (!SpawnPointHelper.IsSpecialRole(role)) return;
                // ref: PA-01-01 — seita: o jogo abre espaço expulsando bots comuns (BossSpawnerClass.cs:264-277)
                if (SpawnPointHelper.IsCultistRole(role)) return;

                // ref: PA-01-02 — loga a CADA Spawn (poucas por raid) com o valor antes/depois: prova a isenção na raid2
                // mesmo que o objeto da onda seja reaproveitado e separa "já veio isenta" de "o mod isentou"
                bool before = wave.IgnoreMaxBots;                        // ref: BossLocationSpawn.cs:58
                wave.IgnoreMaxBots = true;                               // lido em BossSpawnerClass.cs:260
                if (Settings.enableDebugLogs.Value)
                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Special wave Spawn: {wave.BossName} zone='{wave.BossZone}' trigger='{wave.TriggerName}:{wave.TriggerId}' time={wave.Time} escort={wave.EscortCount} IgnoreMaxBots(antes)={before} -> true");
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError($"[TRL-DynamicSpawn] SpecialWaveCapExemptPatch: {ex}");
            }
        }
    }

    /// <summary>
    /// ref: 024 — sniper vanilla (onda regular ou spawner contínuo) não espera vaga no teto nem no espaço da zona, desde que
    /// a zona esteja vazia (preserva o anti-duplicado do mod). TryToSpawnInZoneInner não é virtual (AP-03): é o funil das duas
    /// implementações de TrySpawnFreeInner (GClass1889/GClass1890) e da onda regular (BotSpawner.cs:417).
    /// ref: PA-01-05 — sem guard de IsGeneratingDynamicWave: os spawns do mod já chegam com withCheckMinMax=false.
    /// </summary>
    public class SniperCapExemptPatch : ModulePatch
    {
        public static readonly MethodBase Target = AccessTools.Method(typeof(BotSpawner), nameof(BotSpawner.TryToSpawnInZoneInner));

        protected override MethodBase GetTargetMethod()
        {
            // ref: Assembly-CSharp/EFT/BotSpawner.cs:467
            return Target;
        }

        [PatchPrefix]
        private static void Prefix(BotSpawner __instance, BotZone botZone, BotCreationDataClass data, ref bool withCheckMinMax)
        {
            try
            {
                if (!withCheckMinMax || botZone == null) return;           // spawns do mod: withCheckMinMax=false -> saem aqui
                if (FikaHelper.IsClient()) return;

                var profiles = data?.Profiles;                              // ref: BotCreationDataClass.cs:58
                if (profiles == null || profiles.Count == 0) return;
                var settings = profiles[0]?.Info?.Settings;
                if (settings == null || settings.Role != WildSpawnType.marksman) return;

                var inZone = __instance.BotGame?.BotsController?.Bots?.GetListByZone(botZone);  // ref: BotsClass.cs:155
                if (inZone != null && inZone.Count > 0) return;            // zona ocupada: o motor decide (anti-duplicado)

                withCheckMinMax = false;                                    // pula HaveFreeSpace (BotSpawner.cs:493) e CheckOnMax (:503)
                if (Settings.enableDebugLogs.Value)
                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Sniper spawn exempt from bot cap in zone '{botZone.NameZone}'.");
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError($"[TRL-DynamicSpawn] SniperCapExemptPatch: {ex}");
            }
        }
    }
}
