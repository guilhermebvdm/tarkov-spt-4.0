using System;
using System.Collections;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using HarmonyLib;
using TRLImmersiveCombatMedicine.Trauma;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Gerencia o saque (Search) de um JOGADOR desmaiado pelo ICM (somente jogadores, nunca bots):
    /// 1. Abre a tela de loot nativa via Player.Interact + ShowInventoryScreenLoot (mesmo padrão do ReviveInteractable do Fika);
    /// 2. Monitora o alvo enquanto o inventário está aberto e fecha automaticamente se o alvo acordar, morrer ou sair de alcance;
    /// 3. Bloqueia a remoção/movimentação da arma ativa nas mãos do desmaiado (HandsController.Item e seus anexos/carregador)
    ///    via FaintedHeldWeaponLockPatch sem mexer no HandsController nem criar Process&lt;&gt;.
    /// </summary>
    internal static class FaintedLootGuard
    {
        private const float MaxLootDistanceSqr = 4.0f * 4.0f;

        internal static Player ActiveLootTarget { get; private set; }
        private static Coroutine _watchCoroutine;

        internal static bool IsPlayerFainted(Player target)
        {
            if (target == null || target.IsAI) return false;
            if (target.HealthController == null || !target.HealthController.IsAlive) return false;

            string id = target.ProfileId;
            if (string.IsNullOrEmpty(id)) return false;

            return (TraumaState.BlackoutTimers.TryGetValue(id, out float until) && Time.time < until)
                || TraumaState.FaintedPlayerIds.Contains(id);
        }

        internal static void BeginLoot(GamePlayerOwner owner, Player target)
        {
            if (owner == null || owner.Player == null || target == null) return;
            if (!IsPlayerFainted(target)) return;
            if (target.InventoryController == null) return;

            var localPlayer = owner.Player;
            if (localPlayer == target) return;
            if (localPlayer.HealthController == null || !localPlayer.HealthController.IsAlive) return;

            localPlayer.SaveInteractionRayInfo();
            localPlayer.Interact(target.InventoryController, delegate (IResult result)
            {
                if (result.Failed) return;
                if (owner == null || owner.Player == null || target == null) return;
                if (!IsPlayerFainted(target)) return;
                var rootItem = target.InventoryController?.RootItem as CompoundItem;
                if (rootItem == null) return;

                ClearWatchOnly();
                ActiveLootTarget = target;

                owner.ShowInventoryScreenLoot(rootItem, OnLootScreenClosed);
                localPlayer.StatisticsManager?.OnInteractWithLootContainer(rootItem);

                var runner = TRLImmersiveCombatMedicinePlugin.Instance;
                if (runner != null)
                {
                    _watchCoroutine = runner.StartCoroutine(WatchTargetRoutine(owner, target));
                }
            });
        }

        private static IEnumerator WatchTargetRoutine(GamePlayerOwner owner, Player target)
        {
            // Aguarda 1 frame para a tela InventoryScreen concluir a abertura antes de vigiar
            yield return null;

            while (ActiveLootTarget == target)
            {
                bool shouldClose = false;

                if (owner == null || owner.Player == null || target == null)
                {
                    shouldClose = true;
                }
                else if (!IsPlayerFainted(target))
                {
                    shouldClose = true;
                }
                else if (owner.Player.HealthController == null || !owner.Player.HealthController.IsAlive)
                {
                    shouldClose = true;
                }
                else
                {
                    float distSqr = (owner.Player.Position - target.Position).sqrMagnitude;
                    if (distSqr > MaxLootDistanceSqr)
                    {
                        shouldClose = true;
                    }
                }

                if (shouldClose)
                {
                    TryCloseInventory(owner);
                    Clear();
                    yield break;
                }

                yield return null;
            }
        }

        private static void TryCloseInventory(GamePlayerOwner owner)
        {
            try
            {
                if (owner != null && CurrentScreenSingletonClass.Instance.CheckCurrentScreen(EEftScreenType.Inventory))
                {
                    owner.CloseInventoryIfOpen();
                }
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[FaintedLoot] Falha ao fechar tela de inventário: {ex.Message}");
            }
        }

        private static void OnLootScreenClosed()
        {
            Clear();
        }

        private static void ClearWatchOnly()
        {
            if (_watchCoroutine != null && TRLImmersiveCombatMedicinePlugin.Instance != null)
            {
                try { TRLImmersiveCombatMedicinePlugin.Instance.StopCoroutine(_watchCoroutine); }
                catch { }
            }
            _watchCoroutine = null;
        }

        internal static void Clear()
        {
            ClearWatchOnly();
            ActiveLootTarget = null;
        }

        /// <summary>
        /// Verifica se <paramref name="candidate"/> é o próprio <paramref name="heldItem"/>
        /// ou um filho contido dentro dele (ex.: carregador, mira ou acessório na arma em mãos).
        /// </summary>
        internal static bool IsSameOrChildOf(Item candidate, Item heldItem)
        {
            if (candidate == null || heldItem == null) return false;

            Item cur = candidate;
            for (int depth = 0; depth < 16 && cur != null; depth++)
            {
                if (ReferenceEquals(cur, heldItem)) return true;
                cur = cur.Parent?.Container?.ParentItem;
            }

            return false;
        }
    }

    /// <summary>
    /// Gate universal de inventário (TraderControllerClass.CheckItemAction):
    /// enquanto o jogador local estiver vasculhando um jogador desmaiado, bloqueia qualquer
    /// operação (mover, equipar, dropar, descarregar) sobre a arma ativa nas mãos do desmaiado
    /// e seus anexos/carregador, liberando todo o resto do inventário (mochila, rig, bolsos, etc.).
    /// </summary>
    [HarmonyPatch(typeof(TraderControllerClass), nameof(TraderControllerClass.CheckItemAction))]
    internal static class FaintedHeldWeaponLockPatch
    {
        [HarmonyPostfix]
        static void Postfix(TraderControllerClass __instance, Item item, ref GStruct155 __result)
        {
            if (__result.Failed || item == null) return;

            var target = FaintedLootGuard.ActiveLootTarget;
            if (target == null) return;

            var heldItem = target.HandsController?.Item;
            if (heldItem == null) return;

            if (FaintedLootGuard.IsSameOrChildOf(item, heldItem))
            {
                __result = new GClass1561(item, GClass3380.GetRootItem(__instance.ParentItem));
            }
        }
    }
}
