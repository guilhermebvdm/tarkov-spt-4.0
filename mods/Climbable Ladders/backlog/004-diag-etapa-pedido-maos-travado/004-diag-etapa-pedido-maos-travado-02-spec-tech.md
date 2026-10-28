# 004 — diag-etapa-pedido-maos-travado · Spec Técnica

**Mod:** Climbable Ladders
**Spec funcional:** [004-diag-etapa-pedido-maos-travado-01-spec.md](004-diag-etapa-pedido-maos-travado-01-spec.md)
**Criado:** 2026-10-27

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`.

**Contexto consultado:** memória do mod (`mods/Climbable Ladders/memory/sessions.md`, snapshot bep 1.0.7 — sem pendência 🔴; desatualizado, o 1.0.9 está só no item 002) · `docs/technical/spt-antipatterns.md` (AP-01..AP-11) · evidência dos logs do host e do convidado Sivan (2026-10-27) · item 002 (`LadderHandsDiag`, §5.1 da spec técnica 002). Demais docs técnicos sem gatilho (sem pacote FIKA, sem item/inventário/hideout, sem `GClass` citado). O grafo `graphify-eft` não conectou nesta sessão; a busca foi por Grep/Read direto no dump.

## 1. Estratégia

**Sem patch Harmony. Somente leitura.** O diagnóstico do item 002 já vive em `LadderHandsDiag` (uma instância por saída de escada, criada só para o jogador local). Este item estende essa classe com um **observador de janela curta** (≤ 3 s depois do `TrySetLastEquippedWeapon`) que lê, a cada frame, poucos campos públicos do jogador e do controle de mãos e escreve uma linha **somente quando algo muda**.

### O que o dump diz sobre onde o pedido pode parar

O pedido (`Player.TryProceed` → `Process<…>`) percorre estas etapas (todas com `Player_0.Logger`, que **não** aparece no `LogOutput.log` nem no `application.log` do jogo — por isso o diagnóstico precisa ser do próprio mod):

1. `method_0` ([`Player.cs:22444`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L22444)): com `ProcessStatus == None` ⇒ vira `Scheduled` e chama `Execute()` (`:22466-22470`). Isso é o marco observado como `proc=Scheduled` nos dois logs.
2. `Execute` ([`:22494`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L22494)): com controle de mãos existente (o `EmptyHandsController`), chama `DropCurrentController(callback, …)` (`:22525`), que delega a `HandsController.Drop(...)` ([`:31690-31693`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31690)). **Só quando o callback da dispensa volta** é que o controle é destruído e `execute()` segue (`:22527-22535`).
3. `EmptyHandsController.Drop` ([`:2369-2382`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L2369)): marca `Destroyed = true` e chama `Class1258_0.HideWeapon(onHidden)` — ou seja, **delega à operação atual** do controle vazio (`CurrentHandsOperation`, `:2165`). O resultado depende de qual operação está ativa:
   - `Class1261` (ocioso, `:1870-1899`): `HideWeapon` ⇒ `Class1262.Start` ⇒ `HideWeaponComplete()` ⇒ chama o callback **na hora** (`:1955-1961`, `:1987-1991`). Caminho saudável.
   - `Class1263` (spawn do controle vazio, `:2051-2108`): `HideWeapon` chama `WeaponAppeared()` direto ⇒ avança sem esperar animação. Saudável.
   - `Class1262` (já escondendo, `:1993-1996`): apenas encadeia o callback. Saudável.
   - **`Class1259`/`Class1260` (operação de "largar mochila", `:1737-1777`, `:2007-2049`): não sobrescrevem `HideWeapon`.** Herdam `Class1258.HideWeapon` (`:1814-1817`), que só chama `method_0()` e **nunca invoca o callback**. A `Class1259` só encerra por evento de animação `OnBackpackDrop` (`:1762-1771`); a `Class1260` por temporizador de 0,01 s em `Update` (`:2039-2048`).
   ⇒ **H1:** se o controle vazio estiver numa operação `Class1259` esperando o evento de animação, a dispensa nunca termina e `ProcessStatus` fica `Scheduled` para sempre (sintoma dos dois logs).
4. `CreateController` ([`:22540-22574`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L22540)) → `SpawnController` ([`:31649-31660`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31649)): atribui `HandsController = controller` e chama `controller.Spawn(...)`; o callback só volta quando a animação de aparecer da arma dispara o evento esperado.
   ⇒ **H2:** o novo controle é criado, mas o evento de animação de "arma apareceu" nunca chega (animador ocupado com escalada/queda) e o processo não conclui.
5. Conclusão: `Complete()` chama o callback do pedido (`:22648-22652`) e `ExecuteNext()` volta `ProcessStatus` a `None` (`:22693-22710`).

**Outras hipóteses (review PA-01-04 / PA-01-07):**
- **H3 — exceção em `Drop`/`Execute`** (por exemplo `Class1258_0` nulo ⇒ `NullReferenceException` em `Player.cs:2373/2381`): deixaria `ProcessStatus` em `Scheduled` sem callback. Assinatura: RESUMO em M1 + exceção no `errors.log` do jogo (`Logs\log_<data>\… errors.log`).
- **H4 — objeto da arma inativo:** o animador não entrega o evento de "arma apareceu". Pista: o `errors.log` do host tem `Cant reset animator state: Game object with animator is inactive weapon_dt_mdr_762x51_container.bundle` (sem timestamp casável com a trava). Assinatura: M4 sem M5 com `armaAtiva=False` no RESUMO.
- **H5 — confirmação do processo não chega:** o jogador local usa `ClientPlayer.Proceed`, que registra callback de rede (`method_203(process.method_1)`, `ClientPlayer.cs:3991-4005`); com `Confirmation.Unknown` o processo espera `method_1(succeed)` (`Player.cs:22576-22606`). O observador **não distingue H5 de H2** (ambos: M4 sem M5); o RESUMO traz `jogador=<classe>` e `confirmacao=desconhecida`. Distinguir fica para uma rodada seguinte, só se o RESUMO apontar M4 sem M5.

Os dois logs são compatíveis com H1 e com H2, e não distinguem entre eles: `proc=Scheduled` permanece, `pendente=nenhum`, `maos=EmptyHandsController`. Em H1 `maos` fica `EmptyHandsController` (dispensa nunca termina). Em H2 `maos` já seria o controle da arma — mas os dois logs mostram `EmptyHandsController` em `+1.5s`, o que favorece **H1** (ou uma variante em que a dispensa não termina). O observador decide isso com dados em vez de inferência.

### Mapa dos 6 marcos da spec funcional → sinal observável (sem patch)

Todos observáveis por polling de estado público; **nenhum evento interno é interceptado**:

| Marco | Nome no log | Sinal observado | Fonte |
|---|---|---|---|
| M1 | `pedido-aceito` | `ProcessStatus` passa a `Scheduled` (ou já é `Scheduled` na primeira leitura) | `Player.cs:25452` |
| M2 | `dispensa-inicio` | `Destroyed == true` no controle de mãos **antigo** (capturado em `BeforeReequip`) | `AbstractHandsController.Destroyed`, `Player.cs:20008`; setado em `:2376` |
| M3 | `dispensa-fim` | `player.HandsController` deixou de ser a instância antiga (nula ou outra) | `Player.cs:31676-31688`, `:31652` |
| M4 | `criacao-inicio` | `player.HandsController` é uma instância nova, não nula | `Player.cs:31652` |
| M5 | `criacao-fim` | callback do `TrySetLastEquippedWeapon` recebido (já capturado por `OnReequipCallback`) | `Player.cs:31804`, `:22648` |
| M6 | `processo-fim` | `ProcessStatus` voltou a `None` | `Player.cs:22707` |

Além dos marcos, o observador loga **mudança da operação atual do controle antigo** (`CurrentHandsOperation` — tipo + `State`), que é o dado que separa H1 de H2: se a operação ficar `Class1259`/`Class1260` com `State = Executing` sem M2→M3, a dispensa está presa por falta de evento de animação (H1). Para o controle novo, loga uma vez o tipo/estado da operação atual quando M4 ocorre e de novo na linha-resumo.

**Reenquadramento do "(4) início / (5) fim da criação" da spec funcional:** o estado público não distingue "criação concluída" do callback final; M5 é o callback do pedido (que só vem depois do `Spawn` completar). Isto é registrado nas diferenças do as-build.

### Alternativas descartadas

- *Patch Harmony em `Player.DropCurrentController`/`SpawnController`/`AbstractProcess.Execute`* — daria eventos exatos, mas `Player.DropCurrentController` é `virtual` (`:31690`) e tem override em [`ClientPlayer.cs:3985`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/ClientPlayer.cs#L3985) (grava o pacote de rede `_handsChangePacket` e chama `base`); `HandsController.Drop` tem 6 overrides (`Player.cs:2369, 13506, 15496, 17503, 18279, 19967`) + o abstrato (`:20140`). AP-03 exigiria auditar cada um, e um bug em prefix cancelaria o pedido do jogador. Polling de leitura cobre a decisão H1×H2 sem tocar no fluxo.
- *Ler o `Player.Logger` do jogo* — sem acesso garantido ao sink; o `application.log` do host não contém as linhas (`Proceed: for…` ausente).
- *`ConfigEntry` para ligar/desligar* — fora de escopo (diagnóstico temporário, pedido explícito de não mudar comportamento).

## 2. Pontos de patch

**Sem patch Harmony.** Pontos de **leitura** (todos relidos no dump em 2026-10-27):

| Alvo (Assembly) | Uso |
|---|---|
| [`Player.cs:22444-22492`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L22444) | `Process.method_0` — `ProcessStatus None → Scheduled`; `Scheduled` + `AbstractProcess_0` ocupado ⇒ descarta; mesmo item nas mãos ⇒ `Skip` (`:22457`) |
| [`Player.cs:22494-22538`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L22494) | `Execute` — dispensa do controle atual antes de criar o novo |
| [`Player.cs:22540-22574`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L22540) | `CreateController` — cria e faz `SpawnController` |
| [`Player.cs:22648-22710`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L22648) | `Complete`, `Abort`, `ExecuteNext` — fim do processo / volta a `None` (`:22707`) |
| [`Player.cs:31649-31693`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31649) | `SpawnController`, `DestroyController`, `DropCurrentController` |
| [`Player.cs:31800-31830`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31800) | `TrySetLastEquippedWeapon`, `SetFirstAvailableItem` |
| [`Player.cs:1735-1777`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L1735) / [`:1779-1827`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L1779) | `EmptyHandsController`, `Class1259` (largar mochila), `Class1258` (base: `HideWeapon` sem callback) |
| [`Player.cs:1870-1943`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L1870), [`:1945-2005`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L1945), [`:2007-2049`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L2007), [`:2051-2122`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L2051) | `Class1261` (ocioso), `Class1262` (escondendo), `Class1260` (mochila com timer), `Class1263` (spawn) |
| [`Player.cs:2165`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L2165), [`:2353-2382`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L2353) | `Class1258_0 => CurrentHandsOperation as Class1258`; `Spawn`/`Drop` do controle vazio |
| [`Player.cs:17610`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L17610), [`:17733`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L17733) | `ItemHandsController` e propriedade **pública** `CurrentHandsOperation` (nome não ofuscado, não precisa de reflection) |
| [`Player.cs:20008`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L20008), [`:20912`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L20912), [`:17603`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L17603) | `AbstractHandsController.Destroyed`; `BaseAnimationOperationClass.State`; `EOperationState { Ready, Executing, Finished }` |
| [`Player.cs:25452-25465`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25452) | `ProcessStatus`, `AbstractProcess_0` (já usados no 002) |

**Nomes ofuscados:** `Class1258…Class1263` aparecem nesta spec só como rótulo de leitura do dump; **o código não os referencia por tipo**. O observador compara `Type` por referência (guardado na primeira leitura) e loga `GetType().Name` — sem pinar nomes (AP-09). `ItemHandsController`, `AbstractHandsController` e `BaseAnimationOperationClass` têm nome estável. Tabela de deofuscação: sem entrada necessária.

## 3. Novas propriedades F12 (BepInEx)

**N/A** — sem `ConfigEntry` (pedido explícito). `PROPRIEDADES.md` não existe neste mod.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/ladders.bep/LadderHandsDiag.cs` | MODIFICAR | Número de saída (`saida=N`) nas linhas, captura do controle antigo, observador por frame com limite de 12 linhas e linha-resumo |
| `modded/ladders.bep/Plugin.cs` | MODIFICAR | versão `1.0.9` → `1.0.10` |
| `modded/ladders.bep/tarkin.ladders.bep.csproj` | MODIFICAR | `<Version>` `1.0.9` → `1.0.10` |
| `modded/ladders.bep/PlayerLadderController.cs` | **não muda** | `BeforeReequip()` e `AfterReequipRequested()` já são chamados nos pontos certos (item 002) |

