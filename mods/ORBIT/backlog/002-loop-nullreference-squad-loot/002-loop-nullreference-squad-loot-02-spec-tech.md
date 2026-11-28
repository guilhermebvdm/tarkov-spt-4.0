# 002 — Loop de NullReferenceException em LootContainerAction.SumSquadLootedAlive · Spec Técnica

**Mod:** ORBIT
**Spec funcional:** [002-loop-nullreference-squad-loot-01-spec.md](002-loop-nullreference-squad-loot-01-spec.md)
**Criado:** 2026-10-19

> Este item não envolve patches no Assembly do EFT — é código-fonte próprio do ORBIT (`modded/Orbit/...`). As únicas referências ao Assembly abaixo são pra confirmar o padrão "fake null" do Unity, documentado pela própria Unity (comportamento de `UnityEngine.Object.==`), não algo específico do EFT.

## 0. Causa raiz (confirmada e descartada por leitura de código)

- **`squad.Members` NUNCA é `null`** — campo `readonly`, inicializado inline em `Squad` ([`Orbit/Entities/Squad.cs:16`](../../modded/Orbit/Entities/Squad.cs)): `public readonly List<Agent> Members = new(6);`. Descarta a hipótese de `squad.Members.Count` lançar.
- **`Agent.Player`/`Agent.Bot` também são `readonly`, capturados na construção** ([`Orbit/Entities/Agent.cs:22-23`](../../modded/Orbit/Entities/Agent.cs)): `public readonly Player Player = bot.Mover.Player;`. O campo em si não pode ser `null` por acidente — mas o OBJETO `Player` apontado por ele é um `UnityEngine.MonoBehaviour`, que pode ser **destruído** (`Destroy()`/fim de vida do bot) sem que a referência C# se torne `null`.
- **O código atual usa `?.` pra checar isso, o que NÃO detecta "fake null".** `SumSquadLootedAlive` ([`Orbit/Tasks/Actions/LootContainerAction.cs:231`](../../modded/Orbit/Tasks/Actions/LootContainerAction.cs)): `var go = m.Player?.gameObject;`. Em C#, `?.` testa `ReferenceEquals(m.Player, null)` — **não** passa pelo operador `==` sobrecarregado de `UnityEngine.Object`, que é o único jeito de detectar corretamente um objeto Unity destruído cuja referência C# ainda existe (padrão conhecido como "fake null"). Se `m.Player` apontar pra um `Player` destruído, `m.Player?.gameObject` **não** retorna `null` — tenta de fato acessar `.gameObject` num objeto nativo já destruído, o que lança excepção (comportamento documentado da própria engine Unity pra acesso a membros de objetos destruídos).
- **Nenhum outro campo do método é suspeito** — `go.GetComponent<OrbitLootHandler>()` e `handler?.Stats?.TotalGained` são seguros mesmo se `handler` for `null` (`GetComponent` em objeto vivo retorna `null` normalmente, não lança).
- **Build sem informação de linha** (stack trace `(at <guid>:0)`) impede confirmar a linha EXATA — a conclusão acima é a única leitura do método que explica (a) uma `NullReferenceException`, (b) recorrente pro MESMO agente/squad todo tick (consistente com um `Player` destruído permanentemente, nunca revalidado), e (c) sem nenhum dos guards visíveis (`squad == null`/`m == null`/`go == null`) capturando o caso.
- **Gatilho exato não confirmado.** Correlação de posição no log com a janela de reconexão do item 028 (FIKA) é temporal, não causal — permanece `TODO confirmar` (ver corner case na spec funcional). Não bloqueia a correção abaixo, que é correta independente da causa do `Player` ter sido destruído.

## 1. Estratégia

Três camadas, cada uma resolvendo um nível diferente do mesmo sintoma (do mais específico ao mais geral):

