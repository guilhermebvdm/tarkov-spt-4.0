using System;
using System.Collections;
using System.Text;
using EFT;
using EFT.InventoryLogic;
using TRLImmersiveCombatMedicine.Trauma;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Helpers
{
    /// <summary>
    /// Diagnóstico SOMENTE-LEITURA da trava de mãos pós-cura (etiqueta comum aos mods: [Hands-Diag:ICM]).
    /// Nunca altera comportamento: só lê estado e loga. Só jogador local (IsYourPlayer) e só cura em SI MESMO.
    /// Nada por frame além de UMA comparação de referência (TickSelfMeds); log só em eventos.
    /// Todo caminho público tem try/catch — o diagnóstico nunca pode quebrar a cura.
    /// ref: Assembly-CSharp/EFT/Player.cs:22462-22488 (Process), :31713-31726 (Hide/RevealWeapon),
    ///      :31910-31919 (SetItemInHands), :32003-32018 (TryProceed — retorna calado se LeftHand.InAction).
    /// </summary>
    internal static class HandsDiag
    {
        private const string Tag = "[Hands-Diag:ICM]";
        private const float AfterDelay = 1.5f;

        // Rastreio do MedsController de uso NATIVO em si mesmo (borda de entrada/saída das mãos)
        private static Item _selfItem;
        private static string _selfName;
        private static bool _selfIsAlly;          // latch: o MedsController apareceu durante cura de aliado → não é auto-cura
        private static readonly StringBuilder _sb = new StringBuilder(512);

        /// <summary>Chamar 1x por Update. Barato: uma comparação de tipo/referência. Detecta o FIM do uso
        /// nativo de item médico em si mesmo (MedsController saiu das mãos) e agenda os 2 snapshots.</summary>
        internal static void TickSelfMeds(MonoBehaviour host, Player p, bool allyHealInProgress)
        {
            try
            {
                if (p == null || !p.IsYourPlayer) return;

                var meds = p.HandsController as Player.MedsController;
                if (meds != null)
                {
                    if (!ReferenceEquals(meds.Item, _selfItem))
                    {
                        _selfItem = meds.Item;
                        _selfName = SafeName(meds.Item);
                        _selfIsAlly = false;
                    }
                    if (allyHealInProgress || Medical.MedicHealPatch.BandAidHealActive) _selfIsAlly = true;
                    return;
                }

                if (_selfItem == null) return;

                Item item = _selfItem;
                string name = _selfName;
                bool ally = _selfIsAlly;
                _selfItem = null;
                _selfName = null;
                _selfIsAlly = false;
                if (ally) return; // cura de aliado: fora do escopo desta rodada

                // O mod não dirige este fim (uso nativo): não dá pra distinguir concluída/cancelada/interrompida
                // aqui — registra o que é observável (item ainda na mochila? = não consumido por completo).
                string fim = "indeterminado(nativo) itemNaMochila=" + (item.CurrentAddress != null);
                SnapshotEnd(host, p, name, fim, maoVaziaEsperada: false);
            }
            catch (Exception ex)
            {
                _selfItem = null;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"{Tag} TickSelfMeds: {ex.Message}");
            }
        }

        /// <summary>O mod terminou a ação por conta própria (ex.: EmergencyDropSelf): evita o log duplicado do Tick.</summary>
        internal static void MarkSelfEndHandled()
        {
            _selfItem = null;
            _selfName = null;
            _selfIsAlly = false;
        }

        /// <summary>Snapshot "fim" imediato + agenda o de +1.5 s (e a linha MÃO VAZIA se aplicável).</summary>
        internal static void SnapshotEnd(MonoBehaviour host, Player p, string acao, string fim, bool maoVaziaEsperada)
        {
            try
            {
                if (p == null || !p.IsYourPlayer) return;
                Snapshot(p, "fim", acao, fim);
                if (host != null) host.StartCoroutine(After(p, acao, fim, maoVaziaEsperada));
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"{Tag} SnapshotEnd: {ex.Message}");
            }
        }

        private static IEnumerator After(Player p, string acao, string fim, bool maoVaziaEsperada)
        {
            yield return new WaitForSeconds(AfterDelay);
            try
            {
                if (p == null) yield break;
                Snapshot(p, "+1.5s", acao, fim);
                if (p.HealthController != null && p.HealthController.IsAlive && p.HandsController == null)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning(
                        $"{Tag} MÃO VAZIA após {acao}" + (maoVaziaEsperada ? " (esperado neste caminho: o mod não reequipa a arma — fix-02)" : " (INESPERADO)"));
                }
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"{Tag} After: {ex.Message}");
            }
        }

        /// <summary>Resultado do callback do SetInHands do mod (único Process&lt;&gt; criado pelo mod hoje — HealRoutine).</summary>
        internal static void LogSetInHandsCallback(Player p, string acao, string error)
        {
            try
            {
                if (p == null || !p.IsYourPlayer) return;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                    $"{Tag} callback SetInHands acao={acao} resultado={(string.IsNullOrEmpty(error) ? "ok" : "erro:" + error)} procStatus={p.ProcessStatus}");
            }
            catch { }
        }

        /// <summary>Detecta Process&lt;&gt; criado pelo mod sem callback depois de N s (Scheduled preso).</summary>
        internal static void WatchProcessCallback(MonoBehaviour host, Player p, Func<bool> confirmed, float seconds, string acao)
        {
            try
            {
                if (host == null || p == null || !p.IsYourPlayer) return;
                host.StartCoroutine(WatchRoutine(p, confirmed, seconds, acao));
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"{Tag} WatchProcessCallback: {ex.Message}");
            }
        }

        private static IEnumerator WatchRoutine(Player p, Func<bool> confirmed, float seconds, string acao)
        {
            yield return new WaitForSeconds(seconds);
            try
            {
                if (p == null || confirmed()) yield break;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning(
                    $"{Tag} Process<> SetInHands SEM callback após {seconds:F1}s acao={acao} procStatus={p.ProcessStatus} (Scheduled preso se igual a Scheduled)");
                Snapshot(p, "sem-callback", acao, "n/a");
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"{Tag} WatchRoutine: {ex.Message}");
            }
        }

        internal static void Snapshot(Player p, string fase, string acao, string fim)
        {
            try
            {
                var hc = p.HandsController;
                var inv = p.InventoryController;
                var proc = p.AbstractProcess_0;

                _sb.Length = 0;
                _sb.Append(Tag).Append(" fase=").Append(fase)
                   .Append(" acao=").Append(acao).Append(" fim=").Append(fim)
                   .Append(" hands=").Append(hc != null ? hc.GetType().Name : "null")
                   .Append(" handsItem=").Append(hc != null ? SafeName(hc.Item) : "null")
                   .Append(" ultArma=").Append(SafeName(p.LastEquippedWeaponOrKnifeItem))
                   .Append(" bufferZone=").Append(p.IsInBufferZone)
                   .Append(" podeManipBuffer=").Append(p.CanManipulateWithHandsInBufferZone)
                   .Append(" procStatus=").Append(p.ProcessStatus)
                   .Append(" procPendente=").Append(proc != null ? proc.GetType().Name : "nao")
                   .Append(" trocandoArma=").Append(inv != null ? inv.IsChangingWeapon.ToString() : "?")
                   .Append(" eventosInv=[").Append(InvEvents(inv)).Append("]")
                   .Append(" leftHandInAction=").Append(LeftInAction(p))
                   .Append(" animInteraction=").Append(p.MovementContext != null ? p.MovementContext.IsAnimatorInteractionOn.ToString() : "?")
                   .Append(" estadoOkMao=").Append(p.StateIsSuitableForHandInput)
                   .Append(" desmaiado=").Append(TraumaState.BlackoutTimers.ContainsKey(p.ProfileId));
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(_sb.ToString());
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"{Tag} Snapshot: {ex.Message}");
            }
        }

        private static string SafeName(Item item)
        {
            if (item == null) return "null";
            try { return item.ShortName.Localized() + "(" + item.TemplateId + ")"; }
            catch { return item.GetType().Name; }
        }

        private static string LeftInAction(Player p)
        {
            try { return p.LeftHandController != null ? p.LeftHandController.InAction.ToString() : "null"; }
            catch { }
            try
            {
                // fallback por reflection no campo protegido (nome estável desde o 3.x)
                var f = HarmonyLib.AccessTools.Field(typeof(Player), "_leftHandController");
                var lh = f?.GetValue(p);
                if (lh == null) return "null";
                var prop = HarmonyLib.AccessTools.Property(lh.GetType(), "InAction");
                return prop != null ? prop.GetValue(lh, null).ToString() : "?";
            }
            catch { return "?"; }
        }

        private static string InvEvents(TraderControllerClass inv)
        {
            try
            {
                if (inv == null) return "?";
                var list = inv.List_0;
                if (list == null || list.Count == 0) return "";
                var sb = new StringBuilder();
                for (int i = 0; i < list.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(list[i] != null ? list[i].GetType().Name : "null");
                }
                return sb.ToString();
            }
            catch { return "?"; }
        }
    }
}
