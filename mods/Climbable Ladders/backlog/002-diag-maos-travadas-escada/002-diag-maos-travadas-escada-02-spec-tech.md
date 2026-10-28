# 002 — diag-maos-travadas-escada · Spec Técnica

**Mod:** Climbable Ladders
**Spec funcional:** [002-diag-maos-travadas-escada-01-spec.md](002-diag-maos-travadas-escada-01-spec.md)
**Criado:** 2026-10-24

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`.

**Contexto consultado:** memória do mod (`mods/Climbable Ladders/memory/sessions.md`, snapshot bep 1.0.7 — sem pendência 🔴; Sessões 2 e 3 já tentaram corrigir "Busy Hands" via CR-01-01..03 e o bug persiste) · `docs/technical/spt-antipatterns.md` (AP-01..AP-11) · demais docs de `docs/technical/` sem gatilho (sem pacote FIKA, sem item/inventário/hideout, sem `GClass` citado).

## 1. Estratégia

**Sem patch Harmony.** O mod já controla o ciclo de saída da escada em `PlayerLadderController` (`OnDestroy` → `SafeRestoreWeapon` → corrotina `RestoreWeaponWhenReady`). O diagnóstico é uma classe nova, `LadderHandsDiag` (uma instância por ação de escada), chamada por **pontos de instrumentação** inseridos nesse fluxo. Nenhuma linha de lógica existente muda de ordem, tempo ou condição; só se adicionam chamadas `diag?.…` e atribuições de um campo `string` (`diagExitReason`).

Alternativas descartadas:
- *Patch Postfix em `Player.TrySetLastEquippedWeapon`* — pegaria também chamadas de outros mods (HANB, ICM) e exigiria filtro; o fluxo do próprio mod é ponto único e já tem o contexto (`acao`).
- *`Update()` polling do estado das mãos* — proibido pelo pedido ("nada por frame").
- *`ConfigEntry` para ligar/desligar* — fora de escopo (pedido explícito).

**Duas fases de snapshot "antes"** (decisão desta spec, ver §7): `fim-acao` (em `OnDestroy`, estado real no instante em que o jogador larga a escada) e `pre-normalizacao` (logo antes de `IsInBufferZone = false`/`EnsureHandsReadyForEquip`, depois da espera de até 3 s por vaulting/interação). O pedido exige "ANTES das normalizações"; como a espera de até 3 s pode alterar o estado entre os dois instantes, registram-se ambos (custo: 1 linha a mais por saída).

**Classificação de `acao`** (a lista do pedido tem 6 valores; o código precisa de uma regra determinística). `motivo` (cru) é logado junto, para nunca perder a verdade:

| `motivo` (onde é marcado) | `acao` |
|---|---|
| `topo` — `TryExit` true com `inputDir > 0` | `saiu-topo` |
| `base` — `TryExit` true com `inputDir < 0` | `saiu-base` |
| `space` — `Input.GetKeyUp(Space)` e `dh >= +0,5 m` | `subiu` |
| `space` e `dh <= -0,5 m` | `desceu` |
| `space` e `\|dh\| < 0,5 m` (ou `dh` indisponível) | `caiu` (soltou a escada sem ter avançado) |
| `ladder-nula`, `erro-transicao`, `morte`, ausente (destruído por fora, ex.: `Plugin.OnDestroy`) | `interrompido` |

`dh` = altura na escada no momento da saída menos a altura registrada no `Init` (m, com sinal).

## 2. Pontos de patch

Não há patch Harmony. Pontos de **leitura/instrumentação** (todos reconferidos no dump em 2026-10-24):

| Alvo (Assembly) | Uso no diagnóstico |
|---|---|
| [`Player.cs:31713-31726`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31713) | `HideWeapon()` salva a arma, `SetEmptyHands`, liga `IsInBufferZone`; `RevealWeapon()` desliga e chama `TrySetLastEquippedWeapon` |
| [`Player.cs:31800-31814`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31800) | `TrySetLastEquippedWeapon(bool, Callback)`: `method_129(Last)` ⇒ `TryProceed`; senão `SetFirstAvailableItem`. **Não checa `IsInBufferZone`**; o `callback` só dispara via `TryProceed`/`SetFirstAvailableItem` |
| [`Player.cs:31910-31919`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31910) | `SetItemInHands` (teclas de arma): recusa e loga `"error null take to hands"` se `CheckAction` falha, `IsChangingWeapon`, ou `IsInBufferZone && !CanManipulateWithHandsInBufferZone` |
| [`Player.cs:32003-32018`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L32003) | `TryProceed` retorna **em silêncio** (sem chamar o callback) se `_leftHandController.InAction` ⇒ origem do timeout de 3 s |
| [`Player.cs:22462-22491`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L22462) | `Process…method_0`: `ProcessStatus` `Scheduled` ⇒ pedido vai a `AbstractProcess_0` ou é descartado (`Skip`); `Internal` + `scheduled` ⇒ descartado. Também `:22457`: descarta se a mão já tem o mesmo item |
| [`Player.cs:24341`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L24341) | campo público `CanManipulateWithHandsInBufferZone` |
| [`Player.cs:24420`/`:24894`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L24894) | `_leftHandController` (protected) e propriedade **pública** `LeftHandController` ⇒ [`ILeftHandController.InAction`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.ItemInHandSubsystem/ILeftHandController.cs#L9). Reflection só como fallback |
| [`Player.cs:24878`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L24878) | `IsInBufferZone { get; set; }` |
| [`Player.cs:25040`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25040) | `HandsIsEmpty => HandsController is EmptyHandsController` |
| [`Player.cs:25173`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25173) / [`:25469`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25469) | `CurrentStateName`; `StateIsSuitableForHandInput` |
| [`Player.cs:25452-25465`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25452) | `ProcessStatus` (setter chama `InventoryController.UpdateLockedStatus()`), `AbstractProcess_0` |
| [`Player.cs:25471-25482`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25471) | `LastEquippedWeaponOrKnifeItem` (setter ignora o que não for `Weapon`/`KnifeItemClass`) |
| [`Player.cs:25372`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25372) | `IsYourPlayer` ⇒ filtro do jogador local |
| [`TraderControllerClass.cs:465-476`](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L465) | `List_0` (`List<GEventArgs1>`) e `IsChangingWeapon = List_0.Any(x is GEventArgs10 \|\| x is GEventArgs9)`; `GEventArgs1.Item` usado em `:1079` |
| [`MovementContext.cs:1404`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1404) | `IsAnimatorInteractionOn => PlayerAnimator_1.IsInteractionOn()` |
| [`BufferInnerZone.cs:420/453/555`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.BufferZone/BufferInnerZone.cs#L420), [`BTRVehicle.cs:444/475`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Vehicle/BTRVehicle.cs#L444) | **Outros escritores de `IsInBufferZone`** além de `HideWeapon`/`RevealWeapon` (zona de buffer do Labs e BTR) — candidatos a "algo religando `IsInBufferZone` depois"; o snapshot `+1.5s` os revela |

## 3. Novas propriedades F12 (BepInEx)

**N/A** — o pedido proíbe `ConfigEntry` nova. `PROPRIEDADES.md` não existe neste mod e não é criado.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/ladders.bep/LadderHandsDiag.cs` | CRIAR | Classe `internal sealed LadderHandsDiag`: cria-se só para o jogador local vivo, monta os snapshots `[Hands-Diag:Ladders]`, loga resultado do reequip/fallback, corrotina de 1,5 s / 3 s |
| `modded/ladders.bep/PlayerLadderController.cs` | MODIFICAR | Campo `diagExitReason`/`diagEntryHeight`; `MarkExit(...)` nos 6 pontos de saída; `OnDestroy` cria o `diag` e tira o snapshot `fim-acao`; `SafeRestoreWeapon`/`RestoreWeaponWhenReady` recebem `diag`; logs de `EnsureHandsReadyForEquip` enriquecidos (valor anterior + fila) |
| `modded/ladders.bep/Plugin.cs` | MODIFICAR | `BepInPlugin` `1.0.8` → `1.0.9` |
| `modded/ladders.bep/tarkin.ladders.bep.csproj` | MODIFICAR | `<Version>` `1.0.8` → `1.0.9` |
| `modded/ladders.fika/*`, `TRL-FikaSync-ClimbableLadders`, FIKA, outros mods | **NÃO TOCAR** | Restrição do pedido. A `BepInDependency` do `ladders.fika` aceita `>= 1.0.7`, logo o bump não exige mexer lá |

