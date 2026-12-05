# 001 — Port do Scope Handjob do SPT 4.1.6 para o SPT 4.0.13 · As-Built

**Mod:** Scope-Handjob
**Spec funcional:** [001-port-spt-41-to-40-01-spec.md](001-port-spt-41-to-40-01-spec.md)
**Spec técnica:** [001-port-spt-41-to-40-02-spec-tech.md](001-port-spt-41-to-40-02-spec-tech.md)
**Última review técnica:** [001-port-spt-41-to-40-03-spec-tech-review-01.md](001-port-spt-41-to-40-03-spec-tech-review-01.md)
**Build inicial:** 2026-12-05

## Arquivos alterados (build inicial)

| Arquivo | Origem |
|---|---|
| `Canted.cs`, `HandRig.cs`, `LensDarken.cs`, `Patches.cs`, `PressQueue.cs`, `ScopeScreens.cs`, `ScopeTargets.cs` | Conversão do Antigravity, sem mudança |
| `HandDriver.cs`, `KnobStrokes.cs` | Antigravity + CR-01-03 |
| `HandDriver.Grip.cs` | Antigravity + CR-01-01 + CR-01-03 |
| `HandTurns.cs` | Antigravity + CR-01-02 |

## Build

- `dotnet build modded/source/ScopeHandjob.csproj -c Release -p:GameDir=<SPT_PATH do .spt-path>` → 0 erros, 0 avisos.
- `ScopeHandjob.dll` **1.3.0**, **390.656 bytes**, copiada para `builds/1.3.0-spt40/`.
- **Não instalada** no jogo. Destino: `BepInEx/plugins/ScopeHandjob/ScopeHandjob.dll`.

## Mudanças posteriores

- **2026-12-05 — [06-fix-01](001-port-spt-41-to-40-06-fix-01.md):** `poses.json` ganhou 14 `Links` com os nomes de peça dos modelos do 4.0 (Leupold Mark 4 LR, HHS-1 e outras 12 lunetas originais). DLL 392.704 bytes em `builds/1.3.0-spt40-fix01/`.
- **2026-12-05 — [06-fix-02](001-port-spt-41-to-40-06-fix-02.md):** +2 `Links` (HHS-1 preto, SIG Tango6T); simulador de cobertura em `scripts/simulate.py` (37 de 37 miras do jogo com pose acham a pose). DLL 392.704 bytes em `builds/1.3.0-spt40-fix02/`.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-05 | Build inicial (conversão do Antigravity + CR-01-01 a 03) |
| 2026-12-05 | Fix 01: links de pose para peças renomeadas no 4.0 |
| 2026-12-05 | Fix 02: HHS-1 preto e Tango6T; conferência de todas as miras |
