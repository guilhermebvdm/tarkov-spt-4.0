using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Text;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

namespace ContinuousLoadAmmo.Utils;

/// <summary>
/// One per "give the weapon back" decision. Only referenced by the callback/coroutine below,
/// so nothing outlives the Player (raid end destroys the coroutine host).
/// </summary>
internal sealed class HandsDiagTicket
{
    public int Seq;
    public string Acao;
    public string Tipo;
    public string Evento;
    public string Mag;
    public string Reequip = "nao-chamado"; // nao-chamado | sem-resposta | ok | erro:<msg>
    public Func<string> EstadoProprio;     // cla.* — read again on every line
}

/// <summary>
/// Diagnostics only (LoadAmmoAnim backlog 002). Never changes behavior, never throws, never per-frame.
/// Log format is shared with LoadAmmoAnim's copy: [Hands-Diag:LoadAmmo] k=v ...
/// </summary>
internal static class HandsDiag
{
    private const string Tag = "[Hands-Diag:LoadAmmo]";
    private const string Origem = "ContinuousLoadAmmo";
    private const float RecheckSeconds = 1.5f;

    // LoadAmmoAnim is a separate assembly with an internal session class: resolve it once, cache the members.
    private static bool _laaResolved;
    private static MethodInfo _laaTryGet; // static PlayerSession TryGet(Player)
    private static FieldInfo _fCarga, _fAnim, _fCtrl, _fLoop, _fInicio;

