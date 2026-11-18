# 002 — ReturnTime 120s e log do sorteio · As-Built

**Mod:** TRL-InsuranceControl
**Versão:** 0.3.0
**Spec técnica:** [002-return-time-e-log-sorteio-02-spec-tech.md](002-return-time-e-log-sorteio-02-spec-tech.md)
**Data:** 2026-11-18T00:31:00Z

## O que foi implementado

1. **`modded/Server/Patches/RollForDeletePatch.cs`** (criado):
   - Subclasse de `AbstractPatch` mirando `InsuranceController.RollForDelete` (`InsuranceController.cs:690-716`).
   - `[PatchPrefix]` executa a mesma fórmula original (`_randomUtil.GetInt(0, 9999) / 100` e `returnChance >= traderReturnChance`), usa `TryGetValue` em `ReturnChancePercent`, e loga em `Info`:
     `[InsuranceControl] Roll item={itemName} trader={traderId} chanceAplicada={traderReturnChance}% sorteio={returnChance} resultado={status}`.
2. **`modded/Server/InsuranceControlMod.cs`** (modificado):
   - Versão `0.2.0` → `0.3.0`.
   - Injeta `DatabaseService`, `RandomUtil`, `ItemHelper`.
   - No `OnLoad()`, configura e habilita `RollForDeletePatch`, define `cfg.ReturnTimeOverrideSeconds = 120`, e chama `Report("startup")`.
3. **`modded/Server/TRL-InsuranceControl.csproj`** (modificado):
   - `<Version>0.3.0</Version>`.

## Build

- `dotnet build mods/TRL-InsuranceControl/modded/Server/TRL-InsuranceControl.csproj -c Release`: **0 erros**, 7 avisos (`CS0618` de `ConfigServer` obsoleto na futura 4.2).
- Artefato em `mods/TRL-InsuranceControl/modded/Server/bin/Release/net9.0/TRL-InsuranceControl.dll`.

