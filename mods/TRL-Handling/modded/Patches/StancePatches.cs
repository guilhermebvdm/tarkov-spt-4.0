using System;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using EFT;
using EFT.Animations;
using HarmonyLib;
using SPT.Reflection.Patching;
using TarkovRedLine.Handling.Core;
using TarkovRedLine.Handling.Features;
using UnityEngine;

namespace TarkovRedLine.Handling.Patches;

/// <summary>
/// H-002: apoio ativo. Todo caminho que muda IsMountedState passa por SetMountingData (entrada, início da saída,
/// saída final). Não virtual. Dispara para bots e observados: filtro pela instância do jogador local.
/// ref: Assembly-CSharp/EFT.Animations/ProceduralWeaponAnimation.cs:866
/// </summary>
internal sealed class MountingDataPatch : HandlingPatch
{
    internal MountingDataPatch() : base(nameof(MountingDataPatch)) { }

    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.SetMountingData));

    [PatchPostfix]
    private static void Postfix(ProceduralWeaponAnimation __instance, bool isMounting)
    {
        try
        {
            PostureOwner? owner = StancesFeature.CurrentOwner;
            Player? p = StancesFeature.Active?.LocalPlayer;
            if (owner == null || p == null || !ReferenceEquals(__instance, p.ProceduralWeaponAnimation)) return;
            owner.SetLock(PostureLock.Mount, isMounting);
        }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Stances, "patch de apoio", ex); }
    }
}

/// <summary>
/// H-002: bipé aberto (mesmo significado do StancesAndMobility: IsBipodUsed espelha o bipé aberto).
/// ref: Assembly-CSharp/EFT.Animations/ProceduralWeaponAnimation.cs:715 (setter não virtual, corpo grande)
/// </summary>
internal sealed class BipodUsedPatch : HandlingPatch
{
    internal BipodUsedPatch() : base(nameof(BipodUsedPatch)) { }

    protected override MethodBase GetTargetMethod()
        => AccessTools.PropertySetter(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.IsBipodUsed));

    [PatchPostfix]
    private static void Postfix(ProceduralWeaponAnimation __instance, bool value)
    {
        try
        {
            PostureOwner? owner = StancesFeature.CurrentOwner;
            Player? p = StancesFeature.Active?.LocalPlayer;
            if (owner == null || p == null || !ReferenceEquals(__instance, p.ProceduralWeaponAnimation)) return;
            owner.SetLock(PostureLock.Bipod, value);
        }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Stances, "patch do bipé", ex); }
    }
}

/// <summary>
/// H-002: ligado UMA vez no Awake (R-01: alvo pequeno, o Mono pode copiá-lo para dentro de quem chama se o patch vier
/// tarde); só age com a mecânica de posturas ligada (CurrentOwner não nulo). Com a roda de postura ligada, a roda com o modificador segurado não muda a velocidade de andar do jogador
/// local. Bots chamam este método com frequência (BotMover): saída rápida pelo IsYourPlayer.
/// ref: Assembly-CSharp/EFT/Player.cs:25795
/// </summary>
internal sealed class ChangeSpeedPatch : HandlingPatch
{
    internal ChangeSpeedPatch() : base(nameof(ChangeSpeedPatch)) { }

    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(Player), nameof(Player.ChangeSpeed));

    [PatchPrefix]
    private static bool Prefix(Player __instance)
    {
        try
        {
            if (!__instance.IsYourPlayer || StancesFeature.CurrentOwner == null) return true;
            HandlingConfig cfg = Plugin.Cfg;
            if (!cfg.MouseWheelStance.Value) return true;
            KeyCode mod = cfg.MouseWheelModifier.Value;
            return mod == KeyCode.None || !Input.GetKey(mod);
        }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Stances, "patch de velocidade", ex); return true; }
    }
}

