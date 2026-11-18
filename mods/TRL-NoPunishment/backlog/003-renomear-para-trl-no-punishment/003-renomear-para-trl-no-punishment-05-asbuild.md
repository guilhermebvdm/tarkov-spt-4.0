# 003 — Renomear para TRL-NoPunishment · As-Built

**Mod:** TRL-NoPunishment
**Versão:** 1.0.0
**Spec técnica:** [003-renomear-para-trl-no-punishment-02-spec-tech.md](003-renomear-para-trl-no-punishment-02-spec-tech.md)
**Data:** 2026-11-18T00:37:30Z

## O que foi implementado

1. Pasta renomeada de `mods/TRL-InsuranceControl/` para `mods/TRL-NoPunishment/`.
2. **`modded/Server/TRL-NoPunishment.csproj`**: `AssemblyName` = `TRL-NoPunishment`, `RootNamespace` = `TRLNoPunishment`, `Version` = `1.0.0`.
3. **`modded/Server/NoPunishmentMod.cs`**: `ModGuid` = `com.trl.nopunishment`, `Name` = `TRL No Punishment`, `Version` = `1.0.0`, removido `ReturnTimeOverrideSeconds = 120`, prefixo `[NoPunishment]`.
4. **`modded/Server/Patches/HandleClientLogPatch.cs`** e **`RollForDeletePatch.cs`**: namespace `TRLNoPunishment.Patches` e prefixo `[NoPunishment]`.

## Build

- `dotnet build mods/TRL-NoPunishment/modded/Server/TRL-NoPunishment.csproj -c Release`: **0 erros**, 6 avisos (`CS0618` de `ConfigServer`).
- Artefato em `mods/TRL-NoPunishment/modded/Server/bin/Release/net9.0/TRL-NoPunishment.dll`.

