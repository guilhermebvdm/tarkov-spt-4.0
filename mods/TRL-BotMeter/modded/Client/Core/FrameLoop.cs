// Core/FrameLoop.cs
using System;
using Comfort.Common;
using EFT;
using UnityEngine;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>
/// Ponto de entrada por frame. Fica num GameObject persistente criado no Awake; fora de raid só faz uma checagem.
/// Começa a sessão no primeiro frame em que o mundo da raid existe (inclui o carregamento) e a fecha se o mundo sumir.
/// </summary>
[DefaultExecutionOrder(32000)]
internal sealed class FrameLoop : MonoBehaviour
{
    internal static string MetricsDir = "";

    // ref: 0.1.2 — diagnóstico do "plugin carrega mas nunca abre a sessão": só transições e poucas linhas, nunca por frame.
    bool _ranOnce;
    bool _lastInRaid;
    bool _lastOn = true;
    int _stuckLogs;
    double _nextStuckLogT;

    void Awake() => BotMeterPlugin.Log.LogInfo("diag: frame loop created");

    void OnEnable() => BotMeterPlugin.Log.LogInfo("diag: frame loop enabled");

    void OnDisable() => BotMeterPlugin.Log.LogWarning("diag: frame loop disabled (a raid will not be measured while disabled)");

    void OnDestroy() => BotMeterPlugin.Log.LogWarning("diag: frame loop destroyed (normal when the game quits; a bug if it happens before the raid)");

    void Diag(bool inRaid, bool on, GameWorld? gw, Session? s)
    {
        if (!_ranOnce)
        {
            _ranOnce = true;
            BotMeterPlugin.Log.LogInfo("diag: frame loop LateUpdate running");
        }

        if (inRaid != _lastInRaid)
        {
            _lastInRaid = inRaid;
            BotMeterPlugin.Log.LogInfo(inRaid
                ? "diag: raid world seen (" + gw!.GetType().Name + ")"
                : (gw != null ? "diag: world gone/hideout (" + gw.GetType().Name + ")" : "diag: no world"));
            _stuckLogs = 0;
            _nextStuckLogT = 0;
        }

        if (on != _lastOn)
        {
            _lastOn = on;
            BotMeterPlugin.Log.LogInfo("diag: meter " + (on ? "on" : "off") + " (Enable Meter=" + MeterConfig.Enabled.Value + ", self-disabled=" + MeterConfig.SelfDisabled + ")");
        }

        // Em raid, ligado e sem sessão por mais de 20 s: avisa (no máximo 3 vezes por raid).
        if (inRaid && on && s == null && _stuckLogs < 3)
        {
            double t = Time.realtimeSinceStartupAsDouble;
            if (_nextStuckLogT == 0) _nextStuckLogT = t + 20;
            else if (t >= _nextStuckLogT)
            {
                _stuckLogs++;
                _nextStuckLogT = t + 30;
                BotMeterPlugin.Log.LogWarning("diag: in raid and meter on, but no session is open (Session.Current is null)");
            }
        }
    }

    void LateUpdate()
    {
        try
        {
            Session? s = Session.Current;
            GameWorld? gw = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance : null;

            // O esconderijo também tem um GameWorld; só a raid é medida.
            // ref: Assembly-CSharp/HideoutGameWorld.cs:3
            bool inRaid = gw != null && gw is not HideoutGameWorld;
            bool on = MeterConfig.Enabled.Value && !MeterConfig.SelfDisabled;

            Diag(inRaid, on, gw, s);

            if (s == null)
            {
                if (inRaid && on)
                {
                    Session? opened = Session.TryBegin(gw!, MetricsDir);
                    BotMeterPlugin.Log.LogInfo(opened != null
                        ? "diag: session opened -> " + System.IO.Path.GetFileName(opened.FilePath)
                        : "diag: session open failed (see the warning above)");
                }
                return;
            }

            if (!inRaid || !on)
            {
                s.End(!on ? "disabled" : "world_gone");
                return;
            }

            s.CloseFrame();
        }
        catch (Exception e)
        {
            MeterConfig.SelfDisabled = true;
            BotMeterPlugin.Log.LogWarning("frame loop error, meter disabled: " + e.Message);
            try { Session.Current?.End("error"); } catch (Exception) { /* nunca lança para o jogo */ }
        }
    }

    void OnApplicationQuit()
    {
        try { Session.Current?.End("quit"); } catch (Exception) { /* idem */ }
    }
}