## 5. Stubs de código

### 5.1 `LadderHandsDiag.cs` (novo)

```csharp
using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;

using EFT;
using UnityEngine;

namespace tarkin.ladders.bep
{
    // ref: 002-diag-maos-travadas-escada — diagnóstico TEMPORÁRIO [Hands-Diag:Ladders].
    // Somente leitura + log; não altera nenhum estado do jogo. Uma instância por ação de escada.
    internal sealed class LadderHandsDiag
    {
        private const string Tag = "[Hands-Diag:Ladders]";
        private const float SnapshotDelay = 1.5f;
        private const float CallbackTimeout = 3f;
        private const float NetHeightThreshold = 0.5f;

        private const BindingFlags AllFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        // ref: Assembly-CSharp/EFT/Player.cs:24420 — _leftHandController (protected); só fallback de LeftHandController
        private static readonly FieldInfo LeftHandField = typeof(Player).GetField("_leftHandController", AllFlags);

        private readonly Player player;
        private readonly string acao;
        private readonly string motivo;
        private readonly float dh;

        private float reequipAt;
        private bool callbackArrived;

        private LadderHandsDiag(Player player, string acao, string motivo, float dh)
        {
            this.player = player;
            this.acao = acao;
            this.motivo = motivo;
            this.dh = dh;
        }

        // Retorna null se não for o jogador local vivo (observados/mortos nunca geram log).
        public static LadderHandsDiag TryCreate(Player player, string motivo, float dh)
        {
            try
            {
                if (player == null || !player.IsYourPlayer) // ref: Player.cs:25372
                    return null;
                if (player.HealthController == null || !player.HealthController.IsAlive)
                    return null;

                return new LadderHandsDiag(player, Classify(motivo, dh), motivo ?? "externo", dh);
            }
            catch (Exception ex)
            {
                Warn($"{Tag} falha ao criar diagnóstico: {ex.Message}");
                return null;
            }
        }

        private static string Classify(string motivo, float dh)
        {
            switch (motivo)
            {
                case "topo": return "saiu-topo";
                case "base": return "saiu-base";
                case "space":
                    if (float.IsNaN(dh)) return "interrompido";
                    if (dh >= NetHeightThreshold) return "subiu";
                    if (dh <= -NetHeightThreshold) return "desceu";
                    return "caiu";
                default: return "interrompido";
            }
        }

        public void Snapshot(string fase, string extra = null)
        {
            try
            {
                var sb = new StringBuilder(512);
                sb.Append(Tag).Append(" fase=").Append(fase)
                  .Append(" acao=").Append(acao)
                  .Append(" motivo=").Append(motivo)
                  .Append(" dh=").Append(float.IsNaN(dh) ? "?" : dh.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture))
                  .Append(" t=").Append(Time.time.ToString("F2", CultureInfo.InvariantCulture));
                if (extra != null)
                    sb.Append(' ').Append(extra);
                sb.Append(" | ");
                AppendState(sb, player);
                Info(sb.ToString());
            }
            catch (Exception ex)
            {
                Warn($"{Tag} falha no snapshot '{fase}': {ex.Message}");
            }
        }

        public void BeforeReequip()
        {
            reequipAt = Time.time;
        }

        // Chamado logo depois de TrySetLastEquippedWeapon: snapshot "pos-reequip" + corrotina de 1,5 s / 3 s.
        public void AfterReequipRequested()
        {
            try
            {
                Snapshot("pos-reequip");
                player.StartCoroutine(Watch());
            }
            catch (Exception ex)
            {
                Warn($"{Tag} falha ao iniciar acompanhamento: {ex.Message}");
            }
        }

        public void OnReequipCallback(bool failed, object error)
        {
            callbackArrived = true;
            float dt = Time.time - reequipAt;
            Info($"{Tag} fase=resultado-reequip acao={acao} Result={(failed ? "FALHA" : "OK")} erro={error ?? "-"} apos={dt.ToString("F2", CultureInfo.InvariantCulture)}s{(dt > CallbackTimeout ? " (TARDIO)" : "")}");
        }

        public void OnFallbackResult(bool ok, object error)
        {
            Info($"{Tag} fase=resultado-fallback acao={acao} Result={(ok ? "OK" : "FALHA")} erro={error ?? "-"}");
        }

        private IEnumerator Watch()
        {
            yield return new WaitForSeconds(SnapshotDelay);
            if (!CheckAliveAndSnapshot())
                yield break;

            yield return new WaitForSeconds(CallbackTimeout - SnapshotDelay);
            if (!callbackArrived)
                Warn($"{Tag} fase=resultado-reequip acao={acao} SEM RESPOSTA do callback de TrySetLastEquippedWeapon em {CallbackTimeout.ToString("F1", CultureInfo.InvariantCulture)}s");
        }

        // Sem yield aqui dentro: try/catch não pode envolver yield.
        private bool CheckAliveAndSnapshot()
        {
            try
            {
                if (player == null || player.HealthController == null || !player.HealthController.IsAlive)
                {
                    Info($"{Tag} fase=+1.5s acao={acao} jogador indisponível/morto; acompanhamento encerrado");
                    return false;
                }

                Snapshot("+1.5s");
                if (player.HandsIsEmpty)
                {
                    Warn($"{Tag} MÃO VAZIA após {acao} (motivo={motivo}) ultima={Item(player.LastEquippedWeaponOrKnifeItem)} buffer={player.IsInBufferZone} proc={player.ProcessStatus}");
                }
                return true;
            }
            catch (Exception ex)
            {
                Warn($"{Tag} falha na checagem de +1.5s: {ex.Message}");
                return false;
            }
        }

        // Fila pendente (para os avisos de normalização): AbstractProcess_0 + eventos de inventário.
        public static string DescribeQueue(Player p)
        {
            try
            {
                var sb = new StringBuilder(128);
                sb.Append("pendente=").Append(DescribeProcess(p.AbstractProcess_0)); // ref: Player.cs:25465
                sb.Append(" eventos=").Append(DescribeEvents(p));
                return sb.ToString();
            }
            catch (Exception ex)
            {
                return "indisp(" + ex.GetType().Name + ")";
            }
        }

        private static void AppendState(StringBuilder sb, Player p)
        {
            F(sb, "maos", () => p.HandsController == null ? "null" : p.HandsController.GetType().Name + "/" + Item(p.HandsController.Item));
            F(sb, "vazia", () => p.HandsIsEmpty.ToString());                                       // ref: Player.cs:25040
            F(sb, "ultima", () => Item(p.LastEquippedWeaponOrKnifeItem));                          // ref: Player.cs:25471
            F(sb, "buffer", () => p.IsInBufferZone.ToString());                                    // ref: Player.cs:24878
            F(sb, "manipulaBuffer", () => p.CanManipulateWithHandsInBufferZone.ToString());        // ref: Player.cs:24341
            F(sb, "proc", () => p.ProcessStatus.ToString());                                       // ref: Player.cs:25452
            F(sb, "pendente", () => DescribeProcess(p.AbstractProcess_0));                         // ref: Player.cs:25465
            F(sb, "trocaArma", () => p.InventoryController is TraderControllerClass t ? t.IsChangingWeapon.ToString() : "?"); // ref: TraderControllerClass.cs:476
            F(sb, "eventos", () => DescribeEvents(p));
            F(sb, "leftInAction", () => LeftHandInAction(p));
            F(sb, "animInteracao", () => p.MovementContext.IsAnimatorInteractionOn.ToString());    // ref: MovementContext.cs:1404
            F(sb, "handsInteracao", () => p.HandsController != null ? p.HandsController.IsInInteraction().ToString() : "?");
            F(sb, "vaulting", () => p.MovementContext.PlayerAnimatorGetIsVaulting().ToString());
            F(sb, "estadoOkMao", () => p.StateIsSuitableForHandInput.ToString());                  // ref: Player.cs:25469
            F(sb, "estado", () => p.CurrentStateName.ToString());                                  // ref: Player.cs:25173
            F(sb, "ctrlEscada", () => (p.GetComponent<PlayerLadderController>() != null).ToString());
        }

        private static void F(StringBuilder sb, string name, Func<string> read)
        {
            string v;
            try { v = read(); }
            catch (Exception ex) { v = "indisp(" + ex.GetType().Name + ")"; }
            sb.Append(name).Append('=').Append(v ?? "null").Append(' ');
        }

        private static string Item(object item)
        {
            // ShortName é só uma chave de localização (Item.cs:394); Template._name (ItemTemplate.cs:210) é legível
            return item is EFT.InventoryLogic.Item i ? (i.Template?._name ?? i.ShortName) : "-";
        }

        private static string DescribeProcess(object process)
        {
            if (process == null)
                return "nenhum";

            // Process<,> guarda o item em Item_0 (ref: Player.cs:22457); reflection best-effort
            object item = process.GetType().GetField("Item_0", AllFlags)?.GetValue(process);
            return process.GetType().Name + "(" + Item(item) + ")";
        }

        private static string DescribeEvents(Player p)
        {
            if (!(p.InventoryController is TraderControllerClass t) || t.List_0 == null)
                return "?";
            if (t.List_0.Count == 0)
                return "[]";

            var sb = new StringBuilder("[");
            for (int i = 0; i < t.List_0.Count; i++) // ref: TraderControllerClass.cs:465
            {
                var e = t.List_0[i];
                if (i > 0) sb.Append(',');
                sb.Append(e.GetType().Name).Append(':').Append(Item(e.Item));
            }
            return sb.Append(']').ToString();
        }

        private static string LeftHandInAction(Player p)
        {
            try
            {
                var left = p.LeftHandController; // ref: Player.cs:24894
                return left == null ? "null" : left.InAction.ToString(); // ref: ILeftHandController.cs:9
            }
            catch (Exception)
            {
                // fallback por reflection (campo protected _leftHandController)
            }

            try
            {
                object left = LeftHandField?.GetValue(p);
                object v = left?.GetType().GetProperty("InAction", AllFlags)?.GetValue(left, null);
                return v?.ToString() ?? "indisp";
            }
            catch (Exception)
            {
                return "indisp";
            }
        }

        private static void Info(string msg)
        {
            try { Plugin.Logger?.LogInfo(msg); } catch (Exception) { }
        }

        private static void Warn(string msg)
        {
            try { Plugin.Logger?.LogWarning(msg); } catch (Exception) { }
        }
    }
}
```

