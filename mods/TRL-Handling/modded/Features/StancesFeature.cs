using System;
using EFT;
using TarkovRedLine.Handling.Core;
using TarkovRedLine.Handling.Patches;
using UnityEngine;

namespace TarkovRedLine.Handling.Features;

internal enum ScrollMode { Linear, Cycle }

/// <summary>
/// H-002: mecânica de posturas do jogador local. Liga com a sessão (raid ou hideout), com Enable Stances, a chave geral
/// e os valores do servidor. Travas por evento (deitar, apoio, bipé, arma fixa, escada); teclas lidas por quadro num
/// componente que só existe com a mecânica ligada.
/// </summary>
internal sealed class StancesFeature : Feature
{
    internal static PostureOwner? CurrentOwner;   // null com a mecânica desligada
    internal static StancesFeature? Active;       // a instância ligada; patches leem daqui

    private Player? _player;
    private MovementContext? _mc;
    private GameObject? _inputGo;
    private bool _ladderPatchesAdded;

    internal override string Id => "Posturas";
    internal override bool ToggleOn => Plugin.Cfg.StancesEnabled.Value;
    internal override ItemLog Log => ItemLog.Stances;

    internal Player? LocalPlayer => _player;

    internal StancesFeature()
    {
        Patches.Add(new MountingDataPatch());
        Patches.Add(new BipodUsedPatch());
        // ChangeSpeedPatch fica ligado desde o Awake (H-002 R-01: alvo pequeno, risco de inline se ligado tarde).
    }

    protected override void OnEnable(HandlingSession session)
    {
        Player player = session.LocalPlayer!;          // NeedsLocalPlayer: o Sync só liga com o jogador resolvido
        _player = player;
        var owner = new PostureOwner();
        CurrentOwner = owner;
        Active = this;

        // Escada: dependência passiva do Climbable Ladders; patches só entram se o tipo existir (uma vez por jogo).
        if (!_ladderPatchesAdded && LadderPatches.TryResolve())
        {
            Patches.Add(new LadderEnterPatch());
            Patches.Add(new LadderExitPatch());
            _ladderPatchesAdded = true;
            if (Log.On) Log.Debug("Climbable Ladders encontrado: trava de escada ativa.");
        }

        _mc = player.MovementContext;
        _mc.OnPoseChanged += OnPoseChanged;                       // ref: Assembly-CSharp/EFT/MovementContext.cs:1517
        player.OnHandsControllerChanged += OnHandsChanged;        // ref: Assembly-CSharp/EFT/Player.cs:25532

        // Os eventos só avisam mudanças: estado atual lido uma vez.
        owner.SetLock(PostureLock.Prone, _mc.IsInPronePose);
        var pwa = player.ProceduralWeaponAnimation;
        if (pwa != null)
        {
            owner.SetLock(PostureLock.Mount, pwa.IsMountedState);
            owner.SetLock(PostureLock.Bipod, pwa.IsBipodUsed);
        }
        owner.SetLock(PostureLock.Stationary, player.HandsController != null && _mc.IsStationaryWeaponInHands);
        // H-002 R-10: ligando com o jogador já na escada (valores tarde, F12), leitura única do componente.
        if (LadderPatches.ControllerType != null && player.GetComponent(LadderPatches.ControllerType) != null)
            owner.SetLock(PostureLock.Ladder, true);

        _inputGo = new GameObject("TRL-Handling.StanceInput");
        UnityEngine.Object.DontDestroyOnLoad(_inputGo);   // vida controlada por esta mecânica
        _inputGo.AddComponent<StanceInput>().Init(this, owner);
    }

    /// <summary>Postura inicial: a primeira vez que a mecânica liga nesta raid (não no hideout), já ligada (R-07).</summary>
    protected override void OnEnabled(HandlingSession session)
    {
        if (session.Kind != SessionKind.Raid || session.StartPostureDone) return;
        session.StartPostureDone = true;
        if (Plugin.Cfg.StartInLowReady.Value) CurrentOwner?.Request(PostureOwner.LowReady, PostureChangeReason.Start);
    }

    protected override void OnDisable()
    {
        if (_inputGo != null) UnityEngine.Object.Destroy(_inputGo);
        _inputGo = null;
        if (_mc != null) _mc.OnPoseChanged -= OnPoseChanged;
        if (_player != null) _player.OnHandsControllerChanged -= OnHandsChanged;
        PostureOwner? owner = CurrentOwner;
        Active = null;
        if (owner != null) owner.TurnOff();   // Stance 0 com evento (motivo desligar)
        CurrentOwner = null;
        _mc = null;
        _player = null;
    }

    private void OnPoseChanged(int pose)
    {
        try
        {
            if (CurrentOwner != null && _mc != null) CurrentOwner.SetLock(PostureLock.Prone, _mc.IsInPronePose);
        }
        catch (Exception ex) { ThrottledLog.Error(Log, "evento de pose", ex); }
    }

    private void OnHandsChanged(Player.AbstractHandsController? oldHands, Player.AbstractHandsController? newHands)
    {
        try
        {
            // Arma fixa: calculada pela arma nas mãos (ref: Assembly-CSharp/EFT/MovementContext.cs:1446).
            // R-09: mãos nulas (morte) com arma fixa gravada fariam IsStationaryWeaponInHands lançar.
            if (CurrentOwner != null && _mc != null) CurrentOwner.SetLock(PostureLock.Stationary, newHands != null && _mc.IsStationaryWeaponInHands);
        }
        catch (Exception ex) { ThrottledLog.Error(Log, "evento de troca de mãos", ex); }
    }
}