1. **Correção pontual:** novo helper de extensão `IsUnityNull()` sobre `UnityEngine.Object`, que força o operador `==` sobrecarregado da engine (detecta "fake null" corretamente). Substitui a checagem `?.` em `SumSquadLootedAlive` pelas duas checagens explícitas (`m.Player` e o `GameObject` resultante).
2. **Isolamento por agente:** `LootContainerAction.Update()` ([`:73-77`](../../modded/Orbit/Tasks/Actions/LootContainerAction.cs)) itera `ActiveEntities` chamando `UpdateAgent(agent)` sem proteção — uma excepção em UM agente aborta o resto do laço PRA TODOS os agentes seguintes, naquele tick. Envolver cada chamada individual em `try/catch` garante que um agente corrompido (por este bug ou qualquer um futuro e ainda não descoberto) nunca impede os outros de atualizar no MESMO tick.
3. **Rede de segurança no tick principal:** `OrbitTickPatch.Postfix` ([`Orbit/Patches/Lifecycle.cs:50-65`](../../modded/Orbit/Patches/Lifecycle.cs)) chama `orbit.Update()` sem proteção — qualquer excepção não prevista em QUALQUER outro subsistema do ORBIT (não só `LootContainerAction`) ainda travaria a IA de bots pro resto da raid. Envolver em `try/catch` com log throttled (reusando `TimePacing`, já existente em `Orbit/Helpers/MiscHelpers.cs:50-69`) garante que isso nunca mais aconteça, mesmo pra bugs que as camadas 1/2 não previam.

Nenhuma das três camadas é patch Harmony novo — a camada 3 modifica um Postfix **já existente** (`OrbitTickPatch`, criado pelo próprio ORBIT); as camadas 1/2 são correções em métodos próprios do mod.

## 2. Pontos de patch

| Alvo | Tipo | Motivo |
|---|---|---|
| `Orbit/Patches/Lifecycle.cs:50-65` (`OrbitTickPatch.Postfix`, patch Harmony já existente sobre `AICoreControllerClass.Update`) | Modificação do Postfix existente | Envolver `orbit.Update()` em `try/catch` throttled — rede de segurança do tick principal. |

Não há novos pontos de patch no Assembly — `AICoreControllerClass.Update` já é o alvo do `OrbitTickPatch` existente; este item só modifica o CORPO do Postfix, não o alvo.

## 3. Novas propriedades F12 (BepInEx)

N/A — nenhuma `ConfigEntry` nova. O comportamento correto (não travar a IA) não deve ser opcional.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Orbit/Helpers/MiscHelpers.cs` | MODIFICAR | Novo `static class UnityNullExtensions` com `IsUnityNull(this Object)`. |
| `modded/Orbit/Tasks/Actions/LootContainerAction.cs` | MODIFICAR | `SumSquadLootedAlive` usa `IsUnityNull()` em vez de `?.`; `Update()` envolve `UpdateAgent(ActiveEntities[i])` em `try/catch`. |
| `modded/Orbit/Patches/Lifecycle.cs` | MODIFICAR | `OrbitTickPatch.Postfix` envolve `orbit.Update()` em `try/catch` throttled. |
| `modded/Orbit.Core/Plugin.cs` (ou onde quer que `Plugin.Version`/semelhante viva) | MODIFICAR | Bump de versão. |

## 5. Stubs de código

```csharp
// modded/Orbit/Helpers/MiscHelpers.cs — adicionar ao final do arquivo
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Orbit.Helpers;

/// <summary>
/// `?.`/`==` em C# comparam a REFERÊNCIA; um objeto Unity destruído (GameObject/Component/MonoBehaviour)
/// continua com referência C# não-nula ("fake null") até ser coletado. Só o operador `==` SOBRECARREGADO
/// de <see cref="Object"/> detecta esse estado corretamente — por isso a checagem precisa passar
/// explicitamente pelo tipo estático `Object`, não por `?.` nem por um tipo derivado.
/// </summary>
public static class UnityNullExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsUnityNull(this Object unityObject) => unityObject == null;
}
```

```csharp
// modded/Orbit/Tasks/Actions/LootContainerAction.cs — SumSquadLootedAlive (linha ~222-239)
using Orbit.Helpers;

