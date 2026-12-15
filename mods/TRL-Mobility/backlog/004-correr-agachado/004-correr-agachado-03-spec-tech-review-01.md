# 004 — Correr agachado · Review técnica 01

**Mod:** TRL-Mobility
**Spec técnica revisada:** [004-correr-agachado-02-spec-tech.md](004-correr-agachado-02-spec-tech.md)
**Data:** 2026-12-14
**Revisor:** Claude, durante o código; revisão independente por subagente pendente (junto do 003 e do 005)

**Contadores:** 🔴 0 · 🟡 1 · 🟢 1

| ID | Sev. | Evidência | Problema | Tratamento |
|---|---|---|---|---|
| PA-01-01 | 🟡 | `Features/WalkSprintFeature.cs` (0.7.0) | O postfix de `MaxSpeed` era do 003; o 004 precisaria de um segundo postfix no mesmo getter, contra o veredito do C3 | ✅ `Patches/SpeedPatches.cs`: postfix único, compartilhado |
| PA-01-02 | 🟢 | `CrouchRunPatch.cs` do mod antigo | Busca do jogador por reflexão a cada leitura de `MaxSpeed` | ✅ Comparação por referência |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Review criada |