## 5. Stubs de código

Mudanças em `LadderHandsDiag.cs` (membros do 002 não listados ficam como estão). `AbstractHandsController`, `ItemHandsController` e `EOperationState` são **aninhados em `Player`** (`Player.cs:20000`, `:17610`, `:17603`) — qualificar com `Player.`.

```csharp
// --- campos novos ---
private static int nextExitId;                  // contador por sessão: um int, sem referência a Player

private const int MaxOpLines = 2;               // PA-01-05: 6 marcos + 3 fotos + 2 op + 1 RESUMO = 12 linhas novas
private static readonly float[] SampleAt = { 0.25f, 0.5f, 1f };

private readonly int exitId;

private Player.AbstractHandsController oldHands;   // controle de mãos no instante do pedido
private Type oldOpType;                             // tipo da operação atual do controle antigo (última leitura)
private Player.EOperationState oldOpState;
private object requestedItem;                       // LastEquippedWeaponOrKnifeItem no pedido
private float requestAt;
private int opLines;
private bool m1, m2, m3, m4, m5, m6, m5Logged, terceiros;
private float m1t, m2t, m3t, m4t, m5t, m6t;

// construtor: this.exitId = ++nextExitId;   (TryCreate já é só para o jogador local)

// Tag passa a levar o número da saída em TODAS as linhas (inclusive as do 002):
//   Snapshot(): sb.Append(Tag).Append(" saida=").Append(exitId).Append(" fase=")...
//   Info/Warn dos resultados e avisos: idem

public void BeforeReequip()
{
    reequipAt = Time.time;
    requestAt = Time.time;
    try
    {
        oldHands = player.HandsController;                                   // ref: Assembly-CSharp/EFT/Player.cs:31652
        requestedItem = player.LastEquippedWeaponOrKnifeItem;                // ref: Player.cs:25471
        ReadOp(oldHands, out oldOpType, out oldOpState);
    }
    catch (Exception ex) { Warn($"{Tag} saida={exitId} falha ao capturar estado inicial: {ex.Message}"); }
}

// AfterReequipRequested() (existente) passa a iniciar também o observador:
//   player.StartCoroutine(Watch());
//   player.StartCoroutine(Observe());

public void OnReequipCallback(bool failed, object error)
{
    // ... corpo do 002 ...
    if (!m5) { m5 = true; m5t = Time.time; }
}

private IEnumerator Observe()
{
    int sampleIdx = 0;
    while (Time.time - requestAt < CallbackTimeout)
    {
        if (!Step(ref sampleIdx))        // false => jogador indisponível/morto ou tudo concluído
            yield break;
        yield return null;
    }
    Summarize();                          // sem yield aqui dentro (CS1626 evitado)
}

// PA-01-01: nunca usar `oldHands != null` (operador do Unity; o controle antigo é destruído em Player.cs:31686)
private bool HasOld => !ReferenceEquals(oldHands, null);
private bool OldDestroyed()
{
    try { return HasOld && oldHands.Destroyed; }     // ref: Player.cs:20008 (auto-propriedade gerenciada)
    catch (Exception) { return false; }
}

// Um passo de leitura. try/catch aqui, nunca em volta de yield.
private bool Step(ref int sampleIdx)
{
    try
    {
        if (player == null || player.HealthController == null || !player.HealthController.IsAlive)
        {
            Line("observacao encerrada: jogador indisponível/morto");
            return false;
        }

        float dt = Time.time - requestAt;
        var cur = player.HandsController;                                    // ref: Player.cs:31652

        if (!m1 && player.ProcessStatus != Player.EProcessStatus.None)       // ref: Player.cs:25452
            Mark(ref m1, ref m1t, 1, "pedido-aceito", "proc=" + player.ProcessStatus + " jogador=" + player.GetType().Name);

        if (!m2 && OldDestroyed())                                           // ref: Player.cs:2376 (Drop marca Destroyed)
            Mark(ref m2, ref m2t, 2, "dispensa-inicio", null);

        if (!m3 && !ReferenceEquals(cur, oldHands))
            Mark(ref m3, ref m3t, 3, "dispensa-fim", "maos=" + (cur == null ? "null" : cur.GetType().Name));

        if (!m4 && cur != null && !ReferenceEquals(cur, oldHands))
        {
            bool esperado = requestedItem == null || ReferenceEquals(cur.Item, requestedItem);   // ref: IHandsController.Item
            if (!esperado) terceiros = true;
            Mark(ref m4, ref m4t, 4, "criacao-inicio",
                 "maos=" + cur.GetType().Name + "/" + ItemName(cur.Item) + (esperado ? "" : " TERCEIROS"));
        }

        if (m5 && !m5Logged)                                                 // M5 vem de OnReequipCallback
        {
            m5Logged = true;
            LineMarco(5, "criacao-fim", m5t, "ausentes=" + Missing());
        }

        // PA-01-02: M6 não depende de M1 (o processo pode concluir no mesmo frame do pedido)
        if (!m6 && (m1 || m5) && player.ProcessStatus == Player.EProcessStatus.None)
            Mark(ref m6, ref m6t, 6, "processo-fim", null);

        // operação atual do controle antigo: loga só quando tipo/estado mudam, no máx. MaxOpLines vezes
        ReadOp(oldHands, out var opType, out var opState);
        if (opType != oldOpType || opState != oldOpState)
        {
            oldOpType = opType; oldOpState = opState;
            if (opLines < MaxOpLines)
            {
                opLines++;
                Line($"op-controle-antigo={(opType == null ? "-" : opType.Name)} estado={opState} +{Ms(dt)}ms");
            }
        }

        // fotos compactas a 0,25 / 0,5 / 1,0 s
        if (sampleIdx < SampleAt.Length && dt >= SampleAt[sampleIdx])
        {
            Line($"t+{SampleAt[sampleIdx].ToString("0.00", CultureInfo.InvariantCulture)}s proc={player.ProcessStatus} pendente={DescribeProcess(player.AbstractProcess_0)} " +
                 $"maos={(cur == null ? "null" : cur.GetType().Name)} antigoDestruido={OldDestroyed()} " +
                 $"op={(oldOpType == null ? "-" : oldOpType.Name)}/{oldOpState} callback={m5}");
            sampleIdx++;
        }

        return !(m5 && m6);              // tudo concluído ⇒ encerra
    }
    catch (Exception ex)
    {
        Warn($"{Tag} saida={exitId} falha no observador: {ex.Message}");
        return false;
    }
}

// op atual de um controle de mãos (ItemHandsController tem CurrentHandsOperation público)
private static void ReadOp(Player.AbstractHandsController hands, out Type type, out Player.EOperationState state)
{
    type = null; state = Player.EOperationState.Ready;
    var op = (hands as Player.ItemHandsController)?.CurrentHandsOperation;    // ref: Player.cs:17733
    if (op == null) return;
    type = op.GetType();
    state = op.State;                                                          // ref: Player.cs:20912
}

private void Summarize()
{
    try
    {
        if (m5) return;                                 // PA-01-02: callback recebido ⇒ nunca acusar trava
        if (requestedItem == null && !m1) return;       // mão vazia legítima: sem pedido real

        int last = m6 ? 6 : m4 ? 4 : m3 ? 3 : m2 ? 2 : m1 ? 1 : 0;
        var cur = player != null ? player.HandsController : null;
        ReadOp(cur, out var curOp, out var curState);
        bool armaAtiva = false;                         // PA-01-07: H4 (objeto da arma inativo)
        try { armaAtiva = cur != null && !(cur is Player.EmptyHandsController) && cur.gameObject.activeInHierarchy; } catch (Exception) { }

        Warn($"{Tag} saida={exitId} RESUMO travou depois de M{last} ({MarcoNome(last)}); ausentes={Missing()}; " +
             $"jogador={player?.GetType().Name} proc={player?.ProcessStatus} antigoDestruido={OldDestroyed()} " +
             $"op-antigo={(oldOpType == null ? "-" : oldOpType.Name)}/{oldOpState} op-atual={(curOp == null ? "-" : curOp.Name)}/{curState} " +
             $"armaAtiva={armaAtiva} terceiros={terceiros}" +
             (m4 ? " confirmacao=desconhecida" : ""));   // PA-01-04: M4 sem M5 ⇒ H2 ou H5 (não distingue)
    }
    catch (Exception ex) { Warn($"{Tag} saida={exitId} falha no resumo: {ex.Message}"); }
}

// Helpers (implementar no /code-mod com estas assinaturas):
//   void Mark(ref bool flag, ref float t, int n, string nome, string extra)   // seta flag/t e chama LineMarco
//   void LineMarco(int n, string nome, float t, string extra)                 // "M{n} {nome} +{ms}ms {extra}" via Line()
//   void Line(string msg)                                                     // Info($"{Tag} saida={exitId} {msg}") em try/catch
//   string Missing()      // lista os Mx não marcados; se m5 já ocorreu, rotula "Mx(pulado)"
//   string MarcoNome(int) // nome do marco n
//   static string Ms(float seconds)   // ((int)(seconds*1000)).ToString(CultureInfo.InvariantCulture)
```