    /// <summary>
    /// Snapshot before the mod gives the weapon back (fase "antes") or hands it to LoadAmmoAnim (fase "delegado").
    /// Returns null for non-local players or if anything throws; callers must tolerate null.
    /// </summary>
    public static HandsDiagTicket Begin(
        Player player,
        int seq,
        string acao,
        string tipo,
        string evento,
        string mag,
        Func<string> estadoProprio,
        string fase = "antes"
    )
    {
        try
        {
            if (player == null || !player.IsYourPlayer) return null;
            var ticket = new HandsDiagTicket
            {
                Seq = seq,
                Acao = acao,
                Tipo = tipo,
                Evento = evento,
                Mag = mag,
                EstadoProprio = estadoProprio,
            };
            Emit(player, ticket, fase);
            return ticket;
        }
        catch (Exception ex)
        {
            ContinuousLoadAmmo.LogSource?.LogDebug($"{Tag} Begin falhou: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Callback for TrySetLastEquippedWeapon. A null ticket gives a null callback, which is exactly
    /// what the call sites passed before (callback?.Invoke is a no-op).
    /// </summary>
    public static Callback ReequipCallback(HandsDiagTicket ticket)
    {
        if (ticket == null) return null;
        ticket.Reequip = "sem-resposta";
        return new Callback(res =>
        {
            try
            {
                ticket.Reequip = res.Failed ? "erro:" + Clean(res.Error) : "ok";
                ContinuousLoadAmmo.LogSource?.LogInfo(
                    $"{Tag} origem={Origem} #{ticket.Seq} fase=reequip acao={ticket.Acao} resultado={ticket.Reequip}"
                );
            }
            catch
            {
                // diagnostics must never break the action
            }
        });
    }

    /// <summary>
    /// Second snapshot 1.5 s (real time) later. The coroutine is hosted on the Player, so it dies
    /// silently with it (raid end / destroy) — no log, no throw.
    /// </summary>
    public static void ScheduleAfter(Player player, HandsDiagTicket ticket)
    {
        if (ticket == null || player == null) return;
        try
        {
            player.StartCoroutine(AfterRoutine(player, ticket));
        }
        catch (Exception ex)
        {
            ContinuousLoadAmmo.LogSource?.LogDebug($"{Tag} ScheduleAfter falhou: {ex.Message}");
        }
    }

    private static IEnumerator AfterRoutine(Player player, HandsDiagTicket ticket)
    {
        yield return new WaitForSecondsRealtime(RecheckSeconds);
        if (player == null) yield break;
        try
        {
            Emit(player, ticket, "depois-1.5s");
            var alive = player.HealthController != null && player.HealthController.IsAlive;
            // ref: Assembly-CSharp/EFT/Player.cs:25040 — HandsIsEmpty is false for a null controller
            if (alive && (player.HandsController == null || player.HandsIsEmpty))
            {
                ContinuousLoadAmmo.LogSource?.LogWarning($"{Tag} origem={Origem} #{ticket.Seq} MÃO VAZIA após {ticket.Acao}");
            }
        }
        catch (Exception ex)
        {
            ContinuousLoadAmmo.LogSource?.LogDebug($"{Tag} AfterRoutine falhou: {ex.Message}");
        }
    }

    private static void Emit(Player player, HandsDiagTicket t, string fase)
    {
        var sb = new StringBuilder(512);
        sb.Append(Tag).Append(" origem=").Append(Origem).Append(" #").Append(t.Seq)
            .Append(" fase=").Append(fase).Append(" acao=").Append(t.Acao).Append(" tipo=").Append(t.Tipo);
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
        if (t.Mag != null) sb.Append(" mag=").Append(t.Mag);
        if (fase != "antes" && fase != "delegado") sb.Append(" reequip=").Append(t.Reequip);
        sb.Append(' ').Append(SafeEstado(t)).Append(' ').Append(LaaEstado(player));
        ContinuousLoadAmmo.LogSource?.LogInfo(sb.ToString());
    }

    private static string SafeEstado(HandsDiagTicket t)
    {
        try
        {
            return t.EstadoProprio != null ? t.EstadoProprio() : "cla=n/d";
        }
        catch
        {
            return "cla=n/d";
        }
    }

    private static string LaaEstado(Player player)
    {
        try
        {
            if (!_laaResolved)
            {
                _laaResolved = true;
                var type = AppDomain
                    .CurrentDomain.GetAssemblies()
                    .SelectMany(a =>
                    {
                        try
                        {
                            return a.GetTypes();
                        }
                        catch
                        {
                            return Array.Empty<Type>();
                        }
                    })
                    .FirstOrDefault(t => t.FullName == "Manimal.LoadAmmoAnim.Patches.LoadAmmoAnimState");
                _laaTryGet = type?.GetMethod("TryGet", BindingFlags.Public | BindingFlags.Static);
            }

            if (_laaTryGet == null) return "laa=ausente";
            var s = _laaTryGet.Invoke(null, new object[] { player });
            if (s == null) return "laa=sem-sessao";

            if (_fCarga == null)
            {
                var t = s.GetType();
                _fCarga = t.GetField("LoadingCount");
                _fAnim = t.GetField("IsOurAnimation");
                _fCtrl = t.GetField("ActiveController");
                _fLoop = t.GetField("LoopCoroutine");
                _fInicio = t.GetField("SessionStartedAt");
            }

            var inicio = (float)_fInicio.GetValue(s);
            return "laa.carga=" + _fCarga.GetValue(s)
                + " laa.anim=" + _fAnim.GetValue(s)
                + " laa.ctrl=" + (_fCtrl.GetValue(s) != null)
                + " laa.loop=" + (_fLoop.GetValue(s) != null)
                + " laa.idade=" + (inicio > 0f ? (Time.realtimeSinceStartup - inicio).ToString("0.0") + "s" : "n/a");
        }
        catch
        {
            return "laa=n/d";
        }
    }

    private static string Eventos(Player player)
    {
        var list = player.InventoryController.List_0; // ref: Assembly-CSharp/TraderControllerClass.cs:465
        if (list == null) return "n/d";
        if (list.Count == 0) return "[]";

        var sb = new StringBuilder("[");
        for (var i = 0; i < list.Count; i++)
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
        try
        {
            var o = get();
            v = o == null ? "null" : Clean(o.ToString());
        }
        catch
        {
            v = "n/d";
        }
        sb.Append(' ').Append(key).Append('=').Append(v);
    }

    private static string Clean(string s) => string.IsNullOrEmpty(s) ? "" : s.Replace(' ', '_');
}
