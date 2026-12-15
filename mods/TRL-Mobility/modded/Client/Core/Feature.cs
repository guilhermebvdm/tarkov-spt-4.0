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
    internal bool NeedsServerValues => IsMechanic;   // D13: no server answer, no mechanic (not overridable on purpose)
    internal bool IsActive { get; private set; }
    internal readonly int CostSlot;
    private bool _broken;                           // failed to turn on: stays off until the game restarts
    protected readonly List<ModulePatch> Patches = new List<ModulePatch>();

    /// <summary>The backlog item's log ("[TRL-Mobility][M-NNN]").</summary>
    internal readonly ItemLog Log;

    protected Feature(ItemLog log) { Log = log; CostSlot = CostMeter.Register(this); }

    /// <summary>
    /// The single point where a feature changes state (on/off), for every cause: session start/end, F12 key,
    /// master key, server answer, failure. Future bonus mod (docs/technical/trl-mechanic-usage-registry.md): the
    /// report of each change to the server part, with time, goes here and nowhere else.
    /// </summary>
    internal void SetActive(bool want, MobilitySession? session)
    {
        if (_broken || want == IsActive) return;
        bool turningOn = want;
        try
        {
            if (want)
            {
                OnEnable(session!);
                for (int i = 0; i < Patches.Count; i++) if (!Patches[i].IsActive) Patches[i].Enable();
                IsActive = true;
                Log.Info($"On: {Id}.");
            }
            else
            {
                for (int i = 0; i < Patches.Count; i++) if (Patches[i].IsActive) Patches[i].Disable();
                OnDisable();
                IsActive = false;
                Log.Info($"Off: {Id}.");
            }
        }
        catch (Exception ex)
        {
            _broken = true;
            // Disable every patch without checking IsActive: ModulePatch.Enable sets IsActive only at the end, so a
            // failure halfway leaves a prefix applied with IsActive false. Unpatch by id is a no-op when nothing is applied.
            for (int i = 0; i < Patches.Count; i++)
            {
                try { Patches[i].Disable(); } catch { /* reported below */ }
            }
            try { OnDisable(); } catch { /* reported below */ }
            IsActive = false;
            string phase = turningOn ? "turn on" : "turn off";
            Log.Warn($"Feature {Id} failed to {phase} and stays off until the game restarts: {ex.GetType().Name}: {ex.Message}");
        }
    }

    protected virtual void OnEnable(MobilitySession session) { }

    /// <summary>
    /// Must not depend on the world or the player being alive: it can run at session end, while the game is
    /// disposing the world, or after a failure. Only undo what OnEnable did.
    /// </summary>
    protected virtual void OnDisable() { }
}
