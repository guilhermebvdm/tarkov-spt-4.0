using SPT.Reflection.Patching;

namespace TarkovRedLine.Mobility.Core;

/// <summary>
/// Patches used by more than one feature (one Harmony id each, so they cannot be in two features' own lists:
/// turning one feature off would remove the other's patch). On while at least one feature holds them.
/// </summary>
internal sealed class SharedPatchSet
{
    private readonly ModulePatch[] _patches;
    private int _users;

    internal SharedPatchSet(params ModulePatch[] patches) { _patches = patches; }

    internal void Acquire()
    {
        if (_users == 0)
        {
            try
            {
                for (int i = 0; i < _patches.Length; i++) if (!_patches[i].IsActive) _patches[i].Enable();
            }
            catch
            {
                for (int i = 0; i < _patches.Length; i++) { try { _patches[i].Disable(); } catch { } }
                throw;
            }
        }
        _users++;
    }

    internal void Release()
    {
        if (_users == 0) return;
        if (--_users > 0) return;
        for (int i = 0; i < _patches.Length; i++) { try { if (_patches[i].IsActive) _patches[i].Disable(); } catch { } }
    }
}
