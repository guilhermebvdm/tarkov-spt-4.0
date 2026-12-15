using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using TRL_SpeakFromTarkov.Network;

namespace TRL_SpeakFromTarkov.UI
{
    [Serializable]
    public class PlayerVolumeData
    {
        public string ProfileId = string.Empty;
        public string Nickname = string.Empty;
        public float Volume = 1.0f;
        public bool IsMuted = false;
    }

    [Serializable]
    public class PlayerVolumeConfig
    {
        public List<PlayerVolumeData> Players = new List<PlayerVolumeData>();
    }

    /// <summary>
    /// Store estático de volumes individuais e mutes por jogador (persistido em JSON).
    /// Item 026 (AUD-04-06): camada IMGUI legada removida — a interface ativa vive em SftSettingsModalView (Alt + P).
    /// </summary>
    public static class PlayerVolumeMixerHUD
    {
        private static readonly Dictionary<string, float> _playerVolumes = new Dictionary<string, float>();
        private static readonly HashSet<string> _mutedPlayers = new HashSet<string>();
        private static readonly Dictionary<string, string> _playerNicknames = new Dictionary<string, string>();

        private static string ConfigFilePath => Path.Combine(BepInEx.Paths.ConfigPath, "TRL-SpeakFromTarkov-PlayersVolume.json");

        // AUD-03-07 + AUD-04-02: debounce da persistência em disco — SetPlayerVolume só marca "sujo";
        // a escrita real acontece no máximo 1x/segundo via TickAutoSave() (chamado por VoipController.Update),
        // ou imediatamente nos pontos de fechamento (SftSettingsModalView.OnDestroy / VoipController.Cleanup).
        private static bool _saveDirty = false;
        private static float _lastSaveRealtime = 0f;
        private const float SaveThrottleSeconds = 1.0f;

        static PlayerVolumeMixerHUD()
        {
            LoadConfig();
        }

        internal static void TickAutoSave()
        {
            if (_saveDirty && Time.realtimeSinceStartup - _lastSaveRealtime >= SaveThrottleSeconds)
            {
                FlushPendingSave();
            }
        }

        public static float GetPlayerEffectiveVolume(string profileId)
        {
            if (string.IsNullOrEmpty(profileId)) return 1.0f;
            if (_mutedPlayers.Contains(profileId)) return 0.0f;
            if (_playerVolumes.TryGetValue(profileId, out float vol)) return vol;
            return 1.0f;
        }

        public static void SetPlayerVolume(string profileId, float volume)
        {
            if (string.IsNullOrEmpty(profileId)) return;
            volume = Mathf.Clamp(volume, 0.0f, 2.0f);
            _playerVolumes[profileId] = volume;
            ApplyToSpeaker(profileId); // imediato — é o áudio em tempo real, não a persistência
            _saveDirty = true;
        }

        internal static void FlushPendingSave()
        {
            if (!_saveDirty) return;
            _saveDirty = false;
            _lastSaveRealtime = Time.realtimeSinceStartup;
            SaveConfig();
        }

        public static void SetPlayerMuted(string profileId, bool muted)
        {
            if (string.IsNullOrEmpty(profileId)) return;
            if (muted) _mutedPlayers.Add(profileId);
            else _mutedPlayers.Remove(profileId);
            ApplyToSpeaker(profileId);
            SaveConfig();
        }

        public static bool IsPlayerMuted(string profileId)
        {
            return !string.IsNullOrEmpty(profileId) && _mutedPlayers.Contains(profileId);
        }

        public static float GetSavedRawVolume(string profileId)
        {
            if (string.IsNullOrEmpty(profileId)) return 1.0f;
            return _playerVolumes.TryGetValue(profileId, out float vol) ? vol : 1.0f;
        }

        public static string? GetSavedNickname(string profileId)
        {
            if (string.IsNullOrEmpty(profileId)) return null;
            return _playerNicknames.TryGetValue(profileId, out string nick) && !string.IsNullOrEmpty(nick) ? nick : null;
        }

        public static void RegisterNickname(string profileId, string nickname)
        {
            if (string.IsNullOrEmpty(profileId) || string.IsNullOrEmpty(nickname)) return;
            _playerNicknames[profileId] = nickname;
        }

        public static void ResetAllPlayersToDefault()
        {
            var keys = _playerVolumes.Keys.Union(_mutedPlayers).ToList();
            _playerVolumes.Clear();
            _mutedPlayers.Clear();
            foreach (var k in keys)
            {
                ApplyToSpeaker(k);
            }
            _saveDirty = false;
            SaveConfig();
        }

        private static void ApplyToSpeaker(string profileId)
        {
            float effVol = GetPlayerEffectiveVolume(profileId);
            if (SftNetwork.Instance != null)
            {
                var speaker = SftNetwork.Instance.GetRemoteSpeaker(profileId);
                if (speaker != null)
                {
                    speaker.SetVolume(effVol);
                }
            }
        }

        private static void LoadConfig()
        {
            try
            {
                if (File.Exists(ConfigFilePath))
                {
                    string json = File.ReadAllText(ConfigFilePath);
                    var cfg = JsonUtility.FromJson<PlayerVolumeConfig>(json);
                    if (cfg != null && cfg.Players != null)
                    {
                        _playerVolumes.Clear();
                        _mutedPlayers.Clear();
                        _playerNicknames.Clear();

                        foreach (var p in cfg.Players)
                        {
                            if (!string.IsNullOrEmpty(p.ProfileId))
                            {
                                _playerVolumes[p.ProfileId] = p.Volume;
                                if (p.IsMuted) _mutedPlayers.Add(p.ProfileId);
                                if (!string.IsNullOrEmpty(p.Nickname)) _playerNicknames[p.ProfileId] = p.Nickname;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                VoIPPlugin.Log.LogWarning($"[SFT-MIXER] Erro ao carregar configurações de volume dos jogadores: {ex.Message}");
            }
        }

        private static void SaveConfig()
        {
            try
            {
                var cfg = new PlayerVolumeConfig();
                var allIds = new HashSet<string>(_playerVolumes.Keys.Concat(_mutedPlayers).Concat(_playerNicknames.Keys));

                foreach (var id in allIds)
                {
                    float vol = _playerVolumes.TryGetValue(id, out float v) ? v : 1.0f;
                    bool muted = _mutedPlayers.Contains(id);
                    string nick = _playerNicknames.TryGetValue(id, out string n) ? n : id;

                    cfg.Players.Add(new PlayerVolumeData
                    {
                        ProfileId = id,
                        Nickname = nick,
                        Volume = vol,
                        IsMuted = muted
                    });
                }

                string json = JsonUtility.ToJson(cfg, true);
                File.WriteAllText(ConfigFilePath, json);
            }
            catch (Exception ex)
            {
                VoIPPlugin.Log.LogWarning($"[SFT-MIXER] Erro ao salvar configurações de volume dos jogadores: {ex.Message}");
            }
        }
    }
}
