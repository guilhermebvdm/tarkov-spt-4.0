using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using Fika.Core.Bundles;
using Fika.Core.Main.Utils;
using Fika.Core.Networking;
using Fika.Core.Networking.Http;
using Fika.Core.Networking.Models;
using Fika.Core.Networking.Models.Presence;
using HarmonyLib;
using JsonType;
using static Fika.Core.UI.FikaUIGlobals;

namespace Fika.Core.UI.Custom;

public class MainMenuUIScript : MonoBehaviour
{
    public static bool Exist
    {
        get
        {
            return _instance != null;
        }
    }

    public static MainMenuUIScript Instance
    {
        get
        {
            return _instance;
        }
    }

    public bool JoinInProgress
    {
        get => _joinInProgress;
        set
        {
            lock (_joinInProgressLock)
            {
                _joinInProgress = value;
            }
        }
    }

    private static MainMenuUIScript _instance;

    private Coroutine _queryRoutine;
    private MainMenuUI _mainMenuUI;
    private GameObject _playerTemplate;
    private GameObject _userInterface;
    private List<GameObject> _players;
    private DateTime _lastRefresh;
    private DateTime _lastSet;
    private RectTransform _transformToScale;
    private GInterface225<RaidSettings> _backendSession;

    private bool _joinInProgress;
    private readonly object _joinInProgressLock = new();
    // ref: item 010 (portado do modded-V2-instavel)
    private JoinSessionModal _joinSessionModal;

    private const int _minSecondsToWait = 2;

    private DateTime BackendTime
    {
        get
        {
            if (_backendSession == null)
            {
                return DateTime.MinValue;
            }
            return _backendSession.GetCurrentLocationTime;
        }
    }

    private DateTime StaticTime
    {
        get
        {
            return new DateTime(2016, 8, 4, 15, 28, 0);
        }
    }

    protected void Start()
    {
        _instance = this;
        _players = [];
        _lastRefresh = DateTime.Now;
        _lastSet = DateTime.Now;
        if (TarkovApplication.Exist(out var tarkovApplication) && tarkovApplication.Session != null)
        {
            _backendSession = tarkovApplication.Session;
        }
        CreateMainMenuUI();
    }

    protected void OnEnable()
    {
        if (!FikaPlugin.Instance.Settings.EnableOnlinePlayers.Value)
        {
            if (_userInterface != null)
            {
                _userInterface.SetActive(false);
            }
            return;
        }

        if (_userInterface != null)
        {
            _userInterface.SetActive(true);
        }

        if (_transformToScale != null)
        {
            var scale = FikaPlugin.Instance.Settings.OnlinePlayersScale.Value;
            _transformToScale.localScale = new(scale, scale, scale);
        }
        _queryRoutine = StartCoroutine(QueryPlayers());
    }

    protected void OnDisable()
    {
        if (_queryRoutine != null)
        {
            StopCoroutine(_queryRoutine);
        }
    }

    private void CreateMainMenuUI()
    {
        var mainMenuUIPrefab = InternalBundleLoader.Instance.GetFikaAsset(InternalBundleLoader.EFikaAsset.MainMenuUI);
        var mainMenuUI = GameObject.Instantiate(mainMenuUIPrefab);
        _mainMenuUI = mainMenuUI.GetComponent<MainMenuUI>();
        _playerTemplate = _mainMenuUI.PlayerTemplate;
        var newParent = Singleton<CommonUI>.Instance.MenuScreen.gameObject.transform;
        mainMenuUI.transform.SetParent(newParent);
        gameObject.transform.SetParent(newParent);

        var mainMenuUITransform = _mainMenuUI.gameObject.transform;
        var objectToAttach = mainMenuUITransform.GetChild(0).GetChild(0).gameObject;
        _userInterface = objectToAttach;
        _transformToScale = objectToAttach.RectTransform();
        var scale = FikaPlugin.Instance.Settings.OnlinePlayersScale.Value;
        _transformToScale.localScale = new(scale, scale, scale);
        objectToAttach.AddComponent<UIDragComponent>().Init(_transformToScale, true);
        _mainMenuUI.RefreshButton.onClick.AddListener(ManualRefresh);
        // ref: item 010 (portado do modded-V2-instavel)
        _joinSessionModal = JoinSessionModal.Create(_mainMenuUI.transform);

        gameObject.SetActive(false);
        this.WaitFrames(3, null);
        gameObject.SetActive(true);
    }

    private void ManualRefresh()
    {
        if ((DateTime.Now - _lastRefresh).TotalSeconds >= 5)
        {
            _lastRefresh = DateTime.Now;
            ClearAndQueryPlayers();
        }
    }

