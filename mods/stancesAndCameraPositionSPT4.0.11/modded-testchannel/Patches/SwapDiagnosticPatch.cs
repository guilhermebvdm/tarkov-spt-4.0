using System;
using System.Collections;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace CameraRotationMod.Patches
{
    /// <summary>
    /// DIAGNÓSTICO TEMPORÁRIO (bug "mãos travadas" do Manual Chambering): a cada tentativa de trocar de arma
    /// (Class1725.method_2) registra o que o jogo usa para recusar a troca — operação atual e seu estado,
    /// eventos de inventário pendentes, IsChangingWeapon e CheckAction da arma na mão. Remover depois do fix.
    /// Só observa: sempre devolve true.
    /// </summary>
    public class SwapDiagnosticPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            var t = AccessTools.TypeByName("Class1725");
            return t == null ? null : AccessTools.Method(t, "method_2", new[] { typeof(int), typeof(bool) });
        }

        [PatchPrefix]
        private static void Prefix(object __instance, int index)
        {
            try
            {
                if (!Plugin._EnableManualChambering.Value) return;

                var player = Traverse.Create(__instance).Field("Player_0").GetValue<Player>();
                if (player == null || !player.IsYourPlayer) return;

                var fc = player.HandsController as Player.FirearmController;
                if (fc == null || fc.Weapon == null) return;

                var op = fc.CurrentOperation;
                string opName = op?.GetType().Name ?? "null";
                string opState = "?";
                try { opState = Traverse.Create(op).Property("State").GetValue()?.ToString() ?? "null"; } catch { }

                bool changing = player.InventoryController.IsChangingWeapon;
                bool checkOk = fc.Weapon.CheckAction(null).Succeeded;
                bool noInterrupt = player.HandsController.InCanNotBeInterruptedOperation();

                int pending = -1;
                string pendingTypes = "";
                try
                {
                    var list = Traverse.Create(player.InventoryController).Field("List_0").GetValue() as IEnumerable;
                    if (list != null)
                    {
                        pending = 0;
                        foreach (var e in list) { pending++; pendingTypes += e.GetType().Name + ","; }
                    }
                }
                catch { }

                Plugin.Logger.LogWarning(
                    $"[ManualChamber][SWAPDIAG] slotIdx={index} op={opName} state={opState} isChangingWeapon={changing} " +
                    $"weaponCheckActionOk={checkOk} cannotBeInterrupted={noInterrupt} pendingInvEvents={pending}[{pendingTypes}] " +
                    $"chamber={fc.Weapon.ChamberAmmoCount} mag={fc.Weapon.GetCurrentMagazineCount()} " +
                    $"block={ManualChamberingState.BlockChambering} canLoad={ManualChamberingState.CanLoadChamber} pendingCycle={ManualChamberingState.IsPending(fc.Weapon)}");
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[ManualChamber][SWAPDIAG] {ex.Message}");
            }
        }
    }

    /// <summary>
    /// DIAGNÓSTICO TEMPORÁRIO (escopetas pump "automáticas"): registra, no tiro e no evento de ejeção/ciclo,
    /// qual arma está na mão, se é pump pela nossa lista, o BoltAction efetivo, se o animator TEM o parâmetro
    /// BoltActionReload e o estado do ciclo manual. Remover depois do fix.
    /// </summary>
    internal static class FireCycleDiag
    {
        internal static void Log(string evt, Player.FirearmController.GenericFireOperationClass op)
        {
            try
            {
                var fc = op.FirearmController_0;
                if (fc == null || fc.Weapon == null) return;
                var player = Traverse.Create(fc).Field<Player>("_player").Value;
                if (player == null || !player.IsYourPlayer) return;

                bool hasParam = false;
                try { hasParam = (bool)Traverse.Create(fc.FirearmsAnimator).Method("HasParameter", new[] { typeof(int) }, new object[] { WeaponAnimationSpeedControllerClass.BOOL_BOLTACTIONRELOAD }).GetValue(); }
                catch { }

                Plugin.Logger.LogWarning(
                    $"[ManualChamber][CYCLEDIAG] {evt} weapon={fc.Weapon.Template._name} id={fc.Weapon.TemplateId} " +
                    $"op={op.GetType().Name} isPumpList={ManualChamberingPatches.IsPumpActionShotgun(fc.Weapon)} " +
                    $"boltActionEffective={fc.Weapon.BoltAction} animatorHasBoltActionReload={hasParam} " +
                    $"allowCycle={ManualChamberingState.AllowManualBoltActionCycle} " +
                    $"cfgBolt={Plugin._EnableManualBoltAction?.Value} cfgPump={Plugin._EnableManualPumpAction?.Value}");
            }
            catch (Exception ex) { Plugin.Logger.LogError($"[ManualChamber][CYCLEDIAG] {ex.Message}"); }
        }
    }

    public class FireCycleDiagFirePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.FirearmController.GenericFireOperationClass), nameof(Player.FirearmController.GenericFireOperationClass.OnFireEvent));

        [PatchPostfix]
        private static void Postfix(Player.FirearmController.GenericFireOperationClass __instance) => FireCycleDiag.Log("FIRE", __instance);
    }

    public class FireCycleDiagEjectPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.FirearmController.GenericFireOperationClass), nameof(Player.FirearmController.GenericFireOperationClass.OnShellEjectEvent));

        [PatchPostfix]
        private static void Postfix(Player.FirearmController.GenericFireOperationClass __instance) => FireCycleDiag.Log("SHELL_EJECT(ciclo)", __instance);
    }
}