### 5.2 Instrumentação em `PlayerLadderController.cs` (diffs lógicos)

```csharp
// campos
private string diagExitReason; // ref: 002 — primeiro motivo de saída vence
private float diagEntryHeight;

private void MarkExit(string reason) { if (diagExitReason == null) diagExitReason = reason; }

// Init(), logo após `player = GetComponent<Player>();`
diagEntryHeight = GetHeightOnLadder(player.Position);

// OnPlayerDead:            MarkExit("morte");        antes de Destroy(this)
// Transition catch(Exception): MarkExit("erro-transicao"); antes de Destroy(this)
// Update: ladder == null → MarkExit("ladder-nula");  Space → MarkExit("space");
//         TryExit true  → MarkExit(inputDir > 0f ? "topo" : "base");   (todos antes de Destroy(this))

// OnDestroy — no TOPO do método (antes de Cancel/Dispose/restaurar raio):
LadderHandsDiag diag = CreateHandsDiag();
diag?.Snapshot("fim-acao");
// ... fluxo existente inalterado ...
SafeRestoreWeapon(player, diag);   // era SafeRestoreWeapon(player);

private LadderHandsDiag CreateHandsDiag()
{
    float dh = float.NaN;
    try { dh = GetHeightOnLadder(player.Position) - diagEntryHeight; } catch { } // ladder pode já estar destruída
    return LadderHandsDiag.TryCreate(player, diagExitReason, dh);
}

// SafeRestoreWeapon(Player player, LadderHandsDiag diag = null) → StartCoroutine(RestoreWeaponWhenReady(player, diag))

// RestoreWeaponWhenReady(Player player, LadderHandsDiag diag):
//   ANTES de `player.IsInBufferZone = false;`
diag?.Snapshot("pre-normalizacao", "espera=" + elapsed.ToString("F2", CultureInfo.InvariantCulture) + "s" + (elapsed >= timeout ? " timeout=SIM" : ""));
//   em volta de TrySetLastEquippedWeapon:
diag?.BeforeReequip();
player.TrySetLastEquippedWeapon(true, result =>
{
    diag?.OnReequipCallback(result.Failed, result.Error);          // 1ª linha do lambda; resto IGUAL
    ...
        player.SetFirstAvailableItem(r => diag?.OnFallbackResult(r.Complete, r.Error)); // era `_ => { }`
});
diag?.AfterReequipRequested();

// EnsureHandsReadyForEquip(Player player): captura no início (antes do FastForward)
string filaInicio = LadderHandsDiag.DescribeQueue(player);
ProcessStatus procInicio = player.ProcessStatus;
// aviso "Limpando N evento(s)…"        += $" [Hands-Diag:Ladders] fila={filaInicio}"
// aviso "Normalizando ProcessStatus (X -> None)." += $" [Hands-Diag:Ladders] inicio={procInicio} fila={filaInicio}"
```

