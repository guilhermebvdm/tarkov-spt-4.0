using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TarkovRedLine.Mobility.Core;
using TarkovRedLine.Mobility.Patches;
using UnityEngine;

namespace TarkovRedLine.Mobility.Features;

/// <summary>
/// Item 008 (port of StancesAndMobility C8): while lying prone, the character does not move while a hand
/// action plays (check magazine, check chamber, examine weapon...). Standing and crouched stay vanilla.
/// Only the own character (rule 8): other players' clients decide for their own characters.
/// </summary>
internal sealed class ProneHandsBusyFeature : Feature
{
    internal static Player? Local;          // set while on; the patch compares by reference first (rule 4)
    internal static int Slot;

    internal override string Id => "Prone Hands Busy Block";
    internal override bool ToggleOn => Plugin.Cfg.ProneHandsBusyBlock.Value;

    internal static ItemLog L = null!;
    internal static bool Blocking;          // last state, for the debug line on change only

    internal ProneHandsBusyFeature() : base(ItemLog.For("M-008", "Prone Hands Busy"))
    {
        L = Log;
        Slot = CostSlot;
        Patches.Add(new ProneHandsBusyPatch());
    }

    protected override void OnEnable(MobilitySession session) { Local = session.LocalPlayer; Blocking = false; }
    protected override void OnDisable() { Local = null; Blocking = false; }
}

internal sealed class ProneHandsBusyPatch : MobilityPatch
{
    public ProneHandsBusyPatch() : base(nameof(ProneHandsBusyPatch)) { }

    // ref: Assembly-CSharp/EFT/MovementState.cs:164-172 (virtual, motion by ref). Overrides: only
    // GClass2137 (VaultingMovementState, GClass2137.cs:150), which cannot happen while prone.
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(MovementState), nameof(MovementState.ApplyMotion), new[] { typeof(Vector3).MakeByRefType(), typeof(float) });

    [PatchPrefix]
    private static void Prefix(MovementState __instance, ref Vector3 motion)
    {
        Player? local = ProneHandsBusyFeature.Local;
        if (local == null || !ReferenceEquals(__instance.MovementContext, local.MovementContext)) return; // every other character: one compare
        long t = CostMeter.Begin();
        try
        {
            // ref: Assembly-CSharp/EFT/MovementContext.cs:676 (IsInPronePose)
            if (!local.MovementContext.IsInPronePose)
            {
                if (ProneHandsBusyFeature.Blocking) { ProneHandsBusyFeature.Blocking = false; ProneHandsBusyFeature.L.Debug("Left prone: movement released."); }
                return;
            }
            // "Hands busy" = the same signal the game uses to refuse a new hand action:
            // ref: Assembly-CSharp/FirearmsAnimator.cs:116 (IsIdling); EFT/Player.cs:20012 (HandsController.FirearmsAnimator)
            FirearmsAnimator? anim = local.HandsController?.FirearmsAnimator;
            bool block = anim != null && !anim.IsIdling();
            if (block) motion = Vector3.zero;
            if (block != ProneHandsBusyFeature.Blocking)   // debug line only when the state changes, never per frame
            {
                ProneHandsBusyFeature.Blocking = block;
                if (ProneHandsBusyFeature.L.On) ProneHandsBusyFeature.L.Debug(block ? "Prone and hands busy: movement blocked." : "Hands free: movement released.");
            }
        }
        catch (Exception ex) { ThrottledLog.Error(ProneHandsBusyFeature.L, "prone hands busy", ex); }
        finally { CostMeter.End(ProneHandsBusyFeature.Slot, t); }
    }
}
