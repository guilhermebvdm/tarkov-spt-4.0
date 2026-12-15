using System;
using System.Reflection;
using EFT;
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
    private static void Postfix(ProceduralWeaponAnimation __instance, float dt, Quaternion ____scopeRotation, float ____overweightAimingMultiplier,
        float ____leftStanceCurrentCurveValue)
    {
        PoseEngine? engine = PoseFeature.Engine;
        if (engine == null || !ReferenceEquals(__instance, engine.Pwa)) return;
        long t = CostMeter.Begin();
        try { engine.Apply(____scopeRotation, dt, ____overweightAimingMultiplier, ____leftStanceCurrentCurveValue); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Pose, "pose da arma", ex); }
        CostMeter.End(PoseFeature.Slot, t);
    }
}

/// <summary>
/// H-004 (PA-01-02 do H-003): enquanto o jogo calcula a câmera, o osso da arma fica onde estaria sem a postura. Prefix por
/// último e postfix por primeiro: os patches de outros mods no mesmo método veem o osso com a postura. O finalizer só
/// age se o cálculo do jogo lançar.
/// ref: Assembly-CSharp/EFT.Animations/ProceduralWeaponAnimation.cs:1987-2053
/// </summary>
internal sealed class CameraTargetPatch : HandlingPatch
{
    internal CameraTargetPatch() : base(nameof(CameraTargetPatch)) { }

    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.CalculateCameraPosition));

    [PatchPrefix]
    [HarmonyPriority(Priority.Last)]
    private static void Prefix(ProceduralWeaponAnimation __instance, float ____leftStanceCurrentCurveValue)
    {
        PoseEngine? engine = PoseFeature.Engine;
        if (engine == null || !ReferenceEquals(__instance, engine.Pwa)) return;
        long t = CostMeter.Begin();
        try { engine.BeginCamera(____leftStanceCurrentCurveValue); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Curves, "câmera da mira (entrada)", ex); }
        CostMeter.End(PoseFeature.Slot, t);
    }

    [PatchPostfix]
    [HarmonyPriority(Priority.First)]
    private static void Postfix(ProceduralWeaponAnimation __instance) => Restore(__instance);

    [PatchFinalizer]
    private static void Finalizer(ProceduralWeaponAnimation __instance) => Restore(__instance);

    private static void Restore(ProceduralWeaponAnimation __instance)
    {
        PoseEngine? engine = PoseFeature.Engine;
        if (engine == null || !ReferenceEquals(__instance, engine.Pwa)) return;
        long t = CostMeter.Begin();
        try { engine.EndCamera(); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Curves, "câmera da mira (saída)", ex); }
        CostMeter.End(PoseFeature.Slot, t);
    }
}

/// <summary>
/// H-004 (MOV-07): depois que o jogo calcula a velocidade de mira da arma. Roda por evento (troca de arma, peça, skill),
/// não por quadro. Ordem: StancesAndMobility → este → CustomClasses (o bônus de classe não é comprimido).
/// ref: Assembly-CSharp/EFT.Animations/ProceduralWeaponAnimation.cs:1194-1219
/// </summary>
internal sealed class AimingSpeedPatch : HandlingPatch
{
    internal AimingSpeedPatch() : base(nameof(AimingSpeedPatch)) { }

    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.UpdateWeaponVariables));

    [PatchPostfix]
    [HarmonyAfter("AdsSpeedCompressionPatch")]
    [HarmonyBefore("AdsSpeedPatch")]
    private static void Postfix(ProceduralWeaponAnimation __instance, GInterface200 ____firearmAnimationData,
        SkillManager.GClass2250 ____buffInfo, ref float ____aimingSpeed, Player.ValueBlender ____aimSwayBlender)
    {
        if (!ReferenceEquals(__instance, AdsSpeedFeature.Pwa)) return;
        try
        {
            // Sem arma, o jogo não recalcula o valor: comprimir de novo acumularia.
            if (____firearmAnimationData == null || ____firearmAnimationData.Weapon == null) return;
            // O bônus de skill fica fora da compressão: multiplica a conta da arma no jogo (:1209) e aqui também.
            float skill = ____buffInfo != null ? 1f + ____buffInfo.AimSpeed : 1f;
            ____aimingSpeed = skill > 0f ? AdsSpeedFeature.Compress(____aimingSpeed / skill) * skill : AdsSpeedFeature.Compress(____aimingSpeed);
            ____aimSwayBlender.Speed = __instance.SwayFalloff / ____aimingSpeed;   // mesma conta do jogo (:1210)
        }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Curves, "velocidade de mira", ex); }
    }
}