/// <summary>Leitura de teclas e roda por quadro (H-002). Existe só com a mecânica ligada; mede o próprio custo.</summary>
internal sealed class StanceInput : MonoBehaviour
{
    private const float ScrollCooldown = 0.15f;
    private StancesFeature _feature = null!;
    private PostureOwner _owner = null!;
    private float _lastScroll = -10f;

    internal void Init(StancesFeature feature, PostureOwner owner)
    {
        _feature = feature;
        _owner = owner;
    }

    private void Update()
    {
        long t = CostMeter.Begin();
        try { Tick(); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Stances, "entrada de postura", ex); }
        CostMeter.End(_feature.CostSlot, t);
    }

    private void Tick()
    {
        if (!ReferenceEquals(StancesFeature.CurrentOwner, _owner)) return;   // R-02/R-13: componente de uma ligação antiga
        HandlingConfig cfg = Plugin.Cfg;
        int dedicated = -1;
        if (Down(cfg.Stance0Hotkey.Value)) dedicated = 0;          // menor número vence (corner case da spec)
        else if (Down(cfg.Stance1Hotkey.Value)) dedicated = 1;
        else if (Down(cfg.Stance2Hotkey.Value)) dedicated = 2;
        else if (Down(cfg.Stance3Hotkey.Value)) dedicated = 3;

        bool cycle = dedicated < 0 && Down(cfg.StanceCycleHotkey.Value);
        float scroll = 0f;
        if (dedicated < 0 && !cycle)
        {
            if (!cfg.MouseWheelStance.Value) return;
            KeyCode mod = cfg.MouseWheelModifier.Value;
            if (mod == KeyCode.None || !Input.GetKey(mod)) return;
            scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll == 0f) return;
            if (Time.unscaledTime - _lastScroll < ScrollCooldown) return;
            _lastScroll = Time.unscaledTime;
        }

        KeyBlock block = CanUseKeys();
        if (block != KeyBlock.None)
        {
            if (ItemLog.Stances.On) ItemLog.Stances.Debug("Tecla de postura ignorada: " + BlockName(block) + ".");
            return;
        }

        int current = _owner.Current;
        int target;
        if (dedicated >= 0) target = (dedicated == current) ? 0 : dedicated;   // toggle de volta à Stance 0
        else if (cycle) target = NextInCycle(current, +1);
        else if (cfg.MouseWheelMode.Value == ScrollMode.Linear) target = Linear(current, scroll > 0f);
        else target = NextInCycle(current, scroll > 0f ? +1 : -1);

        if (target != current) _owner.Request(target, PostureChangeReason.Key);
    }

    private static bool Down(KeyCode k) => k != KeyCode.None && Input.GetKeyDown(k);

    private enum KeyBlock { None, NotAlive, Locked, Prone, NoFirearm, Aiming }

    // R-11: retorna um código; o texto só é montado com o log de depuração ligado.
    private KeyBlock CanUseKeys()
    {
        Player? p = _feature.LocalPlayer;
        if (p == null || p.HealthController == null || !p.HealthController.IsAlive) return KeyBlock.NotAlive;
        if (_owner.Locked) return KeyBlock.Locked;
        if (p.IsInPronePose) return KeyBlock.Prone;
        if (!(p.HandsController is Player.FirearmController fc) || fc.Weapon == null) return KeyBlock.NoFirearm;
        if (fc.IsAiming) return KeyBlock.Aiming;
        return KeyBlock.None;
    }

    private string BlockName(KeyBlock b) => b switch
    {
        KeyBlock.NotAlive => "sem jogador vivo",
        KeyBlock.Locked => "trava ativa (" + _owner.Locks + ")",
        KeyBlock.Prone => "deitado",
        KeyBlock.NoFirearm => "sem arma de fogo nas mãos",
        KeyBlock.Aiming => "mirando",
        _ => "—",
    };

    /// <summary>Linear: Stance 1 (topo) ↔ 0 (centro) ↔ 2 (fundo); da 3, para cima vai à 1 e para baixo à 2.</summary>
    private static int Linear(int current, bool up)
    {
        if (up) return current switch { 2 => 0, 0 => 1, 1 => 1, 3 => 1, _ => current };
        return current switch { 1 => 0, 0 => 2, 2 => 2, 3 => 2, _ => current };
    }

    /// <summary>Ciclo 0 → 1 → 2 → 3 → 0, pulando as posturas fora do ciclo; sem nenhuma, fica onde está.</summary>
    private static int NextInCycle(int current, int step)
    {
        int s = current;
        for (int i = 0; i < 4; i++)
        {
            s = (s + step + 4) % 4;
            if (InCycle(s)) return s;
        }
        return current;
    }

    private static bool InCycle(int s)
    {
        HandlingConfig cfg = Plugin.Cfg;
        return s switch
        {
            0 => cfg.Stance0InCycle.Value,
            1 => cfg.Stance1InCycle.Value,
            2 => cfg.Stance2InCycle.Value,
            _ => cfg.Stance3InCycle.Value,
        };
    }
}
