using System;
using EFT.Animations;
using TarkovRedLine.Handling.Core;
using TarkovRedLine.Handling.Patches;
using UnityEngine;

namespace TarkovRedLine.Handling.Features;

/// <summary>
/// H-004 (MOV-07): aproxima a velocidade de mira de armas leves e pesadas, só no jogador local. Ligada com o valor acima
/// de 0. Ao ligar, mudar ou desligar, pede ao jogo que refaça a conta da arma (método público): nenhum valor antigo é
/// guardado, e os outros mods que ajustam a mesma conta rodam de novo.
/// </summary>
internal sealed class AdsSpeedFeature : Feature
{
    internal static ProceduralWeaponAnimation? Pwa;   // null com o recurso desligado; o patch lê daqui
    private static float _pivot = 1f;
    private static float _exponent = 1f;

    internal override string Id => "Compressão da velocidade de mira";
    internal override bool ToggleOn => Plugin.Cfg.AdsSpeedCompression.Value > 0;
    internal override bool Measured => false;   // por evento, sem trabalho por quadro
    internal override ItemLog Log => ItemLog.Curves;

    internal AdsSpeedFeature() { Patches.Add(new AimingSpeedPatch()); }

    protected override void OnEnable(HandlingSession session)
    {
        ReadValues();
        Pwa = session.LocalPlayer!.ProceduralWeaponAnimation;
        Plugin.Cfg.AdsSpeedChanged += OnValueChanged;
    }

    protected override void OnEnabled(HandlingSession session) => Recalculate();

    protected override void OnDisable()   // o patch já saiu: a conta volta a ser a do jogo
    {
        Plugin.Cfg.AdsSpeedChanged -= OnValueChanged;
        ProceduralWeaponAnimation? pwa = Pwa;
        Pwa = null;
        pwa?.UpdateWeaponVariables();   // não é objeto da Unity: null comum
    }

    /// <summary>Encolhe a distância ao centro, em razão: centro × (v ÷ centro)^(1 − % ÷ 100).</summary>
    internal static float Compress(float native)
        => native > 0f ? _pivot * Mathf.Pow(native / _pivot, _exponent) : native;

    private void OnValueChanged()
    {
        try
        {
            float before = _exponent;
            ReadValues();
            if (_exponent != before) Recalculate();   // ao ligar, OnEnabled já recalculou
        }
        catch (Exception ex) { ThrottledLog.Error(Log, "mudança da compressão de mira", ex); }
    }

    private void Recalculate()
    {
        if (Pwa == null) return;
        Pwa.UpdateWeaponVariables();
        if (Log.On) Log.Debug($"Velocidade de mira {Pwa.AimingSpeed:0.00} (expoente {_exponent:0.00}, centro {_pivot:0.00}).");
    }

    private static void ReadValues()
    {
        float pivot = PoseTable.Read("ads.compressionPivot");
        if (!(pivot > 0f)) throw new InvalidOperationException("valor 'ads.compressionPivot' inválido");
        if (!HandlingValues.TryResolve("ads.compression", Plugin.Cfg.AdsSpeedCompression.Value, out float pct))
            throw new InvalidOperationException("o servidor não enviou o valor 'ads.compression' (confira se a parte de servidor é da mesma versão)");
        _pivot = pivot;
        _exponent = 1f - Mathf.Clamp01(pct / 100f);
    }
}
