using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using HarmonyLib;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Item 040 — Conversão Instantânea no Loot (Jogador Humano vs. Bot):
    /// - Bots (IA) continuam vendo, looteando e usando os medkits originais vanilla intactos.
    /// - Quando um JOGADOR HUMANO (!IsAI) looteia em raid um dos 5 medkits vanilla (IFAK/AFAK/CAR/Salewa/Grizzly)
    ///   do chão, de caixas médicas ou de cadáveres, o item original é descartado via rede e substituído
    ///   instantaneamente pelo respectivo Medkit-Container no mesmo slot/endereço, preservando SpawnedInSession (FiR).
    /// - Auto-detecção do servidor: se os templates de container não existirem no ItemFactoryClass, faz True Bypass.
    /// </summary>
    internal static class MedkitLootConversionHelper
    {
        private static readonly Dictionary<string, string> VanillaToContainerMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["590c678286f77426c9660122"] = "67b100d00000000000000011", // IFAK -> Bolsa IFAK
            ["60098ad7c2240c0fe85c570a"] = "67b100d00000000000000012", // AFAK -> Bolsa AFAK
            ["590c661e86f7741e566b646a"] = "67b100d00000000000000013", // CAR -> Estojo CAR
            ["544fb45d4bdc2dee738b4568"] = "67b100d00000000000000014", // Salewa -> Bolsa Salewa
            ["590c657e86f77412b013051d"] = "67b100d00000000000000015"  // Grizzly -> Bolsa Grizzly
        };

        private static readonly HashSet<string> _convertingItemIds = new HashSet<string>(StringComparer.Ordinal);

        internal static bool TryMapVanillaToContainer(string templateId, out string containerTemplateId)
        {
            containerTemplateId = null;
            if (string.IsNullOrEmpty(templateId)) return false;
            return VanillaToContainerMap.TryGetValue(templateId, out containerTemplateId);
        }

        internal static bool ServerHasContainerTemplate(string containerTemplateId)
        {
            try
            {
                if (!Singleton<ItemFactoryClass>.Instantiated) return false;
                return Singleton<ItemFactoryClass>.Instance.ItemTemplates.ContainsKey(containerTemplateId);
            }
            catch
            {
                return false;
            }
        }

        internal static void TryConvertLootedMedkit(Player player, Item originalItem)
        {
            if (player == null || player.IsAI || !player.IsYourPlayer || originalItem == null) return;
            if (!Singleton<GameWorld>.Instantiated) return;
            if (TRLImmersiveCombatMedicinePlugin.ConfigMedkitLootConversionEnabled != null
                && !TRLImmersiveCombatMedicinePlugin.ConfigMedkitLootConversionEnabled.Value)
                return;

            string origTpl = originalItem.TemplateId.ToString();
            if (!TryMapVanillaToContainer(origTpl, out string containerTpl)) return;
            if (!ServerHasContainerTemplate(containerTpl)) return;

            // Só converte se o item realmente entrou em um grid do inventário do jogador
            if (!(originalItem.CurrentAddress is GClass3393 gridAddr) || gridAddr.Grid?.ParentItem == null) return;

            var controller = player.InventoryController;
            if (controller == null) return;

            // Evita reentrância / duplicata para o mesmo item
            string origItemId = originalItem.Id;
            if (string.IsNullOrEmpty(origItemId) || !_convertingItemIds.Add(origItemId)) return;

            string parentContainerId = gridAddr.Grid.ParentItem.Id;
            string gridName = gridAddr.Grid.ID;
            byte locX = (byte)Math.Max(0, Math.Min(255, gridAddr.LocationInGrid.x));
            byte locY = (byte)Math.Max(0, Math.Min(255, gridAddr.LocationInGrid.y));
            byte rot = (byte)gridAddr.LocationInGrid.r;
            bool fir = originalItem.SpawnedInSession;

            try
            {
                var discardResult = InteractionsHandlerClass.Discard(originalItem, controller, simulate: true);
                if (!discardResult.Succeeded)
                {
                    _convertingItemIds.Remove(origItemId);
                    return;
                }

                controller.TryRunNetworkTransaction(discardResult, res =>
                {
                    _convertingItemIds.Remove(origItemId);
                    if (res != null && res.Failed) return;

                    string newItemId = new MongoID(true).ToString();
                    var pkt = new MedkitLootConvertPacketV1
                    {
                        PlayerProfileId = player.ProfileId,
                        NewItemId = newItemId,
                        ContainerTemplateId = containerTpl,
                        ParentContainerItemId = parentContainerId,
                        GridName = gridName,
                        LocX = locX,
                        LocY = locY,
                        Rotation = rot,
                        SpawnedInSession = fir,
                        Valid = true
                    };

                    // Materializa localmente e sincroniza com Host + Peers no FIKA (se em COOP)
                    MaterializeConvertedContainer(player, pkt);
                    BandAidNetworkHandler.SendMedkitLootConvertPacket(pkt);
                });
            }
            catch (Exception ex)
            {
                _convertingItemIds.Remove(origItemId);
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item040] Erro na conversão instantânea de medkit: {ex.Message}");
            }
        }

        internal static Item MaterializeConvertedContainer(Player player, MedkitLootConvertPacketV1 pkt)
        {
            if (player == null || string.IsNullOrEmpty(pkt.NewItemId) || string.IsNullOrEmpty(pkt.ContainerTemplateId))
                return null;

            var controller = player.InventoryController;
            if (controller == null || !Singleton<ItemFactoryClass>.Instantiated) return null;

            // Idempotência: se já foi criado neste controller (ex.: eco/relay FIKA), não duplica
            if (controller.TryFindItem(pkt.NewItemId, out var existing) && existing != null)
            {
                return existing;
            }

            try
            {
                var created = Singleton<ItemFactoryClass>.Instance.CreateItem(pkt.NewItemId, pkt.ContainerTemplateId, null);
                if (created == null) return null;
                created.SpawnedInSession = pkt.SpawnedInSession;

                ItemAddress targetAddress = null;

                // 1. Tenta o mesmo container pai + mesmo grid + mesma posição (x, y, rotação)
                if (!string.IsNullOrEmpty(pkt.ParentContainerItemId)
                    && controller.TryFindItem(pkt.ParentContainerItemId, out var parentObj)
                    && parentObj is CompoundItem parentCompound
                    && parentCompound.Grids != null)
                {
                    for (int i = 0; i < parentCompound.Grids.Length; i++)
                    {
                        var g = parentCompound.Grids[i];
                        if (g != null && string.Equals(g.ID, pkt.GridName, StringComparison.OrdinalIgnoreCase))
                        {
                            var exactLoc = new LocationInGrid(pkt.LocX, pkt.LocY, (ItemRotation)pkt.Rotation);
                            if (g.CanAccept(created))
                            {
                                targetAddress = g.CreateItemAddress(exactLoc);
                            }
                            break;
                        }
                    }
                }

                if (targetAddress != null)
                {
                    controller.AddAndRaiseEvents(created, targetAddress);
                    if (created.CurrentAddress != null)
                    {
                        TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo(
                            $"[Item040] Medkit convertido em container no mesmo slot: {created.ShortName.Localized()} (FiR={pkt.SpawnedInSession}, id={pkt.NewItemId}).");
                        return created;
                    }
                }

                // 2. Fallback: primeiro espaço livre no inventário normal do jogador (Pockets -> Vest -> Backpack)
                return TourniquetAllyPocketHelper.TryMaterializeInNormalInventory(player, pkt.NewItemId, pkt.ContainerTemplateId);
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item040] Falha ao materializar container convertido: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Item 042 — Converte medkits vanilla em bolsas médicas no momento em que o cadáver (Corpse) é criado.
        /// Usa MongoID determinístico (SHA-256 de origItem.Id) para que Solo, Host, Headless e todos os clientes COOP
        /// gerem exatamente o mesmo ID no mesmo slot sem pacotes extras de rede.
        /// </summary>
        internal static void ConvertCorpseVanillaMedkits(Corpse corpse)
        {
            try
            {
                if (corpse == null || corpse.ItemOwner?.RootItem == null) return;
                if (!Singleton<ItemFactoryClass>.Instantiated) return;

                var rootItem = corpse.ItemOwner.RootItem;
                var allItems = rootItem.GetAllItems();
                if (allItems == null) return;

                // Snapshot antes de mutar os grids
                var targets = new List<(Item Orig, string ContainerTpl, GClass3393 GridAddr)>();
                foreach (var item in allItems)
                {
                    if (item == null) continue;
                    // REV-042-02: não remove item que o bot estava segurando na mão ao morrer (ragdoll)
                    if (corpse.ItemInHands != null && ReferenceEquals(corpse.ItemInHands.Value, item)) continue;

                    if (!(item.CurrentAddress is GClass3393 gridAddr) || gridAddr.Grid == null) continue;
                    if (!TryMapVanillaToContainer(item.TemplateId.ToString(), out string containerTpl)) continue;
                    // REV-042-01: guiado pelos templates do servidor para manter paridade 100% entre Host/Headless e clientes
                    if (!ServerHasContainerTemplate(containerTpl)) continue;

                    targets.Add((item, containerTpl, gridAddr));
                }

                if (targets.Count == 0) return;

                int convertedCount = 0;
                foreach (var entry in targets)
                {
                    var orig = entry.Orig;
                    var grid = entry.GridAddr.Grid;
                    var origLoc = entry.GridAddr.LocationInGrid;
                    if (orig == null || grid == null || origLoc == null) continue;

                    // Verifica se ainda está no mesmo endereço
                    if (!ReferenceEquals(orig.CurrentAddress, entry.GridAddr)) continue;

                    bool fir = orig.SpawnedInSession;
                    string deterministicId = DeriveDeterministicCorpseContainerId(orig.Id);
                    Item newContainer = Singleton<ItemFactoryClass>.Instance.CreateItem(deterministicId, entry.ContainerTpl, null);
                    if (newContainer == null) continue;
                    newContainer.SpawnedInSession = fir;

                    // REV-042-04: CAR vanilla (2x1) -> Estojo CAR (1x2) inverte rotação para ocupar exatamente as mesmas 2 células
                    ItemRotation targetRot = origLoc.r;
                    if (orig.Width != orig.Height && orig.Width == newContainer.Height && orig.Height == newContainer.Width)
                    {
                        targetRot = origLoc.r == ItemRotation.Horizontal ? ItemRotation.Vertical : ItemRotation.Horizontal;
                    }

                    var targetLoc = new LocationInGrid(origLoc.x, origLoc.y, targetRot);

                    var rem = grid.RemoveWithoutRestrictions(orig);
                    if (rem.Failed) continue;

                    var add = grid.AddItemWithoutRestrictions(newContainer, targetLoc);
                    if (add.Failed && targetRot != origLoc.r)
                    {
                        add = grid.AddItemWithoutRestrictions(newContainer, new LocationInGrid(origLoc.x, origLoc.y, origLoc.r));
                    }

                    if (add.Failed)
                    {
                        // Rollback atômico: devolve o item original para nunca perder loot
                        grid.AddItemWithoutRestrictions(orig, origLoc);
                        continue;
                    }

                    newContainer.SpawnedInSession = fir;
                    convertedCount++;
                }

                if (convertedCount > 0)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo(
                        $"[Item042] Cadáver {corpse.PlayerProfileID}: {convertedCount} medkit(s) convertido(s) em bolsas médicas.");
                }
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item042] Erro ao converter medkits do cadáver: {ex.Message}");
            }
        }

        private static string DeriveDeterministicCorpseContainerId(string originalItemId)
        {
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes("trl_icm_corpse_medkit_v1:" + (originalItemId ?? string.Empty)));
                var sb = new StringBuilder(24);
                for (int i = 0; i < 12; i++)
                {
                    sb.Append(hash[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }

    /// <summary>
    /// Item 042 (REV-042-03) — Intercepta a inicialização do Corpse (CreateCorpse e CreateStillCorpse) por assinatura
    /// para converter medkits vanilla de bots mortos em bolsas médicas antes mesmo de o jogador abrir o loot.
    /// </summary>
    [HarmonyPatch]
    internal static class CorpseMedkitConversionPatch
    {
        [HarmonyTargetMethod]
        static MethodBase TargetMethod()
        {
            var flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;
            return typeof(Corpse).GetMethods(flags).FirstOrDefault(m =>
            {
                var ps = m.GetParameters();
                return ps.Length >= 8
                    && ps[0].ParameterType == typeof(string)
                    && ps[1].ParameterType == typeof(InventoryEquipment);
            });
        }

        [HarmonyPostfix]
        static void Postfix(Corpse __instance)
        {
            MedkitLootConversionHelper.ConvertCorpseVanillaMedkits(__instance);
        }
    }

    /// <summary>
    /// Intercepta adição bem-sucedida de item no inventário em raid.
    /// Só dispara para o MainPlayer humano (!IsAI), garantindo que bots continuem looteando medkits originais!
    /// </summary>
    [HarmonyPatch(typeof(TraderControllerClass), nameof(TraderControllerClass.RaiseAddEvent))]
    internal static class MedkitLootConvertOnAddPatch
    {
        [HarmonyPostfix]
        static void Postfix(TraderControllerClass __instance, GEventArgs2 args)
        {
            if (args == null || args.Status != CommandStatus.Succeed || args.Item == null) return;
            if (!Singleton<GameWorld>.Instantiated) return;

            var mainPlayer = Singleton<GameWorld>.Instance?.MainPlayer;
            if (mainPlayer == null || mainPlayer.IsAI) return;
            if (!ReferenceEquals(__instance, mainPlayer.InventoryController)) return;

            MedkitLootConversionHelper.TryConvertLootedMedkit(mainPlayer, args.Item);
        }
    }
}
