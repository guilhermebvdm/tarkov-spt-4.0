# 002 — ReturnTime 120s e log do sorteio · Spec Técnica

**Mod:** TRL-InsuranceControl
**Spec funcional:** [002-return-time-e-log-sorteio-01-spec.md](002-return-time-e-log-sorteio-01-spec.md)
**Criado:** 2026-11-18T00:29:30Z

> Fonte primária de verdade: [references/spt-source/](../../../../references/spt-source/).

## 1. Estratégia

1. No `InsuranceDiagnostic.OnLoad()`, definir `configServer.GetConfig<InsuranceConfig>().ReturnTimeOverrideSeconds = 120;` antes de chamar `Report("startup")`.
2. Criar `RollForDeletePatch : AbstractPatch` mirando `InsuranceController.RollForDelete(MongoId traderId, Item? insuredItem = null)` ([InsuranceController.cs:690-716](../../../../references/spt-source/Libraries/SPTarkov.Server.Core/Controllers/InsuranceController.cs#L690-L716)) com `[PatchPrefix]` retornando `false` e preenchendo `ref bool? __result`, usando as dependências injetadas pelo DI do SPT (`DatabaseService`, `RandomUtil`, `ItemHelper`, `ConfigServer`, `ISptLogger<InsuranceDiagnostic>`), replicando exatamente a fórmula original (`randomUtil.GetInt(0, 9999) / 100`) e logando o resultado em `Info`.

**Alternativa descartada:** `Transpiler` para alterar apenas `IsLogEnabled(LogLevel.Debug)` → frágil a mudanças de IL/compilador; `Postfix` sem `Prefix` → não tem acesso à variável local `returnChance` (valor sorteado).

## 2. Pontos de patch

| Alvo (SPT Server Core) | Tipo | Motivo |
|---|---|---|
| [`InsuranceController.cs:690-716`](../../../../references/spt-source/Libraries/SPTarkov.Server.Core/Controllers/InsuranceController.cs#L690-L716) (`RollForDelete`) | Prefix (`return false`) | Executa a mesma lógica de sorteio e loga chance aplicada + valor sorteado em `Info` |

## 3. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Server/Patches/RollForDeletePatch.cs` | CRIAR | Patch Harmony em `InsuranceController.RollForDelete` com log `Info` |
| `modded/Server/InsuranceControlMod.cs` | MODIFICAR | Injetar `RandomUtil`, `DatabaseService`, `ItemHelper`; aplicar `ReturnTimeOverrideSeconds = 120` e habilitar `RollForDeletePatch` no `OnLoad()`; bump `0.3.0` |
| `modded/Server/TRL-InsuranceControl.csproj` | MODIFICAR | Bump `<Version>0.3.0</Version>` |

## 4. Riscos e dependências

- **Acesso estático no `Prefix`:** `RollForDeletePatch.Prefix` é estático; inicializar referências de serviços via `RollForDeletePatch.Configure(...)` antes de `Enable()` no `OnLoad()` (ou passar no construtor e guardar em campo estático apenas durante o ciclo de vida do singleton).
- **Duplicação controlada:** se futuras versões do SPT mudarem `RollForDelete`, o patch sobrescreve o método; manter comentário `// ref: InsuranceController.cs:690-716` para rastreabilidade.

## 5. Checklist de implementação

- [ ] Criar `modded/Server/Patches/RollForDeletePatch.cs`
- [ ] Atualizar `modded/Server/InsuranceControlMod.cs` (`ReturnTimeOverrideSeconds = 120`, `RollForDeletePatch`, versão `0.3.0`)
- [ ] Atualizar `modded/Server/TRL-InsuranceControl.csproj` (`<Version>0.3.0</Version>`)
- [ ] Compilar em `Release` e verificar 0 erros

## 6. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid (AP-01) | N/A | Mod server-side sem estado por raid |
| 2 | Filtro MainPlayer/Fika (AP-02) | N/A | Server-side |
| 3 | Alvos ofuscados/virtuais (AP-03) | ✅ | `InsuranceController.RollForDelete` é `protected bool?` não-virtual (`InsuranceController.cs:690`) |
| 4 | API canônica / side-effects (AP-04) | ✅ | `InsuranceConfig.ReturnTimeOverrideSeconds` lido diretamente por `InsuranceService.cs:142-149`; `RollForDelete` usa `RandomUtil.GetInt(0, 9999) / 100` (`InsuranceController.cs:701`) |
| 5 | Estado entre raids | ✅ | Sem estado mutável por raid |
| 6 | ConfigEntry (AP-05) | N/A | Server-side |
| 7 | Re-invocação sem recursão (AP-07) | ✅ | `Prefix` retorna `false` e não re-invoca `RollForDelete` |
| 8 | Caches/flags de intercept (AP-08) | N/A | Sem flags/caches de contexto |
| 9 | Patch-point reconfirmado no código-fonte (AP-09) | ✅ | `InsuranceController.cs:690-716`, `InsuranceService.cs:142-149` |
| 10 | Skill EFT (AP-10) | N/A | Server-side |
| 11 | Pacote FIKA (AP-11) | N/A | Server-side |

