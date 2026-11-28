using System;
using System.Collections.Generic;
using EFT;
using HarmonyLib;
using Comfort.Common;
using UnityEngine;
using TRLImmersiveCombatMedicine.Trauma;
using TRLImmersiveCombatMedicine.Medical;

namespace TRLImmersiveCombatMedicine.Fika
{
    public static class FikaBridge
    {
        private static GameWorld _trackedWorld;
        private static bool _personAddSubscribed;

        // ref: PA-01-01 — debounce por perfil para evitar rajada de pacotes repetidos se múltiplos jogadores entrarem em squad
        private static readonly Dictionary<string, float> _lastFaintSyncBroadcastTimes = new Dictionary<string, float>();

        public static void OnRaidStarted(GameWorld gw)
        {
            OnRaidEnded();
            if (gw == null || gw is HideoutGameWorld) return;
            EnsureTrackingActive(gw);
        }

        public static void OnRaidEnded()
        {
            if (_personAddSubscribed && _trackedWorld != null)
            {
                // ref: Assembly-CSharp/EFT/GameWorld.cs:991 — desinscrição explícita no fim de raid (AP-01/AP-04)
                _trackedWorld.OnPersonAdd -= OnPersonAdd;
            }
            _personAddSubscribed = false;
            _trackedWorld = null;
            _lastFaintSyncBroadcastTimes.Clear();
        }

        public static void EnsureTrackingActive(GameWorld gw)
        {
            if (gw == null || gw is HideoutGameWorld) return;

            // ref: PA-01-02 — detecção de troca de mundo (World Swap / Transit): limpa o mundo anterior antes de assinar no novo
            if (_trackedWorld != null && !ReferenceEquals(gw, _trackedWorld))
            {
                OnRaidEnded();
            }

            if (_personAddSubscribed) return;

            _trackedWorld = gw;
            // ref: Assembly-CSharp/EFT/GameWorld.cs:991,2305 — subscribe no evento nativo que avisa novos registros de jogador
            gw.OnPersonAdd += OnPersonAdd;
            _personAddSubscribed = true;
        }

        private static void OnPersonAdd(IPlayer person)
        {
            try
            {
                if (person == null) return;
                var p = person as Player;
                // Ignora bots e o próprio jogador local — só reage à chegada de outros jogadores humanos (invasão / late join)
                if (p == null || p.IsAI || p.IsYourPlayer) return;

                SyncActiveFaintsOnPlayerJoined(p);
            }
            catch (Exception ex)
            {
                TraumaState.Logger?.LogError($"[FikaBridge] Erro em OnPersonAdd: {ex}");
            }
        }

        /// <summary>
        /// Sincroniza o estado de desmaio ativo para um jogador remoto que entrou na raid em andamento.
        /// </summary>
        public static void SyncActiveFaintsOnPlayerJoined(Player newcomer)
        {
            var gw = Singleton<GameWorld>.Instance;
            if (gw == null) return;

            float now = Time.time;

            // 1. Autoridade do próprio jogador: se EU estou desmaiado e vivo, retransmito meu estado
            var mainPlayer = gw.MainPlayer;
            if (mainPlayer != null && mainPlayer.HealthController != null && mainPlayer.HealthController.IsAlive)
            {
                string myId = mainPlayer.ProfileId;
                if (TraumaState.BlackoutTimers.TryGetValue(myId, out float deadline) && deadline > now)
                {
                    if (CanBroadcastFaintSync(myId, now))
                    {
                        float remaining = Mathf.Max(0.5f, deadline - now);
                        float grace = remaining + 5f;
                        if (TraumaState.GraceTimers.TryGetValue(myId, out float graceDeadline) && graceDeadline > now)
                            grace = Mathf.Max(remaining, graceDeadline - now);

                        BandAidNetworkHandler.SendTraumaFaintPacket(myId, true, remaining, grace);
                        _lastFaintSyncBroadcastTimes[myId] = now;
                        TraumaState.Logger?.LogInfo($"[FaintSync] Re-sincronizando desmaio local para {newcomer.ProfileId}: restam {remaining:F1}s");
                    }
                }
            }

            // 2. Autoridade do Host: se este processo for o FikaServer, sincroniza bots desmaiados e reforça peers
            if (Singleton<global::Fika.Core.Networking.FikaServer>.Instantiated)
            {
                // Copia temporária das chaves para evitar modificação concorrente durante iteração
                var profileIds = new List<string>(TraumaState.BlackoutTimers.Keys);
                for (int i = 0; i < profileIds.Count; i++)
                {
                    string profileId = profileIds[i];
                    if (!TraumaState.BlackoutTimers.TryGetValue(profileId, out float deadline)) continue;

                    if (deadline <= now) continue;
                    if (mainPlayer != null && profileId == mainPlayer.ProfileId) continue; // já tratado acima

                    var victim = gw.GetAlivePlayerByProfileID(profileId);
                    if (victim == null || victim.HealthController == null || !victim.HealthController.IsAlive) continue;

                    if (CanBroadcastFaintSync(profileId, now))
                    {
                        float remaining = Mathf.Max(0.5f, deadline - now);
                        float grace = remaining + 5f;
                        if (TraumaState.GraceTimers.TryGetValue(profileId, out float graceDeadline) && graceDeadline > now)
                            grace = Mathf.Max(remaining, graceDeadline - now);

                        BandAidNetworkHandler.SendTraumaFaintPacket(profileId, true, remaining, grace);
                        _lastFaintSyncBroadcastTimes[profileId] = now;
                        TraumaState.Logger?.LogInfo($"[FaintSync] Host retransmitiu desmaio de {profileId} para invasor {newcomer.ProfileId}: restam {remaining:F1}s");
                    }
                }
            }
        }

