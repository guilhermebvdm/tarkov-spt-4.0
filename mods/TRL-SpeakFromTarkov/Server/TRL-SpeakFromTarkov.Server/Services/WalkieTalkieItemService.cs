using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Services;
using SPTarkov.Server.Core.Services.Mod;

namespace TRL_SpeakFromTarkov.Server.Services
{
    /// <summary>
    /// Registra o item customizado R-12 Rugged Field Radio (Walkie-Talkie) no SPT 4.0,
    /// vinculando o AssetBundle 3D, habilitando nos Special Slots e disponibilizando no Mechanic LL1.
    /// </summary>
    [Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 5)]
    public sealed class WalkieTalkieItemService(
        CustomItemService customItemService,
        DatabaseService databaseService,
        ISptLogger<WalkieTalkieItemService> logger) : IOnLoad
    {
        public const string WalkieTalkieTplId = "69a1f0000000000000000012";
        private const string AssortItemId = "69a1f0000000000000000013";
        private const string CloneSourceTpl = "5ac78a9b86f7741cca0bbd8d"; // Signal Jammer (SpecItem 1x2)
        private const string MechanicId = "5a7c2eca46aef81a7ca2145d";
        private const string RoublesTpl = "5449016a4bdc2d6f028b456f";
        private const string BundlePath = "item_r12_walkie_talkie.bundle";
        private const int DefaultPriceRoubles = 15000;

        public Task OnLoad()
        {
            var tables = databaseService.GetTables();
            var items = tables.Templates.Items;

            var sourceId = new MongoId(CloneSourceTpl);
            if (!items.TryGetValue(sourceId, out var source))
            {
                logger.Error($"[TRL-SpeakFromTarkov] Template base '{CloneSourceTpl}' não encontrado para clonar o R-12 Walkie-Talkie.");
                return Task.CompletedTask;
            }

            var handbookItem = tables.Templates.Handbook.Items.FirstOrDefault(h => h.Id == source.Id);
            var handbookParent = handbookItem?.ParentId ?? "5b47574386f77428ca22b335";

            var cloneDetails = new NewItemFromCloneDetails
            {
                ItemTplToClone = source.Id,
                NewId = WalkieTalkieTplId,
                ParentId = source.Parent,
                HandbookParentId = handbookParent,
                HandbookPriceRoubles = DefaultPriceRoubles,
                FleaPriceRoubles = DefaultPriceRoubles,
                Locales = new Dictionary<string, LocaleDetails>
                {
                    ["en"] = new LocaleDetails
                    {
                        Name = "R-12 Rugged Field Radio",
                        ShortName = "R-12",
                        Description = "Tactical handheld UHF/VHF walkie-talkie. Equip in a Special Slot and hold Radio PTT to communicate across the entire map with allies carrying a compatible radio."
                    },
                    ["po"] = new LocaleDetails
                    {
                        Name = "Rádio Tático R-12 (Walkie-Talkie)",
                        ShortName = "R-12",
                        Description = "Walkie-talkie tático portátil UHF/VHF. Equipe em um Special Slot e segure o PTT do Rádio para se comunicar por todo o mapa com aliados equipados com um rádio compatível."
                    }
                },
                OverrideProperties = new TemplateItemProperties
                {
                    Width = 1,
                    Height = 2,
                    Weight = 0.35f,
                    BackgroundColor = "green",
                    DiscardLimit = -1,
                    Prefab = new Prefab
                    {
                        Path = BundlePath,
                        Rcid = ""
                    }
                }
            };

            var result = customItemService.CreateItemFromClone(cloneDetails);
            if (result?.Success != true)
            {
                logger.Error($"[TRL-SpeakFromTarkov] Falha ao registrar R-12 Walkie-Talkie: {string.Join(", ", result?.Errors ?? [])}");
                return Task.CompletedTask;
            }

            AddToSpecialSlots(items);
            AddToMechanic(tables, DefaultPriceRoubles);

            logger.Success($"[TRL-SpeakFromTarkov] R-12 Rugged Field Radio registrado! TPL={WalkieTalkieTplId} | Bundle={BundlePath} | Mechanic LL1 ({DefaultPriceRoubles} RUB).");
            return Task.CompletedTask;
        }

        private static void AddToSpecialSlots(Dictionary<MongoId, TemplateItem> items)
        {
            var newTpl = new MongoId(WalkieTalkieTplId);
            foreach (var item in items.Values)
            {
                var slots = item.Properties?.Slots;
                if (slots == null) continue;

                foreach (var slot in slots)
                {
                    if (slot.Name == null || !slot.Name.StartsWith("SpecialSlot")) continue;
                    var filters = slot.Properties?.Filters;
                    if (filters == null) continue;

                    foreach (var filter in filters)
                    {
                        if (filter.Filter != null && !filter.Filter.Contains(newTpl))
                        {
                            filter.Filter.Add(newTpl);
                        }
                    }
                }
            }
        }

        private void AddToMechanic(SPTarkov.Server.Core.Models.Spt.Server.DatabaseTables tables, int price)
        {
            var traderId = new MongoId(MechanicId);
            if (!tables.Traders.TryGetValue(traderId, out var mechanic) || mechanic.Assort == null)
            {
                logger.Warning("[TRL-SpeakFromTarkov] Assort do Mechanic indisponível.");
                return;
            }

            var assortKey = new MongoId(AssortItemId);
            mechanic.Assort.Items.Add(new Item
            {
                Id = assortKey,
                Template = new MongoId(WalkieTalkieTplId),
                ParentId = "hideout",
                SlotId = "hideout",
                Upd = new Upd
                {
                    UnlimitedCount = true,
                    StackObjectsCount = 999999
                }
            });

            mechanic.Assort.BarterScheme[assortKey] =
            [
                [
                    new BarterScheme
                    {
                        Count = price,
                        Template = new MongoId(RoublesTpl)
                    }
                ]
            ];

            mechanic.Assort.LoyalLevelItems[assortKey] = 1;
        }
    }
}
