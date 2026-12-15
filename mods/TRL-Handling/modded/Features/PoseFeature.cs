using System;
using EFT;
using TarkovRedLine.Handling.Core;
using TarkovRedLine.Handling.Patches;

namespace TarkovRedLine.Handling.Features;

/// <summary>
/// H-003: a postura move a arma. Não tem chave própria: segue Enable Stances (é a postura visível). Registrado depois
/// do StancesFeature: no Sync, o dono da postura já existe quando este liga.
/// </summary>
internal sealed class PoseFeature : Feature
{
    internal static PoseEngine? Engine;   // null com o recurso desligado; o patch lê daqui

    internal static int Slot = -1;        // posição no cronômetro de custo

    private Player? _player;

    internal override string Id => "Pose da arma";
    internal override bool ToggleOn => Plugin.Cfg.StancesEnabled.Value;
    internal override ItemLog Log => ItemLog.Pose;

    internal PoseFeature()
    {
        Slot = CostSlot;
        Patches.Add(new WeaponPosePatch());
        Patches.Add(new CameraTargetPatch());   // H-004
    }

    protected override void OnEnable(HandlingSession session)
    {
        PostureOwner owner = StancesFeature.CurrentOwner
            ?? throw new InvalidOperationException("o dono da postura (H-002) não está ligado");
        Player player = session.LocalPlayer!;
        var table = new PoseTable();                       // lança se o servidor não mandou algum valor
        var curves = new CurveTable();                     // idem, para as curvas (H-004)
        Engine = new PoseEngine(player, owner, table, curves);
        _player = player;
        player.OnHandsControllerChanged += OnHandsChanged;   // ref: Assembly-CSharp/EFT/Player.cs:25532
    }

    protected override void OnDisable()
    {
        if (_player != null) _player.OnHandsControllerChanged -= OnHandsChanged;
        _player = null;
        PoseEngine? engine = Engine;
        Engine = null;
        engine?.Dispose();
    }

    private void OnHandsChanged(Player.AbstractHandsController? oldHands, Player.AbstractHandsController? newHands)
    {
        try { Engine?.ResetForWeapon(); }
        catch (Exception ex) { ThrottledLog.Error(Log, "evento de troca de mãos", ex); }
    }
}
