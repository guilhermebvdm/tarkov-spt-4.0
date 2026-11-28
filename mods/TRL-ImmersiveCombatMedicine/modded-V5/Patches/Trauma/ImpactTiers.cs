using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Tipo de munição para a reação ao impacto (item 035). Pellet = chumbo de escopeta (conta por disparo); Slug = balote/bala única de escopeta; Heavy = ≥ 3000 J.</summary>
    internal enum EAmmoKind { None = 0, Common, Heavy, Slug, Pellet }

    internal readonly struct AmmoTier
    {
        internal readonly EAmmoKind Kind; internal readonly float EnergyJ;
        internal AmmoTier(EAmmoKind k, float e) { Kind = k; EnergyJ = e; }
    }

    /// <summary>
    /// Item 035 — etiqueta de força por tipo de munição, calculada UMA vez (sob demanda) e guardada: consulta por golpe = 1 TryGetValue. E a classe de blindagem
    /// do item que absorveu o golpe (DamageInfoStruct.BlockedBy = Id do item de armadura — ArmorComponent.cs:339), com cache por Id.
    /// </summary>
    internal static class ImpactTiers
    {
        internal const float StrongJoules = 3000f; // decisão do usuário (fixo no código)
        private static readonly Dictionary<string, AmmoTier> _cache = new Dictionary<string, AmmoTier>(64);
        private static readonly Dictionary<string, int> _armorCache = new Dictionary<string, int>(16);
        private static readonly AmmoTier None = new AmmoTier(EAmmoKind.None, 0f);

        /// <summary>sourceId = DamageInfoStruct.SourceId (TemplateId da munição) — ref: DamageInfoStruct.cs:116.</summary>
        internal static AmmoTier Of(string sourceId)
        {
            if (string.IsNullOrEmpty(sourceId)) return None;
            if (_cache.TryGetValue(sourceId, out AmmoTier t)) return t;
            t = Compute(sourceId);
            _cache[sourceId] = t; // inclusive "None": nunca recalcula
            return t;
        }

        private static AmmoTier Compute(string id)
        {
            try
            {
                var factory = Singleton<ItemFactoryClass>.Instance;
                if (factory == null || !factory.ItemTemplates.TryGetValue(new MongoID(id), out ItemTemplate tpl)) return None; // ref: ItemFactoryClass.cs:281 (Dictionary<MongoID, ItemTemplate>)
                var ammo = tpl as AmmoTemplate;
                if (ammo == null) return None;
                float kg = ammo.BulletMassGram / 1000f;                            // ref: AmmoTemplate.cs:207
                float energy = 0.5f * kg * ammo.InitialSpeed * ammo.InitialSpeed;  // ref: AmmoTemplate.cs:135
                string cal = ammo.Caliber ?? "";                                   // ref: AmmoTemplate.cs:155
                bool shotgun = cal == "Caliber12g" || cal == "Caliber20g" || cal == "Caliber23x75"; // evidência: items.json (spec §0)
                bool pellet = ammo.ammoType == "buckshot" || ammo.ProjectileCount > 1; // ref: AmmoTemplate.cs:97,133
                EAmmoKind kind = pellet ? EAmmoKind.Pellet : shotgun ? EAmmoKind.Slug : energy >= StrongJoules ? EAmmoKind.Heavy : EAmmoKind.Common;
                return new AmmoTier(kind, energy);
            }
            catch { return None; }
        }

        /// <summary>
        /// Classe de blindagem (0 = sem absorção) do item que bloqueou/absorveu o golpe. Sem BlockedBy = 0 (sem custo). Primeira vez de um Id: uma travessia do
        /// equipamento (poucos itens); depois, cache.
        /// </summary>
        internal static int ArmorClass(Player p, in DamageInfoStruct di)
        {
            if (!di.BlockedBy.HasValue) return 0;
            string key = di.BlockedBy.Value.StringID;
            if (string.IsNullOrEmpty(key)) return 0;
            if (_armorCache.TryGetValue(key, out int cls)) return cls;
            cls = 0;
            try
            {
                Item eq = p.Equipment;
                if (eq != null)
                    foreach (Item it in eq.GetAllItems()) // ref: GClass3380.cs:69 (extensão global; inclui as placas dentro do colete)
                    {
                        if (it.Id != key) continue;
                        ArmorComponent ac = it.GetItemComponent<ArmorComponent>();
                        if (ac != null) cls = ac.ArmorClass; // ref: ArmorComponent.cs:138
                        break;
                    }
            }
            catch { cls = 0; }
            _armorCache[key] = cls;
            return cls;
        }

        internal static void ResetAll() { _cache.Clear(); _armorCache.Clear(); } // determinístico; limpar só livra memória
    }
}
