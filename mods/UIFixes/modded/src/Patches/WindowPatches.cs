using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EFT.InputSystem;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;
using SPT.Reflection.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace UIFixes;

public static class WindowPatches
{
    public static void Enable()
    {
        new WindowOpenPatch(nameof(ItemUiContext.Inspect)).Enable();
        new WindowOpenPatch(nameof(ItemUiContext.OpenItem)).Enable(); // grids
        new WindowClosePatch().Enable();
        new CloseAllWindowsPatch().Enable();
        new InventoryScreenCloseDiagPatch().Enable(); // TEMP DIAG (item 002, fix-02)

        new InventoryShowPatch().Enable();
        new InventoryClosePatch().Enable();

        new KeepWindowOnScreenPatch(nameof(ItemUiContext.Inspect)).Enable();
        new KeepWindowOnScreenPatch(nameof(ItemUiContext.EditTag)).Enable();
        new KeepWindowOnScreenPatch(nameof(ItemUiContext.OpenInsuranceWindow)).Enable();
        new KeepWindowOnScreenPatch(nameof(ItemUiContext.OpenRepairWindow)).Enable();
        new KeepWindowOnScreenPatch(nameof(ItemUiContext.OpenItem)).Enable(); // grids

        new KeepTopOnScreenPatch().Enable();

        new BorderPrioritizedWindow().Enable();
    }