> `using System.Globalization;` entra no `PlayerLadderController.cs`. O texto original dos avisos (`Normalizando ProcessStatus (… -> None).`, `Limpando N evento(s)…`) é **preservado** como prefixo (quem filtra o log por ele continua achando).

## 6. Fluxo de dados

```
[Saída da escada]
  Update(): Space | TryExit | ladder==null ──MarkExit(motivo)──▶ Destroy(this)   (PlayerLadderController.cs:~299-330)
  Transition()/OnPlayerDead ──MarkExit──▶ Destroy(this)
        │
        ▼ (fim do frame)
  OnDestroy(): diag = TryCreate(player, motivo, dh)  ── só IsYourPlayer && vivo
      ├─ Snapshot "fim-acao"                         ◀ estado real (Player.cs 24341/24878/25040/25452/25465…)
      └─ SafeRestoreWeapon(player, diag) ─▶ StartCoroutine(RestoreWeaponWhenReady)
            espera ≤3 s (vaulting/IsInInteraction)  ← existente
            Snapshot "pre-normalizacao" (+espera)    ◀ ANTES de IsInBufferZone=false e EnsureHandsReadyForEquip
            IsInBufferZone=false; EnsureHandsReadyForEquip (loga valor anterior + fila)  ← existente
            diag.BeforeReequip(); TrySetLastEquippedWeapon(…, callback)                  ← existente (Player.cs:31800)
            diag.AfterReequipRequested(): Snapshot "pos-reequip" + Watch()
      callback → "resultado-reequip OK/FALHA (+erro) apos=Xs"  (e "resultado-fallback" se houver retry)
  Watch() (corrotina em Player, 2 × WaitForSeconds, sem polling por frame):
      +1.5 s → Snapshot "+1.5s"; HandsIsEmpty ⇒ "MÃO VAZIA após <acao>"
      +3.0 s → callback não veio ⇒ "SEM RESPOSTA do callback…"
```