Observações de implementação:

- `Observe()` roda **só** para o jogador local (a instância só existe se `TryCreate` passou em `IsYourPlayer`) e **só nos ≤ 3 s** depois do pedido; nada por frame fora disso.
- Cada leitura são ~6 propriedades públicas e 2 comparações de referência; **nenhuma alocação** por frame (strings só quando há linha a escrever; `Type` comparado por referência, `Name` só no log).
- Nenhuma escrita em estado do jogo.
- **Orçamento de linhas novas por saída (PA-01-05): 6 marcos + 3 fotos + 2 operações + 1 RESUMO = 12.** As linhas do item 002 não entram na conta.

## 6. Fluxo de dados

```
OnDestroy (PlayerLadderController)                        mod, item 002
  └─ diag = CreateHandsDiag()  ──► LadderHandsDiag(exitId=++nextExitId)   [só IsYourPlayer]
  └─ SafeRestoreWeapon → RestoreWeaponWhenReady
        └─ diag.BeforeReequip()      → captura oldHands, requestedItem, op do controle antigo
        └─ player.TrySetLastEquippedWeapon(...)             Player.cs:31800
              └─ TryProceed → Process.method_0               Player.cs:22444
                    ProcessStatus None→Scheduled  ═════════► M1
                    └─ Execute → DropCurrentController        Player.cs:22494, 31690
                          └─ EmptyHandsController.Drop        Player.cs:2369
                                Destroyed = true  ═══════════► M2
                                └─ Class1258_0.HideWeapon     Player.cs:2373/2381
                                     ├─ Class1261/1262/1263: callback na hora   (saudável)
                                     └─ Class1259/1260: HideWeapon base → sem callback   ◄── H1 (trava aqui)
                          └─ (callback) DestroyController + execute()   Player.cs:22527-22535
                                HandsController ≠ antigo  ═══► M3
                                └─ CreateController → SpawnController     Player.cs:22540, 31649
                                      HandsController = novo  ═► M4
                                      └─ Spawn(...) aguarda evento de animação    ◄── H2 (trava aqui)
                                └─ Complete → callback do pedido ═► M5   (diag.OnReequipCallback)
                                └─ ExecuteNext → ProcessStatus None ═► M6
        └─ diag.AfterReequipRequested() → StartCoroutine(Watch()) + StartCoroutine(Observe())

Observe(): por frame lê ProcessStatus, oldHands.Destroyed, player.HandsController,
           oldHands.CurrentHandsOperation(+State); escreve linha só em mudança.
Em 3 s sem M5/M6 → RESUMO "travou depois de M<n>".
```

