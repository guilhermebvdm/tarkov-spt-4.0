# 001 — Bloquear punições ClientLog · As-Built

**Mod:** TRL-InsuranceControl
**Versão:** 0.2.0
**Spec técnica:** [001-bloquear-punicoes-clientlog-02-spec-tech.md](001-bloquear-punicoes-clientlog-02-spec-tech.md)
**Data:** 2026-11-17T23:53:00Z

## O que foi implementado

1. **`modded/Server/Patches/HandleClientLogPatch.cs`** (criado):
   - Subclasse de `AbstractPatch` (`SPTarkov.Reflection.Patching`) mirando `ClientLogCallbacks.HandleClientLog` (`internal void HandleClientLog()`, ref `spt-source/Libraries/SPTarkov.Server.Core/Callbacks/ClientLogCallbacks.cs:75`).
   - `[PatchPrefix]` retornando `false` para impedir a execução das sobrescritas de seguro (`10%`), `BotConfig.MaxBotCap` (`7`), `BotDurabilities["assault"]`, `TotalRubByLevel` e `GameVersionWeight["unheard_edition"]`.
2. **`modded/Server/InsuranceControlMod.cs`** (modificado):
   - Versão atualizada de `0.1.0` para `0.2.0`.
   - `OnLoad()` instancia e habilita `_handleClientLogPatch.Enable()` dentro de `try/catch`, registrando sucesso ou erro via `ISptLogger<InsuranceDiagnostic>`.
   - Diagnóstico (`Report` no `OnLoad` e `OnUpdate`) mantido intacto.
3. **`modded/Server/TRL-InsuranceControl.csproj`** (modificado):
   - `<Version>` atualizada de `0.1.0` para `0.2.0`.

## Build

- `dotnet build mods/TRL-InsuranceControl/modded/Server/TRL-InsuranceControl.csproj -c Release`: **0 erros**, 2 avisos pré-existentes (`CS0618` em `ConfigServer`).
- Artefato gerado em: `mods/TRL-InsuranceControl/modded/Server/bin/Release/net9.0/TRL-InsuranceControl.dll`.

## Pendências

- Validação in-game / em raid: confirmar no log do servidor `[InsuranceControl] HandleClientLogPatch enabled` no boot e ausência de `[InsuranceControl] insurance config CHANGED` ao iniciar raid.

