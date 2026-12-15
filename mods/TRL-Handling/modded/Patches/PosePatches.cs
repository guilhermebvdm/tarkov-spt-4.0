using System;
using System.Reflection;
using EFT.Animations;
using HarmonyLib;
using SPT.Reflection.Patching;
using TarkovRedLine.Handling.Core;
using TarkovRedLine.Handling.Features;
using UnityEngine;

namespace TarkovRedLine.Handling.Patches;

/// <summary>
/// H-003: depois que o jogo monta a pose da arma. Não virtual; também roda para bots e observados em arma fixa, por
/// isso o filtro pela instância do jogador local. Ordem no quadro: StancesAndMobility (reescreve a pose inteira) →
/// este → BodyCamera (soma a dele). Os nomes abaixo são os IDs do Harmony daqueles patches (o ModulePatch usa o nome
/// curto da classe); se lá a classe mudar de nome, a ordem deixa de ser garantida.
/// ref: Assembly-CSharp/EFT.Animations/ProceduralWeaponAnimation.cs:1749-1776
/// </summary>
internal sealed class WeaponPosePatch : HandlingPatch
{
    internal WeaponPosePatch() : base(nameof(WeaponPosePatch)) { }

    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.ApplyComplexRotation));

    [PatchPostfix]
    [HarmonyAfter("ApplyComplexRotationPatch")]
    [HarmonyBefore("BodyCamWeaponKickPatch")]
    private static void Postfix(ProceduralWeaponAnimation __instance, Quaternion ____scopeRotation)
    {
        PoseEngine? engine = PoseFeature.Engine;
        if (engine == null || !ReferenceEquals(__instance, engine.Pwa)) return;
        long t = CostMeter.Begin();
        try { engine.Apply(____scopeRotation); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Pose, "pose da arma", ex); }
        CostMeter.End(PoseFeature.Slot, t);
    }
}