## 7. Riscos e dependências

- **Comportamento da escada/mãos:** nenhuma escrita em estado do jogo; `PlayerLadderController.cs` não muda. O observador não chama `TrySetLastEquippedWeapon`, `Proceed`, `Drop` nem altera `ProcessStatus`.
- **Custo:** ≤ 3 s de leitura por frame por saída, só no jogador local; sem alocação. Aceitável (spec funcional permite "só durante a janela").
- **Referência a `oldHands`:** `DestroyController` faz `UnityEngine.Object.Destroy(HandsController)` (`Player.cs:31686`), então `oldHands` vira "fake null" do Unity. `oldHands.Destroyed` é uma auto-propriedade gerenciada (`:20008`) e continua legível; comparar com `ReferenceEquals` evita o operador `==` do Unity. Isto é coberto pelo `try/catch` do `Step`.
- **Campos do objeto vivem ≤ 3 s** (referenciados só pela corrotina e pelo lambda do callback). `nextExitId` é um `int` estático (não segura `Player`).
- **Morte / fim de raid:** `Step` retorna `false` se `player`/`HealthController` indisponíveis; corrotina morre com o `Player`; `Plugin.Logger` pode estar `null` ⇒ todo log via `Plugin.Logger?.` em `try/catch` (herdado de 002/PA-01-02).
- **Interferência de terceiros:** o reset do HandsAreNotBusy (`HANB_Component.cs`) destrói o controle de mãos e muda `HandsController` — aparece como M3/M4 com `maos=` de tipo/item diferentes; `terceiros=True` é marcado quando o item do novo controle não é o pedido. O número `saida=N` mantém as janelas separadas.
- **Leitura do resultado:** H1 prevê `op-controle-antigo=Class1259` (ou `Class1260`) `estado=Executing` e **nenhum M2→M3** (`antigoDestruido=True`, mas `maos` ainda o `EmptyHandsController`). H2 prevê M3 e M4 ocorridos, **sem M5/M6**, `op-atual` do controle novo parado. Qualquer outro padrão (por exemplo M1 ausente) vira nova hipótese — o resumo traz os campos para isso.
- **`Class1258.method_0` (`:1801/1816`):** o corpo exato (se só registra chamada proibida ou faz algo mais) não foi lido. **TODO confirmar:** não afeta o diagnóstico, que não depende dele.
- **Compat:** `ladders.fika` não referencia `LadderHandsDiag`; dependência mínima do bep `1.0.7` segue satisfeita.

