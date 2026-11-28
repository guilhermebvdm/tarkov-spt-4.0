using System;
using EFT;
using EFT.Game.Spawning;

namespace TRLDynamicSpawn.Helpers
{
    public static class SpawnPointHelper
    {
        public static bool IsSniperRole(WildSpawnType role)
        {
            if (role == WildSpawnType.marksman || role == WildSpawnType.bossBoarSniper) return true;
            string roleStr = role.ToString().ToLower();
            return roleStr.Contains("marksman") || roleStr.Contains("sniper") || roleStr.Contains("snipe");
        }

        // ref: 024 — "normal" = o que o próprio mod controla (Scav e PMC comuns); todo o resto é especial (boss, guarda,
        // Rogue, Raider, Bloodhound, cultista, sniper...). Mesma definição que o antigo DynamicSpawnManager._normalBotRoles
        // (agora removido) — fonte única da classificação, usada por GetSpecialBotsCount, BotDespawnManager e
        // DisableVanillaWavesPatch (ref: CR-01-04).
        public static bool IsNormalBotRole(WildSpawnType role)
        {
            return role == WildSpawnType.assault
                || role == WildSpawnType.cursedAssault
                || role == WildSpawnType.pmcUSEC
                || role == WildSpawnType.pmcBEAR;
        }

        public static bool IsSpecialRole(WildSpawnType role) => !IsNormalBotRole(role);

        // ref: 028 — tipo de ponto próprio que o papel pode usar; especiais (Raider, Rogue, boss, guarda) não usam
        public static bool TryGetCustomKind(WildSpawnType role, out CustomKind kind)
        {
            kind = CustomKind.Pmc;
            if (role == WildSpawnType.pmcUSEC || role == WildSpawnType.pmcBEAR) return true;
            if (role == WildSpawnType.assault || role == WildSpawnType.cursedAssault) { kind = CustomKind.Scav; return true; }
            if (role == WildSpawnType.marksman) { kind = CustomKind.Sniper; return true; }
            return false;
        }

        // ref: 028 — candidatos de ponto numa zona: pontos do jogo + pontos próprios do tipo do papel (somados, decisão do usuário)
        public static void AppendCandidates(BotZone zone, WildSpawnType role, System.Collections.Generic.List<ISpawnPoint> into)
        {
            into.Clear();
            if (zone == null) return;
            var points = zone.SpawnPoints;
            if (points != null)
            {
                for (int i = 0; i < points.Length; i++)
                    if (points[i] != null) into.Add(points[i]);
            }
            if (TryGetCustomKind(role, out var kind)) CustomSpawnRegistry.Append(kind, zone, into);
        }

        public static bool IsCultistRole(WildSpawnType role)
        {
            return role == WildSpawnType.sectantPriest ||
                   role == WildSpawnType.sectantWarrior ||
                   role == WildSpawnType.sectantOni ||
                   role == WildSpawnType.sectantPrizrak ||
                   role == WildSpawnType.sectantPredvestnik;
        }

        public static bool IsSniperZone(BotZone zone)
        {
            if (zone == null) return false;
            if (zone.SnipeZone) return true;
            string name = zone.NameZone ?? "";
            return name.IndexOf("snip", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("marksman", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static bool IsSniperSpawnPoint(ISpawnPoint sp, BotZone zone = null)
        {
            if (sp == null) return false;

            if (sp is CustomSpawnPoint custom && custom.IsSnipeZone) return true;

            try
            {
                if (sp.IsSnipeZone) return true;
            }
            catch { }

            try
            {
                string catStr = sp.Categories.ToString();
                if (catStr.IndexOf("marksman", StringComparison.OrdinalIgnoreCase) >= 0 || catStr.IndexOf("sniper", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }
            catch { }

            if (!string.IsNullOrEmpty(sp.Name) && (sp.Name.IndexOf("snip", StringComparison.OrdinalIgnoreCase) >= 0 || sp.Name.IndexOf("marksman", StringComparison.OrdinalIgnoreCase) >= 0))
                return true;

            if (!string.IsNullOrEmpty(sp.Infiltration) && (sp.Infiltration.IndexOf("snip", StringComparison.OrdinalIgnoreCase) >= 0 || sp.Infiltration.IndexOf("marksman", StringComparison.OrdinalIgnoreCase) >= 0))
                return true;

            if (!string.IsNullOrEmpty(sp.Id) && (sp.Id.IndexOf("snip", StringComparison.OrdinalIgnoreCase) >= 0 || sp.Id.IndexOf("marksman", StringComparison.OrdinalIgnoreCase) >= 0))
                return true;

            if (zone != null && IsSniperZone(zone)) return true;

            return false;
        }

        public static bool IsCommonPmcRole(WildSpawnType role)
        {
            return role == WildSpawnType.pmcUSEC || role == WildSpawnType.pmcBEAR;
        }

        // ref: 020 — BotZoneGate1/BotZoneGate2 na Labs só têm BossLocationSpawn nativo associado
        // a "pmcBot" (Raiders); confirmado em references/spt-source/.../locations/laboratory/base.json:389,412.
        // PMC comum (USEC/BEAR) nunca deve ser considerado pra essas duas zonas nesse mapa.
        public static bool IsRaiderExclusiveZone(string mapName, string zoneName)
        {
            if (string.IsNullOrEmpty(mapName) || string.IsNullOrEmpty(zoneName)) return false;
            if (!string.Equals(mapName, "laboratory", StringComparison.OrdinalIgnoreCase)) return false;
            return string.Equals(zoneName, "BotZoneGate1", StringComparison.OrdinalIgnoreCase)
                || string.Equals(zoneName, "BotZoneGate2", StringComparison.OrdinalIgnoreCase);
        }
    }
}
