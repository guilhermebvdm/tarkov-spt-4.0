using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Item 037 — Escopo thread-local que autoriza inserção programática em tq_ally_1..4
    /// apenas durante a materialização do torniquete transferido por aliado.
    /// Qualquer tentativa manual do jogador (drag-and-drop, Ctrl+Click, auto-sort) é bloqueada.
    /// </summary>
    internal static class AllyPocketTransferContext
    {
        [ThreadStatic]
        private static int _authorizedDepth;

        internal static bool IsAuthorizedInsert => _authorizedDepth > 0;

        internal static IDisposable AllowInsert()
        {
            _authorizedDepth++;
            return new Scope();
        }

        private sealed class Scope : IDisposable
        {
            private bool _disposed;
            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                if (_authorizedDepth > 0) _authorizedDepth--;
            }
        }
    }

    /// <summary>
    /// Item 037 — Gerenciamento dos 4 grids ocultos de torniquete nos Bolsos (tq_ally_1..4):
    /// - Posicionados em linha própria (TRL_AllyTourniquetRow) ABAIXO dos grids originais de bolso (pocket1..4);
    /// - Invisíveis quando vazios (SetActive(false), 0 altura extra);
    /// - Exibem 1 grid por vez conforme ocupados, com fundo vermelho meio transparente / vinho;
    /// - Bloqueiam inserção manual, liberando retirada após remoção (e no Stash fora da raid).
    /// </summary>
    internal static class TourniquetAllyPocketHelper
    {
        internal const string GridPrefix = "tq_ally_";

        // Fundo vermelho meio transparente (tom vinho) para diferenciar os grids temporários de torniquete
        internal static readonly Color AllyPocketGridWineColor = new Color32(115, 16, 28, 165);

        private static readonly FieldInfo _fiHighlightPanel = AccessTools.Field(typeof(GridView), "_highlightPanel");
        private static readonly FieldInfo _fiContainedUI = AccessTools.Field(typeof(ContainedGridsView), "UI");

        private sealed class TrackedRowEntry
        {
            public ContainedGridsView OwnerView;
            public GameObject RowObject;
            public RectTransform LayoutRoot;
            public readonly List<GridView> AllyGridViews = new List<GridView>(4);
        }

        private static readonly List<TrackedRowEntry> _trackedRows = new List<TrackedRowEntry>(8);

        internal static bool IsAllyTourniquetGridId(string gridId)
        {
            return !string.IsNullOrEmpty(gridId) && gridId.StartsWith(GridPrefix, StringComparison.OrdinalIgnoreCase);
        }

        internal static bool IsAllyTourniquetGrid(StashGridClass grid)
        {
            return grid != null && IsAllyTourniquetGridId(grid.ID);
        }

        internal static bool IsItemInAllyPocketGrid(Item item)
        {
            if (item?.CurrentAddress is GClass3393 gridAddress)
            {
                return IsAllyTourniquetGrid(gridAddress.Grid);
            }
            return false;
        }

        internal static CompoundItem GetPlayerPockets(Player player)
        {
            try
            {
                return player?.Inventory?.Equipment?.GetSlot(EquipmentSlot.Pockets)?.ContainedItem as CompoundItem;
            }
            catch
            {
                return null;
            }
        }

        internal static StashGridClass FindFreeAllyPocketGrid(Player player)
        {
            var pockets = GetPlayerPockets(player);
            if (pockets?.Grids == null) return null;

            for (int i = 0; i < pockets.Grids.Length; i++)
            {
                var grid = pockets.Grids[i];
                if (!IsAllyTourniquetGrid(grid)) continue;
                if (!grid.Items.Any()) return grid;
            }
            return null;
        }

        internal static StashGridClass FindAllyPocketGridById(Player player, string gridId)
        {
            if (string.IsNullOrEmpty(gridId)) return null;
            var pockets = GetPlayerPockets(player);
            if (pockets?.Grids == null) return null;

            for (int i = 0; i < pockets.Grids.Length; i++)
            {
                var grid = pockets.Grids[i];
                if (grid != null && string.Equals(grid.ID, gridId, StringComparison.OrdinalIgnoreCase))
                {
                    return grid;
                }
            }
            return null;
        }

        /// <summary>
        /// Move automaticamente um torniquete auto-aplicado (do colete/mochila/bolso normal) para o primeiro
        /// grid livre de tq_ally_1..4 via transação de rede (FIKA-safe), mantendo TODOS os torniquetes em uso
        /// sempre no mesmo lugar (linha vinho abaixo dos bolsos originais).
        /// </summary>
        internal static void MoveToAllyPocketOnApply(Player player, Item item)
        {
            if (player == null || item == null || item.CurrentAddress == null) return;
            if (IsItemInAllyPocketGrid(item)) return;

            var controller = player.InventoryController;
            if (controller == null) return;

            var freeGrid = FindFreeAllyPocketGrid(player);
            if (freeGrid == null) return;

            try
            {
                using (AllyPocketTransferContext.AllowInsert())
                {
                    var targetAddr = freeGrid.CreateItemAddress(new LocationInGrid(0, 0, ItemRotation.Horizontal));
                    var moveRes = InteractionsHandlerClass.Move(item, targetAddr, controller, simulate: true);
                    if (moveRes.Succeeded)
                    {
                        controller.TryRunNetworkTransaction(moveRes, _ =>
                        {
                            RefreshAllTrackedRows();
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item037] Falha ao mover auto-torniquete para tq_ally_*: {ex.Message}");
            }
        }

        /// <summary>
        /// Após remover o torniquete do membro, evacua automaticamente o item do grid tq_ally_X:
        /// 1) Tenta mover via rede para Bolsos normais (pocket1..4) -> Colete -> Mochila;
        /// 2) Se inventário estiver 100% cheio na retirada, solta no chão (ThrowItem) com fallback para DiscardItemNetworked.
        /// Assim tq_ally_X esvazia e desaparece da tela imediatamente.
        /// </summary>
        internal static void EvacuateAfterRemoval(Player player, Item item)
        {
            if (player == null || item == null) return;
            if (!IsItemInAllyPocketGrid(item)) return;

            var controller = player.InventoryController;
            if (controller == null) return;

            try
            {
                ItemAddress targetAddress = FindNormalInventoryAddress(player, item);
                if (targetAddress != null)
                {
                    var moveResult = InteractionsHandlerClass.Move(item, targetAddress, controller, simulate: true);
                    if (moveResult.Succeeded)
                    {
                        controller.TryRunNetworkTransaction(moveResult, res =>
                        {
                            if (res.Failed)
                            {
                                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning(
                                    $"[Item037] Move pós-remoção falhou ({res.Error}); tentando fallback drop/discard.");
                                FallbackDropOrDiscard(player, item);
                            }
                            RefreshAllTrackedRows();
                        });
                        return;
                    }
                }

                // Inventário 100% lotado na retirada: solta o torniquete já removido aos pés do jogador
                FallbackDropOrDiscard(player, item);
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item037] Erro ao evacuar torniquete de tq_ally_*: {ex.Message}");
                FallbackDropOrDiscard(player, item);
            }
            finally
            {
                RefreshAllTrackedRows();
            }
        }

        private static void FallbackDropOrDiscard(Player player, Item item)
        {
            if (player == null || item == null || item.CurrentAddress == null) return;
            try
            {
                var controller = player.InventoryController;
                if (controller != null)
                {
                    controller.ThrowItem(item, downDirection: false, res =>
                    {
                        if (res.Failed && item.CurrentAddress != null)
                        {
                            MedicalLogic.DiscardItemNetworked(player, item);
                        }
                        RefreshAllTrackedRows();
                    });
                    return;
                }
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item037] ThrowItem fallback falhou ({ex.Message}); descartando.");
            }

            MedicalLogic.DiscardItemNetworked(player, item);
            RefreshAllTrackedRows();
        }

        private static ItemAddress FindNormalInventoryAddress(Player player, Item item)
        {
            var equipment = player?.Inventory?.Equipment;
            if (equipment == null) return null;

            EquipmentSlot[] prioritySlots =
            {
                EquipmentSlot.Pockets,
                EquipmentSlot.TacticalVest,
                EquipmentSlot.Backpack
            };

            for (int s = 0; s < prioritySlots.Length; s++)
            {
                var container = equipment.GetSlot(prioritySlots[s])?.ContainedItem as CompoundItem;
                if (container?.Grids == null) continue;

                for (int g = 0; g < container.Grids.Length; g++)
                {
                    var grid = container.Grids[g];
                    if (grid == null || IsAllyTourniquetGrid(grid)) continue;

                    var location = grid.FindLocationForItem(item);
                    if (location != null)
                    {
                        return location;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Materializa um torniquete (CAT/Esmarch) no grid tq_ally_X do paciente.
        /// Executado em Host, Paciente e Observadores com o mesmo NewItemId para manter FIKA sincronizado.
        /// </summary>
        internal static Item TryMaterializeInAllyPocket(Player patient, string newItemId, string templateId, string targetGridId)
        {
            if (patient == null || string.IsNullOrEmpty(newItemId) || string.IsNullOrEmpty(templateId) || string.IsNullOrEmpty(targetGridId))
            {
                return null;
            }

            var controller = patient.InventoryController;
            if (controller == null) return null;

            // Idempotência: se o item já existe neste controller (ex.: eco/reenvio), retorna a instância existente
            if (controller.TryFindItem(newItemId, out var existingItem) && existingItem != null)
            {
                return existingItem;
            }

            var targetGrid = FindAllyPocketGridById(patient, targetGridId);
            if (targetGrid == null)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning(
                    $"[Item037] Grid '{targetGridId}' não encontrado nos bolsos de {patient.Profile?.Nickname} (módulo TRLImmersiveCombatMedicine.Server instalado no SPT?).");
                return null;
            }

            if (targetGrid.Items.Any())
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning(
                    $"[Item037] Grid '{targetGridId}' já está ocupado em {patient.Profile?.Nickname}.");
                return null;
            }

            if (!Singleton<ItemFactoryClass>.Instantiated) return null;

            try
            {
                using (AllyPocketTransferContext.AllowInsert())
                {
                    var created = Singleton<ItemFactoryClass>.Instance.CreateItem(newItemId, templateId, null);
                    if (created == null) return null;

                    var address = targetGrid.CreateItemAddress(new LocationInGrid(0, 0, ItemRotation.Horizontal));
                    controller.AddAndRaiseEvents(created, address);

                    // Confirma se a inserção realmente alocou o item no grid
                    if (created.CurrentAddress == null)
                    {
                        TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning(
                            $"[Item037] AddAndRaiseEvents não alocou {templateId} ({newItemId}) em {targetGridId}.");
                        return null;
                    }

                    RefreshAllTrackedRows();
                    return created;
                }
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item037] Falha ao materializar torniquete em {targetGridId}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Materializa o torniquete devolvido no inventário normal do MÉDICO (Bolsos -> Colete -> Mochila)
        /// com o mesmo MongoID em Host, Médico e Observadores (FIKA lockstep).
        /// Se o inventário do médico estiver 100% lotado, solta no chão aos pés do médico.
        /// </summary>
        internal static Item TryMaterializeInNormalInventory(Player targetPlayer, string newItemId, string templateId)
        {
            if (targetPlayer == null || string.IsNullOrEmpty(newItemId) || string.IsNullOrEmpty(templateId)) return null;
            var controller = targetPlayer.InventoryController;
            if (controller == null) return null;

            if (controller.TryFindItem(newItemId, out var existing) && existing != null)
            {
                return existing;
            }

            if (!Singleton<ItemFactoryClass>.Instantiated) return null;

            try
            {
                var created = Singleton<ItemFactoryClass>.Instance.CreateItem(newItemId, templateId, null);
                if (created == null) return null;

                ItemAddress addr = FindNormalInventoryAddress(targetPlayer, created);
                if (addr != null)
                {
                    controller.AddAndRaiseEvents(created, addr);
                    if (created.CurrentAddress != null)
                    {
                        return created;
                    }
                }

                // Fallback se inventário do médico estiver 100% cheio: dropa aos pés do médico (somente dono/host)
                if (targetPlayer.IsYourPlayer && Singleton<GameWorld>.Instantiated)
                {
                    var pos = targetPlayer.Position + targetPlayer.LookDirection * 0.4f + Vector3.up * 0.6f;
                    Singleton<GameWorld>.Instance.SetupItem(created, targetPlayer, pos, Quaternion.identity);
                    return created;
                }
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item037] Falha ao devolver torniquete ao inventário do médico: {ex.Message}");
            }

            return null;
        }

        internal static void ApplyWineTintToGridView(GridView gridView)
        {
            if (gridView == null) return;
            try
            {
                var highlightPanel = _fiHighlightPanel?.GetValue(gridView) as Image;
                var images = gridView.GetComponentsInChildren<Image>(true);
                for (int i = 0; i < images.Length; i++)
                {
                    var img = images[i];
                    if (img == null || ReferenceEquals(img, highlightPanel)) continue;
                    // Só tinge elementos estruturais do GridView (não ícones de ItemView filhos)
                    if (img.GetComponentInParent<ItemView>() != null) continue;
                    img.color = AllyPocketGridWineColor;
                }
            }
            catch { }
        }

        internal static void PrepareAllyPocketRow(ContainedGridsView instance, CompoundItem compoundItem, ref GridView[] gridViews)
        {
            if (instance == null || compoundItem == null || gridViews == null || gridViews.Length == 0) return;

            var allGrids = compoundItem.Containers.OfType<StashGridClass>().ToArray();
            bool hasAllyGrids = false;
            for (int i = 0; i < allGrids.Length; i++)
            {
                if (IsAllyTourniquetGrid(allGrids[i]))
                {
                    hasAllyGrids = true;
                    break;
                }
            }
            if (!hasAllyGrids) return;

            // Remove qualquer row antiga presa antes de recriar
            var oldInSelf = instance.transform.Find("TRL_AllyTourniquetRow");
            if (oldInSelf != null) UnityEngine.Object.Destroy(oldInSelf.gameObject);
            if (instance.transform.parent != null)
            {
                var oldInParent = instance.transform.parent.Find("TRL_AllyTourniquetRow");
                if (oldInParent != null) UnityEngine.Object.Destroy(oldInParent.gameObject);
            }

            // Determina o container vertical correto para empilhar TRL_AllyTourniquetRow SEMPRE ABAIXO dos bolsos originais:
            // - Nunca usa DestroyImmediate (proibido em callbacks de física/UI/TransferItemsInRaidScreen.Show -> causa soft-lock).
            // - Quando o ContainedGridsView tem HorizontalLayoutGroup, agenda Destroy(oldHlg) e conclui a conversão para
            //   VerticalLayoutGroup no próximo frame via corrotina, usando fallback seguro (ignoreLayout=true) no frame inicial.
            Transform templateParent = gridViews[0].transform.parent;
            Transform verticalHost;
            bool deferVerticalConversion = false;
            float deferredSpacing = 6f;
            RectOffset deferredPadding = null;
            List<GridView> deferredOrigGrids = null;

            try
            {
                var existingHlg = instance.GetComponent<HorizontalLayoutGroup>();
                if (templateParent != null && ReferenceEquals(templateParent, instance.transform) && existingHlg != null)
                {
                    deferredSpacing = existingHlg.spacing;
                    var p = existingHlg.padding;
                    deferredPadding = p != null ? new RectOffset(p.left, p.right, p.top, p.bottom) : new RectOffset();
                    deferredOrigGrids = new List<GridView>(gridViews.Length);
                    for (int i = 0; i < gridViews.Length; i++)
                    {
                        if (gridViews[i] != null && ReferenceEquals(gridViews[i].transform.parent, instance.transform))
                        {
                            deferredOrigGrids.Add(gridViews[i]);
                        }
                    }

                    UnityEngine.Object.Destroy(existingHlg);
                    deferVerticalConversion = true;
                    verticalHost = instance.transform;
                }
                else if (existingHlg == null)
                {
                    // ContainedGridsView não é horizontal: garante empilhamento vertical DENTRO dele
                    if (instance.GetComponent<VerticalLayoutGroup>() == null && instance.GetComponent<GridLayoutGroup>() == null)
                    {
                        var vlg = instance.gameObject.AddComponent<VerticalLayoutGroup>();
                        if (vlg != null)
                        {
                            vlg.childAlignment = TextAnchor.UpperLeft;
                            vlg.spacing = 6f;
                            vlg.childControlWidth = false;
                            vlg.childControlHeight = false;
                            vlg.childForceExpandWidth = false;
                            vlg.childForceExpandHeight = false;
                        }
                    }
                    verticalHost = instance.transform;
                }
                else
                {
                    // Fallback seguro: ancora dentro do ContainedGridsView fora do layout horizontal (abaixo da borda inferior)
                    verticalHost = instance.transform;
                }
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item037] Fallback seguro de layout em EnsureAllyTourniquetRow: {ex.Message}");
                deferVerticalConversion = false;
                verticalHost = instance.transform;
            }

            var rowObj = new GameObject("TRL_AllyTourniquetRow", typeof(RectTransform));
            rowObj.transform.SetParent(verticalHost, worldPositionStays: false);
            rowObj.transform.SetAsLastSibling();

            // Se o host ainda tem HorizontalLayoutGroup neste frame (ou usa fallback), ignora o layout horizontal
            // e ancora abaixo da borda inferior para não sobrepor os slots vizinhos antes da conversão no próximo frame.
            if (verticalHost.GetComponent<HorizontalLayoutGroup>() != null)
            {
                var le = rowObj.AddComponent<LayoutElement>();
                le.ignoreLayout = true;
                var rowRt = (RectTransform)rowObj.transform;
                rowRt.anchorMin = new Vector2(0f, 0f);
                rowRt.anchorMax = new Vector2(0f, 0f);
                rowRt.pivot = new Vector2(0f, 1f);
                rowRt.anchoredPosition = new Vector2(0f, -6f);
            }

            if (deferVerticalConversion)
            {
                try
                {
                    MonoBehaviour runner = instance.isActiveAndEnabled
                        ? (MonoBehaviour)instance
                        : TRLImmersiveCombatMedicinePlugin.Instance;
                    if (runner != null && runner.isActiveAndEnabled)
                    {
                        runner.StartCoroutine(CompleteDeferredVerticalConversion(
                            instance, rowObj, deferredOrigGrids, deferredSpacing, deferredPadding));
                    }
                }
                catch (Exception ex)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item037] Não foi possível iniciar corrotina de layout vertical (mantendo fallback): {ex.Message}");
                }
            }

            var hlg = rowObj.AddComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.UpperLeft;
            hlg.spacing = 6f;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            var csf = rowObj.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var templateView = gridViews[0];
            var expanded = new GridView[allGrids.Length];
            var entry = new TrackedRowEntry
            {
                OwnerView = instance,
                RowObject = rowObj,
                LayoutRoot = verticalHost as RectTransform
            };

            for (int i = 0; i < allGrids.Length; i++)
            {
                if (IsAllyTourniquetGrid(allGrids[i]))
                {
                    GridView gv;
                    if (i < gridViews.Length && gridViews[i] != null)
                    {
                        gv = gridViews[i];
                        gv.transform.SetParent(rowObj.transform, worldPositionStays: false);
                    }
                    else
                    {
                        gv = UnityEngine.Object.Instantiate(templateView, rowObj.transform, worldPositionStays: false);
                        gv.name = "TRL_Grid_" + allGrids[i].ID;
                    }

                    ApplyWineTintToGridView(gv);
                    expanded[i] = gv;
                    entry.AllyGridViews.Add(gv);
                }
                else
                {
                    expanded[i] = i < gridViews.Length ? gridViews[i] : UnityEngine.Object.Instantiate(templateView, templateView.transform.parent, worldPositionStays: false);
                }
            }

            gridViews = expanded;
            _trackedRows.Add(entry);
        }

        private static IEnumerator CompleteDeferredVerticalConversion(
            ContainedGridsView instance,
            GameObject rowObj,
            List<GridView> originalGridViews,
            float spacing,
            RectOffset padding)
        {
            yield return null;
            if (instance == null || instance.gameObject == null) yield break;

            // Se o HorizontalLayoutGroup ainda não tiver sido removido neste frame, aguarda mais 1 frame
            if (instance.GetComponent<HorizontalLayoutGroup>() != null)
            {
                yield return null;
                if (instance == null || instance.gameObject == null) yield break;
                if (instance.GetComponent<HorizontalLayoutGroup>() != null) yield break; // mantém fallback seguro
            }

            try
            {
                var vlg = instance.GetComponent<VerticalLayoutGroup>();
                if (vlg == null && instance.GetComponent<GridLayoutGroup>() == null)
                {
                    vlg = instance.gameObject.AddComponent<VerticalLayoutGroup>();
                }
                if (vlg == null) yield break; // mantém fallback seguro

                vlg.childAlignment = TextAnchor.UpperLeft;
                vlg.spacing = 6f;
                if (padding != null) vlg.padding = padding;
                vlg.childControlWidth = false;
                vlg.childControlHeight = false;
                vlg.childForceExpandWidth = false;
                vlg.childForceExpandHeight = false;

                var origRow = instance.transform.Find("TRL_OriginalPocketsRow") as RectTransform;
                if (origRow == null)
                {
                    var origRowObj = new GameObject("TRL_OriginalPocketsRow", typeof(RectTransform));
                    origRow = (RectTransform)origRowObj.transform;
                    origRow.SetParent(instance.transform, false);
                    origRow.SetAsFirstSibling();

                    var origHlg = origRowObj.AddComponent<HorizontalLayoutGroup>();
                    origHlg.childAlignment = TextAnchor.UpperLeft;
                    origHlg.spacing = spacing;
                    origHlg.childControlWidth = false;
                    origHlg.childControlHeight = false;
                    origHlg.childForceExpandWidth = false;
                    origHlg.childForceExpandHeight = false;

                    var origCsf = origRowObj.AddComponent<ContentSizeFitter>();
                    origCsf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                    origCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
                }
                else
                {
                    origRow.SetAsFirstSibling();
                }

                if (originalGridViews != null)
                {
                    for (int i = 0; i < originalGridViews.Count; i++)
                    {
                        var gv = originalGridViews[i];
                        if (gv != null && gv.transform != null && ReferenceEquals(gv.transform.parent, instance.transform))
                        {
                            gv.transform.SetParent(origRow, false);
                        }
                    }
                }

                if (rowObj != null)
                {
                    var tempLe = rowObj.GetComponent<LayoutElement>();
                    if (tempLe != null)
                    {
                        tempLe.ignoreLayout = false;
                        UnityEngine.Object.Destroy(tempLe);
                    }
                    rowObj.transform.SetAsLastSibling();
                }

                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate(origRow);
                if (rowObj != null && rowObj.transform is RectTransform rowRt)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(rowRt);
                }
                if (instance.transform is RectTransform instRt)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(instRt);
                    if (instRt.parent is RectTransform parentRt)
                    {
                        LayoutRebuilder.ForceRebuildLayoutImmediate(parentRt);
                    }
                }
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item037] Erro na conversão diferida para VerticalLayoutGroup (mantendo fallback): {ex.Message}");
            }
        }

        internal static void FinalizeAllyPocketRow(ContainedGridsView instance)
        {
            if (instance == null) return;
            for (int i = _trackedRows.Count - 1; i >= 0; i--)
            {
                var entry = _trackedRows[i];
                if (entry == null || entry.RowObject == null)
                {
                    _trackedRows.RemoveAt(i);
                    continue;
                }
                if (ReferenceEquals(entry.OwnerView, instance))
                {
                    // Registra o cleanup APÓS UI.Dispose() do ContainedGridsView.Show
                    try
                    {
                        var uiDisp = _fiContainedUI?.GetValue(instance) as CompositeDisposableClass;
                        uiDisp?.AddDisposable(() =>
                        {
                            _trackedRows.Remove(entry);
                            if (entry.RowObject != null)
                            {
                                UnityEngine.Object.Destroy(entry.RowObject);
                            }
                        });
                    }
                    catch { }

                    RefreshEntryVisibility(entry);
                    return;
                }
            }
            RefreshAllTrackedRows();
        }

        private static void RefreshEntryVisibility(TrackedRowEntry entry)
        {
            if (entry == null || entry.RowObject == null) return;

            bool anyOccupied = false;
            for (int i = 0; i < entry.AllyGridViews.Count; i++)
            {
                var gv = entry.AllyGridViews[i];
                if (gv == null) continue;

                bool occupied = gv.Grid != null && gv.Grid.Items.Any();
                if (gv.gameObject.activeSelf != occupied)
                {
                    gv.gameObject.SetActive(occupied);
                }
                if (occupied)
                {
                    ApplyWineTintToGridView(gv);
                    anyOccupied = true;
                }
            }

            if (entry.RowObject.activeSelf != anyOccupied)
            {
                entry.RowObject.SetActive(anyOccupied);
            }

            if (entry.LayoutRoot != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(entry.LayoutRoot);
            }
        }

        internal static void RefreshAllTrackedRows()
        {
            for (int i = _trackedRows.Count - 1; i >= 0; i--)
            {
                var entry = _trackedRows[i];
                if (entry == null || entry.RowObject == null)
                {
                    _trackedRows.RemoveAt(i);
                    continue;
                }
                RefreshEntryVisibility(entry);
            }
        }

        internal static void RefreshForGridView(GridView gv)
        {
            if (gv == null) return;
            for (int i = _trackedRows.Count - 1; i >= 0; i--)
            {
                var entry = _trackedRows[i];
                if (entry == null || entry.RowObject == null)
                {
                    _trackedRows.RemoveAt(i);
                    continue;
                }
                if (entry.AllyGridViews.Contains(gv))
                {
                    RefreshEntryVisibility(entry);
                    return;
                }
            }
            RefreshAllTrackedRows();
        }
    }

    /// <summary>
    /// Hook no ContainedGridsView.Show (8 args) — chamado tanto por TemplatedGridsView quanto por GeneratedGridsView.
    /// Clona/reparenta os grids tq_ally_1..4 para a linha TRL_AllyTourniquetRow ABAIXO dos bolsos originais
    /// e aplica a regra de visibilidade (ocultos quando vazios, 1 por vez com fundo vinho quando ocupados).
    /// </summary>
    [HarmonyPatch(typeof(ContainedGridsView), nameof(ContainedGridsView.Show), new[]
    {
        typeof(CompoundItem),
        typeof(ItemContextAbstractClass),
        typeof(GridView[]),
        typeof(SlotView[]),
        typeof(TraderControllerClass),
        typeof(FilterPanel),
        typeof(ItemUiContext),
        typeof(bool)
    })]
    internal static class AllyPocketContainedGridsShowPatch
    {
        [HarmonyPrefix]
        static void Prefix(ContainedGridsView __instance, CompoundItem compoundItem, ref GridView[] gridViews)
        {
            TourniquetAllyPocketHelper.PrepareAllyPocketRow(__instance, compoundItem, ref gridViews);
        }

        [HarmonyPostfix]
        static void Postfix(ContainedGridsView __instance)
        {
            TourniquetAllyPocketHelper.FinalizeAllyPocketRow(__instance);
        }
    }

    /// <summary>
    /// REV-01-04 — Atualiza a visibilidade dos grids tq_ally_1..4 em tempo real quando itens entram/saem
    /// com o inventário aberto (sem precisar fechar e reabrir a janela).
    /// </summary>
    [HarmonyPatch(typeof(GridView), nameof(GridView.OnItemAdded))]
    internal static class AllyPocketGridViewItemAddedPatch
    {
        [HarmonyPostfix]
        static void Postfix(GridView __instance)
        {
            if (__instance != null && TourniquetAllyPocketHelper.IsAllyTourniquetGrid(__instance.Grid))
            {
                TourniquetAllyPocketHelper.RefreshForGridView(__instance);
            }
        }
    }

    [HarmonyPatch(typeof(GridView), nameof(GridView.OnItemRemoved))]
    internal static class AllyPocketGridViewItemRemovedPatch
    {
        [HarmonyPostfix]
        static void Postfix(GridView __instance)
        {
            if (__instance != null && TourniquetAllyPocketHelper.IsAllyTourniquetGrid(__instance.Grid))
            {
                TourniquetAllyPocketHelper.RefreshForGridView(__instance);
            }
        }
    }

    /// <summary>
    /// REV-01-03 / REV-01-06 — Bloqueia 100% a inserção manual em tq_ally_1..4 (drag-and-drop, Ctrl+Click, auto-sort),
    /// liberando apenas quando AllyPocketTransferContext.IsAuthorizedInsert == true.
    /// Como CheckCompatibility só protege entrada, a retirada do item (pós-remoção ou no Stash) continua livre.
    /// </summary>
    [HarmonyPatch(typeof(StashGridClass), nameof(StashGridClass.CheckCompatibility))]
    internal static class AllyPocketGridCheckCompatibilityPatch
    {
        [HarmonyPrefix]
        static bool Prefix(StashGridClass __instance, ref bool __result)
        {
            if (TourniquetAllyPocketHelper.IsAllyTourniquetGrid(__instance) && !AllyPocketTransferContext.IsAuthorizedInsert)
            {
                __result = false;
                return false;
            }
            return true;
        }
    }
}
