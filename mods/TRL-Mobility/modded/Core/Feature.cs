using System;
using System.Collections.Generic;
using SPT.Reflection.Patching;

namespace TarkovRedLine.Mobility.Core;

/// <summary>
/// One part of the mod that turns on and off by itself: its own patches, components and state.
/// Each mechanic of items 002-009 is a Feature.
/// </summary>
internal abstract class Feature
{
    internal abstract string Id { get; }
    internal abstract bool ToggleOn { get; }
    internal virtual bool IsMechanic => true;       // mechanics obey "Enable Mod (Global)"
    internal virtual bool NeedsLocalPlayer => true;
    internal bool IsActive { get; private set; }
    internal readonly int CostSlot;
    private bool _broken;                           // failed to turn on: stays off until the game restarts
    protected readonly List<ModulePatch> Patches = new List<ModulePatch>();

    protected Feature() { CostSlot = CostMeter.Register(this); }

    internal void SetActive(bool want, MobilitySession? session)
    {
        if (_broken || want == IsActive) return;
        try
        {
            if (want)
            {
                OnEnable(session!);
                for (int i = 0; i < Patches.Count; i++) if (!Patches[i].IsActive) Patches[i].Enable();
                IsActive = true;
                Plugin.Log.LogInfo($"[TRL-Mobility] On: {Id}.");
            }
            else
            {
                for (int i = 0; i < Patches.Count; i++) if (Patches[i].IsActive) Patches[i].Disable();
                OnDisable();
                IsActive = false;
                Plugin.Log.LogInfo($"[TRL-Mobility] Off: {Id}.");
            }
        }
        catch (Exception ex)
        {
            _broken = true;
            for (int i = 0; i < Patches.Count; i++)
            {
                try { if (Patches[i].IsActive) Patches[i].Disable(); } catch { /* reported below */ }
            }
            try { OnDisable(); } catch { /* reported below */ }
            IsActive = false;
            Plugin.Log.LogWarning($"[TRL-Mobility] Feature {Id} failed to turn on and stays off until the game restarts: {ex.GetType().Name}: {ex.Message}");
        }
    }

    protected virtual void OnEnable(MobilitySession session) { }
    protected virtual void OnDisable() { }
}
