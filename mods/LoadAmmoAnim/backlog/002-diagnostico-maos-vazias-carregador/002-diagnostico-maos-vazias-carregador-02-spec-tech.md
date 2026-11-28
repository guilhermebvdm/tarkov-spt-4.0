# 002 — diagnostico-maos-vazias-carregador · Spec Técnica

**Mod:** LoadAmmoAnim (escopo cruzado: também altera `SPT-ContinuousLoadAmmo`)
**Spec funcional:** [002-diagnostico-maos-vazias-carregador-01-spec.md](002-diagnostico-maos-vazias-carregador-01-spec.md)
**Criado:** 2026-10-24

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`. Grafo MCP (`graphify-eft`) indisponível nesta sessão (conexão fechada) — a navegação foi por leitura direta + Grep; cada linha abaixo foi lida no `.cs`.

**Contexto consultado:** memória LoadAmmoAnim (snapshot v1.8.14, sem pendências) e SPT-ContinuousLoadAmmo (v1.1.15, sem pendências); `docs/technical/spt-antipatterns.md` (gatilho "sempre"); `spt4-items-inventory-hideout.md` não disparado (nenhuma estrutura de item é criada/alterada — só leitura de tipos de evento do inventário).

## 1. Estratégia

**Zero patch Harmony novo, zero mudança de comportamento.** O diagnóstico é uma classe estática `HandsDiag` por mod (duas cópias, uma por assembly — os mods são DLLs separadas e não compartilham código) chamada a partir de **pontos de devolução da arma que já existem** nos dois mods. Cada ponto ganha: (1) um snapshot "antes", (2) um callback de resultado no `TrySetLastEquippedWeapon` (hoje chamado com `callback = null` ou default — `callback?.Invoke(result)` torna `null` e lambda equivalentes, [Player.cs:L31800-L31817](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31800)), (3) uma coroutine no próprio `Player` que, 1,5 s depois (tempo real), loga o snapshot "depois" e, se a mão estiver vazia, a linha `MÃO VAZIA`.

Alternativas descartadas:
- **Patch Harmony em `Player.TrySetLastEquippedWeapon`/`TryProceed`/`SetItemInHands` para logar tudo.** Capturaria também chamadas de outros mods e do jogo (ruído, risco AP-02/AP-07) e contradiz "diagnóstico só dos nossos pontos". O `TryProceed` retorna em silêncio com `_leftHandController.InAction` ([Player.cs:L32015-L32018](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L32015)) — não dá para logar de dentro sem patch; o snapshot de 1,5 s com `resultado=sem-resposta` + `maoEsq=True` cobre o caso sem patch.
- **Lib compartilhada entre os dois mods.** Cria dependência de carga entre plugins; cópia de ~150 linhas é mais barata e isolada.
- **ConfigEntry para ligar/desligar.** Proibido pelo pedido; o volume é limitado (§7).

**Desvios do pedido (PA-01-07)** — para conferência de quem pediu:
- `Item (ShortName/Id)` → `Template._name` + `Id`: `Item.ShortName` devolve a *chave de localização* (`Item.cs:394`), ilegível no log.
- `_leftHandController.InAction` "via reflection com fallback" → propriedade **pública** `Player.LeftHandController` (`Player.cs:24894`): sem reflection; qualquer falha vira `n/d`.
- Campos acrescentados ao formato: `origem`, `#N` (casa antes/depois), `tipo=carga|descarga`, `evento=` (caminhos anormais), `vivo=`, `mag=` e `laa.*`/`cla.*`.
- Casos acrescentados: `fase=delegado` (CLA deixa a devolução com o LAA), `evento=sem-devolucao:*` (CLA saiu sem devolver — PA-01-02), `evento=controller-nulo-sem-devolucao` e `evento=falha-no-spawn` (LAA).

Mapeamento de `acao` (valores fixos `encher|cancelar|interrompido`; campo extra `tipo=carga|descarga`):

| Mod | Ponto | `acao` |
|---|---|---|
| LAA | `AnimLoop`: `!IsLoading` (sem CLA, ou CLA com 0,3 s ocioso) | `encher` se o carregador da sessão está cheio, senão `cancelar` |
| LAA | `AnimLoop`: próximo carregador banido / terminal "cheio" | `encher` |
| LAA | falha no spawn do controller (`catch`) / controller nulo | `interrompido` (+ `evento=`) |
| LAA | `ClaTrySetLastEquippedWeaponPatch` derruba a animação | `interrompido` (linha única, `evento=teardown-a-pedido-do-CLA`) |
| CLA | `SetPlayerStateRoutine(false)` (fim da operação) | `encher` se a operação atingiu o alvo (carga: `Count ≥ alvo`; descarga: `Count ≤ alvo`), senão `interrompido`; `tipo` pelo evento de início |
| CLA | `StopLoading()` público (inventário fechado, hotkey, etc.) | `cancelar` |
| CLA | `StopLoadingOnHandsChange` | `interrompido` |
| CLA | saída **sem** devolver (inventário aberto no `StopLoading`; `HandsController == null` em qualquer um dos dois pontos) | herda a `acao` do ponto; `evento=sem-devolucao:inventario-aberto` ou `maos-null` |

