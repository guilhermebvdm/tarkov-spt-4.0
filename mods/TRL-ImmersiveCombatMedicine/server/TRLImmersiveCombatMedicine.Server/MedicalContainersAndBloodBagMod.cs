using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Hideout;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Enums.Hideout;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Services;
using SPTarkov.Server.Core.Services.Mod;

namespace TRLImmersiveCombatMedicine.Server;

public sealed class Item040Config
{
    public bool Enabled { get; set; } = true;
    public bool EnableBloodBag { get; set; } = true;
    public bool EnableMedkitContainers { get; set; } = true;
    public bool EnablePrepackedMedkitOffers { get; set; } = true;
    public bool BlockMedkitContainersInSecureContainer { get; set; } = true;
    public bool RemoveVanillaMedkitsFromTraders { get; set; } = true;
    public bool RemoveAi2FromTraders { get; set; } = false;

    /// <summary>
    /// Converte automaticamente medkits vanilla (IFAK, AFAK, CAR, Salewa, Grizzly) já existentes nos perfis
    /// para as bolsas médicas equivalentes na inicialização do servidor (cria backup automático antes).
    /// </summary>
    public bool ConvertExistingMedkitsOnStartup { get; set; } = true;

    /// <summary>
    /// MODO DE DESINSTALAÇÃO SEGURA:
    /// Quando true, reverte todas as bolsas médicas dos perfis para medkits vanilla, resgata os itens que estavam
    /// dentro das bolsas (e nos bolsos tq_ally_1..4) via correio do sistema, e remove a Bolsa de Sangue e crafts
    /// customizados. Após rodar uma vez e ver a mensagem de conclusão, desligue o servidor e remova o mod com segurança.
    /// </summary>
    public bool UninstallCleanup { get; set; } = false;

    public int BloodBagPriceRoubles { get; set; } = 24000;
    public int BloodBagMaxHp { get; set; } = 400;
    public int BloodBagHealRate { get; set; } = 85;

    /// <summary>
    /// Quantidade de usos dos kits cirúrgicos (CMS padrão vanilla = 5, Surv12 = 15).
    /// Defina 0 ou negativo para manter o valor original.
    /// </summary>
    public int CmsMaxUses { get; set; } = 10;
    public int Surv12MaxUses { get; set; } = 20;

    public int CarContainerPrice { get; set; } = 9500;
    public int IfakContainerPrice { get; set; } = 18000;
    public int SalewaContainerPrice { get; set; } = 22000;
    public int AfakContainerPrice { get; set; } = 32000;
    public int GrizzlyContainerPrice { get; set; } = 42000;
}

