using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Manimal.LoadAmmoAnim.Patches;
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace Manimal.LoadAmmoAnim.Diagnostics
{
    // one per "give the weapon back" action. only referenced by the callback/coroutine
    // below, so nothing outlives the Player (raid end destroys the coroutine host).
    internal sealed class HandsDiagTicket
    {
        public int Seq;
        public string Acao;
        public string Evento;                  // null unless an abnormal path
        public string Reequip = "nao-chamado"; // nao-chamado | sem-resposta | ok | erro:<msg>
    }

    // diagnostics only (backlog 002). never changes behavior, never throws, never per-frame.
    // log format is shared with SPT-ContinuousLoadAmmo's copy: [Hands-Diag:LoadAmmo] k=v ...
    internal static class HandsDiag
    {
        private const string Tag = "[Hands-Diag:LoadAmmo]";
        private const string Origem = "LoadAmmoAnim";
        private const float RecheckSeconds = 1.5f;
        private const float BlockLogIntervalSeconds = 1f;

        // CLA is a separate assembly: resolve its controller once and cache the members.
        private static bool _claResolved;
        private static PropertyInfo _claInstance;
        private static PropertyInfo _claIsActive;

        // snapshot BEFORE the mod gives the weapon back. returns null for non-local players
        // or if anything throws; callers must tolerate null.
        public static HandsDiagTicket Begin(Player player, string acao, string evento = null)
        {
            try
            {
                if (player == null || !player.IsYourPlayer) return null;
                var session = LoadAmmoAnimState.Get(player);
                var ticket = new HandsDiagTicket { Seq = ++session.DiagSeq, Acao = acao, Evento = evento };
                Emit(player, ticket, "antes");
                return ticket;
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogDebug($"{Tag} Begin falhou: {ex.Message}");
                return null;
            }
        }

        // callback for TrySetLastEquippedWeapon. null ticket -> null callback, which is exactly
        // what the call sites passed before (callback?.Invoke is a no-op).
        public static Callback ReequipCallback(HandsDiagTicket ticket)
        {
            if (ticket == null) return null;
            ticket.Reequip = "sem-resposta";
            return new Callback(res =>
            {
                try
                {
                    ticket.Reequip = res.Failed ? "erro:" + Clean(res.Error) : "ok";
                    Plugin.LogSource?.LogInfo(
                        $"{Tag} origem={Origem} #{ticket.Seq} fase=reequip acao={ticket.Acao} resultado={ticket.Reequip}");
                }
                catch { }
            });
        }

        // second snapshot 1.5 s (real time) after the request. the coroutine is hosted on the
        // Player, so it dies silently with it (raid end / destroy) — no log, no throw.
        public static void ScheduleAfter(Player player, HandsDiagTicket ticket)
        {
            if (ticket == null || player == null) return;
            try { player.StartCoroutine(AfterRoutine(player, ticket)); }
            catch (Exception ex) { Plugin.LogSource?.LogDebug($"{Tag} ScheduleAfter falhou: {ex.Message}"); }
        }

        private static IEnumerator AfterRoutine(Player player, HandsDiagTicket ticket)
        {
            yield return new WaitForSecondsRealtime(RecheckSeconds);
            if (player == null) yield break;
            try
            {
                Emit(player, ticket, "depois-1.5s");
                bool vivo = player.HealthController != null && player.HealthController.IsAlive;
                // ref: Assembly-CSharp/EFT/Player.cs:25040 — HandsIsEmpty is false for a null controller
                if (vivo && (player.HandsController == null || player.HandsIsEmpty))
                    Plugin.LogSource?.LogWarning($"{Tag} origem={Origem} #{ticket.Seq} MÃO VAZIA após {ticket.Acao}");
            }
            catch (Exception ex) { Plugin.LogSource?.LogDebug($"{Tag} AfterRoutine falhou: {ex.Message}"); }
        }

        // ClaSetEmptyHandsPatch swallowed a SetEmptyHands because our session is IsLoading.
        // throttled: at most one line per second per player.
        public static void LogSetEmptyHandsBloqueado(Player player, PlayerSession session)
        {
            try
            {
                if (player == null || !player.IsYourPlayer || session == null) return;
                float now = Time.realtimeSinceStartup;
                if (now - session.DiagLastBlockLogAt < BlockLogIntervalSeconds) return;
                session.DiagLastBlockLogAt = now;
                var sb = new StringBuilder(192);
                sb.Append(Tag).Append(" origem=").Append(Origem).Append(" evento=SetEmptyHands-bloqueado");
                AppendSessao(sb, player);
                Plugin.LogSource?.LogInfo(sb.ToString());
            }
            catch { }
        }

        private static void Emit(Player player, HandsDiagTicket t, string fase)
        {
            var sb = new StringBuilder(512);
            sb.Append(Tag).Append(" origem=").Append(Origem).Append(" #").Append(t.Seq)
              .Append(" fase=").Append(fase).Append(" acao=").Append(t.Acao).Append(" tipo=carga");
            if (t.Evento != null) sb.Append(" evento=").Append(t.Evento);

            // ref: Assembly-CSharp/EFT/Player.cs:20033 (AbstractHandsController.Item)
            Add(sb, "hands", () => player.HandsController?.GetType().Name);
            Add(sb, "item", () => Desc(player.HandsController?.Item));
            // ref: Assembly-CSharp/EFT/Player.cs:25471
            Add(sb, "ultimaArma", () => Desc(player.LastEquippedWeaponOrKnifeItem));
            // ref: Assembly-CSharp/EFT/Player.cs:24878, :24341
            Add(sb, "buffer", () => player.IsInBufferZone);
            Add(sb, "bufferManipula", () => player.CanManipulateWithHandsInBufferZone);
            // ref: Assembly-CSharp/EFT/Player.cs:25452, :25465
            Add(sb, "proc", () => player.ProcessStatus);
            Add(sb, "pend", () => player.AbstractProcess_0?.GetType().Name);
            // ref: Assembly-CSharp/TraderControllerClass.cs:476, :465
            Add(sb, "trocaArma", () => player.InventoryController.IsChangingWeapon);
            Add(sb, "eventos", () => Eventos(player));
            // ref: Assembly-CSharp/EFT/Player.cs:24894 + EFT.ItemInHandSubsystem/ILeftHandController.cs:9
            Add(sb, "maoEsq.inAction", () => player.LeftHandController?.InAction);
            // ref: Assembly-CSharp/EFT/MovementContext.cs:1404
            Add(sb, "animInter", () => player.MovementContext.IsAnimatorInteractionOn);
            // ref: Assembly-CSharp/EFT/Player.cs:25469
            Add(sb, "estadoOk", () => player.StateIsSuitableForHandInput);
            Add(sb, "vivo", () => player.HealthController.IsAlive);
            if (fase != "antes") sb.Append(" reequip=").Append(t.Reequip);
            AppendSessao(sb, player);
            Plugin.LogSource?.LogInfo(sb.ToString());
        }

        private static void AppendSessao(StringBuilder sb, Player player)
        {
            var s = LoadAmmoAnimState.TryGet(player);
            if (s == null)
            {
                sb.Append(" laa=sem-sessao");
            }
            else
            {
                sb.Append(" laa.carga=").Append(s.LoadingCount)
                  .Append(" laa.anim=").Append(s.IsOurAnimation)
                  .Append(" laa.ctrl=").Append(s.ActiveController != null)
                  .Append(" laa.loop=").Append(s.LoopCoroutine != null)
                  .Append(" laa.idade=").Append(s.SessionStartedAt > 0f
                      ? (Time.realtimeSinceStartup - s.SessionStartedAt).ToString("0.0") + "s"
                      : "n/a");
            }
            sb.Append(' ').Append(ClaEstado());
        }

        private static string ClaEstado()
        {
            try
            {
                if (!ContinuousLoadAmmoCompat.IsInstalled) return "cla=ausente";
                if (!_claResolved)
                {
                    _claResolved = true;
                    var type = AppDomain.CurrentDomain.GetAssemblies()
                        .SelectMany(a => { try { return a.GetTypes(); } catch { return Array.Empty<Type>(); } })
                        .FirstOrDefault(t => t.FullName == "ContinuousLoadAmmo.Controllers.LoadAmmoController");
                    _claInstance = type?.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
                    _claIsActive = type?.GetProperty("IsActive", BindingFlags.Public | BindingFlags.Instance);
                }
                if (_claInstance == null || _claIsActive == null) return "cla=n/d";
                var inst = _claInstance.GetValue(null, null);
                return inst == null ? "cla=sem-controller" : "cla.ativo=" + _claIsActive.GetValue(inst, null);
            }
            catch { return "cla=n/d"; }
        }

        private static string Eventos(Player player)
        {
            var list = player.InventoryController.List_0; // ref: Assembly-CSharp/TraderControllerClass.cs:465
            if (list == null) return "n/d";
            if (list.Count == 0) return "[]";
            var sb = new StringBuilder("[");
            for (int i = 0; i < list.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(list[i]?.GetType().Name ?? "null");
            }
            return sb.Append(']').ToString();
        }

        // Item.ShortName is a localization key, so use the template's internal _name + Id.
        private static string Desc(Item item)
        {
            if (item == null) return null;
            return Clean(item.Template?._name ?? item.TemplateId) + "/" + Clean(item.Id.ToString());
        }

        private static void Add(StringBuilder sb, string key, Func<object> get)
        {
            string v;
            try { var o = get(); v = o == null ? "null" : Clean(o.ToString()); }
            catch { v = "n/d"; }
            sb.Append(' ').Append(key).Append('=').Append(v);
        }

        private static string Clean(string s) => string.IsNullOrEmpty(s) ? "" : s.Replace(' ', '_');
    }
}
