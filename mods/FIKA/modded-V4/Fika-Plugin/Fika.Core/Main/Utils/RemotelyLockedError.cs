using EFT.InventoryLogic;

namespace Fika.Core.Main.Utils;

/// <summary>
/// Item 023, Fix 01 — erro próprio pra "item em uso por outro jogador" (checagem avisada por
/// <see cref="RemoteItemLockRegistry"/>), deliberadamente **distinto** do nativo
/// <c>GClass1561</c>/<c>PlayerIsBusyError</c> (ref: Assembly-CSharp/GClass1561.cs — mensagem
/// "is currently being modified"). O UIFixes (mods/UIFixes/modded/src/Patches/SwapPatches.cs:891-924,
/// FikaActiveWeaponMagSwapPatch) suprime qualquer GClass1561 envolvendo MagazineItemClass de forma
/// ampla — reusar o tipo nativo faria essa trava nova ser engolida pelo patch deles sem querer.
/// Herda de InventoryError (ref: Assembly-CSharp/EFT.InventoryLogic/InventoryError.cs) igual o
/// nativo, então GStruct155 aceita via o operador implícito já existente.
/// </summary>
public sealed class RemotelyLockedError : InventoryError
{
    private readonly string _lockerNickname;

    public RemotelyLockedError(string lockerNickname)
    {
        _lockerNickname = lockerNickname;
    }

    public override string ToString()
    {
        return string.IsNullOrEmpty(_lockerNickname)
            ? "Item is currently in use by another player."
            : $"Item is currently in use by {_lockerNickname}.";
    }
}
