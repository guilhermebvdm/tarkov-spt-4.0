using System;
using EFT.Animations;
using TarkovRedLine.Handling.Core;
using UnityEngine;

namespace TarkovRedLine.Handling.Features;

/// <summary>
/// H-003 (MOV-10): posição da câmera em primeira pessoa. Nenhum código do jogo grava PlayerSpring.CameraOffset (o valor
/// vem do modelo; o jogo só lê, ProceduralWeaponAnimation.cs:2051): escreve uma vez ao ligar e quando um valor do F12
/// muda, e devolve o valor encontrado ao desligar. Base do servidor + deslocamento do jogador. Sem patch.
/// </summary>
internal sealed class CameraPositionFeature : Feature
{
    private PlayerSpring? _hands;
    private Vector3 _original;

    internal override string Id => "Posição da câmera";
    internal override bool ToggleOn => Plugin.Cfg.CameraPositionEnabled.Value;
    internal override bool Measured => false;   // não tem trabalho por quadro
    internal override ItemLog Log => ItemLog.Pose;

    protected override void OnEnable(HandlingSession session)
    {
        PlayerSpring hands = session.LocalPlayer!.ProceduralWeaponAnimation.HandsContainer;
        _original = hands.CameraOffset;
        _hands = hands;
        Plugin.Cfg.CameraOffsetChanged += Write;
        Write();
        if (BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.fontaine.fovfix"))
            Log.Info("FOVFix instalado: ele grava a posição da câmera a cada quadro, então Enable Camera Position não tem efeito.");
    }

    protected override void OnDisable()
    {
        Plugin.Cfg.CameraOffsetChanged -= Write;
        if (_hands != null) _hands.CameraOffset = _original;
        _hands = null;
    }

    private void Write()
    {
        if (_hands == null) return;
        _hands.CameraOffset = new Vector3(
            Read("camera.side", Plugin.Cfg.CameraSide.Value),
            Read("camera.up", Plugin.Cfg.CameraUp.Value),
            Read("camera.forward", Plugin.Cfg.CameraForward.Value));
        if (Log.On) Log.Debug($"Câmera em {_hands.CameraOffset:F3} (do jogo: {_original:F3}).");
    }

    private static float Read(string name, float offset)
        => HandlingValues.TryResolve(name, offset, out float v)
            ? v
            : throw new InvalidOperationException("o servidor não enviou o valor '" + name + "' (confira se a parte de servidor é da mesma versão)");
}