Cobertura das causas candidatas (o que cada campo prova):

| Hipótese | Campo(s) que a mostram | Evidência no Assembly |
|---|---|---|
| Troca de arma presa | `trocaArma=True`, `eventos=[…GEventArgs10/9…]` | TraderControllerClass.cs:476; recusa em Player.cs:31912 |
| Mão em ação (reequip silencioso) | `leftInAction=True` **e** `resultado-reequip SEM RESPOSTA` | Player.cs:32015 |
| Reequip cedo demais | `animInteracao=True` / `handsInteracao=True` / `vaulting=True` em `pre-normalizacao` e `pos-reequip` | MovementContext.cs:1404 |
| `IsInBufferZone` religado | `buffer=True` em `+1.5s` (e `fim-acao` False→True) | Player.cs:31719; BufferInnerZone.cs:420/453; BTRVehicle.cs:444 |
| Pedido enfileirado/descartado | `proc=Scheduled/Internal`, `pendente=Process`2(…)` | Player.cs:22462-22491 |
| Sem arma para devolver | `ultima=-`, `vazia=True` legítima | Player.cs:25471-25482 |
| Estado inadequado para mão | `estadoOkMao=False` | Player.cs:25469 |

## 7. Riscos e dependências

- **Sem conflito de patch** (nenhum Harmony patch novo). `Patch_InteractionContextHelper_GetAvailableActions.cs:32` continua usando `IsInBufferZone` como sinal de "na escada"; o diagnóstico só lê.
- **Observer effect:** os snapshots só leem propriedades; `IsChangingWeapon` itera `List_0` (LINQ do EFT) — custo desprezível, 4–5 vezes por saída. Nenhuma propriedade lida tem efeito colateral (`ProcessStatus` só tem setter com efeito; só se lê o getter).
- **`Plugin.Logger` pode ser `null`** (`Plugin.OnDestroy` zera, `Plugin.cs:~66`; destruição de componentes é adiada ao fim do frame) ⇒ todo log do diag usa `Plugin.Logger?.`. (O código legado em `OnDestroy`/`EnsureHandsReadyForEquip` não tem essa guarda; fora do escopo corrigir.)
- **Fika:** `PlayerLadderController` só é adicionado pelo jogador local (`Patch_InteractionContextHelper…:52`); mesmo assim `TryCreate` filtra `IsYourPlayer`. Nenhum pacote/estado de rede é tocado; `ObservedPlayerLadderController` não chama o diag.
- **Reentrada na escada < 1,5 s:** cada ação cria seu próprio `LadderHandsDiag` com `acao`/`motivo` imutáveis ⇒ linhas atrasadas continuam rotuladas com a ação que as originou (o estado lido, porém, é o do instante da leitura).
- **Hipótese sobre `fim-acao` vs. `ctrlEscada`:** dentro de `OnDestroy` o `GetComponent<PlayerLadderController>()` ainda pode retornar o próprio componente; `pre-normalizacao`/`+1.5s` mostram `ctrlEscada=False`. Registrar ambos é intencional (não é bug do diag).
- **Ordem de inicialização / versão:** bump patch `1.0.9`; o `ladders.fika` continua compatível (`BepInDependency` mínima `1.0.7`).

## 8. Checklist de implementação

- [x] Criar `LadderHandsDiag.cs` (§5.1) em `modded/ladders.bep/`.
- [x] `PlayerLadderController.cs`: campos + `MarkExit` + `diagEntryHeight` no `Init`.
- [x] `MarkExit` nos 6 pontos de saída (morte, erro-transicao, ladder-nula, space, topo/base).
- [x] `OnDestroy`: `CreateHandsDiag()` + `Snapshot("fim-acao")` no topo; `SafeRestoreWeapon(player, diag)`.
- [x] `RestoreWeaponWhenReady`: snapshot `pre-normalizacao`, `BeforeReequip`/`AfterReequipRequested`, log do callback e do fallback.
- [x] `EnsureHandsReadyForEquip`: capturar fila/`ProcessStatus` iniciais e anexá-los aos dois avisos.
- [x] Bump `1.0.8 → 1.0.9` em `Plugin.cs` e `.csproj`.
- [x] Conferir por diff que nenhuma lógica existente mudou (só adições + `_ => { }` → lambda que loga).
- [x] `/compile-mod "Climbable Ladders"` **sem `--install`**; relatar caminho da DLL.
- [x] Validação in-game pelo usuário (AP-06): reproduzir o bug e entregar o log.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start/stop hooks idempotentes — AP-01 | ✅ | Sem hook novo. Estado do diag = 1 objeto por ação, referenciado só pela corrotina (iniciada no `Player`, morre com ele) e pelo lambda do callback; nada estático além de `FieldInfo` de metadados (`LeftHandField`). Sem `event +=`. §6 |
| 2 | Filtro MainPlayer/Fika — AP-02 | ✅ | `TryCreate` exige `IsYourPlayer` (`Player.cs:25372`) e jogador vivo; observados nunca criam diag (§7) |
| 3 | Alvos ofuscados/virtuais; overrides auditados — AP-03 | N/A | Nenhum patch/alvo virtual. Tipos ofuscados (`GEventArgs1/9/10`) só aparecem em leitura e via `GetType().Name`; sem pin de nome |
| 4 | Mudança de estado via API canônica — AP-04 | ✅ | O diag **não muta estado** (só getters). As mutações existentes do mod (`IsInBufferZone`, `ProcessStatus`) permanecem exatamente como estão e ficam fora do escopo desta rodada |
| 5 | Estado entre raids / morte / alt-F4 | ✅ | Corrotina morre com o `Player` ao fim da raid; `Watch` checa `player == null`/`IsAlive`; nenhum estático guarda `Player` (§7) |
| 6 | ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhuma `ConfigEntry` (pedido explícito) |
| 7 | Reentry-guard em método patcheado — AP-07 | N/A | Nenhum patch; o diag não chama `TrySetLastEquippedWeapon` nem nada que reentre |
| 8 | Flags/caches validados após troca de contexto — AP-08 | ✅ | Sem cache de decisão: `acao`/`motivo`/`dh` são imutáveis por ação; todo o resto é lido no instante do snapshot (§7, reentrada) |
| 9 | Patch-points reconfirmados no `.cs` do dump — AP-09 | ✅ | Todas as linhas da §2 lidas em 2026-10-24: `Player.cs:22457-22491, 24341, 24420, 24878, 24894, 25040, 25173, 25372, 25452-25482, 31713-31726, 31800-31814, 31910-31919, 32003-32018`; `TraderControllerClass.cs:465-476`; `MovementContext.cs:1404`; `ILeftHandController.cs:9`; `BufferInnerZone.cs:420/453/555`; `BTRVehicle.cs:444/475`. `Result`/`Callback` (Comfort.dll) não estão no dump: usados só `Failed`/`Error`/`Complete`, já compilados no mod (`:575`) ou no Assembly (`Player.cs:31826`) |
| 10 | Skill EFT inerte — AP-10 | N/A | Não usa skill como lever |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Não declara `INetSerializable`; nada novo trafega na rede |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-24 | Spec técnica criada via `/create-technical-spec` |
