using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Game.Spawning;
using TRLDynamicSpawn.Models;
using UnityEngine;

namespace TRLDynamicSpawn.Helpers
{
    public enum SpawnStage
    {
        None = 0,
        InsideBubbleHidden = 1,          // etapa 1: dentro da bolha e fora de vista
        OutsideBubbleHidden = 2,         // etapa 2: fora da bolha e fora de vista
        LegacyInsideBubbleVisible = 3    // só para chamadas do jogo (modOwned = false): comportamento antigo preservado
    }

    /// <summary>
    /// ref: 030 — escolha do ponto de nascimento, movida de TryToSpawnInZoneAndDelayPatch (Patches.cs). Para spawn do mod
    /// (modOwned = true) a ordem é: dentro da bolha e fora de vista → fora da bolha e fora de vista → nenhum (o chamador
    /// adia). Nunca devolve ponto à vista nem dentro da distância segura. Para chamadas do jogo (modOwned = false) mantém a
    /// etapa antiga "dentro da bolha mesmo à vista". Buffers estáticos reaproveitados: só chamar na main thread.
    /// </summary>
    public static class SpawnPointSelector
    {
        private static readonly List<ISpawnPoint> _candidates = new List<ISpawnPoint>(128);
        private static readonly List<ISpawnPoint> _strict = new List<ISpawnPoint>(64);
        private static readonly List<ISpawnPoint> _noLos = new List<ISpawnPoint>(64);
        private static readonly List<ISpawnPoint> _noBubble = new List<ISpawnPoint>(64);
        private static readonly List<Player> _humans = new List<Player>(8);
        private static readonly List<float> _distBuffer = new List<float>(64);

        /// <summary>Mesma coleta de jogadores que o prefix usava: humanos vivos (inclui o local), sem o "jogador" da headless.</summary>
        public static List<Player> CollectHumans()
        {
            _humans.Clear();
            var gameWorld = Singleton<GameWorld>.Instance;
            var playersList = gameWorld?.AllAlivePlayersList;
            if (playersList == null) return _humans;
            for (int i = 0; i < playersList.Count; i++)
            {
                var p = playersList[i];
                if (p == null || p.Profile == null) continue;
                if (p.IsAI && !p.IsYourPlayer) continue;
                if (TRLDynamicSpawn.Components.DynamicSpawnManager.IsHeadlessPlayer(p)) continue;   // headless
                _humans.Add(p);
            }
            return _humans;
        }

        public static string CurrentMapName()
        {
            var gameWorld = Singleton<GameWorld>.Instance;
            return (gameWorld?.LocationId ?? gameWorld?.MainPlayer?.Location ?? "").ToLower();
        }