        // ref: item 026 (PA-01-01 / CR-01-01 / CR-01-02) — debounce defensivo contra tempestade de pacotes em squad
        private static bool CanBroadcastFaintSync(string profileId, float now)
        {
            if (_lastFaintSyncBroadcastTimes.TryGetValue(profileId, out float lastTime))
            {
                // ref: CR-01-01 — se o relógio retroceder (transit/world-swap), reseta o timestamp defensivamente
                if (now < lastTime)
                {
                    _lastFaintSyncBroadcastTimes[profileId] = now;
                    return true;
                }

                // Debounce de 1.0s para evitar flood se múltiplos jogadores conectarem em rajada
                if (now - lastTime < 1.0f) return false;
            }
            return true;
        }

        // Chama isso quando desmaiar/acordar
        public static void SyncFaintStatus(Player player, bool isFainted)
        {
            if (player == null) return;

            // Atualiza localmente
            UpdateFaintedList(player.ProfileId, isFainted);

            // ref: CR-02 — AUTORIDADE de emissão: só o processo DONO do estado envia
            // pacote sobre este ProfileId (humano local ou bot deste host). Sem o
            // guard, um futuro fix do CR-01-28 faria o host emitir false prematuro
            // sobre players remotos usando a config local errada.
            if (!player.IsYourPlayer && !player.IsAI) return;

            // ref: CR-01-02 — propaga aos peers (host espelha timers e controla o
            // aggro dos bots). A duração viaja no pacote.
            // ref: item 008 (RANGE-READY concluído) — o pacote carrega o valor ROLADO daquele
            // desmaio (via BlackoutTimers, linha abaixo) sempre que isFainted=true; o fallback só
            // serve o caso defensivo em que BlackoutTimers ainda não tem entrada (não deveria
            // ocorrer — HealthPatches.cs grava os dois juntos — mas evita duration<=0 no pacote).
            // Fallback usa o MÍNIMO configurado (não o antigo ConfigBlackoutDuration, removido):
            // errar para o lado de uma duração mais curta é mais seguro que travar o alvo mais
            // tempo que o configurado.
            float duration = TRLImmersiveCombatMedicinePlugin.ConfigBlackoutDurationMin.Value;
            if (isFainted && TraumaState.BlackoutTimers.TryGetValue(player.ProfileId, out float deadline))
                duration = Mathf.Max(1f, deadline - Time.time);
            BandAidNetworkHandler.SendTraumaFaintPacket(player.ProfileId, isFainted, duration, duration + 5f);
        }

        // Método auxiliar para gerenciar a lista
        public static void UpdateFaintedList(string profileId, bool isFainted)
        {
            if (isFainted)
            {
                if (!TraumaState.FaintedPlayerIds.Contains(profileId))
                    TraumaState.FaintedPlayerIds.Add(profileId);
            }
            else
            {
                if (TraumaState.FaintedPlayerIds.Contains(profileId))
                    TraumaState.FaintedPlayerIds.Remove(profileId);
            }
        }
    }
}
