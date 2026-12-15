using System;
using System.Collections.Generic;
using BepInEx.Logging;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Item 036 — Motor de ciclo de vida do torniquete, isquemia, necrose e reperfusão tóxica.
    ///
    /// Substitui integralmente o antigo MonoBehaviour inerte (que não tinha chave por jogador,
    /// punia já aos 30s sem janela segura e tinha constante morta MAX_DURATION).
    ///
    /// Regras:
    /// - Escopo: exclusivamente JOGADORES (!player.IsAI). Bots nunca entram.
    /// - True Bypass: respeita TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive em todos os pontos.
    /// - Máx. 1 torniquete ativo por (profileId, EBodyPart) — restrito a braços e pernas.
    /// - Torniquete físico permanece no slot 4-0 em estado "Em uso / Aplicado" (travado contra mover/dropar).
    /// - Janela segura (default 180s) -> isquemia gradual -> necrose (0 HP: bloqueia cirurgia pelo resto da raid).
    /// - Remover torniquete após entrar em isquemia crítica dispara ActiveHealthController.DoIntoxication().
    /// </summary>
    public static class TourniquetManager
    {
        private static readonly ManualLogSource Logger = BepInEx.Logging.Logger.CreateLogSource("ICM_Tourniquet");

        internal sealed class TourniquetState
        {
            public string ProfileId;
            public Player Patient;
            public EBodyPart BodyPart;
            public float AppliedAt;
            public float LastDamageTick;
            public Item SourceItem;          // null se aplicado remotamente por aliado coop
            public string SourceItemId;      // Id único do item físico travado no inventário
            public string AppliedTemplateId; // TemplateId do torniquete (CAT/Esmarch) para devolução a quem remover
            public bool FromRemoteAlly;
            public bool WarningSent;
            public bool InCriticalIschemia;
            public bool WoundTreated;        // true após hemostático ou cirurgia no membro garroteado
        }

        private readonly struct Key : IEquatable<Key>
        {
            public readonly string ProfileId;
            public readonly EBodyPart BodyPart;

            public Key(string profileId, EBodyPart bodyPart)
            {
                ProfileId = profileId ?? string.Empty;
                BodyPart = bodyPart;
            }

            public bool Equals(Key other) => BodyPart == other.BodyPart && string.Equals(ProfileId, other.ProfileId, StringComparison.Ordinal);
            public override bool Equals(object obj) => obj is Key other && Equals(other);
            public override int GetHashCode() => unchecked(((ProfileId?.GetHashCode() ?? 0) * 397) ^ (int)BodyPart);
        }

        private static readonly Dictionary<Key, TourniquetState> _active = new Dictionary<Key, TourniquetState>();
        private static readonly HashSet<Key> _necroticLimbs = new HashSet<Key>();
        private static readonly List<Key> _tickKeysBuffer = new List<Key>(8);

        // Registro de EffectIcons ativos para forçar refresh imediato do piscar ao aplicar/remover torniquete
        private static readonly List<EffectIcon> _trackedIcons = new List<EffectIcon>(32);

        // Registro de ItemViews de torniquetes (GridItemView + QuickSlotItemView) para refresh imediato de fundo vermelho / trava
        private static readonly List<ItemView> _trackedItemViews = new List<ItemView>(16);

        // Estado pendente de remoção animada (inicia TryProceed com o SourceItem físico -> conclui no Residue)
        private static string _pendingRemoveProfileId;
        private static EBodyPart _pendingRemoveBodyPart;
        private static Item _pendingRemoveItem;
        private static float _pendingRemoveStartedAt;

        public static bool IsPeripheralLimb(EBodyPart part)
        {
            return part == EBodyPart.LeftArm
                || part == EBodyPart.RightArm
                || part == EBodyPart.LeftLeg
                || part == EBodyPart.RightLeg;
        }

        public static bool HasTourniquet(string profileId, EBodyPart bodyPart)
        {
            if (string.IsNullOrEmpty(profileId)) return false;
            return _active.ContainsKey(new Key(profileId, bodyPart));
        }

        public static bool HasAnyTourniquet(string profileId)
        {
            if (string.IsNullOrEmpty(profileId) || _active.Count == 0) return false;
            foreach (var kv in _active)
            {
                if (string.Equals(kv.Key.ProfileId, profileId, StringComparison.Ordinal))
                    return true;
            }
            return false;
        }

        public static bool IsNecrotic(string profileId, EBodyPart bodyPart)
        {
            if (string.IsNullOrEmpty(profileId)) return false;
            return _necroticLimbs.Contains(new Key(profileId, bodyPart));
        }

        /// <summary>
        /// Item 038: monta bitmasks compactos de torniquetes ativos, feridas tratadas e necrose para snapshot de rede.
        /// Bit i = (int)EBodyPart (0..6).
        /// </summary>
        /// <summary>
        /// Item 038: retorna quantos segundos faltam para a isquemia iniciar neste membro.
        /// Retorna ushort.MaxValue se não houver torniquete ativo, ou 0 se já entrou em isquemia.
        /// </summary>
        internal static ushort GetSecondsUntilIschemia(string profileId, EBodyPart part)
        {
            if (string.IsNullOrEmpty(profileId)) return ushort.MaxValue;
            if (!_active.TryGetValue(new Key(profileId, part), out var st)) return ushort.MaxValue;

            float safeWindow = Mathf.Max(10f, TRLImmersiveCombatMedicinePlugin.ConfigTourniquetSafeSeconds?.Value ?? 180f);
            float elapsed = Mathf.Max(0f, Time.time - st.AppliedAt);
            float remaining = safeWindow - elapsed;
            if (remaining <= 0f) return 0;
            return (ushort)Mathf.Min(ushort.MaxValue - 1, Mathf.CeilToInt(remaining));
        }

        internal static void BuildMasksForPlayer(string profileId, out byte tqMask, out byte treatedMask, out byte necroticMask)
        {
            tqMask = 0;
            treatedMask = 0;
            necroticMask = 0;
            if (string.IsNullOrEmpty(profileId)) return;

            for (int i = 0; i < 7; i++)
            {
                var part = (EBodyPart)i;
                byte bit = (byte)(1 << i);
                var key = new Key(profileId, part);
                if (_active.TryGetValue(key, out var st))
                {
                    tqMask |= bit;
                    if (st.WoundTreated) treatedMask |= bit;
                }
                if (_necroticLimbs.Contains(key))
                {
                    necroticMask |= bit;
                }
            }
        }

        public static bool IsItemInUse(Item item)
        {
            if (item == null || _active.Count == 0) return false;
            string itemId = item.Id;
            foreach (var kv in _active)
            {
                var st = kv.Value;
                if (ReferenceEquals(st.SourceItem, item) || (!string.IsNullOrEmpty(itemId) && string.Equals(st.SourceItemId, itemId, StringComparison.Ordinal)))
                    return true;
            }
            return false;
        }

        internal static bool TryGetAppliedBodyPartByItem(string profileId, Item item, out EBodyPart bodyPart)
        {
            bodyPart = EBodyPart.Common;
            if (string.IsNullOrEmpty(profileId) || item == null || _active.Count == 0) return false;
            string itemId = item.Id;
            foreach (var kv in _active)
            {
                var st = kv.Value;
                if (!string.Equals(st.ProfileId, profileId, StringComparison.Ordinal)) continue;
                if (ReferenceEquals(st.SourceItem, item) || (!string.IsNullOrEmpty(itemId) && string.Equals(st.SourceItemId, itemId, StringComparison.Ordinal)))
                {
                    bodyPart = st.BodyPart;
                    return true;
                }
            }
            return false;
        }

        internal static bool TryGetStateItemAndTemplate(string profileId, EBodyPart bodyPart, out Item sourceItem, out string templateId)
        {
            sourceItem = null;
            templateId = "60098af40accd37ef2175f27"; // fallback CAT
            if (string.IsNullOrEmpty(profileId)) return false;
            if (!_active.TryGetValue(new Key(profileId, bodyPart), out var st)) return false;

            sourceItem = st.SourceItem;
            if (sourceItem != null)
                templateId = sourceItem.TemplateId.ToString();
            else if (!string.IsNullOrEmpty(st.AppliedTemplateId))
                templateId = st.AppliedTemplateId;
            return true;
        }

        internal static bool Apply(Player patient, EBodyPart bodyPart, Item sourceItem, bool fromRemoteAlly = false, bool allowBotByDoctor = false, string fallbackTemplateId = null)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return false;
            if (patient == null || (patient.IsAI && !allowBotByDoctor)) return false;
            if (patient.HealthController == null || !patient.HealthController.IsAlive) return false;

            if (!IsPeripheralLimb(bodyPart))
            {
                if (patient.IsYourPlayer)
                {
                    NotificationManagerClass.DisplayMessageNotification(
                        MedicLocale.Get(MedicTextId.TourniquetLimbsOnly),
                        ENotificationDurationType.Default, ENotificationIconType.Alert);
                }
                return false;
            }

            string profileId = patient.ProfileId;
            if (string.IsNullOrEmpty(profileId)) return false;

            var key = new Key(profileId, bodyPart);
            if (_active.ContainsKey(key))
            {
                if (patient.IsYourPlayer)
                {
                    NotificationManagerClass.DisplayMessageNotification(
                        MedicLocale.Get(MedicTextId.TourniquetAlreadyApplied, MedicLocale.BodyPartLong(bodyPart)),
                        ENotificationDurationType.Default, ENotificationIconType.Alert);
                }
                return false;
            }

            float now = Time.time;
            var state = new TourniquetState
            {
                ProfileId = profileId,
                Patient = patient,
                BodyPart = bodyPart,
                AppliedAt = now,
                LastDamageTick = now,
                SourceItem = sourceItem,
                SourceItemId = sourceItem != null ? sourceItem.Id : null,
                AppliedTemplateId = sourceItem != null ? sourceItem.TemplateId.ToString() : (!string.IsNullOrEmpty(fallbackTemplateId) ? fallbackTemplateId : "60098af40accd37ef2175f27"),
                FromRemoteAlly = fromRemoteAlly,
                WarningSent = false,
                InCriticalIschemia = false,
                WoundTreated = false
            };

            _active[key] = state;

            // Som de dor ao aplicar torniquete (Item 036)
            if (TRLImmersiveCombatMedicinePlugin.ConfigTourniquetPainVoiceEnabled != null
                && TRLImmersiveCombatMedicinePlugin.ConfigTourniquetPainVoiceEnabled.Value)
            {
                try
                {
                    patient.Speaker?.Play(EPhraseTrigger.HurtHeavy, patient.HealthStatus, true);
                }
                catch { }
            }

            if (patient.IsYourPlayer)
            {
                NotificationManagerClass.DisplayMessageNotification(
                    MedicLocale.Get(MedicTextId.TourniquetApplied, MedicLocale.BodyPartLong(bodyPart)),
                    ENotificationDurationType.Long, ENotificationIconType.Quest);

                // Padronização UX: move também o torniquete auto-aplicado para a linha reserva tq_ally_1..4
                // para que TODOS os torniquetes em uso (próprios ou de aliados) fiquem sempre no mesmo lugar.
                if (sourceItem != null && !TourniquetAllyPocketHelper.IsItemInAllyPocketGrid(sourceItem))
                {
                    TourniquetAllyPocketHelper.MoveToAllyPocketOnApply(patient, sourceItem);
                }

                RefreshTrackedIcons();
                RefreshTrackedItemViews();
            }

            Logger.LogInfo($"[TQ] Aplicado em {patient.Profile?.Nickname} ({bodyPart}) remoteAlly={fromRemoteAlly} item={state.SourceItemId ?? "remote"}");
            return true;
        }

        internal static void MarkWoundTreated(string profileId, EBodyPart bodyPart)
        {
            if (string.IsNullOrEmpty(profileId)) return;
            if (_active.TryGetValue(new Key(profileId, bodyPart), out var state))
            {
                state.WoundTreated = true;
                RefreshTrackedIcons();
            }
        }

        /// <summary>
        /// Escolhe qual torniquete remover ao segurar o atalho 4-0:
        /// Prioridade 1: membro já tratado (WoundTreated == true);
        /// Empate: o mais antigo (menor AppliedAt = maior risco de isquemia).
        /// </summary>
        internal static int DebugForceCriticalIschemia(string profileId)
        {
            if (string.IsNullOrEmpty(profileId) || _active.Count == 0) return 0;
            float safeSeconds = TRLImmersiveCombatMedicinePlugin.ConfigTourniquetSafeSeconds?.Value ?? 180f;
            float tickInterval = TRLImmersiveCombatMedicinePlugin.ConfigTourniquetIschemiaInterval?.Value ?? 20f;
            float now = Time.time;

            int count = 0;
            foreach (var kv in _active)
            {
                var st = kv.Value;
                if (!string.Equals(st.ProfileId, profileId, StringComparison.Ordinal)) continue;
                st.AppliedAt = now - safeSeconds - 5f;
                st.LastDamageTick = now - tickInterval - 1f;
                count++;
            }
            return count;
        }

        internal static bool TryPickBestRemovalTarget(string profileId, out EBodyPart bodyPart)
        {
            return TryPickBestRemovalTarget(profileId, out bodyPart, out _);
        }

        internal static bool TryPickBestRemovalTarget(string profileId, out EBodyPart bodyPart, out bool woundTreated)
        {
            bodyPart = EBodyPart.Common;
            woundTreated = false;
            if (string.IsNullOrEmpty(profileId) || _active.Count == 0) return false;

            TourniquetState best = null;
            foreach (var kv in _active)
            {
                var st = kv.Value;
                if (!string.Equals(st.ProfileId, profileId, StringComparison.Ordinal)) continue;

                if (best == null)
                {
                    best = st;
                    continue;
                }

                if (st.WoundTreated != best.WoundTreated)
                {
                    if (st.WoundTreated) best = st;
                }
                else if (st.AppliedAt < best.AppliedAt)
                {
                    best = st;
                }
            }

            if (best == null) return false;
            bodyPart = best.BodyPart;
            woundTreated = best.WoundTreated;
            return true;
        }

        internal static bool TryGetPendingRemovalTarget(string profileId, Item item, out EBodyPart bodyPart)
        {
            bodyPart = EBodyPart.Common;
            if (_pendingRemoveItem == null || item == null || string.IsNullOrEmpty(profileId)) return false;
            if (!string.Equals(_pendingRemoveProfileId, profileId, StringComparison.Ordinal)) return false;
            if (!ReferenceEquals(_pendingRemoveItem, item) && !string.Equals(_pendingRemoveItem.Id, item.Id, StringComparison.Ordinal))
                return false;
            bodyPart = _pendingRemoveBodyPart;
            return true;
        }

        internal static bool TryConsumePendingRemoval(string profileId, Item item, out EBodyPart bodyPart)
        {
            if (TryGetPendingRemovalTarget(profileId, item, out bodyPart))
            {
                ClearPendingRemoval();
                return true;
            }
            return false;
        }

        internal static void ClearPendingRemoval()
        {
            _pendingRemoveProfileId = null;
            _pendingRemoveBodyPart = EBodyPart.Common;
            _pendingRemoveItem = null;
            _pendingRemoveStartedAt = 0f;
        }

        /// <summary>
        /// Inicia a remoção animada usando a animação nativa do próprio torniquete físico (CAT/Esmarch).
        /// Ao terminar o MedEffect.Residue(), o torniquete é removido sem consumir o item; se cancelar, permanece aplicado.
        /// Faz fallback para remoção imediata se não houver item físico (ex.: aplicado remotamente em coop).
        /// </summary>
        internal static bool BeginAnimatedRemove(Player player, EBodyPart bodyPart, Callback<IHandsController> callback = null)
        {
            if (player == null)
            {
                callback?.Invoke(null);
                return false;
            }
            string profileId = player.ProfileId;
            if (string.IsNullOrEmpty(profileId))
            {
                callback?.Invoke(null);
                return false;
            }

            if (!_active.TryGetValue(new Key(profileId, bodyPart), out var state))
            {
                if (player.IsYourPlayer)
                {
                    NotificationManagerClass.DisplayMessageNotification(
                        MedicLocale.Get(MedicTextId.TourniquetNotFound, MedicLocale.BodyPartLong(bodyPart)),
                        ENotificationDurationType.Default, ENotificationIconType.Alert);
                }
                callback?.Invoke(null);
                return false;
            }

            if (state.FromRemoteAlly || state.SourceItem == null || !player.IsYourPlayer || player.IsAI)
            {
                bool instantOk = Remove(player, bodyPart);
                callback?.Invoke(null);
                return instantOk;
            }

            // Já está executando alguma ação médica em mãos — evita colisão
            if (player.HandsController is Player.MedsController || _pendingRemoveItem != null)
            {
                callback?.Invoke(null);
                return false;
            }

            if (player.InventoryController == null || !player.InventoryController.IsAtReachablePlace(state.SourceItem))
            {
                bool unreachableOk = Remove(player, bodyPart);
                callback?.Invoke(null);
                return unreachableOk;
            }

            _pendingRemoveProfileId = profileId;
            _pendingRemoveBodyPart = bodyPart;
            _pendingRemoveItem = state.SourceItem;
            _pendingRemoveStartedAt = Time.time;

            try
            {
                player.TryProceed(state.SourceItem, callback, true);
                Logger.LogInfo($"[TQ] Remoção animada iniciada em {player.Profile?.Nickname} ({bodyPart}) usando {state.SourceItem.ShortName.Localized()}.");
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"[TQ] Fallback remoção imediata em {bodyPart}: {ex.Message}");
                ClearPendingRemoval();
                bool fallbackOk = Remove(player, bodyPart);
                callback?.Invoke(null);
                return fallbackOk;
            }
        }

        internal static bool Remove(Player patient, EBodyPart bodyPart, bool evacuateToPatientInventory = true)
        {
            if (patient == null) return false;
            string profileId = patient.ProfileId;
            if (string.IsNullOrEmpty(profileId)) return false;

            var key = new Key(profileId, bodyPart);
            if (!_active.TryGetValue(key, out var state))
            {
                if (patient.IsYourPlayer)
                {
                    NotificationManagerClass.DisplayMessageNotification(
                        MedicLocale.Get(MedicTextId.TourniquetNotFound, MedicLocale.BodyPartLong(bodyPart)),
                        ENotificationDurationType.Default, ENotificationIconType.Alert);
                }
                return false;
            }

            _active.Remove(key);
            float duration = Time.time - state.AppliedAt;

            // Fase 3 — Reperfusão tóxica: remover após isquemia crítica dispara Intoxication nativa
            if (state.InCriticalIschemia && patient.ActiveHealthController != null && patient.HealthController.IsAlive)
            {
                try
                {
                    patient.ActiveHealthController.DoIntoxication();
                    if (patient.IsYourPlayer)
                    {
                        NotificationManagerClass.DisplayMessageNotification(
                            MedicLocale.Get(MedicTextId.TourniquetReperfusionToxin, MedicLocale.BodyPartLong(bodyPart)),
                            ENotificationDurationType.Long, ENotificationIconType.Alert);
                    }
                    Logger.LogWarning($"[TQ] Reperfusão tóxica (Intoxication) disparada em {patient.Profile?.Nickname} ({bodyPart}) após {duration:F0}s");
                }
                catch (Exception ex)
                {
                    Logger.LogWarning($"[TQ] Falha ao disparar DoIntoxication: {ex.Message}");
                }
            }

            if (patient.IsYourPlayer)
            {
                var msgId = state.SourceItem != null ? MedicTextId.TourniquetRemoved : MedicTextId.TourniquetRemovedMedkit;
                NotificationManagerClass.DisplayMessageNotification(
                    MedicLocale.Get(msgId, MedicLocale.BodyPartLong(bodyPart), duration.ToString("F0")),
                    ENotificationDurationType.Long, ENotificationIconType.Quest);
                RefreshTrackedIcons();
                RefreshTrackedItemViews();

                // Item 037: se o próprio paciente removeu e estava em tq_ally_*, evacua para o inventário do paciente.
                // Quando o MÉDICO remove, evacuateToPatientInventory=false (item é devolvido ao inventário do médico!).
                if (evacuateToPatientInventory && state.SourceItem != null && TourniquetAllyPocketHelper.IsItemInAllyPocketGrid(state.SourceItem))
                {
                    TourniquetAllyPocketHelper.EvacuateAfterRemoval(patient, state.SourceItem);
                }
            }

            Logger.LogInfo($"[TQ] Removido de {patient.Profile?.Nickname} ({bodyPart}) duração={duration:F1}s treated={state.WoundTreated} critical={state.InCriticalIschemia}");
            return true;
        }

        internal static void Tick(float now, Player localPlayer)
        {
            if (!TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive) return;

            // Timeout de segurança: limpa remoção animada pendente se não entrou/saiu de MedsController
            if (_pendingRemoveItem != null && localPlayer != null)
            {
                bool inMeds = localPlayer.HandsController is Player.MedsController;
                if (!inMeds && (now - _pendingRemoveStartedAt) > 4.0f)
                {
                    ClearPendingRemoval();
                }
            }

            if (_active.Count == 0) return;

            float safeSeconds = TRLImmersiveCombatMedicinePlugin.ConfigTourniquetSafeSeconds?.Value ?? 180f;
            float tickInterval = TRLImmersiveCombatMedicinePlugin.ConfigTourniquetIschemiaInterval?.Value ?? 20f;
            float dmgPerTick = TRLImmersiveCombatMedicinePlugin.ConfigTourniquetIschemiaDamage?.Value ?? 5f;

            _tickKeysBuffer.Clear();
            foreach (var k in _active.Keys) _tickKeysBuffer.Add(k);

            for (int i = 0; i < _tickKeysBuffer.Count; i++)
            {
                var key = _tickKeysBuffer[i];
                if (!_active.TryGetValue(key, out var st)) continue;

                if (st.Patient == null || st.Patient.HealthController == null || !st.Patient.HealthController.IsAlive)
                {
                    _active.Remove(key);
                    continue;
                }

                // Autoridade dono-only: isquemia e dano rodam apenas no dono com ActiveHealthController
                if (localPlayer == null || !ReferenceEquals(st.Patient, localPlayer)) continue;
                var activeHc = st.Patient.ActiveHealthController;
                if (activeHc == null) continue;

                float totalElapsed = now - st.AppliedAt;

                // Fase 1 — Janela segura: nenhum dano nem toxina
                if (totalElapsed < safeSeconds)
                {
                    st.LastDamageTick = now;
                    continue;
                }

                // Fase 2 — Isquemia progressiva → Necrose
                if (!st.WarningSent)
                {
                    st.WarningSent = true;
                    st.InCriticalIschemia = true;
                    st.LastDamageTick = now;

                    NotificationManagerClass.DisplayMessageNotification(
                        MedicLocale.Get(MedicTextId.TourniquetNecrosisWarning, MedicLocale.BodyPartLong(st.BodyPart)),
                        ENotificationDurationType.Long, ENotificationIconType.Alert);

                    try { st.Patient.Speaker?.Play(EPhraseTrigger.OnAgony, st.Patient.HealthStatus, true); }
                    catch { }
                }

                if (now - st.LastDamageTick < tickInterval) continue;
                st.LastDamageTick = now;

                var hp = activeHc.GetBodyPartHealth(st.BodyPart);
                if (hp.Current > 0f)
                {
                    float dmg = Mathf.Min(dmgPerTick, hp.Current);
                    var dmgInfo = new DamageInfoStruct
                    {
                        DamageType = EDamageType.Undefined,
                        Damage = dmg
                    };
                    activeHc.ApplyDamage(st.BodyPart, dmg, dmgInfo);

                    var hpAfter = activeHc.GetBodyPartHealth(st.BodyPart);
                    if (hpAfter.Current <= 0f)
                    {
                        MarkNecrotic(st.ProfileId, st.BodyPart, st.Patient);
                    }
                }
                else
                {
                    MarkNecrotic(st.ProfileId, st.BodyPart, st.Patient);
                }
            }
        }

        private static void MarkNecrotic(string profileId, EBodyPart bodyPart, Player patient)
        {
            var key = new Key(profileId, bodyPart);
            if (_necroticLimbs.Add(key))
            {
                if (patient != null && patient.IsYourPlayer)
                {
                    NotificationManagerClass.DisplayMessageNotification(
                        MedicLocale.Get(MedicTextId.TourniquetDestroyed, MedicLocale.BodyPartLong(bodyPart)),
                        ENotificationDurationType.Long, ENotificationIconType.Alert);
                }
                Logger.LogWarning($"[TQ] NECROSE em {patient?.Profile?.Nickname} ({bodyPart}) — cirurgia bloqueada pelo resto da raid.");
            }
        }

        internal static void RegisterTrackedIcon(EffectIcon icon)
        {
            if (icon == null) return;
            for (int i = _trackedIcons.Count - 1; i >= 0; i--)
            {
                if (_trackedIcons[i] == null) _trackedIcons.RemoveAt(i);
                else if (ReferenceEquals(_trackedIcons[i], icon)) return;
            }
            _trackedIcons.Add(icon);
        }

        internal static void RefreshTrackedIcons()
        {
            for (int i = _trackedIcons.Count - 1; i >= 0; i--)
            {
                var icon = _trackedIcons[i];
                if (icon == null)
                {
                    _trackedIcons.RemoveAt(i);
                    continue;
                }
                RealisticBleedingPatches.RefreshEffectIconBlinking(icon);
            }
        }

        internal static void RegisterTrackedItemView(ItemView view)
        {
            if (view == null) return;
            for (int i = _trackedItemViews.Count - 1; i >= 0; i--)
            {
                if (_trackedItemViews[i] == null) _trackedItemViews.RemoveAt(i);
                else if (ReferenceEquals(_trackedItemViews[i], view)) return;
            }
            _trackedItemViews.Add(view);
        }

        internal static void UnregisterTrackedItemView(ItemView view)
        {
            if (view == null) return;
            for (int i = _trackedItemViews.Count - 1; i >= 0; i--)
            {
                if (_trackedItemViews[i] == null || ReferenceEquals(_trackedItemViews[i], view))
                {
                    _trackedItemViews.RemoveAt(i);
                }
            }
        }

        internal static void RefreshTrackedItemViews()
        {
            for (int i = _trackedItemViews.Count - 1; i >= 0; i--)
            {
                var view = _trackedItemViews[i];
                if (view == null || view.Item == null)
                {
                    _trackedItemViews.RemoveAt(i);
                    continue;
                }
                try
                {
                    view.UpdateRemoveError();
                    view.UpdateColor();
                }
                catch { }
            }
        }

        public static void ClearAll()
        {
            ClearPendingRemoval();
            _active.Clear();
            _necroticLimbs.Clear();
            _trackedIcons.Clear();
            _trackedItemViews.Clear();
        }

        public static void ClearAllAndRestoreIcons()
        {
            ClearPendingRemoval();
            _active.Clear();
            _necroticLimbs.Clear();
            RefreshTrackedIcons();
            _trackedIcons.Clear();
            RefreshTrackedItemViews();
        }

        internal static Player ResolvePlayerByHealthController(IHealthController hc)
        {
            if (hc == null) return null;
            var gw = Singleton<GameWorld>.Instance;
            if (gw == null) return null;
            var main = gw.MainPlayer;
            if (main != null && ReferenceEquals(main.HealthController, hc)) return main;

            var all = gw.AllAlivePlayersList;
            if (all != null)
            {
                for (int i = 0; i < all.Count; i++)
                {
                    var p = all[i];
                    if (p != null && ReferenceEquals(p.HealthController, hc)) return p;
                }
            }
            return null;
        }
    }
}