        /// <summary>
        /// Escolhe o ponto. preferNear: quando informado, devolve o aprovado mais perto dessa posição (seguidor/guarda,
        /// PA-02-06 do item 029) em vez de sortear. Devolve null quando nenhum ponto passa (o chamador do mod adia).
        /// </summary>
        public static ISpawnPoint Choose(BotZone zone, WildSpawnType role, bool modOwned, Vector3? preferNear,
                                         out SpawnStage stage, out float nearestHumanDist)
        {
            stage = SpawnStage.None;
            nearestHumanDist = float.MaxValue;
            if (zone == null) return null;

            SpawnPointHelper.AppendCandidates(zone, role, _candidates);   // item 028: pontos do jogo + próprios
            if (_candidates.Count == 0) return null;

            _strict.Clear();
            _noLos.Clear();
            _noBubble.Clear();

            string mapName = CurrentMapName();
            var players = CollectHumans();
            var mapSettings = MapNameHelper.GetMapSettings(ServerConfigProvider.Config, mapName);

            double safeDist = mapSettings != null ? mapSettings.SafeZoneDistance : (mapName.Contains("factory") || mapName.Contains("sandbox") || mapName.Contains("laboratory") ? 15.0 : 30.0);
            bool enableLos = Settings.enableLoSCulling.Value;
            float losDist = Settings.losCullingDistance.Value;
            float maxDist = 300f;
            bool isBubbleEnabled = Settings.enableSpawnBubble.Value;
            if (mapSettings != null)
            {
                isBubbleEnabled = isBubbleEnabled && mapSettings.EnableSpawnBubble;
                maxDist = mapSettings.SpawnBubbleDistance;
            }
            float maxDistSq = maxDist * maxDist;
            float heightLimit = (mapName.Contains("factory") || mapName.Contains("sandbox") || mapName.Contains("laboratory") || mapName.Contains("interchange") || mapName.Contains("tarkovstreets") || mapName.Contains("shoreline") || mapName.Contains("rezervbase")) ? 4.0f : 15.0f;
            float limitW = System.Math.Max((float)safeDist, 5f);
            float limitH = System.Math.Max(heightLimit, 3f);
            bool isSniperBot = SpawnPointHelper.IsSniperRole(role);

            for (int c = 0; c < _candidates.Count; c++)
            {
                var checkPoint = _candidates[c];
                if (checkPoint == null) continue;

                // Regra bilateral de sniper: bot não-sniper nunca usa ponto de sniper e vice-versa
                bool isSniperPoint = SpawnPointHelper.IsSniperSpawnPoint(checkPoint, zone);
                if (isSniperBot != isSniperPoint) continue;

                bool insideBubble = true;
                bool outsideSafe = true;
                bool hasLoS = false;

                if (players.Count > 0)
                {
                    if (isBubbleEnabled)
                    {
                        bool closeEnough = false;
                        for (int pIdx = 0; pIdx < players.Count; pIdx++)
                        {
                            if ((players[pIdx].Position - checkPoint.Position).sqrMagnitude <= maxDistSq) { closeEnough = true; break; }
                        }
                        if (!closeEnough) insideBubble = false;
                    }

                    // Distância segura (elipse horizontal + vertical): inviolável
                    for (int pIdx = 0; pIdx < players.Count; pIdx++)
                    {
                        var p = players[pIdx];
                        float dx = p.Position.x - checkPoint.Position.x;
                        float dz = p.Position.z - checkPoint.Position.z;
                        float dh = (float)System.Math.Sqrt(dx * dx + dz * dz);
                        float dv = System.Math.Abs(p.Position.y - checkPoint.Position.y);
                        if (dh < nearestHumanDist) nearestHumanDist = dh;
                        if ((dh / limitW) + (dv / limitH) <= 1.0f) { outsideSafe = false; break; }
                    }

                    if (outsideSafe && enableLos)
                        hasLoS = LoSCache.CheckLoSToPlayers(checkPoint.Position, players, losDist);
                }

                if (!outsideSafe) continue;
                if (insideBubble && !hasLoS) _strict.Add(checkPoint);
                if (insideBubble) _noLos.Add(checkPoint);   // só usada no modo legado (chamadas do jogo)
                if (!hasLoS) _noBubble.Add(checkPoint);
            }

            if (_strict.Count > 0)
            {
                stage = SpawnStage.InsideBubbleHidden;
                return preferNear.HasValue ? Nearest(_strict, preferNear.Value) : Pick(_strict);
            }
            // Chamadas do jogo: ordem antiga intacta (dentro da bolha mesmo à vista, depois fora da bolha) — Patches.cs antes do 030
            if (!modOwned && _noLos.Count > 0)
            {
                stage = SpawnStage.LegacyInsideBubbleVisible;
                return Pick(_noLos);
            }
            if (_noBubble.Count > 0)
            {
                stage = SpawnStage.OutsideBubbleHidden;
                if (!modOwned)
                {
                    Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] MASTER FALLBACK: Spawning outside bubble in {zone.NameZone} to prevent spawn drop.");
                    return Pick(_noBubble);   // jogo: sorteio simples, como antes
                }
                // PA-01-03 — fora da bolha: primeiro quartil por distância ao jogador mais próximo (teleporte anda menos)
                return preferNear.HasValue ? Nearest(_noBubble, preferNear.Value) : PickNearestQuartile(_noBubble, players);
            }
            return null;
        }

        private static ISpawnPoint Pick(List<ISpawnPoint> l) => l[Random.Range(0, l.Count)];

        private static ISpawnPoint Nearest(List<ISpawnPoint> l, Vector3 pos)
        {
            ISpawnPoint best = null;
            float bestSq = float.MaxValue;
            for (int i = 0; i < l.Count; i++)
            {
                float d = (l[i].Position - pos).sqrMagnitude;
                if (d < bestSq) { bestSq = d; best = l[i]; }
            }
            return best;
        }

        private static ISpawnPoint PickNearestQuartile(List<ISpawnPoint> l, List<Player> players)
        {
            if (players == null || players.Count == 0 || l.Count < 4) return Pick(l);
            _distBuffer.Clear();
            for (int i = 0; i < l.Count; i++)
            {
                float best = float.MaxValue;
                for (int p = 0; p < players.Count; p++)
                {
                    float d = (players[p].Position - l[i].Position).sqrMagnitude;
                    if (d < best) best = d;
                }
                _distBuffer.Add(best);
            }
            // limiar = 25% menor distância (ordena uma cópia dos valores; lista pequena, uma vez por grupo)
            var sorted = new List<float>(_distBuffer);
            sorted.Sort();
            float threshold = sorted[Mathf.Max(0, (sorted.Count / 4) - 1)];
            int eligible = 0;
            for (int i = 0; i < _distBuffer.Count; i++) if (_distBuffer[i] <= threshold) eligible++;
            int pick = Random.Range(0, eligible);
            for (int i = 0; i < _distBuffer.Count; i++)
            {
                if (_distBuffer[i] > threshold) continue;
                if (pick-- == 0) return l[i];
            }
            return Pick(l);
        }
    }
}