> Decisão para a review: para descarga concluída o valor `encher` significa "operação concluída normalmente"; o campo `tipo=descarga` desambigua. Mantém o conjunto fechado de 3 valores pedido.

## 2. Pontos de patch

Nenhum patch novo. Pontos do **Assembly lidos** pelo snapshot (todos `public`, acesso direto, sem reflection — checados no `.cs`):

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`Player.cs:L25040`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25040) `HandsIsEmpty => HandsController is EmptyHandsController` | leitura | **`HandsController == null` NÃO conta como vazio** — detectar "mão vazia" como `HandsController == null \|\| HandsIsEmpty` |
| [`Player.cs:L20033`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L20033) `AbstractHandsController.Item => GetItem()` | leitura | item nas mãos |
| [`Player.cs:L25471`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25471) `LastEquippedWeaponOrKnifeItem` (setter ignora não-arma/faca) | leitura | arma que o reequip tentará puxar |
| [`Player.cs:L24878`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L24878) `IsInBufferZone`; [`L24341`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L24341) `CanManipulateWithHandsInBufferZone` | leitura | trava de `SetItemInHands` ([`L31910-L31919`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31910)); nota: `TrySetLastEquippedWeapon` **não** checa buffer ([`L31800`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31800)), mas `RevealWeapon` ([`L31722`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31722)) depende dele |
| [`Player.cs:L25452-L25463`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25452) `ProcessStatus`; [`L25465`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25465) `AbstractProcess_0` | leitura | `Scheduled`/`Internal` fazem o próximo `Process` ir para fila/ser descartado ([`L22462-L22488`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L22462)) |
| [`TraderControllerClass.cs:L465-L476`](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L465) `List_0`, `IsChangingWeapon` (`GEventArgs10`/`GEventArgs9`) | leitura | recusa de [`SetItemInHands`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31910); `Player.InventoryController` é `InventoryController : GClass3384 : TraderControllerClass` ([`InventoryController.cs:L13`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/InventoryController.cs#L13), `GClass3384.cs:L5`) |
| [`Player.cs:L24894`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L24894) `LeftHandController` (público) → [`ILeftHandController.InAction`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.ItemInHandSubsystem/ILeftHandController.cs#L9) | leitura | `TryProceed` retorna **em silêncio** com `InAction` ([`L32015`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L32015)). O campo `_leftHandController` é `protected` ([`L24420`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L24420)), mas a propriedade pública dispensa reflection (melhor que o fallback pedido) |
| [`MovementContext.cs:L1404`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1404) `IsAnimatorInteractionOn` | leitura | |
| [`Player.cs:L25469`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25469) `StateIsSuitableForHandInput` | leitura | |
| [`Player.cs:L31800-L31817`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31800) `TrySetLastEquippedWeapon(bool, Callback)` | chamada existente | passa a receber callback de log; assinatura/`ModulePatch` `ClaTrySetLastEquippedWeaponPatch` inalterados |
| [`Player.cs:L31832-L31842`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31832) `method_129` | contexto | se `LastEquippedWeaponOrKnifeItem` for nulo/fora de alcance e `equipFirstAvaliableOnFail=true`, cai em `SetFirstAvailableItem` ([`L31818`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31818)) — `ultimaArma=null` no snapshot sinaliza esse ramo |
| [`Player.cs:L31695-L31702`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31695) `TrySaveLastItemInHands` | contexto | só sobrescreve se há item nas mãos; nunca limpa |

Tudo conferido no dump (8.683 tipos; `types-index.json` não necessário: todos os `.cs` estavam em disco).

## 3. Novas propriedades F12 (BepInEx)

Nenhuma (proibido pelo pedido). `PROPRIEDADES.md` dos dois mods não muda.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `mods/LoadAmmoAnim/modded/LoadAmmoAnimClient/Diagnostics/HandsDiag.cs` | CRIAR | helper (ticket, snapshot, callback de reequip, coroutine de 1,5 s, linha de sessão presa, leitura reflexiva do CLA) |
| `mods/LoadAmmoAnim/modded/LoadAmmoAnimClient/Patches/LoadAmmoAnimDriver.cs` | MODIFICAR | `PlayerSession` +3 campos; `OnLoadingStarted` grava `SessionStartedAt`; `PlayPutawayThenRestore` +param `diagAcao`; 4 chamadores passam `acao`; `CreateAndSpawnBundleController` (controller nulo + `catch`) |
| `mods/LoadAmmoAnim/modded/LoadAmmoAnimClient/Patches/ContinuousLoadAmmoCompatPatches.cs` | MODIFICAR | `ClaSetEmptyHandsPatch` loga bloqueio (throttle 1/s); `ClaTrySetLastEquippedWeaponPatch` loga teardown |
| `mods/LoadAmmoAnim/modded/Directory.Build.props` | MODIFICAR | `ModVersion` 1.8.16 → 1.8.17 |
| `mods/SPT-ContinuousLoadAmmo/modded/Utils/HandsDiag.cs` | CRIAR | helper equivalente; lê a sessão do LAA por reflection (tipo/membros em cache) |
| `mods/SPT-ContinuousLoadAmmo/modded/Controllers/LoadAmmoController.cs` | MODIFICAR | `StopLoading` → `StopLoadingInternal(acao)`; `SetPlayerState/Routine` recebem `acao/tipo/mag`; `LoadingStart` grava `tipo/alvo`; 2 pontos de `TrySetLastEquippedWeapon` instrumentados; `StopLoadingOnHandsChange` usa `"interrompido"`; contador `_diagSeq` por instância |
| `mods/SPT-ContinuousLoadAmmo/modded/ContinuousLoadAmmo.cs`, `ContinuousLoadAmmo.csproj`, `mods/SPT-ContinuousLoadAmmo/mod.json` | MODIFICAR | versão 1.1.15 → 1.1.16 (3 fontes em sincronia, exigência do `/compile-mod`) |

Nenhuma mudança em `mods/FIKA/`, HandsAreNotBusy ou outros mods. `original/` intocado.

## 5. Stubs de código

### 5.1 `mods/LoadAmmoAnim/modded/LoadAmmoAnimClient/Diagnostics/HandsDiag.cs`

```csharp
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Text;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Manimal.LoadAmmoAnim.Patches;
using UnityEngine;

namespace Manimal.LoadAmmoAnim.Diagnostics
{
    // one per "devolver a arma" action. lives only inside the callbacks/coroutine that
    // reference it, so nothing outlives the Player (raid end destroys the coroutine host).
    internal sealed class HandsDiagTicket
    {
        public int Seq;
        public string Acao;
        public string Evento;                 // null unless an abnormal path
        public string Reequip = "nao-chamado"; // nao-chamado | sem-resposta | ok | erro:<msg>
    }

    // diagnostics only (item 002). never changes behavior, never throws, never per-frame.
    // format is shared with SPT-ContinuousLoadAmmo's copy: [Hands-Diag:LoadAmmo] k=v ...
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
        // (AP-02) or if anything throws; callers must tolerate null.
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

        // callback for TrySetLastEquippedWeapon. null ticket -> null callback, which is
        // exactly what the call sites passed before (callback?.Invoke is a no-op).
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

        // second snapshot 1.5 s (real time) after the request. the coroutine is hosted on
        // the Player, so it dies silently with it (raid end / death) — no log, no throw.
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
                if (vivo && (player.HandsController == null || player.HandsIsEmpty)) // ref: Player.cs:25040 (null is NOT "empty")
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
                var sb = new StringBuilder(160);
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
                      ? (Time.realtimeSinceStartup - s.SessionStartedAt).ToString("0.0") + "s" : "n/a");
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
            var list = player.InventoryController.List_0; // ref: TraderControllerClass.cs:465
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

        // ShortName is a localization key, so use the template's internal _name + Id.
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
```

### 5.2 `LoadAmmoAnimDriver.cs` — deltas

```csharp
// PlayerSession (L48-83): +
public float SessionStartedAt;          // set on the 0->1 edge, diag only
public int DiagSeq;                     // pairs "antes"/"depois"
public float DiagLastBlockLogAt = -10f; // throttle for the SetEmptyHands-blocked line

// LoadAmmoAnimState.OnLoadingStarted (L126-139), inside the 0->1 edge block:
s.SessionStartedAt = Time.realtimeSinceStartup;

// CreateAndSpawnBundleController (L281-286): controller == null — hands were already dropped
// and nobody restores them on this path today (diagnose only, do NOT add a restore here).
if (controller == null)
{
    Plugin.LogSource?.LogError("[LoadAmmoAnim] smethod_1 returned null controller.");
    session.IsOurAnimation = false;
    HandsDiag.ScheduleAfter(player, HandsDiag.Begin(player, "interrompido", "controller-nulo-sem-devolucao"));
    return;
}

// catch (L338-341):
if (player != null && player.HandsIsEmpty)
{
    var diag = HandsDiag.Begin(player, "interrompido", "falha-no-spawn");
    player.TrySetLastEquippedWeapon(true, HandsDiag.ReequipCallback(diag));
    HandsDiag.ScheduleAfter(player, diag);
}

// PlayPutawayThenRestore (L428-458): new optional parameter
internal static IEnumerator PlayPutawayThenRestore(Player player, LoadAmmoBundleController controller, string diagAcao = "interrompido")
{
    ...
    if (!(player.HandsController is Player.FirearmController))
    {
        var diag = HandsDiag.Begin(player, diagAcao);
        player.TrySetLastEquippedWeapon(true, HandsDiag.ReequipCallback(diag)); // was (true, null)
        HandsDiag.ScheduleAfter(player, diag);
    }
}

// AnimLoop callers (L568, L575, L603, L638):
//   !IsLoading branches:  PlayPutawayThenRestore(player, controller, EndAcao(sessionMag))
//   banned-next-mag / terminal-full branches: PlayPutawayThenRestore(player, controller, "encher")
private static string EndAcao(MagazineItemClass mag) =>
    mag != null && mag.Count >= mag.MaxCount ? "encher" : "cancelar";
```

`StopBundleAnim` (remote, L493-496) continua chamando sem `diagAcao`; `Begin` devolve `null` (não é `IsYourPlayer`) e o comportamento é idêntico.

### 5.3 `ContinuousLoadAmmoCompatPatches.cs` — deltas

```csharp
// ClaSetEmptyHandsPatch.Prefix (L42-48)
if (!__instance.IsYourPlayer) return true;
var session = LoadAmmoAnimState.TryGet(__instance);
if (session != null && session.IsLoading)
{
    HandsDiag.LogSetEmptyHandsBloqueado(__instance, session); // never throws
    return false;                                              // unchanged
}
return true;

// ClaTrySetLastEquippedWeaponPatch.Prefix (L100-108), before StopAnimationInstantly:
HandsDiag.Begin(__instance, "interrompido", "teardown-a-pedido-do-CLA"); // single line, no "depois"
```

### 5.4 `mods/SPT-ContinuousLoadAmmo/modded/Utils/HandsDiag.cs`

Cópia de 5.1 (`Emit` — com `vivo` —, `Add`, `Desc`, `Eventos`, `Clean`, `AfterRoutine` e `ScheduleAfter` idênticos; log por `ContinuousLoadAmmo.LogSource`). Namespace `ContinuousLoadAmmo.Utils`, `Origem = "ContinuousLoadAmmo"`. **O que difere:**

```csharp
internal sealed class HandsDiagTicket
{
    public int Seq;
    public string Acao, Tipo, Evento, Mag;
    public string Reequip = "nao-chamado";
    public Func<string> EstadoProprio;   // cla.* — lido de novo a cada linha, dentro de try/catch
}

// seq vem da instância do controller (_diagSeq), não de estático: morre no Dispose.
// fase = "antes" (snapshot antes de devolver) | "delegado" (CLA deixou a devolução com o LAA)
public static HandsDiagTicket Begin(Player player, int seq, string acao, string tipo, string evento,
    string mag, Func<string> estadoProprio, string fase = "antes")
{
    try
    {
        if (player == null || !player.IsYourPlayer) return null;   // AP-02
        var t = new HandsDiagTicket { Seq = seq, Acao = acao, Tipo = tipo, Evento = evento, Mag = mag, EstadoProprio = estadoProprio };
        Emit(player, t, fase);
        return t;
    }
    catch (Exception ex) { ContinuousLoadAmmo.LogSource?.LogDebug($"{Tag} Begin falhou: {ex.Message}"); return null; }
}

public static Callback ReequipCallback(HandsDiagTicket ticket)   // idêntico ao do LAA
{
    if (ticket == null) return null;
    ticket.Reequip = "sem-resposta";
    return new Callback(res =>
    {
        try
        {
            ticket.Reequip = res.Failed ? "erro:" + Clean(res.Error) : "ok";
            ContinuousLoadAmmo.LogSource?.LogInfo(
                $"{Tag} origem={Origem} #{ticket.Seq} fase=reequip acao={ticket.Acao} resultado={ticket.Reequip}");
        }
        catch { }
    });
}

// Emit: cabeçalho e sufixo diferentes do LAA
//   head:  $"{Tag} origem={Origem} #{t.Seq} fase={fase} acao={t.Acao} tipo={t.Tipo}" + (t.Evento != null ? " evento=" + t.Evento : "")
//   tail:  (t.Mag != null ? " mag=" + t.Mag : "") + (fase != "antes" && fase != "delegado" ? " reequip=" + t.Reequip : "")
//          + " " + SafeEstado(t) + " " + LaaEstado(player)
private static string SafeEstado(HandsDiagTicket t)
{
    try { return t.EstadoProprio != null ? t.EstadoProprio() : "cla=n/d"; }
    catch { return "cla=n/d"; }
}

// estado da sessão do LoadAmmoAnim, lido por reflection (outro assembly, classe internal). Cache estático de metadados.
private static bool _laaResolved;
private static MethodInfo _laaTryGet;                              // static PlayerSession TryGet(Player)
private static FieldInfo _fCarga, _fAnim, _fCtrl, _fLoop, _fInicio; // da classe runtime da sessão

private static string LaaEstado(Player player)
{
    try
    {
        if (!_laaResolved)
        {
            _laaResolved = true;
            var type = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => { try { return a.GetTypes(); } catch { return Array.Empty<Type>(); } })
                .FirstOrDefault(t => t.FullName == "Manimal.LoadAmmoAnim.Patches.LoadAmmoAnimState");
            _laaTryGet = type?.GetMethod("TryGet", BindingFlags.Public | BindingFlags.Static);
        }
        if (_laaTryGet == null) return "laa=ausente";
        var s = _laaTryGet.Invoke(null, new object[] { player });
        if (s == null) return "laa=sem-sessao";
        if (_fCarga == null)
        {
            var t = s.GetType();
            _fCarga = t.GetField("LoadingCount"); _fAnim = t.GetField("IsOurAnimation");
            _fCtrl = t.GetField("ActiveController"); _fLoop = t.GetField("LoopCoroutine");
            _fInicio = t.GetField("SessionStartedAt");
        }
        float ini = (float)_fInicio.GetValue(s);
        return "laa.carga=" + _fCarga.GetValue(s) + " laa.anim=" + _fAnim.GetValue(s)
             + " laa.ctrl=" + (_fCtrl.GetValue(s) != null) + " laa.loop=" + (_fLoop.GetValue(s) != null)
             + " laa.idade=" + (ini > 0f ? (Time.realtimeSinceStartup - ini).ToString("0.0") + "s" : "n/a");
    }
    catch { return "laa=n/d"; }
}
```

### 5.5 `mods/SPT-ContinuousLoadAmmo/modded/Controllers/LoadAmmoController.cs` — código concreto

```csharp
// --- novos campos (instância; morrem no Dispose) ---
private int _diagSeq;
private string _diagTipo = "carga";
private int _diagAlvo = -1;   // Count alvo da operação em curso (erro aqui só troca o rótulo de acao)

// --- LoadingStart: dentro dos dois cases existentes (linhas existentes mantidas) ---
case GEventArgs7 loadEvent:
    if (loadEvent.TargetItem is not MagazineItemClass loadMagazine || loadEvent.Item is not AmmoItemClass ammo) { return; }
    _magazine = loadMagazine;
    _diagTipo = "carga";
    _diagAlvo = loadMagazine.Count + loadEvent.LoadCount;          // ref: LoadAmmoController.cs:460 (LoadCount já usado)
    _isReachable = IsAtReachablePlace(_magazine, ammo);
    OnStartLoading?.Invoke(loadEvent.LoadTime, loadEvent.LoadCount, 0);
    break;
case GEventArgs8 unloadEvent:
    _magazine = unloadEvent.FromItem;
    _diagTipo = "descarga";
    _diagAlvo = unloadEvent.StartCount - unloadEvent.UnloadCount;  // ref: LoadAmmoController.cs:465
    _isReachable = IsAtReachablePlace(_magazine);
    OnStartLoading?.Invoke(unloadEvent.UnloadTime, unloadEvent.UnloadCount, unloadEvent.StartCount);
    break;

// --- StopLoading: assinatura pública inalterada ---
public void StopLoading() => StopLoadingInternal("cancelar");

private void StopLoadingInternal(string diagAcao)
{
    _magazinePresetLoader.CancelMagPresetLoading();
    PlayerInventoryController.StopProcesses();

    if (_stateCoroutine != null && _player != null)
    {
        _player.StopCoroutine(_stateCoroutine);   // mata a rotina de fim que restauraria a arma (PA-01-02)
        _stateCoroutine = null;
    }

    if (_player?.MovementContext != null)
    {
        _player.MovementContext.RemoveStateSpeedLimit(ESpeedLimit.BarbedWire);
        _player.MovementContext.SetPhysicalCondition(EPhysicalCondition.SprintDisabled, false);

        bool hasLoadAmmoAnim = IsLoadAmmoAnimActiveOrPending(_player);
        if (!hasLoadAmmoAnim && _player.HandsIsEmpty && !IsInventoryOpened)
        {
            DiagDevolve(diagAcao, _diagTipo, null);               // era: _player.TrySetLastEquippedWeapon();
        }
        else if (hasLoadAmmoAnim)
        {
            DiagDelegado(diagAcao, _diagTipo, null);
        }
        else
        {
            DiagSemDevolucao(diagAcao, _diagTipo, null);          // silencioso se as mãos seguram algo
        }
    }
}

// StopLoadingOnHandsChange:  StopLoading();  ->  StopLoadingInternal("interrompido");

// --- LoadingEnd: decide a acao ANTES de ResetLoading() limpar _magazine ---
private void LoadingEnd()
{
    string acao = DiagFimAcao(out string mag);
    SetPlayerState(false, acao, _diagTipo, mag);
    ResetLoading();
    OnEndLoading?.Invoke();
}

private string DiagFimAcao(out string mag)
{
    mag = null;
    try
    {
        if (_magazine == null) return "interrompido";   // fim de carga alheia ou segundo LoadingEnd (hipótese 3)
        mag = _magazine.Count + "/" + _magazine.MaxCount;
        bool done = _diagTipo == "descarga" ? _magazine.Count <= _diagAlvo : _magazine.Count >= _diagAlvo;
        return _diagAlvo >= 0 && done ? "encher" : "interrompido";
    }
    catch { return "interrompido"; }
}

// --- SetPlayerState / rotina: 3 parâmetros novos, só usados no ramo de fim ---
private void SetPlayerState(bool startAnim, string diagAcao = null, string diagTipo = null, string diagMag = null)
{
    // corpo existente, trocando apenas a criação da coroutine:
    _stateCoroutine = _player.StartCoroutine(SetPlayerStateRoutine(startAnim, diagAcao, diagTipo, diagMag));
}

private System.Collections.IEnumerator SetPlayerStateRoutine(bool startAnim, string diagAcao, string diagTipo, string diagMag)
{
    // ramo startAnim e espera de 0,8 s inalterados; no ramo de fim, depois do filtro MultiSelect/preset:
    bool hasLoadAmmoAnim = IsLoadAmmoAnimActiveOrPending(_player);
    if (!hasLoadAmmoAnim && _player.HandsIsEmpty)
    {
        DiagDevolve(diagAcao ?? "interrompido", diagTipo ?? "carga", diagMag);   // era: _player.TrySetLastEquippedWeapon();
    }
    else if (hasLoadAmmoAnim)
    {
        DiagDelegado(diagAcao ?? "interrompido", diagTipo ?? "carga", diagMag);
    }
    else
    {
        DiagSemDevolucao(diagAcao ?? "interrompido", diagTipo ?? "carga", diagMag);
    }
    _player.MovementContext.RemoveStateSpeedLimit(ESpeedLimit.BarbedWire);        // inalterado
}

// --- helpers (privados; nunca lançam; nunca alteram o fluxo) ---
private string DiagEstado() =>
    "cla.ativo=" + IsActive + " cla.preset=" + _magazinePresetLoader.PresetLoaderIsActive + " cla.coroutine=" + (_stateCoroutine != null);

private void DiagDevolve(string acao, string tipo, string mag)
{
    var t = HandsDiag.Begin(_player, ++_diagSeq, acao, tipo, null, mag, DiagEstado);   // snapshot "antes"
    _player.TrySetLastEquippedWeapon(true, HandsDiag.ReequipCallback(t));              // t == null -> callback null (= comportamento anterior)
    HandsDiag.ScheduleAfter(_player, t);
}

private void DiagDelegado(string acao, string tipo, string mag)
{
    var t = HandsDiag.Begin(_player, ++_diagSeq, acao, tipo, "delegado=LoadAmmoAnim", mag, DiagEstado, "delegado");
    HandsDiag.ScheduleAfter(_player, t);   // sem reequip: quem devolve é o LAA
}

private void DiagSemDevolucao(string acao, string tipo, string mag)
{
    try
    {
        bool maosNull = _player.HandsController == null;
        if (!maosNull && !_player.HandsIsEmpty) return;   // mãos seguram algo: nada a diagnosticar
        string motivo = maosNull ? "maos-null" : "inventario-aberto";
        var t = HandsDiag.Begin(_player, ++_diagSeq, acao, tipo, "sem-devolucao:" + motivo, mag, DiagEstado);
        HandsDiag.ScheduleAfter(_player, t);
    }
    catch { }
}
```

`DiagDevolve` roda `TrySetLastEquippedWeapon` mesmo que `Begin` devolva `null` (`HandsDiag` nunca lança). `HandsIsEmpty` com `HandsController == null` continua falso, então a decisão de *quando* restaurar não muda.

## 6. Fluxo de dados

```
Fim da carga/descarga ──► (CLA) LoadMagazineStartPatch.Postfix: await Task → OnLoadingEnd ──► LoadAmmoController.LoadingEnd
        │                                                     └► SetPlayerStateRoutine(false): espera 0,8 s [LoadAmmoController.cs:542]
        │                                                          ├─ LAA ativo/pendente ─► linha "delegado" + "depois-1.5s"
        │                                                          └─ mãos vazias        ─► Begin("antes") ─► TrySetLastEquippedWeapon(cb) ─► ScheduleAfter
        │
        └► (LAA) Class1204.Start Postfix: ContinueWith → OnLoadingEnded (LoadingCount--)
                 AnimLoop (por frame, já existente): !IsLoading / mag cheio ─► PlayPutawayThenRestore(acao)
                                                      DestroyController ─► Begin("antes") ─► TrySetLastEquippedWeapon(cb) ─► ScheduleAfter

TrySetLastEquippedWeapon [Player.cs:31800] ─► TryProceed [:32003] ─► (retorna mudo se mão esquerda InAction [:32015])
                                           ─► Process.method_0 [:22462] ─► None: executa | Scheduled: fila/descarta | Internal+scheduled: descarta
callback(result) ─► "fase=reequip resultado=ok|erro:<msg>"        (se nunca vier: "depois" traz reequip=sem-resposta)
+1,5 s (WaitForSecondsRealtime, coroutine no Player) ─► "depois-1.5s" ─► mão nula/EmptyHands ─► "MÃO VAZIA após <acao>"

SetEmptyHands bloqueado [ContinuousLoadAmmoCompatPatches.cs:46] ─► evento=SetEmptyHands-bloqueado laa.idade=<s>  (≤1 linha/s)
```

Leitura do log (insumo para o fix seguinte): comparar `ultimaArma`, `buffer`, `proc/pend`, `trocaArma/eventos`, `maoEsq.inAction`, `reequip` e `laa.*` entre "antes" e "depois" — a causa é o campo que ficou travado.

## 7. Riscos e dependências

- **Volume de log:** por ação, por mod: "antes" + "reequip" + "depois" (+ `MÃO VAZIA`) ≤ 4 linhas; `delegado`: 2 linhas; bloqueio de `SetEmptyHands`: ≤ 1/s. Nada por frame (o `AnimLoop` por frame já existente não ganhou código novo; só o ramo terminal chama `Begin`).
- **`SetEmptyHands` bloqueado é chamado por `ClaSetEmptyHandsPatch` em toda tentativa** (`Player.cs:31704`, usado por `HideWeapon`/BTR/escada): custo extra só quando bloqueia (throttle por `Time.realtimeSinceStartup`).
- **Reflection cruzada LAA↔CLA:** o `Type.GetTypes()` por todos os assemblies roda **uma vez** por processo (cache `_claResolved`/`_laaResolved`, `static` de campo) — o código existente (`IsLoadAmmoAnimActiveOrPending`) faz a varredura a **cada** chamada; deliberadamente não tocado (não é escopo). Se os membros mudarem de nome, o campo sai `n/d` sem exceção.
- **Sem alteração de ordem:** o `TrySetLastEquippedWeapon` continua sendo chamado exatamente nos mesmos pontos/condições; o `Begin` roda antes e só lê; o callback só escreve string e loga.
- **Falso positivo de `MÃO VAZIA` no caso `delegado`:** o CLA espera 0,8 s e o LAA ainda pode estar no put-away (até 1,5 s + 0,3 s). Ler junto com as linhas `origem=LoadAmmoAnim` do mesmo instante.
- **Achados da leitura (hipóteses para ler o log, sem alterar nada nesta rodada):**
  1. `CreateAndSpawnBundleController` com `smethod_1 == null` ([LoadAmmoAnimDriver.cs:281-286]) deixa as mãos soltas (`DropCurrentController` + `DestroyController` já rodaram) e **nenhum** restore acontece nesse ramo; coberto por `evento=controller-nulo-sem-devolucao`.
  2. Se o callback de `DropCurrentController` nunca disparar, `TryStart` já pôs `IsOurAnimation = true` ([LoadAmmoAnimDriver.cs:240]) sem loop/controller: o CLA passa a "delegar" para sempre (`IsLoadAmmoAnimActiveOrPending` via `AnyIsOurAnimation`). Assinatura no log: `laa.anim=True laa.ctrl=False laa.loop=False` crescendo em `laa.idade`.
  3. `LoadMagazineStartPatch.OnLoadingEnd`/`UnloadMagazineStartPatch.OnLoadingEnd` são eventos **estáticos** disparados por qualquer `PlayerInventoryController` (bots/outros jogadores Fika), sem filtro de jogador local; um fim de carga alheio agenda o `TrySetLastEquippedWeapon` do jogador local após 0,8 s ([LoadAmmoController.cs:542-557]). `_magazine == null` nesse caso → `acao=interrompido`, `mag=` ausente.
  4. `HandsIsEmpty` é falso para `HandsController == null` (`Player.cs:25040`): CLA não devolve a arma se o controller estiver nulo — e `StopLoading` com inventário aberto também não devolve e ainda mata a rotina de fim ([LoadAmmoController.cs:329-333, :341]); ambos cobertos por `evento=sem-devolucao:*` (`DiagSemDevolucao`).
  5. Duas devoluções quase simultâneas (LAA + CLA) caem em `Process.method_0` com `ProcessStatus == Scheduled` e o segundo pedido pode ser descartado ([Player.cs:22471-22479]); aparecem como dois pares com `proc=Scheduled`.
  6. **Corrida em `LoadingCount` (PA-01-04):** `__result?.ContinueWith(_ => OnLoadingEnded(player))` ([LoadAmmoAnimDriver.cs:726]) não escolhe scheduler, então `--LoadingCount` ([:141-146]) pode rodar em thread de pool concorrendo com o `++` da main ([:132]); contagem presa em `>0` mantém `IsLoading` verdadeiro, faz o `ClaSetEmptyHandsPatch` engolir `SetEmptyHands` e impede o `AnimLoop` de ver `!IsLoading`. Assinatura no log: `laa.carga>=1` no snapshot "depois" com `proc=None`, `eventos=[]` e nenhuma carga em andamento.
- **Compatibilidade de API (PA-01-06):** nenhuma assinatura `public`/`protected` muda em nenhum dos dois mods — `LoadAmmoController.StopLoading()` continua público com a mesma assinatura (delega a `StopLoadingInternal`); `PlayPutawayThenRestore` é `internal` (parâmetro opcional novo); `LoadAmmoAnimState`/`PlayerSession` (internal, lidos por reflection pelo CLA) só ganham campos.
- **`delegado` ≠ fim da cadeia (PA-01-05):** a linha `fase=delegado` significa "o CLA terminou a operação e deixou a devolução com o LAA". Se o próximo `LoadingStart` ocorrer depois dos 0,8 s da rotina, o log mostra `delegado` seguido de nova carga: é cadeia, não fim.
- **Dependências/ordem de carga:** LAA e CLA não se referenciam em compile-time; nada muda. Se um dos dois não estiver instalado o campo do outro sai `ausente`.
- **Fika:** nenhum pacote novo; `IsYourPlayer` filtra jogadores remotos e bots; observadores (`StartBundleAnim`/`StopBundleAnim`) não chamam `Begin` com efeito.

## 8. Checklist de implementação

- [x] LAA: criar `Diagnostics/HandsDiag.cs` (5.1).
- [x] LAA: `PlayerSession` +3 campos; `OnLoadingStarted` grava `SessionStartedAt`.
- [x] LAA: `PlayPutawayThenRestore` com `diagAcao` + chamada instrumentada; 4 chamadores em `AnimLoop` passam a `acao`; `EndAcao`.
- [x] LAA: instrumentar `CreateAndSpawnBundleController` (controller nulo e `catch`).
- [x] LAA: `ClaSetEmptyHandsPatch` (bloqueio) e `ClaTrySetLastEquippedWeaponPatch` (teardown) — retorno dos prefixes inalterado.
- [x] LAA: bump `Directory.Build.props` → 1.8.17.
- [x] CLA: criar `Utils/HandsDiag.cs` (5.4).
- [x] CLA: `LoadAmmoController` — `StopLoadingInternal`, `_diagTipo/_diagAlvo`, `LoadingEnd` com `acao`, rotina com `acao/tipo/mag`, `DiagDevolve/DiagDelegado/DiagSemDevolucao/DiagEstado`, `StopLoadingOnHandsChange` → `"interrompido"`.
- [x] CLA: bump 1.1.15 → 1.1.16 em `ContinuousLoadAmmo.cs`, `.csproj`, `mod.json`.
- [x] Diff completo (`git status` árvore inteira): somente os arquivos acima; nenhum em `mods/FIKA/` ou outros mods.
- [x] `/compile-mod LoadAmmoAnim` e `/compile-mod SPT-ContinuousLoadAmmo` **sem `--install`**; 0 erros.
- [ ] Validação in-raid pelo usuário (AP-06): encher carregador e achar as linhas `[Hands-Diag:LoadAmmo]` em `BepInEx/LogOutput.log`.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | Nenhum estado de raid novo fora de objetos já raid-scoped: `DiagSeq/SessionStartedAt/DiagLastBlockLogAt` ficam em `PlayerSession`, que `ClearAllSessions()` zera em `RaidStartBundleWarmPatch` (`LoadAmmoAnimDriver.cs:811`); `_diagSeq/_diagTipo/_diagAlvo` são campos de instância de `LoadAmmoController`, descartado em `Dispose` (`LoadAmmoController.cs:405`). Coroutine de 1,5 s hospedada no `Player` (morre com ele). Caches de reflection são metadados de tipo (sem referência a `Player`). Sem subscrição de evento nova. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | `Begin`/`LogSetEmptyHandsBloqueado` retornam se `!player.IsYourPlayer`; `ClaSetEmptyHandsPatch` já filtra (`ContinuousLoadAmmoCompatPatches.cs:44`); CLA só cria `LoadAmmoController` para `iPlayer.IsYourPlayer` (`RegisterPlayerPatch.cs:23`). |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | N/A | Nenhum patch novo. Alvos existentes (`Player.SetEmptyHands`, `TrySetLastEquippedWeapon`) são métodos não-virtuais de `Player` (`Player.cs:31704`, `:31800`) e já estavam patcheados/chamados. Membros lidos são públicos e **não** ofuscados (`ProcessStatus`, `HandsController`, `LeftHandController`…); os ofuscados `AbstractProcess_0`/`List_0` são só lidos e cada `Add(...)` tem try/catch → `n/d` em build diferente. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Nenhuma mutação de estado do jogo: só leitura + o mesmo `TrySetLastEquippedWeapon` (API canônica) já usado, agora com callback. O callback não retorna nada ao jogo. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | §1/§7: `AfterRoutine` é coroutine no `Player` → destruída com ele (`if (player == null) yield break` antes de qualquer log); `ClearAllSessions` a cada `OnGameStarted`; sem estático acumulando. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhum `ConfigEntry` (pedido do usuário). Ambiguidade semântica tratada: valores de `acao` fechados (§1) e `encher` para descarga concluída (decisão marcada para a review). |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | ✅ | O diagnóstico não chama métodos patcheados. A chamada a `TrySetLastEquippedWeapon` é a mesma de antes (o prefixo `ClaTrySetLastEquippedWeaponPatch` já retorna cedo porque `IsOurAnimation=false` nesse ponto). `HandsDiag` só lê propriedades. |
| 8 | Flags/caches validados contra o contexto atual após troca — AP-08 | ✅ | O ticket é por ação (identidade `Seq`); nada é reaproveitado entre ações. `_diagAlvo/_diagTipo` regravados em cada `LoadingStart`; `DiagFimAcao` trata `_magazine == null`. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump; "não existe" conferido no `types-index.json` — AP-09 | ✅ | §2: cada linha lida diretamente em `Player.cs`, `TraderControllerClass.cs`, `ILeftHandController.cs`, `MovementContext.cs`, `InventoryController.cs`; `Item.ShortName` é chave de localização (`Item.cs:394`) → usado `Template._name`+`Id`. Compilação confirmará `Callback`/`Result.Failed/Error` (usados em `Climbable Ladders PlayerLadderController.cs:573`). |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote novo nem alteração dos `AmmoLoading*Packet`; nenhum envio de rede. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-24 | Spec técnica criada via `/create-technical-spec` |
| 2026-10-24 | Resolução da review 01 (`/review-technical-spec`): PA-01-01…08 aplicados (linhas corrigidas, `sem-devolucao`, stubs concretos, hipótese 6, `vivo`, desvios do pedido) |
| 2026-10-24 | Implementado via `/code-mod` e compilado via `/compile-mod` (sem `--install`); falta só a validação in-raid pelo usuário (AP-06) |
