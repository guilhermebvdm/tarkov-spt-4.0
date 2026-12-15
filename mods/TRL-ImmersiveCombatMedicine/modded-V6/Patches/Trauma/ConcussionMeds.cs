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
    /// Item 033 — remédios realistas. No vanilla os remédios da lista REMOVEM a concussão na hora; aqui nenhum remove. v1.25.0: só a ADRENALINA
    /// injetável age sobre a concussão — ela ADIA (mascara imagem e som, o esforço vira "dívida" que não se sente) e, quando passa, vem o REBOTE
    /// proporcional à dívida. Ibuprofeno, morfina, bálsamo, outros estimulantes e o Grizzly não afetam a concussão (continuam na tabela para o
    /// jogo não a remover).
    /// </summary>
    internal static class ConcussionMeds
    {
        private enum EClass { None, Adrenaline }

        // ids do servidor (items.json); fora da tabela o jogo remove a concussão como no vanilla
        private static readonly Dictionary<string, EClass> Rules = new Dictionary<string, EClass>
        {
            { "5af0548586f7743a532b7e99", EClass.None }, // ibuprofeno
            { "544fb3f34bdc2d03748b456a", EClass.None }, // morfina
            { "5751a89d24597722aa0e8db0", EClass.None }, // bálsamo Estrela Dourada
            { "590c657e86f77412b013051d", EClass.None }, // kit Grizzly
            { "5c0e530286f7747fa1419862", EClass.None }, // Propital
            { "5c0e534186f7747fa1419867", EClass.None }, // eTG-change
            { "5c10c8fd86f7743d7d706df3", EClass.Adrenaline }, // adrenalina
            { "637b6179104668754b72f8f5", EClass.None }, // PNB / Product 16
            { "637b620db7afa97bfc3d7009", EClass.None }, // Trimadol
        };

        /// <summary>true só durante o Contusion.ForceResidue que o jogo executa com "Realistic Meds" desligado (a fonte deve acabar junto).</summary>
        internal static bool VanillaRemoval;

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
            if (!Rules.TryGetValue(templateId, out EClass cls)) return;
            if (cls == EClass.Adrenaline) StartAdrenaline(Time.time);
            else TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Remedio] uso id={templateId}: não afeta a concussão");
        }

        // ------------------------------------------------------------------ adrenalina: adia a concussão e cobra no rebote
        private const float AdrenalineSeconds = 90f, AdrenalineMask = 0.8f;
        private const float DebtMid = 0.3f, DebtHigh = 1.0f;                 // dívida: pouca < 0,3 <= média <= 1,0 < muita
        private const float BoostSeconds = 60f, BoostMultiplier = 1.5f;      // só no rebote forte

        private static float _until = -1f, _debt, _maskedPeak, _reboundStart = -1f, _reboundUntil = -1f, _boostUntil = -1f, _reboundVertigo;
        private static bool _sawConcussion;

        internal static bool AdrenalineActive(float now) => _until > 0f && now < _until;
        internal static float MaskFactorNow(float now) => AdrenalineActive(now) ? 1f - AdrenalineMask : 1f;
        internal static float EffortBoost(float now) => now < _boostUntil ? BoostMultiplier : 1f;
        internal static void AddDebt(float effort) { if (effort > 0f) _debt += effort; }
        internal static void NoteConcussion() { _sawConcussion = true; }

        private static void StartAdrenaline(float now)
        {
            // segunda dose durante o rebote: segura os sintomas, mas a dívida anterior continua valendo
            if (!AdrenalineActive(now) && now >= _reboundUntil) { _debt = 0f; _maskedPeak = 0f; _sawConcussion = false; }
            _until = now + AdrenalineSeconds;
            _reboundVertigo = 0f; _reboundUntil = -1f; _boostUntil = -1f;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Adrenalina] injetada: {AdrenalineSeconds:0}s mascarando, dívida inicial={_debt:0.00}");
        }

        /// <summary>Chamado pelo medidor (com fontes vivas): guarda o pico que a adrenalina está escondendo.</summary>
        internal static void NoteUnmasked(float now, float unmaskedLevel)
        {
            if (!AdrenalineActive(now)) return;
            _maskedPeak = Mathf.Max(_maskedPeak, unmaskedLevel);
            if (unmaskedLevel > 0.05f) _sawConcussion = true;
        }

        /// <summary>Todo quadro (esforço): quando a adrenalina passa, aplica o rebote.</summary>
        internal static void TickAdrenaline(float now)
        {
            if (_until < 0f || now < _until) return;
            _until = -1f;
            if (!_sawConcussion) { TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Adrenalina] passou sem concussão: sem rebote"); return; }
            int tier = _debt > DebtHigh ? 2 : (_debt >= DebtMid ? 1 : 0);
            float peak = tier == 2 ? Mathf.Max(0.7f, _maskedPeak) : tier == 1 ? Mathf.Max(0.45f, _maskedPeak) : Mathf.Max(0.25f, 0.6f * _maskedPeak);
            float seconds = tier == 2 ? 30f : tier == 1 ? 20f : 10f;
            _reboundStart = now; _reboundUntil = now + seconds;
            _reboundVertigo = tier == 2 ? 0.35f : tier == 1 ? 0.2f : 0f;
            if (tier == 2) _boostUntil = now + BoostSeconds;
            ConcussionShockMeter.AddRebound(peak, seconds); // não conta como concussão nova, não reinicia a recuperação, não desmaia
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Adrenalina] rebote nivel={tier} dívida={_debt:0.00} pico={peak:0.00} dur={seconds:0}s");
        }

        /// <summary>Ondas de vertigem do rebote médio/forte (somadas ao canal de visão dupla).</summary>
        internal static float ReboundVertigo(float now)
        {
            if (_reboundVertigo <= 0f || now >= _reboundUntil) return 0f;
            float env = Mathf.Clamp01(Mathf.Min(now - _reboundStart, (_reboundUntil - now) / 3f));
            return _reboundVertigo * env * (0.6f + 0.4f * Mathf.Sin(now * 2.5f));
        }

        internal static void ClearAdrenaline()
        {
            _until = _reboundUntil = _boostUntil = _reboundStart = -1f;
            _debt = _maskedPeak = _reboundVertigo = 0f;
            _sawConcussion = false;
        }

        internal static void ResetAll()
        {
            ClearAdrenaline();
            VanillaRemoval = false;
        }
    }
}