private static float SumSquadLootedAlive(Squad squad, out int aliveCount)
{
    aliveCount = 0;
    if (squad == null) return 0f;
    var total = 0f;
    for (var i = 0; i < squad.Members.Count; i++)
    {
        var m = squad.Members[i];
        if (m == null) continue;
        var player = m.Player;
        // ref: item 002 — troca de m.Player?.gameObject (não detecta Unity "fake null") por
        // checagem explícita via IsUnityNull() nos dois níveis (Player e GameObject).
        if (player.IsUnityNull()) continue;
        var go = player.gameObject;
        if (go.IsUnityNull()) continue;
        var handler = go.GetComponent<OrbitLootHandler>();
        var looted = handler?.Stats?.TotalGained ?? 0f;
        total += looted;
        aliveCount++;
    }
    return total;
}
```

```csharp
// modded/Orbit/Tasks/Actions/LootContainerAction.cs — Update (linha ~73-77)
// ref: item 002 (PA-01-01 da review técnica 01) — throttle necessário: sem ele, um agente
// que continue corrompido logaria todo tick, reproduzindo em escala menor o mesmo padrão de
// stuttering por log que o item 023 do FIKA causou (8.603 linhas numa sessão).
private readonly Orbit.Helpers.TimePacing _agentErrorLogPacing = new(10f);

public override void Update()
{
    for (var i = 0; i < ActiveEntities.Count; i++)
    {
        var agent = ActiveEntities[i];
        try
        {
            UpdateAgent(agent);
        }
        catch (System.Exception e)
        {
            // ref: item 002 — isola falhas por agente; um agente corrompido não deve impedir
            // os outros de atualizar no mesmo tick. Log throttled (máx. 1 a cada 10s, por
            // task, não por agente — caminho de erro raro, não precisa granularidade fina).
            if (_agentErrorLogPacing.Allowed())
                Log.Error($"LootContainerAction.UpdateAgent({agent}) threw — pulando este agente neste tick: {e}");
        }
    }
}
```

```csharp
// modded/Orbit/Patches/Lifecycle.cs — OrbitTickPatch.Postfix (linha ~50-65)
public class OrbitTickPatch : ModulePatch
{
    // ref: item 002 — rede de segurança: no máximo 1 log a cada 10s, mesmo se a excepção
    // repetir todo tick (evita o mesmo padrão de spam que o item 023 do FIKA causou no log).
    private static readonly Orbit.Helpers.TimePacing _errorLogPacing = new(10f);

    protected override MethodBase GetTargetMethod()
    {
        return typeof(AICoreControllerClass).GetMethod(nameof(AICoreControllerClass.Update));
    }

    [PatchPostfix]
    public static void Postfix(AICoreControllerClass __instance)
    {
        if (!__instance.Bool_0)
            return;

        var orbit = Singleton<OrbitManager>.Instance;
        if (orbit == null)
            return;

        try
        {
            orbit.Update();
        }
        catch (System.Exception e)
        {
            // ref: item 002 — qualquer excepção não prevista aqui antes travava a IA de TODOS
            // os bots pro resto da raid (confirmado: 39.720 repetições ininterruptas num log
            // real). Agora: loga (throttled) e deixa o próximo tick tentar de novo normalmente.
            if (_errorLogPacing.Allowed())
                Log.Error($"OrbitManager.Update() threw — pulando este tick pra não travar a IA de bots: {e}");
        }
    }
}
```

## 6. Fluxo de dados

```
[A] AICoreControllerClass.Update (BSG, todo tick) → [B] OrbitTickPatch.Postfix (Lifecycle.cs:50)
  → [C] orbit.Update() dentro de try/catch (NOVO)
  → [D] ActionManager.UpdateTasks() → Tasks[i].Update() (ex.: LootContainerAction.Update, dentro
       de try/catch por agente, NOVO)
  → [E] UpdateAgent(agent) → CheckExtractTrigger → SumSquadLootedAlive (NOVO: IsUnityNull() em vez
       de `?.`, nunca lança pra Player/GameObject destruído)
