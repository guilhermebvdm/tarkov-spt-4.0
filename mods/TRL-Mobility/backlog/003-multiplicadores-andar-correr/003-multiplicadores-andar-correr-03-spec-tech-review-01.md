# 003 — Andar e correr · Review técnica 01

**Mod:** TRL-Mobility
**Spec técnica revisada:** [003-multiplicadores-andar-correr-02-spec-tech.md](003-multiplicadores-andar-correr-02-spec-tech.md)
**Data:** 2026-12-14
**Revisor:** Claude, durante o código; revisão independente por subagente pendente (junto com os próximos itens)

**Contadores:** 🔴 0 · 🟡 1 · 🟢 1

| ID | Sev. | Evidência | Problema | Tratamento |
|---|---|---|---|---|
| PA-01-01 | 🟡 | `Core/SessionPatches.cs` (`MobilityPatch`: um id de Harmony por nome) | Dois recursos com o mesmo patch na própria lista: desligar um tiraria o patch do outro | ✅ `SharedPatchSet` com contagem de uso |
| PA-01-02 | 🟢 | `EFT/MovementContext.cs:2550` | Prefixo no setter de `SprintSpeed` faria a rampa convergir para um valor errado | ✅ Corrida pelo limite da rampa (`method_4`) |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Review criada |
