using System.Collections.Generic;
using EFT;
using EFT.Game.Spawning;
using TRLDynamicSpawn.Models;
using UnityEngine;
using UnityEngine.AI;

namespace TRLDynamicSpawn.Helpers
{
    public enum CustomKind { Pmc, Scav, Sniper }

    /// <summary>
    /// ref: 028 — pontos de spawn próprios (listas do painel), somados aos pontos do jogo. Construído uma vez por raid
    /// depois que as listas são baixadas; cada ponto é validado no NavMesh e atribuído à BotZone do ponto de spawn do jogo
    /// mais próximo e compatível, herdando o CorePointId dele (o motor só usa Position e CorePointId do ponto,
    /// Assembly-CSharp/EFT/BotSpawner.cs:908-911). Guarda referências a BotZone: Clear() no fim da raid (ClearStaticState).
    /// </summary>
    public static class CustomSpawnRegistry
    {
        private const float MaxDistToGamePointMeters = 60f;

        private static readonly Dictionary<CustomKind, Dictionary<BotZone, List<CustomSpawnPoint>>> _byKind =
            new Dictionary<CustomKind, Dictionary<BotZone, List<CustomSpawnPoint>>>();
        private static readonly HashSet<string> _warned = new HashSet<string>();
        private static readonly int[] _counts = new int[3];

        public static void Clear()
        {
            _byKind.Clear();
            _warned.Clear();
            _counts[0] = _counts[1] = _counts[2] = 0;
        }

        public static void Build(BotSpawner spawner, string mapKey,
            Dictionary<string, List<Vector3Model>> pmc,
            Dictionary<string, List<Vector3Model>> scav,
            Dictionary<string, List<Vector3Model>> sniper)
        {
            Clear();
            if (spawner == null || spawner.AllBotZones == null || string.IsNullOrEmpty(mapKey)) return;
            Add(CustomKind.Pmc, spawner.AllBotZones, mapKey, pmc);
            Add(CustomKind.Scav, spawner.AllBotZones, mapKey, scav);
            Add(CustomKind.Sniper, spawner.AllBotZones, mapKey, sniper);

            // PA-01-02 — aviso único de rollout por raid (as chaves já vinham ligadas no config.json)
            if (pmc != null || scav != null || sniper != null)
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Pontos próprios ativos em '{mapKey}': {_counts[0]} de PMC, {_counts[1]} de Scav, {_counts[2]} de Sniper (somados aos do jogo).");
        }

        private static void Add(CustomKind kind, BotZone[] zones, string mapKey, Dictionary<string, List<Vector3Model>> src)
        {
            if (src == null) return;   // chave desligada no painel
            if (!src.TryGetValue(mapKey, out var list) || list == null || list.Count == 0)
            {
                WarnOnce("empty:" + kind, $"[TRL-DynamicSpawn] Lista de pontos próprios de {kind} vazia em '{mapKey}'; usando só os pontos do jogo.");
                return;
            }

            var perZone = new Dictionary<BotZone, List<CustomSpawnPoint>>();
            int dropped = 0;
            for (int i = 0; i < list.Count; i++)
            {
                var v = list[i];
                if (v == null) { dropped++; continue; }
                var pos = new Vector3(v.X, v.Y, v.Z);
                if (!NavMesh.SamplePosition(pos, out NavMeshHit hit, 1.0f, NavMesh.AllAreas)) { dropped++; continue; }

                // PA-01-01 — vizinho entre os pontos de SPAWN do jogo (GetClosestZone mede pontos de patrulha, BotSpawner.cs:445-447)
                var nearest = NearestCompatibleGamePoint(zones, hit.position, kind, out BotZone zone, out float dist);
                if (nearest == null || zone == null || dist > MaxDistToGamePointMeters) { dropped++; continue; }

                var cp = new CustomSpawnPoint
                {
                    Position = hit.position,
                    BotZoneName = zone.NameZone,
                    IsSnipeZone = kind == CustomKind.Sniper,
                    CorePointId = nearest.CorePointId,   // grupo de caminho do vizinho (BotCreatorClass.cs:156)
                    Name = "TRLCustomSpawn"
                };
                if (!perZone.TryGetValue(zone, out var l)) perZone[zone] = l = new List<CustomSpawnPoint>();
                l.Add(cp);
            }

            _byKind[kind] = perZone;
            _counts[(int)kind] = list.Count - dropped;
            if (dropped > 0)
                WarnOnce("drop:" + kind, $"[TRL-DynamicSpawn] {dropped} ponto(s) próprio(s) de {kind} descartado(s) em '{mapKey}' (fora do NavMesh ou a mais de {MaxDistToGamePointMeters:F0} m de um ponto do jogo compatível).");
        }

        /// <summary>Acrescenta a 'into' os pontos próprios do tipo atribuídos à zona.</summary>
        public static void Append(CustomKind kind, BotZone zone, List<ISpawnPoint> into)
        {
            if (zone == null || into == null) return;
            if (_byKind.TryGetValue(kind, out var perZone) && perZone.TryGetValue(zone, out var l))
            {
                for (int i = 0; i < l.Count; i++) into.Add(l[i]);
            }
        }

        private static ISpawnPoint NearestCompatibleGamePoint(BotZone[] zones, Vector3 pos, CustomKind kind, out BotZone zone, out float dist)
        {
            zone = null;
            dist = float.MaxValue;
            ISpawnPoint best = null;
            float bestSq = float.MaxValue;
            bool wantSniper = kind == CustomKind.Sniper;
            for (int z = 0; z < zones.Length; z++)
            {
                var bz = zones[z];
                if (bz == null || bz.SpawnPoints == null) continue;
                for (int s = 0; s < bz.SpawnPoints.Length; s++)
                {
                    var sp = bz.SpawnPoints[s];
                    if (sp == null) continue;
                    if (SpawnPointHelper.IsSniperSpawnPoint(sp, bz) != wantSniper) continue;   // tipo compatível
                    float dSq = (sp.Position - pos).sqrMagnitude;
                    if (dSq < bestSq)
                    {
                        bestSq = dSq;
                        best = sp;
                        zone = bz;
                    }
                }
            }
            if (best != null) dist = Mathf.Sqrt(bestSq);
            return best;
        }

        private static void WarnOnce(string key, string msg)
        {
            if (_warned.Add(key)) Plugin.LogSource.LogWarning(msg);
        }
    }
}
