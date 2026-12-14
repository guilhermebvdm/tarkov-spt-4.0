using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using EFT.Interactive;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 044: Histórico de fraturas DENTRO da própria raid (limpo no fim/início da raid)
    /// exclusivo para perna direita (chute em porta) e braço direito (arrombamento correndo).
    /// Mesmo após curar a fratura com tala/medkit/cirurgia, arrombar uma porta com o respectivo
    /// membro quebra o osso novamente via API canônica (ActiveHealthController.DoFracture).
    /// </summary>
    internal static class FractureBreachHistory
    {
        [Flags]
        private enum BreachFractureMask : byte
        {
            None     = 0,
            RightLeg = 1 << 0,
            RightArm = 1 << 1
        }

        private struct PendingBreach
        {
            public bool IsSprint;
            public float ExpiresAt;
        }

        private const float PendingBreachTtlSeconds = 4.0f;

        private static readonly Dictionary<string, BreachFractureMask> _historyByProfileId =
            new Dictionary<string, BreachFractureMask>();

        private static readonly Dictionary<string, PendingBreach> _pendingBreachByProfileId =
            new Dictionary<string, PendingBreach>();

        // ref: PA-01-02 — garante leitura de fraturas de spawn mesmo se ConfigTrauma2Enabled estiver OFF
        private static bool _initialScanDone;

        internal static int ResidualHistoryCount => _historyByProfileId.Count;
        internal static int ResidualPendingCount => _pendingBreachByProfileId.Count;

        internal static void ResetAll()
        {
            _historyByProfileId.Clear();
            _pendingBreachByProfileId.Clear();
            _initialScanDone = false;
        }

        internal static void EnsureInitialScan(Player localPlayer)
        {
            if (_initialScanDone || localPlayer == null || localPlayer.IsAI) return;
            if (Singleton<GameWorld>.Instance is HideoutGameWorld) return;
            // ref: CR-01-03 — só conclui o scan inicial quando HealthController e ProfileId já estiverem prontos
            if (!(localPlayer.HealthController is ActiveHealthController)) return;
            if (string.IsNullOrEmpty(localPlayer.ProfileId)) return;

            _initialScanDone = true;
            RecordActiveFractures(localPlayer);
        }

        internal static void RecordActiveFractures(Player player)
        {
            if (player == null || player.IsAI) return;
            IHealthController hc = player.HealthController;
            if (hc == null) return;

            if (hc.IsBodyPartBroken(EBodyPart.RightLeg))
                RecordFracture(player, EBodyPart.RightLeg);
            if (hc.IsBodyPartBroken(EBodyPart.RightArm))
                RecordFracture(player, EBodyPart.RightArm);
        }

        internal static void RecordFracture(Player player, EBodyPart bodyPart)
        {
            if (player == null || player.IsAI) return;
            if (Singleton<GameWorld>.Instance is HideoutGameWorld) return;

            BreachFractureMask bit = ToMask(bodyPart);
            if (bit == BreachFractureMask.None) return;

            // ref: PA-01-03 — guarda contra ProfileId nulo/vazio
            string profileId = player.ProfileId;
            if (string.IsNullOrEmpty(profileId)) return;

            _historyByProfileId.TryGetValue(profileId, out BreachFractureMask current);
            BreachFractureMask next = current | bit;
            if (next != current)
            {
                _historyByProfileId[profileId] = next;
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo(
                    $"[FractureHistory] Registered {bodyPart} fracture in raid history for {profileId} (mask={next}).");
            }
        }

        internal static bool HasFractureHistory(string profileId, EBodyPart bodyPart)
        {
            if (string.IsNullOrEmpty(profileId)) return false;
            BreachFractureMask bit = ToMask(bodyPart);
            if (bit == BreachFractureMask.None) return false;
            return _historyByProfileId.TryGetValue(profileId, out BreachFractureMask mask)
                && (mask & bit) != 0;
        }

        internal static void RecordPendingBreach(Player player, bool isSprint)
        {
            if (player == null || player.IsAI) return;
            string profileId = player.ProfileId;
            if (string.IsNullOrEmpty(profileId)) return;

            _pendingBreachByProfileId[profileId] = new PendingBreach
            {
                IsSprint = isSprint,
                ExpiresAt = Time.time + PendingBreachTtlSeconds
            };
        }

        internal static bool ConsumePendingBreachIsSprint(string profileId, MovementContext ctx)
        {
            if (!string.IsNullOrEmpty(profileId) && _pendingBreachByProfileId.TryGetValue(profileId, out PendingBreach pending))
            {
                _pendingBreachByProfileId.Remove(profileId);
                if (Time.time <= pending.ExpiresAt)
                    return pending.IsSprint;
            }

            // Fallback defensivo caso o breach tenha sido iniciado sem passar por InteractWith
            return ctx != null && ctx.PreviousState != null && ctx.PreviousState.Name == EPlayerState.Sprint;
        }

        internal static Player ResolvePlayer(MovementContext ctx)
        {
            if (ctx == null) return null;
            if (TraumaState.PlayerRef != null)
                return TraumaState.PlayerRef(ctx);
            return TraumaState.PlayerField?.GetValue(ctx) as Player;
        }

        private static BreachFractureMask ToMask(EBodyPart bodyPart)
        {
            if (bodyPart == EBodyPart.RightLeg) return BreachFractureMask.RightLeg;
            if (bodyPart == EBodyPart.RightArm) return BreachFractureMask.RightArm;
            return BreachFractureMask.None;
        }
    }

    /// <summary>
    /// Captura fraturas aplicadas em runtime diretamente no ActiveHealthController (funciona mesmo
    /// se Trauma 2.0 estiver desativado).
    /// ref: ActiveHealthController.cs:4135-4141 (DoFracture) e :3369 (Player).
    /// </summary>
    [HarmonyPatch(typeof(ActiveHealthController), nameof(ActiveHealthController.DoFracture))]
    internal static class ActiveHealthControllerDoFracturePatch
    {
        [HarmonyPostfix]
        private static void Postfix(ActiveHealthController __instance, EBodyPart bodyPart)
        {
            if (__instance == null) return;
            if (bodyPart != EBodyPart.RightLeg && bodyPart != EBodyPart.RightArm) return;

            Player player = __instance.Player;
            if (player == null || player.IsAI) return;
            if (Singleton<GameWorld>.Instance is HideoutGameWorld) return;

            // Só grava se a fratura realmente foi aplicada (DoFracture é no-op em membro destruído ou DamageCoeff <= 0)
            if (__instance.IsBodyPartBroken(bodyPart))
            {
                FractureBreachHistory.RecordFracture(player, bodyPart);
            }
        }
    }

    /// <summary>
    /// Captura se o jogador estava correndo (sprint) no instante em que inicia o arrombamento de porta,
    /// pois SprintStateClass.Exit desliga IsSprintEnabled antes de BreachDoorStateClass chamar OnBreach().
    /// ref: MovementContext.cs:3058-3068 (InteractWith), SprintStateClass.cs:37-48 (Exit).
    /// </summary>
    [HarmonyPatch(typeof(MovementContext), nameof(MovementContext.InteractWith))]
    internal static class MovementContextInteractWithBreachPatch
    {
        [HarmonyPrefix]
        private static void Prefix(MovementContext __instance, WorldInteractiveObject interactiveObject, InteractionResult interactionResult)
        {
            if (__instance == null || interactionResult == null) return;
            if (interactionResult.InteractionType != EInteractionType.Breach) return;
            // ref: PA-01-01 — apenas portas entram em BreachDoorStateClass e chamam OnBreach()
            if (!(interactiveObject is Door)) return;

            Player player = FractureBreachHistory.ResolvePlayer(__instance);
            if (player == null || player.IsAI || !TraumaEngine.IsOwnedHere(player)) return;
            if (Singleton<GameWorld>.Instance is HideoutGameWorld) return;

            bool isSprint = __instance.IsSprintEnabled
                || (__instance.CurrentState != null && __instance.CurrentState.Name == EPlayerState.Sprint);
            FractureBreachHistory.RecordPendingBreach(player, isSprint);
        }
    }

    /// <summary>
    /// No instante do impacto na porta (sucesso ou falha), re-quebra perna direita (chute)
    /// ou braço direito (arrombamento correndo) caso o membro tenha histórico de fratura nesta raid.
    /// ref: MovementContext.cs:1633-1637 (OnBreach), BreachDoorStateClass.cs:57, ObservedBreachDoorState.cs:32.
    /// </summary>
    [HarmonyPatch(typeof(MovementContext), nameof(MovementContext.OnBreach))]
    internal static class MovementContextOnBreachPatch
    {
        [HarmonyPostfix]
        private static void Postfix(MovementContext __instance)
        {
            if (__instance == null) return;
            if (TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled == null
                || !TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value) return;
            if (TRLImmersiveCombatMedicinePlugin.ConfigBreachRefractureEnabled == null
                || !TRLImmersiveCombatMedicinePlugin.ConfigBreachRefractureEnabled.Value) return;
            if (Singleton<GameWorld>.Instance is HideoutGameWorld) return;

            Player player = FractureBreachHistory.ResolvePlayer(__instance);
            // Guard Fika / AP-02: ObservedBreachDoorState também chama OnBreach() em espelhos remotos;
            // ActiveHealthController garante autoridade local exclusiva, e !IsAI restringe a jogadores humanos.
            if (player == null || player.IsAI || !(player.HealthController is ActiveHealthController ahc)) return;

            string profileId = player.ProfileId;
            if (string.IsNullOrEmpty(profileId)) return;

            bool isSprint = FractureBreachHistory.ConsumePendingBreachIsSprint(profileId, __instance);
            EBodyPart targetPart = isSprint ? EBodyPart.RightArm : EBodyPart.RightLeg;

            if (!FractureBreachHistory.HasFractureHistory(profileId, targetPart)) return;
            if (!ahc.IsAlive) return;
            if (ahc.IsBodyPartBroken(targetPart) || ahc.IsBodyPartDestroyed(targetPart)) return;

            ahc.DoFracture(targetPart);
            // ref: CR-01-02 — só loga re-fratura se DoFracture realmente aplicou o efeito (ex.: DamageCoeff > 0)
            if (ahc.IsBodyPartBroken(targetPart))
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo(
                    $"[FractureHistory] Re-fractured {targetPart} on door breach (sprint={isSprint}) for {profileId}.");
            }
        }
    }
}
