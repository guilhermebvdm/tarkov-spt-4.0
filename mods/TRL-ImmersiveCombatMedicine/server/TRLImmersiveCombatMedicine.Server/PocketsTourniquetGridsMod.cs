using System.Security.Cryptography;
using System.Text;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Services;

namespace TRLImmersiveCombatMedicine.Server;

/// <summary>
/// Item 037 — Injeta em memória 4 grids 1x1 exclusivos de torniquete (tq_ally_1..4) nos templates de Bolsos (Pockets).
/// - O cliente oculta os grids vazios (SetActive(false)) e bloqueia entrada manual, exibindo-os em uma linha abaixo
///   dos bolsos originais apenas quando ocupados por um torniquete aplicado por aliado (ou recuperado no Stash).
/// - Roda em PostSptModLoader + 1 para cobrir também templates de bolso eventualmente adicionados por outros mods.
/// </summary>
[Injectable(TypePriority = OnLoadOrder.PostSptModLoader + 1)]
public sealed class PocketsTourniquetGridsMod(
    DatabaseService databaseService,
    ISptLogger<PocketsTourniquetGridsMod> logger) : IOnLoad
{
    private const string DefaultGridProto = "55d329c24bdc2d892f8b4567";
    private static readonly MongoId CatTemplateId = new("60098af40accd37ef2175f27");
    private static readonly MongoId EsmarchTemplateId = new("5e831507ea0a7c419c2f9bd9");

    private static readonly string[] AllyGridNames =
    [
        "tq_ally_1",
        "tq_ally_2",
        "tq_ally_3",
        "tq_ally_4"
    ];

    public Task OnLoad()
    {
        var items = databaseService.GetItems();
        if (items is null || items.Count == 0)
        {
            logger.Warning("[TRL-ICM-Server] DatabaseService.GetItems() retornou vazio; nenhum template de Pockets modificado.");
            return Task.CompletedTask;
        }

        int patchedTemplates = 0;
        int addedGrids = 0;

        foreach (var (tplId, template) in items)
        {
            if (template is null || template.Parent != BaseClasses.POCKETS)
            {
                continue;
            }

            var props = template.Properties;
            if (props?.Grids is null)
            {
                continue;
            }

            var existingGrids = props.Grids.ToList();
            if (existingGrids.Count == 0)
            {
                continue;
            }

            string proto = existingGrids
                .Select(g => g.Prototype)
                .FirstOrDefault(p => !string.IsNullOrWhiteSpace(p)) ?? DefaultGridProto;

            bool modified = false;
            foreach (string gridName in AllyGridNames)
            {
                if (existingGrids.Any(g => string.Equals(g.Name, gridName, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                existingGrids.Add(new Grid
                {
                    Id = BuildDeterministicMongoId(tplId.ToString(), gridName),
                    Name = gridName,
                    Parent = tplId.ToString(),
                    Prototype = proto,
                    Properties = new GridProperties
                    {
                        CellsH = 1,
                        CellsV = 1,
                        MinCount = 0,
                        MaxCount = 0,
                        MaxWeight = 0,
                        IsSortingTable = false,
                        Filters =
                        [
                            new GridFilter
                            {
                                Filter = [CatTemplateId, EsmarchTemplateId],
                                ExcludedFilter = []
                            }
                        ]
                    }
                });

                addedGrids++;
                modified = true;
            }

            if (modified)
            {
                props.Grids = existingGrids;
                patchedTemplates++;
            }
        }

        logger.Info($"[TRL-ICM-Server] Item 037: injetados {addedGrids} grids ocultos de torniquete (tq_ally_1..4) em {patchedTemplates} template(s) de Pockets.");
        return Task.CompletedTask;
    }

    private static string BuildDeterministicMongoId(string templateId, string gridName)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes($"trl_icm_037:{templateId}:{gridName}"));
        return Convert.ToHexString(hash.AsSpan(0, 12)).ToLowerInvariant();
    }
}