/// <summary>
/// Item 040 — Medkits como Containers Portáteis + Bolsa de Sangue (400 HP):
/// - Mantém os medkits originais vanilla 100% intactos na classe MedKitItemClass para IA dos bots e quests.
/// - Clona 5 novos SimpleContainers (IFAK, AFAK, CAR, Salewa, Grizzly) reutilizando os bundles 3D nativos,
///   com grids internos filtrados exclusivamente para itens médicos.
/// - Registra a Bolsa de Sangue (400 HP, exclusiva para restauração de HP) com bundle 3D próprio + craft Medstation Lv1.
/// - Opcionalmente remove os medkits originais de cura do comércio dos traders (config.json).
/// </summary>
[Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 5)]
public sealed class MedicalContainersAndBloodBagMod(
    CustomItemService customItemService,
    DatabaseService databaseService,
    ConfigServer configServer,
    ModHelper modHelper,
    ISptLogger<MedicalContainersAndBloodBagMod> logger) : IOnLoad
{
    public const string BloodBagTpl = "67b100d00000000000000001";
    private const string BloodBagAssortId = "67b100d00000000000000002";
    internal const string BloodBagCraftId = "67b100d00000000000000003";
    private const string BloodBagBundlePath = "trl_icm/blood_bag.bundle";

    private const string TherapistId = "54cb57776803fa99248b456e";
    private const string RoublesTpl = "5449016a4bdc2d6f028b456f";
    private const string SalineTpl = "59e3606886f77417674759a5";
    private const string BloodsetTpl = "5b4335ba86f7744d2837a264";
    private const string InjectorsCaseTpl = "619cbf7d23893217ec30b689";
    private const string DefaultGridProto = "55d329c24bdc2d892f8b4567";

    // Suprimentos médicos usados nas ofertas pré-equipadas na Therapist
    private const string AsepticBandageTpl = "544fb25a4bdc2dfb738b4567";
    private const string ArmyBandageTpl = "5751a25924597722c463c472";
    private const string EsmarchTpl = "5e831507ea0a7c419c2f9bd9";
    private const string CatTourniquetTpl = "60098af40accd37ef2175f27";
    private const string CalokBTpl = "5e8488fa988a8701445df1e4";
    private const string AluSplintTpl = "5af0454c86f7746bf20992e8";
    private const string PropitalTpl = "5c0e530286f7747fa1419862";

    // Templates vanilla originais (preservados intactos para IA dos bots e quests!)
    internal const string VanillaAi2Tpl = "5755356824597772cb798962";
    internal const string VanillaCarTpl = "590c661e86f7741e566b646a";
    internal const string VanillaSalewaTpl = "544fb45d4bdc2dee738b4568";
    internal const string VanillaIfakTpl = "590c678286f77426c9660122";
    internal const string VanillaAfakTpl = "60098ad7c2240c0fe85c570a";
    internal const string VanillaGrizzlyTpl = "590c657e86f77412b013051d";
    internal const string VanillaCmsTpl = "5d02778e86f774203e7dedbe";
    internal const string VanillaSurv12Tpl = "5d02797c86f774203f38e30a";

    internal const string ContainerIfakTpl = "67b100d00000000000000011";
    internal const string ContainerAfakTpl = "67b100d00000000000000012";
    internal const string ContainerCarTpl = "67b100d00000000000000013";
    internal const string ContainerSalewaTpl = "67b100d00000000000000014";
    internal const string ContainerGrizzlyTpl = "67b100d00000000000000015";

    internal static readonly IReadOnlyDictionary<string, string> VanillaToContainerMap =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [VanillaIfakTpl] = ContainerIfakTpl,
            [VanillaAfakTpl] = ContainerAfakTpl,
            [VanillaCarTpl] = ContainerCarTpl,
            [VanillaSalewaTpl] = ContainerSalewaTpl,
            [VanillaGrizzlyTpl] = ContainerGrizzlyTpl
        };

    internal static readonly IReadOnlyDictionary<string, string> ContainerToVanillaMap =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [ContainerIfakTpl] = VanillaIfakTpl,
            [ContainerAfakTpl] = VanillaAfakTpl,
            [ContainerCarTpl] = VanillaCarTpl,
            [ContainerSalewaTpl] = VanillaSalewaTpl,
            [ContainerGrizzlyTpl] = VanillaGrizzlyTpl
        };

    internal static readonly IReadOnlyDictionary<string, double> VanillaDefaultMaxHp =
        new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            [VanillaIfakTpl] = 300,
            [VanillaAfakTpl] = 400,
            [VanillaCarTpl] = 220,
            [VanillaSalewaTpl] = 400,
            [VanillaGrizzlyTpl] = 1800
        };

    internal static readonly IReadOnlyDictionary<string, int> ContainerValidSlotCounts =
        new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            [ContainerIfakTpl] = 3,
            [ContainerAfakTpl] = 5,
            [ContainerCarTpl] = 4,
            [ContainerSalewaTpl] = 5,
            [ContainerGrizzlyTpl] = 8
        };

    private sealed record SubGridDef(int CellsH, int CellsV);
    private sealed record PrepackedSlotItem(int CompIndex1Based, string TemplateId);

    private sealed record MedContainerSpec(
        string NewId,
        string AssortId,
        string PrepackedAssortId,
        string VanillaSourceTpl,
        string NameEn,
        string ShortEn,
        string DescEn,
        string NamePt,
        string ShortPt,
        string DescPt,
        int ExtW,
        int ExtH,
        SubGridDef[] SubGrids,
        PrepackedSlotItem[] PrepackedItems,
        int LoyaltyLevel,
        int PriceRoubles);

    public Task OnLoad()
    {
        var modPath = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
        var cfg = LoadOrCreateConfig(modPath);
        if (!cfg.Enabled)
        {
            logger.Info("[TRL-ICM-Server] Item 040 desativado via config.json (True Bypass).");
            return Task.CompletedTask;
        }

        var tables = databaseService.GetTables();
        var items = tables.Templates.Items;

        if (cfg.EnableBloodBag)
        {
            RegisterBloodBag(tables, items, cfg);
        }

        if (cfg.EnableMedkitContainers)
        {
            RegisterMedkitContainers(tables, items, cfg);
            PatchQuestsForMedicalContainers(tables);
            if (cfg.BlockMedkitContainersInSecureContainer)
            {
                BlockMedkitContainersInSecureContainers(items);
            }
        }

        if (cfg.RemoveVanillaMedkitsFromTraders)
        {
            RemoveVanillaMedkitsFromAllTraders(tables, cfg.RemoveAi2FromTraders);
        }

        ApplySurgeryKitMaxUses(items, cfg);

        return Task.CompletedTask;
    }

    private void ApplySurgeryKitMaxUses(Dictionary<MongoId, TemplateItem> items, Item040Config cfg)
    {
        if (cfg.CmsMaxUses > 0 && items.TryGetValue(new MongoId(VanillaCmsTpl), out var cms) && cms.Properties != null)
        {
            cms.Properties.MaxHpResource = cfg.CmsMaxUses;
        }

        if (cfg.Surv12MaxUses > 0 && items.TryGetValue(new MongoId(VanillaSurv12Tpl), out var surv12) && surv12.Properties != null)
        {
            surv12.Properties.MaxHpResource = cfg.Surv12MaxUses;
        }

        logger.Info($"[TRL-ICM-Server] Usos de kits cirúrgicos ajustados: CMS = {cfg.CmsMaxUses} usos, Surv12 = {cfg.Surv12MaxUses} usos.");
    }

    private void BlockMedkitContainersInSecureContainers(Dictionary<MongoId, TemplateItem> items)
    {
        var blockedIds = new[]
        {
            new MongoId(ContainerIfakTpl),
            new MongoId(ContainerAfakTpl),
            new MongoId(ContainerCarTpl),
            new MongoId(ContainerSalewaTpl),
            new MongoId(ContainerGrizzlyTpl)
        };

        int secureContainersPatched = 0;
        foreach (var (_, tpl) in items)
        {
            if (tpl == null || tpl.Parent != BaseClasses.MOB_CONTAINER) continue;
            var grids = tpl.Properties?.Grids;
            if (grids == null) continue;

            bool touched = false;
            foreach (var grid in grids)
            {
                if (grid?.Properties == null) continue;

                var filters = grid.Properties.Filters?.ToList() ?? [];
                if (filters.Count == 0)
                {
                    filters.Add(new GridFilter
                    {
                        Filter = [BaseClasses.ITEM],
                        ExcludedFilter = new HashSet<MongoId>(blockedIds)
                    });
                    grid.Properties.Filters = filters;
                    touched = true;
                }
                else
                {
                    foreach (var f in filters)
                    {
                        f.ExcludedFilter ??= [];
                        foreach (var id in blockedIds)
                        {
                            f.ExcludedFilter.Add(id);
                        }
                        touched = true;
                    }
                }
            }

            if (touched) secureContainersPatched++;
        }

        logger.Info($"[TRL-ICM-Server] Item 040: bolsas médicas bloqueadas em {secureContainersPatched} containers seguros (config: BlockMedkitContainersInSecureContainer=true).");
    }

    private void RegisterBloodBag(
        SPTarkov.Server.Core.Models.Spt.Server.DatabaseTables tables,
        Dictionary<MongoId, TemplateItem> items,
        Item040Config cfg)
    {
        if (!items.TryGetValue(new MongoId(VanillaSalewaTpl), out var salewa))
        {
            logger.Error("[TRL-ICM-Server] Template Salewa não encontrado para clonar Bolsa de Sangue.");
            return;
        }

        if (items.ContainsKey(new MongoId(BloodBagTpl)))
        {
            logger.Warning("[TRL-ICM-Server] Bolsa de Sangue (67b100d00000000000000001) já existe no DB (remova o antigo protótipo TRL-BloodBagTest do servidor). Atualizando propriedades...");
            if (items.TryGetValue(new MongoId(BloodBagTpl), out var existingBag) && existingBag.Properties != null)
            {
                existingBag.Properties.Width = 1;
                existingBag.Properties.Height = 2;
                existingBag.Properties.BackgroundColor = "red";
                existingBag.Properties.EffectsDamage = new Dictionary<DamageEffectType, EffectsDamageProperties>();
                existingBag.Properties.MaxHpResource = cfg.BloodBagMaxHp;
                existingBag.Properties.HpResourceRate = cfg.BloodBagHealRate;
                existingBag.Properties.Prefab = new Prefab { Path = BloodBagBundlePath, Rcid = "" };
                if (salewa.Properties?.UsePrefab != null)
                {
                    existingBag.Properties.UsePrefab = new Prefab
                    {
                        Path = salewa.Properties.UsePrefab.Path,
                        Rcid = salewa.Properties.UsePrefab.Rcid ?? ""
                    };
                }
            }
            return;
        }

        var hbParent = tables.Templates.Handbook.Items.FirstOrDefault(h => h.Id == salewa.Id)?.ParentId
            ?? "5b47574386f77428ca22b335";

        // Base Salewa (trava definitiva de seringa + fix 3P LODs aplicados no cliente — Item 043)
        var clone = new NewItemFromCloneDetails
        {
            ItemTplToClone = salewa.Id,
            NewId = BloodBagTpl,
            ParentId = salewa.Parent,
            HandbookParentId = hbParent,
            HandbookPriceRoubles = cfg.BloodBagPriceRoubles,
            FleaPriceRoubles = cfg.BloodBagPriceRoubles,
            Locales = new Dictionary<string, LocaleDetails>
            {
                ["en"] = new LocaleDetails
                {
                    Name = "Blood Transfusion Bag",
                    ShortName = "BloodBag",
                    Description = "Sterile packed blood bag (400 HP). Exclusively restores limb HP; does not stop bleeding or treat fractures."
                },
                ["po"] = new LocaleDetails
                {
                    Name = "Bolsa de Sangue",
                    ShortName = "Sangue",
                    Description = "Bolsa de sangue estéril para transfusão (400 HP). Exclusiva para restaurar HP dos membros — não estanca sangramentos nem trata fraturas."
                }
            },
            OverrideProperties = new TemplateItemProperties
            {
                Width = 1,
                Height = 2,
                BackgroundColor = "red",
                MaxHpResource = cfg.BloodBagMaxHp,
                HpResourceRate = cfg.BloodBagHealRate,
                EffectsDamage = new Dictionary<DamageEffectType, EffectsDamageProperties>(),
                Prefab = new Prefab
                {
                    Path = BloodBagBundlePath,
                    Rcid = ""
                }
            }
        };

        var res = customItemService.CreateItemFromClone(clone);
        if (res?.Success != true)
        {
            string errMsg = res?.Errors != null ? string.Join("; ", res.Errors) : "erro desconhecido";
            logger.Error($"[TRL-ICM-Server] Falha ao registrar Bolsa de Sangue: {errMsg}");
            return;
        }

        // Garantia pós-clone: assegura 1x2, EffectsDamage vazio (100% exclusivo para HP) e liberação no Flea
        if (items.TryGetValue(new MongoId(BloodBagTpl), out var created) && created.Properties != null)
        {
            created.Properties.Width = 1;
            created.Properties.Height = 2;
            created.Properties.BackgroundColor = "red";
            created.Properties.EffectsDamage = new Dictionary<DamageEffectType, EffectsDamageProperties>();
            created.Properties.MaxHpResource = cfg.BloodBagMaxHp;
            created.Properties.HpResourceRate = cfg.BloodBagHealRate;
            created.Properties.CanSellOnRagfair = true;
            created.Properties.CanRequireOnRagfair = true;
        }
        if (tables.Templates.Prices != null)
        {
            tables.Templates.Prices[new MongoId(BloodBagTpl)] = cfg.BloodBagPriceRoubles;
        }

        AddToTherapist(tables, BloodBagAssortId, BloodBagTpl, cfg.BloodBagPriceRoubles, loyaltyLevel: 1);
        AddBloodBagMedstationCraft(tables);
        logger.Success($"[TRL-ICM-Server] Bolsa de Sangue registrada na base Salewa ({cfg.BloodBagMaxHp} HP, 1x2, exclusivo HP, Therapist LL1 + Medstation Lv1).");
    }

    private void RegisterMedkitContainers(
        SPTarkov.Server.Core.Models.Spt.Server.DatabaseTables tables,
        Dictionary<MongoId, TemplateItem> items,
        Item040Config cfg)
    {
        if (!items.TryGetValue(new MongoId(InjectorsCaseTpl), out var baseCase))
        {
            logger.Error("[TRL-ICM-Server] Template base InjectorsCase não encontrado para clonar containers médicos.");
            return;
        }

        var hbParent = tables.Templates.Handbook.Items.FirstOrDefault(h => h.Id == baseCase.Id)?.ParentId
            ?? "5b5f6fa186f77409407a7eb7";

        var specs = new List<MedContainerSpec>
        {
            // Layouts proporcionais (blocos quadrados/retangulares no cliente via MedkitContainerLayoutPatches):
            // 1. IFAK (1x1 -> Quadrado 2x2: Col0=[1x2], Col1=[1x1, 1x1])
            new(ContainerIfakTpl, "67b100d00000000000000021", "67b100d00000000000000031", VanillaIfakTpl,
                "IFAK Medical Pouch", "IFAK Bag", "Compact tactical medical pouch for bandages, tourniquets, splints, injectors and blood bags.",
                "Bolsa Médica IFAK", "IFAK", "Bolsa médica tática compacta para bandagens, torniquetes, talas, injetores e bolsas de sangue.",
                1, 1,
                [new(1, 2), new(1, 1), new(1, 1)],
                [new(1, BloodBagTpl), new(2, ArmyBandageTpl), new(3, CatTourniquetTpl)],
                2, cfg.IfakContainerPrice),

            // 2. AFAK (1x1 -> Retângulo 3x2: Col0=[1x2], Col1=[1x1, 1x1], Col2=[1x1, 1x1])
            new(ContainerAfakTpl, "67b100d00000000000000022", "67b100d00000000000000032", VanillaAfakTpl,
                "AFAK Medical Pouch", "AFAK Bag", "Advanced tactical medical pouch for organizing field medical supplies.",
                "Bolsa Médica AFAK", "AFAK", "Bolsa médica tática avançada para organizar suprimentos médicos de combate.",
                1, 1,
                [new(1, 2), new(1, 1), new(1, 1), new(1, 1), new(1, 1)],
                [new(1, BloodBagTpl), new(2, ArmyBandageTpl), new(3, CatTourniquetTpl), new(4, CalokBTpl), new(5, AluSplintTpl)],
                3, cfg.AfakContainerPrice),

            // 3. CAR (1x2 -> Retângulo 3x2: Col0=[2x1, 2x1], Col1=[1x1, 1x1])
            new(ContainerCarTpl, "67b100d00000000000000023", "67b100d00000000000000033", VanillaCarTpl,
                "CAR First Aid Case", "CAR Bag", "Field first aid container for blood bags, CMS and small medical supplies.",
                "Estojo Médico CAR", "CAR", "Estojo portátil de primeiros socorros para bolsas de sangue, CMS e itens médicos pequenos.",
                1, 2,
                [new(2, 1), new(2, 1), new(1, 1), new(1, 1)],
                [new(1, BloodBagTpl), new(2, VanillaCmsTpl), new(3, AsepticBandageTpl), new(4, EsmarchTpl)],
                1, cfg.CarContainerPrice),

            // 4. Salewa (1x2 -> Retângulo 4x2: Col0=[1x2], Col1=[1x2], Col2=[1x2], Col3=[1x1, 1x1])
            new(ContainerSalewaTpl, "67b100d00000000000000024", "67b100d00000000000000034", VanillaSalewaTpl,
                "Salewa Medical Bag", "Salewa Bag", "Standard squad medical pouch with dedicated compartments for blood bags, tourniquets and bandages.",
                "Bolsa Médica Salewa", "Salewa", "Bolsa médica padrão de esquadrão com compartimentos dedicados para bolsas de sangue, torniquetes e bandagens.",
                1, 2,
                [new(1, 2), new(1, 2), new(1, 2), new(1, 1), new(1, 1)],
                [new(1, BloodBagTpl), new(2, BloodBagTpl), new(3, VanillaCmsTpl), new(4, ArmyBandageTpl), new(5, CatTourniquetTpl)],
                1, cfg.SalewaContainerPrice),

            // 5. Grizzly (2x2 -> Retângulo 4x3: Col0=[1x3], Col1=[1x2, 1x1], Col2=[1x2, 1x1], Col3=[1x1, 1x1, 1x1])
            new(ContainerGrizzlyTpl, "67b100d00000000000000025", "67b100d00000000000000035", VanillaGrizzlyTpl,
                "Grizzly Trauma Bag", "Grizzly Bag", "Combat medic trauma bag with space for Surv12, blood bags and full trauma gear.",
                "Bolsa de Trauma Grizzly", "Grizzly", "Bolsa de médico de combate com espaço para Surv12, bolsas de sangue e suprimentos completos de trauma.",
                2, 2,
                [new(1, 3), new(1, 2), new(1, 1), new(1, 2), new(1, 1), new(1, 1), new(1, 1), new(1, 1)],
                [
                    new(1, VanillaSurv12Tpl),
                    new(2, BloodBagTpl),
                    new(3, ArmyBandageTpl),
                    new(4, BloodBagTpl),
                    new(5, CatTourniquetTpl),
                    new(6, CalokBTpl),
                    new(7, AluSplintTpl),
                    new(8, PropitalTpl)
                ],
                3, cfg.GrizzlyContainerPrice)
        };

        int createdCount = 0;
        foreach (var spec in specs)
        {
            if (!items.TryGetValue(new MongoId(spec.VanillaSourceTpl), out var vanillaVisual) || vanillaVisual.Properties?.Prefab == null)
            {
                logger.Warning($"[TRL-ICM-Server] Prefab vanilla não encontrado para {spec.NameEn} ({spec.VanillaSourceTpl}).");
                continue;
            }

            var clone = new NewItemFromCloneDetails
            {
                ItemTplToClone = baseCase.Id,
                NewId = spec.NewId,
                ParentId = baseCase.Parent,
                HandbookParentId = hbParent,
                HandbookPriceRoubles = spec.PriceRoubles,
                FleaPriceRoubles = spec.PriceRoubles,
                Locales = new Dictionary<string, LocaleDetails>
                {
                    ["en"] = new LocaleDetails { Name = spec.NameEn, ShortName = spec.ShortEn, Description = spec.DescEn },
                    ["po"] = new LocaleDetails { Name = spec.NamePt, ShortName = spec.ShortPt, Description = spec.DescPt }
                },
                OverrideProperties = new TemplateItemProperties
                {
                    Width = spec.ExtW,
                    Height = spec.ExtH,
                    Weight = vanillaVisual.Properties.Weight ?? 0.35f,
                    BackgroundColor = vanillaVisual.Properties.BackgroundColor ?? "red",
                    DiscardLimit = -1, // PA-040-02: permite dropar a bolsa para aliados em COOP sem destruição
                    Prefab = new Prefab
                    {
                        Path = vanillaVisual.Properties.Prefab.Path,
                        Rcid = vanillaVisual.Properties.Prefab.Rcid ?? ""
                    }
                }
            };

            var res = customItemService.CreateItemFromClone(clone);
            if (res?.Success != true)
            {
                string errMsg = res?.Errors != null ? string.Join("; ", res.Errors) : "erro desconhecido";
                logger.Error($"[TRL-ICM-Server] Falha ao criar container {spec.NameEn}: {errMsg}");
                continue;
            }

            if (items.TryGetValue(new MongoId(spec.NewId), out var createdItem) && createdItem.Properties != null)
            {
                createdItem.Properties.DiscardLimit = -1;
                createdItem.Properties.CanSellOnRagfair = true;
                createdItem.Properties.CanRequireOnRagfair = true;
                var builtGrids = new List<Grid>(spec.SubGrids.Length);
                for (int gi = 0; gi < spec.SubGrids.Length; gi++)
                {
                    var sg = spec.SubGrids[gi];
                    string gName = $"comp_{gi + 1}";
                    builtGrids.Add(new Grid
                    {
                        Id = BuildDeterministicMongoId(spec.NewId, gName),
                        Name = gName,
                        Parent = spec.NewId,
                        Prototype = DefaultGridProto,
                        Properties = new GridProperties
                        {
                            CellsH = sg.CellsH,
                            CellsV = sg.CellsV,
                            MinCount = 0,
                            MaxCount = 0,
                            MaxWeight = 0,
                            IsSortingTable = false,
                            Filters =
                            [
                                new GridFilter
                                {
                                    Filter = [BaseClasses.MEDS],
                                    ExcludedFilter = [BaseClasses.SIMPLE_CONTAINER]
                                }
                            ]
                        }
                    });
                }
                createdItem.Properties.Grids = builtGrids;
            }

            if (tables.Templates.Prices != null)
            {
                tables.Templates.Prices[new MongoId(spec.NewId)] = spec.PriceRoubles;
            }

            AddToTherapist(tables, spec.AssortId, spec.NewId, spec.PriceRoubles, spec.LoyaltyLevel);
            if (cfg.EnablePrepackedMedkitOffers && spec.PrepackedItems.Length > 0)
            {
                AddPrepackedToTherapist(tables, items, spec, cfg);
            }
            createdCount++;
        }

        logger.Success($"[TRL-ICM-Server] {createdCount} containers médicos proporcionais (IFAK/AFAK/CAR/Salewa/Grizzly) registrados na Therapist (ofertas vazias + pré-equipadas={cfg.EnablePrepackedMedkitOffers}).");
    }

    /// <summary>
    /// PA-040-01 (Dual Target em Quests): adiciona os IDs dos 5 containers médicos na lista Target de toda
    /// condição FindItem / HandoverItem que peça o medkit vanilla correspondente (ex.: Shortage da Therapist).
    /// Assim a quest aceita TANTO o original quanto o container do jogador!
    /// </summary>
    private void PatchQuestsForMedicalContainers(SPTarkov.Server.Core.Models.Spt.Server.DatabaseTables tables)
    {
        var quests = tables.Templates?.Quests;
        if (quests == null || quests.Count == 0) return;

        var vanillaToContainer = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [VanillaIfakTpl] = "67b100d00000000000000011",
            [VanillaAfakTpl] = "67b100d00000000000000012",
            [VanillaCarTpl] = "67b100d00000000000000013",
            [VanillaSalewaTpl] = "67b100d00000000000000014",
            [VanillaGrizzlyTpl] = "67b100d00000000000000015"
        };

        int patchedConditions = 0;
        foreach (var (_, quest) in quests)
        {
            var condGroups = new[]
            {
                quest?.Conditions?.AvailableForFinish,
                quest?.Conditions?.AvailableForStart
            };

            foreach (var group in condGroups)
            {
                if (group == null) continue;
                foreach (var cond in group)
                {
                    if (cond?.Target?.List == null || cond.Target.List.Count == 0) continue;
                    if (cond.ConditionType != "FindItem" && cond.ConditionType != "HandoverItem") continue;

                    var toAdd = new List<string>();
                    foreach (var targetTpl in cond.Target.List)
                    {
                        if (vanillaToContainer.TryGetValue(targetTpl, out var containerTpl)
                            && !cond.Target.List.Contains(containerTpl)
                            && !toAdd.Contains(containerTpl))
                        {
                            toAdd.Add(containerTpl);
                        }
                    }

                    if (toAdd.Count > 0)
                    {
                        cond.Target.List.AddRange(toAdd);
                        patchedConditions++;
                    }
                }
            }
        }

        logger.Info($"[TRL-ICM-Server] Item 040: {patchedConditions} condições de quests atualizadas para aceitar também os Medkits-Container.");
    }

    private void RemoveVanillaMedkitsFromAllTraders(SPTarkov.Server.Core.Models.Spt.Server.DatabaseTables tables, bool includeAi2)
    {
        var toRemove = new HashSet<MongoId>
        {
            new(VanillaCarTpl),
            new(VanillaSalewaTpl),
            new(VanillaIfakTpl),
            new(VanillaAfakTpl),
            new(VanillaGrizzlyTpl)
        };
        if (includeAi2) toRemove.Add(new MongoId(VanillaAi2Tpl));

        int removedAssorts = 0;
        foreach (var (_, trader) in tables.Traders)
        {
            var assort = trader?.Assort;
            if (assort?.Items == null) continue;

            var victimIds = assort.Items
                .Where(it => toRemove.Contains(it.Template))
                .Select(it => it.Id)
                .ToList();

            if (victimIds.Count == 0) continue;

            var victimSet = new HashSet<MongoId>(victimIds);
            assort.Items.RemoveAll(it => victimSet.Contains(it.Id));
            foreach (var id in victimIds)
            {
                assort.BarterScheme?.Remove(id);
                assort.LoyalLevelItems?.Remove(id);
                removedAssorts++;
            }
        }

        logger.Info($"[TRL-ICM-Server] Item 040: {removedAssorts} ofertas comerciais de medkits vanilla removidas dos traders (templates preservados intactos para IA dos bots e quests).");

        // Bloqueia os medkits originais de cura no Flea Market (Ragfair):
        // - Ao pesquisar "Salewa", "IFAK", "AFAK", "CAR" ou "Grizzly" no Flea, aparecerão APENAS as nossas bolsas médicas!
        int fleaBlocked = 0;
        foreach (var tplId in toRemove)
        {
            if (tables.Templates.Items.TryGetValue(tplId, out var origItem) && origItem?.Properties != null)
            {
                origItem.Properties.CanSellOnRagfair = false;
                origItem.Properties.CanRequireOnRagfair = false;
                fleaBlocked++;
            }
        }

        try
        {
            var ragfairCfg = configServer.GetConfig<RagfairConfig>();
            if (ragfairCfg?.Dynamic?.Blacklist?.Custom != null)
            {
                foreach (var tplId in toRemove)
                {
                    ragfairCfg.Dynamic.Blacklist.Custom.Add(tplId);
                }
            }
        }
        catch (Exception ex)
        {
            logger.Warning($"[TRL-ICM-Server] Aviso ao adicionar medkits vanilla na blacklist do RagfairConfig: {ex.Message}");
        }

        // Bloqueia também na blacklist dinâmica do Fence (impede Fence de gerar medkits originais de cura)
        try
        {
            var traderCfg = configServer.GetConfig<TraderConfig>();
            if (traderCfg?.Fence?.Blacklist != null)
            {
                foreach (var tplId in toRemove)
                {
                    traderCfg.Fence.Blacklist.Add(tplId.ToString());
                }
            }
        }
        catch (Exception ex)
        {
            logger.Warning($"[TRL-ICM-Server] Aviso ao adicionar medkits vanilla na blacklist do Fence: {ex.Message}");
        }

        logger.Info($"[TRL-ICM-Server] Item 040: {fleaBlocked} medkits vanilla bloqueados no Flea Market e no Fence (somente as bolsas médicas customizadas + Bolsa de Sangue ficam disponíveis).");
    }

    private void AddToTherapist(
        SPTarkov.Server.Core.Models.Spt.Server.DatabaseTables tables,
        string assortId,
        string templateId,
        int price,
        int loyaltyLevel)
    {
        if (!tables.Traders.TryGetValue(new MongoId(TherapistId), out var therapist) || therapist.Assort == null)
        {
            logger.Warning("[TRL-ICM-Server] Assort da Therapist indisponível.");
            return;
        }

        var assortKey = new MongoId(assortId);
        therapist.Assort.Items.Add(new Item
        {
            Id = assortKey,
            Template = new MongoId(templateId),
            ParentId = "hideout",
            SlotId = "hideout",
            Upd = new Upd
            {
                UnlimitedCount = true,
                StackObjectsCount = 999999
            }
        });

        therapist.Assort.BarterScheme[assortKey] =
        [
            [
                new BarterScheme
                {
                    Count = price,
                    Template = new MongoId(RoublesTpl)
                }
            ]
        ];

        therapist.Assort.LoyalLevelItems[assortKey] = loyaltyLevel;
    }

    private void AddPrepackedToTherapist(
        SPTarkov.Server.Core.Models.Spt.Server.DatabaseTables tables,
        Dictionary<MongoId, TemplateItem> items,
        MedContainerSpec spec,
        Item040Config cfg)
    {
        if (!tables.Traders.TryGetValue(new MongoId(TherapistId), out var therapist) || therapist.Assort == null)
        {
            return;
        }

        var rootKey = new MongoId(spec.PrepackedAssortId);
        therapist.Assort.Items.Add(new Item
        {
            Id = rootKey,
            Template = new MongoId(spec.NewId),
            ParentId = "hideout",
            SlotId = "hideout",
            Upd = new Upd
            {
                UnlimitedCount = true,
                StackObjectsCount = 999999
            }
        });

        double totalPrice = spec.PriceRoubles;

        foreach (var entry in spec.PrepackedItems)
        {
            int idx0 = entry.CompIndex1Based - 1;
            if (idx0 < 0 || idx0 >= spec.SubGrids.Length) continue;
            if (!items.TryGetValue(new MongoId(entry.TemplateId), out var childTpl) || childTpl?.Properties == null) continue;

            var gridDef = spec.SubGrids[idx0];
            int itemW = childTpl.Properties.Width ?? 1;
            int itemH = childTpl.Properties.Height ?? 1;

            // Determina rotação automaticamente comparando WxH do item com CellsH x CellsV do sub-grid
            var rotation = (itemW <= gridDef.CellsH && itemH <= gridDef.CellsV)
                ? ItemRotation.Horizontal
                : ItemRotation.Vertical;

            string childId = BuildDeterministicMongoId(spec.PrepackedAssortId, $"comp_{entry.CompIndex1Based}");
            therapist.Assort.Items.Add(new Item
            {
                Id = new MongoId(childId),
                Template = new MongoId(entry.TemplateId),
                ParentId = spec.PrepackedAssortId,
                SlotId = $"comp_{entry.CompIndex1Based}",
                Location = new ItemLocation
                {
                    X = 0,
                    Y = 0,
                    R = rotation,
                    IsSearched = true
                }
            });

            totalPrice += ResolveItemPriceRoubles(tables, entry.TemplateId, cfg);
        }

        // Arredonda para centena limpa
        int finalPrice = (int)(Math.Ceiling(totalPrice / 100.0) * 100);

        therapist.Assort.BarterScheme[rootKey] =
        [
            [
                new BarterScheme
                {
                    Count = finalPrice,
                    Template = new MongoId(RoublesTpl)
                }
            ]
        ];

        therapist.Assort.LoyalLevelItems[rootKey] = spec.LoyaltyLevel;
    }

    private static double ResolveItemPriceRoubles(
        SPTarkov.Server.Core.Models.Spt.Server.DatabaseTables tables,
        string templateId,
        Item040Config cfg)
    {
        if (string.Equals(templateId, BloodBagTpl, StringComparison.OrdinalIgnoreCase))
            return cfg.BloodBagPriceRoubles;

        var mongoId = new MongoId(templateId);
        var hb = tables.Templates?.Handbook?.Items?.FirstOrDefault(h => h.Id == mongoId);
        if (hb?.Price != null && hb.Price.Value > 0)
            return hb.Price.Value;

        if (tables.Templates?.Prices != null && tables.Templates.Prices.TryGetValue(mongoId, out var fleaPrice) && fleaPrice > 0)
            return fleaPrice;

        return 5000;
    }

    private void AddBloodBagMedstationCraft(SPTarkov.Server.Core.Models.Spt.Server.DatabaseTables tables)
    {
        var recipes = tables.Hideout?.Production?.Recipes;
        if (recipes == null) return;

        var craftId = new MongoId(BloodBagCraftId);
        if (recipes.Any(r => r.Id == craftId)) return;

        recipes.Add(new HideoutProduction
        {
            Id = craftId,
            AreaType = (HideoutAreas)7,
            ProductionTime = 60.0,
            EndProduct = new MongoId(BloodBagTpl),
            Count = 1,
            Locked = false,
            Continuous = false,
            NeedFuelForAllProductionTime = false,
            IsEncoded = false,
            ProductionLimitCount = 0,
            Requirements =
            [
                new Requirement { AreaType = 7, RequiredLevel = 1, Type = "Area" },
                new Requirement { TemplateId = new MongoId(SalineTpl), Count = 1, IsFunctional = false, IsEncoded = false, Type = "Item" },
                new Requirement { TemplateId = new MongoId(BloodsetTpl), Count = 1, IsFunctional = false, IsEncoded = false, Type = "Item" }
            ]
        });
    }

    internal static Item040Config LoadOrCreateConfigStatic(string modPath, ISptLogger<MedicalContainersAndBloodBagMod>? log = null)
    {
        var cfgPath = System.IO.Path.Combine(modPath, "config.json");
        try
        {
            if (File.Exists(cfgPath))
            {
                var raw = File.ReadAllText(cfgPath);
                var loaded = JsonSerializer.Deserialize<Item040Config>(raw);
                if (loaded != null)
                {
                    // Se o config.json antigo não tinha as novas propriedades, regrava mantendo os valores existentes
                    if (!raw.Contains("ConvertExistingMedkitsOnStartup", StringComparison.Ordinal)
                        || !raw.Contains("UninstallCleanup", StringComparison.Ordinal)
                        || !raw.Contains("CmsMaxUses", StringComparison.Ordinal)
                        || !raw.Contains("Surv12MaxUses", StringComparison.Ordinal)
                        || !raw.Contains("EnablePrepackedMedkitOffers", StringComparison.Ordinal)
                        || !raw.Contains("BlockMedkitContainersInSecureContainer", StringComparison.Ordinal))
                    {
                        var upgraded = JsonSerializer.Serialize(loaded, new JsonSerializerOptions { WriteIndented = true });
                        File.WriteAllText(cfgPath, upgraded);
                    }
                    return loaded;
                }
            }
            else
            {
                var def = new Item040Config();
                var json = JsonSerializer.Serialize(def, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(cfgPath, json);
                return def;
            }
        }
        catch (Exception ex)
        {
            log?.Warning($"[TRL-ICM-Server] Erro ao ler/criar config.json (usando padrão): {ex.Message}");
        }
        return new Item040Config();
    }

    private Item040Config LoadOrCreateConfig(string modPath) => LoadOrCreateConfigStatic(modPath, logger);

    private static string BuildDeterministicMongoId(string seedA, string seedB)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes($"trl_icm_040:{seedA}:{seedB}"));
        var sb = new StringBuilder(24);
        for (int i = 0; i < 12; i++) sb.Append(hash[i].ToString("x2"));
        return sb.ToString();
    }
}