## 8. Checklist de implementação

- [x] `LadderHandsDiag.cs`: campos novos (`exitId`, `oldHands`, `requestedItem`, marcos, contador de linhas) e `++nextExitId` no construtor.
- [x] Incluir ` saida=N` no cabeçalho de `Snapshot` e nas linhas de resultado/aviso do 002.
- [x] `BeforeReequip()` captura `oldHands`, `requestedItem`, operação do controle antigo.
- [x] `OnReequipCallback` seta `m5`/`m5t` (mantendo o log do 002).
- [x] `Observe()` + `Step()` + `ReadOp()` + `Summarize()` + `Line/Mark/Missing/MarcoNome/Ms`, com limite de 12 linhas (reservando a última ao RESUMO).
- [x] `AfterReequipRequested()` inicia `Observe()` além de `Watch()`.
- [x] `Plugin.cs` e `.csproj`: versão `1.0.10`.
- [x] `dotnet build -c Release` do `ladders.bep` sem erros/avisos (com `SPTPath` definido, ver as-build do 002) — **sem `--install`**.
- [x] Conferir no binário que as strings `RESUMO travou depois de` e `saida=` estão presentes.
- [x] Atualizar `mod-backlog.md` (🟢) e criar o `05-asbuild.md` com o passo a passo de validação in-game.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid — AP-01 | ✅ | Sem hook novo nem evento `+=`; objeto referenciado só pela corrotina (no `Player`) e pelo lambda do callback; único estático é `int nextExitId`. §5, §7 |
| 2 | Filtro MainPlayer/Fika — AP-02 | ✅ | Instância só existe se `TryCreate` passou em `IsYourPlayer` (`Player.cs:25372`); observados nunca criam observador. §5 (construtor), §7 |
| 3 | Alvos ofuscados/virtuais; overrides — AP-03 | ✅ | Sem patch ⇒ virtualidade não se aplica. A alternativa com patch foi descartada exatamente por `DropCurrentController`/`Drop` serem virtuais: `DropCurrentController` com override em `ClientPlayer.cs:3985`; `Drop` com 6 overrides + abstrato (`Player.cs:2369, 13506, 15496, 17503, 18279, 19967`, `:20140`). Tipos ofuscados só em leitura via `GetType()`. §1, §2 |
| 4 | Mudança de estado via API canônica — AP-04 | N/A | O diagnóstico **não muda estado** (só getters). As mutações existentes do mod (`IsInBufferZone`, `ProcessStatus`) permanecem como estão (fora de escopo) |
| 5 | Estado entre raids / morte / alt-F4 | ✅ | `Step` retorna `false` sem `player`/`HealthController`; corrotina morre com o `Player`; nenhum estático guarda `Player`/`HandsController`. §7 |
| 6 | ConfigEntry — AP-05 | N/A | Nenhuma `ConfigEntry` (pedido explícito). §3 |
| 7 | Reentry-guard — AP-07 | N/A | Nenhum patch; o observador não chama `TrySetLastEquippedWeapon`/`Proceed`/`Drop` |
| 8 | Flags/caches validados após troca de contexto — AP-08 | ✅ | `oldHands`/`requestedItem` são capturados por saída e comparados por `ReferenceEquals`; cada saída tem sua instância e seu `saida=N`; troca de controle por terceiros é detectada e marcada (`terceiros`). §5, §7 |
| 9 | Patch-points reconfirmados no `.cs` do dump — AP-09 | ✅ | Relidas em 2026-10-27: `Player.cs:1735-1777, 1779-1827, 1870-1943, 1945-2005, 2007-2049, 2051-2122, 2165, 2353-2391, 17603, 17610, 17733, 20008, 20912, 22444-22710, 31649-31693, 31800-31830`. `Class1258.method_0` marcado **TODO confirmar** (não usado pelo código) |
| 10 | Skill EFT inerte — AP-10 | N/A | Não usa skill como lever |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Não declara `INetSerializable`; nada novo na rede |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-27 | Spec técnica criada via `/create-technical-spec` |
| 2026-10-27 | Review 01: 7 pontos (5 🟡 + 2 🟢) resolvidos na spec — ver `004-diag-etapa-pedido-maos-travado-03-spec-tech-review-01.md` |