    private IEnumerator QueryPlayers()
    {
        WaitForEndOfFrame waitForEndOfFrame = new();
        WaitForSeconds waitForSeconds = new(10);
        while (true)
        {
            yield return waitForEndOfFrame;
            ClearAndQueryPlayers();
            yield return waitForSeconds;
        }
    }

    private void ClearAndQueryPlayers()
    {
        foreach (var item in _players)
        {
            GameObject.Destroy(item);
        }
        _players.Clear();

        var response = FikaRequestHandler.GetPlayerPresences();
        _mainMenuUI.UpdateLabel(response.Length);
        SetupPlayers(ref response);
    }

    private string ConvertToTime(EDateTime dateTime, bool staticTime)
    {
        if (staticTime)
        {
            var staticDate = StaticTime;
            return dateTime == EDateTime.CURR ? staticDate.ToString("HH:mm:ss") : staticDate.AddHours(-12).ToString("HH:mm:ss");
        }

        var backendTime = BackendTime;
        if (backendTime == DateTime.MinValue)
        {
            return "ERROR";
        }
        return dateTime == EDateTime.CURR ? backendTime.ToString("HH:mm:ss") : backendTime.AddHours(-12).ToString("HH:mm:ss");
    }

    private bool IsStaticTimeLocation(string location)
    {
        return location is "factory4_day" or "factory4_night" or "laboratory";
    }

