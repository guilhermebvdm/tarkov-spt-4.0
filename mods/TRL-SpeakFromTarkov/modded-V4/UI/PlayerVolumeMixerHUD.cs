using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using Comfort.Common;
using EFT;
using UnityEngine;
using Fika.Core.Networking;
using TRL_SpeakFromTarkov.Audio;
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

    public class PlayerVolumeMixerHUD : MonoBehaviour
    {
        public static PlayerVolumeMixerHUD Instance { get; private set; } = null!;
        public bool IsOpen { get; private set; } = false;

        private static readonly Dictionary<string, float> _playerVolumes = new Dictionary<string, float>();
        private static readonly HashSet<string> _mutedPlayers = new HashSet<string>();
        private static readonly Dictionary<string, string> _playerNicknames = new Dictionary<string, string>();

        private static string ConfigFilePath => Path.Combine(BepInEx.Paths.ConfigPath, "TRL-SpeakFromTarkov-PlayersVolume.json");

        // AUD-03-07: debounce da persistência em disco — SetPlayerVolume só marca "sujo"; a
        // escrita real (File.WriteAllText) acontece no máximo 1x/segundo via Update(), ou
        // imediatamente nos pontos de fechamento (Close/OnDestroy/OnApplicationQuit) pra não
        // perder o último ajuste. Sem volatile: tudo aqui roda só na main thread (OnGUI/Update
        // são callbacks do Unity), sem acesso cross-thread.
        private static bool _saveDirty = false;
        private static float _lastSaveRealtime = 0f;
        private const float SaveThrottleSeconds = 1.0f;

        private Texture2D? _bgDimTex;
        private Texture2D? _panelTex;
        private Texture2D? _headerTex;
        private Texture2D? _rowBgTex;
        private Texture2D? _btnTex;
        private Texture2D? _btnHoverTex;
        private Texture2D? _btnDangerTex;
        private Texture2D? _btnSuccessTex;

        private Vector2 _scrollPos = Vector2.zero;

        // AUD-03-06: GUIStyle cacheados (mesmo padrão já usado em VoipHUD.cs/InRaidVoipHUD.cs
        // desde a Review 02) — antes, `new GUIStyle(...)` era alocado a cada OnGUI/DrawPlayerRow.
        private GUIStyle? _headerStyle;
        private GUIStyle? _closeBtnStyle;
        private GUIStyle? _subHeaderStyle;
        private GUIStyle? _emptyStyle;
        private GUIStyle? _resetAllStyle;
        private GUIStyle? _doneStyle;
        private GUIStyle? _nameStyle;
        private GUIStyle? _volLabelStyle;
        private GUIStyle? _muteBtnStyle;

        void Awake()
        {
            Instance = this;
            LoadConfig();
            InitTextures();
        }

        private void InitTextures()
        {
            _bgDimTex       = MakeTex(new Color(0f, 0f, 0f, 0.65f));
            _panelTex      = MakeTex(new Color(0.08f, 0.10f, 0.12f, 0.95f));
            _headerTex     = MakeTex(new Color(0.12f, 0.16f, 0.20f, 0.98f));
            _rowBgTex      = MakeTex(new Color(0.14f, 0.17f, 0.21f, 0.85f));
            _btnTex        = MakeTex(new Color(0.20f, 0.25f, 0.30f, 0.90f));
            _btnHoverTex   = MakeTex(new Color(0.30f, 0.38f, 0.45f, 0.95f));
            _btnDangerTex  = MakeTex(new Color(0.75f, 0.20f, 0.20f, 0.90f));
            _btnSuccessTex = MakeTex(new Color(0.20f, 0.70f, 0.30f, 0.90f));
        }

        private Texture2D MakeTex(Color c)
        {
            var t = new Texture2D(1, 1);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }

        private void OnDestroy()
        {
            FlushPendingSave(); // AUD-03-07: garante que nenhum ajuste de volume pendente se perca
            DestroyTex(ref _bgDimTex);
            DestroyTex(ref _panelTex);
            DestroyTex(ref _headerTex);
            DestroyTex(ref _rowBgTex);
            DestroyTex(ref _btnTex);
            DestroyTex(ref _btnHoverTex);
            DestroyTex(ref _btnDangerTex);
            DestroyTex(ref _btnSuccessTex);
        }

        private void OnApplicationQuit()
        {
            FlushPendingSave(); // AUD-03-07: melhor esforço contra Alt+F4/fechamento abrupto
        }

        private void DestroyTex(ref Texture2D? tex)
        {
            if (tex != null)
            {
                Destroy(tex);
                tex = null;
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
            _saveDirty = true; // AUD-03-07: persistência real fica pro throttle/flush, não aqui
        }

        /// <summary>Ponto único de persistência real. Chamado pelo throttle do Update() e, como
        /// garantia contra perda de dado, em todo caminho de fechamento (Close/OnDestroy/quit).</summary>
        private static void FlushPendingSave()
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

        public static Dictionary<string, string> GetSavedPlayersSnapshot()
        {
            var result = new Dictionary<string, string>();
            var allIds = new HashSet<string>(_playerVolumes.Keys.Concat(_mutedPlayers).Concat(_playerNicknames.Keys));
            foreach (var id in allIds)
            {
                result[id] = _playerNicknames.TryGetValue(id, out string n) && !string.IsNullOrEmpty(n) ? n : id;
            }
            return result;
        }

        public static void RegisterNickname(string profileId, string nickname)
        {
            if (!string.IsNullOrEmpty(profileId) && !string.IsNullOrEmpty(nickname))
            {
                _playerNicknames[profileId] = nickname;
            }
        }

        public static void ResetAllPlayersToDefault()
        {
            var ids = _playerVolumes.Keys.Concat(_mutedPlayers).Distinct().ToList();
            _playerVolumes.Clear();
            _mutedPlayers.Clear();
            for (int i = 0; i < ids.Count; i++)
            {
                ApplyToSpeaker(ids[i]);
            }
            SaveConfig();
        }

        private static void ApplyToSpeaker(string profileId)
        {
            if (SftNetwork.Instance != null)
            {
                float effVol = GetPlayerEffectiveVolume(profileId);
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

        public void Toggle()
        {
            if (IsOpen) Close();
            else Open();
        }

        public void Open()
        {
            IsOpen = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SetGameInputBlocked(true);
        }

        public void Close()
        {
            IsOpen = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            SetGameInputBlocked(false);
            FlushPendingSave(); // AUD-03-07: garante persistência ao fechar o mixer, não só ao sair do jogo
        }

        private static void SetGameInputBlocked(bool blocked)
        {
            try
            {
                if (EFT.GamePlayerOwner.MyPlayer != null)
                {
                    EFT.GamePlayerOwner.IgnoreInputWithKeepResetLook = blocked;
                    EFT.GamePlayerOwner.IgnoreInputInNPCDialog = blocked;
                }
            }
            catch { }
        }

        void Update()
        {
            if (IsOpen)
            {
                if (Cursor.lockState != CursorLockMode.None)
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }

                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    Close();
                }

                // AUD-03-07: throttle de persistência — no máximo 1 escrita em disco por segundo
                // enquanto o mixer fica aberto e o volume é ajustado.
                if (_saveDirty && Time.realtimeSinceStartup - _lastSaveRealtime >= SaveThrottleSeconds)
                {
                    FlushPendingSave();
                }
            }
        }

        void OnGUI()
        {
            if (!IsOpen) return;

            // Escurecimento de fundo
            if (_bgDimTex != null)
            {
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), _bgDimTex);
            }

            float modalW = 560f;
            float modalH = 460f;
            float modalX = (Screen.width - modalW) / 2f;
            float modalY = (Screen.height - modalH) / 2f;

            // Painel Principal
            if (_panelTex != null) GUI.DrawTexture(new Rect(modalX, modalY, modalW, modalH), _panelTex);

            // Cabeçalho
            if (_headerTex != null) GUI.DrawTexture(new Rect(modalX, modalY, modalW, 45f), _headerTex);

            if (_headerStyle == null) _headerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                normal = { textColor = new Color(0.95f, 0.85f, 0.40f) }
            };
            GUI.Label(new Rect(modalX + 18f, modalY + 5f, modalW - 80f, 35f), "🎛️ SFT · IN-RAID PLAYER VOLUME MIXER", _headerStyle);

            if (_closeBtnStyle == null) _closeBtnStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white, background = _btnDangerTex }
            };
            if (GUI.Button(new Rect(modalX + modalW - 42f, modalY + 8f, 30f, 28f), "✕", _closeBtnStyle))
            {
                Close();
                return;
            }

            if (_subHeaderStyle == null) _subHeaderStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                fontStyle = FontStyle.Italic,
                normal = { textColor = new Color(0.70f, 0.75f, 0.80f) }
            };
            GUI.Label(new Rect(modalX + 18f, modalY + 50f, modalW - 36f, 20f), "Ajuste o volume de cada jogador para a sua audição local (0% a 200%). Salvo automaticamente.", _subHeaderStyle);

            // Lista de Jogadores da Raid
            var playersList = GetRemoteRaidPlayers();

            float listX = modalX + 15f;
            float listY = modalY + 75f;
            float listW = modalW - 30f;
            float listH = modalH - 140f;

            float contentH = Mathf.Max(listH, playersList.Count * 65f + 10f);
            var viewRect = new Rect(0, 0, listW - 20f, contentH);

            _scrollPos = GUI.BeginScrollView(new Rect(listX, listY, listW, listH), _scrollPos, viewRect);

            if (playersList.Count == 0)
            {
                if (_emptyStyle == null) _emptyStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 13,
                    fontStyle = FontStyle.Italic,
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = Color.gray }
                };
                GUI.Label(new Rect(0, 50f, listW - 20f, 40f), "Nenhum outro jogador remoto detectado na raid atual.", _emptyStyle);
            }
            else
            {
                float rowY = 5f;
                foreach (var p in playersList)
                {
                    DrawPlayerRow(p, 0f, rowY, listW - 25f, 58f);
                    rowY += 64f;
                }
            }

            GUI.EndScrollView();

            // Rodapé com botões de ação global
            float footerY = modalY + modalH - 52f;
            if (_resetAllStyle == null) _resetAllStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white, background = _btnTex }
            };

            if (GUI.Button(new Rect(modalX + 18f, footerY, 160f, 34f), "🔄 Resetar Todos (100%)", _resetAllStyle))
            {
                foreach (var p in playersList)
                {
                    _playerVolumes[p.ProfileId] = 1.0f;
                    _mutedPlayers.Remove(p.ProfileId);
                    ApplyToSpeaker(p.ProfileId);
                }
                SaveConfig();
            }

            if (_doneStyle == null) _doneStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white, background = _btnSuccessTex }
            };
            if (GUI.Button(new Rect(modalX + modalW - 138f, footerY, 120f, 34f), "Concluído", _doneStyle))
            {
                Close();
            }
        }

        private void DrawPlayerRow(PlayerVolumeData player, float x, float y, float w, float h)
        {
            if (_rowBgTex != null) GUI.DrawTexture(new Rect(x, y, w, h), _rowBgTex);

            bool isMuted = _mutedPlayers.Contains(player.ProfileId);
            float currentVol = _playerVolumes.TryGetValue(player.ProfileId, out float v) ? v : 1.0f;

            // Nome do Jogador
            // AUD-03-06: estilo cacheado (alocado 1x), mas a cor depende de isMuted por linha/frame —
            // atualizamos só o campo de cor a cada chamada (escrita simples, não alocação), em vez
            // de recriar o GUIStyle inteiro.
            if (_nameStyle == null) _nameStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };
            _nameStyle.normal.textColor = isMuted ? new Color(0.9f, 0.3f, 0.3f) : Color.white;
            string displayName = !string.IsNullOrEmpty(player.Nickname) ? player.Nickname : player.ProfileId;
            GUI.Label(new Rect(x + 12f, y + 6f, 180f, 22f), displayName, _nameStyle);

            // Label de Volume
            if (_volLabelStyle == null) _volLabelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleRight
            };
            _volLabelStyle.normal.textColor = isMuted ? new Color(0.9f, 0.3f, 0.3f) : (currentVol > 1.05f ? new Color(0.95f, 0.85f, 0.3f) : new Color(0.4f, 0.9f, 0.5f));

            string volText = isMuted ? "MUTADO (0%)" : (currentVol > 1.05f ? $"{currentVol * 100:F0}% [BOOST]" : $"{currentVol * 100:F0}%");
            GUI.Label(new Rect(x + w - 190f, y + 6f, 100f, 22f), volText, _volLabelStyle);

            // Slider de Volume (0% a 200%)
            float sliderX = x + 12f;
            float sliderY = y + 30f;
            float sliderW = w - 180f;

            GUI.enabled = !isMuted;
            float newVol = GUI.HorizontalSlider(new Rect(sliderX, sliderY, sliderW, 20f), currentVol, 0.0f, 2.0f);
            GUI.enabled = true;

            if (Math.Abs(newVol - currentVol) > 0.01f)
            {
                SetPlayerVolume(player.ProfileId, newVol);
            }

            // Botão MUTE / UNMUTE
            if (_muteBtnStyle == null) _muteBtnStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 10,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white }
            };
            _muteBtnStyle.normal.background = isMuted ? _btnSuccessTex : _btnDangerTex;

            if (GUI.Button(new Rect(x + w - 75f, y + 14f, 65f, 30f), isMuted ? "Unmute" : "Mute", _muteBtnStyle))
            {
                SetPlayerMuted(player.ProfileId, !isMuted);
            }
        }

        private List<PlayerVolumeData> GetRemoteRaidPlayers()
        {
            var result = new List<PlayerVolumeData>();
            string myProfileId = string.Empty;

            if (Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance.MainPlayer != null)
            {
                myProfileId = Singleton<GameWorld>.Instance.MainPlayer.ProfileId;
            }

            // 1. Tenta obter diretamente da lista de HumanPlayers do FIKA se disponível
            if (Singleton<IFikaNetworkManager>.Instantiated &&
                Singleton<IFikaNetworkManager>.Instance.CoopHandler != null &&
                Singleton<IFikaNetworkManager>.Instance.CoopHandler.HumanPlayers != null)
            {
                foreach (var p in Singleton<IFikaNetworkManager>.Instance.CoopHandler.HumanPlayers)
                {
                    if (p == null) continue;
                    string pId = p.ProfileId;
                    if (string.IsNullOrEmpty(pId) && p.Profile != null) pId = p.Profile.Id;
                    if (string.IsNullOrEmpty(pId) || pId == myProfileId) continue;

                    string nick = p.Profile != null && !string.IsNullOrEmpty(p.Profile.Nickname) ? p.Profile.Nickname : pId;
                    _playerNicknames[pId] = nick;

                    float vol = _playerVolumes.TryGetValue(pId, out float v) ? v : 1.0f;
                    bool muted = _mutedPlayers.Contains(pId);

                    result.Add(new PlayerVolumeData
                    {
                        ProfileId = pId,
                        Nickname = nick,
                        Volume = vol,
                        IsMuted = muted
                    });
                }
                return result;
            }

            // 2. Fallback pelo GameWorld filtrando estritamente jogadores humanos (não bots)
            if (Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance.AllAlivePlayersList != null)
            {
                foreach (var p in Singleton<GameWorld>.Instance.AllAlivePlayersList)
                {
                    if (p == null) continue;

                    // Filtros estritos contra Bots / IA
                    if (p.IsAI) continue;
                    if (p.AIData != null && (p.AIData.IsAI || p.AIData.BotOwner != null)) continue;
                    if (p is Fika.Core.Main.Players.FikaPlayer fp && (fp.IsAI || fp.IsObservedAI)) continue;
                    if (p.Profile?.Info?.Settings != null &&
                        (int)p.Profile.Info.Settings.Role != 0 &&
                        p.Profile.Info.Settings.Role != WildSpawnType.pmcBEAR &&
                        p.Profile.Info.Settings.Role != WildSpawnType.pmcUSEC)
                    {
                        continue;
                    }

                    string pId = p.ProfileId;
                    if (string.IsNullOrEmpty(pId) && p.Profile != null) pId = p.Profile.Id;
                    if (string.IsNullOrEmpty(pId) || pId == myProfileId) continue;

                    string nick = p.Profile != null && !string.IsNullOrEmpty(p.Profile.Nickname) ? p.Profile.Nickname : pId;
                    _playerNicknames[pId] = nick;

                    float vol = _playerVolumes.TryGetValue(pId, out float v) ? v : 1.0f;
                    bool muted = _mutedPlayers.Contains(pId);

                    result.Add(new PlayerVolumeData
                    {
                        ProfileId = pId,
                        Nickname = nick,
                        Volume = vol,
                        IsMuted = muted
                    });
                }
            }

            return result;
        }
    }
}
