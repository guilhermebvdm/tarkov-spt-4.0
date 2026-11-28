using System;
using System.Collections.Generic;
using System.Reflection;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 033 — remédios realistas. No vanilla TODOS os remédios da lista REMOVEM a concussão na hora (a Duration do item só vale para Pain).
    /// Aqui eles passam a ATENUAR (analgésicos e morfina: imagem e som das fontes vivas), MASCARAR (estimulantes, por uma duração que é nossa,
    /// com rebote ao fim) ou NÃO FAZER NADA (kit Grizzly). O uso do remédio também alimenta a PROTEÇÃO da sub-concussão (item 034), que vale mesmo
    /// sem concussão ativa (por isso o gancho é o MedEffect.Residue e não o Contusion.ForceResidue).
    /// </summary>
    internal static class ConcussionMeds
    {
        private enum EClass { None, Analgesic, Morphine, Stimulant }

        private struct Rule
        {
            public EClass Class;
            public float Protect; // >= 0: segundos fixos de proteção (0 = não protege); < 0: max(Contusion.Duration, Pain.Duration) do item, com Fallback
            public float Fallback;
        }

        // ids do servidor (items.json) — a tabela do spec técnico do 033 prevalece sobre o que o item declara
        private static readonly Dictionary<string, Rule> Rules = new Dictionary<string, Rule>
        {
            { "5af0548586f7743a532b7e99", new Rule { Class = EClass.Analgesic, Protect = -1f, Fallback = 280f } }, // ibuprofeno
            { "544fb3f34bdc2d03748b456a", new Rule { Class = EClass.Morphine,  Protect = -1f, Fallback = 300f } }, // morfina
            { "5751a89d24597722aa0e8db0", new Rule { Class = EClass.Analgesic, Protect = 0f,  Fallback = 0f   } }, // bálsamo Estrela Dourada: atenua, NÃO protege
            { "590c657e86f77412b013051d", new Rule { Class = EClass.None,      Protect = 0f,  Fallback = 0f   } }, // kit Grizzly: não altera a concussão
            { "5c0e530286f7747fa1419862", new Rule { Class = EClass.Stimulant, Protect = -1f, Fallback = 240f } }, // Propital
            { "5c0e534186f7747fa1419867", new Rule { Class = EClass.Stimulant, Protect = 120f, Fallback = 120f } }, // eTG-change (o jogo não lhe dá duração)
            { "5c10c8fd86f7743d7d706df3", new Rule { Class = EClass.Stimulant, Protect = -1f, Fallback = 60f  } }, // adrenalina
            { "637b6179104668754b72f8f5", new Rule { Class = EClass.Stimulant, Protect = -1f, Fallback = 40f  } }, // PNB / Product 16
            { "637b620db7afa97bfc3d7009", new Rule { Class = EClass.Stimulant, Protect = -1f, Fallback = 180f } }, // Trimadol
        };

        private struct Mask { public float Factor, Until, MaskedPeak; }
        private static readonly List<Mask> _masks = new List<Mask>(2);

        /// <summary>true só durante o Contusion.ForceResidue que o jogo executa com "Realistic Meds" desligado (a fonte deve acabar junto).</summary>
        internal static bool VanillaRemoval;

        /// <summary>Fim da proteção da sub-concussão por remédio (item 034 lê). O tempo da contagem de 5 minutos NÃO para.</summary>
        internal static float ProtectedUntil;
        internal static bool IsProtected(float now) => now < ProtectedUntil;

        private static FieldInfo _interruptedField; private static bool _interruptedResolved;
        private static PropertyInfo _medItemProp;

        internal static bool Known(string templateId) => templateId != null && Rules.ContainsKey(templateId);

        /// <summary>Lê, do MedEffect em uso: o TemplateId, se o item tem efeito de Contusion e as durações de Contusion/Pain. Falha = false (vanilla).</summary>
        internal static bool TryRead(object medEffect, out string templateId, out bool hasContusion, out float contusionSec, out float painSec)
        {
            templateId = null; hasContusion = false; contusionSec = 0f; painSec = 0f;
            try
            {
                Type t = medEffect.GetType();
                if (!_interruptedResolved)
                {
                    _interruptedResolved = true;
                    _interruptedField = AccessTools.Field(t, "Bool_2"); // "interrompido" — nome ofuscado: opcional (ausente = ignora a checagem)
                    _medItemProp = AccessTools.Property(t, "MedItem");
                }
                if (_medItemProp == null) return false;
                if (_interruptedField != null && _interruptedField.GetValue(medEffect) is bool interrupted && interrupted) return false;
                var item = _medItemProp.GetValue(medEffect) as Item;
                if (item == null) return false;
                templateId = item.TemplateId;
                var comp = item.GetItemComponent<HealthEffectsComponent>();
                if (comp == null) return false;
                foreach (var kv in comp.DamageEffects)
                {
                    if (kv.Key == EDamageEffectType.Contusion) { hasContusion = true; contusionSec = ReadDuration(kv.Value); }
                    else if (kv.Key == EDamageEffectType.Pain) painSec = ReadDuration(kv.Value);
                }
                return true;
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Remedio] leitura do item falhou ({ex.Message}); vale o comportamento vanilla.");
                return false;
            }
        }

        private static float ReadDuration(object entry)
        {
            if (entry == null) return 0f;
            Type t = entry.GetType();
            object v = AccessTools.Property(t, "Duration")?.GetValue(entry) ?? AccessTools.Field(t, "Duration")?.GetValue(entry);
            return v == null ? 0f : Convert.ToSingle(v);
        }

        /// <summary>1x por uso do remédio (MedEffect.Residue), mesmo sem concussão ativa.</summary>
        internal static void OnMedUsed(string templateId, float contusionSec, float painSec)
        {
            if (!Rules.TryGetValue(templateId, out Rule rule)) return;
            float now = Time.time;
            float protect = rule.Protect >= 0f ? rule.Protect : Mathf.Max(rule.Fallback, Mathf.Max(contusionSec, painSec));
            switch (rule.Class)
            {
                case EClass.Analgesic:
                    ConcussionShockMeter.AttenuateAll(1f - ConcussionTriggerCfg.AnalgesicPct);
                    break;
                case EClass.Morphine:
                    ConcussionShockMeter.AttenuateAll(1f - ConcussionTriggerCfg.MorphinePct);
                    break;
                case EClass.Stimulant:
                    if (ConcussionTriggerCfg.StimMaskPct > 0f && protect > 0f)
                        _masks.Add(new Mask { Factor = ConcussionTriggerCfg.StimMaskPct, Until = now + protect, MaskedPeak = 0f });
                    break;
            }
            if (protect > 0f) ProtectedUntil = Mathf.Max(ProtectedUntil, now + protect);
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Remedio] uso id={templateId} classe={rule.Class} atenuacao/mascara aplicadas; protecao={(protect > 0f ? protect.ToString("0") + "s" : "nenhuma")} (ate {ProtectedUntil:0.#})");
        }

        // ------------------------------------------------------------------ máscara do estimulante
        internal static float MaskFactorNow(float now)
        {
            float f = 1f;
            for (int i = 0; i < _masks.Count; i++) if (now < _masks[i].Until) f *= 1f - _masks[i].Factor;
            return f;
        }

        /// <summary>Chamado pelo medidor (com fontes vivas): acompanha o pico MASCARADO e, ao vencer a máscara, devolve parte dele (rebote).</summary>
        internal static void NoteUnmasked(float now, float unmaskedLevel)
        {
            for (int i = _masks.Count - 1; i >= 0; i--)
            {
                Mask m = _masks[i];
                if (now < m.Until)
                {
                    m.MaskedPeak = Mathf.Max(m.MaskedPeak, unmaskedLevel);
                    _masks[i] = m;
                    continue;
                }
                _masks.RemoveAt(i);
                float rebound = ConcussionTriggerCfg.StimReboundPct * m.MaskedPeak;
                if (rebound > 0.02f) ConcussionShockMeter.AddSyntheticSource(EShockKind.Other, rebound, 8f); // rebote suave (~8 s; dissipação final do medidor)
            }
        }

        /// <summary>Sem fontes vivas: máscaras vencidas somem sem rebote (não há choque para voltar).</summary>
        internal static void ExpireMasks(float now)
        {
            for (int i = _masks.Count - 1; i >= 0; i--) if (now >= _masks[i].Until) _masks.RemoveAt(i);
        }

        internal static void ClearMasks() { _masks.Clear(); }

        internal static void ResetAll()
        {
            _masks.Clear();
            ProtectedUntil = 0f;
            VanillaRemoval = false;
        }
    }
}
