# 001 — Bloquear punições ClientLog · Spec Técnica

**Mod:** TRL-InsuranceControl
**Spec funcional:** [001-bloquear-punicoes-clientlog-01-spec.md](001-bloquear-punicoes-clientlog-01-spec.md)
**Criado:** 2026-11-17T23:51:00Z

> Fonte primária de verdade para servidor SPT 4.0.13: [references/spt-source/](../../../../references/spt-source/). Toda referência ao código do servidor cita `arquivo.cs:linha`.

## 1. Estratégia

Aplicar um patch Harmony (`Prefix` retornando `false`) via `AbstractPatch` (`SPTarkov.Reflection.Patching`) sobre `SPTarkov.Server.Core.Callbacks.ClientLogCallbacks.HandleClientLog()`.

**Alternativas descartadas:**
- **Sobrescrever rota `/singleplayer/log` via `StaticRouter`:** depende da ordem de registro de roteadores no DI e duplica a lógica de `ClientLogCallbacks.ClientLog`.
- **Reverter configs no `IOnUpdate`:** polling gera janela de race condition entre o início da raid e o próximo tick do `OnUpdate`, além de não saber o valor original se outro mod já o tiver alterado antes.

## 2. Pontos de patch

| Alvo (SPT Server Core) | Tipo | Motivo |
|---|---|---|
| [`ClientLogCallbacks.cs:75-99`](../../../../references/spt-source/Libraries/SPTarkov.Server.Core/Callbacks/ClientLogCallbacks.cs#L75-L99) (`ClientLogCallbacks.HandleClientLog`) | Prefix (`return false`) | Impede a execução do método quando `ClientLog` recebe `request.Message == "-1"` (`ClientLogCallbacks.cs:29-33`) |

## 3. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Server/Patches/HandleClientLogPatch.cs` | CRIAR | Subclasse de `AbstractPatch` que bloqueia `ClientLogCallbacks.HandleClientLog` via `[PatchPrefix]` |
| `modded/Server/InsuranceControlMod.cs` | MODIFICAR | Habilitar `HandleClientLogPatch` no `OnLoad()` com `try/catch` + bump de versão para `0.2.0` |
| `modded/Server/TRL-InsuranceControl.csproj` | MODIFICAR | Bump `<Version>0.2.0</Version>` |

## 4. Stubs de código

```csharp
// modded/Server/Patches/HandleClientLogPatch.cs
using System.Reflection;
using HarmonyLib;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Callbacks;

namespace TRLInsuranceControl.Patches;

public class HandleClientLogPatch : AbstractPatch
{
    protected override MethodBase? GetTargetMethod()
    {
        // ref: spt-source/Libraries/SPTarkov.Server.Core/Callbacks/ClientLogCallbacks.cs:75
        return AccessTools.Method(typeof(ClientLogCallbacks), "HandleClientLog");
    }

    [PatchPrefix]
    private static bool Prefix()
    {
        return false;
    }
}
```

## 5. Fluxo de dados

```
[Cliente] POST /singleplayer/log ("-1")
   → ClientLogStaticRouter (ClientLogStaticRouter.cs:15-18)
   → ClientLogCallbacks.ClientLog (ClientLogCallbacks.cs:27-36)
   → HandleClientLog() (ClientLogCallbacks.cs:31)
   → HandleClientLogPatch.Prefix() → retorna false (bloqueia linhas 75-99)
   → clientLogController.ClientLog(request) + NullResponse (ClientLogCallbacks.cs:34-35)
```

## 6. Riscos e dependências

- **Dependências do `.csproj`:** `SPTarkov.Reflection` (`4.0.11`) e `SPTarkov.Server.Core` (`4.0.11`) já estão referenciados em `TRL-InsuranceControl.csproj:16-17`.
- **Idempotência de `Enable()`:** `AbstractPatch.Enable()` (`AbstractPatch.cs:100-106`) verifica `if (IsActive) return;`, evitando patch duplicado se `OnLoad()` for chamado mais de uma vez.
- **Método ausente em futuras versões:** `AbstractPatch.Enable()` lança `PatchException` se `GetTargetMethod()` retornar `null` (`AbstractPatch.cs:110-113`); envolver em `try/catch` no `OnLoad()` para logar erro claro sem abortar o carregamento do diagnóstico.
- **Fork `SP-Tushonka`:** como o repo `SP-Tushonka/server-csharp` não pôde ser clonado pelo `add-mod.sh`, existe risco residual de o fork possuir outro método com nome diferente; o `InsuranceDiagnostic` existente continua validando em runtime se o seguro mudou.

## 7. Checklist de implementação

- [ ] Criar `modded/Server/Patches/HandleClientLogPatch.cs`
- [ ] Atualizar `modded/Server/InsuranceControlMod.cs` (`OnLoad()` aplica `HandleClientLogPatch` e versão `0.2.0`)
- [ ] Atualizar `modded/Server/TRL-InsuranceControl.csproj` (`<Version>0.2.0</Version>`)
- [ ] Compilar em `Release` dentro da pasta do mod e verificar zero erros/warnings

## 8. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes (AP-01) | N/A | Mod server-side sem estado por raid; patch Harmony é aplicado uma vez no `OnLoad` (`AbstractPatch.IsActive` garante idempotência em `AbstractPatch.cs:103`) |
| 2 | Filtro MainPlayer/Fika em todo patch de player (AP-02) | N/A | Patch server-side em `ClientLogCallbacks.HandleClientLog`, sem lógica de player no cliente |
| 3 | Alvos ofuscados/virtuais e auditoria de overrides (AP-03) | ✅ | `ClientLogCallbacks.HandleClientLog` é `internal void` não-virtual e não-ofuscado (`ClientLogCallbacks.cs:75`); único ponto de chamada em `ClientLogCallbacks.cs:31` |
| 4 | Mudança de estado via API canônica (AP-04) | ✅ | Não muta estado; apenas bloqueia a mutação indevida antes da execução via Harmony `Prefix` |
| 5 | Estado entre raids | ✅ | Sem estado mutável entre raids; configs em memória permanecem intactas entre raid1 → exit → raid2 |
| 6 | ConfigEntry sem ambiguidade (AP-05) | N/A | Mod server-side sem `ConfigEntry` (BepInEx) |
| 7 | Re-invocação sem recursão infinita (AP-07) | ✅ | `Prefix()` apenas retorna `false` sem chamar o método original |
| 8 | Caches/flags de intercept (AP-08) | N/A | Não mantém flags/caches de contexto |
| 9 | Patch-point reconfirmado no código-fonte (AP-09) | ✅ | Confirmado em `references/spt-source/Libraries/SPTarkov.Server.Core/Callbacks/ClientLogCallbacks.cs:27-36,75-99` |
| 10 | Skill EFT não-inerte (AP-10) | N/A | Não usa skills do EFT |
| 11 | Pacote FIKA próprio (AP-11) | N/A | Não declara pacotes FIKA |