    public class WindowOpenPatch(string methodName) : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ItemUiContext), methodName);
        }

        [PatchPostfix]
        public static void Postfix(List<WindowData> ___list_1)
        {
            if (___list_1.LastOrDefault() is WindowData windowData)
            {
                WindowManager.Instance.OnOpen(windowData);

                // TEMP DIAG (item 002, fix-02) — remover junto com o resto do diagnóstico.
                Plugin.Instance.Logger.LogWarning(
                    $"[UIFixes-Diag-002b] OnOpen: tipo={windowData.WindowType.Name} ItemId={windowData.Item.Id} RefHash={windowData.Window?.GetHashCode()}");
            }
        }
    }

    public class WindowClosePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // ref: Assembly-CSharp/EFT.UI/UIInputNode.cs:19 — Close() virtual, não-genérico.
            // Window<TContext>.Close() (EFT.UI/Window-1.cs:155-169) e os overrides mais derivados
            // (GridWindow.cs:193-210, InfoWindow.cs:138-153) sempre chamam base.Close()
            // incondicionalmente, não importa qual TContext fechado a instância usa. Esse é o único
            // ponto que InfoWindow (Window<GClass3829>/WindowContext) e GridWindow
            // (Window<GClass3831>/GridWindowContext) têm em comum — o alvo anterior
            // (Window<WindowContext>.method_0) só cobria a instanciação genérica fechada de
            // InfoWindow; GridWindow usa uma instanciação fechada diferente (GClass3831), então o
            // patch nunca disparava pra ele (item 002 do backlog: painéis de container/corpo nunca
            // eram removidos de WindowManager._openWindows ao fechar, só ao reabrir o mesmo item).
            return AccessTools.Method(typeof(UIInputNode), nameof(UIInputNode.Close));
        }

        [PatchPostfix]
        public static void Postfix(UIInputNode __instance)
        {
            // ref: PA-01-02 (review 01 do item 002) — alvo agora dispara pra QUALQUER UIInputNode do
            // jogo (não só InfoWindow/GridWindow), então isola qualquer efeito colateral inesperado
            // do mod do fechamento nativo da janela.
            try
            {
                // TEMP DIAG (item 002, fix-02) — remover junto com o resto do diagnóstico.
                if (__instance is GridWindow or InfoWindow)
                {
                    Plugin.Instance.Logger.LogWarning(
                        $"[UIFixes-Diag-002b] UIInputNode.Close(): tipo={__instance.GetType().Name} RefHash={__instance.GetHashCode()}");
                }

                WindowManager.Instance.OnClose(__instance);
            }
            catch (Exception ex)
            {
                Plugin.Instance.Logger.LogError(ex);
            }
        }
    }

    public class CloseAllWindowsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // ref: Assembly-CSharp/EFT.UI/ItemUiContext.cs (DECOMPILE-ERROR no dump automático —
            // QuickFindAppropriatePlace quebra o ILSpy; decompilado via `ilspycmd -il` nesta sessão).
            // CloseAllWindows() só fecha um conjunto fixo de diálogos/tooltips especiais
            // (_itemsListWindow, _handoverItemsWindow, _clothingConfirmation, ContextMenu,
            // splitDialog_0, tooltips) — nunca itera list_1 (os GridWindow/InfoWindow dinâmicos de
            // container, ex.: o rig de um corpo). Apertar Tab pra fechar a tela de inventário chama
            // exatamente esse método (via UserInterfaceClass<T>.method_4, o "fechar tela" genérico
            // de todo screen do jogo) — o painel do corpo nunca recebe Close(), só fica escondido
            // junto com a tela; ao reabrir (Tab de novo, corpo novo), ele reaparece por cima do
            // painel novo. Confirmado em log real (item 002 do backlog): zero Close() de GridWindow
            // durante o raid inteiro, só nas trocas de cena (menu→raid, carregamento, raid→menu).
            return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.CloseAllWindows));
        }

        [PatchPostfix]
        public static void Postfix()
        {
            try
            {
                // TEMP DIAG (item 002, fix-02) — remover assim que confirmarmos que CloseAllWindows()
                // realmente dispara quando o jogador aperta Tab pra fechar o inventário, e que
                // CloseAll() encontra as entradas certas em _openWindows nesse momento.
                Plugin.Instance.Logger.LogWarning(
                    $"[UIFixes-Diag-002b] ItemUiContext.CloseAllWindows() disparou — CloseAll() vai fechar {WindowManager.Instance.DebugOpenWindowCount()} janela(s) rastreada(s)");

                WindowManager.Instance.CloseAll();
            }
            catch (Exception ex)
            {
                Plugin.Instance.Logger.LogError(ex);
            }
        }
    }

    // TEMP DIAG (item 002, fix-02) — remover junto com o resto do diagnóstico. Só pra correlacionar
    // no tempo: InventoryScreen.Close() dispara quando o Tab fecha a tela? Confirma se o caminho que
    // assumimos (Tab → InventoryScreen.Close() → ... → CloseAllWindows()) é real.
    public class InventoryScreenCloseDiagPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InventoryScreen), nameof(InventoryScreen.Close));
        }

        [PatchPostfix]
        public static void Postfix()
        {
            Plugin.Instance.Logger.LogWarning("[UIFixes-Diag-002b] InventoryScreen.Close() disparou");
        }
    }

    public class InventoryShowPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(InventoryScreen), nameof(InventoryScreen.method_4));
        }

        // The actual work of showing the inventory is in a coroutine that runs method_4, so wrap it and run after
        [PatchPostfix]
        public static void Postfix(ref IEnumerator __result, ItemContextAbstractClass ___itemContextAbstractClass)
        {
            // Only restore windows out of raid
            if (Plugin.InRaid())
            {
                WindowManager.Instance.Clear();
                return;
            }

            __result = PostfixEnumerator(__result, ___itemContextAbstractClass);
        }

        private static IEnumerator PostfixEnumerator(IEnumerator enumerator, ItemContextAbstractClass itemContext)
        {
            while (enumerator.MoveNext())
            {
                yield return enumerator.Current;
            }

            WindowManager.Instance.RestoreWindows(itemContext);
        }
    }

    public class InventoryClosePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(InventoryScreen), nameof(InventoryScreen.Close));
        }

        [PatchPrefix]
        public static void Prefix()
        {
            WindowManager.Instance.SaveWindows();
        }
    }

    public class KeepWindowOnScreenPatch(string methodName) : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ItemUiContext), methodName);
        }

        [PatchPostfix]
        public static void Postfix(List<InputNode> ____children)
        {
            if (____children.LastOrDefault() is UIInputNode newWindow)
            {
                newWindow.CorrectPosition();
            }
        }
    }

    // Duplicates the function but specifically checks top only.
    // The existing code checks bottom before top, which prefers to keep bottom on screen
    // We want the top on the screen
    public class KeepTopOnScreenPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            Type type = PatchConstants.EftTypes.Single(t => t.GetMethod("GetTopLeftToPivotDelta") != null); // GClass949
            return AccessTools.Method(type, "CorrectPositionResolution", [typeof(RectTransform), typeof(RectTransform), typeof(MarginsStruct)]);
        }

        [PatchPostfix]
        public static void Postfix(RectTransform transform, RectTransform referenceTransform, MarginsStruct margins)
        {
            MarginsStruct distanceToBorders = transform.GetDistanceToBorders(referenceTransform, margins);
            if (distanceToBorders.Top.Negative())
            {
                Vector2 vector = transform.position;
                vector.y += distanceToBorders.Top;
                Vector2 vector2 = transform.GetTopLeftToPivotDelta() * transform.lossyScale;
                Vector2 vector3 = vector + vector2;
                Vector2 vector4 = new((float)Math.Round(vector3.x), (float)Math.Round(vector3.y));
                transform.position = vector4 - vector2;
            }
        }
    }

    public class BorderPrioritizedWindow : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GridWindow), nameof(GridWindow.SetSelectedAsTargetVisual));
        }

        [PatchPostfix]
        public static void Postfix(GridWindow __instance, bool selected, Color ____iconColorSelected, Color ____iconColorIdle)
        {
            if (!Settings.HighlightPrioritizedWindowBorder.Value)
            {
                return;
            }

            // border is not normally changed so I couldn't find a cached property
            var border = __instance.transform.Find("Border")?.GetComponent<Image>();
            if (border == null)
            {
                return;
            }

            border.color = selected ? ____iconColorSelected : ____iconColorIdle;
        }
    }
}