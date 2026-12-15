using System.Reflection;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Services;
using SPTarkov.Server.Core.Utils;

namespace TRLImmersiveCombatMedicine.Server;

/// <summary>
/// Migração automática e Desinstalação Segura (Cleanup) de perfis para o Item 040 + Item 037:
/// - ConvertExistingMedkitsOnStartup = true: converte medkits vanilla (IFAK, AFAK, CAR, Salewa, Grizzly)
///   já existentes nos perfis para as novas bolsas médicas equivalentes, preservando posição/grid e FiR.
/// - UninstallCleanup = true: reverte TODAS as bolsas médicas dos perfis para medkits vanilla originais,
///   resgata os itens que estavam dentro das bolsas (e nos slots tq_ally_1..4) via correio do sistema,
///   remove Bolsas de Sangue e crafts customizados, permitindo desinstalar o mod com risco ZERO de corrupção.
/// - Sempre gera backup JSON automático em &lt;mod&gt;/backups/ antes de modificar qualquer perfil.
/// </summary>
[Injectable(TypePriority = OnLoadOrder.PostSptModLoader + 5)]
public sealed class ProfileMigrationAndCleanupMod(
    SaveServer saveServer,
    MailSendService mailSendService,
    ModHelper modHelper,
    JsonUtil jsonUtil,
    ISptLogger<ProfileMigrationAndCleanupMod> logger) : IOnLoad
{
    private static readonly MongoId BloodBagId = new(MedicalContainersAndBloodBagMod.BloodBagTpl);
    private static readonly MongoId BloodBagCraftMongoId = new(MedicalContainersAndBloodBagMod.BloodBagCraftId);

    private static readonly HashSet<string> AllyTourniquetSlotIds = new(StringComparer.OrdinalIgnoreCase)
    {
        "tq_ally_1", "tq_ally_2", "tq_ally_3", "tq_ally_4"
    };

    public async Task OnLoad()
    {
        var modPath = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
        var cfg = MedicalContainersAndBloodBagMod.LoadOrCreateConfigStatic(modPath);
        if (!cfg.Enabled && !cfg.UninstallCleanup)
        {
            return;
        }

        var profiles = saveServer.GetProfiles();
        if (profiles == null || profiles.Count == 0)
        {
            return;
        }

        if (cfg.UninstallCleanup)
        {
            await RunUninstallCleanupAsync(modPath, profiles);
            return;
        }

        if (cfg.ConvertExistingMedkitsOnStartup && cfg.EnableMedkitContainers)
        {
            await RunConvertExistingMedkitsAsync(modPath, profiles);
        }

        if (cfg.EnableMedkitContainers)
        {
            await RescueInvalidContainerSlotItemsAsync(modPath, profiles);
            if (cfg.BlockMedkitContainersInSecureContainer)
            {
                await RescueMedkitBagsFromSecureContainersAsync(modPath, profiles);
            }
        }
    }

    /// <summary>
    /// Se BlockMedkitContainersInSecureContainer = true e algum jogador já tiver guardado uma bolsa médica
    /// dentro do Container Seguro (slot SecuredContainer), extrai a bolsa (com seus itens internos intactos)
    /// e envia pelo correio do sistema para evitar bloqueio/erro de inventário.
    /// </summary>
    private async Task RescueMedkitBagsFromSecureContainersAsync(string modPath, Dictionary<MongoId, SptProfile> profiles)
    {
        string? backupDir = null;
        int profilesFixed = 0;
        int bagsRescued = 0;

        foreach (var (sessionId, profile) in profiles)
        {
            if (profile == null) continue;
            var pmcItems = profile.CharacterData?.PmcData?.Inventory?.Items;
            var bagRoots = FindMedkitBagsInsideSecureContainer(pmcItems);
            if (bagRoots.Count == 0) continue;

            backupDir ??= CreateBackupFolder(modPath, "secure_rescue");
            WriteProfileBackup(backupDir, sessionId, profile);

            var rescued = new List<Item>();
            ExtractRootsForMail(pmcItems, bagRoots, rescued);

            if (rescued.Count > 0)
            {
                try
                {
                    mailSendService.SendSystemMessageToPlayer(
                        sessionId,
                        "TRL-ICM: Bolsas médicas não podem mais ficar no Container Seguro. Sua(s) bolsa(s) e respectivos conteúdos foram devolvidos pelo correio.",
                        rescued,
                        maxStorageTimeSeconds: 604800);
                }
                catch (Exception ex)
                {
                    logger.Error($"[TRL-ICM-Server] Falha ao enviar correio de resgate do container seguro para {sessionId}: {ex.Message}");
                }

                await saveServer.SaveProfileAsync(sessionId);
                profilesFixed++;
                bagsRescued += bagRoots.Count;
            }
        }

        if (profilesFixed > 0)
        {
            logger.Success($"[TRL-ICM-Server] Container Seguro: {bagsRescued} bolsa(s) médica(s) devolvida(s) por correio em {profilesFixed} perfil(is). Backup: {backupDir}");
        }
    }

    private static HashSet<string> FindMedkitBagsInsideSecureContainer(List<Item>? items)
    {
        var roots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (items == null || items.Count == 0) return roots;

        var secureIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var it in items)
        {
            if (it != null && string.Equals(it.SlotId, "SecuredContainer", StringComparison.OrdinalIgnoreCase))
            {
                secureIds.Add(it.Id.ToString());
            }
        }
        if (secureIds.Count == 0) return roots;

        // Inclui qualquer sub-container dentro do SecuredContainer
        var allInsideSecure = CollectDescendants(items, secureIds);

        foreach (var it in items)
        {
            if (it == null) continue;
            if (!MedicalContainersAndBloodBagMod.ContainerToVanillaMap.ContainsKey(it.Template.ToString())) continue;
            if (it.ParentId != null && allInsideSecure.Contains(it.ParentId))
            {
                roots.Add(it.Id.ToString());
            }
        }

        return roots;
    }

    /// <summary>
    /// Proteção pós-reestruturação de sub-grids (ex.: IFAK 4->3 slots, AFAK 6->5 slots):
    /// se algum jogador já tinha item guardado em um comp_N que deixou de existir,
    /// extrai com segurança e envia pelo correio do sistema para evitar erro de inventário.
    /// </summary>
    private async Task RescueInvalidContainerSlotItemsAsync(string modPath, Dictionary<MongoId, SptProfile> profiles)
    {
        string? backupDir = null;
        int profilesFixed = 0;
        int totalRescued = 0;

        foreach (var (sessionId, profile) in profiles)
        {
            if (profile == null) continue;
            var orphanedIds = FindInvalidContainerSlotItemRoots(profile.CharacterData?.PmcData?.Inventory?.Items);
            var scavOrphaned = FindInvalidContainerSlotItemRoots(profile.CharacterData?.ScavData?.Inventory?.Items);
            if (orphanedIds.Count == 0 && scavOrphaned.Count == 0) continue;

            backupDir ??= CreateBackupFolder(modPath, "grid_rescue");
            WriteProfileBackup(backupDir, sessionId, profile);

            var rescued = new List<Item>();
            ExtractRootsForMail(profile.CharacterData?.PmcData?.Inventory?.Items, orphanedIds, rescued);
            ExtractRootsForMail(profile.CharacterData?.ScavData?.Inventory?.Items, scavOrphaned, rescued);

            if (rescued.Count > 0)
            {
                try
                {
                    mailSendService.SendSystemMessageToPlayer(
                        sessionId,
                        "TRL-ICM: Alguns itens das suas bolsas IFAK/AFAK foram devolvidos pelo correio após a reorganização dos compartimentos internos.",
                        rescued,
                        maxStorageTimeSeconds: 604800);
                }
                catch (Exception ex)
                {
                    logger.Error($"[TRL-ICM-Server] Falha ao enviar correio de resgate de slot para {sessionId}: {ex.Message}");
                }

                await saveServer.SaveProfileAsync(sessionId);
                profilesFixed++;
                totalRescued += rescued.Count;
            }
        }

        if (profilesFixed > 0)
        {
            logger.Success($"[TRL-ICM-Server] Resgate de sub-grids: {totalRescued} item(ns) devolvidos por correio em {profilesFixed} perfil(is). Backup: {backupDir}");
        }
    }

    private static HashSet<string> FindInvalidContainerSlotItemRoots(List<Item>? items)
    {
        var roots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (items == null || items.Count == 0) return roots;

        var bagMaxSlots = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var it in items)
        {
            if (it != null && MedicalContainersAndBloodBagMod.ContainerValidSlotCounts.TryGetValue(it.Template.ToString(), out int maxSlots))
            {
                bagMaxSlots[it.Id.ToString()] = maxSlots;
            }
        }

        if (bagMaxSlots.Count == 0) return roots;

        foreach (var it in items)
        {
            if (it == null || it.ParentId == null || it.SlotId == null) continue;
            if (!bagMaxSlots.TryGetValue(it.ParentId, out int maxSlots)) continue;

            if (it.SlotId.StartsWith("comp_", StringComparison.OrdinalIgnoreCase)
                && int.TryParse(it.SlotId.Substring(5), out int slotIdx)
                && slotIdx > maxSlots)
            {
                roots.Add(it.Id.ToString());
            }
        }

        return roots;
    }

    private static void ExtractRootsForMail(List<Item>? items, HashSet<string> rootIds, List<Item> rescued)
    {
        if (items == null || rootIds.Count == 0) return;

        var allIds = CollectDescendants(items, rootIds);
        foreach (var it in items)
        {
            if (it == null || !allIds.Contains(it.Id.ToString())) continue;
            if (rootIds.Contains(it.Id.ToString()))
            {
                it.ParentId = null;
                it.SlotId = null;
                it.Location = null;
            }
            rescued.Add(it);
        }

        items.RemoveAll(it => it != null && allIds.Contains(it.Id.ToString()));
    }

    // =========================================================================
    // MODO A — CONVERSÃO IMEDIATA DE MEDKITS VANILLA -> BOLSAS MÉDICAS
    // =========================================================================

    private async Task RunConvertExistingMedkitsAsync(string modPath, Dictionary<MongoId, SptProfile> profiles)
    {
        string? backupDir = null;
        int profilesUpdated = 0;
        int totalConverted = 0;

        foreach (var (sessionId, profile) in profiles)
        {
            if (profile == null) continue;
            if (!ProfileHasVanillaMedkitsToConvert(profile)) continue;

            backupDir ??= CreateBackupFolder(modPath, "convert");
            WriteProfileBackup(backupDir, sessionId, profile);

            int converted = 0;
            converted += ConvertInventoryMedkits(profile.CharacterData?.PmcData?.Inventory?.Items);
            converted += ConvertInventoryMedkits(profile.CharacterData?.ScavData?.Inventory?.Items);

            if (profile.DialogueRecords != null)
            {
                foreach (var (_, dialogue) in profile.DialogueRecords)
                {
                    if (dialogue?.Messages == null) continue;
                    foreach (var msg in dialogue.Messages)
                    {
                        converted += ConvertInventoryMedkits(msg?.Items?.Data);
                    }
                }
            }

            if (profile.InsuranceList != null)
            {
                foreach (var ins in profile.InsuranceList)
                {
                    converted += ConvertInventoryMedkits(ins?.Items);
                }
            }

            if (profile.UserBuildData?.EquipmentBuilds != null)
            {
                foreach (var build in profile.UserBuildData.EquipmentBuilds)
                {
                    converted += ConvertInventoryMedkits(build?.Items);
                }
            }

            if (converted > 0)
            {
                await saveServer.SaveProfileAsync(sessionId);
                profilesUpdated++;
                totalConverted += converted;
                string nick = profile.CharacterData?.PmcData?.Info?.Nickname ?? sessionId.ToString();
                logger.Info($"[TRL-ICM-Server] Perfil '{nick}' ({sessionId}): {converted} medkit(s) vanilla convertidos para bolsas médicas.");
            }
        }

        if (profilesUpdated > 0)
        {
            logger.Success($"[TRL-ICM-Server] Migração concluída: {totalConverted} medkit(s) convertidos em {profilesUpdated} perfil(is). Backup salvo em: {backupDir}");
        }
    }

    private static bool ProfileHasVanillaMedkitsToConvert(SptProfile profile)
    {
        if (ListHasVanillaMedkit(profile.CharacterData?.PmcData?.Inventory?.Items)) return true;
        if (ListHasVanillaMedkit(profile.CharacterData?.ScavData?.Inventory?.Items)) return true;

        if (profile.DialogueRecords != null)
        {
            foreach (var (_, dialogue) in profile.DialogueRecords)
            {
                if (dialogue?.Messages == null) continue;
                foreach (var msg in dialogue.Messages)
                {
                    if (ListHasVanillaMedkit(msg?.Items?.Data)) return true;
                }
            }
        }

        if (profile.InsuranceList != null)
        {
            foreach (var ins in profile.InsuranceList)
            {
                if (ListHasVanillaMedkit(ins?.Items)) return true;
            }
        }

        if (profile.UserBuildData?.EquipmentBuilds != null)
        {
            foreach (var build in profile.UserBuildData.EquipmentBuilds)
            {
                if (ListHasVanillaMedkit(build?.Items)) return true;
            }
        }

        return false;
    }

    private static bool ListHasVanillaMedkit(List<Item>? items)
    {
        if (items == null || items.Count == 0) return false;
        foreach (var item in items)
        {
            if (item != null && MedicalContainersAndBloodBagMod.VanillaToContainerMap.ContainsKey(item.Template.ToString()))
            {
                return true;
            }
        }
        return false;
    }

    private static int ConvertInventoryMedkits(List<Item>? items)
    {
        if (items == null || items.Count == 0) return 0;

        int count = 0;
        foreach (var item in items)
        {
            if (item == null) continue;
            if (!MedicalContainersAndBloodBagMod.VanillaToContainerMap.TryGetValue(item.Template.ToString(), out var containerTpl))
            {
                continue;
            }

            item.Template = new MongoId(containerTpl);
            if (item.Upd != null)
            {
                item.Upd.MedKit = null;
            }
            count++;
        }
        return count;
    }

    // =========================================================================
    // MODO B — DESINSTALAÇÃO SEGURA (UNINSTALL CLEANUP)
    // =========================================================================

    private async Task RunUninstallCleanupAsync(string modPath, Dictionary<MongoId, SptProfile> profiles)
    {
        logger.Warning("[TRL-ICM-Server] === MODO UNINSTALL CLEANUP ATIVADO === Preparando todos os perfis para remoção segura do mod...");

        string? backupDir = null;
        int profilesCleaned = 0;
        int totalBagsReverted = 0;
        int totalBloodBagsRemoved = 0;
        int totalItemsRescued = 0;

        foreach (var (sessionId, profile) in profiles)
        {
            if (profile == null) continue;
            if (!ProfileNeedsCleanup(profile)) continue;

            backupDir ??= CreateBackupFolder(modPath, "cleanup");
            WriteProfileBackup(backupDir, sessionId, profile);

            var rescuedForMail = new List<Item>();
            int bagsReverted = 0;
            int bloodBagsRemoved = 0;

            CleanCharacterData(profile.CharacterData?.PmcData, rescuedForMail, ref bagsReverted, ref bloodBagsRemoved);
            CleanCharacterData(profile.CharacterData?.ScavData, rescuedForMail, ref bagsReverted, ref bloodBagsRemoved);

            if (profile.DialogueRecords != null)
            {
                foreach (var (_, dialogue) in profile.DialogueRecords)
                {
                    if (dialogue?.Messages == null) continue;
                    foreach (var msg in dialogue.Messages)
                    {
                        CleanFlatItemList(msg?.Items?.Data, msg?.Items?.Stash?.ToString(), ref bagsReverted, ref bloodBagsRemoved);
                    }
                }
            }

            if (profile.InsuranceList != null)
            {
                foreach (var ins in profile.InsuranceList)
                {
                    CleanFlatItemList(ins?.Items, null, ref bagsReverted, ref bloodBagsRemoved);
                }
            }

            if (profile.BtrDeliveryList != null)
            {
                foreach (var btr in profile.BtrDeliveryList)
                {
                    CleanFlatItemList(btr?.Items, null, ref bagsReverted, ref bloodBagsRemoved);
                }
            }

            if (profile.UserBuildData?.EquipmentBuilds != null)
            {
                foreach (var build in profile.UserBuildData.EquipmentBuilds)
                {
                    CleanFlatItemList(build?.Items, build?.Root.ToString(), ref bagsReverted, ref bloodBagsRemoved);
                }
            }

            if (rescuedForMail.Count > 0)
            {
                try
                {
                    mailSendService.SendSystemMessageToPlayer(
                        sessionId,
                        "TRL-ICM Cleanup: Seus itens que estavam dentro das bolsas médicas e bolsos de torniquete foram resgatados com segurança antes da remoção do mod.",
                        rescuedForMail,
                        maxStorageTimeSeconds: 604800);
                }
                catch (Exception ex)
                {
                    logger.Error($"[TRL-ICM-Server] Falha ao enviar correio de resgate para {sessionId}: {ex.Message}");
                }
            }

            await saveServer.SaveProfileAsync(sessionId);
            profilesCleaned++;
            totalBagsReverted += bagsReverted;
            totalBloodBagsRemoved += bloodBagsRemoved;
            totalItemsRescued += rescuedForMail.Count;

            string nick = profile.CharacterData?.PmcData?.Info?.Nickname ?? sessionId.ToString();
            logger.Info($"[TRL-ICM-Server] Cleanup '{nick}' ({sessionId}): {bagsReverted} bolsa(s) revertida(s), {bloodBagsRemoved} bolsa(s) de sangue removida(s), {rescuedForMail.Count} item(ns) resgatado(s) no correio.");
        }

        logger.Success("=========================================================================");
        logger.Success($"[TRL-ICM-Server] UNINSTALL CLEANUP CONCLUÍDO! Perfis limpos: {profilesCleaned} | Bolsas revertidas: {totalBagsReverted} | Bolsas de Sangue removidas: {totalBloodBagsRemoved} | Itens resgatados no correio: {totalItemsRescued}.");
        if (backupDir != null)
        {
            logger.Success($"[TRL-ICM-Server] Backup pré-cleanup salvo em: {backupDir}");
        }
        logger.Success("[TRL-ICM-Server] Você já pode desligar o servidor e remover o mod TRL-ImmersiveCombatMedicine com segurança!");
        logger.Success("=========================================================================");
    }

    private static bool ProfileNeedsCleanup(SptProfile profile)
    {
        if (CharacterNeedsCleanup(profile.CharacterData?.PmcData)) return true;
        if (CharacterNeedsCleanup(profile.CharacterData?.ScavData)) return true;

        if (profile.DialogueRecords != null)
        {
            foreach (var (_, dialogue) in profile.DialogueRecords)
            {
                if (dialogue?.Messages == null) continue;
                foreach (var msg in dialogue.Messages)
                {
                    if (ListHasCustomIcmItem(msg?.Items?.Data)) return true;
                }
            }
        }

        if (profile.InsuranceList != null)
        {
            foreach (var ins in profile.InsuranceList)
            {
                if (ListHasCustomIcmItem(ins?.Items)) return true;
            }
        }

        if (profile.BtrDeliveryList != null)
        {
            foreach (var btr in profile.BtrDeliveryList)
            {
                if (ListHasCustomIcmItem(btr?.Items)) return true;
            }
        }

        if (profile.UserBuildData?.EquipmentBuilds != null)
        {
            foreach (var build in profile.UserBuildData.EquipmentBuilds)
            {
                if (ListHasCustomIcmItem(build?.Items)) return true;
            }
        }

        return false;
    }

    private static bool CharacterNeedsCleanup(PmcData? data)
    {
        if (data == null) return false;
        if (ListHasCustomIcmItem(data.Inventory?.Items)) return true;

        if (data.Inventory?.Items != null)
        {
            foreach (var it in data.Inventory.Items)
            {
                if (it?.SlotId != null && AllyTourniquetSlotIds.Contains(it.SlotId))
                {
                    return true;
                }
            }
        }

        if (data.Hideout?.Production != null && data.Hideout.Production.ContainsKey(MedicalContainersAndBloodBagMod.BloodBagCraftId))
        {
            return true;
        }

        if (data.Encyclopedia != null && HasAnyCustomKey(data.Encyclopedia.Keys)) return true;
        if (data.WishList != null && HasAnyCustomKey(data.WishList.Keys)) return true;

        return false;
    }

    private static bool HasAnyCustomKey(IEnumerable<MongoId> keys)
    {
        foreach (var k in keys)
        {
            string s = k.ToString();
            if (s.Equals(MedicalContainersAndBloodBagMod.BloodBagTpl, StringComparison.OrdinalIgnoreCase)
                || MedicalContainersAndBloodBagMod.ContainerToVanillaMap.ContainsKey(s))
            {
                return true;
            }
        }
        return false;
    }

    private static bool ListHasCustomIcmItem(List<Item>? items)
    {
        if (items == null || items.Count == 0) return false;
        foreach (var it in items)
        {
            if (it == null) continue;
            string tpl = it.Template.ToString();
            if (tpl.Equals(MedicalContainersAndBloodBagMod.BloodBagTpl, StringComparison.OrdinalIgnoreCase)
                || MedicalContainersAndBloodBagMod.ContainerToVanillaMap.ContainsKey(tpl))
            {
                return true;
            }
        }
        return false;
    }

    private static void CleanCharacterData(
        PmcData? data,
        List<Item> rescuedForMail,
        ref int bagsReverted,
        ref int bloodBagsRemoved)
    {
        if (data == null) return;

        var items = data.Inventory?.Items;
        var removedItemIds = new HashSet<MongoId>();

        if (items != null && items.Count > 0)
        {
            // 1. Identifica todas as bolsas médicas customizadas
            var bagIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var it in items)
            {
                if (it != null && MedicalContainersAndBloodBagMod.ContainerToVanillaMap.ContainsKey(it.Template.ToString()))
                {
                    bagIds.Add(it.Id.ToString());
                }
            }

            // 2. Identifica raízes a resgatar: filhos diretos das bolsas customizadas + itens nos bolsos tq_ally_1..4
            var rescueRootIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var it in items)
            {
                if (it == null) continue;
                bool isInsideCustomBag = it.ParentId != null && bagIds.Contains(it.ParentId);
                bool isInsideAllyTqPocket = it.SlotId != null && AllyTourniquetSlotIds.Contains(it.SlotId);
                if (isInsideCustomBag || isInsideAllyTqPocket)
                {
                    rescueRootIds.Add(it.Id.ToString());
                }
            }

            // 3. Coleta recursivamente todos os descendentes dessas raízes (preserva attachments/conteúdo)
            var allToExtractIds = CollectDescendants(items, rescueRootIds);

            // 4. Extrai para o correio (filtrando Bolsas de Sangue e bolsas customizadas)
            foreach (var it in items)
            {
                if (it == null || !allToExtractIds.Contains(it.Id.ToString())) continue;
                removedItemIds.Add(it.Id);

                if (it.Template == BloodBagId)
                {
                    bloodBagsRemoved++;
                    continue;
                }

                // Se algum item resgatado for raiz de resgate, limpa ParentId/SlotId/Location para o MailSendService
                if (rescueRootIds.Contains(it.Id.ToString()))
                {
                    it.ParentId = null;
                    it.SlotId = null;
                    it.Location = null;
                }

                // Se por acaso havia outra bolsa customizada dentro, reverte para vanilla
                if (MedicalContainersAndBloodBagMod.ContainerToVanillaMap.TryGetValue(it.Template.ToString(), out var nestedVanilla))
                {
                    RevertBagToVanilla(it, nestedVanilla);
                    bagsReverted++;
                }

                rescuedForMail.Add(it);
            }

            // 5. Remove Bolsas de Sangue restantes fora de bolsas
            foreach (var it in items)
            {
                if (it == null || removedItemIds.Contains(it.Id)) continue;
                if (it.Template == BloodBagId)
                {
                    removedItemIds.Add(it.Id);
                    bloodBagsRemoved++;
                }
            }

            // 6. Remove os itens extraídos/deletados do inventário
            if (removedItemIds.Count > 0)
            {
                items.RemoveAll(it => it != null && removedItemIds.Contains(it.Id));
            }

            // 7. Reverte as bolsas médicas que ficaram no inventário de volta para os medkits vanilla
            foreach (var it in items)
            {
                if (it == null) continue;
                if (MedicalContainersAndBloodBagMod.ContainerToVanillaMap.TryGetValue(it.Template.ToString(), out var vanillaTpl))
                {
                    RevertBagToVanilla(it, vanillaTpl);
                    bagsReverted++;
                }
            }
        }

        // 8. Limpa referências auxiliares no PMC/Scav (FastPanel, InsuredItems, Hideout craft, Encyclopedia, WishList)
        if (data.Inventory?.FastPanel != null && removedItemIds.Count > 0)
        {
            var keysToRemove = data.Inventory.FastPanel
                .Where(kv => removedItemIds.Contains(kv.Value))
                .Select(kv => kv.Key)
                .ToList();
            foreach (var k in keysToRemove)
            {
                data.Inventory.FastPanel.Remove(k);
            }
        }

        if (data.InsuredItems != null && removedItemIds.Count > 0)
        {
            data.InsuredItems.RemoveAll(ins => ins?.ItemId != null && removedItemIds.Contains(ins.ItemId.Value));
        }

        if (data.Hideout?.Production != null)
        {
            data.Hideout.Production.Remove(MedicalContainersAndBloodBagMod.BloodBagCraftId);
        }

        CleanCustomDictionaryKeys(data.Encyclopedia);
        CleanCustomDictionaryKeys(data.WishList);
    }

    private static void CleanFlatItemList(
        List<Item>? items,
        string? fallbackRootId,
        ref int bagsReverted,
        ref int bloodBagsRemoved)
    {
        if (items == null || items.Count == 0) return;

        var bagIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var it in items)
        {
            if (it != null && MedicalContainersAndBloodBagMod.ContainerToVanillaMap.ContainsKey(it.Template.ToString()))
            {
                bagIds.Add(it.Id.ToString());
            }
        }

        // Remove Bolsas de Sangue
        int removed = items.RemoveAll(it => it != null && it.Template == BloodBagId);
        bloodBagsRemoved += removed;

        // Reverte bolsas customizadas para vanilla e promove eventuais filhos para o root do anexo (ou remove se sem root)
        foreach (var it in items)
        {
            if (it == null) continue;
            if (MedicalContainersAndBloodBagMod.ContainerToVanillaMap.TryGetValue(it.Template.ToString(), out var vanillaTpl))
            {
                RevertBagToVanilla(it, vanillaTpl);
                bagsReverted++;
            }
            else if (it.ParentId != null && bagIds.Contains(it.ParentId))
            {
                it.ParentId = fallbackRootId;
                it.SlotId = fallbackRootId != null ? "main" : null;
                it.Location = null;
            }
        }
    }

    private static void RevertBagToVanilla(Item item, string vanillaTpl)
    {
        item.Template = new MongoId(vanillaTpl);
        item.Upd ??= new Upd();
        double maxHp = MedicalContainersAndBloodBagMod.VanillaDefaultMaxHp.TryGetValue(vanillaTpl, out var hp) ? hp : 400;
        item.Upd.MedKit = new UpdMedKit { HpResource = maxHp };
    }

    private static HashSet<string> CollectDescendants(List<Item> items, HashSet<string> roots)
    {
        var result = new HashSet<string>(roots, StringComparer.OrdinalIgnoreCase);
        bool added = true;
        while (added)
        {
            added = false;
            foreach (var it in items)
            {
                if (it == null || it.ParentId == null) continue;
                string idStr = it.Id.ToString();
                if (!result.Contains(idStr) && result.Contains(it.ParentId))
                {
                    result.Add(idStr);
                    added = true;
                }
            }
        }
        return result;
    }

    private static void CleanCustomDictionaryKeys<TVal>(Dictionary<MongoId, TVal>? dict)
    {
        if (dict == null || dict.Count == 0) return;
        dict.Remove(BloodBagId);
        foreach (var containerTpl in MedicalContainersAndBloodBagMod.ContainerToVanillaMap.Keys)
        {
            dict.Remove(new MongoId(containerTpl));
        }
    }

    // =========================================================================
    // BACKUP AUTOMÁTICO DE PERFIL
    // =========================================================================

    private static string CreateBackupFolder(string modPath, string modeTag)
    {
        string stamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        string dir = System.IO.Path.Combine(modPath, "backups", $"{stamp}_{modeTag}");
        Directory.CreateDirectory(dir);
        return dir;
    }

    private void WriteProfileBackup(string backupDir, MongoId sessionId, SptProfile profile)
    {
        try
        {
            string filePath = System.IO.Path.Combine(backupDir, $"{sessionId}.json");
            var json = jsonUtil.Serialize(profile, true);
            if (!string.IsNullOrEmpty(json))
            {
                File.WriteAllText(filePath, json);
            }
        }
        catch (Exception ex)
        {
            logger.Warning($"[TRL-ICM-Server] Aviso: não foi possível gravar backup do perfil {sessionId}: {ex.Message}");
        }
    }
}