/// <summary>
/// H-002 (PM-07): pedido de apoio ativo do jogador local. Bloqueia nas Stances 1 a 3 sem mirar e fora do deitado;
/// o bipé não passa por aqui. Não virtual; chamado só pela entrada local (Class1728.cs:154).
/// ref: Assembly-CSharp/EFT/Player.cs:26218
/// </summary>
internal sealed class TryMountWeaponPatch : HandlingPatch
{
    internal TryMountWeaponPatch() : base(nameof(TryMountWeaponPatch)) { }

    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(Player), nameof(Player.TryMountWeapon));

    [PatchPrefix]
    private static bool Prefix(Player __instance)
    {
        try
        {
            if (!__instance.IsYourPlayer) return true;
            PostureOwner? owner = StancesFeature.CurrentOwner;
            if (owner == null || owner.Current == PostureOwner.Stance0) return true;
            if (__instance.IsInPronePose) return true;
            if (__instance.ProceduralWeaponAnimation != null && __instance.ProceduralWeaponAnimation.IsAiming) return true;
            if (ItemLog.Stances.On) ItemLog.Stances.Debug($"Apoio ativo bloqueado na Stance {owner.Current}.");
            return false;
        }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Stances, "patch do apoio ativo", ex); return true; }
    }
}

/// <summary>
/// H-002: escada do Climbable Ladders (tarkin.ladders.bep, GUID com.tarkin.ladders), dependência passiva. O tipo é
/// resolvido uma vez; sem o mod, nenhum patch de escada existe. O componente só é criado no jogador local
/// (mods/Climbable Ladders/modded/ladders.bep/Patch_InteractionContextHelper_GetAvailableActions.cs:52), no gameObject
/// do Player. Entrada: fim de Init (PlayerLadderController.cs:86). Saída: OnDestroy (:728), que sempre roda.
/// </summary>
internal static class LadderPatches
{
    private const string PluginGuid = "com.tarkin.ladders";
    private const string TypeName = "tarkin.ladders.bep.PlayerLadderController";
    private static bool _tried;
    internal static Type? ControllerType;
    internal static MethodBase? Init;
    internal static MethodBase? Destroy;

    /// <summary>
    /// R-06: resolvido pelo plugin carregado (sem varrer assemblies e sem aviso do Harmony quando o mod não existe).
    /// </summary>
    internal static bool TryResolve()
    {
        if (_tried) return Init != null && Destroy != null;
        _tried = true;
        if (!Chainloader.PluginInfos.TryGetValue(PluginGuid, out PluginInfo pi) || pi.Instance == null) return false;
        Type? t = pi.Instance.GetType().Assembly.GetType(TypeName);
        MethodBase? init = t == null ? null : AccessTools.Method(t, "Init");
        MethodBase? destroy = t == null ? null : AccessTools.Method(t, "OnDestroy");
        if (t == null || init == null || destroy == null)
        {
            ItemLog.Stances.Warn("Climbable Ladders carregado, mas sem o PlayerLadderController esperado: trava de escada desligada.");
            return false;
        }
        ControllerType = t;
        Init = init;
        Destroy = destroy;
        return true;
    }

    internal static void Apply(object instance, bool onLadder)
    {
        PostureOwner? owner = StancesFeature.CurrentOwner;
        Player? p = StancesFeature.Active?.LocalPlayer;
        if (owner == null || p == null || !(instance is Component c) || c == null) return;
        if (!ReferenceEquals(c.gameObject, p.gameObject)) return;
        owner.SetLock(PostureLock.Ladder, onLadder);
    }
}

internal sealed class LadderEnterPatch : HandlingPatch
{
    internal LadderEnterPatch() : base(nameof(LadderEnterPatch)) { }
    protected override MethodBase GetTargetMethod() => LadderPatches.Init!;

    [PatchPostfix]
    private static void Postfix(object __instance)
    {
        try { LadderPatches.Apply(__instance, true); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Stances, "patch de entrada na escada", ex); }
    }
}

internal sealed class LadderExitPatch : HandlingPatch
{
    internal LadderExitPatch() : base(nameof(LadderExitPatch)) { }
    protected override MethodBase GetTargetMethod() => LadderPatches.Destroy!;

    [PatchPrefix]
    private static void Prefix(object __instance)
    {
        try { LadderPatches.Apply(__instance, false); }
        catch (Exception ex) { ThrottledLog.Error(ItemLog.Stances, "patch de saída da escada", ex); }
    }
}