    private void SetupPlayers(ref FikaPlayerPresence[] responses)
    {
        foreach (var presence in responses)
        {
            var newPlayer = GameObject.Instantiate(_playerTemplate, _playerTemplate.transform.parent);
            var mainMenuUIPlayer = newPlayer.GetComponent<MainMenuUIPlayer>();
            mainMenuUIPlayer.SetActivity(presence.Nickname, presence.Level, presence.Activity);
            if (presence.Activity is EFikaPlayerPresence.IN_RAID && presence.RaidInformation.HasValue)
            {
                var information = presence.RaidInformation.Value;
#if DEBUG
                FikaGlobals.LogInfo($"Got presense: {information.Started}, {information.MatchId}");
#endif
                var side = information.Side == ESideType.Pmc ? "RaidSidePmc".Localized() : "RaidSideScav".Localized();
                var time = ConvertToTime(information.Time, IsStaticTimeLocation(information.Location));
                var tooltip = newPlayer.AddComponent<HoverTooltipArea>();
                tooltip.enabled = true;
                tooltip.SetMessageText(string.Format(LocaleUtils.UI_MMUI_RAID_DETAILS.Localized(), side,
                    ColorizeText(EColor.BLUE, information.Location.Localized()),
                    BoldText(time)));

                // ref: item 010 (portado do modded-V2-instavel) — antes, o botão só era ativado
                // quando a raid NÃO tinha começado (!information.Started), bloqueando invasão.
                // Agora fica sempre ativo; o modal decide o rótulo/comportamento pelo status.
                var buttonGo = mainMenuUIPlayer.JoinButton.transform.parent.gameObject;
                buttonGo.SetActive(true);
                var tooltip2 = buttonGo.GetOrAddComponent<HoverTooltipArea>();
                tooltip2.enabled = true;
                tooltip2.SetMessageText(information.Started ? "Raid em andamento — Invadir partida" : LocaleUtils.UI_JOIN_RAID.Localized());

                mainMenuUIPlayer.JoinButton.onClick.RemoveAllListeners();
                mainMenuUIPlayer.JoinButton.onClick.AddListener(() =>
                {
                    if (JoinInProgress)
                    {
                        return;
                    }

                    var isInvade = information.Started;
                    var title = isInvade ? "INVADIR RAID" : "ENTRAR NA SESSÃO";
                    var btnLabel = isInvade ? "INVADIR" : "ENTRAR";

                    // ref: CR-02-02 — antes, "true" era hardcoded (RaidInformation não tinha
                    // HasPassword), mostrando o campo de senha mesmo pra raids públicas.
                    _joinSessionModal.Show(title, btnLabel, information.HasPassword, async (enteredPassword) =>
                    {
                        JoinInProgress = true;

                        if (!TarkovApplication.Exist(out var tarkovApplication))
                        {
                            FikaGlobals.LogError("OnFikaStartRaid: Could not find TarkovApplication");
                            JoinInProgress = false;
                            return;
                        }

                        var session = tarkovApplication.Session;
                        if (session == null)
                        {
                            Singleton<PreloaderUI>.Instance.ShowErrorScreen("ERROR JOINING",
                                "Session was null when starting the raid");
                            FikaGlobals.LogError("Session was null when starting the raid");
                            JoinInProgress = false;
                            return;
                        }

                        FikaBackendUtils.Profile = session.Profile;

                        var location = session.LocationSettings.locations.Values
                            .FirstOrDefault(l => l.Id == information.Location);

                        if (location == null)
                        {
                            Singleton<PreloaderUI>.Instance.ShowErrorScreen("ERROR JOINING",
                                $"Failed to find location {information.Location}");
                            FikaGlobals.LogError($"Failed to find location {information.Location}");
                            JoinInProgress = false;
                            return;
                        }

                        // ref: item 010 Fix 01 — voltar à MESMA raid por esta lista precisa seguir
                        // como reconexão, igual ao MatchMaker (MatchMakerUIScript.JoinMatch usa
                        // localPlayerInRaid como `reconnect`). Antes, este caminho sempre entrava como
                        // invasão nova: spawn novo, personagem antigo puxado pro ponto de spawn no
                        // host e inventário do host (estado de antes da queda) divergente do cliente.
                        var isReconnect = IsLocalProfileInMatch(information.MatchId, location, information.Side);
                        if (isReconnect)
                        {
                            FikaGlobals.LogInfo($"[Item010-Fix01] Perfil local já está na raid {information.MatchId} — entrando como reconexão.");
                        }

                        var tarkovAppTraverse = Traverse.Create(tarkovApplication);
                        var mmc = tarkovAppTraverse.Field<MainMenuControllerClass>("mainMenuControllerClass").Value;

#if !DEBUG
                        if (location.AccessKeys.Length > 0 && information.Side is ESideType.Pmc)
                        {
                            var playerLevel = session.Profile.Info.Level;
                            if (playerLevel >= location.MinPlayerLvlAccessKeys)
                            {
                                var playerItems = mmc.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment);
                                var item = playerItems.FirstOrDefault(i => mmc.InventoryController.Examined(i) && location.AccessKeys.Contains(i.StringTemplateId));
                                if (item == null)
                                {
                                    NotificationManagerClass.DisplayMessageNotification(string.Format(LocaleUtils.MISSING_KEY_FOR_LOCATION.Localized(),
                                        $"{location.AccessKeys[0]} Name".Localized()),
                                        iconType: EFT.Communications.ENotificationIconType.Alert);
                                    JoinInProgress = false;
                                    return;
                                }
                            }
                        }
#endif

                        NotificationManagerClass.DisplayMessageNotification(LocaleUtils.CONNECTING_TO_SESSION.Localized(),
                            iconType: EFT.Communications.ENotificationIconType.EntryPoint);
                        using var pingingClient = await NetManagerUtils.CreatePingingClient();

                        // ref: CR-02-01 — senha propagada pro GetHost também, não só pro
                        // RaidJoin posterior (senão o ServerGuid/Ips/Port já tinham sido
                        // liberados sem checagem nenhuma por este ponto de entrada).
                        if (pingingClient.Init(information.MatchId, enteredPassword))
                        {
                            FikaGlobals.LogInfo("Attempting to connect to host session...");
                            var knockMessage = FikaBackendUtils.ServerGuid.ToString();
                            var success = await pingingClient.AttemptToPingHost(knockMessage, isReconnect);

                            if (!success)
                            {
                                Singleton<PreloaderUI>.Instance.ShowCriticalErrorScreen(
                                LocaleUtils.UI_ERROR_CONNECTING.Localized(),
                                LocaleUtils.UI_UNABLE_TO_CONNECT.Localized(),
                                ErrorScreen.EButtonType.OkButton, 10f);
                                JoinInProgress = false;
                                return;
                            }
                        }
                        else
                        {
                            Singleton<PreloaderUI>.Instance.ShowCriticalErrorScreen(
                                LocaleUtils.UI_ERROR_CONNECTING.Localized(),
                                LocaleUtils.UI_PINGER_START_FAIL.Localized(),
                                ErrorScreen.EButtonType.OkButton, 10f);
                            JoinInProgress = false;
                            return;
                        }

                        if (FikaBackendUtils.JoinMatch(FikaBackendUtils.Profile.Id, information.MatchId, out var result, out var errorMessage, enteredPassword))
                        {
                            FikaBackendUtils.GroupId = result.ServerId;
                            FikaBackendUtils.ClientType = EClientType.Client;
                            // ref: item 010 Fix 01 — só depois do RaidJoin aceito: num caminho de falha
                            // acima a flag não fica ligada pra uma próxima raid.
                            FikaBackendUtils.IsReconnect = isReconnect;
                            // ref: item 025 Fix 01 — invasão = raid já começou e o perfil não estava nela.
                            FikaBackendUtils.IsInvasion = information.Started && !isReconnect;

                            AddPlayerRequest data = new(FikaBackendUtils.GroupId, FikaBackendUtils.Profile.Id, FikaBackendUtils.IsSpectator);
                            FikaRequestHandler.UpdateAddPlayer(data);

                            RaidSettings raidSettings = new()
                            {
                                Side = information.Side,
                                // ref: item 025 — Assembly-CSharp/EFT/EPlayersSpawnPlace.cs:3-8 +
                                // ClientGameController.cs:207-216 (CheckSpawnTogether). `default`
                                // == SamePlace fazia o invasor pedir o ponto de spawn AO HOST
                                // (ClientGameController.cs:173-205) — por definição, o MESMO ponto
                                // que o host já está usando. DifferentPlaces tira o invasor desse
                                // caminho, fazendo-o escolher o próprio ponto localmente (longe dos
                                // jogadores já conhecidos, ou aleatório entre os válidos).
                                PlayersSpawnPlace = EPlayersSpawnPlace.DifferentPlaces,
                                MetabolismDisabled = default,
                                BotSettings = default,
                                WavesSettings = default,
                                TimeAndWeatherSettings = default,
                                SelectedDateTime = information.Time,
                                SelectedLocation = location,
                                isInTransition = false,
                                RaidMode = ERaidMode.Local,
                                IsPveOffline = true,
                                OnlinePveRaid = false
                            };

                            FikaBackendUtils.IsScav = raidSettings.IsScav;

                            var controller = mmc.MatchmakerPlayerControllerClass;

                            if (raidSettings.Side is ESideType.Savage && ScavBlocked(session, out var minutesLeft))
                            {
                                Singleton<PreloaderUI>.Instance.ShowErrorScreen("ERROR JOINING",
                                    string.Format(LocaleUtils.UI_SCAV_NOT_READY.Localized(), minutesLeft.ToString("F0")));
                                JoinInProgress = false;
                                return;
                            }

                            tarkovAppTraverse.Field<RaidSettings>("_raidSettings").Value = raidSettings;
                            controller.MatchingStartTime = EFTDateTimeClass.Now;

                            try
                            {
                                await tarkovApplication.method_41(raidSettings.TimeAndWeatherSettings);
                            }
                            catch (Exception ex)
                            {
                                Singleton<PreloaderUI>.Instance.ShowErrorScreen("ERROR JOINING",
                                    $"Exception caught during raid init: {ex.Message}", Application.Quit);
                                JoinInProgress = false;
                            }
                        }
                        else
                        {
                            Singleton<PreloaderUI>.Instance.ShowErrorScreen("ERROR JOINING", errorMessage, null);
                        }

                        JoinInProgress = false;
                    });
                });
            }
            newPlayer.SetActive(true);
            _players.Add(newPlayer);
        }
    }

    /// <summary>
    /// ref: item 010 Fix 01 — true se o perfil local já está registrado nessa partida no servidor
    /// (mesmo dado que o MatchMaker usa pra decidir reconexão: LobbyEntry.Players, preenchido em
    /// FikaServer LocationController.HandleGetRaids). Em caso de erro, cai em "não" (invasão), o
    /// comportamento anterior.
    /// </summary>
    private static bool IsLocalProfileInMatch(string matchId, LocationSettingsClass.Location location, ESideType side)
    {
        try
        {
            var query = new RaidSettings
            {
                Side = side,
                SelectedLocation = location,
                RaidMode = ERaidMode.Local,
                IsPveOffline = true
            };

            var matches = FikaRequestHandler.LocationRaids(query);
            if (matches == null)
            {
                return false;
            }

            var profileId = FikaBackendUtils.Profile.ProfileId;
            foreach (var entry in matches)
            {
                if (entry.ServerId == matchId)
                {
                    return entry.Players != null && entry.Players.ContainsKey(profileId);
                }
            }
        }
        catch (Exception ex)
        {
            FikaGlobals.LogError($"[Item010-Fix01] Falha ao consultar as partidas pra detectar reconexão: {ex.Message}");
        }

        return false;
    }

    private bool ScavBlocked(ISession session, out double remainingMinutes)
    {
        var utcNowUnixInt = EFTDateTimeClass.UtcNowUnixInt;
        var diffSeconds = session.ProfileOfPet.Info.SavageLockTime - (double)utcNowUnixInt;

        if (diffSeconds > 0.0d)
        {
            remainingMinutes = diffSeconds / 60.0d;
            return true;
        }

        remainingMinutes = 0.0d;
        return false;
    }

    public void UpdatePresence(EFikaPlayerPresence presence)
    {
        // Prevent spamming going back and forth to the main menu causing server lag for no reason
        if ((DateTime.Now - _lastSet).TotalSeconds < _minSecondsToWait)
        {
            return;
        }

        _lastSet = DateTime.Now;
        FikaSetPresence data = new(presence);
        FikaRequestHandler.SetPresence(data);
    }
}