```

Hoje, uma falha em [E] propaga sem barreira até [B], abortando a IA de TODOS os bots a partir daquele ponto, todo tick, pro resto da raid. Com as três camadas, [E] não falha mais pra este caso específico; [D] isola qualquer falha residual por agente; [C] é a última rede de segurança pra qualquer coisa que [D]/[E] não previram.

## 7. Riscos e dependências

- **Outros pontos do ORBIT com o mesmo padrão** (`squad.Members[i].Player`, sem `IsUnityNull()`): `MovementSystem.cs:1057-1069`, `WaypointSystem.cs:1970+`, `GotoObjectiveStrategy.cs:536/548/1427/1443` — todos já fazem `squad?.Members == null` mas usam `m.Player?.X`/`m == agent` sem a checagem "fake null". **Fora do escopo de código deste item** (ver spec funcional, corner case) — registrar como débito técnico a auditar num item futuro, já que corrigir todos de uma vez aumentaria bastante o raio de mudança sem evidência de que já quebraram em produção (só `SumSquadLootedAlive` tem uma ocorrência real confirmada em log).
- **Custo de performance:** `try/catch` sem excepção lançada tem overhead desprezível em .NET (JIT não insere custo no caminho feliz). Nenhuma preocupação de hot-path aqui.
- **Correlação com o item 028 do FIKA:** se a investigação futura desse item confirmar que a reconexão pós-morte É a causa de um `Player` ficar "fake null" num `Agent` do ORBIT, a correção do item 028 pode eliminar o GATILHO — mas as três camadas deste item continuam valendo como blindagem geral, independente da causa.

## 8. Checklist de implementação

- [x] Criar `UnityNullExtensions.IsUnityNull` em `MiscHelpers.cs` (§5, stub 1).
- [x] Atualizar `SumSquadLootedAlive` pra usar `IsUnityNull()` (§5, stub 2).
- [x] Envolver `UpdateAgent` em `try/catch` throttled dentro de `LootContainerAction.Update()` (§5, stub 3).
- [x] Envolver `orbit.Update()` em `try/catch` throttled dentro de `OrbitTickPatch.Postfix` (§5, stub 4).
- [x] Bump de versão (`ORBIT` v1.2.2) + build/instalação confirmados (`dotnet build -p:SptRoot=...`, 0 erros — o `.csproj` do ORBIT instala automaticamente no `SptRoot` configurado via seu próprio PostBuild).
- [ ] Validar in-game (ver critérios de aceite da spec funcional — idealmente reproduzindo o cenário suspeito do item 028, se esse item já estiver testável). **Pendente.**

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | Nenhum estado novo criado por este item; `OrbitManager`/`Squad`/`Agent` já são recriados do zero por raid via `Singleton<OrbitManager>.Create`/`Release` (`Lifecycle.cs:30-34`/`88-99`), confirmado por leitura nesta sessão. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | N/A | ORBIT é um sistema de IA de bots, não reage a ação de player humano diretamente; roda igual em singleplayer e coop. |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | N/A | Nenhum alvo novo do Assembly — `AICoreControllerClass.Update` já é o alvo confirmado do `OrbitTickPatch` existente (sem mudança de alvo, só do corpo do Postfix). |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Nenhuma mutação de estado do EFT — só leitura defensiva (`IsUnityNull`) e tratamento de excepção. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Ver spec funcional — N/A confirmado por leitura de código (`Lifecycle.cs`, `Singleton<OrbitManager>` criado/liberado por raid). |
| 6 | Semântica/defaults/faixas de ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhuma `ConfigEntry` nova. |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | N/A | Nenhuma recursão/re-invocação envolvida — `try/catch` não reinvoca nada. |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | ✅ | Esta é a causa raiz do item: `m.Player` é um cache (`readonly`, capturado na criação do `Agent`) nunca revalidado contra o estado atual (objeto Unity possivelmente destruído) antes de ser usado. A correção adiciona essa revalidação. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | Todas as citações são código-fonte do próprio mod (`modded/Orbit/...`), lido diretamente nesta sessão linha a linha — não há recon de Assembly ofuscado envolvido. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não aplicável. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | ORBIT não declara pacotes de rede FIKA próprios; este item não toca rede. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-19 | Spec técnica criada via `/create-technical-spec`. Causa raiz isolada por eliminação (todos os campos "óbvios" são `readonly`/não-nuláveis por construção) até o padrão Unity "fake null" em `m.Player?.gameObject` via `?.` — único jeito de reconciliar os fatos observados (NRE recorrente, idêntico, nunca se recuperando). |
| 2026-10-19 | `/review-technical-spec` 01 encontrou 1 ponto 🟡 (catch por-agente sem throttle podia reproduzir em escala menor o mesmo padrão de spam do item 023 do FIKA). Resolvido: `TimePacing` adicionado ao catch por-agente também. |
